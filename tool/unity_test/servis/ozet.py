# Servis ölçümünün özeti: tür başına her ölçünün en küçük ve en büyük değeri.
import csv, glob, sys
R = [r for f in sorted(glob.glob(sys.argv[1] + '/*.csv')) for r in csv.DictReader(open(f)) if 'yuz' in r]
print(len(R), 'servis')
K = 'yuz mantarTel mantarOrta topUstGercek topUst dirsek bilekBuk bilekYan kafaHiz ayakKay cizgi kemik olay kafaYer kafaGovde elRaket raketKol bosKol fileFizik fileGorunen'.split()
for t in ('kisa', 'flick', 'yuksek', 'kisa_fh'):
    Q = [r for r in R if r['tur'] == t]
    if Q: print(t.ljust(8), len(Q), ' '.join('%s %g..%g' % (k, min(float(r[k]) for r in Q), max(float(r[k]) for r in Q)) for k in K))
