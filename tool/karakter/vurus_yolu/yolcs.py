# VurusYolu.cs'i Unity'siz derlenecek hale getirir (tablo dosyadan okunur) → IS/Yol_.cs
import os, sys
B = os.path.dirname(os.path.abspath(__file__)); c = open(os.path.join(B, '../../../unity/BirdieSmash/Assets/BirdieSmash/Game/VurusYolu.cs')).read(); i = c.index('        string yolAd'); j = c.rindex('    }\n}')
a = 'var ta = Resources.Load<TextAsset>("karakter/vurus_yolu"); if (ta == null) { Debug.LogWarning("vuruş yolu yok"); return null; }'; assert a in c
open(sys.argv[1], 'w').write('using UnityEngine; using System.Collections.Generic;\npublic partial class PV {\n' + c[i:j].replace(a, 'var ta = System.IO.File.ReadAllBytes(YOL_YOL);').replace('ta.bytes', 'ta').replace('Resources.UnloadAsset(ta);', '') + '}\n')
