"""Menü dokunuş sesleri, ikinci tur: gerçek kayıtlardan (2026-12-22, yasin: "buton sesine de bi odaklanalım").

Kullanım (depo kökünden; numpy, scipy, ffmpeg): python3 tool/ses/menu_kayit.py KUTU|BLOK [klasör]
  Klasör verilmezse Resources/ses/ui_*.wav dosyalarını yeniden yazar.

Kaynak (tool/ses/kaynak/, ilk 0,6 sn, mono): Versilian Community Sample Library, Versilian Studios LLC, CC0 1.0
(github.com/sgossner/VCSL, c1ea7bcc): Cajon (ahşap kutuya el), Woodblock, Marimba. Raket teması oyunun kendi kaydı (vurus_drop_1.ogg).
Zincir: kayıt → perde (yeniden örnekleme) → süzgeç → kuyruk kısaltma → katman → hafif doyum (sıkıştırma) → 4-11 ms'lik kısa oda → düzey.

KUTU: gövde cajon kenarı, üstünde tahta blok teması. BLOK: gövde kalınlaştırılmış tahta blok, üstünde raket teması, altta cajon.
Türler: pop (düğme/kart) · sekme (sekme, çip) · geri · bas (Maça başla) · kaydir (kuşan: yerine oturma) · al (satın alma) ·
ac / kapa (anahtar) · kilit (kapalı düğme) · odul (ödül al, marimba).
"""
import os,sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from menu_tik import SR,np,sg,oku,olc,sesl,tel,yaz,KAYIT,nrm
KAY=os.path.join(os.path.dirname(os.path.abspath(__file__)),'kaynak/')
_o={}
def kay(ad):
    if ad not in _o:
        x=oku(KAY+ad+'.wav') if ad!='raket' else oku(KAYIT+'vurus_drop_1.ogg')
        e=np.abs(x);es=.45 if ad in BLK else .3 if ad in CAJ else .12   # gövde kaydı yavaş yükseliyorsa vuruşun başından kes, temas tek anda gelsin
        _o[ad]=x[max(0,np.argmax(e>es*e[:int(.06*SR)].max())-int(.0004*SR)):]
    return _o[ad]
def suz(x,tip,f,n=2): return sg.sosfilt(sg.butter(n,f,tip,fs=SR,output='sos'),x)
def parca(ad,hiz,ms,tau,hp=190,lp=5000,vurgu=.8):
    """ad kaydını hiz katı perdeyle al; ms uzunluk, tau ek sönüm (ms)."""
    s=kay(ad);n=int(min(len(s)/hiz-2,ms*SR/1000));x=np.interp(np.arange(n)*hiz,np.arange(len(s)),s)
    x=suz(suz(x,'hp',hp,3),'lp',min(lp,18000));t=np.arange(n)/SR;x=x*np.exp(-t*1000/tau)*np.minimum(1,t/.0003)*(1+vurgu*np.exp(-t/.003))
    k=int(.35*n);x[-k:]*=.5*(1+np.cos(np.linspace(0,np.pi,k)));return nrm(x)
def karis(*p):
    n=max(int(t*SR/1000)+len(x) for t,_,x in p);o=np.zeros(n)
    for t,g,x in p: i=int(t*SR/1000);o[i:i+len(x)]+=g*x
    return o
CAJ=['Cajon_hit1_mp_rr1','Cajon_hit1_f_rr1','Cajon_hit1_mp_rr2','Cajon_hit1_f_rr2']
BLK=['wood_click_f_rr1','wood_click_mp','wood_click_f_rr2','wood_click_pp_rr3']
INCE=['wood_click_pp_rr1','wood_click_pp_rr2','wood_click_pp_rr3','wood_click_mp']
def kutu(i,p,rng,tau=17,parlak=1.,ek=0.,lp=4200):
    j=rng.uniform(.985,1.015);k=[(0,1,parca(CAJ[i%4],p*j,90,tau,hp=200,lp=lp)),(0,.30*parlak,parca(INCE[i%4],1.15*p**.5*j,26,7,hp=500,lp=6500))]
    if ek: k.append((0,ek,parca('Cajon_hit2_mp_rr1',1.75*p*j,90,20,hp=185,lp=1400)))
    return karis(*k)
def blok(i,p,rng,tau=15,parlak=1.,ek=.35,lp=4200):
    j=rng.uniform(.985,1.015)
    return karis((0,1,parca(BLK[i%4],.46*p*j,80,tau*.8,hp=220,lp=lp,vurgu=1.6)),(0,ek,parca(CAJ[i%4],.95*p*j,70,13,hp=200,lp=1800)),(0,.34*parlak,parca('raket',.8*p**.5*rng.uniform(.95,1.05),24,8,hp=700,lp=6000)))
def nota(ad,oran,ms,tau): return parca(ad,oran,ms,tau,hp=180,lp=3800)
def takim(vur):
    def u(tur,i,rng):
        v=lambda p,**k:vur(i,p,rng,**k)
        if tur=='pop': return v(1.0)
        if tur=='sekme': return v(1.34,tau=10,parlak=1.1)
        if tur=='geri': return v(.80,tau=17,parlak=.45,lp=2200)
        if tur=='bas': return v(.86,tau=25,parlak=1.15,ek=.75)
        # kaydir, al ve odul basış sesinin ardından, parmak kalkınca gelir: kendi vuruşları hafif, yoksa çift düğme gibi duyulur
        if tur=='kaydir': return karis((0,1,v(.76,tau=13,parlak=.55,lp=2600)),(9,.35,v(1.45,tau=5,parlak=1.2)))
        if tur=='al': return karis((0,.30,v(1.1,tau=9)),(0,.75,nota('Marimba_hit_Outrigger_G4_med_01',1.0,240,60)),(84,1,nota('Marimba_hit_Outrigger_C4_loud_01',2.0,320,85)))
        if tur=='ac': return karis((0,.5,v(.98,tau=8,parlak=.7)),(46,1,v(1.32,tau=11)))
        if tur=='kapa': return karis((0,.5,v(1.32,tau=8,parlak=.7)),(46,1,v(.92,tau=12,parlak=.7)))
        if tur=='kilit': return karis((0,1,v(.74,tau=8,parlak=.12,lp=850)),(74,.5,v(.78,tau=7,parlak=.1,lp=750)))
        if tur=='odul':
            m=[(0,.8,'Marimba_hit_Outrigger_C4_loud_01',1.0),(92,.85,'Marimba_hit_Outrigger_G4_loud_01',1.0),(184,1.,'Marimba_hit_Outrigger_C4_loud_01',2.0)]   # do, sol, do: üçlü yok, hangi müzik gelirse gelsin çakışmaz
            return karis((0,.35,v(1.0,tau=12)),*[(t,g,nota(a,o,420 if t>150 else 220,120 if t>150 else 70)) for t,g,a,o in m])
    return u
ADET={'pop':4,'sekme':4,'geri':4,'bas':4,'kaydir':3,'al':3,'ac':3,'kapa':3,'kilit':3,'odul':2}
HEDEF={'pop':-28.5,'sekme':-31.5,'geri':-30.,'bas':-26.,'kaydir':-29.,'al':-27.5,'ac':-30.5,'kapa':-31.,'kilit':-33.5,'odul':-26.}
def oda(x):
    o=np.concatenate([x,np.zeros(int(.016*SR))]);y=suz(x,'lp',2600)
    for t,g in ((4.1,.11),(6.7,-.085),(9.3,.06),(11.8,-.04)): i=int(t*SR/1000);o[i:i+len(y)]+=g*y
    return o
def bitir(x,tur,rng):
    x=oda(nrm(np.tanh(1.6*nrm(x))));x=suz(x,'hp',120);k=int(.012*SR);x[-k:]*=.5*(1+np.cos(np.linspace(0,np.pi,k)));k=int(.0003*SR);x[:k]*=np.linspace(0,1,k)
    x=x*10**((HEDEF[tur]+rng.uniform(-.3,.3)-sesl(tel(x)))/20);x[0]=x[-1]=0
    e=np.abs(x);s=len(x)-np.argmax(e[::-1]>1e-4);return x[:min(len(x),s+200)] if s+200<len(x) else x
AILE={'KUTU':takim(kutu),'BLOK':takim(blok)}
if __name__=='__main__':
    a=sys.argv[1].upper();d=sys.argv[2] if len(sys.argv)>2 else KAYIT;os.makedirs(d,exist_ok=True)
    for ti,(tur,n) in enumerate(ADET.items()):
        for i in range(n):
            rng=np.random.default_rng([ord(a[0]),ti,i]);x=bitir(AILE[a](tur,i,rng),tur,rng);x[-1]=0;yaz(os.path.join(d,f'ui_{tur}_{i+1}.wav'),x);olc(f'{a}_{tur}_{i+1}',x)
