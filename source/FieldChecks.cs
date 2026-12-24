using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
static class FieldChecks {
    static void Require(bool ok,string label){if(!ok)throw new Exception(label);}
    static void Wait(World w,int n){for(int i=0;i<n;i++)w.Tick(.01,0,0,false);}
    static void Capture(World w,string name,int scale=4){
        using(var c=new Canvas((1279+scale)/scale+2,(719+scale)/scale+2))
        using(var image=new Bitmap(1280,720))
        using(var g=Graphics.FromImage(image)){
            w.Draw(c);c.Present(g,scale,1280,720);w.Overlay(g,1280,720,c,scale);
            image.Save("checks/"+name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    public static void Run(){
        var w=new World(354);
        var controls=new Controller();
        Action<int> tap=keys=>{
            controls.Update(PadReader.Decode(new PadReader.XState{buttons=(ushort)keys},0),null,.016,true,w);
            controls.Update(PadReader.Decode(new PadReader.XState(),0),null,.016,true,w);
        };
        Capture(w,"prompt");Capture(w,"prompt-far",2);Capture(w,"prompt-close",6);
        tap(0);tap(4096);Wait(w,39);Require(w.Cutting,"cut animation");
        Capture(w,"cut");Wait(w,90);Require(w.Bag[0]==1,"flower pickup");
        w.Gather();Wait(w,130);Require(w.Bag[0]==2,"second pickup");
        tap(32768);Require(w.Panel==1,"pack open");
        Wait(w,28);w.Input=controls.Prompts;
        const int lb=256,rb=512;
        Require(w.SelectedItem==6,"items open on potion");
        tap(lb);Require(w.SelectedItem==0,"LB wraps to materials");
        Capture(w,"inventory");
        tap(rb);tap(rb);Require(w.SelectedItem==8,"RB selects weapons");
        tap(8);Require(w.SelectedItem==9,"select axe");
        tap(rb);Require(w.SelectedItem==10,"RB selects armor");
        tap(lb);Require(w.SelectedItem==9,"weapon cursor restored");
        w.Input=PadType.None;
        w.FieldMouse(137,10,true);Require(w.Panel==1&&w.SelectedItem<0,"mouse items tab");
        w.FieldMouse(152,39,false);Require(w.SelectedItem==7,"hover trap");
        w.FieldMouse(168,39,false);Require(w.SelectedItem<0,"weapons excluded from items");
        w.FieldMouse(200,43,false);Require(w.SelectedItem<0,"leave grid");
        Capture(w,"inventory-grid");
        w.FieldMouse(152,10,true);w.FieldMouse(152,39,true);
        Require(w.SelectedItem==9&&!w.Equipped(8),"click equip");
        w.FieldMouse(137,39,true);Require(w.Equipped(8),"click spear");
        Capture(w,"inventory-hover");
        w.FieldMouse(167,10,true);w.FieldMouse(152,39,true);
        Require(w.Equipped(11),"mouse armor tab");
        w.FieldMouse(137,39,true);Require(w.Equipped(10),"coat");
        w.FieldMouse(182,10,true);w.FieldMouse(137,39,false);
        Require(w.SelectedItem==0,"mouse materials tab");
        tap(4096);Require(w.Bag[6]==2&&w.Bag[0]==2,"insufficient medicine ingredients");w.Bag[0]=5;w.Bag[26]=2;
        tap(4096);Require(w.Bag[6]==3&&w.Bag[0]==0&&w.SelectedItem<0,"brew and empty material tab");
        w.FieldKey(Keys.Q);Require(w.SelectedItem==10,"keyboard previous tab");
        w.FieldKey(Keys.E);Require(w.SelectedItem<0,"keyboard next tab");
        tap(rb);Require(w.SelectedItem==6,"new potion in items");
        tap(16384);Require(w.Panel==0&&w.Bag[6]==2,"drop");
        Capture(w,"prompt-drop");
        tap(4096);Require(w.Bag[6]==3,"recover");
        tap(32);Require(w.Panel==2,"settings");
        tap(8);Require(Sound.Volume==70,"game volume");
        tap(2);tap(8);Require(w.Zoom==120,"world zoom");
        Capture(w,"settings");tap(8192);
        Sound.Volume=0;var muted=Sound.Samples("laser");
        for(int i=44;i<muted.Length;i++)Require(muted[i]==0,"mute");
        Sound.Volume=60;
        w.PlaceHero(576,460);Wait(w,43);Require(w.Switching&&w.Fight==null,"entry");
        Capture(w,"transition");Wait(w,74);
        Require(w.Fight!=null&&!w.Switching,"entry complete");
        var log=new System.Text.StringBuilder();
        for(int seed=0;seed<8;seed++){
            w=new World(seed);log.Append(seed+" ");
            Require(w.Groups.Count>=6,"group count");
            foreach(var group in w.Groups){
                Require(group.f!=group.v,"enemy overlap");
                Require(w.Open(group.X(31),group.Y(31)),"start position");
                log.Append("("+group.x+","+group.y+" "+group.f+"/"+group.v+") ");
            }
            log.AppendLine();
        }
        File.WriteAllText("checks/encounters.txt",log.ToString());
        var solo=w.Groups.Find(a=>a.f<0);
        Require(solo!=null,"solo archer");
        w.PlaceHero(solo.archer.x,solo.archer.y);Wait(w,120);
        Require(w.Fight!=null&&w.Fight.Archer==4&&w.Fight.Foe==0,"archer only");
        var b=w.Fight;
        b.Choose(2);Wait(w,147);Require(b.Round==2&&b.Phase==0,"skipped empty turn");
        b.Choose(2);Wait(w,160);Require(b.Hp==12,"laser block");
        w=new World(0);
        var pair=w.Groups.Find(a=>a!=w.Groups[0]&&a.v>=0&&a.f>=0&&Math.Abs(a.X(a.f)-a.X(a.v))>=30);
        Require(pair!=null,"alternate pair");
        w.PlaceHero(pair.archer.x,pair.archer.y);Wait(w,120);
        Require(w.Fight!=null&&w.Fight.V==pair.v&&w.Fight.E==pair.f,"alternate formation");
        using(var c=new Canvas(322,182)){
            w.Draw(c);
            using(var image=new Bitmap(1280,720))
            using(var g=Graphics.FromImage(image)){
                w.Fight.Present(c,g,4,1280,720,w.Art["commands"],w.Art["kit"]);
                image.Save("checks/flank.png",System.Drawing.Imaging.ImageFormat.Png);
            }
        }
        var adjacent=new Battle(true,false,23,24);
        adjacent.Choose(1);adjacent.Choose(1);adjacent.Choose(24);
        Require(adjacent.Foe==7&&adjacent.Archer==3,"sweep both");
        var lone=new Battle(true,false,-1,10);
        lone.Choose(2);lone.Tick(.7);lone.Tick(.6);
        lone.Choose(1);lone.Choose(0);lone.Choose(10);lone.Tick(.7);lone.Tick(.4);
        Require(lone.Hp==10&&lone.Archer==2,"laser damage");
    }
}