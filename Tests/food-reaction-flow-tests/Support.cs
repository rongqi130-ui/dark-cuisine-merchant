using System.Collections.Generic;
public class StoreClientInstance {public StoreClient client;public StoreClient GetClientBlueprint(){return client;}}
public class StoreStation {public static StoreStation Instance=new StoreStation();public int dayCounter=10;}
public static class ModHelper {public static Dictionary<string,int> data=new Dictionary<string,int>();public static int GetModDataInt(string m,string k,int d){int n;return data.TryGetValue(k,out n)?n:d;}public static void SetModDataInt(string m,string k,int v){data[k]=v;}}
public static class DarkCuisineHistory {public static List<string> logs=new List<string>();public static void Add(string s){logs.Add(s);}}
public static class DarkCuisineRecipes {public class Recipe{public string id;}public static Recipe[] recipes={new Recipe{id="meat_burger"},new Recipe{id="happy_drink"}};}
public partial class StoreClient { }
public class SecData {
 public void CheckSoldContraband(GameItem i){}public void CheckSoldEndangermentItem(GameItem i){}public void CheckSoldDirtyWater(GameItem i){}public void CheckSoldChem(GameItem i){}
}

