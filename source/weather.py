# Native pixel layers for wind, drifting silt and ambient light.
import math, random
from PIL import Image,ImageDraw
import numpy as np
r=random.Random(42)
def texture(w,h):
 a=Image.frombytes('L',(w,h),r.randbytes(w*h)).resize((256,96),Image.Resampling.BILINEAR)
 return np.asarray(a)/255-.5
im=Image.new('RGBA',(256*4,96*9));y,x=np.mgrid[-48:48,-128:128]
for row in range(9):
 for f in range(4):
  n=texture(9,7)*.47+texture(20,20)*.24+texture(92,60)*.09
  if row in (0,1):
   h=13*np.sin((x+f*40)/58)
   density=1-(x/123)**2-((y-h)/25)**2+n*1.4
   col=(252,223,166) if row==0 else (99,176,172)
   alpha=np.clip(np.floor(np.clip(density,0,1)*7)*9,0,70)
  elif row in (2,3,4):
   width=[71,40,19][row-2];depth=[20,12,7][row-2]
   col=(31,22,38)
   t=((x-7)/width)**2+((y-2)/depth)**2
   shadow=1-((x-23)/width)**2-((y-8)/depth)**2+0.9*n
   alpha=np.clip(np.exp(-t*1.65)*115+(shadow>0)*38+np.clip(shadow*48,0,40),0,162)
  elif row in (5,6,7):
   col=[(254,163,59),(41,255,221),(255,73,46)][row-5]
   alpha=np.exp(-((x/35)**2+(y/18)**2))*(85+f*7)
  else:
   col=(221,195,145)
   alpha=np.clip(np.floor(np.clip(1-(x/97)**2-(y/34)**2+n*1.4,0,1)*9)*7,0,56)
  layer=Image.new('RGBA',(256,96),col);layer.putalpha(Image.fromarray(alpha.astype('uint8')));im.paste(layer,(256*f,96*row))
im.save('art/expedition/weather.png')
im=Image.new('RGBA',(32*8,20*4));d=ImageDraw.Draw(im)
for row in range(4):
 for f in range(8):
  cx=16+f*32;cy=row*20+14
  for j in range(12 if row<2 else 3):
   t=(f+j*.17)/8;x=cx+int((j%5-1.7)*t*4);y=cy-int(math.sin(t*2)*((j*7)%9)+1)
   a=max(0,int((1-t)*210))
   if row<2:
    rad=1+int(t*2)
    d.ellipse((x-rad,y-rad,x+rad,y+rad),fill=(242,210,148,a) if row==0 else (162,156,146,a))
   else:
    c=(255,238,179,214) if row==2 else (105,241,217,201)
    d.line((x,y,x+int(j==1),y),fill=c)
im.save('art/expedition/grains.png')
im=Image.new('RGBA',(12*4,8*3));d=ImageDraw.Draw(im)
for j,c in enumerate(['#65c9bc','#ffc270','#ff693b']):
 for i in range(4):
  x=i*12;y=j*8
  d.polygon([(x+2,y+1),(x+10,y+2),(x+8,y+6),(x,y+5)],'#292633')
  d.line([(x+2,y+3),(x+5+i,y+3)],c,2)
im.save('art/expedition/signal.png')
# Broken bonded flagstones. Edges disappear under banks of drifted dust.
im=Image.new('RGBA',(448,224*2));d=ImageDraw.Draw(im)
for k in range(2):
 for v in range(-11,12):
  for u in range(-11,12):
   x=224+(u-v)*15;y=(u+v)*8
   gap=(x-224)**2/208**2+y*y/99**2+r.uniform(-.15,.24)
   if gap>1 or r.random()<.12+gap*.18:continue
   y+=112+224*k
   level=r.choice([0,1,1,2,2,3,3])
   colors=['a58462','c1976e','d5b789','e5ca9f'] if not k else ['434151','524e5a','5e6266','66716e']
   alpha=int(208-100*gap)
   def shade(c):return tuple(bytes.fromhex(c))+(alpha,)
   q=[(x-15,y),(x-1,y-8),(x+13,y-1),(x+14,y+1),(x+1,y+7),(x-4,y+6)]
   d.polygon(q,shade(colors[level]))
   d.line(q[:2],shade('ffdfaa' if not k else '799093'))
   d.line(q[3:5],shade('987655' if not k else '252332'))
   for _ in range(10):
    tx=x+r.randrange(-10,8);ty=y+r.randrange(-4,4)
    d.line([(tx,ty),(tx+r.randint(1,3),ty)],shade(r.choice(colors)))
   if r.random()<.19:d.line([(x-8,y-4),(x-3,y),(x-4,y+3),(x-2,y+6)],shade('9a7754' if not k else '2e3036'))
im.save('art/expedition/pavers.png')
im=Image.new('RGBA',(196,96*3));d=ImageDraw.Draw(im)
for k in range(3):
 y=k*96+32
 for s,a in [(4,28),(2,39),(0,77)]:
  d.polygon([(26-s,y),(85,y-18-s),(145+s,y-6),(194,y+22),(153,y+40+s),(78,y+25+s)],(29,26,42,a))
 for j in range(50):
  x=r.randrange(95,181);ty=y+int(x*.13)+r.randrange(6,23)
  d.line([(x,ty),(x+r.randrange(1,7),ty)],(44,26,42,32))
im.save('art/expedition/cast.png')
