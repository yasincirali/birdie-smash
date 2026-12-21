# Kol karşılaştırması (önce/sonra FBX): dirsek kare başı yer değişimi, ön kol burgusu (salınım-burgu ayrışımı) aralığı ve sıçraması.
#   python3 -I kol_sicrama.py <once.fbx> <sonra.fbx> <MODEL_clips.json>
import sys, json; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fk import *
from scipy.spatial.transform import Rotation as Rot
clips=json.load(open(sys.argv[3]))['clips']
def tw(L,H):
    RL=L[:3,:3]/np.linalg.norm(L[:3,:3],axis=0); RH=H[:3,:3]/np.linalg.norm(H[:3,:3],axis=0)
    bl=RL[:,1]; bh=RH[:,1]; ax=np.cross(bl,bh); s=np.linalg.norm(ax); c=bl@bh
    q=Rot.from_rotvec(ax/s*np.arctan2(s,c)) if s>1e-9 else Rot.identity()
    x1=q.apply(RL[:,0]); x2=RH[:,0]; x1=x1-(x1@bh)*bh; x2=x2-(x2@bh)*bh; x1/=np.linalg.norm(x1); x2/=np.linalg.norm(x2)
    return np.degrees(np.arctan2(np.cross(x1,x2)@bh,x1@x2))
def ser(path):
    F=FBXScene(path); o={}
    for c in clips:
        e=[];t=[]
        for f in range(c['first'],c['last']+1):
            L=F.world(F.byname['lowerarm_r'],f); H=F.world(F.byname['hand_r'],f)
            e.append(L[:3,3]); t.append(tw(L,H))
        e=np.array(e); t=np.array(t); d=np.abs((np.diff(t)+180)%360-180)
        o[c['name']]=(np.max(np.linalg.norm(np.diff(e,axis=0),axis=1))*100, d.max(), t.min(), t.max())
    return o
A=ser(sys.argv[1]);B=ser(sys.argv[2])
print('ARALIK once %.0f..%.0f sonra %.0f..%.0f'%(min(v[2] for v in A.values()),max(v[3] for v in A.values()),min(v[2] for v in B.values()),max(v[3] for v in B.values())))
for k in A:
  if B[k]!=A[k]: print('%-16s dirsek/kare %5.1f -> %5.1f cm  burgu/kare %5.1f -> %5.1f  aralik %4.0f..%4.0f -> %4.0f..%4.0f'%(k,A[k][0],B[k][0],A[k][1],B[k][1],A[k][2],A[k][3],B[k][2],B[k][3]))
