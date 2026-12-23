# Bilek ve omuz açıları, kare başına dönüş: python3 aci.py <gövde...>   (once: bugünkü zincir, sonra: yeni zincir; kos.sh çıktıları)
#   Bilek (AAOS): bükülme 80, geriye 70, başparmak yanı 20, serçe yanı 30. Omuz: gövdeye göre yükselme, arkaya açılma (yükselme 60-120 iken), dış dönüş.
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
from yol import *
ONCE,SONRA=os.environ.get('KIYAS','once,sonra').split(',')
def don_(A): return np.degrees(np.arccos(np.clip((np.einsum('nii->n',A)-1)/2,-1,1)))
def olc_(K):
    S,E,H,RH,RL=K.S,K.E,K.H,K.RH,K.R['lowerarm_r']; fl,rd=K.bilek(E,H,RH); u,r,f=K.tu,K.tr,K.tf
    h=nr(E-S); a=nr(H-E); yuk=np.degrees(np.arccos(np.clip(-(h*u).sum(1),-1,1))); ark=-np.degrees(np.arctan2((h*f).sum(1),(h*r).sum(1))); ark=np.where((yuk>60)&(yuk<120),ark,-90)
    fp=nr(f-h*(f*h).sum(1,keepdims=True)); w=np.cross(fp,h); dis=np.degrees(np.arctan2((a*w).sum(1),(a*fp).sum(1))); dir_=180-np.degrees(np.arccos(np.clip((h*a).sum(1),-1,1))); dis=np.where((dir_<150)&(np.abs((h*f).sum(1))<.8)&(yuk>45),dis,0)
    G=np.einsum('nji,njk->nik',RL,RH); d=np.einsum('nji,njk->nik',G[:-1],G[1:]); dh=np.einsum('nji,njk->nik',RH[:-1],RH[1:]); dk=np.degrees(np.arccos(np.clip((h[1:]*h[:-1]).sum(1),-1,1)))
    yon=np.stack([np.radians(fl),np.radians(rd)],1); kon=np.degrees(np.linalg.norm(np.diff(yon,axis=0),axis=1))
    return dict(bukme=fl.max(),geri=-fl.min(),bas=rd.max(),serce=-rd.min(),yuk=yuk.max(),ark=ark.max(),sinir=K.omuz(E).max(),dis=dis.max(),ic=-dis.min(),dirsek=(dir_.min(),dir_.max()),kon=(kon.max(),int(kon.argmax())),bil=(don_(d).max(),int(don_(d).argmax())),el=(don_(dh).max(),int(don_(dh).argmax())),ust=(dk.max(),int(dk.argmax())))
if __name__=='__main__':
    KL=os.environ.get('KL','rth,serve,serve_gec,bh_over,clear,smash,jump,drop,kill,bh_drive,bh_drop,bh_kill,bh_arka_clear,bh_arka_drop,bh_arka_smash,bh_arka_drive').split(',')
    def is_(a):
        t,k=a; o=[]
        for e in (ONCE,SONRA):
            o.append(olc_(Klip(t,k,e)))
        return t,k,o
    import builtins; builtins.is_=is_
    with Pool(4) as p:
        for t,k,(a,b) in p.imap(is_,[(t,k) for t in sys.argv[1:] for k in KL]):
            s=lambda n:'%.0f→%.0f'%(a[n],b[n]); q=lambda n:'%.0f@%d→%.0f@%d'%(*a[n],*b[n])
            print('%-6s %-13s bilek bük %s geri %s baş %s serçe %s | omuz yük %s ark %s (sınır payı %s) dış %s iç %s | dirsek %.0f-%.0f→%.0f-%.0f | kare başı: bilek yönü %s, bilek+önkol %s, el %s, üst kol %s'%(t,k,s('bukme'),s('geri'),s('bas'),s('serce'),s('yuk'),s('ark'),'%.2f→%.2f'%(a['sinir'],b['sinir']),s('dis'),s('ic'),*a['dirsek'],*b['dirsek'],q('kon'),q('bil'),q('el'),q('ust')),flush=True)
