# Oyna sahnesinin ışığı (2026-12-25): Resources/ui/k3_isik.png, 510×420. Üçüncü hâli (yasin: "Işık yapay oldu, yaratılmak istenen sahnenin
# hissine uygun olmalı"): düz kenarlı huni yok. Işık havada dağılır: ortası parlak, kenarı sisle erir, içinde ağır duman dalgası ve ışığa
# giren toz var; kaynaktan uzaklaştıkça söner ve genişler. Tek dörtgenle çizilir (RekabetZemin.IsikCiz), renk köşeden.
# Sol 0..420: hüzme ve çevresindeki pus. Sağ 430..510, üst: ışığın camı (80×40).
import os,numpy as np
from PIL import Image,ImageFilter
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ui/')
W,H,G=510,420,420; sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1)); r=np.random.RandomState(11)
def pus(ox,oy,tohum):   # yumuşak gürültü: ox, oy yatay ve düşey dalga boyu (piksel)
    q=np.random.RandomState(tohum); o=np.zeros((H,G)); g=1.
    for k in range(4):
        nx,ny=int(G/ox*2**k)+3,int(H/oy*2**k)+3; a=Image.fromarray(np.float32(q.rand(ny,nx))).resize((G,H),Image.BICUBIC); o+=g*(np.asarray(a)-.5); g*=.55
    return o/o.std()
u,v=np.meshgrid((np.arange(G)+.5)/G*2-1,(np.arange(H)+.5)/H)
kay=.020*pus(260,220,3)*v; U=u+kay                                   # kenar dümdüz inmez
yari=.150+.40*v; cek=np.exp(-(np.abs(U)/(yari*.80))**2.2); ici=np.exp(-(U/(yari*.42))**2); genis=np.exp(-(U/(yari*1.75))**2)
boy=.30+.70*np.exp(-v*2.1); duman=np.clip(1+.085*pus(190,150,5)+.030*pus(70,60,9),.6,1.4)
a=(cek*.46+ici*.34)*boy*duman+genis*.15*(.45+.55*np.exp(-v*1.2))*np.clip(1+.14*pus(230,180,7),.6,1.4)
a*=sm(-.004,.05,v)*(1-sm(.86,1,v))*(1-sm(.80,1,np.abs(u)))
toz=np.zeros((H,G)); xx,yy=np.meshgrid(np.arange(G),np.arange(H))
for i in range(95):
    y=r.uniform(.06,.92); x=r.normal(0,.62)*(.135+.30*y); px,py=(x+1)/2*G,y*H; s=r.choice([.55,.7,.9,1.3],p=[.45,.3,.18,.07]); toz+=r.uniform(.25,.85)/(1+(s>1)*1.2)*np.exp(-((xx-px)**2+(yy-py)**2)/(2*s*s))
a=np.clip(a+toz*(.25+.75*cek)*(.45+.55*np.exp(-v*1.3))*.42,0,1); B=np.ones((H,W,4),np.float32); B[...,3]=0; B[:,:G,3]=a
x,y=np.meshgrid((np.arange(80)+.5)/40-1,(np.arange(40)+.5)/20-1); q=np.hypot(x,y); B[:40,430:510,3]=np.clip((1-sm(.52,.66,q))+.45*(1-sm(.45,1,q)),0,1)
Image.fromarray(np.uint8(np.clip(B,0,1)*255+.5)).save(R+'k3_isik.png',optimize=True)
