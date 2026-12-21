import sys, json, struct, numpy as np
sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); import fbx_oku as fbx
def eul(r):  # FBX XYZ order: v' = Rz Ry Rx v
    x,y,z=np.radians(r)
    Rx=np.array([[1,0,0],[0,np.cos(x),-np.sin(x)],[0,np.sin(x),np.cos(x)]])
    Ry=np.array([[np.cos(y),0,np.sin(y)],[0,1,0],[-np.sin(y),0,np.cos(y)]])
    Rz=np.array([[np.cos(z),-np.sin(z),0],[np.sin(z),np.cos(z),0],[0,0,1]])
    return Rz@Ry@Rx
def quat(q):
    x,y,z,w=q
    return np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
def M(t,R,s=(1,1,1)):
    m=np.eye(4); m[:3,:3]=R@np.diag(s); m[:3,3]=t; return m
class FBXScene:
    def __init__(s,path):
        v,r=fbx.load(path); ob=r.one('Objects'); s.obj={c.props[0]:c for c in ob.ch}
        s.name={i:c.props[1].split('\x00')[0] for i,c in s.obj.items()}
        s.parent={}; s.curves={}  # model id -> {'T':cn,...}
        cn_of={}; curve_of={}
        for c in r.one('Connections').ch:
            t=c.props[0]; a,b=c.props[1],c.props[2]
            if a not in s.obj: continue
            A=s.obj[a]; B=s.obj.get(b)
            if t=='OO' and A.name=='Model' and (B is None or B.name=='Model'): s.parent[a]=b if B is not None else None
            if t=='OP' and A.name=='AnimationCurveNode' and B is not None and B.name=='Model':
                s.curves.setdefault(b,{})[c.props[3]]={}; cn_of[a]=(b,c.props[3])
            if t=='OP' and A.name=='AnimationCurve': curve_of[a]=(b,c.props[3])
        for cid,(cn,ax) in curve_of.items():
            if cn in cn_of:
                mid,prop=cn_of[cn]; C=s.obj[cid]
                s.curves[mid][prop][ax]=(C.one('KeyTime').props[0]/46186158000*30.0, C.one('KeyValueFloat').props[0])
        s.models={i:c for i,c in s.obj.items() if c.name=='Model'}
        s.byname={s.name[i]:i for i in s.models}
        s.p70={i:fbx.p70(c) for i,c in s.models.items()}
    def local(s,i,f):
        p=s.p70[i]; T=list(p.get('Lcl Translation',[0,0,0])[:3]); R=list(p.get('Lcl Rotation',[0,0,0])[:3]); S=list(p.get('Lcl Scaling',[1,1,1])[:3])
        cv=s.curves.get(i,{})
        for prop,arr in (('Lcl Translation',T),('Lcl Rotation',R),('Lcl Scaling',S)):
            for ax,(kt,kv) in cv.get(prop,{}).items():
                k='XYZ'.index(ax[-1]); arr[k]=float(np.interp(f,kt,kv))
        pre=p.get('PreRotation'); Rm=eul(R)
        if pre: Rm=eul(pre[:3])@Rm
        return M(T,Rm,S)
    def world(s,i,f):
        m=s.local(i,f); p=s.parent.get(i)
        while p is not None: m=s.local(p,f)@m; p=s.parent.get(p)
        return m
class GLB:
    def __init__(s,path):
        d=open(path,'rb').read(); cl=struct.unpack('<I',d[12:16])[0]; s.j=json.loads(d[20:20+cl]); off=20+cl; bl=struct.unpack('<I',d[off:off+4])[0]; s.b=d[off+8:off+8+bl]
        s.nodes=s.j['nodes']; s.parent={}
        for i,n in enumerate(s.nodes):
            for c in n.get('children',[]): s.parent[c]=i
        s.byname={n.get('name'):i for i,n in enumerate(s.nodes)}
        s.anims={a['name']:a for a in s.j['animations']}
    def acc(s,i):
        a=s.j['accessors'][i]; bv=s.j['bufferViews'][a['bufferView']]
        n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']]
        dt={5126:np.float32,5123:np.uint16,5125:np.uint32,5121:np.uint8,5122:np.int16,5120:np.int8}[a['componentType']]
        o=bv.get('byteOffset',0)+a.get('byteOffset',0); st=bv.get('byteStride')
        isz=np.dtype(dt).itemsize*n
        if st and st!=isz:
            raw=np.frombuffer(s.b,dtype=np.uint8,count=st*a['count'],offset=o).reshape(a['count'],st)[:,:isz].copy()
            arr=raw.view(dt).reshape(a['count'],n)
        else: arr=np.frombuffer(s.b,dtype=dt,count=a['count']*n,offset=o).reshape(a['count'],n)
        if a.get('normalized'): arr=arr.astype(np.float32)/np.iinfo(dt).max
        return arr
    def pose(s,anim,t):
        trs={}
        for i,n in enumerate(s.nodes): trs[i]=[np.array(n.get('translation',[0,0,0]),float),np.array(n.get('rotation',[0,0,0,1]),float),np.array(n.get('scale',[1,1,1]),float)]
        if anim:
            a=s.anims[anim]
            for ch in a['channels']:
                sm=a['samplers'][ch['sampler']]; inp=s.acc(sm['input'])[:,0]; out=s.acc(sm['output']); nd=ch['target']['node']; p=ch['target']['path']
                if p=='weights': continue
                k={'translation':0,'rotation':1,'scale':2}[p]
                if t<=inp[0]: v=out[0]
                elif t>=inp[-1]: v=out[-1]
                else:
                    j=np.searchsorted(inp,t)-1; u=(t-inp[j])/(inp[j+1]-inp[j]); a0,b0=out[j].astype(float),out[j+1].astype(float)
                    if sm.get('interpolation')=='STEP': v=a0
                    elif k==1:
                        if np.dot(a0,b0)<0: b0=-b0
                        v=a0*(1-u)+b0*u; v=v/np.linalg.norm(v)
                    else: v=a0*(1-u)+b0*u
                trs[nd][k]=np.array(v,float)
        s._trs=trs
    def local(s,i): t,r,sc=s._trs[i]; return M(t,quat(r),sc)
    def world(s,i):
        m=s.local(i); p=s.parent.get(i)
        while p is not None: m=s.local(p)@m; p=s.parent.get(p)
        return m
    def duration(s,anim):
        a=s.anims[anim]; return max(float(s.acc(sm['input'])[-1,0]) for sm in a['samplers'])
