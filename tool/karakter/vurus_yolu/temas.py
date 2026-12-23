# Temas anında raketin yeri ve yüzü ne kadar değişti: python3 temas.py <gövde...>  KIYAS=ust,sonra: klibin kendi temas yerine göre
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from yol import *
import glob
def kafa_(K): W=np.einsum('nij,nmj->nmi',K.RH,K.ra)+K.H[:,None]; return W.mean(1),K.RH
def is_(a):
    t,k=a; A,Bk=[Klip(t,k,e) for e in os.environ.get('KIYAS','once,sonra').split(',')]; (a0,r0),(a1,r1)=kafa_(A),kafa_(Bk); h=A.hf; i=int(h); f=h-i; j=min(i+1,A.N-1); d=lambda x,y:(x*(1-f)+y*f)
    y=np.degrees(np.arccos(np.clip((np.einsum('nji,nji->n',r0,r1)-1)/2,-1,1))); hz=lambda c:np.linalg.norm(np.diff(c,axis=0),axis=1)*100; iv=lambda c:np.linalg.norm(np.diff(c,2,axis=0),axis=1)*100
    return '%-6s %-13s temasta raket merkezi %.2f cm, yüzü %.1f° | kare başı en çok hız %.0f→%.0f, ivme %.0f→%.0f cm'%(t,k,np.linalg.norm(d(a0[i],a0[j])-d(a1[i],a1[j]))*100,d(y[i],y[j]),hz(a0).max(),hz(a1).max(),iv(a0).max(),iv(a1).max())
if __name__=='__main__':
    import builtins; builtins.is_=is_; J=[]
    for y in sorted(glob.glob(IS+'yol_*.npy')):
        k=os.path.basename(y)[4:-4]; J+=[(t,k.split('@')[0]) for t in ({'g':['guclu'],'u':['uzun']}[k[-1]] if '@' in k else ['atlet','kadin']) if t in sys.argv[1:]]
    with Pool(4) as p:
        for x in p.imap(is_,J): print(x,flush=True)
