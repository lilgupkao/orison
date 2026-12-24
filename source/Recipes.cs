using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

sealed partial class World {
    int recipe;
    bool custom,locked;
    Companion Blueprint(int i){
        return new Companion{Body=i%6/3,Drive=i%3,Tool=i/6};
    }
    void SwitchBuild(){
        custom=!custom;ClearTable();
    }
    void RecipeKey(Keys k){
        if(k==Keys.X){RotatePattern();return;}
        int dx=k==Keys.Left||k==Keys.A?-1:k==Keys.Right||k==Keys.D?1:0;
        int dy=k==Keys.Up||k==Keys.W?-1:k==Keys.Down||k==Keys.S?1:0;
        if(dx!=0||dy!=0){
            locked=true;sample=Point.Empty;
            recipe=(recipe/6+dy+9)%9*6+(recipe%6+dx+6)%6;
            note="";
        }
        if(k==Keys.Enter||k==Keys.Space)CampAction();
    }
    void RecipeMouse(double x,double y,bool click){
        if(click&&x>=51&&x<100&&y>=149&&y<163){recipe=recipe<36?36:0;locked=true;sample=Point.Empty;note="";return;}
        if(x>=51&&x<141&&y>=59&&y<(recipe<36?149:104)&&(!locked||click)){
            locked=click;
            int n=recipe/36*36+(int)((x-51)/15)+6*(int)((y-59)/15);
            if(recipe!=n){recipe=n;note="";sample=Point.Empty;}
        }
        if(click&&x>=210&&x<269&&y>=141&&y<156)CampAction();
    }
    void PreviewUnit(Battle.PenSet p,Companion unit,int f,float x,float y,float scale){
        PrintSprite(p,"drives",f,unit.Drive,x,y,scale);
        PrintSprite(p,"chassis",f,unit.Body,x,y,scale);
        if(unit.Tool>=6)PrintSprite(p,"rigLarge",f,unit.Tool-6,x,y,scale);
        else PrintSprite(p,unit.Tool<4?"modules":"extras",f,unit.Tool%4,x,y,scale);
    }
    // All three sheets share the same 24 x 20 frame. Centre the full frame,
    // including the antenna and feet, inside the 14 x 14 recipe slot.
    internal const float ThumbnailScale=.55f;
    internal void Thumbnail(Battle.PenSet p,Companion u,int pose,int x,int y){
        float cx=x+7,top=y+7-10*ThumbnailScale;
        PrintSprite(p,"pods",pose,u.Drive,cx,top,ThumbnailScale);
        PrintSprite(p,"pods",pose,3+u.Body,cx,top,ThumbnailScale);
        PrintSprite(p,u.Tool<6?"pods":"rigs",pose,u.Tool<6?5+u.Tool:u.Tool-6,cx,top,ThumbnailScale);
    }
    void Catalog(Battle.PenSet p,string ok){
        var paper=Color.FromArgb(247,246,239);var gray=Color.FromArgb(177,181,177);
        var dim=Color.FromArgb(72,75,74);var ink=Color.FromArgb(21,22,22);
        p.Text("SCOUT",73,54,4.1f,gray,1);p.Text("BULWARK",118,54,4.1f,gray,1);
        for(int i=recipe/36*36;i<Math.Min(54,recipe/36*36+36);i++){
            int x=51+i%6*15,y=59+i%36/6*15;
            var u=Blueprint(i);
            var bg=i==recipe?paper:Color.FromArgb(64,66,65);
            p.Badge(x,y,14,14,bg,1.1f);
            int pose=i==recipe?(int)(clock*5)%4:0;
            Thumbnail(p,u,pose,x,y);
            if(Wins>=u.WinsNeeded&&Missing(u.FullCost())<0)p.Box(x+11.1f,y+12.2f,1.85f,.9f,i==recipe?ink:paper);
        }
        var b=Blueprint(recipe);
        if(recipe>=36){
            p.Box(51,109,88,.3f,dim);
            p.Text("ENGINEERING",51,116,4.6f,paper);
            string[] desc=b.Tool==6?new[]{"Block a lane for two rounds.","Stops movement and direct hits.","Leave your escape route open."}:
                b.Tool==7?new[]{"Trap unoccupied tiles.","Walking in deals 3 damage.","Push or pull a foe in for 5."}:
                new[]{"Pull one tile toward the caster.","Gravity well pulls toward the","chosen tile. Try a trap there."};
            for(int j=0;j<desc.Length;j++)p.Text(desc[j],51,125+j*7,4.35f,gray);
        }
        p.Box(148,53,.3f,99,dim);
        p.Badge(157,51,28,27,Color.FromArgb(62,64,63),2);
        PreviewUnit(p,b,(int)(clock*5)%4,171,53,.82f);
        p.Text(Companion.Tools[b.Tool],191,56,6.1f,paper);
        p.Text(Companion.Bodies[b.Body]+"   /   "+Companion.Drives[b.Drive],191,64,4.7f,gray);
        p.Text(b.Max+" HP     Move "+b.Steps+"     Range "+b.Reach,191,72,4.35f,paper);
        p.Box(156,79,113,.3f,dim);
        p.Text("ATK",156,85,4.1f,gray);p.Text(b.AttackInfo,173,85,4.65f,paper);
        p.Text("1×",156,93,4.1f,gray);p.Text(b.SkillInfo,173,93,4.65f,paper);
        p.Box(156,99,113,.3f,dim);
        var parts=new List<int>(b.FullCost());
        int index=0;
        while(parts.Count>0){
            int id=parts[0],n=parts.RemoveAll(v=>v==id);
            int x=156+index%2*58,y=105+index/2*9;
            ItemIcon(p.G,p.S,id,x+4,y,8,Bag[id]>=n?255:145);
            p.Text(names[id],x+10,y,4.05f,Bag[id]>=n?paper:gray);
            p.Text(Bag[id]+"/"+n,x+54,y,4.15f,Bag[id]>=n?paper:Color.FromArgb(228,166,135),2);
            index++;
        }
        bool ready=Wins>=b.WinsNeeded&&Missing(b.FullCost())<0&&Crew.Count<6;
        p.Badge(51,150,44,10,Color.FromArgb(55,58,57),1);
        p.Text(recipe<36?"1 / 2     Next   ›":"‹   Prev     2 / 2",73,155,4.2f,paper,1);
        p.Text("Patrols   "+Wins+"/"+b.WinsNeeded,156,148,4.35f,Wins<b.WinsNeeded?Color.Wheat:gray);
        p.Badge(210,141,59,14,ready?paper:dim,1.8f);
        p.Text(ok+"   Craft",239,148,5,ready?ink:paper,1);
        if(note!="")p.Text(note,269,160,4.1f,paper,2);
        else p.Text(b.Signature!=0?b.Trait:"1×   Once per battle",140,155,4.05f,gray,2);
    }
}