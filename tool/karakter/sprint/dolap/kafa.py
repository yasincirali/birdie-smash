import numpy as np
C0=np.array([0,-.25,0.])
AZ=72; PO=46
def ag(n):
    d=np.load('/tmp/k/h/%s.npz'%n); V=[];T=[];k=0
    for a in d.files:
        if a.endswith('|V') and a.startswith(('sp_yuz','oy_govde','oy_yuz')): v=d[a]; t=d[a[:-1]+'T']; V.append(v);T.append(t+k);k+=len(v)
    return np.concatenate(V),np.concatenate(T)
def isin(V,T,o,D):   # ilk değil SON kesişim (dış yüzey), |r|<2.2
    A=V[T[:,0]];e1=V[T[:,1]]-A;e2=V[T[:,2]]-A; R=np.zeros(len(D)); 
    for i,d in enumerate(D):
        p=np.cross(d,e2);det=(e1*p).sum(1);ok=abs(det)>1e-12;inv=np.where(ok,1/np.where(ok,det,1),0);t0=o-A;u=(t0*p).sum(1)*inv;q=np.cross(t0,e1);v=(q@d)*inv;t=(e2*q).sum(1)*inv
        h=t[ok&(u>=-1e-6)&(v>=-1e-6)&(u+v<=1+1e-6)&(t>0)&(t<1.9)]; R[i]=h.max() if len(h) else np.nan
    return R
az=np.arange(AZ)*2*np.pi/AZ; po=np.linspace(0,np.pi*.72,PO)   # az 0 ön, +x'e; po 0 tepe
D=np.array([[np.sin(p)*np.sin(a),np.cos(p),np.sin(p)*np.cos(a)] for p in po for a in az])
if __name__=='__main__':
    from multiprocessing import Pool
    N=['atlet','kadin','guclu','uzun','eskikadin']
    with Pool(4) as P: R=P.starmap(isin,[(*[x for x in ag(n)],C0,D) for n in N])
    R=np.array(R).reshape(5,PO,AZ); np.save('kafa.npy',R)
    for a in (0,9,18,24,36): 
        print('az',a*5); 
        for k in range(0,PO,3): print('%5.0f'%np.degrees(po[k]),R[:,k,a].round(2),' y',round(-.25+R[0,k,a]*np.cos(po[k]),2))
