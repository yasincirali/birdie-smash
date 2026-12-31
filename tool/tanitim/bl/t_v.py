import sys,time; sys.path.insert(0,'/tmp/w/bl'); from fin import *
hv=HAVA['a']; temiz(); ayar(1080,1920,int(sys.argv[1]),False,hv['dunya'],hv['dg']); t=time.time(); zemin2(hv,LIGR[2]); salon2(hv,LIGR[2],'a',True); file2(); print('kur',time.time()-t)
KX_=.61
oyuncuisik(hv,'a'); bpy.context.scene.cycles.transparent_max_bounces=24
for ad,t_ in (('atlet',-1),('kadin',1)): tip,kw=KISI[ad]; kisi(tip,'gard',4,yon=t_*126,yer=(t_*KX_,0,0),olcek=1.42,**kw)
k=kam((0,-5.2,.45),(0,0,1.25),50); k.data.sensor_fit='VERTICAL'; k.data.sensor_height=36; k.data.lens=36/(2*math.tan(math.radians(42)/2)); k.data.dof.use_dof=True; k.data.dof.focus_distance=5.2; k.data.dof.aperture_fstop=1.8
s=bpy.context.scene; s.render.use_persistent_data=True
for i in range(2): t=time.time(); s.frame_set(4); ciz(f'/tmp/w/out/tv_{sys.argv[1]}_{i}.png'); print('KARE',time.time()-t)
