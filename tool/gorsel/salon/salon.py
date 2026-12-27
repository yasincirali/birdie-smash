import sys; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fig import *; from arma import orgu,egri,lk,metal,tuytop
import random
LIMON='#C9EE4B'; ORK='#D06BFF'
def isikli(ad,h,g):
    m=bpy.data.materials.new(ad); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(0,0,0,1); b.inputs['Emission Color'].default_value=(*lin(h),1); b.inputs['Emission Strength'].default_value=g; return m
def silindir(ad,r,h,z,m,yer=(0,0),n=96,pah=.02):
    bpy.ops.mesh.primitive_cylinder_add(vertices=n,radius=r,depth=h,location=(yer[0],yer[1],z)); o=bpy.context.object; o.name=ad; o.data.materials.append(m)
    d=o.modifiers.new('p','BEVEL'); d.width=pah; d.segments=3; d.limit_method='ANGLE'; bpy.ops.object.shade_smooth_by_angle(); return o
def podyum(x,y,renk,ad='pod'):
    g=mat('pg'+ad,None,'#1A3E93',.32,metal=.1); k=mat('pk'+ad,None,'#0C2256',.4)
    silindir(ad+'a',.62,.10,.05,k,(x,y)); silindir(ad+'b',.52,.08,.14,g,(x,y))
    for r,z,w in ((.625,.075,.012),(.53,.165,.009)):
        bpy.ops.mesh.primitive_torus_add(major_radius=r,minor_radius=w,location=(x,y,z),major_segments=128,minor_segments=8); bpy.context.object.data.materials.append(isikli('hl'+ad,renk,5))
def tribun():
    rnd=random.Random(4); kol=[mat('kl%d'%i,None,h,.6) for i,h in enumerate(('#1C3A80','#182F6A','#24489A','#13275C'))]; bas=mat('ba',None,'#0B1C48',.7)
    v,f=[],[]; kolt=[([],[]) for _ in kol]
    def kutu(P,c,a,s):
        v,f=P; b=len(v); ca,sa=math.cos(a),math.sin(a)
        for dx in(-1,1):
            for dy in(-1,1):
                for dz in(-1,1): x,y=dx*s[0],dy*s[1]; v.append((c[0]+x*ca-y*sa,c[1]+x*sa+y*ca,c[2]+dz*s[2]))
        f+=[tuple(b+i for i in q) for q in((0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3))]
    for t in range(18):
        R_=6.2+t*.34; z=.98+t*.235+(.55 if t>8 else 0); n=int(R_*13)
        for i in range(n):
            a=math.radians(10)+math.radians(160)*i/(n-1)
            if abs(math.sin(a*6.5))<.10: continue
            c=(R_*math.cos(a),R_*math.sin(a)-1.2,z); kutu(kolt[rnd.randrange(4)],(c[0],c[1],c[2]),a+math.pi/2,(.092,.03,.105))
        kutu((v,f),(0,0,-9),0,(.01,.01,.01))
        for i in range(48):
            a=math.radians(6)+math.radians(168)*i/47; kutu((v,f),((R_-.1)*math.cos(a),(R_-.1)*math.sin(a)-1.2,z-.20),a+math.pi/2,(R_*.034,.18,.08))
    orgu('bas',v,f,bas); [orgu('ko',a,b,m) for (a,b),m in zip(kolt,kol)]
    # led şerit iki kat arasında
    v,f=[],[]
    for i in range(60):
        a=math.radians(6)+math.radians(168)*i/59; R_=6.2+8.5*.34; kutu((v,f),((R_)*math.cos(a),R_*math.sin(a)-1.2,3.27),a+math.pi/2,(R_*.0255,.03,.10))
    orgu('led',v,f,isikli('led','#4F78E8',.75))
    # çatı makasları ve spotlar
    mk=mat('mk',None,'#0A1A44',.5); sp=isikli('sp','#EAF2FF',16)
    for y,z in ((3.2,6.1),(5.2,6.6)):
        for dz in (0,.35):
            bpy.ops.mesh.primitive_cylinder_add(radius=.05,depth=14,location=(0,y,z+dz),rotation=(0,math.pi/2,0)); bpy.context.object.data.materials.append(mk)
        for i in range(-6,7):
            bpy.ops.mesh.primitive_uv_sphere_add(radius=.075,location=(i*.62,y-.1,z-.12)); bpy.context.object.data.materials.append(sp)
def zemin():
    kort=mat('kort',None,'#1A479F',.26); cz=mat('cz',None,'#DCE8FF',.4); bpy.ops.mesh.primitive_plane_add(size=30,location=(0,0,-.002)); bpy.context.object.data.materials.append(mat('dis',None,'#0D2560',.3))
    bpy.ops.mesh.primitive_cube_add(size=1,location=(0,1.2,-.001)); o=bpy.context.object; o.scale=(5.2,7.4,.004); o.data.materials.append(kort)
    for x,y,w,h in ((-2.45,1.2,.05,7.1),(2.45,1.2,.05,7.1),(0,1.2,.045,7.1),(0,-2.3,4.95,.05),(0,4.72,4.95,.05),(0,3.4,4.95,.045)):
        bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y,.003)); o=bpy.context.object; o.scale=(w,h,.004); o.data.materials.append(cz)
def file(y=1.75):
    tel=mat('ft',None,'#0A1738',.8); bant=mat('fb',None,'#F2F6FF',.6); dr=mat('fd',None,'#C9EE4B',.4)
    for i in range(121):
        x=-2.6+5.2*i/120; bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y,1.03)); o=bpy.context.object; o.scale=(.006,.006,.62); o.data.materials.append(tel)
    for i in range(15):
        bpy.ops.mesh.primitive_cube_add(size=1,location=(0,y,.73+.6*i/14)); o=bpy.context.object; o.scale=(5.2,.006,.006); o.data.materials.append(tel)
    bpy.ops.mesh.primitive_cube_add(size=1,location=(0,y,1.35)); o=bpy.context.object; o.scale=(5.2,.02,.065); o.data.materials.append(bant)
    for x in (-2.62,2.62): bpy.ops.mesh.primitive_cylinder_add(radius=.035,depth=1.40,location=(x,y,.70)); bpy.context.object.data.materials.append(dr)
def salonisik():
    isik('anahtar','AREA',(-2.6,-4.6,4.6),(0,0,.9),330,'#FFF1DC',2.4); isik('sagarka','AREA',(3.4,2.4,3.0),(.5,0,1),260,'#B77BFF',1.6); isik('solarka','AREA',(-3.4,2.4,3.0),(-.5,0,1),260,'#7DBEFF',1.6)
    isik('ts1','SPOT',(-1.2,1.0,6),(-.72,0,0),900,'#EAF2FF',.6,24,.5); isik('ts2','SPOT',(1.2,1.0,6),(.72,0,0),900,'#EAF2FF',.6,24,.5)
    isik('tribun','AREA',(0,1.0,6.5),(0,7,2),520,'#86A6F0',6)
KX=.70
def kamera1(): return kam((0,-6.4,1.62),(0,0,1.10),62)
W1,H1=1206,1410
