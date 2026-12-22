# Eniyileme: python3 eniyi.py <klip,klip> <adım> [guclu,uzun]
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from yol import *
MR_=.030; ME=.012; MK=.035; MRK={'rth':.055}   # raket payı (m); baş arkasından vuruşta hacimli saç az ezilsin diye daha geniş
WM,WA=[float(x) for x in os.environ.get('SB','5e5,.03').split(',')]; SERBEST={('bh_kill','guclu')}   # temasta da başa giren vuruş: el ve dirsek kayabilir, raketin merkezi yerinde kalır, yüzü en çok birkaç derece döner
def tolerans(K):
    f=np.arange(K.N); 
    if K.hf is None: m=np.ones(K.N)
    else: d=np.abs(f-K.hf); m=np.clip((d-1.0)/3.0,0,1); m=m*m*(3-2*m)
    s=K.sb=np.clip(1-(np.abs(f-K.hf)-1)/2.2,0,1)**3 if (K.ad,K.t) in SERBEST else None
    if s is not None: m=np.ones(K.N)
    b=np.clip(f/3,0,1)*np.clip((K.N-1-f)/3,0,1); return m*b
def veri(K,p,mr,ayr=False):
    E,H,RH,D,dn=K.coz(p); ra=np.einsum('nij,nmj->nmi',RH,K.ra)+H[:,None]; el=np.einsum('nij,nmj->nmi',RH,K.el)+H[:,None]; t=np.linspace(.25,.95,5)[None,:,None]; ko=E[:,None]*(1-t)+H[:,None]*t
    c1,y1=K.bosluk(ra); c2,y2=K.bosluk(el); c3,y3=K.bosluk(ko); w1=np.clip((y1+.80)/.25,0,1)
    c1=np.where(w1>0,c1,1)
    fl,rd=K.bilek(E,H,RH); asim=np.maximum(0,fl-80)+np.maximum(0,-70-fl)+np.maximum(0,rd-20)+np.maximum(0,-30-rd)
    # gövde: raket ve el, omurga çizgisine (yarıçap 9 cm model)
    g=0; A=K.gov
    for P_,w,yr in((ra,1,.075),(ko,2,.095)):
        best=np.full(P_.shape[:2],9.)
        for i in range(3):
            a=A[:,i][:,None]; b=A[:,i+1][:,None]-a; tt=np.clip(((P_-a)*b).sum(2)/np.maximum((b*b).sum(2),1e-9),0,1); best=np.minimum(best,np.linalg.norm(P_-a-b*tt[...,None],axis=2))
        g=g+w*(np.maximum(0,yr-best)**2).sum(1)
    om=np.maximum(0,K.omuz(E))**2; h=nr(E-K.S); sic=np.zeros(K.N); sic[1:]=np.maximum(0,((h[1:]-h[:-1])**2).sum(1)-K.sic0[1:])   # omuz sınırı; üst kol karede bugünkünden hızlı dönmez
    uz=np.maximum(0,dn-(K.la+K.lb)*.985)**2
    c=(np.maximum(0,mr-c1)**2).sum(1)*4e3+(np.maximum(0,ME*mr/MR_-c2)**2).sum(1)*4e3+(np.maximum(0,MK*min(1,mr/MR_)-c3)**2).sum(1)*6e3+asim**2*4e-3+g*3e3+uz*4e4+om*30+sic*3
    if getattr(K,'sb',None) is not None: d0=ra.mean(1)-(np.einsum('nij,nmj->nmi',K.RH,K.ra)+K.H[:,None]).mean(1); c=c+K.sb*((d0**2).sum(1)*WM+(p[:,4:]**2).sum(1)*40)+asim**2*WA
    if ayr: return c1.min(1)*100,c2.min(1)*100,c3.min(1)*100,asim,c
    return c
AG=np.array([6,6,6,1.5,.8,.8,.8]); PU=np.array([60,60,60,12,10,10,10.])
def coz(Ks,adim=900,p0=None,kp=1.,seed=0):
    for K in Ks: K.om0=K.omuz(K.E); h=nr(K.E-K.S); a=np.zeros(K.N); a[1:]=((h[1:]-h[:-1])**2).sum(1); K.sic0=np.maximum(1.05*np.maximum(a,np.roll(a,1)),np.radians(25)**2)
    N=Ks[0].N; M=tolerans(Ks[0])[:,None]; p=np.zeros((N,7)) if p0 is None else p0.copy(); m=np.zeros_like(p);v=np.zeros_like(p); h=np.array([.004]*3+[.02]*4)
    for it in range(adim):
        o=it/adim; mr=MRK.get(Ks[0].ad,MR_)*(.3+.7*min(1,o*2)); lr=.03*(1-o)**.7+.0008; g=np.zeros_like(p)
        for j in range(7):
            for y in(1,-1):
                q=p.copy(); q[:,j]+=y*h[j]
                g[:,j]+=sum(veri(K,q*M,mr) for K in Ks)*y/(2*h[j]*len(Ks))
        g+=2*AG*p*kp; q=np.pad(p*M,((2,2),(0,0))); d2=q[2:]-2*q[1:-1]+q[:-2]; gg=np.zeros_like(q); gg[2:]+=2*d2*PU;gg[1:-1]-=4*d2*PU;gg[:-2]+=2*d2*PU; g+=(gg[2:-2])*M*kp
        m=.9*m+.1*g; v=.99*v+.01*g*g; p-=lr*np.array([.35]*3+[1]*4)*(m/(1-.9**(it+1)))/(np.sqrt(v/(1-.99**(it+1)))+1e-6)
    return p*M
def yaz(K,p,b=''):
    a=veri(K,p,MR_,True); ob,oo=K.omuz(K.coz(p)[0]).max(),K.om0.max(); z=veri(K,np.zeros_like(p),MR_,True); k=np.where((np.abs(p).max(1)>.02)|(z[0]<2)|(z[1]<0))[0]
    print(K.ad,K.t,b,'temas kare %.1f'%(K.hf or -1),'raket önce %.1f sonra %.1f | el %.1f → %.1f | kol %.1f → %.1f | bilek aşım %.0f → %.0f | omuz %.2f → %.2f | en çok kayma %.1f cm el dönüş %.0f°'%(z[0].min(),a[0].min(),z[1].min(),a[1].min(),z[2].min(),a[2].min(),z[3].max(),a[3].max(),oo,ob,np.linalg.norm(p[:,:3],axis=1).max()*K.L*100,np.degrees(np.linalg.norm(p[:,4:],axis=1).max())),'kareler',k.min() if len(k) else '-',k.max() if len(k) else '-')
if __name__=='__main__':
    import time; GOV=sys.argv[3].split(',') if len(sys.argv)>3 else ['atlet','kadin']; ad=sys.argv[1].split(',')
    def is__(a):
        os.environ['OMP_NUM_THREADS']='1'; a,g=a; Ks=[Klip(t,a) for t in g]; z=time.time(); p=coz(Ks,int(sys.argv[2])); return a+('' if len(g)>1 else '@'+g[0][0]),Ks,p,time.time()-z
    import builtins; builtins.is__=is__
    with Pool(4) as P: R=P.map(is__,[(a,GOV) for a in ad] if GOV==['atlet','kadin'] else [(a,[g]) for a in ad for g in GOV],1)
    for a,Ks,p,z in R:
        for K in Ks: yaz(K,p,'%.0fs'%z)
        np.save(IS+'yol_%s.npy'%a,p)
