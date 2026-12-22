#!/usr/bin/env python3
"""Oyun metinlerinin dil sözlüklerini denetler ve yeni çevirileri ekler (2026-12-13, yasin: "dilleri şu anda iOS için
ekleyebiliriz"; çeviriyi Claude yaptı, yasin kartta "Claude çevirsin" seçti; OpenAI hesabında kredi yoktu).

Kaynak: Resources/tr_en.json + Lang.cs UNITY_EK (anahtar Türkçe, değer İngilizce). Sözlük: Resources/dil/<kod>.json
(anahtar Türkçe → çeviri). Oyunda karşılığı olmayan metin İngilizceye, o da yoksa Türkçeye düşer (Lang.Yukle).
Kullanım:
  python3 -I tool/dil/cevir.py denetle            # her dilde eksik/bozuk anahtarları ve eksik metinleri listeler
  python3 -I tool/dil/cevir.py eksik <kod>        # eksik metinleri {tr: en} JSON olarak basar (çeviriye verilir)
  python3 -I tool/dil/cevir.py ekle <kod> <json>  # {tr: çeviri} dosyasını sözlüğe ekler (denetimden geçenleri)
Yeni metin eklendiğinde: eksik → çevir → ekle. Yer tutucu ({0}) ve simge (· › ★ ✓ ↗ ◆) korunur.
"""
import json, os, re, sys, glob

KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets')
DIL = {'id': 'Indonesian (Bahasa Indonesia)', 'ms': 'Malay (Bahasa Melayu, Malaysia)', 'da': 'Danish',
       'ja': 'Japanese', 'ko': 'Korean', 'zh': 'Traditional Chinese (Taiwan, zh-Hant)', 'th': 'Thai'}
def kaynak():
    d = json.load(open(os.path.join(KOK, 'Resources', 'tr_en.json'), encoding='utf-8'))
    s = open(os.path.join(KOK, 'BirdieSmash', 'Game', 'Lang.cs'), encoding='utf-8').read()
    blk = s[s.index('UNITY_EK = new'):s.index('public static readonly string[] DILLER')]
    for k, v in re.findall(r'\{"((?:[^"\\]|\\.)*)","((?:[^"\\]|\\.)*)"\}', blk):
        k = k.replace('\\"', '"'); v = v.replace('\\"', '"'); d.setdefault(k, v)
    # yalnız oyunda geçen metin (eski HTML sözlüğünün kullanılmayan anahtarları İngilizceye düşer)
    src = ''
    for f in glob.glob(os.path.join(KOK, 'BirdieSmash', '**', '*.cs'), recursive=True):
        if os.sep + 'Editor' + os.sep in f or f.endswith('Lang.cs'): continue
        src += open(f, encoding='utf-8').read()
    # veri/*.json (karakter, stil, tur ...) adları da L.T'den geçer (2026-12-13: ilk turda kaçmıştı)
    for f in glob.glob(os.path.join(KOK, 'Resources', 'veri', '*.json')):
        src += open(f, encoding='utf-8').read()
    lits = set(re.findall(r'"((?:[^"\\]|\\.)*)"', src)); lits |= set(k for k, _ in re.findall(r'\{"((?:[^"\\]|\\.)*)","((?:[^"\\]|\\.)*)"\}', blk))
    out = {}
    for k, v in d.items():
        if re.search(r'\bms\b|fps|Simgeler|kurulum:|Çökme', k): continue
        if k in lits: out[k] = v; continue
        parts = [p for p in re.split(r'\{\d+\}', k) if len(p.strip()) > 2]
        if parts and all(any(p in l for l in lits) for p in parts): out[k] = v
    return out

def denetle(k, en, t):
    if set(re.findall(r'\{\d+\}', k)) != set(re.findall(r'\{\d+\}', t)): return 'yer tutucu'
    for c in '·›‹★✓↗◆':
        if (c in en) != (c in t): return 'simge ' + c
    if not t.strip(): return 'boş'
    return None

def yol(dil):
    return os.path.join(KOK, 'Resources', 'dil', dil + '.json')

def oku(dil):
    return json.load(open(yol(dil), encoding='utf-8')) if os.path.exists(yol(dil)) else {}

def yaz(dil, var, kay):
    var = {k: var[k] for k in kay if k in var}   # kaynak sırası, kullanılmayan anahtar düşer
    if dil == 'th':   # 2026-12-22: Tayca sözcük araları (U+200B), satır sözcük ortasından kırılmasın (tay_kirilma.py)
        try:
            sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from tay_kirilma import ayir
            var = {k: ayir(v) for k, v in var.items()}
        except ImportError: print('uyarı: pythainlp yok, Tayca sözcük araları eklenmedi (pip install pythainlp)', file=sys.stderr)
    os.makedirs(os.path.dirname(yol(dil)), exist_ok=True)
    with open(yol(dil), 'w', encoding='utf-8') as f:
        json.dump(var, f, ensure_ascii=False, indent=0); f.write('\n')
    return var

def main():
    kay = kaynak(); kom = sys.argv[1] if len(sys.argv) > 1 else 'denetle'
    if kom == 'eksik':
        var = oku(sys.argv[2])
        print(json.dumps({k: v for k, v in kay.items() if k not in var}, ensure_ascii=False, indent=0)); return
    if kom == 'ekle':
        dil = sys.argv[2]; var = oku(dil); yeni = json.load(open(sys.argv[3], encoding='utf-8'))
        for k, t in yeni.items():
            if k not in kay: print('kaynakta yok:', k, file=sys.stderr); continue
            h = denetle(k, kay[k], t)
            if h: print(dil, 'atlandı (' + h + '):', k, '→', t, file=sys.stderr); continue
            var[k] = t
        print(dil, len(yaz(dil, var, kay)), '/', len(kay)); return
    hata = 0
    for dil in DIL:
        var = oku(dil); eksik = [k for k in kay if k not in var]
        bozuk = [k for k, t in var.items() if k in kay and denetle(k, kay[k], t)]
        print(dil, len(var), '/', len(kay), 'eksik', len(eksik), 'bozuk', len(bozuk))
        for k in bozuk: print('  bozuk:', k, '→', var[k])
        hata += len(bozuk)
    sys.exit(1 if hata else 0)

if __name__ == '__main__':
    main()
