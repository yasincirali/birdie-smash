# Oyuna giren salon dokuları. python3 oyun.py bg|bgk|golge|isik ölçek a|b  → /tmp/salon/oy/
import sys,os; sys.path.insert(0,__import__('os').path.dirname(__import__('os').path.abspath(__file__))); from fin import *; import fin
from bpy_extras.object_utils import world_to_camera_view as wcv
# kutu yüksekliği h=1: resim eni 1.6, boyu 1.25 (üstte .25 tavan); ayak çizgisi kutunun .835'inde → resmin üstünden 1.085/1.25
KX=.68; fin.KX=.68; W0,H0=1920,1500; HD=2.92*.919; UZ=3.75; os.makedirs('/tmp/salon/oy',exist_ok=True)
def kam3():
    o=kam((0,-UZ,.50),(0,0,.50),50); d=o.data; d.sensor_fit='VERTICAL'; d.sensor_height=36; ih=HD*1.25; d.lens=36*UZ/ih; d.shift_y=0; bpy.context.view_layer.update()
    sc=bpy.context.scene; k=1-1.085/1.25
    for _ in range(6): p=wcv(sc,o,V((0,0,.112))); d.shift_y+=(p.y-k); bpy.context.view_layer.update()
    for n,q in (('ayak',(0,0,.112)),('sol',(-KX,0,.112)),('sag',(KX,0,.112)),('ekUstSol',(-1.5,8.47,3.8+.78)),('ekAltSag',(1.5,8.47,3.8-.78)),('fileUst',(0,.55,1.3)),('tepe',(-KX,0,.112+1.526))):
        p=wcv(sc,o,V(q)); print('IZ',n,'x=%.3f y=%.3f'%((p.x-.5)*1.6,(1-p.y)*1.25-.25))
    return o
DUR=os.environ.get('DUR','gard')
if __name__=='__main__':
    ne=sys.argv[1]; ol=float(sys.argv[2]); hava=sys.argv[3]; hv=HAVA[hava]; W,H=int(W0*ol),int(H0*ol); n=16 if ol<.5 else 110
    if ne[:2]=='bg':
        rak=ne=='bg'; temiz(); ayar(W,H,n,False,hv['dunya'],hv['dg']); zemin2(hv,LIGR[2]); salon2(hv,LIGR[2],hava,rak); file2(); kose(-KX,0,LIMON,'s'); kose(KX,0,ORK,'r',g=1 if rak else .22); oyuncuisik(hv,hava,rak); bpy.context.scene.cycles.transparent_max_bounces=64
        k=kam3(); k.data.dof.use_dof=True; k.data.dof.focus_distance=3.8; k.data.dof.aperture_fstop=1.5; ciz(f'/tmp/salon/oy/{ne}_{hava}.png')
    elif ne=='golge':
        temiz(); ayar(W,H,n,True,hv['dunya'],0); tip,kw=KISI['atlet']; u,p=kisi(tip,DUR,4,yon=126,yer=(KX,0,.112),olcek=float(sys.argv[4]) if len(sys.argv)>4 else 1.42,**kw)
        kr=mat('kr',None,'#141C4A',.42,spec=.6); ust=0
        for o in bpy.data.objects:
            if o.type=='MESH':
                for i in range(len(o.data.materials)): o.data.materials[i]=kr
        dg=bpy.context.evaluated_depsgraph_get()
        for o in bpy.data.objects:
            if o.type=='MESH': e=o.evaluated_get(dg); z=max((e.matrix_world@v.co).z for v in e.data.vertices); print('BOY',o.name,round(z,3))
        isik('gu','AREA',(KX-.5,1.7,2.9),(KX,0,1.0),420,'#9FB2FF',1.2); isik('g2','AREA',(KX+1.7,1.3,1.8),(KX,0,.9),420,ORK,.7); isik('g3','AREA',(KX-1.6,1.4,1.4),(KX,0,.8),150,'#9CC4FF',.7); isik('on','AREA',(KX-.8,-3,1.6),(KX,0,.9),34,'#8FA6FF',1.6)
        kam3(); ciz(f'/tmp/salon/oy/golge_{hava}{os.environ.get('EK','')}.png')
