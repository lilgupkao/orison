// Stillmere • integer pixel construction for the Divide. Run with node from the project root.
const fs=require('node:fs'),z=require('node:zlib')
function png(name,w,h,bytes){
 const u=n=>{let a=Buffer.alloc(4); a.writeUInt32BE(n);return a}
 function chunk(s,b){let p=Buffer.concat([Buffer.from(s),b]);return Buffer.concat([u(b.length),p,u(z.crc32(p))])}
 let raw=Buffer.alloc((4*w+1)*h)
 for(let i=0;i<h;i++)bytes.copy(raw,(4*w+1)*i+1,w*4*i,w*4*(i+1))
 fs.writeFileSync((name=='kiln'?'art/camp/':'art/expedition/')+name+'.png',Buffer.concat([Buffer.from('89504e470d0a1a0a','hex'),chunk('IHDR',Buffer.concat([u(w),u(h),Buffer.from([8,6,0,0,0])])),chunk('IDAT',z.deflateSync(raw,{level:9})),chunk('IEND',Buffer.alloc(0))]))
}

// Original pixel cels for the two expedition regions. Each string is one pixel row.
// The game consumes the completed PNG strips directly. Run from the game folder.
let w,h,buf,frame,ox,oy
function writeFrames(name,cols,rows){
 let data=[]
 for(let r=0;r<rows;r++)for(let y=0;y<h;y++)for(let c=0;c<cols;c++){
 let q=((r*cols+c)*h+y)*4*w
 data.push(buf.subarray(q,q+w*4))
 }
 png(name,w*cols,h*rows,Buffer.concat(data))
}
const art={}
const paints={
 'k':'171522','1':'262334','2':'393646','3':'555366','4':'878596','5':'bbb4ad',
 'r':'8b4937','u':'c57843','v':'f7bb6a','w':'fff3cd'
}
function model(name,colors,legs,rows,fx=[]){
 let [a,b,c,d,e,x,g,z]=colors.split(' ')
 art[name]={shades:{...paints,a,b,c,d,e,x,g,z},legs,rows:rows.trim().split('\n'),fx}
}


// Tesla. Porcelain isolators wound in tarnished copper, a low hood with an offset lens.
model('tesla','423653 635375 8d7e9f bbb1c5 e3d9d9 9055b5 dba0fc fbf6ff','stride',`
...................5
.....4............d5c
....cdc..........1u12
....2r1..........3dcb1
...3dc31.........23ba1
...13ba1........1duuc2
...cuu32.....eddb33ba1
...13ba2..5dddddcbua21
....ua12.eddccccbb2a1
....1211dccbc3bba121k
.....1k23baaa11aa2u21
.....1121kkkkk12312k
....1kkxggzggxk22c2k
....k12kkxxxk1k3db1
.....k2b1kk1123cb21
......k2c34cbbba212r
.......11aa111k1k1
.........k2112kk`,[[4,1],[19,0]])
// Arcjet. Swept induction fins fold around a needle-shaped keel.
model('arcjet','493650 725579 997fa7 c8b6c8 eadac5 327e84 68ebd7 e5fffa','float',`
..........................3
..2.....................34c
..43.............4.....3dc1
..2c3...........43...2dcbaa
...4bc.........32...3cb11a
...1ac3....e5dd31..3cb1ka1
....1ac3..dddcbb32cc31kb2
....1bb32ddccbbbab3111cb
....k2b2dcbubbba1123k2a1
.....1a2311kkk1k2c3akb1
.....11kxgzggxk13ba111
......12kkkk1122b21ba1
......2k1322ab33a1k2a1
......21.12a1db11k.1b1
......x1..11bc21...2x1
......g....k32k....1g
...........k21.....g
............x`,[[6,15],[20,16]])
// Prism. Split glacial shoulder plates and a recessed range finder.
model('prism','233346 245068 357888 76b5bb c5e6d6 2599b4 68ffeb f0fff4','spider',`
.....................d
...................edc
...d..............ddc1
...cd...........edcc21..c
...bcc....e....ddcbb2..dc
....ddb..dd...dccb131.dc1
....cbdcedd..ddbb1bb2cc1
.....cbdddc5dcb21cca3b21
.....badddcdcb1acb113a1
.....1becdcbb1abb1k2c1
......3dcbbb21a11k2b1
.....dcb1k11k2123dc2
....cb1kggzx1k2ccb1
....1kkkxxk1krcb21
.....1321123ru21
......113ccbaa1
.........2a11k`,[[3,2],[21,0]])
// Bellow. Double stacks, one cracked, vents beneath a sloping iron brow.
model('bellow','622f35 954538 bb603c de8850 f3bd77 d54329 ff8726 fff388','heavy',`
...................45
.........45.......31121
........3122......3ra11
........ur21......2ba12
........2b11......1aa12
........2a11...deddc2b2
.......24413edddcccb32a1
......2uu34dccccbccbb321
.....3ddcccbbaabbbaaa221
....4cbbb2aa11212ubba131
...3b2111kk12r2aa2a11221
..1121gzgg1k21cu2a1123ak
..1k11k1111karbb1123ub1
...2ckgkgkgk2ca2121ab1
...1akzkzkgk1a1212111k
....11xkxkxk1k3341k
.....2a22111231k1
.......k1aab21k`,[[9,0],[19,0]])
// Sirocco. Desert turbine cowls staggered behind a forward cockpit.
model('sirocco','66443c 915e42 b48456 d3a369 f3d8a0 ca612e fdbc4d fff6cc','stride',`
....................2
....................1
.................ee5c31
..............eddca11231
.....554.....3cc21k33ka1
....4cba31..3cb2122211b21
...3bb1k11.3cb1k21e2k2a21
..3ba13b1edcb21kudz122b21
..2ak122ddccba123c1121a1
..2b1ur3ccbbba1211k12b21
..1a112b21aabbb21aba311
...1a111kkk1a11233111k
....122xggzx1k3cb1121
......1k1111k2ab1.12
.......21cd32a12...1
........111211`,[[4,7],[21,7]])


// Pitch. Two battered saddle tanks, a pressure hose, and a down-turned lance.
model('pitch','563741 8a5540 b37d47 d79d50 f3c476 db592d ff943e fff39f','spider',`
..............34....34
.............1321..1231
............4vvb35ddca21
...........3dccc2edccb21
..........1bcbb121baba1
..........23aa2223aaa12
.........45ddc3211uua13
.......55dccb33a211112b2
......3dcbbbba1133bba1a1
.....2b21111a1r2bcb31a12
....11gggzxk1213ua2k121
...421kk1k231a211k13321
..1322a1221k12322k1kk1
.131..k11k12bc21kk1
21k.....kkk1a11k
a1`)
// Flare. A forward tank with a ceramic heat guard, igniter and flexible gas feed.
model('flare','692e34 973e31 c65c36 e68b50 f3ca83 e44220 ff8c25 fff4af','stride',`
..................4
..............4..32a
.............32a.1r1
.............1r1.121
...........dd432ub2
.........eedccbb321
........ddcbbcbb3a1
.......4cbccbbba111
......4dcbaaa1211a21
......b21111k233ra21
.....11xggzk2ccba112
.....21kkk11cb3a1131
......11au21a1k12121
..3r2..1211k1u23a12
.4dr331k132k2bc31
.2au3ba111k11211
..11..11k121
........12k`,[[14,1],[18,0]])
// Brine. A bladder of ribbed sea glass, flexible intake and narrow diving helmet.
model('brine','23404d 28606a 458486 82b8a1 c5d5b6 2baba6 82f4df f3ffcb','stride',`
...............23
..............211233
.............u1321..2
...........54ddc312
..........5edcbbcb21
.........3ddcb2bbcc2
........2cca12cb2ac31
.......413212dcbb2bc1
......5ddc121cbggc2b1
.....4cbc311acgccb221
....2b21112k2cccb23a1
....1kgzxk1r21abc32a1
...21k1112ua11k1a221
..21.13221211k11211
..12....1211322k11
...32..11.k11k1
....1112`)
// Rime. Frost-cut, overlapping armour plates on a low hound chassis.
model('rime','303450 485677 708bac a7c7d6 e1e4cf 487de6 74c9ff e7faff','hound',`
....................4..5
..................edc.4c
...............5.edc24c1
.............5ddcdc2dbb1
..........5.eddcdc23cba1
........eddcdc3cb13cba3a1
.......edcbcc3cb12cba2cd2
......dcbb2c2ca13ba12bc21
.....cc211a1b112a112aa11k
....3312321112311311k1ba1
...3daaa1221k1a3431k12c2
..3b11kk13c21k11k1kk1a11
.21xggz21ba11kk....k1k1
.11kkk11321
..11.1k..1`)
// Shepherd. A signal staff lashed to a derelict survey walker with a ragged mantle.
model('shepherd','37403c 536549 80905d aab073 e2d19a c64839 ff8755 fff0bd','stride',`
....v.................4
..4u54...............21
..3c3a.........45..321
...21........edcb313a
...11......eddcdccb21
...21.....4dcccbba332
...r1....5cbba1123b12
...11...4ca111kk211ak
...31..321xggz112ca21
...211.1k11kk113c3213
..13212121223aba1212r2
...31..13u2ab12123ba21
...2...2111kk1b34dc211
...1...3a21k122bcba1.2
...1..2cb112311aa1b1..2
...2..2a2121121ab.a2
...1.131.k1.21..1..a
...1..1..11`,[[4,0],[22,0]])
// The Choir. Three satellite bells with exposed voice coils and swaying wires.
model('choir','492e49 79536a a77787 cfa08e f6cf96 bc5479 f6a5ca fffad5','float',`
...........45
...........3b
.......2.12ub2...4
......32145dcb321
.......35edcbba21
....45ddccbaaa121
......3ba1111k3bc1
.....4d21xgzxk1bb1
.....3b1kxggxk123a1
.....211k1xg1123a1
......212kkk113b21
......1c33221au211
.....1rccbaabb1k.1
....2aa1121111k1.2
...23a1.32.1.21
...11...11.2..11
.......21..1...1
........1..2
...........u`,[[11,0]])


// Mother Zero. A cortical spindle suspended inside the split hull of a server barge.
model('mother','492338 722e43 a03b4a d45755 f99a6c eb2947 ff6960 fff1ae','float',`
.....................5......v
..........u..........2......3
..........2.........43...2.21
.....4....13......3321.21.3a1
......31..2b41.5ddcba2354b31...4
......23a.21b3dccbbadcbba21..21
.......2b321cb211aabba1132.331
.......24dcbaa111a1121aabcaa1
.....34edbc311kkk12ca212ab4311
....5dcba1211xxxkk13baa1abaac31
...4cba112kxgggggxk12abb2k12bba2
..2a31133kxggzzggxk1cu21112aaa321
.23a211b2k1ggzggxk12ca123121113a21
.1a1211cb21kxxxk12bba21ka211ba11121
2a112ba1ab3211123aba11k11211aba2.11
21..2a1132111baa2112kr12113b211...1
1....1k.12ba11kk1121ab2k.2a112
.....2..2aa1132213cb31k..112.2
.....1...131.1a1.1a11..2.21..1
.........21..12k.12...1..1
..........1..21..1....2
.............1....2
.............x`,[[10,0],[28,0]])
// Atlas. Staggered exhausts and anchor feet around a decommissioned strip-mining rig.
model('atlasBot','593239 883e35 af523b d4774c eeb275 e64727 ff952a fff4ac','siege',`
..................................v
..................................1
.....................4............1
.............45......1..........4532
............2113....21.........321111
............3dc21..323.........2ddcb1
............2ba11...11........21bba11
............2a113..2344ddd5...2331211
.............133454edddccbb33321bba11
............234ddccccbbaabccba1122212
..........245edcccccb311112abbba3uc21
.........3dcccccbbbbbbaaaabaaacbb21122
........2bbbbaaaaaaaaaaabbbbbbbbbba11322
.......23311111111111121aabbcccbaaaa3ba31
.......11kxxggggzgggxk11a23aaaaaaaabbba21
.......12kkkxxxxxxxkk113bba211111baaa3321
........2111111111112ucbaa113333baaa33aa1
....45433aabcccccbbbbaaa1121111aa1223dd431
...4dcbba21aaaaaaaaaa1111133a322kk1112aaba3
..4cbaa1123111111111111221aba212k12cb212abc2
..3ba1121a31kkk1gg1kk1ka3aba211112bba11213b21
.23a121121aa21k1xx1kk1aaba311211aba3211kk1a13
.2a121122112bbbaaaaabbba12r112k1a112k1...11221
.122a311...112bbb21111k1kk1k...12k1...2...1a221
.121221..2111111k11k1.11.1....1112....1...1221
.113a21.232k..2..1..2..2....2..1211.......12a11
.12ba123a21...1..2..1.......1..1a211......1ab21
.2aa113ba1....1..1..........1..11b31......1aa211
.1a112a21........................1221......1a121
.121.111..........................1121.....11211
..11...............................111......111`,[[13,3],[34,3]])


const feet={
 stride:[
 ['..3a1......231','..221......13b1','.13k........12a','.21.........121','.31.........k31','.1..........k2','11..........11'],
 ['.3a1.......231','.221......13b1','..13k......12a','..21.......121','.31........k31','.1.........k2','11.........11'],
 ['..3a1.......231','..221.......13b1','..13k........12a','...21........121','...31........k31','..11.........k2','............11'],
 ['..3a1......231','..221......13b1','.13k.......12a','.21.........121','.31..........k31','.1...........11','11']
 ],
 spider:[
 ['....2a1.11....k23.1b2','...3b11.21....k31..3c1','..2a1..12......21...2a2','..11...21......k2....11','.21...11........1....21','.1..............1.....1','11..............11....1'],
 ['...2a1.11....k23.1b2','..3b11.21....k31..3c1','..2a1..12.....21...2a2','...11..21.....k2....11','..21..11.......1....21','..1............1.....1','...............11....1'],
 ['....2a1.11....k23.1b2','...3b11.21....k31..3c1','..2a1...12.....21...2a2','..11.....21.....k2..11','.21.....11.......1..21','.1...............1..1','11...............11']
 ],
 heavy:[
 ['..4ba1.11........11.3c31','.3cb21.21.......112.2cb21','.1aa1..21.......1k2..2a11','.21k..11........111..13b1','131..11...........11..121','1k1...................1k1','k11...................111'],
 ['.4ba1.11........11.3c31','.3cb21.21.......112.2cb21','.1aa1..21.......1k2..2a11','..21k..11........111.13b1','..131..11.........11.121','..1k1................1k1','.....................111'],
 ['..4ba1.11........11.3c31','.3cb21.21.......112.2cb21','.1aa1..21.......1k2..2a11','.21k...11........111.13b1','131....11..........11121','1k1..................1k1','k11']
 ]
}
feet.hound=[
['.....23b1..........2c3a1','....1cb1.1k.......1ba121','...2cb1.21........1a1.12','...121.21..........21..21','....31.12.........13..12','...21.............21..21','..11.............11'],
['.....23b1..........2c3a1','.....1cb1.1k......1ba121','....2cb1.21.......1a1.12','.....12121.........21..21','....131.12........13..12','....11...........21..21','................11'],
['.....23b1..........2c3a1','....1cb1.1k.......1ba121','...2cb1..21.......1a1.12','...121..21........21..21','...31...12.......13..12','..21.............11.21','.11']]
// Undercarriages overlap moving shells in every pose. Plates are biased
// toward the near side of the chassis, with one exposed actuator in shadow.
const yokes={
 stride:['.....21kk2','..13b2112112','..2a112k13221','..112....12b1','..21......121','..1........11'],
 spider:['..........21kk1','......332a111k112','....23aa21k121131b21','...3cb11111kk1k112bc2','...1a1..12....111..11'],
 heavy:['.........k1a221','.....22112a311122221','..43ba11k11111ka213bb3','.3cba21211...1122112bc2','..211..11........1..111'],
 hound:['...........21a21','.......23ba111k11232','.....3bc211kkk1123ba1','....1ba11......121bc31']
}
function render(name){
 const {shades,legs,rows,fx}=art[name]
 w=name==='atlasBot'?64:44;h=name==='atlasBot'?48:34;ox=w/2;oy=h-4
 buf=Buffer.alloc(w*h*32*4)
 let span=Math.max(...rows.map(row=>row.length)),left=-Math.floor(span/2)
 for(frame=0;frame<32;frame++){
  let t=frame%8,state=frame>>3,attack=state==2,move=state==1,down=state==3
  let kick=attack?[0,1,2,0,-2,-1,0,0][t]:0
  let firing=attack&&t>=3&&t<=5
  function pix(x,y,c){
   if(c==='.'||!c)return
   if(!shades[c])throw Error(c)
   if(x+ox<0||x+ox>=w||y+oy<0||y+oy>=h)throw Error([name,x,y,frame])
   buf.writeUInt32BE(parseInt(shades[c]+'ff',16),((frame*h+oy+y)*w+ox+x)*4)
  }
  function stamp(a,x,y,body=false){
   a.forEach((row,j)=>[...row].forEach((c,i)=>{
    if(c=='.')return
    if(body&&down){
     let level=y+j+t*t+((i%3+5)%3)*Math.max(0,t-1)
     if(level>0)return
     pix(x+i,level,t>=2&&c!='k'?'2':c);return
    }
    if(body&&c=='g'&&t==6&&!attack)c='x'
    else if(body&&firing)c=c=='x'?'g':c=='g'?'z':c
    pix(i+x,j+y,c)
   }))
  }
  if(down&&t>=2){
   stamp(['........43b21','...3a2121321ka2..2','1.11k1a111kkk11k212.1','....kk....11...k1'],-10,-3)
   if(t<5)for(let j=-2;j<=2;j++)pix(j*t*2,-(5-t)*2-Math.abs(j)*2,j%2?'u':'w')
   if(t>=5){
    if(legs=='siege')stamp(['........3a1k2221','.....2112uu31bba1k2111....21','..12r311k1abbaa11111k132ba211','k1kk111k1k1k211kkkk112kk1kkk112'],-16,-4)
    else stamp(['......43u1','....23cba1b3111','.a113a11k122ab12','11kk1k1.k1k1111k1'],-8,-4)
    continue
   }
  }
  let floating=legs=='float'
  let gap=name=='mother'?2:legs=='siege'?0:floating?5:legs=='heavy'?4:legs=='hound'?2:5
  let y=-rows.length-gap+(legs=='siege'?0:(move?[0,1,1,0,-1,0,1,0][t]:floating?[0,-1,-1,-1,0,1,1,0][t]:[0,0,0,-1,-1,-1,0,0][t])+(attack?[0,1,1,0,0,-1,0,0][t]:0))
  let x=left+kick
  if(floating&&!down&&name!='mother'){
   if(t%4!=3)pix(0,-3+(t%2),'x')
   if(t%4==1)pix(1,-1,'g')
  }else if(!down||t<2){
   let steps=feet[legs]
   if(steps){
    let yolk=yokes[legs];stamp(yolk,-Math.floor(Math.max(...yolk.map(s=>s.length))/2),legs=="hound"?-9:-10)
    let pose=move?[0,1,1,0,2,2,0,steps.length-1][t]:0
    stamp(steps[pose],-Math.floor(Math.max(...steps[0].map(s=>s.length))/2),-6)
   }
  }
  stamp(rows,x,y,true)
  if(name=='tesla'&&!down){
   if(t==1||firing)stamp(firing?['..........gx','.......xgz..gx','....xgg......xg','..gg...........g','.x']:['...........xg','..........x..x','....x...gg....x','...g.gxx'],x+4,y-1)
  }
  if(!down){
   for(let [u,v] of fx){
    let X=u+x,Y=v+y
    if(name=='bellow'||name=='flare'){
     if(firing||t==1)stamp(firing?['.u','vg.','ggv','uzg']:['.3','2.'],X-1,Y-(firing?4:2))
    }else if(name=='sirocco'){
     let a=['.4.','.v.','.3.'],b=['4..','.v.','..3'],c=['...','4v3','...'],d=['..4','.v.','3..']
     stamp([a,b,c,d][(t+(u==4?2:0))%4],X-1,Y-1)
    }else if(firing||t==1){
     stamp(firing?['..g','gx.','.z.','.g.']:['.x.','..g'],X-1,Y-(firing?3:1))
    }
   }
   if(firing){
    let i=rows.findIndex(r=>r.includes('z'))
    if(i>=0){let j=rows[i].indexOf('z')
     if(t==4)stamp(['...g...','xggzggx','...g...'],x+j-3,y+i-1)
     else if(t==3)stamp(['ggzx'],x+j-2,y+i)
    }
   }
  }
 }
 writeFrames(name,8,4)
}
const wanted=process.argv.slice(2)
for(let name in art)if(!wanted.length||wanted.includes(name))render(name)

// Kiln retains its old face and back casing. New runners join the
// four hip pins to the belly during recoil and the full stride.
function kiln(){
 w=44;h=34;buf=Buffer.alloc(w*h*32*4)
 let pal=Object.fromEntries([...'knsdghwyrcoazbptv'].map((c,n)=>[c,'1d1c29 363242 66646a 475358 929f98 d6d3b5 fff4ce 9cfaff 8c4134 d96639 653530 ffaf43 488888 a28760 695379 b8a6ca 535973'.split(' ')[n]]))
 function print(x,y,cels){cels.trim().split(/\s+/).forEach((line,j)=>[...line].forEach((p,i)=>{
   if(p!='.')buf.writeUInt32BE(parseInt(pal[p]+'ff',16),4*((frame*h+y+j)*w+x+i))
 }))}
 for(frame=0;frame<32;frame++){
  let t=frame%8,r=frame>>3
  if(r==3&&t>=5){print(9,23,'......ssgggghs.... ...ssgdssdddnknnk. ..ndnnnkpppdnnk... .nnkdddnknnnkssnnn.. knksdkkknnknnnkkksdnknn. ..kk.......kkk......kk..');print(14,25,'rcro..oork');continue}
  let z=(r==0?[0,0,-1,-1,-1,0,0,0]:[0,-1,0,1,0,-1,0,1])[t]+(r==3?[0,1,3,5,8][t]:0)
  let step=r==1?[0,1,2,1,0,-1,-2,-1][t]:0, recoil=r==2?[0,1,1,-2,-3,-1,0,0][t]:0
  print(13,16,'.....nnnnnnnnnnkkk ..nddddddnknrrnnnkk .nnnnknnknnnkkknnnk .nkkknkkkkkknssnknk .kk..k...k...kk..k')
  for(let [x,d] of [[10,step],[16,-step],[25,step],[30,-step]]){
   print(x+d,18,x>20?'nkk. .dnk .ksnk ..knn. ..sgsn. .sdnn.. .nk.... dk..... dk..... .k..... .k..... .k.....':'....knn ...kdn. ...nsn. ...knn. ..sgsn. .sdnn.. .nk.... dk..... dk..... .k..... .k..... .k.....')
  }
  print(7+recoil,7+z,`
  ..................s..sd...
  .................nng.nnk..
  ..............bbbbrndnnk..
  ..........bbaaccrrorrrnn..
  ........bcccccrrooobbbonk.
  ......bcccbbssssddddrroonk
  .....brrrsddnnnnbbgssronnk
  ....bonnknknnnnkrrcbsdrokk
  ....kkkknnnaacnnoorrnsdkk.
  ...snnnnkkkccrnnknnkknkn..
  ..ggdkkggknnnnkggsnknnnk..
  ..dskknsksgggdnsddnk.kk...
  .knkk.brrrcbrnknknk.......
  aacnkknrrrronknknnk.......
  aacokknnnnnknk............
  .kkk......................`)
  print(16,16+z,t%4<2?'awaa':'acca')
  if(r==2&&t>=2&&t<=5)print(1,18,'....c.. ..aacc. ccawwaa .caawa. ...c...')
 }
 writeFrames('kiln',8,4)
}
if(!wanted.length||wanted.includes('kiln'))kiln()
