# Raket, el, ön kolun kafatasına en yakın uzaklığı: ET=_once|_sonra python3 kafa.py <gövde...>
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from olc import *
for t in sys.argv[1:] or ('atlet','kadin'):
    S,X=yukle(t); Mr=np.array(kitap.MER); st={}
    for c,f,ra,el,ko in X:
        for g,P in(('raket',ra),('el',el),('kol',ko)):
            u=P/S-Mr; r=np.linalg.norm(u,axis=1); w=r<1.6; 
            if not w.any(): continue
            u=u[w];r=r[w]; d=(r-kitap.S(u/r[:,None]))*14; m=float(d[u[:,1]>-.45].min()) if (u[:,1]>-.45).any() else 9
            q=st.setdefault(g,{}).setdefault(c,[99,0,0]); q[1]+=m<0
            if m<q[0]: q[0],q[2]=m,f
    for g,k in st.items(): print(t,g,'kafatasına en yakın cm (- içeride):',' '.join('%s %.1f/%d@%d'%(c,*v) for c,v in sorted(k.items(),key=lambda x:x[1][0])[:14]))
