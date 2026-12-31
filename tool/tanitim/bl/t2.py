import sys; sys.path.insert(0,'/tmp/w/bl'); from fig import *
import itertools
L=[('oyuncak','idle',4,'#4FA9E8',35),('oyuncak','karsila',1366,'#4FA9E8',35),('oyuncak','serve',292,'#4FA9E8',35),('oyuncak','net',1030,'#4FA9E8',35),('oyuncak','smash',84,'#4FA9E8',35),('oyuncak','serve_bh',428,'#4FA9E8',35),
('oyuncak_kadin','idle',4,'#B65CE0',-35),('hamambocegi','idle',4,'#4FA9E8',35),('robot','idle',4,'#B65CE0',-35),('kedi','idle',4,'#FF8A3D',-20),('panda','idle',4,'#2EB872',-20),('oyuncak_guclu','karsila',1366,'#E8505B',-35)]
b=int(sys.argv[1])
for i,(t,n,k,f,y) in list(enumerate(L))[b::2]:
    sc=temiz(); figur(t,k,forma=f,yon=180+y); ayar(420,560,24,True,'#8FB4FF',.7); isik('a','AREA',(-3,-4,4),(0,0,.8),260,'#FFF3E0',2.5); isik('b','AREA',(3,2,3),(0,0,1),260,'#7DBEFF',2); kam((0,-6,1.15),(0,0,.62),110)
    ciz(f'/tmp/w/out/p_{i:02d}.png')
