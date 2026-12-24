// Offline sprite importer. Each frame has a common origin at (96,166).
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
class PackAtlas{
    static Color Palette(int a,int b,int c){
        int rank=int.MaxValue;Color choice=Color.Black;
        foreach(Color q in hues){
            int dr=q.R-a,dg=q.G-b,db=q.B-c;
            int t=2*dr*dr+3*dg*dg+db*db;
            if(t<rank){rank=t;choice=q;}
        }
        return choice;
    }
    static Color[] hues=Array.ConvertAll(("272330 37303a 473840 564446 654e49 765b50 926f5a a78265 bf9672 d5ad82 e5c99b f9e2b8 "+
        "833e34 9e4d36 b8623e c57a46 e29653 f7b653 6a6037 908244 a59654 5d674a 788056 "+
        "353c44 464956 575962 737179 938986 b6a493 355257 497075 61948c 86b49f 66d5bc fff299").Split(' '),
        t=>Color.FromArgb(255,Color.FromArgb(Convert.ToInt32(t,16))));
    static int Snap(double v){return Math.Min(255,Math.Max(0,(int)Math.Round(v/7)*7));}
    static void Store(Bitmap sheet,Bitmap src,int idx,int x,int y,int w,int h,int wide,int high,int inset){
        int span=1;
        wide/=span;high/=span;
        using(var cel=new Bitmap(wide,high)){
            using(var g=Graphics.FromImage(cel)){
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode=PixelOffsetMode.Half;
                g.DrawImage(src,new Rectangle(0,0,wide,high),x,y,w,h,GraphicsUnit.Pixel);
            }
            for(int j=0;j<high;j++)for(int i=0;i<wide;i++){
                var c=cel.GetPixel(i,j);if(c.A<124)continue;
                int v=(c.R*3+c.G*6+c.B)/10;
                int r=Snap(11+.79*c.R+.13*v),gg=Snap(12+.82*c.G+.11*v),b=Snap(23+.78*c.B+.11*v);
                var paint=Palette(r,gg,b);
                // Simplify isolated noise into contiguous clusters, preserving bright signals.
                if(v<192&&i>0&&i+1<wide&&j>0&&j+1<high){
                    int n=0,rr=0,gr=0,br=0;
                    for(int x1=i-1;x1<=i+1;x1++)for(int y1=j-1;y1<=j+1;y1++){
                        var u=cel.GetPixel(x1,y1);
                        if(u.A<140||Math.Abs((u.R*3+u.G*6+u.B)/10-v)>58)continue;
                        rr+=u.R;gr+=u.G;br+=u.B;n++;
                    }
                    if(n>3)paint=Palette((2*r+4*rr/n)/6,(2*gg+4*gr/n)/6,(2*b+4*br/n)/6);
                }
                for(int u=0;u<span;u++)for(int t=0;t<span;t++)sheet.SetPixel(96-wide*span/2+i*span+u,196*idx+166+inset-high*span+j*span+t,paint);
            }
        }
    }
    static void Main(){
        var s=new Bitmap(192,196*18);
        using(var a=new Bitmap("source/atlas/settlement.png")){
            Store(s,a,0,0,0,410,410,131,116,18);
            Store(s,a,1,424,0,396,405,118,115,16);
            Store(s,a,2,829,0,416,401,144,126,17);
            Store(s,a,3,2,419,407,378,120,101,15);
            Store(s,a,4,420,416,404,366,70,53,10);
            Store(s,a,5,839,404,415,402,96,92,8);
            Store(s,a,6,0,800,398,450,158,177,13);
            Store(s,a,7,400,796,436,457,188,186,20);
            Store(s,a,8,838,804,416,449,152,151,15);
        }
        using(var a=new Bitmap("source/atlas/fittings.png")){
            Store(s,a,9,3,10,412,382,122,95,8);
            Store(s,a,10,419,4,406,376,91,75,9);
            Store(s,a,11,845,54,394,289,42,24,4);
            Store(s,a,12,5,490,406,299,38,24,5);
            Store(s,a,13,447,400,363,407,71,79,6);
            Store(s,a,14,836,351,412,462,139,162,10);
            Store(s,a,15,12,824,391,396,78,72,7);
            Store(s,a,16,417,813,414,413,79,72,9);
            Store(s,a,17,841,837,410,383,29,26,5);
        }
        s.Save("art/expedition/divide.png",ImageFormat.Png);
    }
}