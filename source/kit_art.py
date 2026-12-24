"""Additional combat PNGs only. Existing weapon and actor sheets are untouched."""
from PIL import Image, ImageDraw
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'art'/'combat'
icons=Image.new('RGBA',(16*10,32))
for row in range(2):
    p=['#211f1d','#fffbed'][row]
    for i in range(10):
        a=Image.new('RGBA',(16,16))
        d=ImageDraw.Draw(a)
        def line(*ps,w=2): d.line(ps,p,w)
        def fill(*ps): d.polygon(ps,p)
        def cut(*ps): d.polygon(ps,(0,0,0,0))
        if i==0:
            line((1,14),(11,4));fill((6,5),(15,0),(11,9),(10,5))
            line((1,8),(6,3),w=1);line((8,14),(13,9),w=1)
        if i==1:
            d.arc((0,3,15,12),-42,185,p,3)
            fill((2,1),(6,6),(0,7))
            line((4,14),(11,2),w=2)
        if i==2:
            line((2,15),(10,2));fill((5,0),(12,2),(15,5),(12,10),(7,7),(5,4))
        if i==3:
            line((4,11),(10,1));fill((5,1),(12,1),(15,5),(12,9),(8,6))
            line((0,10),(4,5),w=1);line((5,15),(9,10),w=1)
        if i==4:
            line((5,1),(10,1));fill((6,3),(9,3),(9,5),(13,9),(13,12),(10,15),(5,15),(2,12),(2,9),(6,5))
            cut((5,9),(10,9),(10,10),(5,10));cut((7,7),(8,7),(8,12),(7,12))
        if i==5:
            fill((0,2),(4,6),(1,6));fill((15,2),(11,6),(14,6))
            line((1,5),(3,11),(12,11),(14,5))
            fill((4,5),(7,9),(4,11));fill((11,5),(8,9),(11,11))
            line((3,14),(12,14))
        if i==6:
            fill((4,1),(6,1),(8,4),(10,1),(12,1),(15,4),(12,7),(12,14),(8,15),(3,14),(3,7),(0,4))
            cut((7,6),(8,6),(8,13),(7,13))
        if i==7:
            line((1,8),(6,13),(15,3),w=3)
        if i==8:
            line((6,2),(1,7),(6,12));line((1,7),(12,7),(14,10),(14,13))
        if i==9:
            d.rounded_rectangle((1,4,14,14),2,p);d.rectangle((5,1,10,4),outline=p,width=2)
            cut((2,8),(13,8),(13,9),(2,9));d.rectangle((7,8,8,10),p)
        icons.paste(a,(i*16,row*16))
icons.save(out/'kit.png')
a=Image.new('RGBA',(80,14))
for i in range(4):
    d=ImageDraw.Draw(a)
    x=10+i*20
    d.ellipse((x-8,6,x+8,12),'#3e342b')
    d.ellipse((x-6,6,x+6,10),'#b17c43')
    d.ellipse((x-3,7,x+3,9),'#ffce67')
    for s in [-1,1]:
        for h in [0,3]:
            tip=x+s*[8,6,3,1][i];y=2+h-(i>1)
            d.line((x+s*5,8+h,tip,y),'#272536',3)
            d.line((x+s*5,7+h,tip,y),'#c2c0ae')
            d.line((tip,y,tip-s*3,y+1),'#fff3d2')
a.save(out/'snare.png')

# Thrust trail, in the two 2:1 slopes. Reflect horizontally for the other axes.
trail=Image.new('RGBA',(112*8,64*3))
for f in range(8):
    for row in range(3):
        a=Image.new('RGBA',(112,64))
        d=ImageDraw.Draw(a)
        light='#fffae0'
        warm='#ffca68'
        if row<2:
            start,end=[(5,8),(4,14),(5,25),(7,38),(12,48),(23,48),(34,49),(44,49)][f]
            slope=-1 if row==0 else 1
            for i in range(start,end):
                x=56+i;y=32+slope*(i//2)
                d.point((x,y),light)
                if f<6 and i>start+3:d.point((x,y+1),warm)
                if f in (2,3,4,5) and i%17>8:d.point((x,y-3),'#fff6d685')
            if f in (2,3,4,5):
                x=56+end;y=32+slope*(end//2)
                d.line((x-3,y,x+2,y),light);d.line((x,y-2,x,y+2),light)
        else:
            for arc in ['25,30 18,27 14,23 17,21','16,33 9,29 8,24 13,20 24,17','36,43 21,41 13,38 8,33 9,29','70,46 50,47 31,44 16,39 11,35','94,39 82,44 67,47 40,46 29,44','101,26 100,34 93,39 78,44 62,46','86,17 96,21 101,27 99,33 92,38','84,17 94,21 99,26'][f:f+1]:
                points=[tuple(map(int,v.split(','))) for v in arc.split()]
                d.line(points,light,2)
                d.line([(x,y+2) for x,y in points[1:]],warm)
        trail.paste(a,(112*f,64*row))
trail.save(out/'spear_fx.png')

