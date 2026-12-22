# Saç ezildikten sonra kalan derinlik: python3 ezolc.py <saç,saç>
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from ez import *
_X={}
def pozD(t,et):
    k=(t,et)
    if k not in _X:
        m=mod(t); m.yalin=m.poz; ho=Koru(m,t).alt; n=0; s={}
        for c in m.meta['clips']: s[c['name']]=(n,c['first']); n+=c['last']-c['first']+1
        X=np.fromfile(IS+'p_%s_%s.bin'%(t,et),np.float32).reshape(n,44); st={}
        def D_(F):
            if F not in st:
                for c in m.meta['clips']:
                    if c['first']<=F<=c['last']: x=X[s[c['name']][0]+F-c['first']]
                D={}
                for i,b in enumerate(AD): M=np.eye(4); M[:3,:3]=q2R(x[i*7+3:i*7+7]); M[:3,3]=x[i*7:i*7+3]; O=m.kemik(b,F).copy(); O[:3,:3]/=np.linalg.norm(O[:3,:3],axis=0); D[b]=M@np.linalg.inv(O)
                st[F]=D
            return st[F]
        m.poz=lambda a,F: poz(m,a,F,D_(F),ho); _X[k]=m
    return _X[k]
def kareN(t,et):   # klip,kare → (N birim baş, pay)
    m=pozD(t,et); X=np.fromfile(IS+'p_%s_%s.bin'%(t,et),np.float32).reshape(-1,44); F0=m.meta['clips'][0]['first']; H0=np.linalg.inv(m.cerceve(F0))@m.kemik('head',F0); g=m.geo['raket_kafa__cerceve']['V']; lo,hi=g.min(0),g.max(0); c=(lo+hi)/2; e=(hi-lo)/2; i=np.argsort(e); a=np.eye(3)[i[1]]*e[i[1]]; b=np.eye(3)[i[2]]*e[i[2]]; o={}; n=0
    for cl in m.meta['clips']:
        for F in range(cl['first'],cl['last']+1):
            x=X[n]; n+=1; O=m.kemik('hand_r',F).copy(); O[:3,:3]/=np.linalg.norm(O[:3,:3],axis=0); M=np.eye(4); M[:3,:3]=q2R(x[38:42]); M[:3,3]=x[35:38]; D=M@np.linalg.inv(O); K=D@m.kemik('raket_kafa__cerceve',F); tp=lambda p:(K@np.r_[p,1])[:3]
            mer=tp(c); A=K[:3,:3]@a; B=K[:3,:3]@b; el=x[35:38]; N=[mer+A*np.cos(k*np.pi/6)+B*np.sin(k*np.pi/6) for k in range(12)]+[mer+(A*np.cos(k*np.pi/2)+B*np.sin(k*np.pi/2))*.5 for k in range(4)]+[mer]+[el+(mer-el)*k*.12 for k in range(1,6)]; P=[PAY]*22
            for s,y in ((0,'l'),(21,'r')):
                ua,fa,w=x[s:s+3],x[s+7:s+10],x[s+14:s+17]; O=m.kemik('hand_'+y,F).copy(); O[:3,:3]/=np.linalg.norm(O[:3,:3],axis=0); M=np.eye(4); M[:3,:3]=q2R(x[s+17:s+21]); M[:3,3]=w; md=(M@np.linalg.inv(O)@m.kemik('middle_01_'+y,F))[:3,3]; N+=[w,w+(md-w)*.9,w+(md-w)*1.7,fa*.65+w*.35,fa*.35+w*.65,fa,ua*.5+fa*.5]; P+=[.30,.36,.30,.30,.30,.32,.34]
            Q=H0@np.linalg.inv(m.kemik('head',F)); N=(Q@np.c_[np.array(N),np.ones(len(N))].T).T[:,:3]; o[cl['name'],F-cl['first']]=(N,np.array(P))
    return o
if __name__=='__main__':
    os.environ['ET']='_sonra'; t='atlet'; S,X=yukle(t); O=np.array(kitap.MER)*S; NN=kareN(t,'sonra')
    for s in sys.argv[1].split(','):
        V,T=agx(s,t); ters=isaret(V,T,S)<0; T=T if ters else T[:,::-1]; R_=np.linalg.norm(V*S-O,axis=1).max(); st={}; em=0
        for c,f,ra,el,ko in X:
            N,P=NN[c,f]; W=None
            for g,Q in(('raket',ra),('el',el),('kol',ko)):
                Q=Q[np.linalg.norm(Q-O,axis=1)<R_]
                if len(Q)==0: continue
                if ic(Q,O,(V*S)[T]).max()<.005: continue
                if W is None: W,e=ez(V,N,P); em=max(em,e.max())
                d=ic(Q,O,(W*S)[T]).max()
                if d>.005: q=st.setdefault(g,{}).setdefault(c,[0,0,0]); q[1]+=1; q[0],q[2]=max((q[0],q[2]),(round(float(d)*100,1),f))
        print('%-10s ezilme en çok %.0f cm'%(s,em*14),*('| %s kare %d ençok %.1f: %s'%(g,sum(x[1] for x in k.values()),max(x[0] for x in k.values()),' '.join('%s %.1f/%d@%d'%(c,*v) for c,v in sorted(k.items(),key=lambda x:-x[1][0])[:5])) for g,k in st.items()),flush=True)
