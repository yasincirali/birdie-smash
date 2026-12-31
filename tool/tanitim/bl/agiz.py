# öfkeli ağız: yüzün ağız yaması (D biçimli, köşeleri yukarı) sütun sütun yeni üst/alt eğriye taşınır; köşeler aşağı. Derinlik yüz yüzeyini izler.
import numpy as np
def yama(d):   # ağız parçası: birleşik bileşenlerden ağız kutusundaki en kalabalığı
    v=d['h0'][:,:3] if 'h0' in d else d['h'][:,:3]; _,w=np.unique(np.round(v,5),axis=0,return_inverse=True); w=w.ravel(); par=np.arange(w.max()+1)
    def bul(i):
        while par[i]!=i: par[i]=par[par[i]]; i=par[i]
        return i
    for t in d['T']:
        a,b,c=(bul(w[k]) for k in t); par[b]=a; par[bul(w[t[2]])]=a
    kok=np.array([bul(i) for i in w]); L=[]
    for k in np.unique(kok):
        m=kok==k; p=v[m]
        if p[:,1].min()>.10 and abs(p[:,0]).max()<.06 and p[:,2].min()>.70 and p[:,2].max()<.77: L.append((m.sum(),k,p[:,2].mean(),np.ptp(p[:,0])))
    L.sort(reverse=True); return L,kok
def yap(d,h,g,bag):
    """g: 0..1 öfke; bag: 0 sıkılı diş, 1 bağırış"""
    if g<=0: return h
    if 'ag_m' not in d:
        L,kok=yama(d); gen=max(q[3] for q in L); d['ag_m']=np.isin(kok,[q[1] for q in L if q[3]>.6*gen]); v=d['h0'][:,:3]; d['ag_y']=(~d['ag_m'])&(v[:,1]>.04)&(abs(v[:,0])<.075)&(v[:,2]>.67)&(v[:,2]<.775)&True; d['ag_L']=L; d['ag_k']=np.isin(kok,[q[1] for q in L if q[3]<.45*gen])
    m=d['ag_m']; p=h[m][:,:3]; x,z=p[:,0],p[:,2]; hw=max(abs(x.min()),x.max()); xm=(x.min()+x.max())/2; hw=(x.max()-x.min())/2; u=(x-xm)/hw
    b=np.linspace(-1,1,41); ust=np.full(41,-9.); alt=np.full(41,9.); k=np.clip(np.round((u+1)*20).astype(int),0,40); np.maximum.at(ust,k,z); np.minimum.at(alt,k,z); ok=ust>-1; yu=lambda e:np.convolve(np.r_[[e[0]]*2,e,[e[-1]]*2],[.1,.2,.4,.2,.1],'valid'); g_=np.linspace(-1,1,41); U=yu(np.interp(g_,b[ok],ust[ok])); L_=yu(np.interp(g_,b[ok],alt[ok])); zt=np.interp(u,g_,U); zb=np.interp(u,g_,L_); s=np.clip((z-zb)/np.maximum(zt-zb,1e-4),0,1); s=np.where(zt-zb<4e-4,.5,s)
    c=np.clip(1-u*u,0,1)
    def eg(kose,yuk,tab,us): return kose+yuk*c**us, kose+tab*c
    t0,b0=eg(.7120,.0225,.0035,.50); t1,b1=eg(.6885,.0480,-.0050,.55)
    T=t0*(1-bag)+t1*bag; B=b0*(1-bag)+b1*bag; gx=.94*(1-bag)+1.0*bag
    nz=B+s*(T-B); nx=u*hw*gx
    Y=d['ag_y']; q=h[Y][:,:3]; A=lambda X,Z:np.c_[np.ones_like(X),X*X,Z,Z*Z,X*X*Z,X**4,Z**3]; o=.72; K,*_=np.linalg.lstsq(A(q[:,0]*20,(q[:,2]-o)*20),q[:,1],rcond=None); f=lambda X,Z:A(X*20,(Z-o)*20)@K
    ny=p[:,1]+f(nx,nz)-f(x,z)
    r=h.copy(); P=np.c_[nx,ny,nz]; r[np.where(m)[0],:3]=p*(1-g)+P*g; r[d['ag_k'],2]-=g*(.003*(1-bag)+.0085*bag); r[d['ag_k'],1]-=g*.0035*bag; return r
