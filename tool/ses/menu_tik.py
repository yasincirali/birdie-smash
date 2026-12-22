"""Menü dokunuş sesleri (2026-12-22, yasin: "güzel tok bir tıklama sesi ... ses mühendisi biri gibi üret").

Kullanım (depo kökünden; numpy, scipy, ffmpeg):
  python3 tool/ses/menu_tik.py D                 # Resources/ses/ui_*.wav dosyalarını D ailesiyle yeniden yazar (A, B, C, K, T, D)
  python3 tool/ses/menu_tik.py D /tmp/deneme     # başka klasöre yazar

Aileler: A ahşap gövde + sert kauçuk tokmak · B sönümlü mekanik tuş (kızak, dibe vuruş, yayla geri dönüş) · C mantar + tel (ilk temas
oyunun kendi raket kaydından, vurus_drop_1.ogg)
· yasin A'yı seçti ve Birdie'ye özelleştirilmesini istedi: K mantarlı ahşap · D dengeli · T telli. Dışarıdan ses alınmadı.
Yöntem: bir vurucu (kütle) doğrusal olmayan temasla (Hertz K·d^1,5, Hunt-Crossley sönümü) küçük bir gövdeye çarpar; gövde kiplerinin
ivmesi (yayılan basınç) toplanır. Temas süresi, parlaklık ve varyant farkı çarpışmadan çıkar, zarf elle çizilmez.
Türler: bas (birincil), pop (düğme/kart), sekme (sekme + çip), geri, kilit; her biri 3-6 varyant (Sfx.UiSes aynı örneği art arda çalmaz).
Düzey: 50 ms A ağırlıklı RMS, telefon hoparlörü süzgecinden (280 Hz üstü) sonra, HEDEF tablosu. Menü müziği aynı ölçüyle -33 (ortanca),
-29 (%90); eski sentez sesler -36 ile -43 arasındaydı.
"""
import os, subprocess, sys, wave
import numpy as np, scipy.signal as sg
SR=44100
def oku(p):
    r=subprocess.run(['ffmpeg','-v','error','-i',p,'-f','f32le','-ac','1','-ar',str(SR),'-'],capture_output=True).stdout
    return np.frombuffer(r,dtype='<f4').astype(float)
def aw(f):
    f=np.maximum(f,1e-3);a=12194**2*f**4/((f**2+20.6**2)*np.sqrt((f**2+107.7**2)*(f**2+737.9**2))*(f**2+12194**2));return a*1.2589
def tel(x): # kucuk telefon hoparloru yaklasimi: 4. derece 280 Hz ustu geciren, 15k alti
    return sg.sosfilt(sg.butter(4,280,'hp',fs=SR,output='sos'),x)
def spek(x,n=16384):
    X=np.abs(np.fft.rfft(x,max(n,len(x))))**2;f=np.fft.rfftfreq(max(n,len(x)),1/SR);return f,X
def awx(x):
    n=max(16384,2*len(x));X=np.fft.rfft(x,n);f=np.fft.rfftfreq(n,1/SR);return np.fft.irfft(X*aw(f),n)[:len(x)+2000]
def sesl(x,ms=50): # en yuksek 50 ms A-agirlikli RMS, dBFS
    y=awx(np.concatenate([np.zeros(500),x]));w=int(SR*ms/1000);e=np.convolve(y**2,np.ones(w)/w);return 10*np.log10(e.max()+1e-12)
def t20(x,db=20):
    e=np.cumsum(x[::-1]**2)[::-1];e=10*np.log10(e/e[0]+1e-15);return 1000*np.argmax(e<-db)/SR
def olc(ad,x):
    f,X=spek(x);T=X.sum();b=lambda a,c:100*X[(f>=a)&(f<c)].sum()/T
    cen=(f*X).sum()/T;pk=np.abs(x).max()
    print(f"{ad:16s} sure {1000*len(x)/SR:5.0f}ms tepe {20*np.log10(pk+1e-9):6.1f}dB @{1000*np.abs(x).argmax()/SR:5.1f}ms  A50 {sesl(x):6.1f} tel {sesl(tel(x)):6.1f} | <200 {b(0,200):4.0f}% 200-900 {b(200,900):4.0f}% .9-3k {b(900,3000):4.0f}% >3k {b(3000,22050):4.0f}% merkez {cen:5.0f} | T20 {t20(x):5.0f} T40 {t20(x,40):5.0f} DC {x.mean():+.1e} bas {x[0]:+.4f} son {x[-1]:+.4f}")
OS=4;FS=SR*OS
def carp(kip,M,K,v0,rng,sure=.16,lam=.35,surt=0.,surtbant=(900,3200),itme=0.):
    f,Q,phi,rad,kut=[np.array(c,float) for c in zip(*kip)]
    phi=phi*(1+.12*rng.standard_normal(len(f)));f=f*(1+.004*rng.standard_normal(len(f)))
    w=2*np.pi*f;c=w/Q;n=int(sure*FS);dt=1/FS;q=np.zeros_like(f);v=np.zeros_like(f);xs=0.;vs=v0
    F=np.zeros(n);p=np.zeros(n)
    for i in range(n):
        u=phi@q;d=xs-u
        if d>0:
            dv=vs-phi@v;Fi=max(0.,K*d**1.5*(1+lam*dv/max(v0,1e-6)))
        else: Fi=0.
        a=(phi*Fi/kut)-c*v-w*w*q
        v=v+a*dt;q=q+v*dt;vs+=(-Fi/M+itme)*dt;xs+=vs*dt
        F[i]=Fi;p[i]=rad@a
        if Fi==0 and i>FS*.02 and np.abs(p[i-200:i]).max()<1e-7*np.abs(p).max(): break
    # yuzey puruzu: temas kuvvetiyle kiplenen dar bant gurultu (parmak/lastik surtunmesi)
    if surt:
        g=rng.standard_normal(n);g=sg.sosfilt(sg.butter(2,surtbant,'bp',fs=FS,output='sos'),g)
        p=p+surt*np.abs(p).max()*g/np.abs(g).max()*(F/F.max())**.6
    y=sg.resample_poly(p,1,OS);tem=1000*np.count_nonzero(F)/FS
    return y,tem
def bin_(*par):  # (t_ms, kazanc, x)
    n=max(int(t*SR/1000)+len(x) for t,_,x in par);o=np.zeros(n)
    for t,k,x in par:
        i=int(t*SR/1000);o[i:i+len(x)]+=k*x
    return o
def nrm(x): return x/np.abs(x).max()
def olcek(kip,kf=1,kq=1,tiz=1): return [(f*kf,Q*kq,ph,r*(tiz if f>1200 else 1),m) for f,Q,ph,r,m in kip]
# tur: perde carpani, vurucu kutle carpani, sertlik carpani, hiz, sonum(Q) carpani, tiz
TUR={'bas':(1,1,1,1,1,1),'pop':(1.07,.85,1.05,.9,.92,.95),'sekme':(1.26,.5,1.35,.8,.78,.9),'geri':(.84,1.15,.62,.85,.9,.6),'kilit':(.76,1.3,.45,.7,.42,.35)}
# --- A: masif ahsap kutu, sert kaucuk tokmak. Kip: (Hz, Q, vurma noktasi, yayim, kutle kg)
AHSAP=[(276,6,.75,.8,.030),(412,14,1,1,.022),(634,16,.9,.85,.018),(967,18,.8,.6,.015),(1420,18,.65,.42,.012),(2140,18,.55,.28,.010),(3060,16,.4,.16,.008)]
def A(tur,rng):
    p,m,k,v,q,t=TUR[tur];kip=olcek(AHSAP,p,q,t)
    x,tem=carp(kip,.0040*m,6e6*k*rng.uniform(.88,1.14),.55*v*rng.uniform(.95,1.05),rng,surt=.10*t,surtbant=(700,2600))
    return x,tem
# --- B: sonumlu mekanik tus: kizak temasi, dibe vurus, yayla geri donus
KASA=[(218,5,.8,.8,.05),(347,8,1,1,.032),(529,9,.9,.85,.024),(818,9,.75,.55,.018),(1240,8,.5,.32,.013)]
KAPAK=[(1730,11,1,.5,.0016),(2640,12,.8,.35,.0013),(3920,12,.6,.2,.001)]
def B(tur,rng):
    p,m,k,v,q,t=TUR[tur]
    diz,_=carp(olcek(KAPAK,p,1,1),.0006,6e6,.15,rng,sure=.03,surt=.25,surtbant=(1500,5000))
    dib,tem=carp(olcek(KASA,p,q,t),.0032*m,3.2e6*k*rng.uniform(.88,1.14),.6*v*rng.uniform(.95,1.05),rng,sure=.12,surt=.08,surtbant=(800,3000))
    kap,_=carp(olcek(KAPAK,p,1,1),.0011*m,3.5e6*k,.35,rng,sure=.03)
    don,_=carp(olcek(KASA,p*1.34,q*.8,t),.0012,3.0e6,.35,rng,sure=.07,surt=.2,surtbant=(1200,4200))
    g=0 if tur=='kilit' else (.17 if tur!='sekme' else .13)
    d=rng.uniform(58,66)*(.86 if tur=='sekme' else 1)
    return bin_((0,.10*t,nrm(diz)),(2.6,1,nrm(dib)),(2.7,.26*t,nrm(kap)),(d,g,nrm(don))),tem
# --- C: mantar + tel: oyunun kendi raket kaydindan ilk temas, altinda mantar/sap govdesi
MANTAR=[(305,4,.6,.55,.03),(498,7,1,.95,.016),(742,7,1,1,.012),(1105,6,.9,.7,.009),(1640,6,.7,.42,.007),(2450,6,.5,.25,.005)]
KAYIT=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../unity/BirdieSmash/Assets/Resources/ses/')
def temas_kaydi(ad,hiz,rng,ms=26,lp=4200):
    x=oku(KAYIT+ad);e=np.abs(x);i0=np.argmax(e>.18*e[:int(.06*SR)].max());i0=max(0,i0-int(.0006*SR))
    s=x[i0:i0+int(ms*2*SR/1000)];n=int(len(s)/hiz);s=np.interp(np.arange(n)*hiz,np.arange(len(s)),s)[:int(ms*SR/1000)]
    s=sg.sosfilt(sg.butter(2,lp,'lp',fs=SR,output='sos'),s);s=sg.sosfilt(sg.butter(2,260,'hp',fs=SR,output='sos'),s)
    t=np.arange(len(s))/SR;s=s*np.minimum(1,t/.0003)*np.exp(-t/.0085);return s*np.hanning(2*len(s))[len(s):]**.3
def C(tur,rng):
    p,m,k,v,q,t=TUR[tur]
    g,tem=carp(olcek(MANTAR,p,max(q,.6),t),.0045*m,1.0e6*k*rng.uniform(.88,1.14),.5*v*rng.uniform(.95,1.05),rng,sure=.1,lam=.7,surt=.06,surtbant=(600,2200))
    s=temas_kaydi('vurus_drop_1.ogg',.62*p**.5*rng.uniform(.97,1.03),rng)
    return bin_((0,1,nrm(g)),(.2,.55*t,nrm(s))),tem
# --- Birdie'ye özel ahşap (yasin 2026-12-22 23:23: "ahşap sesini kendimize göre özelleştirelim mi"): A'nın gövdesi, üstünde topun mantarı
# (sönümü yüksek kısa gövde) ve raketin teli (oyunun kendi raket kaydının ilk teması, kısa kesilmiş). K mantarlı, T telli, D ikisinin dengesi.
# Büyük düğme burada A'dakinden pes ve ağır; kapalı düğme telsiz.
TURB=dict(TUR,bas=(.93,1.25,.9,1,1,1),pop=(1.05,.85,1.05,.9,.88,.95),sekme=(1.3,.5,1.35,.8,.72,.95),geri=(.82,1.15,.62,.85,.85,.6))
KARISIM={'K':dict(mantar=.95,tel=.10,K=2.6e6,q=.72,surt=.05),'T':dict(mantar=.12,tel=.52,K=7e6,q=.95,surt=.12),'D':dict(mantar=.50,tel=.30,K=4.6e6,q=.85,surt=.08)}
def ozel(h):
    b=KARISIM[h]
    def uret(tur,rng):
        p,m,k,v,q,t=TURB[tur];j=lambda:rng.uniform(.88,1.14);w=.55*v*rng.uniform(.95,1.05)
        g,tem=carp(olcek(AHSAP,p,q*b['q'],t),.0042*m,b['K']*k*j(),w,rng,sure=.13,surt=b['surt']*t,surtbant=(700,2600))
        c,_=carp(olcek(MANTAR,1.12*p,max(q,.6),t),.0040*m,.8e6*k*j(),w,rng,sure=.06,lam=.8)
        s=temas_kaydi('vurus_drop_1.ogg',.86*p**.5*rng.uniform(.98,1.02),rng,ms=30,lp=5200)
        return bin_((0,1,nrm(g)),(0,b['mantar'],nrm(c)),(.15,b['tel']*(0 if tur=='kilit' else t),nrm(s))),tem
    return uret
# --- bitis: DC yok, yumusak bas/son, aile ici sabit yukseklik (telefon hoparloru suzgecinden sonra A50)
HEDEF={'bas':-27.,'pop':-29.,'sekme':-32.,'geri':-30.5,'kilit':-34.}
UZUN={'K':.1,'T':.1,'D':.1,'A':.135,'B':.115,'C':.085}
def bitir(x,aile,tur,rng):
    x=sg.sosfilt(sg.butter(2,110,'hp',fs=SR,output='sos'),x)
    n=int(UZUN[aile]*SR);x=np.concatenate([x,np.zeros(max(0,n-len(x)))])[:n]
    k=int(.022*SR);x[-k:]*=.5*(1+np.cos(np.linspace(0,np.pi,k)));k=int(.00035*SR);x[:k]*=np.linspace(0,1,k)
    x=x/np.abs(x).max();x=np.tanh(1.3*x)/np.tanh(1.3)   # hafif doyum: tepe iner, govde one gelir
    x=x*10**((HEDEF[tur]+rng.uniform(-.35,.35)-sesl(tel(x)))/20);x[0]=x[-1]=0;return x
ADET={'bas':5,'pop':6,'sekme':5,'geri':4,'kilit':3}
AILE={'A':A,'B':B,'C':C,'K':ozel('K'),'T':ozel('T'),'D':ozel('D')}
def yaz(p,x):
    with wave.open(p,'wb') as w: w.setnchannels(1);w.setsampwidth(2);w.setframerate(SR);w.writeframes((np.clip(np.round(x*32767),-32768,32767)).astype('<i2').tobytes())
if __name__=='__main__':
    a=sys.argv[1].upper();d=sys.argv[2] if len(sys.argv)>2 else KAYIT;os.makedirs(d,exist_ok=True)
    for ti,(tur,n) in enumerate(ADET.items()):
        for i in range(n):
            rng=np.random.default_rng([ord(a),ti,i]);x,_=AILE[a](tur,rng);x=bitir(x,a,tur,rng);yaz(os.path.join(d,f'ui_{tur}_{i+1}.wav'),x);olc(f'{a}_{tur}_{i+1}',x)
