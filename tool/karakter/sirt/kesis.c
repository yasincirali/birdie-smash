/* kenar-üçgen kesişimi: E ne*2*3, T nt*3*3. Her kenar için kesen ilk üçgenin düzlemine kısa taraf uzaklığı (derinlik); yoksa 0. */
#include <math.h>
void kesis(int ne,const float*E,int nt,const float*T,float*D){
  float lo[3]={1e9,1e9,1e9},hi[3]={-1e9,-1e9,-1e9}; for(int i=0;i<nt*3;i++)for(int k=0;k<3;k++){float v=T[i*3+k];if(v<lo[k])lo[k]=v;if(v>hi[k])hi[k]=v;}
  for(int i=0;i<ne;i++){const float*a=E+i*6,*b=a+3;D[i]=0;float x0[3],x1[3];int dis=0;for(int k=0;k<3;k++){x0[k]=fminf(a[k],b[k]);x1[k]=fmaxf(a[k],b[k]);if(x1[k]<lo[k]||x0[k]>hi[k])dis=1;}if(dis)continue;
    for(int j=0;j<nt;j++){const float*p=T+j*9,*q=p+3,*r=p+6;int d=0;for(int k=0;k<3;k++){if(fminf(p[k],fminf(q[k],r[k]))>x1[k]||fmaxf(p[k],fmaxf(q[k],r[k]))<x0[k]){d=1;break;}}if(d)continue;
      float u[3],v[3],n[3],w[3];for(int k=0;k<3;k++){u[k]=q[k]-p[k];v[k]=r[k]-p[k];}n[0]=u[1]*v[2]-u[2]*v[1];n[1]=u[2]*v[0]-u[0]*v[2];n[2]=u[0]*v[1]-u[1]*v[0];float l=sqrtf(n[0]*n[0]+n[1]*n[1]+n[2]*n[2]);if(l<1e-12f)continue;for(int k=0;k<3;k++)n[k]/=l;
      float da=0,db=0;for(int k=0;k<3;k++){da+=(a[k]-p[k])*n[k];db+=(b[k]-p[k])*n[k];}if(da*db>=0)continue;float t=da/(da-db);for(int k=0;k<3;k++)w[k]=a[k]+t*(b[k]-a[k])-p[k];
      float uu=0,uv=0,vv=0,wu=0,wv=0;for(int k=0;k<3;k++){uu+=u[k]*u[k];uv+=u[k]*v[k];vv+=v[k]*v[k];wu+=w[k]*u[k];wv+=w[k]*v[k];}float dd=uv*uv-uu*vv,s=(uv*wv-vv*wu)/dd,tt=(uv*wu-uu*wv)/dd;if(s<0||tt<0||s+tt>1)continue;
      float m=fminf(fabsf(da),fabsf(db));if(m<1e-5f)m=1e-5f;if(m>D[i])D[i]=m;}}}
