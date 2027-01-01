# 3. film: özellik serisi. python3 film3.py <sahne> a-b <a,o[,t]> [ölçek]. Sahneler film2'nin ana döngüsüyle çizilir.
from film2 import *; import agiz,film2
def crv(T,L):
    if not isinstance(L[0][1],tuple): return crv_(T,[(a,(b,)) for a,b in L])[0]
    return crv_(T,L)
def crv_(T,L):   # Catmull-Rom anahtar: [(T,(…))…]
    if T<=L[0][0]: return L[0][1]
    if T>=L[-1][0]: return L[-1][1]
    i=max(j for j in range(len(L)) if L[j][0]<=T); p=lambda j:L[max(0,min(len(L)-1,j))]
    (t0,a0),(t1,a1),(t2,a2),(t3,a3)=p(i-1),p(i),p(i+1),p(i+2); h=t2-t1; u=(T-t1)/h; o=[]
    for x0,x1,x2,x3 in zip(a0,a1,a2,a3):
        m1=(x2-x0)/max(1e-6,t2-t0)*h if i>0 else 0; m2=(x3-x1)/max(1e-6,t3-t1)*h if i+2<len(L) else 0
        o.append((2*u**3-3*u*u+1)*x1+(u**3-2*u*u+u)*m1+(-2*u**3+3*u*u)*x2+(u**3-u*u)*m2)
    return tuple(o)
def lerpk(T,L):
    if T<=L[0][0]: return L[0][1]
    for (t0,a),(t1,b) in zip(L,L[1:]):
        if T<=t1: return a+(b-a)*(T-t0)/(t1-t0)
    return L[-1][1]
FY,FZ=-1.62,1.53   # filenin yeri (figür 0'da, y ileri -) ve bandın üst kenarı
def ag(y=FY,ust=FZ,x0=-3.1,x1=3.1):
    """gerçek file: örgülü ip (2 cm göz), iki yana katlanan bant, dikişler"""
    ip=mat('agip',None,'#2A1C16',.85); bn=mat('agb',None,'#B9C0D2',.7); dk_=mat('agd',None,'#7F8AA8',.8); o=[]
    cu=bpy.data.curves.new('ag','CURVE'); cu.dimensions='3D'; cu.bevel_depth=.0011; cu.bevel_resolution=1; g=.021
    def c(p): s=cu.splines.new('POLY'); s.points.add(len(p)-1); s.points.foreach_set('co',[v for q in p for v in (*q,1)])
    n=int((x1-x0)/g)
    for i in range(n+1): x=x0+i*g; c([(x+.0012*math.sin(j*1.7+i),y+.0012*math.cos(j*2.3+i),ust-.07-j*.03) for j in range(26)])
    for j in range(36): z=ust-.075-j*g; c([(x0+(x1-x0)*i/60,y+.0012*math.sin(i*1.9+j),z+.0010*math.sin(i*2.7+j)) for i in range(61)])
    a=bpy.data.objects.new('ag',cu); bpy.context.scene.collection.objects.link(a); cu.materials.append(ip); o.append(a)
    q=kup((x1-x0,.022,.075),((x0+x1)/2,y,ust-.0375),bn,.010); o.append(q)
    cu=bpy.data.curves.new('dik','CURVE'); cu.dimensions='3D'; cu.bevel_depth=.0012
    for yy in (y-.0118,y+.0118):
        for z in (ust-.062,ust-.054): 
            for i in range(int((x1-x0)/.016)): s=cu.splines.new('POLY'); s.points.add(1); x=x0+i*.016; s.points.foreach_set('co',(x,yy,z,1,x+.009,yy,z,1))
    d=bpy.data.objects.new('dik',cu); bpy.context.scene.collection.objects.link(d); cu.materials.append(dk_); o.append(d); return o
FX,FG=.27,-.42   # figürün yeri
TX=.07   # topun banttaki yeri
TO=.125   # top ölçeği
def topla(sahne):
    once=set(bpy.data.objects); t=tuytop((0,0,0),1,tuy='#C3C6D2',mantar='#D8CDB4',bant='#A9CC36'); t.scale=(TO,)*3; t.rotation_mode='QUATERNION'; sahne.figs+=[o for o in bpy.data.objects if o not in once and o.type=='MESH']; return t
def bantta(top,egik,kay=0,yaw=0,z=0,roll=0):
    """top bandın üstünde yan yatar: ekseni y boyunca, mantar figüre (+y) bakar. egik: ° (+ mantar aşağı, figür tarafı). kay: m (+y)"""
    # koni yan çizgisi: mantar r=.29@z-.5, etek .70@z.85 → yarım açı
    k=math.atan2(.70-.29,1.35); zc=-.30; r=.29+(zc+.5)*math.tan(k)   # temas noktası (yerel eksende zc, yarıçap r)
    Q=Quaternion((0,0,1),math.radians(yaw))@Quaternion((1,0,0),math.radians(-egik)+0)@Quaternion((1,0,0),math.pi/2+k)@Quaternion((0,0,1),roll)
    # yerel eksen +z etek; pi/2 çevrilince etek -y'ye (kameraya), mantar +y'ye (figüre) bakar
    P=V((TX,FY+kay,FZ+z)); alt=Q@Quaternion((0,0,1),-roll)@V((0,-r*TO,zc*TO)); alt2=Q@Quaternion((0,0,1),-roll)@V((0,r*TO,zc*TO)); a=alt if alt.z<alt2.z else alt2
    top.rotation_quaternion=Q; top.location=P-a; return top.location.copy(),Q
def isiklar(z=1.35,y=0):
    isik('anaS','AREA',(-1.7,-3.4+y,3.5),(0,y+.2,z),175,hv['ana'],1.2); isik('kenS','AREA',(-2.2,1.5+y,2.6),(0,y,z),470,LIMON,1); isik('kenR','AREA',(2.2,1.5+y,2.6),(0,y,z),680,ORK,1); isik('dol','AREA',(1.8,-3.0+y,1.3),(0,y,z),64,'#8FB0FF',2); isik('tepe','AREA',(0,1.6+y,3.9),(0,y,z),200,'#DCE8FF',.8)
FIG=lambda ad,y:ad if os.path.exists(dok_DK()+'dk_%s.json'%ad) else y
class BantA(S2):   # top bandın üstünde salınır → bizim yana düşer → kamera filenin üstünden ayaklara, oradan öfkeli yüze
    TD=4.0; TY=5.05   # devrilme ve yere değme (vuruş)
    EG=[(-9,30),(-1.2,30),(-.9,-26),(-.45,17),(0,-13),(.7,15),(1.45,-14),(2.3,17),(3.15,-10),(3.7,9),(4.0,20)]
    def kur(s):
        s.f=Figur(FIG('ofke','atlet_vitrin')); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi); s.f.kok.location=(FX,FG,0); s.net=ag(); s.figs+=s.net; s.top=topla(s); isiklar(); s.kir=[isik('kir%d'%i,'AREA',(x,-1.25,1.0),(0,-.3,1.35),.01,'#FF2A1E',1.7) or bpy.data.objects['kir%d'%i] for i,x in enumerate((-1.5,1.5))]; s.e={o.name:o.data.energy for o in bpy.data.objects if o.type=='LIGHT'}
    def topk(s,T,yon=1):
        if T<-1.2: q=(T+1.2)*B_; bantta(s.top,30,0,-34,z=.02-3.0*q+4.4*q*q*0,roll=.4); return
        if T<s.TD:
            e=crv(T,s.EG); z=.028*abs(math.sin((T+1.2)*3.3))*math.exp(-(T+1.2)*2.6) if T<1.2 else 0; bantta(s.top,e*yon,(.004+.0016*T)*yon*(1 if T>0 else 0),-34+4*math.sin(T*1.3),z=z,roll=.4+.10*T); s.P0=s.top.location.copy(); s.Q0=s.top.rotation_quaternion.copy(); return
        if not hasattr(s,'P1'): e=bantta(s.top,20*yon,.012*yon,-34,roll=.8); s.P1,s.Q1=e
        q=(T-s.TD)/(s.TY-s.TD); s.top.location=s.P1+V((.10*q,(.10+.42*q)*q*yon,-(FZ-.10)*(q**2.1) if q<1 else -(FZ-.10))); u=min(1,q)
        if q>1: v=(q-1); s.top.location=s.P1+V((.10+.16*cik(v*1.1),(.52+.20*cik(v*1.1))*yon,-(FZ-.10)+.16*abs(math.sin(min(1,v*1.25)*math.pi))*(1 if v<.8 else 0)))
        dik=V((0,0,1)).rotation_difference(V((.12,-.25*yon,1)).normalized()); yat=V((0,0,1)).rotation_difference(V((.55,-.8*yon,.38)).normalized()); s.top.rotation_quaternion=s.Q1.slerp(dik,yum(u*1.25)) if q<1 else dik.slerp(yat,yum((q-1)/.8))
    #    T:    kamera                        bakış                 fov odak f
    KP=[(-2,(.10,-2.74,1.72)),(0,(.08,-2.62,1.70)),(3.5,(.08,-2.40,1.685)),(4.25,(.09,-2.20,1.84)),(4.85,(.12,-1.72,2.02)),(5.35,(.14,-1.52,1.72)),(5.95,(.12,-1.86,.92)),(6.7,(.26,-2.02,1.10)),(7.6,(.42,-2.02,1.36)),(8.0,(.45,-1.98,1.50)),(10.2,(.52,-1.72,1.56))]
    KL=[(-2,(.10,-1.4,1.63)),(0,(.10,-1.4,1.625)),(3.5,(.10,-1.3,1.62)),(4.25,(.11,-1.1,1.42)),(4.85,(.14,-.88,.30)),(5.35,(.15,-.70,.12)),(5.95,(.16,-.45,.55)),(6.7,(.20,-.42,1.30)),(7.6,(.24,-.42,1.33)),(10.2,(.27,-.42,1.33))]
    FV=[(0,41),(3.6,39),(5,50),(6.6,50),(10.2,52)]
    DM=[(0,0),(5.2,2.4),(6.6,3.35),(8.0,4.45),(10.4,5.60)]   # vuruş → döküm saniyesi: tepinme 7'de, bağırma tam 8'de
    def bas(s,T):   # başın dünyadaki yeri, ±.16 vuruş yumuşatılmış
        i=s.f.dugum('head')[0]; P=[s.f.mat(max(0,lerpk(T+d,s.DM))*s.f.hz,i)[:,3] for d in (-.32,-.16,0,.16,.32)]; p=sum(P)/len(P); return V((FX-p[0],FG-p[2],p[1]))
    def kare(s,t):
        T=t/B_-float(os.environ.get('T_ON','0'))+getattr(s,'T0',0); s.topk(T); erken=T<7.4; s.f.yuz=dict(dis_sik=90,dudak_buk=0,sasir=0,bagir=0) if erken else dict(zip(('kisik~50','dis_sik','bagir','kas_cat'),(78,34,82,135))); s.f.yuzg=(1. if T>5.7 else 0.) if erken else yum((T-7.75)/.35); s.f.agiz=(lambda d,h,g=(1. if T>5.7 else 0.),b=yum((T-7.72)/.30):agiz.yap(d,h,g,b)); s.f.koy(max(0,lerpk(T,s.DM) if s.f.K>10 else 0)*s.f.hz)
        c=crv(T,s.KP); w=yum((T-6.0)/1.2); l=V(crv(T,s.KL)).lerp(s.bas(T)+V((0,-.05,.10-.13*yum((T-7.6)/.8))),w) if w>0 else crv(T,s.KL); fv=lerpk(T,s.FV); C=V(c); yk=(s.top.location-C).length; yf=(V((FX,FG-.20,1.45))-C).length; o=yk+(yf-yk)*yum((T-5.3)/.7) if T<5.95 else yf; sr=V((0,0,0)); q=(T-8)*B_
        if 0<q<1.0: sr=V((.018*math.sin(q*71),0,.022*math.sin(q*83+1)))*math.exp(-2.2*q)
        q=(T-7)*B_
        if 0<q<.4: sr+=V((0,0,.020*math.cos(q*60)))*math.exp(-9*q)
        bak(s.k,C+sr,V(l)+sr*.6,fv,-3+3*yum(T/4)-4*yum((T-7.8)/.4),odak=o,f=2.3)
        for o_ in s.net: o_.hide_render=T>5.2
        r=yum((T-6.4)/1.4); g=1+.35*math.sin(t*22)*yum((T-8)/.2)
        for k in ('kir0','kir1'): bpy.data.objects[k].data.energy=max(.01,78*r*g)
        for k,m in (('kenS',.35),('kenR',.45),('tepe',.5),('anaS',.62)): bpy.data.objects[k].data.energy=s.e[k]*(1-(1-m)*r)
class BantGir(BantA):   # döngü sonu: top yukarıdan bandın üstüne iner (T −2 → 0)
    T0=-2.0
class BantB(BantA):   # rövanş: aynı an, top karşı yana (kameraya) düşer, oyuncu havaya sıçrar
    EG=[(-9,0),(0,-12),(.5,16),(1.1,-15),(1.75,13),(2.3,-20)]; TD=2.3; TY=3.6
    KP=[(0,(.08,-2.66,1.70)),(2.0,(.08,-2.52,1.685)),(2.8,(.08,-2.74,1.72)),(3.6,(.08,-2.90,1.96)),(5.4,(.05,-2.65,2.04))]
    KL=[(0,(.10,-1.4,1.625)),(2.0,(.10,-1.3,1.62)),(2.8,(.10,-1.0,1.64)),(3.6,(.14,-.2,1.52)),(5.4,(.18,-.3,1.50))]
    FV=[(0,41),(2,39),(3.4,45),(5.4,47)]
    def kur(s): BantA.kur(s); [o.__setattr__('hide_render',False) for o in s.figs]; s.g=Figur(FIG('umut','atlet_zafer')); s.g.kok.rotation_euler=(0,0,math.pi); s.g.kok.location=(FX,FG,0); s.fo=[p['o'] for p in s.f.p]; s.figs=[o for o in s.figs if o not in s.fo]+[p['o'] for p in s.g.p]; [bpy.data.objects.remove(o,do_unlink=True) for o in s.fo]
    def kare(s,t):
        T=t/B_; s.topk(T,-1); x=max(0,T*B_+.85); s.g.koy((x if x<2.6 else 2.6+(x-2.6)*.55)*s.g.hz)
        if T>=s.TD: q=(T-s.TD)*B_; s.top.location=s.P1+V((.03*q,-1.15*q,.10*q-2.2*q*q))   # kameranın altından geçer
        C=V(crv(T,s.KP)); l=V(crv(T,s.KL)); yk=(s.top.location-C).length; yf=(V((FX,FG-.20,1.45))-C).length; bak(s.k,C,l,lerpk(T,s.FV),-2+3*yum(T/4),odak=max(.3,yk+(yf-yk)*yum((T-2.45)/.5)),f=2.3)
def yumus(f,J):   # gülerken bir karelik omuz düşüşü birkaç kareye yayılır (yalnız sıçrama çevresi)
    W=f.W; K=len(W); Y=W.copy()
    for i in range(K):
        d=min(abs(i-j) for j in J); g=1-yum((d-5)/5)
        if g>0: a,b=max(0,i-5),min(K,i+6); Y[i]=W[i]*(1-g)+W[a:b].mean(0)*g
    f.W=Y
class Gul(S2):   # rakip filenin ardında güler, sonra "gözüm üstünde"
    def kur(s): s.f=Figur(FIG('kadin_gul','kadin_helikopter')); yumus(s.f,(79.5,135.5,163.5)); s.figs=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi+.10); s.f.kok.location=(0,-.55,0); s.figs+=ag(ust=1.40); isiklar()
    def kare(s,t): T=t/B_; s.f.koy((t+.45)*s.f.hz); u=T/2.2; bak(s.k,(-.40+.26*u,-2.45+.30*u,2.02-.06*u),(.02,-.55,1.15+.03*u),41,4-5*u,odak=1.95-.28*u,f=2.8)
class TelR(S2):   # fırlatılacak telefon: kırbaçla girer, sinirden titrer, "fırlatma" sözüyle durur, düğmeye basılınca ekrana dalınır
    def kur(s): s.T=Telefon('T'); s.tels=[s.T]; s.figs=list(s.T.o); z=1.1; isik('anaS','AREA',(-2.2,-3.4,3.2),(0,0,z),170,hv['ana'],1.2); isik('kenS','AREA',(-2.2,1.4,2.2),(0,0,z),520,LIMON,1.2); isik('kenR','AREA',(2.2,1.4,2.2),(0,0,z),760,ORK,1.2); isik('dol','AREA',(2.4,-2.2,1.6),(0,0,z),60,'#8FB0FF',.7); isik('tepe','AREA',(0,1.2,4.0),(0,0,z),260,'#DCE8FF',1.0); s.parlama((0,-.3,1.0))
    def kare(s,t):
        T=t/B_; g=1-expo_(T/.8); h=(1-yum((T-1.55)/.35))*yum(T/.3); f=lambda a,b,c:math.sin(t*a+c)*b*h
        s.T.koy((2.4*g+f(47,.030,0)+f(31,.022,2),.2*g+f(39,.04,1),1.12+f(53,.030,1)+.012*math.sin(t*2.4)+.10*h),yaw=-14+12*yum(T/2.5)-55*g+f(43,5,.5),egim=-13*h+1.2*math.sin(t*1.6)+f(37,5,1.5),yat=7*g+f(41,6,2.2)-9*h)
        d=yum((T-3.35)/.75)**1.5; r=3.22-.24*yum(T/3); r=r-d*(r-.98); u=.70; bak(s.k,(0,-r,1.04+.06*d),(0,0,1.10),40,0,odak=max(.6,r-.05),f=5.6)
class Final3(Final2):   # aynı takım, daha hızlı kamera
    TK=(('atlet_zafer',0,-.80,0,1.0,0),('kedi_disko',-1.02,.12,16,1.0,1.06),('robot_robot',1.28,-0.48,-8.41,1.05,1.48),('hamam_gitar',-1.62,1.45,16,1.05,.02),('panda_twist',1.66,1.55,-15.53,1.08,.02),('kadin_helikopter',-0.5,1.75,2.98,1.08,.02),('tavsan_tavuk',0.58,2.09,-8.3,1.10,.02))
    def kare(s,t):
        for i,f in enumerate(s.f): f.koy(min(t+.35,2.35)*f.hz if i==0 else pp(t+f.t0,f))
        u=cik(t/2.8); bak(s.k,(.45-.45*u,-7.3+1.0*u,1.55-.05*u),(0,.3,.62),45,2-2*u,odak=6.2,f=3.2)
S.clear(); S.update(bantA=BantA(),bantG=BantGir(),bantB=BantB(),gul=Gul(),telR=TelR(),final3=Final3())
AOL=dict(bantA=(.36,2),bantG=(.36,2),bantB=(.36,2),gul=(.36,2),telR=(.42,4),final3=(.5,4))
if __name__=='__main__':
    sys.modules['film3']=sys.modules['__main__']; import film4,film5,film6,film7; film2.AO_EK=AOL; ana()
