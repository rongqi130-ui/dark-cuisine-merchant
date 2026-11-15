using System;using System.Collections.Generic;
namespace UnityEngine{public class Sprite{}}
public class LabMod{public bool IsEnabled=true;public LabManifest Manifest=new LabManifest();public Dictionary<string,UnityEngine.Sprite> Sprites=new Dictionary<string,UnityEngine.Sprite>();}public class LabManifest{public string ID="dark.cuisine.merchant";}public static class ModLoader{public static List<LabMod> Mods=new List<LabMod>();}
public static class DarkCuisineRat{public const string MorselId="dc_ing_rat_morsel",MeatId="dc_ing_rat_meat";}

