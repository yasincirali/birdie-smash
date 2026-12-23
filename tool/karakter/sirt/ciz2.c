/* Küçük z-tampon çizici: Unity Standard'a yakın (gamma uzayı, üç renkli ortam ışığı, iki yönlü ışık, normal haritası, gölge haritası).
   P n*3*3 ekran (x, y, z büyük = yakın), Q n*3*3 dünya, Nn n*3*3 dünya normali, Tg n*4 (uv teğeti, işaret), UV n*3*2 */
#include <math.h>
#include <stdint.h>
typedef struct {int w,h; const uint8_t*p;} Tx;
static void ornek(const Tx*t,float U,float V,float*o){U-=floorf(U);V-=floorf(V);float x=U*t->w-.5f,y=(1-V)*t->h-.5f;int i=(int)floorf(x),j=(int)floorf(y);float f=x-i,g=y-j;
  int i0=(i+t->w)%t->w,i1=(i+1+t->w)%t->w,j0=(j+t->h)%t->h,j1=(j+1+t->h)%t->h;const uint8_t*a=t->p+(j0*t->w+i0)*3,*b=t->p+(j0*t->w+i1)*3,*c=t->p+(j1*t->w+i0)*3,*d=t->p+(j1*t->w+i1)*3;
  for(int k=0;k<3;k++)o[k]=((a[k]*(1-f)+b[k]*f)*(1-g)+(c[k]*(1-f)+d[k]*f)*g)/255.f;}
static void nz(float*v){float l=sqrtf(v[0]*v[0]+v[1]*v[1]+v[2]*v[2])+1e-9f;v[0]/=l;v[1]/=l;v[2]/=l;}
void derin(int n,const float*P,int W,int H,float*Z){for(int i=0;i<n*3*3;i+=9){const float*p=P+i;float ax=p[0],ay=p[1],bx=p[3],by=p[4],cx=p[6],cy=p[7],A=(bx-ax)*(cy-ay)-(by-ay)*(cx-ax);if(fabsf(A)<1e-12f)continue;
  int x0=fmaxf(0,floorf(fminf(ax,fminf(bx,cx)))),x1=fminf(W-1,ceilf(fmaxf(ax,fmaxf(bx,cx)))),y0=fmaxf(0,floorf(fminf(ay,fminf(by,cy)))),y1=fminf(H-1,ceilf(fmaxf(ay,fmaxf(by,cy))));
  for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){float X=x+.5f,Y=y+.5f,w0=((bx-X)*(cy-Y)-(by-Y)*(cx-X))/A,w1=((cx-X)*(ay-Y)-(cy-Y)*(ax-X))/A,w2=1-w0-w1;if(w0<0||w1<0||w2<0)continue;float z=w0*p[2]+w1*p[5]+w2*p[8];if(z>Z[y*W+x])Z[y*W+x]=z;}}}
void ciz(int n,const float*P,const float*Q,const float*Nn,const float*Tg,const float*UV,const int32_t*tx,const int32_t*nx,const uint8_t*tek,const float*sm,const float*renk,const Tx*T,int W,int H,float*Z,int32_t*ID,float*C,
  const float*goz,const float*L1,const float*L2,const float*SM,int S,const float*SZ){
  for(int i=0;i<n;i++){const float*p=P+i*9;float ax=p[0],ay=p[1],bx=p[3],by=p[4],cx=p[6],cy=p[7];
    float A=(bx-ax)*(cy-ay)-(by-ay)*(cx-ax); if(fabsf(A)<1e-12f)continue; if(tek[i]&&A>0)continue; if(p[2]>-1e-4f||p[5]>-1e-4f||p[8]>-1e-4f)continue;
    int x0=(int)floorf(fminf(ax,fminf(bx,cx))),x1=(int)ceilf(fmaxf(ax,fmaxf(bx,cx))),y0=(int)floorf(fminf(ay,fminf(by,cy))),y1=(int)ceilf(fmaxf(ay,fmaxf(by,cy)));
    if(x0<0)x0=0;if(y0<0)y0=0;if(x1>W-1)x1=W-1;if(y1>H-1)y1=H-1;
    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){float X=x+.5f,Y=y+.5f;
      float w0=((bx-X)*(cy-Y)-(by-Y)*(cx-X))/A,w1=((cx-X)*(ay-Y)-(cy-Y)*(ax-X))/A,w2=1-w0-w1; if(w0<0||w1<0||w2<0)continue;
      float iz=w0/p[2]+w1/p[5]+w2/p[8],z=1/iz; int k=y*W+x; if(z<=Z[k])continue; Z[k]=z; ID[k]=i; if(!C)continue;
      w0=w0/p[2]*z;w1=w1/p[5]*z;w2=w2/p[8]*z;
      const float*m=Nn+i*9,*q=Q+i*9,*u=UV+i*6;float N[3],D[3],E[3];for(int j=0;j<3;j++){N[j]=w0*m[j]+w1*m[3+j]+w2*m[6+j];D[j]=w0*q[j]+w1*q[3+j]+w2*q[6+j];E[j]=goz[j]-D[j];} nz(N);nz(E);
      float ters=1; if(!tek[i]&&A>0){for(int j=0;j<3;j++)N[j]=-N[j];ters=-1;}
      float U=w0*u[0]+w1*u[2]+w2*u[4],V=w0*u[1]+w1*u[3]+w2*u[5],c[3]; ornek(T+tx[i],U,V,c);
      float G[3]={N[0],N[1],N[2]};
      if(nx[i]>=0){float b[3];ornek(T+nx[i],U,V,b);const float*t=Tg+i*4;float d=t[0]*N[0]+t[1]*N[1]+t[2]*N[2],t1[3]={t[0]-d*N[0],t[1]-d*N[1],t[2]-d*N[2]};nz(t1);float s=t[3],bt[3]={s*(N[1]*t1[2]-N[2]*t1[1]),s*(N[2]*t1[0]-N[0]*t1[2]),s*(N[0]*t1[1]-N[1]*t1[0])};
        float bx_=b[0]*2-1,by_=(b[1]*2-1),bz_=b[2]*2-1;(void)ters;for(int j=0;j<3;j++)G[j]=t1[j]*bx_+bt[j]*by_+N[j]*bz_;nz(G);}
      float gl=1; if(SM){float sx=SZ[0]*D[0]+SZ[1]*D[1]+SZ[2]*D[2]+SZ[3],sy=SZ[4]*D[0]+SZ[5]*D[1]+SZ[6]*D[2]+SZ[7],sz=SZ[8]*D[0]+SZ[9]*D[1]+SZ[10]*D[2]+SZ[11];int say=0,g=0;
        for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++){int ix=(int)(sx+a*1.4f),iy=(int)(sy+b*1.4f);if(ix<0||iy<0||ix>=S||iy>=S)continue;say++;if(SM[iy*S+ix]>sz+SZ[12])g++;}if(say)gl=1-.72f*g/say;}
      float d=fmaxf(0,G[0]*L1[0]+G[1]*L1[1]+G[2]*L1[2])*gl,e=fmaxf(0,G[0]*L2[0]+G[1]*L2[1]+G[2]*L2[2]);
      float hv[3]={L1[0]+E[0],L1[1]+E[1],L1[2]+E[2]};nz(hv);float sp=powf(2,3+7*sm[i]),s=powf(fmaxf(0,G[0]*hv[0]+G[1]*hv[1]+G[2]*hv[2]),sp)*sm[i]*sm[i]*1.1f*gl;
      float ne=fmaxf(0,G[0]*E[0]+G[1]*E[1]+G[2]*E[2]),fr=powf(1-ne,4)*.16f*(.4f+sm[i]),up=G[1];
      static const float su[3]={.60f,.66f,.72f},eq[3]={.40f,.46f,.52f},ye[3]={.27f,.27f,.27f},g1[3]={.66f,.63f,.58f},g2[3]={.16f,.19f,.24f};
      for(int j=0;j<3;j++){float o=up>0?eq[j]+(su[j]-eq[j])*up:eq[j]+(ye[j]-eq[j])*-up;C[k*3+j]=fminf(1,c[j]*renk[i*3+j]*(o+g1[j]*d+g2[j]*e)+s+fr*o);}
    }}}
