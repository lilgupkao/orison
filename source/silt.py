"""Paint expedition floors in native world pixels. Same seed and traversable contours as expedition_art."""
import numpy as np,math,random
from scipy import ndimage
from PIL import Image,ImageDraw
def palette(st):return np.array([list(bytes.fromhex(v)) for v in st.split()],np.uint8)
def bake(zone,roads,nodes,mask,solid,prefix):
 H,W=solid.shape
 cave=zone==2
 rng=np.random.default_rng(zone*332);r=random.Random(793+zone)
 def noise(w,h):
  return np.array(Image.fromarray(rng.standard_normal((h,w)).astype('f')).resize((W,H),Image.Resampling.BILINEAR))
 def ramp(colors,val):
  a=palette(colors);return a[np.clip(val,0,len(a)-1).astype('uint8')]
 yy,xx=np.ogrid[:H,:W]
 a=noise(32,32);b=noise(107,150);c=noise(433,580);e=noise(989,1290);k=noise(2100,2310)
 rough=4*b+3*c+1.4*e+.6*k
 light=.88*a+.62*b+.37*c+.2*e+.11*k+.37*np.sin(xx/34+yy/16+b*.43)
 paths=Image.new('L',(W,H),1);q=ImageDraw.Draw(paths)
 for path in roads:q.line(path,0,3)
 for x,y in nodes:
  q.ellipse((x-67,y-31,x+62,y+31),0)
 dist=ndimage.distance_transform_edt(np.array(paths),sampling=(1.46,1)).astype('f')
 wind=dist+rough*1.45
 # Broad warm limestone terraces interrupted by patches of sage, ochre and volcanic ash.
 bands=['54503e 726047 836b49 987a52 aa8a5c bc9c6c c7aa78 d3b480 e2c692 eed4a2',
 '635040 82563d 985f43 a97050 b97e56 c38f62 d49f70 dba878 e2b581 eec592',
 '4c4b40 595a42 6a6948 807951 918b59 a39961 bbab70 ccbd86 dcc58a']
 if cave:bands=['222333 2b2938 37303d 3c3440 443b46 51454c 5b4c4e 6c5b54 785f52',
 '242433 292f39 313b41 394348 3d4b4d 495658 536263 62716e 747874',
 '2c2532 382937 442f37 50343b 5a3e45 664446 7a5149 8a5b4f 91675a']
 shade=(4.6+light*1.27+np.sin(yy/62+xx/95)*.4)
 scene=ramp(bands[0],shade)
 for f,v in [(1,xx*.0006+yy*.0003+.5*a+.18*b>2.15),(2,a+.42*b+.13*c>1.08)]:
  scene[v]=ramp(bands[f],shade[v])
 track='735547 94654d a77654 b88a64 c69c70 d2ad7e dbb789 e6c894 f2d8a5' if not cave else '38333f 403943 494048 534b50 615559 6b6060 756a64 827163 927c67'
 choose=wind<34
 scene[choose]=ramp(track,4.1+1.04*light[choose]+np.minimum(1.6,(29-wind[choose])*.085))
 # Worn ruts interrupted by drifts.
 choose=(np.abs(dist-9+.68*c+.48*e)<1.7)&(b+.4*c+.49*e>-.22)
 scene[choose]=ramp(track,4+.96*light[choose])
 rim=ndimage.distance_transform_edt(solid).astype('f')
 test=rim+rough*.36<16
 scene[test]=ramp(bands[0],shade[test]-1.65)
 abyss='292131 332733 3d2c38 4a3541 503943 5c4049' if cave else '45353f 5c4146 765149 89594c 9e6b54 aa7356'
 lower=ramp(abyss,2.6+light)
 if cave:
  v=(np.abs(a+.5*b)<.28)&(c+e*.4>-.5)
  lower[v]=ramp('67383c 8a4339 a74c34 c75a34 eb8039 ffba64',1.4+c[v]+e[v]*.38)
 # Layer detached vertical stone faces. Their widths and erosion vary along the ridge.
 rock=palette('242332 2e293b 383042 433946 53424b 604e51 74625d 866d5e' if cave else '443542 533d45 624549 7a524b 895d50 976857 a6765c b88664')
 cuts=np.searchsorted(np.cumsum(rng.integers(5,24,1100)),np.arange(W))
 stone=rng.integers(2,6,1100)[cuts]
 stone[1:]-=(cuts[1:]!=cuts[:-1])
 for h in range(77,0,-1):
  y,x=np.nonzero(solid[:-h]&~solid[h:])
  level=stone[x]+(h<20)-(h<4)-(h>49)-(h>62)+(h%21==4)+(c[y,x]>.9)
  lower[y+h,x]=rock[np.clip(level,0,len(rock)-1)]
 scene[~solid]=lower[~solid]
 edge=solid&~np.roll(solid,-2,0)
 scene[edge]=ramp(bands[0],shade[edge]+1.7)
 # Broken pavers at the factory. Sparse plates disappear into the dust.
 floor=Image.fromarray(scene);pen=ImageDraw.Draw(floor)
 if cave:
  for path in roads:
   for (x,y),(u,v) in zip(path,path[1:]):
    length=math.hypot(u-x,v-y);dx=(u-x)/length;dy=(v-y)/length
    for i in range(0,int(length)-28,28):
     if r.random()<.34:continue
     def at(i,j):return (int(x+dx*i+j*dy),int(y+dy*i-j*dx))
     k1,k2=r.randrange(-22,-10),r.randrange(13,24)
     poly=[at(i,k1),at(i+26,k1),at(i+26,k2),at(i,k2)]
     pen.polygon(poly,'#564f54',outline='#463f48')
     pen.line([at(i,k1+2),at(i,k2-1)],'#77676a')
     if r.random()<.4:pen.line([at(i+6,k2-4),at(i+17,k2-4)],'#bc8557',2)
  stone=np.array(floor)
  select=(e+b*.7+c*.55>.14)|(wind>23)
  stone[select]=scene[select];floor=Image.fromarray(stone);pen=ImageDraw.Draw(floor)
 # Peripheral rock fans, scree, tyre scuffs and broken flecks of grass.
 for _ in range(55000):
  x=r.randrange(15,W-16);y=r.randrange(10,H-10)
  if not solid[y,x]:continue
  color=scene[y,x].astype(int)
  def tint(v):return tuple(max(0,min(255,int(ch+v))) for ch in color)
  if r.random()<.68:
   d=r.randrange(2,10);pen.line([(x,y),(x+d,y+r.randrange(-1,2))],tint(r.choice([-12,-8,10,16])))
   continue
  if dist[y,x]<18 and r.random()<.77:continue
  for j in range(r.randrange(1,5)):
   u=x+r.randrange(-9,10);v=y+r.randrange(-6,7);s=r.choice([1,1,2,3])
   pen.ellipse((u-s,v,u+s+2,v+1),tint(-30))
   pen.polygon([(u-s,v),(u,v-s),(u+s,v-1),(u+s,v)],tint(-14))
   pen.line([(u-s,v-1),(u,v-s)],tint(30))
  if cave or a[y,x]+e[y,x]*.4<.15:continue
  for j in range(r.randrange(4,20)):
   u=x+r.randrange(-10,11);v=y+r.randrange(-4,5)
   t=r.randrange(2,7)
   pen.line([(u,v),(u+1,v-2)],'#78623d')
   pen.line([(u+1,v-1),(u+2,v-t)],r.choice(['#a8964c','#c9ad61','#e3c27f','#dfb960']))
 for x,y in nodes:
  if cave:
   for j in [-1,1]:
    path=[(x+170*j,y+12),(x+j*136,y+25),(x+j*114,y+42),(x+j*80,y+52)]
    for delta in [0,4]:
     pp=[(a,b+delta) for a,b in path]
     pen.line(pp,'#2b2630',3);pen.line(pp,'#72534a',1)
 # Navigation and art share the same silhouettes. Retain the broken rock formations.
 import expedition_art as old
 old.im=floor;old.d=pen
 old.R.seed(127)
 for _ in range(1350):
  x=r.randrange(50,W-50);y=r.randrange(60,H-35)
  if solid[y,x] or (not cave and ~solid[y-40,x] and r.random()<.65):continue
  if solid[y-1,x] or rim[y+15,x]>0 or solid[y-45,x]:continue
  radius=r.randrange(15,45)
  if solid[y-15,x-radius] or solid[y-15,x+radius]:continue
  old.cliff(x,y,radius,r.randrange(20,57),cave)
 floor.save(prefix+'.png')