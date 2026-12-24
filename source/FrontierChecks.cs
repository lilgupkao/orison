using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

static class FrontierChecks {
    static void Assert(bool valid,string test){if(!valid)throw new Exception("Frontier: "+test);}
    static void Wait(World w,int ticks,int dx=0,int dy=0){
        for(int i=0;i<ticks;i++)w.Tick(.01,dx,dy,false);
    }
    static void Snapshot(World w,string name,int scale){
        int width=960,height=540;
        using(var c=new Canvas((width-1)/scale+3,(height-1)/scale+3))
        using(var image=new Bitmap(width,height,System.Drawing.Imaging.PixelFormat.Format32bppRgb))
        using(var g=Graphics.FromImage(image)){
            w.Draw(c);
            c.Present(g,scale,width,height,true);
            w.Overlay(g,width,height,c,scale);
            image.Save("checks/"+name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static void Look(World w,int x,int y,string name,int scale=2){
        w.PlaceHero(x,y);Wait(w,100);Snapshot(w,name,scale);
    }
    static void Characters(World w){
        using(var view=new Canvas(152,62))
        using(var shot=new Bitmap(1216,496))
        using(var g=Graphics.FromImage(shot)){
            view.Ground(w.Art["country"],0,0);
            using(var bg=Graphics.FromImage(view.Background))bg.Clear(Color.FromArgb(144,154,147));
            int x=18;
            foreach(string name in new[]{"reaver","tusk"}){
                for(int pose=0;pose<2;pose++){
                    view.Draw(w.Art["bird"],x,45);
                    view.Draw(w.Art[name],x,45,pose==0?0:4,pose*2);
                    x+=38;
                }
            }
            view.Present(g,8,1216,496,true);
            shot.Save("checks/reaver-briar.png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    public static void Run(){
        var w=new World(42);
        Characters(w);
        Assert(w.Homes.Count==11&&w.People.FindAll(t=>t.X<5000).Count==12&&w.refuges.Count==12&&w.People.Count==24,"residents");
        var kinds=new HashSet<string>();
        var records=new List<string>();
        foreach(var group in w.Groups){
            group.cleared=true;
            if(group.walker==null||group.Kind=="fotia")continue;
            kinds.Add(group.Kind);
            records.Add(group.Kind+" "+group.x+" "+group.y);
            Assert(w.Open(group.walker.x,group.walker.y),"patrol position");
        }
        File.WriteAllLines("checks/patrols.txt",records);
        Assert(kinds.Count==7,"all seven enemies");
        w.Survey(416,299,320,180);
        Assert(w.Known(576,396)&&!w.Known(838,361)&&!w.Known(740,394),"only visible ground");
        w.FieldKey(Keys.M);Snapshot(w,"atlas",3);
        w.ScaleMap(1,140,80);double before=w.MapX;
        w.MapMouse(103,72,true);w.MapMouse(84,88,false);w.DraggingMap=false;
        Assert(w.MapX>before&&w.MapZoom>1,"map drag");
        w.ScaleMap(-1);w.FieldKey(Keys.M);
        Assert(!w.Known(838,361),"drag cannot uncover");
        for(int i=0;i<=256;i+=4)w.Survey(416+i,299-Math.Min(i/2,64),320,180);
        Assert(w.Known(838,361)&&w.Known(576,396)&&!w.Known(1250,394),"discovery accumulates");
        w.SaveJournal("checks/journal-test.dat");
        var restore=new World(42);
        restore.ReadJournal("checks/journal-test.dat");
        Assert(restore.Known(838,361)&&restore.Known(576,396)&&!restore.Known(1250,394),"journal load");
        w.MapZoom=4;
        var pad=new Controller();
        Action<PadKey,double> input=(key,dx)=>pad.Update(PadState.Read(PadType.Xbox,0,dx,0,-1,key),null,.05,true,w);
        input(0,0);input(PadKey.Previous,0);input(PadKey.Next,0);input(0,0);input(PadKey.Next,0);
        before=w.MapX;input(0,1);
        Assert(w.Panel==3&&w.MapZoom>1&&w.MapX>before,"pad pan");
        input(PadKey.Confirm,0);Assert(w.MapX<before+.01,"center");
        w.Input=PadType.Xbox;Snapshot(w,"atlas-zoom",3);
        input(PadKey.Drop,0);input(0,0);input(PadKey.Drop,0);input(PadKey.Back,0);
        Assert(w.Panel==0&&Math.Abs(w.MapZoom-4)<.001,"zoom out");
        w.Input=PadType.None;
        Look(w,2740,273,"orison");
        Look(w,1494,455,"cistern");
        Look(w,1608,731,"courier");
        Look(w,456,-255,"arches");
        w.PlaceHero(-853,201);
        for(int i=0;i<665;i++){
            w.Tick(.01,1,1,false);
            if(i%8==0)w.Survey(w.hero.X-160,w.hero.Y-97,320,180);
        }
        Assert(Math.Abs(w.hero.X+587)<3&&Math.Abs(w.hero.Y-334)<3,"main pier");
        Wait(w,100);
        w.MapZoom=4.9;w.FieldKey(Keys.M);Snapshot(w,"harbor-chart",3);w.FieldKey(Keys.M);
        Wait(w,485,-1,1);
        Assert(Math.Abs(w.hero.X+781)<4&&Math.Abs(w.hero.Y-431)<4,"south branch");
        Assert(!w.Open(-721,342),"boat is off deck");
        w.PlaceHero(-853,201);Wait(w,456,1,-1);
        Assert(Math.Abs(w.hero.X+671)<4&&Math.Abs(w.hero.Y-110)<4,"north branch");
        Look(w,-853,201,"rails",3);
        Look(w,-678,288,"pier");
        Look(w,-593,335,"junction",3);
        Look(w,-600,-413,"foundry");
        Look(w,800,400,"outside",3);
        for(int i=0;i<w.Homes.Count;i++){
            var h=w.Homes[i];
            w.PlaceHero(h.x-46,h.y+13);Wait(w,60);
            Assert(h.roof.Depth<w.hero.Y&&h.opacity==256,"front wall "+i);
            if(i==0)Snapshot(w,"wall-edge",4);
            w.PlaceHero(h.x+48,h.y+22);Wait(w,35);
            Assert(h.roof.Depth<w.hero.Y&&h.opacity==256,"east wall "+i);
            w.PlaceHero(h.x-48,h.y+28);Wait(w,90);
            Assert(w.Indoors==null&&h.opacity==256,"closed "+i);
            Assert(h.roof.Depth<w.hero.Y,"facade behind player "+i);
            if(i==0)Snapshot(w,"doorway",4);
            Wait(w,67,1,-1);
            Assert(h.light>0&&h.light<1,"soft entry "+i);
            if(i==0)Snapshot(w,"entering",4);
            Wait(w,44,1,-1);Wait(w,60);
            Assert(h.light==1,"interior lighting "+i);
            Assert(w.Indoors==h&&h.opacity==0&&Math.Abs(w.hero.x-h.x)<7,"enter "+i+" @ "+w.hero.X+","+w.hero.Y);
            Assert(!w.Open(h.x+38,h.y+19)&&!w.Open(h.x+28,h.y-14),"walls "+i);
            if(i==0||i==3||i==6)Snapshot(w,"inside-"+i,4);
            int bottles=w.Bag[6];
            w.FieldKey(Keys.E);Assert(w.Panel==4,"talk "+i);
            if(i==0)Snapshot(w,"talk",4);
            w.FieldKey(Keys.Enter);w.FieldKey(Keys.Enter);
            Assert(w.Panel==0&&w.Bag[6]==bottles+1,"gift "+i);
            Wait(w,112,-1,1);Wait(w,30);
            Assert(h.light==0&&h.roof.Depth<w.hero.Y,"exit depth "+i);
            Assert(w.Indoors==null&&h.opacity==256,"exit "+i);
        }
        foreach(var kind in kinds){
            var t=new World(42);
            var group=t.Groups.Find(q=>q.Kind==kind);
            t.PlaceHero(group.walker.x,group.walker.y);Wait(t,120);
            var b=t.Fight;Assert(b!=null&&b.Kind==kind,"trigger "+kind);
            using(var c=new Canvas(322,182))
            using(var image=new Bitmap(960,540))
            using(var g=Graphics.FromImage(image)){
                t.Draw(c);b.Present(c,g,3,960,540,t.Art["commands"],t.Art["kit"]);
                image.Save("checks/battle-"+kind+".png",System.Drawing.Imaging.ImageFormat.Png);
            }
            for(int k=0;k<3;k++){b.Choose(2);Wait(t,450);}
            Assert(b.Round==4&&b.Hp==12,"guard "+kind);
            foreach(var enemy in b.Enemies)enemy.Hp=0;
            b.Foe=1;b.Archer=0;b.Focus=2;b.E=24;b.Choose(4);Wait(t,375);
            Assert(b.Win&&t.Fight==null,"victory "+kind);
        }
        File.WriteAllText("checks/frontier.txt","PASS journal discovery, hidden terrain, save and restore, map mouse drag, zoom, simulated pad navigation and centering. Main pier and both branches. 11 doors, facade depth, gradual lighting, walls, occupants and gifts. "+records.Count+" new patrols. 7 enemy types triggered, defended and defeated.");
    }
}