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
function vine(x,y,len){
 for(let j=0;j<len;j++){
 let X=x+rnd(5)-2;l(x,y+j,X,y+j,leaf,2)
 if(rnd(3))b(X-1,y+j,X+1,y+j+1,pick([moss,leaf,moss,lime]))
 if(j%4===0)x+=rnd(3)-1
 }
}
function flag(x,y,len){
 l(x,y,x,y-len,ink,2);l(x,y-3,x,y-len,oak);b(x-1,y-len-2,x+2,y-len,ink);dot(x,y-len-2,gold)
 let v=y-len+2
 poly(red,x+2,v,x+12,v+2,x+23,v,x+19,v+5,x+24,v+9,x+11,v+12,x+2,v+10)
 chain(rust,x+2,v,x+11,v+2,x+22,v);b(x+5,v+4,x+8,v+7,sand);dot(x+7,v+6,red)
}
function crate(x,y){
 block(x,y,10,8,9,wood,dk,oak)
 for(let s of [-1,1]){panel(x,y,s,0,7,7,1,s===1?umber:sand);panel(x,y,s,1,2,0,7,umber)}
 l(x-8,y-6,x-2,y-7,oak);l(x-7,y-13,x+2,y-9,sand)
}
function windowAt(x,y,s,u,z,day=true){
 panel(x,y,s,u,u+8,z,12,day?dk:abyss)
 panel(x,y,s,u+1,u+7,z+2,8,day?ink:deep)
 for(let j of [u+1,u+5])panel(x,y,s,j,j+2,z+5,5,day?(s===1?oak:gold):sea)
 panel(x,y,s,u-1,u+9,z-1,1,day?wood:indigo)
 panel(x,y,s,u-1,u+9,z,1,day?plaster:verd)
}
function roof(x,y,a,d,H,alt){
 // double pitched roof, ridge parallel to storefront
 let c=alt?[blue,slate,zinc,aqua]:[dk,red,brick,rust]
 poly(c[0],x,y,x+d,y-d/2,x+d/2,y-d/4-H)
 poly(c[1],x,y,x-a,y-a/2,x-a+d/2,y-a/2-d/4-H,x+d/2,y-d/4-H)
 for(let u=0;u<a;u+=4){
 let X=x-u,Y=y-u/2
 let f=pick([c[1],c[2],c[1],c[1],c[2]])
 l(X,Y,X+d/2,Y-H-d/4,c[0]);l(X+1,Y-1,X+d/2+1,Y-H-d/4-1,f)
 if(rnd(3)===0)l(X+2,Y-2,X+6,Y-6,c[2])
 }
 l(x-a,y-a/2,x,y,c[0],2);l(x-a,y-a/2-1,x,y-1,c[2])
 l(x-a+d/2,y-a/2-d/4-H,x+d/2,y-d/4-H,c[3],2)
 chain(c[2],x,y,x+d/2,y-d/4-H,x+d,y-d/2)
 l(x+d/2,y-d/4,x+d/2,y-d/4-H,wood,2)
}
function shop(type){
 let x=8,y=11,a=54,d=38
 let salvage=type===2
 flag(x+26,y-69,32)
 block(x,y,a,d,47,salvage?zinc:plaster,salvage?blue:wood,sand)
 for(let s of [-1,1]){
 let end=s<0?a:d
 panel(x,y,s,0,end,0,4,dk);panel(x,y,s,0,end,4,2,s===1?umber:oak)
 panel(x,y,s,0,end,41,6,s===1?dk:wood)
 for(let u=0;u<end;u+=16){
 panel(x,y,s,u,u+2,1,45,umber);panel(x,y,s,u,u,3,39,s===1?dk:oak)
 }
 }
 for(let u of [5,21])windowAt(x,y,1,u,17)
 for(let u of [6,22,38])windowAt(x,y,-1,u,29)
 if(!salvage){
 block(x+3,y-45,60,44,4,wood,dk,oak)
 block(x,y-49,54,38,16,umber,dk,oak)
 for(let s of [-1,1]){
 let end=s<0?54:38
 panel(x,y,s,0,end,54,10,ink)
 for(let u=0;u<=end;u+=6){
 panel(x,y,s,u,u+1,50,14,s===1?wood:oak)
 if(u%12===0&&u<end-4)panel(x,y,s,u+3,u+4,55,6,s===1?blue:wood)
 }
 panel(x,y,s,0,end,52,1,wood)
 }
 roof(x+1,y-65,60,44,11,true)
 }else{
 roof(x+1,y-46,60,44,9,false)
 b(x-38,y-101,x-33,y-68,blue);b(x-37,y-100,x-36,y-70,zinc);b(x-40,y-103,x-32,y-99,dk)
 }
 // trade window and open racks
 panel(x,y,-1,7,48,5,23,ink)
 for(let v of [9,14,20]){
 panel(x,y,-1,8,46,v,1,wood)
 for(let i=0;i<6;i++){
 let u=10+i*6
 panel(x,y,-1,u,u+3,v+1,2+rnd(2),pick([blue,brick,oak,wood,zinc]))
 dot(x-u-2,y-u/2-v-4,plaster)
 }}
 block(x-11,y+5,44,10,9,wood,umber,sand)
 for(let k=0;k<11;k++){
 let X=x-15-k*4,Y=y-7-k*2
 b(X,Y-2,X+2,Y,pick([dk,red,moss]));dot(X+1,Y-2,gold)
 }
 for(let u=8;u<49;u+=6)panel(x-11,y+5,-1,u-6,u-5,0,7,umber)
 for(let u of [5,47]){let X=x-u-12,Y=y-u/2+6;l(X,Y,X,Y-24,ink,2);l(X,Y-3,X,Y-21,oak)}
 for(let u=3;u<51;u+=6){
 let X=x-u,Y=y-32-u/2
 let alt=u%12===3
 poly(alt?(salvage?aqua:rust):plaster,X,Y,X-6,Y-3,X-18,Y+9,X-12,Y+12)
 panel(X-12,Y+12,-1,0,6,-4,4,alt?(salvage?petrol:red):sand)
 l(X-12,Y+12,X-18,Y+9,alt?(salvage?zinc:brick):pearl)
 }
 panel(x-11,y+5,-1,0,44,1,1,dk)
 for(let u of [1,50]){let X=x-u,Y=y-u/2;b(X-2,Y-28,X+2,Y-20,dk);b(X-1,Y-27,X+1,Y-22,gold);l(X-1,Y-26,X-1,Y-23,light)}
 panel(x,y,1,4,16,21,23,red);panel(x,y,1,4,16,42,2,rust)
 for(let j of [24,28])panel(x,y,1,j,j+5,9,2,umber)
 let X=x+10,Y=y-37;poly(plaster,X-4,Y,X,Y-6,X+4,Y,X,Y+5);b(X-1,Y-2,X+1,Y+1,red)
 for(let i of [1,3,6,9,16])vine(x+38-i,y-62+Math.floor(i/2),rnd(12)+4)
 crate(x+10,y);crate(x+21,y-6);crate(x+15,y-12)
}
function clinic(){
 // plaster observatory, copper cupola and herb counter
 let x=3,y=10
 block(x,y,42,36,53,plaster,oak,pearl)
 for(let s of [-1,1]){
 let end=s===1?36:42
 panel(x,y,s,0,end,1,4,s===1?umber:wood);panel(x,y,s,0,end,5,2,s===1?wood:sand)
 panel(x,y,s,0,end,45,8,s===1?wood:sand)
 for(let u of (s>0?[5,19]:[23]))windowAt(x,y,s,u,28)
 for(let i=0;i<13;i++){let u=rnd(end-5);panel(x,y,s,u,u+3,rnd(33)+7,1,s===1?wood:sand)}
 }
 panel(x,y,-1,5,21,0,18,dk);panel(x,y,-1,8,19,0,20,dk);panel(x,y,-1,8,19,1,15,ink)
 panel(x,y,-1,11,14,29,12,brick);panel(x,y,-1,7,18,33,4,brick)
 block(x+1,y-50,46,40,4,oak,umber,pearl)
 let X=x-3,Y=y-74
 o(X,Y,27,13,blue);o(X,Y-3,27,13,slate)
 for(let j=0;j<29;j++){
 let a=Math.round(26*Math.sqrt(1-j*j/840))
 b(X-a,Y-5-j,X+a,Y-5-j,petrol)
 b(X-a,Y-5-j,X+Math.floor(a*.38),Y-5-j,verd)
 b(X-a+1,Y-5-j,X-Math.floor(a*.46),Y-5-j,aqua)
 if(j%7<2)b(X-a+3,Y-5-j,X-a+5,Y-5-j,plaster)
 }
 for(let t of [-1,1])chain(t<0?sea:blue,X+2*t,Y-32,X+10*t,Y-24,X+17*t,Y-9,X+19*t,Y+3)
 for(let j=0;j<=4;j++)for(let i=-25;i<=25;i++){
 let y=Y-5+j+Math.round(11*Math.sqrt(1-i*i/676))
 if(j<4)dot(X+i,y,j===3?dk:i<-9?aqua:i>8?petrol:verd)
 else if(i%5===0)l(X+i,y,X+i,y+3,dk)
 }
 for(let i=-20;i<=20;i+=5)l(X+i,Y-4,X+i,Y-4+Math.round(11*Math.sqrt(1-i*i/676)),i<=0?sea:petrol)
 o(X,Y-34,5,2,dk);b(X-1,Y-44,X+1,Y-34,wood);o(X,Y-39,3,3,rust);dot(X-1,Y-40,light)
 for(let i=0;i<3;i++)block(x-5-i*3,y-2+i*1.5,18,3,5-2*i,oak,wood,pearl)
 for(let j of [5,21])panel(x,y,-1,j,j+1,1,18,sand)
 panel(x,y,-1,8,19,2,2,wood);panel(x,y,-1,11,17,9,5,dk)
 panel(x,y,-1,12,15,11,2,red);dot(x-12,y-18,gold)
 for(let j of [24,38]){b(x-j-12,y-j/2-16,x-j-11,y-j/2+6,dk)}
 poly(verd,x-21,y-40,x-44,y-51,x-60,y-40,x-36,y-28)
 panel(x-36,y-28,-1,0,24,-4,4,petrol)
 for(let u of [26,33,40]){
 let X=x-u,Y=y-30-u/2
 b(X-8,Y+12,X-7,Y+18,oak);b(X-9,Y+15,X-6,Y+18,gold)
 }
 l(x-21,y-40,x-36,y-28,aqua);l(x-36,y-28,x-60,y-40,aqua)
 for(let u of [2,4,7,8,15])vine(x+35-u,y-69+u/2,rnd(21)+7)
 crate(x-33,y-8)
 for(let [u,v] of [[-48,-9],[-27,-2],[9,6],[19,0]]){
 o(u,v-4,5,6,umber);o(u-1,v-6,4,5,brick);o(u,v-10,5,2,rust);o(u,v-11,4,1,ink)
 for(let i=0;i<12;i++){let X=u+rnd(13)-6,Y=v-10-rnd(9);l(u,v-11,X,Y,moss);b(X,Y,X+1,Y+1,pick([leaf,lime,moss]))}
 }
}
// Localised wear on the leeward corners. Keep the sky-facing planes clean.
function wornShop(){
 chain(umber,38,-17,34,-17,34,-20,31,-21,32,-25)
 l(34,-20,36,-24,umber)
 chain(oak,-8,0,-6,-3,-7,-5,-5,-8)
 for(let i of [16,19,22,26]){
 let y=-43-Math.floor(i/2)
 l(8-i,y,8-i+2,y+1,wood)
 }
 for(let i of [0,2,5,8,12])vine(39-i,-51+Math.floor(i/2),4+(i*7)%13)
}
shop(0);wornShop()
chain(dk,-34,-88,-25,-78,-20,-76,-12,-74,-6,-75,3,-78)
l(-21,-76,-21,-70,dk)
b(-22,-70,-20,-68,rust)
for(let j of [2,3,7,11])vine(-46+j,-82+j/2,3+j%6)
frame=1;clinic()
chain(wood,23,-31,23,-26,21,-24,22,-20,18,-17,18,-14)
chain(umber,23,-26,26,-26,27,-29)
chain(oak,-1,-38,-3,-34,-2,-31,-4,-28)
panel(3,10,1,7,12,8,1,wood)
for(let i of [1,5,9,12])vine(-38+i,-65+i/2,6+i%5)
frame=2;shop(2);wornShop()

function buttress(x,y,H,W,warm=false){
 let L=warm?claret:indigo,R=voids,T=warm?rose:verd
 block(x,y,W,W,H,L,R,T)
 for(let a of [0,H-12]){block(x,y-a,W+2,W+2,6,indigo,abyss,T);panel(x,y-a,-1,0,W+1,4,1,iron)}
 panel(x,y,-1,1,2,7,H-20,warm?rose:iron)
 panel(x,y,1,2,3,6,H-18,abyss)
 panel(x,y,-1,W-3,W-2,6,H-18,voids)
 for(let i=16;i<H-17;i+=21)panel(x,y,-1,1,W-1,i,1,voids)
}
function sunDisk(x,y,r,c){
 poly(c,x-r,y,x,y-r,x+r,y,x,y+r)
}
function furnace(){
 // Sealed reactor vault, viewed from the southwest
 let x=23,y=14,a=84,d=42
 block(x,y,a,d,89,deep,voids,petrol)
 for(let s of [-1,1]){
 let end=s===1?d:a
 for(let j=1;j<84;j+=7){
 panel(x,y,s,0,end,j,0,s===1?abyss:voids)
 for(let i=j%3*5;i<end;i+=17)panel(x,y,s,i,i,j,6,s===1?abyss:voids)
 }
 for(let j of [1,72,82]){panel(x,y,s,0,end,j,4,abyss);panel(x,y,s,0,end,j+4,1,s===1?indigo:iron)}
 }
 for(let u of [12,26,44,62]){
 l(x-u,y-u/2-89,x-u+35,y-u/2-106,indigo)
 l(x-u+3,y-u/2-90,x-u+35,y-u/2-106,verd)
 }
 for(let i of [10,26]){
 panel(x,y,1,i,i+7,16,45,abyss)
 panel(x,y,1,i+2,i+3,30,25,claret);panel(x,y,1,i+2,i+3,52,4,coral)
 }
 for(let i of [0,12,24,36,48,60,72]){block(x-i,y-i/2-89,10,10,3,iron,indigo,verd);panel(x-i,y-i/2-89,-1,0,3,2,1,sea)}
 buttress(56,-3,107,15)
 // portal recessed behind two raised ribs, light catches the inner returns
 for(let [u,v,k,c] of [[18,66,74,voids],[21,63,71,claret],[23,61,68,rose],[25,59,66,abyss],[28,56,62,claret],[31,53,59,rose],[33,51,55,coral],[37,47,51,flame],[40,44,50,hot]])panel(x,y,-1,u,v,10,k,c)
 for(let i of [27,55])panel(x,y,-1,i,i+1,12,53,flame)
 for(let i of [19,59]){
 panel(x,y,-1,i,i+7,10,61,voids)
 for(let j=17;j<68;j+=6)panel(x,y,-1,i,i+7,j,0,claret)
 }
 let X=x-42,Y=y-21-49
 sunDisk(X,Y,17,voids);sunDisk(X,Y,14,rose);sunDisk(X,Y,12,abyss);sunDisk(X,Y,7,coral);sunDisk(X,Y,4,hot)
 for(let i of [29,42,55])panel(x,y,-1,i,i+1,74,9,coral)
 for(let u of [64,3]){
 let X=x-u-6,Y=y-u/2+3
 buttress(X,Y,u===64?122:108,17,true)
 panel(X,Y,1,0,5,7,66,u===64?rose:indigo)
 panel(X,Y,-1,7,9,79,13,abyss)
 panel(X,Y,-1,7,8,82,7,coral)
 block(X,Y,21,21,15,claret,deep,iron)
 for(let k of [1,-1]){
 panel(X,Y,k,0,20,11,2,voids);panel(X,Y,k,0,20,13,1,k===1?indigo:rose)
 panel(X,Y,k,3,18,3,6,voids);panel(X,Y,k,5,16,4,3,k===1?deep:claret)
 }
 for(let i of [0,1,2]){
 panel(X,Y,-1,2,14,24+i*14,1,voids)
 panel(X,Y,-1,5,11,25+i*14,11,i==0?rose:claret)
 }
 for(let k of [1,3,6,11])panel(X,Y,-1,k,k,68,10+k,claret)
 panel(X,Y,-1,1,3,16,54,u===64?rose:coral)
 let Z=u===64?X+12:X-13,R=Y-21
 block(Z,R,6,6,3,rose,claret,flame);block(Z,R-3,4,4,3,coral,rose,hot)
 }
 // Even tread depth, 2:1 screen edges, two lit stringers
 for(let i=0;i<8;i++){
 let X=x-26-i*3,Y=y-13+i*1.5
 block(X,Y,32,3,16-i*2,rose,claret,i<4?flame:coral)
 l(X,Y-16+i*2,X-32,Y-32+i*2,i<4?hot:flame)
 }
 for(let u of [1,33]){
 let X=x-u-25,Y=y-u/2-12
 poly(claret,X,Y-18,X-21,Y+6,X-21,Y+12,X,Y)
 l(X,Y-18,X-21,Y+6,flame,2)
 }
}
function archive(){
 let x=8,y=11
 block(x,y,52,34,43,indigo,voids,petrol)
 for(let s of [-1,1]){
 for(let i of [1,13,25])panel(x,y,s,i,i+4,5,34,s===1?abyss:deep)
 panel(x,y,s,0,s===1?34:52,1,3,abyss)
 }
 panel(x,y,-1,6,46,5,28,abyss)
 for(let u of [10,23,36]){
 panel(x,y,-1,u,u+9,16,11,petrol)
 panel(x,y,-1,u+1,u+8,17,9,verd)
 for(let k=0;k<4;k++)panel(x,y,-1,u+2,u+3+rnd(5),19+k*2,0,k===3?ice:sea)
 panel(x,y,-1,u,u+9,10,1,indigo)
 }
 block(x-9,y+5,42,12,10,deep,abyss,verd)
 panel(x-9,y+5,-1,3,39,8,1,sea)
 for(let u of [10,19,28])panel(x-9,y+5,-1,u,u+3,4,1,iron)
 for(let u of [2,46])buttress(x-u-4,y-u/2+2,42,7)
 block(x,y-40,60,42,6,indigo,abyss,verd)
 panel(x,y,-1,5,55,40,1,sea);panel(x,y,-1,13,47,39,1,ice)
 block(x-5,y-57,25,16,7,indigo,deep,petrol)
 panel(x,y,1,24,29,5,12,deep)
 for(let i=0;i<3;i++)panel(x,y,1,11,15,17+3*i,1,iron)
 for(let u of [8,34,47])l(x-u,y-46-u/2,x-u+39,y-65-u/2,indigo)
 l(x-54,y-73,x-14,y-93,sea)
 for(let i=0;i<5;i++)l(x-25+4*i,y-74+2*i,x-15+4*i,y-79+2*i,abyss,2)
 for(let k of [0,3])chain(abyss,x+10+k,y-51,x+10+k,y-38,x+15+k,y-32,x+15+k,y-17,x+21+k,y-12)
 panel(x,y,1,25,29,22,7,sea)
}
function lift(){
 let x=9,y=10
 block(x,y,36,22,50,indigo,voids,verd)
 panel(x,y,-1,6,30,3,36,abyss)
 for(let u of [8,19]){
 panel(x,y,-1,u,u+9,4,32,deep)
 panel(x,y,-1,u+2,u+7,9,22,indigo)
 panel(x,y,-1,u+2,u+7,26,3,voids)
 panel(x,y,-1,u+2,u+7,26,1,flame)
 }
 for(let u of [0,30]){
 let X=x-u-3,Y=y-u/2+2
 buttress(X,Y,54,8)
 for(let j=0;j<3;j++)panel(X,Y,-1,1,6,6+5*j,2,flame)
 }
 for(let i=0;i<3;i++)block(x-6-i*3,y-3+i*1.5,24,3,5-2*i,indigo,voids,iron)
 for(let u of [5,14])panel(x,y,1,u,u+3,5,40,abyss)
 block(x,y-47,38,24,5,deep,abyss,petrol)
 for(let i=0;i<5;i++)l(x-28+5*i,y-70+2.5*i,x-16+5*i,y-76+2.5*i,voids,2)
 for(let u of [4,19]){
 panel(x,y,1,u,u+1,7,36,petrol)
 panel(x,y,1,u,u+1,11,5,verd)
 }
 l(x-35,y-70,x+1,y-52,sea)
 sunDisk(-9,-44,9,voids)
 chain(hot,-13,-46,-9,-42,-5,-46);chain(flame,-13,-43,-9,-39,-5,-43)
}
function terminal(){
 block(0,4,10,10,3,voids,abyss,iron)
 block(0,0,7,7,8,indigo,voids,petrol)
 block(0,-6,10,10,5,deep,abyss,verd)
 panel(0,-6,-1,1,9,1,1,sea)
}
function rover(){
 o(-25,-4,7,8,ink);o(-24,-4,4,5,wood)
 o(8,-21,7,8,ink)
 block(-9,5,24,49,14,umber,red,oak)
 panel(-9,5,1,0,49,4,2,rust);panel(-9,5,1,0,49,10,2,sand)
 for(let u of [2,18,36]){
 panel(-9,5,1,u,u+11,5,13,wood);panel(-9,5,1,u,u+11,6,12,brick)
 panel(-9,5,1,u+2,u+10,10,6,ink)
 }
 block(-4,-11,23,21,11,blue,ink,plaster)
 panel(-4,-11,-1,1,21,2,8,slate);panel(-4,-11,-1,10,11,2,8,ink)
 panel(-4,-11,1,2,14,1,9,slate);panel(-4,-11,1,2,5,1,8,zinc)
 block(-10,-9,24,7,2,rust,brick,sand)
 l(-29,-23,-20,-19,zinc);l(-19,-18,-14,-16,zinc)
 panel(-9,5,-1,0,24,0,3,blue);panel(-9,5,-1,6,18,4,6,dk)
 for(let v of [5,7,9])panel(-9,5,-1,7,17,v,0,ink)
 for(let i of [1,19])panel(-9,5,-1,i,i+4,5,4,light)
 block(18,-24,21,19,11,wood,dk,oak)
 for(let u of [5,15]){panel(18,-24,-1,u,u+2,1,10,ink);l(18-u,-35-u/2,37-u,-44-u/2,dk,2)}
 for(let u of [1,18,36]){let x=-6+u,y=6-u/2;o(x,y,7,8,ink);o(x+1,y,4,5,wood);o(x+1,y,2,3,dk);dot(x+2,y,oak)}
 l(-20,-31,-3,-23,sand,2);l(-13,-34,4,-26,oak,2)
 l(28,-27,28,-52,ink);b(27,-53,29,-51,brick)
}
frame=3;archive()
chain(abyss,-45,-64,-40,-53,-34,-50,-27,-49,-15,-51,-8,-57)
chain(abyss,-44,-63,-36,-52,-30,-51,-17,-54,-8,-57)
l(-30,-50,-30,-44,voids);dot(-30,-44,coral)
frame=4;rover();frame=5;lift()
chain(abyss,20,-43,20,-38,17,-35,19,-32,18,-30)
frame=7;furnace()
for(let [x,y] of [[-55,-116],[9,-74],[50,-92]]){
 chain(abyss,x,y,x-3,y+5,x-2,y+9,x-6,y+13,x-5,y+15)
 chain(abyss,x-2,y+9,x,y+12,x+2,y+12)
 for(let j of [1,5,6,10])dot(x-j,y+j,iron)
}
for(let [x,y] of [[-49,-130],[12,-91],[46,-108]]){
 chain(abyss,x,y,x+1,y+6,x+5,y+10,x+8,y+10,x+12,y+6)
 l(x+5,y+10,x+5,y+18,abyss);dot(x+5,y+18,coral)
}
frame=17;terminal()

function turbine(){
 for(let i of [-34,-12,19,36]){
 let j=i<0?i/2-4:-i/2+9
 block(i,j,8,8,7,wood,dk,oak)
 l(i-3,j-6,i*.61,-91,ink,4);l(i-3,j-7,i*.61,-91,umber,2)
 l(i-1,j-22,i*.61,-82,wood)
 }
 chain(ink,-21,-86,-20,-69,-14,-63,-8,-63,1,-81,14,-68,20,-85)
 block(6,-76,44,36,5,umber,ink,wood)
 block(6,-81,42,33,39,brick,red,rust)
 panel(6,-81,1,15,30,5,20,dk)
 for(let j=0;j<6;j++)panel(6,-81,1,16,28,6+j*3,1,umber)
 panel(6,-81,-1,2,5,4,31,red)
 panel(6,-81,-1,9,32,33,2,rust)
 for(let s of [-1,1])panel(6,-81,s,0,32,1,2,dk)
 for(let j=0;j<27;j++){let u=rnd(39);panel(6,-81,-1,u,u+2,5+rnd(27),1,pick([rust,red]))}
 for(let i=0;i<4;i++){l(-29+i*6,-135+i*3,-6+i*6,-147+i*3,brick)}
 l(-31,-137,4,-120,sand);l(6,-120,38,-136,rust)
 l(21,-128,21,-152,dk);b(20,-154,22,-152,red);dot(21,-154,light)
 panel(6,-81,1,3,6,9,27,dk)
 let x=-23,y=-107
 o(x,y,12,11,dk);o(x-2,y+1,10,10,blue)
 for(let a=0;a<3;a++){
 let t=a*Math.PI*2/3-.91
 let at=(u,v)=>[Math.round(x+u*.73*Math.cos(t)-v*Math.sin(t)),Math.round(y+u*Math.sin(t)+.31*u*Math.cos(t)+v*Math.cos(t))]
 poly(wood,...at(4,-3),...at(49,-6),...at(55,0),...at(12,6))
 poly(sand,...at(4,-2),...at(49,-5),...at(55,0),...at(12,4))
 l(...at(12,3),...at(55,0),pearl,2)
 }
 o(x,y,6,6,red);o(x-1,y,4,4,rust);dot(x-2,y-2,pearl)
}
function array(){
 block(0,14,51,48,24,wood,dk,sand)
 for(let s of [1,-1]){
 panel(0,14,s,0,48,16,6,ink)
 for(let u=1;u<47;u+=7)panel(0,14,s,u,u+1,3,20,s===1?umber:oak)
 }
 block(0,-10,52,50,4,oak,wood,plaster)
 for(let s of [1,-1]){
 l(s*24,-41,s*6,-91,blue,4);l(s*22,-42,s*5,-91,wood,2);l(s*17,-54,-s*12,-71,dk,2)
 }
 block(1,-74,13,12,16,blue,ink,slate)
 for(let j=0;j<14;j++){
 let a=48-j*2
 for(let i=-a;i<=a;i++)dot(i,-102+i*.54+Math.sqrt(a*a-i*i)*.43+j*2,i<0?wood:blue)
 }
 for(let i=-48;i<=48;i++){
 let v=Math.round(Math.sqrt(48*48-i*i)*.44)
 let y=-102+i*.54
 l(i,y-v,i,y+v,plaster);l(i,y-v+3,i,y+v-2,sand);dot(i,y+v,pearl)
 }
 for(let u of [-42,0,42])l(u,-102+u*.54,-19,-146,dk)
 l(0,-101,-19,-147,umber,3);o(-19,-147,4,4,brick)
}
function monolith(){
 buttress(0,8,122,33)
 for(let s of [1,-1]){
 for(let i of [0,1,2])panel(0,8,s,7+i*8,9+i*8,42,66,abyss)
 panel(0,8,s,14,17,52,49,sea)
 panel(0,8,s,15,16,72,27,ice)
 buttress(s*29,-5,57,14)
 }
 sunDisk(0,-69,13,abyss);sunDisk(0,-69,8,sea);sunDisk(0,-69,6,deep);sunDisk(0,-69,2,ice)
}
function acacia(dead){
 let branches=[[0,0,-5,-25,23,-46,36,-51],[-4,-19,-21,-38,-43,-47],[-3,-22,-3,-59,-14,-68],[13,-37,11,-63,24,-72]]
 for(let a of branches)for(let i=2;i<a.length;i+=2){
 let t=(i===2?4:2);l(a[i-2],a[i-1],a[i],a[i+1],dk,t);l(a[i-2],a[i-1],a[i],a[i+1],wood)
 }
 for(let i=0;i<3;i++)l(-11+i*10,1,-2,-12,dk,2)
 if(dead)return
 for(let [x,y] of [[-39,-48],[34,-50],[-18,-66],[22,-73],[0,-61]]){
 for(let j=0;j<4;j++){
 let c=[leaf,'666633',moss,lime][j]
 for(let i=0;i<17;i++){
 let u=rnd(42-j*6)-21,v=rnd(8)-j*3
 o(x+u,y+v,4+rnd(7),2+rnd(3),c)
 for(let k=0;k<4;k++)dot(x+u+rnd(14)-7,y+v-rnd(7),c)
 }
 }
 }
}
function lantern(){
 block(0,1,5,5,8,indigo,voids,iron);b(-1,-59,1,-5,voids);l(-1,-57,-1,-12,iron)
 l(0,-59,-17,-51,abyss,2);l(-1,-49,-11,-54,voids)
 l(-14,-52,-14,-45,abyss)
 b(-17,-46,-11,-37,claret);b(-16,-45,-12,-39,flame);b(-15,-44,-14,-40,hot)
 b(-18,-47,-10,-46,voids);b(-16,-38,-12,-37,rose)
}
function shard(){outcrop(0,true)}
frame=6;array();frame=8;monolith();frame=9;acacia(false);frame=10;acacia(true)
frame=11;block(0,2,19,13,8,red,dk,oak);o(-13,-5,6,6,ink);o(-13,-5,3,3,wood);crate(8,1)
frame=12;crate(-8,-2);crate(1,2);crate(-2,-9)
frame=13;lantern();frame=14;turbine();frame=15;shard();frame=16;buttress(0,4,44,14);panel(0,4,-1,6,8,13,14,sea)
png('divide',w,h*18,buf)

// Laboratory basalt. Broken flags preserve the walking plane through the light pools.
w=448;h=224;ox=224;oy=112;frame=0;buf=Buffer.alloc(w*h*4)
for(let v=-14;v<=14;v++)for(let u=-16;u<=16;u++){
 let X=12*(u-v),Y=6*(u+v)
 let dist=Math.hypot(X/201,Y/93)
 if(dist>1.04+rnd(16)*.01||dist>.71&&rnd(100)<(dist-.71)*190||rnd(39)===0)continue
 let n=pick(['72777b','828488','8e9091','909292','969899','a1a1a1','787c83'])
 let k=rnd(5)===0?3:0
 poly('242439',X-12,Y,X,Y-6,X+12,Y,X,Y+6)
 poly(n,X-12+k,Y-k/2,X,Y-6,X+11,Y,X,Y+5,X-10+k,Y+k/2)
 if(rnd(4)===0)l(X-9,Y-1,X-3,Y-4,'b6b6ba')
 if(rnd(7)===0)chain('373746',X+6,Y+3,X+2,Y+1,X+4,Y-1,X,Y-3)
 if(rnd(6)===0)for(let i=0;i<6;i++)dot(X+rnd(7)-6,Y+rnd(4)-2,pick(['4a4b59','5e6371','b8bbbd']))
}
png('flags',w,h,buf)

w=8;h=8;ox=3;oy=4;buf=Buffer.alloc(w*h*8*4)
for(frame=0;frame<8;frame++){
 let a=frame*Math.PI/4,x=Math.round(Math.sin(a)*2),y=Math.round(Math.cos(a))
 l(-x,-y,x,y,frame<4?oak:brick)
 dot(0,0,frame<4?lime:rust);dot(x,y,frame<4?moss:gold)
}
png('leaves',64,8,Buffer.concat(Array.from({length:8},(_,j)=>Buffer.concat(Array.from({length:8},(_,i)=>buf.subarray(i*256+32*j,i*256+32*j+32))))))

// Chipped basalt and sandstone. The shaded toe breaks into the same pebbles as the path.
function talus(x,y,s,cave){
 let shadow=cave?'090e2080':'4d303850'
 o(x+2,y+1,s,Math.max(2,Math.round(s*.24)),shadow)
 for(let i=0;i<s*2;i++){
 let u=x+rnd(2*s+1)-s,v=y+rnd(2+Math.floor(s*.44))-Math.floor(s*.21)
 let c=cave?pick([deep,indigo,'1d2a40',petrol,voids]):pick([wood,oak,sand,'a68157'])
 let r=i%6===0?2:1
 l(u,v,u+r,v,c);if(r===2)l(u,v+1,u+1,v+1,shadow)
 }
}
function stone(x,y,r,H,cave,grain=0){
 let [shadow,dark,face,side,top,edge]=cave?
 ['11132a','191d35','272f4c','323a56',grain?'34475c':'33425a',grain?'4c6a76':'465975']:
 ['513a43','70494a','905e50','a87558',grain?'bc8763':'c69869','e1b77d']
 let left=x-r,right=x+r,k=Math.round(r*.45),j=Math.floor(r/3),Z=y-H
 poly(shadow,left,y-2,left+1,Z+1,x,Z-4,right-1,Z,right,y-2,x+2,y+1)
 poly(face,left,y-2,left+2,Z,x+k,Z+1,x+j,y-1,x-3,y)
 poly(dark,x+j,y,x+k,Z+1,right-1,Z,right-1,y-3,x+k,y)
 poly(side,left+1,y-2,left+2,Z,left+k,Z+1,left+k-1,y-1)
 poly(top,left+1,Z,x-k,Z-j,x+2,Z-j-1,right-1,Z-2,right-2,Z,x+j,Z+j,x-k,Z+2)
 l(left+2,Z,x-k,Z+2,edge)
 if(H>10){
 chain(dark,x-2,Z+j,x-1,Z+j+5,x-3,Z+j+6,x-4,y-2)
 l(x+k+2,Z+3,x+k+1,y-5,shadow)
 poly(side,x-2,Z+j-1,x+2,Z+j-2,x-1,Z+j+3)
 l(x-k,Z+2,x-k+1,Z+5,top)
 b(x+1,Z-j,x+3,Z-j,edge)
 }
}
function outcrop(v,cave){
 seed=916+v
 talus(0,-1,31,cave)
 let shapes=[
 [[-14,-6,12,17],[1,-3,14,31],[16,-3,9,19],[-8,0,10,11],[-21,1,6,6],[9,2,6,5]],
 [[13,-4,13,23],[-11,-3,15,14],[4,0,12,9],[21,0,6,5],[-20,0,6,6]],
 [[-7,-6,14,26],[13,-5,11,9],[-20,-1,8,14],[-5,1,8,9],[8,3,9,5]],
 [[12,-4,11,11],[2,-3,12,15],[-14,-2,9,8],[3,1,9,6],[20,-1,4,3]]
 ]
 for(let [x,y,r,H] of shapes[v])stone(x,y,r,H,cave,rnd(2))
 for(let i=0;i<12;i++){
 let u=rnd(56)-28,v=rnd(4)
 if(i<5)stone(u,v,3+rnd(2),2+rnd(3),cave)
 else l(u,v-2,u+2,v-2,cave?petrol:oak)
 }
 if(cave){
 let a=shapes[v][0],X=a[0],Y=a[1]-a[3]
 chain('447980',X-8,Y+1,X-4,Y+2,X-3,Y+6,X,Y+8)
 l(X-5,Y+2,X-4,Y+4,'519a9d')
 }else{
 for(let j=0;j<7;j++){let X=rnd(42)-21;l(X,2,X+1,1-rnd(6),pick([leaf,moss,sand]))}
 }
}
function vein(row,f){
 let cave=row>=5,t=row===10?4:row%5
 seed=349+row*127
 let low=cave?voids:umber,mid=cave?indigo:wood,lit=cave?iron:oak,rim=cave?'5d7884':sand
 talus(0,0,17,cave)
 if(t===0){
 // A coil torn out of a sunken motor
 poly(low,-11,-2,-8,-8,2,-10,10,-4,7,1,-3,3)
 poly(mid,-11,-3,-7,-9,1,-11,6,-9,-3,-2,-7,-1)
 poly(lit,-8,-7,-4,-10,1,-11,3,-10,-4,-6)
 for(let i=0;i<3;i++)l(-6+i*2,-8-i,-3+i*2,-5-i,low)
 for(let j=0;j<3;j++){
 let X=j*3-1,Y=-2-j
 chain('ab563d',X-2,Y+2,X-4,Y-2,X-2,Y-5,X,Y-5,X+1,Y-3)
 l(X-3,Y-4,X-1,Y-5,cave?'d58353':'ef9c55')
 }
 chain('a55d44',6,-5,9,-4,10,-1,14,0)
 }else if(t===2){
 // Water seeping from an intake pipe
 o(0,-1,12,4,cave?'235065':'5d8179')
 o(1,0,7,2,cave?'316e7c':'76a399')
 stone(-8,-3,6,6,cave)
 b(-5,-11,0,-4,low);b(-5,-11,-4,-5,lit);b(-4,-12,5,-8,mid);l(-4,-12,5,-12,rim)
 o(5,-10,3,3,lit);o(5,-10,2,2,low);l(4,-9,4,-3,cave?sea:aqua)
 l(1,-2,6,-2,cave?'4caaa9':'bbd2b8')
 l(2-f,0,5-f,0,cave?'4b929a':'a3bfa7')
 b(-14,0,-13,1,lit)
 }else if(t===3){
 for(let [x,y,r] of [[-6,-3,7],[5,-3,6],[1,0,8]]){stone(x,y,r,4,cave);l(x-r+2,y-4,x,y-3,'c06041');l(x,y-5,x+3,y-6,'db8451')}
 }else{
 let frost=t===4
 stone(-4,-2,9,6,cave);stone(6,-1,7,5,cave)
 for(let [x,y,H] of (row===10?[[5,-4,8],[0,0,6],[-4,-1,5]]:[[-6,-2,6],[0,-1,10],[5,0,6]])){
 poly(frost?'4b607d':'b2643d',x-2,y,x-2,y-H+2,x+1,y-H,x+3,y-H+1,x+2,y)
 poly(frost?'7a93a8':'e79b49',x-2,y-2,x-2,y-H+2,x+1,y-H,x,y-3)
 l(x-1,y-H+1,x+1,y-H,frost?'b0d0cf':'f4d585')
 }
 }
 for(let j=0;j<6;j++){let X=rnd(24)-12,Y=1+rnd(3);l(X,Y,X+2,Y,j%2?lit:mid)}
 if(!cave)for(let X of [-14,11,13])l(X,2,X+1,-rnd(5),pick([leaf,moss,sand]))
 let px=[1,0,4,3,0][t],py=[-8,-11,-11,-8,-11][t]
 if(row===10){px=6;py=-12}
 if(f===1)dot(px,py,pearl)
 if(f===2){l(px-1,py,px+1,py,cave?'aad8dc':plaster);l(px,py-1,px,py+1,cave?'b3dbdf':plaster);dot(px,py,light)}
}
function writeFrames(name,cols,rows){
 let data=[]
 for(let r=0;r<rows;r++)for(let y=0;y<h;y++)for(let c=0;c<cols;c++){
 let q=((r*cols+c)*h+y)*4*w
 data.push(buf.subarray(q,q+w*4))
 }
 png(name,w*cols,h*rows,Buffer.concat(data))
}
w=80;h=56;ox=40;oy=44;buf=Buffer.alloc(w*h*8*4)
for(frame=0;frame<8;frame++)outcrop(frame%4,frame<4)
writeFrames('outcrops',1,8)
w=44;h=32;ox=22;oy=23;buf=Buffer.alloc(w*h*44*4)
for(frame=0;frame<44;frame++)vein(Math.floor(frame/4),frame%4)
writeFrames('deposits',4,11)
