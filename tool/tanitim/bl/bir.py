import skia,sys
hv,ol=sys.argv[1],'/tmp/w/out/'
ks=sys.argv[2:-1]; b=skia.Image.open(f'{ol}f_bg_{hv}.png'); s=skia.Surface(b.width(),b.height()); c=s.getCanvas(); c.drawImage(b,0,0)
def par(im,W,g=.30,es=.62):   # yalnız ışık kaynaklarından ince hale (arka planda, oyuncunun altında)
    f=skia.ColorFilters.Matrix([1/(1-es),0,0,0,-es/(1-es), 0,1/(1-es),0,0,-es/(1-es), 0,0,1/(1-es),0,-es/(1-es), 0,0,0,1,0])
    for r,q in ((W*.008,g),(W*.035,g*.8)):
        p=skia.Paint(); p.setImageFilter(skia.ImageFilters.Blur(r,r,skia.TileMode.kClamp,skia.ImageFilters.ColorFilter(f))); p.setBlendMode(skia.BlendMode.kPlus); p.setAlphaf(q); c.drawImage(im,0,0,skia.SamplingOptions(),p)
par(b,b.width())
for k in ks: a=skia.Image.open(f'{ol}f_{k}_{hv}.png'); c.drawImageRect(a,skia.Rect.MakeWH(b.width(),b.height()),skia.SamplingOptions(skia.CubicResampler.Mitchell()))
s.makeImageSnapshot().save(ol+sys.argv[-1],skia.kPNG)
