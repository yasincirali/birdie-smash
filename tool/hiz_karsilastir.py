#!/usr/bin/env python3
"""Hız denetimi: değişikliğin ekran turunu ana sürümünküyle karşılaştırır (2026-12-23, yasin: "sonradan yaptığımız hiçbir geliştirme
performansı etkilememeli"). Kural ve adımlar docs/performans.md'de; sınırlar yalnız burada durur (SINIR).

  python3 tool/hiz_karsilastir.py --ana r727 r728 --yeni r729          # ekran-sonuc dalından okur (gh gerekir)
  python3 tool/hiz_karsilastir.py --ana a/rapor.txt --yeni b/rapor.txt  # dosyadan
  python3 tool/hiz_karsilastir.py --sina                                # kendi sınaması

`ekran/kisa-hiz-*` (hiz; satırları) ve `ekran/kisa-perf-*` (akici, perf satırları) raporlarını okur. Birden çok ana koşu verilirse
ortancası alınır, aralarındaki oynama "gürültü" sayılır ve paya eklenir. Çıkış: 0 geçti, 1 geçmedi, 2 ölçüm eksik.
"""
import argparse, os, re, statistics, subprocess, sys

# (anahtar deseni, tavan, izinli artış %, izinli artış mutlak, tür). İki pay birlikte aşılırsa sorun sayılır (küçük sayılarda yüzde yanıltır).
# tür: "kapi" geçmezse birleşmez; "bak" yazılır, nedeni PR'a yazılmadan birleşmez (ms CI makinesinde oynar, tek başına kanıt değildir).
# Paylar aynı kodun üç koşusundan (r727, r728, r746): üçgen %1,1, ölçekli kare süresi %6, çöp %27, ayrılan bellek %5, işlem belleği %11 oynadı.
SINIR = [
    (r'^hata$', 0, 0, 0, 'kapi'),
    (r'^(ralli|agir|agir2|tekrar|oyna)\.ucgen$', None, 3, 5000, 'kapi'),
    (r'^(ralli|agir|agir2|tekrar|oyna)\.(cizim|setpass)$', None, 3, 10, 'kapi'),
    (r'^agir\.figur$', 95000, None, None, 'kapi'),
    (r'^urun\.', 60000, None, None, 'kapi'),      # tek ürün: tavan. Yenilenen ürün eskisinden ağır olabilir; toplam yükü agir.* ve ralli.* tutar
    (r'^urunuzak\.', 30000, None, None, 'kapi'),
    (r'^yerlesim\.', 0, None, None, 'kapi'),      # duran sayfa yeniden yerleşmez
    (r'^(ralli|agir|agir2|oyna)\.cop$', None, 35, 6144, 'kapi'),
    (r'^bellek\.(menu|ralli|agir)\.ayrilan$', None, 8, 15, 'kapi'),
    (r'^bellek\.(menu|ralli|agir)\.islem$', None, 12, 40, 'bak'),
    (r'^bellek\.tepe$', None, 10, 40, 'kapi'),
    (r'^sizinti\.', None, None, None, 'kapi'),
    (r'^boyut$', None, 0, 5, 'bak'),   # indirme boyu akıcılığı bozmaz: 5 MB'ı aşan artış yasin'e söylenir
    (r'^ikinci\..*\.en$', None, 30, 60, 'bak'),
    (r'^ilk\..*\.en$', None, 30, 300, 'bak'),
    (r'^(ralli|agir|agir2|tekrar|oyna)\.kare_p50$', None, 15, 0, 'bak'),
    (r'^(ralli|agir|agir2|oyna)\.kare_p95$', None, 25, 0, 'bak'),
    (r'^urun_(kurulum_(ort|en|ikinci)|yukleme_ort)$', None, 30, 5, 'bak'),
    (r'^acilis$', None, 20, 1, 'bak'),
]
SIZINTI = {'ayrilan': 4, 'doku': 8, 'ag': 12, 'malzeme': 20}   # 2. ile 6. maç arasında izinli artış (MB ya da adet)
OLCEKLI = re.compile(r'(\.kare_(p50|p95|en)|\.en|\.cagri|urun_(kurulum|yukleme)_\w+|^acilis)$')


def oku(ad):
    if os.path.exists(ad): return open(ad, encoding='utf-8').read()
    if not re.match(r'^r\d+$', ad): sys.exit(f'rapor yok: {ad}')
    p = subprocess.run(['gh', 'api', '-H', 'Accept: application/vnd.github.raw', f'repos/yasincirali/birdie-smash/contents/{ad}/rapor.txt?ref=ekran-sonuc'], capture_output=True, text=True)
    if p.returncode: sys.exit(f'{ad} okunamadı (tur bitti mi?): {p.stderr.strip()[:200]}')
    return p.stdout


def ayikla(metin):
    d, bitti = {}, False
    for s in metin.splitlines():
        if s.startswith('hiz;'):
            _, k, v, *b = s.split(';'); d[k] = float(v)
        elif s.startswith('hiz_bitti'): bitti = True
        elif m := re.match(r'akici yük (\S+) · üçgen (\d+) · köşe \S+ · çizim (\d+) · setpass (\d+).*?p50 ([\d.]+) p95 ([\d.]+)', s):
            k = {'ralli_hepsi': 'ralli'}.get(m[1], m[1]); d[k + '.ucgen'], d[k + '.cizim'], d[k + '.setpass'], d[k + '.kare_p50'], d[k + '.kare_p95'] = map(float, m.groups()[1:])
        elif m := re.match(r'akici takılma (\S+) · çağrı ([\d.]+) ms · en uzun kare ([\d.]+)', s):
            d['ilk.' + m[1] + '.cagri'], d['ilk.' + m[1] + '.en'] = float(m[2]), float(m[3])
        elif m := re.match(r'perf (\S+) · kare \d+ · dt ms p50 ([\d.]+) p95 ([\d.]+).*?GC kare başı ort (\d+)', s):
            d['perf.' + m[1] + '.kare_p50'], d['perf.' + m[1] + '.kare_p95'], d['perf.' + m[1] + '.cop'] = float(m[2]), float(m[3]), float(m[4])
        elif s.startswith('akici maç bitti'): bitti = True
    # makine hızı: ms değerleri değişmeyen küçük sahnenin süresine bölünür (perf turunda yoksa oyuncusuz maç sonu karesi)
    o = [d[k] for k in ('olcek.bas', 'olcek.ralli', 'olcek.son') if d.get(k)] or [d[k] for k in ('perf.mac_sonu_oyuncusuz.kare_p50',) if d.get(k)]
    d['_olcek'] = statistics.median(o) if o else 0
    for k in SIZINTI:
        a, b = d.get(f'bellek.tur2.{k}'), d.get(f'bellek.tur6.{k}')
        if a is not None and b is not None: d['sizinti.' + k] = b - a
    return d, bitti


def karsilastir(anaL, yeni):
    ana, gur = {}, {}
    ref = anaL[0]['_olcek']
    def norm(d, k): return d[k] * (ref / d['_olcek']) if OLCEKLI.search(k) and ref and d['_olcek'] else d[k]
    for k in set().union(*anaL):
        v = [norm(d, k) for d in anaL if k in d]; ana[k] = statistics.median(v); gur[k] = max(v) - min(v)
    sonuc = []
    for k in sorted(set(yeni) | set(ana)):
        s = next((x for x in SINIR if re.search(x[0], k)), None)
        if s is None: continue
        _, tavan, yuzde, mutlak, tur = s
        if k not in yeni:
            sonuc.append(('kapi' if not k.startswith('urun') else 'bilgi', k, ana[k], None, 'yeni koşuda yok')); continue
        y = norm(yeni, k)
        if k.startswith('sizinti.'):
            pay = SIZINTI[k.split('.')[1]]; a = ana.get(k)
            if y > pay and (a is None or y > a + pay / 2): sonuc.append((tur, k, a, y, f'maç aç kapat {pay:g}\'den çok bırakıyor'))
            else: sonuc.append(('gecti', k, a, y, ''))
            continue
        a = ana.get(k); neden = ''
        if tavan is not None and y > tavan and (a is None or y > a): neden = f'tavan {tavan:g}'
        if a is not None and yuzde is not None and y - a > a * yuzde / 100 + gur[k] and y - a > mutlak + gur[k]: neden = (neden + ' · ' if neden else '') + f'artış payı %{yuzde} aşıldı' + (f' (ana koşular arası oynama {gur[k]:.0f})' if gur[k] else '')
        sonuc.append((tur if neden else 'gecti', k, a, y, neden))
    return sonuc


def yaz(sonuc, hepsi):
    f = lambda v: '-' if v is None else f'{v:,.0f}'.replace(',', '.') if abs(v) >= 100 else f'{v:.1f}'
    sira = {'kapi': 0, 'bak': 1, 'bilgi': 2, 'gecti': 3}; ad = {'kapi': 'GEÇMEDİ', 'bak': 'BAK', 'bilgi': 'bilgi', 'gecti': 'geçti'}
    onemli = re.compile(r'^(ralli|agir|agir2|tekrar|oyna)\.(ucgen|cizim|cop)$|^agir\.figur$|^bellek\.(ralli\.ayrilan|tepe)$|^boyut$|^hata$|^sizinti\.|^yerlesim_dongu$')
    for t, k, a, y, n in sorted(sonuc, key=lambda x: (sira[x[0]], x[1])):
        if t == 'gecti' and not hepsi and not onemli.search(k): continue
        fark = '' if a in (None, 0) or y is None else f'{(y - a) / a * 100:+.1f}%'
        print(f'{ad[t]:8} {k:34} {f(a):>11} → {f(y):>11} {fark:>8}  {n}')
    u = [(y - a, k, a, y) for t, k, a, y, n in sonuc if k.startswith('urun.') and a and y]
    if u:
        u.sort(reverse=True); print(f'\nÜrünler (figürle birlikte, ayrıntılı ağ): ortalama {sum(x[0] for x in u) / len(u):+,.0f} üçgen · en çok artan: '.replace(',', '.') + ', '.join(f'{k[5:]} {f(a)} → {f(y)}' for d, k, a, y in u[:6] if d > 0))
    k = sum(x[0] == 'kapi' for x in sonuc); b = sum(x[0] == 'bak' for x in sonuc)
    print(f'\nSonuç: {"GEÇMEDİ" if k else "GEÇTİ"} · {k} kapı sorunu · {b} bakılacak · {len(sonuc)} ölçüm')
    return 1 if k else 0


def sina():
    def r(u, ek='', ms=100, o=10): return f'hiz;hata;0;adet\nhiz;ralli.ucgen;{u};adet\nhiz;ralli.kare_p50;{ms};ms\nhiz;olcek.bas;{o};ms\nhiz;bellek.tur2.doku;100;adet\nhiz;bellek.tur6.doku;101;adet\n{ek}\nhiz_bitti'
    k = lambda a, y: {x[1]: x[0] for x in karsilastir([ayikla(i)[0] for i in a], ayikla(y)[0])}
    assert k([r(600000)], r(610000))['ralli.ucgen'] == 'gecti'                       # %1,7
    assert k([r(600000)], r(640000))['ralli.ucgen'] == 'kapi'                        # %6,7
    assert k([r(600000), r(630000)], r(640000))['ralli.ucgen'] == 'gecti'            # gürültü payı
    assert k([r(600000)], r(600000, ms=200, o=20))['ralli.kare_p50'] == 'gecti'      # iki kat yavaş makine
    assert k([r(600000)], r(600000, ms=200))['ralli.kare_p50'] == 'bak'              # gerçekten yavaş
    assert k([r(600000)], r(600000, 'hiz;bellek.tur6.doku;160;adet'))['sizinti.doku'] == 'kapi'
    assert k([r(600000)], r(600000, 'hiz;hata;2;adet'))['hata'] == 'kapi'
    assert k([r(600000)], r(600000, 'hiz;urun.sapka.yeni;90000;adet'))['urun.sapka.yeni'] == 'kapi'
    assert k([r(600000, 'hiz;urun.sapka.a;40000;adet')], r(600000, 'hiz;urun.sapka.a;55000;adet'))['urun.sapka.a'] == 'gecti'
    assert k([r(600000, 'hiz;yerlesim.390x845.oyna;0;adet')], r(600000, 'hiz;yerlesim.390x845.oyna;16;adet'))['yerlesim.390x845.oyna'] == 'kapi'
    d, b = ayikla('akici yük ralli_hepsi · üçgen 961972 · köşe 698766 · çizim 738 · setpass 631 · perf ralli_hepsi · kare 119 · dt ms p50 1023.1 p95 1185.8\nakici maç bitti True'); assert b and d['ralli.ucgen'] == 961972 and d['ralli.kare_p95'] == 1185.8
    print('sınama tamam')


if __name__ == '__main__':
    p = argparse.ArgumentParser(); p.add_argument('--ana', nargs='+'); p.add_argument('--yeni'); p.add_argument('--hepsi', action='store_true'); p.add_argument('--sina', action='store_true'); a = p.parse_args()
    if a.sina: sina(); sys.exit(0)
    if not a.ana or not a.yeni: p.error('--ana ve --yeni gerekli')
    L = [ayikla(oku(x)) for x in a.ana]; y = ayikla(oku(a.yeni))
    for ad, (d, b) in list(zip(a.ana, L)) + [(a.yeni, y)]:
        if not b: print(f'UYARI: {ad} turu sonuna gelmemiş (çökme ya da süre sınırı); player.log\'a bakın')
    if not y[1] or not any(b for _, b in L): sys.exit(2)
    sys.exit(yaz(karsilastir([d for d, b in L if b], y[0]), a.hepsi))
