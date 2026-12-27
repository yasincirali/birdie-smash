import bpy, math, os
TH=int(os.environ.get('TH','0'))
from mathutils import Vector, Euler, Quaternion, Matrix
R=__import__('os').path.dirname(__import__('os').path.abspath(__file__))+'/../../../unity/BirdieSmash/Assets/Resources/karakter/'
def lin(h):
    c=[int(h[i:i+2],16)/255 for i in (1,3,5)]; return tuple(x/12.92 if x<=.04045 else ((x+.055)/1.055)**2.4 for x in c)
def temiz(): bpy.ops.wm.read_factory_settings(use_empty=True); return bpy.context.scene
def mat(ad,tex=None,tint='#FFFFFF',rough=.55,nor=None,metal=0,emit=None,spec=.4):
    m=bpy.data.materials.new(ad); m.use_nodes=True; nt=m.node_tree; b=nt.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=metal; b.inputs['Specular IOR Level'].default_value=spec
    t=lin(tint)
    if tex:
        ti=nt.nodes.new('ShaderNodeTexImage'); ti.image=bpy.data.images.load(R+tex,check_existing=True)
        mx=nt.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.blend_type='MULTIPLY'; mx.inputs[0].default_value=1
        nt.links.new(ti.outputs['Color'],mx.inputs[6]); mx.inputs[7].default_value=(*t,1); nt.links.new(mx.outputs[2],b.inputs['Base Color'])
    else: b.inputs['Base Color'].default_value=(*t,1)
    if nor:
        ni=nt.nodes.new('ShaderNodeTexImage'); ni.image=bpy.data.images.load(R+nor,check_existing=True); ni.image.colorspace_settings.name='Non-Color'
        nm=nt.nodes.new('ShaderNodeNormalMap'); nm.inputs['Strength'].default_value=.8; nt.links.new(ni.outputs['Color'],nm.inputs['Color']); nt.links.new(nm.outputs['Normal'],b.inputs['Normal'])
    if emit: b.inputs['Emission Color'].default_value=(*lin(emit),1); b.inputs['Emission Strength'].default_value=1
    return m
def figur(tip='oyuncak',kare=2,forma='#4FA9E8',sort='#1D2C5E',sac=None,sacmodel='sprint',bant=None,raket=('#F4F6FF','#1B2340','#FFFFFF'),ayak='#FFFFFF',yer=(0,0,0),yon=0,ek=None,olcek=1):
    once=set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=R+tip+'.fbx',anim_offset=0.0)
    yeni=[o for o in bpy.data.objects if o not in once]; sc=bpy.context.scene; sc.frame_set(kare)
    insan=tip.startswith('oyuncak'); g=tip+'_govde.png'
    if not os.path.exists(R+g): g='oyuncak_govde.png'
    boya='oyuncak_kadin_boya.png' if tip=='oyuncak_kadin' else 'oyuncak_boya.png'
    M=dict(govde=mat('govde',g,rough=.6), forma=mat('forma',boya if insan else None,forma,.75), sort=mat('sort',boya if insan else None,sort,.75),
      sac=mat('sac','oyuncak_sprint_sac.png' if sac else 'oyuncak_sprint_sac_renk.png',sac or '#FFFFFF',.45,'oyuncak_sprint_sac_n.png') if sacmodel=='sprint' else mat('sac2','oyuncak_sac.png',sac or '#5A3A24',.5),
      bant=mat('bant',None,bant or '#FFFFFF',.8), cer=mat('cer',None,raket[0],.25,metal=.3), koyu=mat('koyu',None,raket[1],.4), grip=mat('grip',None,raket[2],.8), tel=mat('tel',None,'#F2F6FF',.5), ayak=mat('ayak',g,ayak,.6))
    arm=None
    for o in yeni:
        if o.type=='ARMATURE': arm=o
        if o.type!='MESH': continue
        n=o.name.split('.')[0]; s=n.split('__')[-1]
        gor=not (n.endswith('isaret') or n.startswith(('Cone','Sphere','ayk_')) or (n.startswith('sac_') and n!='sac_'+sacmodel+'__sac')) or n.startswith('ayk_klasik')
        if s=='bant' and not bant: gor=False
        if not gor: bpy.data.objects.remove(o,do_unlink=True); continue
        k={'deri':'govde','govde':'govde','kulak':'govde','forma':'forma','sort':'sort','sac':'sac','bant':'bant','bilek':'bant','cerceve':'cer','koyu':'koyu','grip':'grip','tel':'tel','tel2':'tel','ayakkabi':'ayak'}[s]
        if s=='bilek' and not bant: k='forma'
        for i in range(max(1,len(o.data.materials))):
            if len(o.data.materials)<=i: o.data.materials.append(M[k])
            else: o.data.materials[i]=M[k]
        for p in o.data.polygons: p.use_smooth=True
    if ek:
        for b,(x,y,z) in ek.items():
            pb=arm.pose.bones[b]; q=pb.matrix_basis.to_quaternion()@Euler([math.radians(v) for v in (x,y,z)]).to_quaternion(); pb.rotation_mode='QUATERNION'
            arm.animation_data_clear() if arm.animation_data and False else None
            pb.rotation_quaternion=q
    ust=bpy.data.objects.new('ust',None); sc.collection.objects.link(ust)
    for o in yeni:
        try:
            if o.parent is None: o.parent=ust
        except ReferenceError: pass
    ust.location=yer; ust.rotation_euler=(0,0,math.radians(yon)); ust.scale=(olcek,)*3
    bpy.context.view_layer.update(); return ust,arm
def isik(ad,tur,yer,hedef,guc,renk='#FFFFFF',boy=2,aci=45,yum=.4):
    l=bpy.data.lights.new(ad,tur); l.energy=guc; l.color=lin(renk)
    if tur=='AREA': l.size=boy
    if tur=='SPOT': l.spot_size=math.radians(aci); l.spot_blend=yum; l.shadow_soft_size=boy*.1
    o=bpy.data.objects.new(ad,l); bpy.context.scene.collection.objects.link(o); o.location=yer; o.rotation_euler=(Vector(hedef)-Vector(yer)).to_track_quat('-Z','Y').to_euler(); return o
def kam(yer,hedef,lens=60,orto=None):
    c=bpy.data.cameras.new('c'); c.lens=lens; o=bpy.data.objects.new('c',c); s=bpy.context.scene; s.collection.objects.link(o); o.location=yer; o.rotation_euler=(Vector(hedef)-Vector(yer)).to_track_quat('-Z','Y').to_euler(); s.camera=o
    if orto: c.type='ORTHO'; c.ortho_scale=orto
    return o
def ayar(w,h,spp=48,saydam=True,dunya='#1A3A8A',dg=.5,th=4):
    s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.device='CPU'; s.cycles.samples=spp; s.cycles.use_denoising=True; s.cycles.max_bounces=6
    s.render.film_transparent=saydam; s.render.resolution_x=w; s.render.resolution_y=h; s.render.image_settings.file_format='PNG'; s.render.image_settings.color_mode='RGBA' if saydam else 'RGB'
    s.view_settings.view_transform='Standard'; s.render.threads_mode='FIXED'; s.render.threads=TH or th
    W=bpy.data.worlds.new('w'); s.world=W; W.use_nodes=True; W.node_tree.nodes['Background'].inputs[0].default_value=(*lin(dunya),1); W.node_tree.nodes['Background'].inputs[1].default_value=dg
def ciz(yol): bpy.context.scene.render.filepath=yol; bpy.ops.render.render(write_still=True)
