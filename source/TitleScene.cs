using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

sealed class TitleScene : IDisposable {
    public const int W=320,H=180;
    public readonly int[] Frame=new int[W*H];
    readonly int[][] layers=new int[7][];
    readonly int[] shift=new int[7];
    readonly byte[] solid=new byte[W*H];
    readonly byte[] layerAt=new byte[W*H];
    readonly byte[] sky=new byte[W*H];
    readonly byte[] warm=new byte[W*H];
    readonly Flake[] flakes=new Flake[86];
    readonly Bitmap image;
    readonly GCHandle hold;
    readonly Random rng=new Random(11);
    readonly Bitmap[] sprites=new Bitmap[3*4*3];
    double time;
    int quietX0,quietY0,quietX1,quietY1;
    public const int SkyX=208,SkyY=34;
    public const int WarmX=136,WarmY=115;
    static readonly string[] LayerFiles={"sky.png","far.png","mid.png","giant.png","bridge.png","near.png","fore.png"};
    struct Flake {
        public float X,Y,Speed,Drift,Phase,Spin;
        public int Depth,Shape;
    }
    public TitleScene(){
        hold=GCHandle.Alloc(Frame,GCHandleType.Pinned);
        image=new Bitmap(W,H,W*4,PixelFormat.Format32bppRgb,hold.AddrOfPinnedObject());
        LoadLayers();
        BuildLight();
        BuildSprites();
        for(int i=0;i<flakes.Length;i++)Spawn(i,true);
    }
    public void Dispose(){
        image.Dispose();hold.Free();
        for(int i=0;i<sprites.Length;i++)if(sprites[i]!=null)sprites[i].Dispose();
    }
    public void SetQuiet(int x0,int y0,int x1,int y1){
        quietX0=x0;quietY0=y0;quietX1=x1;quietY1=y1;
    }
    public void Tick(double dt){
        time+=dt;
        for(int i=0;i<flakes.Length;i++){
            Flake f=flakes[i];
            f.Y+=f.Speed*(float)dt;
            f.X+=(float)Math.Sin(time*0.28+f.Phase)*f.Drift*(float)dt;
            f.Spin+=(float)dt*(0.55f+f.Depth*0.35f);
            if(f.Y>H+8||f.X<-8||f.X>W+8)Spawn(i,false);
            else flakes[i]=f;
        }
    }
    void Spawn(int i,bool anywhere){
        Flake f=new Flake();
        int roll=rng.Next(10);
        f.Depth=roll<4?0:roll<8?1:2;
        f.Shape=rng.Next(4);
        f.Speed=f.Depth==0?6f+rng.Next(4):f.Depth==1?11f+rng.Next(5):16f+rng.Next(6);
        f.Drift=f.Depth==0?1.6f:f.Depth==1?2.6f:3.4f;
        f.Phase=(float)rng.NextDouble()*6.28f;
        f.Spin=(float)rng.NextDouble()*6.28f;
        f.X=rng.Next(W);
        f.Y=anywhere?rng.Next(H):-rng.Next(16);
        flakes[i]=f;
    }
    void LoadLayers(){
        for(int n=0;n<layers.Length;n++){
            layers[n]=new int[W*H];
            string path=Path.Combine("art","title",LayerFiles[n]);
            if(!File.Exists(path)){
                if(n==0)for(int i=0;i<W*H;i++)layers[n][i]=unchecked((int)0xFF080A0E);
                continue;
            }
            try{
                using(var ms=new MemoryStream(File.ReadAllBytes(path)))
                using(var src=new Bitmap(ms)){
                    for(int y=0;y<H;y++)for(int x=0;x<W;x++){
                        Color c=src.GetPixel(Math.Min(src.Width-1,x),Math.Min(src.Height-1,y));
                        if(n>0&&c.A<16)layers[n][y*W+x]=0;
                        else layers[n][y*W+x]=unchecked((int)0xFF000000)|(c.R<<16)|(c.G<<8)|c.B;
                    }
                }
            }catch(Exception){
                if(n==0)for(int i=0;i<W*H;i++)layers[n][i]=unchecked((int)0xFF080A0E);
            }
        }
    }
    void BuildLight(){
        for(int y=0;y<H;y++)for(int x=0;x<W;x++){
            int i=y*W+x;
            int dx=x-SkyX,dy=y-SkyY;
            int dist=(int)Math.Sqrt(dx*dx+dy*dy);
            sky[i]=(byte)(dist<4?255:dist<8?210:dist<14?150:dist<22?90:dist<32?40:0);
            int wx=x-WarmX,wy=y-WarmY;
            int wd=wx*wx+wy*wy;
            warm[i]=(byte)(wd<4?255:wd<12?190:wd<28?110:wd<56?50:wd<90?18:0);
        }
    }
    public void Compose(){
        shift[1]=Pulse(0.11,1);
        shift[2]=Pulse(0.07,1);
        shift[5]=Pulse(0.05,1);
        shift[6]=Pulse(0.035,2);
        for(int i=0;i<W*H;i++){Frame[i]=layers[0][i];solid[i]=0;layerAt[i]=0;}
        for(int n=1;n<layers.Length;n++)Blit(layers[n],shift[n],n);
        int flicker=((int)(time*7))%5;
        int warmAdd=flicker==0?22:flicker==2?-8:flicker==4?10:0;
        int breath=((int)(time*0.8))%3;
        for(int y=0;y<H;y++){
            int row=y*W;
            for(int x=0;x<W;x++){
                int i=row+x;
                int c=Frame[i];
                if(solid[i]==0){
                    int glow=sky[i];
                    if(glow>0){
                        int lift=glow/7+(breath==0?6:0);
                        c=Lift(c,lift,lift,lift+4);
                    }
                    if(OpenShaft(x,y)){
                        int dist=Math.Abs(x-SkyX)+Math.Abs(y-SkyY);
                        int shaft=Math.Max(0,18-dist/6);
                        if(shaft>0)c=Lift(c,shaft,shaft,shaft+2);
                    }
                }else if(FacesLight(x,y)&&(layerAt[i]==3||layerAt[i]==1||layerAt[i]==2)){
                    int lift=layerAt[i]==3?34:16;
                    c=Lift(c,lift,lift+2,lift+4);
                }
                int wv=warm[i];
                if(wv>0){
                    int add=wv/6+warmAdd;
                    if(add>0)c=Lift(c,add,add*2/3,add/4);
                }
                c=Vignette(c,x,y);
                Frame[i]=c;
            }
        }
        int core=flicker==0?36:18;
        for(int y=WarmY-1;y<=WarmY+1;y++)for(int x=WarmX-1;x<=WarmX+1;x++){
            if((uint)x>=(uint)W||(uint)y>=(uint)H)continue;
            Frame[y*W+x]=Lift(Frame[y*W+x],core,core*2/3,core/3);
        }
    }
    int Pulse(double rate,int amp){
        double s=Math.Sin(time*rate);
        if(s>0.45)return amp;
        if(s<-0.45)return -amp;
        return 0;
    }
    void Blit(int[] layer,int dx,int id){
        for(int y=0;y<H;y++){
            int row=y*W;
            for(int x=0;x<W;x++){
                int sx=x-dx;
                if(sx<0)sx=0;else if(sx>=W)sx=W-1;
                int c=layer[row+sx];
                if(c==0)continue;
                Frame[row+x]=c;
                solid[row+x]=1;
                layerAt[row+x]=(byte)id;
            }
        }
    }
    bool FacesLight(int x,int y){
        int stepX=SkyX==x?0:(SkyX>x?1:-1);
        int stepY=SkyY==y?0:(SkyY>y?1:-1);
        int nx=x+stepX,ny=y+stepY;
        if((uint)nx>=(uint)W||(uint)ny>=(uint)H)return false;
        return solid[ny*W+nx]==0;
    }
    bool OpenShaft(int x,int y){
        if(y<=SkyY)return false;
        int dx=x-SkyX,dy=y-SkyY;
        if(dx*dx*3>dy*dy)return false;
        int steps=Math.Max(Math.Abs(dx),dy);
        if(steps<8||steps>70)return false;
        for(int s=4;s<steps;s+=2){
            int px=SkyX+dx*s/steps;
            int py=SkyY+dy*s/steps;
            if((uint)px<(uint)W&&(uint)py<(uint)H&&solid[py*W+px]!=0)return false;
        }
        int edge=Math.Min(steps-8,70-steps);
        return edge>4;
    }
    static int Vignette(int c,int x,int y){
        int left=x<90?(90-x)/3:0;
        int edge=0;
        if(x<10)edge=10-x;else if(x>W-11)edge=x-(W-11);
        if(y<8)edge=Math.Max(edge,8-y);else if(y>H-9)edge=Math.Max(edge,y-(H-9));
        int dark=left+edge*2;
        if(dark<=0)return c;
        int r=Math.Max(0,((c>>16)&255)-dark);
        int g=Math.Max(0,((c>>8)&255)-dark);
        int b=Math.Max(0,(c&255)-dark);
        return unchecked((int)0xFF000000)|(r<<16)|(g<<8)|b;
    }
    void BuildSprites(){
        for(int depth=0;depth<3;depth++)
            for(int shape=0;shape<4;shape++)
                for(int light=0;light<3;light++)
                    sprites[(depth*4+shape)*3+light]=MakeSprite(depth,shape,light);
    }
    Bitmap MakeSprite(int depth,int shape,int light){
        int core=depth==0?7:depth==1?11:18;
        int blur=depth==0?2:depth==1?2:4;
        int pad=blur+3;
        int w=core+pad*2,h=core+pad*2+(depth==2?5:3);
        var raw=new int[w*h];
        var local=new Random(40+depth*9+shape*3+light);
        int cx=w/2,cy=pad+core/2;
        int blobs=3+shape;
        for(int b=0;b<blobs;b++){
            int bx=cx+local.Next(-core/3,core/3+1);
            int by=cy+local.Next(-core/3,core/3+1);
            int rx=2+local.Next(Math.Max(2,core/3));
            int ry=2+local.Next(Math.Max(2,core/2));
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int dx=x-bx,dy=y-by;
                if(dx*dx*ry*ry+dy*dy*rx*rx<=rx*rx*ry*ry){
                    int a=depth==0?170:depth==1?230:140;
                    raw[y*w+x]=Math.Max(raw[y*w+x],a);
                }
            }
        }
        var smeared=new int[w*h];
        int smear=depth==2?4:2;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int sum=0,n=0;
            for(int k=0;k<=smear;k++){
                int sy=y-k;
                if(sy<0)continue;
                sum+=raw[sy*w+x];n++;
            }
            smeared[y*w+x]=n==0?0:sum/n;
        }
        var blurred=Blur(smeared,w,h,blur);
        var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb);
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int a=blurred[y*w+x];
            if(a<=0){bmp.SetPixel(x,y,Color.FromArgb(0,0,0,0));continue;}
            int r=8,g=9,b=11;
            if(light==1){
                int edge=(x*2+(h-y))/3;
                r=Math.Min(255,18+edge);g=Math.Min(255,22+edge);b=Math.Min(255,28+edge+8);
            }else if(light==2){
                r=Math.Min(255,48+a/6);g=Math.Min(255,26+a/10);b=14;
            }
            bmp.SetPixel(x,y,Color.FromArgb(Math.Min(255,a),r,g,b));
        }
        return bmp;
    }
    static int[] Blur(int[] src,int w,int h,int radius){
        var tmp=new int[w*h];
        var dst=new int[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int sum=0,n=0;
            for(int k=-radius;k<=radius;k++){
                int xx=x+k;if(xx<0||xx>=w)continue;
                sum+=src[y*w+xx];n++;
            }
            tmp[y*w+x]=sum/Math.Max(1,n);
        }
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            int sum=0,n=0;
            for(int k=-radius;k<=radius;k++){
                int yy=y+k;if(yy<0||yy>=h)continue;
                sum+=tmp[yy*w+x];n++;
            }
            dst[y*w+x]=sum/Math.Max(1,n);
        }
        return dst;
    }
    static int Lift(int c,int dr,int dg,int db){
        int r=Math.Min(255,((c>>16)&255)+dr);
        int g=Math.Min(255,((c>>8)&255)+dg);
        int b=Math.Min(255,(c&255)+db);
        return unchecked((int)0xFF000000)|(r<<16)|(g<<8)|b;
    }
    public static int CoverScale(int winW,int winH){
        int scale=1;
        while(W*scale<winW||H*scale<winH)scale++;
        return scale;
    }
    public void Present(Graphics g,int winW,int winH){
        Compose();
        g.Clear(Color.Black);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.CompositingMode=CompositingMode.SourceCopy;
        int scale=CoverScale(winW,winH);
        int dw=W*scale,dh=H*scale;
        int ox=(winW-dw)/2,oy=(winH-dh)/2;
        g.DrawImage(image,new Rectangle(ox,oy,dw,dh),0,0,W,H,GraphicsUnit.Pixel);
        g.CompositingMode=CompositingMode.SourceOver;
        DrawAsh(g,winW,winH,ox,oy,scale);
    }
    void DrawAsh(Graphics g,int winW,int winH,int ox,int oy,int scale){
        g.InterpolationMode=InterpolationMode.HighQualityBilinear;
        g.PixelOffsetMode=PixelOffsetMode.HighQuality;
        for(int i=0;i<flakes.Length;i++){
            Flake f=flakes[i];
            int gx=(int)f.X,gy=(int)f.Y;
            if(gx>=quietX0&&gx<=quietX1&&gy>=quietY0&&gy<=quietY1)continue;
            int light=0;
            if((uint)gx<(uint)W&&(uint)gy<(uint)H){
                if(sky[gy*W+gx]>40||OpenShaft(gx,gy))light=1;
                else if(warm[gy*W+gx]>40)light=2;
            }
            int turn=((int)(f.Spin*1.2)+f.Shape)&3;
            Bitmap sprite=sprites[(f.Depth*4+turn)*3+light];
            float size=scale*(f.Depth==0?0.72f:f.Depth==1?1.05f:1.7f);
            float dw=sprite.Width*size*0.26f;
            float dh=sprite.Height*size*0.26f;
            float x=ox+f.X*scale-dw/2f;
            float y=oy+f.Y*scale-dh/2f;
            if(x>winW||y>winH||x+dw<0||y+dh<0)continue;
            g.DrawImage(sprite,x,y,dw,dh);
        }
    }
    public void SaveFrame(string path,int scale){
        Compose();
        using(var big=new Bitmap(W*scale,H*scale))
        using(var g=Graphics.FromImage(big)){
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.DrawImage(image,new Rectangle(0,0,W*scale,H*scale),0,0,W,H,GraphicsUnit.Pixel);
            DrawAsh(g,W*scale,H*scale,0,0,scale);
            big.Save(path,ImageFormat.Png);
        }
    }
}
