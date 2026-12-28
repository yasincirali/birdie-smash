# parça paketi: arka+figür → taban mp4 + figür maskesi; öndeki top → çarpılmış renk + maske; yer json
import sys,os,glob,json,subprocess,shutil,numpy as np; from PIL import Image
S,A,N=sys.argv[1],int(sys.argv[2]),sys.argv[3]; D='/tmp/w/kf/'+S; R='-colorspace bt709 -color_primaries bt709 -color_trc bt709'.split(); V='/tmp/w/v/'+N
def ff(ad,gri,crf):
    c=['ffmpeg','-loglevel','error','-y','-f','rawvideo','-pix_fmt','gray' if gri else 'rgb24','-s','1080x1920','-r','60','-i','-']
    c+=(['-vf','format=yuv420p','-c:v','libx264','-preset','slow','-crf',str(crf)] if gri else ['-vf','scale=out_color_matrix=bt709:out_range=tv,format=yuv444p','-c:v','libx264','-preset','slow','-crf',str(crf)]+R)
    return subprocess.Popen(c+[ad],stdin=subprocess.PIPE)
f=sorted(glob.glob(D+'/*_o.png')); T=os.path.exists(f[0].replace('_o','_t')); p=[ff(V+'.mp4',0,8),ff(V+'_m.mp4',1,14)]+([ff(V+'_t.mp4',0,8),ff(V+'_n.mp4',1,10)] if T else [])
for o in f:
    F=Image.open(o).convert('RGBA'); B=Image.open(o.replace('_o','_a')).convert('RGB').resize(F.size,Image.LANCZOS).convert('RGBA'); B.alpha_composite(F); p[0].stdin.write(B.convert('RGB').tobytes()); p[1].stdin.write(F.split()[3].tobytes())
    if T: x=np.asarray(Image.open(o.replace('_o','_t')).convert('RGBA')).astype(np.float32); p[2].stdin.write((x[...,:3]*x[...,3:]/255+.5).astype(np.uint8).tobytes()); p[3].stdin.write(x[...,3].astype(np.uint8).tobytes())
for q in p: q.stdin.close(); q.wait()
for j in glob.glob('/tmp/w/kf/yer_%s_*.json'%S): shutil.copy(j,V+'_yer.json')
