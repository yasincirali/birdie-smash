#!/usr/bin/env python3
"""Tayca metinlere sözcük araları koyar (2026-12-22, ekran turu r506 yazı taşmaları).

Tayca sözcükler arasında boşluk yazmaz. Unity'nin yazı dizgici (UI Toolkit, TextCore) satırı yalnız boşlukta, tireden sonra ve
sıfır genişlikli boşlukta (U+200B) kırar; sözlük desteği yok. Boşluksuz uzun Tayca cümle tek sözcük sayılıp harf ortasından
bölünüyordu (Antrenman dril açıklamaları, Dolap'taki "ไม่ใส่เครื่องประดับ" kartı). Bu betik her Tayca harf dizisini pythainlp
(newmm, sözlüklü) ile sözcüklere ayırıp aralara U+200B koyar. Görünmez; yalnız satır nerede kırılabilir, onu söyler.
noto_th.ttf'de U+200B'nin boş, sıfır genişlikli bir harfi var (font_kirp.py ekler), maç içi (IMGUI) yazı da kutu çizmez.

Kullanım: pip install pythainlp; python3 -I tool/dil/tay_kirilma.py   (Resources/dil/th.json yerinde güncellenir)
Tekrar koşmak zararsız: var olan aralar silinip yeniden konur. Sözlük satır biçimi ve anahtar sırası değişmez.
cevir.py th sözlüğüne yazarken bunu kendiliğinden uygular.
"""
import json, os, re, sys

ZW = '\u200b'
TAY = re.compile('[\u0e00-\u0e7f]+')
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'unity', 'BirdieSmash', 'Assets', 'Resources', 'dil', 'th.json')

def ayir(metin):
    from pythainlp.tokenize import word_tokenize
    metin = metin.replace(ZW, '')
    return TAY.sub(lambda m: ZW.join(t for t in word_tokenize(m.group(0), engine='newmm', keep_whitespace=False) if t), metin)

def main():
    yol = sys.argv[1] if len(sys.argv) > 1 else KOK
    satirlar = open(yol, encoding='utf-8').read().split('\n'); n = 0
    for i, s in enumerate(satirlar):
        # Biçim: indent=0 json.dump, satır başına bir çift: "anahtar": "değer",
        m = re.match(r'^("(?:[^"\\]|\\.)*"): ("(?:[^"\\]|\\.)*")(,?)$', s)
        if not m: continue
        v = json.loads(m.group(2)); y = ayir(v)
        if y != v: satirlar[i] = m.group(1) + ': ' + json.dumps(y, ensure_ascii=False) + m.group(3); n += 1
    metin = '\n'.join(satirlar); json.loads(metin)   # bozulmadığını doğrula
    open(yol, 'w', encoding='utf-8').write(metin)
    print('th.json:', n, 'satır güncellendi')

if __name__ == '__main__':
    main()
