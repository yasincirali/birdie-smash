import sys; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fig import *
import bmesh
def lk(o): bpy.context.scene.collection.objects.link(o); return o
def egri(ad,pts,m,ext=.05,bev=.02,res=3,kapali=True,dolu=True,z=0):
    """2B çokgen → kalın, pahlı levha (XZ düzleminde, kalınlık Y)."""
    c=bpy.data.curves.new(ad,'CURVE'); c.dimensions='2D' if dolu else '3D'; sp=c.splines.new('POLY'); sp.points.add(len(pts)-1)
    for p,(x,y) in zip(sp.points,pts): p.co=(x,y,0,1)
    sp.use_cyclic_u=kapali; c.extrude=ext if dolu else 0; c.bevel_depth=bev; c.bevel_resolution=res; c.fill_mode='BOTH' if dolu else 'FULL'
    o=lk(bpy.data.objects.new(ad,c)); o.rotation_euler=(math.pi/2,0,0); o.location=(0,z,0); c.materials.append(m); return o
def kalkan(k=1,dy=0,n=26):
    """Üstü ortada hafif sivri, yanları içe kavisli arma kalkanı."""
    P=[(0,1.0),(.34,.86),(.72,.90),(.86,.80)]
    q=[]
    def bez(a,b,c,d,n):
        for i in range(n):
            t=i/n; u=1-t; q.append((u**3*a[0]+3*u*u*t*b[0]+3*u*t*t*c[0]+t**3*d[0], u**3*a[1]+3*u*u*t*b[1]+3*u*t*t*c[1]+t**3*d[1]))
    bez((0,1.02),(.22,.86),(.5,.80),(.84,.88),n); bez((.84,.88),(.80,.55),(.90,.30),(.84,-.02),n); bez((.84,-.02),(.76,-.52),(.36,-.86),(0,-1.12),n)
    sol=[(-x,y) for x,y in reversed(q[1:])]
    return [(x*k,y*k+dy) for x,y in q+[(0,-1.12)]+sol]
def metal(ad,h,r=.28,c=0): 
    m=mat(ad,None,h,r,metal=1); m.node_tree.nodes['Principled BSDF'].inputs['Coat Weight'].default_value=c; return m
def mine(ad,h1,h2):   # emaye yüz: aşağı doğru koyulaşan, cilalı
    m=mat(ad,None,h1,.35); nt=m.node_tree; b=nt.nodes['Principled BSDF']; b.inputs['Coat Weight'].default_value=.6; b.inputs['Coat Roughness'].default_value=.12
    g=nt.nodes.new('ShaderNodeNewGeometry'); s=nt.nodes.new('ShaderNodeSeparateXYZ'); r=nt.nodes.new('ShaderNodeMapRange'); r.inputs[1].default_value=-1; r.inputs[2].default_value=1
    x=nt.nodes.new('ShaderNodeMix'); x.data_type='RGBA'; x.inputs[6].default_value=(*lin(h2),1); x.inputs[7].default_value=(*lin(h1),1)
    nt.links.new(g.outputs['Position'],s.inputs[0]); nt.links.new(s.outputs['Z'],r.inputs[0]); nt.links.new(r.outputs[0],x.inputs[0]); nt.links.new(x.outputs[2],b.inputs['Base Color']); return m
def tuytop(yer=(0,0,0),olc=1,egik=(0,0,0),tuy='#FFFFFF',bant='#C9EE4B',mantar='#F4EBD6',n=14):
    """Gerçek tüy top: yarım küre mantar, limon bant, birbirine binen n tüy, sap ve iki ip halkası. Mantar aşağıda."""
    kok=lk(bpy.data.objects.new('tt',None)); mt=mat('tuy',None,tuy,.7); mt.node_tree.nodes['Principled BSDF'].inputs['Subsurface Weight'].default_value=.15; ms=mat('sap',None,'#E9E3D0',.5); mk=mat('mantar',None,mantar,.6); mb=mat('bnt',None,bant,.5); mi=mat('ip',None,'#D9DEE8',.7)
    def ekle(o): o.parent=kok; return o
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=.29,location=(0,0,-.62)); o=bpy.context.object; o.scale=(1,1,.95); o.data.materials.append(mk); bpy.ops.object.shade_smooth(); ekle(o)
    bpy.ops.mesh.primitive_cylinder_add(vertices=48,radius=.297,depth=.13,location=(0,0,-.50)); o=bpy.context.object; o.data.materials.append(mb); bpy.ops.object.shade_smooth(); ekle(o)
    v=[];f=[];sv=[];sf=[]
    for k in range(n):
        a=2*math.pi*k/n; ra=lambda t:.20+.50*t; z=lambda t:-.45+1.30*t
        U=16; b0=len(v)
        for i in range(U+1):
            t=.30+.70*i/U; u=i/U; w=.158*(math.sin(math.pi*min(1,.16+.70*u))**.6)*(1 if u<.86 else math.sqrt(max(0,1-((u-.86)/.14)**2))*.75+.25)
            for j in (-1,-.5,0,.5,1):
                r=ra(t)+.018*(1-j*j)+j*.022; an=a+j*w/ra(t); v.append((math.cos(an)*r,math.sin(an)*r,z(t)+(-.05*abs(j) if i==U else 0)))
        for i in range(U):
            for j in range(4): p=b0+i*5+j; f.append((p,p+1,p+6,p+5))
        b1=len(sv); d=.014
        for i in range(9):
            t=i/8*.98; r=ra(t)+.03; w=d*(1-.6*t)
            for x,y in ((-w,0),(0,w),(w,0),(0,-w)): sv.append((math.cos(a)*(r+y)-math.sin(a)*x,math.sin(a)*(r+y)+math.cos(a)*x,z(t)))
        for i in range(8):
            for j in range(4): sf.append((b1+i*4+j,b1+i*4+(j+1)%4,b1+(i+1)*4+(j+1)%4,b1+(i+1)*4+j))
    for ad,vv,ff,m,so in (('kanat',v,f,mt,.006),('saplar',sv,sf,ms,0)):
        me=bpy.data.meshes.new(ad); me.from_pydata(vv,[],ff); me.materials.append(m); [setattr(p,'use_smooth',True) for p in me.polygons]; o=lk(bpy.data.objects.new(ad,me)); ekle(o)
        if so: md=o.modifiers.new('s','SOLIDIFY'); md.thickness=so
    for t in (.10,.24):
        bpy.ops.mesh.primitive_torus_add(major_radius=.20+.50*t+.03,minor_radius=.011,location=(0,0,-.45+1.3*t),major_segments=48,minor_segments=6); o=bpy.context.object; o.data.materials.append(mi); ekle(o)
    kok.location=yer; kok.scale=(olc,)*3; kok.rotation_euler=[math.radians(x) for x in egik]; return kok
LIG=[('bronz','#C8793A','#8A4A1E','#6E3512'),('gumus','#C9D5E6','#51658F','#2A3963'),('altin','#F2B632','#2459C4','#0E2C78'),('platin','#8FE6DA','#157A78','#0A3E4A'),('elmas','#9CCBFF','#3A62E0','#1B2C94'),('sampiyon','#FFC63A','#8E2FC4','#43106E')]
def orgu(ad,v,f,m,duz=False,kal=0):
    me=bpy.data.meshes.new(ad); me.from_pydata(v,[],f); me.materials.append(m); o=lk(bpy.data.objects.new(ad,me))
    if duz: [setattr(p,'use_smooth',True) for p in me.polygons]
    if kal: d=o.modifiers.new('s','SOLIDIFY'); d.thickness=kal; d.offset=1
    return o
def cerceve(m,prof,dy=0):
    """Kalkan çizgisini izleyen döküm kenar: prof = [(ölçek, derinlik)], köşeler gönyeli."""
    v=[];f=[];n=None
    for k,z in prof:
        P=kalkan(k); n=len(P); c=(1-k)*-.06; v+=[(x,z,y+c+dy) for x,y in P]
    for r in range(len(prof)-1):
        for i in range(n): f.append((r*n+i,r*n+(i+1)%n,(r+1)*n+(i+1)%n,(r+1)*n+i))
    o=orgu('cer',v,f,m); return o
def kanat(m,m2,n,z=.10):
    for s in (-1,1):
        for i in range(n):
            L=1.36-.25*i; W=.40-.04*i; a=math.radians(36-18*i); kx,ky=.50,.46-.33*i; N=18; v=[];f=[]
            for k in range(N+1):
                t=k/N; bel=.24*L*t*t; pr=(.55+.45*math.sin(math.pi*min(1,.15+t*.8)))*(math.sqrt(max(0,1-((t-.80)/.20)**2)) if t>.80 else 1)
                for j,(yy,dd) in enumerate(((W*.52*pr,0),(0,-.085*(1-.5*t)),(-W*.48*pr,0))):
                    x=L*t; y=bel+yy; v.append((s*(kx+x*math.cos(a)-y*math.sin(a)),z+.055*i+dd,ky+x*math.sin(a)+y*math.cos(a)))
            for k in range(N):
                for j in (0,1): p=k*3+j; q=(p,p+3,p+4,p+1); f.append(q if s>0 else q[::-1])
            o=orgu('kn',v,f,m,False,.05)
            o.data.materials.append(m2)
            for q,pl in enumerate(o.data.polygons):
                if q%2==1: pl.material_index=1
def arma(i,dolu=5):
    if i<0: ad,ke,y1,y2='yerlesme','#7F9BD6','#1C3F8E','#0C1F52'
    else: ad,ke,y1,y2=LIG[i]
    mk=metal('kenar',ke,.24); mk2=metal('kenar2',ke,.42); koyu=metal('arka','#16224A' if i<0 else ke,.5)
    egri('arka',kalkan(1.02),koyu,.07,.05,3,z=.10); cerceve(mk,[(1.10,.10),(1.10,.0),(1.055,-.085),(.985,-.10),(.93,-.05),(.92,.06)])
    egri('yuz',kalkan(.93),mine('mine',y1,y2),.02,.05,4,z=.04); egri('ickenar',kalkan(.80,.0),mk2,0,.018,2,dolu=False,z=-.035)
    if i>=1:
        for k in range(min(i,2)):
            y=-.60-.19*k; w=.44-.13*k; egri('ch',[(-w,y+.16),(0,y),(w,y+.16),(w,y+.05),(0,y-.11),(-w,y+.05)],mk,.02,.018,2,z=-.05)
    if i>=3: kanat(metal('k1','#F2F6FF' if i<5 else '#FFD766',.22),metal('k2','#B9D0EE' if i<5 else '#D9921E',.3),3)
    if i==4:
        bpy.ops.mesh.primitive_cone_add(vertices=8,radius1=.27,radius2=.17,depth=.10,location=(0,-.02,1.27)); g1=bpy.context.object; bpy.ops.mesh.primitive_cone_add(vertices=8,radius1=0.0,radius2=.27,depth=.30,location=(0,-.02,1.07)); g2=bpy.context.object
        md=mat('tas',None,'#BFE4FF',.03,metal=.35); md.node_tree.nodes['Principled BSDF'].inputs['Coat Weight'].default_value=1
        for g in (g1,g2): g.data.materials.append(md)
    if i==5:
        w=.50; pts=[(-w,.98),(w,.98),(w*1.2,1.50),(w*.56,1.24),(0,1.64),(-w*.56,1.24),(-w*1.2,1.50)]
        egri('tac',pts,mk,.05,.035,3,z=.0)
        for x,y in ((-w*1.16,1.55),(0,1.70),(w*1.16,1.55)):
            bpy.ops.mesh.primitive_uv_sphere_add(radius=.075,location=(x,0,y)); bpy.context.object.data.materials.append(mk); bpy.ops.object.shade_smooth()
        for x in (-.26,0,.26):
            bpy.ops.mesh.primitive_uv_sphere_add(radius=.055,location=(x,-.08,1.13)); bpy.context.object.data.materials.append(mat('t',None,'#C9EE4B',.1)); bpy.ops.object.shade_smooth()
    tuytop((0,-.38,.10 if i>=1 else 0),.66 if i<1 else .60,(14,0,0),bant='#C9EE4B' if i>=0 else '#9DB4E8',tuy='#DDE3F2' if i>=0 else '#8FA6D8',mantar='#F4EBD6' if i>=0 else '#A9B9DE')
def ortam():
    W=bpy.context.scene.world; nt=W.node_tree; bg=nt.nodes['Background']; tc=nt.nodes.new('ShaderNodeTexCoord'); sx=nt.nodes.new('ShaderNodeSeparateXYZ'); cr=nt.nodes.new('ShaderNodeValToRGB'); mr=nt.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=-1; mr.inputs[2].default_value=1
    ad=nt.nodes.new('ShaderNodeMath'); ad.operation='MULTIPLY_ADD'; ad.inputs[1].default_value=.35
    nt.links.new(tc.outputs['Generated'],sx.inputs[0]); nt.links.new(sx.outputs['X'],ad.inputs[0]); nt.links.new(sx.outputs['Z'],ad.inputs[2]); nt.links.new(ad.outputs[0],mr.inputs[0]); nt.links.new(mr.outputs[0],cr.inputs[0]); nt.links.new(cr.outputs[0],bg.inputs[0]); bg.inputs[1].default_value=1
    e=cr.color_ramp; e.elements[0].position=.0; e.elements[0].color=(.05,.07,.2,1); e.elements[1].position=1; e.elements[1].color=(.8,.9,1,1)
    for p,c in ((.34,(.10,.14,.34,1)),(.44,(.75,.70,.66,1)),(.52,(1.0,1.0,1.0,1)),(.60,(.38,.46,.70,1)),(.80,(.30,.42,.75,1))): x=e.elements.new(p); x.color=c
def armaisik():
    ortam()
    isik('ust','AREA',(-2.2,-5,5),(0,0,.2),520,'#FFFFFF',3); isik('yan','AREA',(4.5,-3,1),(0,0,0),230,'#8FC2FF',2.5); isik('alt','AREA',(-1,-4,-4),(0,0,0),90,'#FFE2B0',3); isik('serit','AREA',(-5,-2,1.5),(0,0,0),260,'#FFFFFF',1.2)
if __name__=='__main__':
    B=int(sys.argv[1]); w=[int(x) for x in sys.argv[2].split(',')]
    for i in w:
        temiz(); ayar(B,B,48 if B<600 else 96,True,'#5C7FD0',.55); arma(i); armaisik(); h=.22 if i==5 else .10 if i==4 else -.03
        kam((0,-9,h+.7),(0,0,h),60,3.55 if i>=3 else 2.75); ciz(f'/tmp/salon/out/arma_{i}.png')
