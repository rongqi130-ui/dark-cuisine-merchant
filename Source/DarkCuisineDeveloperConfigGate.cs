using HarmonyLib;

// Only the mod's own configuration widget is gated. Never change native trust settings.
public static class DarkCuisineDeveloperConfigGate {
 static CustomUIWindow current;
 public static void Bind(LoadedMod mod,CustomUIWindow window){
  if(mod==null||mod.Manifest==null||mod.Manifest.ID!=DarkCuisineDeveloperTools.ModId)return;
  current=window;Refresh();
 }
 public static void Clear(){current=null;}
 public static void Refresh(){
  if(current==null)return;if(!current.IsAlive){current=null;return;}
  bool allowed=DarkCuisineDeveloperTools.DeveloperMode;
  var widget=current.Get(DarkCuisineDeveloperTools.SettingKey);
  if(widget!=null&&widget.IsAlive){widget.SetInteractable(allowed);if(!allowed&&widget.toggle!=null&&widget.toggle.isOn)widget.toggle.SetIsOnWithoutNotify(false);}
  var label=current.Get("label_"+DarkCuisineDeveloperTools.SettingKey);
  if(label!=null&&label.IsAlive)label.SetText(allowed?"启用 F9 开发测试":"启用 F9 开发测试（需先开启本模组开发者模式）");
 }
}

[HarmonyPatch(typeof(ModConfigWindow),"Open")]
public static class DarkCuisineDeveloperConfigOpenPatch {
 static void Postfix(LoadedMod __0,CustomUIWindow __result){DarkCuisineDeveloperConfigGate.Bind(__0,__result);}
}
