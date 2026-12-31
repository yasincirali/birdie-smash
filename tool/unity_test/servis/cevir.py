# Karakter FBX'lerini servis testinin okuduğu düz ikiliye çevirir (Unity ithalatının eşdeğeri: x aynalanır, .01 ölçek).
# Kullanım: cevir.py <çıktı klasörü> [karakter ...]
import sys, json, struct, os, numpy as np
REPO=os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','..')); sys.path.insert(0,REPO+'/tool/karakter/sprint')
import fk, fbx_oku
K=REPO+'/unity/BirdieSmash/Assets/Resources/karakter/'
class fbxoku:
    _d=staticmethod(lambda n: (n.name,n.props,[fbxoku._d(c) for c in n.ch]))
    @staticmethod
    def oku(p): return fbxoku._d(fbx_oku.load(p)[1])
    @staticmethod
    def bul(n,ad):
        for c in (n[2] if n is not None else ()):
            if c[0]==ad: return c
KLIP=['idle']
def q_of(R):
    m=R; t=np.trace(m)
    if t>0: s=np.sqrt(t+1)*2; return [(m[2,1]-m[1,2])/s,(m[0,2]-m[2,0])/s,(m[1,0]-m[0,1])/s,.25*s]
    i=int(np.argmax(np.diag(m))); j=(i+1)%3; k=(i+2)%3; s=np.sqrt(1+m[i,i]-m[j,j]-m[k,k])*2; q=[0]*4
    q[i]=.25*s; q[3]=(m[k,j]-m[j,k])/s; q[j]=(m[j,i]+m[i,j])/s; q[k]=(m[k,i]+m[i,k])/s; return q
def trs(m):
    t=m[:3,3]*1.0; s=np.linalg.norm(m[:3,:3],axis=0); R=m[:3,:3]/s
    if np.linalg.det(R)<0: s[0]*=-1; R[:,0]*=-1
    q=q_of(R); return [-t[0],t[1],t[2], q[0],-q[1],-q[2],q[3], *s]
X=np.diag([-1,1,1,1.])
def conv(ad):
    s=fk.FBXScene(K+ad+'.fbx'); meta=json.load(open(K+ad+'_clips.json')); kay=s; mk=meta
    if meta.get('klipKaynak') and meta['klipKaynak']!=ad: kay=fk.FBXScene(K+meta['klipKaynak']+'.fbx'); mk=json.load(open(K+meta['klipKaynak']+'_clips.json'))
    ids=[]; 
    def gez(i):
        ids.append(i)
        for j in s.models:
            if s.parent.get(j)==i: gez(j)
    for i in s.models:
        if s.parent.get(i) is None: gez(i)
    idx={i:k for k,i in enumerate(ids)}; out=dict(ad=ad,dugum=[],klip=[],ag=[]); B=bytearray()
    def yaz(a): o=len(B); B.extend(np.ascontiguousarray(a).tobytes()); return o
    for i in ids: out['dugum'].append(dict(ad=s.name[i],p=idx.get(s.parent.get(i),-1),t=[float(x) for x in trs(s.local(i,mk['clips'][0]['first']))]))
    for c in mk['clips']:
        pass
        f=np.arange(c['first'],c['last']+1); A=np.zeros((len(f),len(ids),10),np.float32)
        for a,ff in enumerate(f):
            for b,i in enumerate(ids):
                n=s.name[i]; j=kay.byname.get(n, kay.byname.get(meta.get('klipKaynak')) if kay is not s else None)
                A[a,b]=trs(kay.local(j,ff)) if j is not None and kay.curves.get(j) or kay is s else trs(s.local(i,ff))
        for a in range(1,len(f)):
            d=(A[a,:,3:7]*A[a-1,:,3:7]).sum(1)<0; A[a,d,3:7]*=-1
        out['klip'].append(dict(ad=c['name'],n=len(f),loop=c.get('loop',False),o=yaz(A)))
    r=fbxoku.oku(K+ad+'.fbx'); O=fbxoku.bul(r,'Objects'); C=fbxoku.bul(r,'Connections'); par={};kid={}
    for c in C[2]:
        if c[1][0]=='OO': par.setdefault(c[1][1],[]).append(c[1][2]); kid.setdefault(c[1][2],[]).append(c[1][1])
    ob={o[1][0]:o for o in O[2]}; nm=lambda i: ob[i][1][1].split('\0')[0]
    for gi,o in ob.items():
        if o[0]!='Geometry' or o[1][2]!='Mesh': continue
        mi=[p for p in par[gi] if ob.get(p,('',))[0]=='Model'][0]
        V=fbxoku.bul(o,'Vertices')[1][0].reshape(-1,3).astype(float); I=fbxoku.bul(o,'PolygonVertexIndex')[1][0].astype(int); vi=np.where(I<0,-I-1,I)
        T=[];pol=[];p=[];pn=0
        for k,x in enumerate(I):
            p.append(k)
            if x<0:
                for j in range(1,len(p)-1): T.append((p[0],p[j],p[j+1])); pol.append(pn)
                p=[];pn+=1
        T=np.array(T,int).reshape(-1,3); pol=np.array(pol,int)
        def al(ad_,v,x,n):
            l=fbxoku.bul(o,ad_)
            if l is None: return None
            m=fbxoku.bul(l,'MappingInformationType')[1][0]; rf=fbxoku.bul(l,'ReferenceInformationType')[1][0]; d=fbxoku.bul(l,v)[1][0].reshape(-1,n)
            if rf=='IndexToDirect': d=d[fbxoku.bul(l,x)[1][0]]
            return d if m=='ByPolygonVertex' else d[vi]
        N=al('LayerElementNormal','Normals','NormalsIndex',3); U=al('LayerElementUV','UV','UVIndex',2)
        if N is None: N=np.zeros((len(I),3))
        if U is None: U=np.zeros((len(I),2))
        lm=fbxoku.bul(o,'LayerElementMaterial'); mt=np.zeros(pn,int)
        if lm is not None:
            a=fbxoku.bul(lm,'Materials')[1][0]; mt=a.astype(int) if len(a)==pn else np.full(pn,int(a[0]))
        mats=[]
        for k in kid.get(mi,[]):
            if ob[k][0]=='Material':
                col=[.8,.8,.8]; pp=fbxoku.bul(ob[k],'Properties70')
                for q in pp[2]:
                    if q[1][0]=='DiffuseColor': col=[float(x) for x in q[1][4:7]]
                mats.append(dict(ad=nm(k),renk=[max(0,x)**(1/2.2) for x in col]))
        key=np.c_[vi,np.round(U*8192),np.round(N*200)].astype(np.int64); _,ilk,ters=np.unique(key,axis=0,return_index=True,return_inverse=True); ters=ters.ravel()
        T=ters[T]; vv=vi[ilk]; P=V[vv]; NN=N[ilk]; UU=U[ilk]
        bones=[];bp=[];W=np.zeros((len(V),0))
        cols=[]
        for sk in kid.get(gi,[]):
            if ob[sk][0]!='Deformer' or ob[sk][1][-1]!='Skin': continue
            for ck in kid.get(sk,[]):
                if ob[ck][0]!='Deformer': continue
                b=[k for k in kid.get(ck,[]) if ob[k][0]=='Model'][0]; q=ob[ck]; ix=fbxoku.bul(q,'Indexes'); w=np.zeros(len(V))
                if ix is not None: w[ix[1][0].astype(int)]=fbxoku.bul(q,'Weights')[1][0]
                M=fbxoku.bul(q,'Transform')[1][0].reshape(4,4).T.copy(); M=X@M@X; bones.append(idx[b]); bp.append(M); cols.append(w)
        d=dict(ad=nm(mi),dugum=idx[mi],nv=len(P),mat=mats)
        P[:,0]*=-1; NN=NN.copy(); NN[:,0]*=-1
        d['v']=yaz(P.astype(np.float32)); d['n']=yaz(NN.astype(np.float32)); d['u']=yaz(UU.astype(np.float32))
        d['alt']=[]
        for k in range(max(1,len(mats))):
            t=T[mt[pol]==k][:,[0,2,1]]; d['alt'].append(dict(n=len(t)*3,o=yaz(t.astype(np.int32))))
        if bones:
            W=np.stack(cols,1); s4=np.argsort(-W,1)[:,:4]
            if s4.shape[1]<4: s4=np.pad(s4,((0,0),(0,4-s4.shape[1])))
            w4=np.take_along_axis(W,s4,1); w4[:, W.shape[1]:]=0; w4/=np.maximum(w4.sum(1,keepdims=True),1e-9)
            d['kemik']=bones; d['bp']=yaz(np.array(bp).astype(np.float32)); d['bi']=yaz(s4[vv].astype(np.int32)); d['bw']=yaz(w4[vv].astype(np.float32))
        d['sekil']=[]
        for sk in kid.get(gi,[]):
            if ob[sk][0]!='Deformer' or ob[sk][1][-1]!='BlendShape': continue
            for ch in kid.get(sk,[]):
                for sh in kid.get(ch,[]):
                    q=ob[sh]; ix=fbxoku.bul(q,'Indexes')[1][0].astype(int); D=np.zeros((len(V),3)); D[ix]=fbxoku.bul(q,'Vertices')[1][0].reshape(-1,3); D=D[vv]; D[:,0]*=-1
                    na=np.where(np.abs(D).sum(1)>1e-7)[0]; d['sekil'].append(dict(ad=nm(sh),n=len(na),i=yaz(na.astype(np.int32)),d=yaz(D[na].astype(np.float32))))
        out['ag'].append(d)
    open(f'{CIKTI}/{ad}.json','w').write(json.dumps(out)); open(f'{CIKTI}/{ad}.bin','wb').write(bytes(B)); print(ad,len(ids),len(out['ag']),len(B))
CIKTI=sys.argv[1]
if __name__=='__main__':
    from multiprocessing import Pool
    Pool(4).map(conv,sys.argv[2:] or ['oyuncak','oyuncak_kadin','oyuncak_guclu','oyuncak_uzun','kedi','robot','hamambocegi','panda','tavsan','tuycuk','hamambocegi_erkek'],1)
