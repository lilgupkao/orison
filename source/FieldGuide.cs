using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

sealed partial class Battle {
    internal bool GuideOpen;
    Sheet guideArt;
    public void ToggleGuide(){
        if(Phase!=3&&!Done)GuideOpen=!GuideOpen;
    }
    bool GuideMouse(double x,double y,bool click){
        if(GuideOpen){
            if(click&&(x<39||x>281||y<23||y>157||x>264&&y<42))ToggleGuide();
            return true;
        }
        if(x<252||x>307||y<138||y>153||Phase==3)return false;
        if(click)ToggleGuide();return true;
    }
    // Board overlays belong on the floor. HUD text and actual attack effects are separate.
    public void Floor(Canvas c,Dictionary<string,Sheet> art){
        guideArt=art["elementGuide"];
        Tiles(c,art["tile"]);
        DrawGround(c,art);DrawWarnings(c,art);
        if(Phase!=3&&Archer>0&&Fired&&Lock>=0)c.Draw(art["lock"],X(Lock),Y(Lock));
        var after=Prediction();
        if(after==null)return;
        foreach(int k in after.previewArea)c.Draw(art["forecast"],X(k),Y(k),0);
        for(int n=0;n<Enemies.Count;n++){
            int start=Enemies[n].Cell,end=after.Enemies[n].Cell;
            if(start==end)continue;
            int dx=Math.Sign(end%7-start%7),dy=Math.Sign(end/7-start/7);
            for(int i=1;i<=Distance(start,end);i++){
                int k=Cell(start%7+i*dx,start/7+i*dy);
                c.Draw(art["forecast"],X(k),Y(k),1,0,false,k==end?256:155);
            }
        }
    }
    static readonly string[] guideNames={"Fire","Oil","Water","Shock","Ice","Grass","Metal","Mirror"};
    static readonly string[] guideFirst={
        "Burning tiles deal 1 at round end.","Ignite to blast the tile and its four",
        "Carries shock to connected water.","Wet targets take 2 and lose a turn.",
        "Heavy hits shatter ice for +3.","Catches fire and spreads the blaze",
        "Stops direct strikes and lasers.","Aim a normal laser at the mirror."};
    static readonly string[] guideNext={
        "Fire melts ice into water.","neighbours for 3. Oil can chain.",
        "Use Tide ray or a Mender jet.","Guard blocks the reaction.",
        "Use an axe or an Impact ram.","through adjacent grass for 2.",
        "Bastion cover lasts two rounds.","It sends rays up to 3 tiles outward."};
    static readonly Color[] tones={Color.SandyBrown,Color.Plum,Color.SkyBlue,Color.Khaki,Color.PaleTurquoise,Color.LightGreen,Color.Tan,Color.LightSteelBlue};
    void GuidePanel(PenSet p){
        string key=Prompts==PadType.None?"H":Prompts==PadType.Sony?"□":Prompts==PadType.Usb?"3":"X";
        p.Badge(254,140,51,11,Color.FromArgb(239,ink),1.6f);
        if(guideArt!=null)p.Icon(guideArt,0,0,255,140,11);
        p.Text("Elements   "+key,267,145.5f,4.5f,paper);
        if(!GuideOpen)return;
        p.Box(0,0,320,180,Color.FromArgb(172,6,7,12));
        p.Badge(39,23,242,134,Color.FromArgb(250,20,21,24),2);
        p.Text("ELEMENTS",48,33,5.6f,paper);
        p.Text("×",272,33,6.5f,paper,1);
        p.Box(48,41,224,.3f,Color.DimGray);
        for(int i=0;i<8;i++){
            int x=46+i%2*115,y=45+i/2*24;
            if(guideArt!=null)p.Icon(guideArt,i,0,x,y+1,15);
            p.Text(guideNames[i].ToUpperInvariant(),x+17,y+3,4.55f,tones[i]);
            p.Text(guideFirst[i],x+17,y+10,4.3f,paper,0,false);
            p.Text(guideNext[i],x+17,y+16,4.3f,paper,0,false);
        }
        p.Box(48,141,224,.3f,Color.DimGray);
        p.Text("Orange tiles can hit allies. Mint marks show where a unit will land.",48,149,4.2f,Color.Wheat);
        p.Text(key+"   Close",272,149,4.2f,paper,2);
    }
}