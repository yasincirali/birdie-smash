# Dirsek ve diz: en çok bükme ve ters bükme (menteşe ekseni, üst kemiğin çerçevesinde bükülü karelerin ortalamasına göre).
#   python3 -I mentese_olc.py <MODEL.fbx> <MODEL_clips.json> <cikti.pkl>
import sys, json; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fk import *
F=FBXScene(sys.argv[1]); clips=json.load(open(sys.argv[2]))['clips']
J=[('dirsek_r','upperarm_r','lowerarm_r','hand_r'),('dirsek_l','upperarm_l','lowerarm_l','hand_l'),('diz_r','thigh_r','calf_r','foot_r'),('diz_l','thigh_l','calf_l','foot_l')]
def M(n,f): return F.world(F.byname[n],f)
rows={}; ALL={}; BEND={}
for ad,a,b,c in J:
    data=[]
    for cl in clips:
        for f in range(cl['first'],cl['last']+1):
            A=M(a,f);B=M(b,f);C=M(c,f)
            u=B[:3,3]-A[:3,3]; v=C[:3,3]-B[:3,3]; u/=np.linalg.norm(u); v/=np.linalg.norm(v)
            RA=A[:3,:3]/np.linalg.norm(A[:3,:3],axis=0)
            ax=RA.T@np.cross(u,v); s=np.linalg.norm(ax); ang=np.degrees(np.arctan2(s,u@v))
            data.append((cl['name'],f-cl['first'],ang,ax/s if s>1e-6 else None))
    # reference hinge axis = mean of axes where bend > 40
    ref=np.mean([d[3] for d in data if d[2]>40 and d[3] is not None],axis=0); ref/=np.linalg.norm(ref)
    mx=max(data,key=lambda d:d[2]); neg=[(d[0],d[1],round(d[2],1),round(float(d[3]@ref),2)) for d in data if d[3] is not None and d[2]>8 and d[3]@ref<-0.3]
    import pickle; ALL.setdefault(ad,set()).update((d[0],d[1]) for d in data if d[3] is not None and d[2]>8 and d[3]@ref<-0.3); BEND.setdefault(ad,{}).update({(d[0],d[1]):(d[2], float(d[3]@ref) if d[3] is not None else 1) for d in data})
    print(ad,'en çok bükme %.0f° (%s @%d)'%(mx[2],mx[0],mx[1]),' ters bükme kare sayısı',len(neg),neg[:4])

import pickle; pickle.dump((ALL,BEND),open(sys.argv[3],'wb'))
