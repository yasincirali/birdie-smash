using System;

namespace BirdieSmash.Core
{
    // 2026-12-17 (yasin: "turlar 7 sayı üzerinden finaller 15 sayı üzerinden olsun, tüm önerilerini uygula"): uzun maçlara
    // çeşitlilik. Dört parça, hepsi çevrimdışı maçta (online, antrenman ve görevde yok; online yalnız görünür yazıyı alır):
    //  1. Mola: gerçek badmintonda 21'de 11'e ilk ulaşan taraf için 60 sn ara verilir (BWF Law 16.2). Burada maçın ortasında
    //     (MolaSayisi: 21 → 11, 15 → 8, 11 → 6, 7 → 4) bir kez ~4 sn ara: skor, rakibin zayıf yanı üzerine tek satır koç ipucu ve
    //     rakibin yeni planı. Dokununca geçilir. 5 sayılık maçta mola yok (çok kısa).
    //  2. Taktik değişimi: rakip moladan sonra ya da 3 sayı geride kalınca (hangisi önce gelirse) bir kez oyununu değiştirir.
    //     Tarzın en az kullandığı baş üstü vuruşu öne çıkar (+.25, sonra toplam 1'e ölçeklenir), alttan eşi de; ana yeri ona
    //     göre ileri ya da geri kayar. Yarım maç kaydında saklanır, sürdürülen maçta aynı plan tekrar uygulanır.
    //  3. Uzun ralli (> 10 vuruş): kamera biraz yaklaşır (GameRoot, hareketi azaltta yok), seyirci yalnız sayıda daha çok alkışlar
    //     (ralli içinde ses yükselmez: yasin 2026-11-19 "Badminton maçları sesli olmaz"), kazandığın her uzun ralli +2 Tüy, maç
    //     başına en çok 5 (10 Tüy). Süreli değil, kaçırılamaz: maç sonu ödülüne eklenir (kaybetsen de kazandığın ralliler sayılır).
    //  4. Kritik sayı: maç sayısında ortada büyük yazı (online dahil, yalnız görünüm) ve çevrimdışında servisten önce biraz uzun
    //     bekleme. Rakibin maç sayısını kurtarınca kısa ağır çekim (yeni); maç sayısını kazanınca mevcut ağır çekim. Kayıp hiç
    //     ağır çekimde gösterilmez. Tek oyunluk maçta "oyun sayısı" maç sayısının kendisidir, ayrı yazı yoktur.
    public partial class Match
    {
        public const float MOLA_SURE = 4f, KRITIK_BEKLE = 1.3f;
        public const int TAKTIK_GERI = 3, UZUN_RALLI = 10, UZUN_TUY = 2, UZUN_AZAMI = 5;
        public static int MolaSayisi(int t) { return t >= 7 ? (t + 1) / 2 : 0; }
        public const int TAKTIK_YOK = 0, TAKTIK_FILE = 1, TAKTIK_HUCUM = 2, TAKTIK_DERIN = 3;

        public bool mola, molaOldu; public string molaIpucu; public object molaArg;
        public int taktik, uzunRalli;
        public int UzunRalliTuy { get { return uzunRalli * UZUN_TUY; } }

        /// Mola, taktik ve uzun ralli Tüy'ü açık mı: çevrimdışı gerçek maç, en az 7 sayı.
        bool Cesitli { get { return ogr == null && uzak == null && Dril == null && target >= 7; } }

        /// Kritik sayı yazısı (ortadaki büyük şerit): maç sayısı ya da son sayı. Sayı arasında ve ilk vuruşa dek görünür.
        public string KritikYazi
        {
            get
            {
                if (ogr != null || matchDone || mola || rally > 0) return null;
                int mp = MacSayisiDurum();
                return mp == 2 ? "Son sayı kazanır" : mp == 0 ? "Maç sayısı" : mp == 1 ? "Rakibin maç sayısı" : null;
            }
        }

        // Point() maç bitmediyse çağırır (skor yazıldıktan, bekleme süresi kurulduktan sonra). mpOnce: sayıdan önce kimin maç
        // sayısıydı (MacSayisiDurum, -1 yok); rakibinkini ben aldıysam kurtarış.
        // Uzun ralli Tüy'ü maçın son sayısında da sayılır (Point, matchDone dalından önce).
        void UzunRalliSay(string winner, int ralliBoy)
        {
            if (ralliBoy > UZUN_RALLI && winner == "me" && Cesitli && uzunRalli < UZUN_AZAMI)
            { uzunRalli++; Say(null, "uzun", Court.MID, Court.NET, 2.5f, "Uzun ralli +" + UZUN_TUY + " Tüy", 3); }
        }
        void CesitliSayi(string winner, int mpOnce)
        {
            if (uzak == null && ogr == null && !reduce && winner == "me" && mpOnce == 1) { slow = .35f; slowT = .6f; }   // maç sayısı kurtarıldı (kayıp hiç ağır çekim değil)
            if (uzak == null && ogr == null && Dril == null && KritikYazi != null) betweenT = Math.Max(betweenT, KRITIK_BEKLE);
            if (!Cesitli) return;
            int a = sc[0], b = sc[1];
            if (!molaOldu && Math.Max(a, b) >= MolaSayisi(target))
            {
                molaOldu = true; mola = true; betweenT = Math.Max(betweenT, MOLA_SURE);
                MolaIpucuSec();
                if (taktik == TAKTIK_YOK) TaktikDegistir(false);
            }
            else if (taktik == TAKTIK_YOK && a - b >= TAKTIK_GERI) TaktikDegistir(true);
        }

        /// Molayı geç (dokunuş): kalan bekleme kısalır, servis hemen kurulur.
        public void MolaGec() { if (mola && between && !matchDone) betweenT = Math.Min(betweenT, .25f); }

        // Koç ipucu: önce rakibin sayı kaynağı (2+), sonra kendi dışarılarım, yoksa tarzın zayıf yanı (stil.ipucu, çevrili).
        // Cümleler maç sonu ipucuyla aynı (Ozet.Ipucu): yeni çeviri gerekmez.
        void MolaIpucuSec()
        {
            molaArg = null;
            int rs = rakipSmacSayi, rf = rakipFileSayi;
            if (Math.Max(rs, rf) >= 2) { molaArg = RakipAd(false); molaIpucu = rs >= rf ? "{0} smaçla sayı topladı: biraz geride bekle, smaçı karşılamaya hazır ol." : "{0} file önüne bıraktı: vurduktan sonra ortaya dön, öne erken çık."; }
            else if (outsBen >= 2) { molaArg = outsBen; molaIpucu = "{0} vuruşun dışarı gitti: çizgiden biraz içeriye nişan al."; }
            else molaIpucu = !string.IsNullOrEmpty(stil.ipucu) ? stil.ipucu : "Uzun rallide nefesini clear ile topla.";
        }

        /// Tarzın planı: en az kullandığı baş üstü vuruş (ilk en küçük). smaç → hücum, clear → derin, drop → file.
        public static int TaktikSec(Style st)
        {
            if (st == null || st.ustK == null || st.ustP == null) return TAKTIK_YOK;
            int en = 0; for (int i = 1; i < st.ustP.Length; i++) if (st.ustP[i] < st.ustP[en]) en = i;
            switch (st.ustK[en]) { case "smash": return TAKTIK_HUCUM; case "clear": return TAKTIK_DERIN; case "drop": return TAKTIK_FILE; }
            return TAKTIK_YOK;
        }
        public static string TaktikYazi(int t)
        {
            return t == TAKTIK_FILE ? "{0} fileye geldi: kısa toplara hazır ol." : t == TAKTIK_HUCUM ? "{0} hücuma geçti: smaçlara hazır ol." : t == TAKTIK_DERIN ? "{0} derinden oynuyor: arka çizgiyi koru." : null;
        }

        void TaktikDegistir(bool yaz)
        {
            int t = TaktikSec(stil); if (t == TAKTIK_YOK) return;
            taktik = t; TaktikUygula(t);
            if (yaz) Say(null, "taktik", Court.MID, Court.NET, 2.5f, string.Format(TaktikYazi(t), RakipAd(false)), 3);
        }

        // Kopya tarz: kaynak (stil.json, serbest maçın taban nesnesi) değişmez. Diziler de kopyalanır (Clone sığ).
        void TaktikUygula(int t)
        {
            var st = stil.Clone(); st.ustP = (float[])stil.ustP.Clone(); st.altP = stil.altP != null ? (float[])stil.altP.Clone() : null;
            string ust = t == TAKTIK_HUCUM ? "smash" : t == TAKTIK_DERIN ? "clear" : "drop", alt = t == TAKTIK_HUCUM ? "drive" : t == TAKTIK_DERIN ? "clear" : "drop";
            Arttir(st.ustK, st.ustP, ust); Arttir(st.altK, st.altP, alt);
            st.ev = Clamp(st.ev + (t == TAKTIK_FILE ? -.4f : t == TAKTIK_DERIN ? .4f : .2f), 2f, 3.8f);
            stil = st;
        }
        static void Arttir(string[] K, float[] P, string ad)
        {
            if (K == null || P == null) return; int i = Array.IndexOf(K, ad); if (i < 0) return;
            P[i] += .25f; float top = 0; foreach (var p in P) top += p; for (int j = 0; j < P.Length; j++) P[j] /= top;
        }
    }
}
