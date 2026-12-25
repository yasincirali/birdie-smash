# Oyna sahnesinin ışık dokusu (2026-12-25, yasin: "daha güzel bir tasarım yapalım ışık hüzmesine"): Resources/ui/k3_isik.png, 420×516.
# Sol: hüzme (beyaz, saydamlığı ışığın kendisi: kaynakta parlak, aşağı söner, içinde ince ışınlar, kenarı aşağı doğru yumuşar).
# Sağ üst: ışığın camı. Renk köşeden gelir; yerler RekabetZemin.cs ile aynı olmalı.
import os,numpy as np
from PIL import Image
R=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ui/')
W,H=420,516
sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
B=np.zeros((H,W,4),np.float32); B[...,:3]=1
# hüzme: 0..256
u,v=np.meshgrid((np.arange(256)+.5)/128-1,(np.arange(H)+.5)/H); r=np.random.RandomState(3); isin=np.zeros_like(u)
for i in range(10): c,w=r.uniform(-.8,.8),r.uniform(.035,.12); isin+=r.uniform(.35,1)*np.exp(-((u-c)/w)**2)
g=1-sm(1-2*(.10+.34*v),.985,np.abs(u)); a=g*(.50+.34*np.exp(-(u/.42)**2)+.42*isin/2.2*sm(0,.25,v))*(.20+.80*np.exp(-v*2.3))*sm(0,.012,v)*(1-sm(.93,1,v)); B[:,:256,3]=np.clip(a,0,1)
# cam: 260..420, 0..80 (beyaz, renk köşeden)
x,y=np.meshgrid((np.arange(160)+.5)/80-1,(np.arange(80)+.5)/40-1); q=np.hypot(x,y); B[0:80,260:420,3]=np.clip((1-sm(.60,.68,q))+.42*(1-sm(.55,1,q)),0,1)
Image.fromarray(np.uint8(np.clip(B,0,1)*255+.5)).save(R+'k3_isik.png',optimize=True)
