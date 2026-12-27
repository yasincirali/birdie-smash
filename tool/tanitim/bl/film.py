# Film sahneleri. python3 film.py <sahne> <kare listesi a-b[:adım]> <arka|on|ikisi> [ölçek]   → /tmp/w/kf/<sahne>/<kare>_{a,o}.png
import sys,os,time; sys.path.insert(0,'/tmp/w/bl'); from fin import *; import fin; from dok import Figur; from mathutils import Euler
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
    TK=(('atlet_zafer',0,-.35,0,1.0),('kadin_helikopter',-.86,.75,14,1.0),('robot_robot',.90,.7,-14,1.0),('hamam_gitar',-1.62,1.75,20,1.0),('panda_twist',1.62,1.8,-20,1.0),('kedi_disko',.02,1.9,0,1.0))
    def kur(s):
        s.f=[]; s.figs=[]
        for ad,x,y,d,k in s.TK: f=Figur(ad); f.kok.location=(x,y,0); f.kok.rotation_euler=(0,0,math.pi+math.radians(d)); f.kok.scale=(k,)*3; s.f.append(f); s.figs+=[p['o'] for p in f.p]
        isik('anaS','AREA',(-2.4,-4.2,3.6),(0,.4,1),300,hv['ana'],1.6); isik('kenS','AREA',(-3.2,2.6,2.6),(0,.8,1),900,LIMON,1.2); isik('kenR','AREA',(3.2,2.6,2.6),(0,.8,1),1050,ORK,1.2); isik('dol','AREA',(2.4,-3.8,1.4),(0,.4,.9),120,'#8FB0FF',2.4); isik('tepe','AREA',(0,3.4,4.0),(0,.8,1.4),420,'#DCE8FF',1.2)
    def kare(s,t):
        for i,f in enumerate(s.f): f.koy((min(t+.25,2.35) if i==0 else (t+.3*i))*f.hz%f.K)
        u=cik(t/3.6); bak(s.k,(0,-6.4+.9*u,.55),(0,.2,1.55),44,0,f=2.4)
S={}
def tanim():
    B=60/130
    for i,(d,c) in enumerate((('robot_robot',(ORK,LIMON)),('hamam_gitar',('#FFC53A','#5FA8FF')),('panda_twist',('#FF5A6E',LIMON)),('tavsan_tavuk',('#FF8FD0','#6FC8FF')),('kedi_disko',(LIMON,ORK)),('kadin_helikopter',('#5FA8FF','#FF5A6E')))): S['dans_'+d.split('_')[0]]=Dans(d,a0=(-16,14)[i%2],a1=(10,-12)[i%2],renk=c)
    for i,(d,c) in enumerate((('viking_yildiz',('#FF8A3C','#5FA8FF')),('cicek_dalga',('#FF8FD0',LIMON)),('sombrero_ucak',(LIMON,'#FFC53A')),('ordek_fiskiye',('#FFC53A','#6FC8FF')))): S['kos_'+d.split('_')[0]]=Dans(d,a0=(12,-12)[i%2],a1=(-8,8)[i%2],renk=c)
    S['vs']=Vs(); S['final']=Final()
if __name__=='__main__':
    tanim(); ad,kl,gec=sys.argv[1:4]; ol=float(sys.argv[4]) if len(sys.argv)>4 else 1; s=S[ad]; a,b=kl.split('-'); b,_,ad_=b.partition(':'); KR=range(int(a),int(b)+1,int(ad_ or 1)); os.makedirs(OUT+ad,exist_ok=True)
    for g in (('arka','on') if gec=='ikisi' else (gec,)):
        temiz(); import dok; dok._mc.clear(); on=g=='on'; o2=ol*(1 if on else .5); ayar(int(W*o2),int(H*o2),SPP if on else int(os.environ.get('ASPP','10')),on,hv['dunya'],hv['dg']*(5 if on else 1),th=os.cpu_count()); c=bpy.context.scene.cycles; c.max_bounces=int(os.environ.get('MB','3')); c.transparent_max_bounces=int(os.environ.get('TB','16')); c.use_adaptive_sampling=True; c.adaptive_threshold=.03 if on else .05; bpy.context.scene.render.use_persistent_data=True; bpy.context.scene.render.image_settings.compression=30
        if not on: zemin2(hv,LIGR[2]); salon2(hv,LIGR[2],'a',True)
        else: bpy.data.materials.new('makas')
        s.kur(); s.k=kamera(); bpy.context.scene.camera=s.k
        if on:
            for o in list(bpy.data.objects):
                if o.type=='MESH' and o not in s.figs and ad!='vs': o.hide_render=True
        for o in s.figs: o.visible_camera=on
        for k in KR:
            y=OUT+ad+'/%04d_%s.png'%(k,'o' if on else 'a')
            if os.path.exists(y): continue
            t=time.time(); s.kare(k/60); ciz(y); print('KARE',ad,g,k,round(time.time()-t,1),flush=True)
