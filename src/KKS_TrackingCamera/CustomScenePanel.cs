using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using ChaCustom;
using Cinemachine;
using Cysharp.Threading.Tasks;
using KKS_Common;
using Manager;
using UniRx;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class CustomScenePanel : MonoBehaviour
	{
		private class FreeLookCamera : MonoBehaviour
		{
			public CinemachineFreeLook fcam;

			public FreeLookCamera Initialize(Transform top, Transform middle, Transform bottom)
			{
				Camera.main.gameObject.AddComponent<CinemachineBrain>();
				Camera.main.cullingMask = Utl.CullingMaskShow(Camera.main.cullingMask, Def.Layer.VCAM1);
				fcam = Utl.NewGameObject("freelook_" + top.name, base.transform).AddComponent<CinemachineFreeLook>();
				fcam.gameObject.SetLayerRecursively(30);
				fcam.Priority = 10;
				fcam.LookAt = middle;
				fcam.Follow = middle;
				fcam.m_XAxis.m_InputAxisName = "Horizontal";
				fcam.m_YAxis.m_InputAxisName = "Vertical";
				Array.ForEach((from index in Enumerable.Range(0, 3)
					where null != fcam.GetRig(index)
					select index).ToArray(), delegate(int index)
				{
					Transform transform;
					switch (index)
					{
					case 1:
						transform = middle;
						break;
					case 2:
						transform = bottom;
						break;
					default:
						transform = top;
						break;
					}
					fcam.GetRig(index).LookAt = transform;
					fcam.GetRig(index).Follow = transform;
					fcam.m_Orbits[index].m_Height = transform.position.y;
					fcam.m_Orbits[index].m_Radius = 1.5f;
				});
				return this;
			}

			public void OnDestroy()
			{
				if (null != fcam)
				{
					Array.ForEach(Camera.main.gameObject.GetComponents<CinemachineBrain>(), delegate(CinemachineBrain c)
					{
						UnityEngine.Object.Destroy(c);
					});
					UnityEngine.Object.Destroy(fcam.gameObject);
				}
			}
		}

		private static readonly Vector2 windowSize = new Vector2(480f, 127f);

		private UIUtl.GenericWindow window;

		private static SemaphoreSlim semaphoreAdjustTest = new SemaphoreSlim(1, 1);

		public static bool InChaCustomScene => null != Singleton<CustomBase>.Instance;

		private string Message
		{
			get
			{
				return window.Message;
			}
			set
			{
				window.Message = value;
			}
		}

		public static void Toggle(bool add = true)
		{
			CustomScenePanel componentInChildren = GVar.RootObj.GetComponentInChildren<CustomScenePanel>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("CustomScenePanel", GVar.RootObj.transform).AddComponent<CustomScenePanel>();
			}
		}

		private async UniTaskVoid Start()
		{
			float start = Time.realtimeSinceStartup;
			await UIUtl.WaitForSceneLoaded<CustomScene>(null, "Start", "C:\\Rin\\KK_MOD_DEV\\KKS_FreeHAutoPlay\\KKS_TrackingCamera\\CustomScenePanel.cs");
			Utl.LogOutput("Loading Complete: " + string.Join(", ", Scene.NowSceneNames));
			Rect windowRect = new Rect(UIUtl.NativeScreenSize.x - windowSize.x - 2f, 2f, windowSize.x, windowSize.y);
			GameObject gameObject = GameObject.Find("/CustomScene/CustomRoot/FrontUIGroup/CvsDraw/Top/Scroll View");
			if ((bool)gameObject)
			{
				RectTransform component = gameObject.GetComponent<RectTransform>();
				if ((bool)component)
				{
					windowRect.x -= component.rect.width;
				}
			}
			window = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "/CustomScenePanel");
			window.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}).AddTo(this);
			window.Message = $"Start-up time: {Time.realtimeSinceStartup:0.0}({Time.frameCount}), ({Time.realtimeSinceStartup - start:0.0})";
			Utl.LogOutput(window.Message ?? "");
			window.OnMainActionAsObservable.Subscribe(delegate
			{
				int num = UIUtl.Button("Batch Adjust", "Reset Camera", "+");
				if (num != 2 && num == 3)
				{
					window.windowRect.height += ((!Input.GetKey(KeyCode.LeftShift)) ? 1 : (-1));
					window.Message = $"{window.windowRect}";
				}
			}).AddTo(this);
			window.OnMainActionAsObservable.Subscribe(delegate
			{
				TestFunction();
			}).AddTo(this);
		}

		private void TestFunction()
		{
			switch (UIUtl.Button("Batch Adjust Test", "Test", "ChangeHead"))
			{
			case 1:
				AdjustTest().Forget();
				break;
			case 2:
			{
				ChaControl chaCtrl = Singleton<CustomBase>.Instance.chaCtrl;
				RenderTexture renderTexture = (RenderTexture)typeof(CustomTextureControl).GetField("createTex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlBody);
				Utl.LogOutput($"customTexCtrlBody.createTex: {renderTexture.name}, {renderTexture.GetInstanceID()}");
				Texture texture = (Texture)typeof(CustomTextureControl).GetField("texMain", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlBody);
				Utl.LogOutput($"customTexCtrlBody.texMain: {texture.name}, {texture.GetInstanceID()}");
				RenderTexture renderTexture2 = (RenderTexture)typeof(CustomTextureControl).GetField("createTex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlFace);
				Utl.LogOutput($"customTexCtrlFace.createTex: {renderTexture2.name}, {renderTexture2.GetInstanceID()}");
				Texture texture2 = (Texture)typeof(CustomTextureControl).GetField("texMain", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlFace);
				Utl.LogOutput($"customTexCtrlFace.texMain: {texture2.name}, {texture2.GetInstanceID()}");
				break;
			}
			case 3:
				Singleton<CustomBase>.Instance.chaCtrl.ChangeHead(forceChange: true);
				break;
			}
		}

		private async UniTask<bool> BatchAdjustTest()
		{
			if (!AdjustBody.SelectTopMenu(AdjustBody.TopMenu.tglSystem))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			if (!AdjustBody.ToggleSystemMenu(AdjustBody.SystemMenu.tglLoadChara))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			CustomCharaFile ccf = Singleton<CustomBase>.Instance.GetComponentInChildren<CustomCharaFile>();
			if (null == ccf)
			{
				return false;
			}
			CustomFileWindow cfw = ccf.GetComponentInChildren<CustomFileWindow>();
			if (null == cfw)
			{
				return false;
			}
			CustomFileInfoComponent[] cfis = (from c in ccf.GetComponentsInChildren<CustomFileInfoComponent>()
				where !c.info.isDefaultData
				select c).ToArray();
			string[] fileNames = cfis.Select((CustomFileInfoComponent c) => c.info.FileName).ToArray();
			foreach (int index in Enumerable.Range(0, fileNames.Length))
			{
				if (0 < index)
				{
					cfis = (from c in ccf.GetComponentsInChildren<CustomFileInfoComponent>()
						where !c.info.isDefaultData
						select c).ToArray();
				}
				CustomFileInfoComponent cfi = Array.Find(cfis, (CustomFileInfoComponent c) => fileNames[index] == c.info.FileName);
				if (null == cfi)
				{
					return false;
				}
				string text = $"{index + 1}/{fileNames.Length}";
				text += $", index: {cfi.info.index}";
				text += $", show: {cfi.info.show}";
				text = text + ", name: " + cfi.info.name;
				text = (Message = text + ", FileName: " + cfi.info.FileName);
				Utl.LogOutput(text);
				if (!UIUtl.SetToggle(cfi.gameObject))
				{
					return false;
				}
				await UniTask.DelayFrame(1);
				cfw.btnChaLoadLoad.onClick.Invoke();
				await UniTask.DelayFrame(1);
				if (!(await AdjustBody.AdjustAll(cfi)))
				{
					return false;
				}
				await UniTask.DelayFrame(1);
			}
			return true;
		}

		private async UniTask<bool> AdjustTest()
		{
			bool result = false;
			if (!(await semaphoreAdjustTest.WaitAsync(0)))
			{
				return result;
			}
			try
			{
				result = await BatchAdjustTest();
				if (!result)
				{
					Message = "処理を中断しました。";
					Utl.LogOutput(Message);
				}
			}
			finally
			{
				semaphoreAdjustTest.Release();
			}
			return result;
		}
	}
}
