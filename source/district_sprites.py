from expedition_art import *
import expedition_art as art
def paste(sheet,w,h,i,j):sheet.alpha_composite(art.im,(i*w,j*h))
def box(x,y,w,h,z,c,t,f):
 q=[(x-w,y),(x,y-h),(x+w,y),(x,y+h)]
 p([(x-w,y),(x,y+h),(x,y+h-z),(x-w,y-z)],c)
 p([(x+w,y),(x,y+h),(x,y+h-z),(x+w,y-z)],f)
 p([(a,b-z) for a,b in q],t)
 l([(x-w,y-z),(x,y+h-z),(x+w,y-z)],'ffd994')
 l([(x-w,y),(x,y+h),(x+w,y)],ink,2)
def pole(x,y,h):
 l([(x,y),(x,y-h)],ink,2);l([(x-4,y-h+5),(x+5,y-h+5)],dark)
 b(x-1,y-h,x+1,y-h+2,rust);b(x,y-h,x,y-h,glow)
def wire(x,y,u,v):
 q=[]
 for i in range(19):
  t=i/18;q.append((x+t*(u-x),y+t*(v-y)+sin(pi*t)*10))
 l(q,ink)
def mill(x,y,r,frame):
 for j in range(3):
  a=2*pi*(j/3+frame/24)
  def point(u,v):return (x+cos(a)*u-sin(a)*v,y+(sin(a)*u+cos(a)*v)*.92)
  p([point(0,0),point(9,-5),point(r,-3),point(r-6,1),point(13,4)],ink)
  p([point(2,0),point(10,-4),point(r-2,-3),point(r-7,0),point(14,2)],'dad4af')
  l([point(r-9,-3),point(r-9,0)],rust,4)
 o(x,y,6,6,dark);o(x,y,4,4,rust);o(x-1,y-1,2,2,sun)
def tower(i,f):
 x=90;y=168;shadow(x,y,69,17)
 if i in (0,4):
  for a in (-1,1):
   for t in (0,8):
    l([(x+13*a+t,y-91),(x+32*a+t,y)],ink,4)
    l([(x+13*a+t,y-91),(x+32*a+t,y)],'88645b',2)
    b(x+32*a+t-4,y-6,x+32*a+t+4,y,ink)
   for j in range(6):l([(x+22*a,y-55+j*9),(x+31*a,y-55+j*9)],dark)
  wire(75,82,110,83);wire(74,86,108,92)
  box(x,y-81,34,14,33,'a14236' if i==0 else '38666d','d88150' if i==0 else '78918b','652e33')
  for j in range(4):
   b(63+j*6,60+j*2,66+j*6,66+j*2,ink);b(64+j*6,61+j*2,66+j*6,62+j*2,glow)
  pole(105,46,23);mill(99,63,48,f)
 elif i in (1,5):
  for n in (0,16,22):
   ww=65-n;h=25-n//3
   o(90,161-n,ww,h,ink);b(90-ww,142-n,90+ww,161-n,'78635d')
   o(90,142-n,ww,h,'b79976');o(90,140-n,ww-5,h-3,'d5b993')
  b(71,152,105,182,ink);b(78,156,98,158,teal)
  for t in [-1,1]:
   l([(90+t*29,123),(90+t*7,72),(90-t*26,123)],ink,3)
   l([(90+t*32,121),(90+t*12,82)],'876154',3)
  pole(120,115,72)
  for h in (74,69,65):
   q=[(x+47*cos(t*.196),h+17*sin(t*.196)-18*cos(t*.196)) for t in range(32)]
   p(q,'554451' if h==74 else 'a88a71' if h==69 else 'e8d2aa')
  for a in q[::3]:l([(90,65),a],'b99c82')
  for a in [q[1],q[11],q[23]]:l([a,(74,27)],dark)
  o(74,27,5,4,ink);o(74,26,3,2,teal if f<4 else sun)
 elif i in (2,6):
  box(92,155,77,19,18,'62505a','a07660',dark)
  for t in [-1,1]:
   a=92+t*21
   p([(a,155),(a+37*t,147),(a+4*t,21),(a-10*t,15),(a-12*t,122)],ink)
   p([(a,148),(a+31*t,143),(a+3*t,22),(a-9*t,16)],'914839' if t<0 else '65414a')
   l([(a+30*t,141),(a+2*t,21),(a-8*t,16)],'e0a471',3)
   l([(a,120),(a+2*t,43)],dark,3);pole(a,23,19)
   for h in range(88,118,6):l([(a,h),(a+t*9,h-1)],ink,3)
  b(64,118,118,141,dark);b(69,122,114,126,teal if i==6 else sun)
  b(78,132,104,165,ink)
  for j in range(4):b(80,141+j*6,102,142+j*6,'564452')
 else:
  box(87,154,60,25,48,'ae7254','e1a666','725056')
  box(87,104,56,22,6,'64454a','ecba77','423040')
  box(99,92,30,13,38,'d6a174','efc994','8a5b52')
  o(99,55,22,20,dark);b(74,54,123,65,dark);o(99,53,21,8,'554755')
  for u in (31,60,124):pole(u,92,ri_static(u))
  wire(31,57,60,48);wire(61,47,123,56)
  for i in range(6):
   b(34+8*i,116+3*i,39+8*i,126+3*i,ink);b(35+8*i,119+3*i,38+8*i,123+3*i,sun)
  b(87,136,116,163,dark);b(93,139,110,164,ink);b(96,142,108,143,teal)
  box(131,165,16,7,17,'875749','e2bd84',dark)
def ri_static(u):return 48 if u==60 else 35
def band(a,b1,w,h,c):
 p([(a,b1),(a+w,b1+w//2),(a+w,b1+h+w//2),(a,b1+h)],c)
def detail(x,y,width,h,c):
 for i in range(36):
  a=ri(0,width);v=ri(1,h)
  l([(x+a,y+v+a//2),(x+a+ri(0,2),y+v+a//2+1)],c)
def market(i):
 shadow(70,111,63,17)
 front=['ab694a','8d9d90','7b5250','637176'][i]
 tile=['bf4f35','397677','e39650','6d5360'][i]
 box(68,103,52,23,48,front,'c39d72','50404a')
 box(68,54,56,24,4,dark,tile,'5c4046')
 for j in range(-5,5):
  a=68+j*9;y=29+abs(j)*4
  l([(a,y),(a+7,y+4)],'f6be87')
  l([(a,y+2),(a+8,y+6)],dark)
 box(74,44,26,12,11,dark,'b57b5a',ink);pole(82,31,29)
 o(62,30,13,6,dark);l([(49,25),(60,30),(75,27)],'efd3a3',3);l([(62,29),(58,16)],ink)
 detail(21,63,42,34,'5234414f')
 for j in range(4):
  a=25+j*9;y=73+j*4
  b(a,y,a+6,y+13,ink);b(a+1,y+1,a+5,y+6,sun);b(a+1,y+8,a+5,y+11,'e28948')
 for j in range(5):
  a=83+7*j;y=79-j*3
  b(a,y,a+4,y+14,ink);b(a+1,y+2,a+3,y+11,'738583')
 for j in range(8):
  a=18+6*j;y=59+int(j*2.7)
  p([(a,y),(a+7,y+3),(a-3,y+16),(a-10,y+13)],tile if j%2 else 'f7cb86')
  l([(a-10,y+13),(a-4,y+16)],dark,3)
 wire(14,48,82,28)
 for j in range(4):
  a=23+j*9;b(a,53-j,a+2,56-j,glow)
 box(24,109,12,6,12,'926146','d49c66',dark)
 box(94,115,13,6,16,'926146','d49c66',dark)
 for j in range(3):l([(98+j*3,117),(98+j*3,109)],'cf985e')
 b(41,93,58,115,ink);b(42,95,55,96,teal)
 b(61,68,73,90,dark);b(63,70,71,87,'302c37')
 if i==0:l([(65,76),(69,76),(69,80),(65,80),(65,84),(69,84)],sun,2)
 if i==1:l([(64,78),(70,78),(67,78),(67,73),(67,83)],glow,2)
 if i==2:l([(64,73),(70,80),(68,84)],sun,2)
 if i==3:o(67,78,3,4,teal)
 for u in [18,37,62,70,108,116]:
  v=124-abs(u-68)//2
  l([(u,v),(u,v-35)],'2c213993',2);l([(u+1,v),(u+1,v-32)],'e5b3777c')
 for j in range(5):
  u=74+j*9;v=115-j*4
  l([(u,v),(u+7,v-4)],dark,2)
  l([(u,v-3),(u+7,v-7)],'d6ac8188')
 for j in range(4):
  a=15+j*13;v=57+j*6
  l([(a,v),(a+51,v-23)],'2e292eaa')
  l([(a+3,v+1),(a+54,v-22)],'f8d9a575')
 wire(14,54,70,79);wire(73,79,119,51)
 for t in range(4):
  u=77+t*10;v=80-t*4
  l([(u,v),(u,v+6)],ink);b(u-1,v+5,u+1,v+7,sun)
 for t in (14,32,100):
  u=t;v=113 if t!=100 else 122
  l([(u,v),(u,v-9),(u+8,v-12)],'f2c18a')
  l([(u,v),(u+8,v-4)],dark)
 for j in range(24):
  u=ri(68,100);v=77-(u-68)//2
  if j%3==0:l([(u,v),(u,v+ri(3,13))],'59563b')
  o(u,v+ri(-3,3),ri(1,3),ri(1,2),pick(['514938','7f7846','a09b55','c2ac5b']))
 for j in range(13):
  u=ri(28,61);v=122-(68-u)//2
  l([(u,v),(u+ri(-3,3),v-ri(1,7))],pick(['b77c4e','95633e','e8af5a']))
for name,w,h,n,k in [('tower',180,196,8,7),('market',140,140,1,4),('scrap',48,48,1,5),('station',64,52,4,7),('mine',28,24,4,5),('ores',16,16,10,1),('surface',33,17,13,1)]:
 sheet=Image.new('RGBA',(w*n,h*k))
 for i in range(k):
  for f in range(n):
   make(w,h)
   if name=='tower':tower(i,f)
   elif name=='market':market(i)
   elif name=='scrap':
    shadow(22,39,21,5)
    if i==0:pole(21,39,38);l([(9,11),(34,9)],dark,3);wire(10,11,25,22)
    elif i==1:box(17,36,14,6,12,'875649','ab7c5f',dark);b(21,16,25,32,ink);b(22,21,24,22,teal)
    elif i==2:
     o(24,31,15,10,dark);o(24,30,13,9,rust);o(24,30,9,6,ink);l([(18,25),(22,22),(27,22)],sun)
    else:
     for j in range(6):
      a=ri(8,37);y=ri(32,39)
      p([(a-4,y),(a,y-ri(5,17)),(a+6,y-2)],pick(['944e3b','77504b','a9694f','957360']))
   elif name=='station':
    shadow(32,40,28,8)
    if i<2:
     b(11,31,48,38,ink);b(21,35,43,40,dark)
     box(31,34,28,11,15,rust,'bd6b45',dark)
     box(32,19,21,8,10,'5e4550','ead398','373643')
     for t in range(3):b(15+t*5,14+t*2,18+t*5,18+t*2,teal)
     l([(11,30),(26,36)],sun,2);pole(43,15,13)
     for u,v in [(12,34),(28,41),(47,37)]:
      o(u,v,6,7,ink);o(u-1,v,4,5,'61505a');o(u-2,v,2,3,'97877e');o(u-2,v,1,1,dark)
      l([(u-5,v-5),(u-2,v-8),(u+4,v-6)],'a65435',2)
     p([(34,20),(55,13),(56,20),(34,29)],'143142')
     for u in [35,48,54]:
      l([(u,21-(u-35)//3),(u,25-(u-35)//3)],'659294',2)
     l([(37,27),(50,17)],'6fa596');l([(52,21),(57,19)],teal)
     l([(32,33),(60,22)],'bb6141',3);l([(33,40),(61,29)],ink,3)
     l([(33,38),(60,27)],'9d8f79',2)
     for u in (36,55):
      v=33-(u-36)*2//5;b(u-2,v-1,u+2,v+1,dark);b(u-1,v-1,u+1,v,glow if f<2 else sun)
     for u in range(42,51,2):b(u,30-(u-42)//2,u,32-(u-42)//2,ink)
     for u in (6,11,22,29):band(u,15+u//2,1,9,'4e2e36')
     l([(7,24),(9,7),(19,12),(18,25)],dark,2)
     for j in range(4):l([(8,9+j*4),(18,13+j*4)],'dbad6d')
     box(29,10,10,4,4,'696269','ad9376',dark);b(28,4,30,10,dark)
     l([(49,13),(59,10),(59,14),(55,17)],ink);b(56,12,59,14,'e88d4a')
    else:
     box(32,40,26,10,4,'76615b','b59678',ink)
     if i in (2,3):
      b(14,13,49,37,ink);b(18,17,45,37,'50434a');b(31,18,32,37,ink)
      for t in [14,47]:b(t,11,t+3,38,'a77954');b(t,16,t+3,23,teal)
      l([(26,7 if i==2 else 12),(32,12 if i==2 else 7),(38,7 if i==2 else 12)],glow,2)
     else:
      box(32,34,12,6,22,'694755','de9f63',dark);b(25,13,38,24,ink)
      b(27,15,36,21,teal if i==4 else '9edf76' if i==6 else sun);b(28,16,34,17,glow);pole(40,19,17)
      if i==6:l([(27,17),(30,21),(37,14)],ink,2)
   elif name in ('mine','ores'):
    a=i if name=='mine' else f;x=w//2;y=h-5
    if name=='mine':shadow(x,y,12,4)
    color=['df7948','f3c064','64cfcd','c06150','b0c7ed','8eac82','857185','8293c4','f46840',teal][a]
    if a==9:
     l([(2,14),(11,4)],ink,3);l([(2,14),(11,4)],sun);o(11,4,4,4,dark);o(11,4,2,2,teal);b(11,3,11,4,glow)
    elif a==0 or a>=5:
     o(x,y-3,6,5,ink);o(x,y-4,5,4,color);o(x,y-4,3,2,dark);b(x-3,y-7,x,y-7,glow)
     if a>=5:b(x-1,y-6,x+1,y-3,teal if a<8 else glow)
    elif a==2:
     b(x-4,y-7,x+4,y,ink);b(x-2,y-10,x+2,y-8,dark);b(x-3,y-5,x+3,y-1,color);b(x-2,y-6,x-1,y-4,glow)
    else:
     for t in [-4,3,0]:
      u=x+t;v=y-10+abs(t);p([(u-3,y),(u-2,v),(u+2,v-1),(u+3,y-1)],dark)
      p([(u-2,y-2),(u-1,v),(u+1,v),(u+2,y-2)],color);l([(u-1,v),(u,v+2)],glow)
    if name=='mine':
     x=8+f*3;y=4+abs(f-2);b(x-1,y,x+1,y,glow);b(x,y-1,x,y+1,glow)
   elif name=='surface':
    q=[(0,8),(16,0),(32,8),(16,16),(0,8)]
    if f<10:
     color=['408d9c','312637','818041','e2af5a','231929','575865','5ccad4','d34928','89c9e1','4991bd'][f]
     p(q,color+'cc');l(q,color)
     if f<3 or f==8:
      for j in range(7):
       x=ri(7,21);y=ri(5,10)
       l([(x,y),(x+ri(1,5),y-(3 if f==2 else 0))],['a8e3da','93617b','e3c767','c3faf6'][min(3,f)])
     if f==3:l([(11,10),(16,7),(21,10),(16,7),(16,4)],glow,2)
     if f==5:box(16,8,8,4,4,'8c7874','bbc1ac',dark)
     if f==6:l([(10,12),(20,3)],'f2ffff',3)
     if f==7:p([(11,11),(17,2),(16,9),(21,6),(19,12)],sun)
     if f==9:l([(13,13),(19,8),(14,7),(19,3)],glow,2)
    elif f==12:
     l(q[2:],"ff6240",1);b(15,14,17,15,sun)
    else:
     l(q[2:] if f==10 else q,'581c28' if f==10 else ink,4)
     l(q[2:] if f==10 else q,'ff492d' if f==10 else 'fffbe3',2)
     if f==10:
      for x in [3,29]:l([(x,5),(x,9)],'ff472a',3);b(x,5,x,7,glow)
   if name=='tower':
    for tx in [29,109,132]:
     for ty in [158,163,168,169,172]:
      o(tx+ty%9,ty,4,2,'3a2a335f')
    for k2 in range(30):
     u=25+(k2*11)%135;v=166+(k2*3)%13
     l([(u,v),(u+k2%6,v+1)],'eac07959')
    wire(18,142,50,158);l([(18,142),(18,171)],ink,2);l([(50,157),(50,174)],ink,2)
    for j in range(3):b(17,145+j*7,19,147+j*7,rust)
   if name in ('market','station','tower','scrap'):
    # Small patches of scuffed paint stay still across every animation frame.
    obj=art.im.load();weather=random.Random(303+i)
    for _ in range(w*h//22):
     u=weather.randrange(2,w-2);v=weather.randrange(2,h-2)
     red,green,blue,alpha=obj[u,v]
     if alpha==255 and 60<red<236:
      shade=weather.choice([-16,-13,14,23])
      for du,dv in [(0,0),weather.choice([(1,0),(0,1),(0,0)])]:
       if obj[u+du,v+dv]==(red,green,blue,alpha):obj[u+du,v+dv]=(red+shade,green+shade,blue+shade,alpha)
   paste(sheet,w,h,f,i)
 save(sheet,name)