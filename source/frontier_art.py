"""Draw the Stillmere expansion sprite sheets at native pixel resolution."""
from pathlib import Path
from PIL import Image,ImageDraw
import math,random
r=random.Random(2301)
art=Path(__file__).resolve().parents[1]/'art'/'frontier'
art.mkdir(exist_ok=True)
def sheet(name,w,h,n,rows,fn):
    global im,d,cx,cy
    out=Image.new('RGBA',(w*n,h*rows))
    for j in range(rows):
        for i in range(n):
            im=Image.new('RGBA',(w,h));d=ImageDraw.Draw(im);cx=w//2;cy=124 if h==170 else h-12
            fn(i,j);out.paste(im,(i*w,j*h))
    out.save(art/(name+'.png'))
def pt(x,y):return (round(cx+x),round(cy+y))
def poly(c,*pts):d.polygon([pt(*p) for p in pts],'#'+c)
def line(c,*pts,w=1):d.line([pt(*p) for p in pts],'#'+c,w,joint='curve')
def box(c,x,y,u,v):d.rectangle([pt(x,y),pt(u,v)],'#'+c)
def oval(c,x,y,a,b):d.ellipse([pt(x-a,y-b),pt(x+a,y+b)],'#'+c)
def wire(x,y,u,v,h=9,c='302f34'):
    line(c,*[(x+(u-x)*k/24,y+(v-y)*k/24+4*h*(k/24)*(1-k/24)) for k in range(25)])
def iso(u,v,z=0):return (u-v,(u+v)/2-z)
def tile(c,a,b,u,v,h):poly(c,iso(a,b,h),iso(u,b,h),iso(u,v,h),iso(a,v,h))
def wall(c,u,v,x,y,z,h):poly(c,iso(u,v,z),iso(x,y,z),iso(x,y,h),iso(u,v,h))
def block(a,b,u,v,z,h,cols):
    t,l,k=cols.split()
    wall(l,a,v,u,v,z,h);wall(k,u,b,u,v,z,h);tile(t,a,b,u,v,h)
iron='666967 464b4c 34373a'
pale='cbc4a2 958e75 6a6e63'
rust='b76547 8f503f 5e3837'
wood='997459 775039 533930'
blue='8a9e9a 567377 344554'
ash='5a5553 37353b 272730'
glow='ffd587';cold='8befe2';ink='292832'
def crate(u,v,h=0):
    block(u,v,u+9,v+9,h,h+9,wood)
    for i in [1,7]:
        wall('aa8962',u+i,v+9,u+i+1,v+9,h+1,h+8)
        tile('cea471',u+i,v,u+i+1,v+9,h+9)
def antenna(x,y,H):
    line(ink,(x,y),(x,y-H),w=2)
    line('b2b39a',(x-1,y),(x-1,y-H))
    for k in range(3):line('413c3c',(x-5+k,y-H+4+5*k),(x+5-k,y-H+4+5*k))
    box('f76547',x-1,y-H-1,x+1,y-H+1)
def family(j):
    return [blue,wood,iron,pale][j],[rust,blue,'a19876 726650 514740',blue][j]
def paintwear(j,H,interior=False):
    # Broken mortar, oxidized seams, damp stains and chunks of plaster.
    rr=random.Random(123+j)
    def ivy(x,y,L):
        for t in range(L):
            x+=rr.choice([-1,0,0,1])
            line('3e4b39',(x,y+t),(x+1,y+t+1))
            if rr.random()<.67:
                a=rr.choice([-2,1,2])
                poly(rr.choice(['405039','4e5b36','5b693a','738143','808b42']),(x,y+t),(x+a*2,y+t-1),(x+a,y+t+3))
                if rr.random()<.55:line('939b4e',(x+a,y+t-1),(x+a+1,y+t))
    def crack(x,y,n):
        for t in range(n):
            u=x+rr.choice([-2,-1,-1,0,1])
            if t%5==1:line('50473f',(x,y),(x+3,y-1),(x+5,y+1))
            line('413c39',(x,y),(u,y+2));line('ac9770',(x+1,y),(u+1,y+1))
            x=u;y+=2
    if interior:
        for u in [-30,-6,15,35]:
            x,y=iso(u,-26,32)
            crack(x,y,rr.randint(3,6))
        for v in [-19,-11,1,18]:
            x,y=iso(-37,v,32);ivy(x,y,rr.randint(4,14))
        for t in range(18):
            x,y=iso(rr.randint(-10,12),rr.randint(0,24))
            line('765942',(x,y),(x+rr.randint(1,3),y-1))
        return
    for k in range(45):
        u=rr.randint(-38,35);v=rr.randint(-26,23)
        x,y=iso(u,v,H+round((1-abs(v)/34)*(15 if j<2 else 6)))
        if k%4==0:
            line('815040',(x,y),(x-2,y+2),(x-5,y+3),w=2)
            line('c48258',(x,y-1),(x-4,y+2))
        else:line(rr.choice(['62534a','a77c5d','af9378']),(x,y),(x+2,y-1))
    # Jagged hole and patched sections
    x,y=iso(-13,15,H+6)
    poly('56453b',(x-9,y-3),(x-2,y-6),(x+7,y-4),(x+3,y+3),(x-7,y+5))
    poly('2e2c31',(x-6,y-1),(x+2,y-6),(x+5,y-3),(x,y+2),(x-9,y+4))
    line('b99579',(x-9,y+4),(x,y+2),(x+6,y-4))
    line('83664f',(x-5,y+4),(x+3,y-5),w=2)
    for u in [-38,-17,19,38]:
        X,Y=iso(u,30,H-5);crack(X,Y,rr.randint(4,9))
    for v in [-24,0,25]:
        X,Y=iso(40,v,H-6);crack(X,Y,rr.randint(3,6))
    # Strapped rainwater pipe, power lead, conduit and terminal
    X,Y=iso(39,32,1)
    line('342d2e',(X,Y),(X,Y-H+9),(X+5,Y-H+4),(X+5,Y-H),w=4)
    line('ac805e',(X-1,Y-1),(X-1,Y-H+9),(X+4,Y-H+4))
    for y in [-6,-19]:line('493937',(X-2,Y+y),(X+2,Y+y),w=2)
    wire(-66,-H-2,-11,-H+10,9)
    wire(14,20-H,54,-H+5,7)
    wall('423939',-18,31,-11,31,6,16);wall('847061',-17,31,-12,31,7,15)
    wall('ef8351',-16,32,-13,32,11,13)
    for x,y in [iso(-34,31,H),iso(35,31,H),iso(41,-21,H),iso(-3,31,H),iso(-18,-9,H+7)]:
        for k in range(rr.randrange(2,5)):ivy(x+rr.randint(-6,7),y+rr.randint(-2,3),rr.randint(3,21))
    for u in [-39,-33,27,34]:
        x,y=iso(u,32,0)
        for _ in range(10):
            t=x+rr.randint(-6,5)
            line(rr.choice(['3e4b34','656f36','79803e','a39b4d']),(t,y+1),(t+rr.randint(-3,3),y-rr.randint(2,7)),w=2)
    for x,y in [iso(-34,32,3),iso(42,-24,0)]:
        for t in range(9):
            a=x+rr.randrange(-5,6);b=y+rr.randrange(-2,3)
            line(rr.choice(['62554b','777360','514136']),(a,b),(a+2,b-1))
    # Distinct ownership marks
    if j==0:
        for u in [19,24,29]:
            wall('c58359',u,33,u+2,33,3,7)
        crate(-32,34)
    if j==1:
        line('5b463e',(-55,0),(-55,-27),w=3)
        oval('bc5a39',-55,-12,6,6);oval('403431',-55,-12,3,3)
        for a in [-5,5]:line('dbbd90',(-55+a,-13),(-55+a,-11),w=2)
    if j==2:
        for u in range(-37,-11,7):wall('c58f45',u,31,u+3,31,1,5)
        block(41,-15,50,-3,0,13,iron)
        for z in [4,7,10]:wall('292932',50,-13,50,-5,z,z+1)
    if j==3:
        wall('d7c3a4',-36,32,-19,32,8,25)
        wall('8e4035',-30,33,-26,33,10,23);wall('8e4035',-34,33,-22,33,15,19)

def rooms(i,j):
    walls,roof=family(j)
    tile('28252b',-40,-30,40,30,0)
    for a in range(-38,38,7):
        for b in range(-28,28,14):
            tile(r.choice(['907861','927d67','98816a']) if j<2 else r.choice(['99978a','9d9b8e','a4a08f']),a,b,min(a+6,38),b+13,0)
    # Leave the two back walls standing when the roof lifts
    block(-40,-30,40,-27,0,34,walls);block(-40,-27,-37,30,0,34,walls)
    wall('4e4a47',-37,-27,40,-27,0,4);wall('3c393a',-37,-27,-37,29,0,4)
    for u in [-29,1,23]:
        wall(ink,u,-26,u+11,-26,11,27)
        for q in [1,6]:
            for z in [13,20]:wall('c2d2b1' if j!=2 else glow,u+q,-26,u+q+3,-26,z,z+5)
    for v in range(-24,28,9):
        wall('595452',-36,v,-36,v+1,1,32)
    block(-39,27,-9,30,0,4,ash);block(16,27,40,30,0,4,ash)
    block(38,-27,40,29,0,4,ash)
    tile('5d4b40',-10,27,16,32,0)
    tile('d8ac67',-9,30,15,32,0)
    # Electrical distribution boards, relay screens and furnishings
    block(-34,-25,-8,-17,0,11,iron)
    for t in [-32,-21]:
        block(t,-23,t+9,-20,11,21,ash)
        wall(cold,t+1,-19,t+8,-19,14,19)
        wall('387772',t+1,-19,t+6,-19,15,16)
    for t in [-31,-25,-20,-16]:tile(glow,t,-18,t+2,-16,11)
    if j in (0,1):
        block(14,-22,34,-10,0,5,wood)
        block(14,-22,34,-10,5,8,'ab7459 8e5945 603f3d' if j==0 else blue)
        block(27,-21,33,-11,8,10,pale)
        tile('775143' if j==0 else '526862',-7,-9,16,15,0)
        for k in [-5,13]:tile('d0ac75',k,-9,k+1,15,0)
        crate(-33,12);crate(-24,12)
        if j==1:crate(-32,12,9)
    if j==2:
        for n in range(2):crate(12+n*11,-25);crate(12+n*11,-15)
        crate(23,-23,9)
        block(-34,5,-25,23,0,14,blue)
        for z in [3,8,13]:wall('323840',-25,6,-25,22,z,z+1)
        tile('e6b554',13,0,15,24,0)
    if j==3:
        block(14,-25,34,-15,0,20,pale)
        for u in [17,22,27,31]:wall('38565b',u,-14,u+2,-14,3,18)
        block(-35,4,-23,23,0,6,iron)
        block(-34,6,-24,22,6,8,'dddcca a0aaa0 7b8580')
        tile('46867a',-33,11,-25,15,8);tile('46867a',-30,9,-28,17,8)
    block(23,11,33,20,0,9,wood)
    block(26,14,29,17,9,15,ash)
    oval(glow,*iso(28,16,16),2,2)
    paintwear(j,34,True)
def shell(i,j):
    H=[36,49,38,41][j];walls,roof=family(j)
    block(-40,-30,40,30,0,H,walls)
    for h in [0,H-4]:
        wall('373339',-40,30,40,30,h,h+3)
        wall('292a31',40,-30,40,30,h,h+3)
    for a in range(-39,40,6):
        wall('3e3b3b',a,30,a+1,30,2,H-2)
    for b in range(-28,30,9):wall('343038',40,b,40,b+1,2,H-3)
    for u in [-33,22]:
        wall('322d32',u-1,30,u+12,30,9,26)
        for a in [0,6]:
            for z in [11,18]:wall(glow if j!=3 else cold,u+a,30,u+a+4,30,z,z+5)
        block(u-2,30,u+13,33,26,28,iron)
    for v in [-24,-8,8]:
        wall(ink,40,v,40,v+11,12,27)
        for a in [1,6]:wall('a86642' if j==1 else '8bb1a0',40,v+a,40,v+a+3,14,25)
    # Dark open doorway with a visible lit threshold
    wall(ink,-10,30,16,30,0,28);wall('191923',-8,30,14,30,0,25)
    tile('b2895b',-9,30,15,34,1);tile('76553f',-9,34,15,37,0)
    block(-11,29,17,36,27,29,roof)
    wall(glow,0,36,7,36,25,27)
    if j==1:
        block(-41,-30,41,32,31,34,wood)
        for u in [-28,-5,21]:wall(glow,u,31,u+9,31,37,45)
    if j==2:
        for h in [5,7,9]:wall('f0ba4c',40,12,40,26,h,h+1)
    # Corrugated panels on twin pitches
    peak=15 if j<2 else 6
    poly(walls.split()[2],iso(41,-33,H),iso(41,0,H+peak),iso(41,33,H))
    for v in [-34,34]:
        for a in range(-44,44,8):
            col=r.choice([roof.split()[0],roof.split()[0],roof.split()[1],'877862','637374'])
            poly(col,iso(a,v,H),iso(a+8,v,H),iso(a+8,0,H+peak),iso(a,0,H+peak))
            line('423e3f',iso(a,0,H+peak),iso(a,v,H))
            line('c4a882',iso(a+1,0,H+peak),iso(a+1,v,H))
        line('383339',iso(-44,v,H),iso(44,v,H),w=3)
    line('c5b696',iso(-44,0,H+peak+1),iso(44,0,H+peak+1),w=2)
    block(10,-9,23,1,H+peak-5,H+peak+6,iron)
    for q in range(3):wall('21232d',12,1,21,1,H+peak+q*2,H+peak+q*2+1)
    x,y=iso(-22,2,H+peak);antenna(x,y,19)
    wire(x,y-13,25,-H-6,12)
    if j==0 or j==1:
        for u in [-39,-28,32]:
            x,y=iso(u,33,H);line('53623e',(x,y),(x+2,y+6),(x-1,y+10),w=2)
            oval('89934c',x,y+2,4,2)
    paintwear(j,H)
sheet('rooms',200,170,1,4,rooms)
sheet('shell',200,170,1,4,shell)

def relic(i,j):
    oval('23233154',7,0,80,10)
    if j==0: # suspended weather sphere
        for a in [-1,1]:
            for k in [0,1]:
                x=a*(48-12*k)
                line('30383a',(x,-79),(x+a*12,-5),(x+a*14,2),w=7)
                line('62685e',(x-2,-79),(x+a*12-2,-8),w=2)
                wire(x,-90,x*.5,-5,22)
        oval('40454a',0,-97,64,64)
        oval('686f68',-3,-101,61,60)
        oval('909582',-9,-108,54,53)
        oval('b4b49a',-15,-117,46,43)
        oval('ccc6a6',-23,-129,33,29)
        for x in range(-62,63):
            y=-112+int(13*math.sqrt(1-(x/63)**2))
            line('963f36',(x,y),(x,y+3));line('414751',(x,y+6),(x,y+7))
            if x%16==0:
                line('676d64',(x,y+8),(x*.85,y+29))
        for t in range(49):
            x=r.randint(-56,54);y=-156+int(.01*(x+7)**2)+r.randint(-5,5)
            oval(r.choice(['536446','697838','839141','a0a453']),x,y,6,4)
            if t%6==0:line('68753d',(x,y),(x-3,y+14),(x,y+24),w=2)
        antenna(19,-148,26)
        box('393638',16,-85,42,-64);box('252632',19,-82,39,-70)
        for t in range(3):box('ff995e',21+t*6,-76,23+t*6,-72)
        for t in [-41,46]:wire(t,-82,t+14,-14,12,'37343a')
        for u in [-41,-27,18,27,34]:
            y=-98+int(u*u*.004)
            line('504c41',(u,y),(u+2,y+9),(u-1,y+11),(u+1,y+18))
            line('694c3c',(u+2,y+3),(u+3,y+15))
            line('d6b880',(u+1,y),(u+2,y+5))
        for u in [-49,-35,-33,-18,-11,23,34,37,50]:
            y=-150+u*u//95
            line('607344',(u,y-1),(u-2,y+12),(u+1,y+21),w=2)
            for k in range(6):
                oval(r.choice(['616e36','798139','435239']),u+r.randint(-3,3),y+r.randint(0,16),2,2)
        poly('3b3434',(-46,-86),(-28,-83),(-26,-74),(-32,-70),(-31,-62),(-42,-64),(-47,-73))
        for t in [-43,-39,-33]:
            line('744735',(t,-84),(t+1,-69),(t+4,-60))
        line('b59b74',(-44,-85),(-33,-82),(-27,-76))
        wire(-47,-72,-27,-74,10,'2c3033')
        for u in [-45,44]:
            for j1 in range(3):wire(u,-58+j1*5,u+23,-12,12+j1*3)
    if j==1: # the overseer
        for x in [-63,-50,-25,0,28,50,68]:
            line('35353e',(x*.42,-116),(x,-28),(x*.93,-1),w=10)
            line('63534e',(x*.42-1,-124),(x-4,-28),(x*.93-3,-3),w=3)
            line('a06a4b',(x*.42-2,-90),(x-4,-28))
            wire(x*.5,-119,x+16,-9,29)
        for a in [-1,1]:
            for k in [0,1,2,3]:wire(17*a,-157+k*11,96*a,-25+k*6,12+k*3)
            line('283139',(92*a,-10),(92*a,-52),w=4)
            oval('ac9e7e',a*42,-126,24,26)
            oval('4b5255',a*44,-125,18,20)
            oval('252431',a*44,-123,15,17)
            line('d66240',(a*46,-128),(a*46,-118),w=2)
        oval('3f4345',0,-148,46,47)
        oval('817d72',-2,-152,43,43)
        oval('b7b195',-9,-158,36,37)
        oval('d7ccab',-16,-170,25,21)
        for x in [-24,17]:
            line('686964',(x,-188),(x+6,-155),(x,-116))
        oval('36353b',-5,-147,26,23);oval('201e2b',-5,-147,22,19)
        oval('943f31',-5,-147,13,12);oval('f77143',-5,-147,8,7);oval('ffda92',-6,-148,4,4)
        for u in range(-18,20,6):
            line('252937',(u,-115),(u+3,-96),(u,-69),w=3)
            box('e17245',u,-99,u+1,-95)
        antenna(36,-174,21)
        for x in [-54,-32,28,45]:
            for t in range(3):
                wire(x//2+t*3,-132,x+t*7,-4,18+t*4,'272835')
            for y in [-50,-38]:
                line('7e6751',(x-4,y),(x+3,y-2),w=2)
        for x in [-26,-21,9,15,23]:
            y=-180+abs(x)//4
            line('74645c',(x,y-4),(x+2,y+6),(x-1,y+10),(x+2,y+17))
            line('8e5441',(x,-121),(x-1,-115),(x+2,-112),(x,-103),w=2)
        for u in [-1,1]:
            for k in range(3):line('c08f68',(u*27,-138+k*4),(u*33,-140+k*4),w=2)
            for j1 in range(8):
                x=u*(26+r.randrange(10));y=-30+r.randrange(24)
                oval('46523a',x,y,4,3)
                line('697246',(x,y),(x+2,y-9))
        line('7c3b34',(-35,-163),(-21,-156),w=2)
        line('5b504a',(5,-190),(7,-179),(12,-174),(11,-171),(19,-167),w=2)
    if j in [2,3]:
        # White basalt and minted copper
        for x in ([-44,44] if j==2 else [0]):
            for k in range(13):
                u=x+r.randint(-23,18);h=r.randint(17,71)
                block(u//2-6,-u//2-6,u//2+5,-u//2+5,0,h,r.choice([blue,pale,iron]))
            block(x//2-13,-x//2-13,x//2+13,-x//2+13,0,83 if j==2 else 119,blue)
            block(x//2-10,-x//2-10,x//2+10,-x//2+10,53,93 if j==2 else 129,pale)
            line('b6f0dd',(x-6,-84),(x-6,-50),w=2)
            for t in range(16):
                u=r.randint(-13,13)+x
                line('728043',(u,-60),(u-2,-60+r.randrange(3,22)),w=2)
        if j==2:
            poly('354f59',(-59,-83),(-43,-117),(41,-117),(62,-83),(39,-55),(29,-79),(12,-93),(-16,-93),(-33,-79),(-42,-55))
            poly('8ea7a1',(-63,-85),(-44,-119),(40,-119),(50,-91),(26,-74),(13,-94),(-23,-94),(-42,-63))
            poly('c8d0b1',(-44,-119),(-4,-130),(53,-122),(39,-110),(-58,-110))
            for k in range(32):
                x=r.randint(-52,47);oval(r.choice(['5e7642','85934c','a0a858']),x,-112+r.randint(-4,1),5,2)
            poly('2d4852',(-12,-110),(0,-122),(12,-110),(0,-98));oval(cold,0,-110,4,4)
        else:
            poly('cad6bf',(-20,-128),(-3,-164),(12,-126),(0,-118))
            poly('5a797b',(-3,-164),(20,-128),(0,-118))
            oval(cold,-4,-133,2,6)
        for x in ([-44,44] if j==2 else [0]):
            for t in range(10):
                u=x+r.randint(-19,15);y=r.randint(-84,-21)
                line('62746b',(u,y),(u+2,y+6),(u,y+10),(u+1,y+16))
                line('9fb199',(u-1,y),(u+1,y+5))
            for t in range(12):
                u=x+r.randint(-19,19);y=r.choice([-13,-22,-46])+r.randrange(7)
                oval('5e733c',u,y,4,2);line('687344',(u,y),(u+1,y+7),w=2)
                line('9eac56',(u-2,y-1),(u+1,y-1))
    if j==4: # abandoned excavator
        for x in [-71,72,-42,37]:
            a=1 if x>0 else -1
            line('30323b',(0,-35),(x*.9,-46),(x,-8),(x+a*7,-2),w=10)
            line('77584b',(0,-39),(x*.9,-50),(x,-9),w=5)
            oval('494447',x*.9,-48,9,8);oval('a56140',x*.9,-48,5,5)
            wire(x*.6,-40,x,-9,17)
        oval('252734',0,-39,40,14);box('424448',-39,-58,39,-41)
        oval('31323a',0,-55,53,22);oval('69675c',-3,-61,50,21)
        oval('95856a',-4,-68,42,16);oval('514f48',0,-76,22,9)
        antenna(17,-79,28)
        for x in range(-28,28,7):box('392f32',x,-57,x+3,-51)
        box('d35d3e',-25,-46,-11,-44)
        for x in [-39,-33,24,27,34]:
            oval('5b693a',x,-63,7,3);line('717442',(x,-63),(x-2,-40))
    if j==5: # downed tiltship
        poly('483538',(-76,-9),(-51,-28),(22,-47),(63,-39),(73,-15),(22,3))
        poly('973e35',(-76,-12),(-44,-35),(23,-55),(61,-43),(29,-19),(-42,-6))
        poly('c85c3d',(-76,-12),(-45,-37),(27,-55),(-18,-31),(-41,-12))
        poly('403843',(-57,-30),(-32,-52),(1,-49),(-18,-30))
        poly('6b8080',(-51,-33),(-31,-50),(-7,-48),(-23,-36))
        poly('823831',(15,-41),(40,-82),(53,-83),(50,-50))
        line('e07b4a',(18,-42),(41,-82),(53,-82),w=2)
        for t in [0,15]:
            oval('302b32',44+t,-26+t//3,10,14);oval('5f5149',44+t,-26+t//3,7,10)
            oval('262635',44+t,-26+t//3,5,8)
        for x in range(-19,23,9):line('602f30',(x,-24-x//3),(x-7,-11-x//3))
        line('e9c69c',(-36,-17),(-8,-24),w=2)
        for x in [-67,-53,29,54]:oval('71733f',x,-2,6,3)
for j,name in enumerate(['cistern','crown','arch','spire','hulk','wreck']):sheet(name,208,222,1,1,lambda f,row:relic(f,j))
def pine(i,j):
    f=[0,1,2,1,0,-1][i]
    h=[94,64,71][j];oval('21242d53',10,1,19,5)
    line('403536',(0,0),(0,-h+5),(f,-h),w=3)
    if j==2:
        for k in range(6):
            y=-8-k*9;a=1 if k%2==0 else -1
            line('51423c',(0,y),(a*12,y-10),(a*14+f,y-22),w=2)
            line('634c41',(a*10,y-9),(a*21+f,y-12))
        return
    for k in range(9):
        y=-13-k*(h-20)//9;t=22-k*2;b=f*k/8
        for a in [-1,1]:
            poly('273737' if j==0 else '324341',(b,y-19),(b+a*(t-5),y-7),(b+a*t,y-3),(b+a*t*.6,y-4),(b+a*t*.7,y),(b,y-5))
            poly(('3f5542' if a<0 else '30463b') if j==0 else ('6a7854' if a<0 else '475c48'),(b,y-21),(b+a*t,y-6),(b+a*t*.4,y-8),(b+a*t*.45,y-5),(b,y-9))
            if a<0:line('76824f',(b-2,y-17),(b-t*.67,y-10))
sheet('needle',64,120,6,3,pine)
def junk(i,j):
    oval('241f2c59',3,1,20,5)
    if j==0:crate(-9,-4);crate(2,-5);crate(-7,-4,9)
    if j==1:
        for x in [-7,4]:
            box('733f34',x-4,-13,x+4,0);oval('af7953',x,-13,4,2)
            for t in [-3,-10]:line('393439',(x-5,t),(x+4,t))
    if j==2:
        # Burned-out courier van, shattered windshield, crooked rear wheel
        poly('382f35',(-19,-4),(-7,-13),(19,-7),(19,1),(7,7),(-19,1))
        poly('466363',(-19,-7),(-5,-14),(19,-9),(7,-1),(-17,-5))
        poly('5d766b',(-18,-7),(-7,-16),(-4,-21),(12,-17),(19,-8),(8,-3))
        poly('30333b',(-13,-8),(-6,-16),(7,-12),(3,-4))
        poly('667b73',(-12,-9),(-6,-15),(-1,-14),(-4,-8))
        poly('394648',(6,-5),(10,-12),(14,-10),(16,-7),(9,-3))
        line('af8b59',(-6,-17),(10,-13),(16,-8),w=2)
        line('684331',(-19,-4),(7,1),(18,-5),w=2)
        for x,y in [(-13,0),(3,3)]:
            oval('262936',x,y,4,4);oval('63534c',x,y,2,2)
        box('e39547',15,-3,17,-2);box('a1563f',-18,-4,-16,-3)
        for x,y in [(-16,-9),(-3,-19),(10,-2)]:
            oval('56623c',x,y,4,2);oval('88934d',x-1,y-1,2,1)
            line('737942',(x,y),(x-1,y+6))
    if j==3:
        block(-6,-5,6,4,0,18,iron);box('252733',-6,-15,1,-10);box(cold,-5,-13,-1,-12)
        antenna(1,-19,14)
    if j==4:
        poly('464144',(-11,1),(-5,-5),(4,-7),(14,-1),(9,3))
        line('97553e',(-9,-1),(-4,-7),(6,-5),w=2)
        wire(-13,-3,15,-4,5);box('a28856',3,-6,6,-4)
    if j==5:
        line('342f2d',(-10,1),(7,-6),w=2);line('86604b',(-10,0),(6,-7))
        line('524235',(-2,3),(9,-3),w=2);line('bc965e',(-2,2),(8,-4))
        oval('807143',-8,0,4,2)
    if j==6:
        oval('373033',0,0,6,3);oval('776354',0,-1,3,1)
        for x in [-8,-6,4,7]:line('68693c',(x,2),(x-2,-6),w=2)
    if j<4:
        for x in [-12,6,11]:
            line('526039',(x,3),(x-3,-4),w=2)
            line('8d9248',(x+1,2),(x+3,-5))
sheet('debris',50,62,1,7,junk)
def poles(i,j):
    for x,y in [(-56,-18),(52,3)]:
        line('433639',(x,y),(x,y-64),w=3)
        line('a27850',(x-1,y),(x-1,y-61))
        for h in [57,49]:line('312e32',(x-8,y-h),(x+8,y-h),w=2)
        oval('db6943',x,y-65,1,2)
    for t in [-6,6,0]:wire(-56+t,-75,52+t,-54,16+t)
    for x in range(-34,25,7):
        y=-75+21*(x+56)/108+40*((x+56)/108)*(1-(x+56)/108)
        poly('a55d3e' if x%2 else 'd1b980',(x,y),(x+5,y+1),(x+1,y+9))
sheet('wire',144,108,1,1,poles)

# Frame-by-frame actor sprites. Each line of motion is baked into PNGs.
def bits(x,y,rows):
    pal={'k':'211f2a','n':'34303a','b':'514049','s':'847067','a':'a18c73','w':'cac1a1','h':'ede2be','y':'f4ba61','r':'c95b38','d':'803931','e':'fe512f','t':'467171','g':'80a299','c':'a8d8bc','u':'655344','m':'566038'}
    for j,row in enumerate(rows.split()):
        for i,ch in enumerate(row):
            if ch!='.':box(pal[ch],x+i,y+j,x+i,y+j)
def detail(f,j,n,push,step):
    # Stolen ceramic, masked optics, patched joints and knotted cables
    z=[0,0,1,1,0,-1,-1,0][f]
    if n=='rook':
        bits(-7,-28,"""
        ...bwhwwsa. .awwhwwwwa. shhhwwaakks whnnkkkknas knreeeknkks kkkyekknsst .nknnnbttt. ...kkkrbk..
        """)
        bits(-7,-21,"""..sggttts... .ggtttttnnga gtwwggttnkga gttggtkkkknb ttttnnrkkbrd .tbnkrnkbrdn .bnkknbnnnk. ...brbkknk.. ....kububu.. ...kkbkknb..""")
        line('211f2a',(6,-23),(9,-28),(9,-29))
        for t in range(3):line('a89a7d',(7+t,-19),(6+t,-17))
        wire(5,-24,9,-12,8,'312f36')
        bits(-11,-22,'..ssa .awwa ssaat aabnn bkkk.')
        bits(4,-23,'...ggg. ..ghggt .gttttt ttkrttn tkknrkn .nasssk')
        for a in [-1,1]:
            x=a*4+step*a
            bits(x-3,-6,'..ttg. .tggt. .tttk. .kkn.. nnnk.. kkkk..')
            bits(a*8+push-2,-14,'..a. sakb atnb gttk ttkk')
        # fractured shock lance, cloth ties flutter behind its counterweight
        X=5+push*2;Y=-9
        line('272432',(X-9,Y+7),(X+7,Y-12),w=2)
        line('a79477',(X-7,Y+4),(X+7,Y-12))
        bits(X-13,Y+3,'....ha ...wws ..hws. .hws.. hss... s.....')
        line('a94a37',(X+5,Y-7),(X+11,Y-9),(X+14,Y-7+z),w=2)
    if n=='orb':
        bits(-10,-29,"""
        ........saaass....
        .....sawwhwwwas...
        ...aahhhhhwwwwsb..
        ..ahhhwwwawwwwwsb.
        .shhhwwwwnawwwwssa
        ahhwwwaaawnaawwkbs
        waannkkkkbsnsskkkb
        wnkkkkkkknskknkank
        nkkddeekkkakkksgnb
        kknreyekknbkkknnnn
        nkkdeekkknaannkbns
        snkkkkkknswawwrdrs
        .akknnnnawsaarrdss
        ..awwwwwaasssnkbbs
        ...sssaasnnkkrrdk.
        ....bbskkkkssbbk..
        ......kbnrbkkk....
        """)
        wire(5,-19,9,-6,5,'242530')
        line('c77649',(8,-20),(11,-14),(9,-8))
        for a in [-1,1]:
            bits(a*11+push-2,-16,'..sk. .aank swnkk .nkk.')
            bits(a*5+a*step-2,-6,'.aan. .sk.. .nk.. .nk.. .nb.. kkk..')
        line('38333b',(7,-25),(10,-28),(10,-30))
        if j==2 and 2<=f<=5:line('ffb04d',(-16,-20),(-5,-20),w=2)
        elif f in (3,4):box('fff5bf',-6,-20,-5,-20)
    if n=='mantle':
        wire(-10,-15,-7,-4,4);wire(9,-16,14,-8,6)
        bits(-14,-24,"""
        ....aasaaaaaaawsaaaaass....
        ..aawwwwaasswwaaaaasssab..
        .swawwwassssarrddasaassbb.
        awawaaassssrrrrrddssssabbb
        sssaassrrrddbbsssbbbbbbnnb
        bbrddddnnbbbnnnnkkkknnkkkn
        nnnkkknkkkkkkkkkbssbbkknkk
        .kkkreeeeeykkkksnnnbnkkrd.
        ...bnkrrrdnkkknkkrkkkknn..
        ....nkkknknknknsnsknkk....
        .....nrbkknnnkkbkssbk.....
        ......nnbskbkssksknk......
        """)
        for a in [-1,1]:
            bits(a*15-3,-19,'..ssab .awass saankb rsnknb dbkkn. nnkk..')
            X=a*16+a*step
            bits(X-3,-11,'..nsb. .snnb. .arbk. asdnk. asnnk. brkk.. nnk...')
        line('38343c',(3,-23),(7,-27),(7,-30))
        box('ef7044',7,-30,8,-29)
        for x in [-5,-2,1]:line('37323a',(x,-13),(x,-8),(x+2,-6+z))
        if j==2 and 2<=f<=5:box('ffbe61',-11,-17,-4,-16)
def costume(style):
    if style!=2:
        box('c78e60',-4,-17,0,-15)
        box(ink,-4,-17,-4,-16);box(ink,-1,-17,-1,-16)
        box('f2bb82',-3,-16,-3,-15)
    line('382e31',(2,-13),(-4,-7),w=2)
    line('b2875b',(1,-13),(-4,-8))
    bits(2,-10,'sss. aabk bbkk bkk.')
    line('392f32',(-3,-6),(-1,-4),(2,-6))
    if style==0:bits(-1,-22,'..s .syb aabk')
    elif style==1:bits(0,-21,'wws. sshs ..ws ..ss')
    elif style==2:bits(-5,-19,'nnnnns. kcctknn .nkknnb .kwsknn')
    else:bits(-5,-16,'..s... bknnan .bakb. .sbb..')

def person(f,j,coat,scarf,style):
    global cy,cx
    cy=26;cx=14
    walk=[-3,-2,0,2,3,2,0,-2][f] if j==1 else 0
    attack=[0,-1,-2,-4,-4,-2,-1,0][f] if j==2 else 0
    if j==3:
        oval('2f3032',0,-2,8,2);box(coat,-5,-5,4,-2);return
    for a in [-1,1]:line('302932',(3*a,-7),(3*a+walk*a,-1),w=3)
    cy-=int(f in (2,3,4));cx+=attack
    poly('44393a',(-5,-14),(3,-14),(6,-4),(-5,-4));poly(coat,(-5,-14),(2,-15),(4,-6),(-6,-6))
    box('56433b',-4,-9,4,-8);box('c7a471',-2,-9,-1,-8)
    box('a87859',-4,-19,2,-14);box('463438',-4,-21,3,-18)
    box('352b35',-4,-17,-3,-17)
    line(scarf,(-5,-14),(3,-14),(6,-10),w=2)
    if style==0:
        box('71452d',-4,-22,2,-19);line('b98246',(-9,-19),(6,-19),w=2)
        box('e5af55',-4,-21,1,-20)
    if style==1:
        box('d8c19a',-4,-21,2,-19);box('bda883',2,-20,4,-13)
    if style==2:
        oval(coat,0,-18,5,5);box('262532',-5,-19,0,-16);box(cold,-4,-18,-3,-18)
    if style==3:
        box('833c2f',-4,-21,3,-18);box('d8713f',-6,-19,4,-18)
        box('522f27',-4,-16,0,-14)
    line('453536',(4,-13),(5,-8),(3,-6),w=2)
    costume(style)
def folk(f,j):
    coat=['507177','845044','b27439','8c773d','536458','9a4e3a','385461','683b41','92744e','465456','62724a','a35d3a'][j]
    person(f,0,coat,['d3ac57','c36d44','e4cfaa','73443e'][j%4],j%4)
sheet('folk',28,32,8,12,folk)
# Reaver and Briar are drawn in clusters of native pixels. Origins are at
# the planted foot. Each stride has separate near and far contact poses.
tints=dict(zip('KNDLWARCrvgGHtsp','231e29 342b36 51404a 816064 d6c6a3 aa7750 893736 c54e37 552533 38434a 677272 b59a75 f3e1b5 ff622e a35b41 743e32'.split()))
def pixels(x,y,pattern):
    for Y,row in enumerate(pattern.split()):
        for X,k in enumerate(row):
            if k!='.':d.point(pt(X+x,Y+y),'#'+tints[k])
def reaver(f,j):
    global cx,cy
    swing=[0,1,1,-3,-4,-4,-1,0][f] if j==2 else 0
    stride=[-2,-1,0,1,2,1,0,-1][f] if j==1 else 0
    if j==3:
        pixels(-11,-7,'....LL...NNN ......vvRNgDK .NNrRRRrrKKNNNNKKK DKrrKKKKKKKKKNNKKKK .NNNNNNNNKKK');return
    # Lean stance, cropped cape and sloping shoulders. Feet taper to one pixel.
    for a in [-1,1]:
        x=a*4+stride*a
        y=-1-int(j==1 and (f in (1,2) if a==1 else f in (5,6)))
        poly('272431',(swing-3+a*2,-11),(swing+1+a*3,-11),(x+1,-5),(x,y),(x-1,-4))
        line('151723',(x,y),(x,-4),(x+1,-5))
        if a>0:line('615054',(x,-6),(x-1,-4))
    cx+=swing
    cy-=[0,0,1,1,1,1,0,0][f] if j==0 else int(j==1 and f%4==2)
    flutter=[0,1,1,2,1,0,0,0][f]
    poly('492432',(2,-20),(8,-17),(11+flutter,-7),(7,-10),(8,-6),(2,-11))
    line('a53d30',(4,-19),(8,-16),(10+flutter,-10))
    pixels(-8,-21,"""
    .....prrRr...
    ...rsCCCCRrrr..
    ..RsWAGRRCRsssR.
    .rRArvKNDrrsGWLr
    .rsvvvgGvKrpAsGL
    .KDvvvGvDKrrpLDN
    rKNvvGvvNKprDKKK
    rKNgGvvvNKRrKvDN
    NKGGvvvNNKRrKvgN
    .KAGDDNLLDrNKvDN
    ..KNKKGAKKrrNKKN
    .rKNNNNKKrrrNNKK
    .rNNNNKKKrr..NK
    .NNDNKK.Kr...
    .NNKK...K....
    """)
    pixels(-6,-28,"""
    ....DDD..
    ...DLGLDN
    ..DDNNNNN.
    ..ANNNKKN.
    .NWWWDNKK.
    ..WtKNKND.
    ..GKKNGDN.
    ...DAGDN..
    ...KKDN....
    """)
    pixels(-10,-29,'........L.. ........DAA... .......DGLDD.. .....DLLDDNDN.. ...NGGADNNNNDDD. .DDDNKKKKKKKKKNNND KKKKKNLGGDDDNN')
    pixels(-8,-21,'..rRRCCCCRRr ...ppsRRrrr ....rpppr')
    pixels(-5,-22,'KKNKD tHKKN KDGKN')
    pixels(4,-19,'..G. .AGL GsLD spDN')
    # Curved salvage hook, held clear of the silhouette.
    lift=[0,1,3,5,2,-1,-1,0][f] if j==2 else 0
    x=-9-max(0,-swing)
    line('2d242d',(-6,-13),(x,-11-lift),(x-2,-6-lift),w=2)
    pixels(x-2,-15-lift,'..NGN .DvKN KKKN. .KN..')
    pixels(x-4,-9-lift,'..DGN ..GN. .KGN. .KWG. .DHW. .AG. .G')
def briar(f,j):
    global cy,cx
    if j==3:
        pixels(-13,-7,'.......DNDNK ....DKNDNKKNNDDD. ..DLNNKrrNNNDNNNNNK .NNKKKKNNNNNNKKNNKKKNK ..KKKKKKKKNKKK..KKKKK');return
    lunge=[0,1,2,-2,-4,-3,-2,0][f] if j==2 else 0
    step=[-3,-2,0,2,3,2,0,-2][f] if j==1 else 0
    cx+=lunge
    # Far legs plant first. The near hock sweeps back before the hoof.
    line('251f28',(-6,-11),(-9,-5),(-9-step,-2),w=2)
    line('211d28',(-9-step,-3),(-10-step,-2))
    line('251f28',(7,-11),(6,-6),(6+step,-2),w=2)
    line('211d28',(6+step,-3),(5+step,-2))
    line('32232a',(9,-12),(13,-13),(15,-16+(f//4)),(16,-14+(f//4)))
    cy-=int(f in (2,3,4))
    pixels(-15,-22,"""
    ............D...D
    ..........DDNDNDLN.D
    ........NLDLDLDNDNNND
    .......DLLLDNDDDDNNNNN..
    ......NGGLLDNDLLLDNNDNDND..
    .....NGLLNKKDLAALDNDLLDLDN.
    ....NDLLNKKNNDAAssssLLLDLLN
    ...NDDNKKKKNDDsssspDDssLLDDN
    ...NDNKKKKKNDsspppDNDppssDDN
    ..NKNttKNKNDDDpppDNNNDppDDNN
    ..NKKKKNKKNNDDppDNNNNNDDNNN
    .NDNKKKKKNKNNDDNNNNKKKNNNNN
    DNNDNKKNKKKNNNNNNKKK..KNNN
    KKNNNKKN.KKNNNNKKK.....KK
    .KKKKK....KKNNKK........K
    ............KK
    """)
    pixels(-9,-19,'...N ..NDN .NLN. NDKK. KK..')
    pixels(-16,-13,'H.... W.... .W..G .GHWW ..GH. ...G.')
    pixels(-7,-16,'...AG ..AA ..A. .ps. .s.. .p.. .AG. .GK.')
    cy+=int(f in (2,3,4))
    x=-4+step
    poly('3b2a30',(-6,-12),(-2,-11),(-3,-6),(x,-1),(x-1,-4))
    line('211c25',(-3,-7),(x,-2),(x-1,-1))
    line('805044',(-6,-11),(-5,-7))
    x=12-step
    poly('3c2b30',(7,-12),(12,-12),(10,-7),(x+1,-5),(x-1,-1),(x,-5),(7,-7))
    line('261f28',(9,-7),(x+1,-5),(x,-2),(x-1,-1))
    line('785047',(8,-11),(8,-9),(9,-8))
def skiff(f,j):
    global cy
    cy=90
    for k in range(9):
        x=-30+(k%3)*2;y=-8+k
        line('34474c' if k%3 else '526468',(x,y-10),(x+33,y+3),(x+58,y+2))
    poly('252e39',(-34,-30),(-24,-15),(9,-1),(29,-6),(35,-16),(15,-11))
    poly('7a4738',(-34,-30),(-24,-18),(9,-4),(30,-10),(35,-17),(12,-13))
    poly('d09859',(-34,-30),(-7,-33),(34,-16),(11,-9),(-28,-24))
    poly('3f3631',(-30,-29),(-7,-31),(29,-16),(11,-11))
    for k in [0,6,12]:
        line('816149',(14+k,-13-k//3),(8+k,-16-k//3),w=2)
    block(-19,-9,1,5,13,27,'e0c28a be935f 795842')
    block(-18,-8,0,4,18,25,'465959 34464a 25383c')
    block(-20,-10,2,6,26,28,'8e9490 575353 39353b')
    for x in [-16,-10,-4]:line('d3b57f',(x,-22+(x+16)//2),(x,-29+(x+16)//2),w=1)
    antenna(-6,-34,12)
    line('d87b42',(-5,-44),(3,-43),(-5,-41))
    for x,y in [(-17,-16),(2,-8),(21,-8)]:
        oval('282631',x,y,3,4);oval('654737',x,y,1,2)
    for x,y in [(-26,-11),(8,0),(22,-2)]:line('abb5a1',(x-4,y),(x+5,y))
    wire(-30,-29,-47,-85,6,'302e30')
sheet('boat',96,102,1,1,skiff)
def unit(f,j,n):
    global cy
    cy=30
    if n=='reaver':return reaver(f,j)
    if n=='tusk':return briar(f,j)
    if j==3:
        oval('373039',0,-2,11,3);box('685348',-6,-6,6,-3);line('9c7552',(-8,-3),(5,-4));return
    down=[0,0,-1,-1,-1,0,0,0][f]
    step=[-3,-2,0,2,3,2,0,-2][f] if j==1 else 0
    push=[0,2,3,-3,-5,-4,-2,0][f] if j==2 else 0
    if n=='rook':
        for a in [-1,1]:
            line(ink,(a*3,-12),(a*4-2,-6),(a*4+step*a,-1),w=3)
            box('517270',a*4-3,-9,a*4,-6)
        cy+=down
        box('32353e',-5,-20,4,-10)
        poly('466264',(-7,-22),(6,-21),(3,-13),(-4,-13))
        line('89a49a',(-6,-21),(4,-21),w=2)
        box('c28b60',-5,-28,1,-23);box('2e3541',-6,-27,-2,-24)
        box('ed6140',-6,-26,-3,-26)
        for a in [-1,1]:
            oval('b78a5f',a*6,-20,3,3)
            line('272832',(a*7,-18),(a*9+push,-12),(a*7+push*2,-7),w=2)
            line('5c8780',(a*9+push,-12),(a*7+push*2,-7),w=3)
        line('f7ce81',(7+push*2,-7),(5+push*3,-4),w=2)
    if n=='orb':
        for a in [-1,1]:
            line('282631',(a*4,-14),(a*5,-7),(a*5+a*step,-1),w=2)
            line('373441',(a*6,-21),(a*11+push,-14),(a*13+2*push,-9))
            oval('8e7559',a*11+push,-14,2,2)
        cy+=down
        oval('4a4d52',0,-20,9,9);oval('a9a78f',-1,-21,8,8);oval('e0d7b9',-3,-23,6,5)
        oval('31313a',-6,-21,4,4);oval('ff7647',-7,-21,2,2)
        if j==2:oval('ffe1a4',-8,-21,2+abs(push),2)
        box('ad5441',3,-18,7,-17)
    if n=='mantle':
        for a in [-1,1]:
            for k in [9,16]:
                line('302d36',(0,-12),(a*k,-16),(a*k+a*step,-7),(a*(k+2),-1),w=3)
                line('976043',(0,-13),(a*k,-17),(a*k+a*step,-9),w=2)
        cy+=down+push//2
        box('39313a',-9,-21,9,-10)
        oval('46343a',0,-20,15,6);oval('97513a',-1,-22,14,5)
        oval('c48b5d',-3,-24,10,3)
        box('272732',-9,-17,1,-13)
        box('fe934f',-8,-16,-3,-15)
        line(ink,(6,-25),(6,-29))
        if j==2:box('ffc657',-9,-16,0,-14)
    detail(f,j,n,push,step)
for n in ['rook','tusk','mantle','orb','reaver']:sheet(n,44,34,8,4,lambda f,j:unit(f,j,n))