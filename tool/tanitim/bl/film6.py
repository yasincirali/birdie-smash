# Seri 4 · PATRON (Rocco / Duvar). film3 sonunda film5'ten sonra yüklenir. T = vuruş (130 BPM).
from film5 import *
import random as _r, agiz as _ag
BW,BH,BD,BG=.46,.215,.23,.014   # tuğla eni, boyu, derinliği, derz
MAVI='#7AD7FF'
VB_=1/(60*B_)   # bir karenin vuruş karşılığı
def tugla(s,y=.78,nx=8,nz=14,zem=0.,sek=4):
    """Rocco'nun duvarı: şaşırtmalı tuğlalar, üç ton koyu mavi, pahlı köşe; arkada derz levhası."""
    ms=[mat('tg%d'%i,None,c,.78) for i,c in enumerate(('#C25A3C','#A94A30','#D06A48','#98402B'))]; ml=mat('tgd',None,'#3A2420',.95); R=_r.Random(sek); s.tg=[]; me={}
    def kutu(w,m):
        k=(round(w,3),m)
        if k not in me:
            bpy.ops.mesh.primitive_cube_add(size=1); o=bpy.context.object; g=o.data; g.transform(Matrix.Diagonal((w-BG,BD,BH-BG,1))); g.materials.append(ms[m]); b=o.modifiers.new('p','BEVEL'); b.width=.016; b.segments=3; bpy.ops.object.modifier_apply(modifier='p'); g=o.data; g.polygons.foreach_set('use_smooth',np.ones(len(g.polygons),bool)); me[k]=g; bpy.data.objects.remove(o)
        o=bpy.data.objects.new('tugla',me[k]); lk(o); return o
    W=nx*BW
    for j in range(nz):
        kay=0 if j%2==0 else BW/2; x=-W/2-kay
        while x<W/2-1e-6:
            a,b=max(x,-W/2),min(x+BW,W/2); x+=BW
            if b-a<.05: continue
            o=kutu(b-a,R.randrange(4)); p=V(((a+b)/2,y+R.uniform(-.012,.012),zem+BH*(j+.5))); o.location=p; o.rotation_mode='QUATERNION'; s.tg.append(dict(o=o,p=p.copy(),r=R.random(),r2=R.random(),r3=R.random(),w=b-a,j=j)); s.figs.append(o)
    bpy.ops.mesh.primitive_cube_add(size=1,location=(0,y+.05,zem+nz*BH/2)); d=bpy.context.object; d.scale=(W-.02,.06,nz*BH-.02); d.data.materials.append(ml); s.derz=d; s.figs.append(d); return s.tg
def tirnak(s,n=26,sek=3):   # çarpmada kopan küçük parçalar
    m=mat('kir',None,'#D98A68',.85); R=_r.Random(sek); s.kir=[]
    for i in range(n):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=.016+.022*R.random()); o=bpy.context.object; o.data.materials.append(m); s.kir.append(dict(o=o,v=V((R.uniform(-1.3,1.3),-R.uniform(.6,2.2),R.uniform(.2,2.4))),d=R.uniform(-9,9),k=i)); s.figs.append(o)
def sok(s,H,t):   # H: [(sn, x, z)] çarpma; tuğlalar içeri göçer, geri yaylanır; parçalar uçar
    for q in s.tg:
        dy=0; rx=0
        for (h,x,z) in H:
            v=t-h
            if 0<=v<.6: u=math.hypot(q['p'].x-x,(q['p'].z-z)*1.2); g=math.exp(-(u/.42)**2)*math.exp(-v/.11)*math.cos(v*38); dy+=.085*g; rx+=(q['p'].z-z)*.35*g
        q['o'].location=q['p']+V((0,dy,0)); q['o'].rotation_quaternion=Quaternion((1,0,0),rx)
    n=len(s.kir); m=max(1,n//max(1,len(H)))
    for i,q in enumerate(s.kir):
        h,x,z=H[min(i//m,len(H)-1)]; v=t-h; o=q['o']; o.hide_render=not(0<=v<.9)
        if 0<=v<.9: o.location=V((x,.62,z))+q['v']*v+V((0,0,-4.9*v*v)); o.rotation_euler=(q['d']*v,q['d']*v*.7,0); o.hide_render=o.location.z<.02
def rocco(s,ad='rocco_poz',yer=(0,0),yaw=0.,olc=1.): s.f=Figur(FIG(ad,'panda_twist')); s.figs+=[p['o'] for p in s.f.p]; s.f.kok.rotation_euler=(0,0,math.pi+yaw); s.f.kok.location=(*yer,0); s.f.kok.scale=(olc,)*3
def isikR(z=1.2):
    isik('anaS','AREA',(-1.9,-3.6,3.3),(0,.2,z),215,hv['ana'],1.1); isik('dol','AREA',(2.2,-2.6,1.0),(0,.2,z),70,'#8FB0FF',1.8); isik('kenS','AREA',(-2.5,.1,2.5),(0,.1,z),300,LIMON,.9); isik('kenR','AREA',(2.6,.1,2.4),(0,.1,z),430,ORK,.9); isik('tepe','AREA',(0,-.6,4.2),(0,.6,1.2),170,'#DCE8FF',1.2)
def topu(s,o=.155): s.top=topla(s); s.top.scale=(o,)*3
def topyol(s,P,yon,don=0.): s.top.location=P; s.top.rotation_quaternion=V((0,0,-1)).rotation_difference(V(yon).normalized())@Quaternion((0,0,1),don)
class DuvA(S2):   # Rocco kolları bağlı durur; smaçlar arkasındaki duvardan seker, üçüncüsü merceğe gelir
    T0=0.; H=[(-1.,-1.02,1.95),(0.,1.00,2.25),(1.,-.98,1.30),(2.,.92,1.62),(3.,-.80,2.30)]
    KP=[(-2,(1.35,-5.2,.55)),(0,(.62,-3.75,.42)),(4.4,(-.30,-3.15,.40))]; KL=[(-2,(0,.3,1.45)),(0,(0,.2,1.38)),(4.4,(0,.2,1.36))]; FV=[(-2,50),(0,53),(4.4,53)]
    def kur(s): s.figs=[]; tugla(s); tirnak(s,30); rocco(s); topu(s); isikR()
    def kare(s,t):
        T=t/B_+s.T0; s.f.yuz={'kas_cat':85,'sirit_sol':75,'gulumse':0,'kisik~50':55,'kisik':0,'sasir':0,'agiz_ac':0,'gozler_iri':0,'kas_kalk_sol':0,'kas_kalk_sag':0}; s.f.yuzg=.9; s.f.koy((1.35+max(0,(T+2))*B_*.42)*s.f.hz); sok(s,[(h*B_,x,z) for h,x,z in s.H],T*B_)
        i=max([k for k,q in enumerate(s.H) if q[0]<=T+.42] or [0]); h,x,z=s.H[i]; v=(T-h)*B_; P0=V((x*.35,-4.4,1.55)); P1=V((x,.60,z))
        if v<0: k=1+v/(.42*B_); P=P0.lerp(P1,max(0,k)); topyol(s,P,P1-P0)
        else:   # sekme: kameraya doğru, yukarı kavisli, takla
            son=i==len(s.H)-1; hz=V((-x*1.5,-6.2 if not son else -7.2,1.6)); 
            hz.x=.9 if h==2. else hz.x   # raketin yanından dışa seker, kasnağa değmez
            if son: C=V(crv(T,s.KP)); hz=(C+V((.02,0,.10))-P1)/(.36)
            P=P1+hz*v+V((0,0,-2.2*v*v if not son else 0)); topyol(s,P,V((math.sin(v*16),-math.cos(v*16),.3)),v*9)
        s.top.hide_render=False
        for o in [q for q in bpy.data.objects if q.parent==s.top or (q.parent and q.parent.parent==s.top)]: o.hide_render=v>.55 or v<-.42*B_-1e-4
        a=sum(.020*math.exp(-(T-q[0])*B_/.09)*math.cos((T-q[0])*B_*60) for q in s.H if T>=q[0]); C=V(crv(T,s.KP)); bak(s.k,C+V((a*.6,0,a)),V(crv(T,s.KL))+V((0,0,a*.7)),lerpk(T,s.FV),3-4*yum(T/4),odak=(C-V((0,0,1.2))).length-.1,f=3.2)
class DuvG(DuvA): T0=-2.
class Kudur(S2):   # önde sen tepinip bağırırsın, arkada Rocco duvarının önünde güler
    DM=[(0,.45),(1,1.0),(1.5,1.4),(2,1.8),(2.4,2.25),(4,3.3)]
    def kur(s): s.figs=[]; tugla(s,y=1.75,nx=11,nz=17); rocco(s,yer=(.74,.75),yaw=-.12); s.b=Figur(FIG('atlet_kudur','ofke')); s.figs+=[p['o'] for p in s.b.p]; s.b.kok.rotation_euler=(0,0,math.pi); s.b.kok.location=(-.26,-1.0,0); isikR(1.3); [isik('kir%d'%i,'AREA',(x,-2.7,1.0),(-.2,-1.0,1.2),.01,'#FF2A1E',1.6) for i,x in enumerate((-1.9,1.5))]; s.bg=0.
    def kare(s,t):
        T=t/B_; bg=yum((T-1.9)/.35); s.b.agiz=lambda d,h:_ag.yap(d,h,1.,bg*(1-.10*math.sin(t*44))); s.b.yuz=dict(zip(('kisik~50','dis_sik','bagir','kas_cat'),(78,34*(1-bg),82*bg,135))) if bg>0 else dict(dis_sik=90,dudak_buk=0,sasir=0,bagir=0); s.b.yuzg=1.
        s.b.koy(min(s.b.K-2,lerpk(T,s.DM)*s.b.hz)); s.f.koy((2.80+t*.8)*s.f.hz); q=(T-2)*B_; sr=V((0,0,0))
        if 0<q<.9: sr=V((.020*math.sin(q*71),0,.022*math.sin(q*83+1)))*math.exp(-2.3*q)
        for k in('kir0','kir1'): bpy.data.objects[k].data.energy=max(.01,60*yum((T-1.8)/.5))
        u=yum(T/2.4); bak(s.k,V((.36-.22*u,-3.9+.66*u,1.20+.10*u))+sr,V((.10-.12*u,-.6,1.02+.16*u))+sr*.6,46,4-6*u,odak=2.9-.75*u,f=2.4)
def harman(F,fa,fb,w):   # iki duruş arası eklem eklem geçiş (kol boyu bozulmaz); kemik olmayan düğüm en katı bağlı olduğu kemiği izler
    from mathutils import Matrix as M_
    D=F.J['dugum']; A,B=F.mat0(fa),F.mat0(fb); g=lambda W,i:M_([list(map(float,r)) for r in W[i]]+[[0,0,0,1]])
    at=dict(pelvis='root',spine_01='pelvis',spine_02='spine_01',spine_03='spine_02',neck_01='spine_03',head='neck_01'); ix={n:i for i,n in enumerate(D) if D.count(n)==1}
    for y in 'rl':
        at.update({'clavicle_'+y:'spine_03','upperarm_'+y:'clavicle_'+y,'lowerarm_'+y:'upperarm_'+y,'hand_'+y:'lowerarm_'+y,'thigh_'+y:'pelvis','calf_'+y:'thigh_'+y,'foot_'+y:'calf_'+y,'ball_'+y:'foot_'+y})
        for p in('thumb','index','middle','ring','pinky'): at.update({'%s_01_%s'%(p,y):'hand_'+y,'%s_02_%s'%(p,y):'%s_01_%s'%(p,y),'%s_03_%s'%(p,y):'%s_02_%s'%(p,y)})
    R={}; kar=lambda a,b:(lambda p,q:M_.LocRotScale(p[0].lerp(q[0],w),p[1].slerp(q[1],w),p[2].lerp(q[2],w)))(a.decompose(),b.decompose())
    def c(n):
        i=ix[n]
        if i not in R:
            u=at.get(n); R[i]=kar(g(A,i),g(B,i)) if u is None else c(u)@kar(g(A,ix[u]).inverted()@g(A,i),g(B,ix[u]).inverted()@g(B,i))
        return R[i]
    kem=['root']+list(at); [c(n) for n in kem]; KA={n:g(A,ix[n]) for n in kem}; KB={n:g(B,ix[n]) for n in kem}
    if not hasattr(F,'_bagli'): F._bagli={}
    for i in range(len(D)):
        if i in R: continue
        try:
            a,b=g(A,i),g(B,i)
            if i not in F._bagli: F._bagli[i]=min(kem,key=lambda n:sum(abs(x-y) for p,q in zip(KA[n].inverted()@a,KB[n].inverted()@b) for x,y in zip(p,q)))
            n=F._bagli[i]; R[i]=c(n)@kar(KA[n].inverted()@a,KB[n].inverted()@b)
        except Exception: R[i]=g(B if w>.5 else A,i)
    return np.array([[list(r) for r in list(R[i])[:3]] for i in range(len(D))])
class Yik(S2):   # drop duvara "pıt" değer; duvar çöker, Rocco kalakalır
    TV=1.0; XV,ZV=.86,1.42
    def kur(s):
        s.figs=[]; tugla(s,y=.95); tirnak(s,10); rocco(s); topu(s); isikR(); s.catl=[]
        for q in s.tg:
            u=math.hypot(q['p'].x-s.XV,(q['p'].z-s.ZV)); q['t0']=.16+.20*u+.05*q['r']+(.10 if q['j']<3 else 0); ic=abs(q['p'].x)<.75 and q['p'].z<1.95; yv=(1.1+1.8*q['r2']) if ic else -(.5+2.3*q['r2'])*(1 if q['r3']<.62 else -.8); q['v']=V((q['p'].x*(.35+.55*q['r3'])+(q['r']-.5)*.7,yv,.15+1.0*q['r']*(q['p'].z/2.6))); q['w_']=V((q['r']-.5,q['r2']-.5,q['r3']-.5)).normalized(); q['hz']=2.0+6*q['r3']
        for q in s.tg:
            if q['o'].name in('tugla.080','tugla.105'): q['v'].y=1.5+q['r2']; q['v'].x*=.6   # kolun ve raketin içinden geçmesin: arkaya düşer
    def kare(s,t):
        T=t/B_; tv=s.TV*B_; g=9.8
        for q in s.tg:
            v=t-tv-q['t0']; o=q['o']
            if v<=0:
                a=t-tv; k=max(0,min(1,a/.3))*.004; o.location=q['p']+V((k*math.sin(90*t+q['r']*9),0,k*math.cos(80*t+q['r2']*9))); o.rotation_quaternion=Quaternion(); continue
            p0,v0=q['p'],q['v']; zf=BH*.5+.02+.03*q['r']; tf=(v0.z+math.sqrt(v0.z**2+2*g*max(.001,p0.z-zf)))/g
            if v<tf: P=p0+v0*v+V((0,0,-.5*g*v*v)); a=q['hz']*v
            else:
                w=v-tf; vz=.24*(g*tf-v0.z); t2=2*vz/g; f=.30*(1-math.exp(-w/.16)); P=p0+v0*tf+V((v0.x,v0.y,0))*f; P.z=zf+(vz*w-.5*g*w*w if w<t2 else 0); a=q['hz']*tf+q['hz']*.35*f
            if P.y<.42 and abs(P.x)<.55: P.x=math.copysign(.55+.25*q['r'],P.x)*min(1,v/.25)+P.x*(1-min(1,v/.25))
            o.location=P; w=1 if v<tf else 1-yum((v-tf)/.35); ek=Quaternion(q['w_'],a); duz=Quaternion((0,0,1),a*q['w_'].z); o.rotation_quaternion=ek if w>=1 else ek.slerp(duz,1-w)
        s.derz.hide_render=t>tv+.16; 
        for i,q in enumerate(s.kir): v=t-tv; o=q['o']; o.location=V((s.XV,.78,s.ZV))+q['v']*.5*max(0,v)+V((0,0,-4.9*v*v)); o.hide_render=not(0<=v<.7) or o.location.z<.02
        if T<s.TV: k=T/s.TV; P0=V((.25,-2.0,1.95)); P1=V((s.XV,.80,s.ZV)); P=P0.lerp(P1,k)+V((0,0,.30*math.sin(math.pi*k))); d=(P1-P0)/tv+V((0,0,.30*math.pi*math.cos(math.pi*k)/tv)); topyol(s,P,d,T)
        else: v=t-tv; h=max(.075,s.ZV-.5*g*.8*v*v); topyol(s,V((s.XV-.05*min(v,.6),.80-.55*min(v,.62),h)),V((-.5*yum(v/.4),-.5,-1+.7*yum((v-.45)/.2))),1+v*2*(v<.6)+1.2*(v>=.6))
        sk=yum((T-s.TV-.35)/.25); s.f.yuz={'sasir':100,'gozler_iri':100,'kas_kalk_sol':100,'kas_kalk_sag':100,'gulumse':0,'sirit_sol':0,'kas_cat':0,'kisik':0,'kisik~50':0}; s.f.yuzg=sk
        F=s.f; k=T/VB_; x=min(1,max(0,(k-37.4)/9.6)); es=min(5.6,4.42+(T-s.TV-.35)*B_*.9); fa=(2.90+min(k,37.4)/60*.98)*F.hz; fb=max(4.62,es)*F.hz
        if not hasattr(F,'mat0'): F.mat0=F.mat
        F.mat=(lambda f,i=None:(lambda W:W if i is None else W[i])(harman(F,fa,fb,1-(1-x)**2.2))) if 0<x<1 else F.mat0
        F.koy(fa if x<=0 else fb)   # gülüş sürer, duvar çatlayınca 10 karede irkilir
        q=t-tv-.25; a=.022*math.exp(-max(0,q)/.5)*math.sin(q*70)*(q>0); u=yum(T/3.2); C=V((-.55+.40*u,-3.35-.55*u,1.30-.30*u)); bak(s.k,C+V((a,0,a*.8)),V((.10-.06*u,.35,1.28-.08*u))+V((a*.6,0,a*.5)),50,-3+4*u,odak=(C-V((0,0,1.2))).length-.1,f=3.4)
class Patron(Tek):   # sıradaki patronlar: imza renginde ışık
    def kur(s): Tek.kur(s); s.f.kok.rotation_euler=(0,0,math.pi+(-.28 if 'mika' in s.ad else 0))
    def kare(s,t):
        T=t/B_; s.f.koy(min(s.f.K-2,(s.t0+t*s.hiz)*s.f.hz)); u=cik(T/1.4); a=math.radians(s.yon*(-24+26*u)); r=3.75-.55*u; bak(s.k,(r*math.sin(a),-r*math.cos(a),.50),(0,0,1.10),46,s.yon*(-6+7*u),odak=r-.15,f=2.6)
class Final6(Final2):
    TK=(('atlet_vitrin',0,-1.15,0,1.0,.3),('rocco_poz',-.92,-.15,14,1.0,4.97),('nova_poz',.92,-.15,-14,1.0,4.97),('blaze_poz',-1.45,1.25,18,1.0,4.97),('vexa_poz',1.45,1.25,-18,1.0,4.97),('mika_poz',-.52,1.5,6,1.0,4.97),('ariaa_poz',0.52,1.39,-9.87,1.0,4.97))
    YD=dict(atlet_vitrin='atlet_zafer',rocco_poz='panda_disko',nova_poz='kadin_twist',blaze_poz='kedi_kandi',vexa_poz='robot_robot',mika_poz='tavsan_dalga',ariaa_poz='hamam_disko')
    def kur(s): s.TK=tuple((FIG(q[0],s.YD[q[0]]),)+q[1:] for q in s.TK); Final2.kur(s)
    def kare(s,t):
        for f in s.f: f.koy(min(f.K-2,(f.t0+t*.30)*f.hz))
        u=cik(t/2.8); bak(s.k,(.45-.45*u,-7.5+1.0*u,1.55-.05*u),(0,.3,.62),45,2-2*u,odak=5.6,f=3.2)
S.update(duvA=DuvA(),duvG=DuvG(),kudur=Kudur(),yik=Yik(),final6=Final6(),pNova=Patron('nova_poz','kadin_twist',1,.42,1.,('#C9A0FF',ORK)),pVex=Patron('vexa_poz','robot_robot',-1,.30,1.,('#5CF0C8','#6FC8FF')),pBlaze=Patron('blaze_poz','kedi_kandi',1,.42,1.,('#FF8A3C','#FF5A3C')),pMika=Patron('mika_poz','tavsan_dalga',-1,5.05,1.,('#FF8FC8','#C9A0FF')),pAria=Patron('ariaa_poz','kadin_twist',1,5.0,1.,('#FFFFFF','#8FB0FF')))
AOL.update({k:(.36,1) for k in('duvA','duvG','kudur','yik')},final6=(.5,4),**{k:(.4,1) for k in S if k[0]=='p' and k[1:2].isupper()})

class Tst2(Patron):
    def kare(s,t): s.f.koy(min(s.f.K-2,t*6*s.f.hz)); bak(s.k,(.4,-3.3,.5),(0,0,1.10),46,0,odak=3.1,f=5)
S['tst2']=Tst2(os.environ.get('TD','blaze_poz'),'kedi_kandi',1,0,1.,('#FF8A3C','#FF5A3C'))
