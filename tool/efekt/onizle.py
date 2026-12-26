# Dörtgenleri (EfektOnizle.cs çıktısı) atlasla efektsiz karelerin üstüne çizer. python3 onizle.py atlas.png kose.txt p.mp4 m.mp4 cikti_klasoru
import sys, subprocess, numpy as np, os
from PIL import Image
def video(y):
    w,h=map(int,subprocess.check_output(['ffprobe','-v','error','-select_streams','v','-show_entries','stream=width,height','-of','csv=p=0',y]).decode().strip().split(',')[:2])
    r=subprocess.run(['ffmpeg','-v','error','-i',y,'-f','rawvideo','-pix_fmt','rgb24','-'],stdout=subprocess.PIPE).stdout; return np.frombuffer(r,np.uint8).reshape(-1,h,w,3)
def kareler(y):
    o=[];s=open(y).read().split('\n');i=0
    while i<len(s):
        if s[i].startswith('kare'):
            q=int(s[i].split()[2]); o.append(np.array([list(map(float,l.split())) for l in s[i+1:i+1+4*q]],np.float32).reshape(q,4,11) if q else np.zeros((0,4,11),np.float32)); i+=4*q
        i+=1
    return o
def mipler(a):
    m=[a]
    while m[-1].shape[0]>32: x=m[-1]; n=x.shape[0]//2; m.append(x.reshape(n,2,n,2,4).mean((1,3)))
    return m
def ornek(M,u,v,lod):
    l=int(np.clip(round(lod),0,len(M)-1)); T=M[l]; n=T.shape[0]; x=np.clip(u*n-.5,0,n-1.001); y=np.clip((1-v)*n-.5,0,n-1.001); x0=x.astype(int); y0=y.astype(int); fx=(x-x0)[...,None]; fy=(y-y0)[...,None]
    return (T[y0,x0]*(1-fx)+T[y0,x0+1]*fx)*(1-fy)+(T[y0+1,x0]*(1-fx)+T[y0+1,x0+1]*fx)*fy
def ciz(im,mask,Q,M):
    H,W=im.shape[:2]; im=im.astype(np.float32)/255
    for q in Q[np.argsort(-Q[:,:,2].mean(1))]:
        sx=(q[:,0]*.5+.5)*W; sy=(.5-q[:,1]*.5)*H; w=q[:,2]
        if (w<.1).any(): continue
        # köşe sırası (-,-),(+,-),(+,+),(-,+): perspektif eşlemesi 3 üçgensiz, homografi ile
        A=[];src=[(0,0),(1,0),(1,1),(0,1)]
        for (a,b),X,Y in zip(src,sx,sy): A+= [[a,b,1,0,0,0,-a*X,-b*X],[0,0,0,a,b,1,-a*Y,-b*Y]]
        try: h=np.linalg.solve(np.array(A),np.array([v for p in zip(sx,sy) for v in p])); Hi=np.linalg.inv(np.append(h,1).reshape(3,3))
        except np.linalg.LinAlgError: continue
        x0,x1=int(max(0,sx.min())),int(min(W,sx.max()+2)); y0,y1=int(max(0,sy.min())),int(min(H,sy.max()+2))
        if x0>=x1 or y0>=y1: continue
        X,Y=np.meshgrid(np.arange(x0,x1)+.5,np.arange(y0,y1)+.5); d=Hi[2,0]*X+Hi[2,1]*Y+Hi[2,2]; a=(Hi[0,0]*X+Hi[0,1]*Y+Hi[0,2])/d; b=(Hi[1,0]*X+Hi[1,1]*Y+Hi[1,2])/d; ic=(a>=0)&(a<1)&(b>=0)&(b<1)
        u=q[0,7]+(q[1,7]-q[0,7])*a; v=q[0,8]+(q[3,8]-q[0,8])*b; px=max(np.hypot(sx[1]-sx[0],sy[1]-sy[0]),1); py=max(np.hypot(sx[3]-sx[0],sy[3]-sy[0]),1); lod=np.log2(max(1,max(abs(q[1,7]-q[0,7])*1024/px,abs(q[3,8]-q[0,8])*1024/py)))
        t=ornek(M,u,v,lod); al=t[...,3]*(q[0,6]*(1-b)+q[3,6]*b)*ic
        if q[0,9]>0: al=al*np.clip((t[...,1]-q[0,9]*1.15+.15)/.15,0,1)
        if q[0,10]>0: al=al*(1-mask[y0:y1,x0:x1])
        bol=im[y0:y1,x0:x1]; im[y0:y1,x0:x1]=bol*(1-al[...,None])+t[...,:1]*q[0,3:6]*al[...,None]
    return (im*255+.5).clip(0,255).astype(np.uint8)
if __name__=='__main__':
    at,ko,pv,mv,ck=sys.argv[1:6]; os.makedirs(ck,exist_ok=True); M=mipler(np.asarray(Image.open(at)).astype(np.float32)/255); K=kareler(ko); P=video(pv); m=video(mv)[...,0].astype(np.float32)/255
    from concurrent.futures import ThreadPoolExecutor
    def bir(i): Image.fromarray(ciz(P[i],m[i],K[i],M)).save(f'{ck}/{i:03d}.jpg',quality=93)
    with ThreadPoolExecutor(3) as e: list(e.map(bir,range(min(len(K),len(P)))))
