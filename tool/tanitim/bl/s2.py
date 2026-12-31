import sys; sys.path.insert(0,'/tmp/w/bl'); from salon import *; import arma as A
# Yön 2: lig merdiveni. Altı basamak zikzak yükselir; her basamağın yüzü ligin rengi, arkasında o ligin arması dikili.
ol=float(sys.argv[2]); ne=sys.argv[1]; W,H=int(1206*ol),int(1800*ol)
YUZ=['#8A4A1E','#51658F','#2459C4','#157A78','#3A62E0','#8E2FC4']; KEN=['#C8793A','#C9D5E6','#F2B632','#8FE6DA','#9CCBFF','#FFC63A']
def yer(i): return ((-.80,.80,-.80,.80,-.80,0)[i], .95*i, .64*i)
def sahne2(arka=True):
    for i in range(6):
        x,y,z=yer(i); w=1.52 if i<5 else 2.0
        govde=mat('g%d'%i,None,'#14357F',.45); ust=mat('u%d'%i,None,YUZ[i],.35); ken=metal('k%d'%i,KEN[i],.25)
        bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y+.12,z/2-3.0+.0)); o=bpy.context.object; o.scale=(w,.92,z+6.0); d=o.modifiers.new('b','BEVEL'); d.width=.05; d.segments=4; o.data.materials.append(govde)
        bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y+.12,z+.03)); o=bpy.context.object; o.scale=(w+.05,.97,.08); d=o.modifiers.new('b','BEVEL'); d.width=.035; d.segments=4; o.data.materials.append(ken)
        bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y+.12,z+.055)); o=bpy.context.object; o.scale=(w-.07,.85,.06); d=o.modifiers.new('b','BEVEL'); d.width=.02; d.segments=3; o.data.materials.append(ust)
        if i==(0 if ne=='bg0' else 2): # bulunduğun basamak: limon ışık
            bpy.ops.mesh.primitive_cube_add(size=1,location=(x,y+.12,z-.035)); o=bpy.context.object; o.scale=(w+.07,.99,.03); o.data.materials.append(isikli('lm',LIMON,7))
    for i in range(6):
        once=set(bpy.data.objects); A.arma(i); x,y,z=yer(i); s=(.36,.36,.36,.40,.42,.62)[i]
        u=lk(bpy.data.objects.new('ar%d'%i,None))
        for o in [o for o in bpy.data.objects if o not in once and o is not u and o.parent is None]: o.parent=u
        dx=(-.30,.30,-.42,.0,.0,0)[i]; u.location=(x+dx,y+.34,z+.09+1.14*s); u.scale=(s,)*3
    wn=mat('arkaplan',None,'#0E2A6B',.9)
def isik2():
    isik('a','AREA',(-4,-4,7),(0,2.5,1.8),900,'#FFF1DC',4); isik('b','AREA',(5,1,5),(0,3,2),520,'#8FA8FF',3); isik('t','SPOT',(0,2.2,9),(0,4.9,3.4),1500,'#FFE9B8',.6,26,.6); isik('al','AREA',(0,-5,1),(0,0,0),160,'#7DBEFF',4)
def kam2(): return kam((0,-9.6,4.5),(0,1.9,1.86),62)
if ne.startswith('bg'):
    temiz(); ayar(W,H,28 if ol<.5 else 80,False,'#0F2C70',.8); A.ortam(); bpy.context.scene.world.node_tree.nodes['Background'].inputs[1].default_value=.30
    sahne2(); isik2(); kam2()
    # derinlik sisi yerine arka duvar
    bpy.ops.mesh.primitive_plane_add(size=60,location=(0,14,0),rotation=(math.pi/2,0,0)); bpy.context.object.data.materials.append(isikli('dv','#123576',1.0))
    ciz(f'/tmp/w/out/s2_{ne}.png')
else:
    P={'hamam':('hamambocegi',1366,'#4FA9E8',10),'atlet':('oyuncak',1366,'#4FA9E8',10)}; t,k,f,y=P[ne.rstrip('0')]
    temiz(); ayar(W,H,28 if ol<.5 else 64,True,'#2A4CA8',.55); x,yy,z=yer(0 if ne.endswith('0') else 2); figur(t,k,forma=f,yon=180+y,yer=(x+.22,yy-.04,z+.09),olcek=1.12)
    bpy.ops.mesh.primitive_plane_add(size=1.4,location=(x,yy+.12,z+.086)); bpy.context.object.is_shadow_catcher=True
    isik2(); isik('on','AREA',(-2.6,-2,4),(x,yy,z+.6),170,'#FFF1DC',2); kam2(); ciz(f'/tmp/w/out/s2_{ne}.png')
