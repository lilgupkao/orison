using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Collections.Generic;

sealed class Sheet {
    public readonly string Name, Path;
    public readonly int Width,Height,Cols,Rows,Ax,Ay;
    public int[] Pixels;
    long stamp;
    public Sheet(string path,int w,int h,int frames,int rows,int ax,int ay) {
        Name=System.IO.Path.GetFileName(path);
        Path="art/"+path+".png";
        Width=w; Height=h; Cols=frames; Rows=rows; Ax=ax; Ay=ay;
        Load();
    }
    public void Load() {
        long t=File.GetLastWriteTimeUtc(Path).Ticks;
        if(t==stamp && Pixels!=null)return;
        int w=Width*Cols,h=Height*Rows;
        using(var ms=new MemoryStream(File.ReadAllBytes(Path)))
        using(var source=new Bitmap(ms)) {
            if(w!=source.Width || h!=source.Height)throw new InvalidDataException(Path+" needs "+w+" x "+h+" pixels");
            using(var im=new Bitmap(w,h,PixelFormat.Format32bppArgb)) {
                using(var g=Graphics.FromImage(im)) {
                    g.CompositingMode=CompositingMode.SourceCopy;
                    g.DrawImageUnscaled(source,0,0);
                }
                BitmapData b=im.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
                int[] p=new int[w*h];
                Marshal.Copy(b.Scan0,p,0,p.Length);
                im.UnlockBits(b);
                Pixels=p; stamp=t;
            }
        }
    }
}
sealed partial class Canvas : IDisposable {
    public readonly int W,H;
    public int X,Y;
    sealed class Layer : IDisposable {
        public readonly int[] Pixels;
        public readonly Bitmap Image;
        readonly GCHandle hold;
        public IntPtr Data {get{return hold.AddrOfPinnedObject();}}
        public Layer(int w,int h,bool transparent) {
            Pixels=new int[w*h];
            hold=GCHandle.Alloc(Pixels,GCHandleType.Pinned);
            Image=new Bitmap(w,h,w*4,transparent?PixelFormat.Format32bppPArgb:PixelFormat.Format32bppRgb,hold.AddrOfPinnedObject());
        }
        public void Dispose(){ Image.Dispose(); hold.Free(); }
    }
    readonly Layer back;
    // A depth-sorted sprite can move between world pixels. Save the scenery
    // directly in front of each one so trees and walls still occlude it.
    readonly Layer[] actors=new Layer[3],planes=new Layer[3];
    readonly double[] actorX=new double[3],actorY=new double[3];
    int count;
    bool drawingActor;
    Layer active;
    public Bitmap Background {get{return back.Image;}}
    double fractionX,fractionY;
    public double ViewX {get{return X+fractionX;}}
    public double ViewY {get{return Y+fractionY;}}
    public Canvas(int w,int h) {
        W=w;H=h;
        back=new Layer(w,h,false);
    }
    public void Dispose(){
        back.Dispose();
        for(int i=0;i<actors.Length;i++)if(actors[i]!=null){actors[i].Dispose();planes[i].Dispose();}
    }
    public void Ground(Sheet s,double x,double y,int originX=0,int originY=0) {
        x-=originX;y-=originY;
        double left=Math.Max(0,Math.Min(x-W*.5,s.Width-W));
        double top=Math.Max(0,Math.Min(y-H*.5,s.Height-H));
        X=(int)left;Y=(int)top;
        fractionX=left-X;fractionY=top-Y;
        active=back;count=0;Foundry=false;
        for(int j=0;j<H;j++)Array.Copy(s.Pixels,(Y+j)*s.Width+X,back.Pixels,j*W,W);
        X+=originX;Y+=originY;
    }
    // Smooth falloff in world pixels keeps the pool of light attached to
    // the shelter through camera movement and zoom, including on exit.
    static readonly int[] shadowRamp=MakeRamp();
    static int[] MakeRamp(){
        var ramp=new int[151*151];
        for(int i=0;i<ramp.Length;i++){
            double t=Math.Max(0,Math.Min(1,(Math.Sqrt(i)-54)/96));
            ramp[i]=(int)Math.Round(149*t*t*(3-2*t));
        }
        return ramp;
    }
    public void ShelterLight(int cx,int cy,double light){
        int strength=(int)(256*light*light*(3-2*light));
        if(strength==0)return;
        var layer=active.Pixels;
        for(int j=0;j<H;j++){
            int dy=(j+Y-cy)*4/3;
            for(int i=0,index=j*W;i<W;i++,index++){
                int dx=i+X-cx;
                int a=shadowRamp[Math.Min(shadowRamp.Length-1,dx*dx+dy*dy)]*strength>>8;
                if(a==0)continue;
                int q=layer[index],inv=256-a;
                int alpha=a+(((int)((uint)q>>24)*inv)>>8);
                layer[index]=unchecked((alpha<<24)|((((q&0xff00ff)*inv+0x0a0012*a)>>8)&0xff00ff)|
                    ((((q&0xff00)*inv+0x0d00*a)>>8)&0xff00));
            }
        }
    }
    void StartActor(Thing o){
        actorX[count]=o.x-ViewX-14;actorY[count]=o.y-ViewY-24;
        if(actors[count]==null){
            actors[count]=new Layer(28,28,true);planes[count]=new Layer(W,H,true);
        }
        active=actors[count];drawingActor=true;
        Array.Clear(active.Pixels,0,active.Pixels.Length);
    }
    void EndActor(){
        active=planes[count++];drawingActor=false;
        Array.Clear(active.Pixels,0,active.Pixels.Length);
    }
    public void Player(Thing o,Sheet shadow,Sheet pickup,int pose,bool left) {
        StartActor(o);
        Draw(shadow,X+14,Y+24);
        if(pose>=0)Draw(pickup,X+14,Y+24,pose,0,left);
        else Draw(o.Art,X+14,Y+24,o.Frame,o.Row,o.Left);
        EndActor();
    }
    public void Follower(Thing o,Companion b,Dictionary<string,Sheet> art,int frame){
        StartActor(o);
        Draw(art["bunny"],X+14,Y+24);
        b.Draw(this,art,X+14,Y+24,frame,!o.Left);
        EndActor();
    }
    public void Draw(Sheet s,int x,int y,int f=0,int row=0,bool flip=false,int opacity=256,bool caveTent=false) {
        x-=X+s.Ax; y-=Y+s.Ay;
        var frame=active.Pixels;
        int w=drawingActor?28:W,h=drawingActor?28:H;
        int left=Math.Max(0,-x),right=Math.Min(s.Width,w-x),start=Math.Max(0,-y),end=Math.Min(s.Height,h-y);
        if(right<=left||end<=start)return;
        int stride=s.Width*s.Cols,step=flip?-1:1;
        int offset=((row*s.Height+start)*stride)+f*s.Width+(flip?s.Width-1-left:left);
        int[] src=s.Pixels;
        for(int j=start;j<end;j++,offset+=stride) {
            int a=offset,b=(y+j)*w+x+left;
            for(int i=left;i<right;i++,a+=step,b++) {
                int p=src[a]; if(p==0)continue;
                if(caveTent)p=TentColor(p,i,j);
                if(Foundry&&!drawingActor)p=Graphite(p);
                int alpha=(int)((uint)p>>24)*opacity>>8;
                if(alpha==255){frame[b]=p;continue;}
                if(alpha==0)continue;
                int q=frame[b],inv=256-alpha;
                int outAlpha=alpha+(((int)((uint)q>>24)*inv)>>8);
                frame[b]=unchecked((outAlpha<<24)|((((p&0xff00ff)*alpha+(q&0xff00ff)*inv)>>8)&0xff00ff)|
                    ((((p&0xff00)*alpha+(q&0xff00)*inv)>>8)&0xff00));
            }
        }
    }
    Rectangle Viewport(int scale,int w,int h){
        int left=(w-W*scale)/2-(int)Math.Round(fractionX*scale);
        int top=(h-H*scale)/2-(int)Math.Round(fractionY*scale);
        return new Rectangle(left,top,W*scale,H*scale);
    }
    public Point ScreenPoint(int x,int y,int scale,int w,int h){
        Rectangle dest=Viewport(scale,w,h);
        return new Point(dest.X+(x-X)*scale,dest.Y+(y-Y)*scale);
    }
    [StructLayout(LayoutKind.Sequential)]
    struct DibHeader {
        public int size,width,height;
        public ushort planes,bits;
        public int compression,bytes,xppm,yppm,colors,important;
    }
    [DllImport("gdi32.dll")]
    static extern int StretchDIBits(IntPtr dc,int x,int y,int w,int h,int sx,int sy,int sw,int sh,
        IntPtr src,ref DibHeader info,uint usage,uint operation);
    // Composite everything outside the moving patch at sprite resolution.
    void Merge(int[] src,int start,int end){
        int[] dst=back.Pixels;
        for(int i=start;i<end;i++){
            int c=src[i];if(c==0)continue;
            int a=(int)((uint)c>>24);
            if(a==255){dst[i]=c;continue;}
            int q=dst[i],inv=256-a;
            dst[i]=unchecked((int)0xFF000000 | ((c&0xFFFFFF)+
                ((((q&0xff00ff)*inv)>>8)&0xff00ff)+((((q&0xff00)*inv)>>8)&0xff00)));
        }
    }
    void FastBackground(Graphics g,Rectangle dest,Rectangle patch){
        for(int n=0;n<count;n++){
            int start=0;
            for(int row=patch.Top;row<patch.Bottom;row++){
                Merge(planes[n].Pixels,start,row*W+patch.Left);
                start=row*W+patch.Right;
            }
            Merge(planes[n].Pixels,start,W*H);
        }
        var info=new DibHeader{size=40,width=W,height=-H,planes=1,bits=32};
        IntPtr dc=g.GetHdc();
        int lines;
        try{
            lines=StretchDIBits(dc,dest.X,dest.Y,dest.Width,dest.Height,0,0,W,H,
                back.Data,ref info,0,0x00CC0020);
        }finally{g.ReleaseHdc(dc);}
        if(lines<=0)g.DrawImage(back.Image,dest,0,0,W,H,GraphicsUnit.Pixel);
    }
    public void Present(Graphics g,int scale,int w,int h,bool fast=false) {
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.CompositingMode=CompositingMode.SourceCopy;
        int x=(w-W*scale)/2,y=(h-H*scale)/2;
        var dest=Viewport(scale,w,h);
        var patch=new Rectangle(0,0,W,H);
        if(fast){
            var bounds=Rectangle.Empty;
            for(int n=0;n<count;n++){
                var r=new Rectangle((int)Math.Floor(actorX[n]+fractionX)-1,(int)Math.Floor(actorY[n]+fractionY)-1,31,31);
                bounds=n==0?r:Rectangle.Union(bounds,r);
            }
            patch.Intersect(bounds);
            FastBackground(g,dest,patch);
        }else g.DrawImage(back.Image,dest,0,0,W,H,GraphicsUnit.Pixel);
        g.CompositingMode=CompositingMode.SourceOver;
        for(int n=0;n<count;n++){
            g.DrawImage(actors[n].Image,new Rectangle(x+(int)Math.Round(actorX[n]*scale),y+(int)Math.Round(actorY[n]*scale),28*scale,28*scale),0,0,28,28,GraphicsUnit.Pixel);
            if(!patch.IsEmpty){
                var area=new Rectangle(dest.X+patch.X*scale,dest.Y+patch.Y*scale,patch.Width*scale,patch.Height*scale);
                g.DrawImage(planes[n].Image,area,patch,GraphicsUnit.Pixel);
            }
        }
    }
    public void Save(string file,int scale) {
        using(var im=new Bitmap((W-2)*scale,(H-2)*scale)) {
            using(var g=Graphics.FromImage(im))Present(g,scale,im.Width,im.Height);
            im.Save(file,ImageFormat.Png);
        }
    }
}