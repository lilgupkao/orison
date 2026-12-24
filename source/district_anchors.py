"""Every spot the C# code places or walks on. Coordinates are district-local.
Returned as (kind, x, y, rx, ry): an isometric ellipse that must stay open ground."""
import numpy as np
from pathlib import Path
SRC=str(Path(__file__).resolve().parents[1]/'art'/'expedition')+'/'
def hubs(z):
    out={}
    for s in open(SRC+['','ochre','vault'][z]+'.txt').read().split('\n'):
        t=s.split()
        if t and t[0]=='hub': out[int(t[3])]=(int(t[1]),int(t[2]))
    return out
SIZE={'Survey':(63,40),'Wall':(63,40),'Pump':(63,40),'Tanks':(63,40),'Intake':(72,40),
      'Stairs':(104,53),'Rock':(104,53),'Spring':(104,53),'Drain':(104,53),'Bunk':(80,54)}
BANK={'Stairs','Rock','Spring','Drain'}
CAVE_SITES='''Bunk 990 486,Bunk 1688 390,Bunk 2442 443,Bunk 3080 473,Bunk 1105 1970,Bunk 3855 1962,
Drain 851 192,Pump 1039 190,Intake 1642 124,Pump 1809 128,Wall 2412 148,Survey 2622 164,Tanks 3030 152,Pump 3199 151,Wall 3696 192,Intake 3874 466,
Spring 234 907,Tanks 398 817,Rock 1040 563,Drain 1798 901,Pump 1628 826,Stairs 2344 578,Survey 2531 660,Intake 3080 893,Tanks 3226 818,Rock 3970 535,Wall 3786 634,
Stairs 263 1340,Survey 428 1063,Drain 980 1025,Pump 1121 1116,Rock 1838 1397,Intake 1638 1137,Tanks 2428 1045,Pump 2576 1053,Stairs 3210 1394,Wall 3361 1127,Intake 3961 976,Pump 3793 1041,
Drain 255 1834,Tanks 426 1740,Rock 1024 1495,Wall 855 1570,Spring 1746 1884,Pump 1533 1794,Intake 2350 1422,Pump 2532 1506,Rock 3240 1817,Stairs 3949 1483,Survey 3793 1582,Rock 330 1952,
Wall 1186 2077,Stairs 1726 1986,Drain 2338 1890,Pump 2494 1982,Intake 3141 1890,Tanks 3298 1983,Wall 3775 2097,Survey 4047 2060'''
def sites(z):
    if z==2:
        return [(a,int(b),int(c)) for a,b,c in (s.split() for s in CAVE_SITES.replace('\n','').split(','))]
    out=[('Bunk',x,y) for x,y in [(720,280),(1028,775),(1803,1317),(2443,581),(3116,1497),(3691,1247)]]
    for i,(x,y) in hubs(1).items():
        if i==0: continue
        if i in (2,7,9,14,18,23,26): out+=[('Spring',x-97,y-100),('Tanks',x+112,y-84)]
        elif i in (4,6,12,16,20,27): out+=[('Drain',x+60,y+107),('Pump',x-140,y+64)]
        elif i in (1,3,8,13,17,22,24,28): out+=[('Stairs',x-61,y-101),('Survey',x+135,y-81)]
        else: out+=[('Rock',x+47,y-97),('Wall',x-146,y+56)]
    return out
def anchors(z):
    A=[]
    def add(kind,x,y,rx,ry): A.append((kind,x,y,rx,ry))
    H=hubs(z)
    camps=(0,7,15,22,26)
    for i,(x,y) in H.items():
        add('hub',x,y,150,86)                       # 7x7 battle board / settlement
        for j in range(4): add('ore',x-90+60*j,y+114,48,36)
        if i in camps:
            add('camp',x-105,y+76,82,52)
            if i: add('stall',x+36,y+12,92,58)
    x,y=H[0]
    if z==1:
        for p in [(x,y+54),(x-83,y-25),(x+80,y-30),(x+211,y+53),(x-180,y-35),(315,281),(422,317),(335,185),(x-46,y+112),(x+45,y+89),(x+140,y+108),(x-167,y+92)]:
            add('start',p[0],p[1],90,56)
        add('lift',H[1][0],H[1][1]+25,90,56)
        lanes=(1,15,22,26)
    else:
        for p in [(x,y+54),(x-72,y-19),(x+103,y-23),(296,285),(178,267),(302,144),(156,149),(x-47,y+121),(x-163,y+24),(x+147,y+79),(x+87,y+128)]:
            add('start',p[0],p[1],105,66)
        for j in range(3): add('relay',x+54+32*j,y+76-16*j,44,30)
        for i in (4,16,25): add('terminal',H[i][0]+93,H[i][1]+43,60,40)
        for i in (7,15,22,26):
            add('lab',H[i][0]-85,H[i][1]-54,125,84)
        for gx,gy in [(314,449),(310,1453)]:
            add('gate',gx,gy,120,84)
        lanes=(7,15,22,26)
    for i in lanes:
        x,y=H[i]
        for dx in range(-160,161,40): add('lane',x+dx,y+66,40,30)
    for i in (7,22): add('freight',H[i][0]+80,H[i][1]+70,48,34)
    for role,x,y in sites(z):
        w,h=SIZE[role]
        add('site',x,y,int(w*1.42)+10,int(h*1.42)+8)
        if role in BANK:
            add('bank',x,y-60,26,18);add('bank',x+110,y-28,26,18);add('bank',x-110,y-28,26,18)
        if role=='Bunk': add('door',x-62,y+38,42,28)
    return A
def keepmask(z,W=4224,Hh=2376,pad=0):
    m=np.zeros((Hh,W),bool)
    for _,x,y,rx,ry in anchors(z):
        rx+=pad;ry+=pad
        x0,x1=max(0,x-rx),min(W,x+rx+1);y0,y1=max(0,y-ry),min(Hh,y+ry+1)
        if x1<=x0 or y1<=y0: continue
        yy,xx=np.ogrid[y0:y1,x0:x1]
        m[y0:y1,x0:x1]|=((xx-x)/rx)**2+((yy-y)/ry)**2<=1
    return m
