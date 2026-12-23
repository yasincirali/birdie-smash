# yol_*.npy → Resources/karakter/vurus_yolu.bytes (BVY1, VurusYolu.cs okur)
import sys, os; B = os.path.dirname(os.path.abspath(__file__)); KOKD = os.path.abspath(os.path.join(B, '..', '..', '..')); IS = os.environ.get('VY_IS', '/tmp/vurus_yolu') + os.sep; os.makedirs(IS, exist_ok=True)
sys.path[:0] = [B, os.path.join(B, '..', 'court_pop'), os.path.join(B, '..', 'sprint', 'dolap')]
import glob, struct, numpy as np
Y=KOKD+'/unity/BirdieSmash/Assets/Resources/karakter/vurus_yolu.bytes'; L=sorted(glob.glob(IS+'yol_*.npy'))
with open(Y,'wb') as f:
    f.write(b'BVY1'+bytes([len(L)]))
    for y in L: p=np.load(y); ad=os.path.basename(y)[4:-4]; assert len(ad)<=16 and np.abs(p).max()<3.99,(ad,np.abs(p).max()); f.write(ad.encode().ljust(16,b'\0')+bytes([len(p)])+np.round(p*8192).astype('<i2').tobytes())
print(len(L),os.path.getsize(Y))
