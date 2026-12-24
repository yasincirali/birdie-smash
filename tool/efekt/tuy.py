# Raketten kopan kaz tüyü parçası: eğri sap (rachis), iki yanda tel tel kanat (barb), uçta yer yer ayrılmış; 8 dönüş karesi. v0: tüy ucu, v1: kısa ve kıvrık hav.
import sys; import os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from ortak import *
v=int(sys.argv[sys.argv.index('--')+1]) if '--' in sys.argv else 0
s=sahne(256,40,2.3); rnd=random.Random(5+v); beyaz=mat('t',(.93,.93,.90),.7,.25); sap=mat('s',(.86,.80,.66),.45)
kok=bpy.data.objects.new('kok',None); s.collection.objects.link(kok)
boy,gen,kiv=(1.75,.36,.55) if v==0 else (1.15,.46,1.25)
def ort(t):  # sap eğrisi
    a=kiv*(t-.35); return Vector((.16*math.sin(a*1.4)*boy, .28*boy*(t-.5)**2*kiv*1.6, boy*(t-.5)))
nb=90 if v==0 else 46
for yan in (-1,1):
    i=0
    while i<nb:
        # tutam: 5-9 barb yapışık, arada yarık
        k=rnd.choice([9,16,22,14]) if v==0 else rnd.choice([5,9,12]); t0=.10+.9*i/nb; t1=.10+.9*min(nb,i+k)/nb-(.004 if v==0 else .007); vs=[]; fs=[]; ek=rnd.uniform(.90,1.04); kay=rnd.uniform(.10,.17); eg=rnd.uniform(-.05,.05)
        U,W=max(2,k),5
        for a in range(U+1):
            t=t0+(t1-t0)*a/U; prof=math.sin(math.pi*min(1,(t*.92+.04))**.62)**.75; w=gen*(1 if yan<0 else .72)*prof*ek
            for b in range(W+1):
                u=b/W; p=ort(min(1,t)); q=p+Vector((yan*w*u, .10*u*u*(1+eg*6)+eg*u, kay*boy*u*(.55+.45*u)+.012*math.sin(a*2.1)*u)); vs.append(q)
        for a in range(U):
            for b in range(W): n=W+1; fs.append((a*n+b,a*n+b+1,(a+1)*n+b+1,(a+1)*n+b))
        o=ag('k',vs,fs,beyaz,s); o.parent=kok; i+=k
# sap
vs=[];fs=[];N=24
for a in range(N+1):
    t=a/N*.97; p=ort(t); r=.020*(1-t*.8)
    for b in range(6): an=b*math.pi/3; vs.append(p+Vector((math.cos(an)*r,math.sin(an)*r-.012,0)))
for a in range(N):
    for b in range(6): fs.append((a*6+b,a*6+(b+1)%6,(a+1)*6+(b+1)%6,(a+1)*6+b))
o=ag('sap',vs,fs,sap,s); o.parent=kok
for k in range(8):
    f=k/8*2*math.pi; kok.rotation_euler=Euler((.55*math.sin(f), .35*math.sin(f+.8)+(.25 if v else 0), f+.35),'XYZ'); ciz(s,f'{CIK}/tuy{v}_{k}.png')
