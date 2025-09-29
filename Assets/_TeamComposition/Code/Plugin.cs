using BepInEx;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[BepInDependency("com.willis.rounds.unbound")]
[BepInDependency("pykess.rounds.plugins.moddingutils")]
[BepInDependency("pykess.rounds.plugins.cardchoicespawnuniquecardpatch")]
[BepInPlugin("com.adamklein.teamcomposition", "TeamComposition", "0.0.0")]
[BepInProcess("Rounds.exe")]
public class Plugin: BaseUnityPlugin{
	internal static string modInitials = "TC";
	internal static AssetBundle asset;
	void Awake(){
		asset = Jotunn.Utils.AssetUtils.LoadAssetBundleFromResources("teamcomposition", typeof(Plugin).Assembly);
		
	}
	void Start(){
		asset.LoadAsset<GameObject>("ModCards").GetComponent<CardHolder>().RegisterCards();
		
	}
}

