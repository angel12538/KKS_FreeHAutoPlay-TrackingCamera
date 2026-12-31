using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using ActionGame;
using Cysharp.Threading.Tasks;
using HarmonyLib;
using InputAsRx.Triggers;
using KKS_Common;
using Localize.Translate;
using SaveData;
using TMPro;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KKS_TrackingCamera
{
	public class TCameraManager : MonoBehaviour
	{
		[Serializable]
		public class Settings
		{
			public bool setMaleKKUTSShaderAtSceneLoad;

			public bool[] setMaleKKUTSPartsState;

			public bool autoSaveAdjustBody;

			public int lastScreenIndex;

			private static readonly string FILEPATH = Def.FILEPATH_BASE + "_TCMSettings.json";

			private static SemaphoreSlim semaphoreSaveSettings = new SemaphoreSlim(1, 1);

			public Settings()
			{
				setMaleKKUTSShaderAtSceneLoad = false;
				setMaleKKUTSPartsState = (from part in Utl.EnumToArray<UTSManager.Part>()
					select false).ToArray();
				autoSaveAdjustBody = false;
				lastScreenIndex = 0;
			}

			public void Save()
			{
				semaphoreSaveSettings.Wait();
				try
				{
					string data = JsonUtility.ToJson(this) + Environment.NewLine;
					Utl.WriteTextFile(FILEPATH, data);
				}
				finally
				{
					semaphoreSaveSettings.Release();
				}
			}

			private static Settings CreateFromJSON(string json)
			{
				Settings result = null;
				try
				{
					result = JsonUtility.FromJson<Settings>(json);
				}
				catch (Exception)
				{
				}
				return result;
			}

			public static Settings Load()
			{
				Settings result = new Settings();
				if (!File.Exists(FILEPATH))
				{
					return result;
				}
				foreach (string item in File.ReadLines(FILEPATH))
				{
					if (!string.IsNullOrEmpty(item) && item.Contains("\"setMaleKKUTSShaderAtSceneLoad\":"))
					{
						result = CreateFromJSON(item) ?? new Settings();
					}
				}
				return result;
			}
		}

		private LogText logText;

		public ClothesSetting.Step clothesStepIndex;

		private int clothesStateNo;

		private static bool checkSound = false;

		private static SemaphoreSlim semaphoreToggleCoordinateType = new SemaphoreSlim(1, 1);

		public static TCameraManager Inst { get; private set; } = null;

		public LightStatusStore lightStatusStore { get; private set; }

		public static GameObject StatusBarPlayImage => GameObject.Find("/KKS_FreeHAutoPlay/Canvas/StatusBar/Indicator/Image_PLAY");

		public static void Toggle(bool add = true)
		{
			if (null != Inst)
			{
				UnityEngine.Object.Destroy(Inst.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("TCameraManager", GVar.RootObj.transform).AddComponent<TCameraManager>();
			}
		}

		public TCameraManager()
		{
			Inst = this;
			this.OnDestroyAsObservable().Subscribe(delegate
			{
				Inst = null;
			});
			lightStatusStore = new LightStatusStore();
			if (Def.Debug)
			{
				logText = LogText.New(new Rect(0f, 0f, Screen.width, Screen.height), base.transform, TextAnchor.MiddleLeft);
			}
			(from scene in ObservableSceneEvent.SceneUnloadedAsObservable()
				where "HProc" == scene.name
				select scene).Subscribe(delegate
			{
				Toggle(add: false);
			}).AddTo(this);
		}

		[Conditional("DEBUG")]
		private void Log(string key, string value = "")
		{
			logText?.Log(key, value);
		}

		private void Start()
		{
			CameraCoverMap.InitMapCollider();
			if (null == GVar.HFlag)
			{
				return;
			}
			clothesStateNo = 0;
			if (Def.Debug || ConfigManager.Config.privateUse)
			{
				List<Collider> value = Traverse.Create(Camera.main.GetComponent<CameraControl_Ver2>()).Field("listCollider").GetValue<List<Collider>>();
				if (value != null)
				{
					this.UpdateAsObservable().Subscribe(delegate
					{
					}).AddTo(this);
				}
			}
			Hooks.HSceneProc_ChangeAnimator_PostFixAsObservable.Subscribe(delegate
			{
				TCameraBase.ReOpen();
			}).AddTo(this);
			if (ConfigManager.Config.privateUse)
			{
				Hooks.ChaControl_ChangeCoordinateType_PostfixAsObservable.Subscribe(delegate(ChaControl cc)
				{
					int coordinateType = cc.fileStatus.coordinateType;
					string text2 = $"{ChaUtl.CoordinateTypeName(coordinateType)} {coordinateType + 1}/{cc.chaFile.coordinate.Length}";
					NotificationCenter.ShowMessage("Change Coordinate: " + Utl.Colored(text2 ?? ""));
				}).AddTo(this);
			}
			PictType[] array = new PictType[4]
			{
				PictType.FEMALE,
				PictType.CLOTHES,
				PictType.LIGHT,
				PictType.GEAR
			};
			PictMenu pictMenu = new PictMenu(base.gameObject, "AdjustAndSettingsPictMenu", GVar.RootCanvas, array, AnchorPresets.TopLeft);
			PictMenu settingMenu = pictMenu;
			UniTask.Void(async delegate
			{
				await UniTask.NextFrame();
				RectTransform rectTransform = GameObject.Find("/Canvas/Gauge/Frame")?.GetComponent<RectTransform>();
				if (null != rectTransform)
				{
					Rect rect = UIParts.CalcurateScreenSpaceRect(rectTransform);
					float num = rect.yMin / rect.yMax;
					int num2 = (int)((1f - num) * UIUtl.NativeScreenSize.y);
					num2 += (int)pictMenu.PictMenuItems.First().PictImage.rectTransform.rect.height / 3;
					RectOffset padding = pictMenu.Padding;
					pictMenu.SetPadding(padding.left, padding.right, num2, padding.bottom);
				}
				pictMenu.Show();
			});
			PictMenuItem top = pictMenu.Item(array[0]);
			PictMenuItem pictMenuItem = pictMenu.Item(PictType.FEMALE);
			pictMenuItem?.SetInfoFunc((PictMenuItem _) => "Female Settings");
			pictMenuItem?.OnPointerLeftClickAsObservable().Select((PointerEventData _) => Singleton<SharedData>.Instance.GirlInfo(CurrentHeroines().First().chaCtrl)).Subscribe(delegate(GirlInfo gi)
			{
				if (gi != null)
				{
					SimpleAdjustBodyPanel.Toggle(add: true, Pos(), TextAnchor.UpperLeft, gi.index).Forget();
				}
			})
				.AddTo(this);
			PictMenuItem pictMenuItem2 = pictMenu.Item(PictType.CLOTHES);
			pictMenuItem2?.SetInfoFunc((PictMenuItem _) => "Clothes Settings");
			pictMenuItem2?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				ClothesSetting.Toggle(add: true, Pos());
			}).AddTo(this);
			PictMenuItem pictMenuItem3 = pictMenu.Item(PictType.LIGHT);
			pictMenuItem3?.SetInfoFunc((PictMenuItem _) => "Light Settings");
			pictMenuItem3?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				LightSettings.Toggle(add: true, Pos());
			}).AddTo(this);
			pictMenu.Item(PictType.GEAR)?.SetInfoFunc((PictMenuItem _) => "Settings");
			PictType[] pictTypes = new PictType[1] { PictType.VIDEOCAMERA };
			PictMenu pictMenu2 = new PictMenu(base.gameObject, "TCameraManagerPictMenu", GVar.RootCanvas, pictTypes, AnchorPresets.BottonCenter, show: true);
			PictMenuItem pictMenuItem4 = pictMenu2.Item(PictType.VIDEOCAMERA);
			pictMenuItem4?.SetInfoFunc((PictMenuItem _) => "Start Tracking Cameras");
			pictMenuItem4?.OnPointerLeftClickAsObservable().Do(delegate
			{
				pictMenu2.Hide();
			}).SelectMany(Observable.NextFrame())
				.Subscribe(delegate
				{
					TCameraBase.Toggle();
				})
				.AddTo(this);
			TCameraBase.StartAsObservable.Subscribe(delegate
			{
				pictMenu2?.Hide();
			}).AddTo(this);
			TCameraBase.OnDestroyCompleteAsObservable.DelayFrame(1).Subscribe(delegate
			{
				pictMenu2?.Show();
			}).AddTo(this);
			TCameraBase.OnActiveCompleteAsObservable.Where((int screenIndex) => 0 < screenIndex).Subscribe(delegate(int screenIndex)
			{
				Settings settings2 = Settings.Load();
				if (settings2.lastScreenIndex != screenIndex)
				{
					settings2.lastScreenIndex = screenIndex;
					settings2.Save();
				}
			}).AddTo(this);
			List<string> messages = new List<string>();
			GVar.HFlag.lstHeroine.ForEach(delegate(Heroine heroine)
			{
				bool flag = false;
				bool flag2 = false;
				ChaBody chaBody = ChaBody.Load(heroine.charFile.charaFileName);
				if (chaBody != null && chaBody.loadAtSceneLoad)
				{
					chaBody.Refrect(heroine.chaCtrl);
					flag2 = true;
					flag = true;
				}
				SetCoordinate(heroine, chaBody);
				if (ConfigManager.Config.privateUse)
				{
					ChaUtl.ShowAccessoryByCategory(heroine.chaCtrl);
					ChaUtl.HideUmaTail(heroine.chaCtrl);
				}
				if ((ConfigManager.Config.privateUse & flag2) && heroine.NowCoordinate == (int)chaBody.showAccessoryCoordinateType && heroine.chaCtrl.fileStatus.showAccessory.Length == chaBody.showAccessory.Length)
				{
					Observable.Range(0, heroine.chaCtrl.fileStatus.showAccessory.Length).Subscribe(delegate(int slotNo)
					{
						heroine.chaCtrl.fileStatus.showAccessory[slotNo] = chaBody.showAccessory[slotNo];
					});
				}
				if (!flag2)
				{
					float num = ChaUtl.Height(heroine.chaCtrl);
					float num2 = ChaUtl.BustSizeBySlider(heroine.chaCtrl);
					(float, string, string) tuple = ChaUtl.BustSlider(num, num2);
					float shapeBodyValue = heroine.chaCtrl.GetShapeBodyValue(1);
					ChaUtl.ChaInfoJson chaInfoJson = SimpleAdjustBodyPanel.LoadChaInfo(heroine.charFile.charaFileName);
					if (chaInfoJson != null)
					{
						SimpleAdjustBodyPanel.AdjustHeightAndBustSizeOnly(chaInfoJson, heroine.chaCtrl);
						flag = true;
					}
					if (ConfigManager.Config.privateUse)
					{
						ChaControl chaCtrl = heroine.chaCtrl;
						string text2 = $"heroine[{messages.Count}]: {heroine.Name?.Trim()}({heroine.charFile.charaFileName})";
						text2 += Environment.NewLine;
						if (flag)
						{
							float num3 = ChaUtl.Height(heroine.chaCtrl);
							text2 = text2 + "Height: " + Utl.Colored($"{num3:0.0}({chaInfoJson.height:0.0}") + ")";
							text2 += $", before: {num:0.0}";
							text2 += Environment.NewLine;
							text2 = text2 + "HeadSize: " + Utl.Colored($"{heroine.chaCtrl.GetShapeBodyValue(1) * 100f:0}");
							text2 += $", before: {shapeBodyValue * 100f:0}";
							text2 += Environment.NewLine;
							float num4 = ChaUtl.BustSizeBySlider(heroine.chaCtrl);
							text2 = text2 + "Bust: " + Utl.Colored($"{num4:0.0}({ChaUtl.BustSlider(num3, num4).type})({chaInfoJson.bust:0.0})");
							text2 += $", before: {num2:0.0}({tuple.Item2})";
							text2 += Environment.NewLine;
						}
						float voiceRate = chaCtrl.chaFile.parameter.voiceRate;
						chaCtrl.chaFile.parameter.voiceRate = Mathf.Clamp(chaCtrl.chaFile.parameter.voiceRate, 0.4f, 0.6f);
						bool flag3 = voiceRate != chaCtrl.chaFile.parameter.voiceRate;
						text2 = text2 + "Change Voice Rate: " + Colored(flag3, $"{voiceRate * 100f:0} -> {chaCtrl.chaFile.parameter.voiceRate * 100f:0}", $"{voiceRate * 100f:0}");
						ChaFileControl defChaInfo = Singleton<SharedData>.Instance.DefChaInfo;
						if (defChaInfo != null)
						{
							ChaFileBody fileBody = chaCtrl.fileBody;
							ChaFileBody body = defChaInfo.custom.body;
							bool flag4 = fileBody.sunburnId == 0;
							if (flag4)
							{
								fileBody.sunburnColor = body.sunburnColor.ChangeAlpha(0.18f);
								ChaUtl.FuncUpdateSunburnColor(chaCtrl);
								fileBody.sunburnId = 5;
								ChaUtl.FuncUpdateSunburnKind(chaCtrl);
							}
							text2 += Environment.NewLine;
							text2 = text2 + "Change Sunburn: " + Colored(flag4);
						}
						if (defChaInfo != null)
						{
							ChaFileMakeup chaFileMakeup = (chaCtrl.nowCoordinate.enableMakeup ? chaCtrl.nowCoordinate.makeup : chaCtrl.fileFace.baseMakeup);
							bool flag5 = chaFileMakeup.cheekId == 0;
							if (flag5)
							{
								chaFileMakeup.cheekId = 2;
								chaCtrl.AddUpdateCMFaceTexFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
								if (ConfigManager.Config.privateUse)
								{
									chaFileMakeup.cheekColor = defChaInfo.custom.face.baseMakeup.cheekColor.ChangeAlpha(defChaInfo.custom.face.baseMakeup.cheekColor.a - 0.3f);
									chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
								}
								chaCtrl.CreateFaceTexture();
								chaCtrl.SetFaceBaseMaterial();
							}
							text2 += Environment.NewLine;
							text2 = text2 + "Change Cheek: " + Colored(flag5);
						}
						messages.Add(text2);
					}
				}
				if (flag)
				{
					SimpleAdjustBodyPanel.RefreshStatusBar();
				}
				if (chaBody != null && chaBody.setKKUTSShaderAtSceneLoad)
				{
					UniTask.Void(async delegate
					{
						await UniTask.DelayFrame(2);
						Singleton<SharedData>.Instance.GirlInfo(heroine.chaCtrl)?.materialManager?.ChangeAllShaders(chaBody.setKKUTSShaderType, chaBody.utsPartsState);
					});
				}
			});
			if (ConfigManager.Config.privateUse && !Def.Debug)
			{
				if (0 < messages.Count)
				{
					UIParts.MessageDialog(string.Join(Environment.NewLine + Environment.NewLine, messages))?.Delay(TimeSpan.FromSeconds(0.5), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
					{
						CheckSound();
					}).AddTo(this);
				}
				else
				{
					CheckSound();
				}
			}
			if (!Def.Debug)
			{
				Settings settings = Settings.Load();
				if (0 < settings.lastScreenIndex)
				{
					TCameraBase.LayoutIndex = settings.lastScreenIndex - 1;
				}
			}
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.Y)
					select KeyCode.Y).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where null != GVar.HFlag
				select _).Subscribe(delegate
			{
				int num = (Input.GetKey(KeyCode.LeftShift) ? 1 : (Input.GetKey(KeyCode.LeftControl) ? (-1) : 0));
				if (ConfigManager.Config.privateUse)
				{
					TCameraBase.Toggle(num != 0, num, stopSwitch: true);
				}
				else
				{
					TCameraBase.Toggle(num != 0, num);
				}
			}).AddTo(this);
			if (!Def.Debug)
			{
				GVar.HSceneProc?.sprite?.clothCusutomCtrl?.OnEnableAsObservable().Subscribe(delegate
				{
					MoveCameraAdjustPosition();
				}).AddTo(this);
				GVar.HSceneProc?.sprite?.clothCusutomCtrl?.OnDisableAsObservable().Subscribe(delegate
				{
					MoveCameraAdjustPosition(adjust: false);
				}).AddTo(this);
			}
			if (ConfigManager.Config.privateUse)
			{
				GVar.HSceneProc?.sprite?.clothCusutomCtrl?.OnEnableAsObservable().Select((Unit _) => GVar.HSceneProc?.sprite).Where((HSprite sprite) => null != sprite)
					.Subscribe(delegate(HSprite sprite)
					{
						TextMeshProUGUI componentInChildren = sprite.clothCusutomCtrl.GetComponentInChildren<TextMeshProUGUI>();
						if ("WindowTitle" == componentInChildren?.name)
						{
							componentInChildren.text = componentInChildren.text.Split('(').First();
							GirlInfo girlInfo = Singleton<SharedData>.Instance?.GirlInfo(sprite.clothCusutomCtrl.chaCtrl);
							if (girlInfo != null)
							{
								componentInChildren.text = componentInChildren.text + "(" + girlInfo.charaName + ")";
							}
						}
					})
					.AddTo(this);
				clothesStepIndex = ClothesSetting.Step.StartMotion;
				IObservable<KeyCode> source = from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.J)
						select KeyCode.J).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where null != GVar.HFlag
					select _;
				source.Where((KeyCode _) => !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate
				{
					NextClothesState();
				}).AddTo(this);
				source.Where((KeyCode _) => Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate
				{
					ToggleCoordinateType();
				}).AddTo(this);
				(from _ in source
					where !Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl)
					select GVar.HSceneProc?.sprite into sprite
					where null != sprite?.clothCusutomCtrl?.chaCtrl
					select sprite).Subscribe(delegate(HSprite sprite)
				{
					ToggleClothChangeWindow(sprite);
				}).AddTo(this);
				IObservable<KeyCode> source2 = from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.K)
						select KeyCode.K).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where null != GVar.HFlag
					select _;
				source2.Where((KeyCode _) => Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate
				{
					ToggleCoordinateType(prev: true);
				}).AddTo(this);
				source2.Where((KeyCode _) => !Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate
				{
					settingMenu.Item(PictType.FEMALE)?.Click();
				}).AddTo(this);
				(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.I)
						select KeyCode.I).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where null != GVar.HFlag
					where !Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl)
					select _).Subscribe(delegate
				{
					settingMenu.Item(PictType.CLOTHES)?.Click();
				}).AddTo(this);
				LightUtl.LightItem[] mapLightArray = LightUtl.MapLightItems();
				mapLightArray.Where((LightUtl.LightItem l) => !new LightType[2]
				{
					LightType.Point,
					LightType.Spot
				}.Contains(l.light.type)).ToArray();
				LightUtl.LightItem[] mapPointLightArray = mapLightArray.Where((LightUtl.LightItem l) => new LightType[2]
				{
					LightType.Point,
					LightType.Spot
				}.Contains(l.light.type)).ToArray();
				int lightIntensityMode = 0;
				IObservable<KeyCode> source3 = from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.L)
						select KeyCode.L).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where null != GVar.HFlag
					select _;
				float intensity = 0f;
				source3.Where((KeyCode _) => !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate
				{
					lightIntensityMode = ((6 >= ++lightIntensityMode) ? lightIntensityMode : 0);
					switch (lightIntensityMode)
					{
					case 0:
						LightUtl.ResetAmbientIntensity();
						LightUtl.ResetEmissionColor();
						LightUtl.ResetLightIntensity(mapLightArray);
						intensity = 0f;
						break;
					case 1:
						foreach (Light item in from item in mapLightArray
							select item.light into light
							where null != light
							select light)
						{
							item.intensity = Mathf.Min(item.intensity, 1f);
						}
						intensity = 1f;
						break;
					default:
					{
						float num = 0.1f;
						LightUtl.DeltaAmbientIntensity(0f - num);
						LightUtl.DeltaEmissionColor(null, 0f - num);
						LightUtl.RatioLightIntensity(mapLightArray, 1f - num);
						intensity -= num;
						break;
					}
					}
					NotificationCenter.ShowMessage("Light: " + Utl.Colored((0f == intensity) ? "Reset" : $"{intensity:0.0}"));
				}).AddTo(this);
				(from _ in source3
					where Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
					where mapPointLightArray.Length != 0
					select _).Subscribe(delegate
				{
					bool enabled = !mapPointLightArray.First().light.enabled;
					Array.ForEach(mapPointLightArray, delegate(LightUtl.LightItem li)
					{
						li.light.enabled = enabled;
					});
					NotificationCenter.ShowMessage(Utl.InfoString("Point Light", enabled));
				}).AddTo(this);
				source3.Where((KeyCode _) => !Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate
				{
					settingMenu.Item(PictType.LIGHT)?.Click();
				}).AddTo(this);
				IObservable<Heroine> source4 = (from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.U)
						select KeyCode.U).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where GVar.HFlag?.lstHeroine != null
					select _).SelectMany((KeyCode _) => GVar.HFlag.lstHeroine.Where((Heroine heroine) => heroine != null));
				source4.Where((Heroine _) => !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate(Heroine heroine)
				{
					ForceChangeUTSShader(heroine.chaCtrl).Forget();
				}).AddTo(this);
				source4.Where((Heroine _) => Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)).Subscribe(delegate(Heroine heroine)
				{
					Singleton<SharedData>.Instance?.GirlInfo(heroine.chaCtrl)?.materialManager?.Restore();
				}).AddTo(this);
				if (Def.Debug)
				{
					UniTask.Void(async delegate
					{
						if (GVar.HFlag?.lstHeroine != null)
						{
							await UniTask.NextFrame();
							foreach (Heroine item2 in GVar.HFlag.lstHeroine)
							{
								await ForceChangeUTSShader(item2.chaCtrl);
							}
						}
					});
				}
				(from _ in Hooks.ChaControl_ReloadOnlyClothes_PostfixAsObservable.DelayFrame(1)
					where GVar.HFlag?.lstHeroine != null
					select _).SelectMany((ChaControl _) => GVar.HFlag.lstHeroine.Where((Heroine heroine) => heroine != null)).Subscribe(delegate(Heroine heroine)
				{
					ForceChangeUTSShader(heroine.chaCtrl).Forget();
				}).AddTo(this);
				Hooks.HSceneProc_ChangeAnimator_PostFixAsObservable.Subscribe(delegate
				{
					ClothesSetting.ChangeClothesStepAll(ClothesSetting.Step.All_On);
				}).AddTo(this);
				Hooks.HSceneProc_ChangeAnimator_PostFixAsObservable.Where((Unit _) => MaleShader.CanToggleMaleShader && null != GVar.HFlag?.player?.chaCtrl).DelayFrame(2).Subscribe(delegate
				{
					Settings settings2 = Settings.Load();
					if (settings2.setMaleKKUTSShaderAtSceneLoad)
					{
						Singleton<SharedData>.Instance?.MaleUTSManager?.ChangeAllShaders(UTSManager.ShaderType.UTS, settings2.setMaleKKUTSPartsState);
					}
				})
					.AddTo(this);
			}
			UniTask.Void(async delegate
			{
				CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
				await UniTask.WaitUntil(() => null != StatusBarPlayImage, PlayerLoopTiming.Update, cancellationTokenOnDestroy);
				StatusBarPlayImage?.GetComponent<Image>()?.OnPointerClickAsObservable().Subscribe(delegate
				{
					StartClothesStatusStepProc();
				}).AddTo(this);
			});
			if (Def.Debug)
			{
				string text = "Loading Complete";
				Utl.LogOutput(text);
				UniTask.Void(async delegate
				{
					await UniTask.Delay(1000);
					Singleton<DebugLogManager>.Instance?.ToggleWindowAndPopup(window: false);
					await UniTask.Delay(100);
					Singleton<DebugLogManager>.Instance?.MoveUpperRight();
				});
			}
			void CheckSound()
			{
				if (!checkSound)
				{
					if (!Def.Debug)
					{
						UIParts.MessageDialog("音量を確認してください。");
					}
					checkSound = true;
				}
			}
			string Colored(bool flag, string trueMsg = "", string falseMsg = "")
			{
				if (!flag)
				{
					return string.Format("{0}{1}", flag, (!string.IsNullOrWhiteSpace(falseMsg)) ? ("(" + falseMsg + ")") : "");
				}
				return Utl.Colored((string.IsNullOrWhiteSpace(trueMsg) ? $"{flag}" : trueMsg) ?? "") ?? "";
			}
			Vector2Int Pos()
			{
				return top.PositionRightTop - Vector2Int.up * 40;
			}
			void SetCoordinate(Heroine heroine, ChaBody chaBody)
			{
				if (ConfigManager.Config.privateUse || (chaBody != null && chaBody.setCoordinateAtSceneLoad))
				{
					ChaFileDefine.CoordinateType coordinateType = ChaFileDefine.CoordinateType.Plain;
					if (chaBody != null)
					{
						if (chaBody.setCoordinateAtSceneLoad)
						{
							coordinateType = chaBody.coordinateType;
						}
					}
					else if (ConfigManager.Config.privateUse && Utl.EnumToList<ChaFileDefine.CoordinateType>().Count < heroine.chaCtrl.chaFile.coordinate.Length)
					{
						coordinateType = (ChaFileDefine.CoordinateType)(0 + Utl.EnumToList<ChaFileDefine.CoordinateType>().Count);
					}
					if (ConfigManager.Config.privateUse && !Def.Debug)
					{
						ActionMap component = GVar.HFlag.gameObject.GetComponent<ActionMap>();
						if (null != component)
						{
							string text2 = component.ConvertDisplayName(component.no);
							if (!text2.IsNullOrWhiteSpace())
							{
								switch (text2)
								{
								case "浜辺":
								case "シークレットビーチ":
								case "シャワールーム":
								case "シャワー個室":
								case "エステルーム":
								case "公衆トイレ（浜辺）":
								case "更衣室（浜辺）":
									coordinateType = ChaFileDefine.CoordinateType.Swim;
									break;
								case "大浴場":
									coordinateType = ChaFileDefine.CoordinateType.Bathing;
									break;
								default:
									if (text2.Contains("Pool") || text2.Contains("Beach"))
									{
										coordinateType = ChaFileDefine.CoordinateType.Swim;
									}
									else if (text2.Contains("Bath"))
									{
										coordinateType = ChaFileDefine.CoordinateType.Bathing;
									}
									break;
								}
							}
						}
					}
					if (coordinateType != ChaFileDefine.CoordinateType.Plain)
					{
						ChangeCoordinateType(heroine, coordinateType);
					}
				}
			}
			void StartClothesStatusStepProc()
			{
				CompositeDisposable disposables = ClothesStatusStepProc();
				if (disposables != null)
				{
					GameObject.Find("/KKS_FreeHAutoPlay")?.transform?.Find("inAutoPlay")?.gameObject?.OnDisableAsObservable().Subscribe(delegate
					{
						disposables?.Dispose();
						if (ConfigManager.Config.privateUse)
						{
							UniTask.Void(async delegate
							{
								await UniTask.Delay(1000);
								ClothesSetting.ChangeClothesStepAll(ClothesSetting.Step.All_On);
							});
						}
					}).AddTo(disposables);
				}
			}
		}

		public ChaUtl.ClothesState NextClothesState()
		{
			return ChangeClothesState(clothesStateNo + 1);
		}

		public ChaUtl.ClothesState ChangeClothesState(int stateNo = 0)
		{
			if (clothesStateNo == stateNo)
			{
				return (ChaUtl.ClothesState)clothesStateNo;
			}
			int num = Enum.GetNames(typeof(ChaUtl.ClothesState)).Length;
			clothesStateNo = stateNo % num;
			GVar.HFlag.lstHeroine.ForEach(delegate(Heroine heroine)
			{
				ChaUtl.ChangeClothesState(heroine.chaCtrl, clothesStateNo);
			});
			NotificationCenter.ShowMessage("Clothes State: " + Utl.Colored($"{((ChaUtl.ClothesState)clothesStateNo).GetDescription()}({clothesStateNo + 1}/{num})"));
			return (ChaUtl.ClothesState)clothesStateNo;
		}

		public static void MoveCameraAdjustPosition(bool adjust = true, bool cloth = true)
		{
			if (!("kha_f_00" != GVar.HFlag?.nowAnimationInfo?.paramFemale?.path?.file))
			{
				Camera.main?.GetComponent<CameraControl_Ver2>()?.Reset(0);
				if (adjust)
				{
					Utl.SetMainCameraPosition(new Dictionary<string, Vector3>
					{
						{
							"cloth",
							new Vector3(0.25f, -0.64f, 1.9f)
						},
						{
							"chara",
							new Vector3(0.08f, -0.16f, 0.28f)
						}
					}[cloth ? "cloth" : "chara"], addition: true);
				}
			}
		}

		public static async UniTask ForceChangeUTSShader(ChaControl chaCtrl)
		{
			if (!ConfigManager.Config.privateUse)
			{
				return;
			}
			GirlInfo girlInfo = Singleton<SharedData>.Instance?.GirlInfo(chaCtrl);
			if (girlInfo != null)
			{
				UTSManager.ShaderType type = UTSManager.ShaderType.UTS;
				bool[] parts = ChaBody.Load(girlInfo.charaFileName)?.utsPartsState ?? (from part in Utl.EnumToArray<UTSManager.Part>()
					select part != UTSManager.Part.hair).ToArray();
				await UniTask.NextFrame();
				girlInfo.materialManager.ChangeAllShaders(type, parts);
				await UniTask.NextFrame();
				girlInfo.materialManager.propertyRPDic[type].Preset();
			}
		}

		private static void ToggleClothChangeWindow(HSprite sprite)
		{
			if (null == sprite || !sprite.IsSpriteAciotn() || null == sprite.clothCusutomCtrl?.chaCtrl)
			{
				return;
			}
			if (ConfigManager.Config.privateUse)
			{
				Inst?.ChangeClothesState();
			}
			if (sprite.clothCusutomCtrl.gameObject.activeSelf)
			{
				sprite.clothCusutomCtrl.gameObject.SetActive(value: false);
				if (Def.Debug && GVar.UICanvas.enabled)
				{
					GVar.UICanvas.enabled = false;
				}
				return;
			}
			if (!GVar.UICanvas.enabled)
			{
				GVar.UICanvas.enabled = true;
			}
			sprite.clothCusutomCtrl.chaCtrl = CurrentHeroines().First().chaCtrl;
			sprite.clothCusutomCtrl.gameObject.SetActive(value: true);
			sprite.objMenuSubMale.SetActive(value: false);
			sprite.objMenuSubFemale.SetActive(value: false);
			GameObject[] objMenuSubMaleSubs = sprite.objMenuSubMaleSubs;
			for (int i = 0; i < objMenuSubMaleSubs.Length; i++)
			{
				objMenuSubMaleSubs[i].SetActive(value: false);
			}
			objMenuSubMaleSubs = sprite.objMenuSubFemaleSubs;
			for (int j = 0; j < objMenuSubMaleSubs.Length; j++)
			{
				objMenuSubMaleSubs[j].SetActive(value: false);
			}
			foreach (HSceneSpriteCategoryParent item in sprite.lstMultipleFemaleGroup)
			{
				item.gameObject.SetActive(value: false);
			}
			sprite.MultipleMenuSubMale.gameObject.SetActive(value: false);
			foreach (HSprite.MultipleFemaleSubGroup item2 in sprite.lstMultipleFemaleSubGroup)
			{
				foreach (GameObject item3 in item2.lstGroup)
				{
					item3.SetActive(value: false);
				}
			}
			objMenuSubMaleSubs = sprite.MultipleMenuSubMaleSubs;
			for (int k = 0; k < objMenuSubMaleSubs.Length; k++)
			{
				objMenuSubMaleSubs[k].SetActive(value: false);
			}
			sprite.clothCusutomOpen = true;
			(from _ in Observable.EveryUpdate().TakeUntilDestroy(sprite).TakeWhile((long _) => sprite.clothCusutomOpen)
				where !sprite.clothCusutomCtrl.gameObject.activeSelf
				select _).Subscribe(delegate
			{
				ButtonSpriteChangeCtrl[] btSpriteSub = sprite.BtSpriteSub;
				for (int l = 0; l < btSpriteSub.Length; l++)
				{
					btSpriteSub[l].OnChangeValue(_isOn: false);
				}
				btSpriteSub = sprite.BtSpriteMultiSub;
				for (int m = 0; m < btSpriteSub.Length; m++)
				{
					btSpriteSub[m].OnChangeValue(_isOn: false);
				}
				sprite.clothCusutomOpen = false;
			});
		}

		public static CompositeDisposable ClothesStatusStepProc(ClothesSetting.ClothesStateSteps clothesStateSteps = null)
		{
			clothesStateSteps = clothesStateSteps ?? ClothesSetting.ClothesStateSteps.Load();
			if (clothesStateSteps == null || !clothesStateSteps.enableFreeH)
			{
				return null;
			}
			if (clothesStateSteps.steps == null || clothesStateSteps.steps.Length == 0)
			{
				return null;
			}
			CompositeDisposable disposables = new CompositeDisposable();
			double num = 0.0;
			ClothesSetting.ClothesStateSteps.ClothesStateStep[] steps = clothesStateSteps.steps;
			foreach (ClothesSetting.ClothesStateSteps.ClothesStateStep step in steps)
			{
				num += (double)step.interval;
				Observable.Timer(TimeSpan.FromSeconds(num), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
				{
					ClothesSetting.ChangeClothesStepAll(step.step, log: false);
					if (Def.Debug)
					{
						NotificationCenter.ShowMessage($"{step.step}({step.interval:0.0})");
					}
					if (clothesStateSteps.steps.Last() == step)
					{
						disposables.Dispose();
					}
				}).AddTo(disposables);
			}
			return disposables;
		}

		private static bool CheckFemaleDefaultData(string name)
		{
			FolderAssist.FileInfo[] array = FolderAssist.CreateFolderInfoExToArray(Localize.Translate.Manager.DefaultData.GetPath("chara/female/"), "*.png");
			if (array == null || array.Length == 0)
			{
				return false;
			}
			return array.Any((FolderAssist.FileInfo info) => info.FileName == Path.GetFileNameWithoutExtension(name));
		}

		public static void ChangeCoordinateType(Heroine heroine, ChaFileDefine.CoordinateType type)
		{
			if (heroine != null && heroine.NowCoordinate != (int)type)
			{
				heroine.chaCtrl?.ChangeCoordinateTypeAndReload(type);
			}
		}

		public static void ToggleCoordinateType(bool prev = false)
		{
			UniTask.Void(async delegate
			{
				if (!(await semaphoreToggleCoordinateType.WaitAsync(0)))
				{
					return;
				}
				List<Heroine> heroines = CurrentHeroines();
				try
				{
					foreach (Heroine item in heroines)
					{
						int nowCoordinate = item.NowCoordinate;
						nowCoordinate = ((-1 != nowCoordinate) ? nowCoordinate : 0);
						nowCoordinate += ((!prev) ? 1 : (-1));
						nowCoordinate = ((0 > nowCoordinate) ? (item.chaCtrl.chaFile.coordinate.Length - 1) : ((item.chaCtrl.chaFile.coordinate.Length > nowCoordinate) ? nowCoordinate : 0));
						item.chaCtrl?.ChangeCoordinateTypeAndReload((ChaFileDefine.CoordinateType)(0 + nowCoordinate));
					}
					await UniTask.NextFrame();
				}
				finally
				{
					semaphoreToggleCoordinateType.Release();
				}
				await UniTask.DelayFrame(2);
				foreach (Heroine item2 in heroines)
				{
					if (ConfigManager.Config.privateUse)
					{
						ChaUtl.ShowAccessoryByCategory(item2.chaCtrl);
						ChaUtl.HideUmaTail(item2.chaCtrl);
					}
					ChaBody chaBody = ChaBody.Load(item2.charFile.charaFileName);
					if (chaBody != null && chaBody.setKKUTSShaderAtSceneLoad && Utl.EnumToArray<UTSManager.ShaderType>().Any((UTSManager.ShaderType type) => type == chaBody.setKKUTSShaderType))
					{
						Singleton<SharedData>.Instance?.GirlInfo(item2.chaCtrl)?.materialManager?.ChangeAllShaders(chaBody.setKKUTSShaderType, chaBody.utsPartsState);
					}
				}
			});
		}

		public static List<Heroine> CurrentHeroines()
		{
			if (null == GVar.HFlag)
			{
				return new List<Heroine>();
			}
			if (null == TCameraBase.Inst && 1 < GVar.HFlag.lstHeroine.Count)
			{
				Transform[] hits = DoRaycast()?.GetComponentsInParent<Transform>();
				if (hits != null)
				{
					hits = hits.Intersect(GVar.HFlag.lstHeroine.Select((Heroine h) => h.chaCtrl.objRoot.transform)).ToArray();
				}
				if (hits != null && hits.Length != 0)
				{
					List<Heroine> list = GVar.HFlag.lstHeroine.Where((Heroine h) => hits.Contains(h.chaCtrl.objRoot.transform)).ToList();
					if (list != null && 0 < list.Count)
					{
						return list;
					}
				}
			}
			return GVar.HFlag.lstHeroine;
		}

		private static Transform DoRaycast(Camera camera = null)
		{
			if (camera == null)
			{
				camera = Camera.main;
			}
			if (camera == null)
			{
				return null;
			}
			if (!Physics.Raycast(camera.ScreenPointToRay(Input.mousePosition), out var hitInfo, 1000f))
			{
				return null;
			}
			return hitInfo.transform;
		}
	}
}
