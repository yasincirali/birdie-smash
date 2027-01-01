# Seri 5 · KIYAFET (Ördek). film3 sonunda film6'dan sonra yüklenir. T = vuruş (130 BPM).
from film6 import *
import agiz as _ag
TUR,SARI='#FF9A3C','#FFD23F'
def yek(ad,yed): return FIG(ad,yed)
def koyf(s,ad,yed,yer,yaw=0.,olc=1.):
    f=Figur(yek(ad,yed)); s.figs+=[p['o'] for p in f.p]; f.kok.rotation_euler=(0,0,math.pi+yaw); f.kok.location=(*yer,0); f.kok.scale=(olc,)*3; return f
def isikO(z=1.05,a=1.):
    isik('anaS','AREA',(-1.9,-3.7,3.2),(0,0,z),210*a,hv['ana'],1.2); isik('dol','AREA',(2.2,-3.0,1.1),(0,0,z),78*a,'#8FB0FF',2); isik('kenS','AREA',(-2.6,1.6,2.4),(0,.1,z),470*a,LIMON,1); isik('kenR','AREA',(2.7,1.5,2.4),(0,.1,z),680*a,ORK,1); isik('tepe','AREA',(0,1.2,3.9),(0,.3,1.2),230*a,'#DCE8FF',1)
class OrA(S2):   # ördek kılığında sen: kollar bağlı, ciddi. Arkada Blaze karnını tutarak gülüyor
    T0=0.
    KP=[(-2,(-1.25,-5.6,.72)),(0,(-.50,-4.75,.74)),(4.4,(.06,-4.25,.80))]; KL=[(-2,(.14,0,1.20)),(0,(.14,0,1.24)),(4.4,(.14,0,1.27))]; FV=[(-2,46),(0,47),(4.4,46)]
    def kur(s): s.figs=[]; s.o=koyf(s,'ordek_poz','ordek_fiskiye',(-.24,-.52),.06); s.r=koyf(s,'blaze_gul','blaze_poz',(.80,.62),-.34); isikO()
    def kare(s,t):
        T=t/B_+s.T0; gercek='ordek_poz' in s.o.ad if hasattr(s.o,'ad') else os.path.exists(DK_+'dk_ordek_poz.json')
        s.o.yuz={'kas_cat':60,'kisik~50':40}; s.o.yuzg=.75
        s.o.koy(((.25+(T+2)*B_*.34) if gercek else .05)*s.o.hz); s.r.koy(min(s.r.K-2,((.45+(T+2)*B_*.80) if gercek else (2.5+(T+2)*B_*.3))*s.r.hz))
        C=V(crv(T,s.KP)); bak(s.k,C,V(crv(T,s.KL)),lerpk(T,s.FV),-3+1.2*T,odak=(C-V((-.24,-.6,1.1))).length-.05,f=3.0)
class OrG(OrA): T0=-2.
class Kud7(S2):   # önde Blaze kudurur, arkada ördek tavuk dansı yapar
    DM=[(0,.15),(.9,.95),(1.6,1.75),(2.0,2.35),(2.35,2.95),(4.3,4.05)]
    def kur(s):
        s.figs=[]; s.b=koyf(s,'blaze_ofke','kadin_ofke',(.20,-1.05)); s.o=koyf(s,'ordek_tavuk','tavsan_tavuk',(-.74,.30),.16); isikO(1.15,.95); [isik('kir%d'%i,'AREA',(x,-2.8,1.0),(.2,-1.0,1.2),.01,'#FF2A1E',1.6) for i,x in enumerate((-1.5,1.9))]
    def kare(s,t):
        T=t/B_; bg=yum((T-1.95)/.30); s.b.agiz=lambda d,h:_ag.yap(d,h,1.,bg*(1-.10*math.sin(t*44))); s.b.yuz=dict(zip(('kisik~50','dis_sik','bagir','kas_cat'),(78,34*(1-bg),82*bg,135))) if bg>0 else dict(dis_sik=90*yum(T/.9),dudak_buk=0,sasir=0,bagir=0); s.b.yuzg=1.
        s.b.koy(min(s.b.K-2,lerpk(T,s.DM)*s.b.hz)); s.o.koy(pp2(t*1.05+.2,s.o)); q=(T-2)*B_; sr=V((0,0,0))
        if 0<q<1.2: sr=V((.020*math.sin(q*71),0,.022*math.sin(q*83+1)))*math.exp(-2.1*q)
        for k in('kir0','kir1'): bpy.data.objects[k].data.energy=max(.01,60*yum((T-1.8)/.5))
        u=yum(T/2.4); bak(s.k,V((-.34+.22*u,-4.75+.75*u,1.18+.08*u))+sr,V((-.13+.11*u,-.6,1.02+.06*u))+sr*.6,46,-4+6*u,odak=3.68-.78*u,f=2.8)
class Hepsi(Orbit):   # tek smaç, sekiz kılık: hareket kesilmez, kılık yarım vuruşta bir değişir
    GI=(('viking_smac','melek_smac'),('kral_smac','atlet_smac'),('ejder_smac','kadin_smac'),('uzay_smac','robot_smac'),('noel_smac','panda_smac'),('dondurma_smac','kedi_smac'),('hayalet_smac','hamam_smac'),('ordek_smac','melek_smac'))
    Q=[(0,-.34),(1.5,-.17),(2.9,-.030),(3.25,0.),(3.6,.10),(4.1,.34)]
    KA=[(0,-58),(2.2,-10),(3.3,16),(4.2,26)]; KR=[(0,3.9),(3.2,3.35),(4.2,3.55)]; KH=[(0,.75),(3.2,1.35),(4.2,1.3)]
    def kur(s):
        Orbit.kur(s); ilk=s.f; s.fs=[]
        for o in [p['o'] for p in ilk.p]: o.hide_render=True; s.figs.remove(o)
        s.eski=[p['o'] for p in ilk.p]
        for ad,yd in s.GI: f=Figur(yek(ad,yd)); f.kok.rotation_euler=(0,0,math.pi); f.dizsin=96.; s.fs.append(f); s.figs+=[p['o'] for p in f.p]
    def kare(s,t):
        T=t/B_; j=min(7,int(T*2)); q=crv(T,s.Q)
        for o in s.eski: o.hide_render=True
        for i,f in enumerate(s.fs):
            if i!=j:
                for p in f.p: p['o'].hide_render=True
        f=s.fs[j]; u=T*B_-j*B_/2; f.egim=(30*yum((q+.42)/.16)*(1-yum((q-.012)/.05))) if 'ayi' not in s.GI[j][0] else 0; f.koy(min(s.tc+q,1.15)*f.hz); k=.94+.06*geri_(min(1,u/.12),2.2); f.kok.scale=(k,k,k*(1+.03*math.exp(-u/.05))); C=s.C
        if q<0: s.top.location=C+V((.05*q,-1.6*q,-4.0*q)); yn=V((0,-.35,-1))
        else: s.top.location=C+V((.10,-1,-.16))*(17*q); yn=V((.1,-1,-.16))
        s.top.rotation_mode='QUATERNION'; s.top.rotation_quaternion=V((0,0,-1)).rotation_difference(yn.normalized())
        A=math.radians(crv(T,s.KA)); r=crv(T,s.KR); s.don.rotation_euler=(0,0,A*.80); R=Matrix.Rotation(A*.55,4,'Z')
        for n,o in s.isk.items(): o.matrix_world=R@s.iy[n]
        bak(s.k,(r*math.sin(A),-r*math.cos(A),crv(T,s.KH)),(.05,0,1.22+.12*yum(T/3)),52,-5+6*yum(T/4),odak=r-.1,f=3.0)
class TelD(S2):   # gerçek Dolap ekranı oynayan telefon; yanda yok, üstte yazı
    def kur(s): s.T=Telefon('T'); s.tels=[s.T]; s.figs=list(s.T.o); z=1.1; isik('anaS','AREA',(-2.2,-3.4,3.2),(0,0,z),170,hv['ana'],1.2); isik('kenS','AREA',(-2.2,1.4,2.2),(0,0,z),520,LIMON,1.2); isik('kenR','AREA',(2.2,1.4,2.2),(0,0,z),760,ORK,1.2); isik('dol','AREA',(2.4,-2.2,1.6),(0,0,z),60,'#8FB0FF',.7); isik('tepe','AREA',(0,1.2,4.0),(0,0,z),260,'#DCE8FF',1.0)
    def kare(s,t):
        T=t/B_; g=1-expo_(T/.7); it=sum(math.exp(-((T%1)*B_)/.09) for _ in (0,))*(T>.9)
        s.T.koy((-2.4*g,0,.90+.012*math.sin(t*2.4)),yaw=-50*g+9*math.sin(t*1.25-.5),egim=-2+1.4*math.sin(t*1.5),yat=-6*g+1.5*math.sin(t*1.1))
        r=3.55-.12*yum(T/4)-.05*it; bak(s.k,(0,-r,1.10),(0,0,1.24),40,0,odak=r-.05,f=5.6)
class Teslim(S2):   # Blaze pes eder: o da ördek kılığında, suratı asık; yanında sen dans ediyorsun
    def kur(s): s.figs=[]; s.b=koyf(s,'blord3_poz','ordek_fiskiye',(.36,-.62),-.10); s.o=koyf(s,'ordek_tavuk','tavsan_tavuk',(-.62,.18),.14); isikO()
    def kare(s,t):
        T=t/B_; gercek=os.path.exists(DK_+'dk_blord3_poz.json'); s.b.yuz={'dudak_buk':130,'kas_cat':95,'kisik~50':70,'gulumse':0,'sirit_sol':0}; s.b.yuzg=1.15
        s.b.koy(min(s.b.K-2,((float(os.environ.get('TS','3.06'))+t*.46) if gercek else .05)*s.b.hz)); s.o.koy(pp2(t*1.05+.2,s.o))
        u=yum(T/1.6); v=yum((T-2.2)/1.6); C=V((.95-.75*u-.10*v,-2.35-2.15*u-.20*v,1.10-.30*u)); bak(s.k,C,V((.30-.32*u,-.3,1.24-.12*u)),45,4-5*u,odak=(C-V((.36,-.62,1.2))).length-.05,f=2.8)
class Final7(Final2):
    TK=(('ordek_poz',0,-1.15,0,1.0,5.75),('blord3_tavuk',-.90,-.15,14,1.0,.2),('viking_yildiz',.94,-.10,-14,1.0,.29),('uzay_dalga',-1.59,1.05,30.37,1.0,.2),('dondurma_helikopter',1.66,1.12,-3.57,1.0,.2),('ejder_robot',-0.65,2.42,-21.75,1.0,.4),('hayalet_disko',0.69,2.07,-18.72,1.0,.2))   # yerler yer7.py/y2.py ile ölçüldü: 2,8 sn boyunca kimse kimseye değmiyor
    YD=dict(ordek_poz='ordek_fiskiye',blord3_tavuk='atlet_zafer',viking_yildiz='viking_yildiz',uzay_dalga='cicek_dalga',dondurma_helikopter='sombrero_ucak',ejder_robot='sovalye_zafer',hayalet_disko='panda_disko')
    def kur(s): s.TK=tuple((yek(q[0],s.YD.get(q[0],q[0])),)+q[1:] for q in s.TK); Final2.kur(s)
    def kare(s,t):
        for f,q in zip(s.f,s.TK):
            if q[0]=='ordek_poz': f.koy(min(f.K-2,(5.75+t*.5)*f.hz))
            else: f.koy(pp2(t*1.04+f.t0%1.9,f))
        u=cik(t/2.8); bak(s.k,(.45-.45*u,-7.5+1.0*u,1.55-.05*u),(0,.3,.62),45,2-2*u,odak=5.6,f=3.2)
import dok as _dk; DK_=_dk.DK
S.update(orA=OrA(),orG=OrG(),kud7=Kud7(),hepsi=Hepsi(),telD=TelD(),teslim=Teslim(),final7=Final7())
AOL.update(orA=(.4,1),orG=(.4,1),kud7=(.4,1),hepsi=(.36,1),telD=(.42,4),teslim=(.4,1),final7=(.5,4))
