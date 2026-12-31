# 2. film (indirme çağrılı): dev telefon, kahraman, zaman donması, telefon geçidi, kapanış. python3 film2.py <sahne> a-b <gecisler: a,o,t> [ölçek]
# katmanlar: a = salon (yarım boy, bulanık), o = figür/telefon (saydam), t = ayrı öndeki tüy top (saydam). Telefon ekranı siyah cam: içerik kurguda
# yer/<sahne>.json'daki dört köşeye oturtulur (cam yansıması üstte kalır).
from film import *; import film
B_=60/130
def yuvdik(w,h,r,n=14):
    p=[]
    for cx,cy,a0 in ((w/2-r,h/2-r,0),(-w/2+r,h/2-r,90),(-w/2+r,-h/2+r,180),(w/2-r,-h/2+r,270)):
        for i in range(n+1):   # süperelips köşe (telefon kavisi)
            a=math.radians(90*i/n); c,s_=math.cos(a)**.86,math.sin(a)**.86; q=math.radians(a0); x,y=c*r,s_*r; p.append((cx+x*math.cos(q)-y*math.sin(q),cy+x*math.sin(q)+y*math.cos(q)))
    return p
EW,EH=.886,1.920   # ekran (birim)
class Telefon:
    """Boş (kök) çocukları: gövde, çerçeve, cam. Yerel eksen: x sağ, z yukarı, ön yüz -y."""
    def __init__(s,ad,olc=.98):
        s.ad=ad; s.kok=bpy.data.objects.new('tel_'+ad,None); bpy.context.scene.collection.objects.link(s.kok); s.kok.scale=(olc,)*3; s.o=[]; g=.030; w,h=EW+2*g,EH+2*g; r=.135; d=.088
        def kat(ad2,w,h,r,y0,y1,m,pah):
            q=yuvdik(w,h,r); n=len(q); v=[(x,y0,z) for x,z in q]+[(x,y1,z) for x,z in q]; f=[tuple(range(n)),tuple(range(2*n-1,n-1,-1))]+[(i,i+n,(i+1)%n+n,(i+1)%n) for i in range(n)]
            o=agkur(ad+ad2,v,f,[0]*len(f),[m]); o.parent=s.kok; bpy.context.view_layer.objects.active=o
            if pah: b=o.modifiers.new('b','BEVEL'); b.width=pah; b.segments=4; b.limit_method='ANGLE'; b.angle_limit=math.radians(50); [setattr(p,'use_smooth',True) for p in o.data.polygons]; nn=o.modifiers.new('n','WEIGHTED_NORMAL')
            s.o.append(o); return o
        kat('govde',w,h,r+g,-d/2,d/2,mat('tm'+ad,None,'#AEB9D6',.22,metal=1.0),.020)
        kat('on',w-.022,h-.022,r+g-.011,-d/2-.0035,-d/2+.01,mat('tc'+ad,None,'#010103',.035,spec=.55),.003)
        kat('arka',w-.03,h-.03,r+g-.015,d/2-.01,d/2+.003,mat('ta'+ad,None,'#0C1B4C',.18,metal=.2),.002)
        for x,z,b in ((w/2+.004,.30,.20),(-w/2-.004,.42,.11),(-w/2-.004,.25,.11),(-w/2-.004,.56,.06)): o=kup((.016,.030,b),(x,0,z),bpy.data.materials['tm'+ad],.006); o.parent=s.kok; s.o.append(o)
    def koy(s,yer,yaw=0,egim=0,yat=0): s.kok.location=yer; s.kok.rotation_euler=Euler((math.radians(egim),math.radians(yat),math.radians(yaw)),'YXZ')
    def kose(s,k):   # ekranın dört köşesi: sol üst, sağ üst, sağ alt, sol alt (piksel, 1080x1920)
        from bpy_extras.object_utils import world_to_camera_view as wv
        guncel(); y=-.088/2-.0036; out=[]
        for x,z in ((-EW/2,EH/2),(EW/2,EH/2),(EW/2,-EH/2),(-EW/2,-EH/2)): q=wv(bpy.context.scene,k,s.kok.matrix_world@V((x,y,z))); out.append((round(q.x*1080,2),round((1-q.y)*1920,2),round(q.z,4)))
        return out
    def nokta(s,u,v,on=0): return s.kok.matrix_world@V(((u-.5)*EW,-.088/2-.004-on,(.5-v)*EH))
def yay(t,a,f=3.2,d=5.0): return 0 if t<0 else a*math.exp(-d*t)*math.sin(2*math.pi*f*t)
class S2(Sahne):
    tels=(); on_ozel=(); dunyaon=5
    def parlama(s,yer,g=60,renk='#5FA8FF'): isik('ekrI','AREA',yer,(yer[0],yer[1]-3,yer[2]-.6),g,renk,1.0)
class TelA(S2):   # açılış: dev telefon, kaydırma, ekrandan çıkan top
    C=(.60,.60)   # temasın ekrandaki yeri (u,v)
    def kur(s):
        s.T=Telefon('A'); s.tels=[s.T]; s.figs=list(s.T.o); once=set(bpy.data.objects); s.top=tuytop((0,0,0),1); s.top.scale=(.13,)*3; s.on_ozel=[o for o in bpy.data.objects if o not in once and o.type=='MESH']
        z=1.1; isik('anaS','AREA',(-2.2,-3.4,3.2),(0,0,z),150,hv['ana'],1.2); isik('kenS','AREA',(-2.2,1.4,2.2),(0,0,z),520,LIMON,1.2); isik('kenR','AREA',(2.2,1.4,2.2),(0,0,z),760,ORK,1.2); isik('dol','AREA',(2.4,-2.2,1.6),(0,0,z),60,'#8FB0FF',.7); isik('tepe','AREA',(0,1.2,4.0),(0,0,z),260,'#DCE8FF',1.0); s.parlama((0,-.3,1.0))
    def kare(s,t):
        T=t/B_; tc=4*B_; q=t-tc; u=cik(T/4)
        s.T.koy((0,.03*math.sin(t*2)+yay(q,.16,2.2,4),1.13+.018*math.sin(t*2.6)),yaw=-5*math.sin(t*1.1)+yay(q,3,2.4,4),egim=(2.0*math.sin(t*1.7))-yay(q,9,2.2,3.6)); guncel()
        if T<4: a=-36+30*u; r=4.35-.95*u; h=.62+.42*u; fv=40; rl=-5+5*u
        else: v=yum((T-4)/3.6); a=-6+15*v; r=3.40+.55*(1-math.exp(-q*9))-.15*v; h=1.04-.10*v; fv=40; rl=2.5*v
        A=math.radians(a); bak(s.k,(r*math.sin(A),-r*math.cos(A),h),(.02,0,1.10),fv,rl,odak=r-.05,f=5.6)
        # top: ekrandan fırlar, kameranın önünde ağırlaşır, 7,3. vuruşta kameranın yanından geçer
        P0=s.T.nokta(*s.C,on=.0); K=s.k.location.copy(); f=(K-V((0,0,1.1))).normalized(); sag=V((math.cos(A),math.sin(A),0)); P1=K-f*1.12+sag*.045+V((0,0,-.10)); P2=K-f*.88+sag*(-.03)+V((0,0,.02)); P3=K+f*.4+sag*(-.42)+V((0,0,.34))
        if q<0: s.top.location=(0,60,-30); return
        if q<.17: x=cik(q/.17); P=P0.lerp(P1,x)
        elif T<7.25: x=(q-.17)/((7.25-4)*B_-.17); P=P1.lerp(P2,x)
        else: x=((T-7.25)/.55)**2; P=P2.lerp(P3,x)
        s.top.location=P; s.top.rotation_mode='QUATERNION'; y=V((0,0,-1)).rotation_difference((f*1.0+sag*(-.62)+V((0,0,.46))).normalized()); s.top.rotation_quaternion=y@Quaternion((0,0,1),2.2*q+5*(1-math.exp(-q*8)))
class Kahraman(S2):   # ışıklar vuruşta açılır; ad arkasında (kurguda)
    def kur(s):
        s.f=Figur('atlet_zafer'); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi)
        isik('anaS','AREA',(-1.7,-3.6,3.0),(0,0,1),150,hv['ana'],1.1); isik('kenS','AREA',(-2.0,1.5,2.2),(0,0,1),520,LIMON,1); isik('kenR','AREA',(2.0,1.5,2.2),(0,0,1),700,ORK,1); isik('dol','AREA',(1.8,-3.0,1.2),(0,0,.9),46,'#8FB0FF',2); isik('tepe','AREA',(0,1.6,3.4),(0,0,1.4),200,'#DCE8FF',.8)
        s.e={o.name:o.data.energy for o in bpy.data.objects if o.type=='LIGHT'}
    def kare(s,t):
        T=t/B_; s.f.koy(min((float(os.environ.get('KT0','.10'))+t*.8),2.35)*s.f.hz)
        g=lambda b,d=.05:max(0,min(1,(t-b*B_)/d)); a1,a2,a3=g(0),g(1),g(2)
        for n,e in s.e.items():
            k={'kenS':a1,'kenR':a2}.get(n,a3); bpy.data.objects[n].data.energy=e*(k if k else .0)+(e*.05 if n not in('kenS','kenR') else 0)
        u=cik(t/(4*B_)); bak(s.k,(.55-.45*u,-3.55+.35*u,.34+.05*u),(0,0,.98),42,-2+2*u,f=1.8)
class Orbit(S2):   # sıçrayarak smaç: zaman donar, kamera çevresinde döner (salon kameraya göre kayar)
    SURE=6*B_
    def kur(s):
        e=bpy.data.objects.new('salon_don',None); bpy.context.scene.collection.objects.link(e); guncel()
        for o in list(bpy.data.objects):
            if o.parent is None and o is not e and o.type!='LIGHT': o.parent=e
        s.don=e; s.f=Figur('atlet_smac'); s.f.dizsin=float(os.environ.get('DZ','96')); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi); s.tc=.585; s.f.koy(s.tc*s.f.hz); g=[p['o'] for p in s.f.p if 'raket_tel__' in p['o'].name][0]; v=np.empty(len(g.data.vertices)*3,np.float32); g.data.vertices.foreach_get('co',v); v=v.reshape(-1,3); m=(v.min(0)+v.max(0))/2; s.C=V((-m[0],-m[1],m[2]))
        once=set(bpy.data.objects); s.top=tuytop((0,0,0),1); s.top.scale=(.105,)*3; s.figs+=[o for o in bpy.data.objects if o not in once and o.type=='MESH']
        z=1.3; isik('anaS','AREA',(-1.4,-3.6,3.6),(0,0,z),260,hv['ana'],1.1); isik('kenS','AREA',(-2.4,1.4,2.6),(0,0,z),420,LIMON,1); isik('kenR','AREA',(2.4,1.4,2.6),(0,0,z),620,ORK,1); isik('dol','AREA',(1.8,-3.0,1.0),(0,0,z),70,'#8FB0FF',2); isik('tepe','AREA',(0,1.6,3.9),(0,0,z),190,'#DCE8FF',.8); guncel(); s.isk={n:bpy.data.objects[n] for n in('anaS','kenS','kenR','dol','tepe')}; s.iy={n:o.matrix_world.copy() for n,o in s.isk.items()}
    def kare(s,t):
        T=t/B_   # temas 4. vuruşta; öncesi ağır, sonrası patlar
        q=-(.055*(4-T)*B_+.40*max(0,1-T/2.2)**2) if T<4 else .10*(T-4)*B_+1.5*((T-4)*B_)**2
        s.f.egim=30*yum((q+.42)/.16)*(1-yum((q-.012)/.05)); s.f.koy(min(s.tc+q,1.15)*s.f.hz); C=s.C
        if q<0: s.top.location=C+V((.05*q,-1.6*q,-4.6*q)); yn=V((0,-.35,-1))
        else: s.top.location=C+V((.02,-1,-.20))*(26*q); yn=V((0,-1,-.20))
        s.top.rotation_mode='QUATERNION'; s.top.rotation_quaternion=V((0,0,-1)).rotation_difference(yn.normalized())
        u=yum(T/4.6); a=-78+132*u; A=math.radians(a); r=3.35-.55*yum(T/4)+(.35*yum((T-4)/1.2)); h=1.35+.62*math.sin(math.pi*min(1,T/5.2))
        s.don.rotation_euler=(0,0,A*.80); R=Matrix.Rotation(A*.55,4,'Z')
        for n,o in s.isk.items(): o.matrix_world=R@s.iy[n]
        bak(s.k,(r*math.sin(A),-r*math.cos(A),h),(.05,0,1.40+.22*yum(T/4)),49,-7+13*u,odak=r-.1,f=2.4)
class Gecit(S2):   # içbükey telefon dizisi: kamera her vuruşta bir sonrakine kırbaç gibi döner
    N=6; ARA=20.5; R=2.95
    def kur(s):
        s.tels=[Telefon(str(i),.98) for i in range(s.N)]; s.figs=[o for t in s.tels for o in t.o]
        for i,t in enumerate(s.tels): a=math.radians((i-(s.N-1)/2)*s.ARA); t.a=a
        isik('anaS','AREA',(-1.5,-3.4,3.4),(0,2,1),260,hv['ana'],2.0); isik('kenS','AREA',(-3.4,3.2,3.2),(0,1.4,1),620,LIMON,2.0); isik('kenR','AREA',(3.4,3.2,3.2),(0,1.4,1),900,ORK,2.0); isik('tepe','AREA',(0,1.0,4.4),(0,1.4,.6),300,'#DCE8FF',2.5)
        e=bpy.data.objects.new('salon_don',None); bpy.context.scene.collection.objects.link(e); guncel(); s.don=e
        for o in list(bpy.data.objects):
            if o.parent is None and o is not e and o.type!='LIGHT' and not o.name.startswith('tel_'): o.parent=e
    def kare(s,t):
        T=t/B_; K0=V((0,-1.75,1.06))
        i=min(int(T),s.N-1); f=T-i; x=(i if i==0 else i-1+geri_(min(1,f/.42))) if i else 0
        if i==0: x=-.55*(1-expo_(T/.55))
        aci=(x-(s.N-1)/2)*s.ARA; s.don.rotation_euler=(0,0,-math.radians(aci)*.72)
        for j,q in enumerate(s.tels):
            v=math.exp(-abs(j-x)*2.2); r=s.R-.22*v; q.koy((r*math.sin(q.a),K0.y+r*math.cos(q.a),1.06+.02*math.sin(t*2.2+j)),yaw=-math.degrees(q.a)+3*math.sin(t*1.3+j),egim=1.5*math.sin(t*1.6+j))
        A=math.radians(aci); w=yum((f-.42)/.58)*.10; bak(s.k,K0+V((math.sin(A),math.cos(A),0))*w,K0+V((math.sin(A)*3,math.cos(A)*3,.02)),49,0,odak=s.R-.2,f=8)
def expo_(u): u=max(0,min(1,u)); return 1 if u>=1 else 1-2**(-10*u)
def geri_(u,s=1.25): u=max(0,min(1,u))-1; return u*u*((s+1)*u+s)+1
class TelTek(S2):   # tek telefon: yandan süzülüp oturur, yavaş döner. yon: hangi yana; sonunda ekranına dalınır (dal)
    def __init__(s,x0,yaw0,yaw1,sure,x1=0,dal=False,z=1.10,r0=3.9,r1=3.35): s.__dict__.update(locals())
    def kur(s):
        s.T=Telefon('T'); s.tels=[s.T]; s.figs=list(s.T.o); z=1.1; isik('anaS','AREA',(-2.2,-3.4,3.2),(0,0,z),170,hv['ana'],1.2); isik('kenS','AREA',(-2.2,1.4,2.2),(0,0,z),520,LIMON,1.2); isik('kenR','AREA',(2.2,1.4,2.2),(0,0,z),760,ORK,1.2); isik('dol','AREA',(2.4,-2.2,1.6),(0,0,z),60,'#8FB0FF',.7); isik('tepe','AREA',(0,1.2,4.0),(0,0,z),260,'#DCE8FF',1.0); s.parlama((0,-.3,1.0))
    def kare(s,t):
        T=t/B_; g=1-expo_(T/1.1); u=yum(T/s.sure); s.T.koy((s.x1+s.x0*g,.2*g,s.z+.015*math.sin(t*2.4)),yaw=s.yaw0+(s.yaw1-s.yaw0)*u+(-50 if s.x0>0 else 50)*g,egim=1.6*math.sin(t*1.5),yat=(6 if s.x0>0 else -6)*g)
        d=yum((T-s.sure+1.0)/1.0) if s.dal else 0; r=s.r0+(s.r1-s.r0)*u-d*(s.r1-1.32); bak(s.k,(0,-r,1.02+.08*d),(0,0,1.10),40,0,odak=max(.6,r-.05),f=5.6)
def pp(t,f):   # uçta sıçramadan geri dönen döngü (yumuşak)
    L=(f.K-2)/f.hz; u=t%(2*L); u=u if u<L else 2*L-u; e=.22; u=(u*u/(2*e)+e/2 if u<e else u) if u<L/2 else L-((L-u)**2/(2*e)+e/2 if L-u<e else L-u); return u*f.hz
class Final2(S2):   # kapanış: takım orta bantta; üstte ad, altta indirme düğmesi (kurguda)
    TK=(('atlet_zafer',0,-.75,0,1.0,0),('kedi_disko',-.86,.05,14,1.0,1.06),('robot_robot',.88,.10,-14,1.05,1.48),('hamam_gitar',-1.42,1.35,16,1.05,.02),('panda_twist',1.46,1.45,-16,1.08,.02),('kadin_helikopter',-.46,1.65,6,1.08,.02),('tavsan_tavuk',.56,1.75,-6,1.10,.02))
    def kur(s):
        s.f=[]; s.figs=[]
        for ad,x,y,d,k,t0 in s.TK: f=Figur(ad); f.t0=t0; f.kok.location=(x,y,0); f.kok.rotation_euler=(0,0,math.pi+math.radians(d)); f.kok.scale=(k,)*3; s.f.append(f); s.figs+=[p['o'] for p in f.p]
        isik('anaS','AREA',(-2.4,-4.2,3.6),(0,.4,1),400,hv['ana'],1.6); isik('kenS','AREA',(-3.2,2.6,2.6),(0,.8,1),480,LIMON,1.2); isik('kenR','AREA',(3.2,2.6,2.6),(0,.8,1),700,ORK,1.2); isik('dol','AREA',(2.4,-3.8,1.4),(0,.4,.9),130,'#8FB0FF',2.4); isik('tepe','AREA',(0,3.4,4.0),(0,.8,1.4),420,'#DCE8FF',1.2)
    def kare(s,t):
        for i,f in enumerate(s.f): f.koy(min(t+.25,2.35)*f.hz if i==0 else pp(t+f.t0,f))
        u=cik(t/6.5); bak(s.k,(.35-.35*u,-6.9+.6*u,1.55-.05*u),(0,.3,.62),45,1.5-1.5*u,odak=6.2,f=3.2)
class Dolap2(S2):   # solda telefon (Dolap ekranı), sağda her vuruşta kıyafet değişen oyuncu
    GI=(('viking_yildiz',.29,0),('cicek_dalga',.02,0),('sombrero_ucak',2.0,0),('sovalye_zafer',.45,0),('ordek_fiskiye',.02,0),('atlet_zafer',.55,0))
    def kur(s):
        s.T=Telefon('T'); s.tels=[s.T]; s.f=[]; s.figs=list(s.T.o); s.on_ozel=[]; s.golgeli=True
        for ad,t0,d in s.GI: f=Figur(ad); f.t0=t0; s.f.append(f); f.o=[p['o'] for p in f.p]; s.on_ozel+=f.o
        z=1.0; isik('anaS','AREA',(-1.2,-3.8,3.2),(.3,0,z),190,hv['ana'],1.3); isik('kenS','AREA',(-2.4,1.6,2.4),(.2,0,z),520,LIMON,1.2); isik('kenR','AREA',(2.6,1.4,2.4),(.4,0,z),800,ORK,1.2); isik('dol','AREA',(2.4,-2.8,1.3),(.4,0,z),70,'#8FB0FF',1.6); isik('tepe','AREA',(0,1.4,4.0),(.3,0,z),260,'#DCE8FF',1.0)
    def kare(s,t):
        T=t/B_; g=1-expo_(T/.9); j=min(int(T),len(s.f)-1); u=t-j*B_
        s.T.koy((-.40-2.2*g,.42,1.30+.015*math.sin(t*2.4)),yaw=17-1.2*T-50*g,egim=1.4*math.sin(t*1.5),yat=-5*g)
        for i,f in enumerate(s.f):
            if i!=j:
                for o in f.o: o.hide_render=True
                continue
            f.koy(pp(u*1.05+f.t0,f)); k=1.02*(.90+.10*geri_(min(1,u/.16),2.2)); f.kok.scale=(k,k,k*(1+.05*math.exp(-u/.05))); f.kok.location=(.37,-.62,0); f.kok.rotation_euler=(0,0,math.pi+math.radians(-10+16*math.exp(-u/.09)))
        v=yum(T/6); bak(s.k,(-.10+.22*v,-5.1+.35*v,.92),(.02,0,1.10),39,-1+2*v,odak=4.4-.35*v,f=5.0)
S=dict(dolap2=Dolap2(),telA=TelA(),kahraman=Kahraman(),orbit=Orbit(),gecit=Gecit(),dolap=TelTek(-2.4,24,12,6,x1=-.36,z=1.24,r0=4.5,r1=4.0),salonT=TelTek(2.4,-18,-2,6),final2=Final2())
AO_EK={}
def ana():
    ad,kl,gec=sys.argv[1:4]; ol=float(sys.argv[4]) if len(sys.argv)>4 else 1; s=S[ad]; a,b=KLP(kl); b,_,ad_=b.partition(':'); KR=range(int(a),int(b)+1,int(ad_ or 1)); os.makedirs(OUT+ad,exist_ok=True)
    for g in gec.split(','):
        AO,AD=dict(telA=(.5,1),orbit=(.36,1),gecit=(.36,1),kahraman=(.5,2),dolap2=(.5,4),salonT=(.42,4),final2=(.5,4),**AO_EK).get(ad,(.5,1)); temiz(); import dok; dok._mc.clear(); on=g!='a'; o2=ol*(1 if on else AO); ayar(int(W*o2),int(H*o2),SPP if on else int(os.environ.get('ASPP','10')),on,hv['dunya'],hv['dg']*(5 if on else 1),th=os.cpu_count()); c=bpy.context.scene.cycles; c.max_bounces=3; c.transparent_max_bounces=16; c.use_adaptive_sampling=True; c.adaptive_threshold=.03 if on else .05; bpy.context.scene.render.use_persistent_data=True; bpy.context.scene.render.image_settings.compression=30
        if not on: zemin2(hv,LIGR[2]); salon2(hv,LIGR[2],'a',True)
        else: bpy.data.materials.new('makas')
        s.kur(); s.k=kamera(); bpy.context.scene.camera=s.k; goster=s.figs if g=='o' else s.on_ozel
        if on:
            for o in list(bpy.data.objects):
                if o.type=='MESH' and o not in goster: (setattr(o,'visible_camera',False) if g=='x' else setattr(o,'hide_render',True))
        else:
            for o in s.on_ozel:
                if getattr(s,'golgeli',0): o.visible_camera=False
                else: o.hide_render=True
        for o in s.figs: o.visible_camera=on
        for o in bpy.data.objects:
            if o.type=='LIGHT':
                if not on and o.name in ('anaS','anaR','kenS','kenR','dol','tepe','icS','icR','alt'): o.visible_glossy=False
                if on and o.name=='ekrI': o.hide_render=True
                if on and s.tels and o.name in('anaS','tepe','dol'): o.visible_glossy=False
        J=OUT+'yer_%s_%s.json'%(ad,a); yer={}
        KS=KR if on or AD==1 or KR.step>1 else sorted({q for k in KR for q in (k//AD*AD,-(-k//AD)*AD)})
        for k in KS:
            y=OUT+ad+'/%04d_%s.png'%(k,g); t=time.time()
            if g=='a' and getattr(s,'don',None):   # salon dönmez, geri kalan her şey ters döner (sahne eşitlemesi ucuzlar)
                for o,m in getattr(s,'_m0',{}).items(): o.matrix_world=m
                s.kare(k/60); guncel(); R=Matrix.Rotation(-s.don.rotation_euler.z,4,'Z'); s.don.rotation_euler=(0,0,0); s._m0={o:o.matrix_world.copy() for o in bpy.data.objects if o.parent is None and o is not s.don}
                for o,m in s._m0.items(): o.rotation_mode='QUATERNION'; o.matrix_world=R@m
                guncel()
            else: s.kare(k/60)
            if g=='t' and s.on_ozel and isinstance(s,TelA): s.k.data.dof.focus_distance=max(.4,(s.top.location-s.k.location).length); s.k.data.dof.aperture_fstop=8; bpy.data.objects['anaS'].data.energy=420; bpy.data.objects['dol'].data.energy=170
            if g=='o' and getattr(s,'golgeli',0):
                for o in s.on_ozel: o.hide_render=True
            if s.tels: yer[k]=[q.kose(s.k) for q in s.tels]
            if not os.path.exists(y): ciz(y); print('KARE',ad,g,k,round(time.time()-t,1),flush=True)
        if yer: json.dump(yer,open(J,'w'))
if __name__=='__main__': ana()
