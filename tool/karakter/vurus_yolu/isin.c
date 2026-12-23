#include <math.h>
#include <stdlib.h>
// her nokta için: O→p ışını boyunca p'den dışarıdaki kesişmeler dıştan içe sayılır (dışa bakan yüz +1, içe bakan −1); p'de sayı > 0 ise içeride.
// d[i] = dışarı çıkmak için gereken ışın boyu uzaklık (0: dışarıda)
typedef struct{float r,s;}K; static int cmp(const void*a,const void*b){float x=((K*)a)->r,y=((K*)b)->r;return x<y?1:x>y?-1:0;}
void isin(int np,const float*P,const float*O,int nt,const float*T,float*d){
 #pragma omp parallel for
 for(int i=0;i<np;i++){float D[3]={P[i*3]-O[0],P[i*3+1]-O[1],P[i*3+2]-O[2]};float L=sqrtf(D[0]*D[0]+D[1]*D[1]+D[2]*D[2]);d[i]=0;if(L<1e-5f)continue;for(int k=0;k<3;k++)D[k]/=L;K h[256];int n=0;
  for(int t=0;t<nt;t++){const float*a=T+t*9,*b=a+3,*c=a+6;
   float e1[3]={b[0]-a[0],b[1]-a[1],b[2]-a[2]},e2[3]={c[0]-a[0],c[1]-a[1],c[2]-a[2]};
   float p[3]={D[1]*e2[2]-D[2]*e2[1],D[2]*e2[0]-D[0]*e2[2],D[0]*e2[1]-D[1]*e2[0]};float det=e1[0]*p[0]+e1[1]*p[1]+e1[2]*p[2];if(fabsf(det)<1e-12f)continue;float iv=1/det;
   float s[3]={O[0]-a[0],O[1]-a[1],O[2]-a[2]};float u=(s[0]*p[0]+s[1]*p[1]+s[2]*p[2])*iv;if(u<0||u>1)continue;
   float q[3]={s[1]*e1[2]-s[2]*e1[1],s[2]*e1[0]-s[0]*e1[2],s[0]*e1[1]-s[1]*e1[0]};float v=(D[0]*q[0]+D[1]*q[1]+D[2]*q[2])*iv;if(v<0||u+v>1)continue;
   float r=(e2[0]*q[0]+e2[1]*q[1]+e2[2]*q[2])*iv;if(r>L&&n<256){h[n].r=r;h[n].s=det>0?1:-1;n++;}}
  if(!n)continue;qsort(h,n,sizeof(K),cmp);float c=0,bas=0;for(int k=0;k<n;k++){float o=c;c+=h[k].s;if(c<0)c=0;if(o<=0&&c>0)bas=h[k].r;}
  if(c>0)d[i]=bas-L;}
}
