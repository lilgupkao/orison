"""Stillmere travel journal. Generate the native pencil plate from world coordinates."""
from pathlib import Path
import math, random
import numpy as np
from scipy.ndimage import distance_transform_edt,gaussian_filter
from PIL import Image,ImageDraw
root=Path(__file__).resolve().parents[1]
def chart():
    data=np.load(root/'checks/atlas-source.npz',allow_pickle=True)
    r=random.Random(553)
    def project(x,y):return (int((int(x)+1152)/2),int((int(y)+792)/2))
    water=np.repeat(np.repeat(data['water'],2,0),2,1)
    h,w=water.shape
    coast=distance_transform_edt(water)-distance_transform_edt(~water)
    yy,xx=np.ogrid[:h,:w]
    g=np.random.default_rng(357)
    def smudge(a,b):
        return np.array(Image.fromarray(g.normal(0,1,(b,a)).astype('f')).resize((w,h),Image.Resampling.BILINEAR))
    tooth=smudge(w,h)
    offset=smudge(584,394)*1.2+smudge(w,h)*.31
    alt=gaussian_filter(np.repeat(np.repeat(data['shade'],2,0),2,1),5)
    chalk=np.zeros((h,w),float)
    for depth,weight in [(0,202),(3,85),(8,40),(-3,50)]:
        chalk=np.maximum(chalk,weight*np.clip(1-abs(gaussian_filter(coast,1.25)+offset-depth)/1.45,0,1))
    # Sketched elevation contours, broken along the grain of the paper.
    ridges=(np.abs((alt*2+.06*offset)%1-.5)<.035)&(coast<-6)
    chalk[ridges]=34
    canvas=Image.fromarray(chalk.astype('uint8'))
    pen=ImageDraw.Draw(canvas)
    ink=195;sun=245
    def line(c,*p,width=1):pen.line(p,c,width)
    def scribble(points,color=170,width=1,jitter=.8):
        thread=[]
        for (x,y),(u,v) in zip(points,points[1:]):
            n=1+int(math.hypot(x-u,y-v)/4)
            thread.extend([(round(x+(u-x)*k/n+r.uniform(-jitter,jitter)),round(y+(v-y)*k/n+r.uniform(-jitter,jitter))) for k in range(n)])
        pen.line(thread+[points[-1]],color,width)
    for i in range(35000):
        x=r.randrange(w);y=r.randrange(h)
        if coast[y,x]>4:
            line(r.choice([56,80,135]),(x-4,y),(x,y),(x+1,y-1),(x+r.randint(4,10),y-1))
        elif coast[y,x]<-4:
            c=r.choice([38,55,72,88])
            line(c,(x,y),(x+3,y-r.randrange(2,6)))
            if i%2:line(c,(x+3,y),(x+6,y-3))
    # Ragged rows of mountains along actual escarpments.
    for x,y,n in [(-1000,-353,6),(-441,-264,6),(358,-570,5),(718,-242,6),(943,-354,7),(1482,-493,5),(2000,-540,8),(2284,-30,4),(2598,-481,6),(2654,-32,6),(2032,617,6),(1034,1365,6),(825,862,5),(-843,1407,7),(152,1435,8),(1158,826,4),(-1062,670,6),(2103,1447,6),(2664,1460,5)]:
        X,Y=project(x,y)
        for i in range(n):
            a=X+i*19;b=Y+r.randrange(-8,9);l=r.randint(15,34)
            if a>=w or water[b,a]:continue
            pts=[(a-l,b),(a-6,b-l+8),(a,b-l),(a+6,b-l+10),(a+l-2,b+1)]
            pen.polygon(pts,11)
            scribble(pts,104,2)
            scribble(pts,232)
            for j in range(2,l-3,3):
                scribble([(a+j,b-l+j+3),(a+j-6,b-l+j+9)],150)
            line(sun,(a-7,b-l+13),(a,b-l+1),(a+4,b-l+8))
    for x,y in sorted(data['trees'],key=lambda p:p[1]):
        if r.random()<.12:continue
        X,Y=project(x,y);size=r.randint(8,20)
        if water[Y,X]:continue
        line(90,(X-4,Y),(X+5,Y-1))
        line(120,(X,Y),(X,Y-size))
        for j in [3,5,7]:
            y1=Y-size+round(size*(j-3)*.13)
            scribble([(X-j+1,y1+j),(X,y1-1),(X+j-1,y1+j)],r.randint(122,239))
            line(68,(X+1,y1+3),(X+j-3,y1+j))
    # Exposed bluffs are distinct from the quicker hatching on the hills.
    elevation=np.array(Image.open(root/'art/terrain/elevation.png'))
    cliff=elevation[::2,::2]==255
    rock=distance_transform_edt(cliff)
    for y,x in zip(*np.where((rock==1)&~np.roll(cliff,1,axis=0))):
        X,Y=project(2*x,2*y)
        if not water[Y,X]:
            pen.point((X,Y),167)
            if x%4==0:line(81,(X,Y+1),(X-2,Y+6))
    routes=[[project(*p) for p in route] for route in data['routes']]
    for color,thick,shake in [(15,11,0),(132,8,1.2),(209,7,.68),(22,5,.58)]:
        for chain in routes:scribble(chain,color,thick,shake)
    for route in routes:
        for (x,y),(a,b) in zip(route,route[1:]):
            length=math.hypot(a-x,b-y)
            for k in range(0,int(length),3):
                X=round(x+(a-x)*k/length);Y=round(y+(b-y)*k/length)
                if water[Y,X]:
                    u=round((b-y)*5/length);v=round((x-a)*5/length)
                    line(199,(X-u,Y-v),(X+u,Y+v))
                elif k%9==0:line(126,(X,Y),(X+round((a-x)*3/length),Y+round((b-y)*3/length)))
    for text in (root/'art/layout.txt').read_text().splitlines():
        if text.startswith('columns '):
            _,x,y,k=text.split()
            X,Y=project(x,y)
            if k=='2':
                line(195,(X,Y),(X,Y-5))
                pen.ellipse((X-2,Y-9,X+2,Y-5),85,230)
                for i in [-4,0,4]:line(163,(X+i,Y-11),(X+i*1.4,Y-13))
            else:pen.rectangle((X-2,Y-6,X+2,Y),19,140)
    for name,x,y in list(data['sites'])+[('arch',677,346),('spire',643,281)]:
        X,Y=project(x,y)
        def pt(a,b):return X+round(1.4*a),Y+round(1.4*b)
        def stroke(*points,c=ink,t=1):scribble([pt(a,b) for a,b in points],c,t,.57)
        pen.ellipse((*pt(-10,-2),*pt(11,2)),48,97)
        if name in ('cistern','crown'):
            for k in [-1,1]:stroke((k*9,0),(k*6,-12),t=2)
            pen.ellipse((*pt(-10,-24),*pt(10,-5)),20,ink,2)
            pen.arc((*pt(-8,-22),*pt(8,-7)),154,310,sun,2)
            stroke((-9,-14),(0,-12),(9,-14))
            if name=='crown':
                pen.ellipse((*pt(-5,-19),*pt(5,-9)),25,ink)
                pen.ellipse((*pt(-2,-16),*pt(2,-12)),250)
        elif name=='arch':
            stroke((-10,1),(-10,-13),(0,-19),(10,-13),(10,1),c=12,t=9)
            stroke((-10,1),(-10,-13),(0,-19),(10,-13),(10,0),t=6)
            stroke((-10,0),(-10,-13),(0,-19),(10,-13),(10,0),c=32,t=3)
            for sign in [-1,1]:
                for k in [0,-2,-10,-12]:
                    stroke((sign*7,k),(sign*13,k))
            stroke((-3,-13),(0,-10),(3,-13),(0,-16),(-3,-13),c=sun)
        elif name=='spire':
            stroke((-7,0),(0,-25),(7,0),(-5,-11),(5,-11),(-7,0),t=2)
            stroke((-7,-18),(7,-18),t=2)
            stroke((0,-28),(0,-25),c=234,t=3)
        elif name=='wreck':
            pen.polygon([pt(-14,-4),pt(-7,-12),pt(2,-10),pt(12,-14),pt(7,-4),pt(1,-2)],30,ink)
            stroke((-10,-7),(-6,-11),(-1,-10),c=sun,t=2)
            stroke((1,-9),(5,-6),(-3,-4))
        else:
            stroke((-14,0),(-10,-9),(9,-10),(14,0),t=2)
            pen.ellipse((*pt(-10,-19),*pt(10,-8)),22,ink,2)
            stroke((-6,-16),(2,-17),c=sun)
            stroke((-5,-11),(3,-11),t=2)
    for x,y in data['houses']:
        X,Y=project(x,y)
        if x in (-691,-407,-430,2288):
            # Tie the shelter to the bridge, using the actual wharf perimeter.
            def edge(u,v):return (X+(u-v)//2,Y+(u+v)//4)
            shape=[edge(-61,-67),edge(61,-67),edge(61,67),edge(-61,67)]
            pen.polygon(shape,14)
            scribble(shape+[shape[0]],215,2)
            for b in range(-63,67,7):
                scribble([edge(-59,b),edge(59,b)],r.randrange(44,112),1,.5)
            for u in [-60,-30,0,30,60]:
                for v in (-66,66):
                    a,b=edge(u,v)
                    pen.ellipse((a-1,b-2,a+1,b+1),199)
            for a,b in [(X-47,Y+26),(X+37,Y+32)]:
                line(173,(a-8,b-6),(a-4,b),(a+6,b+3),(a+9,b+1),(a-8,b-6))
        pen.polygon([(X-11,Y-11),(X-3,Y-18),(X+12,Y-15),(X+12,Y-3),(X+3,Y),(X-11,Y-3)],12,ink)
        for j in [-9,-6,-3,0]:line(104,(X+j,Y-11),(X+j+6,Y-17))
        scribble([(X-12,Y-10),(X+4,Y-8),(X+9,Y-15),(X+14,Y-9)],sun,2)
        line(180,(X+4,Y-8),(X+4,Y))
        pen.rectangle((X-6,Y-8,X-2,Y-2),30,ink)
    marks=np.array(canvas,dtype=float)
    marks=marks*(.94+.14*tooth)+gaussian_filter(marks,1.1)*.14
    graphite=np.clip(marks,0,238).astype('uint8')
    Image.fromarray(graphite).save(root/'art/frontier/atlas.png')
if __name__=='__main__':chart()