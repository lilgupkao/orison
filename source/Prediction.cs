using System;
using System.Drawing;
using System.Collections.Generic;

sealed partial class Battle {
    bool preview;
    readonly HashSet<int> previewArea=new HashSet<int>();
    Battle(){} // Scratch state for one chosen action. Never advances the turn.
    internal Battle Prediction(){
        bool special=Unit==null?Menu==Main&&Cursor==4:Menu==Aim?command==3:Menu==Main&&Cursor==3&&Unit.PartyWide(true);
        if(Phase!=0||(!special&&Menu!=Aim)||Menu==Main&&!Enabled(Cursor))return null;
        if(Unit!=null&&(Unit.Tool==6||Unit.Tool==7))return null;
        if(Unit==null&&!special&&!InPattern&&!(Staff&&Technique==0))return null;
        var b=new Battle{preview=true,Hp=Hp,P=P,Round=Round,Guard=Guard,Armor=Armor,Spear=Spear,Staff=Staff,
            Focus=Focus,Technique=Technique,Target=Target,dirX=dirX,dirY=dirY,currentBot=currentBot,
            part=special&&Unit==null?0:part,command=special?3:1,aimCell=Target,Edge=(int[])Edge.Clone(),Forged=Forged,
            playerBurn=playerBurn,playerStun=playerStun,Blocked=Blocked};
        Array.Copy(Ground,b.Ground,49);b.Traps.UnionWith(Traps);
        foreach(var e in Enemies)b.Enemies.Add(e.Duplicate());
        foreach(var u in Party)b.Party.Add(u.Duplicate());
        if(Unit==null)b.Strike(special);else b.ResolveBot();
        return b;
    }
    void PredictionPanel(PenSet p){
        var after=Prediction();if(after==null)return;
        var warm=Color.FromArgb(255,152,103);var cool=Color.PaleTurquoise;
        var lines=new List<string>();var colors=new List<Color>();
        Action<string,int,int,string,bool> add=(name,hp,left,effect,ally)=>{
            if(hp==left&&effect=="")return;
            int delta=left-hp;
            lines.Add(name+"   "+hp+" → "+left+"  "+(delta==0?"":delta>0?"+"+delta:delta.ToString())+(left==0?"  KO":effect));
            colors.Add(ally&&delta<0?warm:ally?cool:paper);
        };
        add("YOU",Hp,after.Hp,after.playerStun&&!playerStun?"  STUN":"",true);
        for(int i=0;i<Party.Count;i++){
            var u=Party[i];var n=after.Party[i];
            add(u.Name,u.Hp,n.Hp,n.Stunned&&!u.Stunned?"  STUN":"",true);
        }
        for(int i=0;i<Enemies.Count;i++){
            var e=Enemies[i];var n=after.Enemies[i];
            string fx=(n.Stun&&!e.Stun?"  STUN":"")+(n.Burn>e.Burn?"  BURN "+n.Burn:"");
            if(e==Guardian&&part>0&&Integrity(e,part)>0&&n.Hit)
                fx+="  "+PartName(e,part).ToUpperInvariant()+" "+Integrity(n,part);
            if(e.Cell!=n.Cell)fx+="  "+(Unit.Tool==5?"PUSH ":"PULL ")+Distance(e.Cell,n.Cell);
            add(e.Name=="Mother Zero"?"Zero":e.Name,e.Hp,n.Hp,fx,false);
        }
        bool danger=colors.Contains(warm);
        if(lines.Count==0&&after.previewArea.Count==0)return;
        bool main=Menu==Main;
        float panelX=main?5:235,top=main?43:114;
        if(!main&&lines.Count>2){panelX=4;top=43;}
        p.Badge(panelX,top,79,12+lines.Count*6.6f,Color.FromArgb(239,ink),1.4f);
        p.Text(after.reaction.StartsWith("Reflected")?"REFLECTED":danger?"FRIENDLY FIRE":after.previewArea.Count>0?"CHAIN REACTION":"AFTER HIT",panelX+4,top+5.4f,4.1f,danger?warm:cool);
        for(int j=0;j<lines.Count;j++)p.Text(lines[j],panelX+4,top+12+j*6.6f,lines[j].Length>27?3.65f:4.25f,colors[j]);
    }
}