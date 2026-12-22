# Şapkanın saça oturması: Game/SapkaOturus.cs ve SacAg.Izgara ile aynı hesap (önizleme ve ölçüm bununla yapılır).
#   python3 sapka.py → şapka × saç × beden için inilen pay (birim baş) ve ölçek
import os, sys, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kitap, beden
AKS = os.path.dirname(beden.YOL) + '/'
AC=set("kedi kulaklik tavsan seytan tac hale simit ufo geyik isik_tac cicek_tac tek_boynuz".split()); TE=set("kaktus ordek top_sapka hediye_sapka kardan_sapka cam_agaci orumcek kurbaga fes dondurma".split()); TM=set("sovalye demir ayi kapson hayalet balkabagi kirmizi_baslik".split())
YA=set("kisa yan kazima mullet orgu kut_bob dalgali perde kase iki_orgu kivircik geriye".split())
def sec(sac,sp):   # (ağ, kip, sprint parçası görünür)
    if sac=='kel': return None,0,False
    ac=sp in AC
    if ac and (sac in YA or sac=='sprint'): return (None,0,True) if sac=='sprint' else (sac,0,False)
    if sac in YA and sp not in TM: return sac,(2 if sp in TE else 1),False
    return 'alt',0,False
_c={}
def sacag(ad,bd,kip):
    k=(ad,bd,kip)
    if k not in _c: V,N,U,L,ne=kitap.oku(AKS+'s_%s.bytes'%ad); _c[k]=beden.uygula(V,ne,bd,False,kip)
    return _c[k]
n=24; W=1.2; _g={}
def izg(ad,bd,kip):
    k=(ad,bd,kip)
    if k in _g: return _g[k]
    G=np.full((n,n),-9.); D=beden.veri(); po,a=np.meshgrid(np.linspace(0,np.pi*.6,70),np.arange(0,2*np.pi,2*np.pi/120),indexing='ij'); d=np.stack([np.sin(po)*np.sin(a),np.cos(po),np.sin(po)*np.cos(a)],-1).reshape(-1,3)
    P=kitap.MER+d*(beden.ornek(D['S'],d)+(beden.ornek(D[bd][0],d) if bd!='oyuncak' else 0))[:,None]
    if ad: P=np.r_[P,sacag(ad,bd,kip)]
    i=np.floor((P[:,[0,2]]+W)/(2*W)*n).astype(int); m=((i>=0)&(i<n)).all(1); np.maximum.at(G,(i[m,0],i[m,1]),P[m,1]); _g[k]=G; return G
def H(G,x,z):
    i=min(n-1,max(0,int((x+W)/(2*W)*n))); j=min(n-1,max(0,int((z+W)/(2*W)*n))); return G[i,j]
def tepe(bd): return izg(None,bd,0).max()
# id: ('halka',r,y0,göm,ölçek) | ('nokta',[(x,z)..],y0,göm,ölçek) | ('hava',boşluk,y0) | ('ort',dy)
T={}
T.update({
 'fes':('halka',.72,.62,.10,.92),'cam_agaci':('halka',.45,.82,.06,1),'hediye_sapka':('halka',.62,.77,.05,1),'kaktus':('halka',.50,.80,.06,1),'kardan_sapka':('halka',.45,.80,.05,1),'ordek':('halka',.40,.98,.05,1),'kurbaga':('halka',.45,.85,.05,1),'top_sapka':('halka',.62,.85,.05,1),'orumcek':('halka',.40,.90,.05,1),'dondurma':('ort',-.36),
 'kedi':('nokta',[(.55,0)],.92,.10,1),'seytan':('nokta',[(.5,.22)],.90,.06,1),'tac':('halka',.86,.98,.04,.8),'tek_boynuz':('nokta',[(0,.5)],.9,.05,1),
 'hale':('hava',.42,1.71),'simit':('hava',.40,1.66),'ufo':('hava',.45,1.78),'isik_tac':('hava',.35,1.53),
 'mantar':('ort',-.32),'pervane':('ort',-.2),'tencere':('ort',-.2),'hasir':('ort',-.15),'sombrero':('ort',-.2),'dev_tuy':('ort',-.2),'buyucu':('ort',-.12),'cupcake':('ort',-.1),'kavuk':('ort',-.05),'balkabagi':('ort',-.06),
})
def yer(sp,sac,bd):   # (dy, xz ölçek)
    t=T.get(sp); 
    if t is None: return 0.,1.
    ad,kip,spr=sec(sac,sp); G=izg(ad,bd,kip); ek=(.30 if bd!='oyuncak_kadin' else .13) if spr else 0
    if t[0]=='halka':
        _,r,y0,g,s=t; h=np.mean([H(G,r*s*np.cos(a),r*s*np.sin(a)) for a in np.arange(16)*np.pi/8]); return h+ek-g-y0*s,s
    if t[0]=='nokta':
        _,p,y0,g,s=t; h=np.mean([H(G,x*s*q,z*s) for x,z in p for q in(1,-1)]); return h+ek-g-y0*s,s
    if t[0]=='hava': return G.max()+ek*1.7+t[1]-t[2],1.
    return t[1]+(tepe(bd)-tepe('oyuncak') if t[1]>-9 else 0),t[2] if len(t)>2 else 1.
if __name__=='__main__':
    for s in T: print(s,*['%s/%s %.2f'%(h,b,yer(s,h,b)[0]) for h,b in (('kisa','oyuncak'),('kut_bob','oyuncak'),('sprint','oyuncak'),('kisa','oyuncak_kadin'),('kisa','oyuncak_guclu'),('kisa','oyuncak_uzun'))])
