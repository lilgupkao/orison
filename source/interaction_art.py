"""Original pickup poses, small elemental symbols and floor markers for Stillmere."""
from pathlib import Path
from PIL import Image, ImageDraw
out=Path(__file__).resolve().parents[1]/'art'
ink=dict(zip("ABCDEFGHIJK",['#e4a735','#ad642d','#412720','#9d502b','#dbd1b9','#494047','#332d31','#f7c34c','#823d24','#6b351f','#fff8d5']))
def stamp(im,x,y,st,pal):
    for j,line in enumerate(st.split()):
        for i,c in enumerate(line):
            if c!='.':im.putpixel((x+i,y+j),tuple(bytes.fromhex(pal[c][1:]))+(255,))
pose=Image.new("RGBA",(192,24))
for f in range(8):
    x=f*24
    if f in (0,7):
        art="""
....AAA
...AAAAA
...AAAAAA
...BBBBCC
..DBBCEEC
.BDAAAAAAB
FFFFAAAAAC
GGGGFAAACGG
GGGGFBAHBAE
GGGGFIBABC
GGGGIIICC
..JJIIIII
..JJIIIDDD
.JJJJJIII
.JJJ..JJJ
.CCC..CCC
.CC...CC
.CC...CC"""
        stamp(pose,x+7,4,art,ink)
    elif f in (1,6):
        stamp(pose,x+7,6,"""
.....AAA
....AAAAA
....AAAAAA
...DBBBBCC
.FFDBBCEEC
FFFFAAAAAAA
GGGGFAAAAAC
GGGGFBAAACC
GGGGFIIAABG
GGGGIIIBAGE
..JJIIIICC
.JJJJIIIDD
.JJJ..CCC
.CCC...CC
.CC....CC
.CC....CCC""",ink)
        if f==6:stamp(pose,x+19,12,'K KKK .K',ink)
    elif f in (2,5):
        stamp(pose,x+6,8,"""
.......AAA
......AAAAA
..FFF.AAAAAA
.FFFFDBBBBCC
.GGGGDBBCEEC
.GGGGFAAAAAAB
.GGGGFAAAAAC
.GGGGIIAAABG
..JJJIIIBABG
.JJJJIIIDDAE
.JJJ..CCC
.CCC...CC
..CC...CC
..CCC..CCC""",ink)
        if f==5:stamp(pose,x+20,15,'.K KKK .K',ink)
    else:
        stamp(pose,x+6,10,"""
...FFF...AAA
..FFFF..AAAAA
..GGGGDDAAAAAA
..GGGGDBBBBBCC
..GGGGFBBCCEEC
..GGGGFAAAAAAB
...JJIIIAAAAC
..JJJIIIBAABG
.JJJ..CCDBABG
.CCC...CC.BGE
..CC...CC..E
..CCC..CCC""",ink)
        if f==4:stamp(pose,x+20,18,'.K KKK .K',ink)
pose.save(out/'field'/'pickup.png')
symbols=[
('f59946','....a ....aa ..a.aab ..aaaab .aaaaaab aaaaaaaab aaabwaaab aabwwbaab .abwwbab ..abbbb'),
('bea1ef','....w ....a ...waa ..waaaa ..aaaaa .aaaaaaa .aaaaaab .baaaabb ..bbbbb'),
('56c9ee','....w ...wa ...waa ..waaa ..aaaaa .waaaaaa .waaaaab .waaaaab .baaaabb ..bbbbb'),
('ffdc67','.....aaa ....waa ...waa ..waaa .waaaaaaa .aaaaaaa ....aaa ...aaa ...aa ..a'),
('90e1da','....a .a..a..a ..aaaaa ...awa aawwwwwaa ...awa ..aaaaa .a..a..a ....a'),
('8bc586','.......wa ..a...wa .wa..waa .wa.waa a.aa.aa awaa.aa .aaa.aa ..aaaab ...bb'),
('dbb79c','..wwwwww .waaaaaab waaaaaaab waaaaabbb waaaabbbb .aaabbb.. ..abbb... ..bbb..'),
('a4b0e4','......awa .....awa ....awa ...awa ..awa .awa awa ab ....aaaaa .......ab')]
im=Image.new('RGBA',(128,16))
for i,(col,st) in enumerate(symbols):
    dark='#'+''.join('%02x'%(v*3//5) for v in bytes.fromhex(col))
    stamp(im,i*16+3,3,st,{'a':'#'+col,'b':dark,'w':'#fff7cd'})
im.save(out/'combat'/'elementGuide.png')
marker=Image.new('RGBA',(66,17))
d=ImageDraw.Draw(marker)
d.line([(0,8),(16,0),(32,8),(16,16),(0,8)],'#ffae68')
d.line([(33,8),(49,0),(65,8),(49,16),(33,8)],'#89efe0')
d.line([(46,8),(52,8)],'#c5ffef')
d.line([(49,6),(49,10)],'#c5ffef')
marker.save(out/'combat'/'forecast.png')
