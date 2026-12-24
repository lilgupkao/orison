using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Generic;

sealed partial class Game : Form {
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("dwmapi.dll")] static extern int DwmFlush();
    [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);
    World world;
    readonly PadReader devices=new PadReader();
    readonly Controller controls=new Controller();
    Canvas screen;
    int zoom;
    HashSet<Keys> keys=new HashSet<Keys>();
    Rectangle oldBounds;
    bool full;
    public Game(World w){
        world=w;
        Text="Stillmere";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        AutoScaleMode=AutoScaleMode.None;
        DoubleBuffered=true;
        SetStyle(ControlStyles.Opaque,true);
        BackColor=Color.Black;
        StartPosition=FormStartPosition.CenterScreen;
        var area=Screen.PrimaryScreen.WorkingArea;
        int s=Math.Max(1,Math.Min((area.Width-20)/320,(area.Height-52)/180));
        ClientSize=new Size(320*s,180*s);
        MinimumSize=new Size(336,220);
        KeyDown+=(sender,e)=>{
            if(!keys.Add(e.KeyCode))return;
            controls.Prompts=PadType.None;
            if(world.Switching)return;
            if(world.Fight!=null)world.Fight.Key(e.KeyCode);
            else world.FieldKey(e.KeyCode);
            if(e.KeyCode==Keys.F5)world.Reload();
            if(e.KeyCode==Keys.F11)ToggleFullscreen();
        };
        KeyUp+=(s1,e)=>keys.Remove(e.KeyCode);
        MouseWheel+=(s1,e)=>{if(world.Fight==null&&!world.Switching){
            if(world.Panel==3){
                controls.Prompts=PadType.None;
                world.ScaleMap(Math.Sign(e.Delta),(e.X-ClientSize.Width*.5)/BoardScale+160,(e.Y-ClientSize.Height*.5)/BoardScale+90);
            }else{world.Setting=1;world.Adjust(Math.Sign(e.Delta));}
        }};
        MouseMove+=(s1,e)=>BoardMouse(e,world.Panel==2&&e.Button==MouseButtons.Left);
        MouseDown+=(s1,e)=>BoardMouse(e,true);
        MouseUp+=(s2,e)=>{
            world.DraggingMap=false;
            if(e.Button==MouseButtons.Left&&BoardScale>0)
                world.GridRelease((e.X-ClientSize.Width*.5)/BoardScale+160,(e.Y-ClientSize.Height*.5)/BoardScale+90);
        };
        Deactivate+=(s2,e)=>{keys.Clear();world.DraggingMap=false;world.CancelDrag();};
        Disposed+=(s3,e)=>{devices.Dispose();if(screen!=null)screen.Dispose();};
    }
    void ToggleFullscreen(){
                full=!full;
                if(full) {
                    oldBounds=Bounds;
                    var rect=Screen.FromControl(this).Bounds;
                    WindowState=FormWindowState.Normal;
                    FormBorderStyle=FormBorderStyle.None;
                    Bounds=rect;
                } else {
                    FormBorderStyle=FormBorderStyle.Sizable;
                    Bounds=oldBounds;
                }
    }
    float BoardScale {get{return Math.Min(ClientSize.Width/320f,ClientSize.Height/180f);}}
    void BoardMouse(MouseEventArgs e,bool click){
        if(world.Switching)return;
        var b=world.Fight;
        if(b==null){
            if(world.Panel!=0){
                controls.Prompts=PadType.None;
                if(click&&e.Button==MouseButtons.Right){world.CancelDrag();world.Panel=0;}
                else world.FieldMouse((e.X-ClientSize.Width*.5)/BoardScale+160,(e.Y-ClientSize.Height*.5)/BoardScale+90,click);
            }
            return;
        }
        controls.Prompts=PadType.None;
        if(click&&e.Button==MouseButtons.Right){b.Cancel();return;}
        b.Mouse((e.X-ClientSize.Width*.5)/BoardScale+160,(e.Y-ClientSize.Height*.5)/BoardScale+90,click);
    }
    int Key(Keys a,Keys b){return keys.Contains(a)||keys.Contains(b)?1:0;}
    protected override void OnPaint(PaintEventArgs e){
        int w=ClientSize.Width,h=ClientSize.Height;
        if(w==0||h==0||world==null)return;
        zoom=Math.Max(1,(int)Math.Round(Math.Min(w/320.0,h/180.0)*world.Zoom/100.0));
        zoom=Math.Max(zoom,Math.Max((w+1149)/1150,(h+789)/790));
        int a=(w+zoom-1)/zoom+2,b=(h+zoom-1)/zoom+2;
        if(world.Fight!=null){a=322;b=182;}
        if(screen==null||screen.W!=a||screen.H!=b){
            if(screen!=null)screen.Dispose();
            screen=new Canvas(a,b);
        }
        if(world.Fight!=null)world.Fight.Prompts=controls.Prompts;
        world.Draw(screen);
        if(world.Panel==0&&world.Fight==null&&!world.Switching){
            int width=w/zoom,height=h/zoom;
            world.Survey(screen.X+(screen.W-width)/2,screen.Y+(screen.H-height)/2,width,height);
        }
        if(world.Fight!=null)world.Fight.Present(screen,e.Graphics,BoardScale,w,h,world.Art["commands"],world.Art["kit"]);
        else screen.Present(e.Graphics,zoom,w,h,true);
        world.Input=controls.Prompts;world.Overlay(e.Graphics,w,h,screen,zoom);
    }
    // DwmFlush wakes a little early or late. Average the last few intervals
    // so a late wake followed by an early one doesn't shake the camera.
    internal sealed class FrameClock {
        readonly double[] samples=new double[6];
        int index,count;
        double sum;
        public double Advance(double elapsed){
            if(elapsed>.1){index=count=0;sum=0;elapsed=1.0/60;}
            elapsed=Math.Min(.05,elapsed);
            if(count==samples.Length)sum-=samples[index];else count++;
            samples[index]=elapsed;sum+=elapsed;
            index=(index+1)%samples.Length;
            return sum/count;
        }
    }
    void RunGame(){
        Show();
        devices.Start();
        var watch=Stopwatch.StartNew();
        var frameClock=new FrameClock();
        double prev=-1.0/60;
        timeBeginPeriod(1);
        try{
            while(!IsDisposed){
                Application.DoEvents();
                if(IsDisposed)break;
                double now=watch.Elapsed.TotalSeconds;
                if(WindowState==FormWindowState.Minimized){Thread.Sleep(80);continue;}
                if(now-prev<1.0/150){Thread.Sleep(1);continue;}
                double dt=frameClock.Advance(now-prev);prev=now;
                controls.Update(devices.Current,world.Fight,dt,ContainsFocus,world);
                if(controls.Toggle)ToggleFullscreen();
                Music.Update(world.MusicCue(),dt);
                int dx=Key(Keys.D,Keys.Right)-Key(Keys.A,Keys.Left),dy=Key(Keys.S,Keys.Down)-Key(Keys.W,Keys.Up);
                if(world.Panel==3)world.PanMap(dx*dt*108,dy*dt*108);
                bool fast=controls.Fast||keys.Contains(Keys.ShiftKey);
                int steps=(int)Math.Ceiling(dt*100);
                double t=dt/steps;
                for(int i=0;i<steps;i++){
                    if(dx!=0||dy!=0)world.Tick(t,dx,dy,fast);
                    else world.TickMotion(t,controls.X,controls.Y,fast);
                }
                world.Noises(dt);
                Refresh();
                DwmFlush();
            }
        }finally{timeEndPeriod(1);}
    }
    [STAThread] static int Main(string[] args) {
        Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
        try{
            SetProcessDPIAware();
            Application.EnableVisualStyles();
#if QA
            if(args.Length>0&&args[0]=="--convoy"){WorkshopChecks.ConvoyTest();return 0;}
            if(args.Length>0&&args[0]=="--reach"){WorkshopChecks.ReachTest();return 0;}
            if(args.Length>0&&args[0]=="--update"){WorkshopChecks.UpdatePass();return 0;}
            if(args.Length>0&&args[0]=="--expedition"){Directory.CreateDirectory("checks");WorkshopChecks.Expedition();return 0;}
            var w=args.Length>0&&args[0]=="--check"?new World(42):World.ContinueTrip("stillmere.sav");
            if(args.Length>0 && args[0]=="--check"){Checks.Run(w);return 0;}
#else
            var w=World.ContinueTrip("stillmere.sav");
#endif
            Sound.Active=true;w.ReadOptions();w.ReadJournal("explored.dat");
            using(var win=new Game(w))win.RunGame();
            w.SaveJournal("explored.dat");
            return 0;
        }catch(Exception ex){
            File.WriteAllText("game-error.txt",ex.ToString());
            if(args.Length==0)MessageBox.Show(ex.Message,"Stillmere");
            return 1;
        }
    }
}