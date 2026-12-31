using System;
using BepInEx;
using Cysharp.Threading.Tasks;
using HarmonyLib;
using KKS_Common;
using UnityEngine;

namespace KKS_FreeHAutoPlay
{
	[BepInProcess("KoikatsuSunshine_VR")]
	[BepInProcess("KoikatsuSunshine")]
	[BepInPlugin("KKS_FreeHAutoPlay", "KKS_FreeHAutoPlay", "0.0.16.0")]
	public class KKS_FreeHAutoPlay : BaseUnityPlugin
	{
		private const string PluginGuid = "KKS_FreeHAutoPlay";

		private const string PluginName = "KKS_FreeHAutoPlay";

		private const string PluginVersion = "0.0.16.0";

		internal static readonly string PLUGIN_NAME = "KKS_FreeHAutoPlay";

		private void Awake()
		{
			Utl.LogOutput(true, $"{Application.unityVersion}, {DateTime.Now:yyyy-MM-dd HH:mm:ss.ff}");
		}

		private void Start()
		{
			Harmony.CreateAndPatchAll(typeof(Hooks));
			ConfigManager.Load();
			GVar.RootObj = Utl.NewGameObject("KKS_FreeHAutoPlay");
			UnityEngine.Object.DontDestroyOnLoad(GVar.RootObj);
			GVar.RootObj.AddComponent<MainController>();
			GVar.RootCanvas = Utl.CreateCanvas(GVar.RootObj.transform);
			GVar.RootCanvas.sortingOrder = -3;
			GVar.NotificationCanvas = Utl.CreateCanvas(GVar.RootObj.transform, "NotificationCanvas");
			GVar.PrefabRoot = Utl.NewGameObject("PrefabRoot", GVar.RootCanvas.transform);
			GVar.PrefabRoot.SetActive(value: false);
			GVar.RootObj.AddComponent<FreeHAutoPlay.ChaFileStars>();
			UniTask.Void(async delegate
			{
				await UniTask.DelayFrame(2);
				NotificationCenter.Create();
				TooltipImage.Create();
			});
		}
	}
}
