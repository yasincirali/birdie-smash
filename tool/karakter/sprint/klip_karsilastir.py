import sys; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fk import *
F=FBXScene(sys.argv[1]); H=FBXScene(sys.argv[2])
clips=json.load(open(sys.argv[3] if len(sys.argv) > 3 else 'unity/BirdieSmash/Assets/Resources/karakter/oyuncak_clips.json'))['clips']
names=[n for n in F.byname if n in H.byname and (F.models[F.byname[n]].props[2] in ('LimbNode','Null') or n.startswith('raket_kafa') or n.endswith('__isaret') or n in('Cone__tuy','Sphere__mantar'))]
kt=[]
for i,c in F.curves.items():
    for p,ax in c.items():
        for a,(t,v) in ax.items(): kt.append(t[0])
kt2=[]
for i,c in H.curves.items():
    for p,ax in c.items():
        for a,(t,v) in ax.items(): kt2.append(t[0])
print('ilk anahtar', min(kt), min(kt2), 'son', )
mx=0; who=None
for c in clips:
    for f in range(c['first'],c['last']+1,2):
        for b in names:
            d=np.linalg.norm(F.world(F.byname[b],f)[:3,3]-H.world(H.byname[b],f)[:3,3])
            if d>mx: mx=d; who=(c['name'],f,b)
print('max fark', mx, who, len(names))
