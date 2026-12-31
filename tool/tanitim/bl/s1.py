from importlib import reload
import sys; sys.path.insert(0,'/tmp/w/bl'); from salon import *
ol=float(sys.argv[2]) if len(sys.argv)>2 else .5; ne=sys.argv[1]
W,H=int(W1*ol),int(H1*ol)
if ne=='bg':
    temiz(); ayar(W,H,40 if ol<.7 else 110,False,'#16337F',.35); zemin(); tribun(); file(); podyum(-KX,0,LIMON,'s'); podyum(KX,0,ORK,'r'); salonisik(); k=kamera1(); k.data.dof.use_dof=True; k.data.dof.focus_distance=6.1; k.data.dof.aperture_fstop=.55; ciz('/tmp/w/out/s1_bg.png')

POZ={'atlet':('oyuncak',1366,'#4FA9E8',26,None),'hamam':('hamambocegi',1366,'#4FA9E8',22,None),'kadin':('oyuncak_kadin',1366,'#C062E6',-26,None),'robot':('robot',4,'#C062E6',-14,None),'kedi':('kedi',4,'#C062E6',-14,None),'panda':('panda',4,'#C062E6',-14,None)}
def kisi(ad,x,kare=None,yon=None,forma=None,z=.18):
    t,k,f,y,_=POZ[ad]; return figur(t,kare or k,forma=forma or f,yon=180+(yon if yon is not None else y),yer=(x,0,z),olcek=1.42,sac='#C8502E' if ad=='kadin' else None)
if ne in POZ:
    taraf=-1 if len(sys.argv)<4 or sys.argv[3]=='sol' else 1
    temiz(); ayar(W,H,40 if ol<.7 else 64,True,'#2A4CA8',.5); kisi(ad=ne,x=taraf*KX,yon=None); podyum(taraf*KX,0,LIMON if taraf<0 else ORK)
    for o in bpy.data.objects:
        if o.name.startswith(('pod','Torus')): o.is_shadow_catcher=True
        if o.name.startswith('Torus'): bpy.data.objects.remove(o)
    salonisik(); isik('dolgu','AREA',(taraf*1.6,-5,1.4),(taraf*KX,0,1),70,'#FFFFFF',2); kamera1()
    if len(sys.argv)>4:
        a,b=map(int,sys.argv[4].split('-')); import os; os.makedirs('/tmp/w/loop',exist_ok=True)
        for q in range(a,b): bpy.context.scene.frame_set(1356+q); ciz(f'/tmp/w/loop/s1_{ne}_{q:02d}.png')
    else: ciz(f'/tmp/w/out/s1_{ne}.png')
