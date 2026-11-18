using System;

// Use the game's per-mod configuration, never a save field or a bundled config file.
public static class DarkCuisineDeveloperTools {
 public const string ModId="dark.cuisine.merchant",SettingKey="EnableDeveloperTools";
 static ConfigEntry<bool> setting;
 public static bool DeveloperMode {
  get{
   var mods=ModLoader.Mods;if(mods==null)return false;
   foreach(var mod in mods)if(mod!=null&&mod.IsEnabled&&mod.Manifest!=null&&mod.Manifest.ID==ModId)return mod.TrustRecord!=null&&mod.TrustRecord.developerMode;
   return false;
  }
 }
 public static bool Enabled {get{return setting!=null&&setting.Value&&DeveloperMode;}}
 public static void Initialize(){
  setting=null;
  try{
   var config=ModHelper.GetConfig(ModId);
   if(config!=null)setting=config.Define(SettingKey,false,"开发测试",()=>"启用 F9 开发测试",()=>"需先开启本模组的开发者模式。默认关闭；部分测试会改变当前存档，请使用测试存档。关闭任一开关即收起面板。",false);
  }catch(Exception e){UnityEngine.Debug.LogWarning("[DarkCuisine] Developer tools remain disabled: "+e.Message);}
 }
 public static void Shutdown(){setting=null;DarkCuisineDeveloperConfigGate.Clear();}
 // Return true only on opening, so icon refresh never runs for a disabled hotkey.
 public static bool TryToggle(ref bool open,bool pressed){
  if(!Enabled){open=false;return false;}
  if(!pressed)return false;
  open=!open;return open;
 }
}
