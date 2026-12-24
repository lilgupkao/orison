"""Bake the new relief overlays only. Does not regenerate existing sprite sheets."""
from PIL import Image,ImageDraw
from pathlib import Path
import random, math
r=random.Random(911)
src=Path(__file__).resolve().parent
art=src.parent/'art'
size=(1152,792)
land=Image.new('RGBA',size)
z=Image.new('L',size)
brush=ImageDraw.Draw(land)
mask=ImageDraw.Draw(z)
def color(s):return '#'+s
def patch(x,y,rx,ry,c):
    a=[]
    for i in range(14):
        t=i*math.pi/7; k=r.uniform(.7,1.13)
        a.append((x+int(rx*math.cos(t)*k),y+int(ry*math.sin(t)*k)))
    brush.polygon(a,color(c))
# Exposed rock along irregular contour lines. The underlying meadow shows through.
import numpy as np
from PIL import ImageColor
W,H=size
base=Image.open(art/'world/meadow.png').convert('RGB')
decor=[]
def curve(controls,x):
    return float(np.interp(x,[p[0] for p in controls],[p[1] for p in controls]))
def ridge(line,heights,depth=98):
    first,last=line[0][0],line[-1][0]
    bed=[]
    def tint(c,a):return ImageColor.getrgb('#'+c)+(max(0,min(255,int(a))),)
    rng=random.Random(first+depth)
    waves=[rng.uniform(0,6) for _ in range(6)]
    def jitter(x):
        return sum(s*math.sin(x/k+p) for s,k,p in zip([2.9,1.8,1.3,.84,.45,.21],[8.7,4.7,2.3,1.28,.7,.37],waves))
    for x in range(first,last+1):
        y=round(curve(line,x)+jitter(x))
        h=round(curve(heights,x))
        bed.append((x,y,h))
        # Grassy cap rolls off into an open slope at both ends.
        if h<=0:continue
        reach=int(depth*(.57+.36*min(1,h/22))+jitter(x*1.23))
        for j in range(reach):
            if z.getpixel((x,y-j))==255:break
            shade=min(1,h/22)*min(1,(reach-j)/50)
            z.putpixel((x,y-j),max(z.getpixel((x,y-j)),int(h*min(1,(reach-j)/55))))
            if j<4:col=tint('c3b85f',shade*100)
            else:col=tint('dad081',shade*(70+25*math.sin(x/21+j/10)))
            if land.getpixel((x,y-j))[3]<col[3]:land.putpixel((x,y-j),col)
        if h<=4:continue
        for j in range(h+1,h+int(h*.42+8+jitter(x-91))):
            land.putpixel((x,y+j),tint('242235',min(105,h*4)*max(0,1-(j-h)/(h*.5+5))))
    # Unequal slabs with projecting sandstone faces, shadowed fractures and hanging turf.
    index=0
    while index<len(bed):
        width=rng.randrange(9,25)
        section=bed[index:index+width]
        sunny=section[-1][1]>section[0][1]
        colors=['393538','4d4140','5b4b44','655146','745d4b','80674f','937357']
        value=rng.choice([3,4,4,5] if sunny else [1,1,2,3])
        cut=rng.uniform(.23,.76)
        for n,(x,y,h) in enumerate(section):
            if h<5:continue
            over=int(2+1.4*math.sin(x/3))
            for j in range(h+1):
                light=value-(j>h*cut)-(j>h*.82)
                if n==0 and j<h*.88:light-=1
                if n==1 and j<h*cut:light+=1
                if j<over:light=1
                if j==round(h*cut) and n<width-2:light-=1
                if j==h:light=0
                land.putpixel((x,y+j),tint(colors[max(0,min(6,light))],255))
                z.putpixel((x,y+j),255)
            if rng.random()<.13:
                l=rng.randrange(2,max(4,min(17,h)))
                brush.line((x,y-1,x,y+l),rng.choice(['#71713f','#505537','#52543a']),rng.choice([1,2,3]))
                brush.point((x,y+l+2),'#606341')
            brush.line((x,y-1,x,y+rng.randrange(0,3)),rng.choice(['#8d8746','#97954d','#9e964d']))
        index+=width
    for x,y,h in bed:
        if h<6:continue
        if rng.random()<.31:
            patch(x,y-1,rng.randrange(2,7),2,rng.choice(['8f894c','9e9853','b8a856']))
        if rng.random()<.07:decor.append(('sedge',x,y-1,rng.choice([0,1,4,6,10])))
        if rng.random()<.028:decor.append(('bloom',x,y-2,rng.choice([0,1,2,5])))
        if rng.random()<.042:
            a=x+rng.randrange(-3,3);b=y+h+rng.randrange(1,7)
            patch(a,b,rng.randrange(3,9),3,rng.choice(['5b6042','686b48','6e7346']))
            if rng.random()<.66:decor.append(('sedge',a,b,4))
            else:decor.append(('schist',a,b,rng.choice([0,3])))
ridge([(78,306),(119,300),(142,315),(195,336),(210,330),(237,344),(270,321)],[(78,0),(119,20),(145,30),(180,33),(205,11),(222,0),(248,0),(270,16)])
ridge([(115,378),(158,371),(191,390),(243,384)],[(115,0),(157,17),(202,15),(243,0)],47)
ridge([(502,222),(560,231),(598,218),(630,232),(691,264),(720,259),(752,277),(788,288),(817,282),(840,293),(895,259),(954,241)],[(502,0),(559,22),(617,0),(662,0),(738,32),(790,46),(824,34),(866,0),(882,0),(912,21),(954,0)])
ridge([(704,193),(771,218),(806,210),(850,187),(894,174)],[(704,0),(755,24),(794,26),(861,14),(894,0)],56)
ridge([(704,391),(747,395),(768,410),(790,414),(810,429),(865,441),(894,428),(935,417),(958,434),(1019,404)],[(704,0),(764,24),(792,31),(828,42),(878,24),(906,0),(925,0),(959,26),(1019,0)])
ridge([(730,449),(769,452),(787,463),(824,478),(868,464)],[(730,0),(778,16),(828,11),(868,0)],44)
ridge([(396,548),(427,543),(449,554),(471,549),(505,570),(530,576),(556,591),(578,597),(593,604),(621,593),(635,597),(669,564),(699,545),(735,544),(769,529)],[(396,0),(435,17),(482,29),(513,0),(545,0),(574,27),(606,45),(642,38),(699,39),(724,20),(769,0)],125)
ridge([(392,604),(440,589),(465,603),(488,622),(526,638)],[(392,0),(449,12),(482,16),(526,0)],44)
ridge([(590,664),(641,631),(669,621),(692,605)],[(590,0),(620,14),(667,11),(692,0)],32)


# Narrow spring on the east rim, spilling down to the reeds.
for y in range(466,615):
    for x in range(659,803):
        k=y-499
        u=700+round(32*(1-k/46)**2+2*math.sin(k/5))
        dist=abs(u-x)-9-1.5*math.sin(k/6) if 0<=k<46 else 100
        for a,b,w,h in [(744,495,38,15),(726,503,23,13),(701,587,27,11),(735,597,31,10),(754,602,16,10)]:
            dist=min(dist,math.hypot((x-a)*h/w,y-b)-h)
        dist+=1.2*math.sin(x*.28+y*.14)+.81*math.cos(y*.53-x*.35)+r.uniform(-.65,.65)
        if dist<2:
            if dist<0:mask.point((x,y),255)
            col='817450' if dist>1 else 'a09e79' if dist>0 else 'b5b89e' if dist>-1.6 else '93aa99' if dist>-4 else '789788' if dist>-8 else '698a80'
            brush.point((x,y),color(col))
            if dist>0 and r.random()<.021:decor.append(('bloom',x,y,4))
for x,y in [(733,495),(713,523),(709,501),(760,508),(721,588),(741,598),(692,591)]:
    decor.append(('water',x,y,0))
falls=Image.new('RGBA',(32*6,58));d=ImageDraw.Draw(falls)
for f in range(6):
    cx=16+f*32
    for i in range(-9,10):
        y=6-i//2
        d.line((cx+i,y,cx+i,45),['#ced7be','#9cb7ae','#b6cabc','#78989a','#b6cabc'][(i//2)%5])
        d.line((cx+i,y-1,cx+i,y+1),'#e1e2ce')
        for t in range(2):
            b=(i*i*4+f*3+t*18)%36
            if i%3:d.line((cx+i,y+b,cx+i,y+b+3),'#e2e6d3')
    for i in range(22):
        x=cx+r.randint(-13,12);y=r.randint(40,48)
        d.ellipse((x-2,y-2,x+2,y+1),r.choice(['#eff0d6','#cad7c6','#b7cbbe']))
    for i in range(3):
        x=cx-10+i*6;y=50+(f+i)%5
        d.line((x,y,x+6,y),'#c4d5bd')
falls.save(art/'terrain/falls.png')
land.save(art/'terrain/bluffs.png')
z.save(art/'terrain/elevation.png')
items=[f'{n} {x} {y} {j}' for n,x,y,j in decor]
for line in (src/'baseline/layout.txt').read_text().splitlines():
    n,x,y,j=line.split();x=int(x);y=int(y)
    if n not in ('hare','crane'):
        if z.getpixel((x,y))==255:continue
        if n=='trees' and (450<x<735 and 465<y<703 or z.getpixel((x,y)) and r.random()<.7):continue
        if z.getpixel((x,y)) and n in ('columns','schist','water'):continue
        if abs(x-590)+2*abs(y-532)<131:continue
        if 549<x<609 and 451<y<504:continue
    items.append(line)
for x,y,j in [(450,538,1),(778,541,2),(494,479,0),(696,685,1),(444,638,4),(691,245,2),(852,215,1),(765,382,1),(205,306,1),(126,308,2)]:
    items.append(f'trees {x} {y} {j}')
for x,y,j in [(810,202,3),(849,396,2),(171,298,3),(519,492,2),(651,487,2)]:
    items.append(f'columns {x} {y} {j}')
for x,y in [(483,558),(663,563),(543,581),(592,593),(648,494),(512,503),(816,427),(732,260),(186,341)]:
    for i in range(4):items.append(f'bloom {x+r.randrange(-7,8)} {y-r.randrange(1,6)} {r.choice([0,0,1,2])}')
def keep(line):
    n,x,y,j=line.split()
    x=int(x);y=int(y)
    if n=='trees' and (468<x<789 and 530<y<772 or 725<x<950 and 410<y<583):return False
    if n in ('bloom','sedge','schist','trees') and abs(x-580)+2*abs(y-532)<132:return False
    if n in ('schist','trees','columns') and z.getpixel((x,y))==255:return False
    return True
items=[i for i in items if keep(i)]
items.extend(['falls 699 537 0','trees 455 683 1','trees 794 684 2','trees 943 538 1','trees 775 394 1','trees 847 377 3','trees 929 379 0','trees 468 590 2'])
(art/'layout.txt').write_text('\n'.join(items)+'\n')
