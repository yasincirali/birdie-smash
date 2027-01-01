# Seri 3 · ALDATMA. film3 sonunda film4'ten sonra yüklenir. T = vuruş (130 BPM).
from film4 import *
from kedi_agiz import KediAgiz
EG=float(os.environ.get('EG','26')); NY=-.30; NU=1.24   # file yeri ve üst kenarı (böcek sahnesindeki ölçü)
class SmT(Orbit):   # sıçrayış smacı havada donar: raket kalkık, top tepede
    T0=0.
    Q=[(-2,-.36),(-1.0,-.17),(0,-.0495),(2,-.043),(4.4,-.028)]
    KA=[(-2,-60),(0,-18),(4.4,30)]; KR=[(-2,5.0),(0,4.15),(4.4,3.90)]; KH=[(-2,1.1),(0,1.95),(4.4,2.25)]; KZ=[(-2,.86),(0,1.10),(4.4,1.17)]
    def kare(s,t):
        T=t/B_+s.T0; q=crv(T,s.Q); s.f.egim=30*yum((q+.42)/.16); s.f.koy((s.tc+q)*s.f.hz); C=s.C; s.top.location=C+V((.05*q,-1.6*q,-3.4*q)); s.top.rotation_mode='QUATERNION'; s.top.rotation_quaternion=V((0,0,-1)).rotation_difference(V((0,-.35,-1)).normalized())@Quaternion((0,0,1),.35*T)
        A=math.radians(crv(T,s.KA)); r=crv(T,s.KR); s.don.rotation_euler=(0,0,A*.80); R=Matrix.Rotation(A*.55,4,'Z')
        for n,o in s.isk.items(): o.matrix_world=R@s.iy[n]
        bak(s.k,(r*math.sin(A),-r*math.cos(A),crv(T,s.KH)),(.05,0,crv(T,s.KZ)),50,-6+8*yum(T/4),odak=r-.1,f=2.6)
class SmG(SmT): T0=-2.
def kedik(s,yer=(.10,1.75),yaw=0.):
    s.f=Figur(FIG('kedi_kandi','kedi_disko')); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi+yaw); s.f.kok.location=(*yer,0); s.ag=KediAgiz(s.f); s.figs+=s.ag.objs
def kkoy(s,sn,sas=0.,o=0.,eg=0.):
    f=min(s.f.K-2,sn*s.f.hz); s.f.egim=eg; s.f.koy(f); W=s.f.mat(f).astype(np.float64).copy()
    if eg: s.f.basegim(W,eg)
    s.ag.koy(W,sas,o)
class KedS(S2):   # kedi filenin ardında siper almış, titriyor
    def kur(s): kedik(s); s.figs+=ag(y=NY+.55,ust=NU); isiklar(1.2,.9)
    def kare(s,t):
        T=t/B_; kkoy(s,.95+t*.55); tr=.010*math.sin(t*88)*(1-.3*T/2); s.f.kok.location=(.10+tr,1.75,0); u=yum(T/2.2); bak(s.k,(-.30+.22*u,-1.05+.42*u,1.52-.04*u),(.10,1.75,.98),40,-4+5*u,odak=2.7-.4*u,f=2.8)
class Dus(S2):   # top bandı sıyırır, kedinin önüne süzülür; o hâlâ smaç bekliyor
    TC=1.45; TY=3.0; X=.02
    PY=[(-1,-1.25),(0,-.80),(1.45,NY+.0),(2.2,.28),(3.0,.66)]
    PZ=[(-1,1.72),(0,1.60),(1.0,1.475),(1.45,NU+.150),(2.0,1.02),(2.55,.52),(3.0,.085)]
    KP=[(0,(.34,-2.10,1.86)),(1.2,(.26,-1.40,1.70)),(1.85,(.20,-.72,1.60)),(2.25,(.15,-.26,1.42)),(2.7,(.10,-.10,.90)),(3.1,(.07,-.06,.42)),(4.0,(.03,-.46,.50)),(5.2,(.01,-.62,.54))]
    KL=[(0,(.04,.3,1.40)),(1.2,(.04,.3,1.30)),(1.85,(.04,.5,1.05)),(2.25,(.04,.7,.72)),(2.7,(.05,.8,.40)),(3.1,(.06,.9,.30)),(4.0,(.07,1.7,.74)),(5.2,(.08,1.75,.82))]
    FV=[(0,44),(2.2,46),(3.1,54),(4.0,63),(5.2,61)]
    DM=[(0,1.20),(3.35,2.25),(3.75,2.42),(5.4,3.35)]
    def kur(s): kedik(s); s.net=ag(y=NY,ust=NU); s.figs+=s.net; s.top=topla(s); isiklar(1.1,.6); s.top.scale=(.115,)*3
    def kare(s,t):
        T=t/B_; kkoy(s,lerpk(T,s.DM),yum((T-3.45)/.22),0.,EG*yum((T-3.35)/.35)*(1-.55*yum((T-4.5)/.4))); tr=.008*math.sin(t*88)*(1-yum((T-3.2)/.3)); s.f.kok.location=(.10+tr,1.75,0)
        if T<s.TY: P=V((s.X+.03*math.sin(T*1.7),crv(T,s.PY),crv(T,s.PZ))); e=.34*(1-yum(T/2.4)); Q=V((0,0,-1)).rotation_difference(V((.06*math.sin(T*2.1),e,-1)).normalized())@Quaternion((0,0,1),1.2*T); s.Qs=Q
        else:   # kısa sekme, yana devrilme (mantar yerde)
            v=(T-s.TY)*B_; k=min(1,v/.42); P=V((s.X+.03*math.sin(s.TY*1.7)+.05*cik(k),.66+.03*cik(k),.085+.055*math.sin(math.pi*min(1,v/.20))*(1 if v<.20 else 0)+.0*k)); Q0=V((0,0,-1)).rotation_difference(V((0,0,-1)))@Quaternion((0,0,1),1.2*s.TY); Q1=V((0,0,-1)).rotation_difference(V((-.86,-.28,-.30)).normalized())@Quaternion((0,0,1),1.2*s.TY+.4); Q=Q0.slerp(Q1,yum((v-.16)/.30)); P.z+=.0+(.012)*yum((v-.16)/.30)
        s.top.location=P; s.top.rotation_mode='QUATERNION'; s.top.rotation_quaternion=Q
        for o in s.net: o.hide_render=T>2.32
        C=V(crv(T,s.KP)); l=V(crv(T,s.KL)); yt=(P-C).length; yk=(V((.10,1.45,.9))-C).length; w=yum((T-3.35)/.55); bak(s.k,C,l,lerpk(T,s.FV),3-4*yum(T/3),odak=yt+(yk-yt)*w,f=2.4)
class KedO(S2):   # kedi anlar ve kudurur: tepinir, bağırır
    def kur(s): kedik(s,(0,0)); isiklar(1.2); s.kir=[isik('kir%d'%i,'AREA',(x,-1.6,1.0),(0,0,1.0),.01,'#FF2A1E',1.7) or bpy.data.objects['kir%d'%i] for i,x in enumerate((-1.6,1.6))]
    DM=[(0,4.05),(1,4.62),(2,5.42),(3.2,6.7)]
    def kare(s,t):
        T=t/B_; kkoy(s,lerpk(T,s.DM),0,yum((T-1.55)/.3)*(1-.12*math.sin(t*46))); q=(T-2)*B_; sr=V((0,0,0))
        if 0<q<.9: sr=V((.018*math.sin(q*71),0,.022*math.sin(q*83+1)))*math.exp(-2.4*q)
        for k in ('kir0','kir1'): bpy.data.objects[k].data.energy=max(.01,55*yum((T-1.6)/.5))
        u=yum(T/2.6); bak(s.k,V((.55-.45*u,-3.0+.85*u,.95+.18*u))+sr,V((0,0,.98+.10*u))+sr*.6,44,5-6*u,odak=2.75-.8*u,f=2.6)
class Final5(Final4):
    TK=(('atlet_vitrin',.60,-1.12,-6,1.0,.3),('kedi_kandi',-0.62,-0.45,8.73,1.0,.3),('hamam_nanik',-1.42,0.3,13.29,1.0,.2),('panda_disko',1.46,.40,-16,1.06,.2),('robot_robot',0.02,1.46,10.83,1.05,1.48),('kadin_twist',-1.10,2.70,5.49,1.06,.2),('tavsan_dalga',1.1,1.93,-1.99,1.10,.2))
    YD=dict(Final4.YD,atlet_vitrin='atlet_zafer',kedi_kandi='kedi_disko')
    def kur(s):
        Final4.kur(s); s.ka=KediAgiz(s.f[1]); s.figs+=s.ka.objs
    def kare(s,t):
        Final4.kare(s,t); f=s.f[1]; k=min(f.K-2,(2.6+t*.30)*f.hz); f.koy(k); s.ka.koy(f.mat(k).astype(np.float64),0,0)
S.update(smT=SmT(),smG=SmG(),kedS=KedS(),dus=Dus(),kedO=KedO(),final5=Final5())
AOL.update({k:(.36,1) for k in('smT','smG','dus','kedO')},kedS=(.36,2),final5=(.5,4))
class Tst(S2):   # döküm tablosu: kare = 10 fps
    def kur(s): kedik(s,(0,0)) if os.environ.get('TD','kedi')=='kedi' else None; isiklar(1.2)
    def kare(s,t): k=t*6; kkoy(s,k,1. if 2.4<k<4 else 0.,1. if k>5.2 else 0.); bak(s.k,(.5,-3.0,1.0),(0,0,.85),42,0,odak=3,f=8)
S['tst']=Tst()
