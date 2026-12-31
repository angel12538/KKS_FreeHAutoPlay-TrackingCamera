using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Illusion.Component;
using InputAsRx.Triggers;
using KKS_Common;
using Manager;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KKS_TrackingCamera
{
	public class MainController : MonoBehaviour
	{
		private static Dictionary<string, int> SceneLoadCount = new Dictionary<string, int>();

		private void Start()
		{
			IObservable<(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)> source = ObservableSceneEvent.SceneLoadedAsObservable();
			source.Subscribe(delegate((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x)
			{
				int num = 0;
				string key = Manager.Scene.NowSceneNames[0];
				if (SceneLoadCount.ContainsKey(key))
				{
					num = ++SceneLoadCount[key];
				}
				else
				{
					SceneLoadCount.Add(key, num);
				}
				Utl.LogOutput(string.Format("Load: {0}, {1}, {2}, [{3}], {4}", x.scene.name, x.scene.path, x.mode, string.Join(", ", Manager.Scene.NowSceneNames), num));
			}).AddTo(this);
			source.Where(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "CustomScene" == x.scene.name && ConfigManager.Config.privateUse).Subscribe(delegate
			{
				CustomSceneBase.Toggle();
			}).AddTo(this);
			IObservable<(UnityEngine.SceneManagement.Scene, LoadSceneMode)> source2 = source.Where(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "HProc" == x.scene.name);
			source2.Subscribe(delegate
			{
				GVar.UICanvas = GameObject.Find("/Canvas")?.GetComponent<Canvas>();
				if (Def.Debug && null != GVar.UICanvas)
				{
					Image image = UICreator.CreateImage(GVar.UICanvas.gameObject, "BlockImage");
					image.rectTransform.SetAnchor(AnchorPresets.StretchAll);
					image.raycastTarget = false;
					image.color = Color.gray.ChangeAlpha(0.95f);
				}
			}).AddTo(this);
			if (Def.Debug)
			{
				source2.Subscribe(delegate
				{
					Rect rect = CamUtl.ShrinkCameraRect();
					Camera.main.rect = rect;
					HideMainCamera();
				}).AddTo(this);
			}
			source.Where(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "HProc" == x.scene.name).DelayFrame(2).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					await UIUtl.WaitForSceneLoaded<HSceneProc>(null, "Start", "C:\\Rin\\KK_MOD_DEV\\KKS_FreeHAutoPlay\\KKS_TrackingCamera\\KKS_TrackingCamera.cs");
					GVar.HFlag = Manager.Scene.GetRootComponent<HFlag>("HProc");
					GVar.HSceneProc = Manager.Scene.GetRootComponent<HSceneProc>("HProc");
					GVar.ShortcutKey = Manager.Scene.GetRootComponent<ShortcutKey>("HProc");
					if (Def.Debug)
					{
						Utl.SetMainCameraPosition(new Vector3(0f, 1f, 3f), addition: true);
						ShowMainCamera();
						Camera main = Camera.main;
						string n = "BlockCanvas";
						if (null == main.transform.parent.Find(n))
						{
							Canvas canvas = Utl.CreateCanvas(main.transform.parent, n, RenderMode.ScreenSpaceCamera, main, addCamera: true);
							Image image = UICreator.CreateImage(canvas.gameObject, "BlockImage");
							image.rectTransform.SetAnchor(AnchorPresets.StretchAll);
							image.raycastTarget = false;
							image.color = Color.black.ChangeAlpha(0.985f);
							int num = 4;
							Vector2Int vector2Int = new Vector2Int(num, num);
							Texture2D texture2D = new Texture2D(vector2Int.x, vector2Int.y);
							texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.FILL)));
							(AnchorPresets, PivotPresets)[] array = new(AnchorPresets, PivotPresets)[4]
							{
								(AnchorPresets.HorStretchTop, PivotPresets.MiddleCenter),
								(AnchorPresets.VertStretchRight, PivotPresets.MiddleCenter),
								(AnchorPresets.HorStretchBottom, PivotPresets.MiddleCenter),
								(AnchorPresets.VertStretchLeft, PivotPresets.MiddleCenter)
							};
							for (int i = 0; i < array.Length; i++)
							{
								(AnchorPresets, PivotPresets) tuple = array[i];
								RawImage rawImage = UICreator.CreateRawImage(canvas.gameObject, "Frame");
								rawImage.texture = texture2D;
								rawImage.rectTransform.sizeDelta = vector2Int;
								rawImage.raycastTarget = false;
								rawImage.color = (Color.gray / 2f).ChangeAlpha(1f);
								rawImage.rectTransform.SetAnchor(tuple.Item1);
								rawImage.rectTransform.SetPivot(tuple.Item2);
							}
						}
					}
					bool timeout = false;
					Observable.TimerFrame(10).Subscribe(delegate
					{
						timeout = true;
					});
					await UniTask.WaitUntil(() => (Singleton<SharedData>.Instance.GirlInfos != null && Singleton<SharedData>.Instance.GirlInfos.Length != 0) | timeout);
					if (!(null != TCameraManager.Inst) && !(null == Singleton<SharedData>.Instance) && Singleton<SharedData>.Instance.GirlInfos != null && Singleton<SharedData>.Instance.GirlInfos.Length > 0)
					{
						TCameraManager.Toggle();
					}
				});
			})
				.AddTo(this);
			IObservable<UnityEngine.SceneManagement.Scene> source3 = ObservableSceneEvent.SceneUnloadedAsObservable();
			source3.Subscribe(delegate(UnityEngine.SceneManagement.Scene s)
			{
				Utl.LogOutput(string.Format("Unload: {0}, {1}, {2}, [{3}]", s.name, s.path, s.rootCount, string.Join(", ", Manager.Scene.NowSceneNames)));
			}).AddTo(this);
			source3.Where((UnityEngine.SceneManagement.Scene scene) => "HProc" == scene.name).Subscribe(delegate
			{
				GVar.HFlag = null;
				GVar.HSceneProc = null;
			}).AddTo(this);
			source3.Where((UnityEngine.SceneManagement.Scene scene) => "CustomScene" == scene.name).Subscribe(delegate
			{
				CustomScenePanel.Toggle(add: false);
				CustomSceneBase.Toggle(add: false);
			}).AddTo(this);
			Hooks.CvsExit_ExitScene_PrefixAsObservable.Subscribe(delegate(string method)
			{
				Utl.LogOutput("ExitScene: " + method);
				TCameraBase.AllCloseAsync(null, fade: false).Forget();
				SimpleAdjustBodyPanel.Toggle(add: false).Forget();
			}).AddTo(this);
			if (!ConfigManager.Config.privateUse)
			{
				return;
			}
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.T)
					select KeyCode.T).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftShift)
				select _).Subscribe(delegate
			{
				if (Manager.Scene.NowSceneNames.Contains("CustomScene"))
				{
					CustomSceneTestPanel.Toggle();
				}
				else
				{
					TestPanel.Toggle();
				}
			}).AddTo(this);
		}

		private static void HideMainCamera()
		{
			ShowMainCamera(show: false);
		}

		private static void ShowMainCamera(bool show = true)
		{
			float num = 0f;
			if (show && 0f > Camera.main.rect.x)
			{
				num = 1f;
			}
			else if (!show && 0f <= Camera.main.rect.x)
			{
				num = -1f;
			}
			if (0f != num)
			{
				Camera.main.rect = new Rect(Camera.main.rect.x + num, Camera.main.rect.y, Camera.main.rect.width, Camera.main.rect.height);
			}
		}
	}
}
