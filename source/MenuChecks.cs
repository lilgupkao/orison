using System;
using System.IO;
using System.Windows.Forms;

static class MenuChecks {
    static void Assert(bool pass,string msg){if(!pass)throw new Exception("Menu: "+msg);}
    static byte[] Snapshot(string path){
        return File.Exists(path)?File.ReadAllBytes(path):null;
    }
    static void Restore(string path,byte[] data){
        if(data==null){if(File.Exists(path))File.Delete(path);}
        else File.WriteAllBytes(path,data);
    }
    static void WipeSlots(){
        for(int i=0;i<Slots.Count;i++){
            string path=Slots.PathFor(i);
            if(File.Exists(path))File.Delete(path);
            if(File.Exists(path+".tmp"))File.Delete(path+".tmp");
        }
    }
    public static void Run(){
        Directory.CreateDirectory("checks");
        byte[] demo=Snapshot("stillmere.sav");
        byte[] journal=Snapshot("explored.dat");
        byte[] settings=Snapshot("settings.txt");
        byte[][] slots=new byte[Slots.Count][];
        for(int i=0;i<Slots.Count;i++)slots[i]=Snapshot(Slots.PathFor(i));
        try{
            Assert(Title.Name=="Stillmere","title constant");
            WipeSlots();
            for(int i=0;i<Slots.Count;i++)Assert(Slots.Read(i).State==SlotState.Empty,"empty slot "+(i+1));
            Assert(!Slots.AnyReady(),"continue closed with no slots");
            var menu=new TitleMenu();
            Assert(!menu.ContinueOpen,"continue unavailable");
            menu.Cursor=1;menu.Confirm();
            Assert(menu.Page==MenuPage.Root&&!menu.LaunchStoryLoad,"continue stays shut");
            for(int i=0;i<Slots.Count;i++)Assert(Slots.Write(i,10+i,i),"write slot "+(i+1));
            for(int i=0;i<Slots.Count;i++){
                var all=Slots.Read(i);
                Assert(all.State==SlotState.Ready&&all.PlaySeconds==10+i&&all.Progress==i,"read slot "+(i+1));
            }
            WipeSlots();
            Assert(Slots.Write(1,125,4),"write slot 2");
            var ready=Slots.Read(1);
            Assert(ready.State==SlotState.Ready&&ready.PlaySeconds==125&&ready.Progress==4,"slot round trip");
            Assert(Slots.AnyReady()&&new TitleMenu().ContinueOpen,"continue opens");
            File.WriteAllBytes(Slots.PathFor(2),new byte[]{1,2,3,4});
            Assert(Slots.Read(2).State==SlotState.Damaged,"damaged slot");
            Assert(Slots.Read(3).State==SlotState.Empty,"missing slot stays empty");
            bool threw=false;
            try{Slots.Load(2);}catch(InvalidDataException){threw=true;}
            Assert(threw,"damaged slot refused");
            menu=new TitleMenu();
            menu.Cursor=4;menu.Confirm();
            Assert(menu.Quit,"quit sets the close flag");
            menu.Reset();
            menu.Cursor=0;menu.Confirm();
            Assert(menu.Page==MenuPage.NewSlots,"new game asks for a slot");
            menu.SlotCursor=1;menu.Confirm();
            Assert(menu.Page==MenuPage.Confirm&&!menu.LaunchStoryNew,"overwrite needs confirmation");
            menu.Cursor=1;menu.Confirm();
            Assert(menu.Page==MenuPage.NewSlots&&Slots.Read(1).Progress==4,"cancel keeps the slot");
            menu.SlotCursor=1;menu.Confirm();
            menu.Cursor=0;menu.Confirm();
            Assert(menu.LaunchStoryNew&&menu.PendingSlot==1,"overwrite confirmed");
            var story=new StoryGame();
            story.StartNew(0);
            Assert(story.Cutscene,"new game enters the cutscene plug-in");
            story.FinishCutscene();
            Assert(!story.Cutscene&&Slots.Read(0).State==SlotState.Ready,"cutscene lands in a saved slot");
            story.Key(Keys.Right);story.Key(Keys.Right);story.Tick(3);
            story.Save();
            var loaded=new StoryGame();
            loaded.Continue(0);
            Assert(loaded.Progress==2&&loaded.PlaySeconds>=3,"continue restores slot progress");
            File.WriteAllText("stillmere.sav","demo-bytes");
            File.WriteAllText("explored.dat","journal-bytes");
            File.WriteAllText("settings.txt","40\n100\n30\n");
            Options.Load();
            Assert(Sound.Volume==40&&Options.Zoom==100&&Music.Volume==30&&!Options.Fullscreen,"legacy settings");
            Sound.Volume=50;Options.Zoom=120;Music.Volume=20;Options.Fullscreen=true;
            Sound.Active=true;Options.Save();
            var lines=File.ReadAllLines("settings.txt");
            Assert(lines.Length>=4&&lines[3]=="1","fullscreen persists");
            Options.Load();
            Assert(Options.Fullscreen&&Sound.Volume==50,"settings reload");
            Assert(File.ReadAllText("stillmere.sav")=="demo-bytes","menu work left demo save");
            Assert(File.ReadAllText("explored.dat")=="journal-bytes","menu work left journal");
            var demoWorld=new World(7);
            Assert(demoWorld.SaveTrip("stillmere.sav"),"demo can still save");
            byte[] demoSaved=File.ReadAllBytes("stillmere.sav");
            Slots.Write(3,9,1);
            Assert(Same(demoSaved,File.ReadAllBytes("stillmere.sav")),"slot write does not touch demo save");
            var resumed=World.ContinueTrip("stillmere.sav");
            Assert(resumed.TestNote=="Camp save restored","demo resume still works");
            WipeSlots();
            var title=new TitleMenu();
            title.Tick(1);
            SaveMenu(title,"checks/menu.png");
            title.Cursor=0;title.Confirm();SaveMenu(title,"checks/menu-slots-empty.png");
            title.Back();
            var play=new StoryGame();play.StartNew(0);play.FinishCutscene();play.Tick(2);play.Progress=3;play.Save();
            play.StartNew(2);play.FinishCutscene();play.Save();
            title.Cursor=1;title.Confirm();SaveMenu(title,"checks/menu-slots-used.png");
            title.Back();title.Cursor=3;title.Confirm();SaveMenu(title,"checks/menu-settings.png");
            title.DisposeScene();
            string font="fonts/CormorantGaramond-Regular.ttf";
            Assert(File.Exists(font)&&File.Exists("fonts/OFL.txt"),"bundled font and licence");
            Assert(File.Exists("art/title/sky.png")&&File.Exists("art/title/giant.png")&&File.Exists("art/title/fore.png"),"layered pixel city");
            File.WriteAllText("checks/menu.txt","Passed. Slots, damaged files, settings and demo save safety.");
        }finally{
            Restore("stillmere.sav",demo);
            Restore("explored.dat",journal);
            Restore("settings.txt",settings);
            for(int i=0;i<Slots.Count;i++)Restore(Slots.PathFor(i),slots[i]);
            Options.Load();
        }
    }
    static void SaveMenu(TitleMenu title,string path){
        using(var im=new System.Drawing.Bitmap(1280,720))
        using(var g=System.Drawing.Graphics.FromImage(im)){
            title.Draw(g,1280,720);
            im.Save(path,System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static bool Same(byte[] a,byte[] b){
        if(a==null||b==null||a.Length!=b.Length)return false;
        for(int i=0;i<a.Length;i++)if(a[i]!=b[i])return false;
        return true;
    }
}
