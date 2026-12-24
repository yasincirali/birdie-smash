import bpy, math, sys, random, os
CIK=os.environ.get('EFEKT_CIK','/tmp/efekt'); os.makedirs(CIK,exist_ok=True)
from mathutils import Vector, noise, Matrix, Euler
def sahne(boy=256, spp=48, orto=2.2):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.device='CPU'; s.cycles.samples=spp; s.cycles.use_denoising=False
    s.render.film_transparent=True; s.render.resolution_x=s.render.resolution_y=boy; s.render.image_settings.file_format='PNG'; s.render.image_settings.color_mode='RGBA'
    s.view_settings.view_transform='Standard'; s.render.threads_mode='FIXED'; s.render.threads=2
    c=bpy.data.cameras.new('c'); c.type='ORTHO'; c.ortho_scale=orto; o=bpy.data.objects.new('c',c); s.collection.objects.link(o); o.location=(0,-6,0); o.rotation_euler=(math.pi/2,0,0); s.camera=o
    w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.62,.70,.85,1); w.node_tree.nodes['Background'].inputs[1].default_value=.75
    l=bpy.data.lights.new('g','SUN'); l.energy=2.4; l.angle=.5; lo=bpy.data.objects.new('g',l); s.collection.objects.link(lo); lo.rotation_euler=(math.radians(38),math.radians(-28),0)
    return s
def mat(ad,renk,rough=.8,trans=0):
    m=bpy.data.materials.new(ad); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*renk,1); b.inputs['Roughness'].default_value=rough
    if trans: b.inputs['Subsurface Weight'].default_value=trans; b.inputs['Subsurface Radius'].default_value=(.2,.2,.2)
    return m
def ag(ad,v,f,m,s,duz=True):
    me=bpy.data.meshes.new(ad); me.from_pydata(v,[],f); me.update(); o=bpy.data.objects.new(ad,me); s.collection.objects.link(o); o.data.materials.append(m)
    if duz:
        for p in me.polygons: p.use_smooth=True
    return o
def ciz(s,yol): s.render.filepath=yol; bpy.ops.render.render(write_still=True)
