# SacEz.cs'in aynısı (ölçüm ve önizleme)
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from olc import *
PAY,GEN,YUM,KAT,ORAN,ALT,BAS,GERI=[float(x) for x in os.environ.get('EZ','.10,.30,.40,.12,.70,.07,26,7').split(',')]
def sm_(t): t=np.clip(t,0,1); return t*t*(3-2*t)
def hedef(V,N,pay):   # istenen ezilme (birim baş); V köşe (n,3), N nokta (m,3), pay (m)
    M=np.array(kitap.MER); w=V-M; r=np.linalg.norm(w,axis=1); y=w/r[:,None]; e=np.zeros(len(V)); n=N-M; g=np.linalg.norm(n,axis=1); rm=r.max()
    for j in range(len(N)):
        if g[j]-pay[j]>rm or g[j]<.3: continue
        yj=n[j]/g[j]; lim=max(g[j]-pay[j],float(kitap.S(yj[None])[0])+.03); x=r-lim+KAT; c=y@yj; dik=g[j]*np.sqrt(np.maximum(0,1-c*c)); t=np.where(dik<=GEN,1,1-(dik-GEN)/YUM); a=(x>0)&(c>.5)&(dik<GEN+YUM); q=np.where(a,(x-KAT*x/np.maximum(KAT+x,1e-6))*sm_(t),0); e=np.maximum(e,q)
    ust=np.maximum(1e-4,(r-kitap.S(y)-ALT)*ORAN); return ust*(1-np.exp(-e/ust)),y,r
def ez(V,N,pay,e0=None,dt=0):   # e0: önceki karenin ezilmesi (dt 0: tek kare poz)
    e,y,r=hedef(V,N,pay)
    if dt>0: e0=np.zeros(len(V)) if e0 is None else e0; e=e0+(e-e0)*(1-np.exp(-dt*np.where(e>e0,BAS,GERI)))
    return np.array(kitap.MER)+y*(r-e)[:,None],e
