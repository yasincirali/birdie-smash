# Raket, el ve kolun saçın içinde kalan derinliği (ışın boyu): ET=_once|_sonra python3 olc.py <gövde> <saç,saç>
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from sac import *; import ctypes, collections, time, pickle, subprocess
if not os.path.exists(IS+'isin.so'): subprocess.check_call(['gcc','-O3','-ffast-math','-march=native','-fopenmp','-shared','-fPIC','-o',IS+'isin.so',os.path.join(os.path.dirname(os.path.abspath(__file__)),'isin.c'),'-lm'])
L=ctypes.CDLL(IS+'isin.so'); fp=ctypes.POINTER(ctypes.c_float); p_=lambda a:a.ctypes.data_as(fp)
def ic(P,O,T3):   # P (n,3), T3 (t,3,3) dışa bakan saat yönü tersi → işaret işareti çağıran belirler
    P=np.ascontiguousarray(P,np.float32); d=np.zeros(len(P),np.float32); T3=np.ascontiguousarray(T3,np.float32); O=np.asarray(O,np.float32); L.isin(len(P),p_(P),p_(O),len(T3),p_(T3),p_(d)); return d
def rtopo(t):
    m=mod(t); n=0; T=[]
    for x in [x for x in m.geo if x.startswith('raket')]: g=m.geo[x]; T.append(g['vi'][g['T']]+n); n+=len(g['V'])
    return np.concatenate(T)
def yogun(V0,T,ad):   # üçgenleri ad aralıkla örnekleyen sabit ağırlıklar
    I=[];W=[]
    for a,b,c in T:
        u=V0[[a,b,c]]; k=max(1,int(np.ceil(max(np.linalg.norm(u[0]-u[1]),np.linalg.norm(u[1]-u[2]),np.linalg.norm(u[2]-u[0]))/ad)))
        for i in range(k+1):
            for j in range(k+1-i): I.append((a,b,c)); W.append((i/k,j/k,1-(i+j)/k))
    I=np.array(I);W=np.array(W); K=np.round((V0[I]*W[...,None]).sum(1)/(.6*ad)).astype(int); _,s=np.unique(K,axis=0,return_index=True); return I[s],W[s].astype(np.float32)
def yukle(t):
    S,R=pickle.load(open(IS+'n_%s%s.pkl'%(t,os.environ.get('ET','')),'rb')); S=np.array(S,np.float32); T=rtopo(t); I,W=yogun(R[0][2]['raket']*S,T,.012); X=[]
    for c,f,d in R: X.append((c,f,(d['raket'][I]*W[...,None]).sum(1)*S,np.concatenate([d['elr'],d['ell']])*S,np.concatenate([d[k] for k in d if k.startswith('sp_ko')]+[np.zeros((0,3),np.float32)])*S))
    return S,X
def isaret(V,T,S):   # yüzler dışa mı bakıyor
    t=(V*S)[T]; n=np.cross(t[:,1]-t[:,0],t[:,2]-t[:,0]); c=t.mean(1)-np.array(kitap.MER)*S; return 1 if (np.einsum('ij,ij->i',n,c)>0).sum()>len(t)/2 else -1
if __name__=='__main__':
    S_=sys.argv[2].split(','); t=sys.argv[1]; S,X=yukle(t); O=np.array(kitap.MER)*S; print(t,'raket noktası',len(X[0][2]),'el',len(X[0][3]))
    for s in S_:
        V,T=agx(s,t); T3=(V*S)[T]; 
        if isaret(V,T,S)>0: pass
        else: T3=T3[:,::-1]
        # det>0 ⇔ ışın içe bakan? kontrol: dışa bakan yüz normal·D>0 → det<0
        T3=T3[:,::-1]; R_=np.linalg.norm(T3.reshape(-1,3)-O,axis=1).max(); st={}; z=time.time()
        for c,f,ra,el,ko in X:
            for g,P in(('raket',ra),('el',el),('kol',ko)):
                P=P[np.linalg.norm(P-O,axis=1)<R_]
                if len(P)==0: continue
                d=ic(P,O,T3).max()
                if d>.005: q=st.setdefault(g,{}).setdefault(c,[0,0,0]); q[1]+=1; q[0],q[2]=max((q[0],q[2]),(round(float(d)*100,1),f))
        print('%-11s %.0fs'%(s,time.time()-z),*('| %s kare %d ençok %.1f: %s'%(g,sum(x[1] for x in k.values()),max(x[0] for x in k.values()),' '.join('%s %.1f/%d@%d'%(c,*v) for c,v in sorted(k.items(),key=lambda x:-x[1][0])[:6])) for g,k in st.items()))
