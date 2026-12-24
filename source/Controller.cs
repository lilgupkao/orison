using System;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Forms;

[Flags]
enum PadKey { None=0, Confirm=1, Back=2, Run=4, Previous=8, Next=16, Fullscreen=32,Pack=64,Settings=128,Drop=256 }
enum PadType { None, Xbox, Sony, Usb }

// All directions use screen coordinates. Hat input overrides the analog stick.
struct PadState {
    public PadType Type;
    public PadKey Buttons;
    public double X,Y,Strength;
    public int Id;
    public static PadState Read(PadType type,int id,double x,double y,int hat,PadKey buttons){
        PadState p=new PadState{Type=type,Id=id,Buttons=buttons};
        if(hat>=0&&hat<8){
            double a=hat*Math.PI/4;
            x=Math.Round(Math.Sin(a));y=-Math.Round(Math.Cos(a));
        }
        double length=Math.Sqrt(x*x+y*y);
        const double dead=.23;
        if(length<=dead)return p;
        p.Strength=Math.Min(1,(length-dead)/(1-dead));
        p.X=x/length;p.Y=y/length;
        return p;
    }
    public void Movement(out double x,out double y){
        x=X;y=Y;
        if(Strength<=0)return;
        // Cardinal and diagonal notches keep paths and 2:1 bridges easy to follow.
        if(Math.Abs(x)<.145)x=0;
        if(Math.Abs(y)<.145)y=0;
        if(Math.Abs(Math.Abs(x)-Math.Abs(y))<.15){x=Math.Sign(x);y=Math.Sign(y);}
        y*=2.0/3;
        double speed=Strength/Math.Sqrt(x*x+y*y);
        x*=speed;y*=speed;
    }
}

sealed class PadReader:IDisposable {
    [StructLayout(LayoutKind.Sequential)]
    public struct XState {
        public uint packet;
        public ushort buttons;
        public byte lt,rt;
        public short lx,ly,rx,ry;
    }
    [StructLayout(LayoutKind.Sequential)]
    public struct JoyState {
        public uint size,flags,x,y,z,r,u,v,buttons,buttonNumber,pov,reserved1,reserved2;
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    public struct Caps {
        public ushort vendor,product;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string name;
        public uint xmin,xmax,ymin,ymax,zmin,zmax,numButtons,minPeriod,maxPeriod;
        public uint rmin,rmax,umin,umax,vmin,vmax,flags,maxAxes,numAxes,maxButtons;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string reg;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]public string oem;
    }
    [DllImport("xinput1_4.dll")]static extern uint XInputGetState(uint id,out XState state);
    [DllImport("winmm.dll")]static extern uint joyGetPosEx(uint id,ref JoyState state);
    [DllImport("winmm.dll",EntryPoint="joyGetDevCapsW")]static extern uint joyGetDevCaps(UIntPtr id,out Caps caps,uint size);
    [DllImport("winmm.dll")]static extern uint joyGetNumDevs();
    public static PadState Decode(XState s,int id){
        int b=s.buttons;
        PadKey keys=0;
        if((b&0x1000)!=0)keys|=PadKey.Confirm;
        if((b&0x2000)!=0)keys|=PadKey.Back|PadKey.Run;
        if((b&0x0100)!=0)keys|=PadKey.Previous;
        if((b&0x0200)!=0)keys|=PadKey.Next;
        if((b&0x0010)!=0)keys|=PadKey.Fullscreen;
        if((b&0x8000)!=0)keys|=PadKey.Pack;
        if((b&0x4000)!=0)keys|=PadKey.Drop;
        if((b&0x20)!=0)keys|=PadKey.Settings;
        if(s.rt>80)keys|=PadKey.Run;
        int hat=new[]{-1,0,4,-1,6,7,5,-1,2,1,3,-1,-1,-1,-1,-1}[b&15];
        return PadState.Read(PadType.Xbox,id,s.lx/32768.0,-s.ly/32768.0,hat,keys);
    }
    static double Axis(uint value,uint min,uint max){
        if(min>=max)return 0;
        return Math.Max(-1,Math.Min(1,2.0*(value-(double)min)/(max-min)-1));
    }
    public static PadState Decode(JoyState s,Caps c,int id){
        bool sony=c.vendor==0x054c;
        uint b=s.buttons;
        PadKey keys=0;
        if((b&(sony?2:1))!=0)keys|=PadKey.Confirm;
        if((b&(sony?4:2))!=0)keys|=PadKey.Back|PadKey.Run;
        if((b&16)!=0)keys|=PadKey.Previous;
        if((b&32)!=0)keys|=PadKey.Next;
        if((b&128)!=0)keys|=PadKey.Run;
        if((b&8)!=0)keys|=PadKey.Pack;
        if((b&(sony?1:4))!=0)keys|=PadKey.Drop;
        if((b&256)!=0)keys|=PadKey.Settings;
        if((b&512)!=0)keys|=PadKey.Fullscreen;
        int hat=(c.flags&16)!=0&&s.pov<36000?(int)((s.pov+2250)/4500)%8:-1;
        return PadState.Read(sony?PadType.Sony:PadType.Usb,id,Axis(s.x,c.xmin,c.xmax),Axis(s.y,c.ymin,c.ymax),hat,keys);
    }
    int slot=-1;
    Caps caps;
    bool hasXInput=true;
    bool Xbox(int index,out PadState value){
        value=new PadState();
        if(!hasXInput)return false;
        try{
            XState raw;
            if(XInputGetState((uint)index,out raw)!=0)return false;
            value=Decode(raw,index);return true;
        }catch(DllNotFoundException){hasXInput=false;}
        catch(EntryPointNotFoundException){hasXInput=false;}
        return false;
    }
    bool Generic(int index,bool scan,out PadState value){
        value=new PadState();
        var raw=new JoyState{size=(uint)Marshal.SizeOf(typeof(JoyState)),flags=0xff,pov=65535};
        if(joyGetPosEx((uint)index,ref raw)!=0)return false;
        if(scan&&joyGetDevCaps((UIntPtr)(uint)index,out caps,(uint)Marshal.SizeOf(typeof(Caps)))!=0)return false;
        value=Decode(raw,caps,index+4);return true;
    }
    public PadState Poll(){
        PadState p;
        if(slot>=0){
            if(slot<4?Xbox(slot,out p):Generic(slot-4,false,out p))return p;
            slot=-1;return new PadState();
        }
        for(int i=0;i<4;i++)if(Xbox(i,out p)){slot=i;return p;}
        int n=(int)Math.Min(16u,joyGetNumDevs());
        for(int i=0;i<n;i++)if(Generic(i,true,out p)){slot=i+4;return p;}
        return new PadState();
    }
    // Device enumeration can block in USB drivers. Keep it off the rendering thread.
    readonly object sync=new object();
    volatile bool stop;
    PadState last;
    public PadState Current {get{lock(sync)return last;}}
    public void Start(){
        var worker=new Thread(Loop){IsBackground=true,Name="Gamepad"};
        worker.Start();
    }
    void Loop(){
        while(!stop){
            PadState p=Poll();
            lock(sync)last=p;
            Thread.Sleep(p.Type==PadType.None?500:6);
        }
    }
    public void Dispose(){stop=true;}
}

sealed class Controller {
    public double X,Y;
    public bool Fast,Toggle;
    public PadType Prompts;
    PadState previous;
    int held;
    double repeat;
    bool waitForCenter;
    Battle lastBattle;
    public void Update(PadState pad,Battle battle,double dt,bool focused,World field=null){
        X=Y=0;Fast=Toggle=false;
        bool changed=pad.Type!=previous.Type||pad.Id!=previous.Id;
        PadKey pressed=pad.Buttons&~previous.Buttons;
        previous=pad;
        if(changed||!focused||lastBattle!=battle){
            waitForCenter=pad.Strength>.15;held=0;
            lastBattle=battle;
            if(changed||!focused)pressed=0;
        }
        if(pad.Type==PadType.None){Prompts=PadType.None;return;}
        if(!focused)return;
        if(pad.Strength<.13)waitForCenter=false;
        if(!waitForCenter&&pad.Strength>.12||pressed!=0)Prompts=pad.Type;
        Toggle=(pressed&PadKey.Fullscreen)!=0;
        if(field!=null&&field.Switching){held=0;waitForCenter=true;return;}
        if(battle==null&&field!=null){
            if(field.Panel==3){
                if((pressed&(PadKey.Previous|PadKey.Back))!=0){
                    field.FieldKey(Keys.M);held=0;waitForCenter=pad.Strength>.15;return;
                }
                if((pressed&PadKey.Next)!=0)field.ScaleMap(1);
                if((pressed&PadKey.Drop)!=0)field.ScaleMap(-1);
                if((pressed&PadKey.Confirm)!=0)field.FindPlayer();
                if(!waitForCenter)field.PanMap(pad.X*pad.Strength*dt*108,pad.Y*pad.Strength*dt*108);
                return;
            }
            if(field.Panel==5&&(pressed&(PadKey.Next|PadKey.Previous))!=0){
                field.FieldKey((pressed&PadKey.Next)!=0?Keys.E:Keys.Q);return;
            }
            Keys k=field.Panel==0&&(pressed&PadKey.Previous)!=0?Keys.M:
                (pressed&PadKey.Pack)!=0?Keys.I:(pressed&PadKey.Settings)!=0?Keys.O:
                (pressed&PadKey.Confirm)!=0?(field.Panel==0?Keys.E:Keys.Enter):(pressed&PadKey.Drop)!=0?Keys.X:
                field.Panel!=0&&(pressed&PadKey.Back)!=0?Keys.Escape:
                field.Panel==1&&(pressed&PadKey.Previous)!=0?Keys.Q:
                field.Panel==1&&(pressed&PadKey.Next)!=0?Keys.E:Keys.None;
            if(k!=Keys.None){field.FieldKey(k);held=0;waitForCenter=pad.Strength>.15;return;}
            if(field.Panel!=0){
                if(waitForCenter||pad.Strength<.34){held=0;return;}
                int direction=Math.Abs(pad.X)>Math.Abs(pad.Y)?Math.Sign(pad.X):2*Math.Sign(pad.Y);
                if(held==direction){repeat-=dt;if(repeat>0)return;repeat=.15;}
                else{held=direction;repeat=.35;}
                field.FieldKey(direction==1?Keys.Right:direction==-1?Keys.Left:direction==2?Keys.Down:Keys.Up);
                return;
            }
        }
        if(battle==null){
            if(!waitForCenter)pad.Movement(out X,out Y);
            Fast=(pad.Buttons&PadKey.Run)!=0;return;
        }
        if((pressed&PadKey.Drop)!=0||battle.GuideOpen){
            if((pressed&(PadKey.Drop|PadKey.Back|PadKey.Confirm))!=0)battle.ToggleGuide();
            held=0;waitForCenter=pad.Strength>.15;return;
        }
        if(battle.Phase!=0){
            waitForCenter=pad.Strength>.15;held=0;return;
        }
        if((pressed&PadKey.Pack)!=0){battle.CyclePart();return;}
        if((pressed&(PadKey.Confirm|PadKey.Back))!=0){
            battle.Key((pressed&PadKey.Back)!=0?Keys.Escape:Keys.Enter);
            waitForCenter=pad.Strength>.15;held=0;return;
        }
        if((pressed&(PadKey.Previous|PadKey.Next))!=0){
            battle.Cycle((pressed&PadKey.Next)!=0?1:-1);
            return;
        }
        if(waitForCenter||pad.Strength<(held==0?.38:.22)){held=0;return;}
        int x=Math.Sign(pad.X),y=Math.Sign(pad.Y);
        if(battle.Menu==Battle.Walk||battle.Menu==Battle.PlaceTrap||battle.Menu==Battle.Aim&&battle.Unit!=null){
            if(Math.Abs(pad.X)<.38)x=0;
            if(Math.Abs(pad.Y)<.38)y=0;
        }else if(Math.Abs(pad.X)>Math.Abs(pad.Y))y=0;else x=0;
        int dir=x+y*3;
        if(held==dir){
            repeat-=dt;if(repeat>0)return;
            repeat=.17;
        }else{held=dir;repeat=.36;}
        battle.Navigate(x,y);
    }
}