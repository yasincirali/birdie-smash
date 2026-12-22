import sys, re
src = open(sys.argv[1]).read().split("\n")
def fonk(imza):
    for i, l in enumerate(src):
        if imza in l and not l.strip().startswith("//"):
            # tek satır mı?
            out = []; d = 0; basladi = False
            for j in range(i, len(src)):
                s = src[j]; out.append(s)
                kod = re.sub(r'"(\\.|[^"\\])*"', '""', s); kod = kod.split("//")[0]
                for ch in kod:
                    if ch == '{': d += 1; basladi = True
                    elif ch == '}': d -= 1
                if basladi and d == 0: return "\n".join(out)
    raise SystemExit("yok: " + imza)
import os
imzalar = os.environ.get("EK","").split("|") + ["static float DiskoA(", "static float GelC(", "static float OpA(", "static float KalcaKay(", "static float Kademe(", "static void KarEvre(", "static float FisekPompa(",
  "static float Evre(", "static float Zarf(", "static float SevincDik(", "void SevincBacak(", "void RaketDik(",
  "static void IK(", "void Kat(", "static void KokEgri(", "void SevincPoz(", "void GirmeKoru()", "void BasKur()", "float BasR()", "void RaketKoru(", "float RaketGir(", "void GovdeKur()", "void GovdeDunya()", "float GovdeGir(", "void GovdeKoru(", "float KolGovdeGir("]
satirlar = []
for l in src:
    t = l.strip()
    if re.match(r'(public )?const (float|int) ', t) and any(k in t for k in ("KIVIR_W", "Z_HAZIR", "YILDIZ_P", "BAS_GECIKME", "RAKET_BAS", "KTOP_P")): satirlar.append(t)
    if t.startswith("readonly Quaternion[] sevKayit") or t.startswith("readonly Vector3[] sevAyak") or t.startswith("[System.NonSerialized] public int TaniBacakKod") or t.startswith("bool basKuruldu;") or t.startswith("public float GirmeTani") or t.startswith("const int GOVDE_KES") or t.startswith("static readonly string[] GOVDE_KEMIK") or t.startswith("int govdeN;") or t.startswith("readonly Transform[] gKem") or t.startswith("readonly Vector3[] gYer") or t.startswith("readonly Vector2[] gR") or t.startswith("readonly float[] gTaban") or t.startswith("static readonly string[] SOL_RAKETTE") or t.startswith("public const float BILEK_BUK") or t.startswith("Transform[] kParmak;") or t.startswith("public float TaniBilekAsim") or t.startswith("public float TaniUstKol") or t.startswith("//SACYOLU"):
        satirlar.append(t)
print("using UnityEngine; using System.Collections.Generic;\npublic partial class PV {")
print("\n".join(satirlar))
for i in imzalar:
    if i: print(fonk(i))
print("}")
