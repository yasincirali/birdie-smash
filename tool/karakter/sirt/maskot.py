# Şapkalar maskotta ve insanda: önizleme (2026-12-23). Yeni ağlı şapka (sapka1-5.py) modelden, eski ağlı şapka dosyasından çizilir;
# eski şapkanın maskottaki yeri Game/SapkaOturus.cs (Maskot) ile aynı hesap. Üst sıra önden, alt sıra yandan; sütunlar MAS sırası.
#   python3 maskot.py out.png eski|yeni kep,geyik,tencere [panda,tuycuk]     (eski: düzeltmeden önceki yer; PX=150 karo boyu)
import os; os.environ['OMP_NUM_THREADS']='1'
import sys, json, struct; B0=os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,B0)
from onizle import *; import importlib; from bas import *; from kalip import normal; from multiprocessing import Pool; from PIL import ImageDraw
PX=int(os.environ.get('PX','150')); MOD=['sapka1','sapka2','sapka3','sapka4','sapka5','sapka6','sapka7']
FN={'yildiz':'yildiz_sapka'}
def yap(ad):
    u=getattr([m for m in map(importlib.import_module,MOD) if hasattr(m,FN.get(ad,ad))][0],FN.get(ad,ad))(); y='/tmp/_s_%d_'%os.getpid()+ad; u.t.kaydet(y+'.png',y+'_n.png'); u.C,u.Nn=resim(y+'.png'),resim(y+'_n.png'); os.remove(y+'.png'); os.remove(y+'_n.png'); return u
def sac_ekle(s,M,sp,sac,t,renk='#2b3a67'):
    if t not in INSAN: return
    ad,kip,spr=sac_sec(sac,sp)
    if not ad: return
    V,N,U,L=sac_ag(ad,t,kip); K=lambda a: resim(KAR+a+'.png'); X=V@M[:3,:3].T+M[:3,3]; q=N@np.linalg.inv(M[:3,:3]); q/=np.linalg.norm(q,axis=1)[:,None]
    for k,rgb,Tt in L: s.ekle(X,Tt,U,None if k==2 else K('oyuncak_dolap_sac'),None if k==2 else K('oyuncak_dolap_sac_n'),hx(renk) if k==0 else np.array(rgb)/255.,.4,q)
def sapka_ekle(s,M,u,sp,sac,t,dy=0.,forma=FORMA):
    H=sac_yuk(sac,sp,t); X,T,U,B=[],[],[],[]; o=0
    for p in u.p: X.append(uydurb(kisalt(sp,t,p['V']),kisalt(sp,t,p['cap']),p['W'],t,H,sp)); tt=yakasiz(sp,t,p['V'],p['T']); T.append(tt+o); U.append(p['U']); B.append(np.full(len(tt),bool(p.get('boya')))); o+=len(p['V'])
    X=np.concatenate(X)+[0,dy,0]; T=np.concatenate(T); U=np.concatenate(U); B=np.concatenate(B); N=normal(X,T); o=0
    for p in u.p:
        if p['N'] is not None: N[o:o+len(p['V'])]=p['N']
        o+=len(p['V'])
    W=X@M[:3,:3].T+M[:3,3]; q=N@np.linalg.inv(M[:3,:3]); q/=np.maximum(np.linalg.norm(q,axis=1),1e-9)[:,None]; T=T[:,::-1] if np.linalg.det(M[:3,:3])<0 else T
    for m,r in ((B,np.array(forma)/255.),(~B,(1,1,1))):
        if m.any(): s.ekle(W,T[m],U,u.C,u.Nn,r,u.parlak,q)
    return W
def sahne(ad,t,sac,f=None,u=None,raket=False,dy=0.):
    m=model(t); f=m.idle if f is None else f; s=Sahne(); spr=t in INSAN and sac_sec(sac,ad)[2]; tz=tuysuz(m) if t=='tuycuk' and ad not in TUY_KALIR else None; T0=tz and m.geo[tz[0]]['T']
    if tz: m.geo[tz[0]]['T']=tz[1]
    figur(s,t,f,sac='sprint' if spr else 'kel',raket=raket,gizle=tuple(a for a in m.geo if a.endswith('__kulak')));
    if tz: m.geo[tz[0]]['T']=T0
    M=kemik(m,'head',f)@bas_cerceve(t); sac_ekle(s,M,ad,sac,t); W=sapka_ekle(s,M,u or yap(ad),ad,sac,t,dy); return s,M,W
VERI=json.load(open(os.path.join(AKS,'..','..','veri','karakter.json'))); SAPK={x['id']:x for x in VERI['sapka'] if 'id' in x}; KEL=[x for x in VERI['sac_model'] if x.get('id')=='kel'][0]
MAS=['panda','kedi','tavsan','robot','tuycuk','hamambocegi','hamambocegi_erkek']
from importlib.machinery import SourceFileLoader as L
_e=sys.modules['beden']; sys.modules['beden']=L('beden',os.path.join(B0,'..','sprint','dolap','beden.py')).load_module(); sp=L('sapka_py',os.path.join(B0,'..','sprint','dolap','sapka.py')).load_module(); sys.modules['beden']=_e
def oku1(id_):
    b=open(AKS+id_+'.bytes','rb').read(); t=b[:4]
    if t==b'BSA1':
        tur,n=struct.unpack_from('<BH',b,4); a=np.frombuffer(b,'<f4',n*6,7).reshape(n,6).astype(float); o=7+n*24; g=b[o]; o+=1; S=[]
        for _ in range(g): c=np.array(list(b[o:o+3]))/255.; tn=struct.unpack_from('<H',b,o+4)[0]; o+=6; S.append((c,np.frombuffer(b,'<u2',tn*3,o).reshape(-1,3).astype(int))); o+=tn*6
        if SAPK[id_].get('renk'): i=np.argmax([len(x[1]) for x in S]); S[i]=(hx(SAPK[id_]['renk']),S[i][1])
        return a[:,:3],a[:,3:],None,S
    if t==b'BSA2':
        tur,n,tn=struct.unpack_from('<BHH',b,4); a=np.frombuffer(b,'<f4',3,9).astype(float); c=np.frombuffer(b,'<f4',3,21).astype(float); o=33
        V=a+np.frombuffer(b,'<u2',n*3,o).reshape(-1,3)/65535.*(c-a); o+=n*6; N=np.frombuffer(b,'i1',n*3,o).reshape(-1,3)/127.; o+=n*3; U=np.frombuffer(b,'<u2',n*2,o).reshape(-1,2)/65535.; o+=n*4
        return V,N,U,[((1.,1,1),np.frombuffer(b,'<u2',tn*3,o).reshape(-1,3).astype(int))]
    return None
def izgM(t):
    n=24;W=1.2;G=np.full((n,n),-9.); po,a=np.meshgrid(np.linspace(0,np.pi*.6,70),np.arange(0,2*np.pi,2*np.pi/120),indexing='ij'); d=np.stack([np.sin(po)*np.sin(a),np.cos(po),np.sin(po)*np.cos(a)],-1).reshape(-1,3); P=MER+d*ornekb(bas_yuzey(t),d)[:,None]+[0,bas_dy(t),0]
    i=np.floor((P[:,[0,2]]+W)/(2*W)*n).astype(int); m=((i>=0)&(i<n)).all(1); np.maximum.at(G,(i[m,0],i[m,1]),P[m,1]); return G
TIPEK={'tuycuk':-.14,'hamambocegi':.10,'hamambocegi_erkek':.06}
def yerM(sp_,t):   # (dy, en ölçeği, boy ölçeği)
    G=izgM(t); T=sp.T.get(sp_); tm=G.max()
    if T and T[0]=='halka': _,r,y0,g,s=T; h=np.mean([sp.H(G,r*s*np.cos(a),r*s*np.sin(a)) for a in np.arange(16)*np.pi/8]); return h-g-y0*s,s,s
    if T and T[0]=='nokta': _,p,y0,g,s=T; h=np.mean([sp.H(G,x*s*q,z*s) for x,z in p for q in(1,-1)]); return h-g-y0*s,s,s
    if T and T[0]=='hava': return tm+T[1]-T[2],1.,1.
    k=GEN[t]; dy=(T[1] if T else 0)+(TIPEK.get(t,0) if sp_!='hayalet' and not sp_.startswith('cp_') else 0); k*={'hayalet':1.3,'cp_bas':1.25}.get(sp_,1) if t=='tuycuk' else 1; return tm-sp.tepe('oyuncak')+dy,k,1.
def yan_g(t): R=bas_yuzey(t); d=yonb(); P=MER+d*R[...,None]; w=np.hypot(P[...,0],P[...,2]); y=P[...,1]; tp=P[0,0,1]; return np.mean([w[np.argmax(y[:,j]<tp-.7),j] for j in range(A_)])
GEN={t:yan_g(t)/yan_g('oyuncak') for t in MAS}
def sekil(s,M,X,N,U,S,C=None,Nn=None):
    W=X@M[:3,:3].T+M[:3,3]; q=N@np.linalg.inv(M[:3,:3]); q/=np.maximum(np.linalg.norm(q,axis=1),1e-9)[:,None]; f=np.linalg.det(M[:3,:3])<0
    for c,T in S: s.ekle(W,T[:,::-1] if f else T,U if U is not None else np.zeros((len(X),2)),C,Nn,c,.25,q)
def birM(a):
    ad,t,mod=a; v=oku1(ad); m=model(t); f=m.idle
    if v is None: 
        s,M,_=sahne(ad,t,'kisa')
    else:
        s=Sahne(); figur(s,t,f,sac='kel',raket=False,gizle=tuple(x for x in m.geo if x.endswith('__kulak'))); M=kemik(m,'head',f)@bas_cerceve(t); V,N,U,S=v
        if ad in ('cp_vakvak','cp_tuytaci'): V=V+KEL['tepe']
        if mod=='yeni': dy,k,ky=yerM(ad,t); V=V*[k,ky,k]+[0,dy,0]
        sekil(s,M,V,N,U,S,resim(KAR+'cp_renk.png') if U is not None else None)
    h=(M@np.array([0,.35,0,1.]))[:3]; o=np.linalg.norm(M[:3,2]); il=M[:3,2]/o; sg=M[:3,0]/np.linalg.norm(M[:3,0]); I=[]
    for az,el in ((-28,6),(-90,6)):
        r=np.radians(az);e=np.radians(el); d=(il*np.cos(r)+sg*np.sin(r))*np.cos(e)+np.array([0,np.sin(e),0]); I.append(s.ciz(h+d*11*o,h,aci=27,W=PX,H=PX))
    g=Image.new('RGB',(PX,2*PX)); g.paste(I[0],(0,0)); g.paste(I[1],(0,PX)); return g
if __name__=='__main__':
    ids=sys.argv[3].split(','); bd=sys.argv[4].split(',') if len(sys.argv)>4 else MAS; J=[(i,t,sys.argv[2]) for i in ids for t in bd]; R=Pool(4).map(birM,J,1); S=Image.new('RGB',(PX*len(bd),PX*2*len(ids)))
    for k,x in enumerate(R): S.paste(x,(k%len(bd)*PX,k//len(bd)*2*PX))
    d=ImageDraw.Draw(S); [d.text((4,i*2*PX+3),a,fill='white') for i,a in enumerate(ids)]; S.save(sys.argv[1])
