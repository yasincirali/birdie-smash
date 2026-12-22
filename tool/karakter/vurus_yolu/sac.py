# Saç ve şapka ağları birim baş çerçevesinde
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
import numpy as np, json, kitap, beden
from nokta2 import *
VR=json.load(open(KOK+'/tool/veri/karakter.json')); SM={o['id']:o for o in VR['sac_model']}
def agx(sid,t,bant=True):
    """saç/şapka ağı birim baş çerçevesinde (V,T)"""
    o=SM.get(sid); aks=o.get('aks') if o else sid
    if aks and aks.startswith('s_'):
        V,N,U,L,ne=kitap.oku(AKS+aks+'.bytes'); V=beden.uygula(V,ne,'oyuncak' if t=='atlet' else 'oyuncak_'+t,bant); return V,np.concatenate([l[2] for l in L])
    if aks: V,_,_,T,_=oku2(AKS+aks+'.bytes'); return V.copy(),T
    m=mod(t); F=m.meta['clips'][0]['first']; a='sac_'+o['varlik']+'__sac'; g=m.geo[a]; W=m.poz(a,F); return (np.linalg.inv(m.cerceve(F))@np.c_[W,np.ones(len(W))].T).T[:,:3],g['vi'][g['T']]
def kapali(V,T):
    k=np.unique(np.round(V*2e4).astype(int),axis=0,return_inverse=True)[1].ravel()[T]; e=np.sort(np.concatenate([k[:,[0,1]],k[:,[1,2]],k[:,[2,0]]]),1); _,n=np.unique(e,axis=0,return_counts=True); return (n%2==1).mean()
