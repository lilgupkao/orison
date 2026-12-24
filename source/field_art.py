from PIL import Image, ImageDraw
from pathlib import Path
import wave,math,random,struct
base=Path(__file__).resolve().parents[1]
def sheet(path,w,h,n,m,fn):
    out=Image.new('RGBA',(w*n,h*m))
    for j in range(m):
        for i in range(n):
            im=Image.new('RGBA',(w,h));fn(im,ImageDraw.Draw(im),i,j)
            out.paste(im,(i*w,j*h))
    out.save(base/'art'/(path+'.png'))
p=dict(zip('knbtahewlfsg',('#252632','#383749','#535869','#808891','#a6b8b8','#d5ddd0','#fcf9e1','#69e9ec','#dcffff','#cb8134','#82614a','#758453')))
def put(d,x,y,st):
    for j,row in enumerate(st.split()):
        for i,c in enumerate(row):
            if c!='.':d.point((x+i,y+j),p[c])
def vesper(im,d,i,j):
    y=[0,0,-1,-1,-1,0,0,0][i] if not j else [0,-1,-2,-2,0,1,1,0][i] if j<3 else 10
    if j<3:
        put(d,9,17+y,'ban......bt aa.......ab .b.......b. .e.......e.')
        put(d,18,9+y,'....nnnttth ...naahhww ...ntaaah. ..bttbbb. .kkbb... .ee..')
        put(d,12,19+y,'neeen .lel. ..e..' if i%2 else 'neeen .ele. .eee. ..e..')
    put(d,7,6+y,""".........t.
........aan
.....whhhan
....whhhaab
...whhhhaab
..whhhhhaab
.whhhhhaatn
.whhhhaatbn
.aaaattbbnn
.bbbbbnnnnn
..knkknnkn
...kaaaab
...nbbbbn""")
    put(d,15,2+y,'....h ....a ...ha ..ha. ..at. .at. .t.. tt..')
    put(d,14,12+y,'..aa .aaa aatn abkn nbkn nnk. kn..')
    put(d,5,13+y,'..wwwttttt .aahhaabbb .nbbbnnnnn kkkkeekkkk .nnnnnnnn')
    put(d,4,15+y, 'eelllllee' if j in (1,2) else '...ee')
    if j==1:put(d,2,14+y,['e','e. .e','e.l .e.','..l el. ..l'][i%4])
    if j==2:put(d,0,13+y,'...l ..le .elle llllee ..le ...l')
sheet('combat/vesper',30,28,8,4,vesper)
def laser(im,d,i,j):
    if j==0:
        k=3 if i in (1,2,3) else 2
        d.ellipse((4-k,4-k,4+k,4+k),'#47d9ee88');d.rectangle((3,3,5,5),'#e2ffff')
    else:put(d,2,2,['e.. ..l','..e ll. .el','el .ll','e.. ..e'][i%4])
sheet('combat/bolt',9,9,6,2,laser)
def lock(im,d,i,j):
    d.line([(0,8),(16,0),(32,8),(16,16),(0,8)],'#b0ffff',2)
    d.ellipse((8,4,24,12),outline='#7cfaff')
    for x in [4,24]:d.line((x,8,x+4,8),'#ecffff')
sheet('combat/lock',33,17,1,1,lock)
hero=Image.open(base/'art/traveler/wanderer.png')
def cut(im,d,i,j):
    a=hero.crop((0,48,24,72))
    dy=[0,0,1,2,2,2,1,0][i]
    im.alpha_composite(a.crop((0,0,24,17)),(0,dy))
    im.alpha_composite(a.crop((0,17,24,24)),(0,17))
    put(d,14,8+dy,'fff ffs .ss')
    x,y=[(16,5),(14,3),(17,4),(19,8),(19,13),(18,16),(17,12),(16,7)][i]
    d.line((16,13+dy,x,y),'#503526',2)
    put(d,x-1,y-1,'..w .wa wt')
    if i in (3,4):put(d,20,5+i,'w. .w .w ..h ..a')
sheet('field/cut',24,24,8,1,cut)
tones=['#e9bb35','#fff4d5','#db6235','#cc889a','#936974','#e2a9b0']
def petals(im,d,i,j):
    for k,(x,y) in enumerate([(-7,-8),(3,-10),(9,-6),(-3,-5),(6,-3),(-10,-2),(0,-9)]):
        a=20+round(x*(i+1)/5);b=20+round(y*(i+1)/3+i*i*.51)
        if b<36:d.line((a,b,a+int(i<6),b+(k+i)%2),tones[j] if k%3 else '#91a452',1 if i>4 else 2)
sheet('field/petals',40,40,8,6,petals)
kit=Image.open(base/'art/combat/kit.png')
def item(im,d,i,j):
    if i<6:
        d.line((8,14,9,5),'#88975d',2)
        put(d,3,8,'gg...g..gg .gg..g.gg. ..gggggg.. ....gg.')
        for x,y in [(5,6),(10,3),(12,7)]:
            d.rectangle((x-1,y-2,x+1,y+1),tones[i]);d.rectangle((x-2,y-1,x+2,y),tones[i]);d.point((x-1,y-1),'#ffffdb')
    elif i>=12:put(d,2,1,'....wwh ...whhha ..whaaatb .whattbbbn .hattbbbnk .ttbeebnnk .bneleenkk ..bneennk ...bnknk ....nkk')
    else:
        f=[4,5,0,2,6,6][i-6]
        im.alpha_composite(kit.crop((16*f,16,16*f+16,32)))
        if i==10:d.rectangle((7,5,8,13),'#dba04a')
sheet('field/items',16,16,13,1,item)
def sound(name,freq,sec,slide,noise=0):
    r=random.Random(73)
    with wave.open(str(base/'audio'/(name+'.wav')),'wb') as a:
        a.setparams((1,2,22050,0,'NONE',''))
        for i in range(round(sec*22050)):
            t=i/22050;v=t/sec
            f=math.tau*(freq*t+slide*t*v*.5)
            sample=math.sin(f)*.6+math.sin(f*1.5)*.26+noise*r.uniform(-1,1)
            a.writeframesraw(struct.pack('<h',int(11400*sample*min(1,t*140)*(1-v)**2)))
for args in [('open',510,.21,240),('cut',240,.22,-140,.95),('pickup',750,.38,510),('alert',210,.86,-160,.14),('laser',1250,.46,-1220,.18),('strike',172,.28,-134,.86),('win',490,.7,490),('guard',260,.35,60,.2)]:sound(*args)

