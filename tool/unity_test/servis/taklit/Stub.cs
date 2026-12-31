using System.Collections.Generic; using UnityEngine; using BirdieSmash.Core;
namespace BirdieSmash.Game {
public static class Kalite{ public static int Basamak=2; public static void Canli(){} public static void Hareket(){} public static void KadrajGolge(float f){} }
public static class Yerel{ public static bool HareketAzalt()=>false; public static float YaziOlcek()=>1; public static string TercihDil()=>"tr"; }
public static class L{ public static bool Gecerli(string s)=>s=="tr"||s=="en"; public static string T(string s)=>s; }
public static class Bulut{ public static void Esitle(){} }
public static class CourtView{ public static Dictionary<string,int> SAHA=new Dictionary<string,int>{{"salon",1}}; }
public partial class GameRoot{ public static string[] KAMERA_SIRA={"yayin","alcak","ust"};public static void OgrenilenYenile(){} }
public partial class UiKok:MonoBehaviour{ public static readonly Color LIMON=Kit.Hex("#C9EE4B"),RAKIP=Kit.Hex("#E99BFF"); }
public static class Vitrin{ public static readonly Dictionary<string,string> RAK_RENK=new Dictionary<string,string>{{"beyaz","#f2f2ee"},{"siyah","#26262b"},{"kirmizi","#e23b3b"},{"limon","#d8ff5a"},{"mavi","#3b7be2"},{"turuncu","#ff8a2a"},{"pembe","#e8508f"},{"mor","#8a5ae2"}}; }
}
