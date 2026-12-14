# Tüy dengesi ölçümü (2026-11-01, yasin: "hemen her şeyi alabilememesi lazım, bu tasarımı best practice şeklinde yap").
# Soru: ücretsiz oyuncu bir seviyeye geldiğinde kazandığı Tüy, o seviyede açılmış her şeyin ne kadarını alır?
# Varsayım (tahmin): 11 sayılık Kolay maç, %60 galibiyet, maç başına 1,5 görev, 5 mükemmel vuruş; günde 5 maç +
# günün ilk galibiyeti (+50) + günün maçı (+100, 2026-12-14 öncesi +40). Tek seferlik ödüller (kariyer basamağı, yıldız, antrenman) Sv 30'a
# kadar ~4.500 Tüy diye eklenir. Ödül formülü Core/Gear.cs Odul ile aynı.
# Kural: Tüy ve XP her maçta birlikte geldiği için oran oyun sıklığından bağımsızdır; dengeyi fiyatlar kurar.
# Hedef (F2P kozmetik ekonomisi yaygın uygulaması): güç ilerlemesinin (ekipman + yükseltme) tamamı oynayarak alınır;
# kozmetiklerin yalnız bir kısmı (~%30–45), oyuncu seçer. Paket Tüy'ü seviye kapısını aşmaz.
# 2026-12-14 (profil değerlendirmesi C6, yasin: "bu eksiklerin hepsini düzeltelim"): araç kataloğun yalnız 7 kategorisini
# sayıyordu; oyuncu modelleri, kol, bel ve ayak (~57.000 Tüy) sonradan eklendi ve ölçüme girmedi. Ayrıca ödüllü reklam
# (maç sonu +%50 Tüy, günde en çok 5, Core/OdulluReklam.cs) hiç sayılmıyordu. Artık KOZ bütün fiyatlı kategorileri sayar
# (kozmetik kategorisi eklenince KOZ'a da eklenir; aşağıdaki denetim unutulanı söyler) ve üç reklam senaryosu basılır:
# hiç izlemeyen, günde 2 izleyen, günün 5 hakkını da izleyen. Reklam yalnız 3. galibiyetten sonra ve taban Tüy >= 40 olan
# maçta çıkar; bu varsayımda her uygun maç galibiyet sayılır (üst sınır).
# Kullanım: python3 tool/ekonomi_denge.py
import json, math, os

KOK = os.path.join(os.path.dirname(__file__), 'veri')
JR = lambda v: int(math.floor(v + .5))
esik = lambda L: JR((100 + 60 * (L - 1) ** 1.35) / 10) * 10
YUK_FIYAT = [50, 110, 180, 290, 450, 680, 1000, 1450, 2100]; YUK_SV = [1, 2, 4, 6, 9, 12, 16, 20, 24]; YUVA = 6
KOZ = ('tipler', 'modeller', 'sac_model', 'sapka', 'sevinc', 'mac_sonu', 'yuz', 'sirt', 'kol', 'bel', 'ayak')
REKLAM = (0, 2, 5)
GUNLUK = json.load(open(os.path.join(KOK, 'gunluk.json')))['odul']['tuy']   # günde izlenen ödüllü reklam

def mac(won, f=2, zor=1, g=1.5, p=5):
    return ((40 if won else 15) * f + g * 15 + p) * zor, ((50 if won else 20) * f + g * 15 + p * 2) * zor

def sv_odul(L):
    return 0 if L < 2 or L > 30 else 40 if L % 5 else {5: 150, 10: 200, 15: 250, 20: 300, 25: 400, 30: 500}[L]

def main():
    g = json.load(open(os.path.join(KOK, 'gear.json')))['modeller']; k = json.load(open(os.path.join(KOK, 'karakter.json')))
    unutulan = [kk for kk, v in k.items() if isinstance(v, list) and any(isinstance(o, dict) and o.get('fiyat', 0) > 0 for o in v) and kk not in KOZ]
    if unutulan: print('UYARI: ölçüme girmeyen fiyatlı kategori:', ', '.join(unutulan))
    (tw, xw), (tl, xl) = mac(True), mac(False)
    gun_t = 5 * (.6 * tw + .4 * tl) + 50 + GUNLUK; gun_x = 5 * (.6 * xw + .4 * xl) + 30
    reklam_ek = math.floor(tw * .5 + .5)   # OdulluReklam.Ek, galibiyet tabanı
    xp = [0]; [xp.append(xp[-1] + esik(L)) for L in range(1, 30)]
    koz_top = sum(o['fiyat'] for kk in KOZ for o in k[kk])
    print('kozmetik katalog toplamı', koz_top, '· günlük ~%d Tüy · reklam başına +%d' % (gun_t, reklam_ek))
    for L in (5, 10, 15, 20, 25, 30):
        gun = xp[L - 1] / gun_x; tek = 4500 * L / 30 + sum(sv_odul(i) for i in range(2, L + 1))   # 2026-11-10 seviye ödülü (Gear.SvOdul)
        guc = sum(m['fiyat'] for v in g.values() for m in (v.values() if isinstance(v, dict) else v) if m.get('sv', 1) <= L)
        guc += YUVA * sum(f for f, s in zip(YUK_FIYAT, YUK_SV) if s <= L)
        koz = sum(o['fiyat'] for kk in KOZ for o in k[kk] if o.get('sv', 1) <= L)
        pay = []
        for r in REKLAM:
            kaz = gun * (gun_t + r * reklam_ek) + tek
            pay.append('%3.0f%%' % (100 * max(0, kaz - guc) / max(1, koz)))
        print('Sv %2d · %3.0f gün · kazanılan %6.0f · açık güç %6d · açık kozmetik %6d · güçten artan kozmetiğin payı (reklam 0/2/5): %s'
              % (L, gun, gun * gun_t + tek, guc, koz, ' / '.join(pay)))

if __name__ == '__main__':
    main()
