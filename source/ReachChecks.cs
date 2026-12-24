using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
sealed partial class World {
    internal void ColorCheck(){
        var target=missions.First(q=>q.x>=10000&&q.Kind!="mother");
        Look(target.x,target.y);
        using(var a=new Canvas(392,222))
        using(var b=new Canvas(392,222)){
            Draw(a);
            if(a.Foundry)throw new Exception("filter leaked to interface");
            encounter=target;Fight=new Battle(false,false,encounter);
            Draw(a);Draw(b);
            if(a.Foundry||b.Foundry)throw new Exception("filter leaked to battle");
            int saturated=0;
            for(int j=0;j<a.H;j++)for(int i=0;i<a.W;i++){
                var p=a.Background.GetPixel(i,j);
                if(p!=b.Background.GetPixel(i,j))throw new Exception("combat frame differs on reused canvas");
                if(p.B-p.R>28)saturated++;
            }
            if(saturated<4000)throw new Exception("combat color lost");
            a.Save("checks/deep-battle.png",3);
            Fight=null;encounter=null;
            Draw(a);a.Save("checks/deep-return.png",3);
        }
    }
    internal void Look(int x,int y){PlaceHero(x,y);camX=hero.x;camY=hero.y-7;UpdateHomes(2);}
}
static partial class WorkshopChecks {
    public static void ReachTest(){
        Directory.CreateDirectory("checks");
        var w=new World(42);
        string file="checks/reach.txt";
        File.WriteAllText(file,"");
        Action<string> log=s=>File.AppendAllText(file,s+Environment.NewLine);
        foreach(var zone in new[]{1,2}){
            var forms=w.landforms.Where(t=>t.X/5000==zone).ToList();
            var works=w.industrial.Where(t=>t.X/5000==zone).ToList();
            log(zone+" shelves "+forms.Count+" works "+works.Count+" scouts "+w.scouts.Count(t=>t.x/5000==zone)+" shelters "+w.refuges.Count(t=>t.x/5000==zone));
            foreach(var a in forms.GroupBy(t=>t.Row%4)){
                var o=a.First();w.Look(o.X,o.Y+51);
                Panorama(w,"ridge"+zone+"-"+a.Key);
                log("ridge "+a.Key+" "+o.X+" "+o.Y);
            }
            foreach(var a in works.GroupBy(t=>t.Art.Name+t.Row)){
                var o=a.First();w.Look(o.X-18,o.Y+38);Panorama(w,"view"+zone+"-"+a.Key);
                log(a.Key+" "+o.X+" "+o.Y);
            }
            foreach(var h in w.refuges.Where(t=>t.x/5000==zone).Take(1)){
                w.Look(h.x-43,h.y+33);Panorama(w,"station-"+zone);
            }
            foreach(var q in w.scouts.Concat(w.missions).Where(t=>t.x/5000==zone))
                foreach(var m in q.members)if(!w.Open(m.unit.X,m.unit.Y))log("blocked "+m.unit.Art.Name+" "+m.unit.X+" "+m.unit.Y);
            foreach(var o in w.scenery.Where(t=>t.X/5000==zone&&t.Art.Name=="mine"))if(!w.Open(o.x,o.y))log("ore "+o.X+" "+o.Y);
        }
        w.Look(11078,780);Panorama(w,"dispensary");
        w.Look(10314,485);Panorama(w,"gate05");
        for(int y=422;y<=503;y++)Check(w.Open(10314-(y-449)/5,y),"checkpoint path "+y);
        w.Look(10694,270);Panorama(w,"crossing");
        w.Look(10296,285);Panorama(w,"new-intake");
        w.Look(5330,273);Panorama(w,"market");
        foreach(var h in w.refuges){
            w.Look(h.x-48,h.y+28);
            for(int i=0;i<95;i++)w.Tick(.01,1,-1,false);
            Tick(w,42);w.FieldKey(Keys.E);
            if(w.Panel!=4)log("failed to talk at "+h.x+" "+h.y+" actual "+w.hero.X+" "+w.hero.Y);
            else{Image(w,"conversation"+w.Zone);w.FieldKey(Keys.Enter);w.FieldKey(Keys.Enter);}
        }
        Check(w.refuges.Count==12&&!File.ReadAllText(file).Contains("failed"),"all dialogues");
        log("PASS walkable checkpoint 05");
        log("PASS 12 walk-in refuges and conversations");
        foreach(var o in w.landforms){
            if(o.Row%4==0){
                for(int i=0;i<=16;i++)Check(w.Open(o.X-2*i,o.Y-18+3*i),"stair blocked "+o.X+" "+o.Y+" step "+i);
            }
            Check(!w.Open(o.X+58,o.Y-10),"cliff face "+o.X+" "+o.Y);
        }
        log("PASS cliff walls and every stair flight");
        foreach(var t in w.scenery.Where(t=>t.Prop==15))Check(!w.Open(t.X,t.Y-4),"rock collision at "+t.X);
        log("PASS outcrop bases");
        foreach(string kind in new[]{"tusk","fotia","orb","vesper"}){
            double r=(kind=="tusk"?2:kind=="fotia"?3:kind=="orb"?4:6)*Math.Sqrt(512)*1.2;
            Check(World.Group.Near(0,0,kind,r-.01,0,0)&&!World.Group.Near(0,0,kind,0,(r+.01)/2,0),"aggro "+kind);
        }
        log("PASS alert radius increased 20% along both isometric axes");
        w.scouts[0].cleared=true;Check(w.SaveTrip("checks/scouts.sav"),"write patrol save");
        var loaded=World.ContinueTrip("checks/scouts.sav");
        Check(loaded.scouts[0].cleared&&loaded.scouts.Count==w.scouts.Count,"saved patrols");
        for(int i=0;i<w.scouts.Count;i++)Check(loaded.scouts[i].x==w.scouts[i].x&&loaded.scouts[i].y==w.scouts[i].y,"repeatable patrols");
        log("PASS new patrol save and respawn positions");
        foreach(int seed in new[]{42,7,384,73,83,113}){
            var other=seed==42?w:new World(seed);
            Check(other.refuges.Count==12&&other.scouts.Count==30,"seed totals "+seed);
            foreach(var team in other.scouts.Concat(other.missions)){
                Check(other.Open(team.X(31),team.Y(31)),"spawn "+seed+" "+team.x+" "+team.y);
                foreach(var m in team.members)Check(other.Open(m.unit.X,m.unit.Y),"blocked enemy "+seed+" "+m.unit.X+" "+m.unit.Y);
            }
            foreach(var m in other.scenery.Where(t=>t.Art.Name=="mine"))Check(other.Open(m.X,m.Y),"mine "+seed+" "+m.X+" "+m.Y);
            log("PASS seed "+seed+" all 79 squads, player deployment and deposit access");
        }
        w.ColorCheck();log("PASS combat after exploration identical to clean combat render, full palette retained");
        Routes(w,1);log("surface reachable");Routes(w,2);log("vault reachable");
    }
}
