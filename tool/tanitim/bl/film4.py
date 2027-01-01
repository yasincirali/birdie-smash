# Seri 2 · DANSLAR. python3 film3.py <sahne> … (film3 sonunda yüklenir). T = vuruş (130 BPM).
import film3 as F3
from film3 import *
KW=8*B_/(2*math.pi)   # kivir/nanik sin(8t): bir tam salınım kaç vuruş (hiz ile 2 vuruşa oturur)
def dongu(f,x,t0=.30,per=2*math.pi/8): return (t0+x%per)*f.hz   # nanik/kıvır tam periyodik (sin 8t): döngü eki yok
HZ2=2*math.pi/8/(2*B_)   # bir salınım = 2 vuruş
def pp2(t,f,L=1.95,t0=.18):   # öbür danslar: döngü ekine girmeden ileri geri
    u=t%(2*L); u=u if u<L else 2*L-u; e=.22; u=(u*u/(2*e)+e/2 if u<e else u) if u<L/2 else L-((L-u)**2/(2*e)+e/2 if L-u<e else L-u); return (t0+u)*f.hz
def bocek(f,gul=1.,kas=0.,orta=0.):
    """böceğin ağız çizgisi (hb_govde'de ayrı parça): kavis çevrilir → sırıtış; kas>0 kaşların iç ucu iner (öfke)"""
    def yuz(x,z): q=1-(x/.082)**2-((z-.80)/.052)**2; return .135+.054*np.sqrt(np.clip(q,.02,1))
    def hb(d,h):
        if 'hb0' not in d: d['hb0']=h.copy(); v=h[:,:3]; d['hbm']=(abs(v[:,0])<.0385)&(v[:,1]>.1799)&(v[:,2]>.7775)&(v[:,2]<.7975); d['hbk']=[(abs(d['uv'][:,0]-.31)<.03)&(v[:,2]>.96)&(v[:,0]*y>.05) for y in(1,-1)]
        h=d['hb0'].copy(); m=d['hbm']; x,y,z=h[m,0].copy(),h[m,1].copy(),h[m,2].copy(); fz=yuz(x,z)
        if gul>0: X=x*(1+.45*gul); Z=.7875-(z-.7875)*(-1+2*gul)*(1+.5*gul); 
        else: X=x*(1-.25*gul); Z=.7875+(z-.7875)*(1-.6*gul)
        h[m,0]=X; h[m,2]=Z; h[m,1]=y+yuz(X,Z)-fz
        if kas:
            for k in d['hbk']: u=(abs(h[k,0])-.06)/.085; h[k,2]-=kas*(.055*(1-u)+.012); h[k,1]+=kas*(.030*(1-u)+.012)
        if kas<0:   # öfkede tek kaş: oyunun atışma kaşı (rk_kas) kalır, kabuk üstündeki kahverengi kaş gövdeye gömülür
            for k in d['hbk']: h[k,1]-=.09; h[k,2]-=.05
        if orta:   # raket elde beldeyken sapı orta bacağa değiyordu: o yanın orta bacağı kökünden biraz geri kayar
            q=(h[:,0]*ORT_Y>.112)&(h[:,2]>.34)&(h[:,2]<.645)&(h[:,0]*ORT_Y<.35)&(h[:,1]>-.03); u=np.clip((abs(h[q,0])-.13)/.09,0,1); h[q,1]-=orta*u; h[q,2]-=.4*orta*u
        return h
    f.hb=hb
ORT_Y=float(os.environ.get('ORT_Y','-1'))
class NanA(S2):   # böceğin dili dışarıda, yüzüne dayanmış kamera
    AD='hamam_nanik'; YED='hamam_gul'; T0=0.
    KP=[(-2,(.95,-4.2,1.95)),(-1.0,(.50,-3.0,1.80)),(0,(.08,-2.56,1.52)),(2,(-.03,-2.44,1.51)),(4.5,(-.14,-2.28,1.49))]
    KL=[(-2,(0,0,.95)),(0,(0,-.2,1.30)),(4.5,(0,-.2,1.31))]
    FV=[(-2,46),(0,50),(4.5,50)]
    def kur(s): s.f=Figur(FIG(s.AD,s.YED)); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi); bocek(s.f); s.f.yumusat(('hb_',)); isiklar(1.3)
    def poz(s,T): s.f.koy(dongu(s.f,T*B_*HZ2))
    def kare(s,t):
        T=t/B_+s.T0; s.poz(T); vr=math.exp(-((T%1)*B_)/.09); bak(s.k,V(crv(T,s.KP))+V((0,-.035*vr,0)),crv(T,s.KL),lerpk(T,s.FV),4*math.sin(math.pi*T/2)*yum((T+1)/1),odak=(V(crv(T,s.KP))-V((0,-.42,1.35))).length,f=2.8)
class NanG(NanA): T0=-2.
class Karsi(S2):   # öndeki yenilen (kameraya bakar), arkada filenin ardında kazanan dans eder
    ON=('atlet_bak','ofke'); AR=('hamam_kivir','hamam_twist'); ONY=(-.11,-1.05); ARY=(.56,1.9); D0=2.75; HZ=1.
    def kur(s):
        s.f=Figur(FIG(*s.ON)); s.g=Figur(FIG(*s.AR)); [(bocek(q,*g_),q.yumusat(('hb_',))) for q,a,g_ in((s.f,s.ON[0],(-.6,-1.)),(s.g,s.AR[0],(1.,0.))) if a.startswith('hamam')]; s.f.kok.location=(*s.ONY,0); s.f.kok.rotation_euler=(0,0,math.pi-.10); s.g.kok.location=(*s.ARY,0); s.g.kok.rotation_euler=(0,0,math.pi+.12); s.figs=[p['o'] for q in(s.f,s.g) for p in q.p]; s.figs+=ag(y=.55,ust=1.24); isiklar(1.3,-1.0)
        isik('ark','AREA',(1.6,.2,3.0),(.4,1.9,1.0),190,hv['ana'],1.0)
        if s.ON[0].startswith('atlet'): s.f.agiz=lambda d,h:agiz.yap(d,h,1.,0.); s.f.yuz=dict(dis_sik=90,dudak_buk=0,sasir=0,bagir=0); s.f.yuzg=1.
    def kare(s,t):
        T=t/B_; s.f.koy(min(s.f.K-2,(s.D0+t*s.HZ)*s.f.hz)); s.g.koy(dongu(s.g,t*HZ2) if 'nanik' in s.AR[0] else (.30+t*HZ2)*s.g.hz); u=yum(T/4); C=V((.16-.12*u,-3.10+.12*u,1.86)); o=yum((T-1.1)/.5)
        yk=(V((s.ONY[0],s.ONY[1]-.2,1.5))-C).length; ya=(V((*s.ARY,1.2))-C).length; bak(s.k,C,(.05,0,1.30),46,-2+4*u,odak=yk+(ya-yk)*o*.55,f=3.2)
class Karsi2(Karsi):
    ON=('hamam_ofke','hamam_gul'); AR=('atlet_nanik','atlet_zafer'); D0=1.9; ONY=(.21,-1.10); ARY=(-.64,1.8)
class Tek(S2):   # tek dansçı: alçak kamera, vuruşta küçük itme
    def __init__(s,ad,yed,yon=1,t0=.5,hiz=1.,renk=(LIMON,ORK),z=1.02,r=(3.5,3.1),olc=1.0): s.__dict__.update(locals())
    def kur(s):
        s.f=Figur(FIG(s.ad,s.yed)); s.ad.startswith('hamam') and (bocek(s.f,-.5 if 'aglak' in s.ad else 1.,0.,.06),s.f.yumusat(('hb_',))); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi); s.f.kok.scale=(s.olc,)*3
        isik('anaS','AREA',(-1.7,-3.4,3.0),(0,0,1),165,hv['ana'],1.1); isik('kenS','AREA',(-2.0,1.5,2.2),(0,0,1),480,s.renk[0],1); isik('kenR','AREA',(2.0,1.5,2.2),(0,0,1),680,s.renk[1],1); isik('dol','AREA',(1.8,-3.0,1.2),(0,0,.9),56,'#8FB0FF',2); isik('tepe','AREA',(0,1.6,3.6),(0,0,1.2),200,'#DCE8FF',.8)
    def kare(s,t):
        T=t/B_; s.f.koy(min(s.f.K-2,(s.t0+t*s.hiz)*s.f.hz)); u=cik(T/1.6); a=math.radians(s.yon*(-20+26*u)); r=s.r[0]+(s.r[1]-s.r[0])*u; bak(s.k,(r*math.sin(a),-r*math.cos(a),.62),(0,0,s.z),44,s.yon*(-5+6*u),odak=r-.15,f=2.6)
class Final4(Final2):   # takım; ortada böcek ve sen aynı dansı yapıyorsunuz
    TK=(('atlet_nanik',-.60,-.80,6,1.0,.3),('hamam_nanik',.60,-.80,-6,1.0,.3),('kedi_kivir',-1.42,0.04,10.19,1.0,.2),('panda_disko',1.46,.40,-16,1.06,.2),('robot_robot',0,1.15,2.6,1.05,1.48),('kadin_twist',-1.04,1.64,9.56,1.06,.2),('tavsan_dalga',1.1,1.98,-10.2,1.10,.2))
    YD=dict(atlet_nanik='atlet_zafer',hamam_nanik='hamam_twist',hamam_kivir='hamam_twist',kedi_kivir='kedi_disko',panda_disko='panda_twist',kadin_twist='kadin_helikopter',tavsan_dalga='tavsan_tavuk',robot_robot='robot_robot')
    def kur(s): s.TK=tuple((FIG(q[0],s.YD[q[0]]),)+q[1:] for q in s.TK); Final2.kur(s); [(bocek(f),f.yumusat(('hb_',))) for f,q in zip(s.f,s.TK) if q[0].startswith('hamam')]
    def kare(s,t):
        for f,q in zip(s.f,s.TK): f.koy(dongu(f,t*HZ2) if 'nanik' in q[0] else pp2(t*1.04+f.t0%1.9,f))
        u=cik(t/2.8); bak(s.k,(.45-.45*u,-7.3+1.0*u,1.55-.05*u),(0,.3,.62),45,2-2*u,odak=5.7,f=3.2)
S.update(nanA=NanA(),nanG=NanG(),karsi=Karsi(),karsi2=Karsi2(),final4=Final4(),
 hDisko=Tek('hamam_disko','hamam_gul',1,.3,1.3),hKulak=Tek('hamam_kulak','hamam_gul',-1,.5,1.,(ORK,LIMON)),hCik=Tek('hamam_cikcik','hamam_gul',1,.4,1.2,('#FF8FD0','#6FC8FF')),hAglak=Tek('hamam_aglak','hamam_gul',-1,.4,1.1,('#5FA8FF','#FF5A6E')),
 mKedi=Tek('kedi_kivir','kedi_disko',1,.3,1.15),mPanda=Tek('panda_disko','panda_twist',-1,.3,1.3,('#FF5A6E',LIMON)),mTavsan=Tek('tavsan_dalga','tavsan_tavuk',1,.3,1.3,('#FF8FD0','#6FC8FF')),mRobot=Tek('robot_robot','robot_robot',-1,1.30,1.0,(ORK,LIMON)),mKadin=Tek('kadin_twist','kadin_helikopter',1,.3,1.3,('#5FA8FF','#FF5A6E'),z=1.1))
AOL.update({k:(.36,2) for k in('karsi','karsi2')},nanA=(.36,1),nanG=(.36,1),final4=(.5,4),**{k:(.4,1) for k in S if k[0] in 'hm' and k[1:2].isupper()})
