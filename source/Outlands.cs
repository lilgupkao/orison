using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;

sealed partial class World {
    internal sealed class Patrol {
        internal Group team;
        internal int west,east;
        internal double position,travel,turn;
        internal bool eastbound;
        internal bool Freight {get{return team.Kind=="carrier";}}
    }
    internal readonly List<Patrol> roaming=new List<Patrol>();
    internal Thing courier;
    internal Shelter annex;
    internal bool rescued;
    double requestUntil,stormClock,stormDelay,stormTime;
    Random winds;
    internal double Storm {get{return Zone!=1||Indoors!=null?0:Math.Max(0,Math.Min(1,Math.Min(stormTime,stormClock)/3));}}
    void LoadOutlands(){
        winds=new Random(tripSeed^17133);stormDelay=winds.Next(38,63);
        courier=Place("folk",5422,317,1);
        foreach(int z in new[]{1,2}){
            var hubs=new List<Point>();
            foreach(string line in File.ReadLines("art/expedition/"+regionsNew[z]+".txt")){
                var s=line.Split(' ');if(s[0]=="hub")hubs.Add(new Point(5000*z+int.Parse(s[1]),int.Parse(s[2])));
            }
            foreach(int id in new[]{z==1?1:7,15,22,26}){
                var hub=hubs[id];int x=hub.X,y=hub.Y;
                bool freight=id==1||id==7||id==22;
                // Find a continuous walkable lane just outside the settlement.
                int best=0,l=0,r=0,cy=0;
                for(int dy=60;dy<=150;dy+=8){
                    int start=x-158;
                    for(int v=start;v<=x+158;v++){
                        if(v<x+158&&Open(v,y+dy)&&Open(v,y+dy+8)&&Open(v,y+dy-8)&&
                            !camps.Exists(t=>Math.Abs(v-t.X)<40&&Math.Abs(y+dy-t.Y)<40))continue;
                        if(v-start>best){best=v-start;l=start;r=v-1;cy=y+dy;}
                        start=v+1;
                    }
                }
                if(best<74)continue;
                var patrol=new Patrol{team=new Group{x=(l+r)/2,y=cy,f=-1,v=-1},west=l+32,east=r-32,eastbound=winds.Next(2)==1};
                patrol.position=winds.Next(patrol.west,patrol.east);
                AddMember(patrol.team,freight?"carrier":"goliath",17);
                if(freight){AddMember(patrol.team,z==1?"hunter":"leech",21);AddMember(patrol.team,z==1?"reflector":"jammer",27);}
                roaming.Add(patrol);PositionPatrol(patrol);
            }
        }
    }
    // Keep the original lane and save index, then fit the entire footprint of
    // the three units to the final terrain, including the outer sentries.
    void FitFreightLanes(){
        foreach(var p in roaming){
            if(!p.Freight)continue;
            var g=p.team;
            int start=p.west,best=0;
            int left=p.west,right=p.east;
            for(int x=p.west;x<=p.east;x++){
                bool clear=Open(x,g.Y(Battle.Start));
                foreach(var m in g.members){
                    int u=x+Battle.X(m.cell)-Battle.CX,v=g.Y(m.cell);
                    int span=m.unit==g.walker?16:6;
                    if(!Open(u,v)||!Open(u-span,v)||!Open(u+span,v)||
                       camps.Exists(t=>Math.Abs(t.X-u)<span+27&&Math.Abs(t.Y-v)<17)){
                        clear=false;break;
                    }
                }
                if(!clear)start=x+1;
                else if(x-start>best){best=x-start;left=start;right=x;}
            }
            p.west=left;p.east=right;
            p.position=Math.Max(left,Math.Min(right,p.position));
            PositionPatrol(p);
        }
    }
    void PositionPatrol(Patrol p){
        var g=p.team;g.x=(int)Math.Round(p.position);
        foreach(var m in g.members){
            var unit=m.unit;
            unit.x=g.X(m.cell);unit.y=g.Y(m.cell);
            if(!p.Freight){
                unit.Left=p.eastbound;unit.Row=1;unit.Frame=(int)(clock*7)%8;continue;
            }
            // A brief halt gives the front scout, hauler and rear guard distinct turn beats.
            bool lead=m.cell==(p.eastbound?27:21);
            unit.Left=p.turn>(lead?.38:m.cell==17?.27:.15)?!p.eastbound:p.eastbound;
            bool hover=unit.Art.Name=="jammer";
            int stride=unit.Art.Name=="carrier"?8:unit.Art.Name=="reflector"?9:12;
            unit.Row=p.turn>0?0:1;
            unit.Frame=((int)(hover?clock*9:p.turn>0?clock*6:p.travel*8/stride)+m.cell)%8;
        }
    }
    void BeginPatrol(Patrol p){
        var g=p.team;
        for(int i=0;i<49;i++)g.blocked[i]=!Open(g.X(i),g.Y(i));
        encounter=g;Leaving=false;Curtain=.001;Sound.Play("alert");
    }
    void Roam(double dt){
        if(Zone==0||Switching||Cutting||Indoors!=null)return;
        if(Zone==1){
            if(stormTime>0){stormTime=Math.Max(0,stormTime-dt);stormClock+=dt;}
            else if((stormDelay-=dt)<=0){stormClock=0;stormTime=winds.Next(14,24);stormDelay=winds.Next(60,111);Notice("Sand front   /   Stay close to the road");}
        }
        foreach(var p in roaming){
            var g=p.team;
            if(g.cleared||g.x/5000!=Zone)continue;
            if(g.respawnAt>0){
                if(clock<g.respawnAt)continue;
                foreach(var m in g.members)scenery.Add(m.unit);
                g.respawnAt=0;g.waitForExit=true;
            }
            if(p.turn>0)p.turn=Math.Max(0,p.turn-dt);
            else{
                double before=p.position;
                double distance=Math.Min(before-p.west,p.east-before);
                double speed=p.Freight?22*Math.Sqrt(Math.Min(1,(distance+1)/8)):13;
                p.position+=dt*(p.eastbound?speed:-speed);
                if(p.position<=p.west||p.position>=p.east){
                    p.position=Math.Max(p.west,Math.Min(p.east,p.position));p.eastbound=!p.eastbound;
                    if(p.Freight)p.turn=.52;
                }
                p.travel+=Math.Abs(p.position-before);
            }
            PositionPatrol(p);
            if(!g.Nearby(hero.x,hero.y)){g.waitForExit=false;continue;}
            if(!g.waitForExit&&!p.Freight&&!AtFire&&NearStation()==null){BeginPatrol(p);return;}
        }
    }
    Thing Opportunity(){
        if(Zone==0||AtFire)return null;
        if(Length(hero.x-courier.x,(hero.y-courier.y)*1.25)<22)return courier;
        if(annex!=null&&annex==Indoors&&Length(hero.x-annex.x,hero.y-annex.y)<22)return annex.resident;
        if(NearStation()!=null)return null;
        foreach(var p in roaming)if(p.Freight&&!p.team.cleared&&p.team.respawnAt<=0&&p.team.Nearby(hero.x,hero.y))return p.team.walker;
        return null;
    }
    void RevealLab(){
        if(annex!=null)return;
        // Concealed service bay on the west side of the Underworks receiving platform.
        var h=new Shelter{x=10178,y=267,kind=3};
        scenery.RemoveAll(o=>o.Art.Name=="scrap"&&Math.Abs(o.X-h.x)<87&&Math.Abs(o.Y-h.y)<62);
        foreach(var mine in mines)if(Math.Abs(mine.X-h.x)<72&&Math.Abs(mine.Y-h.y)<44){
            mine.x=h.x+23;mine.y=h.y+63;
        }
        annex=h;h.room=Place("rooms",h.x,h.y,3);h.roof=Place("shell",h.x,h.y,3);
        h.resident=Place("folk",h.x-8,h.y-5,6);h.resident.Fade=0;
        safehouses.Add(h);UpdateHomes(1);
    }
    bool EventAction(Thing o){
        if(o==courier){
            if(rescued){Notice("Nim   /   My lab is west of the Underworks lift.");return true;}
            if(requestUntil<=clock||Bag[26]<1){
                Notice(Bag[26]<1?"Nim   /   My coolant ran dry. Bring one pure water.":"Nim   /   Spare one pure water? Interact again to give it.");
                requestUntil=clock+6;return true;
            }
            Bag[26]--;rescued=true;RevealLab();Notice("Nim   /   Lab unlocked west of the Underworks lift.");return true;
        }
        if(annex!=null&&o==annex.resident){
            if(labPlan)Notice("Echo   /   Stride and jam protection in one CPU.");
            else{labPlan=true;Bag[16]++;Acquired(16,o);Notice("Echo CPU schematic  +  memory chip   /   Camp > Crew > Refit");Sound.Play("pickup");}
            return true;
        }
        foreach(var p in roaming)if(o==p.team.walker){BeginPatrol(p);return true;}
        return false;
    }
    void OutlandHUD(Battle.PenSet p,int w,int h,float s,string use){
        if(Panel!=0||Zone==0)return;
        if(Storm>0){
            using(var path=new GraphicsPath()){
                path.AddEllipse(-w*.25f,-h*.25f,w*1.5f,h*1.5f);
                using(var sand=new PathGradientBrush(path)){
                    sand.CenterColor=Color.Transparent;
                    sand.SurroundColors=new[]{Color.FromArgb((int)(244*Storm),195,146,93)};
                    sand.Blend=new Blend{Positions=new[]{0f,.39f,.81f,1f},Factors=new[]{0f,.08f,.92f,1f}};
                    p.G.FillRectangle(sand,0,0,w,h);
                }
            }
        }
        string msg="";
        var o=Opportunity();
        if(o==courier)msg="NIM   /   Stranded courier";
        else if(annex!=null&&o==annex.resident)msg=labPlan?"ECHO   /   Lab engineer":"ECHO   /   Recover schematic";
        else if(o!=null)msg=use+"   /   Ambush convoy";
        else if(Storm>0)msg="SANDSTORM    "+(int)Math.Ceiling(stormTime)+" s";
        if(msg=="")return;
        p.Badge(w/s/2-44,7,88,11,Color.FromArgb(205,18,17,22),1);
        p.Text(msg,w/s/2,12.5f,4.3f,Color.FloralWhite,1);
    }
    void WriteEvents(BinaryWriter w){
        w.Write(rescued);w.Write(roaming.Count);
        foreach(var p in roaming){w.Write(p.team.cleared);w.Write(Math.Max(0,p.team.respawnAt-clock));w.Write(p.position);w.Write(p.eastbound);}
        w.Write(scouts.Count);
        foreach(var squad in scouts){w.Write(squad.cleared);w.Write(Math.Max(0,squad.respawnAt-clock));}
    }
    void ReadEvents(BinaryReader r){
        if(r.BaseStream.Position==r.BaseStream.Length)return;
        rescued=r.ReadBoolean();if(rescued)RevealLab();
        int count=ReadBound(r,8);
        for(int i=0;i<count;i++){
            bool dead=r.ReadBoolean();double delay=r.ReadDouble(),x=r.ReadDouble();bool east=r.ReadBoolean();
            if(i>=roaming.Count)continue;
            var p=roaming[i];var g=p.team;g.cleared=dead;g.respawnAt=delay;g.waitForExit=true;
            p.position=Math.Max(p.west,Math.Min(p.east,x));p.eastbound=east;PositionPatrol(p);
            if(dead||delay>0)foreach(var m in g.members)scenery.Remove(m.unit);
        }
        if(r.BaseStream.Position==r.BaseStream.Length)return;
        int total=ReadBound(r,64);
        for(int i=0;i<total;i++){
            bool won=r.ReadBoolean();double delay=r.ReadDouble();
            if(i>=scouts.Count)continue;
            var team=scouts[i];team.cleared=won;team.respawnAt=delay;team.waitForExit=true;
            foreach(var m in team.members){
                if(won){m.unit.Row=3;m.unit.Frame=7;}
                if(delay>0)scenery.Remove(m.unit);
            }
        }
    }
}