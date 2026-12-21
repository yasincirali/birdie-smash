# Baş küresine (carpisma.json) kolun girişi, önce/sonra, L = boyun-baş boyu biriminde.
#   python3 -I bas_gir.py <once.fbx> <sonra.fbx> <MODEL_clips.json> <carpisma.json> <model>
import sys, json; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fk import *
clips=json.load(open(sys.argv[3]))['clips']; bx,by,bz,br=json.load(open(sys.argv[4]))[sys.argv[5] if len(sys.argv)>5 else 'oyuncak'].get('bas',[0,0,0,0])
def ser(path):
    F=FBXScene(path); o={}
    J=lambda n,f: F.world(F.byname[n],f)[:3,3]
    for c in clips:
        m=0
        for f in range(c['first'],c['last']+1):
            hd,nk=J('head',f),J('neck_01',f); u=hd-nk; L=np.linalg.norm(u); u/=L
            s=J('clavicle_r',f)-J('clavicle_l',f); s-=u*(s@u); s/=np.linalg.norm(s); fw=np.cross(u,s)
            C=hd+(s*bx+u*by+fw*bz)*L; R=br*L
            S,E,W=J('upperarm_r',f),J('lowerarm_r',f),J('hand_r',f)
            for a,b in ((S,E),(E,W)):
                for t in np.linspace(0,1,9):
                    p=a+(b-a)*t; m=max(m,(R-np.linalg.norm(p-C))/L)
        o[c['name']]=m
    return o
A=ser(sys.argv[1]);B=ser(sys.argv[2])
for k in A:
    if abs(A[k]-B[k])>0.01: print('%-16s baş içine giriş (L) %.2f -> %.2f'%(k,A[k],B[k]))
