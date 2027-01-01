# Unity dökümü (EkranTuruTanitim.TnDok) → Blender ağı. Eksen: Unity (x,y,z) → Blender (x,z,y) (el değişir: üçgen sırası çevrilir).
import json,gzip,os,numpy as np,bpy,math
from mathutils import Matrix
DK=os.environ.get('DK','/tmp/w/dk/')
def srgb(c): return tuple((x/12.92 if x<=.04045 else ((x+.055)/1.055)**2.4) for x in c[:3])
_mc={}
_KIM=[None]   # figür adı: aynı adlı ama ten rengi farklı dokular (ov_<figür>__<doku>)
def malzeme(m,ten=None):
    kim=_KIM[0]; ov=lambda ad:os.path.join(os.path.dirname(os.path.abspath(__file__)),'ov_%s__%s'%(kim,ad))
    anahtar=json.dumps(m,sort_keys=True)+(kim if kim and any(isinstance(v,str) and os.path.exists(ov(v)) for v in m.values()) else '')
    if anahtar in _mc: return _mc[anahtar]
    b=bpy.data.materials.new(m.get('ad','x')); b.use_nodes=True; nt=b.node_tree; p=nt.nodes['Principled BSDF']; col=m.get('_Color',[1,1,1,1]); c=srgb(col); sh=m.get('golge','')
    p.inputs['Roughness'].default_value=max(.28,1-m.get('_Glossiness',.25)*.85); p.inputs['Metallic'].default_value=min(.6,m.get('_Metallic',0)); p.inputs['Specular IOR Level'].default_value=.4; p.inputs['Base Color'].default_value=(*c,1)
    N=nt.nodes.new; L=nt.links.new
    def res(ad,renk=True):
        yol=ov(ad) if kim and os.path.exists(ov(ad)) else DK+ad
        if not os.path.exists(yol): return None
        im=bpy.data.images.load(yol,check_existing=True); im.colorspace_settings.name='sRGB' if renk else 'Non-Color'; return im
    if 'Forma' in sh and m.get('_MainTex'):
        im=res(m['_MainTex'],False)
        if im:
            u=N('ShaderNodeUVMap'); u.uv_map='uv2'; t=N('ShaderNodeTexImage'); t.image=im; L(u.outputs[0],t.inputs[0]); s=N('ShaderNodeSeparateColor'); L(t.outputs[0],s.inputs[0])
            def mx(a,bcol,f):
                x=N('ShaderNodeMix'); x.data_type='RGBA'; L(a,x.inputs[6]); x.inputs[7].default_value=(*bcol,1); L(f,x.inputs[0]); return x.outputs[2]
            r=N('ShaderNodeRGB'); r.outputs[0].default_value=(*c,1); o=mx(r.outputs[0],srgb(m.get('_Kar',[1,1,1,1])),s.outputs[0]); o=mx(o,srgb(m.get('_Vur',[0,0,.2,1])),s.outputs[1])
            h=N('ShaderNodeMath'); h.operation='MULTIPLY'; L(s.outputs[2],h.inputs[0]); h.inputs[1].default_value=1.12; k=N('ShaderNodeVectorMath'); k.operation='SCALE'; L(o,k.inputs[0]); L(h.outputs[0],k.inputs['Scale']); L(k.outputs[0],p.inputs['Base Color'])
        p.inputs['Roughness'].default_value=.72
    elif m.get('_MainTex'):
        im=res(m['_MainTex'])
        if im:
            u=N('ShaderNodeUVMap'); u.uv_map='uv'; t=N('ShaderNodeTexImage'); t.image=im; mp=N('ShaderNodeMapping'); st=m.get('st',[1,1,0,0]); mp.inputs['Scale'].default_value=(st[0],st[1],1); mp.inputs['Location'].default_value=(st[2],st[3],0); L(u.outputs[0],mp.inputs[0]); L(mp.outputs[0],t.inputs[0])
            x=N('ShaderNodeMix'); x.data_type='RGBA'; x.blend_type='MULTIPLY'; x.inputs[0].default_value=1; L(t.outputs[0],x.inputs[6]); x.inputs[7].default_value=(*c,1); L(x.outputs[2],p.inputs['Base Color'])
            if 'Kordaj' in sh or m.get('kuyruk',2000)>=2450: L(t.outputs[1],p.inputs['Alpha'])
            elif 'boya' in m['_MainTex']:
                gm=N('ShaderNodeNewGeometry'); ic=N('ShaderNodeVectorMath'); ic.operation='DOT_PRODUCT'; L(gm.outputs['Normal'],ic.inputs[0]); L(gm.outputs['True Normal'],ic.inputs[1]); es=N('ShaderNodeMath'); es.operation='GREATER_THAN'; es.inputs[1].default_value=-.05; L(ic.outputs['Value'],es.inputs[0]); L(es.outputs[0],p.inputs['Alpha'])   # kıvrımda ters dönen üçgen (normal çelişkisi) siyah delik gibi görünmesin: altındaki düzgün yüz görünür
    if m.get('kuyruk',2000)>=2900 and not m.get('_MainTex'): p.inputs['Alpha'].default_value=max(.05,col[3])
    e=m.get('_EmissionColor')
    if e and sum(e[:3])>.02: p.inputs['Emission Color'].default_value=(*srgb(e),1); p.inputs['Emission Strength'].default_value=1
    _mc[anahtar]=b; return b
class Figur:
    def __init__(s,ad,atla=()):
        _KIM[0]=ad.split('_')[0]
        s.J=J=json.load(open(DK+f'dk_{ad}.json')); ag=gzip.open(DK+f'dk_{ad}.ag.gz').read(); hr=np.frombuffer(gzip.open(DK+f'dk_{ad}.hrk.gz').read(),dtype=np.uint8)
        nd=len(J['dugum']); np_=len(J['parcalar']); K=J['kare']; kb=nd*48+np_; hr=hr[:K*kb].reshape(K,kb); s.K=K; s.hz=J['hz']; s.W=hr[:,:nd*48].copy().view('<f4').reshape(K,nd,3,4); s.acik=hr[:,nd*48:]
        s.sek=[]; s.sagr=None   # yüz şekilleri (köşe + normal farkı) ve kare başına ağırlık
        if os.path.exists(DK+f'dk_{ad}.sekil.json'):
            SJ=json.load(open(DK+f'dk_{ad}.sekil.json')); sb=np.frombuffer(gzip.open(DK+f'dk_{ad}.sek.gz').read(),'<f4'); o=0
            for q in SJ: n=q['v']*3; s.sek.append((q['p'],sb[o:o+n].reshape(-1,3),sb[o+n:o+2*n].reshape(-1,3),q['tam'],q['ad'])); o+=2*n
            if SJ: s.sagr=np.frombuffer(gzip.open(DK+f'dk_{ad}.sag.gz').read(),'<f4').reshape(K,len(SJ))
        s.kok=bpy.data.objects.new('kok_'+ad,None); bpy.context.scene.collection.objects.link(s.kok); s.p=[]
        for i,P in enumerate(J['parcalar']):
            if any(a in P['ad'] for a in atla) or not s.acik[:,i].any(): continue
            o=P['off']; n=P['v']; f=lambda c,d='<f4':None
            def oku(say,tip):
                nonlocal o; b=np.dtype(tip).itemsize*say; r=np.frombuffer(ag,dtype=tip,count=say,offset=o); o+=b; return r
            v=oku(n*3,'<f4').reshape(n,3); nr=oku(n*3,'<f4').reshape(n,3); uv=oku(n*2,'<f4').reshape(n,2); u2=oku(n*2,'<f4').reshape(n,2); bi=bw=bp=None
            if P['deri']: q=oku(n,np.dtype([('i','<i2',4),('w','<f4',4)])); bi=q['i'].astype(int); bw=q['w'].copy()
            tr=[oku(t,'<i4').reshape(-1,3) for t in P['ucgen']]
            if P['deri']: bp=oku(P['bind']*12,'<f4').reshape(-1,3,4)
            T=np.concatenate(tr) if tr else np.zeros((0,3),int); mi=np.concatenate([np.full(len(t),k) for k,t in enumerate(tr)]) if tr else []
            if len(T)==0: continue
            # aynı yerdeki köşeleri birleştirme yok: normaller Unity'nin (özel normal)
            T=T[:,[0,2,1]]; me=bpy.data.meshes.new(P['ad']); me.from_pydata((v[:,[0,2,1]]).tolist(),[],T.tolist())
            for k,m in enumerate(P['mat'] or [{}]): me.materials.append(malzeme(m))
            me.polygons.foreach_set('material_index',np.minimum(mi,max(0,len(P['mat'])-1)).astype(np.int32)); me.polygons.foreach_set('use_smooth',np.ones(len(T),bool))
            for ad2,U in (('uv',uv),('uv2',u2)): l=me.uv_layers.new(name=ad2); l.data.foreach_set('uv',U[T.reshape(-1)].astype(np.float32).ravel())
            ob=bpy.data.objects.new(ad+'_'+P['ad'],me); bpy.context.scene.collection.objects.link(ob); ob.parent=s.kok
            h=np.c_[v,np.ones(n)].astype(np.float64); d=dict(o=ob,i=i,h=h,nr=nr,T=T,uv=uv,dug=P['dugum'],deri=P['deri'],fark=len(np.unique(np.round(v,5),axis=0))<n)
            if P['deri']:
                B=np.zeros((len(bp),4,4)); B[:,:3]=bp; B[:,3,3]=1; d.update(B=B,km=np.array(P['kemik'][:len(bp)]),bi=np.minimum(bi,len(bp)-1),bw=bw/np.maximum(1e-6,bw.sum(1,keepdims=True)))
            s.p.append(d)
    def yumusat(s,adlar,sv=2):   # yakın plan: az köşeli ağ kaynaklanır, yüzey bölünür (siluet yuvarlanır); renk parça başına sabit uv
        import bmesh
        for d in s.p:
            if not any(a in d['o'].name for a in adlar): continue
            v=d['h'][:,:3]; anah=np.round(v,5) if not d['deri'] else np.c_[np.round(v,5),d['km'][d['bi'][:,0]]]; _,ilk,w=np.unique(anah,axis=0,return_index=True,return_inverse=True); w=w.ravel(); T=w[d['T']]; o=d['o']; e=o.data
            n=len(d['T']); mi=np.empty(n,np.int32); e.polygons.foreach_get('material_index',mi); U=[]
            for l in e.uv_layers: q=np.empty(n*6,np.float32); l.data.foreach_get('uv',q); U.append((l.name,q.reshape(n,3,2)))
            iyi=(T[:,0]!=T[:,1])&(T[:,1]!=T[:,2])&(T[:,0]!=T[:,2]); T=T[iyi]; mi=mi[iyi]; me=bpy.data.meshes.new(e.name+'_y'); me.from_pydata(v[ilk][:,[0,2,1]].tolist(),[],T.tolist())
            for m in e.materials: me.materials.append(m)
            me.polygons.foreach_set('material_index',mi); me.polygons.foreach_set('use_smooth',np.ones(len(T),bool))
            for ad,q in U: me.uv_layers.new(name=ad).data.foreach_set('uv',q[iyi].astype(np.float32).ravel())
            b=bmesh.new(); b.from_mesh(me); bmesh.ops.join_triangles(b,faces=b.faces[:],angle_face_threshold=math.radians(50),angle_shape_threshold=math.radians(50),cmp_uvs=True,cmp_materials=True); b.to_mesh(me); b.free(); o.data=me; m=o.modifiers.new('alt','SUBSURF'); m.levels=m.render_levels=sv; d['wf']=ilk
    def dugum(s,ad): return [i for i,n in enumerate(s.J['dugum']) if n==ad or n.startswith(ad)]
    def mat(s,f,i=None):   # ara değerli dünya matrisleri
        f=min(max(f,0),s.K-1.0001) if s.K>1 else 0; a=int(f); u=f-a; W=s.W[a] if u<1e-4 or s.K<2 else s.W[a]*(1-u)+s.W[a+1]*u; return W if i is None else W[i]
    bas=None   # (düğüm adları, derece fn): baş öne eğme (tekerlek ekseni figürün x'i), boyun ekleminden
    def basegim(s,W,der):
        i=s.dugum('head')[0]; H=W[i].copy(); o=H[:,3].copy(); a=math.radians(der); ax=np.array(s.bas_eks,float); ax/=np.linalg.norm(ax); K_=np.array([[0,-ax[2],ax[1]],[ax[2],0,-ax[0]],[-ax[1],ax[0],0]]); R=np.eye(3)+math.sin(a)*K_+(1-math.cos(a))*K_@K_
        yak=[j for j,n in enumerate(s.J['dugum']) if n=='head' or n in('sac',) or (n in('aks','rk_kas') and np.linalg.norm(W[j][:,3]-o)<.75 and W[j][1,3]>o[1]-.05)]
        for j in yak: W[j][:,:3]=R@W[j][:,:3]; W[j][:,3]=o+R@(W[j][:,3]-o)
    dizsin=None
    def diz(s,W):   # diz bükülmesini sınırla: baldır, ayak ve parmak ucu diz çevresinde geri açılır (aşırı bükülmede diz derisi yırtılıyor)
        for y in 'lr':
            t,c,f,b=[s.J['dugum'].index(n+y) for n in ('thigh_','calf_','foot_','ball_')]; H,D,A=(W[i][:,3].copy() for i in (t,c,f)); u=(D-H)/np.linalg.norm(D-H); v=(A-D)/np.linalg.norm(A-D); aci=math.degrees(math.acos(max(-1,min(1,float(u@v))))); 
            if aci<=s.dizsin-14: continue
            x=aci-(s.dizsin-14); yeni=s.dizsin-14+14*(1-math.exp(-x/14)); ax=np.cross(u,v); n=np.linalg.norm(ax)
            if n<1e-6: continue
            ax/=n; a=math.radians(yeni-aci); K_=np.array([[0,-ax[2],ax[1]],[ax[2],0,-ax[0]],[-ax[1],ax[0],0]]); R=np.eye(3)+math.sin(a)*K_+(1-math.cos(a))*K_@K_
            for j in (c,f,b): W[j][:,:3]=R@W[j][:,:3]; W[j][:,3]=D+R@(W[j][:,3]-D)
    bas_eks=(1,0,0); egim=0
    def koy(s,f):
        W=s.mat(f).astype(np.float64).copy()
        if s.egim: s.basegim(W,s.egim)
        if s.dizsin: s.diz(W)
        a=int(min(max(round(f),0),s.K-1))
        yw=None
        if s.sagr is not None: q=min(max(f,0),s.K-1.001); i0=int(q); yw=s.sagr[i0]*(1-q+i0)+s.sagr[min(i0+1,s.K-1)]*(q-i0); yw=np.array([yw[j]*(1-getattr(s,'yuzg',0))+getattr(s,'yuzg',0)*getattr(s,'yuz',{}).get(k[4],yw[j]) for j,k in enumerate(s.sek)])
        for d in s.p:
            on=bool(s.acik[a,d['i']]); d['o'].hide_render=not on
            if not on: continue
            if yw is not None and any(k[0]==d['i'] for k in s.sek):
                if 'h0' not in d: d['h0']=d['h'].copy(); d['nr0']=np.array(d['nr'],float)
                d['h']=d['h0'].copy(); d['nr']=d['nr0'].copy()
                for j,(pi,dv,dn,tam,_) in enumerate(s.sek):
                    if pi==d['i'] and abs(yw[j])>.01: d['h'][:,:3]+=dv*(yw[j]/tam); d['nr']+=dn*(yw[j]/tam)
            if getattr(s,'agiz',None) and d['o'].name.split('.')[0].endswith('sp_yuz__deri'): d['h']=s.agiz(d,d['h'])
            if getattr(s,'hb',None) and 'hb_govde' in d['o'].name: d['h']=s.hb(d,d['h0'] if 'h0' in d else d['h'])
            if d['deri']:
                S=np.einsum('bij,bjk->bik',W[d['km']],d['B']); M=np.einsum('vk,vkij->vij',d['bw'],S[d['bi']]); P=np.einsum('vij,vj->vi',M,d['h']); Nn=np.einsum('vij,vj->vi',M[:,:,:3],d['nr'])
            else: M=W[d['dug']]; P=d['h']@M.T; Nn=d['nr']@M[:,:3].T
            me=d['o'].data
            if 'wf' in d: me.vertices.foreach_set('co',P[d['wf']][:,[0,2,1]].astype(np.float32).ravel()); me.update(); continue
            me.vertices.foreach_set('co',P[:,[0,2,1]].astype(np.float32).ravel()); Nn=Nn[:,[0,2,1]]; Nn/=np.maximum(1e-9,np.linalg.norm(Nn,axis=1,keepdims=True)); me.normals_split_custom_set_from_vertices(Nn.tolist()); me.update()
    def yer(s,f,ad):   # düğümün dünya yeri (kökün yerelinde, Blender ekseni)
        w=s.mat(f)[s.dugum(ad)[0]]; return np.array((w[0,3],w[2,3],w[1,3]))
