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
# 2026-12-20 görev sandığı (Core/GorevSandik, öneri #7): biten her görev sandığa bir çentik, KAPASITE görevde bir sandık; içinde
# fiyatı FIYAT_TAVAN'a kadar, seviyesi gelmiş, sahip olunmayan bir kozmetik (yoksa SANDIK_TUY). Sandık eşyası Tüy değil, ama
# kozmetik payına doğrudan girer: oyuncunun Tüy ile almadan sahip olduğu katalog değeri. Satır "sandıkla" payını basar;
# SECENEK üç ayarı yan yana koyar; yasin 20 Ara ilkini seçti ("12 görev, 300 Tüy").
# Kullanım: python3 tool/ekonomi_denge.py
import json, math, os

KOK = os.path.join(os.path.dirname(__file__), 'veri')
JR = lambda v: int(math.floor(v + .5))
esik = lambda L: JR((100 + 60 * (L - 1) ** 1.35) / 10) * 10
YUK_FIYAT = [50, 110, 180, 290, 450, 680, 1000, 1450, 2100]; YUK_SV = [1, 2, 4, 6, 9, 12, 16, 20, 24]; YUVA = 6
KOZ = ('tipler', 'modeller', 'sac_model', 'sapka', 'sevinc', 'mac_sonu', 'yuz', 'sirt', 'kol', 'bel', 'ayak', 'biyik')
REKLAM = (0, 2, 5)
SECENEK = ((12, 300, 200), (10, 400, 250), (15, 250, 150))   # (KAPASITE, FIYAT_TAVAN, SANDIK_TUY); ilk = Core'daki (yasin onayı)
SANDIK_KAT = ('sac_model', 'sapka', 'yuz', 'sevinc', 'mac_sonu', 'sirt', 'kol', 'bel', 'ayak', 'biyik')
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

def sandik(k, kap, tavan, stuy, gun_x, xp, g=1.5):
    """Seviye başına sandıktan gelen katalog değeri (eşya fiyatı ya da Tüy). Seçim: uygun eşyalar fiyat sırasıyla dönüşümlü (Core
    karması dağınık seçer; ortalaması uygun kümenin ortalamasına yakın, burada belirlenimli yaklaşık)."""
    sev = {o['id'] for o in k['sevinc']}
    havuz = [(o.get('sv', 1), o['fiyat'], kk + ':' + o['id']) for kk in SANDIK_KAT for o in k[kk]
             if 0 < o.get('fiyat', 0) <= tavan and not (kk == 'mac_sonu' and o['id'] in sev)]
    alinan = set(); toplam = 0; out = {}; acilan = 0; gun_gorev = 5 * g
    for L in range(1, 31):
        gun = xp[L - 1] / gun_x; hedef = int(gun * gun_gorev / kap)
        while acilan < hedef:
            L_an = 1
            while L_an < 30 and xp[L_an] / gun_x * gun_gorev / kap <= acilan: L_an += 1   # o sandık açıldığında oyuncunun seviyesi
            uy = sorted(h for h in havuz if h[0] <= L_an and h[2] not in alinan)
            if uy: sec = uy[(acilan * 7) % len(uy)]; alinan.add(sec[2]); toplam += sec[1]
            else: toplam += stuy
            acilan += 1
        out[L] = (acilan, toplam)
    return out

def sandik_tablo():
    k = json.load(open(os.path.join(KOK, 'karakter.json'))); g = json.load(open(os.path.join(KOK, 'gear.json')))['modeller']
    (tw, xw), (tl, xl) = mac(True), mac(False)
    gun_t = 5 * (.6 * tw + .4 * tl) + 50 + GUNLUK; gun_x = 5 * (.6 * xw + .4 * xl) + 30; reklam_ek = math.floor(tw * .5 + .5)
    xp = [0]; [xp.append(xp[-1] + esik(L)) for L in range(1, 30)]
    for kap, tavan, stuy in SECENEK:
        s = sandik(k, kap, tavan, stuy, gun_x, xp)
        print('görev sandığı %d görev · eşya ≤ %d · yoksa %d Tüy%s' % (kap, tavan, stuy, ' (Core varsayılanı)' if (kap, tavan, stuy) == SECENEK[0] else ''))
        for L in (5, 10, 20, 30):
            gun = xp[L - 1] / gun_x; tek = 4500 * L / 30 + sum(sv_odul(i) for i in range(2, L + 1))
            guc = sum(m['fiyat'] for v in g.values() for m in (v.values() if isinstance(v, dict) else v) if m.get('sv', 1) <= L) + YUVA * sum(f for f, sv in zip(YUK_FIYAT, YUK_SV) if sv <= L)
            koz = sum(o['fiyat'] for kk in KOZ for o in k[kk] if o.get('sv', 1) <= L); n, deg = s[L]
            pay = ['%3.0f%%' % (100 * (max(0, gun * (gun_t + r * reklam_ek) + tek - guc) + deg) / max(1, koz)) for r in REKLAM]
            print('  Sv %2d · %3d sandık · değer %6d · günlük ~%3.0f · sandıkla kozmetik payı (reklam 0/2/5): %s' % (L, n, deg, deg / max(1, gun), ' / '.join(pay)))

if __name__ == '__main__':
    main()
    sandik_tablo()
