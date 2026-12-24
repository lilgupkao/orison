"""Build a pool of reachable clearings. Runtime picks sites using the saved world seed."""
from pathlib import Path
import numpy as np
from PIL import Image
from scipy.ndimage import minimum_filter,label
root=Path(__file__).resolve().parents[1]/"art"
ox,oy=1152,792
walk=minimum_filter(np.asarray(Image.open(root/'frontier/barriers.png'))==0,(5,13))
def rows(name):
    for line in (root/name).read_text().splitlines():
        if line and not line.startswith('#'):
            n,x,y,k=line.split()
            yield n,int(x)+ox,int(y)+oy,int(k)
for n,x,y,k in rows("layout.txt"):
    if n in ('trees','schist','columns'):
        r=dict(trees=7,schist=8,columns=11)[n]
        walk[y-r//2-1:y+r//2+2,x-r:x+r+1]=False
for n,x,y,k in rows("frontier/places.txt"):
    if n=='house': walk[y-39:y+40,x-75:x+76]=False
net,_=label(walk)
sites=minimum_filter(net==net[396+oy,576+ox],(29,77))
def block(x,y,w,h):
    sites[max(0,y-h):y+h+1,max(0,x-w):x+w+1]=False
for n,x,y,k in rows("frontier/places.txt"):
    if n in ('trees','needle','debris','schist'):block(x,y,46,23)
    if n in ('boat','rail','arch','spire','crown','wire','hulk','wreck','cistern'):block(x,y,96,60)
    if n=='house':block(x,y,145,105)
    if n=='patrol':
        l,t=max(0,x-191),max(0,y-120)
        r,b=min(x+192,sites.shape[1]),min(y+121,sites.shape[0])
        Y,X=np.ogrid[t:b,l:r]
        sites[t:b,l:r]&=(X-x)**2+((Y-y)*1.6)**2>191**2
rng=np.random.default_rng(14)
with (root/'camp/sites.txt').open('w') as file:
    for i in range(20):
        left=(i%5)*844;top=i//5*594
        yy,xx=np.where(sites[top:top+594,left:left+844])
        print(i,len(yy))
        for j in rng.choice(len(yy),size=min(len(yy),120),replace=False):
            print(i,xx[j]+left-ox,yy[j]+top-oy,file=file)