#include <math.h>
#include <stdint.h>
/* P: n*3*3 ekran(x,y,z büyük=yakın) ; Nn: n*3*3 normal ; UV n*3*2 ; tx: üçgen başına doku no ; tek: 1 ise arka yüz atılır */
typedef struct {int w,h; const uint8_t*p;} Tx;
void ciz(int n,const float*P,const float*Nn,const float*UV,const int32_t*tx,const uint8_t*tek,int nt,const Tx*T,int W,int H,float*Z,int32_t*ID,float*C,int id0){
  const float L1[3]={-.45f,.75f,.55f},L2[3]={.8f,.1f,.35f};
  for(int i=0;i<n;i++){const float*p=P+i*9;float ax=p[0],ay=p[1],bx=p[3],by=p[4],cx=p[6],cy=p[7];
    float A=(bx-ax)*(cy-ay)-(by-ay)*(cx-ax); if(fabsf(A)<1e-12f)continue; if(tek[i]&&A>0)continue;
    int x0=(int)floorf(fminf(ax,fminf(bx,cx))),x1=(int)ceilf(fmaxf(ax,fmaxf(bx,cx))),y0=(int)floorf(fminf(ay,fminf(by,cy))),y1=(int)ceilf(fmaxf(ay,fmaxf(by,cy)));
    if(x0<0)x0=0;if(y0<0)y0=0;if(x1>W-1)x1=W-1;if(y1>H-1)y1=H-1;
    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){float X=x+.5f,Y=y+.5f;
      float w0=((bx-X)*(cy-Y)-(by-Y)*(cx-X))/A,w1=((cx-X)*(ay-Y)-(cy-Y)*(ax-X))/A,w2=1-w0-w1; if(w0<0||w1<0||w2<0)continue;
      float z=w0*p[2]+w1*p[5]+w2*p[8]; int k=y*W+x; if(z<=Z[k])continue; Z[k]=z; ID[k]=id0+i; if(!C)continue;
      const float*m=Nn+i*9;float N[3];for(int j=0;j<3;j++)N[j]=w0*m[j]+w1*m[3+j]+w2*m[6+j]; float l=sqrtf(N[0]*N[0]+N[1]*N[1]+N[2]*N[2])+1e-9f;for(int j=0;j<3;j++)N[j]/=l; if(N[2]<0&&!tek[i])for(int j=0;j<3;j++)N[j]=-N[j];
      const float*u=UV+i*6;float U=w0*u[0]+w1*u[2]+w2*u[4],V=w0*u[1]+w1*u[3]+w2*u[5];const Tx*t=T+tx[i];U-=floorf(U);V-=floorf(V);
      int tu=(int)(U*t->w),tv=(int)((1-V)*t->h);if(tu>=t->w)tu=t->w-1;if(tv>=t->h)tv=t->h-1;if(tv<0)tv=0;const uint8_t*c=t->p+(tv*t->w+tu)*3;
      float d=fmaxf(0,N[0]*L1[0]+N[1]*L1[1]+N[2]*L1[2]),e=fmaxf(0,N[0]*L2[0]+N[1]*L2[1]+N[2]*L2[2]),hx=L1[0],hy=L1[1],hz=L1[2]+1,hl=sqrtf(hx*hx+hy*hy+hz*hz),s=powf(fmaxf(0,(N[0]*hx+N[1]*hy+N[2]*hz)/hl),40)*.25f;
      float g=.42f+.62f*d+.16f*e; for(int j=0;j<3;j++){C[k*3+j]=fminf(1,c[j]/255.f*g+s);}
    }}}
