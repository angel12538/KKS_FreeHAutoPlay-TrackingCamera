using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ChaCustom;
using Cysharp.Threading.Tasks;
using Illusion.Extensions;
using InputAsRx.Triggers;
using KKS_Common;
using Manager;
using TMPro;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class CustomSceneBase : MonoBehaviour
	{
		private static CustomBase customBase;

		private CamUtl.MainCamTool mainCamTool;

		public LogText logText { get; private set; }

		public static string PoseName => $"{customBase.customCtrl.cmpDrawCtrl.ddPose.value + 1}/{customBase.customCtrl.cmpDrawCtrl.ddPose.options.Count} {customBase.customCtrl.cmpDrawCtrl.ddPose.captionText.text}";

		[Conditional("DEBUG")]
		private void Log(string key, string value = "")
		{
			logText?.Log(key, value);
		}

		private void Start()
		{
			Utl.LogOutput("CustomSceneBase(Start)");
			customBase = Singleton<CustomBase>.Instance;
			(from param in Hooks.ChaFileControl_LoadFileLimited_PostfixAsObservable.Do(delegate
				{
					SimpleAdjustBodyPanel.Toggle(add: false).Forget();
				})
				where !string.IsNullOrWhiteSpace(param.filename)
				select param).Subscribe(delegate(ChaUtl.ChaFileLoadParam param)
			{
				string text = Path.GetFileName(param.filename) + ", " + Colored(param.face, "face") + ", " + Colored(param.body, "body");
				text = text + ", " + Colored(param.hair, "hair") + ", " + Colored(param.parameter, "parameter");
				text = text + ", " + Colored(param.coordinate, "coordinate") + ", " + Colored(param.extension, "extension");
			}).AddTo(this);
			Hooks.ChaFileControl_LoadFileLimited_PostfixAsObservable.Where((ChaUtl.ChaFileLoadParam param) => !string.IsNullOrWhiteSpace(param.filename) && param.coordinate).Subscribe(delegate
			{
				TMP_Dropdown tMP_Dropdown = Singleton<CustomBase>.Instance?.customCtrl?.dropdownCoordinate;
				if (null != tMP_Dropdown)
				{
					int count = Utl.EnumToList<ChaFileDefine.CoordinateType>().Count;
					int count2 = Utl.EnumToList<ChaUtl.CoordinateType>().Count;
					foreach (int item in Enumerable.Range(0, tMP_Dropdown.options.Count))
					{
						if (item >= count && item < count2)
						{
							tMP_Dropdown.options[item].text = ((ChaUtl.CoordinateType)item).GetDescription();
						}
					}
				}
			}).AddTo(this);
			(from _ in Hooks.ChaFileControl_LoadFileLimited_PostfixAsObservable
				where !string.IsNullOrWhiteSpace(_.filename) && _.face && _.body && _.hair
				where "CustomScene" == Scene.NowSceneNames[0]
				where Singleton<SharedData>.Instance?.GirlInfos != null && 0 < Singleton<SharedData>.Instance?.GirlInfos.Length
				select _).DelayFrame(3).Subscribe(delegate(ChaUtl.ChaFileLoadParam param)
			{
				Singleton<SharedData>.Instance.GirlInfos[0].charaFileName = Path.GetFileName(param.filename);
				Singleton<SharedData>.Instance.GirlInfos[0].LoadInitialBodyParam();
			}).AddTo(this);
			mainCamTool = new CamUtl.MainCamTool();
			if (Def.Debug)
			{
				mainCamTool.Push(new Vector3(0f, 3.7f, 8f));
			}
			UniTask.Void(async delegate
			{
				UIUtl.SetToggle("/CustomScene/CustomRoot/FrontUIGroup/CvsDraw/Top/Scroll View/Viewport/Content/rbBackType/imgRbCol01");
				UIUtl.SetToggle("/CustomScene/CustomRoot/FrontUIGroup/CvsDraw/Top/Scroll View/Viewport/Content/tglBlink/imgTglCol");
				UIUtl.InvokeButton("/CustomScene/CustomRoot/FrontUIGroup/CvsDraw/btnHide");
				AdjustBody.SelectTopMenu(AdjustBody.TopMenu.tgl_BGM);
				GameObject gameObject = GameObject.Find("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup/CvsCharaName");
				if ((bool)gameObject)
				{
					gameObject.SetActiveIfDifferent(active: true);
					foreach (Transform item2 in gameObject.transform)
					{
						if ("charaname" == item2.name)
						{
							float num2 = 0.5f;
							item2.localScale = new Vector3(num2, num2, 1f);
							RectTransform component = item2.gameObject.GetComponent<RectTransform>();
							if ((bool)component)
							{
								item2.localPosition += new Vector3(component.rect.width * num2 * 1.2f, 0f - component.rect.height * num2 * 1.6f, 0f);
							}
							break;
						}
					}
				}
				AdjustBody.SelectTopMenu(AdjustBody.TopMenu.tglSystem);
				await UniTask.DelayFrame(1);
				UIUtl.SetToggle("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup/CvsMenuTree/06_SystemTop/tglVisualSettings");
				await UniTask.DelayFrame(1);
				UIUtl.SetToggle("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup/CvsMenuTree/06_SystemTop/tglVisualSettings/ConfigTop/tglCenter/tglCenter", value: false);
				await UniTask.DelayFrame(1);
				if (Def.Debug)
				{
					GameObject gameObject2 = GameObject.Find("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup");
					if (null != gameObject2)
					{
						CanvasGroup component2 = gameObject2.GetComponent<CanvasGroup>();
						if (null != component2)
						{
							component2.alpha = 0.1f;
						}
					}
				}
			});
			PictMenu pictMenu = null;
			if (ConfigManager.Config.privateUse)
			{
				PictType[] pictTypes = new PictType[2]
				{
					PictType.FEMALE,
					PictType.RESET
				};
				pictMenu = new PictMenu(base.gameObject, "TCameraBasePictMenu", GVar.RootCanvas, pictTypes, AnchorPresets.BottonCenter, show: true);
				PictMenuItem pictMenuItem = pictMenu.Item(PictType.FEMALE);
				pictMenuItem?.SetInfoFunc((PictMenuItem _) => "Female Settings");
				pictMenuItem?.OnPointerLeftClickAsObservable().Subscribe(delegate
				{
					SimpleAdjustBodyPanel.Toggle(add: true, Vector2Int.one * 50).Forget();
				});
				PictMenuItem pictMenuItem2 = pictMenu.Item(PictType.RESET);
				pictMenuItem2?.SetInfoFunc((PictMenuItem _) => "Reset Camera");
				if (Def.Debug)
				{
					pictMenuItem2?.OnPointerLeftClickAsObservable().Subscribe(delegate
					{
						UIParts.SimpleDialog();
					});
				}
				else
				{
					pictMenuItem2?.OnPointerLeftClickAsObservable().Subscribe(delegate
					{
						mainCamTool.Reset();
					});
				}
			}
			UniTask.Void(async delegate
			{
				await UIUtl.WaitForSceneLoaded<CustomScene>(null, "Start", "C:\\Rin\\KK_MOD_DEV\\KKS_FreeHAutoPlay\\KKS_TrackingCamera\\CustomSceneBase.cs");
				if (ConfigManager.Config.privateUse)
				{
					Rect rect = new Rect(0f, 0f, Screen.width, Screen.height);
					logText = LogText.New(rect, base.transform, TextAnchor.LowerLeft);
					if (Def.Debug)
					{
						this.UpdateAsObservable().Subscribe(delegate
						{
							_ = (Vector3)Event.current.mousePosition;
						}).AddTo(this);
					}
					logText?.ShowAsync();
				}
				if (Def.Debug)
				{
					customBase.customCtrl.hideFrontUI = !customBase.customCtrl.hideFrontUI;
					Singleton<DebugLogManager>.Instance?.ToggleWindowAndPopup(window: false);
				}
			});
			CustomCheckWindow customCheckWindow = customBase.GetComponentInChildren<CustomCheckWindow>(includeInactive: true);
			(from _ in this.OnKeyDownAsObservable(KeyCode.Y)
				select KeyCode.Y into _
				where null == customCheckWindow || !customCheckWindow.gameObject.activeSelf
				select _).Do(delegate(KeyCode key)
			{
				UIUtl.DisableShortcutKeyInCurrentFrame(key);
			}).Subscribe(delegate
			{
				int num2 = (Input.GetKey(KeyCode.LeftShift) ? 1 : (Input.GetKey(KeyCode.LeftControl) ? (-1) : 0));
				TCameraBase.Toggle(num2 != 0, num2);
			});
			(from _ in (from _ in new KeyCode[2]
					{
						KeyCode.N,
						KeyCode.P
					}.Select((KeyCode key) => from _ in this.OnKeyDownAsObservable(key)
						select key).Merge()
					where null == customCheckWindow || !customCheckWindow.gameObject.activeSelf
					select _).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate
			{
				TMP_Dropdown ddPose = customBase.customCtrl.cmpDrawCtrl.ddPose;
				int num2 = ddPose.value + (Input.GetKeyDown(KeyCode.N) ? 1 : (-1)) * ((!Input.GetKey(KeyCode.LeftShift)) ? 1 : 10);
				num2 = ((ddPose.options.Count > num2) ? ((0 > num2) ? (ddPose.options.Count - 1) : num2) : 0);
				ddPose.value = num2;
			});
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.K)
					select KeyCode.K into _
					where null == customCheckWindow || !customCheckWindow.gameObject.activeSelf
					select _).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate
			{
				pictMenu?.Item(PictType.FEMALE)?.Click();
			});
			KeyCode[] array = new KeyCode[2]
			{
				KeyCode.J,
				KeyCode.K
			};
			foreach (KeyCode keyCode in array)
			{
				(from _ in (from _ in this.OnKeyDownAsObservable(keyCode)
						select keyCode into _
						where null == customCheckWindow || !customCheckWindow.gameObject.activeSelf
						select _).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
					select Singleton<CustomBase>.Instance?.customCtrl?.dropdownCoordinate into x
					where null != x
					select x).Subscribe(delegate(TMP_Dropdown dropdown)
				{
					int num2 = dropdown.value + ((KeyCode.J == keyCode) ? 1 : (-1));
					dropdown.value = ((0 > num2) ? (dropdown.options.Count - 1) : ((dropdown.options.Count > num2) ? num2 : 0));
				});
			}
			int max = Enum.GetNames(typeof(ChaUtl.ClothesState)).Length;
			int clothesStateNo = 0;
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.J)
					select KeyCode.J).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
				where Singleton<SharedData>.Instance?.GirlInfos != null && Singleton<SharedData>.Instance.GirlInfos.Length != 0
				select _).Subscribe(delegate
			{
				clothesStateNo = ++clothesStateNo % max;
				ChaControl chaCtrl = Singleton<SharedData>.Instance.GirlInfos[0].chaCtrl;
				if (null != chaCtrl)
				{
					ChaUtl.ChangeClothesState(chaCtrl, clothesStateNo);
				}
				NotificationCenter.ShowMessage($"{((ChaUtl.ClothesState)clothesStateNo).GetDescription()}({clothesStateNo + 1}/{max})");
			});
			string Colored(bool isOn, string label)
			{
				string text;
				if (!isOn)
				{
					text = label;
					if (text == null)
					{
						return "";
					}
				}
				else
				{
					text = Utl.Colored(label);
				}
				return text;
			}
		}

		private void OnDestroy()
		{
		}

		public static void Toggle(bool add = true)
		{
			CustomSceneBase componentInChildren = GVar.RootObj.GetComponentInChildren<CustomSceneBase>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("CustomSceneBase", GVar.RootObj.transform).AddComponent<CustomSceneBase>();
			}
		}

		public static void CustomMenuFrontUISetActive(bool active)
		{
			GameObject gameObject = GameObject.Find("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup");
			if (!(null == gameObject))
			{
				gameObject.Children().ForEach(delegate(GameObject c)
				{
					c.SetActiveIfDifferent(active);
				});
			}
		}
	}
}
