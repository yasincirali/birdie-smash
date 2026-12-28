#!/usr/bin/env python3
"""Yazı tipinde olmayan harf kapısı (2026-12-28).

Çincede dört yazı sadeleştirilmiş harfle yazılmıştı; Noto kopyası geleneksel Çince olduğu için ekranda boş kutu çıkıyordu
("巡回□"). Bu denetim oyunda yazılan her harfin bir yazı tipinde olduğunu doğrular, yoksa kırmızı.

  · Asya dilleri (ja, ko, zh, th): sözlükteki her harf dilin KENDİ Noto kopyasında olmalı. Maç içi yazının (IMGUI) yedek
    listesi yok; menüde de Çince bir harfin Japonca kopyadan gelmesi yanlış biçim demek.
  · Öteki diller ve koddaki sabit yazılar: harf Nunito'da ya da menünün yedek listesinde (Lang.YedekKur) olmalı.
  · CIZILEN: menünün yazı tiplerinde olmayan ama koda bilerek konan maç içi işaretler. ✗ ○ ● ▸ ▶ simge olarak ya da
    varsayılan yazı tipiyle çizilir (Hud.OnekSimge, Hud.Glif); ☆ yalnız rapor metninde; ▲ ▼ (dereceli maç sonu) yedekten
    geliyor, ekran turunda kutu çıkmadı (r1411, dört dil, üç boy). Yeni bir işaret eklemeden önce nasıl çizildiğine bak.

Ek paket istemez (cmap burada okunur). Kullanım: python3 tool/dil/harf_kapi.py
Kırmızıysa: çeviriyi düzelt; harf doğruysa tool/dil/font_kirp.py ile yazı tipini yeniden üret.
"""
import glob, json, os, re, struct, sys

KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets')
ASYA = ('ja', 'ko', 'zh', 'th')
CIZILEN = set('✗○●☆▲▼▸▶')

def harfler(yol):
    """Yazı tipinin taşıdığı kod noktaları (cmap biçim 4 ve 12)."""
    b = open(yol, 'rb').read(); out = set()
    n = struct.unpack('>H', b[4:6])[0]
    cm = next(struct.unpack('>I', b[12 + i * 16 + 8:12 + i * 16 + 12])[0] for i in range(n) if b[12 + i * 16:12 + i * 16 + 4] == b'cmap')
    for i in range(struct.unpack('>H', b[cm + 2:cm + 4])[0]):
        plat, _, off = struct.unpack('>HHI', b[cm + 4 + i * 8:cm + 12 + i * 8]); t = cm + off
        if plat not in (0, 3): continue
        bicim = struct.unpack('>H', b[t:t + 2])[0]
        if bicim == 12:
            for g in range(struct.unpack('>I', b[t + 12:t + 16])[0]):
                a, z, ilk = struct.unpack('>III', b[t + 16 + g * 12:t + 28 + g * 12])
                out.update(c for c in range(a, z + 1) if ilk + c - a)
        elif bicim == 4:
            s = struct.unpack('>H', b[t + 6:t + 8])[0] // 2; p = t + 14
            son = struct.unpack('>%dH' % s, b[p:p + 2 * s]); bas = struct.unpack('>%dH' % s, b[p + 2 * s + 2:p + 4 * s + 2])
            fark = struct.unpack('>%dH' % s, b[p + 4 * s + 2:p + 6 * s + 2]); ro = p + 6 * s + 2
            kay = struct.unpack('>%dH' % s, b[ro:ro + 2 * s])
            for k in range(s):
                for c in range(bas[k], son[k] + 1):
                    if c == 0xFFFF: continue
                    if kay[k] == 0: g = (c + fark[k]) & 0xFFFF
                    else:
                        q = ro + 2 * k + kay[k] + 2 * (c - bas[k]); g = struct.unpack('>H', b[q:q + 2])[0]
                        if g: g = (g + fark[k]) & 0xFFFF
                    if g: out.add(c)
    return out

def eksik(metin, kume):
    return sorted({c for c in metin if ord(c) not in kume and not c.isspace() and ord(c) >= 32})

LIT = re.compile(r'//[^\n]*|/\*.*?\*/|@"((?:[^"]|"")*)"|"((?:\\.|[^"\\\n])*)"|\'((?:\\.|[^\'\\\n]))\'', re.S)

def koddaki(yol):
    """Dosyadaki dizgi ve harf sabitleri: (satır, metin). Yorumlar atlanır, \\uXXXX açılır."""
    s = open(yol, encoding='utf-8').read()
    for m in LIT.finditer(s):
        t = m.group(1) or m.group(2) or m.group(3)
        if t: yield s.count('\n', 0, m.start()) + 1, re.sub(r'\\u([0-9a-fA-F]{4})', lambda u: chr(int(u.group(1), 16)), t)

def main():
    f = os.path.join(KOK, 'Resources', 'fonts'); hata = []
    nunito = set.intersection(*(harfler(p) for p in glob.glob(os.path.join(f, 'Nunito-*.ttf'))))
    noto = {k: harfler(os.path.join(f, 'dil', 'noto_%s.ttf' % k)) for k in ASYA}
    menu = nunito.union(*noto.values()); say = 0
    for p in sorted(glob.glob(os.path.join(KOK, 'Resources', 'dil', '*.json'))) + [os.path.join(KOK, 'Resources', 'tr_en.json')]:
        kod = os.path.basename(p)[:-5]; kume = noto.get(kod, menu)
        for a, v in json.load(open(p, encoding='utf-8')).items():
            if not isinstance(v, str): continue
            say += 1; e = eksik(v, kume)
            if e: hata.append('%s · %s · "%s" → "%s"' % (kod, ' '.join('%s U+%04X' % (c, ord(c)) for c in e), a[:60], v[:60]))
    for ust in ('Core', 'Game'):
        for p in sorted(glob.glob(os.path.join(KOK, 'BirdieSmash', ust, '**', '*.cs'), recursive=True)):
            if os.path.basename(p).startswith('EkranTuru'): continue   # ekran turunun raporu, oyuncu görmez
            for satir, t in koddaki(p):
                say += 1; e = [c for c in eksik(t, menu) if c not in CIZILEN]
                if e: hata.append('%s:%d · %s · "%s"' % (os.path.relpath(p, KOK), satir, ' '.join('%s U+%04X' % (c, ord(c)) for c in e), t[:60]))
    for h in hata: print('YAZI TİPİNDE YOK  ' + h)
    print('harf kapısı: %d yazı, %d eksik' % (say, len(hata))); return 1 if hata else 0

if __name__ == '__main__':
    sys.exit(main())
