import sys; sys.path.insert(0,'/tmp/w/bl'); from fig import *
V=Vector
def kokn(o):
    while o.parent: o=o.parent
    return o
def guncel(): bpy.context.view_layer.update()
class Poz:
    """Oyunun Rekabet.cs duruşlarının (DIK, OMUZ …) Blender karşılığı. Eksen: x sağ el yanı, y ileri, z yukarı; hedefler kol boyuna oranlı."""
    def __init__(s,arm,kare):
        s.a=arm; sc=bpy.context.scene; sc.frame_set(kare); guncel(); m={b.name:b.matrix_basis.copy() for b in arm.pose.bones}
        s.act=arm.animation_data.action if arm.animation_data else None
        arm.animation_data_clear()
        for b in arm.pose.bones: b.matrix_basis=m[b.name]
        guncel(); s.p=arm.pose.bones; s.M=arm.matrix_world.copy(); s.Mi=s.M.inverted(); s.fz=min(s.h('foot_l').z,s.h('foot_r').z)
    def h(s,n): return s.M@s.p[n].head
    def don(s,n,q):
        b=s.p[n]; w=s.M@b.matrix; o=w.translation.copy(); b.matrix=s.Mi@(Matrix.Translation(o)@q.to_matrix().to_4x4()@Matrix.Translation(-o)@w); guncel()
    def eks(s,n,ax,d): s.don(n,Quaternion(V(ax),math.radians(d)))
    def tasi(s,n,v): b=s.p[n]; w=s.M@b.matrix; b.matrix=s.Mi@(Matrix.Translation(V(v))@w); guncel()
    def ik(s,u,l,e,hedef,kutup):
        S,E,H=s.h(u),s.h(l),s.h(e); a=(E-S).length; b=(H-E).length; d=hedef-S; L=min(d.length,(a+b)*.985); d.normalize(); x=(a*a+L*L-b*b)/(2*L); r=math.sqrt(max(0,a*a-x*x)); k=V(kutup); k=(k-d*k.dot(d)).normalized(); E2=S+d*x+k*r; H2=S+d*L
        s.don(u,(E-S).rotation_difference(E2-S)); E=s.h(l); s.don(l,(s.h(e)-E).rotation_difference(H2-E))
    def kol(s,y,x,yy,z,dirsek):   # y: 'r' / 'l'; hedef omuzdan, kol boyu birimiyle
        S=s.h('upperarm_'+y); L=(s.h('lowerarm_'+y)-S).length+(s.h('hand_'+y)-s.h('lowerarm_'+y)).length; s.ik('upperarm_'+y,'lowerarm_'+y,'hand_'+y,S+V((x,yy,z))*L,dirsek)
    def bacak(s,y,hedef,diz=(0,1,0)):
        f=(s.M@s.p['foot_'+y].matrix).to_quaternion(); s.ik('thigh_'+y,'calf_'+y,'foot_'+y,V(hedef),diz); q=(s.M@s.p['foot_'+y].matrix).to_quaternion(); s.don('foot_'+y,f@q.inverted())
    def rdir(s):
        c=next(o for o in bpy.data.objects if o.name.startswith('raket_kafa') and any(kokn(o)==kokn(s.a) for _ in (0,))); dg=bpy.context.evaluated_depsgraph_get(); e=c.evaluated_get(dg); m=sum((e.matrix_world@V(v) for v in e.bound_box),V())/8
        h=(s.h('middle_01_r')+s.h('pinky_01_r')+s.h('thumb_01_r'))/3; return (m-h).normalized()
    def raket(s,x,y,z):
        s.don('hand_r',s.rdir().rotation_difference(V((x,y,z)).normalized())); el=(s.h('middle_01_r')-s.h('hand_r')).normalized(); on=(s.h('hand_r')-s.h('lowerarm_r')).normalized(); s.bilek=math.degrees(el.angle(on))
    def yumruk(s,y,k):   # sol el kapanışı
        for p in ('index','middle','ring','pinky'):
            for i in (1,2,3):
                b=s.p[f'{p}_0{i}_{y}']; ax=(s.h('pinky_01_'+y)-s.h('index_01_'+y)).normalized(); s.don(b.name,Quaternion(ax,math.radians(k)))
def ayak(p,ly,ry,lx=-.115,rx=.115):   # iki ayak yerde: sol önde, sağ geride
    p.bacak('l',(lx,ly,p.fz)); p.bacak('r',(rx,ry,p.fz))
def dik(p):    # öne eğik, ağırlık ön ayakta, raket yanda hazır, sol yumruk sıkılı
    p.tasi('pelvis',(0,.035,-.012)); p.eks('spine_01',(1,0,0),-8); p.eks('neck_01',(1,0,0),6); ayak(p,.17,-.13)
    p.kol('r',.40,.42,-.62,(1,-.5,-.5)); p.raket(-.58,.30,-.48); p.kol('l',-.36,.30,-.66,(-.9,-.7,-.2)); p.yumruk('l',28)
def omuz(p):   # raket omuzda, göğüs açık, çene yukarıda
    p.tasi('pelvis',(.015,-.012,.018)); p.eks('spine_01',(1,0,0),9); p.eks('spine_02',(0,0,1),-6); p.eks('neck_01',(1,0,0),3); ayak(p,.13,-.07,-.12,.12)
    p.kol('r',.20,.34,-.14,(1,-.1,-.6)); p.raket(.22,-.40,.90); p.kol('l',-.34,-.02,-.80,(-1,-.5,0)); p.yumruk('l',24)
def uzat(p):   # raketi rakibe uzatır
    p.tasi('pelvis',(0,.05,-.015)); p.eks('spine_01',(1,0,0),-8); p.eks('spine_02',(0,0,1),16); p.eks('neck_01',(0,0,1),-10); ayak(p,.20,-.14)
    p.kol('r',.10,.74,-.10,(.7,0,-1)); p.raket(-.04,.93,.30); p.kol('l',-.36,-.2,-.72,(-1,-.6,0)); p.yumruk('l',26)
def gard(p):   # öne eğik, raket önde dik: başı omuz hizasının üstünde, kürsünün dışına taşmaz
    p.tasi('pelvis',(0,.03,-.014)); p.eks('spine_01',(1,0,0),-7); p.eks('neck_01',(1,0,0),5); ayak(p,.17,-.13)
    p.kol('r',.30,.50,-.42,(1,-.4,-.7)); p.raket(.30,.28,.90); p.kol('l',-.40,.26,-.62,(-1,-.7,-.2)); p.yumruk('l',30)
def vsa(p,rx=.40,ry=.06,rz=.91,kx=.36,ky=.42,kz=-.50):   # tanıtım: gard, raket omuz gerisine yatık (yüzü kapatmaz)
    p.tasi('pelvis',(0,.03,-.014)); p.eks('spine_01',(1,0,0),-7); p.eks('neck_01',(1,0,0),5); ayak(p,.17,-.13)
    p.kol('r',kx,ky,kz,(1,-.4,-.7)); p.raket(rx,ry,rz); p.kol('l',-.40,.26,-.62,(-1,-.7,-.2)); p.yumruk('l',30)
def vsb(p): vsa(p,.62,-.10,.78)
def vsc(p): vsa(p,.36,.80,.48,.30,.55,-.30)
def vsd(p): vsa(p,.25,-.75,.60,.40,.30,-.45)
DURUS=dict(vsa=vsa,vsb=vsb,vsc=vsc,vsd=vsd,gard=gard,dik=dik,omuz=omuz,uzat=uzat)
def kisi(tip,durus,kare=4,**k):
    u,a=figur(tip,kare,**k); r,l,s=u.location.copy(),u.rotation_euler.copy(),u.scale.copy(); u.location=(0,0,0); u.rotation_euler=(0,0,0); u.scale=(1,1,1); guncel()
    p=Poz(a,kare); (DURUS[durus](p) if durus else None); u.location,u.rotation_euler,u.scale=r,l,s; guncel(); return u,p
if __name__=='__main__':
    L=[('oyuncak','dik',-128),('oyuncak','omuz',-128),('oyuncak','uzat',-128),('oyuncak_kadin','dik',128),('oyuncak_kadin','omuz',128),('oyuncak_kadin','uzat',128),('hamambocegi','dik',-128),('hamambocegi','omuz',-128),('robot','omuz',128),('kedi','omuz',128)]
    b=int(sys.argv[1])
    for i,(t,d,y) in list(enumerate(L))[b::4]:
        temiz(); u,p=kisi(t,d,forma='#4FA9E8',yon=y); print(t,d,y,'bilek',round(p.bilek))
        ayar(360,440,16,True,'#8FB4FF',.8,th=1); isik('a','AREA',(-3,-4,4),(0,0,.8),260,'#FFF3E0',2.5); kam((0,-6,.4),(0,0,.62),150); ciz(f'/tmp/w/out/z_{i}.png')
