"""Author the expansion PNGs using Python 3.12, Pillow, NumPy, SciPy and Shapely 2.x."""
from pathlib import Path
import math,random
from PIL import Image,ImageDraw
import numpy as np
from scipy.ndimage import distance_transform_edt,binary_erosion,label
base=Path(__file__).resolve().parents[1]
art=base/'art'/'frontier'
art.mkdir(exist_ok=True)
r=random.Random(1629)
W,H=4224,2376
OX,OY=1152,792
def pos(x,y):return (int(x)+OX,int(y)+OY)
def path(d,points,color,w):d.line([pos(*p) for p in points],color,w,joint='curve')
def lake(d,x,y,a,b,col):
    d.ellipse((*pos(x-a,y-b),*pos(x+a,y+b)),col)
def dist(im):
    return distance_transform_edt(np.array(im),sampling=(1.5,1)).astype('f')
def noise(w,h):
    return np.asarray(Image.frombytes('L',(w,h),r.randbytes(w*h)).resize((W,H),Image.Resampling.BILINEAR),'f')/128-1
def pal(cs):
    return np.array([tuple(bytes.fromhex(t)) for t in cs.split()],np.uint8)
def ramp(values,cs):
    p=pal(cs);return p[np.clip(values,0,len(p)-1).astype('uint8')]
# Centers, architecture, and the resident of each safe house
houses=[(838,361,0,'Mara'),(-691,232,1,'Dov'),(-407,391,0,'Nell'),(-622,-464,2,'Ivo'),(554,-403,3,'Ena'),(1502,242,2,'Ru'),(2138,-352,3,'Sol'),(2620,482,2,'Ada'),(2288,1128,1,'Kit'),(987,1135,0,'Min'),(-430,1168,1,'Lev')]
# Long sight lines from the paths to towers, slag walkers and wrecks
sites=[('cistern',-574,-339),('wreck',-859,-512),('spire',-169,-361),('arch',407,-292),('spire',624,-483),('arch',875,-586),('wreck',1230,-360),('spire',1630,-540),('arch',2258,-452),('spire',2512,-400),('cistern',1516,424),('hulk',1796,171),('wreck',1597,673),('crown',2734,252),('arch',2486,333),('hulk',2842,685),('wreck',2589,1133),('hulk',1975,1350),('cistern',1324,1264),('spire',730,1340),('wreck',222,1112),('arch',-285,999),('hulk',-906,1006),('hulk',-802,574),('spire',-299,105),('wreck',-155,571),('crown',-842,-198),('cistern',2910,-504),('arch',2558,915),('spire',1369,870),('wreck',1210,179)]
roads=[
# West and north
[(65,516),(-102,516),(-255,507),(-443,413),(-586,335),(-730,263),(-853,201),(-1004,125)],
[(-853,201),(-650,99),(-700,-69),(-657,-224),(-655,-431),(-734,-577),(-978,-673)],
[(-997,-330),(-820,-297),(-655,-431),(-403,-510),(-229,-412),(-89,-295),(129,-246),(248,-276),(362,-261),(516,-362),(738,-376),(837,-544),(1095,-602),(1301,-509),(1472,-335),(1723,-327),(1907,-388),(2103,-311),(2271,-325),(2393,-205),(2629,-187),(2785,-291),(2928,-415)],
[(-657,-224),(-406,-159),(-263,-43),(-208,164),(-255,507),(-297,604),(-458,751),(-659,797),(-755,704),(-819,568),(-819,452),(-586,335)],
[(521,90),(488,-97),(516,-362),(616,-594),(729,-702)],
[(922,188),(1077,175),(1283,255),(1468,279),(1625,289),(1752,371),(2020,423),(2217,386),(2440,397),(2588,514),(2765,540),(2972,456)],
[(1468,279),(1375,135),(1380,-103),(1472,-335),(1478,-591)],
[(1918,-668),(1907,-388),(1990,-202),(1952,-54),(2040,169),(2020,423),(1925,614),(1981,736),(2131,825),(2190,1045),(2251,1163),(2411,1248),(2732,1223),(2873,1296)],
[(2393,-205),(2523,-36),(2440,145),(2440,397),(2584,340),(2736,368),(2872,247),(2838,88),(2914,-10)],
# South
[(1092,540),(1286,553),(1446,502),(1625,289)],
[(1446,502),(1519,734),(1490,948),(1394,1062),(1433,1237),(1594,1321),(1816,1234),(2055,1164),(2251,1163)],
[(2984,934),(2746,916),(2528,994),(2417,1029),(2251,1163)],
[(2588,514),(2466,705),(2528,994)],
[(1490,948),(1687,934),(1886,826),(1981,736)],
[(1394,1062),(1190,1138),(945,1177),(741,1096),(602,998),(456,933),(205,974),(62,1048),(-102,1035),(-306,1092),(-462,1209),(-715,1257),(-1005,1181)],
[(-462,1209),(-543,1048),(-458,751),(-298,777),(-166,802),(25,788),(147,706)],
[(494,697),(473,811),(602,998)],
[(945,1177),(894,1337),(1073,1465)],
[(62,1048),(70,1274),(242,1394),(517,1402),(741,1096)],
[(2055,1164),(2137,1354),(2312,1442)]]
def line_mask(lines):
    im=Image.new('L',(W,H),1);d=ImageDraw.Draw(im)
    for pp in lines:path(d,pp,0,3)
    return dist(im)
road=line_mask(roads)
pond=Image.new('L',(W,H));d=ImageDraw.Draw(pond)
for x,y,a,b in [(-631,316,362,232),(-900,403,307,221),(-496,262,194,129),(-254,1345,284,160),(-865,859,155,96),(-377,-677,208,108),(715,-696,165,73),(715,0,173,63),(1288,-663,150,110),(1594,-118,173,104),(1890,222,86,64),(2874,832,211,79),(2678,1351,201,104),(2201,1415,160,98),(1690,1005,164,78),(816,997,118,83),(-76,644,125,61),(465,1230,128,92),(2390,122,108,83)]:
    lake(d,x,y,a,b,1)
for width,points in [(65,[(217,5),(184,-107),(242,-244),(183,-471),(242,-819)]),(54,[(442,778),(417,907),(292,1017),(322,1204),(191,1373),(157,1600)]),(96,[(1728,-799),(1824,-512),(1717,-299),(1815,101),(1703,337),(1856,538),(1814,830),(1734,1083),(1820,1502),(1864,1609)]),(62,[(-248,1585),(-153,1415),(-93,1161),(-262,888),(-412,695),(-346,434)])]:
    path(d,points,1,width)
# Jagged banks and shallows
wet=dist(Image.fromarray(1-np.array(pond)))-dist(pond)
del pond
a=noise(36,31);b=noise(102,85);c=noise(314,332);e=noise(967,923);g=noise(2200,1920)
rough=b*6+c*4+e*2.2+g*.88
wet+=rough
yy,xx=np.ogrid[-OY:H-OY,-OX:W-OX];xx=xx.astype('f');yy=yy.astype('f')
inside=(xx>=0)&(xx<1152)&(yy>=0)&(yy<792)
edge=np.maximum(np.maximum(-xx,xx-1151),np.maximum(-yy,yy-791))
# Broad shifting palettes, with warm meadows between the stone, salt and bracken.
region=np.zeros((H,W),np.uint8)
u=xx+93*a+30*b;v=yy+65*b+51*a
region[u<-138]=1
region[(v<-88)&(u<290)]=2
region[(v<-133)&(u>290)]=3
region[(u>1290)&(v>=-133)]=4
region[(v>875)]=5
region[(u>2250)&(v>-270)]=6
region[(v>904)&(u>1620)]=7
region[(edge<88+60*a)]=0
del u,v
light=.35*np.sin(xx/54+yy/37)+a*1.2+b*.81+c*.36+e*.14+g*.06
palettes=[
"606451 777960 878667 99936e a29a72 a99f76 b4a678 bfac7a",
"354948 425855 516459 5e715e 697c64 819172 939976 a5a27f",
"574544 71554b 88614e 9b714c b68a55 c9995f cda566 dcbb7b",
"506b70 61807e 729691 91aca1 a5b9a8 bdc9ae d2d6bc d8dac7",
"434b40 54604c 627154 708155 82905b 94995f aca56b c0ae74",
"293e3a 35493a 465738 535f3d 656e42 747e4c 909158 9c9e69",
"353942 42414a 575052 685955 7c695f 937965 a18b70 b89a77",
"324549 415055 505e60 5e6a69 697977 829081 969687 ada28c"]
def index(f,n=8):return np.clip(f,0,n-1).astype('uint8')
land=np.stack([pal(x) for x in palettes])[region,index(4+light*2.0)]
trail=road+1.38*rough
for width,palette in [(25,'635742 716149 837351 907e58 a58b5d b9a06e c6ac79 d4bd90'),(17,'856d53 907758 a48a66 b49d73 c0a879 d0b88b decea0 e6dcaf')]:
    pick=trail<width
    land[pick]=ramp(3.4+light[pick]*1.5+c[pick]*.48,palette)
    cool=pick&((region==3)|(region==7)|(region==6))
    land[cool]=ramp(3.6+light[cool]*1.6,'5f605d 71736d 83827b 91918b a5a798 b7b5a1 c6c7b0 dedcc6')
for width,col in [(10,'514a40 615442 776749 89734e 928150 978e65 a4956b bbae89'),(3,'2d373a 353e40 454a47 505047 605749 6f6350 87755d a08568')]:
    pick=wet<width;land[pick]=ramp(3.4+light[pick]*1.4+e[pick],col)
wash=noise(160,1300)*.65+noise(480,2200)*.5
pick=wet<0
land[pick]=ramp(2.25+np.maximum(0,4+wet[pick]/12)+wash[pick]*1.9+a[pick]*.84,'293e46 384e56 455e62 536e70 64827b 75928a 93a69a c0c6ac')
pick=(wet<0)&(wet>-2-3*wash)
land[pick]=ramp(wash[pick]+1.2,'8eaa9c b4c1af d8d8be')
# Blend to existing banks at the meadow border without modifying the local PNG.
old=np.asarray(Image.open(art.parent/'world/meadow.png').convert('RGB'))
for y,x in zip(*np.where((edge>=0)&(edge<20))):
    rgb=old[min(791,max(y-OY,0)),min(1151,max(x-OX,0))]
    if edge[y,x]<r.randint(1,18):
        land[y,x]=rgb
        wet[y,x]= -8 if int(rgb[2])>=int(rgb[0])-10 else 8
blocked=Image.fromarray((wet<0).astype('uint8')*255);bw=ImageDraw.Draw(blocked)
terrain=Image.fromarray(land);d=ImageDraw.Draw(terrain)
for _ in range(37500):
    x,y=r.randrange(W),r.randrange(H)
    if inside[y,x]:continue
    water=wet[y,x]<0
    L=r.choice([-17,-10,13,20])
    color=tuple(min(255,max(0,int(n)+L)) for n in land[y,x])
    d.line((x,y,x+r.randrange(4,15) if water else x+r.randrange(4),y if water else y-r.randint(0,2)),color)
del land,trail,wash,e,g,rough
# Escarpments are tapered at either end for walkable grass ramps
for x,y,w,h,tilt in [(-1049,-376,297,41,-.21),(-441,-260,287,56,.23),(330,-533,237,57,-.35),(714,-203,334,55,-.25),(934,-394,341,90,.27),(1467,-478,230,61,-.25),(2000,-565,433,75,.29),(2279,-34,164,43,.32),(2584,-453,339,93,-.16),(2630,30,325,47,-.31),(2045,632,335,40,-.25),(1034,1395,303,51,-.31),(827,920,293,47,-.3),(-850,1387,398,41,.12),(165,1302,214,29,-.32),(148,1483,390,74,-.31),(1134,864,264,28,-.35),(-1060,711,310,67,-.37),(2101,1490,385,63,-.3),(2687,1413,280,44,.33)]:
    col=pal('222d33 334345 485959 60726c 82928a c9d0b3') if y<0 and x>250 else pal('332e35 40383b 524445 69514a 846953 b7a16a')
    for i in range(w):
        X,Y=pos(x+i,y+tilt*i+9*math.sin(i/31)+3*math.cos(i/9)+1.3*math.sin(i/4))
        if X>=W or Y<0 or Y>=H:continue
        if i==0 or r.random()<.108:
            hue=r.choice([1,2,2,3,3,4]);bump=r.randint(-4,4)
        Y+=bump
        depth=int(h*min(1,i/72,(w-i)/60,max(0,(road[Y,X]-35)/60)))
        if depth<3 or Y+depth+12>=H or np.min(road[Y:Y+depth+8,X])<28 or np.min(wet[Y:Y+depth+8,X])<6:continue
        for l,t,m in [(depth+9,depth,1),(depth,0,hue),(depth,int(depth*.74),max(0,hue-1)),(int(depth*.19),2,max(0,hue-1)),(1,0,4)]:
            d.line((X,Y+t,X,Y+l),tuple(col[m]))
        bw.line((X,Y-2,X,Y+depth),255)
        if r.random()<.3:d.line((X,Y-1,X,Y+r.randint(1,6)),r.choice(['#888851','#a2a165','#636e44']))
# Decks share a single elevation and a continuous footprint. Paint support
# structures first, then cover their joints with the walking surface.
spans=[]
for pp in roads:
    for (x,y),(u,v) in zip(pp,pp[1:]):
        steps=int(math.hypot(u-x,v-y))
        track=[(x+(u-x)*i/steps,y+(v-y)*i/steps) for i in range(steps+1)]
        crossings=[i for i,p in enumerate(track) if wet[pos(*p)[::-1]]<9 and not inside[pos(*p)[::-1]]]
        if crossings:
            p,q=track[max(0,min(crossings)-31)],track[min(steps,max(crossings)+31)]
            if math.dist(p,q)>3:spans.append((p,q,22))
platforms=[(x,y,61,67) for x,y,j,n in houses if j==1 or x==-407]+[(-586,335,17,17),(-853,201,17,17)]
planks=Image.new('L',(W,H));deckpen=ImageDraw.Draw(planks)
outlines=[];boards=[]
gr=random.Random(726)
def strut(p,q):
    x,y=p;u,v=q
    d.line((x,y+4,u,v+22),'#372e2f',5);d.line((x,y+4,u,v+22),'#725645',2)
    d.line((x,y+22,u,v+5),'#332e30',5);d.line((x,y+21,u,v+4),'#886a50',2)
def beam(p):
    x,y=p
    d.line((x,y+6,x,y+25),'#252932',7)
    d.line((x-2,y+6,x-2,y+22),'#704f3d',2)
    d.line((x-3,y+9,x+3,y+9),'#53473e',2)
    for t in range(5):
        a=y+24+t*2
        d.line((x-3+gr.randint(-2,2),a,x+gr.randint(2,5),a),'#28343a')
    d.line((x-7,y+25,x+5,y+25),'#778778')
def bridge(p,q,width):
    x,y=p;u,v=q
    length=math.hypot(u-x,2*(v-y))
    dx=(u-x)/length;dy=(v-y)/length
    def at(a,b):return pos(x+dx*a-2*dy*b,y+dy*a+.5*dx*b)
    m=width
    poly=[at(-4,-m),at(length+4,-m),at(length+4,m),at(-4,m)]
    deckpen.polygon(poly,1)
    for a in range(-4,math.ceil(length+4),6):
        boards.append(([at(a,-m),at(a+6,-m),at(a+6,m),at(a,m)],False))
    outlines.append(poly)
for p,q,m in spans:bridge(p,q,m)
for x,y,w,h in platforms:
    def uv(a,b):return pos(x+a-b,y+(a+b)*.5)
    deckpen.polygon([uv(-w,-h),uv(w,-h),uv(w,h),uv(-w,h)],1)
    for b1 in range(-h,h,6):
        for a1 in range(-w,w,44):
            a2=min(w,a1+44);b2=min(h,b1+6)
            boards.append(([uv(a1,b1),uv(a1,b2),uv(a2,b2),uv(a2,b1)],True))
    outlines.append([uv(-w,-h),uv(w,-h),uv(w,h),uv(-w,h)])
deck=np.array(planks)>0
reflection=np.array(terrain)
basewater=np.array(terrain)
shadow=np.roll(deck,(24,8),axis=(0,1))&(wet<0)
reflection[shadow]=(basewater[shadow]*.47).astype('uint8')
for dy in range(22,0,-1):
    pick=np.roll(deck,dy,axis=0)&~deck&(wet<0)
    if dy<=9:reflection[pick]=[42,36,37] if dy in [3,8,9] else [86,62,49] if dy<=5 else [65,51,45]
    else:reflection[pick]=(basewater[pick]*.40).astype('uint8')
terrain=Image.fromarray(reflection);d=ImageDraw.Draw(terrain)
del reflection,basewater,shadow
noises=(a,b)
# Make one boundary for all connected decks in the unprojected plane.
# Remove overlapping edges before deciding where the supports can stand.
from shapely.geometry import Polygon
from shapely.ops import unary_union
from shapely import get_parts
joined=unary_union([Polygon([(a,b*2) for a,b in shape]).buffer(0) for shape in outlines])
joined=joined.buffer(4,join_style=2).buffer(-5,join_style=2).simplify(2.6)
posts=[];rail=[]
def rail_run(run):
    if len(run)<16:return
    # Anchor changes of direction, then subdivide the spaces between anchors.
    pins=[0]
    for i in range(6,len(run)-7):
        if i-pins[-1]<17 or len(run)-1-i<17:continue
        a,b=run[i-5];x,y=run[i];u,v=run[i+5]
        if math.hypot(u-2*x+a,2*(v-2*y+b))>6.7:
            pins.append(i)
    pins.append(len(run)-1)
    chain=[run[0]]
    for a,b in zip(pins,pins[1:]):
        steps=max(1,round((b-a)/39))
        for i in range(1,steps+1):chain.append(run[round(a+(b-a)*i/steps)])
    chain=[(round(x),round(y)) for x,y in chain]
    posts.extend(chain)
    rail.extend(zip(chain,chain[1:]))
for part in get_parts(joined):
    for ring in [part.exterior,*part.interiors]:
        pts=[]
        for (x,y),(a,b) in zip(ring.coords,ring.coords[1:]):
            n=max(1,round(math.hypot(a-x,b-y)))
            for k in range(n):
                u=x+(a-x)*k/n;v=(y+(b-y)*k/n)/2
                pts.append((u,v) if wet[round(v),round(u)]<-1 else None)
        if None in pts:
            start=pts.index(None)
            pts=pts[start:]+pts[:start]
        else:pts.append(pts[0])
        run=[]
        for p in pts+[None]:
            if p is None:
                rail_run(run);run=[]
            else:run.append(p)
for p,q in rail:
    if abs(p[0]-q[0])>12:strut(p,q)
for p in posts:beam(p)
a,b=noises
for (p,q,t,z),platform in boards:
    color=gr.choice(['#866650','#906e55','#92745a','#785b4a','#82644e','#987b5f'] if not platform else ['#947454','#a07d58','#a68665','#947355'])
    d.polygon([p,q,t,z],color)
    d.line([p,z],'#513f36')
    def along(a,b):return tuple(round(p[k]+(q[k]-p[k])*a+(z[k]-p[k])*b) for k in [0,1])
    d.line([along(.25,0),along(.25,1)],'#b59672')
    a1=gr.random()*.58
    d.line([along(.67,a1),along(.67,a1+.31)],'#715442')
    for b1 in [.1,.9]:d.point(along(.52,b1),'#473731')
# Continuous timber skirting and a taut pair of ropes, lashed under the caps.
for p,q in rail:
    x,y=p;u,v=q
    d.line([p,q],'#3a2d2c',3);d.line((x,y-1,u,v-1),'#b59772')
# Railings are depth sorted at each post. Split the ropes at their sag point.
rig=Image.new('RGBA',(80*16,64*64))
anchors=sorted(set(posts),key=lambda pair:pair[1])
assert len(anchors)<=1024
for index,(X,Y) in enumerate(anchors):
    cell=Image.new('RGBA',(80,64));d=ImageDraw.Draw(cell)
    x,y=40,40
    for P,Q in rail:
        if (X,Y)!=P and (X,Y)!=Q:continue
        other=P if Q==(X,Y) else Q
        u,v=x+other[0]-X,y+other[1]-Y
        for h1 in [6,12]:
            mid=((x+u)//2,(y+v)//2-h1+2)
            d.line([(x,y-h1),mid],'#302729',2)
            d.line([(x,y-h1-1),(mid[0],mid[1]-1)],'#bd9162' if h1==12 else '#956e4c')
    d.rectangle((x-2,y-15,x+2,y+1),'#312729')
    d.rectangle((x-2,y-14,x,y-1),'#7c5640')
    d.line((x-2,y-11,x+2,y-11),'#cfad76')
    d.line((x-2,y-10,x+2,y-10),'#483636')
    d.line((x-2,y-1,x+2,y-1),'#4f3e35')
    d.polygon([(x-3,y-15),(x,y-17),(x+3,y-15),(x,y-14)],'#d1ac7c')
    if index%7==0:
        d.line((x,y-17,x,y-24),'#372a29',4)
        d.rectangle((x-1,y-22,x+1,y-18),'#ffa44b')
        d.line((x-1,y-21,x-1,y-19),'#ffe9a2')
        d.line((x-2,y-23,x+2,y-23),'#433538')
    rig.paste(cell,(index%16*80,index//16*64))
rig.save(art/'rail.png')
d=ImageDraw.Draw(terrain)
blocked.paste(0,mask=planks.point(lambda z:255 if z else 0))
for X,Y in anchors:bw.ellipse((X-2,Y-1,X+2,Y+1),255)
for x,y,j,_ in houses:
    if j!=1 and x not in (-407,838):
        lake(bw,x,y,95,56,0)
        for _ in range(185):
            X,Y=pos(x+r.randrange(-68,68),y+r.randrange(-23,42))
            d.line((X,Y,X+4,Y+2),r.choice(['#a88e66','#84765d','#92866b']))

# Pavement shards and worn tracks approaching monuments
for i in range(8500):
    x,y=r.randrange(W),r.randrange(H)
    if road[y,x]>23 or wet[y,x]<16 or inside[y,x]:continue
    m=r.randrange(3,10);n=m//2
    d.polygon([(x-m,y),(x,y-n),(x+m,y),(x,y+n)],r.choice(['#a59d85','#908877','#bdac8c','#c2b798']))
    d.line((x-m,y,x,y-n),'#d6bf95')
# Placements for landmarks and static sprites
items=[]
def place(n,x,y,k=0):items.append((n,int(x),int(y),k))
def stamp(x,y,w,h):lake(bw,x,y,w,h,255)
def safe(x,y,margin=0):
    return all(abs(x-u)>103+margin or abs(y-v)>63+margin for u,v,_,_ in houses) and all(abs(x-u)>91+margin or abs(y-v)>39+margin for _,u,v in sites)
for i,(X,Y) in enumerate(anchors):place('rail',X-OX,Y-OY,i)
for X,Y in [(-711,320),(-485,474)]:
    a1,b1=min(posts,key=lambda p:math.dist(p,pos(X-47,Y-56)))
    place('boat',a1-OX+47,b1-OY+82)
for n,x,y in sites:
    place(n,x,y)
    if n=='arch':
        for t in [-45,45]:stamp(x+t,y,13,8)
    else:stamp(x,y,{'crown':59,'hulk':66,'cistern':60,'spire':29,'wreck':54}[n],13)
# Avoid placing scattered props on the routes or obstructing doors.
for i in range(29000):
    x,y=r.randrange(30,W-30),r.randrange(47,H-23);u,v=x-OX,y-OY
    if inside[y,x] or deck[y,x] or blocked.getpixel((x,y)) or road[y,x]<31 or not safe(u,v):continue
    reg=region[y,x]
    if i<10800 and a[y,x]+b[y,x]*.85<(.64 if reg==5 else -.14 if reg in (1,0,4) else -.76):
        if reg==3:place('needle',u,v,r.choice([1,2]))
        elif reg in (2,6,7):place('needle',u,v,2)
        elif r.random()<.58:place('needle',u,v,r.choice([0,0,1]))
        else:place('trees',u,v,r.randrange(5))
        stamp(u,v,6,4)
    elif i<12100 and reg in (6,4,7,2,3) and r.random()<.36:
        variant=r.randrange(4)
        if i%4==0:place('debris',u,v,variant);stamp(u,v,12,5)
        else:place('debris',u,v,4+(i%3))
    elif i>25150:
        place('schist',u,v,r.randrange(6));stamp(u,v,7,4)
# overhead cable poles, with wires in the same editable sprite
for pp in roads:
    for (x,y),(u,v) in zip(pp,pp[1:]):
        if r.random()>.48:continue
        xx1,yy1=pos((x+u)/2,(y+v)/2-38)
        if inside[yy1,xx1] or wet[yy1,xx1]<12 or not safe(xx1-OX,yy1-OY):continue
        place('wire',xx1-OX,yy1-OY)
# Fields grow in loose clumps. Drier eastern biomes have fewer green plants.
for i in range(102000):
    x,y=r.randrange(6,W-6),r.randrange(6,H-6);u,v=x-OX,y-OY
    if inside[y,x] or deck[y,x]:continue
    if wet[y,x]<-5:
        if i%5==0 and blocked.getpixel((x,y)) and not deck[max(0,y-28):y+19,max(0,x-14):x+14].any():place('water',u,v,int(wet[y,x]>-19 and i%3==0))
        continue
    if road[y,x]<16 or blocked.getpixel((x,y)) or not safe(u,v,-22):continue
    reg=region[y,x]
    if r.random()>(.27 if reg in (3,6,7) else .48)+b[y,x]*.4+c[y,x]*.46:continue
    if i%17==0:
        hue=r.choice([[0,0,1,2],[1,3,4],[2,0],[1,1,3],[0,1,2],[3,2],[2],[1,4]][reg])
        for z in range(r.randrange(2,5)):
            U,V=u+r.randint(-15,15),v+r.randint(-6,6)
            if 0<=U+OX<W and 0<=V+OY<H and not blocked.getpixel(pos(U,V)):place('bloom',U,V,hue+r.choice([0,5]))
    else:
        j=r.choice([0,3,5]) if reg in (0,2,4,6) else r.choice([1,2,4])
        place('sedge',u,v,j+r.choice([0,6]))
# Restore original interior collision data, opening the old artificial bounds.
mask=Image.open(art.parent/'world/walkable.png')
height=Image.open(art.parent/'terrain/elevation.png')
local=(old[:,:,2].astype(int)+10>=old[:,:,0]).astype('uint8')*255
local[56:737,73:1080]=255-np.array(mask)[56:737,73:1080]
local[np.array(height)==255]=255
blocked.paste(Image.fromarray(local),(OX,OY))
bw.rectangle((0,0,W-1,H-1),outline=255,width=33)
for x,y,k,n in houses:
    # Keep the doorway clear; the game handles the building walls.
    if k!=1 and x not in (-407,838):lake(bw,x,y,80,42,0)
    place('house',x,y,k)
for i in range(145):
    x,y=r.randrange(57,W-57),r.randrange(50,H-50)
    if not inside[y,x] and not deck[y,x] and not blocked.getpixel((x,y)) and safe(x-OX,y-OY):place(r.choice(['crane','hare','hare']),x-OX,y-OY)
# Build an atlas of accessible land. Select battle clearings only from connected ground.
def erode(z):
    from scipy.ndimage import minimum_filter
    return minimum_filter(z,size=(5,13))
ok=erode(np.asarray(blocked)==0)
labels,count=label(ok)
reach=labels==labels[OY+396,OX+576]
original=erode((np.asarray(mask)>0)&(np.asarray(height)<255))
print('Reachable centers',np.sum(reach),'old',np.sum(original),'ratio',np.sum(reach)/np.sum(original))
for x,y,j,n in houses:
    print(n,reach[OY+y+28,OX+x-32])
# Patrols in offset pockets across the map. Distant landscape remains visible on both sides.
zones=[]
for x in range(185,W-125,290):
    for y in range(135,H-108,211):
        candidates=[]
        for t in range(42):
            i=x+r.randint(-113,113);j=y+r.randint(-62,62)
            if i<138 or i>W-138 or edge[j,i]<104 or not reach[j,i] or not safe(i-OX,j-OY,25):continue
            if any((i-OX-u)**2+((j-OY-v)*1.55)**2<222**2 for u,v,k in zones):continue
            if any(abs(i-OX-u)<191 and abs(j-OY-v)<125 for u,v,_,_ in houses):continue
            score=sum(reach[j+(a+b)*8,i+(a-b)*16] for a in range(-3,4) for b in range(-3,4))
            if score>=43:candidates.append((score-abs(road[j,i]-65)/45,i,j))
        if candidates and r.random()<.79:
            _,i,j=max(candidates);zones.append((i-OX,j-OY,region[j,i]))
for x,y,t in zones:place('patrol',x,y,t)
print('Patrols',len(zones),'Objects',len(items))
# Verify all paths including the original objects and the four isometric walls.
test=Image.fromarray(ok.astype('uint8'));brush=ImageDraw.Draw(test)
for text in (art.parent/'layout.txt').read_text().splitlines():
    if not text or text.startswith('#'):continue
    n,x,y,k=text.split();x,y=int(x),int(y)
    if abs(x-838)<91 and abs(y-361)<52:continue
    if n in ('trees','schist','columns'):
        rad=dict(trees=7,schist=8,columns=11)[n];lake(brush,x,y,rad,rad/1.65,0)
reachable=np.array(test)
for x,y,j,name in houses:
    dy,dx=np.ogrid[-40:41,-80:81];u,v=dy+dx*.5,dy-dx*.5
    walls=(abs(u)<=43)&(abs(v)<=33)&((abs(u)>34)|(v<-24)|((v>24)&((u<-5)|(u>12)))|((u<-5)&(v<-13))|((u>11)&(v<-7))|((u<-18)&(v>3))|((u>20)&(v>8)))
    reachable[y+OY-40:y+OY+41,x+OX-80:x+OX+81][walls]=0
l,_=label(reachable)
area=l==l[396+OY,576+OX]
report='Contiguous walkable centers from meadow spawn (4-neighbor graph, conservative footprint): '+str(np.sum(area))+'\nOriginal walkable upper estimate: '+str(np.sum(original))+'\n'
for x,y,j,n in houses:
    report+=n+' accessible '+str(area[y+OY+6,x+OX-4])+'\n'
report+='Patrol centers reachable '+str(sum(area[y+OY,x+OX] for x,y,t in zones))+' / '+str(len(zones))+'\n'
(base/'checks/routes.txt').write_text(report)
print(report)
terrain.save(art/'country.png')
blocked.save(art/'barriers.png')
(art/'places.txt').write_text(''.join('%s %d %d %d\n'%item for item in items))
# The illustrated atlas shares the exact location data used for travel.
valley=[[(0,516),(115,478),(280,478),(417,402),(514,474),(622,370),(790,299),(908,179),(1076,175)],[(498,699),(604,571),(550,441),(653,507),(815,473),(927,404),(910,253),(1076,175)],[(152,708),(443,539),(514,474)],[(520,92),(494,198),(604,248),(792,298)],[(927,404),(1076,540),(1116,540)]]
for text in (art.parent/'layout.txt').read_text().splitlines():
    if text.startswith('trees '):
        n,x,y,k=text.split();place('trees',int(x),int(y))
water=wet<0
water[OY:OY+792,OX:OX+1152]=old[:,:,2].astype(int)+10>=old[:,:,0]
np.savez(base/'checks/atlas-source.npz',water=water[::4,::4],region=region[::4,::4],shade=light[::4,::4],routes=np.array(roads+valley,dtype=object),trees=np.array([(x,y) for n,x,y,k in items if n in ('trees','needle')]),sites=np.array(sites),houses=np.array([p[:2] for p in houses]))
from cartography import chart
chart()