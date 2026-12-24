using System;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

static partial class WorkshopChecks {
    static int Dist(int i,int j){return Math.Max(Math.Abs(i%7-j%7),Math.Abs(i/7-j/7));}
    static int Risk(Battle b,int cell){
        int value=0;
        foreach(var e in b.Enemies)if(e.Hp>0&&!e.Stun){
            if(e.Danger.Contains(cell))value+=e.Damage;
            if(e.Splash.Contains(cell))value+=3;
            if(e.Ranged&&b.Lock==cell)value+=2;
        }
        return value+(b.Ground[cell]==Battle.Fire?1:0);
    }
    static void Issue(Battle b){
        var aim=b.Enemies.Find(e=>e.Hp>0);
        if(aim==null){b.Choose(2);return;}
        int origin=b.Unit==null?b.P:b.Unit.Cell;
        if(!b.Moved){
            int move=origin,score=int.MinValue;
            for(int i=0;i<49;i++)if(i==origin||b.Step(i)){
                int d=Dist(i,aim.Cell);
                int s=-100*Risk(b,i)-d+(i==origin?1:0);
                if(b.Unit==null&&d<=3&&(i%7==aim.Cell%7||i/7==aim.Cell/7))s+=20;
                if(s>score){score=s;move=i;}
            }
            if(move!=origin){b.Choose(0);b.Choose(move);return;}
        }
        if(b.Unit==null){
            if(Risk(b,origin)>=b.Hp){b.Choose(2);return;}
            if(b.Hp<=5&&b.Potions>0){b.Choose(3);b.Choose(0);return;}
            if(b.Enabled(4)){b.Choose(4);return;}
            for(int mode=0;mode<=1;mode++){
                b.Choose(1);b.Choose(mode);b.Choose(b.Target);
                if(b.Phase!=0)return;
                b.Cancel();b.Cancel();
            }
        }else{
            if(Risk(b,origin)>=b.Unit.Hp){b.Choose(2);return;}
            b.Choose(1);
            if(b.Menu==Battle.Aim)foreach(var e in b.Enemies)if(e.Hp>0){
                b.Choose(e.Cell);if(b.Phase!=0)return;
            }
            b.Cancel();
        }
        b.Choose(2);
    }
    static void Duel(Battle b){
        var a=new Companion{Tool=0,Drive=1,Body=1,Serial=1,Active=true};
        var c=new Companion{Tool=0,Drive=1,Serial=2,Active=true};
        a.Hp=a.Max;c.Hp=c.Max;
        b.Deploy(new List<Companion>{a,c});
        var boss=b.Enemies[0];
        int second=0;
        for(int n=0;n<12000&&b.Phase!=3&&b.Round<=30;n++){
            if(boss.Second&&second==0)second=b.Round;
            if(b.Phase==0)Issue(b);
            b.Tick(.025);
        }
        string msg=boss.Name+"   phase II "+second+"   rounds "+b.Round+"   team "+b.Hp+"/"+a.Hp+"/"+c.Hp+"   enemy "+b.EnemyHp;
        File.AppendAllText("checks/duels.txt",msg+Environment.NewLine);
        Check(b.Win&&second>0,msg);
    }
    static void Systems(World w){
        File.WriteAllText("checks/duels.txt","");
        foreach(var g in w.missions){
            var b=new Battle(true,false,g);
            if(b.Enemies[0].Captain||g.Kind=="mother"||g.Kind=="atlasBot"||g.Kind=="shepherd"||g.Kind=="choir")Duel(b);
            if(g.Kind=="pitch"&&b.Enemies[1].Kind=="flare")Check(b.Enemies[1].Splash.Contains(b.P),"forecast oil and fire");
        }
        Check(w.lines.Count==4,"freight stops");
        for(int i=0;i<4;i++){
            var t=w.lines[i];
            Check(!w.Open(t.X,t.Y)&&w.Open(t.X,t.Y+12),"safe freight exit");
            w.PlaceHero(t.X,t.Y+12);Tick(w,130);if(i==0)Image(w,"wind-station");w.FieldKey(Keys.E);
            Check(w.Panel==8&&w.site==i,"freight puzzle "+i);
            if(i==0)Image(w,"wind-array");
            w.FieldKey(Keys.Enter);
            foreach(int j in new[]{0,i%2==0?5:2,i%2==0?8:7})w.FieldMouse(140+20*(j%3),63+20*(j/3),true);
            Check(w.Panel==0&&w.links==(2<<i)-1,"repaired");
            Check(w.PickupPose>=0&&w.Gains>0,"terminal reward animation");
            if(i%2==1){
                w.FieldKey(Keys.E);Check(w.hero.X==w.lines[i-1].X,"tram return");
            }
        }
        Check(w.SaveTrip("checks/tram.sav")&&World.ContinueTrip("checks/tram.sav").links==15,"tram restore");
        for(int t=6;t<=8;t++){
            var b=new Battle(true,false,16);
            var robot=new Companion{Active=true,Hp=4,Tool=t};
            b.Deploy(new List<Companion>{robot});b.Choose(2);b.Tick(.65);
            b.Choose(3);b.Choose(t==6?25:24);b.Tick(.39);
            Check(robot.Spent,"rig special");
            if(t==6){
                Check(b.Blocked[24]&&b.Blocked[26]&&b.Blocked[25],"wall span");
                for(int j=0;j<450&&b.Round<3;j++){if(b.Phase==0)b.Choose(2);b.Tick(.025);}
                Check(!b.Blocked[24],"wall expiry");
            }
            if(t==7)Check(b.Traps.Count==3,"skip occupied trap cells");
            if(t==8)Check(b.E==24&&b.Foe==6,"gravity centre");
        }
        var wall=new Battle(true,false,17,10);
        wall.Deploy(new List<Companion>{new Companion{Active=true,Hp=4,Tool=6}});
        wall.Choose(2);wall.Tick(.65);wall.Choose(3);wall.Choose(24);wall.Tick(.4);
        Check(!wall.Blocked[31]&&wall.Blocked[17]==false&&wall.Blocked[24],"wall avoids both factions");
        Check(wall.Lock<0,"shield interrupts laser");
        var empty=new Battle(true,false,17);
        empty.Deploy(new List<Companion>{new Companion{Active=true,Hp=4,Tool=0}});
        empty.Choose(2);empty.Tick(.65);empty.Choose(1);
        Check(empty.Target==25&&empty.Hint().Contains("Empty shot"),"aim empty warning");
        empty.Choose(25);empty.Tick(.75);
        Check(empty.Phase!=0&&empty.Foe==8,"miss still costs action");
        var tide=new Battle(true,false,17,-1,null,"brine");
        tide.Round=2;tide.Ground[30]=Battle.Fire;tide.Deploy(new List<Companion>());
        tide.Choose(1);tide.Choose(0);tide.Choose(17);
        for(int i=0;i<180&&tide.Round<3;i++)tide.Tick(.02);
        Check(tide.P==30&&tide.Hp<=10,"deliberate push into fire "+tide.P+" "+tide.Hp);
        var node=w.scenery.Find(t=>t.Art.Name=="mine");
        w.PlaceHero(node.X,node.Y);w.FieldKey(Keys.E);
        Check(!w.scenery.Contains(node),"mining");
        Visit(w);KeysIn(w,Keys.Enter,Keys.Enter);
        Check(!w.scenery.Contains(node),"two nights alone cannot farm");
        w.missions[0].cleared=true;w.FieldKey(Keys.Enter);
        Check(w.scenery.Contains(node),"patrol replenishes rested mine");
        File.WriteAllText("checks/systems.txt","PASS four freight terminals and save, danger forecast, wall expiry, traps, gravity, simulated battles via Choose and Tick");
    }
}