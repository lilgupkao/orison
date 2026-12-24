using System;
using System.IO;
using System.Diagnostics;
static class Checks {
    static void Assert(bool pass,string msg){if(!pass)throw new Exception(msg);}
    static void Move(World w,int n,int dx,int dy){
        for(int i=0;i<n;i++)w.Tick(.01,dx,dy,false);
    }
    public static void Run(World w){
        Directory.CreateDirectory("checks");
        using(Canvas c=new Canvas(322,182)){
            Assert(w.Open(576,396),"blocked start");
            w.Draw(c);c.Save("checks/start.png",4);
            WorkshopChecks.Expedition();WorkshopChecks.Run();
            FrontierChecks.Run();
            TestCamera();
            TestBattle();
            TestEscape();
            FieldChecks.Run();
            MenuChecks.Run();
            ControllerChecks.Run(Preview);
            Move(w,85,-1,0);
            Assert(w.hero.X<540,"movement");
            w.Draw(c);c.Save("checks/flight.png",3);
            bool crane=false;
            foreach(var o in w.wildlife)if(o.Height>0)crane=true;
            Assert(crane,"crane did not fly");
            Move(w,250,-1,0);
            Assert(w.Open(w.hero.x,w.hero.y),"entered water");
            w.hero.x=352;w.hero.y=439;Move(w,100,0,0);
            w.Draw(c);c.Save("checks/bridge.png",3);
            Assert(w.Open(352,439),"bridge");
            for(int k=-62;k<=62;k++)Assert(w.Open(352+k,439-k*.5),"blocked bridge at "+k);
            w.hero.x=292;w.hero.y=469;Move(w,300,1,-1);
            Assert(w.hero.X>=410 && w.hero.Y<=410,"diagonal crossing");
            Assert(!w.Open(415,323),"pond is walkable");
            w.hero.x=675;w.hero.y=346;Move(w,90,0,0);
            w.Draw(c);c.Save("checks/gate.png",3);
            // Isolate wildlife movement inside the expanded Vesper alert area.
            w.Groups[0].cleared=true;
            Thing hare=w.wildlife.Find(o=>o.Art.Name=="hare");
            hare.x=647;hare.y=444;hare.Flight=0;
            w.hero.x=623;w.hero.y=444;
            Move(w,45,0,0);
            Assert(hare.x>652 && w.Open(hare.x,hare.y),"hare escape");
            Assert(w.Art["trees"].Pixels.Length>0,"tree loading");
            TestReload(w);
            using(var form=new Game(w))
            using(var frame=new System.Drawing.Bitmap(form.Width,form.Height)){
                form.DrawToBitmap(frame,new System.Drawing.Rectangle(0,0,form.Width,form.Height));
                Assert(frame.GetPixel(form.Width/2,form.Height/2).G>0,"window drawing");
            }
            var sw=Stopwatch.StartNew();
            for(int i=0;i<240;i++) {Move(w,2,0,1);w.Draw(c);}
            File.WriteAllText("checks/result.txt","Passed. 240 simulation and render cycles in "+sw.ElapsedMilliseconds+" ms.");
        }
    }
    static void Preview(World w,Canvas c,string name){
        w.Draw(c);
        using(var frame=new System.Drawing.Bitmap(1280,720))
        using(var g=System.Drawing.Graphics.FromImage(frame)){
            w.Fight.Present(c,g,4,1280,720,w.Art["commands"],w.Art["kit"]);
            frame.Save("checks/"+name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static void TestBattle(){
        var w=new World();
        using(var c=new Canvas(322,182)){
            foreach(var group in w.Groups)group.cleared=true;w.PlaceHero(541,598);Move(w,90,0,0);
            w.Draw(c);c.Save("checks/relief.png",4);
            Assert(!w.Open(650,592),"waterfall cliff face is solid");
            w.PlaceHero(650,592);
            Assert(w.Open(w.hero.x,w.hero.y),"cliff placement");
            w.PlaceHero(650,554);Move(w,130,0,1);
            Assert(w.hero.Y<588&&w.Open(w.hero.x,w.hero.y),"walked off cliff");
            Move(w,56,0,-1);Move(w,35,-1,0);Move(w,70,0,0);
            Assert(w.Fight==null&&w.Open(w.hero.x,w.hero.y),"invalid preview ground");
            w.Draw(c);c.Save("checks/falls.png",4);
            w.PlaceHero(812,465);Move(w,90,0,0);
            w.Draw(c);c.Save("checks/ridge.png",4);
            w=new World(42);w.PlaceHero(576,396);Move(w,145,0,1);
            Assert(w.Fight==null,"early trigger");
            w.Draw(c);c.Save("checks/approach.png",4);
            Move(w,170,0,1);
            var b=w.Fight;
            for(int i=0;i<49;i++)Assert(w.Open(Battle.X(i),Battle.Y(i)),"blocked grid "+i);
            Assert(b!=null,"melee approach failed at "+w.hero.X+","+w.hero.Y);
            Preview(w,c,"combat");
            b.Mouse(292,65,true);
            Assert(b.Menu==Battle.Techniques&&b.Spear,"attack menu");
            Preview(w,c,"attacks");
            b.Mouse(265,85,true);
            Preview(w,c,"thrust");
            b.Key(System.Windows.Forms.Keys.Right);
            b.Key(System.Windows.Forms.Keys.Enter);
            Assert(b.Phase==0&&b.Foe==8,"wrong direction blocked");
            b.Mouse(141,87,true);
            Move(w,34,0,0);Preview(w,c,"spear-strike");Move(w,182,0,0);
            Assert(b.Hp==8&&b.Foe==6&&b.Archer==2,"thrust");
            b.Choose(0);b.Target=23;
            Preview(w,c,"move");
            b.Choose(-1);b.Choose(b.P);b.Choose(b.E);b.Cancel();
            Assert(b.Menu==Battle.Main&&b.Round==2&&!b.Moved,"invalid and cancelled move free");
            b.Choose(0);b.Mouse(125+Battle.X(23)-Battle.CX,95+Battle.Y(23)-Battle.CY,true);Move(w,40,0,0);
            Assert(b.P==23&&b.Moved&&!b.Step(22),"single step");
            b.Choose(1);b.Choose(1);Preview(w,c,"sweep");
            b.Key(System.Windows.Forms.Keys.Enter);Move(w,170,0,0);Preview(w,c,"laser");Move(w,80,0,0);
            Assert(b.Hp==8&&b.Foe==5,"dodge and sweep");
            b.Choose(3);Preview(w,c,"pack");b.Choose(0);Move(w,250,0,0);
            Assert(b.Potions==1&&b.Hp==9,"potion");
            Preview(w,c,"ring");
            b.Choose(2);Move(w,250,0,0);
            Assert(b.Hp==9&&b.Focus==2,"guard");
            b.Cursor=4;Preview(w,c,"special");b.Choose(4);Move(w,250,0,0);
            Assert(b.Foe==1&&b.Hp==6,"special");
            b.Choose(1);b.Choose(1);b.Key(System.Windows.Forms.Keys.Enter);
            Move(w,250,0,0);Assert(!b.Win&&b.Archer==2&&b.Foe==0&&b.Hp==4,"archer turn after Fotia");
            b.Choose(0);b.Choose(16);Move(w,40,0,0);b.Choose(2);Move(w,170,0,0);
            b.Choose(4);Move(w,100,0,0);Assert(b.Win,"victory");
            Preview(w,c,"win");
            b.Key(System.Windows.Forms.Keys.Enter);b.Mouse(160,90,true);
            Move(w,160,0,0);Assert(w.Fight==b&&!w.Switching,"two second victory");
            Move(w,6,0,0);Assert(w.Leaving&&w.Switching,"automatic exit");
            Move(w,80,0,0);
            Assert(w.Fight==null&&w.Groups[0].cleared&&w.scenery.FindAll(o=>o.Art.Name=="parts"&&o.Wait>0).Count==2&&!w.scenery.Exists(o=>o.Art.Name=="items"&&o.Frame==12),"victory loot");
            TestGear();
            w.Fight=b=new Battle(true,false);
            b.Choose(0);b.Choose(38);Move(w,40,0,0);
            b.Choose(2);Move(w,160,0,0);
            Assert(b.Intent=="Advance","trap opportunity");
            b.Mouse(290,90,true);b.Mouse(289,72,true);
            Assert(b.Menu==Battle.PlaceTrap,"trap targeting");
            b.Choose(b.P);b.Choose(b.E);b.Choose(0);
            Assert(b.Snares==2,"invalid trap rejected");
            Preview(w,c,"trap");
            b.Mouse(125,95,true);
            Assert(b.Traps.Contains(24)&&b.Snares==1,"trap placed");
            Move(w,85,0,0);Preview(w,c,"advance");
            Assert(b.Foe==8,"early trap");
            Move(w,35,0,0);Preview(w,c,"trigger");
            Assert(b.Foe==5&&b.Traps.Count==0,"trap trigger");
            Move(w,90,0,0);Assert(b.Foe==5,"single trap hit");
            b=new Battle(true,false);
            b.Choose(0);b.Choose(30);b.Tick(.4);
            b.Choose(2);b.Tick(.7);b.Tick(.9);
            Assert(b.Intent=="Advance","advance from offset");
            b.Choose(3);b.Choose(1);b.Choose(b.Danger[0]);b.Foe=3;
            b.Tick(.7);b.Tick(.9);Assert(b.Win&&b.Foe==0,"trap victory");
        }
    }
    static void TestEscape(){
        foreach(var solo in new[]{new Battle(true,false),new Battle(true,false,-1,10)}){
            Assert(solo.EscapeHp==(solo.Foe>0?4:2),"solo escape limit");
            if(solo.Foe>0)solo.Foe=5;else solo.Archer=3;
            solo.Key(System.Windows.Forms.Keys.D6);
            Assert(!solo.CanEscape&&solo.Menu==Battle.Main,"solo above limit");
            if(solo.Foe>0)solo.Foe--;else solo.Archer--;
            solo.Key(System.Windows.Forms.Keys.D6);
            Assert(solo.Menu==Battle.ConfirmEscape,"solo at limit");
        }
        var w=new World(42);
        var group=w.Groups[0];
        w.PlaceHero(576,460);Move(w,120,0,0);
        var b=w.Fight;
        using(var c=new Canvas(322,182)){
            b.Mouse(290,117,true);
            Assert(b.Cursor==5&&b.Menu==Battle.Main&&!b.CanEscape,"locked escape");
            Preview(w,c,"escape-locked");
            b.Foe=5;b.Archer=2;b.Choose(5);
            Assert(!b.CanEscape&&b.Menu==Battle.Main,"one above combined threshold");
            b.Choose(0);b.Choose(23);Move(w,40,0,0);
            b.Foe=4;b.Mouse(290,117,true);
            Assert(b.EnemyHp==6&&b.Menu==Battle.ConfirmEscape,"exact combined threshold");
            b.Choose(1);Assert(!b.Done&&b.Menu==Battle.Main,"stay");
            Preview(w,c,"escape-ready");
            b.Choose(5);b.Mouse(264,84,false);
            Preview(w,c,"escape-confirm");b.Mouse(264,84,true);
            Assert(b.Escaped&&b.Done&&!b.Win,"escape confirmed");
        }
        double start=w.Time;
        Move(w,90,0,0);
        Assert(w.Fight==null&&w.hero.X==group.X(23)&&w.hero.Y==group.Y(23),"stay on last tile");
        Assert(!group.cleared&&!w.scenery.Contains(group.archer)&&!w.scenery.Contains(group.walker),"group removed");
        Assert(w.Bag[12]==0&&!w.scenery.Exists(o=>o.Art.Name=="items"),"no escape rewards");
        for(int id=13;id<22;id++)Assert(w.Bag[id]==0,"no escape parts");
        Assert(group.respawnAt-start>=300&&group.respawnAt-start<601,"respawn delay");
        w.Tick(group.respawnAt-w.Time-.05,0,0,false);
        Assert(!w.scenery.Contains(group.walker)&&!w.Switching,"before respawn");
        Move(w,10,0,0);
        Assert(w.scenery.Contains(group.walker)&&w.scenery.Contains(group.archer)&&!w.Switching,"safe respawn");
        w.PlaceHero(576,396);Move(w,2,0,0);
        w.PlaceHero(576,460);Move(w,120,0,0);
        Assert(w.Fight!=null&&w.Fight.EnemyHp==12,"restored group");
    }
    static void TestGear(){
        var w=new World();
        w.PlaceHero(576,396);Move(w,345,0,1);
        var b=w.Fight;
        Assert(b!=null&&b.Spear&&b.Intent=="Pierce","spear equipped");
        b.Mouse(292,90,true);b.Mouse(264,99,true);Move(w,250,0,0);
        Assert(!b.Spear&&b.Hp==8,"axe equipped");
        b.Key(System.Windows.Forms.Keys.D4);b.Key(System.Windows.Forms.Keys.D4);Move(w,250,0,0);
        Assert(b.Armor&&b.Hp==5&&b.Power==2,"vest tradeoff");
        b.Choose(5);
        Assert(b.Menu==Battle.Main&&!b.Enabled(5),"cannot escape at full enemy health");
        b.Choose(1);b.Choose(1);b.Key(System.Windows.Forms.Keys.Enter);Move(w,250,0,0);
        Assert(b.Foe==7,"axe throw");
        b.Choose(1);b.Choose(1);b.Key(System.Windows.Forms.Keys.Enter);Move(w,270,0,0);
        Assert(b.Phase==3&&!b.Win&&b.Hp==0,"defeat");
        using(var c=new Canvas(322,182))Preview(w,c,"lose");
        Move(w,145,0,0);Assert(!w.Switching&&w.Fight==b,"two second defeat");
        Move(w,100,0,0);
        Assert(w.Fight==null&&w.hero.Y==396,"automatic recovery");
        Move(w,320,0,1);
        Assert(w.Fight!=null&&!w.Fight.Spear&&w.Fight.Armor&&w.Fight.Hp==12,"gear after defeat");
        Assert(!Battle.InRange(700,524,"melee")&&Battle.InRange(700,524,"archer"),"different detection radii");
        b=new Battle(false,false);
        b.Choose(0);b.Choose(38);b.Tick(.4);b.Choose(2);b.Tick(.7);b.Tick(.9);
        Assert(b.Intent=="Advance","advance preview");
        b.Choose(2);b.Tick(.7);b.Tick(.9);
        Assert(b.E==24,"advance");
    }
    static void TestPresentation(Canvas c,int scale){
        const int width=955,height=531;
        using(var slow=new System.Drawing.Bitmap(width,height,System.Drawing.Imaging.PixelFormat.Format32bppRgb))
        using(var fast=new System.Drawing.Bitmap(width,height,System.Drawing.Imaging.PixelFormat.Format32bppRgb)){
            using(var g=System.Drawing.Graphics.FromImage(slow))c.Present(g,scale,width,height);
            using(var g=System.Drawing.Graphics.FromImage(fast))c.Present(g,scale,width,height,true);
            int maxError=0;
            for(int y=0;y<height;y++)for(int x=0;x<width;x++){
                var a=slow.GetPixel(x,y);var b=fast.GetPixel(x,y);
                maxError=Math.Max(maxError,Math.Max(Math.Abs(a.R-b.R),Math.Max(Math.Abs(a.G-b.G),Math.Abs(a.B-b.B))));
            }
            Assert(maxError<=3,"foreground or camera alignment off by "+maxError);
        }
    }
    static void TestCamera(){
        var w=new World(42);
        w.Crew.Add(new Companion{Hp=4,Active=true});
        w.Crew.Add(new Companion{Hp=4,Active=true,Tool=2});
        var timer=new Game.FrameClock();
        using(var c=new Canvas(322,182)){
            w.Draw(c);
            double prev=c.ViewX;
            for(int i=0;i<180;i++){
                int dir=i<60?1:i<120?-1:0;
                double dt=timer.Advance(1.0/60+(i%2==0?.0015:-.0015));
                w.Tick(dt/2,dir,0,i>=60);
                w.Tick(dt/2,dir,0,i>=60);
                w.Draw(c);
                if(i==9)TestPresentation(c,3);
                if(i==103)TestPresentation(c,5);
                double delta=(c.ViewX-prev)*5;
                if(i>30&&i<60){
                    Assert(Math.Abs(delta-4)<.04,"smooth walk");
                    Assert(Math.Round(prev*5)+4==Math.Round(c.ViewX*5),"even screen steps");
                }
                if(i>90&&i<120)Assert(Math.Abs(delta+6.5)<.06,"smooth reversal");
                if(i>=120)Assert(delta<=.001,"no overshoot");
                prev=c.ViewX;
            }
            Assert(Math.Abs(c.ViewX+161-w.hero.x)<.01,"settled camera");
            Assert(timer.Advance(.8)<.018,"resume without jumping");
        }
    }
    static void TestReload(World w){
        string oldDir=Directory.GetCurrentDirectory();
        string scratch=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
        string name=w.Art["wanderer"].Path;
        string target=Path.Combine(scratch,name);
        Directory.CreateDirectory(Path.GetDirectoryName(target));
        try {
            File.Copy(name,target);
            Directory.SetCurrentDirectory(scratch);
            var s=w.Art["wanderer"];
            int old=s.Pixels[0];
            using(var b=new System.Drawing.Bitmap(s.Width*s.Cols,s.Height*s.Rows)){
                b.SetPixel(0,0,System.Drawing.Color.Magenta);
                b.Save(name,System.Drawing.Imaging.ImageFormat.Png);
            }
            File.SetLastWriteTimeUtc(name,DateTime.UtcNow.AddMinutes(1));
            w.Reload();
            Assert(s.Pixels[0]==System.Drawing.Color.Magenta.ToArgb(),"new pixels");
            File.WriteAllText(name,"partial file");
            w.Reload();
            Assert(s.Pixels[0]==System.Drawing.Color.Magenta.ToArgb(),"partial file fallback");
            Directory.SetCurrentDirectory(oldDir);
            w.Reload();Assert(s.Pixels[0]==old,"restore on save");
        } finally {
            Directory.SetCurrentDirectory(oldDir);
            File.Delete(target);
            Directory.Delete(Path.Combine(scratch,"art","traveler"));
            Directory.Delete(Path.Combine(scratch,"art"));
            Directory.Delete(scratch);
        }
    }
}