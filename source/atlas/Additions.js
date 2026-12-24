// Stillmere • integer pixel construction for the Divide. Run with node from the project root.
const fs=require('node:fs'),z=require('node:zlib')
function png(name,w,h,bytes){
 const u=n=>{let a=Buffer.alloc(4); a.writeUInt32BE(n);return a}
 function chunk(s,b){let p=Buffer.concat([Buffer.from(s),b]);return Buffer.concat([u(b.length),p,u(z.crc32(p))])}
 let raw=Buffer.alloc((4*w+1)*h)
 for(let i=0;i<h;i++)bytes.copy(raw,(4*w+1)*i+1,w*4*i,w*4*(i+1))
 fs.writeFileSync('art/expedition/'+name+'.png',Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([u(w),u(h),Buffer.from([8,6,0,0,0])])),chunk('IDAT',z.deflateSync(raw,{level:9})),chunk('IEND',Buffer.alloc(0))]))
}
let w=192,h=196,ox=96,oy=166,buf=Buffer.alloc(w*h*18*4),frame=0,seed=99
const rnd=n=>{seed=seed*16807%2147483647;return Math.floor(seed*n/2147483647)}
const pick=a=>a[rnd(a.length)]
const [ink,dk,umber,wood,oak,sand,plaster,pearl,red,brick,rust,gold,light,blue,slate,zinc,aqua,leaf,moss,lime]=
'28202b 41313a 624446 89604d b58662 d5ab79 eed096 fff0c1 933d35 c45635 ed8746 ffbc56 fff6b0 343746 515460 75838a 6bafaa 495138 79823d b9b848'.split(' ')
const [abyss,voids,deep,indigo,iron,petrol,verd,sea,ice,claret,rose,coral,flame,hot]=
'100e23 19162f 242143 302f53 454363 214059 2b6173 41a39c 81ffe0 522443 9c384b e45248 ff903e fff49c'.split(' ')
function dot(x,y,c){
 x=Math.round(x)+ox;y=Math.round(y)+oy;if(x<0||x>=w||y<0||y>=h)return
 buf.writeUInt32BE(parseInt(c.length===6?c+'ff':c,16),4*((frame*h+y)*w+x))
}
function b(x,y,X,Y,c){for(let j=Math.min(y,Y);j<=Math.max(y,Y);j++)for(let i=Math.min(x,X);i<=Math.max(x,X);i++)dot(i,j,c)}
function l(x,y,X,Y,c,t=1){
 let n=Math.max(1,Math.abs(X-x),Math.abs(Y-y));for(let i=0;i<=n;i++){let u=x+(X-x)*i/n,v=y+(Y-y)*i/n;b(u,v,u+t-1,v+t-1,c)}
}
function chain(c,...a){for(let i=2;i<a.length;i+=2)l(a[i-2],a[i-1],a[i],a[i+1],c)}
function poly(c,...p){
 let ys=p.filter((_,i)=>i%2)
 for(let y=Math.ceil(Math.min(...ys));y<=Math.max(...ys);y++){
 let xs=[];for(let i=0;i<p.length;i+=2){let j=(i+2)%p.length
 if((p[i+1]>y)!=(p[j+1]>y))xs.push(p[i]+(y-p[i+1])*(p[j]-p[i])/(p[j+1]-p[i+1]))}
 xs.sort((a,b)=>a-b);for(let i=1;i<xs.length;i+=2)for(let x=Math.ceil(xs[i-1]);x<=xs[i];x++)dot(x,y,c)
 }chain(c,...p,p[0],p[1])
}
function o(x,y,rx,ry,c){for(let j=-ry;j<=ry;j++){let u=Math.round(rx*Math.sqrt(1-j*j/ry/ry));b(x-u,y+j,x+u,y+j,c)}}
// Coordinates are the front corner of the footprint, with two pixels per riser.
function block(x,y,a,d,H,L=plaster,R=wood,T=sand){
 poly(L,x,y,x-a,y-a/2,x-a,y-a/2-H,x,y-H)
 poly(R,x,y,x+d,y-d/2,x+d,y-d/2-H,x,y-H)
 poly(T,x,y-H,x-a,y-H-a/2,x-a+d,y-H-(a+d)/2,x+d,y-H-d/2)
}
function panel(x,y,s,u,v,z,k,c){
 let i=x+u*s,j=x+v*s
 poly(c,i,y-u/2-z,j,y-v/2-z,j,y-v/2-z-k,i,y-u/2-z-k)
}
function writeFrames(name,cols,rows){
 let data=[]
 for(let r=0;r<rows;r++)for(let y=0;y<h;y++)for(let c=0;c<cols;c++){
 let q=((r*cols+c)*h+y)*4*w
 data.push(buf.subarray(q,q+w*4))
 }
 png(name,w*cols,h*rows,Buffer.concat(data))
}
w=64;h=64;ox=32;oy=52;buf=Buffer.alloc(w*h*16*4)
for(frame=0;frame<16;frame++){
 let lab=frame>=8,c=lab?ice:gold,d=lab?petrol:umber,m=lab?verd:oak,a=lab?sea:sand
 o(2,0,22,7,'16132461')
 block(0,10,20,20,4,d,ink,m)
 block(0,5,14,14,12,m,d,a)
 panel(0,5,-1,2,12,3,7,ink);panel(0,5,-1,3,11,5,3,c)
 for(let x=3;x<13;x+=3)panel(0,5,1,x,x+1,2,7,ink)
 for(let x of [-10,9]){b(x,-31,x+2,-13,ink);b(x,-30,x,-16,m);b(x,-23,x+2,-21,a)}
 if(lab){
  for(let x=-7;x<=7;x+=7){b(x-2,-36,x+2,-15,abyss);b(x-1,-31,x+1,-19,sea);b(x-1,-22-(9+frame*3+x)%11,x,-21-(9+frame*3+x)%11,ice)}
  block(0,-26,14,14,4,verd,indigo,iron)
  chain(sea,10,-28,16,-25,16,-7,21,-4)
 }else{
  b(-2,-39,2,-14,ink);b(-2,-39,0,-14,red)
  for(let k=0;k<3;k++){let angle=(k+frame/4)*Math.PI*2/3
   let p=(r,t)=>[Math.round(Math.cos(angle)*r-Math.sin(angle)*t)-2,Math.round(Math.sin(angle)*r+Math.cos(angle)*t)-34]
   poly(umber,...p(1,0),...p(15,-3),...p(15,2),...p(4,2));poly(plaster,...p(2,0),...p(14,-3),...p(14,1),...p(5,1));l(...p(12,-2),...p(12,1),brick,2)}
   o(-2,-34,3,3,red);o(-3,-35,1,1,pearl)
 }
}
writeFrames('sites',4,4)

for(let big of [false,true]){
 w=big?32:24;h=big?28:20;ox=w/2;oy=big?23:17;buf=Buffer.alloc(w*h*24*4)
 for(frame=0;frame<24;frame++){
  let t=frame>>3,pose=frame%8,dy=oy
  oy-=big?3:0;oy-=pose==2?1:0
  let x=pose>=4?-2:-1
  if(t===0){
   block(3,-10,8,4,3,slate,blue,sand)
   poly(ink,-10,-10,-5,-13,0,-11,0,-6,-5,-3,-10,-5)
   poly(oak,-9,-10,-5,-12,-1,-11,-1,-7,-5,-4,-9,-6)
   poly(wood,-5,-12,-1,-11,-1,-7,-5,-4)
   chain(plaster,-9,-10,-5,-12,-2,-11);b(-6,-10,-5,-7,ink);b(-6,-9,-5,-8,ice)
   l(1,-12,4,-13,pearl)
  }else if(t===1){
   for(let i of [-1,1]){
    chain(ink,3*i,-9,8*i,-13,10*i,-8,10*i,-5)
    chain(zinc,3*i,-10,8*i,-14,10*i,-9)
    b(7*i,-14,8*i,-12,rust);dot(i*10,-6,gold)
   }
   o(0,-12,5,3,ink);o(0,-13,4,2,red);b(-2,-15,1,-14,rust)
   for(let i=-2;i<3;i+=2)dot(i,-11,gold)
  }else{
   o(0,-12,5,4,ink);o(0,-13,4,3,verd);o(-1,-13,3,2,deep)
   b(x-8,-15,0,-13,red);b(x-8,-15,-6,-13,pearl)
   b(x-8,-10,0,-8,petrol);b(x-8,-10,-6,-8,ice)
   b(0,-15,2,-9,iron);b(1,-14,2,-12,sea)
   dot(x-6,-12,pose%2?ice:sea)
  }
  oy=dy
 }
 writeFrames(big?'rigLarge':'rigs',8,3)
}

// Enemy sheets are drawn in Foundry.js.
w=32;h=24;ox=16;oy=16;buf=Buffer.alloc(w*h*4*2)
for(frame=0;frame<2;frame++){
 o(0,1,14,5,'100e235c')
 block(0,6,12,12,3,iron,indigo,slate)
 block(0,3,10,10,6,verd,deep,sea)
 block(0,-3,11,11,2,zinc,iron,aqua)
 panel(0,3,-1,1,9,2,2,deep);panel(0,3,1,2,9,2,2,abyss)
 for(let i of [-1,1]){
  panel(0,3,i,2,4,2,1,frame==0?ice:gold)
  if(!frame)panel(0,3,i,6,8,2,1,ice)
 }
 chain(pearl,-9,-10,0,-14,7,-11);l(-3,-10,0,-8,petrol);l(0,-8,4,-10,petrol)
}
writeFrames('barrier',2,1)
