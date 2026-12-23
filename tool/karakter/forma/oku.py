# Karakter FBX'lerini bağlanma pozunda okur: python3 -I oku.py -- <Resources/karakter klasörü> <model> <çıktı.pkl> (pip install bpy)
import sys,bpy,numpy as np,pickle
K,ad,cikti=sys.argv[sys.argv.index('--')+1:][:3]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=K+'/'+ad+'.fbx',use_anim=False)
arm=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; arm.data.pose_position='REST'; bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get()
P={}
for o in bpy.data.objects:
    if o.type!='MESH': continue
    e=o.evaluated_get(dg); me=e.data; me.calc_loop_triangles(); k=len(me.loop_triangles)
    if k==0: continue
    M=np.array(o.matrix_world); V=np.empty(len(me.vertices)*3); me.vertices.foreach_get('co',V); V=V.reshape(-1,3)@M[:3,:3].T+M[:3,3]
    L=np.empty(k*3,int); me.loop_triangles.foreach_get('loops',L); T=np.empty(k*3,int); me.loop_triangles.foreach_get('vertices',T); MI=np.empty(k,int); me.loop_triangles.foreach_get('material_index',MI)
    cn=np.empty(len(me.loops)*3,np.float32); me.corner_normals.foreach_get('vector',cn); N=cn.reshape(-1,3)[L]@np.linalg.inv(M[:3,:3]); N/=np.linalg.norm(N,axis=1,keepdims=True)
    uv=np.zeros((k*3,2))
    if me.uv_layers.active: u=np.empty(len(me.loops)*2,np.float32); me.uv_layers.active.data.foreach_get('uv',u); uv=u.reshape(-1,2)[L]
    P[o.name]=dict(v=V,t=T.reshape(-1,3),n=N.reshape(-1,3,3),uv=uv.reshape(-1,3,2),mi=MI,mats=[(m.name if m else '',tuple(m.diffuse_color[:3]) if m else (1,1,1)) for m in o.data.materials],g=[[(o.vertex_groups[g.group].name,g.weight) for g in v.groups] for v in o.data.vertices] if '__forma' in o.name else None)
B={b.name:(np.array(arm.matrix_world@b.head_local),np.array(arm.matrix_world@b.tail_local)) for b in arm.data.bones}
pickle.dump(dict(P=P,B=B),open(cikti,'wb'))
for n in P:
    if '__forma' in n: print(ad,n,'tri',len(P[n]['t']),'v',len(P[n]['v']),'bb',P[n]['v'].min(0).round(3),P[n]['v'].max(0).round(3),'uv',P[n]['uv'].reshape(-1,2).min(0).round(3),P[n]['uv'].reshape(-1,2).max(0).round(3),P[n]['mats'])
