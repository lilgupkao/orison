from paint import *
grass=[
'585e44 737c4d 979957 b4ad64 d5bf73','626347 888252 ad9b5e c9ad6c e2c488','505d46 687649 879452 a8a959 cdc971','6c6945 91824e b3a062 d6bc72 e5cf90','415244 596c50 788451 929751 a8ae66','746747 97834e b39b5f c5aa75 d8bf8b']
# Six wind cels per stem, shared roots
blades=['..l ..l ..h ..h ..m ..d','...l ...h ..h ..h ..m ..d','.....l ....h ...h ...h ..m ..d','......l ....hh ...h ..m ..d','....l ...h ...h ..h ..m ..d','.l .h ..h ..h ..m ..d']
def tuft(im,d,f,v):
    r=random.Random(v+21)
    colors=pal(grass[v%6])
    for i in range(15 if v<6 else 6):
        x=r.randint(4,25);y=12+r.randint(-2,1)-int(abs(x-14)/6)
        j=r.choice([1,2,2])
        b=blades[(f+r.choice([0,0,0,1,-1]))%6].split()[r.randint(0,3):]
        stamp(im,dict(zip('dmhl',[colors[j],colors[j],colors[j+1],colors[j+1]])),x-2,y-len(b),' '.join(b))
sheet('plants/sedge',32,14,6,12,tuft)
def herb(im,d,f,v):
    r=random.Random(v*45)
    hue=v%5
    p=ink('k3d503e d51613f m5b693e h788040 l9a964d')
    p.update(zip('abc',pal(['a08a40 d0af35 e0bf40','bdb089 e4dcb2 fff3d0','863f32 b34d28 e67638','72414b a36769 de9891','503841 705061 99706c'][hue])))
    for i in range(6):
        x=r.randint(3,20);y=r.randint(16,20)
        stamp(im,p,x-2,y-5,r.choice(['h...m hh.dm .hddm .ddm ..k','....l ...hh kk.mm kddm .dd','..m h.h.d .dmdd ..mk ..k','m...l mm.lh .mmh ..d']))
    for i in range([4,3,4,3,3][hue] if v<5 else 2):
        x=r.randint(5,19);y=r.randint(15,20);h=r.randint(5,11 if hue!=4 else 15)
        j=(f+r.choice([0,0,0,1]))%6
        w=[0,1,2,3,1,0][j]
        d.line([(x,y),(x,y-h//3),(x+w,y-h)],p['m' if hue!=4 else 'a'])
        stamp(im,p,x-1,y-5,r.choice(['l..h .hmm .dm.','...h m.hh .dm']))
        fl=r.choice([' .cc. cbbb. cbb. .aa','..bb cbbb .bba .a.','ccb bbb .a.',' .cb. cbbb .bb. .a.']) if hue!=4 else '.b .a .a a'
        stamp(im,p,x+w-1,y-h-2,fl)
sheet('plants/bloom',28,22,6,10,herb)
def tree(im,d,f,v):
    r=random.Random(936+v)
    def line(pts,c,w=1):d.line(pts,C(c),w)
    def poly(pts,c):d.polygon(pts,C(c))
    birch=v<3
    drift=[0,0,1,2,1,0][f]
    cols=pal(['3f5143 526043 6c773e 8a9140 aba944 c8b44d e4c962','495645 606c43 808640 a09d48 c4ae4c dabc5a eed27a','374e43 4a6046 627440 818b41 9da34d b8b653 d2c966','334940 415743 516b46 687f44 859346 a4a74e c0bb5c','3f5041 56623f 767738 94903b b79b3d d4ad4b e6c367'][v])
    cols=pal(['515641 62643f 797842 999044 a79d50 b7a659 c8ba72','56583e 646840 838149 94934c a9a252 b9ae64 c4b975','49513c 555e40 6a7147 848749 99964b aca354 bab460','414c3d 505d40 616e48 76824f 8b9053 9f9b5a aeaa67','514f3b 65603c 867440 9e8441 b29644 bc9d4a c4ac63'][v])
    a=68;Y=137
    # broken roots and vertical bark
    for dx in [-12,-7,6,11]:
        poly([(a+dx,Y+r.randint(-2,1)),(a,Y-12),(a+3,Y-2)],'45413c')
    def trunk(x,y,h,lean,w):
        pts=[]
        for j in range(h):
            k=x+round(lean*j/h+1.6*sin(j/20))
            W=max(1,round(w*(1-j/h*.84)))+(max(0,6-j)//2)
            pts.append((k,y-j))
            for u in range(-W,W+1):
                shade=(['e6dbb5','c1bca4','8c8980','625d60'] if birch else ['907453','695644','54483e','393635'])[min(3,int((u+W)/(2*W+.5)*4))]
                if j<4:shade='504641'
                im.putpixel((k+u,y-j),C(shade))
            if j%r.randint(9,13)==0 and j>2:
                edge=r.choice([-1,1])
                line([(k+W*edge,y-j),(k+(W-r.randint(1,W+1))*edge,y-j)],'3b3740')
                im.putpixel((k+W*edge,y-j+1),C('4a4141'))
        return pts
    lean=[-8,4,-3,5,-6][v]
    height=[94,86,96,80,84][v]
    pts=trunk(a,Y,height,lean,3 if birch else 7)
    centers=[]
    for i in range(9):
        j=int(height*(.25+i*.08))+r.randint(-3,4)
        x,y=pts[j];side=(-1 if (i+v)%2 else 1)
        ln=r.randint(12,29) if birch else r.randint(32,44)
        end=(x+side*ln+drift,y-r.randint(19,32))
        mid=(x+side*ln//2,y-r.randint(6,13))
        line([(x,y),mid,end],'463f3d',2 if birch else 4)
        line([(x,y-2),(mid[0],mid[1]-1),end],'afa88c' if birch else '786044')
        line([mid,(mid[0]+side*3,mid[1]-15),(end[0],end[1]-5)],'4e443c')
        if i>=2 or not birch:centers.append((end[0]-drift,end[1]))
    centers.extend([(a+lean,Y-height-6),(a+lean-8,Y-height+9),(a,Y-height+28)])
    if not birch:centers.extend([(65,58),(49,38),(90,35),(65,26)])
    centers.sort(key=lambda p:-p[1])
    for cx,cy in centers:
        rad=15 if birch else 21
        for cl in range(6):
            x=max(21,min(118,cx+r.randint(-rad,rad))); y=max(17,cy+r.randint(-7,8)-cl)
            tx=x+[0,0,1,2,1,0][(f+r.choice([0,0,0,1]))%6]
            sz=r.randint(7,13 if birch else 18)
            j=min(4,max(0,cl//3+int((62-cy)/30)+r.randint(-1,1)))
            for k in range(2):
                s=sz-2*k
                px=tx-k*2;py=y-k*3
                if True:
                    poly([(px-s,py),(px-s//2,py-s//3),(px+s//2,py-s//4),(px+s,py+1),(px+2,py+s//3),(px-s//2,py+s//4)],cols[j+k])
                for _ in range(3):
                    ox=r.randint(-s,s);oy=r.randint(-s//3,1+s//3)
                    stamp(im,{'o':cols[j+k],'u':cols[min(6,j+k+r.choice([0,0,1]))]},px+ox,py+oy,r.choice(['..oo uoooo .oooo .oo','..uu .uoo ooo. oo..','ouo oo','..u .ouo oo. o','uu .o','o. .u','uoo oo. o..']))
            if cl==0:
                for z in range(4):
                    xx=tx+sz-2+int(drift*z/6)
                    stamp(im,{'o':cols[j+1],'u':cols[j+2]},xx,y+z*2,r.choice(['u.o .o. .o','o. .o','u. oo .o','..u oo']))
sheet('plants/trees',144,144,6,5,tree)
def shade(im,d,f,v):
    r=random.Random(v)
    for i in range(55):
        x=r.randint(17,94);y=r.randint(9,28)
        a=r.randint(6,15)
        d.ellipse((x-a,y-a//2,x+a,y+a//2),(34,36,55,45))
    d.polygon([(0,4),(6,0),(62,13),(58,19)],(34,36,55,45))
sheet('plants/shade',112,40,1,3,shade)
