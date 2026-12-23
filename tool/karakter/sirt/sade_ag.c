// Sade üçgen listesi: köşeler aynı kalır, liste seyrelir. Bir köşe ancak yüzeyi, dokusu ve gölgesi "sinir" uzunluğundan az kayıyorsa silinir.
// sade_denetle.py derler: cc -O2 -shared -fPIC -o <geçici>/sade_ag.so sade_ag.c -lm
#include <stdlib.h>
#include <string.h>
#include <math.h>
typedef struct { int *d, n, c; } Dz;
static void ek(Dz *z, int x) { if (z->n == z->c) { z->c = z->c ? z->c * 2 : 8; z->d = realloc(z->d, z->c * sizeof(int)); } z->d[z->n++] = x; }
static double *V, *N, *U; static int *T, *K, *canli; static Dz *ko; static double *hata, *birim; static char *acikD, *kilit; static double NA;
#define P(v) (V + 3 * (v))
static double nok(const double *a, const double *b) { return a[0]*b[0]+a[1]*b[1]+a[2]*b[2]; }
static void fark(const double *a, const double *b, double *o) { for (int i = 0; i < 3; i++) o[i] = a[i] - b[i]; }
static void capraz(const double *a, const double *b, double *o) { o[0]=a[1]*b[2]-a[2]*b[1]; o[1]=a[2]*b[0]-a[0]*b[2]; o[2]=a[0]*b[1]-a[1]*b[0]; }
static double yakin(const double *p, const double *a, const double *b, const double *c, double *w) {   // üçgende en yakın nokta (Ericson)
    double ab[3], ac[3], ap[3], bp[3], cp[3]; fark(b,a,ab); fark(c,a,ac); fark(p,a,ap); double d1=nok(ab,ap), d2=nok(ac,ap), u=0, v=0;
    if (d1<=0 && d2<=0) goto son; fark(p,b,bp); double d3=nok(ab,bp), d4=nok(ac,bp); if (d3>=0 && d4<=d3) { u=1; goto son; }
    double vc=d1*d4-d3*d2; if (vc<=0 && d1>=0 && d3<=0) { u=d1/(d1-d3); goto son; } fark(p,c,cp); double d5=nok(ab,cp), d6=nok(ac,cp); if (d6>=0 && d5<=d6) { v=1; goto son; }
    double vb=d5*d2-d1*d6; if (vb<=0 && d2>=0 && d6<=0) { v=d2/(d2-d6); goto son; } double va=d3*d6-d5*d4; if (va<=0 && d4-d3>=0 && d5-d6>=0) { v=(d4-d3)/((d4-d3)+(d5-d6)); u=1-v; goto son; }
    { double m=va+vb+vc; if (fabs(m)<1e-30) goto son; u=vb/m; v=vc/m; }
son: w[0]=1-u-v; w[1]=u; w[2]=v; double q=0; for (int i=0;i<3;i++) { double x=w[0]*a[i]+w[1]*b[i]+w[2]*c[i]-p[i]; q+=x*x; } return q; }
static int icin(int t, int g) { for (int j = 0; j < 3; j++) if (K[T[3*t+j]] == g) return j; return -1; }
// a düğümü b'ye çökerse en büyük kayma; olmazsa 1e9
static double bedel(int a, int b, int *es, double tavan) {
    Dz *k = &ko[a]; int ort = 0, kom[256], kn = 0, ps[256], pn = 0; double enb = 0;
    int vs[32], vb[32], vn = 0;
    for (int i = 0; i < k->n; i++) { int t = k->d[i]; if (!canli[t]) continue; int ja = icin(t,a), v = T[3*t+ja], jb = icin(t,b), x = 0; for (; x < vn && vs[x] != v; x++); if (x == vn) { if (vn == 32) return 1e9; vs[vn] = v; vb[vn++] = -1; }
        if (jb >= 0) { ort++; if (vb[x] >= 0 && vb[x] != T[3*t+jb]) return 1e9; vb[x] = T[3*t+jb]; } else { if (pn == 256) return 1e9; ps[pn++] = t; }
        for (int j = 0; j < 3; j++) { int g = K[T[3*t+j]]; if (g == a) continue; int y = 0; for (; y < kn && kom[y] != g; y++); if (y == kn) { if (kn == 256) return 1e9; kom[kn++] = g; } } }
    if (!pn || !ort || ort > 2) return 1e9; for (int x = 0; x < vn; x++) if (vb[x] < 0) return 1e9;
    if (acikD[a] ? ort != 1 : ort != 2) return 1e9;
    int say = 0; Dz *kb = &ko[b]; for (int y = 0; y < kn; y++) { if (kom[y] == b) continue; for (int i = 0; i < kb->n; i++) { int t = kb->d[i]; if (canli[t] && icin(t,kom[y]) >= 0) { say++; break; } } } if (say != ort) return 1e9;   // bağ koşulu
    for (int i = 0; i < pn; i++) { int t = ps[i], ja = icin(t,a); const double *q[3], *r[3]; for (int j = 0; j < 3; j++) { q[j] = P(T[3*t+j]); r[j] = q[j]; } int v = T[3*t+ja], x = 0; for (; vs[x] != v; x++); r[ja] = P(vb[x]);
        double e1[3], e2[3], n0[3], n1[3]; fark(q[1],q[0],e1); fark(q[2],q[0],e2); capraz(e1,e2,n0); fark(r[1],r[0],e1); fark(r[2],r[0],e2); capraz(e1,e2,n1); double l0 = sqrt(nok(n0,n0)), l1 = sqrt(nok(n1,n1)); if (l1 < 1e-9 || nok(n0,n1) < .5*l0*l1) return 1e9; }
    // örnekler: a'nın her köşesi ve ondan çıkan kenarların ortası; yeni yelpazede en yakın yerin dokusu ve normali kıyaslanır
    for (int i = 0; i < k->n; i++) { int t = k->d[i]; if (!canli[t]) continue; int ja = icin(t,a), v = T[3*t+ja];
        for (int s = 0; s < 3; s++) { int o = T[3*t+(ja+(s?s:0))%3]; double p[3], n[3], uv[2]; for (int e = 0; e < 3; e++) { p[e] = .5*(P(v)[e]+P(o)[e]); n[e] = .5*(N[3*v+e]+N[3*o+e]); } for (int e = 0; e < 2; e++) uv[e] = .5*(U[2*v+e]+U[2*o+e]);
            double iyi = 1e18;
            for (int y = 0; y < pn; y++) { int h = ps[y], jh = icin(h,a), z = T[3*h+jh], x = 0; for (; vs[x] != z; x++); int c[3]; for (int j = 0; j < 3; j++) c[j] = j == jh ? vb[x] : T[3*h+j]; double w[3], d = yakin(p,P(c[0]),P(c[1]),P(c[2]),w), du = 0, dn = 0;
                for (int e = 0; e < 2; e++) { double q = w[0]*U[2*c[0]+e]+w[1]*U[2*c[1]+e]+w[2]*U[2*c[2]+e]-uv[e]; du += q*q; } for (int e = 0; e < 3; e++) { double q = w[0]*N[3*c[0]+e]+w[1]*N[3*c[1]+e]+w[2]*N[3*c[2]+e]-n[e]; dn += q*q; }
                double m = d + du*birim[a]*birim[a] + dn*NA*NA; if (m < iyi) iyi = m; }
            iyi = sqrt(iyi); if (iyi > enb) { enb = iyi; if (enb + hata[a] > tavan) return 1e9; } } }
    for (int x = 0; x < vn; x++) { es[2*x] = vs[x]; es[2*x+1] = vb[x]; } es[64] = vn; return enb + hata[a]; }
static double *sirB; static int kars(const void *x, const void *y) { double a = sirB[*(int*)x], b = sirB[*(int*)y]; return a < b ? -1 : a > b; }
int sade(int n, double *v, double *nr, double *uv, int *k, int m, int *t, char *kil, double sinir, double na, int *cik) {
    V = v; N = nr; U = uv; K = k; NA = na; T = malloc(12*m); memcpy(T,t,12*m); canli = malloc(4*m); int g = 0; for (int i = 0; i < n; i++) if (k[i] >= g) g = k[i]+1;
    ko = calloc(g,sizeof(Dz)); hata = calloc(g,8); birim = calloc(g,8); acikD = calloc(g,1); kilit = kil; double *al = calloc(g,8), *ua = calloc(g,8); int *hed = malloc(4*g), *sir = malloc(4*g); sirB = malloc(8*g);
    for (int i = 0; i < m; i++) { canli[i] = 1; int *q = T+3*i; if (K[q[0]]==K[q[1]]||K[q[1]]==K[q[2]]||K[q[0]]==K[q[2]]) { canli[i] = 0; continue; } double a[3],b[3],c[3]; fark(P(q[1]),P(q[0]),a); fark(P(q[2]),P(q[0]),b); capraz(a,b,c); double A = sqrt(nok(c,c)), B = fabs((U[2*q[1]]-U[2*q[0]])*(U[2*q[2]+1]-U[2*q[0]+1])-(U[2*q[2]]-U[2*q[0]])*(U[2*q[1]+1]-U[2*q[0]+1])); for (int j = 0; j < 3; j++) { int d = K[q[j]]; ek(&ko[d],i); al[d] += A; ua[d] += B; } }
    for (int i = 0; i < g; i++) birim[i] = ua[i] > 1e-12 ? sqrt(al[i]/ua[i]) : 0;
    for (int a = 0; a < g; a++) for (int i = 0; i < ko[a].n; i++) for (int j = 0; j < 3; j++) { int b = K[T[3*ko[a].d[i]+j]]; if (b == a) continue; int s = 0; for (int y = 0; y < ko[a].n; y++) s += icin(ko[a].d[y],b) >= 0; if (s == 1) acikD[a] = 1; else if (s > 2) kilit[a] = 1; }
    int es[65], ADIM = 16;
    for (int tur = 1; tur <= ADIM + 6; tur++) { double tavan = sinir * (tur < ADIM ? tur : ADIM) / ADIM; int c = 0;
        for (int a = 0; a < g; a++) { hed[a] = -1; sirB[a] = 1e9; if (kilit[a]) continue; for (int i = 0; i < ko[a].n; i++) { int f = ko[a].d[i]; if (!canli[f]) continue; for (int j = 0; j < 3; j++) { int b = K[T[3*f+j]]; if (b == a) continue; double q = bedel(a,b,es,tavan); if (q < sirB[a]) { sirB[a] = q; hed[a] = b; } } } if (hed[a] >= 0) sir[c++] = a; }
        qsort(sir,c,4,kars); int yap = 0;
        for (int i = 0; i < c; i++) { int a = sir[i], b = hed[a]; double q = bedel(a,b,es,tavan); if (q >= 1e8) continue;
            for (int y = 0; y < ko[a].n; y++) { int f = ko[a].d[y]; if (!canli[f]) continue; if (icin(f,b) >= 0) { canli[f] = 0; continue; } int ja = icin(f,a), x = 0; for (; es[2*x] != T[3*f+ja]; x++); T[3*f+ja] = es[2*x+1]; ek(&ko[b],f); }
            ko[a].n = 0; if (q > hata[b]) hata[b] = q; yap++; }
        if (!yap && tur >= ADIM) break; }
    int s = 0; for (int i = 0; i < m; i++) if (canli[i]) { memcpy(cik+3*s,T+3*i,12); s++; }
    for (int i = 0; i < g; i++) free(ko[i].d); free(ko); free(hata); free(birim); free(acikD); free(al); free(ua); free(hed); free(sir); free(sirB); free(T); free(canli); return s; }
// Doku ve ışıkla küçük çizim: yan yana kıyas için. V ekran koordinatında (x, y piksel, z derinlik).
void ciz(int m, const int *t, const double *v, const double *n, const double *uv, int tw, int th, const unsigned char *tx, int w, int h, float *z, float *o, int cift) {
    for (int i = 0; i < m; i++) { const double *a = v+3*t[3*i], *b = v+3*t[3*i+1], *c = v+3*t[3*i+2]; double A = (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0]); if (fabs(A) < 1e-12 || (!cift && A > 0)) continue;
        int x0 = floor(fmin(a[0],fmin(b[0],c[0]))), x1 = ceil(fmax(a[0],fmax(b[0],c[0]))), y0 = floor(fmin(a[1],fmin(b[1],c[1]))), y1 = ceil(fmax(a[1],fmax(b[1],c[1]))); if (x0<0) x0=0; if (y0<0) y0=0; if (x1>=w) x1=w-1; if (y1>=h) y1=h-1;
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { double p = x+.5, q = y+.5, wa = ((b[0]-p)*(c[1]-q)-(b[1]-q)*(c[0]-p))/A, wb = ((c[0]-p)*(a[1]-q)-(c[1]-q)*(a[0]-p))/A, wc = 1-wa-wb; if (wa < 0 || wb < 0 || wc < 0) continue;
            float d = wa*a[2]+wb*b[2]+wc*c[2]; if (d <= z[y*w+x]) continue; z[y*w+x] = d; const int *k = t+3*i; double u = wa*uv[2*k[0]]+wb*uv[2*k[1]]+wc*uv[2*k[2]], s = wa*uv[2*k[0]+1]+wb*uv[2*k[1]+1]+wc*uv[2*k[2]+1]; int tx_ = u*tw, ty = (1-s)*th; if (tx_<0) tx_=0; if (tx_>=tw) tx_=tw-1; if (ty<0) ty=0; if (ty>=th) ty=th-1;
            double N3[3]; for (int e = 0; e < 3; e++) N3[e] = wa*n[3*k[0]+e]+wb*n[3*k[1]+e]+wc*n[3*k[2]+e]; double l = sqrt(nok(N3,N3))+1e-9, L = (.35*N3[0]+.8*N3[1]+.48*N3[2])/l; if (L < 0) L = 0; L = .45+.6*L; for (int e = 0; e < 3; e++) o[3*(y*w+x)+e] = tx[3*(ty*tw+tx_)+e]*L; } } }
// Her pikselde öndeki üçgenin numarası: hiçbir yönden görünmeyen üçgeni bulmak için.
void kimlik(int m,const int*on,const double*v,int w,float*z,int*o){for(int i=0;i<m;i++){const double*a=v+9*on[i],*b=a+3,*c=a+6;double A=(b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0]);if(fabs(A)<1e-12)continue;int x0=fmax(0,floor(fmin(a[0],fmin(b[0],c[0])))),x1=fmin(w-1,ceil(fmax(a[0],fmax(b[0],c[0])))),y0=fmax(0,floor(fmin(a[1],fmin(b[1],c[1])))),y1=fmin(w-1,ceil(fmax(a[1],fmax(b[1],c[1]))));
for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){double p=x+.5,q=y+.5,wa=((b[0]-p)*(c[1]-q)-(b[1]-q)*(c[0]-p))/A,wb=((c[0]-p)*(a[1]-q)-(c[1]-q)*(a[0]-p))/A,wc=1-wa-wb;if(wa<0||wb<0||wc<0)continue;float d=wa*a[2]+wb*b[2]+wc*c[2];if(d>z[y*w+x]){z[y*w+x]=d;o[y*w+x]=on[i];}}}}
