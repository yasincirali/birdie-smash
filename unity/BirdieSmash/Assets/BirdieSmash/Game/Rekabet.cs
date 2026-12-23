// Rekabet sahnesinin yönetmeni (2026-12-22, yasin: "Oyna sayfasında oyuncumuz ve rakip büyük rekabeti yansıtacak cool ve
// birbirlerini sinir eden bir sahne göstermeli"; ilk sürümü görünce: "Daha cool ve az hareket yapıtırılabilir, karakterlere
// dokunulduğunda ayrıca tepkiler verebilirler"). Afiş figürleri (Afis) buradan sürülür; bedeni PlayerViewRekabet.cs çizer.
//
// Kurgu iki katman:
//   1. Kendi hâlinde: dövüş afişi. İkisi havalı bir duruşu uzun tutar (raket omuzda, kollar kavuşuk, omuz üstünden bakış) ve dik
//      dik bakışır; yalnız nefes ve küçük ağırlık değişimi vardır. 5–8 saniyede bir TEK kısa jest olur (raketi çevirir, "gözüm
//      üstünde", omuz silker, raketler çaprazlanır), öteki küçük bir karşılık verir, yeniden durulur. Bağırma, tepinme, gülme yok.
//   2. Dokununca: tepki. Rakibin tepkisi kişiliğinden (stil kimliği): Blaze parlar, Rocco tınmaz, Mika dil çıkarır, Nova raketle
//      meydan okur, Vex sahte smaçla korkutur, Aria sırtını döner. Üst üste dürtünce sabrı taşar, öteki güler. Sen: seçili
//      sevincin, selam ve gıdıklanma sırayla.
// Üretilmiş rakipler tarzlarının (st.id) kişiliğini taşır; kişiliği bilinmeyen rakip dengeli karışım oynar.
// Satılık hareketler (Dolap sevinçleri) senin figüründe kendiliğinden oynamaz (13 Kas kuralı): buradaki duruşların hiçbiri
// satılık değildir. Mizah oyuncak tarzı: el işareti olarak yalnız raketle, avuçla ya da iki parmakla gösterme var.
// Hareketi azalt: tek, sakin, karşı karşıya duruş; dokununca yalnız duruş değişir, hareket yok.
using System.Collections.Generic;
using UnityEngine;

namespace BirdieSmash.Game
{
    public class Rekabet
    {
        // ---- yüzler ----
        static readonly YuzIfade DIKBAK = new YuzIfade { kisik = .45f, cat = .55f, dis = .0f }, UKALA = new YuzIfade { kisik = .35f, kasSag = .8f, siritSol = .7f }, OFKE_Y = new YuzIfade { cat = 1, kisik = .35f, dis = .9f },
            GULEN = new YuzIfade { kisik = .9f, gulus = 1, ac = .8f, kasSol = .4f, kasSag = .4f }, KORKU = new YuzIfade { kirp = 1, uzgun = .7f, dis = .8f }, SASKIN = new YuzIfade { iri = 1, kasSol = 1, kasSag = 1, sas = .8f },
            BAGIRAN = new YuzIfade { cat = 1, bagir = 1, kisik = .2f }, KIBIR = new YuzIfade { kirp = .5f, buk = .35f, kasSol = .5f, kasSag = .5f },
            TUTAN = new YuzIfade { cat = .8f, yanak = 1, kisik = .3f }, SOGUK = new YuzIfade { kisik = .5f, kasSol = .25f, cat = .4f, buk = .45f }, GOZKIRP = new YuzIfade { kirpSag = 1, gulus = .6f, siritSag = .7f, kasSag = .6f }, DILLI = new YuzIfade { dil = 1, kisik = .4f, gulus = .5f, kasSag = .6f };

        // ---- duruşlar (ölçü birimi ve kanallar: Durus) ----
        static readonly Durus
            // bekleme: karşı karşıya, ağırlık önde, çene yukarıda, raket yanda hazır
            DIK = new Durus().Kalca(.03f, -.035f, .04f).Govde(7, -4, 0).Bas(-3, 0, 3).Sol(-.3f, -.76f, .05f).El(.9f).Sag(.3f, -.42f, .42f).Raket(.12f, .95f, .18f).Omuz(3).Dirsek(1, -.9f, -.2f).Yuz(DIKBAK),
            // raket omuzda, sol el belde, geriye yaslı: umursamaz ve havalı
            OMUZ = new Durus().Kalca(.075f, -.01f, -.03f).Govde(-7, 6, 0).Bas(-6, 0, -5).Sag(.1f, .02f, .3f).Dirsek(1, -.5f, -.1f).Raket(.35f, .75f, -.75f).Sol(-.2f, -.64f, .02f).SolDirsek(-1, 0, -.55f).El(.75f).Ayak(-.05f, .1f, -14, .02f, -.08f, 24).Yuz(UKALA),
            // kollar kavuşuk: tınmaz
            KAVUS = new Durus().Kalca(-.02f, -.005f, -.02f).Govde(-4, 0, 0).Bas(-4, 0, 0).Sag(-.1f, -.34f, .4f, 1).Dirsek(.5f, -1, .2f).Sol(.12f, -.27f, .46f, 1).SolDirsek(-.5f, -1, .2f).Raket(-.5f, .85f, .1f).El(.6f).Ayak(-.04f, .02f, -14, .04f, -.02f, 14).Yuz(UKALA),
            // raketi uzatıp meydan okur
            UZAT = new Durus().Kalca(.0f, -.05f, .09f).Govde(9, -20, 0).Bas(0, 6, 3).Sag(.08f, -.12f, .62f).Dirsek(.7f, -1, 0).Raket(-.1f, -.3f, .95f).Sol(-.32f, -.58f, -.22f).El(.95f).Ayak(-.03f, -.06f, -16, .03f, .18f, 6).Yuz(DIKBAK).Serbest(),
            // sahte smaç: kur, vurur gibi yap, dur
            KUR = new Durus().Kalca(.08f, -.07f, -.1f).Govde(-13, 26, 4).Bas(-8, -10, 0).Sag(.4f, .42f, -.28f).Dirsek(1, .25f, -.35f).Raket(.25f, .75f, -.7f).Sol(-.12f, .72f, .5f).SolDirsek(-1, -.3f, 0).El(.1f).Ayak(-.02f, .14f, -8, .03f, -.2f, 38).Yuz(BAGIRAN).Hiz(1.25f).Serbest(),
            SAVUR = new Durus().Kalca(-.03f, -.06f, .15f).Govde(17, -20, -4).Bas(-6, 8, 0).Sag(.3f, .3f, .72f).Dirsek(1, 0, 0).Raket(-.12f, .82f, .56f).Sol(-.2f, -.4f, .1f).El(.8f).Ayak(-.02f, .16f, -8, .03f, -.08f, 30).Yuz(BAGIRAN).Hiz(2.1f).Serbest(),
            // irkilme: geri kaç, raketi siper et, gözler sımsıkı
            IRKIL = new Durus().Kalca(.05f, -.17f, -.17f).Govde(12, 14, -6).Bas(8, 12, 8, .7f).Omuz(16).Sag(.3f, .5f, .42f).Dirsek(1, -.4f, 0).Raket(-.55f, .7f, .15f).Sol(-.12f, .66f, .36f).SolDirsek(-1, -.3f, .1f).El(.05f).Ayak(-.04f, -.1f, -20, .05f, -.34f, 26).Yuz(KORKU).Hiz(2.3f).Serbest(),
            // kahkaha: karnını tutar, omuzlar sekerek
            GUL = new Durus().Kalca(.03f, -.09f, -.07f).Govde(19, 8, 3).Bas(-12, 6, 6, .55f).Omuz(9).Sol(.12f, -.5f, .36f, .7f).SolDirsek(-1, -.3f, .1f).El(.35f).Sag(.36f, -.36f, .4f).Raket(.55f, .75f, .1f).Acik(.75f).Dirsek(1, -.9f, -.2f).Yuz(GULEN),
            // farkına varma → köpürme
            DONUS = new Durus().Kalca(.0f, .0f, -.05f).Govde(-3, 0, 0).Bas(-2, 0, 0).Sag(.34f, -.4f, .4f).Sol(-.32f, -.7f, .04f).El(.2f).Dirsek(1, -.9f, -.2f).Raket(.55f, .75f, .1f).Yuz(SASKIN).Hiz(1.5f),
            KOPUR = new Durus().Kalca(.0f, -.05f, .05f).Govde(16, 0, 0).Bas(6, 0, 0).Omuz(18).Sag(.36f, -.34f, .4f).Dirsek(1, -.7f, -.4f).Raket(.25f, .85f, .25f).Sol(-.36f, -.68f, -.02f).SolDirsek(-1, .1f, -.6f).El(1).Yuz(OFKE_Y),
            BAGIR = new Durus(KOPUR).Kalca(-.02f, -.07f, .16f).Govde(23, 0, 0).Bas(-15, 0, 0).Sag(.42f, -.24f, .34f).Sol(-.46f, -.46f, -.3f).Ayak(-.02f, .18f, -10, .03f, -.06f, 16).Dirsek(1, -.6f, -.4f).Raket(.45f, .8f, .05f).Yuz(BAGIRAN).Hiz(1.3f),
            // burun buruna: bir adım öne, alın alına
            BURUN = new Durus().Kalca(.0f, -.05f, .3f).Govde(17, 0, 0).Bas(-7, 0, 5).Omuz(8).Sag(.42f, -.36f, .22f).Dirsek(1, -.7f, -.6f).Raket(.6f, .75f, -.05f).Sol(-.36f, -.62f, -.2f).SolDirsek(-1, 0, -.7f).El(1).Ayak(-.02f, .42f, -10, .03f, .1f, 18).Yuz(OFKE_Y).Hiz(1.1f),
            // "gözüm üstünde": iki parmak önce kendi gözüne, sonra rakibe
            GOZ1 = new Durus().Kalca(.02f, -.03f, .04f).Govde(6, 6, 0).Bas(4, 0, 0).Sol(-.12f, -.2f, .36f, 0, 1).SolDirsek(-.3f, -1, .25f).El(1, .1f, .1f).Sag(.34f, -.46f, .36f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(DIKBAK).Hiz(1.2f),
            GOZ2 = new Durus().Kalca(.0f, -.04f, .08f).Govde(9, 14, 0).Bas(2, 0, 3).Sol(.04f, .1f, .92f).SolDirsek(-.7f, -1, 0).El(1, .03f, .03f).Sag(.34f, -.46f, .36f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(new YuzIfade { kisik = .7f, cat = .6f, siritSag = .3f }).Hiz(1.25f),
            // sırt dönme: kollar kavuşuk, burun havada
            SIRT = new Durus(KAVUS).Don(-62, -6).Govde(-7, -8, 0).Bas(-14, -22, 0, 0).Yuz(KIBIR).Ayak(-.02f, .02f, -8, .04f, -.04f, 12),
            // raketler havada çapraz: dövüş afişi
            CAPRAZ = new Durus().Kalca(.0f, -.07f, .1f).Govde(8, -16, 0).Bas(-2, 4, 3).Sag(.02f, -.18f, .66f).Dirsek(.9f, -1, 0).Raket(-.06f, .43f, .9f).Sol(-.36f, -.6f, -.2f).SolDirsek(-1, 0, -.7f).El(1).Ayak(-.02f, .26f, -12, .03f, -.1f, 20).Yuz(DIKBAK).Hiz(.85f).Serbest(),   // 2026-12-23: raketler tüy topun altında çaprazlanır

            // omuzdan toz silkme
            TOZ = new Durus().Kalca(.05f, -.01f, -.03f).Govde(-5, 5, 0).Bas(8, 26, 6, .25f).Sol(.3f, .2f, .08f, 1).SolDirsek(-.6f, -.7f, .6f).El(.12f).Sag(.34f, -.46f, .36f).Acik(.4f).Dirsek(1, -.9f, -.2f).Raket(.45f, .8f, .1f).Yuz(KIBIR),
            // raket çevirme gösterisi (yön Ritim'de döner)
            CEVIR = new Durus().Kalca(.03f, -.03f, .02f).Govde(-2, -6, 0).Bas(2, 0, -4).Sag(.46f, -.2f, .46f).Dirsek(1, -.8f, 0).Raket(0, 1, .1f).Sol(-.2f, -.64f, .02f).SolDirsek(-1, 0, -.55f).El(.75f).Yuz(UKALA).Serbest(),
            // dil çıkarma (Mika)
            DIL = new Durus().Kalca(.0f, -.09f, .1f).Govde(16, 0, 0).Bas(-9, 0, 8).Sag(.5f, .0f, -.02f, 0, 0).Dirsek(1, -.4f, -.2f).Raket(.6f, .75f, .1f).Sol(-.42f, .02f, .06f, 0, 1).SolDirsek(-1, -.2f, 0).El(.02f).Yuz(DILLI),
            // inanamaz: baş iki yana, eller açık
            YOK = new Durus().Kalca(.03f, -.01f, -.05f).Govde(-5, 0, 0).Bas(2, 0, 6).Omuz(13).Sag(.46f, -.42f, .36f).Dirsek(.8f, -1, 0).Raket(.8f, .5f, .3f).Sol(-.5f, -.38f, .36f).SolDirsek(-.8f, -1, 0).El(.05f).Acik(.7f).Yuz(new YuzIfade { kasSol = 1, kasSag = 1, buk = .6f }),
            // havalı bekleyişler: ağırlık bir bacakta, çene yukarıda. Hız düşük: acele etmeyen beden kendinden emin görünür
            SALLA = new Durus().Kalca(.08f, -.008f, -.03f).Govde(-6, 5, 0).Bas(-8, 0, -4).Sag(.32f, -.74f, .16f).Dirsek(1, -.2f, -.4f).Raket(.12f, -.85f, .3f).Sol(-.2f, -.64f, .02f).SolDirsek(-1, 0, -.55f).El(.75f).Ayak(-.05f, .1f, -14, .02f, -.08f, 24).Yuz(SOGUK).Hiz(.72f),
            YASLI = new Durus(OMUZ).Sag(.42f, -.1f, .24f).Dirsek(1, -.7f, -.2f).Raket(.42f, .78f, -.45f).Bas(-9, 0, -4).Yuz(SOGUK).Hiz(.72f), KOLLAR = new Durus(KAVUS).Kalca(.05f, -.006f, -.03f).Bas(-8, 0, -3).Yuz(SOGUK).Hiz(.72f),
            YAN = new Durus(KOLLAR).Don(-36, -4).Govde(-6, -4, 0).Bas(-7, 0, -5).Yuz(UKALA), YAN_BEN = new Durus(YAN).Don(36, 4).Govde(-6, 4, 0).Bas(-7, 0, 5),
            RED = new Durus(KOLLAR).Bas(-3, 0, 4).Yuz(KIBIR), CENE = new Durus(DIK).Govde(-3, 0, 0).Bas(-13, 0, -3).Yuz(UKALA).Hiz(.8f), ISTE = new Durus(UZAT).Hiz(.7f), GOZLER = new Durus(BURUN).Sag(.34f, -.76f, .04f).Dirsek(1, -.2f, -.5f).Raket(.25f, -.85f, -.25f).Omuz(3).Yuz(DIKBAK).Hiz(.62f).Yakin(),
            // dokunana bakış: baş sana döner
            SANA = new Durus(KOLLAR).Bas(-2, 0, 5).Acik(1).Yuz(new YuzIfade { kisik = .5f, kasSol = 1 }).Hiz(.9f), SASTI = new Durus(DONUS).Acik(1),
            SELAM = new Durus(YASLI).Bas(-3, 0, 7).Sol(-.52f, .06f, .06f, 0, 1).SolDirsek(-1, -.25f, .1f).El(1, .02f, .02f).Acik(1).Yuz(GOZKIRP).Hiz(1.1f), YETER = new Durus(YOK).Acik(1),
            // tüy topa uzanma (2026-12-23): önce göz topta, sonra raket uzanır; çömelip sıçrama; ötekinden önce davranma
            TOPBAK = new Durus(YASLI).Kalca(.05f, -.012f, .0f).Govde(-5, 3, 0).Bas(-2, 0, 6).Topa(0, .75f).Yuz(new YuzIfade { kasSol = .8f, kasSag = 1, iri = .35f, siritSol = .3f }).Hiz(.8f),
            TOPUZAN = new Durus().Kalca(.0f, -.005f, .05f).Govde(3, -6, 0).Bas(-3, 0, 4).Sag(.12f, .7f, .62f).Dirsek(1, -.5f, 0).Raket(0, .8f, .6f).Sol(-.42f, -.42f, -.12f).SolDirsek(-1, -.3f, -.2f).El(.2f).Ayak(-.02f, .3f, -10, .03f, -.06f, 24).Yakin().Topa(1, .8f).Omuz(.2f, 1.03f, .12f, -.8f).Yuz(new YuzIfade { kisik = .3f, cat = .35f, siritSag = .6f, kasSol = .5f }).Hiz(.9f),
            COMEL = new Durus(DIK).Kalca(.0f, -.19f, .0f).Govde(24, 0, 0).Bas(-20, 0, 0).Sag(.4f, -.5f, -.25f).Dirsek(1, -.2f, -.5f).Raket(.2f, .2f, -.95f).Sol(-.4f, -.5f, -.3f).El(.6f).Yakin(.6f).Topa(0).Yuz(new YuzIfade { cat = .6f, dis = .5f, kisik = .3f }).Hiz(1.5f),
            ZIPLA = new Durus().Kalca(.0f, .012f, .06f).Govde(-5, -14, 0).Bas(-8, 0, 0).Sag(.1f, .9f, .4f).Dirsek(1, 0, 0).Raket(0, .9f, .4f).Sol(-.5f, .1f, .2f).SolDirsek(-1, -.3f, 0).El(.1f).Ayak(-.03f, .08f, -8, .03f, -.1f, 14).Yakin(.6f).Topa(1, .75f).Omuz(.2f, 1.25f, .06f, .05f).Yuz(new YuzIfade { iri = .5f, ac = .7f, kasSol = .8f, kasSag = .8f, dis = .3f }).Hiz(2.1f),
            BICIMSIZ = new Durus(YOK).Bas(-2, 0, 4).Topa(0, .7f),
            // boyun kütletme
            BOYUN = new Durus(DIK).Bas(6, 0, 20, .8f).Yuz(DIKBAK);

        // Duruşların kameraya göre sağ/sol farkı. Sağ el ikimizde de sağda: rakibin raketi aramızda, sol kolu kamera tarafında kalır.
        // Rakipte yüzünün önünden geçmemesi için sol kol yana açılır, raket de senin yüzüne uzanmasın diye dik durur ya da kendi
        // omzunun arkasına yatar. Sende raket yüzünün kamera tarafında: sağ el bir karış dışa. Dönüş ikimizde de kameraya doğru.
        static readonly Dictionary<Durus, Durus> RAKIP_ES = RakipEs(DONUS, SASTI, TOZ, GUL, BAGIR, YETER, YOK);
        static Dictionary<Durus, Durus> RakipEs(params Durus[] l)
        {
            var r = new Dictionary<Durus, Durus> { { CEVIR, new Durus(CEVIR).Sag(.56f, -.26f, .4f) }, { KUR, new Durus(KUR).Sol(-.62f, .3f, .3f).SolDirsek(-1, -.6f, 0) }, { DIL, new Durus(DIL).Sol(-.62f, .1f, .02f, 0, 1).Raket(.15f, .9f, .1f) },
                { GOZ1, new Durus(GOZ1).Sol(-.3f, -.4f, .4f, 0, 1).Raket(.05f, .9f, .1f) }, { GOZ2, new Durus(GOZ2).Sol(-.1f, -.12f, .9f).Raket(.05f, .9f, .1f) }, { YASLI, new Durus(YASLI).Raket(-.36f, .78f, -.62f) }, { SELAM, new Durus(SELAM).Raket(-.36f, .78f, -.62f) }, { TOPBAK, new Durus(TOPBAK).Raket(-.36f, .78f, -.62f) } };
            foreach (var d in l) { var y = new Durus(d); y.v[Durus.RY] = .08f; r[d] = y; }
            foreach (var d in new[] { DIK, CENE, BOYUN }) r[d] = new Durus(d).Raket(-.22f, .94f, .05f);   // 2026-12-23: uzun tutulan duruşta raket ortadaki tüy topun önüne girmesin
            return r;
        }
        static readonly Dictionary<Durus, Durus> BEN_ES = BenEs(DIK, CENE, BOYUN, DONUS, SASTI, KOPUR, BAGIR, TOZ, CEVIR, GOZ1, GOZ2, GUL, YOK, YETER);
        static Dictionary<Durus, Durus> BenEs(params Durus[] l)
        {
            var r = new Dictionary<Durus, Durus> { { YAN, YAN_BEN } };
            foreach (var d in new[] { KAVUS, KOLLAR, RED, SANA, YAN }) { r[d] = new Durus(d == YAN ? YAN_BEN : d).Raket(-.45f, -.8f, .3f); }   // kavuşuk kolda raketin aşağı sarkar: ortada rakibin raketiyle üst üste binmesin
            // sağ omuzun kamera tarafında: uzanırken gövde topa yan döner, kol göğsün ve yüzün önünden geçmeden açılır
            r[TOPUZAN] = new Durus(TOPUZAN).Govde(4, -36, 0).Omuz(.12f, 1.03f, .26f, -.8f); r[ZIPLA] = new Durus(ZIPLA).Govde(-4, -32, 0).Omuz(.12f, 1.25f, .2f, .05f);
            foreach (var d in l) { var y = new Durus(d); y.v[Durus.RX] += d == CEVIR ? .12f : .24f; y.v[Durus.RX + 2] -= d == CEVIR ? .1f : .22f; if (d != CEVIR) y.v[Durus.RY] += .7f; r[d] = y; }
            return r;
        }
        // Tüycük (r652): gövdesi baş ve göğüs bir arada; kavuşan kollar ağzını, raketin sapı gözünü örtüyordu. Kavuşuk duruşların yerine eli belinde durur.
        public bool benTuycuk, rakipTuycuk;
        static readonly Dictionary<Durus, Durus> TUY = new Dictionary<Durus, Durus> { { KAVUS, YASLI }, { KOLLAR, YASLI }, { YAN, new Durus(YASLI).Don(-24, -3).Yuz(UKALA) }, { RED, new Durus(DIK).Bas(-3, 0, 4).Yuz(KIBIR) },
            { SANA, new Durus(DIK).Bas(-2, 0, 5).Acik(1).Yuz(new YuzIfade { kisik = .5f, kasSol = 1 }) } };
        static readonly Dictionary<Durus, Durus> TUY_BEN = new Dictionary<Durus, Durus>(TUY) { [YAN] = new Durus(YASLI).Don(24, 3).Yuz(UKALA),
            [TOPUZAN] = new Durus(TOPUZAN).Govde(3, -26, 0).Omuz(.15f, 1.03f, .22f, -.8f), [ZIPLA] = new Durus(ZIPLA).Govde(-4, -26, 0).Omuz(.2f, 1.25f, .1f, .05f) };
        public Durus BenDurus { get { Durus d, t = benTuycuk && TUY_BEN.TryGetValue(ben, out d) ? d : ben; return BEN_ES.TryGetValue(t, out d) ? d : t; } }
        public Durus RakipDurus { get { Durus d, t = rakipTuycuk && TUY.TryGetValue(rakip, out d) ? d : rakip; return RAKIP_ES.TryGetValue(t, out d) ? d : t; } }

        struct Satir { public float t; public bool acan; public Durus d; public int is_; }   // is_: 1 sol, 2 sağ ayakla tepinme
        class Atisma { public string ad; public float sure; public Satir[] s; }
        static Satir A(float t, Durus d, int i = 0) { return new Satir { t = t, acan = true, d = d, is_ = i }; }
        static Satir B(float t, Durus d, int i = 0) { return new Satir { t = t, acan = false, d = d, is_ = i }; }
        static Atisma S(string ad, float sure, params Satir[] s) { return new Atisma { ad = ad, sure = sure, s = s }; }

        // Kısa jestler: A = açan, B = öteki. Bitişteki duruş olduğu gibi tutulur (herkes her seferinde aynı duruşa dönmez).
        static readonly Dictionary<string, Atisma> ATISMA = Kur(
            S("cevir", 3.2f, A(0, CEVIR), A(1.55f, YASLI), B(1.8f, RED)),
            S("gozum", 3.4f, A(0, GOZ1), A(.95f, GOZ2), B(1.7f, CENE), A(2.6f, YASLI)),
            S("iste", 3.8f, A(0, ISTE), B(1.3f, TOZ), A(2.5f, YASLI), B(2.7f, KOLLAR)),
            S("yaklas", 5.2f, A(0, GOZLER), B(.8f, GOZLER), A(3.7f, YAN), B(4.1f, YASLI)),
            S("capraz", 4.4f, A(0, CAPRAZ), B(.3f, CAPRAZ), A(3.1f, YASLI), B(3.3f, SALLA)),
            S("toz", 3.2f, A(0, TOZ), A(1.5f, KOLLAR), B(1.7f, BOYUN)),
            S("yan", 3f, A(0, YAN), B(1.5f, CENE)),
            // tüy top: dokunur ve kasılır · sıçrar, top kaçar · ikisi birden uzanır, dik dik bakışırlar
            S("t_dokun", 4.6f, A(0, TOPBAK), A(.75f, TOPUZAN), B(1.2f, TOPBAK), A(2.5f, YASLI), B(2.9f, RED)),
            S("t_zipla", 5f, A(0, TOPBAK), A(.75f, COMEL), A(1.08f, ZIPLA, 3), A(1.72f, BICIMSIZ), B(1.8f, YASLI), A(3.5f, SALLA)),
            S("t_kap", 6f, A(0, TOPBAK), B(.5f, TOPUZAN), A(.8f, TOPUZAN), B(2.5f, GOZLER), A(2.7f, GOZLER), A(4.6f, YAN), B(5f, YASLI)),
            // dokunma tepkileri: A = dokunulan
            S("d_parla", 3.6f, A(0, SASTI), A(.55f, KOPUR), A(.95f, KOPUR, 2), B(.9f, YASLI), A(2.2f, DIK), B(2.4f, KOLLAR)),
            S("d_tinmaz", 3.8f, A(0, SANA), A(1.5f, RED), B(1.7f, YOK), B(2.9f, YASLI)),
            S("d_dil", 3.6f, A(0, SASTI), A(.45f, DIL), B(.9f, RED), A(2.1f, YASLI)),
            S("d_hazir", 3.8f, A(0, IRKIL), A(.55f, CEVIR), A(1.75f, UZAT), B(2.0f, CENE), A(3.0f, SALLA)),
            S("d_sahte", 4.2f, A(0, SASTI), A(.4f, KUR), A(1.25f, SAVUR), B(1.38f, IRKIL), A(2.1f, YASLI), B(2.5f, YOK), B(3.5f, SALLA)),
            S("d_sirt", 3.8f, A(0, SASTI), A(.6f, SIRT), B(1.2f, YOK), B(2.4f, YASLI), A(2.7f, YAN)),
            S("d_irkil", 3.6f, A(0, IRKIL), B(.5f, GUL), A(.75f, SASTI), A(1.4f, KOPUR), B(2.4f, YASLI), A(2.7f, KOLLAR)),
            S("d_patlar", 4.6f, A(0, KOPUR), A(.25f, KOPUR, 2), A(.7f, KOPUR, 1), B(.5f, GUL), A(1.2f, BAGIR), A(2.7f, SIRT), B(3.2f, YASLI), A(4.1f, YAN)),
            S("d_selam", 3f, A(0, SELAM), B(.8f, RED), A(1.7f, YASLI)),
            S("d_gidik", 3.2f, A(0, IRKIL), A(.45f, GUL), B(.8f, YOK), A(2.1f, YASLI), B(2.3f, KOLLAR)),
            S("d_yeter", 3.4f, A(0, YETER), B(.4f, GUL), A(1.6f, KOLLAR), B(2.4f, YASLI)));
        static Dictionary<string, Atisma> Kur(params Atisma[] a) { var d = new Dictionary<string, Atisma>(); foreach (var x in a) d[x.ad] = x; return d; }

        // Kişilik: rakibin kendi jestleri, beklerken tuttuğu duruşlar ve dokununca verdiği tepki.
        static readonly Dictionary<string, string[]> ACAR = new Dictionary<string, string[]> {
            { "smasci", new[] { "iste", "yaklas", "capraz" } }, { "duvar", new[] { "toz", "yan" } }, { "file", new[] { "cevir", "yan", "gozum" } },
            { "nova", new[] { "iste", "cevir", "capraz" } }, { "vex", new[] { "gozum", "yan", "yaklas" } }, { "aria", new[] { "cevir", "toz", "yan" } } };
        static readonly string[] SEN = { "cevir", "gozum", "iste", "capraz", "toz", "yaklas" }, KARISIK = { "cevir", "gozum", "iste", "yan", "capraz" }, TOPLU = { "t_dokun", "t_kap", "t_zipla" };
        static readonly Dictionary<string, string> DOKUN = new Dictionary<string, string> { { "smasci", "d_parla" }, { "duvar", "d_tinmaz" }, { "file", "d_dil" }, { "nova", "d_hazir" }, { "vex", "d_sahte" }, { "aria", "d_sirt" } };
        static readonly Durus[] BEKLE_SEN = { YASLI, SALLA, KOLLAR };
        static readonly Dictionary<string, Durus[]> BEKLE = new Dictionary<string, Durus[]> { { "smasci", new[] { CENE, SALLA } }, { "duvar", new[] { KOLLAR, KOLLAR, YAN } }, { "file", new[] { YASLI, YAN } }, { "nova", new[] { SALLA, YASLI } }, { "vex", new[] { YAN, YASLI } }, { "aria", new[] { KOLLAR, SALLA } } };
        static readonly Durus[] BEKLE_KARISIK = { KOLLAR, SALLA, YASLI };
        Durus[] BekleRakip { get { Durus[] l; return id != null && BEKLE.TryGetValue(id, out l) ? l : BEKLE_KARISIK; } }

        // ---- oynatıcı ----
        Durus ben = YASLI, rakip = KOLLAR; float benT, rakipT; public readonly float[] benEk = new float[Durus.N], rakipEk = new float[Durus.N];
        Atisma su; float sa, sal; int sira; bool senAcar, dokunma; float bekle = 3, bekPoz = 8; string id, sonAd; bool sonAcan, sonPoz;
        public System.Action<bool> Zipla;   // topa sıçrar (sen mi)
        public System.Action<bool, int> Tepin;   // (sen mi, ayak)
        public string TaniAd { get { return su != null ? su.ad + (senAcar ? "·sen" : "·rakip") : "bekle"; } }
        // Kamera gerilimi 0–1: burun buruna ve çapraz rakette 1, bağırmada yarım.
        public float Gergin { get { bool a = ben == GOZLER, b = rakip == GOZLER; return a && b || ben == CAPRAZ && rakip == CAPRAZ ? 1 : a || b ? .7f : ben == BAGIR || rakip == BAGIR ? .4f : 0; } }
        void Ben(Durus d) { if (ben != d) { ben = d; benT = 0; } }
        void Rakip(Durus d) { if (rakip != d) { rakip = d; rakipT = 0; } }
        // Kendi oyuncuna dokununca Dolap'taki sevinç oynar: jest kesilir, rakip kollarını kavuşturup başını sallar.
        public void Sevindi() { sevindi = 2; su = null; Ben(DIK); Rakip(RED); bekle = 4.5f; bekPoz = 3; }
        public bool Surer { get { return su != null; } }
        public void Basla(string rakipId)
        {
            id = rakipId; su = null; dokunma = false; var br = BekleRakip; rakip = br[0]; ben = rakip == YASLI ? SALLA : YASLI; bekle = 2.6f; bekPoz = 8; topSay = 0; benT = rakipT = 0; dSay = 0; benTep = rakTep = -1; sevindi = 0;
        }
        public void Durgun(float dt) { if (su != null && dokunma) { Ilerle(dt); if (su != null) return; } ben = rakip = CAPRAZ; }   // hareketi azalt: raketler çapraz, tek durağan kare
        public void Oynat(string ad, bool sen) { su = ATISMA[ad]; sa = 0; sira = 0; senAcar = sen; sonAd = ad; dokunma = ad.StartsWith("d_"); }
        public static IEnumerable<string> Adlar { get { return ATISMA.Keys; } }

        // Dokunma. Sen: ilk dokunuş seçili sevinç (true döner, Afis oynatır), sonrakiler selam ve gıdıklanma. Rakip: kişiliğinin tepkisi,
        // ardından irkilme. 2,4 sn içinde üçüncü dürtme: sabır taşar. Tepkinin ilk saniyesinde yeni tepki başlamaz (yalnız sayılır).
        int dSay, dSen, dRakip; float dT = 9; bool dYan;
        public bool Dokun(bool sen)
        {
            dSay = dT < 2.4f && dYan == sen ? dSay + 1 : 1; dT = 0; dYan = sen;
            if (dSay == 3) { dSay = 0; dT = 9; Oynat(sen ? "d_yeter" : "d_patlar", sen); return false; }
            if (su != null && dokunma && sa < 1) return false;
            if (sen) { int k = dSen++ % 3; if (k == 0) return true; Oynat(k == 1 ? "d_selam" : "d_gidik", true); return false; }
            string ad; if (id == null || !DOKUN.TryGetValue(id, out ad)) ad = "d_tinmaz"; Oynat(dRakip++ % 2 == 0 ? ad : "d_irkil", false); return false;
        }

        // ---- karşıdakinin yüzü ----
        // Sataşılan taraf duruşunu bozmadan yüzüyle cevap verir: kaş çatar ya da göz devirir (jest sürerken ve ardından kısa süre).
        static readonly HashSet<Durus> SATASMA = new HashSet<Durus> { CEVIR, GOZ1, GOZ2, UZAT, ISTE, TOZ, DIL, GUL, BAGIR, SELAM, SANA, SAVUR, SIRT, BOYUN }, DINLER = new HashSet<Durus> { YASLI, KOLLAR, SALLA, YAN, DIK, CENE, RED };
        static readonly HashSet<string> DEVIRIR = new HashSet<string> { "file", "aria", "vex" };
        static readonly YuzIfade CATIK = new YuzIfade { cat = .95f, kisik = .6f, buk = .6f }, BIKKIN = new YuzIfade { kisik = .45f, kasSol = .55f, kasSag = .2f, buk = .7f };
        float benTep = -1, rakTep = -1; int benTepSay;
        void Tepkiler(float dt)
        {
            Tepkile(ref benTep, SATASMA.Contains(rakip) && su != null, DINLER.Contains(ben), dt); bool yeni = benTep == 0; if (yeni) benTepSay++;
            Tepkile(ref rakTep, sevindi > 0 || SATASMA.Contains(ben) && su != null, DINLER.Contains(rakip), dt); if (sevindi > 0) sevindi -= dt;
        }
        // t: tepkinin yaşı (−1 yok). Sataşma bitince 1.6 sn sürüp söner.
        static void Tepkile(ref float t, bool sataan, bool dinler, float dt) { if (!dinler) t = -1; else if (t < 0) t = sataan ? 0 : -1; else { if (sataan && t > TEP_TUT) t = TEP_TUT; t += dt; if (t > TEP_TUT + 1.6f) t = -1; } }
        const float TEP_GEC = .3f, TEP_TUT = 1.7f; float sevindi;
        public YuzIfade? YuzTepki(bool sen)
        {
            float t = (sen ? benTep : rakTep) - TEP_GEC; if (t < 0) return null; bool dev = sen ? benTepSay % 2 == 0 : id != null && DEVIRIR.Contains(id); if (!dev) return CATIK;
            var y = BIKKIN; float w = Mathf.SmoothStep(0, 1, t / .22f) * (1 - Mathf.SmoothStep(0, 1, (t - 1.0f) / .25f));   // göz devirme: yukarıdan bir yandan öbürüne, bir kez
            y.bakDik = w; y.bakYan = w * Mathf.Lerp(-.8f, .8f, Mathf.SmoothStep(0, 1, (t - .2f) / .75f)); y.kisik *= 1 - w; y.kasSag += .35f * w; return y;
        }

        int topSay, topSira;
        void Sec()
        {
            string[] ac; bool sen = Random.value < (sonAcan ? .3f : .65f); sonAcan = sen;
            if (sen) ac = SEN; else if (id == null || !ACAR.TryGetValue(id, out ac)) ac = KARISIK;
            // Her üç jestten biri tüy topla; sayfa açılınca ilk jest de o. Sırayla gelir, arka arkaya aynısı olmaz.
            if (topSay++ % 3 == 0) { Oynat(TOPLU[topSira++ % TOPLU.Length], sen); return; }
            string ad = ac[Random.Range(0, ac.Length)]; for (int i = 0; i < 6 && ad == sonAd; i++) ad = ac[Random.Range(0, ac.Length)];
            Oynat(ad, sen);
        }
        void Ilerle(float dt)
        {
            sa += dt;
            while (sira < su.s.Length && su.s[sira].t <= sa)
            {
                var r = su.s[sira++]; bool sen = r.acan == senAcar; if (r.is_ == 3) { if (Zipla != null) Zipla(sen); } else if (r.is_ > 0 && Tepin != null) Tepin(sen, r.is_ - 1);
                if (sen) Ben(r.d); else Rakip(r.d);
            }
            if (sa >= su.sure) { su = null; dokunma = false; bekle = Random.Range(5f, 8f); bekPoz = Random.Range(2.5f, 4f); }
        }
        public void Adim(float dt, bool yalniz)
        {
            benT += dt; rakipT += dt; sal += dt; dT += dt;
            if (su != null) Ilerle(dt);
            else if (yalniz) Ben(YASLI);
            else
            {   // bekleyiş: duruşlar uzun tutulur; arada yalnız biri, ötekininkinden farklı bir duruşa geçer
                bekle -= dt;
                if ((bekPoz -= dt) <= 0)
                {
                    sonPoz = !sonPoz; var l = sonPoz ? BEKLE_SEN : BekleRakip; var o = sonPoz ? rakip : ben; var d = l[Random.Range(0, l.Length)]; for (int i = 0; i < 4 && d == o; i++) d = l[Random.Range(0, l.Length)];
                    if (d != o) { if (sonPoz) Ben(d); else Rakip(d); } bekPoz = Random.Range(7f, 11f);
                }
                if (bekle <= 0) Sec();
            }
            Tepkiler(dt); Ritim(ben, benT, sal, benEk); Ritim(rakip, rakipT, sal * 1.13f + 4, rakipEk);
        }
        // Duruşun kendi ritmi: gülerken omuzlar seker, köpürürken titrer, esnerken el ağza pat pat vurur… Yaydan sonra eklenir.
        static void Ritim(Durus d, float t, float sal, float[] e)
        {
            System.Array.Clear(e, 0, e.Length); float g = Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .12f) / .3f));
            // Her duruşta canlılık: ağırlık bir ayaktan öbürüne süzülür, gövde ve baş küçük, birbirine kat olmayan hızlarla gezinir.
            // 22 Ara 23:09 (yasin: "daha cool ve az hareket"): genlik yarıya, hız üçte ikiye indi; duran beden yalnız nefes alır gibi.
            e[Durus.KX] = (.008f * Mathf.Sin(sal * .9f) + .002f * Mathf.Sin(sal * 1.9f)) * g; e[Durus.GY] = 1f * Mathf.Sin(sal * .74f) * g; e[Durus.GX] = .5f * Mathf.Sin(sal * 1.3f) * g; e[Durus.BY] = 1.1f * Mathf.Sin(sal * .83f + 1) * g; e[Durus.BZ] = .8f * Mathf.Sin(sal * .61f + 2) * g;
            e[Durus.RX + 1] = .008f * Mathf.Sin(sal * 1.1f) * g; e[Durus.SX + 1] = .008f * Mathf.Sin(sal * 1.3f + 1) * g; e[Durus.RY + 1] = .02f * Mathf.Sin(sal * .9f + .5f) * g;
            RitimEk(d, t, g, e);
        }
        static float Dalga(float t, float bas, float sure) { t = (t - bas) / sure; return t <= 0 || t >= 1 ? 0 : Mathf.Sin(t * Mathf.PI) * Mathf.Sin(t * Mathf.PI); }
        static void RitimEk(Durus d, float t, float g, float[] e)
        {
            if (d == GUL)
            {   // kahkaha: omuz ve karın aynı anda, dizler hafif; her üç "ha"da bir nefes
                float f = t * 4.3f, p = Mathf.Repeat(f, 1), ha = Mathf.Exp(-p * 4) * (Mathf.Repeat(f, 4) < 3 ? 1 : .15f);
                e[Durus.OMZ] += 13 * ha * g; e[Durus.GX] += 7 * ha * g; e[Durus.BX] += -6 * ha * g; e[Durus.KY] += -.022f * ha * g; e[Durus.BZ] += 4 * Mathf.Sin(t * 3.1f) * g;
            }
            else if (d == IRKIL) { e[Durus.KY] += .008f * Mathf.Sin(t * 44) * g; e[Durus.GY] += 1.4f * Mathf.Sin(t * 39) * g; e[Durus.RX] += .012f * Mathf.Sin(t * 47) * g; e[Durus.SX] += .012f * Mathf.Sin(t * 42 + 1) * g; e[Durus.BZ] += 1.2f * Mathf.Sin(t * 41) * g; }
            else if (d == KOPUR) { e[Durus.GY] += 1.3f * Mathf.Sin(t * 41) * g; e[Durus.BY] += 1.1f * Mathf.Sin(t * 47 + 1) * g; e[Durus.OMZ] += 1.5f * Mathf.Sin(t * 38) * g; e[Durus.SX + 1] += .008f * Mathf.Sin(t * 43) * g; e[Durus.RX + 1] += .008f * Mathf.Sin(t * 39 + 2) * g; }
            else if (d == BAGIR) { e[Durus.BY] += 7 * Mathf.Sin(t * 11) * g; e[Durus.GX] += 3 * Mathf.Sin(t * 11 + 1) * g; e[Durus.SX + 2] += .05f * Mathf.Sin(t * 11) * g; e[Durus.RX + 2] += -.05f * Mathf.Sin(t * 11) * g; }
            else if (d == TOPUZAN) { float u = Dalga(t, .55f, .5f) + Dalga(t, 1.35f, .5f); e[Durus.KZ] += .03f * u; e[Durus.KY] += .02f * u; e[Durus.GX] += 2 * u; e[Durus.RX + 1] += .06f * u; e[Durus.RX + 2] += .1f * u; }   // iki kez uzanıp dürter
            else if (d == GOZLER) { e[Durus.KZ] += .008f * Mathf.Sin(t * 1.6f) * g; e[Durus.BZ] += 1.5f * Mathf.Sin(t * 1.1f) * g; }
            else if (d == TOZ) { float c = Mathf.Sin(t * 13); e[Durus.SX] += .07f * c * g; e[Durus.SX + 1] += -.03f * c * g; }
            else if (d == CEVIR) { float a = 720 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((t - .22f) / 1.05f)) * Mathf.Deg2Rad; e[Durus.RY] += Mathf.Sin(a); e[Durus.RY + 1] += Mathf.Cos(a) - 1; }
            else if (d == DIL) { e[Durus.BZ] += 11 * Mathf.Sin(t * 9) * g; e[Durus.SX + 1] += .05f * Mathf.Sin(t * 17) * g; e[Durus.RX + 1] += -.05f * Mathf.Sin(t * 17) * g; }
            else if (d == YOK) e[Durus.BY] += 13 * Mathf.Sin(t * 7.5f) * g * Mathf.Exp(-t * .5f);
            else if (d == CAPRAZ) { e[Durus.KZ] += .008f * Mathf.Sin(t * 2.1f) * g; e[Durus.RX] += .012f * Mathf.Sin(t * 2.1f) * g; e[Durus.RY] += .03f * Mathf.Sin(t * 2.1f) * g; }
            else if (d == RED || d == YETER) e[Durus.BY] += (d == RED ? 8 : 13) * Mathf.Sin(t * (d == RED ? 4.2f : 7.5f)) * g * Mathf.Exp(-t * .7f);   // ağır ağır "hayır"
            else if (d == YASLI || d == OMUZ || d == SELAM) { float p = Mathf.Repeat(t, 5.5f) - 2.6f; if (p > 0 && p < .9f) e[Durus.RY + 1] += .1f * Mathf.Abs(Mathf.Sin(p / .9f * 2 * Mathf.PI)) * g; }   // arada iki kez raketi omzuna vurur
            else if (d == UZAT || d == ISTE) { e[Durus.RY] += .02f * Mathf.Sin(t * 2.2f) * g; e[Durus.RY + 1] += .02f * Mathf.Sin(t * 2.7f) * g; }
            else if (d == BOYUN) { float a = Mathf.Clamp01(t / 1.3f); e[Durus.BZ] += -40 * Mathf.SmoothStep(0, 1, Mathf.Clamp01((a - .45f) / .35f)); }
            else if (d == CENE) e[Durus.BX] += -5 * Mathf.Sin(Mathf.Clamp01((t - .5f) / .9f) * Mathf.PI);   // çenesini bir kez kaldırır: "ne var?"
        }
    }
}
