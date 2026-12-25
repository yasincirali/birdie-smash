# Oyna'nın gizli UFO'su (2026-12-25, yasin: "Aşağı çektikçe gizli bir ufodan geldiği gözükse"): Resources/ui/k3_ufo.png, 960×408.
# Küçük bir ışın yürütücü: dönel gövde (disk, göbek, kenar halkası), cam kubbe ve içinde bakan küçük uzaylı; hafif aşağıdan bakılır.
# Işık yuvalarının yeri RekabetZemin.cs'deki UFO_* sabitleriyle aynı olmalı.   python3 tool/gorsel/ufo_uret.py [çıktı]
import os,sys,numpy as np
from PIL import Image
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ui/')
W,H,SS=960,408,2
w,h=W*SS,H*SS; EN=1.02; px=2*EN/w                      # görüş yarı eni (birim: gövde yarıçapı 1)
X,Y=np.meshgrid((np.arange(w)+.5)*px-EN,-(np.arange(h)+.5)*px); Y=Y+.53
PITCH=np.radians(17); c,s=np.cos(PITCH),np.sin(PITCH)
# kamera aşağıdan yukarı bakar (dik izdüşüm): yön d, sağ r, yukarı u
d=np.array([0,s,c],np.float32); up=np.array([0,c,-s],np.float32)
O=(X[...,None]*np.array([1,0,0],np.float32)+Y[...,None]*up-3*d).astype(np.float32)
ln=lambda *a:np.sqrt(sum(q*q for q in a))
def elip(r,y,a,b,y0): k0=ln(r/a,(y-y0)/b); k1=ln(r/a**2,(y-y0)/b**2); return k0*(k0-1)/np.maximum(k1,1e-6)
def smin(a,b,k): q=np.clip(.5+.5*(b-a)/k,0,1); return b*(1-q)+a*q-k*q*(1-q)
def govde(p):
    r=ln(p[...,0],p[...,2]); y=p[...,1]
    disk=elip(r,y,1.0,.135,0); gob=elip(r,y,.60,.215,-.035); ust=elip(r,y,.52,.20,.05); f=smin(smin(disk,gob,.07),ust,.06)
    halka=ln(r-.965,y)-.040; oluk=ln(r-.865,y+.062)-.012; f=np.maximum(f,-oluk); yuva=ln(r-.375,y+.235)-.02; f=np.maximum(f,-yuva); return np.minimum(f,halka)
def kubbe(p): return ln(p[...,0],(p[...,1]-.17)*.98,p[...,2])-.335
def uzay(p):
    x,y,z=p[...,0],p[...,1],p[...,2]; bas=(ln(x/.150,(y-.355)/.118,z/.125)-1)*.118; cene=(ln(x/.085,(y-.282)/.085,z/.085)-1)*.085; f=smin(bas,cene,.05)
    for t in(-1,1): a=np.clip((y-.44)/.055,0,1); f=np.minimum(f,ln(x-t*(.06+.035*a),y-.44-.055*a,z)-.009); f=np.minimum(f,ln(x-t*.095,y-.497,z)-.021)
    return f
def yur(f,o,n=70,m=6.0):
    t=np.zeros(o.shape[:-1],np.float32); ac=np.ones(t.shape,bool)
    for _ in range(n): v=f(o+t[...,None]*d); t=np.where(ac,t+v*.9,t); ac&=(np.abs(v)>4e-4)&(t<m)
    return t,(t<m)&(np.abs(f(o+t[...,None]*d))<4e-3)
def nor(f,p,e=1.5e-3):
    g=np.stack([f(p+np.array(v,np.float32)*e)-f(p-np.array(v,np.float32)*e) for v in((1,0,0),(0,1,0),(0,0,1))],-1); return g/np.maximum(np.linalg.norm(g,axis=-1,keepdims=True),1e-6)
sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1)); nm=lambda v:np.array(v,np.float32)/np.linalg.norm(v)
C=lambda *v:np.array(v,np.float32)
TUR,PEM,SIC=C(.36,.93,1),C(1,.45,.82),C(1,.91,.70)
t,var=yur(govde,O); p=O+t[...,None]*d; N=nor(govde,p); r=ln(p[...,0],p[...,2]); a=np.arctan2(p[...,2],p[...,0]); y=p[...,1]
taban=np.where((y<-.01)[...,None],C(.075,.115,.25),C(.13,.20,.40)); hal=(np.abs(r-.965)<.055)&(np.abs(y)<.045); taban=np.where(hal[...,None],C(.20,.30,.56),taban)
cizgi=(1-sm(.004,.011,np.abs(np.sin(a*8))*r/8))*(r>.63)*(r<.92); taban=taban*(1-.55*cizgi[...,None]); taban=taban*(1-.5*((np.abs(r-.865)<.016)&(y<0))[...,None])
kup=nm((-.35,.85,-.45)); dol=np.clip(N@kup,0,1); alt=np.clip(-N[...,1],0,1); V=-d; H_=nm(kup+V); par=np.clip(N@H_,0,1)**60; ken=(1-np.clip(N@V,0,1))**3
sol=np.clip(N@nm((-1,-.2,-.25)),0,1); sag=np.clip(N@nm((1,-.2,-.25)),0,1)
renk=taban*(.34+.95*dol[...,None])+par[...,None]*.40+ken[...,None]*C(.16,.30,.62)*.75+taban*alt[...,None]*.35+sol[...,None]*TUR*.13+sag[...,None]*PEM*.13
# kenardaki küçük ışıklar: iki rengin arasında geçer
K=20; k=np.round(a/(2*np.pi/K)); ak=k*2*np.pi/K; uz=ln((a-ak)*.98,(y)*1.0); am=(r>.95)
bx=np.cos(ak)[...,None]; br=TUR*(1-sm(-.7,.7,bx))+PEM*sm(-.7,.7,bx); bl=(1-sm(.017,.025,uz))*am; ha=np.exp(-(uz/.05)**2)*am*.40; renk=renk*(1-bl[...,None])+(br*.75+.30)*bl[...,None]+br*ha[...,None]
A=var.astype(np.float32); renk=renk*var[...,None]
# ana ışık yuvaları: göbekte beyaz, iki yanda renkli
for x0,rr,cc,y0 in((0,.17,SIC,None),(-.66,.095,TUR,None),(.66,.095,PEM,None)):
    q=ln(p[...,0]-x0,p[...,2]+(.0 if x0==0 else .16)); al=(y<-.02)&var; cer=(1-sm(rr*1.22,rr*1.30,q))*al; ic=(1-sm(rr*.93,rr,q))*al; par2=np.exp(-(q/(rr*1.9))**2)*al*.45
    renk=renk+cc*par2[...,None]; renk=renk*(1-cer[...,None])+C(.05,.08,.18)*cer[...,None]; renk=renk*(1-ic[...,None])+(cc*.45+.55)*ic[...,None]
    if al.any(): m=ic>.5; print('yuva',x0,'yer',X[m].mean(),round(.53-(np.where(m)[0].mean()+.5)/SS*2*EN/W,4),'yarı en',round(np.ptp(np.where(m)[1])/SS*EN/W,4),'boy',np.ptp(np.where(m)[0])/SS)
# kubbe ve uzaylı (gövdenin arkasında kalan kısmı görünmez)
tk,vk=yur(kubbe,O); vk&=(tk<t)|~var; tu,vu=yur(uzay,O); pu=O+tu[...,None]*d; Nu=nor(uzay,pu); vu&=(tu<np.where(var,t,9)); Nk=nor(kubbe,O+tk[...,None]*d)
ye=C(.42,.86,.46)*(.38+.80*np.clip(Nu@nm((-.4,.7,-.6)),0,1))[...,None]+C(.4,.9,1)*((1-np.clip(Nu@V,0,1))**3)[...,None]*.5
for g in(-1,1):
    ex,ey=(pu[...,0]-g*.066),(pu[...,1]-.338); ro=g*.42; e1=ex*np.cos(ro)+ey*np.sin(ro); e2=-ex*np.sin(ro)+ey*np.cos(ro); q=ln(e1/.050,e2/.036); goz=(1-sm(.92,1.02,q))*(pu[...,2]<0); ye=ye*(1-goz[...,None])+C(.02,.03,.08)*goz[...,None]
    pr=(1-sm(.010,.014,ln(ex+.014,ey-.012)))*(pu[...,2]<0); ye=ye*(1-pr[...,None])+pr[...,None]
gx,gy=pu[...,0],pu[...,1]-.282; gul=(1-sm(.004,.008,np.abs(gy-6*gx**2+.004)))*(np.abs(gx)<.034)*(pu[...,2]<0); ye=ye*(1-.8*gul[...,None])+C(.05,.2,.12)*.8*gul[...,None]
ic=np.where(vu[...,None],ye,C(.10,.22,.36)*(.7+.9*np.clip((O[...,1]+3*s)*0+Y,0,1))[...,None]); ka=(1-np.clip(Nk@V,0,1))**2.2; ks=np.clip(Nk@nm(nm((-.5,.75,-.5))+V),0,1)**90
cam=ic*.92+C(.45,.80,1)*(ka*.75)[...,None]+ks[...,None]*.9; ca=np.where(vu,1,np.clip(.55+.45*ka+ks,0,1)); kk=vk[...,None]; renk=np.where(kk,cam,renk); A=np.where(vk,ca,A)
renk=np.clip(renk,0,1); im=np.dstack([renk*A[...,None],A]).reshape(H,SS,W,SS,4).mean((1,3)); al=im[...,3:]; rgb=np.where(al>.002,im[...,:3]/np.maximum(al,.002),np.array([.10,.16,.34]))
Image.fromarray(np.uint8(np.clip(np.dstack([rgb,al]),0,1)*255+.5)).save(sys.argv[1] if len(sys.argv)>1 else R+'k3_ufo.png',optimize=True)
