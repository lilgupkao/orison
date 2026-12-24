"""Original sprite and terrain sources for the two expedition districts. Run from the game folder."""
from PIL import Image,ImageDraw
import numpy as np, math, random, os
from math import sin,cos,pi
R=random.Random(8159); ri=R.randint; pick=R.choice
out='art/expedition/'
os.makedirs(out,exist_ok=True)
def save(im,name):im.save(out+name+'.png')
def make(w,h):
 global im,d
 im=Image.new('RGBA',(w,h));d=ImageDraw.Draw(im)
def p(v,c):d.polygon(v,'#'+c)
def l(v,c,w=1):d.line(v,'#'+c,w)
def b(x,y,u,v,c):d.rectangle((x,y,u,v),'#'+c)
def o(x,y,w,h,c):d.ellipse((x-w,y-h,x+w,y+h),'#'+c)
def pts(x,y,r,h,n=10,angle=0):return [(round(x+r*cos(angle+i*2*pi/n)),round(y+h*sin(angle+i*2*pi/n))) for i in range(n)]
def shadow(x,y,w,h):o(x,y,w,h,'20192953')
ink='282332';dark='423342';rust='ad4e34';sun='f4ad59';glow='fff3b4';teal='83dbce'
def cliff(x,y,r,h,und):
 palette=['36303f','443745','51414d','614b50','77605a','91735e','a08369'] if und else ['543946','704950','865955','9e6655','b98060','d29769','ebb47e']
 top=[]
 for i in range(10):
  a=i*pi/5
  t=ri(80,113)*.01
  top.append((int(x+r*cos(a)*t),int(y-h+r*sin(a)*.54*t)))
 for i in range(5):
  (a,c),(u,v)=top[i:i+2];j=ri(0,2)+(i>2)
  p([(a,c),(u,v),(u,v+h),(a,c+h)],palette[j])
  l([(a,c),(a,c+h)],palette[max(0,j-1)])
  if a-u>6:l([(u+3,v),(u+3,v+ri(4,h))],palette[j+1],2)
 p(top,palette[5]);l(top[:6],palette[6],2)
 for i in range(r//3):
  a=x+ri(-r*6//10,r*6//10);c=y-h+ri(-r//4,r//4)
  l([(a,c),(a+ri(1,6),c)],pick(palette[4:]))
def wheel(x,y,r,und):
 colors=['443341','79605a','c48350','5a4246'] if und else ['865744','af7653','d39c66','935f4b']
 for i in range(34):
  a=i*pi/17;u=x+r*cos(a);v=y+r*sin(a)*.53
  p([(u+k*cos(a)+j*sin(a),v+(k*sin(a)-j*cos(a))*.53) for k,j in [(-7,-4),(6,-4),(6,4),(-7,4)]],colors[0])
 for i,v in enumerate([1,.96,.88,.84,.39,.34,.2,.15]):o(x,y,int(r*v),int(r*v*.53),colors[i%4])
 for i in range(6):
  a=i*pi/3;l([(x+.36*r*cos(a),y+.19*r*sin(a)),(x+.85*r*cos(a),y+.45*r*sin(a))],colors[1],7)
def terrain(zone):
 global im,d
 W,H=4224,2376;und=zone==2
 name=['','ochre','vault'][zone];prefix='art/frontier/'+name
 panels=[['B0614b','b56a4e','c77b53','d9915f','de9c6b','e3a775','ecb981','f4c989'],['342936','40323c','473844','52414a','614d52','715956','876953','93765b']][und]
 rng=np.random.default_rng(3861+zone)
 def noise(w,h):
  a=Image.fromarray(rng.standard_normal((h,w)).astype('float32'))
  return np.asarray(a.resize((W,H),Image.Resampling.BILINEAR))
 n=noise(32,28)+.45*noise(117,142)+.22*noise(576,915)+.075*noise(2048,2376)
 base=np.array([list(bytes.fromhex(c)) for c in panels],np.uint8)
 im=Image.fromarray(base[np.clip((n+4).astype(int),0,7)]);d=ImageDraw.Draw(im)
 mask=Image.new('L',(W,H),0);m=ImageDraw.Draw(mask)
 atlas=Image.new('L',(W//2,H//2),0);a=ImageDraw.Draw(atlas)
 def half(q):return [(x//2,y//2) for x,y in q]
 nodes=[]
 for j in range(5):
  for i in range(6):
   x=338+i*705+ri(-83,83);y=246+j*470+ri(-52,52)
   if i+j==0:x,y=355,261
   nodes.append((x,y))
 roads=[]
 for idx,(x,y) in enumerate(nodes):
  for delta in [1,6]:
   if idx+delta>=30 or delta==1 and idx%6==5 or delta==6 and (idx+zone)%4==0:continue
   u,v=nodes[idx+delta]
   line=[(x,y)]+[(int(x+(u-x)*t)+ri(-62,62),int(y+(v-y)*t)+ri(-54,54)) for t in [.29,.54,.72]]+[(u,v)]
   roads.append(line)
   m.line(line,255,ri(150,222),joint='curve')
 for x,y in nodes:
  q=[(int(x+ri(232,330)*cos(t*.31416)),int(y+ri(142,220)*sin(t*.31416))) for t in range(20)]
  m.polygon(q,255)
 # Eroded mesas rise out of the old gorge. The same contours define navigation.
 from PIL import ImageFilter
 mask=mask.filter(ImageFilter.GaussianBlur(13))
 solid=(np.asarray(mask).astype(float)+noise(260,294)*12+noise(1107,1140)*4)>130
 mask=Image.fromarray(np.uint8(solid)*255);m=ImageDraw.Draw(mask)
 bottom=Image.new('RGB',(W,H),'#271f2b' if und else '#79504b')
 target=im;im=bottom;d=ImageDraw.Draw(im)
 for _ in range(4800):
  x=ri(0,W-1);y=ri(0,H-1)
  if not solid[y,x]:
   if und:o(x,y,ri(6,32),ri(1,3),pick(['70393d','b95031','e67d37','4a2c38']))
   else:cliff(x,y,ri(12,53),ri(6,42),False)
 front=np.asarray(bottom).copy()
 for h in range(54,0,-1):
  idx=solid[:-h]&~solid[h:]
  colors=['382c3d','4b3541','563a44','644448','73504c'] if und else ['633f47','75484a','89534d','965f50','ae6c54']
  col=np.array([list(bytes.fromhex(c)) for c in colors],np.uint8)
  if h==54:
   cracks=rng.integers(0,4,W//8+1).repeat(8)[:W]
  rows,cols=np.nonzero(idx);front[rows+h,cols]=col[np.clip(cracks[cols]+int(h<13)-int(h>39),0,4)]
 im=Image.composite(target,Image.fromarray(front),mask);d=ImageDraw.Draw(im)
 edge=solid&~np.roll(solid,-2,0)
 arr=np.asarray(im).copy();arr[edge]=[177,123,72] if und else [254,206,143];im=Image.fromarray(arr);d=ImageDraw.Draw(im)
 a.bitmap((0,0),mask.resize(atlas.size).filter(ImageFilter.FIND_EDGES).convert('1'),fill=122)
 for _ in range(45000):
  x=ri(1,W-2);y=ri(1,H-2)
  if not solid[y,x]:continue
  l([(x,y),(x+ri(1,8),y)],pick(panels[2:7]))
  if ri(0,12)==0:
   o(x,y,4,1,panels[1]);p([(x-2,y),(x,y-4),(x+3,y-3),(x+4,y)],panels[3]);l([(x-2,y-2),(x+2,y-4)],panels[6])
 for path in roads:
  for width,color in ([(61,'382e39'),(56,'70605e'),(51,'575058'),(43,'61565a')] if und else [(53,'d49060'),(45,'e5a971'),(28,'efb97b')]):l(path,color,width)
  a.line(half(path),170,3);a.line(half(path),62,1)
  for (x,y),(u,v) in zip(path,path[1:]):
   r=math.hypot(u-x,v-y);dx=(u-x)/r;dy=(v-y)/r
   for i in range(int(r)):
    j=ri(-32,32);cx=x+dx*i+dy*j;cy=y+dy*i-dx*j
    if und and i%26==0:
     l([(x+i*dx+dy*k,y+i*dy-dx*k) for k in [-24,24]],'463c48')
     l([(x+i*dx+dy*k,y+i*dy-dx*k) for k in [18,22]],'efa963',3)
    elif not und or ri(0,4)==0:l([(cx,cy),(cx+ri(1,10),cy+ri(-1,1))],pick(panels[4:]))
 data=[]
 def obj(s,x,y,t):data.append(f'{s} {x} {y} {t}')
 for idx,(x,y) in enumerate(nodes):
  obj('hub',x,y,idx)
  a.polygon(pts(x//2,y//2,9,6,6),outline=210,width=2)
  if idx%3==0 or und:wheel(x-25,y+10,ri(55,99),und)
  if idx==0:continue
  obj('tower',x+pick([-126,130]),y-80,ri(4,6) if und else ri(0,3))
  for j in range(2):obj('scrap',x+pick([-140,140])+ri(-42,42),y+ri(26,80),ri(0,4))
 for _ in range(2000):
  x=ri(65,W-66);y=ri(90,H-66)
  if not solid[y,x] or solid[y-34,x] or any(abs(x-u)<210 and abs(y-v)<136 for u,v in nodes):continue
  for j in range(ri(2,6)):
   xx=x+ri(-57,57);yy=y+ri(-12,5);r=ri(19,54);h=ri(23,78)
   cliff(xx,yy,r,h,und);m.ellipse((xx-r,yy-h-r//2,xx+r,yy+r//2),0)
   a.line([(xx//2-5,yy//2),(xx//2,yy//2-6),(xx//2+5,yy//2)],91)
 for _ in range(6800):
  x=ri(18,W-19);y=ri(18,H-19)
  if not solid[y,x] or abs(x-355)<150 and abs(y-261)<95:continue
  if ri(0,12)==0:obj('scrap',x,y,ri(0,4))
  elif und:
   for j in range(4):
    u=x+ri(-11,12);v=y+ri(-6,6);b(u,v,u+ri(1,6),v+1,pick(panels[1:5]))
  else:
   for j in range(ri(4,19)):
    u=x+ri(-16,16);v=y+ri(-6,6)
    l([(u,v),(u+ri(-1,3),v-ri(2,6))],pick(['9e6645','b47547','f2c572','e4ab51']))
 from silt import bake
 bake(zone,roads,nodes,mask,solid,prefix);mask.save(prefix+'Walk.png');atlas.save(prefix+'Ink.png')
 open(out+name+'.txt','w').write('\n'.join(data))
if __name__=='__main__':
 for z in range(1,3):terrain(z)