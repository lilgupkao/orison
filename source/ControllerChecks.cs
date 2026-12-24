using System;
using System.IO;
using System.Runtime.InteropServices;

static class ControllerChecks {
    static void Require(bool condition,string message){
        if(!condition)throw new Exception("Controller: "+message);
    }
    static PadState Xbox(int keys=0,int lx=0,int ly=0,int trigger=0){
        return PadReader.Decode(new PadReader.XState{buttons=(ushort)keys,lx=(short)lx,ly=(short)ly,rt=(byte)trigger},0);
    }
    const int A=4096,B=8192,Up=1,Down=2,Left=4,Right=8,LB=256,RB=512;
    sealed class Play {
        public readonly World W=new World();
        public readonly Controller Pad=new Controller();
        public Battle Fight {get{return W.Fight;}}
        public void Frame(PadState state,bool active=true){
            Pad.Update(state,Fight,1.0/60,active,W);
            for(int j=0;j<2;j++)W.TickMotion(1.0/120,Pad.X,Pad.Y,Pad.Fast);
            if(Fight!=null)Fight.Prompts=Pad.Prompts;
        }
        public void Hold(PadState s,int n){for(int j=0;j<n;j++)Frame(s);}
        public void Tap(int button){Frame(Xbox(button));Frame(Xbox());}
        public void Wait(){Hold(Xbox(),154);}
        public void WalkSouth(){
            Frame(Xbox());
            Hold(Xbox(0,0,-32768),191);
            Require(Fight!=null&&Fight.Cursor==0&&Fight.Menu==Battle.Main,"walk into battle without accidental selection");
            Frame(Xbox());
        }
    }
    public static void Run(Action<World,Canvas,string> preview){
        Require(Marshal.SizeOf(typeof(PadReader.XState))==16&&Marshal.SizeOf(typeof(PadReader.JoyState))==52&&Marshal.SizeOf(typeof(PadReader.Caps))==728,"driver data layout");
        PadState hardware;
        using(var reader=new PadReader())hardware=reader.Poll();
        var c=new PadReader.Caps{xmax=65535,ymax=65535,flags=16};
        var j=new PadReader.JoyState{x=32767,y=32768,pov=65535,buttons=1};
        var usb=PadReader.Decode(j,c,4);
        Require(usb.Strength==0&&usb.Buttons==PadKey.Confirm,"USB joystick center and button 1");
        j.pov=4500;j.buttons=2;
        usb=PadReader.Decode(j,c,4);
        Require(usb.X>0&&usb.Y<0&&(usb.Buttons&PadKey.Back)!=0,"USB hat and button 2");
        c.vendor=0x054c;j.pov=65535;j.x=0;
        var sony=PadReader.Decode(j,c,4);
        Require(sony.Type==PadType.Sony&&sony.Buttons==PadKey.Confirm&&sony.X<-.999,"Sony Cross and stick");
        foreach(ushort vendor in new ushort[]{0,0x054c}){
            var pack=new Play();
            c.vendor=vendor;j.x=32767;
            Action<uint> send=bits=>{j.buttons=bits;pack.Frame(PadReader.Decode(j,c,4));};
            send(0);send(8);send(0);
            Require(pack.W.Panel==1&&pack.W.SelectedItem==6,"joystick opens Items");
            send(32);send(32);send(0);
            Require(pack.W.SelectedItem==8,"held right shoulder advances one tab");
            send(16);send(0);
            Require(pack.W.SelectedItem==6,"left shoulder returns to Items");
        }
        var m=new Play();m.Frame(Xbox());m.Hold(Xbox(0,4500,3000),15);
        Require(m.W.hero.x==576&&m.W.hero.y==396,"stick drift");
        m.Hold(Xbox(0,16384),30);
        Require(m.W.hero.x>583&&m.W.hero.x<586,"analog speed");
        double last=m.W.hero.x;
        m.Hold(Xbox(0,32767,0,255),15);
        Require(Math.Abs(m.W.hero.x-last-19.5)<.04,"trigger sprint");
        last=m.W.hero.x;
        m.Frame(new PadState());
        Require(m.W.hero.x==last&&m.Pad.Prompts==PadType.None,"unplug");
        m.Frame(Xbox(A,32767));m.Frame(Xbox(0,32767));
        Require(m.W.hero.x==last,"reconnect with stick held");
        m.Frame(Xbox());m.Frame(Xbox(0,32767),false);
        Require(m.W.hero.x==last,"unfocused");
        m.Frame(Xbox());m.Frame(Xbox(16));
        Require(m.Pad.Toggle,"Start fullscreen");
        m.Frame(Xbox(16));Require(!m.Pad.Toggle,"no repeated toggles");
        var p=new Play();p.WalkSouth();
        using(var screen=new Canvas(322,182)){
            preview(p.W,screen,"controller");
            p.Tap(Right);p.Hold(Xbox(A),29);
            Require(p.Fight.Menu==Battle.Techniques,"held confirm");
            p.Frame(Xbox());p.Tap(A);p.Tap(RB);p.Tap(LB);p.Tap(A);p.Wait();
            Require(p.Fight.Foe==6&&p.Fight.Hp==8,"aim and thrust");
            p.Tap(A);
            int[] hats={Up,Up|Right,Right,Right|Down,Down,Down|Left,Left,Left|Up};
            var cells=new System.Collections.Generic.HashSet<int>();
            foreach(int hat in hats){p.Tap(hat);cells.Add(p.Fight.Target);}
            p.Tap(Up);
            Require(cells.Count==8&&p.Fight.Target==23,"all eight neighbors");
            p.Tap(A);p.Hold(Xbox(),24);
            Require(p.Fight.P==23&&p.Fight.Moved,"single step");
            p.Tap(A);p.Tap(Right);p.Tap(A);p.Tap(A);p.Wait();
            Require(p.Fight.Foe==5&&p.Fight.Focus==2,"sweep");
            p.Tap(Down);p.Tap(Right);p.Tap(A);p.Tap(A);p.Wait();
            Require(p.Fight.Hp==9&&p.Fight.Potions==1,"potion");
            p.Tap(Down);p.Tap(A);p.Wait();
            Require(p.Fight.Hp==9,"defense");
            p.Tap(Up);p.Tap(A);p.Wait();
            Require(p.Fight.Foe==1,"special");
            p.Tap(Right);p.Tap(A);p.Tap(Right);p.Tap(A);p.Tap(A);p.Wait();
            Require(p.Fight.Foe==0&&p.Fight.Archer==2,"archer remains");
            p.Tap(A);p.Tap(Up|Right);p.Tap(A);p.Hold(Xbox(),24);
            p.Tap(Down);p.Tap(Left);p.Tap(A);p.Wait();p.Tap(Up);p.Tap(A);p.Wait();
            Require(p.Fight.Win,"victory");
            p.Wait();Require(p.Fight==null,"automatic return to world");
        }
        var t=new Play();t.WalkSouth();t.Tap(A);t.Tap(Left|Down);t.Tap(A);t.Hold(Xbox(),24);
        Require(t.Fight.P==38,"move away");t.Tap(Down);t.Tap(Left);t.Tap(A);t.Wait();
        t.Tap(Down);t.Tap(Right);t.Tap(A);t.Tap(Right);t.Tap(A);
        Require(t.Fight.Menu==Battle.PlaceTrap,"trap menu");
        int target=t.Fight.Target;t.Tap(RB);t.Tap(LB);
        Require(t.Fight.Target==target,"cycle valid traps");
        t.Tap(A);t.Wait();Require(t.Fight.Foe==5,"trap damage");
        t.Tap(Down);t.Tap(Right);t.Tap(A);t.Tap(Down);t.Tap(A);t.Wait();
        Require(!t.Fight.Spear,"equip axe");
        t.Tap(Right);t.Tap(A);t.Tap(B);Require(t.Fight.Menu==Battle.Main,"back");
        var e=new Play();e.WalkSouth();
        e.Tap(Up);e.Tap(Right);e.Tap(A);
        Require(e.Fight.Menu==Battle.Main&&!e.Fight.CanEscape,"escape unavailable");
        e.Tap(B);
        for(int i=0;i<2;i++){
            e.Tap(Right);e.Tap(A);e.Tap(A);e.Tap(A);e.Wait();
        }
        Require(e.Fight.Archer==0&&e.Fight.EnemyHp==4&&e.Fight.EscapeHp==6,"fixed threshold after defeat of one enemy");
        e.Tap(Up);e.Tap(Right);e.Tap(A);e.Tap(Left);e.Tap(A);e.Wait();
        Require(e.Fight==null&&e.W.Groups[0].respawnAt>0&&!e.W.scenery.Exists(o=>o.Art.Name=="items"),"escape without loot");
        File.WriteAllText("checks/controller.txt","Windows device probe: "+hardware.Type+Environment.NewLine+
            "PASS simulated XInput and Windows joystick states, drift, speed, sprint, focus, unplug and reconnect."+Environment.NewLine+
            "PASS inventory tabs with simulated Xbox, Sony and USB shoulder buttons."+Environment.NewLine+
            "PASS controller-only exploration, 8 directions, attacks, potion, trap, gear, defense, special, victory, automatic return and escape.");
    }
}
