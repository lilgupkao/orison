"""Pixel layouts for the miniature field units, their tools and two patrols."""
from PIL import Image,ImageDraw
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'art'/'camp'
colors=dict(zip("knsdghwyrcoazbptv","1d1c29 363242 66646a 475358 929f98 d6d3b5 fff4ce 9cfaff 8c4134 d96639 653530 ffaf43 488888 a28760 695379 b8a6ca 535973".split()))
def stamp(x,y,p):
    for j,row in enumerate(p.split()):
        for i,c in enumerate(row):
            if c!='.': pen.point((x+i,y+j),'#'+colors[c])
def atlas(name,w,h,n,paint):
    global pen
    sheet=Image.new('RGBA',(8*w,n*h))
    for row in range(n):
        for frame in range(8):
            tile=Image.new("RGBA",(w,h))
            pen=ImageDraw.Draw(tile)
            paint(row,frame)
            sheet.paste(tile,(frame*w,row*h))
    sheet.save(out/(name+'.png'))
def small(i,f):
    z=[0,0,-1,-1,0,1,0,0][f]
    u=[0,1,0,-1,0,0,0,0][f]
    r=f==5
    if i==0:
        stamp(7,11,".sgggggsd. dnsnnnnskn kn......nk")
        stamp(6+u,13,".nk dk. k.. k..")
        stamp(10-u,13,"k...nk k....d k....n k....k")
    if i==1:
        stamp(6,12,"..gsssssdd.. .nnnnnnnnnk. ksgsdsgssdsk knknknknknkk .kkkkkkkkkk.")
        for a in range(7+f%2,16,3):stamp(a,15,"s")
    if i==2:stamp(7,12,".dsddddn. kzzyyyzzk .knnnnnk. .y.....y. .z.....z." if f%2 else ".dsddddn. kzzzzzzyk .knnnnnk. .z.....z.")
    if i==3:
        stamp(6,5+z,"....hhhhg.. ...whhhggs. ..hgggsddnk .kknnnssdgk kyyznnsssdk .zzksghgsnk ..kngsgsdk. ...nnnnnk..")
        stamp(13,2+z,"..y .n. n..")
    if i==4:stamp(5,4+z,"....bcccbb... ..acccrroosn. .crrooonnbbdk .knnnnnbdgokn kyyyzkndgnnkn .knnnnsgrronk .gsgssdnkbbk. ..nnnnnnnnk..")
    if i==5:stamp(3+r,4+z,".....ggghgg. .ndsshhhgssk yzdkknnnsdk. ......knn...")
    if i==6:stamp(3-2*r,7+z,".........dgk ........knk. .......nnk.. ..hhggnk.... .ggsss......")
    if i==7:stamp(8,1+z,".y....y. .sg..gs. .zy..yz. ..szzd.. ...nn...")
    if i==8:stamp(9,2+z,".zzzzzk zywhhyk zhhwhyk .zyyyyk .nnnnk.")
    if i==9:stamp(2+r,3+z,"........cn. ...nbb.cacn .nngggdrorn acnnrrnnnk. ....nnnk...")
    if i==10:stamp(4-2*r,5+z,".hhg....sg. hggsnndgddk gpttnknnnk. stppk...... .dnk.......")
def large(i,f):
    z=[0,0,-1,-1,0,1,0,0][f]
    if i==0:
        stamp(2+(f==5),4+z,"............rrr... ...........caaac.. .......sggbccrcck. ..ndssggggsrroock. acnndddksddnrorok. ackkrcrkkkknnnnk.. ............nkk...")
        if f==5:stamp(0,5,"..c. .aac wwaa .ac.")
    else:stamp(4-3*(f==5),6+z,"..hhgg........sgg.. .hgggss....nggsdsk. hgsptppndddgddnkn. ggppttpnnnnnnkk... sgppppnk.......... .sdnnnk........... ..kkk.............")
def enemy(i,f,volt):
    # Alternate weight-bearing feet and recoil poses, then folded wreck.
    z=[0,0,-1,-1,-1,0,0,0][f] if i==0 else [0,-1,0,1,0,-1,0,1][f]
    step=[0,1,2,1,0,-1,-2,-1][f] if i==1 else 0
    recoil=[0,1,1,-2,-3,-1,0,0][f] if i==2 else 0
    sink=0 if i!=3 else [0,1,3,5,8,11,13,15][f]
    if i==3 and f>=5:
        stamp(9,23,"......ssgggghs.... ...ssgdssdddnknnk. ..ndnnnkpppdnnk... .nnkdddnknnnkssnnn.. knksdkkknnknnnkkksdnknn. ..kk.......kkk......kk..")
        if not volt:stamp(14,25,"rcro..oork")
        return
    if volt:
        stamp(14+step,19,".gssdn .sdvnn ..knnk ...kd. ...dn. ..gs.. .sgk.. .nk... .nk... k..... k.....")
        stamp(23-step,19,".nssgg. .ndvgsk .nkdsk. .nkdn.. .kksk.. ..kggk. ...kdk. ....nk. ....nk. .....k. .....k.")
        stamp(10+recoil,4+z+sink,"""
        .......hgg......g.....
        ......ggsn.....dgk....
        .....gddn.....nggk....
        ....ggpn....ssgdhsk...
        ...ggpn...sggggndnk...
        ..ggsn..hhhhhgggsskn..
        .sggn..hhhhgggssddnnk.
        .psn..gggssddnnndggsk.
        .tn..kkknnnnnnknsgddk.
        ptn..ktyyypkknssgnnnk.
        .pn..knppnnngggssddkn.
        .sn...nkkggggssssdnk..
        .sdggsddnssnnnkkkkn...
        ..nnsdnk.nppnnnkddsk..
        .....nkk.sdppdnk.gdsk.
        ..........nknnk..kdsk.
        ..........nnnnn..kstn.
        ..................kpk.
        ..................kn..
        """)
        if i==2 and 2<=f<=5:stamp(7,10,"..t. .t.y y... .t.. ..y.")
    else:
        for x,u in [(10,step),(16,-step),(25,step),(30,-step)]:
            stamp(x+u,21,"...knn. ..sgsn. .sdnn.. .nk.... dk..... dk..... .k..... .k..... .k.....")
        stamp(7+recoil,7+z+sink,"""
        ..................s..sd...
        .................nng.nnk..
        ..............bbbbrndnnk..
        ..........bbaaccrrorrrnn..
        ........vcccccrrooobbbonk.
        ......bcccbbssssddddrroonk
        .....brrrsddnnnnbbgssronnk
        ....bonnknknnnnkrrcbsdrokk
        ....kkkknnnaacnnoorrnsdkk.
        ...snnnnkkkccrnnknnkknkn..
        ..ggdkkggknnnnkggsnknnnk..
        ..dskknsksgggdnsddnk.kk...
        .knkk.brrrcbrnknknk.......
        aacnkknrrrronknknnk.......
        aacokknnnnnknk............
        .kkk......................
        """.replace('v','b'))
        stamp(16,16+z+sink,"awaa" if f%4<2 else "acca")
        if i==2 and 2<=f<=5:stamp(1,18,"....c.. ..aacc. ccawwaa .caawa. ...c...")
atlas("pods",24,20,11,small)
atlas("extras",32,28,2,large)
# Kiln and the expedition enemies use atlas/Foundry.js.
atlas("warden",44,34,4,lambda i,f:enemy(i,f,True))
def effect(row,f):
    if row==0:
        stamp(2,1+f%2,"....a... ..r.c... ..c.ac.. .caaacc. .cawac.. .aahac.. ..acr..." if f%4<2 else "...c.... ...ac.c. .c.aacc. .ccaac.. .cawac.. .cahac.. ..crc...")
    if row==1:
        stamp(1,3,"..pptttt.. pt......tp p........p ..pppppp..")
        dx=[0,1,4,6,8,7,4,1][f]
        stamp(dx,1 if f<4 else 4,".h. hwh .h.")
    if row==2:
        stamp(2,1,"...hh... .hhwwhh. hgddddgh hgdggdgh .gsddsg. .hsggsh. ..hssh.. ...gg...")
atlas("status",12,10,3,effect)
