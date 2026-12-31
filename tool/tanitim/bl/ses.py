# Film sesi: müzik kesiti + oyunun kendi vuruş kayıtları + sentez geçişler. python3 ses.py plan.json çıktı.wav
import sys,json,numpy as np,soundfile as sf,subprocess
from scipy.signal import butter,sosfilt,resample_poly
SR=48000; rng=np.random.default_rng(5); K='/home/claude/birdie-smash/unity/BirdieSmash/Assets/Resources/ses/'
def f(tip,fr,x,n=2): return sosfilt(butter(n,fr,tip,fs=SR,output='sos'),x,axis=0)
def oku(p):
    r=subprocess.run(['ffmpeg','-v','error','-i',p,'-f','f32le','-ac','1','-ar',str(SR),'-'],capture_output=True).stdout; return np.frombuffer(r,np.float32).astype(float)
def env(n,a,d): t=np.arange(n)/SR; return np.minimum(1,t/a)*np.exp(-np.maximum(0,t-a)/d)
def hisir(sure,tepe=.6,lo=300,hi=5200):   # geçiş hışırtısı: süpürülen bant geçiren gürültü
    n=int(sure*SR); x=rng.standard_normal(n); t=np.linspace(0,1,n); e=np.where(t<tepe,(t/tepe)**2.4,((1-t)/(1-tepe))**1.6); out=np.zeros(n); B=512
    for i in range(0,n,B):
        u=e[i]; c=lo*(hi/lo)**u; out[i:i+B]=0
    ph=np.cumsum(2*np.pi*(lo*(hi/lo)**e)/SR); y=f('high',200,x); y=y*e; return f('low',7000,y*np.sin(ph)*.7+y*.5)*.5
def darbe(sure=1.1,f0=95,f1=38):   # alçak vuruş
    n=int(sure*SR); t=np.arange(n)/SR; fr=f1+(f0-f1)*np.exp(-t/.05); y=np.sin(2*np.pi*np.cumsum(fr)/SR)*np.exp(-t/.28); y+=f('low',1800,rng.standard_normal(n))*np.exp(-t/.018)*.8; return np.tanh(y*1.6)*.8
def yukselis(sure): n=int(sure*SR); t=np.linspace(0,1,n); x=rng.standard_normal(n); ph=np.cumsum(2*np.pi*(180*(8**t))/SR); return (f('high',900,x)*.35+np.sin(ph)*.12)*t**2.2
def kalp(): 
    n=int(.5*SR); t=np.arange(n)/SR; y=np.sin(2*np.pi*(48+25*np.exp(-t/.03))*t)*np.exp(-t/.07); z=np.zeros(n); d=int(.17*SR); z[d:]=y[:-d]*.7; return y+z
def tribun(sure,atak=.12,son=.8):   # salon uğultusu: üst üste binen bant gürültüleri, yavaş dalgalanma
    n=int(sure*SR); o=np.zeros(n); t=np.arange(n)/SR
    for c,g in ((420,1),(700,.9),(1100,.7),(1700,.4),(2600,.18)):
        m=1+.35*np.sin(2*np.pi*rng.uniform(2,6)*t+rng.uniform(0,6))*np.sin(2*np.pi*rng.uniform(.5,1.5)*t); o+=f('bandpass',(c*.8,c*1.25),rng.standard_normal(n))*g*m
    return o*np.minimum(1,t/atak)*np.minimum(1,np.maximum(0,(sure-t)/son))*.8
def vurus(tur,guc=1,perde=1):
    x=oku(K+'vurus_%s.ogg'%tur); x=x/np.abs(x).max()
    if perde!=1: i=np.arange(0,len(x)-1,perde); x=np.interp(i,np.arange(len(x)),x)
    return x*guc
def yankisi(x,sure=1.0,g=.25):
    n=int(sure*SR); ir=rng.standard_normal((n,2))*np.exp(-np.arange(n)/SR/.3)[:,None]; ir=f('low',5000,ir); ir/=np.sqrt((ir**2).sum(0)); N=len(x)+n; X=np.fft.rfft(x,N); return np.stack([np.fft.irfft(X*np.fft.rfft(ir[:,c],N),N) for c in (0,1)],1)*g
P=json.load(open(sys.argv[1])); T=P['sure']; N=int(T*SR); muz=np.zeros((N,2)); efk=np.zeros((N,2)); OL=4*60/130
m,sr=sf.read('/mnt/project-files/birdie/ses/muzik/menu_muzik_kayipsiz.wav'); m=resample_poly(m,160,147,axis=0)
for q in P['muzik']:   # {t, olcu, say, g, filtre}
    a=int(round(q['olcu']*OL*SR)); n=int(round(q['say']*OL*SR)); x=m[a:a+n].copy()
    if len(x)<n: x=np.concatenate([x,m[:n-len(x)]])
    if q.get('alcak'): x=f('low',q['alcak'],x)
    k=int(.006*SR); x[:k]*=np.linspace(0,1,k)[:,None]; r=int(q.get('son',.006)*SR); x[-r:]*=np.linspace(1,0,r)[:,None]; b=int(round(q['t']*SR)); L=min(len(x),N-b); muz[b:b+L]+=x[:L]*q.get('g',1)
for e in P['efekt']:   # {t, ad, g, pan, yanki}
    ad=e['ad']; g=e.get('g',1); x=dict(hisir=lambda:hisir(e.get('sure',.4),e.get('tepe',.6)),darbe=lambda:darbe(e.get('sure',1.1)),yukselis=lambda:yukselis(e.get('sure',1.8)),kalp=kalp,tribun=lambda:tribun(e.get('sure',2),e.get('atak',.12))).get(ad,lambda:vurus(ad,1,e.get('perde',1)))()
    t=e['t']-(e.get('sure',.4)*e.get('tepe',.6) if ad=='hisir' else e.get('sure',1.8) if ad=='yukselis' else 0); b=int(t*SR); 
    if b<0: x=x[-b:]; b=0
    pan=e.get('pan',0); st=np.stack([x*np.sqrt((1-pan)/2),x*np.sqrt((1+pan)/2)],1)*1.41
    if e.get('yanki'): y=yankisi(x,1.2,e['yanki']); y[:len(st)]+=st; st=y
    L=min(len(st),N-b); 
    if L>0: efk[b:b+L]+=st[:L]*g
# müzik, güçlü efektlerin altında kısa çekilir
kay=np.abs(efk).max(1); w=int(.02*SR); kay=np.convolve(kay,np.ones(w)/w,'same'); duck=1-np.clip(kay*.55,0,.45); duck=np.minimum.accumulate(duck) if False else f('low',12,duck); muz*=duck[:,None]
y=muz*P.get('gm',2.2)+efk*P.get('ge',.5); y=np.tanh(y*1.05)/1.05; sf.write('/tmp/w/ham.wav',y,SR,subtype='FLOAT')
r=subprocess.run(['ffmpeg','-v','info','-i','/tmp/w/ham.wav','-af','loudnorm=I=-14:TP=-1.2:LRA=9:print_format=json','-f','null','-'],capture_output=True,text=True).stderr; j=json.loads(r[r.rindex('{'):]); print({k:j[k] for k in('input_i','input_tp','input_lra')})
subprocess.run(['ffmpeg','-v','error','-y','-i','/tmp/w/ham.wav','-af',f"loudnorm=I=-14:TP=-1.2:LRA=9:measured_I={j['input_i']}:measured_TP={j['input_tp']}:measured_LRA={j['input_lra']}:measured_thresh={j['input_thresh']}:linear=true",'-ar','48000',sys.argv[2]])
