// Rekabet sahnesinin yönetmeni (2026-12-22, yasin: "Oyna sayfasında oyuncumuz ve rakip büyük rekabeti yansıtacak cool ve
// birbirlerini sinir eden bir sahne göstermeli"). Afiş figürleri (Afis) buradan sürülür; bedeni PlayerViewRekabet.cs çizer.
//
// Kurgu: iki figür karşı karşıya, dik dik bakışır (bekleme). Birkaç saniyede bir atışma oynar: biri kışkırtır, öteki sinirlenir,
// karşılık verir, sahne yeniden bakışmaya döner. Atışma bir satır listesidir: (saniye, kim, duruş). Aynı atışma arka arkaya
// gelmez; çoğunda açan taraf dönüşümlüdür. Rakibin kişiliği (stil kimliği) hangi atışmaları açtığını, neye nasıl kızdığını seçer:
//   Blaze (smasci) çabuk parlar, tepinir · Rocco (duvar) hiç tınmaz, esner · Mika (file) muzip, dil çıkarır · Nova yerinde
//   duramaz, raketle meydan okur · Vex sinsi, sahte smaçla korkutur · Aria seni taklit eder.
// Üretilmiş rakipler tarzlarının (st.id) kişiliğini taşır. Çevrimiçi ve kişiliği bilinmeyen rakip dengeli karışım oynar.
// Satılık hareketler (Dolap sevinçleri) senin figüründe kendiliğinden oynamaz (13 Kas kuralı): buradaki duruşların hiçbiri
// satılık değildir. Mizah oyuncak tarzı: el işareti olarak yalnız raketle ya da avuçla gösterme, "gözüm üstünde" ve alkış var.
// Hareketi azalt: tek, sakin, karşı karşıya duruş; hiçbir şey kımıldamaz.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public class Rekabet
    {
        // ---- yüzler ----
        static readonly Ifade DIKBAK = new Ifade { kisik = .45f, cat = .55f, dis = .0f }, UKALA = new Ifade { kisik = .35f, kasSag = .8f, siritSol = .7f }, OFKE_Y = new Ifade { cat = 1, kisik = .35f, dis = .9f },
            GULEN = new Ifade { kisik = .9f, gulus = 1, ac = .8f, kasSol = .4f, kasSag = .4f }, KORKU = new Ifade { kirp = 1, uzgun = .7f, dis = .8f }, SASKIN = new Ifade { iri = 1, kasSol = 1, kasSag = 1, sas = .8f },
            BAGIRAN = new Ifade { cat = 1, bagir = 1, kisik = .2f }, SIKILMIS = new Ifade { kisik = .7f, bakDik = .7f, buk = .5f }, ESNEYEN = new Ifade { kirp = .95f, ac = 1, kasSol = .7f, kasSag = .7f }, KIBIR = new Ifade { kirp = .9f, buk = .35f, kasSol = .5f, kasSag = .5f },
            TUTAN = new Ifade { cat = .8f, yanak = 1, kisik = .3f }, MUZIP = new Ifade { gulus = .8f, siritSag = .4f, kasSol = .7f }, DILLI = new Ifade { dil = 1, kisik = .4f, gulus = .5f, kasSag = .6f };

        // ---- duruşlar (ölçü birimi ve kanallar: Durus) ----
        static readonly Durus
            // bekleme: karşı karşıya, ağırlık önde, çene yukarıda, raket yanda hazır
            DIK = new Durus().Kalca(.03f, -.035f, .04f).Govde(7, -4, 0).Bas(-3, 0, 3).Sol(-.3f, -.76f, .05f).El(.9f).Sag(.3f, -.42f, .42f).Raket(.12f, .95f, .18f).Omuz(3).Dirsek(1, -.9f, -.2f).Yuz(DIKBAK),
            // raket omuzda, sol el belde, geriye yaslı: umursamaz ve havalı
            OMUZ = new Durus().Kalca(.075f, -.01f, -.03f).Govde(-7, 6, 0).Bas(-6, 0, -5).Sag(.1f, .02f, .3f).Dirsek(1, -.5f, -.1f).Raket(.35f, .75f, -.75f).Sol(-.2f, -.64f, .02f).SolDirsek(-1, 0, -.55f).El(.75f).Ayak(-.05f, .1f, -14, .02f, -.08f, 24).Yuz(UKALA),
            // kollar kavuşuk: tınmaz
            KAVUS = new Durus().Kalca(-.02f, -.005f, -.02f).Govde(-4, 0, 0).Bas(-4, 0, 0).Sag(-.1f, -.34f, .4f, 1).Dirsek(.5f, -1, .2f).Sol(.12f, -.27f, .46f, 1).SolDirsek(-.5f, -1, .2f).Raket(-.5f, .85f, .1f).El(.6f).Ayak(-.04f, .02f, -14, .04f, -.02f, 14).Yuz(UKALA),
            // raketi uzatıp meydan okur
            UZAT = new Durus().Kalca(.0f, -.05f, .09f).Govde(9, -20, 0).Bas(0, 6, 3).Sag(.08f, -.12f, .62f).Dirsek(.7f, -1, 0).Raket(-.1f, -.3f, .95f).Sol(-.32f, -.58f, -.22f).El(.95f).Ayak(-.03f, -.06f, -16, .03f, .18f, 6).Yuz(DIKBAK),
            // sahte smaç: kur, vurur gibi yap, dur
            KUR = new Durus().Kalca(.08f, -.07f, -.1f).Govde(-13, 26, 4).Bas(-8, -10, 0).Sag(.4f, .42f, -.28f).Dirsek(1, .25f, -.35f).Raket(.25f, .75f, -.7f).Sol(-.12f, .72f, .5f).SolDirsek(-1, -.3f, 0).El(.1f).Ayak(-.02f, .14f, -8, .03f, -.2f, 38).Yuz(BAGIRAN).Hiz(1.25f),
            SAVUR = new Durus().Kalca(-.03f, -.06f, .15f).Govde(17, -20, -4).Bas(-6, 8, 0).Sag(.3f, .3f, .72f).Dirsek(1, 0, 0).Raket(-.12f, .82f, .56f).Sol(-.2f, -.4f, .1f).El(.8f).Ayak(-.02f, .16f, -8, .03f, -.08f, 30).Yuz(BAGIRAN).Hiz(2.1f),
            // irkilme: geri kaç, raketi siper et, gözler sımsıkı
            IRKIL = new Durus().Kalca(.05f, -.17f, -.17f).Govde(12, 14, -6).Bas(8, 12, 8, .7f).Omuz(16).Sag(.3f, .5f, .42f).Dirsek(1, -.4f, 0).Raket(-.55f, .7f, .15f).Sol(-.12f, .66f, .36f).SolDirsek(-1, -.3f, .1f).El(.05f).Ayak(-.04f, -.1f, -20, .05f, -.34f, 26).Yuz(KORKU).Hiz(2.3f),
            GOZUCU = new Durus(IRKIL).Kalca(.03f, -.12f, -.14f).Bas(6, 6, 10, .9f).Sag(.32f, .1f, .42f).Sol(-.1f, -.2f, .5f).Yuz(new Ifade { kirp = .0f, iri = .7f, uzgun = .5f, sas = .3f, kasSol = 1 }).Hiz(1.1f),
            // kahkaha: karnını tutar, omuzlar sekerek
            GUL = new Durus().Kalca(.03f, -.09f, -.07f).Govde(19, 8, 3).Bas(-12, 6, 6, .55f).Omuz(9).Sol(.12f, -.5f, .36f, .7f).SolDirsek(-1, -.3f, .1f).El(.35f).Sag(.36f, -.36f, .4f).Raket(.55f, .75f, .1f).Acik(.75f).Dirsek(1, -.9f, -.2f).Yuz(GULEN),
            GULGOSTER = new Durus().Kalca(.02f, -.09f, .03f).Govde(16, 12, 0).Bas(-6, 0, 8).Omuz(6).Sol(.02f, -.02f, .88f).SolDirsek(-.8f, -1, 0).El(.95f, .02f, .95f).Sag(.4f, -.36f, .3f).Raket(.65f, .7f, 0).Acik(.45f).Dirsek(1, -.9f, -.3f).Yuz(GULEN),
            // farkına varma → köpürme
            DONUS = new Durus().Kalca(.0f, .0f, -.05f).Govde(-3, 0, 0).Bas(-2, 0, 0).Sag(.34f, -.4f, .4f).Sol(-.32f, -.7f, .04f).El(.2f).Dirsek(1, -.9f, -.2f).Raket(.55f, .75f, .1f).Yuz(SASKIN).Hiz(1.5f),
            KOPUR = new Durus().Kalca(.0f, -.05f, .05f).Govde(16, 0, 0).Bas(6, 0, 0).Omuz(18).Sag(.36f, -.34f, .4f).Dirsek(1, -.7f, -.4f).Raket(.25f, .85f, .25f).Sol(-.36f, -.68f, -.02f).SolDirsek(-1, .1f, -.6f).El(1).Yuz(OFKE_Y),
            BAGIR = new Durus(KOPUR).Kalca(-.02f, -.07f, .16f).Govde(23, 0, 0).Bas(-15, 0, 0).Sag(.42f, -.24f, .34f).Sol(-.46f, -.46f, -.3f).Ayak(-.02f, .18f, -10, .03f, -.06f, 16).Dirsek(1, -.6f, -.4f).Raket(.45f, .8f, .05f).Yuz(BAGIRAN).Hiz(1.3f),
            // burun buruna: bir adım öne, alın alına
            BURUN = new Durus().Kalca(.0f, -.05f, .3f).Govde(17, 0, 0).Bas(-7, 0, 5).Omuz(8).Sag(.42f, -.36f, .22f).Dirsek(1, -.7f, -.6f).Raket(.6f, .75f, -.05f).Sol(-.36f, -.62f, -.2f).SolDirsek(-1, 0, -.7f).El(1).Ayak(-.02f, .42f, -10, .03f, .1f, 18).Yuz(OFKE_Y).Hiz(1.1f),
            // "gözüm üstünde": iki parmak önce kendi gözüne, sonra rakibe
            GOZ1 = new Durus().Kalca(.02f, -.03f, .04f).Govde(6, 6, 0).Bas(4, 0, 0).Sol(-.12f, -.2f, .36f, 0, 1).SolDirsek(-.3f, -1, .25f).El(1, .1f, .1f).Sag(.34f, -.46f, .36f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(DIKBAK).Hiz(1.2f),
            GOZ2 = new Durus().Kalca(.0f, -.04f, .08f).Govde(9, 14, 0).Bas(2, 0, 3).Sol(.04f, .1f, .92f).SolDirsek(-.7f, -1, 0).El(1, .03f, .03f).Sag(.34f, -.46f, .36f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(new Ifade { kisik = .7f, cat = .6f, siritSag = .3f }).Hiz(1.25f),
            // sırt dönme: kollar kavuşuk, burun havada
            SIRT = new Durus(KAVUS).Don(-62, -6).Govde(-7, -8, 0).Bas(-14, -22, 0, 0).Yuz(KIBIR).Ayak(-.02f, .02f, -8, .04f, -.04f, 12),
            SIRT_BEN = new Durus(SIRT).Don(66, 6).Govde(-7, 8, 0).Bas(-14, 20, 0, 0).Yuz(KIBIR),   // dönüş hep kameraya doğru: yüz görünür
            // raketler havada çapraz: dövüş afişi
            CAPRAZ = new Durus().Kalca(.0f, -.07f, .1f).Govde(8, -16, 0).Bas(-2, 4, 3).Sag(.02f, -.1f, .7f).Dirsek(.9f, -1, 0).Raket(-.06f, .8f, .6f).Sol(-.36f, -.6f, -.2f).SolDirsek(-1, 0, -.7f).El(1).Ayak(-.02f, .26f, -12, .03f, -.1f, 20).Yuz(OFKE_Y),
            // yandan bakmaya çalışma
            UZAN = new Durus().Kalca(-.07f, -.07f, .12f).Govde(10, 0, 17).Bas(0, 6, 12).Sag(.34f, -.4f, .36f).Raket(.45f, .8f, .1f).Sol(-.46f, -.4f, .2f).El(.15f).Ayak(-.06f, .14f, -20, .02f, -.1f, 10).Dirsek(1, -.9f, -.2f).Yuz(new Ifade { kasSol = 1, kasSag = .3f, buk = .3f }),
            // esneme (el ağzı pat pat), bulaşması
            ESNE = new Durus().Kalca(.05f, .0f, -.05f).Govde(-13, 3, 0).Bas(-17, 0, 5, .5f).Sol(-.06f, -.3f, .3f, 0, 1).SolDirsek(-.35f, -1, .25f).El(.08f).Sag(.5f, .5f, -.12f).Dirsek(1, .2f, -.4f).Raket(.35f, 1, -.15f).Acik(.6f).Yuz(ESNEYEN).Hiz(.72f),
            BULAS = new Durus().Kalca(.04f, .0f, -.03f).Govde(-8, 0, 0).Bas(-12, 0, -4, .7f).Sol(-.12f, -.6f, .36f, 0, .75f).SolDirsek(-1, -.6f, 0).El(.2f).Sag(.34f, -.46f, .36f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(ESNEYEN).Hiz(.8f),
            // alaycı yavaş alkış: sol avuç tele
            ALKIS = new Durus().Kalca(.06f, -.01f, -.03f).Govde(-3, 0, 0).Bas(3, 0, -10).Sag(.26f, -.36f, .46f, 1).Dirsek(1, -.8f, 0).Raket(-.62f, .6f, .35f).Sol(-.3f, -.08f, .62f, 1).SolDirsek(-1, -.5f, 0).El(.05f).Yuz(UKALA),
            // omuzdan toz silkme
            TOZ = new Durus().Kalca(.05f, -.01f, -.03f).Govde(-5, 5, 0).Bas(8, 26, 6, .25f).Sol(.3f, .2f, .08f, 1).SolDirsek(-.6f, -.7f, .6f).El(.12f).Sag(.34f, -.46f, .36f).Acik(.4f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(KIBIR),
            // raket çevirme gösterisi (yön Ritim'de döner)
            CEVIR = new Durus().Kalca(.03f, -.03f, .02f).Govde(-2, -6, 0).Bas(2, 0, -4).Sag(.46f, -.2f, .46f).Dirsek(1, -.8f, 0).Raket(0, 1, .1f).Sol(-.2f, -.64f, .02f).SolDirsek(-1, 0, -.55f).El(.75f).Yuz(UKALA),
            // yerinde sekme (Nova), dil çıkarma (Mika), yan yan bakma
            SEK = new Durus().Kalca(.0f, -.07f, .03f).Govde(10, 0, 0).Bas(-5, 0, 0).Sag(.38f, -.36f, .42f).Dirsek(1, -.8f, 0).Raket(.1f, .75f, .6f).Sol(-.14f, -.34f, .5f).SolDirsek(-1, -.8f, 0).El(.85f).Yuz(new Ifade { cat = .5f, siritSag = .6f }),
            DIL = new Durus().Kalca(.0f, -.09f, .1f).Govde(16, 0, 0).Bas(-9, 0, 8).Sag(.5f, .0f, -.02f, 0, 0).Dirsek(1, -.4f, -.2f).Raket(.6f, .75f, .1f).Sol(-.42f, .02f, .06f, 0, 1).SolDirsek(-1, -.2f, 0).El(.02f).Yuz(DILLI),
            // inanamaz: baş iki yana, eller açık
            YOK = new Durus().Kalca(.03f, -.01f, -.05f).Govde(-5, 0, 0).Bas(2, 0, 6).Omuz(13).Sag(.46f, -.42f, .36f).Dirsek(.8f, -1, 0).Raket(.8f, .5f, .3f).Sol(-.5f, -.38f, .36f).SolDirsek(-.8f, -1, 0).El(.05f).Acik(.7f).Yuz(new Ifade { kasSol = 1, kasSag = 1, buk = .6f }),
            // boyun kütletme (bekleme çeşidi)
            BOYUN = new Durus(DIK).Bas(6, 0, 20, .8f).Yuz(DIKBAK);

        // Duruşların kameraya göre sağ/sol farkı. Sağ el ikimizde de sağda: rakibin raketi aramızda, sol kolu kamera tarafında kalır;
        // yüzünün önünden geçmemesi için sol kol yana açılır. Sırt dönme sende öbür yana: dönüş hep kameraya doğru.
        static readonly Dictionary<Durus, Durus> RAKIP_ES = new Dictionary<Durus, Durus> {
            { CEVIR, new Durus(CEVIR).Sag(.56f, -.26f, .4f) }, { KUR, new Durus(KUR).Sol(-.62f, .3f, .3f).SolDirsek(-1, -.6f, 0) }, { DIL, new Durus(DIL).Sol(-.62f, .1f, .02f, 0, 1) }, { GOZ1, new Durus(GOZ1).Sol(-.3f, -.4f, .4f, 0, 1) }, { GOZ2, new Durus(GOZ2).Sol(-.1f, -.12f, .9f) } };
                // Sende raket yüzünün kamera tarafında: bu duruşlarda sağ el bir karış dışa.
        static readonly Dictionary<Durus, Durus> BEN_ES = BenEs(DIK, BOYUN, DONUS, KOPUR, SEK, BAGIR, BULAS, TOZ, CEVIR, GOZ1, GOZ2);
        static Dictionary<Durus, Durus> BenEs(params Durus[] l)
        {
            var r = new Dictionary<Durus, Durus> { { SIRT, SIRT_BEN }, { UZAN, new Durus(UZAN).Sag(.5f, -.56f, .12f).Dirsek(1, -.2f, -.5f).Raket(1, .35f, .1f) } };
            foreach (var d in l) { var y = new Durus(d); y.v[Durus.RX] += .12f; y.v[Durus.RX + 2] -= .1f; if (d != CEVIR) y.v[Durus.RY] += .7f; r[d] = y; }
            return r;
        }
        public Durus BenDurus { get { Durus d; return BEN_ES.TryGetValue(ben, out d) ? d : ben; } }
        public Durus RakipDurus { get { Durus d; return RAKIP_ES.TryGetValue(rakip, out d) ? d : rakip; } }

        struct Satir { public float t; public bool acan; public Durus d; public int is_; }   // is_: 1 sol, 2 sağ ayakla tepinme
        class Atisma { public string ad; public float sure; public Satir[] s; }
        static Satir A(float t, Durus d, int i = 0) { return new Satir { t = t, acan = true, d = d, is_ = i }; }
        static Satir B(float t, Durus d, int i = 0) { return new Satir { t = t, acan = false, d = d, is_ = i }; }
        static Atisma S(string ad, float sure, params Satir[] s) { return new Atisma { ad = ad, sure = sure, s = s }; }

        // A = açan, B = öteki. Tepki kışkırtmanın bitmesini beklemez: gerçek insanlar gibi üst üste biner.
        static readonly Dictionary<string, Atisma> ATISMA = Kur(
            S("sahtesmac", 8.4f, A(0, KUR), A(1.05f, SAVUR), B(1.2f, IRKIL), A(2.1f, OMUZ), A(2.6f, GUL), B(2.75f, GOZUCU), B(3.6f, DONUS), A(4.0f, GULGOSTER), B(4.5f, KOPUR), B(4.95f, KOPUR, 2), B(5.45f, KOPUR, 1), B(6.1f, BAGIR), A(6.4f, DONUS), A(7.1f, DIK), B(7.6f, DIK)),
            S("gozum", 7.2f, A(0, GOZ1), A(.8f, GOZ2), B(1.2f, DONUS), B(1.75f, YOK), A(1.9f, DIK), B(2.7f, GOZ1), B(3.4f, GOZ2), A(3.75f, DONUS), A(4.2f, BURUN), B(4.5f, BURUN), B(6.4f, DIK), A(6.55f, DIK)),
            S("esneme", 8f, A(0, OMUZ), B(.3f, UZAT), A(1.1f, ESNE), B(2.3f, DONUS), B(3.0f, BULAS), A(3.5f, OMUZ), B(4.2f, DONUS), A(4.5f, GUL), B(4.95f, KOPUR), B(5.4f, KOPUR, 2), B(6.2f, UZAT), A(6.6f, DIK), B(7.4f, DIK)),
            S("sirtdon", 7.8f, A(0, KAVUS), A(.7f, SIRT), B(1.05f, DONUS), B(1.8f, UZAN), B(3.0f, YOK), B(3.9f, UZAN), A(4.5f, KUR), B(4.75f, IRKIL), A(5.35f, GULGOSTER), B(6.0f, KOPUR), B(6.4f, KOPUR, 1), A(6.8f, OMUZ), A(7.3f, DIK), B(7.4f, DIK)),
            S("taklit", 8.4f, B(0, CEVIR), A(1.0f, CEVIR), B(1.6f, YOK), A(2.2f, YOK), B(2.9f, KOPUR), A(3.3f, KOPUR), B(3.8f, KOPUR, 2), A(4.2f, KOPUR, 2), B(4.8f, UZAT), A(5.15f, UZAT), B(5.7f, DONUS), A(5.95f, GUL), B(6.45f, BAGIR), A(7.5f, DIK), B(7.7f, DIK)),
            S("alkis", 7.4f, B(0, CEVIR), B(1.4f, OMUZ), A(1.1f, ALKIS), B(2.4f, DONUS), A(3.0f, TOZ), B(3.35f, KOPUR), B(3.8f, KOPUR, 2), A(4.2f, DONUS), B(4.4f, BURUN), A(4.75f, BURUN), A(6.5f, DIK), B(6.6f, DIK)),
            S("meydan", 7.8f, A(0, SEK), A(1.1f, UZAT), B(1.4f, KAVUS), A(2.4f, SEK), B(2.7f, TOZ), A(3.6f, KOPUR), A(4.0f, KOPUR, 2), B(4.3f, DONUS), A(4.7f, CAPRAZ), B(5.0f, CAPRAZ), A(6.9f, DIK), B(7.1f, DIK)),
            S("dil", 7.2f, A(0, DIK), A(.2f, DIL), B(.6f, DONUS), B(1.5f, KOPUR), A(2.0f, OMUZ), B(2.0f, KOPUR, 1), A(2.8f, DIL), B(3.15f, BAGIR), A(4.0f, GUL), B(4.7f, KAVUS), A(5.4f, YOK), A(6.3f, DIK), B(6.5f, DIK)));
        static Dictionary<string, Atisma> Kur(params Atisma[] a) { var d = new Dictionary<string, Atisma>(); foreach (var x in a) d[x.ad] = x; return d; }

        // Kişilik: rakibin açtığı atışmalar ve sen açınca oynananlar (ağırlık = tekrar).
        static readonly Dictionary<string, string[]> ACAR = new Dictionary<string, string[]> {
            { "smasci", new[] { "sahtesmac", "meydan", "gozum", "sahtesmac" } }, { "duvar", new[] { "esneme", "sirtdon", "alkis" } }, { "file", new[] { "dil", "sirtdon", "dil", "alkis" } },
            { "nova", new[] { "meydan", "gozum", "alkis", "meydan" } }, { "vex", new[] { "sahtesmac", "gozum", "alkis", "sirtdon" } }, { "aria", new[] { "taklit", "alkis", "gozum", "taklit" } } };
        static readonly string[] SEN = { "sahtesmac", "gozum", "esneme", "alkis", "sirtdon", "taklit" }, KARISIK = { "sahtesmac", "gozum", "esneme", "meydan", "alkis" };
        static readonly Durus[] BEKLE_SEN = { DIK, DIK, BOYUN, OMUZ };
        static Durus[] BekleRakip(string id) { return id == "duvar" ? new[] { KAVUS, KAVUS, DIK } : id == "nova" ? new[] { SEK, DIK } : id == "vex" ? new[] { OMUZ, DIK } : id == "file" ? new[] { OMUZ, SEK } : id == "aria" ? new[] { KAVUS, OMUZ } : new[] { DIK, KOPUR, BOYUN }; }

        // ---- oynatıcı ----
        Durus ben = DIK, rakip = DIK; float benT, rakipT; public readonly float[] benEk = new float[Durus.N], rakipEk = new float[Durus.N];
        Atisma su; float sa, sal; int sira; bool senAcar; float bekle = .9f, bekBen = 2, bekRakip = 1.4f; string id, sonAd; bool sonAcan;
        public System.Action<bool, int> Tepin;   // (sen mi, ayak)
        public string TaniAd { get { return su != null ? su.ad + (senAcar ? "·sen" : "·rakip") : "bekle"; } }
        // Kamera gerilimi 0–1: burun buruna 1, bağırmada yarım.
        public float Gergin { get { bool a = ben == BURUN, b = rakip == BURUN; return a && b || ben == CAPRAZ && rakip == CAPRAZ ? 1 : a || b ? .7f : ben == BAGIR || rakip == BAGIR ? .4f : 0; } }
        // Kendi oyuncuna dokununca Dolap'taki sevinç oynar: atışma kesilir, rakip buna kızar.
        public void Sevindi() { su = null; ben = DIK; benT = 0; rakip = YOK; rakipT = 0; bekle = 3.2f; bekBen = 3; bekRakip = 1.3f; }
        public bool Surer { get { return su != null; } }
        public void Basla(string rakipId) { id = rakipId; su = null; ben = DIK; var br = BekleRakip(id); rakip = br[0]; bekle = .7f; benT = rakipT = 0; }
        // Hareketi azalt: raketler çapraz, tek durağan afiş karesi.
        public void Durgun() { ben = rakip = CAPRAZ; }
        public void Oynat(string ad, bool sen) { su = ATISMA[ad]; sa = 0; sira = 0; senAcar = sen; sonAd = ad; }
        public static IEnumerable<string> Adlar { get { return ATISMA.Keys; } }

        void Sec()
        {
            string[] ac; bool sen = Random.value < (sonAcan ? .3f : .6f); sonAcan = sen;
            if (sen) ac = SEN; else if (id == null || !ACAR.TryGetValue(id, out ac)) ac = KARISIK;
            string ad = ac[Random.Range(0, ac.Length)]; for (int i = 0; i < 6 && ad == sonAd; i++) ad = ac[Random.Range(0, ac.Length)];
            Oynat(ad, sen);
        }
        public void Adim(float dt, bool yalniz)
        {
            benT += dt; rakipT += dt; sal += dt;
            if (yalniz) { ben = OMUZ; Ritim(ben, benT, sal, benEk); return; }
            if (su != null)
            {
                sa += dt;
                while (sira < su.s.Length && su.s[sira].t <= sa)
                {
                    var r = su.s[sira++]; bool sen = r.acan == senAcar; if (r.is_ > 0) { if (Tepin != null) Tepin(sen, r.is_ - 1); }
                    if (sen) { if (ben != r.d) { ben = r.d; benT = 0; } } else if (rakip != r.d) { rakip = r.d; rakipT = 0; }
                }
                if (sa >= su.sure) { su = null; bekle = Random.Range(1.6f, 3f); bekBen = Random.Range(.5f, 1.4f); bekRakip = Random.Range(.3f, 1.2f); }
            }
            else
            {
                bekle -= dt; if ((bekBen -= dt) <= 0) { var d = BEKLE_SEN[Random.Range(0, BEKLE_SEN.Length)]; if (ben != d) { ben = d; benT = 0; } bekBen = Random.Range(1.8f, 3.2f); }
                if ((bekRakip -= dt) <= 0) { var l = BekleRakip(id); var d = l[Random.Range(0, l.Length)]; if (rakip != d) { rakip = d; rakipT = 0; } bekRakip = Random.Range(1.8f, 3.4f); }
                if (bekle <= 0) Sec();
            }
            Ritim(ben, benT, sal, benEk); Ritim(rakip, rakipT, sal * 1.13f + 4, rakipEk);
        }
        // Duruşun kendi ritmi: gülerken omuzlar seker, köpürürken titrer, esnerken el ağza pat pat vurur… Yaydan sonra eklenir.
        static void Ritim(Durus d, float t, float sal, float[] e)
        {
            System.Array.Clear(e, 0, e.Length); float g = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .12f) / .3f));
            // Her duruşta canlılık: ağırlık bir ayaktan öbürüne süzülür, gövde ve baş küçük, birbirine kat olmayan hızlarla gezinir.
            e[Durus.KX] = (.016f * Mathf.Sin(sal * 1.7f) + .006f * Mathf.Sin(sal * 3.1f)) * g; e[Durus.GY] = 2.2f * Mathf.Sin(sal * 1.27f) * g; e[Durus.GX] = 1.1f * Mathf.Sin(sal * 2.3f) * g; e[Durus.BY] = 2.4f * Mathf.Sin(sal * 1.9f + 1) * g; e[Durus.BZ] = 1.8f * Mathf.Sin(sal * 1.43f + 2) * g;
            e[Durus.RX + 1] = .02f * Mathf.Sin(sal * 2.1f) * g; e[Durus.SX + 1] = .02f * Mathf.Sin(sal * 2.6f + 1) * g; e[Durus.RY + 1] = .05f * Mathf.Sin(sal * 1.8f + .5f) * g;
            RitimEk(d, t, g, e);
        }
        static void RitimEk(Durus d, float t, float g, float[] e)
        {
            if (d == GUL || d == GULGOSTER)
            {   // kahkaha: omuz ve karın aynı anda, dizler hafif; her üç "ha"da bir nefes
                float f = t * 4.3f, p = Mathf.Repeat(f, 1), ha = Mathf.Exp(-p * 4) * (Mathf.Repeat(f, 4) < 3 ? 1 : .15f);
                e[Durus.OMZ] += 13 * ha * g; e[Durus.GX] += 7 * ha * g; e[Durus.BX] += -6 * ha * g; e[Durus.KY] += -.022f * ha * g; e[Durus.BZ] += 4 * Mathf.Sin(t * 3.1f) * g;
            }
            else if (d == IRKIL || d == GOZUCU) { float q = d == IRKIL ? 1 : .6f; e[Durus.KY] += .008f * Mathf.Sin(t * 44) * g * q; e[Durus.GY] += 1.4f * Mathf.Sin(t * 39) * g * q; e[Durus.RX] += .012f * Mathf.Sin(t * 47) * g * q; e[Durus.SX] += .012f * Mathf.Sin(t * 42 + 1) * g * q; e[Durus.BZ] += 1.2f * Mathf.Sin(t * 41) * g * q; }
            else if (d == KOPUR) { e[Durus.GY] += 1.3f * Mathf.Sin(t * 41) * g; e[Durus.BY] += 1.1f * Mathf.Sin(t * 47 + 1) * g; e[Durus.OMZ] += 1.5f * Mathf.Sin(t * 38) * g; e[Durus.SX + 1] += .008f * Mathf.Sin(t * 43) * g; e[Durus.RX + 1] += .008f * Mathf.Sin(t * 39 + 2) * g; }
            else if (d == BAGIR) { e[Durus.BY] += 7 * Mathf.Sin(t * 11) * g; e[Durus.GX] += 3 * Mathf.Sin(t * 11 + 1) * g; e[Durus.SX + 2] += .05f * Mathf.Sin(t * 11) * g; e[Durus.RX + 2] += -.05f * Mathf.Sin(t * 11) * g; }
            else if (d == BURUN) { e[Durus.KZ] += .018f * Mathf.Sin(t * 5.2f) * g; e[Durus.BY] += .8f * Mathf.Sin(t * 40) * g; e[Durus.BZ] += 2.5f * Mathf.Sin(t * 2.6f) * g; }
            else if (d == ESNE || d == BULAS) { if (d == ESNE && t > .75f && t < 1.9f) e[Durus.SX + 2] += .09f * Mathf.Abs(Mathf.Sin((t - .75f) * 9)); e[Durus.GX] += -3 * Mathf.Sin(Mathf.Clamp01(t / 1.8f) * Mathf.PI); }
            else if (d == ALKIS) { float p = Mathf.Repeat(t * 1.25f, 1), c = p < .28f ? 1 - Mathf.SmoothStep(0, 1, p / .28f) : Mathf.SmoothStep(0, 1, (p - .28f) / .5f); e[Durus.SX] += -.17f * c * g; e[Durus.SX + 2] += .02f * c; e[Durus.BZ] += 2.5f * (1 - c); }
            else if (d == TOZ) { float c = Mathf.Sin(t * 13); e[Durus.SX] += .07f * c * g; e[Durus.SX + 1] += -.03f * c * g; }
            else if (d == CEVIR) { float a = 720 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .22f) / 1.05f)) * Mathf.Deg2Rad; e[Durus.RY] += Mathf.Sin(a); e[Durus.RY + 1] += Mathf.Cos(a) - 1; }
            else if (d == SEK) { float s = Mathf.Abs(Mathf.Sin(t * 7.2f)); e[Durus.KY] += .045f * s * g; e[Durus.KX] += .03f * Mathf.Sin(t * 7.2f) * g; e[Durus.RX + 1] += .03f * s; e[Durus.SX + 1] += .03f * s; e[Durus.BZ] += 3 * Mathf.Sin(t * 7.2f) * g; }
            else if (d == DIL) { e[Durus.BZ] += 11 * Mathf.Sin(t * 9) * g; e[Durus.SX + 1] += .05f * Mathf.Sin(t * 17) * g; e[Durus.RX + 1] += -.05f * Mathf.Sin(t * 17) * g; }
            else if (d == YOK) e[Durus.BY] += 13 * Mathf.Sin(t * 7.5f) * g * Mathf.Exp(-t * .5f);
            else if (d == CAPRAZ) { e[Durus.KZ] += .02f * Mathf.Sin(t * 6.1f) * g; e[Durus.RX] += .03f * Mathf.Sin(t * 6.1f) * g; e[Durus.RY] += .07f * Mathf.Sin(t * 6.1f) * g; e[Durus.BY] += .8f * Mathf.Sin(t * 37) * g; }
            else if (d == UZAN) e[Durus.GZ] += 3 * Mathf.Sin(t * 3.4f) * g;
            else if (d == OMUZ) { e[Durus.RY + 1] += .09f * Mathf.Abs(Mathf.Sin(t * 5)) * g; e[Durus.BZ] += 2 * Mathf.Sin(t * 1.6f) * g; }
            else if (d == UZAT) { e[Durus.RY] += .05f * Mathf.Sin(t * 4.4f) * g; e[Durus.RY + 1] += .05f * Mathf.Sin(t * 5.3f) * g; }
            else if (d == BOYUN) { float a = Mathf.Clamp01(t / 1.3f); e[Durus.BZ] += -40 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((a - .45f) / .35f)); }
            else if (d == DIK) { e[Durus.KZ] += .012f * Mathf.Sin(t * 1.9f); e[Durus.RY + 1] += .05f * Mathf.Sin(t * 2.3f); e[Durus.BZ] += 1.5f * Mathf.Sin(t * 1.3f); }
        }
    }
}
