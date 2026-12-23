# Klip karelerinin kemik dünya pozları (Unity ekseni) → IS/k_<gövde>.txt (Vurus.cs okur)
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from nokta2 import *
def q4(R):
    R=R/np.linalg.norm(R,axis=0); t=np.trace(R); 
    if t>0: s=np.sqrt(t+1)*2; q=[(R[2,1]-R[1,2])/s,(R[0,2]-R[2,0])/s,(R[1,0]-R[0,1])/s,.25*s]
    else:
        i=int(np.argmax(np.diag(R))); j=(i+1)%3;k=(i+2)%3; s=np.sqrt(max(0,1+R[i,i]-R[j,j]-R[k,k]))*2; q=[0]*4; q[i]=.25*s; q[j]=(R[j,i]+R[i,j])/s; q[k]=(R[k,i]+R[i,k])/s; q[3]=(R[k,j]-R[j,k])/s
    return np.array(q)
import re; _s=open(os.path.join(KOKD,'unity/BirdieSmash/Assets/BirdieSmash/Core/Match.cs')).read(); _i=_s.index('CLIP_N ='); CN={k:int(v) for k,v in re.findall(r'\{"(\w+)",\s*(\d+)\}',_s[_i:_s.index('};',_i)])}
def faz(c,x): n=CN.get(c,0); return (x*(n-1)+.5)/n if n>1 else x   # klip süresinin payı → oyunun fazı (PlayerView.ClipTime'ın tersi)
if __name__=='__main__':
  for t in sys.argv[1:]:
    m=mod(t); pr=m.s.parent; ad={i:n for n,i in m.s.byname.items()}; kem=[]; 
    kok=['pelvis']+[n for n in m.s.byname if '__' not in n]; 
    def ust(n):
        i=pr.get(m.s.byname[n]); return ad.get(i)
    keep=[n for n in m.s.byname if '__' not in n and any(k in n for k in('pelvis','spine','neck','head','clavicle','arm_','hand_','thumb','index','middle','ring','pinky'))]
    keep.sort(key=lambda n:len([1 for _ in iter(lambda c=[n]: c.__setitem__(0,ust(c[0])) or c[0],None)])); print(len(keep),keep[:12])
    with open(IS+'k_%s.txt'%t,'w') as o:
        for n in keep: u=ust(n); o.write('K %s %s\n'%(n,u if u in keep else '-'))
        raf=[x for x in m.geo if x.startswith('raket_kafa')][0]
        for c in m.meta['clips']:
            for f in range(c['first'],c['last']+1):
                o.write('F %s %d %.5f\n'%(c['name'],f-c['first'],faz(c['name'],(f-c['first'])/max(1,c['last']-c['first']))))
                for n in keep: M=m.kemik(n,f); q=q4(M[:3,:3]); p=M[:3,3]; o.write('%.6f %.6f %.6f %.6f %.6f %.6f %.6f\n'%(p[0],p[1],-p[2],-q[0],-q[1],q[2],q[3]))
