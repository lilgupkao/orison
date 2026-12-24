// Run the scenery compiler with --convoy. Each cel is drawn at native resolution.
// Origin is the ground contact, facing screen left. Equipment and legs move separately.
using System;
using System.Drawing;

partial class ReachArt {
 const string tar="171723",gun="32303f",slateBlue="515465",nickel="829097",
    bone="c5c3ac",edge="f7e2b9",ox="753733",sienna="b65532",orange="ed8e48",pilot="ffce66",
    ice="85eddb",teal="387778",red="ff6444",plum="785784",violet="caa1f5";
 static int pose,cel;
 static bool rolling {get{return pose==1;}}
 static bool spent {get{return pose==3&&cel>=3;}}
 static bool burst {get{return pose==2&&(cel==3||cel==4);}}
 static int fire {get{return pose==2?new[]{0,1,2,4,4,3,1,0}[cel]:0;}}
 static int fall {get{return pose==3?new[]{0,0,1,3,5,6,6,6}[cel]:0;}}
 static int Sine(int f){return new[]{0,2,3,2,0,-2,-3,-2}[f&7];}
 static int Bob(int n){return rolling?Math.Abs(Sine(cel+n))/3:pose==0?Sine(cel+n)/3:0;}
 static string Lamp(string live){return spent?gun:burst?edge:live;}
 static void Joint(int x,int y,int r,bool rear=false){
  E(tar,x,y,r+1,r+1);E(rear?gun:slateBlue,x,y,r,r);
  if(!rear)B(nickel,x-1,y-r,2,1);
  B(tar,x-1,y-1,2,2);
 }
 static void Piston(int x,int y,int k,int h,int u,int v,bool far){
  L(tar,x,y,k,h,4);L(tar,k,h,u,v,2);
  L(far?gun:slateBlue,x-1,y,k-1,h,2);
  L(far?slateBlue:nickel,k,h,u,(v+h)/2);
  B(tar,u-2,v-1,3,2);B(far?gun:bone,u-2,v-1,2,1);
  B(tar,k-1,h-1,3,3);B(far?slateBlue:sienna,k,h-1,2,1);
 }
 static void Track(int x,int y,int w,bool far){
  P(tar,x,y-3,x+3,y-7,x+w-2,y-7,x+w,y-3,x+w-3,y+1,x+3,y+1);
  B(gun,x+2,y-5,w-4,4);
  for(int i=3;i<w-2;i+=4){
   E(tar,x+i,y-3,2,2);B(far?gun:nickel,x+i-1,y-4,2,2);B(gun,x+i,y-3,1,1);
  }
  for(int i=3;i<w-2;i++)if((i-(rolling?cel:0)+16)%4<2)B(far?gun:nickel,x+i,y,1,1);
  L(far?gun:slateBlue,x+2,y-5,x+w-2,y-5);
 }
 static void Hauler(){
  int b=Bob(0)+fall;
  Track(-19,-4,17,true);Track(2,-5,17,true);
  Track(-16,0,15,false);Track(3,-1,17,false);
  P(tar,-21,-10,-12,-15,16,-15,21,-9,18,-5,0,-4,-17,-5);
  B(slateBlue,-16,-8,33,2);
  for(int i=-12;i<18;i+=2)B(nickel,i,-6,1,1);
  // Set the slung reservoir behind the sloped armored driver pod.
  int y=-15+b;
  Wire(1,y-5,18,y-6,8);
  L(tar,15,y+6,18,y-10+fall,3);B(nickel,17,y-11+fall,3,2);
  B(tar,7,y-9,5,4);B(bone,7,y-9,4,1);
  P(tar,-4,y-5,0,y-8,15,y-8,20,y-5,21,y+3,17,y+7,-2,y+7);
  P(ox,-2,y-4,3,y-7,15,y-7,19,y-4,19,y+3,16,y+5,-2,y+5);
  P(sienna,-1,y-4,4,y-7,15,y-7,17,y-5,16,y+1,-1,y+1);
  B(orange,3,y-6,13,2);B(edge,4,y-6,6,1);
  for(int x=3;x<=14;x+=11){
   P(gun,x-2,y-5,x+1,y-8,x+3,y-8,x+1,y-5,x+1,y+5,x-2,y+5);
   B(nickel,x-1,y-5,1,6);B(bone,x,y-7,2,1);B(slateBlue,x-2,y+3,4,2);
  }
  B(bone,6,y-3,5,1);B(bone,6,y-2,1,2);B(bone,10,y-2,1,2);
  B(tar,3,y+2,10,2);B(nickel,4,y+2,6,1);B(Lamp(orange),17,y+2,2,1);
  // Twin hydraulic lines run to an oil nozzle that lifts, vents and retracts.
  int lift=fire*2-fall/2;
  int u=-4+(burst?2:0),v=y-8-lift;
  L(tar,2,y-4,u,v,5);L(slateBlue,2,y-4,u,v,2);
  L(tar,0,y-4,u-3,v,2);L(nickel,0,y-4,u-3,v);
  Wire(7,y-6,u+1,v-1,3);
  B(tar,u-6,v-2,9,5);B(nickel,u-4,v-2,6,1);
  B(gun,u-8,v-1,5,3);B(bone,u-8,v-1,3,1);B(Lamp(orange),u,v,2,1);
  if(burst)for(int i=0;i<5;i++){
   int px=u-10-i*2-(cel-3)*3,py=v-2-i+i*i/4-(cel-3);
   E(tar,px,py,2,2);B("ab80ab",px-1,py-2,2,1);
  }
  int h=-12+Bob(0)+fall/2;
  P(tar,-22,h+3,-19,h-3,-12,h-8,-3,h-8,1,h-3,1,h+5,-4,h+8,-18,h+8);
  P(slateBlue,-19,h+1,-13,h-6,-4,h-7,-1,h-2,-1,h+4,-5,h+6,-20,h+5);
  P(bone,-20,h,-15,h-6,-11,h-7,-4,h-7,-2,h-4,-6,h-3,-10,h,-13,h+1);
  L(edge,-17,h-4,-12,h-7);B(edge,-12,h-7,6,1);
  P(nickel,-8,h,-4,h-4,-2,h-3,-3,h+2,-6,h+4,-9,h+4);
  P(tar,-21,h+2,-18,h-1,-10,h-1,-8,h+1,-10,h+4,-21,h+4);
  B(Lamp(red),-19,h+1,8,1);B(Lamp(pilot),-18+(pose==0?(cel/2):0),h+1,3,1);
  B(gun,-20,h+5,11,1);B(Lamp(edge),-21,h+4,2,1);
  Joint(-4,h+3,3);B(orange,-5,h+2,2,1);
  B(ox,-13,h-4,4,2);B(sienna,-12,h-5,4,2);
  B(tar,-2,h-9,2,4);B(Lamp(cel<3?pilot:sienna),-2,h-10,2,2);
 }
 static void Hound(){
  int b=Bob(0)+fall+fire/2;
  int y=-12+b;
  // A diagonal pair bears weight while the opposite pair folds under.
  for(int p=0;p<4;p++){
   bool far=p<2;int side=p%2==0?-1:1;
   int t=(cel+(far?4:0)+(side==1?4:0))&7;
   int foot=side*7+(rolling?Sine(t):0)+(far?-3:2);
   int toe=(far?-2:0)-(rolling?Math.Max(0,Sine(t-2)):0);
   int k=side*6+(far?-3:0);
   Piston(k,y+1,k+(far?0:3)+(rolling?Sine(t)/2:0),y+5,foot,toe,far);
   if(p==1){
    L(tar,6,y,11,y-3,2);L(gun,10,y-3,15,y-3+Sine(cel));B(orange,15,y-3+Sine(cel),1,1);
    P(tar,-9,y-1,-4,y-5,5,y-4,10,y,7,y+4,2,y+2,-6,y+5);
    P(nickel,-6,y-3,2,y-4,7,y-2,4,y+1,-6,y+1);B(bone,-5,y-4,7,1);
    B(ox,1,y-3,3,3);B(orange,1,y-3,1,2);
   }
  }
  Joint(6,y+1,2);Joint(-5,y+1,3);
  int x=-11-fire+(burst?2:0);
  P(tar,x-4,y+2,x-2,y-2,x+4,y-4,x+5,y+1,x,y+4,x-4,y+4);
  P(sienna,x-3,y+1,x,y-2,x+4,y-3,x+3,y-1,x,y+1);
  B(tar,x-4,y+1,6,3);B(Lamp(pilot),x-4,y+1,5,1);
  B(Lamp(edge),x-3,y+1,1,1);B(nickel,x-4,y+3,3,1);
  int r=burst?3:0;
  B(tar,-12+r,y-6,17,3);B(slateBlue,-7+r,y-7,11,3);B(bone,-6+r,y-7,9,1);
  B(gun,-14+r,y-6,4,3);B(orange,-14+r,y-6,1,2);
  B(sienna,-3+r,y-6,4,2);B(pilot,-3+r,y-6,1,1);
  if(burst){P(orange,-12,y-6,-18,y-9,-16,y-6,-20,y-5,-15,y-4,-17,y-2,-12,y-4);B(edge,-16,y-6,5,2);}
 }

 static void MirrorGuard(){
  int y=-12+Bob(1)+fall;
  for(int j=-1;j<=1;j+=2){
   int t=rolling?Sine(cel+(j==1?4:0)):0;
   Piston(j*3,y+2,j*7,y+5,j*7+t,rolling?-Math.Max(0,Sine(cel+(j==1?2:6))):0,false);
  }
  P(tar,-9,y-3,-4,y-9,4,y-9,8,y-4,7,y+4,-6,y+4);
  B(gun,-6,y-6,12,5);B(bone,-4,y-8,7,2);B(nickel,3,y-7,2,3);
  B(tar,-5,y-5,8,3);B(Lamp(ice),-4,y-4,4,1);
  for(int j=-1;j<=1;j+=2){
   int x=j*(7+fire);
   Joint(x,y+2,3);
   P(tar,x-j*3,y-2,x+j*3,y-5-fire,x+j*4,y+4,x-j,y+8,x-j*3,y+6);
   P(teal,x-j*2,y-1,x+j*2,y-3-fire,x+j*3,y+3,x-j,y+6);
   L(Lamp(ice),x+j*2,y-3-fire,x+j*3,y+3);
  }
  P(tar,-7,y,-2,y-3,6,y-1,6,y+5,0,y+9,-7,y+5);
  P(teal,-6,y,-2,y-2,5,y,5,y+4,0,y+7,-6,y+4);
  P("234352",-2,y-1,5,y,5,y+4,0,y+7);
  L(nickel,-6,y,-2,y-2);L(bone,-2,y-2,4,y);
  L(Lamp(ice),-5,y+1,0,y+5);L(Lamp(ice),0,y+5,4,y+1);
  B(Lamp(edge),-2,y+1,3,1);
  if(fire>1)for(int j=-1;j<=1;j+=2){
   int x=j*(10+fire);
   L(ice,x,y-6,x+j,y+5);L(teal,x+j,y+5,j*6,y+10);
  }
 }
 static void Siphon(){
  int y=-13+Bob(3)+fall+fire/2;
  for(int j=0;j<4;j++){
   int dx=(j%2==0?-1:1),t=rolling?Sine(cel+(j==0||j==3?0:4)):0;
   Piston(2*dx,y,dx*(7+(j<2?2:0)),y+3+(j<2?1:-2),dx*6+t+(j<2?4:0),-Math.Max(0,-t)-(j<2?3:0),j<2);
  }
  // A caged charge sac with a siphon folded under the jaw.
  P(tar,-5,y+2,-5,y-5,2,y-10,8,y-9,10,y-4,8,y+2,2,y+6);
  P(ox,-3,y,1,y-8,7,y-8,9,y-4,6,y+2,2,y+4);
  P("c24438",0,y-4,3,y-8,7,y-7,7,y-3,3,y+1);
  B(bone,2,y-9,5,1);B(orange,3,y-7,3,1);
  for(int j=0;j<3;j++){
   L(gun,-1+j*3,y-6+j*2,5+j*2,y-3+j*2,2);
   B(Lamp(red),4+j,y-4+j*2,2,1);
  }
  int x=-6-fire;
  L(tar,0,y,x,y+1,6);Joint(x,y,4);
  P(bone,x-4,y,x-2,y-4,x+2,y-5,x+4,y-2,x,y-2);
  B(tar,x-4,y,6,3);B(Lamp(red),x-4,y,4,2);B(Lamp(pilot),x-3,y,1,1);
  L(gun,x,y+3,x-3-fire,y+6,2);L(nickel,x-2,y+4,x-4-fire,y+6);
  if(burst)B(red,x-6-fire,y+5,3,2);
 }
 static void Radio(){
  int y=-14+Sine(cel+2)/2+fall*2;
  if(spent)y=-5;
  for(int j=-2;j<=2;j++){
   int x=j*3,t=j+Sine(cel+j+2)/2,end=Math.Min(1,y+11-Math.Abs(j));
   L(tar,x,y+2,x+t/2,y+6,2);L(slateBlue,x+t/2,y+6,x+t,end);
   B(Lamp(violet),x+t,end,1,1);
  }
  P(tar,-9,y,-5,y-5,3,y-6,9,y,6,y+5,-5,y+5);
  P(slateBlue,-8,y,-3,y-5,3,y-5,7,y,-1,y+2);
  P(bone,-7,y-1,-3,y-5,2,y-5,5,y-3,-2,y-1);
  B(tar,-7,y,13,3);B(Lamp(violet),-5,y+1,7,1);B(Lamp(edge),-4,y+1,2,1);
  B(plum,-4,y+4,8,1);B(violet,-1,y-4,3,1);
  for(int j=-1;j<=1;j+=2){
   int x=j*(9+fire),h=y-7-fire;
   L(tar,j*4,y+2,x,y-2,3);
   L(tar,x,y,x+j,h,3);L(nickel,x,y-1,x+j,h);
   B(Lamp(violet),x+j-1,h-1,3,2);B(plum,x-1,y-3,3,5);
   if(fire>=2){
    L(violet,x+j*2,h+2,x+j*4,h+5);L(violet,x+j*4,h+5,x+j*4,h+9);
    if(burst)L(plum,x+j*5,h+1,x+j*7,h+4);
   }
  }
 }
 static void Convoy(){
  ink=tar;
  foreach(string name in new[]{"carrier","hunter","reflector","leech","jammer"}){
   bool large=name=="carrier";int w=large?80:44,h=large?64:34;
   Begin(w,h,4,8);
   for(pose=0;pose<4;pose++)for(cel=0;cel<8;cel++){
    X=cel*w+w/2;Y=(pose+1)*h-(large?6:4);
    g.SetClip(new Rectangle(cel*w,pose*h,w,h));
    if(name=="carrier")Hauler();
    if(name=="hunter")Hound();
    if(name=="reflector")MirrorGuard();
    if(name=="jammer")Radio();
    if(name=="leech")Siphon();
    if(pose==3){
     if(cel>=3)for(int a=-w/2;a<w/2;a++)for(int b=0;b<h;b++){
      int v=pose*h+b;Color p=canvas.GetPixel(X+a,v);
      if(p.A!=0)canvas.SetPixel(X+a,v,Color.FromArgb(p.A,p.R*3/5,p.G*3/5,p.B*3/5));
     }
     if(cel>=1&&cel<=5)for(int j=-1;j<=1;j+=2){
      B(orange,j*(cel*2+1),-10-cel,2,1);B(pilot,j*(cel*2+4),-9+cel,1,1);
     }
    }
    g.ResetClip();
   }
   Save(name);
  }
  Begin(16,16,5,4);
  for(int i=0;i<5;i++)for(int f=0;f<4;f++){
   X=8+16*f;Y=8+16*i;
   string light=new[]{ "a996bf",pilot,ice,red,violet }[i];
   if(i==0){E(tar,0,0,3,2);B(light,-1,-1,2,1);B(gun,4,f-2,1,1);}
   else if(i==4){
    int w=3+f;
    for(int j=-1;j<=1;j+=2){L(light,-w,0,0,w*j/2);L(light,w,0,0,w*j/2);}
   }else{
    B(light,-1,0,3,1);B(edge,0,-1,1,2);
    if(i==2)B(ice,0,-2,1,5);if(i==3)B(red,1,1,1,1);
   }
  }
  Save("convoyFx");
 }
}
