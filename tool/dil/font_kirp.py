#!/usr/bin/env python3
"""Japonca, Korece, Çince (Geleneksel) ve Tayca için oyunda kullanılan yazı tiplerini üretir (2026-12-13).

Nunito ve Baloo'da bu yazıların harfleri yok. Noto Sans JP/KR/TC/Thai (SIL OFL 1.1, Google Fonts) kalın (wght 700)
kesime sabitlenir ve harf kümesi daraltılır; tam aileler 10-12 MB, uygulama boyutu için kırpılır.
Küme: o dilin sözlüğünde (Resources/dil/<kod>.json) geçen her harf + ASCII + oyunun simgeleri + oyuncunun kendi adını
yazabilmesi için o yazının sık harfleri (Japonca: kana + JIS 1. düzey kanji; Korece: KS X 1001'in 2350 hece;
Çince: Big5 sık kullanılan 5401 harf; Tayca: tüm Tay bloğu). Sözlük değişince yeniden koş.

Kullanım: pip install fonttools; Google Fonts deposundan (raw.githubusercontent.com/google/fonts/main/ofl/...)
NotoSansJP.ttf, NotoSansKR.ttf, NotoSansTC.ttf, NotoSansThai.ttf (değişken sürümler) bir klasöre indir:
  python3 -I tool/dil/font_kirp.py <indirilen_klasör>
Çıktı: unity/BirdieSmash/Assets/Resources/fonts/dil/noto_<kod>.ttf
"""
import json, os, sys
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer
from fontTools import subset

KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources')
KAYNAK = {'ja': 'NotoSansJP.ttf', 'ko': 'NotoSansKR.ttf', 'zh': 'NotoSansTC.ttf', 'th': 'NotoSansThai.ttf'}
SIMGE = '·›‹★✓↗◆→←↑↓≈≤×−–—…•%+:/=~°№✕✔♪⚡①②③④⑤'

def kodlamadan(kodlama, ilk, son):
    """İki baytlı kodlamanın [ilk, son] aralığındaki harfleri (sık harf listesi bu standartların 1. düzeyidir)."""
    out = set()
    for b1 in range(ilk >> 8, (son >> 8) + 1):
        for b2 in range(0x40, 0xFF):
            k = (b1 << 8) | b2
            if k < ilk or k > son: continue
            try: out.add(bytes([b1, b2]).decode(kodlama))
            except UnicodeDecodeError: pass
    return out

def sik(kod):
    if kod == 'ja':
        s = {chr(c) for c in range(0x3040, 0x3100)} | {chr(c) for c in range(0x30A0, 0x3100)} | {chr(c) for c in range(0x3000, 0x3040)}
        return s | kodlamadan('shift_jis', 0x889F, 0x9872) | {chr(c) for c in range(0xFF01, 0xFF5F)}
    if kod == 'ko':
        return {c for c in kodlamadan('euc_kr', 0xB0A1, 0xC8FE) if '가' <= c <= '힣'} | {chr(c) for c in range(0x3131, 0x3190)}
    if kod == 'zh':
        return kodlamadan('big5', 0xA440, 0xC67E) | {chr(c) for c in range(0x3000, 0x3040)} | {chr(c) for c in range(0xFF01, 0xFF5F)}
    if kod == 'th':
        return {chr(c) for c in range(0x0E00, 0x0E80)}
    return set()

def sifir_bosluk(f):
    """U+200B için boş, sıfır genişlikli harf (2026-12-22, tool/dil/tay_kirilma.py Tayca sözcük aralarına koyar). Noto Sans Thai
    onu taşımıyor; maç içi IMGUI yazısı yedek listesi tanımadığından eksik harf kutu olarak çizilebilirdi."""
    from fontTools.ttLib.tables._g_l_y_f import Glyph
    cm = f.getBestCmap()
    if 0x200B in cm: return
    ad = 'uni200B'; sira = f.getGlyphOrder() + [ad]; f.setGlyphOrder(sira)
    f['glyf'].glyphs[ad] = Glyph(); f['glyf'].glyphOrder = sira; f['hmtx'].metrics[ad] = (0, 0)
    for t in f['cmap'].tables:
        if t.isUnicode(): t.cmap[0x200B] = ad
    f['maxp'].numGlyphs = len(sira)
    if 'hhea' in f: f['hhea'].numberOfHMetrics = len(f['hmtx'].metrics)

def simge_tasi(f, kaynak):
    """Noto Sans Thai'de ★ ✓ ◆ → ≈ ≤ gibi simgeler yok (2026-12-28): Japonca kopyadan (aynı aile, aynı 1000 birim) alınır.
    Menüde yedek liste buluyordu, maç içi yazının yedeği yok."""
    cf, ck, gk = f.getBestCmap(), kaynak.getBestCmap(), kaynak['glyf']; yeni = []
    f.getGlyphOrder(); f['glyf'].glyphs   # tablolar açılsın
    for c in SIMGE:
        if ord(c) in cf or ord(c) not in ck: continue
        g = gk[ck[ord(c)]]; assert not g.isComposite(), c
        yeni.append((c, 'uni%04X' % ord(c), g, kaynak['hmtx'][ck[ord(c)]]))
    if not yeni: return
    sira = f.getGlyphOrder() + [ad for _, ad, _, _ in yeni]; f.setGlyphOrder(sira); f['glyf'].glyphOrder = sira
    for c, ad, g, m in yeni:
        f['glyf'].glyphs[ad] = g; f['hmtx'].metrics[ad] = m
        for t in f['cmap'].tables:
            if t.isUnicode(): t.cmap[ord(c)] = ad
    f['maxp'].numGlyphs = len(sira)
    if 'hhea' in f: f['hhea'].numberOfHMetrics = len(f['hmtx'].metrics)

def main():
    kaynak = sys.argv[1]; hedef = os.path.join(KOK, 'fonts', 'dil'); os.makedirs(hedef, exist_ok=True)
    for kod, ad in KAYNAK.items():
        sozluk = json.load(open(os.path.join(KOK, 'dil', kod + '.json'), encoding='utf-8'))
        harf = set(''.join(sozluk.values())) | {chr(c) for c in range(0x20, 0x7F)} | set(SIMGE) | sik(kod)
        f = TTFont(os.path.join(kaynak, ad))
        if 'fvar' in f:
            eksen = {a.axisTag: a for a in f['fvar'].axes}
            sabit = {'wght': 700}
            if 'wdth' in eksen: sabit['wdth'] = 100
            f = instancer.instantiateVariableFont(f, sabit)
        sec = subset.Options(); sec.layout_features = ['*']; sec.name_IDs = ['*']; sec.notdef_outline = True
        sec.glyph_names = False; sec.hinting = False; sec.desubroutinize = True
        sb = subset.Subsetter(sec); sb.populate(unicodes=[ord(c) for c in harf]); sb.subset(f)
        if kod == 'th': sifir_bosluk(f); simge_tasi(f, TTFont(os.path.join(hedef, 'noto_ja.ttf')))   # ja önce üretilir
        cik = os.path.join(hedef, 'noto_' + kod + '.ttf'); f.save(cik)
        eksik = sorted(c for c in set(''.join(sozluk.values())) if ord(c) not in f.getBestCmap() and not c.isspace())
        print(kod, os.path.getsize(cik) // 1024, 'KB', 'sözlükte olup yazı tipinde olmayan:', ''.join(eksik) or 'yok')

if __name__ == '__main__':
    main()
