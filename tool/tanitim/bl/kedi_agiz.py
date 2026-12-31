# kedinin ağzı: boyalı gülüş dokudan silindi (dkt_kedi_agizsiz), yerine kafaya bağlı, yüz yüzeyini izleyen ağız. s=0..1 şaşkın (yuvarlak), o: 0 sıkılı/aşağı kıvrık çizgi, 1 bağırış
import bpy,numpy as np,os
NU_,NS=33,13
def renk(ad,c,r=.5):
    b=bpy.data.materials.new(ad); b.use_nodes=True; p=b.node_tree.nodes['Principled BSDF']; p.inputs['Base Color'].default_value=(*[(int(c[i:i+2],16)/255)**2.2 for i in(1,3,5)],1); p.inputs['Roughness'].default_value=r; return b
class KediAgiz:
    def __init__(s,f):
        s.f=f; s.d=d=[p for p in f.p if 'ke_govde' in p['o'].name][0]; v=d['h'][:,:3]
        for m in d['o'].data.materials:
            for n in m.node_tree.nodes:
                if n.type=='TEX_IMAGE' and 'kedi' in n.image.name: n.image=bpy.data.images.load(os.path.join(os.path.dirname(os.path.abspath(__file__)),'dkt_kedi_agizsiz.png'),check_existing=True)
        q=v[(v[:,1]>.12)&(v[:,2]>.75)&(v[:,2]<.90)&(abs(v[:,0])<.095)&(d['uv'][:,0]<.66)]; s.A=lambda X,Z:np.c_[np.ones_like(X),X*X,Z,Z*Z,X*X*Z,X**4,Z**3]
        s.K,*_=np.linalg.lstsq(s.A(q[:,0]*10,(q[:,2]-.83)*10),q[:,1],rcond=None)
        i=np.argmin(abs(v[:,0])+abs(v[:,2]-.83)+9*(v[:,1]<.15)); s.bi,s.bw=d['bi'][i],d['bw'][i]
        def ag(ad,mt,nu=NU_,ns=NS):
            T=[(a*ns+b,(a+1)*ns+b,(a+1)*ns+b+1,a*ns+b+1) for a in range(nu-1) for b in range(ns-1)]; me=bpy.data.meshes.new(ad); me.from_pydata([(0,0,0)]*(nu*ns),[],T); me.materials.append(mt); me.polygons.foreach_set('use_smooth',np.ones(len(T),bool)); o=bpy.data.objects.new(ad,me); bpy.context.scene.collection.objects.link(o); o.parent=f.kok; return o
        s.o=dict(kenar=ag('ka_kenar',renk('ka_kenar','#3A2229',.6)),ic=ag('ka_ic',renk('ka_ic','#7A1622',.45)),dil=ag('ka_dil',renk('ka_dil','#F0697A',.4)),d0=ag('ka_d0',renk('ka_dis','#FFFDF5',.3),9,5),d1=ag('ka_d1',renk('ka_dis','#FFFDF5',.3),9,5))
        s.objs=list(s.o.values()); s.kap=None
    def yuzey(s,X,Z): return s.A(X*10,(Z-.83)*10)@s.K
    def egri(s,u,sas,o):
        c=np.clip(1-u*u,0,1); r=np.sqrt(c)
        k=(.036,.842-.0,.0225*c**.8,.0165*c**.9)       # sıkılı: köşeler aşağı kıvrık ince çizgi (orta yukarıda)
        k=(.036,.826+.0205*c**.8,.826+.0165*c**.9)
        b=(.047,.796+.068*r**.9,.790-.012*c**.5+.004)     # bağırış: üstü geniş kemer, köşeler aşağıda
        q=(.0195,.829+.0225*r,.829-.0225*r)
        w0,t0,b0=[k[i]*(1-o)+b[i]*o for i in range(3)]; return [ (a*(1-sas)+z*sas) for a,z in zip((w0,t0,b0),q)]
    def koy(s,W,sas=0.,o=0.):
        u=np.repeat(np.linspace(-1,1,NU_),NS); v=np.tile(np.linspace(0,1,NS),NU_); w,t,b=s.egri(u,sas,o); P={}
        pay=.0042; w2=w+pay; t2=t+pay*(.5+.5*np.sqrt(np.clip(1-u*u,0,1))); b2=b-pay*(.5+.5*np.sqrt(np.clip(1-u*u,0,1)))
        P['kenar']=(u*w2,b2+(t2-b2)*v,.0026); P['ic']=(u*w,b+(t-b)*v,.0040)
        ac=np.clip((t-b).max()/.05,0,1); m=.5*(1+np.cos(np.pi*np.clip(abs(u)/.78,0,1))); P['dil']=(u*w*.74,b+.0015+(t-b)*(.40*m*v)*ac,.0052)
        for n,x0 in(('d0',-.52),('d1',.52)):
            uu=np.repeat(np.linspace(-1,1,9),5); vv=np.tile(np.linspace(0,1,5),9); us=x0+.17*uu; _,tt,bb=s.egri(us,sas,o); L=min(.020,.42*float((tt-bb).max()))*(1-sas)*(1 if ac>.35 else 0); P[n]=(us*w,tt+.0003-L*(1-abs(uu)**1.5)*(1-vv)-.0004,.0056)
        d=s.d; S=np.einsum('bij,bjk->bik',W[d['km']],d['B']); M=np.einsum('v,vij->ij',s.bw,S[s.bi])
        for n,(X,Z,of) in P.items():
            Y=s.yuzey(X,Z)+of; h=np.c_[X,Y,Z,np.ones_like(X)]; p=(h@M.T)[:,[0,2,1]]; o_=s.o[n]; o_.data.vertices.foreach_set('co',p.astype(np.float32).ravel()); o_.data.update()
