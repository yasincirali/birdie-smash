# Oyna sahnesinin ışık dokusu (2026-12-25, yasin: "daha güzel bir tasarım yapalım ışık hüzmesine"): Resources/ui/k3_isik.png, 768×516.
# Sol: hüzme (beyaz, saydamlığı ışığın kendisi: kaynakta parlak, aşağı söner, içinde ince ışınlar, kenarı aşağı doğru yumuşar).
# Sağ: sahne kulesinin bir bölmesi (yan yana dizilir), projektör gövdesi ve camı. Renk köşeden gelir (RekabetZemin.cs), dosyada yer
# sabitleri ISIK_* ile aynı olmalı.
import os,numpy as np
from PIL import Image,ImageDraw
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ui/')
W,H=768,516; K=4
sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
B=np.zeros((H,W,4),np.float32); B[...,:3]=1
# hüzme: 0..256
u,v=np.meshgrid((np.arange(256)+.5)/128-1,(np.arange(H)+.5)/H); r=np.random.RandomState(3); isin=np.zeros_like(u)
for i in range(10): c,w=r.uniform(-.8,.8),r.uniform(.035,.12); isin+=r.uniform(.35,1)*np.exp(-((u-c)/w)**2)
g=1-sm(1-2*(.10+.34*v),.985,np.abs(u)); a=g*(.50+.34*np.exp(-(u/.42)**2)+.42*isin/2.2*sm(0,.25,v))*(.20+.80*np.exp(-v*2.3))*sm(0,.012,v)*(1-sm(.93,1,v)); B[:,:256,3]=np.clip(a,0,1)
# kule bölmesi: 280..472 (192), yükseklik 0..120; çizim iki yana taşar ki dizilince ek görünmesin
def cizim(w,h): i=Image.new('RGBA',(w*K,h*K),(0,0,0,0)); return i,ImageDraw.Draw(i)
i,d=cizim(224,120); kr,ko=(74,112,186,255),(30,52,106,255); L=lambda p,c,w: d.line([(x*K,y*K) for x,y in p],fill=c,width=int(w*K))
for t in range(-1,3):
    x=16+t*96; L([(x,10),(x+48,106)],ko,5.5); L([(x+48,106),(x+96,10)],ko,5.5)
for y,w in((10,8),(106,9)): L([(-9,y),(300,y)],kr,w); L([(-9,y+w*.36),(300,y+w*.36)],ko,2.6)
i=i.resize((224,120),Image.LANCZOS); B[0:120,264:488]=np.asarray(i)/255.
# projektör gövdesi: 500..680, 0..200 (ağız aşağıda, y=184)
i,d=cizim(180,200); P=lambda *p:[(x*K,y*K) for x,y in p]; cx=90
d.rounded_rectangle([*P((cx-46,0))[0],*P((cx+46,22))[0]],8*K,fill=(52,80,142,255))
for s in(-1,1): d.line(P((cx+s*40,14),(cx+s*66,40),(cx+s*66,104)),fill=(82,118,190,255),width=9*K,joint='curve'); d.ellipse([*P((cx+s*66-10,94))[0],*P((cx+s*66+10,114))[0]],fill=(104,142,214,255))
d.polygon(P((cx-34,36),(cx+34,36),(cx+50,82),(cx+54,184),(cx-54,184),(cx-50,82)),fill=(24,40,84,255))
d.polygon(P((cx-34,36),(cx-14,36),(cx-24,82),(cx-26,184),(cx-54,184),(cx-50,82)),fill=(58,88,154,255)); d.polygon(P((cx+24,36),(cx+34,36),(cx+50,82),(cx+54,184),(cx+40,184),(cx+38,82)),fill=(15,27,60,255))
for y in(92,108,124): d.line(P((cx-50,y),(cx+50,y)),fill=(13,24,54,255),width=3*K)
d.rounded_rectangle([*P((cx-60,168))[0],*P((cx+60,190))[0]],9*K,fill=(70,104,174,255))
i=i.resize((180,200),Image.LANCZOS); B[0:200,500:680]=np.asarray(i)/255.
# cam: 500..660, 220..300 (beyaz, renk köşeden)
x,y=np.meshgrid((np.arange(160)+.5)/80-1,(np.arange(80)+.5)/40-1); q=np.hypot(x,y); B[220:300,500:660,3]=np.clip((1-sm(.60,.68,q))+.42*(1-sm(.55,1,q)),0,1)
# saydam yerlerin rengi komşudan: süzmede kenar koyulmasın
al=B[...,3]; m=al<=0; out=B.copy()
from PIL import ImageFilter
pre=Image.fromarray(np.uint8(np.clip(B[...,:3]*al[...,None],0,1)*255)).filter(ImageFilter.GaussianBlur(6)); pa=Image.fromarray(np.uint8(al*255)).filter(ImageFilter.GaussianBlur(6))
pr=np.asarray(pre)/255.; pb=np.asarray(pa)[...,None]/255.; dol=np.where(pb>.004,pr/np.maximum(pb,.004),0); sag=np.arange(W)[None,:]>=256; cam=np.zeros_like(m); cam[210:310,490:670]=True
kk=m&sag&~cam; out[...,:3][kk]=np.clip(dol,0,1)[kk]
Image.fromarray(np.uint8(np.clip(out,0,1)*255+.5)).save(R+'k3_isik.png',optimize=True)
