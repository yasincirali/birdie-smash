# Final gecesi salonu. python3 fin.py bg|<kişi> ölçek hava(a|b) [lig]
import sys; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from salon import *; from poz import *; import numpy as np
AC_=36; W2,H2=1206,1500; KX=.61; RT=13.0; YM=-3.5; LIGR={-1:'#8FB4FF',0:'#E08A48',1:'#C9D8F2',2:'#FFC53A',3:'#7FE8DA',4:'#7FC0FF',5:'#C77BFF'}
HAVA={'a':dict(dunya='#0A1E55',dg=.07,sis='#1C46B4',kalabalik=.15,ana='#FFF3E2',huz='#CFE0FF',zem='#081F5A'),
      'b':dict(dunya='#050B22',dg=.03,sis='#3A2A12',kalabalik=.04,ana='#FFF6EA',huz='#FFE3AE',zem='#0B1A44')}
def agkur(ad,V_,F_,mi,mats):
    m=bpy.data.meshes.new(ad); m.from_pydata(V_,[],F_); [m.materials.append(x) for x in mats]; m.polygons.foreach_set('material_index',np.asarray(mi,dtype=np.int32)); m.update(); o=bpy.data.objects.new(ad,m); bpy.context.scene.collection.objects.link(o); return o
def kutuv(s,c=(0,0,0),ust=1.0):
    v=[(c[0]+dx*s[0]*(ust if dz>0 else 1),c[1]+dy*s[1]*(ust if dz>0 else 1),c[2]+dz*s[2]) for dx in(-1,1) for dy in(-1,1) for dz in(-1,1)]; return v,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]
def kure(r,c,n=7,k=5):
    v=[];f=[]
    for i in range(k+1):
        t=math.pi*i/k
        for j in range(n): p=2*math.pi*j/n; v.append((c[0]+r*math.sin(t)*math.cos(p),c[1]+r*math.sin(t)*math.sin(p),c[2]+r*1.12*math.cos(t)))
    for i in range(k):
        for j in range(n): f.append((i*n+j,i*n+(j+1)%n,(i+1)*n+(j+1)%n,(i+1)*n+j))
    return v,f
def birles(p):
    v=[];f=[];g=[]
    for (a,b),m in p: o=len(v); v+=a; f+=[tuple(i+o for i in q) for q in b]; g+=[m]*len(b)
    return np.array(v),f,g
def cubuk3(a,b,r):   # iki nokta arası kutu kol
    a,b=np.array(a,float),np.array(b,float); d=b-a; L=np.linalg.norm(d); d/=L; u=np.cross(d,(0,1,0)); u/=np.linalg.norm(u); w=np.cross(d,u); v=[]
    for e in (a,b):
        for x,y in((-1,-1),(1,-1),(1,1),(-1,1)): v.append(tuple(e+u*x*r+w*y*r))
    return v,[(0,1,2,3),(7,6,5,4),(0,4,5,1),(1,5,6,2),(2,6,7,3),(3,7,4,0)]
def seyirci():
    rnd=random.Random(11); GOM=['#2E62C8','#E7ECF8','#C43A4A','#E0A92E','#27356B','#3FA08A','#7C4BC0','#D8DEEC','#1E2A52','#E27A3A']; TEN=['#E8B48E','#C58A60','#8A5A3C','#F0C6A4']; SAC=['#20160F','#3A2416','#6A4524','#111318']
    mats=[mat('sg%d'%i,None,h,.85) for i,h in enumerate(GOM)]+[mat('st%d'%i,None,h,.7) for i,h in enumerate(TEN)]+[mat('ss%d'%i,None,h,.8) for i,h in enumerate(SAC)]+[mat('kolt',None,'#12275E',.6),mat('bas',None,'#0A1738',.8),isikli('tel','#F4F8FF',9)]
    sb=[]
    for tip in range(6):
        p=[(kutuv((.105,.07,.17),(0,0,.20),.86),0),(kure(.082,(0,-.01,.46)),1),(kure(.086,(0,.012,.475)),2)]
        if tip in(0,1): p+=[(cubuk3((-.13,0,.33),(-.20,-.05,.62),.026),0),(cubuk3((.13,0,.33),(.20,-.05,.62),.026),0),(kure(.034,(-.20,-.05,.65),5,4),1),(kure(.034,(.20,-.05,.65),5,4),1)]
        elif tip==2: p+=[(cubuk3((-.13,0,.33),(-.09,-.16,.40),.026),0),(cubuk3((.13,0,.33),(.09,-.16,.40),.026),0),(kure(.036,(0,-.18,.42),5,4),1)]
        elif tip==3: p+=[(cubuk3((.13,0,.33),(.17,-.06,.66),.026),0),(kure(.034,(.17,-.06,.69),5,4),1),(cubuk3((-.13,0,.33),(-.15,-.03,.10),.026),0)]
        else: p+=[(cubuk3((-.13,0,.33),(-.15,-.06,.10),.026),0),(cubuk3((.13,0,.33),(.15,-.06,.10),.026),0)]
        sb.append(birles(p))
    Vs=[];Fs=[];Mi=[];n=0
    def ekle(v,f,m):
        nonlocal n; Vs.extend(map(tuple,v)); Fs.extend([tuple(i+n for i in q) for q in f]); Mi.extend(m); n+=len(v)
    for t in range(26):
        kat=0 if t<11 else 1; R=RT+t*.62+(1.3 if kat else 0); z=1.25+t*.40+(1.7 if kat else 0); ad=int(R*2*math.radians(AC_)/.36)
        for i in range(ad):
            a=math.radians(-AC_)+math.radians(2*AC_)*(i+.5*(t%2))/ad
            if abs(((a/math.radians(52)+.5)*6)%1-.5)>.465: continue    # merdiven boşlukları
            c=(R*math.sin(a),R*math.cos(a)+YM,z); q=-a; ca,sa=math.cos(q),math.sin(q)
            v,f=kutuv((.135,.035,.17),(0,.13,.14)); v=np.array(v); ekle(np.c_[v[:,0]*ca-v[:,1]*sa+c[0],v[:,0]*sa+v[:,1]*ca+c[1],v[:,2]+c[2]],f,[len(GOM)+8]*6)
            if rnd.random()<.05: continue
            tip=rnd.choice((0,1,2,2,3,4,4,5)); v,f,g=sb[tip]; q=-a+rnd.uniform(-.25,.25); ca,sa=math.cos(q),math.sin(q); s=rnd.uniform(.92,1.10); hz=rnd.uniform(0,.09) if tip in(0,1,3) else 0
            km=[rnd.randrange(len(GOM)),len(GOM)+rnd.randrange(4),len(GOM)+4+rnd.randrange(4)]
            if rnd.random()<.42: km[0]=0 if a<0 else 6    # taraf rengi giyen taraftar
            ekle(np.c_[(v[:,0]*ca-v[:,1]*sa)*s+c[0],(v[:,0]*sa+v[:,1]*ca)*s+c[1],v[:,2]*s+c[2]+hz],f,[km[j] for j in g])
            if tip==2 and rnd.random()<.16: v,f=kutuv((.016,.008,.026),(0,-.23,.45)); v=np.array(v); ekle(np.c_[v[:,0]*ca-v[:,1]*sa+c[0],v[:,0]*sa+v[:,1]*ca+c[1],v[:,2]+c[2]],f,[len(GOM)+10]*6)
        for i in range(56):  # basamak
            a=math.radians(-AC_-2)+math.radians(2*AC_+4)*(i+.5)/56; v,f=kutuv((R*.0130,.32,.20),(0,.05,-.19)); v=np.array(v); q=-a; ca,sa=math.cos(q),math.sin(q); ekle(np.c_[v[:,0]*ca-v[:,1]*sa+R*math.sin(a),v[:,0]*sa+v[:,1]*ca+R*math.cos(a)+YM,v[:,2]+z],f,[len(GOM)+9]*6)
    agkur('seyirci',Vs,Fs,Mi,mats)
def serit(ad,R,z,h,m,a0=-46,a1=46,n=72,merkez=-3.5):
    v=[];f=[]
    for i in range(n+1):
        a=math.radians(a0+(a1-a0)*i/n)
        for dz in(-h/2,h/2): v.append((R*math.sin(a),R*math.cos(a)+merkez,z+dz))
    for i in range(n): f.append((2*i,2*i+2,2*i+3,2*i+1))
    return agkur(ad,v,f,[0]*n,[m])
def makas(y,z,en,r=.028,b=.34):
    cu=bpy.data.curves.new('mk','CURVE'); cu.dimensions='3D'; cu.bevel_depth=r; cu.bevel_resolution=1
    def c(*p): s=cu.splines.new('POLY'); s.points.add(len(p)-1); [setattr(s.points[i],'co',(*q,1)) for i,q in enumerate(p)]
    n=int(en/b)
    for dy in(0,b):
        for dz in(0,b): c((-en/2,y+dy,z+dz),(en/2,y+dy,z+dz))
    for i in range(n):
        x=-en/2+i*b; q=i%2
        for dy in(0,b): c((x,y+dy,z+q*b),(x+b,y+dy,z+(1-q)*b))
        c((x,y+q*b,z),(x+b,y+(1-q)*b,z))
    o=bpy.data.objects.new('mk',cu); bpy.context.scene.collection.objects.link(o); cu.materials.append(bpy.data.materials.get('makas') or mat('makas',None,'#8C9BC4',.35,metal=.8))
def huzme3(yer,hedef,r0,r1,renk,g,boy=None):
    y,h=V(yer),V(hedef); d=(h-y); L=boy or d.length; d.normalize(); bpy.ops.mesh.primitive_cone_add(vertices=64,radius1=r1,radius2=r0,depth=L,end_fill_type='NOTHING',location=y+d*L/2); o=bpy.context.object; o.rotation_euler=(-d).to_track_quat('Z','Y').to_euler()
    m=bpy.data.materials.new('hz'); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); N=nt.nodes.new; out=N('ShaderNodeOutputMaterial'); ad=N('ShaderNodeAddShader'); tr=N('ShaderNodeBsdfTransparent'); em=N('ShaderNodeEmission'); em.inputs[0].default_value=(*lin(renk),1)
    tc=N('ShaderNodeTexCoord'); sx=N('ShaderNodeSeparateXYZ'); nt.links.new(tc.outputs['Generated'],sx.inputs[0]); p=N('ShaderNodeMath'); p.operation='POWER'; nt.links.new(sx.outputs[2],p.inputs[0]); p.inputs[1].default_value=1.9
    lw=N('ShaderNodeLayerWeight'); lw.inputs[0].default_value=.5; iv=N('ShaderNodeMath'); iv.operation='SUBTRACT'; iv.inputs[0].default_value=1; nt.links.new(lw.outputs['Facing'],iv.inputs[1]); p2=N('ShaderNodeMath'); p2.operation='POWER'; nt.links.new(iv.outputs[0],p2.inputs[0]); p2.inputs[1].default_value=2.2
    c=N('ShaderNodeMath'); c.operation='MULTIPLY'; nt.links.new(p.outputs[0],c.inputs[0]); nt.links.new(p2.outputs[0],c.inputs[1]); c2=N('ShaderNodeMath'); c2.operation='MULTIPLY'; nt.links.new(c.outputs[0],c2.inputs[0]); c2.inputs[1].default_value=g
    nt.links.new(c2.outputs[0],em.inputs[1]); nt.links.new(tr.outputs[0],ad.inputs[0]); nt.links.new(em.outputs[0],ad.inputs[1]); nt.links.new(ad.outputs[0],out.inputs[0]); o.data.materials.append(m); o.visible_shadow=False; o.visible_diffuse=False; bpy.ops.object.shade_smooth(); return o
def projektor(yer,hedef,renk,g=30):
    d=(V(hedef)-V(yer)).normalized(); q=d.to_track_quat('Z','Y').to_euler(); k=bpy.data.materials.get('kasa') or mat('kasa',None,'#0B1226',.4)
    bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=.105,depth=.26,location=V(yer)-d*.12,rotation=q); bpy.context.object.data.materials.append(k); bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=.085,depth=.01,location=V(yer)+d*.012,rotation=q); bpy.context.object.data.materials.append(isikli('pj'+renk,renk,g))
def yazi(t,boy,yer,m,font='/tmp/salon/bc.ttf'):
    c=bpy.data.curves.new('y','FONT'); c.body=t; c.size=boy; c.align_x='CENTER'; c.align_y='CENTER'; c.font=bpy.data.fonts.load(font,check_existing=True); o=bpy.data.objects.new('y',c); bpy.context.scene.collection.objects.link(o); o.location=yer; o.rotation_euler=(math.pi/2,0,0); c.materials.append(m); return o
def kup(s,yer,m,pah=0):
    bpy.ops.mesh.primitive_cube_add(size=1,location=yer); o=bpy.context.object; o.scale=s; o.data.materials.append(m)
    if pah: bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); d=o.modifiers.new('b','BEVEL'); d.width=pah; d.segments=3
    return o
def altigen(ad,x,y,r,h,z,m,pah=.02):
    bpy.ops.mesh.primitive_cylinder_add(vertices=6,radius=r,depth=h,location=(x,y,z),rotation=(0,0,0)); o=bpy.context.object; o.name=ad; o.scale=(1,.92,1); o.data.materials.append(m); d=o.modifiers.new('b','BEVEL'); d.width=pah; d.segments=3; return o
def kose(x,y,renk,ad,golge=False,g=1):
    altigen(ad+'a',x,y,.60,.05,.025,mat('ka'+ad,None,'#070F28',.3)); 
    if not golge: altigen(ad+'l',x,y,.575,.022,.058,isikli('kl'+ad,renk,5*g),.004)
    altigen(ad+'u',x,y,.55,.05,.085,mat('ku'+ad,None,'#10255F',.22,metal=.3))
    if not golge:
        altigen(ad+'i',x,y,.40,.004,.1105,isikli('ki'+ad,renk,1.6*g),.001); altigen(ad+'j',x,y,.385,.004,.1122,mat('kj'+ad,None,'#0E2156',.2,metal=.3),.001)
def zemin2(hv,ligr):
    bpy.ops.mesh.primitive_plane_add(size=60); bpy.context.object.data.materials.append(mat('zm',None,hv['zem'],.16,spec=.7)); cz=mat('cz',None,'#EAF1FF',.35)
    for x,y,w,h in((-1.75,3,.045,12),(1.75,3,.045,12),(0,1.35,3.5,.045),(0,8.2,3.5,.05)): kup((w,h,.003),(x,y,.002),cz)
    for s,r in((-1,LIMON),(1,ORK)):     # ortaya koşan ışık okları
        m=isikli('ok%d'%s,r,1.5)
        for i in range(3):
            x=s*(1.28+i*.20); v=[(x,-.62,.004),(x+s*.07,-.62,.004),(x-s*.06,-.44,.004),(x+s*.07,-.26,.004),(x,-.26,.004),(x-s*.13,-.44,.004)]; agkur('ok',v,[(0,1,2,3,4,5)],[0],[m])
def file2():
    tl=mat('ft',None,'#0A1330',.8); bnt=mat('fb',None,'#F6F9FF',.5); dr=mat('fd',None,'#0C1636',.3,metal=.6)
    for i in range(140): kup((.005,.005,.58),(0,.55+i*.055,.96),tl)
    for i in range(12): kup((.005,7.7,.005),(0,4.4,.69+i*.05),tl)
    kup((.028,7.7,.07),(0,4.4,1.27),bnt); kup((.05,.05,1.30),(0,.55,.65),dr,.012)
    kup((.009,.004,1.16),(-.013,.512,.65),isikli('fl',LIMON,2.2)); kup((.009,.004,1.16),(.013,.512,.65),isikli('fo',ORK,2.2))
def sis(y,renk,g,z0=0,h=9):
    m=bpy.data.materials.new('sis'); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); N=nt.nodes.new; o=N('ShaderNodeOutputMaterial'); ad=N('ShaderNodeAddShader'); tr=N('ShaderNodeBsdfTransparent'); em=N('ShaderNodeEmission'); em.inputs[0].default_value=(*lin(renk),1); tc=N('ShaderNodeTexCoord'); s=N('ShaderNodeSeparateXYZ'); nt.links.new(tc.outputs['Generated'],s.inputs[0]); a=N('ShaderNodeMath'); a.operation='SUBTRACT'; a.inputs[0].default_value=1; nt.links.new(s.outputs[1],a.inputs[1]); b=N('ShaderNodeMath'); b.operation='POWER'; nt.links.new(a.outputs[0],b.inputs[0]); b.inputs[1].default_value=1.6; c=N('ShaderNodeMath'); c.operation='MULTIPLY'; nt.links.new(b.outputs[0],c.inputs[0]); c.inputs[1].default_value=g; nt.links.new(c.outputs[0],em.inputs[1]); nt.links.new(tr.outputs[0],ad.inputs[0]); nt.links.new(em.outputs[0],ad.inputs[1]); nt.links.new(ad.outputs[0],o.inputs[0])
    bpy.ops.mesh.primitive_plane_add(size=1,location=(0,y,z0+h/2),rotation=(math.pi/2,0,0)); q=bpy.context.object; q.scale=(40,h,1); q.data.materials.append(m); q.visible_shadow=False; q.visible_diffuse=False
def salon2(hv,ligr,hava,rak=True):
    seyirci(); k=mat('pano',None,'#050B1E',.25); L=isikli('led',ligr,2.0); a_=hava=='a'
    serit('bant1',RT-.5,.70,.95,k); serit('bant1i',RT-.54,1.20,.045,L)
    R=RT+10.6*.62; serit('bant2',R+.55,6.45,.85,k); serit('bant2u',R+.5,6.90,.05,L); serit('bant2a',R+.5,6.02,.05,L)
    for a in(-31.5,-18.9,-6.3,6.3,18.9,31.5): a=math.radians(a); q=RT-.58; o=yazi('BIRDIE SMASH',.50,(q*math.sin(a),q*math.cos(a)+YM,.70),isikli('by','#DCE6FF',.8)); o.rotation_euler=(math.pi/2,0,-a)
    # büyük ekran: içine oyun ligin armasını, sayacı ya da VS'yi koyar
    ex,ey,ez,ew,eh=0,8.6,3.80,3.0,1.56
    kup((ew+.24,.24,eh+.24),(0,ey,ez),k,.06); kup((ew,.02,eh),(0,ey-.13,ez),isikli('ekr','#0A2060',.8))
    for z in(ez-eh/2,ez+eh/2): kup((ew+.05,.03,.045),(0,ey-.14,z),L)
    for x in(-ew/2,ew/2): kup((.045,.03,eh+.05),(x,ey-.14,ez),L)
    for x in(-1.1,1.1): kup((.035,.035,3.5),(x,ey,ez+eh/2+1.75),k)
    for y,z,en in((4.0,3.95,12),(8.9,6.35,20),(13,8.6,28)): makas(y,z,en,.026 if y<5 else .04,.34 if y<5 else .5)
    H=hv['huz']; G=1.0 if a_ else 1.6
    for i,x in enumerate((-2.15,-1.55,-.95,.95,1.55,2.15)):
        if x>0 and not rak: continue
        s=-1 if x<0 else 1; ren=(H,LIMON,H)[i] if x<0 else (H,ORK,H)[i-3]; hd=(s*(KX+(abs(x)-1.55)*.25),.1,0); projektor((x,3.98,3.86),hd,ren,22); huzme3((x,3.98,3.86),hd,.07,.42,ren,1.9*G)
    for i,x in enumerate((-5.6,-4.3,-3.0,3.0,4.3,5.6)):
        if x>0 and not rak: continue
        ren='#6FA8FF' if x<0 else '#BE86FF'; projektor((x,8.85,6.2),(x*.55,2,0),ren,22); huzme3((x,8.85,6.2),(x*.35,1.5,-.8),.08,.80,ren,1.5*G)
    for i in range(-9,10):
        if i: projektor((i*1.15,13,8.4),(i*.4,0,1),'#F2F6FF',30)
    sis(9.4,hv['sis'],.05,0,7); sis(16,hv['sis'],.12 if a_ else .08,0,14)
    g=hv['kalabalik']; isik('trib1','AREA',(-7,5,10),(-6,14,3),5200*g,'#5C9BFF',5); isik('trib2','AREA',(7,5,10),(6,14,3),5200*g*(1 if rak else .3),'#A86BFF',5); isik('tribo','AREA',(0,3,2),(0,13,3),700*g,'#DCE6FF',5)
    if not a_: isik('tk','AREA',(0,20,14),(0,6,2),3000,'#FFCF85',10)
def oyuncuisik(hv,hava,rak=True):
    b=1.0 if hava=='a' else 1.15
    isik('anaS','AREA',(-1.5,-3.6,3.1),(-KX,0,.9),118*b,hv['ana'],1.0); isik('anaR','AREA',(1.5,-3.6,3.1),(KX,0,.9),118*b,hv['ana'],1.3)
    isik('kenS','AREA',(-2.5,1.7,2.3),(-KX,0,.95),480*b,LIMON,1.0); isik('kenR','AREA',(2.5,1.7,2.3),(KX,0,.95),600*b,ORK,1.0)
    isik('icS','AREA',(-.05,2.0,2.7),(-KX,0,1.0),120*b,'#9CC4FF',.8); isik('icR','AREA',(.05,2.0,2.7),(KX,0,1.0),120*b,'#9CC4FF',.8)
    if not rak: [bpy.data.objects.remove(bpy.data.objects[k],do_unlink=True) for k in('anaR','kenR','icR')]
    isik('alt','AREA',(0,-2.6,.25),(0,0,.8),26,'#7FA2FF',2)
def kamera2():
    o=kam((0,-3.75,.50),(0,0,.93),50); o.data.sensor_fit='VERTICAL'; o.data.sensor_height=36; o.data.lens=36/(2*math.tan(math.radians(39.5)/2)); return o
# kişi: (model, duruş, taraf, ek)
KISI={'atlet':('oyuncak',dict(forma='#4FA9E8')),'hamam':('hamambocegi',dict(forma='#4FA9E8')),'kadin':('oyuncak_kadin',dict(forma='#8E3FD0',sac='#C8502E',bant='#FFFFFF')),'robot':('robot',dict(forma='#8E3FD0')),'kedi':('kedi',dict(forma='#8E3FD0')),'panda':('panda',dict(forma='#8E3FD0'))}
if __name__=='__main__':
    ne=sys.argv[1]; ol=float(sys.argv[2]); hava=sys.argv[3]; hv=HAVA[hava]; W,H=int(W2*ol),int(H2*ol)
    if ne=='bg':
        lig=2; rak=len(sys.argv)<5
        temiz(); ayar(W,H,20 if ol<.5 else 44 if ol<.8 else 140,False,hv['dunya'],hv['dg']); zemin2(hv,LIGR[lig]); salon2(hv,LIGR[lig],hava,rak); file2(); kose(-KX,0,LIMON,'s'); kose(KX,0,ORK,'r',g=1 if rak else .22); oyuncuisik(hv,hava,rak); bpy.context.scene.cycles.transparent_max_bounces=64
        k=kamera2(); k.data.dof.use_dof=True; k.data.dof.focus_distance=3.8; k.data.dof.aperture_fstop=1.5; ciz(f'/tmp/salon/out/f_bg{"" if rak else "k"}_{hava}.png')
    else:
        ad,durus,taraf=ne.split(':'); t=-1 if taraf=='sol' else 1; tip,kw=KISI[ad]
        gz=taraf=='golge'; t=1 if gz else t
        temiz(); ayar(W,H,20 if ol<.5 else 28 if ol<.8 else 72,True,hv['dunya'],.0 if gz else .55); kare=[4] if len(sys.argv)<5 else range(*map(int,sys.argv[4].split('-')))
        for q in kare:
            for o in list(bpy.data.objects): bpy.data.objects.remove(o,do_unlink=True)
            u,p=kisi(tip,durus,q,yon=t*126,yer=(t*KX,0,.115),olcek=1.42,**kw); kose(t*KX,0,LIMON,'s',True)
            if gz:
                for o in bpy.data.objects:
                    if o.type=='MESH':
                        kr=mat('kr',None,'#141C4A',.42,spec=.6) if 'kr' not in bpy.data.materials else bpy.data.materials['kr']
                        for i in range(len(o.data.materials)): o.data.materials[i]=kr
            for o in bpy.data.objects:
                if o.name in('sa','su'): o.is_shadow_catcher=True
            oyuncuisik(hv,hava)
            if gz: [bpy.data.objects.remove(bpy.data.objects[k],do_unlink=True) for k in('anaS','anaR','alt','kenS','icS')]; isik('gu','AREA',(KX-.5,1.7,2.9),(KX,0,1.0),320,'#9FB2FF',1.2)
            kamera2(); ciz(f'/tmp/salon/out/f_{ad}_{durus}_{taraf}_{hava}.png' if len(sys.argv)<5 else f'/tmp/salon/loop/f_{ad}_{durus}_{taraf}_{hava}_{q:02d}.png')
