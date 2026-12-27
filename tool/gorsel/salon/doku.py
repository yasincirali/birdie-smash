# Blender çıktılarını oyunun dokularına çevirir: python3 doku.py <repo>
import sys,os,numpy as np
from PIL import Image,ImageFilter
R=sys.argv[1]+'/unity/BirdieSmash/Assets/Resources/ui/'; O='/tmp/salon/oy/'
def oku(a): return np.asarray(Image.open(O+a).convert('RGB')).astype(np.float32)/255
def isilti(a):   # parlak ışıkların çevresinde hafif pus (pişmiş; oyunda bloom yok)
    H,W=a.shape[:2]; e=.66; p=np.clip((a-e)/(1-e),0,1); o=a.copy()
    for r,q in ((W*.0045,.24),(W*.019,.18)):
        k=max(1,int(r/6)); im=Image.fromarray((p*255).astype('uint8')).resize((W//k,H//k),Image.BOX).filter(ImageFilter.GaussianBlur(r/k)).resize((W,H),Image.BICUBIC); o+=np.asarray(im).astype(np.float32)/255*q
    return np.clip(o,0,1)
def img(a): return Image.fromarray((np.clip(a,0,1)*255+.5).astype('uint8'))
A,K=isilti(oku('bg_a.png')),isilti(oku('bgk_a.png')); H,W=A.shape[:2]
img(K).save(R+'k3_salon.jpg',quality=93,subsampling=0)
x0=W-1116; al=np.clip((np.arange(1116)/1116-.02)/.16,0,1); al=al*al*(3-2*al); r=np.dstack([A[:,x0:],np.repeat(al[None],H,0)]); img(r).save(R+'k3_salon_rakip.png',optimize=True)
g=Image.open(O+'golge_a.png').convert('RGBA'); b=g.getbbox(); x1,y1=b[0]//6*6-6,b[1]//6*6-6; w,h=-(-(b[2]-x1+6)//6)*6,-(-(b[3]-y1+6)//6)*6; c=g.crop((x1,y1,x1+w,y1+h)); 
n=np.asarray(c).copy(); m=n[...,3]==0; n[m]=(20,28,74,0); Image.fromarray(n).save(R+'k3_salon_golge.png',optimize=True)
s=1500/1.25; print('SL_RAK x=%.4f w=%.4f'%((x0-W/2)/s,1116/s)); print('SL_GOLGE x=%.4f y=%.4f w=%.4f h=%.4f'%((x1-W/2)/s,y1/s-.25,w/s,h/s))
# arama ışığı: üstte dar, aşağı açılan yumuşak huzme (beyaz, alfa)
hh,ww=768,264; y=np.linspace(0,1,hh)[:,None]; x=np.abs(np.linspace(-1,1,ww))[None]; g0=.08+.86*y; a=np.exp(-(x/g0*1.9)**2)*np.clip((1-x)/.12,0,1)*(1-y)**1.15*np.clip(y/.015,0,1)*.62
Image.fromarray(np.dstack([np.full((hh,ww,3),255,'uint8'),(a*255).astype('uint8')])).save(R+'k3_salon_isik.png',optimize=True)
KA='/tmp/salon/out/'
for i in range(-1,6):
    a=Image.open(KA+f'arma_{i}.png').convert('RGBA'); b=a.getbbox(); s_=max(b[2]-b[0],b[3]-b[1])*1.03; cx,cy=(b[0]+b[2])/2,(b[1]+b[3])/2; q=a.crop(tuple(int(v) for v in(cx-s_/2,cy-s_/2,cx+s_/2,cy+s_/2))).resize((252,252),Image.LANCZOS); q.save(R+'k3_lig_%s.png'%('y' if i<0 else i),optimize=True)
os.system('ls -la %s | grep "k3_salon\\|k3_lig"'%R)
