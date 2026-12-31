import sys; sys.path.insert(0,'/tmp/w/bl'); from fig import *
sc=temiz()
kl=[('idle',4),('smash',92),('serve_bh',432),('net',1022),('jump',895),('karsila',1360),('yorgun',930),('serve',300)]
for i,(n,k) in enumerate(kl[:1]): u,a=figur('oyuncak',k)
dg=bpy.context.evaluated_depsgraph_get()
import mathutils
mn=Vector((9,9,9));mx=-mn
for o in bpy.data.objects:
    if o.type=='MESH':
        e=o.evaluated_get(dg)
        for c in e.bound_box:
            p=o.matrix_world@Vector(c); mn=Vector(map(min,mn,p));mx=Vector(map(max,mx,p))
print('BBOX',mn,mx,[b.name for b in a.pose.bones])
ayar(300,420,24,True,'#8FB4FF',.6)
isik('a','AREA',(-3,-4,5),(0,0,.8),400,'#FFF3E0',3); isik('b','AREA',(3,2,3),(0,0,1),300,'#7DBEFF',2)
h=(mn+mx)/2; H=mx.z-mn.z
kam((h.x,h.y-6*H,h.z+.6*H),h,85)
import numpy as np
for n,k in kl:
    sc.frame_set(k); ciz(f'/tmp/w/out/t_{n}.png')
