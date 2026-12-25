# Oyna'nın gizli UFO'su: Resources/ui/k3_ufo.png, 960×432 (2026-12-25, yasin: "Aşağı çektikçe gizli bir ufodan geldiği gözükse";
# ikinci tasarım: "ufo tasarımı daha profesyonel ve göz alıcı olmalı, odak topta olmalı").
# Küçük bir ışın yürütücü: dönel gövde (yarıçapa göre alt ve üst kesit), koyu metal ve stüdyo yansıması. Alt yüz ortadaki büyük ışığa
# toplanır: ışık camı, çevresinde ışınsal kanatlar, iki ince neon halka, kenarda ışık şeridi. Füme kubbede bakan küçük bir silüet.
# Işık yuvalarının yeri RekabetZemin.cs'deki UFO_* sabitleriyle aynı olmalı.   python3 tool/gorsel/ufo_uret.py [çıktı] [örnek 1-4]
import os,sys,numpy as np
from PIL import Image
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ui/')
W,H=960,432; SS=int(sys.argv[2]) if len(sys.argv)>2 else 3; EN=1.02; TEPE=.522; PITCH=np.radians(18)
f32=np.float32; C=lambda *v:np.array(v,f32); nm=lambda v:np.array(v,f32)/np.linalg.norm(v); sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1)); ln=lambda *a:np.sqrt(sum(q*q for q in a))
c,s=np.cos(PITCH),np.sin(PITCH); d=C(0,s,c); up=C(0,c,-s)
TUR,PEM,SIC=C(.30,.90,1),C(1,.40,.80),C(1,.95,.84)
AR=[0,.185,.195,.225,.235,.455,.47,.525,.54,.79,.80,.835,.845,.955,.985,1.0,1.2]; AY=[-.232,-.232,-.246,-.246,-.222,-.186,-.206,-.200,-.176,-.108,-.096,-.092,-.100,-.048,-.030,-.004,.05]
UR=[0,.40,.415,.455,.47,.60,.61,.82,.83,.955,.985,1.0,1.2]; UY=[.150,.150,.165,.165,.130,.108,.096,.062,.050,.028,.018,.004,-.05]
g_=np.linspace(0,1.2,2401); yum=lambda x,y:np.convolve(np.pad(np.interp(g_,x,y),6,'edge'),np.ones(13)/13,'valid').astype(f32); AT,UT=yum(AR,AY),yum(UR,UY)
def oku(T,r): q=np.clip(r*2000,0,2399.5); i=q.astype(np.int32); f=q-i; return T[i]*(1-f)+T[i+1]*f
def govde(p): r=ln(p[...,0],p[...,2]); y=p[...,1]; return np.maximum(np.maximum(y-oku(UT,r),oku(AT,r)-y),r-1.0)
def kubbe(p): return (ln(p[...,0]/.375,(p[...,1]-.150)/.370,p[...,2]/.375)-1)*.36
def uzay(p):
    x,y,z=p[...,0],p[...,1],p[...,2]; k=.55+.45*np.clip((y-.30)/.11,0,1); return (ln(x/(.128*k+.006),(y-.375)/.108,z/.11)-1)*.08
def yur(f,o,kat,n): 
    t=np.full(o.shape[:-1],1.6,f32); ac=np.ones(t.shape,bool)
    for _ in range(n): v=f(o+t[...,None]*d); t=np.where(ac,t+v*kat,t); ac&=(np.abs(v)>2e-4)&(t<4.6)
    return t,(t<4.6)&(np.abs(f(o+t[...,None]*d))<3e-3)
def nor(f,p,e=1.2e-3): g=np.stack([f(p+C(*v)*e)-f(p-C(*v)*e) for v in((1,0,0),(0,1,0),(0,0,1))],-1); return g/np.maximum(np.linalg.norm(g,axis=-1,keepdims=True),1e-6)
def ortam(v,yum=1.):
    x,y,z=v[...,0],v[...,1],v[...,2]; a=np.arctan2(x,-z); e=np.arcsin(np.clip(y,-1,1)); k=C(.020,.038,.095)+(C(.05,.10,.24)*np.exp(-(e/.30)**2)[...,None])
    kut=lambda a0,e0,ga,ge,yu:(1-sm(ga,ga+yu*yum,np.abs(a-a0)))*(1-sm(ge,ge+yu*yum,np.abs(e-e0)))
    k=k+C(.95,1.05,1.25)*kut(-.75,.62,.50,.13,.10)[...,None]+C(.55,.62,.85)*kut(.95,.50,.35,.08,.10)[...,None]          # üstte iki uzun stüdyo ışığı
    k=k+C(.10,.55,.75)*kut(-1.55,-.10,.35,.35,.35)[...,None]*.9+C(.75,.16,.50)*kut(1.55,-.10,.35,.35,.35)[...,None]*.9   # yanlarda sahnenin iki rengi
    return k+C(.40,.52,.78)*(sm(-.55,-1.35,e)*.55)[...,None]+C(.20,.30,.55)*np.exp(-((e+.62)/.10)**2)[...,None]*1.5          # alttan sahnenin aydınlığı
def serit(j0,j1):
    w=W*SS; px=2*EN/w; X,Y=np.meshgrid((np.arange(w)+.5)*px-EN,TEPE-(np.arange(j0,j1)+.5)*px); O=(X[...,None]*C(1,0,0)+Y[...,None]*up-3*d).astype(f32); V=-d
    t,var=yur(govde,O,.62,120); p=O+t[...,None]*d; N=nor(govde,p); r=ln(p[...,0],p[...,2]); a=np.arctan2(p[...,0],-p[...,2]); y=p[...,1]; alt=y<oku((AT+UT)/2,r); aci=(a+np.pi)/(2*np.pi)
    dal=lambda n,g:(lambda q:(1-sm(g,g*1.9,q)))(np.abs((aci*n)%1-.5)/n*2*np.pi*np.maximum(r,.05))
    # kanatlar: ışık camının çevresinde 36 ışınsal bıçak, yönü eğik
    kan=alt&(r>.240)&(r<.452); fz=(aci*36+r*1.6)%1; eg=(fz-.5)*1.5; tg=np.stack([np.cos(a),0*a,np.sin(a)],-1); N=np.where(kan[...,None],N+tg*eg[...,None],N); N/=np.linalg.norm(N,axis=-1,keepdims=True)
    F0=np.where(kan[...,None],C(.62,.70,.86),C(.52,.60,.78)); pan=alt&(r>.545)&(r<.785); ton=.82+.22*((np.floor(aci*12)%2)*pan+(~pan)*.5); F0=F0*ton[...,None]
    nv=np.clip(N@V,0,1); Rf=d-2*(N@d)[...,None]*N; fr=(1-nv)**5; renk=ortam(Rf)*(F0+(1-F0)*fr[...,None]); renk=renk+C(.050,.075,.150)*(.45+.55*np.clip(N[...,1]*.5+.5,0,1))[...,None]
    ort=np.zeros_like(r)
    for n_,g,m in((12,.0032,pan),(24,.0026,alt&(r>.85)&(r<.95)),(8,.003,(~alt)&(r>.62)&(r<.81))): ort=np.maximum(ort,dal(n_,g)*m)
    for r0,g in((.79,.004),(.843,.004),(.462,.005),(.533,.004)): ort=np.maximum(ort,(1-sm(g,g*2,np.abs(r-r0)))*alt)
    renk=renk*(1-.80*ort[...,None]); renk=renk*(1-.55*(kan*(1-sm(.0,.16,fz)))[...,None])
    # ortadan yayılan ışık: kanatların iç kenarı aydınlanır
    if True: q=np.clip((r-.20)/.26,0,1); renk=renk+SIC*((1-q)**2.2*alt*(r>.19)*(.35+.75*np.where(kan,fz,.6)))[...,None]*1.5
    ri=sm(-.85,.85,p[...,0]/np.maximum(r,.01))[...,None]; iki=TUR*(1-ri)+PEM*ri
    def neon(r0,g,k,m): 
        global_=np.exp(-((r-r0)/(g*5.5))**2)*m*.30*k; return (1-sm(g,g*1.7,np.abs(r-r0)))*m*k,global_
    for r0,g,k,m in((.497,.0065,1.,alt),(.898,.0050,.85,alt)):
        ce,hl=neon(r0,g,k,m); renk=renk*(1-ce[...,None])+(iki*1.7+.30)*ce[...,None]+iki*hl[...,None]*1.7
    # kenardaki ışık şeridi: ince, kesik
    ke=(r>.972); dz=(aci*72)%1; led=(1-sm(.30,.36,np.abs(dz-.5)))*ke*(1-sm(.008,.012,np.abs(y+.004))); renk=renk*(1-led[...,None])+(iki*1.7+.45)*led[...,None]+iki*(ke*np.exp(-((y+.004)/.03)**2)*.22)[...,None]
    # ışık yuvaları: ortada büyük cam, iki yanda küçük
    ic=(1-sm(.176,.183,r))*alt; par=1-.30*sm(.10,.176,r)-.05*(np.abs(r-.125)<.004); renk=renk*(1-ic[...,None])+(SIC*3.6)*par[...,None]*ic[...,None]; ce=(1-sm(.004,.007,np.abs(r-.210)))*alt; renk=renk*(1-ce[...,None])+C(2.4,2.3,2.1)*ce[...,None]
    for x0,cc in((-.655,TUR),(.655,PEM)):
        q=ln(p[...,0]-x0,p[...,2]+.12); m=alt; ce=(1-sm(.068,.073,q))*m; renk=renk*(1-ce[...,None])+C(.03,.05,.12)*ce[...,None]; hk=(1-sm(.0035,.006,np.abs(q-.066)))*m; renk=renk*(1-hk[...,None])+C(.42,.52,.75)*hk[...,None]
        i2=(1-sm(.044,.049,q))*m; renk=renk*(1-i2[...,None])+(cc*1.8+.55)*i2[...,None]+cc*(np.exp(-(q/.10)**2)*m*.16)[...,None]
    A=var.astype(f32)
    # füme kubbe ve silüet
    tk,vk=yur(kubbe,O,.9,60); pk=O+tk[...,None]*d; Nk=nor(kubbe,pk); vk&=(tk<t)|~var; tu,vu=yur(uzay,O,.8,60); pu=O+tu[...,None]*d; vu&=tu<np.where(var,t,9); Nu=nor(uzay,pu)
    icr=C(.045,.095,.20)+C(.20,.42,.70)*(np.exp(-((pk[...,1]-.30)/.09)**2)*.55)[...,None]; ye=C(.018,.050,.075)+C(.30,.95,.85)*((1-np.clip(Nu@V,0,1))**2.6*1.1)[...,None]+C(.25,.62,.55)*(np.clip(Nu@nm((-.55,.6,-.55)),0,1)**2*.20)[...,None]
    for g in(-1,1):
        ex,ey=pu[...,0]-g*.052,pu[...,1]-.372; ro=g*.62; e1=ex*np.cos(ro)+ey*np.sin(ro); e2=-ex*np.sin(ro)+ey*np.cos(ro); q=ln(e1/.036,e2/.0185); go=(1-sm(.90,1.05,q))*(pu[...,2]<0); ye=ye*(1-go[...,None])+C(.75,2.4,2.2)*go[...,None]+C(.3,1,.85)*(np.exp(-(q/2.0)**2)*.22)[...,None]
    icr=np.where(vu[...,None],ye,icr); kn=np.clip(Nk@V,0,1); fk=.05+.95*(1-kn)**4; cam=icr*.88+ortam(d-2*(Nk@d)[...,None]*Nk,.6)*(fk*.95+.05)[...,None]+C(.35,.65,1)*((1-kn)**4*1.3)[...,None]+C(1,1.1,1.3)*(np.exp(-((np.arctan2(Nk[...,0],-Nk[...,2])+.62)/.30)**2)*np.exp(-((Nk[...,1]-.62)/.13)**2)*.75)[...,None]; ca=np.where(vu,1,np.clip(.80+.2*fk,0,1))
    renk=np.where(var[...,None],renk,0); renk=np.where(vk[...,None],cam,renk); A=np.where(vk,ca,A)
    renk=1-np.exp(-np.clip(renk,0,None)*1.25); renk=np.clip(renk*1.06,0,1); im=np.dstack([renk*A[...,None],A]); return im.reshape((j1-j0)//SS,SS,W,SS,4).mean((1,3)).astype(f32)
if __name__=='__main__':
    from multiprocessing import Pool
    par=[(j*SS,min(H,j+24)*SS) for j in range(0,H,24)]
    with Pool(4) as P: im=np.concatenate(P.starmap(serit,par))
    al=im[...,3:]; rgb=np.where(al>.002,im[...,:3]/np.maximum(al,.002),C(.10,.16,.34)); Image.fromarray(np.uint8(np.clip(np.dstack([rgb,al]),0,1)*255+.5)).save(sys.argv[1] if len(sys.argv)>1 else R+'k3_ufo.png',optimize=True)
    pr=lambda x,z,r: (oku(AT,np.array([r]))[0]*c-z*s)
    print('orta y',pr(0,0,0),'yarı en',.18,'· yan y',pr(0,-.12,float(ln(.655,.12))),'x .655 yarı en .046')
