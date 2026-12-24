from paint import *
# isometric masonry
colors=pal('3c3a40 514e50 625d56 786f60 8d826d a19679 b4aa8b cdc39c e2d7ad')
ivy=ink('D424f39 G58633b M7b803d H969641 Yb2a047 Lcac05a')
def block(im,r,x,y,h,u,v,t=0,moss=0):
    d=ImageDraw.Draw(im)
    def a(i):return colors[min(8,max(0,i+t))]
    def pt(i,j,k=0):return(x+i-j,y+(i+j)//2-k)
    def pol(l,c):d.polygon([pt(*p) for p in l],a(c))
    def ln(l,c):d.line([pt(*p) for p in l],a(c))
    pol([(-u,v),(u,v),(u,v,h),(-u,v,h)],4)
    pol([(u,v),(u,-v),(u,-v,h),(u,v,h)],2)
    ln([(-u,v),(u,v),(u,-v)],0)
    ln([(u,v,1),(u,v,h)],3)
    for _ in range(u*h//34):
        i=r.randint(1-u,u)
        k=r.randint(1,h)
        ln([(i,v,k),(min(u,i+r.randrange(3)),v,k)],r.choice([2,3,5]))
    pol([(-u,-v,h),(-u,v,h),(u,v,h),(u,-v,h)],6)
    ln([(-u,-v,h),(-u,v,h),(u,v,h)],8)
    for _ in range(u*v//28):
        i=r.randint(-u+1,u-1);j=r.randint(1-v,v-1)
        ln([(i,j,h),(i+1,j,h)],r.choice([5,7]))
    for _ in range(moss):
        i=r.randint(-u,u);j=r.randint(-v+2,v)
        X,Y=pt(i,j,h)
        stamp(im,ivy,X-2,Y-2,r.choice(['..YH .YHHH GMMMG .DG','..L. .YHH HMMG GMG G.D ..D','YHHHM MHHG GMD G.G']))
def column(im,d,f,v):
    r=random.Random(187+v)
    x=22;y=66
    stack=[[(6,10),(4,8),(10,6),(11,6),(10,6),(4,8),(5,9)],
           [(6,10),(3,8),(9,6),(6,6)],[(4,8),(9,5),(3,8),(3,7)],[(5,8),(13,6),(12,6),(6,6),(5,7)]][v]
    for i,(h,u) in enumerate(stack):
        block(im,r,x,y,h,u,u,r.choice([-1,0,0]),4 if i==len(stack)-1 else 1)
        y-=h
    if v in (0,3):
        stamp(im,ink('gd9ad56 d594236'),x-10,66-29,'...d ...g ..dgd .dg.gd dg...gd .dg.gd ..dgd ...g ...d ...g ...d')
        for _ in range(4):
            xx=x+r.randint(-10,6)
            for i in range(r.randint(3,8)):
                stamp(im,ivy,xx+r.randrange(3),y+i*2,r.choice(['HM. .GG .D','.M. GG. .D','YHM MGM G.D']))
sheet('ruins/columns',44,80,1,4,column)
def gate(im,d,f,v):
    r=random.Random(65)
    for y,h,w,m in [(56,4,42,0),(52,8,45,0),(44,3,48,0),(41,3,46,24)]:
        block(im,r,60,y,h,w,7,0,m)
    for i in range(-40,44,14):
        x=60+i-7;y=52+i//2+3
        d.line([(x,y-7),(x,y)],colors[1])
        d.line([(x+1,y-6),(x+1,y-2)],colors[5])
    for x,y in [(17,27),(79,58),(84,61),(34,37),(40,40),(13,23)]:
        for i in range(r.randint(4,12)):
            stamp(im,ivy,x+r.randrange(3),y+i*2,r.choice(['HM. .GG .D','.M. GG. .D','YHM MGM G.D']))
    for x,y in [(27,38),(77,63)]:
        for i in range(23):
            yy=y+i//2+int(4*sin(i*pi/22))
            d.point((x+i,yy),colors[0])
            if i in [5,11,17]:
                stamp(im,ink('gdfa947 ec5783b b783e31'),x+i-1,yy+1,'e ge geb b.b')
    stamp(im,ink('gab733c le3b562 wffe8a3 k58373a r9c4030 tbb5130'),46,41,'''.......k
......kgk
.....kglgk
....kglwlgk
...kglgtglgk
..kglgtrtglgk
.kglgtrwrtrgk
kglgtrwwwrtgk
.kglgtrwrtrgk
..kglgtrtglk
...kglgtglk
....kglglk
.....kglk
......kk''')
sheet('ruins/lintel',120,96,1,1,gate)
def banner(im,d,f,v):
    p=ink('r963e30 b6f3530 sbe4b2d hdb6b39 ye9aa55 wf9d486')
    cloth='''yyhhhhhhyyy
brhssssssrb
brrhssssrrb
brshssssrrb
brsssysssrb
brsssysrsrb
brssyyyrsrb
brsyysyyrsb
bryyssswyrr
brsyysyyrsr
brssyyyrsrr
brsssysssrr
brsssysrsrr
brhssssrsrr
brhssssrsrr
brysyysysrb
bryyyyyyyrb
brrssssrsrb
brshsssrsrb
brshsssr.rb
b.shss.r.r.
..sh.s.r...
..s..r.....'''.split()
    waves=[(0,0,0,0,1,2),(0,0,1,2,3,4),(0,1,2,3,4,6),(0,1,2,4,6,7),(0,1,2,3,5,5),(0,0,1,2,3,2)]
    for j,row in enumerate(cloth):
        for i,c in enumerate(row):
            if c!='.':im.putpixel((3+i+waves[f][j//4],i//2+j),p[c])
sheet('ruins/votive',24,30,6,1,banner)
def fire(im,d,f,v):
    p=ink('rbb4129 oee6a2c yffb436 lffdc69 wfff6b7')
    stamp(im,p,4,2,['....y ...y. ...o. ..oy.r ..yyo. .oylyo .ylwlo .olwwy ..yyyo',
    '..o ..y ...yo ..oyy ..yyo. .yllyy .ylwly .olwwo ..yyy',
    '....r ..y ...o ...yo .oyyyo .oylyy. .ylwlyo .olwwy ..oyy',
    '...y ...o ..yo ..y.y ..yyo. .oylyy .ylwly .olwwy ..oyo'][f])
sheet('ruins/flame',16,14,4,1,fire)
a=new(58,50)
for y in range(50):
    for x in range(58):
        a.putpixel((x,y),(255,144,38,int(132*max(0,1-math.hypot((x-29)/29,(y-25)/25))**2)))
save(a,'effects/halo')
def rock(im,d,f,v):
    r=random.Random(v+2)
    for i in range(1+v%3):
        x=18+r.randint(-7,6);y=22+r.randint(-3,1);w=r.randint(6,10);h=r.randint(5,10)
        d.polygon([(x-w,y-2),(x-w+2,y-h),(x+1,y-h-3),(x+w-1,y-h),(x+w,y-2),(x+1,y+1)],colors[2])
        d.polygon([(x-w,y-2),(x-w+2,y-h),(x+1,y-h-3),(x+3,y-h+2),(x,y)],colors[4])
        d.polygon([(x-w+1,y-h+2),(x-3,y-h-3),(x+2,y-h-3),(x+w-2,y-h),(x+2,y-h+3),(x-3,y-h+1)],colors[6])
        for j in range(3):
            stamp(im,ivy,x+r.randint(-5,1),y-h+r.randint(-3,1),r.choice(['.YH MMHG .GM','H. MM','YH HMG .GG']))
sheet('world/schist',40,28,1,6,rock)
