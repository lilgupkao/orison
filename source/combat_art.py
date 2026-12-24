from PIL import Image,ImageDraw
from pathlib import Path
import math
folder=Path(__file__).resolve().parents[1]/'art'/'combat'
def sheet(file,w,h,cols,rows,draw):
    a=Image.new('RGBA',(w*cols,h*rows))
    for j in range(rows):
        for i in range(cols):
            pic=Image.new('RGBA',(w,h))
            draw(pic,ImageDraw.Draw(pic),i,j)
            a.paste(pic,(w*i,h*j))
    a.save(folder/(file+'.png'))
colors=dict(zip('knbtahwegrlso',('#25232b','#373946','#535667','#78828a','#a9b6ad','#dadcc9','#fff5d6','#fa5831','#c03620','#ff903b','#ffe695','#986343','#704337')))
def put(d,x,y,rows):
    for j,line in enumerate(rows.split()):
        for i,c in enumerate(line):
            if c!='.':d.point((x+i,y+j),colors[c])
def bot(im,d,f,v):
    # Articulated, splayed legs. Each row holds one whole animation.
    swing=[0,1,2,1,0,-1,-2,-1][f] if v==1 else 0
    tilt= [0,0,0,0,1,1,1,1][f] if v==0 else [0,1,1,0,0,1,1,0][f] if v==1 else [0,-1,-2,-2,2,2,1,0][f] if v==2 else [0,1,2,4,6,7,7,7][f]
    x=22+([0,1,2,1,-4,-3,-1,0][f] if v==2 else 0)
    y=30+tilt
    for i in [1,3,2,0]:
        s=swing*(1 if i in (0,3) else -1)
        k=[-12,-7,7,12][i]+x
        m=[0,-3,0,-3][i]
        up=abs(min(0,s))
        dx=[-3,-2,3,3][i]-s
        d.line([(x,y-13),(k,y-9),(k+dx,28+m-up)],colors['k'],2)
        put(d,k+dx-1,28+m-up,'nbb kkk')
        if i%2:
            put(d,k-2,y-12,'bbb. tnnb nnnn .kk. .bb.')
        else:
            put(d,k-2,y-12,'whh. whha hhat aatb .bb. .kk.')
    put(d,x-10,y-16,'..tttttttttttttttt. .bbnnnnnnnnnnnnnnnb nnnnbbbbbbbnnnnnnnn .nnnkknnkkknnkknnn ..kkkkggrgkkkkkk ...knnkeeknnnkk')
    put(d,x-10,y-24,'''........wwwwwwwaa....
......wwhhhhhhhaaa...
.....whhhhhhhhhaaat..
....whhhhhhhhhaaattt.
...whhhhhhhhhaaaatttb
..whhhhhhhhhaaaattttb
.whhhhhhhhhaaaatttbbn
whhhhhhhhaaaaatttbbnn
hhhhhhhhaaaaatttbbnnk
aaaaaaatttttttbbnnkk.
ttttttbbbbbbbbnnkk...
nnnnnnnnkkkkkkkk.....''')
    put(d,x+4,y-21,'abbba aaaat tbbbt ttttt')
    put(d,x-13,y-16,'..hhhhaaa .whhhhaaat whhhhaaatt hhhaaattbb ttttbbnnnn nnnnnnnnkk .knnnnnkk. ..kkkkkk..')
    put(d,x-12,y-11,('..eeell .relllr' if v==2 or f in (2,3) else '..ggggg .reelle') if v!=3 else '...ggg')
    put(d,x+9,y-24,'....r ...kn ...kb ..nnb nbbnb nbbnb nbnbb nknnk .kkk')
    if v==3 and f>=4:put(d,x-5,15,'....b ..t...b ...b.. ..n..n')
    if v==2 and f in (3,4,5):put(d,x-8,y-18,'e.. .r. ..w')
sheet('fotia',44,34,8,4,bot)
def traveler(im,d,f,v):
    base=Image.open(folder.parent/'traveler'/'wanderer.png')
    swing=[0,1,2,1,0,-1,-1,0][f]
    x=9+([0,-1,-2,2,3,2,1,0][f] if v in (1,3) else 0)
    y=8+int(f in (4,5,6))
    pose=base.crop((24*(4+f if v==4 else 0),48,24*(5+f if v==4 else 1),72))
    im.alpha_composite(pose,(x,y))
    if v==4:return
    if v in (1,3): # blade swing
        positions=[(7,-9),(3,-14),(0,-14),(7,-12),(13,-5),(13,-2),(11,-2),(9,-5)]
    else:positions=[(9,-6)]*8
    a,b=positions[f]
    a+=x+12;b+=y+15
    if v>=2:
        d.line((x+8,y+20,a+3,b-2),'#754836',2)
        put(d,a+1,b-4,'...w ..wh .wha ahat .b.')
    else:
        d.line((x+15,y+17,a,b),'#633628',2)
        put(d,a-2,b-2,'.tt.. aahhw .ahhh ..tah ...ta')
    put(d,x+16,y+12,'llr rso kk')
sheet('duel',48,34,8,5,traveler)
def fx(im,d,f,v):
    if v==0:
        patterns=['...ww .wwll wwll. w...', '..wwwww .wwll... wwll.... wl... w....','.....www ...wwwll ..wwll.. .wwl.... wwl..... wl...... w.......','.......ll ....wwl ...wwl ..wwl .wwl wwl wl w','.....l ...wl ..wl .wl wl w','..w .w w']
        put(d,16-f,8+f*2,patterns[f])
    elif v==1:
        for i in range(6):
            x,y=[(-8,1),(-6,-5),(0,-8),(8,-4),(6,3),(-1,6)][i]
            put(d,17+x*f//3,16+y*f//3,['ww ww','ll ww','rll rr','re r','r','g'][f])
    elif v==2:
        put(d,13,14-f*2,'..wh ..wh wwwwww hhhhhh ..wh ..wh')
    elif v==3:
        put(d,12,8-f,'....ww ..wwhhww wwhhaahhww whhaaaahhw whaaaaaahw .whaaaahw. .whaaaahw. ..whaahw.. ...whhw... ....ww....')
    else:
        for i in range(3):
            put(d,5+i*10,16-f*2+(i%2)*3,['.e. re. rgr','..l .r. eel rel rr','..w .ll .el. rler reer','..l .re rell .ler errr','..e .r. rr. e..','..e ..r'][f])
sheet('impact',36,36,6,5,fx)
def diamond(im,d,f,v):
    coords=[(0,8),(16,0),(32,8),(16,16),(0,8)]
    base,edge=[('#27252232','#fffde695'),('#ffffdc4a','#ffffecff'),('#e450214a','#ff9464ed'),('#fffbe6ae','#fffdeaff'),('#faf5dc20','#fffdeaff'),('#fa4619a0','#ffcd87ff'),('#16151a78','#ffffff88')][f]
    d.polygon(coords,base)
    if f==2:
        for i in range(-8,12,4):
            for j in range(16):
                x=i+j
                if abs(x-9)+2*abs(j-8)<13:d.point((x+7,j),'#ff926088')
    d.line(coords,edge)
    if f in (3,4,5):d.line([(2,8),(16,1),(30,8),(16,15),(2,8)],edge)
sheet('tile',33,17,7,1,diamond)
def icons(im,d,f,v):
    p='#211f1d' if v==0 else '#fffbed'
    def poly(*a):d.polygon(a,p)
    def line(*a):d.line(a,p,2)
    if f==0:
        for i in range(4):
            poly((8,0),(4,5),(11,5));d.rectangle((7,5,8,7),p)
            im.paste(im.transpose(Image.Transpose.ROTATE_90))
    if f==1:
        poly((3,11),(11,1),(15,0),(14,4),(5,13));line((2,7),(8,13));line((1,15),(5,11))
    if f==2:
        poly((1,3),(8,0),(14,3),(14,8),(12,12),(8,15),(3,12),(1,8))
        d.polygon([(8,3),(12,4),(12,8),(8,12)],(0,0,0,0))
    if f==3:
        d.rectangle((5,1,10,5),p);poly((5,5),(10,5),(14,9),(13,13),(11,15),(4,15),(2,13),(1,9))
        d.rectangle((4,9,6,11),(0,0,0,0))
    if f==4:
        poly((8,0),(10,5),(16,7),(10,10),(8,16),(5,10),(0,7),(5,5))
        d.polygon([(8,5),(10,7),(8,10),(5,7)],(0,0,0,0))
    if f==5:
        line((7,1),(1,1),(1,14),(7,14));line((5,7),(14,7));poly((10,2),(16,7),(10,12))
sheet('commands',16,16,6,2,icons)

