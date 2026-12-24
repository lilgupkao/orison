using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

// Nearest-neighbour pixel buffer used by the title screen and story placeholder.
sealed class Pixels : IDisposable {
    public const int ViewW=320,ViewH=180;
    public readonly int W,H;
    public readonly int[] Data;
    readonly Bitmap image;
    readonly GCHandle hold;
    public Pixels(int w,int h){
        W=w;H=h;Data=new int[w*h];
        hold=GCHandle.Alloc(Data,GCHandleType.Pinned);
        image=new Bitmap(w,h,w*4,PixelFormat.Format32bppRgb,hold.AddrOfPinnedObject());
    }
    public void Dispose(){image.Dispose();hold.Free();}
    public void Clear(int color){
        for(int i=0;i<Data.Length;i++)Data[i]=color;
    }
    public void Plot(int x,int y,int color){
        if((uint)x<(uint)W&&(uint)y<(uint)H)Data[y*W+x]=color;
    }
    public void Fill(int x,int y,int w,int h,int color){
        int x0=Math.Max(0,x),y0=Math.Max(0,y),x1=Math.Min(W,x+w),y1=Math.Min(H,y+h);
        for(int j=y0;j<y1;j++){
            int row=j*W;
            for(int i=x0;i<x1;i++)Data[row+i]=color;
        }
    }
    public void Blit(int[] src,int sw,int sh,int dx,int dy,int sx,int sy,int w,int h,int opacity=256){
        for(int j=0;j<h;j++){
            int ty=dy+j,syj=sy+j;
            if((uint)ty>=(uint)H||(uint)syj>=(uint)sh)continue;
            for(int i=0;i<w;i++){
                int tx=dx+i,sxi=sx+i;
                if((uint)tx>=(uint)W||(uint)sxi>=(uint)sw)continue;
                int p=src[syj*sw+sxi];
                int a=(int)((uint)p>>24);
                if(a==0)continue;
                if(opacity<256)a=a*opacity>>8;
                if(a>=255){Data[ty*W+tx]=p|unchecked((int)0xFF000000);continue;}
                int q=Data[ty*W+tx],inv=256-a;
                Data[ty*W+tx]=unchecked((int)0xFF000000)|((((p&0xff00ff)*a+(q&0xff00ff)*inv)>>8)&0xff00ff)|
                    ((((p&0xff00)*a+(q&0xff00)*inv)>>8)&0xff00);
            }
        }
    }
    public static int ScaleFor(int winW,int winH){
        return Math.Max(1,Math.Min(winW/ViewW,winH/ViewH));
    }
    public void Present(Graphics g,int winW,int winH){
        g.Clear(Color.Black);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.CompositingMode=CompositingMode.SourceCopy;
        int scale=ScaleFor(winW,winH);
        int x=(winW-W*scale)/2,y=(winH-H*scale)/2;
        g.DrawImage(image,new Rectangle(x,y,W*scale,H*scale),0,0,W,H,GraphicsUnit.Pixel);
    }
    public void Save(string file,int scale){
        using(var im=new Bitmap(W*scale,H*scale))
        using(var g=Graphics.FromImage(im)){
            Present(g,im.Width,im.Height);
            im.Save(file,ImageFormat.Png);
        }
    }
}
