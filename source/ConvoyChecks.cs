using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

sealed partial class World {
    internal void InspectLane(Patrol p,Action<string> log){
        int misses=0;
        var members=p.team.members;
        for(int x=p.west;x<=p.east;x++){
            p.position=x;PositionPatrol(p);
            foreach(var m in members)if(!Open(m.unit.X,m.unit.Y))misses++;
        }
        log(p.west+"-"+p.east+" y "+p.team.y+" blocked contacts "+misses);
        if(misses>0||p.east-p.west<60)throw new Exception("unsafe lane "+p.west+" "+p.east);
        p.position=(p.west+p.east)/2;p.eastbound=false;PositionPatrol(p);
        Look(p.team.x,p.team.y+36);
    }
    internal void TestRoll(Patrol p){
        int turns=0;bool direction=p.eastbound;
        for(int i=0;i<4200;i++){
            double old=p.position;Roam(.01);
            if(Math.Abs(old-p.position)>.221||p.position<p.west||p.position>p.east)throw new Exception("speed");
            if(p.eastbound!=direction){turns++;direction=p.eastbound;}
        }
        if(turns<2)throw new Exception("turns");
    }
}
static partial class WorkshopChecks {
    public static void ConvoyTest(){
        Directory.CreateDirectory("checks");
        var w=new World(42);
        string file="checks/convoy.txt";
        File.WriteAllText(file,"");
        Action<string> log=s=>File.AppendAllText(file,s+Environment.NewLine);
        foreach(string key in new[]{"carrier","hunter","reflector","jammer","leech"}){
            var s=w.Art[key];
            for(int r=0;r<4;r++)for(int f=0;f<8;f++){
                int count=0;
                for(int y=0;y<s.Height;y++)for(int x=0;x<s.Width;x++){
                    if(s.Pixels[(r*s.Height+y)*s.Cols*s.Width+f*s.Width+x]==0)continue;
                    count++;
                    Check(x>0&&y>0&&x<s.Width-1&&y<s.Height-1,key+" frame edge "+r+" "+f+" at "+x+","+y);
                }
                Check(count>40,"empty "+key);
            }
            log("PASS "+key+" 32 frames within bounds");
        }
        int k=0;
        foreach(var p in w.roaming.Where(a=>a.Freight)){
            w.InspectLane(p,log);
            Image(w,"field"+k++);
            w.TestRoll(p);
        }
        Check(k==4,"convoy count");log("PASS all four convoys slow and reverse");
        foreach(int zone in new[]{1,2}){
            w=new World(42);
            var p=w.roaming.First(a=>a.Freight&&a.team.x/5000==zone);
            w.InspectLane(p,log);
            w.PlaceHero(p.team.x,p.team.y+5);Tick(w,20);w.FieldKey(Keys.E);Tick(w,115);
            var b=w.Fight;
            Check(b!=null&&b.Kind=="carrier","board");
            Image(w,"ambush"+zone);
            b.Choose(2);
            int shots=0;
            for(int n=0;n<460&&b.Round==1;n++){
                w.Tick(.01,0,0,false);
                if(b.Phase==2&&b.Timer>=.43&&b.Timer<.44){
                    Image(w,"shot"+zone+"-"+shots);shots++;
                }
            }
            Check(shots==3&&b.Round==2,"three attack turns");
            log("PASS zone "+zone+" interact, guard, render all three attacks and resume control");
        }
    }
}
