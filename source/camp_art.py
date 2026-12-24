"""Native pixel layouts for salvage, modular allies and field stories."""
from PIL import Image,ImageDraw
from pathlib import Path
import math, sys
art=Path(__file__).resolve().parents[1]/'art'/'camp'
art.mkdir(exist_ok=True)
pal=dict(zip('kndsghwrcatyobvluq','201f29 333141 49515b 778583 a4ada0 d9d6b9 fff1c9 9b4737 dc6437 f6aa48 53acaa 9ef6de 624537 8b6447 af885d 455943 73824f 9fb767'.split()))
def put(x,y,data):
    for j,row in enumerate(data.split()):
        for i,c in enumerate(row):
            if c!='.':d.point((x+i,y+j),'#'+pal[c])
def sheet(name,w,h,rows,cols,draw):
    global d
    if "--school" in sys.argv and name not in ("teacher", "echo"):return
    canvas=Image.new('RGBA',(cols*w,rows*h))
    for row in range(rows):
        for f in range(cols):
            im=Image.new('RGBA',(w,h));d=ImageDraw.Draw(im)
            draw(row,f);canvas.paste(im,(w*f,h*row))
    canvas.save(art/(name+'.png'))
def drives(i,f):
    z=[0,1,0,-1,0,0,1,0][f]
    put(11,13,'..ndddnn. .nnsdsdnn .kddgddnk .nknnnkkn ..nddddn.')
    if i==0:
        put(9+z,16,'..ksnn .nskk. ndk... dk.... n..... k..... k.....')
        put(15-z,16,'kd..kd. .kk..nk ..n...d .dk..nk .k...k. .n...k. .k...k.')
        put(9,15,'..sssddnndsk .dgddnknssdn kshnkk.knhnk .nk.....kk..')
    elif i==1:
        put(7,17,'..kdddddddddddk. .nssssssssssssnk knknnnknnnknnnnk ksdnndsndndsnndk knnkkknkkknkkknk .kkkkkkkkkkkkkk.')
        for x in range(9+f%2,21,3):put(x,21,'s')
    else:
        put(10,16,'.ndddddddnn. nttdnnnnttdk kyyyyyyyyyyk .kkkkkkkkkk.')
        for x in [11,18]:put(x,20,'tyt .t.' if f%2 else 'tt .')
def chassis(i,f):
    z=[0,0,-1,-1,0,1,0,0][f]
    if i==0:
        put(7,7+z,"""
        ......hhhhh..
        ....hwwwwhhgg.
        ...whhhhggggsn.
        ..ghggggsssdkdn
        .kknnkkssddkngk
        knyttkkkddnknsk
        ktyytnkggssdkkn
        .kkknnshggsddn.
        ...dghhggssndk.
        .....nnnnnnk...
        """)
        put(18,4+z,'..y ..n .n. n..')
    else:
        put(6,6+z,"""
        .....vvvbbbbbb...
        ..aaaccbssddnnn..
        .vcccrrccrrroon..
        .crroobnnnnnsdnk.
        ..kkkkkkkdvvonknk
        knyyytknksvbokgdk
        kttttknnndrrnndnk
        .kkkkngggdkrrokk.
        .nsdksdnnnkrrok..
        ..kknnnndnknnk...
        """)
        put(19,4+z,'nd.nk dk.dk nk.nk')
def module(i,f):
    z=[0,0,-1,-1,0,1,0,0][f];r=1 if f==5 else 0
    if i==0:
        put(3+r,6+z,'........ggggg.. .nnnsddhhhhggsn ttkddnngggssddk yyndknnnnnnnnk. .........knk...')
        if f==5:put(0,6+z,'..t. .tyy yyyy .tyt ..t.')
    if i==1:
        put(4-3*r,9+z,'.............sgsk .............nadn ...........ndnnk. ..........dnk..... ...wgggggnnk..... .whhhsssnnk...... ggs..............')
    if i==2:
        put(9,2+z,'..t....t. .gn...ng. .ty...yt. ..tt.tt.. ...sds... ..ndssn.. ..kkkkk..')
        if f==5:put(6,1,'y..y...y...y .y........y')
    if i==3:
        put(12,3+z,'..tttttt. .tyyhhytk .tyhhhhtk .tyyhhytk .ttttttnk ..nnnnnk.')
        put(19,10+z,'hggk gtgn gggn nnnk')
for n,fn,rows in [('drives',drives,3),('chassis',chassis,2),('modules',module,4)]:sheet(n,32,28,rows,8,fn)
items=[
'..sshhhsg. .ghgggsssn hgsnnkksdk gsnkttkndk hsnkyyknsk .gsdkkndnk ..nsssdnk. ...nnnk...',
'......hgg .....hggs .....ggsn ....shdn. ...hgn... ..hgk.... .gsk..... vhg...... bgn......',
'..gg....gg .nsssssssn .ghyytyydk .gttttttdk .gnnnnnndk .ghyytyydk .gttttttdk .nssssssnk ..dd....dd',
'..v.v.v.v. .ssssssssd. vsngggggndv .sdgtttgnd. vsdgtytgndv .sdgtttgnd. vsngggggndv .dsssssssn. ..v.v.v.v.',
'....ghhsgg. ..ghhggsssk ghhhggsnssk gggssknsssd gsssn.ssssd .sssn..dsd. ..sdd..dn.. ...dn..k...',
'...ghhgg.. ..ghsssgsk .hgsnkngsk .ggdnkksdd .nddnndgnk gn....sgk. s......sk. d......dk. n......nk. k......k..',
'.......sgg. ......gghsk .....sgssdk ...hhssdnk. ..hhssdnk.. .ttndnk.... tyytnk..... tyyyk...... .tt........',
'........hw. .......hhs. ......hgs.. .....hgs... ....hgs.... ...hsd..... ..snd...... .hgn....... gdn........',
'...tt.tt... ..yy...yt.. .yt.....yt. .yt.....yt. .gt.....tg. ..stt.tts.. ...sssss... ...dsssd... ..hnnnnnh..',
'.........wh ..t.....hhs ...t...ghs. ......ght.. .....gt.... ....gt..... ...vt...t.. ..vk.....t. .bk........ bk.........',
'..ghhggr... .hggggrrr.. shggggcrrk. .gssgvrrrk. ...sdvkkk.. ....vn..... ...vn...... ..vn....... .vn........ bn.........']
sheet('parts',16,16,1,len(items),lambda i,f:put(2,3,items[f]))
sheet('spark',8,8,2,4,lambda i,f:put(1+f%2,2,['.tt.. tyyyt .tt..','.gg.. ghwhg .gg..'][i]))
def polygon(c,*p):d.polygon(p,'#'+pal[c])
def line(c,*p,w=1):d.line(p,'#'+pal[c],w)
def oval(c,x,y,a,b):d.ellipse((x-a,y-b,x+a,y+b),'#'+pal[c])
def crate(x,y):
    put(x,y,'...vvv.. .vvhhvvb vvvvbboo hvbbbooo vbbbbooo vbbbbooo bbbboo.. ..bo....')
def fire(x,y,f):
    oval('n',x,y,10,3)
    for a in range(-8,10,3):oval('s' if a%2 else 'd',x+a,y+2-a*a//20,2,1)
    line('o',(x-6,y-4),(x+6,y),w=2);line('b',(x-6,y),(x+6,y-4),w=2)
    put(x-4,y-10-f%3,'....a... ....c... ..c.ca.. ..acca.c .caaacc. .cahhac. .awwhha. .cahhaa. ..accc..')
    put(x-2+f%3,y-14-f%4,'a.... ....h')
def tent(i,f):
    d.ellipse((6,42,87,62),(35,23,32,100))
    a,b,c=[('v','b','o'),('g','s','d'),('u','l','o')][i%3]
    polygon(c,(7,47),(30,13),(48,55),(27,60))
    polygon(a,(30,13),(62,6),(84,42),(48,55))
    polygon(b,(48,55),(38,32),(66,23),(84,42))
    polygon(b,(8,47),(30,13),(27,59))
    polygon('k',(17,49),(29,23),(41,53),(28,57))
    polygon('o',(20,50),(29,33),(37,53),(29,55))
    for x,y in [(30,13),(46,10),(62,6)]:
        line(c,(x,y),(x+19,y+40),(x+26,y+47))
        line('h',(x,y),(x+9,y+18))
    for x,y in [(36,19),(52,22),(64,32),(55,42)]:
        line(b,(x,y),(x+4,y-1))
        line(c,(x,y+1),(x+2,y+1))
    polygon(c,(56,16),(64,14),(68,20),(59,22))
    line(a,(57,17),(62,16));line('v',(61,20),(66,19))
    line('o',(4,53),(30,12),(61,5),(87,46))
    line('h',(31,14),(62,7))
    put(28,4,'dccc.. dccrrr dc..rr d..... d..... d..... d..... d..... d.....')
    put(14,36,'..n.. .nnn. .hwh. .hah. .nnn.')
    crate(44,51);crate(52,48)
    line(c,(46,51),(80,40),w=2)
    put(67,40,'..oooboo. .ovvvvbb. .bvghvvbo ovvhvvvbb bbbbbbbbo ovvbvvbbo bbbbbbbbo oovbboboo ooobboooo')
    put(39,31,'...kn.. ...dn.. .kdddkk .nhwhnk .nhahnk .kdddnk')
    for j in range(3):
        line('o',(34+j*2,62),(39+j*2,60),w=2)
        put(34+j*2,62,'v')
    put(22,44,'....a. ...rc. .crac. rraaa. aaaaaa')
    if i>=3:
        line('d',(70,39),(70,5),(75,1),w=2)
        line('g',(62,12),(78,7))
        put(63,32,'...sssss.. .ssggghgdd ggnnnnnndd ssntyyyndk ssnttttndk ssnnnnnndk ddsssssddk')
        crate(68,42);crate(73,45)
    fire(24,62,f)
sheet('camp',96,72,6,8,tent)
def scenes(i,f):
    d.ellipse((9,39,63,49),(33,26,32,102))
    if i==0: # schoolhouse with a working instructor
        for x in [13,39]:
            line('o',(x,19),(x,38),w=2)
            line('b',(x-3,38),(x+3,37))
        polygon('b',(10,8),(43,15),(43,32),(10,25))
        polygon('l',(12,10),(41,16),(41,30),(12,24))
        for x in range(14,34,4):line('h',(x,13+x//5),(x,18+x//5))
        line('g',(14,20),(28,18));put(32,22,'..g.. .g.g. g...g .g.g. ..g..')
        line('v',(10,25),(43,32),w=2)
        put(22,26,'hhhh')
        for x,y in [(19,31),(32,37),(14,41),(27,47)]:
            line('o',(x-4,y),(x-4,y+5));line('o',(x+5,y),(x+5,y+4))
            line('b',(x-6,y+1),(x+1,y+4),w=2)
            polygon('v',(x-6,y),(x,y-3),(x+7,y),(x+1,y+3))
            put(x-2,y-1,'hhg. .hhg')
    if i==1: # gardener
        for x,y in [(16,38),(23,44),(32,42),(39,48),(19,49)]:
            line('b',(x,y),(x-2,y-8),(x+1,y-11));line('l',(x-1,y-4),(x-4,y-6))
            put(x,y-12,'rrr rc.')
        for a in [42,51]:line('d',(47,31),(a,36),(a-3,43),w=2)
        oval('d',46,26,9,8);oval('g',45,24,8,7);oval('h',43,22,6,4)
        put(35,23,'..kkkkk knyyttk kyyyytn .nnnn..')
        line('s',(49,30),(43,34),(33,31),w=2)
        put(26,28,'....sggg .g..sdgd .sggdddd ...sgsgd ....dssd')
        for a in range(3):put(26-a,31+(f+a*2)%7,'t')
    if i==2: # last train
        for j in [0,8]:
            line('b',(9,37+j),(54,28+j),w=4)
            for x in [13,48]:line('o',(x,36+j),(x,44+j),w=2)
        put(23,24,'..ghhg. .hghhg. .nknkh. ..ggg.. ...g... .ggsgg. ...g.g. .ggsgg. ...g.g. ...g... ...ghgg .....gg .....s. .....g. .....g.')
        put(37,21,'..ssgggs.. .ggghhggs. .dttyyndk. .ddnnnndk. ..nddndk.. .gvvvvvdn. snrrccrnnk .nbbbbndk. .dsssssdk. .nnddddnk. ...d..d... ...k..k...')
        line('s',(39,29),(31,33))
    if i==3: # pinned photographs
        for x in [16,52]:line('b',(x,14),(x,44),w=2)
        line('n',(16,17),(32,23),(52,16))
        for x,y in [(18,19),(27,22),(39,20),(46,18)]:
            put(x,y+f%2,'hhhhh hggsh hsddh hdgdh hdddh hhhhh')
        crate(27,37);crate(34,40);put(36,36,'hhhhh hgssh hsssh hhhhh')
    if i==4:
        line('d',(47,41),(47,12),(53,7),w=2)
        for x in [40,42,44]:line('s',(x,13),(x+9,17))
        put(24,27,'...sssssssss... .sggghhhhhgggn. sggnnnnnnnnnddk ggdtyyyyyttnddk gsndggggggdnddk gsnkkknnnnnnddk gdddddddddddddk snggnsssssnggnk dnggnsssssnggnk dnnnnnnnnnnnnnk')
        crate(20,36);crate(40,34)
        if f<4:put(30,30,'tttttt')
    if i==5:
        crate(43,39);crate(49,34)
        put(28,20,'.....vvv.. ...vvvvvb. .vvbbbbbbo ..okhsgkk. ...ooobn.. ..srcccsd. .sgssgnsgn .ddsbvdndn ndssbbddnk .ssdnkndsn .ssdnkdnsn ssndnknndsn ....n..n... ....n..n... ...kk..kk..')
        line('v',(24,25),(23,44));put(21,22,'vhhb .vb.')
sheet('echo',72,56,6,8,scenes)

# The teacher sorts separately from the desks. Pointer tip lands on the chalk marks.
def instructor(i,f):
    d.ellipse((14,22,30,25),(32,26,32,115))
    put(17,15,"""
        .nddkknddn.
        .ngskkngsn.
        ..dn..ndn..
        ..sk...sk..
        .nvk...nvk.
        ..dk...dk..
        ..nk...nk..
        .ndk..ndk..
        kkkn..kkk..
    """)
    put(16,9,"""
        ....knnk....
        ..vbbvggsn..
        .vhgssdggsd.
        .bntynngssdk
        ..ndnnddndsn
        ..bsghsg.ndn
        ..nssddn..vk
        ...nnnk...kk
    """)
    z=[0,0,0,-1,-1,-1,0,0][f]
    put(16,4+z,"""
        ...ghhhhg..
        ..hwwhhggs.
        .hggggsssvk
        .nkkkkkndak
        knttykkndok
        .kkkksgsdn.
        ..vgghssn..
    """)
    if f==6:put(18,8+z,'ddd')
    wrist=[12,12,11,11,11,12,13,13][f]
    line('n',(18,12),(16,14),(13,wrist),w=2)
    tip=[4,4,2,2,2,4,5,5][f]
    line('v',(2,tip),(14,wrist+1))
    line('h',(2,tip),(12,wrist-1))
    put(12,wrist-1,'gnn vdkk .nn')
sheet('teacher',36,28,1,8,instructor)