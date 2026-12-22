# Raketin önce/sonra farkı: her klipte en büyük kafa yer değişimi ve vuruş karesinde (cm, açı °).
#   python3 -I raket_fark.py <once.fbx> <sonra.fbx> <MODEL_clips.json>
import sys, json; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fk import *
F=FBXScene(sys.argv[1]); H=FBXScene(sys.argv[2]); clips=json.load(open(sys.argv[3]))['clips']
for c in clips:
    n=c['last']-c['first']; mx=0; mxf=0; hit=None
    for f in range(c['first'],c['last']+1):
        a=F.world(F.byname['raket_kafa__cerceve'],f); b=H.world(H.byname['raket_kafa__cerceve'],f)
        d=np.linalg.norm(a[:3,3]-b[:3,3])
        if d>mx: mx=d; mxf=f-c['first']
    if c.get('hitK') is not None:
        fh=c['first']+round(c['hitK']*n/(c['poses']-1)); a=F.world(F.byname['raket_kafa__cerceve'],fh); b=H.world(H.byname['raket_kafa__cerceve'],fh)
        hit=np.linalg.norm(a[:3,3]-b[:3,3])
        Ra=a[:3,:3]/np.linalg.norm(a[:3,:3],axis=0); Rb=b[:3,:3]/np.linalg.norm(b[:3,:3],axis=0); ang=np.degrees(np.arccos(np.clip((np.trace(Ra.T@Rb)-1)/2,-1,1)))
        hit=(round(hit*1.75*100,1), round(ang,1))
    print('%-16s max %5.1f cm @%2d  temas (cm, °) %s'%(c['name'],mx*1.75*100,mxf,hit))
