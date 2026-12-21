import sys, json; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fk import *
F=FBXScene(sys.argv[1]); clips=json.load(open(sys.argv[2]))['clips']
def P(n,f): return F.world(F.byname[n],f)[:3,3]
def olc(side,f):
    e=P('lowerarm_'+side,f); w=P('hand_'+side,f); m=P('middle_01_'+side,f); i=P('index_01_'+side,f); p=P('pinky_01_'+side,f); tip=P('middle_03_'+side,f)
    df=(w-e)/np.linalg.norm(w-e); dh=(m-w)/np.linalg.norm(m-w)
    k=i-p; k-=np.dot(k,dh)*dh; k/=np.linalg.norm(k)
    n=np.cross(dh,k)
    # palm side: thumb opposite? use thumb_01 position: palm faces where thumb tip curls; fallback finger curl
    t=P('thumb_02_'+side,f)-w
    # finger curl direction (middle_03 relative to middle_01 line) points palmward
    c=tip-m; c-=np.dot(c,dh)*dh
    if np.dot(c,n)<0: n=-n
    # express forearm axis in hand frame: angle of hand relative to forearm
    fl=np.degrees(np.arctan2(np.dot(df,-n)*-1, np.dot(df,dh)))  # +: hand bent toward palm (flexion)
    fl=np.degrees(np.arctan2(-np.dot(df,n), np.dot(df,dh)))*-1
    dv=np.degrees(np.arctan2(np.dot(df,k), np.dot(df,dh)))       # + : forearm toward index side => hand deviates ulnar
    tot=np.degrees(np.arccos(np.clip(np.dot(df,dh),-1,1)))
    return fl,dv,tot
res={}
for side in 'rl':
  for c in clips:
    W={'flex':(0,0),'ext':(0,0),'rad':(0,0),'uln':(0,0),'top':(0,0)}
    for f in range(c['first'],c['last']+1):
        fl,dv,tot=olc(side,f)
        for key,val in (('flex',fl),('ext',-fl),('uln',dv),('rad',-dv),('top',tot)):
            if val>W[key][0]: W[key]=(round(val,1),f-c['first'])
    res.setdefault(side,{})[c['name']]=W
json.dump(res,open(sys.argv[3],'w'),indent=1)
for side in 'rl':
  print('bilek',side,'(deger, klip ici kare)')
  for c,v in res[side].items(): print('  %-16s'%c, ' '.join(f"{k}={v[k][0]}@{v[k][1]}" for k in v))
