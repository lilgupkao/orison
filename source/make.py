import flora, fauna, stone
from paint import *
import numpy as np
r=random.Random(12345)
W,H=1152,792
X,Y=W//2,H//2
yy,xx=np.mgrid[-Y:Y,-X:X]
def noise(w,h):
    return np.asarray(Image.frombytes('L',(w,h),r.randbytes(w*h)).resize((W,H),Image.Resampling.BILINEAR),float)/128-1
a,b,c,e,g,k=noise(10,11),noise(29,36),noise(83,115),noise(215,255),noise(487,550),noise(970,792)
t=b*6+c*4+e*2.2+g*.85+k*.24
def ell(x,y,w,h):return (np.hypot((xx-x)/w,(yy-y)/h)-1)*h
water=np.minimum.reduce([abs(xx+244-yy*.29-15*np.sin(yy/42))*.61-18-6*np.sin(yy/31),ell(-169,-67,128,72),ell(-106,-89,72,58),ell(-310,180,128,79),ell(250,244,124,68),ell(323,193,78,50),ell(132,-321,182,66),ell(448,-120,75,92)])
water+=t
def path(points):
    out=9999
    for (x,y),(u,v) in zip(points,points[1:]):
        dx=u-x;dy=(v-y)*1.55
        q=np.clip(((xx-x)*dx+(yy-y)*1.55*dy)/(dx*dx+dy*dy),0,1)
        out=np.minimum(out,np.hypot(xx-x-q*dx,(yy-y)*1.55-q*dy))
    return out
trail=np.minimum.reduce([path([(-405,352),(-200,205),(-131,138),(-25,67),(4,26),(34,-12),(107,-53),(188,-94),(256,-159),(325,-207),(499,-218)]),
path([(-526,121),(-430,87),(-296,81),(-218,40),(-143,48),(-62,86),(30,116),(132,111),(230,72),(322,5),(344,-46),(303,-101),(190,-94)])+5,
path([(-20,60),(16,121),(24,161),(9,221),(-76,278),(-133,350)])+6,
path([(191,-99),(121,-133),(36,-147),(-54,-202),(-81,-268),(-48,-333)])+8])
trail+=t*1.4
def paint(values,cs):
    return np.asarray(pal(cs),np.uint8)[np.clip(values.astype(int),0,len(cs.split())-1)]
lit=.48*np.sin(xx/64+yy/40)+a*1.7+b*.75+c*.32+e*.13+g*.05
field=lit+np.maximum(0,1-abs(water-20)/31)*-.7 + (np.sin(yy/18+xx/24)*.13)
land=paint(field*2.2+4.8,'5c5f50 696c58 767863 86856a 93906e 9a956f a49b72 a99f76 b3a575 bca977')
def tint(mask,idx,cs):land[mask]=paint(idx,cs)[mask]
tint((trail>17)&(field>.15)&(b+c*.42+e*.22>.47),field*1.8+1,'8e7949 a78a4d bc9750 c6a453 d4b15e d9bc73')
tint(trail<22,lit*1.4+3+c+e,'69654b 7e734e 928355 a79160 b69b65 c5a972 d5b980')
tint(trail<15,lit*1.36+3+c*.5+.14*e,'837359 96825e a89267 b39d71 bfa878 d1b785 dcc395')
tint(water<9,lit*1.9+3+e,'534e41 665f4a 78704f 898159 9e9062 b09e69 bca879')
tint(water<3,lit+2+e+.4*g,'484639 544e42 685a44 786b4f 94825d')
wash=noise(35,172)*.5+noise(102,420)*.38+noise(269,792)*.23
tint(water<0,6+water/8+wash*2+lit*.33,'64837b 728e85 80998d 8ba397 98ab9d acb6a7 bdc3b3 ced1c3')
tint((water<0)&(water>-(2+wash*4)),wash*2+1.75,'a8af9d bfc2af d0d0bf e1dfca')
# The bridge lies along a 2:1 isometric diagonal
bx,by=-224,43
u=(xx-bx)/2-(yy-by); v=(xx-bx)/2+(yy-by)
deck=(abs(u)<=67)&(abs(v)<=19)
blocked=(water<0)&~deck
blocked|=(abs(xx)>503)|(abs(yy)>340)
ground=Image.fromarray(land)
d=ImageDraw.Draw(ground)
for i in range(3250):
    x,y=r.randrange(4,W-4),r.randrange(4,H-4)
    if water[y,x]<0:continue
    co=ground.getpixel((x,y));L=r.choice([-18,-12,13,18])
    col=tuple(m+L for m in co)
    if trail[y,x]<17:
        d.line((x,y,x+r.randrange(4),y),col)
        if i%3==1:d.line((x+2,y-1,x+3,y-1),col)
    elif i%3!=0:
        d.line((x,y,x,y-r.randrange(3)),col)
        if i%2:d.point((x+2,y-1),col)
# interrupted paving at the gate
for j in range(-6,9):
    for i in range(-3,4):
        if r.random()<abs(j)*.092+abs(i)*.16:continue
        x=X+101+i*10-j*10;y=Y-50+i*5+j*5
        w=r.randint(7,10);h=w//2
        d.polygon([(x-w,y),(x,y-h),(x+w,y),(x+w,y+1),(x,y+h+1),(x-w,y+1)],'#847054')
        d.polygon([(x-w,y-1),(x,y-h),(x+w,y),(x,y+h)],r.choice(['#a99978','#bcac87','#c0b28e','#ad9d7d']))
        d.line((x-w+1,y-1,x-2,y-h),'#d5c79f')
# small weathered stones along the trails
for _ in range(700):
    x,y=r.randrange(W),r.randrange(H)
    if water[y,x]<1 or trail[y,x]>27:continue
    w=r.choice([1,2,2,3,5]);d.line((x,y,x+w,y),'#938059')
    d.line((x+1,y-1,x+w,y-1),'#dfc596')
save(ground,'world/meadow')
save(Image.fromarray((~blocked).astype('uint8')*255),'world/walkable')
def bridge(im,d,f,v):
    wood=pal('3e3836 584338 765643 936b48 a37c54 b68d5a cca873 dcb780')
    def pt(u,v,z=0):return (92+u+v,60+(v-u)//2-z)
    for a1 in [-17,17]:
        d.line([pt(-62,a1,-2),pt(62,a1,-2)],wood[0],5)
    for j in range(-66,67,6):
        m=r.randint(18,21);n=r.randint(18,21)
        d.polygon([pt(j,-m),pt(j,n),pt(j+5,n),pt(j+5,-m)],wood[r.choice([3,4,4,4])])
        d.line([pt(j,-m),pt(j,n)],wood[2])
        d.line([pt(j+1,-m),pt(j+1,n)],wood[6])
        for k in range(3):
            a=r.randint(-16,8);b=j+r.randint(2,4)
            d.line([pt(b,a),pt(b,a+r.randint(3,9))],wood[r.choice([3,5,6])])
        for a in [-15,15]:d.point(pt(j+3,a),wood[0])
    for i in [-62,-32,0,32,62]:
        x,y=pt(i,-18)
        d.rectangle((x-2,y-11,x+2,y+1),wood[1]);d.rectangle((x-2,y-10,x,y),wood[4])
        d.line((x-2,y-11,x+2,y-11),wood[7])
    d.line([pt(-64,-18,8),pt(64,-18,8)],wood[1],3)
    d.line([pt(-64,-18,10),pt(64,-18,10)],wood[6])
sheet('world/crossing',184,120,1,1,bridge)
def ripple(im,d,f,v):
    if v==0:
        for i in range(4):
            x=[2,9,13,19][i];y=[4,2,5,3][i];size=[1,3,6,4,2,0,0,0][(i+f)%8]
            if size:d.line((x-size//2,y,x+size//2,y),['#abc6ae','#ced3b2','#e7dcb5','#9cbaa5'][i])
    if v==1:
        for i in range(3):
            x,y=[(5,4),(12,3),(17,6)][i]
            d.ellipse((x-4,y-2,x+4,y+1),'#526c51')
            d.ellipse((x-4,y-2,x+3,y),'#98a056')
        stamp(im,ink('hdfac93 wfff2cd'),10,0,'w.w.w .whw. ..h..')
sheet('world/water',26,8,8,2,ripple)
items=[]
def place(n,x,y,j=0):
    items.append((n,int(x)+X,int(y)+Y,j))
place('crossing',bx,by)
for _ in range(1260):
    x,y=r.randrange(W),r.randrange(H)
    if water[y,x]<-7 and abs(u[y,x])>75 or water[y,x]<-7 and abs(v[y,x])>30:
        place('water',x-X,y-Y,int(water[y,x]>-21 and r.random()<.25))
# Objects with a collision footprint, depth sorted on their base
fixed=[]
def prop(n,x,y,j,rad):
    place(n,x,y,j);fixed.append((x,y,rad))
for x,y,j in [(73,-64,0),(129,-36,0),(46,-47,2),(105,-15,2),(144,-28,1),(158,-21,1),(52,-75,1),(28,-86,3),(14,-93,1),(-336,76,3),(-364,64,1),(-147,24,2)]:
    prop('columns',x,y,j,10)
place('lintel',101,-50)
place('votive',67,-115)
for cx,cy in [(282,15),(-96,240),(-112,-243),(-392,-88)]:
    for i in range(8):
        if i in (2,5):continue
        prop('columns',cx+int(cos(i*pi/4)*47),cy+int(sin(i*pi/4)*25),r.choice([1,2,3,3]),9)
for x,y,j in [(-170,19,1),(-215,-27,3),(-186,-151,2),(-36,-87,0),(-18,-107,1),(179,-65,2),(200,-51,3),(152,137,3),(196,111,0),(-135,164,1),(-161,150,4),(-185,142,0),(-74,-137,0)]:
    prop('trees',x,y,j,8)
def near(x,y,dist):return any((x-a)**2+2.5*(y-b)**2<(dist+c)**2 for a,b,c in fixed)
for i in range(3500):
    x,y=r.randint(-550,550),r.randint(-380,380)
    if -207<x<211 and -139<y<207:continue
    if water[y+Y,x+X]<9 or trail[y+Y,x+X]<33 or (abs(x+224)<112 and abs(y-43)<85) or near(x,y,24):continue
    if b[y+Y,x+X]>.18 and abs(x)<465 and abs(y)<308:continue
    prop('trees',x,y,r.randrange(5),8)
for x,y,j in [(-120,19,0),(-113,22,1),(-47,-49,2),(154,17,2),(138,23,4),(-95,95,1),(21,-76,3),(88,71,0)]:
    prop('schist',x,y,j,7)
for i in range(252):
    x,y=r.randint(-510,510),r.randint(-350,350)
    if water[y+Y,x+X]<-1 or trail[y+Y,x+X]<25 or near(x,y,13) or abs(x)<100 and abs(y)<72:continue
    prop('schist',x,y,r.randrange(6),7)
for i in range(8150):
    x,y=r.randint(-535,535),r.randint(-371,371);j=y+Y;k=x+X
    if water[j,k]<2 or trail[j,k]<17 or deck[j,k]:continue
    z=field[j,k]
    if z<-0.6:row=4
    elif z>.35:row=r.choice([1,3,5])
    else:row=r.choice([0,1,2])
    if r.random()>.55+b[j,k]*.48+c[j,k]*.60:continue
    place('sedge',x,y,row+6*(r.random()<.48))
for i in range(220):
    x,y=r.randint(-526,526),r.randint(-370,370)
    hue=r.choice([0,0,0,1,1,2,3])
    for l in range(r.randint(3,7)):
        a=x+r.randint(-26,26);b1=y+r.randint(-10,10);j=b1+Y;k=a+X
        if -158<a<151 and -99<b1<99:continue
        if water[j,k]<-2 or trail[j,k]<17 or deck[j,k] or abs(a)<15 and abs(b1)<17:continue
        place('bloom',a,b1,(4 if water[j,k]<6 else hue)+5*(l%3==1))
for i in range(4500):
    x,y=r.randrange(W),r.randrange(H)
    if -4<water[y,x]<7 and not deck[y,x]:place('bloom',x-X,y-Y,4)
for x,y,hue in [(-51,23,0),(-81,36,0),(92,46,2),(143,3,0),(-25,-45,0),(-126,11,4),(-145,-1,4),(-148,72,2),(39,-34,1),(-91,79,1),(44,87,0),(158,68,0),(-13,76,1),(-20,-13,0),(27,31,1),(111,13,0)]:
    for i in range(4 if hue!=1 else 2):place('bloom',x+r.randint(-17,17),y+r.randint(-6,6),hue+5*(i%3==0))
for name,coords in [('crane',[(-68,0),(-100,13),(-310,83),(136,161),(317,129),(398,-89),(-154,194),(-120,-196)]),('hare',[(71,48),(166,25),(-32,90),(-153,96),(-375,-36),(-433,110),(-50,182),(265,-132),(-70,-166),(278,45),(317,65),(76,-232)])]:
    for x,y in coords:place(name,x,y)
adjust={('trees',406,415,1):('trees',392,400,1),
        ('trees',361,369,3):('trees',265,375,3),
        ('trees',502,259,0):('trees',510,245,0)}
items=[adjust.get(obj,obj) for obj in items]
with (root/'layout.txt').open('w') as f:
    for obj in items:print(*obj,file=f)
print(len(items),'placements')
