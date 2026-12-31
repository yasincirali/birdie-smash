import sys; sys.path.insert(0,'/tmp/w/bl'); from fig import *
L={'atlet_a':('oyuncak',292,'#4FA9E8',24,None,(1000,1000),(0,-5,.95),(0.0,0,.62),92),'kadin_a':('oyuncak_kadin',1368,'#C062E6',-30,'#C8502E',(1000,1000),(0,-5,.95),(0,0,.58),92)}
L['atlet_b']=('oyuncak',1366,'#4FA9E8',30,None,(1100,1100),(0,-5,1.0),(-.04,0,.74),118);L['kadin_b']=('oyuncak_kadin',1366,'#C062E6',-30,'#C8502E',(1100,1100),(0,-5,1.0),(-.04,0,.70),118)
for t,m,y in (('atlet','oyuncak',22),('kadin','oyuncak_kadin',-22),('robot','robot',-18),('kedi','kedi',14),('panda','panda',-14),('hamam','hamambocegi',12),('tavsan','tavsan',-12)):
    L['yuz_'+t]=(m,4,'#4FA9E8' if t in('atlet','hamam') else '#C062E6',y,'#C8502E' if t=='kadin' else None,(420,420),(0,-4,.98),(0,0,.86 if t in('atlet','kadin') else .84),150 if t in ('atlet','kadin') else 118)
for a in sys.argv[1].split(','):
    m,k,f,y,sac,(w,h),c,hd,ln=L[a]; temiz(); figur(m,k,forma=f,yon=180+y,sac=sac); ayar(w,h,56,True,'#6F92E8',.6)
    if a.startswith('yuz'): [bpy.data.objects.remove(o,do_unlink=True) for o in list(bpy.data.objects) if o.name.startswith('raket')]
    isik('a','AREA',(-2.5,-4,3.6),(0,0,.8),210,'#FFF3E0',2); isik('b','AREA',(3,1.6,2),(0,0,.8),200,'#C79BFF' if y<0 else '#7DBEFF',1.5); isik('c','AREA',(-3,1.6,2),(0,0,.8),160,'#C9EE4B' if y>0 else '#7DBEFF',1.2); kam(c,hd,ln); ciz(f'/tmp/w/out/{a}.png')
