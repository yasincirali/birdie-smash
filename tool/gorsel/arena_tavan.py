# Oyna salonunun tavanı (2026-12-25): k3_arena.jpg'nin üstüne eklenen 1152×576 şerit. Sayfa aşağı çekilince görünür (UiKok.ZeminKur).
# Resmin en üst satırındaki kirişleri kendi eğimleriyle yukarı sürdürür, yarım kalan ilk lambayı tamamlar, yukarı doğru karanlığa söner.
import os
# k3_arena.jpg'nin üst kenarından yukarı devamı: 1152x576, alt kenarı resmin üst satırıyla birebir
import numpy as np
from PIL import Image,ImageDraw,ImageFilter
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ui/')
a=np.asarray(Image.open(R+'k3_arena.jpg').convert('RGB')).astype(np.float32); W=1152;H=576;S=2
top=a[:3].mean(0)                              # (W,3)
def bl(v,s):
    k=np.exp(-.5*(np.arange(-3*s,3*s+1)/s)**2); k/=k.sum(); p=np.pad(v,((3*s,3*s),(0,0)),'edge'); return np.stack([np.convolve(p[:,c],k,'valid') for c in range(3)],1)
med=a[2:46,:].copy(); alt=np.percentile(med,30,axis=0); alt[:170]=np.minimum(alt[:170],[1,9,30]); taban=bl(alt,40)     # kirişsiz taban rengi, x boyunca
koyu=np.array([2,10,32],np.float32)
y=np.arange(H)[::-1][:,None,None]/H            # 0 altta (resmin kenarı), 1 tepede
t=np.clip(y/.95,0,1); t=t*t*(3-2*t); im=taban[None]*(1-t)+koyu*t
# kirişler: (x0 kenarda, yukarı doğru dx/dy, genişlik, renk, güç)
L=Image.new('L',(W*S,H*S),0); 
def cizgi(x0,eg,g0,g1,al,egri=0,y0=0,y1=H):
    D=Image.new('L',(W*S,H*S),0); d=ImageDraw.Draw(D); n=48; sol=[];sag=[]
    for i in range(n+1):
        u=(y0+(y1-y0)*i/n); x=x0+eg*u+egri*u*u; g=(g0+(g1-g0)*u/H)/2; yy=(H-u)*S; sol.append(((x-g)*S,yy)); sag.append(((x+g)*S,yy))
    d.polygon(sol+sag[::-1],fill=int(255*al)); global L; L=Image.fromarray(np.maximum(np.asarray(L),np.asarray(D)))
def yatay(x0,x1,u,g,al,e=0):
    D=Image.new('L',(W*S,H*S),0); d=ImageDraw.Draw(D); d.line([(x0*S,(H-u)*S),(x1*S,(H-u-e)*S)],fill=int(255*al),width=max(1,int(g*S))); global L; L=Image.fromarray(np.maximum(np.asarray(L),np.asarray(D)))
xs=lambda x:x/1.736
sl=lambda u:xs(836)-.50*u-.0002*u*u; sr=lambda u:xs(1642)+.46*u+.0002*u*u
cizgi(xs(836),-.50,17,34,1,-.0002); cizgi(xs(1642),.46,17,34,1,.0002)
for u,g,al in((46,9,.62),(150,5,.3),(262,12,.6),(400,7,.28)): yatay(sl(u),sr(u),u,g,al); yatay(sl(u),sl(u)-560,u,g*.7,al*.5,-40); yatay(sr(u),sr(u)+560,u,g*.7,al*.5,-40)
# çapraz bağlar
def bag(xa,ua,xb,ub,g,al):
    D=Image.new('L',(W*S,H*S),0); d=ImageDraw.Draw(D); d.line([(xa*S,(H-ua)*S),(xb*S,(H-ub)*S)],fill=int(255*al),width=max(1,int(g*S))); global L; L=Image.fromarray(np.maximum(np.asarray(L),np.asarray(D)))
bag(xs(515),0,xs(515)-1.09*46,46,5,.5); bag(xs(1927),0,xs(1927)+1.05*46,46,5,.5)
m=(sl(46)+sr(46))/2
bag(sl(46)+10,46,m-90,262,5,.32); bag(sr(46)-10,46,m+90,262,5,.32); bag(m-90,46,m-90,0,4,.3); bag(m+90,46,m+90,0,4,.3); bag(m-90,46,sl(262)+20,262,4,.2); bag(m+90,46,sr(262)-20,262,4,.2)
bag(m-90,262,m-110,576,5,.26); bag(m+90,262,m+110,576,5,.26)
L=L.resize((W,H),Image.LANCZOS).filter(ImageFilter.GaussianBlur(.8)); l=np.asarray(L).astype(np.float32)[...,None]/255
sol=np.clip(1-y*1.25,0,1)**1.3                  # yukarı doğru karanlığa karışır
isik=np.linspace(.62,1.0,W)[None,:,None]; kir=np.array([13,44,92],np.float32)
im=im*(1-l*sol)+(kir*isik*l+im*(1-l)*0+0)*sol*1.0+ (im*(l*sol)*0)
# kenar: son 26 satır resmin üst satırına tam oturur
k=np.clip(1-np.arange(H)[::-1]/16,0,1)[:,None,None]; k=k*k*(3-2*k)
tp=top.copy(); tp[:85]=np.minimum(tp[:85],[6,20,48])
eg=np.interp(np.arange(W),[0,60,170,297,430,470,500,560,622,817,880,925,960,1020,1110,1151],[-2.4,-2.2,-1.6,-1.09,-1.0,-.5,-.5,-.1,0,0,.1,.46,.46,.9,1.05,1.0]); kay=im.copy(); X=np.arange(W,dtype=np.float32)
for u in range(0,24):
    q=np.clip(X-eg*(u+1),0,W-1); i0=np.floor(q).astype(int); f=(q-i0)[:,None]; kay[H-1-u]=tp[i0]*(1-f)+tp[np.minimum(i0+1,W-1)]*f
im=im*(1-k)+kay*k
# yarım kalan ilk lambanın üst yarısı
D=Image.new('L',(W*4,60*4),0); d=ImageDraw.Draw(D); c=(88/1.736,5/1.736); P=[(-23,-3),(-7,-18),(23,2),(5,17)]
d.polygon([((c[0]+1.16*p/1.736)*4,(60+c[1]+1.16*q/1.736)*4) for p,q in P],fill=255); lm=np.asarray(D.resize((W,60),Image.LANCZOS)).astype(np.float32)[...,None]/255
gl=np.asarray(D.resize((W,60),Image.LANCZOS).filter(ImageFilter.GaussianBlur(9))).astype(np.float32)[...,None]/255
son=im[-60:]; son=son+gl*np.array([60,85,125],np.float32); im[-60:]=son*(1-lm)+np.array([240,246,255],np.float32)*lm
rng=np.random.default_rng(3); im+=rng.normal(0,.7,(H,W,1))
im=np.clip(im,0,255).astype(np.uint8); Image.fromarray(im).save(R+'k3_arena_ust.jpg',quality=88,subsampling=0)
