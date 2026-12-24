# Yere çarpan topun kaldırdığı toz: yayılan ve aşınan küme (8 kare). Küreler gürültüyle yontulur, üst yüz açık alt yüz gölgeli: ışık değil madde.
import sys; import os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from ortak import *
v=int(sys.argv[sys.argv.index('--')+1]) if '--' in sys.argv else 0
s=sahne(256,32,2.5); m=mat('t',(.90,.90,.88),1,.0); rnd=random.Random(11+v); P=[]
n=9
for i in range(n):
    a=rnd.uniform(0,2*math.pi); u=rnd.uniform(.2,1); P.append((math.cos(a)*u,rnd.uniform(-.5,.5),abs(math.sin(a))*u*.6,rnd.uniform(.24,.50),rnd.uniform(0,.45),Vector((rnd.uniform(0,9),rnd.uniform(0,9),rnd.uniform(0,9)))))
for k in range(8):
    t=(k+.6)/8; e=1-(1-t)**2.6; objs=[]
    for x,y,z,r,g,of in P:
        yas=max(0,(t-g)/(1-g)) if t>g else 0; R=r*(.45+1.0*min(1,t*3.2))*(1-yas**2.2)
        if R<.02: continue
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=5,radius=1); o=bpy.context.object; o.data.materials.append(m)
        for vt in o.data.vertices:
            d=vt.co.normalized(); w=noise.noise(d*1.15+of+Vector((0,0,t*.7)))*.30+noise.noise(d*2.3+of)*.07; vt.co=d*(1+w-.9*yas*max(0,noise.noise(d*1.5+of*2)+.25))
        for p in o.data.polygons: p.use_smooth=True
        o.scale=(R,R,R*.86); o.location=(x*(.25+.75*e)*.86,y,-.45+z*(.3+.8*e)+R*.3); objs.append(o)
    ciz(s,f'{CIK}/toz{v}_{k}.png')
    for o in objs: bpy.data.objects.remove(o)
