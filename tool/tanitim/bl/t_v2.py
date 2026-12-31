import sys,time; sys.path.insert(0,'/tmp/w/bl'); from fin import *
hv=HAVA['a']; temiz(); ayar(540,960,16,False,hv['dunya'],hv['dg']); zemin2(hv,LIGR[2]); salon2(hv,LIGR[2],'a',True); 
oyuncuisik(hv,'a'); s=bpy.context.scene; s.cycles.transparent_max_bounces=16; s.cycles.max_bounces=4; s.cycles.use_adaptive_sampling=True; s.cycles.adaptive_threshold=.05
k=kam((0,-5.2,.45),(0,0,1.25),50); k.data.sensor_fit='VERTICAL'; k.data.sensor_height=36; k.data.lens=36/(2*math.tan(math.radians(42)/2)); k.data.dof.use_dof=True; k.data.dof.focus_distance=5.2; k.data.dof.aperture_fstop=1.8
s.render.use_persistent_data=True
for i in range(2): t=time.time(); ciz(f'/tmp/w/out/bg_{i}.png'); print('BG',time.time()-t,flush=True); k.location.x+=.02
