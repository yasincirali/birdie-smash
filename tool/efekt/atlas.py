# Efekt atlası 1024x1024 (hücre 128, 256'lık çizimler): R = ton, G = aşınma eşiği (0 önce silinir), B = 0, A = biçim.
import numpy as np, os
CIK=os.environ.get('EFEKT_CIK','/tmp/efekt')
from PIL import Image
from scipy import ndimage as ndi
rng=np.random.default_rng(3); A=np.zeros((1024,1024,4),np.float32)
def koy(x,y,rgba): h,w=rgba.shape[:2]; A[y:y+h,x:x+w]=rgba
def gur(n,s,seed): r=np.random.default_rng(seed).random((n,n)); g=ndi.gaussian_filter(r,s,mode='wrap'); g-=g.min(); return g/g.max()
def kucult(a,n): f=a.shape[0]//n; return a.reshape(n,f,n,f,-1).mean((1,3))
def blender(ad,x,y,kat=1,yum=0,ton=(0,1),ic=0):   # ic: kenardan içeri yumuşayan pay (toz pamuk gibi dolu durmasın)
    im=np.asarray(Image.open(f'{CIK}/{ad}.png')).astype(np.float32)/255; a=im[...,3]; L=im[...,:3].mean(-1)
    if yum: a=ndi.gaussian_filter(a,yum)*ndi.gaussian_filter(a,yum*.6)
    if ic: b=ndi.distance_transform_edt(im[...,3]>.5)/(ic*a.shape[0]); a=np.minimum(a,1)*np.clip(b,0,1)**1.2*(.62+.38*gur(a.shape[0],a.shape[0]/26,x+7*y))
    d,idx=ndi.distance_transform_edt(im[...,3]<.5,return_indices=True); L=L[idx[0],idx[1]]   # saydam kenarda koyu saçak olmasın
    L=ton[0]+(ton[1]-ton[0])*L; o=np.dstack([L,np.ones_like(L),np.zeros_like(L),np.clip(a*kat,0,1)]); o=kucult(o,128); o[:2]=o[-2:]=0; o[:,:2]=o[:,-2:]=0; koy(x,y,o)
for k in range(8):
    blender(f'tuy0_{k}',k*128,0); blender(f'tuy1_{k}',k*128,128); blender(f'konfeti_{k}',k*128,256,ton=(.05,1.05)); blender(f'toz0_{k}',k*128,384,yum=2.2,ton=(.45,1),ic=.11); blender(f'toz1_{k}',k*128,512,yum=2.2,ton=(.45,1),ic=.11)
S=1024; yy,xx=np.mgrid[0:S,0:S]; X=(xx+.5)/S*2-1; Y=1-(yy+.5)/S*2; R=np.hypot(X,Y); T=np.arctan2(Y,X)
def yum(d,w): return np.clip(.5-d/w,0,1)
def yay(o,w,r0,a0,a1,uc=1.0,kay=0):  # uçları incelen fırça yayı
    m=((T-a0)%(2*np.pi)); L=(a1-a0); u=m/L; ic=(u<=1); g=np.where(ic,np.sin(np.pi*np.clip(u,0,1))**.62,0)*w; r=r0+kay*(u-.5); return np.where(ic,yum(np.abs(R-r)-g,.006),0)
# 0: temas halkası: üç kırık yay, dışta ince ikinci çizgi; fırça telleri yarıçap boyunca aşınır
fir=ndi.gaussian_filter1d(np.random.default_rng(4).random((64,)),1.0); tel=np.interp((R*160)%64,np.arange(64),fir); tel=(tel-fir.min())/(np.ptp(fir))
h=np.zeros((S,S)); 
for a0,a1,w,r0,k in ((.25,2.55,.036,.82,.03),(2.70,4.45,.026,.83,-.03),(4.62,6.42,.040,.81,.035)): h=np.maximum(h,yay(0,w,r0,a0,a1,kay=k))
for a0,a1,w,r0,k in ((.9,1.9,.011,.93,.0),(3.0,4.1,.010,.935,0),(5.2,6.0,.012,.93,0)): h=np.maximum(h,yay(0,w,r0,a0,a1,kay=k)*.9)
es=.55*tel+.45*gur(S,26,8); koy(0,640,kucult(np.dstack([np.ones((S,S)),es,np.zeros((S,S)),h]),256))
# 1: tam orta çemberi
n=yum(np.abs(R-.80-.012*np.cos(2*T+.6))-(.017+.011*np.cos(T-.9)),.006)   # fırçayla tek dönüşte çekilmiş çember: kalınlığı bir yanda artar
koy(256,640,kucult(np.dstack([np.ones((S,S)),.35+.65*gur(S,30,9),np.zeros((S,S)),n]),256))
# 2: yer izi: topun geliş yönünde (+X) çekilmiş fırça sürtmesi
g1=gur(S,9,12); ser=ndi.gaussian_filter(np.random.default_rng(6).random((S,S)),(3,120)); ser=(ser-ser.min())/np.ptp(ser); xn=(X+.72)/1.5; zar=np.where((xn>0)&(xn<1),np.sin(np.pi*np.clip(xn,0,1)**.55)*.17*(1+.0*xn),0)
iz=yum(np.abs(Y+.04*np.sin(X*3))-zar*(.75+.5*g1),.05)*np.clip((ser*1.5+.35-np.clip(xn,0,1)*.75)*2.2,0,1)*np.clip(zar*14,0,1)
koy(512,640,kucult(np.dstack([np.ones((S,S)),1-np.clip(xn,0,1)*.6-.4*(1-ser),np.zeros((S,S)),iz]),256))
# 3: yer halkası (yatık çizilir): iki uçlu ince fırça halka
h=np.zeros((S,S))
for a0,a1,w,r0,k in ((-.3,2.9,.030,.86,.03),(3.05,5.85,.024,.85,-.03)): h=np.maximum(h,yay(0,w,r0,a0,a1,kay=k))
koy(768,640,kucult(np.dstack([np.ones((S,S)),.3*tel+.7*gur(S,40,15),np.zeros((S,S)),h]),256))
# hava kesiği: 256x64, iki ucu iğne gibi incelen, kuyruğu tel tel ayrılan fırça çizgisi (dört çeşit; yuvarlak baş damla gibi duruyordu)
for i in range(4):
    H,Wd=256,1024; y,x=np.mgrid[0:H,0:Wd]; u=(x+.5)/Wd; v=(y+.5)/H*2-1; r=np.random.default_rng(30+i); eg=.10*r.uniform(-1,1); v=v-eg*np.sin(u*np.pi)
    w=np.clip(u/.98,0,1)**2.1*np.clip(1-u/.98,0,1)**.75*4.05*.20; t1=ndi.gaussian_filter1d(r.random(H),4.0); t1=(t1-t1.min())/np.ptp(t1); tt=t1[np.clip(((v+1)/2*H).astype(int),0,H-1)]
    a=yum(np.abs(v)-w,.05)*np.clip(w*9,0,1)*np.clip((u*1.9+tt*1.3-.95)*2.5,0,1); a[:, :8]=0; a[:,-8:]=0
    o=np.dstack([np.ones((H,Wd)),.65*u+.35*tt,np.zeros((H,Wd)),a]).reshape(64,4,256,4,4).mean((1,3)); koy(256*i,896,o)
np.save(CIK+'/atlas.npy',A); Image.fromarray((A*255+.5).clip(0,255).astype(np.uint8),'RGBA').save(CIK+'/efekt_atlas.png',optimize=True)
bg=np.array([58,104,92],np.float32)/255; Image.fromarray(((A[...,:1]*A[...,3:]+bg*(1-A[...,3:]))*255).clip(0,255).astype(np.uint8)).save(CIK+'/atlas_bak.png')
