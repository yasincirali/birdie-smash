# katman birleştirme: arka (yarım boy) + figür → jpg
import sys,os,glob,numpy as np; from PIL import Image
for d in sys.argv[1:]:
    for o in sorted(glob.glob(d+'/*_o.png')):
        a=o.replace('_o.png','_a.png'); c=o.replace('_o.png','.jpg')
        if not os.path.exists(a): continue
        F=Image.open(o).convert('RGBA'); A=Image.open(a).convert('RGB').resize(F.size,Image.LANCZOS).convert('RGBA'); A.alpha_composite(F); A.convert('RGB').save(c,quality=95,subsampling=0)
