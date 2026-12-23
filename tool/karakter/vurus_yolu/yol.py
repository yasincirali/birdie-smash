# Kol yolu modeli (eniyi.py kullanır): VurusYolu.cs'in kinematiği, baş ve gövde uzaklığı, bilek açıları
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from nokta2 import *; import pickle, kitap
FZ=np.diag([1,1,-1.])
MR=np.array(kitap.MER)
def rv(r):   # (n,3) → (n,3,3) (Unity sol elli çerçevede cebir aynı)
    a=np.linalg.norm(r,axis=-1); k=r/np.maximum(a,1e-9)[...,None]; K=np.zeros(r.shape[:-1]+(3,3)); K[...,0,1]=-k[...,2];K[...,0,2]=k[...,1];K[...,1,0]=k[...,2];K[...,1,2]=-k[...,0];K[...,2,0]=-k[...,1];K[...,2,1]=k[...,0]
    s=np.sin(a)[...,None,None]; c=np.cos(a)[...,None,None]; return np.eye(3)+s*K+(1-c)*(K@K)
def nr(v): return v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-9)
def ft(a,b):   # FromToRotation (n,3)
    a=nr(a);b=nr(b); c=np.cross(a,b); s=np.linalg.norm(c,axis=-1,keepdims=True); an=np.arctan2(s,(a*b).sum(-1,keepdims=True)); return rv(c/np.maximum(s,1e-9)*an)
import re
_c=open(os.path.join(KOKD,'unity','BirdieSmash','Assets','BirdieSmash','Core','Match.cs')).read(); _i=_c.index('CLIP_HIT = new')
HIT={a:float(b) for a,b in re.findall(r'\{"(\w+)",([\d.]+)f\}',_c[_i:_c.index('};',_i)])}
YON=-1   # sol elli çerçevede ön = -(yukarı × sağ)
class Klip:
    def __init__(s,t,ad,et='ust'):
        m=mod(t); cl=m.meta['clips']; n=0
        for c in cl:
            if c['name']==ad: break
            n+=c['last']-c['first']+1
        N=c['last']-c['first']+1; X=np.fromfile(IS+'p_%s_%s.bin'%(t,et),np.float32).reshape(-1,44)[n:n+N]; s.N=N; F0=cl[0]['first']; C0=m.cerceve(F0); H0=np.linalg.inv(C0)@m.kemik('head',F0); s.ad=ad;s.t=t
        s.P={}; s.R={}
        for i,b in enumerate(AD): s.P[b]=X[:,i*7:i*7+3]@FZ; s.R[b]=np.array([FZ@q2R(x[i*7+3:i*7+7])@FZ for x in X])
        q=m.geo['oy_govde__govde']; el=np.zeros(len(q['V']),bool)
        for b,(ix,wt,_) in q['cl'].items():
            if b.endswith('_r') and any(k in b for k in('hand','thumb','index','middle','ring','pinky')): el[ix[wt>.6]]=True
        eli=np.where(el)[0]; rng=np.random.default_rng(0); eli=rng.choice(eli,min(70,len(eli)),False); Rk=[x for x in m.geo if x.startswith('raket')]
        s.ra=[];s.el=[];s.B=[];s.bil=[];s.gov=[]; rs=None
        from olc import rtopo,yogun
        I=W=None
        for f in range(N):
            F=c['first']+f; O=m.kemik('hand_r',F).copy(); O[:3,:3]/=np.linalg.norm(O[:3,:3],axis=0); Oi=np.linalg.inv(O); lo=lambda V:((Oi@np.c_[V,np.ones(len(V))].T).T[:,:3])@FZ
            RV=np.concatenate([m.poz(x,F) for x in Rk])
            if I is None: I,W=yogun(RV,rtopo(t),.035)
            s.ra.append(lo((RV[I]*W[...,None]).sum(1))); s.el.append(lo(m.poz('oy_govde__govde',F)[eli]))
            B=H0@np.linalg.inv(m.kemik('head',F)); s.B.append(B@np.diag([1,1,-1,1]))
            s.bil.append(lo(np.array([m.kemik(b,F)[:3,3] for b in('index_01_r','pinky_01_r','middle_01_r','middle_03_r')])))
            s.gov.append(np.array([m.kemik(b,F)[:3,3] for b in('pelvis','spine_02','spine_03','neck_01')])@FZ)
        for k in('ra','el','B','bil','gov'): setattr(s,k,np.array(getattr(s,k)))
        s.S=s.P['upperarm_r'];s.E=s.P['lowerarm_r'];s.H=s.P['hand_r'];s.RH=s.R['hand_r']; s.la=np.linalg.norm(s.E-s.S,axis=1);s.lb=np.linalg.norm(s.H-s.E,axis=1); s.L=float((s.la+s.lb).mean())
        u=nr(s.gov[:,3]-s.gov[:,1]); r=s.S-s.P['upperarm_l']; r=nr(r-u*(r*u).sum(1,keepdims=True)); s.tu,s.tr,s.tf=u,r,np.cross(u,r)*YON   # gövde çerçevesi: yukarı, sağ, ön
        s.olc=np.linalg.norm(C0[:3,:3],axis=0).mean()
        s.hit=HIT.get(ad); s.hf=None if s.hit is None else s.hit*(N-1)
    def coz(s,p):   # p (n,7)
        T=s.H+p[:,:3]*s.L; D=T-s.S; dn=np.linalg.norm(D,axis=1); L=np.clip(dn,abs(s.la-s.lb)+1e-3,s.la+s.lb-1e-3); u=D/dn[:,None]; k0=s.E-(s.S+s.H)*.5; k0=k0-u*(k0*u).sum(1,keepdims=True); k0=nr(k0); k=np.einsum('nij,nj->ni',rv(u*p[:,3:4]),k0)
        ca=np.clip((s.la**2+L**2-s.lb**2)/(2*s.la*L),-1,1); E=s.S+u*(s.la*ca)[:,None]+k*(s.la*np.sqrt(1-ca*ca))[:,None]; H=s.S+u*L[:,None]; RH=rv(p[:,4:7])@s.RH; return E,H,RH,D,dn
    def omuz(s,E):   # üst kolun arkaya kaçması: 0 altı serbest. Kol aşağıdayken 50°, omuz hizası ve üstünde yana göre 35-40° geriye izin
        h=nr(E-s.S); y=(h*s.tu).sum(1); ar=-(h*s.tf).sum(1); g=np.clip((y+.5)/.4,0,1); return ar-((1-g)*.75+g*(.70*np.maximum(0,(h*s.tr).sum(1))+.15))
    def bosluk(s,W):   # dünya noktaları (n,m,3) → kafatasına uzaklık (m)
        q=np.einsum('nij,nmj->nmi',s.B[:,:3,:3],W)+s.B[:,None,:3,3]-MR; r=np.linalg.norm(q,axis=2); return (r-kitap.S(q/np.maximum(r,1e-6)[...,None]))*s.olc, q[...,1]/np.maximum(r,1e-6)
    def bilek(s,E,H,RH):
        b=np.einsum('nij,nmj->nmi',RH,s.bil); dh=nr(b[:,2]); k=b[:,0]-b[:,1]; k=nr(k-dh*(k*dh).sum(1,keepdims=True)); n=np.cross(dh,k); c=b[:,3]-b[:,2]; c=c-dh*(c*dh).sum(1,keepdims=True); n=np.where((c*n).sum(1,keepdims=True)<0,-n,n); df=nr(H-E)
        x,y,z=(df*k).sum(1),(df*n).sum(1),(df*dh).sum(1); return np.degrees(np.arctan2(-y,z)),np.degrees(np.arctan2(-x,z))
