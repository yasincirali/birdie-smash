# Konsept 03'ün eğik altın şeritleri: hafif kıvrık kâğıt, paralelkenar; 8 dönüş karesi (gri ton, renk oyunda çarpılır).
import sys; import os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from ortak import *
s=sahne(256,40,2.3); m=mat('k',(.95,.95,.95),.35)
kok=bpy.data.objects.new('kok',None); s.collection.objects.link(kok); vs=[];fs=[];A,B=14,4
for a in range(A+1):
    t=a/A-.5
    for b in range(B+1): u=b/B-.5; vs.append(Vector((u*.52+t*.42, .22*math.cos(t*2.6)-.12, t*1.55)))
for a in range(A):
    for b in range(B): n=B+1; fs.append((a*n+b,a*n+b+1,(a+1)*n+b+1,(a+1)*n+b))
o=ag('k',vs,fs,m,s); o.parent=kok
for k in range(8):
    f=k/8*2*math.pi; kok.rotation_euler=Euler((f,.35*math.sin(f),.5+.45*math.sin(f)),'XYZ'); ciz(s,f'{CIK}/konfeti_{k}.png')
