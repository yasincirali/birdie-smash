# Film sahneleri. python3 film.py <sahne> <kare listesi a-b[:adım]> <arka|on|ikisi> [ölçek]   → /tmp/w/kf/<sahne>/<kare>_{a,o}.png
import sys,os,time; sys.path.insert(0,'/tmp/w/bl'); from fin import *; import fin; from dok import Figur; from mathutils import Euler; import json; from arma import tuytop; import dok as _d; dok_DK=lambda:_d.DK
OUT=os.environ.get('KF','/tmp/w/kf/'); SPP=int(os.environ.get('SPP','24')); W,H=1080,1920
hv=dict(HAVA['a']); hv['kalabalik']=.19
def yum(u): u=max(0,min(1,u)); return u*u*(3-2*u)
def cik(u): u=max(0,min(1,u)); return 1-(1-u)**3
def kamera(): o=kam((0,-5,.5),(0,0,1),50); d=o.data; d.sensor_fit='VERTICAL'; d.sensor_height=36; d.dof.use_dof=True; return o
def bak(o,p,h,fov,rol=0,odak=None,f=1.8):
    o.location=p; q=(V(h)-V(p)).to_track_quat('-Z','Y'); o.rotation_mode='QUATERNION'; o.rotation_quaternion=q@Quaternion((0,0,1),math.radians(rol)); o.data.lens=36/(2*math.tan(math.radians(fov)/2)); o.data.dof.focus_distance=odak or (V(h)-V(p)).length; o.data.dof.aperture_fstop=f
class Sahne:
    figs=[]
    def kur(s): pass
    def kare(s,t): pass   # t: sn
class Dans(Sahne):   # tek karakter, sahnede dans; kamera alçaktan yaklaşır, hafif döner
    def __init__(s,dok,a0=-14,a1=10,hiz=1.0,t0=.35,renk=(LIMON,ORK),h=1.02,uz=(4.3,3.7),kd=1.0,fov=36): s.__dict__.update(locals())
    def kur(s): s.f=Figur(s.dok); s.figs=[p['o'] for p in s.f.p]; s.f.kok.scale=(s.kd,)*3; isik('anaS','AREA',(-1.7,-3.4,3.0),(0,0,1),150,hv['ana'],1.1); isik('kenS','AREA',(-2.0,1.5,2.2),(0,0,1),430,s.renk[0],1); isik('kenR','AREA',(2.0,1.5,2.2),(0,0,1),520,s.renk[1],1); isik('dol','AREA',(1.8,-3.0,1.2),(0,0,.9),46,'#8FB0FF',2); isik('tepe','AREA',(0,1.6,3.4),(0,0,1.4),170,'#DCE8FF',.8)
    def kare(s,t): s.f.koy((s.t0+t*s.hiz)*s.f.hz%s.f.K); s.f.kok.rotation_euler=(0,0,math.pi); a=math.radians(s.a0+(s.a1-s.a0)*t/.95); r=s.uz[0]+(s.uz[1]-s.uz[0])*cik(t/.9); bak(s.k,(r*math.sin(a),-r*math.cos(a),.42),(0,0,s.h),s.fov,(s.a0+(s.a1-s.a0)*t/.95)*.12)
D2=os.environ.get('D2','gard')
class Vs(Sahne):
    KIS=(('oyuncak','vsa',-1,dict(forma='#4FA9E8')),('oyuncak_kadin','omuz',1,dict(forma='#8E3FD0',sac='#C8502E',bant='#FFFFFF')))
    def kur(s):
        s.p=[]; s.figs=[]
        for tip,du,t,kw in s.KIS:
            once=set(bpy.data.objects); u,p=kisi(tip,du,4,yon=t*126,yer=(t*.60,0,0),olcek=1.42,**kw); s.figs+=[o for o in bpy.data.objects if o not in once and o.type=='MESH']; p.M=p.a.matrix_world.copy(); p.Mi=p.M.inverted(); s.p.append((p,{b.name:b.matrix_basis.copy() for b in p.a.pose.bones},t))
        file2(); oyuncuisik(hv,'a')
    def kare(s,t):
        for p,m,yn in s.p:
            for b in p.a.pose.bones: b.matrix_basis=m[b.name]
            guncel(); w=math.sin(t*3.3+yn); ax=(p.M.to_3x3()@V((1,0,0))).normalized(); p.eks('spine_01',ax,-1.6*w-2.5*yum(t/1.6)); p.eks('neck_01',ax,1.2*w+1.5*yum(t/1.6))
        u=yum(t/1.85); bak(s.k,(-.60+.95*u,-5.3+.75*u,.36+.16*u),(-.03,0,1.16+.06*u),40-2*u,-3+5*u,f=1.8)
class Final(Sahne):   # kapanış: takım, önde atlet zafer
    TK=(('atlet_zafer',0,-.95,0,1.0),('kadin_helikopter',-.80,.25,10,1.0),('hamam_gitar',.82,.25,-12,1.0),('robot_robot',-.55,1.75,6,1.05),('panda_twist',.62,1.8,-6,1.05),('kedi_disko',-1.42,2.6,12,1.0),('tavsan_tavuk',1.5,2.7,-12,1.0))
    def kur(s):
        s.f=[]; s.figs=[]
        for ad,x,y,d,k in s.TK: f=Figur(ad); f.kok.location=(x,y,0); f.kok.rotation_euler=(0,0,math.pi+math.radians(d)); f.kok.scale=(k,)*3; s.f.append(f); s.figs+=[p['o'] for p in f.p]
        isik('anaS','AREA',(-2.4,-4.2,3.6),(0,.4,1),380,hv['ana'],1.6); isik('kenS','AREA',(-3.2,2.6,2.6),(0,.8,1),480,LIMON,1.2); isik('kenR','AREA',(3.2,2.6,2.6),(0,.8,1),700,ORK,1.2); isik('dol','AREA',(2.4,-3.8,1.4),(0,.4,.9),120,'#8FB0FF',2.4); isik('tepe','AREA',(0,3.4,4.0),(0,.8,1.4),420,'#DCE8FF',1.2)
    def kare(s,t):
        for i,f in enumerate(s.f): f.koy((min(t+.25,2.35) if i==0 else (t+.3*i))*f.hz%f.K)
        u=cik(t/3.6); bak(s.k,(.3-.3*u,-6.6+.7*u,2.75-.1*u),(0,.3,1.62),42,1.5-1.5*u,odak=6.0,f=3.2)
TC=4*60/130   # temas filmin 4. vuruşunda
def tau(T): return -(.10*(TC-T)+.435*(1-T/TC)**2) if T<TC else .10*(T-TC)+.40*(T-TC)**2
class Smac(Sahne):   # kanca: aynı smaç, vuruş başına başka karakter; zaman ve kamera filmin saatinde (T) kesintisiz
    def __init__(s,dok,b0,renk,kd=1.0,km='2',don=0): s.__dict__.update(locals())
    def kur(s):
        if s.don:   # salon, kameranın baktığı yana döner: tribünün ucu kadraja girmez
            e=bpy.data.objects.new('salon_don',None); bpy.context.scene.collection.objects.link(e); bpy.context.view_layer.update()
            for o in list(bpy.data.objects):
                if o.parent is None and o is not e: o.parent=e
            e.rotation_euler=(0,0,math.radians(s.don)); bpy.context.view_layer.update()
        s.f=Figur(s.dok); s.figs=[p['o'] for p in s.f.p]; s.f.kok.scale=(s.kd,)*3; s.f.kok.rotation_euler=(0,0,math.pi)
        s.tc=.585; s.f.koy(s.tc*s.f.hz); g=[p['o'] for p in s.f.p if 'raket_tel__' in p['o'].name][0]; v=np.empty(len(g.data.vertices)*3,np.float32); g.data.vertices.foreach_get('co',v); v=v.reshape(-1,3); m=(v.min(0)+v.max(0))/2; s.C=V((-m[0],-m[1],m[2]))*s.kd; print('TEMAS',s.C,flush=True)
        once=set(bpy.data.objects); s.top=tuytop((0,0,0),1); s.top.scale=(.105,)*3; s.figs+=[o for o in bpy.data.objects if o not in once and o.type=='MESH']
        z=1.2; isik('anaS','AREA',(-1.4,-3.6,3.6),(0,0,z),260,hv['ana'],1.1); isik('kenS','AREA',(-2.0,1.6,2.6),(0,0,z),330,s.renk[0],1); isik('kenR','AREA',(2.0,1.6,2.6),(0,0,z),620,s.renk[1],1); isik('dol','AREA',(1.8,-3.0,1.0),(0,0,z),60,'#8FB0FF',2); isik('tepe','AREA',(0,1.6,3.9),(0,0,z),190,'#DCE8FF',.8)
    def kare(s,t):
        T=t+s.b0*60/130; q=tau(T); s.f.egim=float(os.environ.get('EG','30'))*yum((q+.42)/.16)*(1-yum((q-.012)/.05)); s.f.koy((s.tc+q)*s.f.hz); C=s.C
        if q<0: s.top.location=C+V((.05*q,-1.6*q,-4.6*q)); yn=V((0,-.35,-1))
        else: s.top.location=C+V((.02,-1,-.20))*(26*q); yn=V((0,-1,-.20))
        s.top.rotation_mode='QUATERNION'; s.top.rotation_quaternion=V((0,0,-1)).rotation_difference(yn.normalized())
        u=T/(TC*1.25); KM=os.environ.get('KM',s.km)
        if KM=='0': a=math.radians(-30+45*u); r=3.0-.5*u; bak(s.k,(r*math.sin(a),-r*math.cos(a),2.55-.1*u),(.12,0,1.55+.12*u),47-3*u,-8+10*u,odak=r-.1,f=2.2)
        elif KM=='3': a=math.radians(44-46*u); r=2.75-.35*u; bak(s.k,(r*math.sin(a),-r*math.cos(a),1.7+.85*u),(.05,0,1.30+.34*u),50-2*u,8-9*u,odak=r-.1,f=2.2)
        elif KM=='1': a=math.radians(-55+35*u); r=2.7-.4*u; bak(s.k,(r*math.sin(a),-r*math.cos(a),1.5),(.12,0,1.5+.15*u),50-3*u,-8+10*u,odak=r-.1,f=2.2)
        else: a=math.radians(-46+50*u); r=2.75-.35*u; bak(s.k,(r*math.sin(a),-r*math.cos(a),1.9+.75*u),(.05,0,1.28+.36*u),50-2*u,-8+10*u,odak=r-.1,f=2.2)
S={}
def KLP(k): i=k.index("-",1); return k[:i],k[i+1:]
T0=dict(robot_robot=dict(t0=1.48),kedi_disko=dict(t0=1.06,hiz=1.15),hamam_gitar=dict(t0=.02,hiz=1.35),panda_twist=dict(t0=.02,hiz=1.4),tavsan_tavuk=dict(t0=.02,hiz=1.3),kadin_helikopter=dict(t0=.02,hiz=1.2),sombrero_ucak=dict(t0=float(os.environ.get("ST","2.0"))),viking_yildiz=dict(t0=.29),cicek_dalga=dict(t0=.02,hiz=1.15),ordek_fiskiye=dict(t0=.02,hiz=1.1))
def tanim():
    B=60/130
    for i,(d,c) in enumerate((('robot_robot',(ORK,LIMON)),('hamam_gitar',('#FFC53A','#5FA8FF')),('panda_twist',('#FF5A6E',LIMON)),('tavsan_tavuk',('#FF8FD0','#6FC8FF')),('kedi_disko',(LIMON,ORK)),('kadin_helikopter',('#5FA8FF','#FF5A6E')))): S['dans_'+d.split('_')[0]]=Dans(d,a0=(-16,14)[i%2],a1=(10,-12)[i%2],renk=c,**T0.get(d,{}))
    for i,(d,c) in enumerate((('viking_yildiz',('#FF8A3C','#5FA8FF')),('cicek_dalga',('#FF8FD0',LIMON)),('sombrero_ucak',(LIMON,'#FFC53A')),('ordek_fiskiye',('#FFC53A','#6FC8FF')))): S['kos_'+d.split('_')[0]]=Dans(d,a0=(12,-12)[i%2],a1=(-8,8)[i%2],renk=c,**T0.get(d,{}))
    for b,(d,c) in enumerate((('hamam_smac',('#FFC53A','#5FA8FF')),('kedi_smac',(LIMON,ORK)),('robot_smac',(ORK,LIMON)),('panda_smac',('#FF5A6E',LIMON)),('atlet_smac',(LIMON,ORK)))): S['kanca%d'%b]=Smac(d,b,c,don=(-36,-27,-14,0,0)[b])
    S['mac']=Smac('kadin_smac',2,('#5FA8FF','#FF5A6E'),km='3')
    S['vs']=Vs(); S['final']=Final()
if __name__=='__main__':
    tanim(); ad,kl,gec=sys.argv[1:4]
    if "@" in ad: ad,km=ad.split("@"); os.environ["KM"]=km; OUT=OUT+km+"_"
    ol=float(sys.argv[4]) if len(sys.argv)>4 else 1; s=S[ad]; a,b=KLP(kl); b,_,ad_=b.partition(':'); KR=range(int(a),int(b)+1,int(ad_ or 1)); os.makedirs(OUT+ad,exist_ok=True)
    for g in (('arka','on') if gec=='ikisi' else (gec,)):
        temiz(); import dok; dok._mc.clear(); on=g=='on'; o2=ol*(1 if on else .5); ayar(int(W*o2),int(H*o2),SPP if on else int(os.environ.get('ASPP','10')),on,hv['dunya'],hv['dg']*(5 if on else 1),th=os.cpu_count()); c=bpy.context.scene.cycles; c.max_bounces=int(os.environ.get('MB','3')); c.transparent_max_bounces=int(os.environ.get('TB','16')); c.use_adaptive_sampling=True; c.adaptive_threshold=.03 if on else .05; bpy.context.scene.render.use_persistent_data=True; bpy.context.scene.render.image_settings.compression=30
        if not on: zemin2(hv,LIGR[2]); salon2(hv,LIGR[2],'a',True)
        else: bpy.data.materials.new('makas')
        s.kur(); s.k=kamera(); bpy.context.scene.camera=s.k
        if on:
            for o in list(bpy.data.objects):
                if o.type=='MESH' and o not in s.figs and ad!='vs': o.hide_render=True
        for o in s.figs: o.visible_camera=on
        if not on:
            for o in bpy.data.objects:
                if o.type=='LIGHT' and o.name in ('anaS','anaR','kenS','kenR','dol','tepe','icS','icR','alt'): o.visible_glossy=False   # zemine ışık kutusu yansımasın
        for k in KR:
            y=OUT+ad+'/%04d_%s.png'%(k,'o' if on else 'a')
            if os.path.exists(y): continue
            t=time.time(); s.kare(k/60); ciz(y); print('KARE',ad,g,k,round(time.time()-t,1),flush=True)
