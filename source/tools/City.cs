using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;
partial class ReachArt {
 const int W=4224,H=2376;
 static byte[] deck=new byte[W*H];
 static int[] rgb;
 static int[] Palette(string list){return Array.ConvertAll(list.Split(),s=>C(s).ToArgb());}
 static int[] Pixels(Bitmap image){
  int[] data=new int[W*H];
  var block=image.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
  Marshal.Copy(block.Scan0,data,0,data.Length);image.UnlockBits(block);return data;
 }
 static void Export(string file,int w,int h,int[] colors){
  using(var im=new Bitmap(w,h)){
   var b=im.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
   Marshal.Copy(colors,0,b.Scan0,colors.Length);im.UnlockBits(b);
   im.Save("art/frontier/conduit"+file+".png",ImageFormat.Png);
  }
 }
 // Rounded erosion at cavern scale, strata at block scale, chips along the lip.
 static int Warp(int a,int b){
  return (int)(17*Math.Sin(a*.027+b*.006)+8*Math.Cos(.057*a-.017*b)
         +3*Math.Sin(.133*a+.071*b)+1.6*Math.Cos(.31*a-.19*b)+Math.Sin(.54*a));
 }
 static void City(){
  var hubs=new List<Point>();
  foreach(string line in File.ReadLines("art/expedition/vault.txt")){
   string[] a=line.Split(' ');if(a[0]=="hub")hubs.Add(new Point(int.Parse(a[1]),int.Parse(a[2])));
  }
  dice=new Random(8217);Zone(1);X=Y=0;
  Begin(W,H,1);
  // Spokes from intake and peripheral shortcuts. Heights on the wall side are in screen space.
  for(int i=0;i<30;i++)foreach(int step in new[]{1,6}){
   int j=i+step;
   if(j>=30||step==1&&i%6==5||step==6&&(i==2||i==9||i==13||i==16||i==18))continue;
   var a=hubs[i];var b=hubs[j];int x=a.X,y=a.Y;
   int dx=b.X-a.X,dy=b.Y-a.Y;
   int mode=(i*7+step*5)%6;
   int w=new[]{57,104,165,74,122,46}[mode];
   string c=w<=74?"010101":w<=104?"020202":"030303";
   for(int k=1;k<=4;k++){
    int swing=k==4||mode==0||mode==5?0:k==2?D(1)*48:D(13);
    int u=a.X+dx*k/4+(step==6?swing:0),v=a.Y+dy*k/4+(step==1?swing:0);
    L(c,x,y,u,v,w);E(c,u,v,w/2,w/2);x=u;y=v;
   }
  }
  g.Flush();int[] bridges=Pixels(canvas);
  for(int i=0;i<30;i++){
   int x=hubs[i].X,y=hubs[i].Y;
   int r=i==0?309:229+R(56),h=i==0?184:145+R(34);
   int cut=45+R(42);
   if(i!=0){
    int s=i%2==1?-1:1;
    int bx=x+((i%3)-1)*47,by=y+s*(h+33);
    if(i<6)s=1;
    if(i>=24)s=-1;
    by=y+s*(h+28);
    P("050505",bx-153,by-64,bx-120,by-92,bx+120,by-92,bx+153,by-62,bx+153,by+64,bx+120,by+92,bx-120,by+92,bx-153,by+64);
   }
   P("040404",x-r,y-h+cut,x-r+cut,y-h,x+r-cut,y-h,x+r,y-h+cut,x+r,y+h-cut,x+r-cut,y+h,x-r+cut,y+h,x-r,y+h-cut);
   if(i%3==0||i%6==1){
    int side=i%2==0?1:-1;
    E("050505",x+side*(r-18),y+40,80,74);
   }
  }
  g.Dispose();rgb=Pixels(canvas);canvas.Dispose();
  // Preserve engineered bridge alignments. Union them with eroded room outlines.
  for(int y=1;y<H-1;y++)for(int x=1;x<W-1;x++){
   if(x<18+Warp(y,0)/2||x>W-20+Warp(y,4200)/2||y<20+Warp(x,0)/2||y>H-20+Warp(x,H)/2)continue;
   int k=y*W+x;
   int u=x+Warp(y,x),v=y+Warp(x+214,y)/2;
   byte raw=(byte)bridges[k],shift=u<0||u>=W||v<0||v>=H?(byte)0:(byte)rgb[v*W+u];
   if(shift>=4)deck[k]=shift;
   else if(raw>0&&raw<4)deck[k]=raw;

  }
  int[] voids=Palette("090d17 0e1320 121c29 172533 193443 174453 195362 27636a 397878"),
   cliffs=Palette("0a0b15 111323 161b2a 1b2231 242e39 2d3f49 385157 4c6969 637672"),
   slabs=Palette("18212a 232932 2b3640 35424b 3d4b52 49565b 566361 617477 6d8281 819085"),
   ironway=Palette("1e1d28 292c37 323742 414650 50535a 605e61 6d6b69 7e8077 999583 a9aba0");
  int[] inkMap=new int[W*H/4],walk=new int[W*H];
  int[] depth=new int[W],panel=new int[W];
  int p=0;
  for(int x=0;x<W;x++){if(x%17==0||R(34)==0)p=2+R(4);panel[x]=p;}
  for(int y=0;y<H;y++)for(int x=0;x<W;x++){
   int i=y*W+x,kind=deck[i];
   bool edge=x==0||y==0||x==W-1||y==H-1||deck[i+1]==0||deck[i-1]==0||deck[i+W]==0||deck[i-W]==0;
   int v;
   if(kind==0){
    int d=++depth[x];
    int fog=(int)(2.5+1.15*Math.Sin(x*.017+y*.012)+Math.Cos(y*.03)*.65+Math.Sin((x+y)*.007)+D(1)*.32);
    v=voids[Math.Max(0,fog+(x%141<9?-2:0))];
    if(d==y+1)d=160;
    if(d<115){
     int a=panel[x]-(d/29)+(d<7?1:0);
     if(x%17==0||d%38==5&&x%89<14)a-=2;
     if(d==12||d==48||d==80)a+=1;
     if(x%89<12)a=new[]{0,1,4,5,6,5,4,4,3,2,1,0}[x%89]-(d/33);
     v=cliffs[Math.Max(0,Math.Min(8,a))];
     if(x%89==5&&d==17)v=0xff7944|unchecked((int)0xff000000);
    }
    if(d>110){
     // Receding pipe risers and trusses show the scale of the chasm beneath the deck.
     int a=(x+37)%193,b=(x+2*y)%472;
     if(a<43){
      int t=(y+a/4)%78;
      v=voids[t<4?0:t<7?3:a<5?0:a<9?1:a<15?3:a<22?2:a<30?1:0];
      if(t==13&&a>8&&a<13)v=voids[6];
     }
     if(b<26)v=voids[x%95<6?1:b<2?4:b<7?3:b<15?2:0];
     if((y+(int)(16*Math.Sin(x*.028)))%95==0)v=voids[0];
     if(R(4200)==0)v=voids[6];
    }
   }else{
    depth[x]=0;
    int u=(x+y*2+4800),t=(x-y*2+4800);
    int size=kind==1?16:kind==2?24:32;
    int plate=(u/size*173+t/size*2173+(u/size^t/size)*73)%13;
    int a=(int)(4.2+Math.Sin(y*.052+x*.021)*.57+Math.Cos(x*.028+y*.043)*.5+Math.Sin((x-y)*.013)*.8);
    if(plate<3)a--;if(plate>10)a++;
    if(u%size<2||t%size<2)a-=kind==1||plate<7?2:1;
    else if((u%size==2||t%size==2)&&plate<7)a++;
    if(kind==1&&x%12<2)a-=1;
    if(R(78)==0)a+=D(2);
    v=(kind<=2?ironway:slabs)[Math.Min(9,Math.Max(0,a))];
    if(edge)v=slabs[kind<4?9:7+R(3)];
    else if(y>6&&y<H-6&&x>6&&x<W-6&&(deck[i+W*5]==0||deck[i-W*5]==0||deck[i-5]==0||deck[i+5]==0)){
     v=cliffs[4];if(kind<=2&&(x/12+y/12)%3==1)v=ironway[9];
     else if(kind>2&&R(4)==0)v=slabs[4+R(3)];
    }
   }
   if(kind==0&&depth[x]>110){
    // Dust catches the distant light, with the girders visible through it.
    int r=v>>16&255,b=v&255,t=v>>8&255;
    v=unchecked((int)0xff000000)|((r*5/8)<<16)|((t*5/8)<<8)|(b*5/8);
   }
   rgb[i]=v;walk[i]=kind!=0?-1:unchecked((int)0xff000000);
   int l=kind==0?0:edge?199:kind==1?103:kind<4?58:kind==5?34:((x+2*y)%21<3?26:9);
   int k=(y/2)*(W/2)+x/2;
   if(l>(inkMap[k]&255))inkMap[k]=l*65793;
  }
  for(int i=0;i<inkMap.Length;i++)inkMap[i]|=unchecked((int)0xff000000);
  Export("",W,H,rgb);Export("Walk",W,H,walk);Export("Ink",W/2,H/2,inkMap);
 }
}
