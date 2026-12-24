using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

// Title atmosphere. The city, fog, shafts and warm pulse stay on a 320x180
// pixel grid. Ash is drawn later from pre-blurred sprites at window size.
sealed class TitleScene : IDisposable {
    public const int W=320,H=180;
    public readonly int[] Frame=new int[W*H];
    readonly int[] bg=new int[W*H];
    readonly byte[] sky=new byte[W*H];
    readonly byte[] warm=new byte[W*H];
    readonly byte[] shaft=new byte[W*H];
    readonly Flake[] flakes=new Flake[86];
    readonly Bitmap image;
    readonly GCHandle hold;
    readonly Random rng=new Random(11);
    readonly Bitmap[] sprites=new Bitmap[3*4*3];
    double time;
    int quietX0,quietY0,quietX1,quietY1;
    public const int SkyX=248,SkyY=28;
    public const int WarmX=211,WarmY=132;
    struct Flake {
        public float X,Y,Speed,Drift,Phase,Spin;
        public int Depth,Shape;
    }
    public TitleScene(){
        hold=GCHandle.Alloc(Frame,GCHandleType.Pinned);
        image=new Bitmap(W,H,W*4,PixelFormat.Format32bppRgb,hold.AddrOfPinnedObject());
        LoadBackground();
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
    void LoadBackground(){
        string path="art/title/dead-city.png";
        if(!File.Exists(path)){
            for(int i=0;i<bg.Length;i++)bg[i]=unchecked((int)0xFF101418);
            return;
        }
        try{
            using(var ms=new MemoryStream(File.ReadAllBytes(path)))
            using(var src=new Bitmap(ms)){
                for(int y=0;y<H;y++)for(int x=0;x<W;x++){
                    Color c=src.GetPixel(Math.Min(src.Width-1,x),Math.Min(src.Height-1,y));
                    bg[y*W+x]=unchecked((int)0xFF000000)|(c.R<<16)|(c.G<<8)|c.B;
                }
            }
        }catch(Exception){
            for(int i=0;i<bg.Length;i++)bg[i]=unchecked((int)0xFF101418);
        }
    }
    void BuildLight(){
        for(int y=0;y<H;y++)for(int x=0;x<W;x++){
            int i=y*W+x;
            int dx=x-SkyX,dy=y-SkyY;
            int dist=(int)Math.Sqrt(dx*dx+dy*dy);
            int s=Math.Max(0,220-dist*2);
            sky[i]=(byte)(s<40?0:s<90?48:s<140?96:s<180?160:220);
            int wx=x-WarmX,wy=y-WarmY;
            int wd=wx*wx+wy*wy;
            warm[i]=(byte)(wd<10?220:wd<28?140:wd<64?70:wd<120?28:0);
            // A few stepped shafts falling from the cloud break, not a full-screen hatch.
            int along=(x-SkyX)+(y-SkyY);
            int across=(x-SkyX)-(y-SkyY);
            int band=((across%54)+54)%54;
            shaft[i]=(byte)(band<8&&along>8&&y>SkyY-2&&x>150?1:0);
        }
    }
    public void Compose(){
        int fogShift=((int)(time*3))%W;
        int breath=((int)(time*0.7))%3;
        int drift=((int)(time*0.35))%6;
        int pulse=((int)(time*1.6))%4;
        int warmBoost=pulse==0?18:pulse==2?-10:0;
        for(int y=0;y<H;y++){
            int row=y*W;
            for(int x=0;x<W;x++){
                int i=row+x;
                int c=bg[i];
                int fog=FogAt(x,y,fogShift);
                if(fog>0)c=StepToward(c,unchecked((int)0xFF8A9098),fog);
                int sx=(x+drift)%W;
                if(shaft[y*W+sx]!=0&&sky[i]>40){
                    int lift=breath==0?16:breath==1?28:12;
                    c=Lift(c,lift,lift,lift+4);
                }
                int wv=warm[i];
                if(wv>0){
                    int add=wv/8+warmBoost;
                    if(add>0)c=Lift(c,add,add/2,add/5);
                }
                Frame[i]=c;
            }
        }
        DrawWarmCore(pulse);
    }
    int FogAt(int x,int y,int shift){
        if(y<36||y>150)return 0;
        int band=(y/7+((x+shift)/18))&3;
        if(band==0)return y>90?10:6;
        if(band==2&&y>70)return 8;
        return 0;
    }
    void DrawWarmCore(int pulse){
        int lift=pulse==0?28:pulse==1?12:pulse==2?4:16;
        for(int y=WarmY-1;y<=WarmY+1;y++)for(int x=WarmX-1;x<=WarmX+2;x++){
            if((uint)x>=(uint)W||(uint)y>=(uint)H)continue;
            Frame[y*W+x]=Lift(Frame[y*W+x],lift,lift/2,lift/6);
        }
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
        int w=core+pad*2,h=core+pad*2+ (depth==2?5:3);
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
        // Slight motion smear downward, the direction the ash falls.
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
                // Cold edge, stronger toward the upper right of the sprite.
                int edge=(x*2+ (h-y))/3;
                r=Math.Min(255,8+edge);g=Math.Min(255,10+edge);b=Math.Min(255,14+edge+4);
            }else if(light==2){
                r=Math.Min(255,28+a/8);g=Math.Min(255,16+a/14);b=12;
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
    static int StepToward(int c,int target,int amount){
        int r=(c>>16)&255,g=(c>>8)&255,b=c&255;
        int tr=(target>>16)&255,tg=(target>>8)&255,tb=target&255;
        r+=(tr-r)*amount/255;g+=(tg-g)*amount/255;b+=(tb-b)*amount/255;
        return unchecked((int)0xFF000000)|(r<<16)|(g<<8)|b;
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
        int drift=((int)(time*0.35))%6;
        int breath=((int)(time*0.7))%3;
        for(int i=0;i<flakes.Length;i++){
            Flake f=flakes[i];
            int gx=(int)f.X,gy=(int)f.Y;
            if(gx>=quietX0&&gx<=quietX1&&gy>=quietY0&&gy<=quietY1)continue;
            int light=0;
            if((uint)gx<(uint)W&&(uint)gy<(uint)H){
                int sx=(gx+drift)%W;
                if(shaft[gy*W+sx]!=0&&sky[gy*W+gx]>40&&breath!=2)light=1;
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
