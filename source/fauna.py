from paint import *
bird=ink('k242433 n434050 b686071 t879593 hbac6b9 eeeecda wfffae0 rba4432 yeda749 aab8056')
def crane(im,d,f,v):
    def p(x,y,st):stamp(im,bird,24+x,34+y,st)
    def stroke(*pts,c='k'):d.line([(24+x,34+y) for x,y in pts],bird[c])
    if v==0:
        step=f%4
        h=[0,1,1,0,0,0,0,0][f]
        for l in [-1,1]:
            foot=l*2+([0,1,0,-1][step]*l if f<4 else 0)
            stroke((l-1,-10),(l*2-1,-5),(foot-1,-1),(foot+1,-1))
        neck=['.rrr. keewyaa kn... kn... kn... .kn.. .kn.. .kn.. .kn.. .kn..',
              '.rrr. keewyaa kn... kn... kn... kn... .kn.. .kn.. .kn.. .kn..',
              '..rrr. .keewyaa .kn... .kn... kn... kn... kn... kn... .kn.. .kn..',
              '...rrr. ..keewyaa ..kn.. .kn... .kn... kn.... kn.... kn.... .kn... .kn...',
              '....rrr. ..nkeewya .nnk....a .kn...... .kn...... kn...... kn......',
              '..kkkrrr .kneekky kn.....y kn......a kn......a',
              '.knnrrr knheekky kn.....y ......a ......a ......a',
              '..nkkrrr .kneekky .kn....y kn......a kn......a']
        p(3,[-22,-22,-21,-20,-17,-15,-12,-15][f],neck[f])
        p(-10,-14+h,'''.......weeeehhh
.....weeeeeehhtn
....eeeeehehhttn
...keeehhhhhhttn
..knhhhhhhhtttb
.kkktthtttttbb
kkkknbbbbbbb
kk.kkn
k..kk
...k''')
    else:
        p(-17,-9,'kkknnnnnnkkkkkkk ...kkkkkkk')
        p(-10,-13,'......eeeeeehhhh ....weeeeeeettttn ..kkhhhhhhhttttn kkkknnbbbbbnnkk kkkk')
        p(4,-15,'.........rrr ......nkkweeeyyaa ..nnnknnehkk nkkkeeeeh knnn')
        wing=['kk...kk.. kkk.kkk.k .kkkkkkkkk ..kkknnnkk ..knnhhhhn ...nhheeet ...hheeeet ....heeeeth ....heeheeh .....heeeeh .....hheeett ......heeeeet ......heehhht .......hhtt', 
        'k...kk.... .kk.kkk..k kkkkkkkkkk .kkkknnnnk ..knnhhhht ...thheeeeh ....heeeeeeh .....heehheeh ......hhhhhttt', 
        'kk.k.k.knnnnnhhheeethh .kkkkknnnnhhheeeehhhht ..kkkkkknnnhttthhttttt .....kkknnnbbbbbbb',
        '............thhhhhhhhh ..........ttheeheehht .......nnhhhhheeeht ..kkkkknnhhhhhhttt kkkkkkkkknnntt ..kkkkkk.k ..kk..kk',
        '....theeeehh ...theeeeet ...theeeeeh ..thheeeeh ..ttheehht ..nnhhhht .knnnhht .kkknnnk kkkkknkk kk.kk.kk k..k...k',
        '..theeeeeeh ..theeeeet .theeeeeeh .thheeeeh .ttheehht .nnhhhht knnnhht kkknnnk kkkknkk k.kk.kk ..k...k',
        '............thhhhhhhhh ..........ttheeheehht .......nnhhhhheeeht ..kkkkknnhhhhhhttt kkkkkkkkknnntt ..kkkkkk.k ..kk..kk',
        'kk..k..k.knnnnnhhheeethh .kkkkkknnnnhhheeeehhhht ..kkkkkknnnhttthhttttt .....kkknnnbbbbbbb']
        p([-11,-13,-18,-17,-7,-5,-16,-19][f],[-26,-20,-13,-12,-11,-11,-12,-14][f],wing[f])
sheet('wildlife/crane',48,40,8,2,crane)
fur=ink('k39323a d645158 n91736a tba9780 hcdb198 eebd6b5 wfff2cc rbd7968')
def hare(im,d,f,v):
    def p(x,y,st):stamp(im,fur,x+14,18+y,st)
    if v==0:
        p(-8,-8,'...ehhht ..ehhhttn .ehhhhhtnn wehttthhtn wettnntttn .nttnnnne. .nnnnn.ne. .nee...nee')
        p(0,-10,'..thh. .thetth .thekhe .ntthhek ..nehh.')
        p(-2,-15 if f!=2 else -14,['..n.n ..h.h ..hrhr ..hrhr ...tnh','n...n .h..h .hr.hr ..hrhr ...tnh','....n n...h .hr.hr ..hrhr ...tnh','..n.n ..h.h ..hrhr ..hrhr ...tnh'][f%4])
    else:
        i=f%4
        p(-9,[-8,-9,-10,-8][i],['....ehhhhtt ...ehhhhhhtn .wethhhttthnn .wetttnntthtn ..nnntnnnn... ...nt...nt ...ne...ne ....ee...ee','...eehhht ..ehhhhhhht .ehhhtttthhtn wehtttnnttthtn ..ttnnnnnnn. ..nd......ne .ne........ee',
        '......ehhhhtt .....ehhhhhhhht ...wehhhtttthhtn ..wetttttnnnnnttn .ntnnnnnn.....nne ee..............ee','......ehhhtt ...weehhhhhhht ...wettttttthhtn ....nnntnnnthhtn ......ne...tttn ......ee..nnn ..........nt ..........ee'][i])
        p(2,-10-(i in (1,2))*2,'..thht .thekt .nthhhe .tneee .tn')
        p(-3,-12-(i in (1,2))*2,'nnhtt.. .hrhhht ...nttth')
sheet('wildlife/hare',28,20,8,2,hare)
def small(im,d,f,v):
    if v==0:stamp(im,fur,1,1,['w...e hw.ew .hkn. .w.w','...w .we. .hk. ..n','..e ..w ..k','w...e .hhh. ..k'][f])
    elif v==1:stamp(im,P,1,1,['...l ..ly yo','..l .oy','...y ..y .o','.lyy .o'][f])
    else:stamp(im,bird,2,2,['.e','w. .h','.w','h'][f])
sheet('effects/drift',8,8,4,3,small)
for name,w,h in [('feet',18,5),('bird',22,5),('bunny',13,4)]:
    a=new(w,h);d=ImageDraw.Draw(a)
    d.ellipse((0,0,w-1,h-1),(42,36,50,88));d.ellipse((3,1,w-3,h-2),(34,31,47,120));save(a,'effects/'+name)

