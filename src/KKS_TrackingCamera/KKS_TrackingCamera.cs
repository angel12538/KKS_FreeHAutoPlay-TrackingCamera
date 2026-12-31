using System;
using BepInEx;
using Cysharp.Threading.Tasks;
using HarmonyLib;
using InputAsRx.Triggers;
using KKS_Common;
using UniRx;
using UnityEngine;

namespace KKS_TrackingCamera
{
	[BepInProcess("KoikatsuSunshine_VR")]
	[BepInProcess("KoikatsuSunshine")]
	[BepInPlugin("KKS_TrackingCamera", "KKS_TrackingCamera", "0.0.16.0")]
	public class KKS_TrackingCamera : BaseUnityPlugin
	{
		private const string PluginGuid = "KKS_TrackingCamera";

		private const string PluginName = "KKS_TrackingCamera";

		private const string PluginVersion = "0.0.16.0";

		internal static readonly string PLUGIN_NAME = "KKS_TrackingCamera";

		private void Awake()
		{
			Utl.LogOutput(true, $"{Application.unityVersion}, {DateTime.Now:yyyy-MM-dd HH:mm:ss.ff}");
		}

		private void Start()
		{
			Harmony.CreateAndPatchAll(typeof(Hooks));
			ConfigManager.Load();
			GVar.RootObj = Utl.NewGameObject("KKS_TrackingCamera");
			UnityEngine.Object.DontDestroyOnLoad(GVar.RootObj);
			GVar.RootObj.AddComponent<MainController>();
			GVar.RootCanvas = Utl.CreateCanvas(GVar.RootObj.transform);
			GVar.RootCanvas.sortingOrder = -5;
			GVar.NotificationCanvas = Utl.CreateCanvas(GVar.RootObj.transform, "NotificationCanvas");
			GVar.PrefabRoot = Utl.NewGameObject("PrefabRoot", GVar.RootCanvas.transform);
			GVar.PrefabRoot.SetActive(value: false);
			GVar.RootObj.AddComponent<SharedData>();
			if (Def.Debug)
			{
				Hooks.HSceneProc_ChangeAnimator_PostFixAsObservable.Subscribe(delegate
				{
					Utl.LogOutput("ChangeAnimator: " + GVar.HFlag.nowAnimationInfo.nameAnimation);
				});
			}
			UniTask.Void(async delegate
			{
				await UniTask.DelayFrame(2);
				NotificationCenter.Create();
				if (Def.Debug || ConfigManager.Config.privateUse)
				{
					DebugLogManager debugLogManager = UICreator.CreateUIObject("IngameDebugConsole", GVar.RootCanvas.gameObject).AddComponent<DebugLogManager>();
					(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.G)
							select KeyCode.G).Do(delegate(KeyCode key)
						{
							UIUtl.DisableShortcutKeyInCurrentFrame(key);
						})
						where !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftShift)
						select _).Subscribe(delegate
					{
						debugLogManager.ToggleWindowAndPopup();
					}).AddTo(this);
				}
			});
		}
	}
}
