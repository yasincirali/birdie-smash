# Ölçüm noktaları: klip kareleri × raket, el, ön kol, birim baş çerçevesinde; kol pozu oyunun gerçek C# kodundan (kos.sh)
#   python3 nokta2.py <etiket> <gövde...>
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from ortak import *
from multiprocessing import Pool
CA=json.load(open(KAR+'carpisma.json'))
def T4(R,p): M=np.eye(4); M[:3,:3]=R; M[:3,3]=p-R@p; return M
def fromto(a,b,mx=35):
    a=nrm(a); b=nrm(b); c=np.cross(a,b); s=np.linalg.norm(c); t=min(np.arctan2(s,a@b),np.radians(mx))
    if s<1e-9: return np.eye(3)
    k=c/s; K=np.array([[0,-k[2],k[1]],[k[2],0,-k[0]],[-k[1],k[0],0]]); return np.eye(3)+np.sin(t)*K+(1-np.cos(t))*K@K
class Koru:
    def __init__(s,m,t):
        s.m=m; c=CA['oyuncak' if t=='atlet' else 'oyuncak_kadin']['bas']; f=[k for k in m.meta['clips'] if k['name']=='idle'][0]['first']; q=lambda b:m.kemik(b,f)[:3,3]
        u=q('head')-q('neck_01'); L=np.linalg.norm(u); u/=L; sv=q('clavicle_r')-q('clavicle_l'); sv=nrm(sv-u*(sv@u)); fw=np.cross(u,sv); mer=q('head')+(sv*c[0]+u*c[1]+fw*c[2])*L
        s.y=np.linalg.inv(m.kemik('head',f))@np.r_[mer,1]; s.R=c[3]*L+.12*np.linalg.norm(q('hand_l')-q('lowerarm_l')); s.alt={}
        for b in m.s.byname:
            for a in ('hand_r','lowerarm_r','upperarm_r','hand_l','lowerarm_l','upperarm_l'):
                i=m.s.byname[b]
                while i is not None and i in m.s.parent and i!=m.s.byname[a]: i=m.s.parent[i]
                if i==m.s.byname[a]: s.alt[b]=a; break
    def __call__(s,f):
        m=s.m; mc=(m.kemik('head',f)@s.y)[:3]; D={}
        for k in 'rl':
            U,F,H=np.eye(4),np.eye(4),np.eye(4); ua,fa,h=[m.kemik(b+'_'+k,f)[:3,3] for b in('upperarm','lowerarm','hand')]
            for _ in range(4):
                w=h; uc=w+(w-fa)*.5; p0=(fa+w)/2; d=[s.R-np.linalg.norm(p-mc) for p in(p0,w,uc)]; i=int(np.argmax(d))
                if d[i]<=.002: break
                p=(p0,w,uc)[i]; n=nrm(p-mc); piv=ua if i==0 else fa; Q=T4(fromto(p-piv,p+n*(d[i]+.002)-piv),piv)
                g=lambda x:(Q@np.r_[x,1])[:3]; F=Q@F; h=g(h)
                if i==0: U=Q@U; fa=g(fa)
            D['upperarm_'+k]=U; D['lowerarm_'+k]=F; D['hand_'+k]=F
        return D
def poz(m,a,f,D,alt):
    g=m.geo[a]; V=np.c_[g['V'],np.ones(len(g['V']))]; e=lambda b:D[alt[b]] if b in alt else np.eye(4)
    if not g['cl']: return (e(a)@m.kemik(a,f)@V.T).T[:,:3]
    out=np.zeros((len(V),3)); w=np.zeros(len(V))
    for b,(ix,wt,T) in g['cl'].items(): M=e(b)@m.kemik(b,f)@T; out[ix]+=wt[:,None]*(M@V[ix].T).T[:,:3]; w[ix]+=wt
    return out/np.maximum(w,1e-9)[:,None]
def mod(t): a='oyuncak' if t=='atlet' else 'oyuncak_'+t; return Model(KAR+a+'.fbx',KAR+a+'_clips.json')
def q2R(q): x,y,z,w=q; return np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
AD=["upperarm_l","lowerarm_l","hand_l","upperarm_r","lowerarm_r","hand_r"]
def is2_(a):
    t,kl,et,harman=a; m=mod(t); F0=m.meta['clips'][0]['first']; C0=m.cerceve(F0); ho=Koru(m,t).alt; Rk=[x for x in m.geo if x.startswith('raket')]; H0=np.linalg.inv(C0)@m.kemik('head',F0)
    sira={}; n=0
    for c in m.meta['clips']: sira[c['name']]=n; n+=c['last']-c['first']+1
    X=np.fromfile(IS+'p_%s_%s.bin'%(t,et),np.float32).reshape(n,6*7+2); q=m.geo['oy_govde__govde']; el=np.zeros(len(q['V']),bool)
    for b,(ix,wt,_) in q['cl'].items():
        if any(s in b for s in('hand','thumb','index','middle','ring','pinky')): el[ix[wt>.3]]=True
    out=[]
    for c in kl:
        for f in range(c['first'],c['last']+1):
            x=X[sira[c['name']]+f-c['first']]; D={}
            for i,b in enumerate(AD):
                M=np.eye(4); M[:3,:3]=q2R(x[i*7+3:i*7+7]); M[:3,3]=x[i*7:i*7+3]; O=m.kemik(b,f).copy(); O[:3,:3]/=np.linalg.norm(O[:3,:3],axis=0); D[b]=M@np.linalg.inv(O)
            B=H0@np.linalg.inv(m.kemik('head',f)); tr=lambda W:((B@np.c_[W,np.ones(len(W))].T).T[:,:3]).astype(np.float32)
            d={'raket':tr(np.concatenate([poz(m,r,f,D,ho) for r in Rk])),'elr':tr(poz(m,'oy_govde__govde',f,D,ho)[el]),'ell':np.zeros((0,3),np.float32)}
            for r in [q for q in ('sp_kol__deri','sp_kolluk__forma') if q in m.geo]: d[r]=tr(poz(m,r,f,D,ho))
            out.append((c['name'],f-c['first'],d))
    return out
if __name__=='__main__':
    import pickle; et=sys.argv[1]
    for t in sys.argv[2:]:
        m=mod(t); cl=m.meta['clips']; S=[np.linalg.norm(m.cerceve(cl[0]['first'])[:3,i]) for i in range(3)]; R=sum(Pool(4).map(is2_,[(t,cl[i::12],et,0) for i in range(12)],1),[]); pickle.dump((S,R),open(IS+'n_%s_%s.pkl'%(t,et),'wb'))
