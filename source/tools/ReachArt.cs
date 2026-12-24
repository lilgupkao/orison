// Original Stillmere scenery atlas compiler. Coordinates are integer world pixels.
// Standalone .NET Framework program. Run from the game root.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

partial class ReachArt {
 static Bitmap canvas,mask; static Graphics g;static int X,Y;
 static Random dice;static bool deep;
 static int R(int n){return dice.Next(n);}
 static int D(int n){return R(2*n+1)-n;}
 static Color C(string s){return Color.FromArgb(Convert.ToInt32(s.Length==6?"ff"+s:s,16));}
 static void Begin(int w,int h,int rows,int cols=1){
  canvas=new Bitmap(w*cols,h*rows);g=Graphics.FromImage(canvas);
  g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.None;
  g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
 }
 static void Save(string name){g.Dispose();canvas.Save("art/expedition/"+name+".png",ImageFormat.Png);canvas.Dispose();}
 static void L(string c,int x,int y,int a,int b,int w=1){using(var p=new Pen(C(c),w))g.DrawLine(p,X+x,Y+y,X+a,Y+b);}
 static void B(string c,int x,int y,int w,int h){using(var p=new SolidBrush(C(c)))g.FillRectangle(p,X+x,Y+y,w,h);}
 static void P(string c,params int[] a){
  var q=new Point[a.Length/2];for(int j=0;j<q.Length;j++)q[j]=new Point(X+a[j*2],Y+a[j*2+1]);
  using(var p=new SolidBrush(C(c)))g.FillPolygon(p,q);
 }
 static void E(string c,int x,int y,int a,int b){using(var p=new SolidBrush(C(c)))g.FillEllipse(p,X+x-a,Y+y-b,a*2,b*2);}
 static string[] stone,leaf,iron,dirt;
 static string ink,lit,rust,hot,shine;
 static void Zone(int z){
  deep=z==1;
  stone=(deep?"100f20 1a1931 25223d 2a3252 33546a 467e86 70afa0":"453037 634241 865546 a66b4c bb8860 d5a873 f0ce95").Split();
  leaf=(deep?"10182d 113043 185054 227571 40a18a 75dac1":"373833 515432 767439 949140 b7a24e e6bf60").Split();
  iron=(deep?"100f21 1c1a31 312642 413650 29516a 387886 76b9ad":"302636 443644 5c4646 806052 a48064 d7b784 f8dda6").Split();
  dirt=(deep?"51111124 432e5360 53406679 8c30525d":"54483337 58846748 69c89d64 71e6c17d").Split();
  ink=iron[0];lit=deep?"77f6cf":"fff0b3";rust=deep?"95314a":"a0412a";hot=deep?"ff8050":"e07038";shine=deep?"ffdd83":"ffd075";
 }
 static void Rock(int x,int y,int r){
  int h=Math.Max(2,r*2/3);
  E("5c170e23",x+2,y,r+1,h/2+1);
  P(stone[1],x-r,y,x-r/2,y-h,x+r/2,y-h-1,x+r,y-1,x+1,y+2);
  P(stone[3],x-r,y,x-r/2,y-h,x+1,y-h+1,x-1,y+1);
  P(stone[5],x-r,y-h/2,x-r/2,y-h,x+r/2,y-h-1,x+1,y-h/2);
 }
 static void Vine(int x,int y,int len){
  for(int i=0;i<len;i++){
   if(R(6)==0)x+=D(1);
   B(leaf[0],x,y+i,2,1);
   if(i%2==0)B(leaf[R(4)+1],x-1+R(3),y+i,1+R(3),2);
  }
 }
 static void Grass(int x,int y,int h,int frame=0){
  E(dirt[0],x,y,h,2);
  int wind=new[]{0,1,2,1,0,-1}[frame];
  for(int j=0;j<13;j++){
   int a=D(h),v=y+D(2),w=x+a/2;
   L(leaf[R(3)+1],w,v,w+a/2+wind,v-2-R(h));
   if(j%4==0)B(leaf[4],w+a/2+wind,v-h+1,2,1);
  }
 }
 static void Foliage(int x,int y,int w,int h,int k){
  for(int n=0;n<25;n++){
   int a=D(w),b=D(h);
   if(a*a*h*h+b*b*w*w>w*w*h*h)continue;
   E(leaf[k],x+a,y+b,2+R(5),2+R(3));
   B(leaf[Math.Min(5,k+1)],x+a-1,y+b-2,2+R(3),1);
  }
 }
 static void Drift(int x,int y,int w,int h){
  for(int i=0;i<135;i++){
   int u=(D(w)+D(w))/2,v=(D(h)+D(h))/2;
   E(dirt[R(4)],x+u,y+v,2+R(12),1+R(4));
  }
 }
 static void Mark(int x,int y,int val){mask.SetPixel(X+x,Y+y,Color.FromArgb(val,val,val));}
 static void Shelf(int type){
  bool pool=type==2||type==3;
  int depth=type==1?39:31;
  Drift(0,0,134,74);
  int[] floors=new int[224],toes=new int[224];
  int fracture=0,tone=1;
  for(int x=-111;x<=111;x++){
   double m=Math.Max(0,1-Math.Pow(Math.Abs(x)/112.0,2));
   if(R(9)==0||x==-111){fracture=D(3);tone=1+R(3);}
   int lip=(int)(-16-Math.Abs(x)*.18+Math.Sin(x*.08)*3+Math.Sin(x*.155)*1.5)+fracture;
   if(type==0&&Math.Abs(x)<28)lip=-16;
   int h=(int)(depth*Math.Min(1,m*1.6))+(int)(m*Math.Sin(x*.28)*2);
   int back=(int)(lip-m*(pool?29:47)+D(2)),foot=lip+h;
   floors[x+111]=lip;toes[x+111]=foot;
   for(int y=back;y<lip;y++){
    int n=lip-y;
    int v=(int)(Math.Sin((x+y)*.1)+Math.Cos(y*.42+Math.Sin(x*.13))+D(1)*.48);
    string col=stone[Math.Min(6,Math.Max(2,(deep?3:5)+v))];
    if(n<6&&pool)col=leaf[2+R(2)];
    else if(y-back<12||m<.25)col=(y-back<4?"2a":y-back<8?"58":"90")+col;
    B(col,x,y,1,1);Mark(x,y,90);
   }
   B("49211124",x,foot,1,3+R(6));B("66201126",x,foot,1,3);
   for(int y=lip;y<=foot;y++){
    int v=tone-(y>foot-7?1:0)+(y<lip+4?1:0);
    if(x%17==0&&y>lip+2)v--;
    if(y==lip||y==lip+1&&R(3)==0)v=pool?4:6;
    if(y==lip+8&&R(3)!=0)v--;
    B(stone[Math.Max(0,v)],x,y,1,1);
    if(h>5)Mark(x,y,255);
   }
  }
  for(int n=0;n<105;n++){
   int x=D(105),y=floors[x+111];
   if(n<50)Rock(x,toes[x+111]+D(3)+2,2+R(6));
   else{B(stone[4],x,y-4-R(10),2+R(6),1); if(R(4)==0)Grass(x,y,3+R(5));}
   if(pool&&R(4)==0)Vine(x,y,6+R(16));
  }
  if(type==0){
   // A broad stair aligned to the two axes of the world. The far end cuts into the lip.
   for(int i=0;i<17;i++){
    int x=-2*i,y=-19+3*i;
    P(stone[1],x-21,y-7,x+21,y+14,x+21,y+17,x-21,y-4);
    P(stone[5],x-23,y-8,x-20,y-10,x+22,y+11,x+19,y+13);
    L(stone[6],x-22,y-8,x+19,y+12);
    for(int j=-19;j<=18;j++)for(int k=-1;k<4;k++)Mark(x+j,y+j/2+k,90);
    if(i%4==0)for(int j=-1;j<=1;j+=2)Box(x+j*21,y+j*10+2,5,5,6,stone);
   }
  }
  if(pool){
   int cx=type==2?16:-28;
   for(int y=-17;y<=19;y++){
    int w=(int)(Math.Sqrt(Math.Max(0,1-y*y/370.0))*(60+4*Math.Sin(y*.21)));
    int l=cx-w+D(2)+(int)(9*Math.Cos(y*.23)),r=cx+w+D(2)+(int)(6*Math.Sin(y*.42));
    for(int x=l;x<=r;x++){
     int d=Math.Min(Math.Min(x-l,r-x),19-Math.Abs(y));
     string[] water=deep?lake2:lake;
     B(water[d<2?0:d<4?1:d<7?2:d<10+Math.Sin(x*.15)*2?3:4],x,y+30,1,1);
     if(d>2)Mark(x,y+30,255);
    }
    if(R(3)==0)Grass(l,y+30,4+R(6));
    if(R(2)==0)Rock(r,y+30,3+R(6));
   }
   for(int i=0;i<35;i++)B("7184e6ca",cx+D(48),30+D(14),2+R(7),1);
   for(int i=0;i<24;i++){int x=cx+D(66);if(Math.Abs(x-cx)>42)Grass(x,32+D(17),4+R(7));}
   int top=floors[cx+111];
   // Feed the falls from a cleft in the rock or a barred drainage gallery.
   if(deep){
    top=-17;
    for(int i=-20;i<=20;i++){
     int h=(int)Math.Sqrt(400-i*i);
     B(stone[2],cx+i,-13-h,1,20+h);
     B(iron[4],cx+i,-13-h,1,3);
     if(Math.Abs(i)<15){
      int v=(int)Math.Sqrt(225-i*i);
      B(i%5==0?iron[3]:ink,cx+i,-12-v,1,17+v);
     }
    }
    for(int j=-1;j<=1;j+=2){
     Pipe(cx+j*17,4,cx+j*17,-17,3);
     for(int n=0;n<6;n++)Rock(cx+j*(17+R(14)),R(14),3+R(7));
    }
   }else{
    for(int i=23;i>=0;i--){
     int a=cx+(int)(i*.47*Math.Sin(i*.18)),w=9-i/5;
     B(lake[1],a-w-2,top-i,w*2+5,2);
     B(lake[3],a-w,top-i,w*2+1,2);
     if(i%3==0)B("85cfefd8",a+D(4),top-i,3,1);
     if(i%4==0)for(int j=-1;j<=1;j+=2){
      int u=a+j*(w+3+R(6));
      Rock(u,top-i,5+R(6));
      Foliage(u+j*6,top-i,6,4,2);
     }
    }
    for(int j=-1;j<=1;j+=2)for(int n=0;n<7;n++){
     int u=cx+j*(12+R(13));
     Rock(u,top+10+D(7),3+R(9));Vine(u,top+4,9+R(11));
     Rock(u,15+D(4),4+R(7));
    }
   }
   for(int i=-12;i<=12;i++)for(int j=top;j<20;j++)Mark(cx+i,j,255);
   for(int j=0;j<5;j++)E("5697eac8",cx+D(10),22+D(2),10+R(8),2);
   for(int i=-9;i<=9;i++){
    int y=top-1+R(2);
    B((deep?lake2:lake)[Math.Abs(i)>6?3:1+R(2)],cx+i,y,1,21-y+R(3));
    if(R(3)==0)B(deep?"9c79e5d6":"bdfff2d0",cx+i,y,1,9+R(21));
    E(deep?"6dd4c5":"c1dfba",cx+i,21+D(2),2+R(3),1+R(2));
   }
  }
 }
 static string[] lake="727443 98af6c 6e9a72 44816c 30625d".Split(),lake2="235569 42798a 236773 165465 12354f".Split();

 static void Box(int x,int y,int w,int d,int h,string[] a){
  P(a[3],x-w,y-w/2,x,y,x,y-h,x-w,y-w/2-h);
  P(a[1],x,y,x+d,y-d/2,x+d,y-d/2-h,x,y-h);
  P(a[5],x-w,y-w/2-h,x,y-h,x+d,y-d/2-h,x+d-w,y-(w+d)/2-h);
  L(a[6],x-w,y-w/2-h,x,y-h);L(a[4],x,y-h,x+d,y-d/2-h);
  L(a[0],x,y,x+d,y-d/2);
 }
 static void Wire(int x,int y,int a,int b,int sag){
  int n=Math.Max(1,Math.Abs(x-a)+Math.Abs(y-b));
  for(int i=0;i<n;i++){
   double t=i/(double)n;
   B(ink,x+(a-x)*i/n,y+(b-y)*i/n+(int)(4*sag*t*(1-t)),2,1);
  }
 }
 static void Mast(int x,int y,int h){
  B(ink,x-1,y-h,2,h);B(iron[3],x-2,y-h/2,3,h/2);
  L(iron[5],x-7,y-h+6,x+7,y-h+6);B(hot,x-1,y-h,3,3);B(shine,x-1,y-h,1,1);
 }
 static void Tank(int x,int y,int r,int h){
  int u=r/2;
  E(ink,x,y,r+1,u+1);
  for(int i=0;i<h;i++){
   bool ring=i<4||i>h-4||i==h/2;
   E(iron[ring?1:3],x,y-i,r,u);
   for(int j=-r;j<r;j++){
    int v=(int)(u*Math.Sqrt(1-j*j/(double)(r*r)));
    int k=j<-r*.82?3:j<-r*.52?5:j<0?4:j<r*.36?3:2;
    B(iron[Math.Max(0,k-(ring?2:0))],x+j,y+v-i,1,1);
   }
  }
  E(iron[5],x,y-h,r,u);E(iron[3],x,y-h,r-3,u-2);
  E(iron[1],x,y-h,r/3,u/3);B(lit,x-2,y-h/3,3,1);
 }
 static void Pad(int style){
  Box(10,37,80,60,5,iron);
  int h=style==0?43:54;
  Box(10,32,80,60,h,iron);
  for(int j=0;j<4;j++){
   int a=8+j*14;
   P(iron[2],10+a,29-a/2,20+a,24-a/2,20+a,36-a/2-h,10+a,41-a/2-h);
   B(iron[4],10+a,40-a/2-h,1,h-11);
   for(int i=0;i<3;i++)L(ink,12+a,21-a/2-i*3,18+a,18-a/2-i*3);
  }
  for(int i=-68;i<9;i++){
   int y=27+i/2;
   B(iron[4],i,y-h+5,1,h-10);
   B(i%18==0?iron[2]:iron[3],i,y-7,1,7);
   if(i%18==0)B(iron[3],i,y-h+5,1,h-12);
   B(rust,i,y-h+10,1,4);
   if(i>-40&&i<-12){
    B(iron[1],i,y-30,1,31);B(ink,i,y-25,1,25);
    if(i<-36||i>-16)B(iron[5],i,y-26,1,26);
    if(i>-36&&i<-16)B(lit,i,y-28,1,2);
   }else if(i>-62&&i<-45||i>-9&&i<4){
    B(ink,i,y-24,1,15);
    if(i%6!=0)B(deep?lit:shine,i,y-21,1,8);
   }
  }
  Box(10,35-h,84,64,5,iron);
  for(int j=0;j<4;j++)L(iron[4],-62+14*j,-h-11+7*j,-12+14*j,-h-36+7*j);
  if(style==0){
   Tank(22,-44,18,23);Box(-19,-36,23,19,11,iron);Mast(-23,-53,35);
   Wire(-23,-81,24,-70,13);
  }else{
   Box(3,-39,47,38,31,iron);
   for(int j=-43;j<3;j++){B(ink,j,-61+j/2,1,11);if(j%9!=0)B(iron[5],j,-60+j/2,1,4);}
   Box(3,-68,50,42,4,iron);Mast(15,-91,26);
   Tank(38,-50,11,14);
  }
  for(int i=0;i<17;i++){int j=-70+R(79);if(j<-42||j>-10)Vine(j,26-h+j/2,5+R(18));}
  Foliage(-53,-h-4,15,4,2);
  for(int i=0;i<5;i++)Grass(15+i*8,30-i*4,6);
  Box(-57,0,14,10,9,stone);Box(-61,-9,7,8,6,stone);
 }
 static void Watch(){
  for(int j=-1;j<=1;j+=2){
   int x=j*22;
   Box(x,4,11,12,7,iron);
   L(ink,x,-3,9*j,-65,7);L(iron[4],x-2,-3,9*j-2,-65,2);
   L(iron[2],x,-11,-12*j,-50,2);
   B(rust,x-2,-11,5,4);
  }
  Box(6,-37,40,29,5,iron);
  for(int j=0;j<3;j++){
   Box(5,-43-8*j,33,24,8,iron);
   if(j==1)for(int i=-26;i<4;i++)B(i%9==0?iron[4]:ink,i,-61+i/2,1,9);
  }
  Box(6,-65,39,28,4,iron);Mast(-7,-84,30);
  Box(7,-73,12,13,6,iron);
  Wire(-7,-109,-33,-85,15);
  L(ink,19,-49,19,-9);L(ink,24,-51,24,-10);
  for(int i=0;i<9;i++)L(iron[3],19,-47+4*i,24,-49+4*i);
  B(shine,-24,-71,4,2);B(ink,-21,-67,2,20);
  P(rust,-19,-65,-3,-57,-8,-52,-3,-46,-19,-51);B(shine,-15,-58,4,3);
 }
 static void Pipe(int x,int y,int u,int v,int r){
  int length=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
  bool riser=x==u;
  for(int i=0;i<=length;i++){
   int a=x+i*(u-x)/length,b=y+i*(v-y)/length;
   int rim=(i+7)%27;
   int w=r+(rim<5?2:0);
   for(int j=-w;j<=w;j++){
    int t=j*16/w,k=t<-14?1:t<-11?4:t<-7?5:t<-3?4:t<5?3:t<12?2:1;
    if(rim==0||rim==4||i==0||i==length)k=0;
    else if(rim==1)k=Math.Min(6,k+1);
    else if(rim==3)k--;
    B(iron[k],a+(riser?j:0),b+(riser?0:j),1,1);
   }
   if(rim==2)B(iron[6],a-(riser?r/2:0),b-(riser?0:r/2),2,1);
  }
 }
 static void Duct(){
  // Pump house, paired pressure risers and return manifold.
  Box(1,21,62,60,8,iron);
  Box(3,-16,46,44,69,iron);
  for(int n=0;n<5;n++){
   int x=32+n*7;
   Pipe(x,-12-x/2,x,-90-x/2,3);
  }
  for(int j=0;j<3;j++){
   int x=-34+j*24,y=-Math.Abs(x)/2-5,h=112-Math.Abs(x)/3;
   Pipe(x,y,x,-h,10);
   Tank(x,-h,12,6);
   E(ink,x,-h-6,8,4);
   B(iron[5],x-6,-h-8,5,1);
   B(rust,x-7,-h+23,4,7);
  }
  Wire(-35,-95,39,-83,23);Wire(-35,-94,48,-91,36);
  Pipe(-57,-14,-57,-54,10);
  Pipe(-57,-54,1,-25,10);
  Pipe(1,-25,1,7,10);
  Pipe(11,-72,51,-52,9);Pipe(51,-52,51,-15,9);
  for(int j=0;j<4;j++){
   int x=new[]{-57,1,11,51}[j],y=new[]{-54,-25,-72,-52}[j];
   E(iron[1],x,y,10,10);E(iron[3],x-1,y-1,9,8);E(iron[4],x-3,y-3,6,5);
  }
  for(int i=0;i<4;i++)Wire(-43,-45,0,-21,16+i*3);
  E(ink,2,-12,9,9);E(rust,2,-12,7,7);E(ink,2,-12,5,5);
  L(hot,-2,-16,6,-8);L(hot,-2,-8,6,-16);B(lit,31,-31,5,2);
 }
 static void Rotor(int frame){
  int x=0,y=-60;
  // Recessed intake, a heavy lintel and inspection gantries.
  P(ink,-69,-16,-69,-121,-48,-137,53,-137,74,-125,74,-9,56,4,-45,4);
  P(iron[3],-69,-121,-48,-137,53,-137,74,-125,48,-118);
  B(iron[2],-65,-120,128,112);
  for(int i=-63;i<61;i+=13){
   B(iron[3],i,-119,11,112);B(iron[4],i,-119,2,112);
   B(ink,i,-119,10,4+(i+64)*7%18);
  }
  for(int j=-1;j<=1;j+=2){
   int a=j*60;
   Box(a,5,12,13,106,iron);Box(a,-99,14,15,8,iron);
   Pipe(a,-9,a,-98,4);
   for(int t=0;t<11;t++)L(iron[4],a-6,-95+t*8,a+5,-90+t*8);
   B(hot,a-3,-77,3,8);B(shine,a-3,-77,2,5);
   Wire(a,-117,j*28,-108,19);
   P(iron[2],a-6,-37,a+6,-37,a+j*12,3,a-7,5);
  }
  B(ink,-64,-121,126,7);B(iron[5],-64,-121,126,1);
  for(int t=-49;t<=49;t+=49){B(iron[2],t-10,-122,21,6);B(shine,t-6,-119,11,2);}
  E(ink,x,y,55,57);E(iron[4],x,y,52,55);E(iron[2],x,y,48,52);E(iron[5],x,y,45,49);E("0b141c",x,y,44,47);
  for(int i=-42;i<=42;i++){
   int v=(int)(46*Math.Sqrt(1-i*i/1849.0));
   B(i%8==0?iron[1]:iron[3],i,y-v,1,v*2);
   if(i%8!=0)B(iron[4],i,y+v/2,1,v/2);
   if(v>12)B(iron[5],i,y+v-3,1,2);
  }
  for(int j=0;j<32;j++){
   double t=j*Math.PI/16;
   E(j%4==0?iron[6]:iron[1],(int)(47*Math.Cos(t)),y+(int)(51*Math.Sin(t)),1,1);
  }
  for(int i=0;i<6;i++){
   double a=i*Math.PI/3+frame*Math.PI/48;
   Func<int,int,int> U=(r,s)=>(int)(r*Math.Cos(a)-s*Math.Sin(a));
   Func<int,int,int> V=(r,s)=>y+(int)((r*Math.Sin(a)+s*Math.Cos(a))*1.06);
   P(iron[1],U(7,-4),V(7,-4),U(39,-13),V(39,-13),U(42,5),V(42,5),U(11,5),V(11,5));
   P(ink,U(7,-3),V(7,-3),U(39,-13),V(39,-13),U(40,-4),V(40,-4),U(11,2),V(11,2));
   L(iron[6],U(10,5),V(10,5),U(41,5),V(41,5));
   L(iron[3],U(35,-8),V(35,-8),U(36,4),V(36,4),3);
  }
  E(ink,0,y,12,12);E(iron[4],0,y,10,10);E(iron[1],0,y,7,7);E(iron[3],0,y,5,5);B(iron[6],-3,y-4,4,1);
  Wire(-64,-119,32,-119,19);Wire(-46,-125,58,-120,14);
  B(ink,-54,-13,108,9);B(iron[5],-54,-13,108,2);
  for(int n=-42;n<45;n+=12)B(iron[3],n,-10,8,3);
  for(int i=0;i<9;i++){int a=i*12-49;B(ink,a,-30,2,18);B(lit,a,-30,2,1);}
  L(iron[5],-50,-29,48,-29);L(ink,-50,-24,49,-24);
  Box(33,2,15,11,9,iron);B(hot,24,-10,3,2);
 }
 static void Checkpoint(){
  // Two concrete piers carry a riveted sentry cabin over the clear span.
  for(int j=-1;j<=1;j+=2){
   int x=j*38;
   Box(x,8,16,18,9,iron);Box(x,-1,14,16,62,iron);
   P(iron[2],x-12,-62,x-3,-58,x-4,0,x-17,-6);
   L(iron[5],x-12,-62,x-17,-6,2);
   for(int n=0;n<6;n++)L(ink,x+3,-52+n*6,x+13,-57+n*6,3);
   L(iron[6],x,-53,x,-4);
   B(hot,x-10,-15,5,3);B(shine,x-10,-15,4,1);
   for(int t=0;t<4;t++)L(t%2==0?iron[4]:ink,x-15+t*3,-8,x-11+t*3,-13,2);
   Box(x,-58,16,18,12,iron);
   Mast(x-2,-75,j==1?16:25);
   L(iron[1],j*27,-32,j*14,-53,5);
   L(iron[5],j*25,-32,j*12,-53);
  }
  Wire(-39,-97,34,-88,20);
  P(iron[4],-53,-73,-37,-83,55,-83,41,-73);
  B(iron[2],-53,-73,95,24);B(ink,-53,-55,95,6);
  B(iron[5],-53,-73,95,2);B(iron[4],-53,-51,95,1);
  for(int i=-48;i<38;i+=7){
   if(Math.Abs(i)<15)continue;
   B(ink,i,-68,6,8);B(iron[4],i,-66,5,2);
  }
  for(int i=-18;i<=18;i+=36){B(shine,i-4,-48,8,1);B(hot,i-2,-47,5,1);}
  for(int j=0;j<2;j++)for(int i=0;i<15;i++)
   if(("111101101101111"+"111100111001111")[j*15+i]=='1')B(iron[6],-8+j*9+(i%3)*2,-69+2*(i/3),2,2);
  for(int n=0;n<3;n++)Wire(-48,-53,-16,-52,6+n*4);
 }
 static void ServiceFloor(){
  // Sunken cable trays and drain covers set into the isometric pavement.
  for(int i=-68;i<=68;i++){
   int y=36-Math.Abs(i)/2;
   B("95131620",i,y-10,1,11);B(iron[3],i,y-8,1,7);
   if(i%4!=0)B(ink,i,y-7,1,5);
   B(iron[4],i,y,1,1);
   if(Math.Abs(i)%26<3)B(iron[2],i,y-11,1,13);
  }
  Wire(-45,0,-66,7,10);Wire(-66,7,-38,19,5);
  for(int n=0;n<18;n++){int i=D(65);B(iron[2],i,40-Math.Abs(i)/2+D(2),2+R(4),1);}
 }
 static void Bastion(){
  for(int i=0;i<6;i++){
   int x=-47+i*19,y=x/2;
   Box(x,y,18,12,28,iron);Box(x,y-27,18,13,4,iron);
   P(iron[2],x-14,y-34,x-10,y-32,x-14,y,x-21,y-3);
   L(iron[5],x-14,y-33,x-21,y-3);
   L(rust,x-9,y-18,x-3,y-15,3);B(shine,x-9,y-23,2,2);
   if(i%2==0)Vine(x-4,y-32,14);
  }
 }
 static void Palm(int frame){
  for(int i=0;i<52;i++){
   int x=i*i/250;
   B(iron[2],x-3,-i,6,1);B(stone[i%5==1?4:3],x-4,-i,3,1);
  }
  for(int j=0;j<10;j++){
   double a=Math.PI*j/5;
   int u=10,v=-51;
   for(int i=0;i<30;i++){
    int x=10+(int)(Math.Cos(a)*i*1.22)+(i>14?new[]{0,1,2,1,0,-1}[frame]:0);
    int y=-51+(int)(Math.Sin(a)*i*.6-15*Math.Sin(i*.112)+i*.18);
    int l=1+(int)(Math.Sin(i*.105)*8);
    L(leaf[1],x,y,x-2,y+l);L(leaf[2+j%3],u,v,x,y,3);
    if(i%3!=0)L(leaf[2+j%2],x,y,x-2,y+l-2);
    if(i<22)L(leaf[4],u,v-1,x,y-1);
    u=x;v=y;
   }
  }
  E(stone[2],10,-48,3,4);Grass(0,0,8,frame);
 }


 static void Shrub(int t,int f){
  if(t==0){Palm(f);return;}
  if(t==1||t==4){
   for(int j=-1;j<=1;j++){
    L(ink,0,0,2,-25,6);L(iron[3],-2,0,0,-25,2);L(iron[2],0,-15,j*20,-36,3);
    Foliage(j*17,-34-7*(1-Math.Abs(j)),18,10,1);Foliage(j*17,-40-7*(1-Math.Abs(j)),15,8,2);
    Foliage(j*17-4+f/3,-45-7*(1-Math.Abs(j)),11,6,3);
   }
  }else if(t==2){
   for(int j=-1;j<2;j++){
    int h=14+R(16);B(leaf[0],j*6-2,-h,6,h);B(leaf[2],j*6-3,-h,4,h);B(leaf[4],j*6-2,-h,1,h);
    E(leaf[2],j*6,-h,3,4);B(hot,j*6,-h-5,3,2);
   }
  }else if(t==5){
   for(int j=0;j<8;j++){int x=D(16),h=R(14)+6;B(iron[4],x,-h,2,h);E(leaf[2],x,-h,5,3);B(leaf[5],x-3,-h-2,6,1);}
  }else{
   for(int j=0;j<7;j++)Grass(D(15),D(4),4+R(6),f);
   for(int j=0;j<9;j++)B(deep?lit:shine,D(17),-R(10),2,1);
  }
  for(int i=0;i<3;i++)Rock(D(12),D(3),2+R(4));
 }
 static void Art(){
  Begin(288,176,8);mask=new Bitmap(288,176*8);
  for(int j=0;j<8;j++){
   X=144;Y=176*j+94;Zone(j/4);dice=new Random(325+j);
   Shelf(j%4);
  }
  Save("shelves");mask.Save("art/expedition/grades.png",ImageFormat.Png);
  Begin(200,170,4);
  for(int i=0;i<4;i++){X=100;Y=i*170+124;Zone(i/2);Pad(i%2);}
  Save("refuge");
  Begin(160,180,8);
  for(int i=0;i<8;i++){
   X=80;Y=180*i+143;Zone(i/4);
   if(i%4==0)Watch();else if(i%4==1)Bastion();else if(i%4==2)Duct();
   else{Tank(-21,-17,21,42);Tank(12,0,26,38);Pipe(14,-39,14,-51,6);Pipe(14,-51,-22,-69,6);Mast(26,-43,44);Wire(27,-83,-28,-68,20);}
   for(int j=0;j<7;j++){int x=D(37);Rock(x,-Math.Abs(x)/3+4+D(2),2+R(5));}
  }
  Save("works");
  Zone(1);Begin(160,180,1);X=80;Y=143;Checkpoint();Save("checkpoint");
  Begin(160,96,1);X=80;Y=48;ServiceFloor();Save("trays");
  Begin(160,180,1,16);Zone(1);
  for(int f=0;f<16;f++){X=f*160+80;Y=143;Rotor(f);}Save("turbine");
  Begin(112,104,7,6);
  for(int i=0;i<7;i++)for(int f=0;f<6;f++){
   X=f*112+56;Y=i*104+91;Zone(i>=4?1:0);dice=new Random(131+i);
   if(i==4)leaf="230f25 471930 762239 a93e42 d6644b fc995b".Split();
   Shrub(i,f);
  }
  Save("grove");
  Begin(116,64,12);
  for(int i=0;i<12;i++){
   Zone(i/6);X=58;Y=64*i+32;Drift(0,0,46,23);
   if(deep&&i%2==0)leaf="210f22 4f1d31 7b2432 a83538 c64a39 ff9453".Split();
   if(i%6==0)for(int j=0;j<13;j++)Rock(D(37),D(13),1+R(6));
   else for(int j=0;j<15;j++){
    int x=D(34),y=D(13);
    if(i%3==1)Foliage(x,y,7,3,R(3));
    else Grass(x,y,3+R(5));
   }
  }
  Save("scrub");
  Begin(28,56,2,8);
  for(int i=0;i<2;i++)for(int f=0;f<8;f++){
   Zone(i);X=14+28*f;Y=56*i+43;
   for(int k=0;k<9;k++){int y=(k*17+f*5)%40-40;B(deep?"9fb4ffed":"b4fffcd6",k*2-8,y,1,3+R(5));}
   for(int j=0;j<11;j++)B(deep?"948affef":"90faffda",D(10),D(4),R(5)+1,1);
  }
  Save("spill");
 }
 public static void Main(string[] args){if(args.Length==1&&args[0]=="--convoy"){Convoy();return;}Art();City();}
}
