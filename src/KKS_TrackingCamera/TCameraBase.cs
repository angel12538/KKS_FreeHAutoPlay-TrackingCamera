using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using InputAsRx.Triggers;
using KKS_Common;
using Manager;
using SaveData;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace KKS_TrackingCamera
{
	public class TCameraBase : MonoBehaviour
	{
		private class MainCameraState
		{
			private Vector3 position;

			private Quaternion rotation;

			public CameraControl_Ver2 camCtrl;

			public MainCameraState()
			{
				if (null != Camera.main)
				{
					position = Camera.main.transform.position;
					rotation = Camera.main.transform.rotation;
				}
				camCtrl = Camera.main.GetComponent<CameraControl_Ver2>();
				Hooks.DisableKeyboardShortcutCounter++;
				if (ConfigManager.Config.privateUse)
				{
					Hooks.CameraControl_Ver2_LateUpdate_Prefix_Deter_Counter++;
					if (null != camCtrl)
					{
						camCtrl.enabled = false;
					}
				}
			}

			public void Restore()
			{
				if (null != Camera.main)
				{
					Camera.main.transform.position = position;
					Camera.main.transform.rotation = rotation;
				}
				Hooks.DisableKeyboardShortcutCounter--;
				if (ConfigManager.Config.privateUse)
				{
					Hooks.CameraControl_Ver2_LateUpdate_Prefix_Deter_Counter--;
					if (null != camCtrl)
					{
						camCtrl.enabled = true;
					}
				}
			}
		}

		private class TCameraInfo
		{
			public int screenIndex;

			public int cameraIndex;

			public Rect rect;

			public int layer;

			public float dutch;

			public TCameraInfo(int screenIndex, int cameraIndex, Rect rect, int layer, float dutch)
			{
				this.screenIndex = screenIndex;
				this.cameraIndex = cameraIndex;
				this.rect = rect;
				this.layer = layer;
				this.dutch = dutch;
			}

			public static TCameraInfo[][] List()
			{
				float num = (float)Screen.height / (float)Screen.width;
				float num2 = num * 1.1f;
				TCameraInfo[][] first = new TCameraInfo[0][].Concat(new TCameraInfo[1][] { new TCameraInfo[2]
				{
					new TCameraInfo(1, 1, new Rect(0f, 0f, 0.5f, 1f), 30, 0f),
					new TCameraInfo(1, 2, new Rect(0.5f, 0f, 0.5f, 1f), 29, 0f)
				} }).ToArray().Concat(new TCameraInfo[1][] { new TCameraInfo[2]
				{
					new TCameraInfo(2, 1, new Rect(0f, 0f, num2, 1f), 30, 0f),
					new TCameraInfo(2, 2, new Rect(num2, 0f, 1f - num2, 1f), 29, 0f)
				} })
					.ToArray()
					.Concat(new TCameraInfo[1][] { new TCameraInfo[2]
					{
						new TCameraInfo(3, 1, new Rect(0f, 0f, 1f - num2, 1f), 30, 0f),
						new TCameraInfo(3, 2, new Rect(1f - num2, 0f, num2, 1f), 29, 0f)
					} })
					.ToArray()
					.Concat(new TCameraInfo[1][] { new TCameraInfo[1]
					{
						new TCameraInfo(4, 1, new Rect(0f, 0f, 1f, 1f), 30, 0f)
					} })
					.ToArray()
					.Concat(new TCameraInfo[1][] { new TCameraInfo[1]
					{
						new TCameraInfo(5, 1, new Rect(0f, 0f, 1f, 1f), 30, -90f)
					} })
					.ToArray()
					.Concat(new TCameraInfo[1][] { new TCameraInfo[3]
					{
						new TCameraInfo(6, 1, new Rect(0f, 0f, num2, 1f), 30, 0f),
						new TCameraInfo(6, 2, new Rect(num2, 0.5f, 1f - num2, 0.5f), 29, 0f),
						new TCameraInfo(6, 3, new Rect(num2, 0f, 1f - num2, 0.5f), 28, 0f)
					} })
					.ToArray()
					.Concat(new TCameraInfo[1][] { new TCameraInfo[4]
					{
						new TCameraInfo(7, 1, new Rect(0f, 0.5f, 0.5f, 0.5f), 30, 0f),
						new TCameraInfo(7, 2, new Rect(0.5f, 0.5f, 0.5f, 0.5f), 29, 0f),
						new TCameraInfo(7, 3, new Rect(0f, 0f, 0.5f, 0.5f), 28, 0f),
						new TCameraInfo(7, 4, new Rect(0.5f, 0f, 0.5f, 0.5f), 27, 0f)
					} })
					.ToArray();
				float num3 = 0.6f;
				float num4 = num * 1.1f * num3;
				float num5 = 0.23f;
				TCameraInfo[][] first2 = first.Concat(new TCameraInfo[1][] { new TCameraInfo[4]
				{
					new TCameraInfo(8, 1, new Rect(0f, 1f - num3, num5 + num4, num3), 30, 0f),
					new TCameraInfo(8, 2, new Rect(num5 + num4, 0f, 1f - num5 - num4, 1f), 29, 0f),
					new TCameraInfo(8, 3, new Rect(0f, 0f, (num5 + num4) / 2f, 1f - num3), 28, 0f),
					new TCameraInfo(8, 4, new Rect((num5 + num4) / 2f, 0f, (num5 + num4) / 2f, 1f - num3), 27, 0f)
				} }).ToArray();
				float num6 = 1f / 3f;
				TCameraInfo[][] first3 = first2.Concat(new TCameraInfo[1][] { new TCameraInfo[4]
				{
					new TCameraInfo(9, 1, new Rect(0f, 0f, num6, 1f), 30, 0f),
					new TCameraInfo(9, 2, new Rect(num6, 0f, num6, 1f), 29, 0f),
					new TCameraInfo(9, 3, new Rect(num6 * 2f, 0.5f, num6, 0.5f), 28, 0f),
					new TCameraInfo(9, 4, new Rect(num6 * 2f, 0f, num6, 0.5f), 27, 0f)
				} }).ToArray();
				float num7 = 0.225f;
				float num8 = 0.25f;
				return first3.Concat(new TCameraInfo[1][] { new TCameraInfo[5]
				{
					new TCameraInfo(10, 1, new Rect(num7, 0f, 1f - (num7 + num8), 1f), 30, 0f),
					new TCameraInfo(10, 2, new Rect(0f, 0.5f, num7, 0.5f), 29, 0f),
					new TCameraInfo(10, 3, new Rect(1f - num8, 0.5f, num8, 0.5f), 28, 0f),
					new TCameraInfo(10, 4, new Rect(1f - num8, 0f, num8, 0.5f), 27, 0f),
					new TCameraInfo(10, 5, new Rect(0f, 0f, num7, 0.5f), 20, 0f)
				} }).ToArray();
			}
		}

		private class LightStat
		{
			private bool enabled;

			private int cullingMask;

			public Light light { get; private set; }

			public bool changed { get; private set; }

			private LightStat()
			{
				light = null;
				changed = false;
			}

			public LightStat(Light light)
				: this()
			{
				this.light = light;
				enabled = light.enabled;
				cullingMask = light.cullingMask;
			}

			public void ChangeEnabled(bool enabled)
			{
				if (!(null == light) && light.enabled != enabled)
				{
					light.enabled = enabled;
					changed = true;
				}
			}

			public void ChangeCullingMask(int cullingMask)
			{
				if (!(null == light) && light.cullingMask != cullingMask)
				{
					light.cullingMask = cullingMask;
					changed = true;
				}
			}

			public void Restore()
			{
				if (changed && !(null == light))
				{
					if (light.cullingMask != cullingMask)
					{
						light.cullingMask = cullingMask;
					}
					if (light.enabled != enabled)
					{
						light.enabled = enabled;
					}
				}
			}
		}

		public class SelectTargetFemalePanel : MonoBehaviour
		{
			private Rect windowRect;

			private static Subject<Unit> m_StartComplete_Subject = new Subject<Unit>();

			private static Subject<Unit> m_OnDestroyComplete_Subject = new Subject<Unit>();

			public static SelectTargetFemalePanel Inst => TCameraBase.Inst?.GetComponentInChildren<SelectTargetFemalePanel>();

			public static IObservable<Unit> StartCompleteAsObservable()
			{
				return m_StartComplete_Subject;
			}

			public static IObservable<Unit> OnDestroyCompleteAsObservable()
			{
				return m_OnDestroyComplete_Subject;
			}

			public static void Toggle(bool add = true)
			{
				if (!(null == TCameraBase.Inst))
				{
					SelectTargetFemalePanel inst = Inst;
					if (null != inst)
					{
						UnityEngine.Object.Destroy(inst.gameObject);
					}
					else if (add)
					{
						Utl.NewGameObject("SelectTargetFemalePanel", TCameraBase.Inst.transform).AddComponent<SelectTargetFemalePanel>();
					}
				}
			}

			private SelectTargetFemalePanel()
			{
				windowRect = new Rect(0f, 0f, 400f, 200f);
				windowRect.x = (UIUtl.NativeScreenSize.x - windowRect.width) / 2f;
				windowRect.y = (UIUtl.NativeScreenSize.y - windowRect.height) / 2f;
			}

			private void Start()
			{
				TargetFemales targetFemales = TargetFemales.Load();
				TCamera[] tCameras = TCameras;
				foreach (TCamera tCamera in tCameras)
				{
					targetFemales.AddOrUpdate(tCamera);
				}
				UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Select Target Female");
				genericWindow.OnCloseActionAsObservable.Subscribe(delegate
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}).AddTo(genericWindow);
				this.OnDestroyAsObservable().Subscribe(delegate
				{
					m_OnDestroyComplete_Subject.OnNext(Unit.Default);
				});
				string[] names = GVar.HFlag.lstHeroine.Select((Heroine h) => h?.Name?.Trim()).ToArray();
				foreach (int item in Enumerable.Range(0, names.Length))
				{
					names[item] = (string.IsNullOrWhiteSpace(names[item]) ? ((item == 0) ? "main" : "partner") : names[item]);
				}
				genericWindow.OnMainActionAsObservable.Where((Rect _) => TCameras.Length != 0).Subscribe(delegate
				{
					TCamera[] tCameras2 = TCameras;
					foreach (TCamera tCamera2 in tCameras2)
					{
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.Label(false, tCamera2.Name ?? "");
							int num = targetFemales.FemaleIndex(tCamera2);
							int num2 = UIUtl.ArrayToggle(horizontal: false, names, num);
							if (num != num2)
							{
								targetFemales.AddOrUpdate(tCamera2, num2);
							}
							GUILayout.FlexibleSpace();
						}
					}
					GUILayout.FlexibleSpace();
					using (new GUILayout.HorizontalScope())
					{
						GUILayout.FlexibleSpace();
						if (1 == UIUtl.Button("Change"))
						{
							targetFemales.Save();
							ReOpen();
						}
					}
				}).AddTo(genericWindow);
				m_StartComplete_Subject.OnNext(Unit.Default);
			}
		}

		public class TargetFemales
		{
			[Serializable]
			public class TargetFemale : IComparable<TargetFemale>
			{
				public int screenIndex;

				public int cameraIndex;

				public int femaleIndex;

				public TargetFemale ShallowCopy => (TargetFemale)MemberwiseClone();

				public TargetFemale()
				{
					screenIndex = 0;
					cameraIndex = 0;
					femaleIndex = 0;
				}

				public TargetFemale(int screenIndex, int cameraIndex, int femaleIndex = 0)
					: this()
				{
					this.screenIndex = screenIndex;
					this.cameraIndex = cameraIndex;
					this.femaleIndex = femaleIndex;
				}

				public int CompareTo(TargetFemale compare)
				{
					int num = screenIndex.CompareTo(compare.screenIndex);
					if (num != 0)
					{
						return num;
					}
					return cameraIndex.CompareTo(compare.cameraIndex);
				}
			}

			public TargetFemale[] females;

			public TargetFemales()
			{
				females = new TargetFemale[0];
			}

			public int FemaleIndex(TCamera tCamera)
			{
				return FemaleIndex(new TargetFemale(tCamera.screenIndex, tCamera.cameraIndex));
			}

			public int FemaleIndex(int screenIndex, int cameraIndex)
			{
				return FemaleIndex(new TargetFemale(screenIndex, cameraIndex));
			}

			public int FemaleIndex(TargetFemale targetFemale)
			{
				TargetFemale targetFemale2 = Array.Find(females, (TargetFemale f) => f.CompareTo(targetFemale) == 0);
				if (targetFemale2 != null)
				{
					return targetFemale2.femaleIndex;
				}
				int result = 0;
				if (1 != (1 & targetFemale.cameraIndex))
				{
					result = 1;
				}
				int screenIndex = targetFemale.screenIndex;
				if ((uint)(screenIndex - 8) <= 1u)
				{
					switch (targetFemale.cameraIndex)
					{
					case 3:
						result = 1;
						break;
					case 4:
						result = 0;
						break;
					}
				}
				return result;
			}

			public void AddOrUpdate(TCamera tCamera, int femaleIndex)
			{
				AddOrUpdate(new TargetFemale(tCamera.screenIndex, tCamera.cameraIndex, femaleIndex));
			}

			public void AddOrUpdate(TCamera tCamera)
			{
				AddOrUpdate(new TargetFemale(tCamera.screenIndex, tCamera.cameraIndex, tCamera.girlInfo.index));
			}

			public void AddOrUpdate(int screenIndex, int cameraIndex, int femaleIndex)
			{
				AddOrUpdate(new TargetFemale(screenIndex, cameraIndex, femaleIndex));
			}

			public void AddOrUpdate(TargetFemale targetFemale)
			{
				TargetFemale targetFemale2 = Array.Find(females, (TargetFemale f) => f.CompareTo(targetFemale) == 0);
				if (targetFemale2 == null)
				{
					females = females.Concat(new TargetFemale[1]
					{
						new TargetFemale(targetFemale.screenIndex, targetFemale.cameraIndex, targetFemale.femaleIndex)
					}).ToArray();
				}
				else
				{
					targetFemale2.femaleIndex = targetFemale.femaleIndex;
				}
			}

			public static TargetFemales Load()
			{
				TargetFemales targetFemales = new TargetFemales();
				string fILEPATH_TARGETFEMALES = Def.FILEPATH_TARGETFEMALES;
				if (!File.Exists(fILEPATH_TARGETFEMALES))
				{
					return targetFemales;
				}
				foreach (string item in File.ReadLines(fILEPATH_TARGETFEMALES))
				{
					if (!string.IsNullOrWhiteSpace(item) && item.StartsWith("{\"screenIndex\":") && item.EndsWith("}"))
					{
						TargetFemale targetFemale = JsonUtility.FromJson<TargetFemale>(item);
						if (targetFemale != null && 0 < targetFemale.screenIndex && 0 < targetFemale.cameraIndex && 0 <= targetFemale.femaleIndex)
						{
							targetFemales.females = targetFemales.females.Concat(new TargetFemale[1] { targetFemale }).ToArray();
						}
					}
				}
				return targetFemales;
			}

			public void Save()
			{
				string jsonSerializedData = string.Empty;
				Array.ForEach(females, delegate(TargetFemale ps)
				{
					jsonSerializedData = jsonSerializedData + JsonUtility.ToJson(ps) + Environment.NewLine;
				});
				Utl.WriteTextFile(Def.FILEPATH_TARGETFEMALES, jsonSerializedData);
			}
		}

		private static TCamera[] tCameras;

		private static TCamera.TCameraStatus[] tCameraStatusArray = new TCamera.TCameraStatus[0];

		private MainCameraState mainCameraState;

		private PictMenu pictMenu;

		private Collider[] addedColliders;

		private static Subject<Unit> m_Start_Subject = new Subject<Unit>();

		private static Subject<Unit> m_OnDestroyComplete_Subject = new Subject<Unit>();

		private static Subject<int> m_ActiveComplete_Subject = new Subject<int>();

		private static Subject<Unit> m_AfterFadeOut_Subject = new Subject<Unit>();

		private static Renderer[] HideMapObjArray = new Renderer[0];

		private static SemaphoreSlim semaphoreToggle = new SemaphoreSlim(1, 1);

		private static int layoutIndex = -1;

		private static SemaphoreSlim semaphoreAllClose = new SemaphoreSlim(1, 1);

		public static TCameraBase Inst { get; private set; } = null;

		public static IObservable<Unit> StartAsObservable => m_Start_Subject;

		public static IObservable<Unit> OnDestroyCompleteAsObservable => m_OnDestroyComplete_Subject;

		public static IObservable<int> OnActiveCompleteAsObservable => m_ActiveComplete_Subject;

		public static IObservable<Unit> OnAfterFadeOutAsObservable => m_AfterFadeOut_Subject;

		public static int LayoutIndex
		{
			get
			{
				return layoutIndex;
			}
			set
			{
				layoutIndex = value;
			}
		}

		public static TCamera[] TCameras
		{
			get
			{
				if (!(null != Inst))
				{
					return new TCamera[0];
				}
				return Inst.gameObject.GetComponentsInChildren<TCamera>();
			}
		}

		public TCameraBase()
		{
			Inst = this;
			addedColliders = new Collider[0];
			tCameras = new TCamera[0];
			(from scene in ObservableSceneEvent.SceneUnloadedAsObservable()
				where "HProc" == scene.name
				select scene).Subscribe(delegate
			{
				AllCloseAsync().Forget();
			}).AddTo(this);
			m_Start_Subject.OnNext(Unit.Default);
			LightUtl.LightItem[] source = LightUtl.LightItems();
			LightStat[] lightStats = (from item in source
				where item.CullingMaskStat(Def.Layer.Chara)
				select new LightStat(item.light)).ToArray();
			foreach (LightStat item in from light in Camera.main.GetComponentsInChildren<Light>(includeInactive: true)
				where light.enabled
				select Array.Find(lightStats, (LightStat lightStat) => light == lightStat.light))
			{
				item?.ChangeEnabled(enabled: false);
			}
			OnActiveCompleteAsObservable.Subscribe(delegate
			{
				LightStat[] array = lightStats;
				foreach (LightStat obj in array)
				{
					obj.ChangeCullingMask(TCamera.LightMask(obj.light));
				}
			}).AddTo(this);
			OnDestroyCompleteAsObservable.Subscribe(delegate
			{
				foreach (LightStat item2 in lightStats.Where((LightStat lightStat) => lightStat.changed))
				{
					item2.Restore();
				}
			}).AddTo(this);
			IEnumerable<LightUtl.LightItem> mapLights = source.Where((LightUtl.LightItem item) => item.CullingMaskStat(Def.Layer.Map));
			OnActiveCompleteAsObservable.Select((int _) => Unit.Default).DelayFrame(1).Merge(OnDestroyCompleteAsObservable)
				.Subscribe(delegate
				{
					foreach (Light item3 in from mapLight in mapLights
						select mapLight.light into light
						where null != light && light.enabled
						select light)
					{
						item3.enabled = false;
						item3.enabled = true;
					}
				})
				.AddTo(this);
		}

		private void Start()
		{
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "Start").DoNoting();
			bool shield = Manager.Config.HData.Shield;
			Manager.Config.HData.Shield = false;
			OnDestroyCompleteAsObservable.Subscribe(delegate
			{
				Manager.Config.HData.Shield = shield;
			}).AddTo(this);
			Hooks.HActionBase_SetPlay_PostfixAsObservable.Where((string _) => tCameras != null && tCameras.Length != 0).Subscribe(delegate(string nextAnimation)
			{
				HActionBase_SetPlay_Action(nextAnimation, tCameras, this);
			}).AddTo(this);
			mainCameraState = new MainCameraState();
			if (null == GVar.HFlag)
			{
				return;
			}
			CameraCoverMap.EnableMapCollider();
			new MaleShader();
			if (null != GVar.HFlag && 1 < GVar.HFlag.lstHeroine.Count)
			{
				GVar.HFlag.lstHeroine[1].chaCtrl.gameObject.ChangeLayerRecursively(10, 3);
			}
			if (ConfigManager.Config.privateUse)
			{
				HideMapObjects();
			}
			PictType[] first = new PictType[3]
			{
				PictType.STOP,
				PictType.RESET,
				PictType.CHANGE
			};
			first = first.Concat(new PictType[1] { PictType.CANCEL }).ToArray();
			pictMenu = new PictMenu(base.gameObject, "TCameraBasePictMenu", GVar.RootCanvas, first, AnchorPresets.BottonCenter);
			PictMenuItem pictMenuItem = pictMenu.Item(PictType.STOP);
			pictMenuItem?.SetInfoFunc(delegate
			{
				string info = "Start or Stop All Camera Auto Switching and Rotation";
				if (TCameras.Length != 0)
				{
					Array.ForEach(TCameras, delegate(TCamera tc)
					{
						info = info + Environment.NewLine + tc.Name;
						info = info + ", Auto Switch: " + (tc.actionModes[ActionMode.AutoSwitching] ? Utl.Colored("ON") : "OFF");
						info = info + ", Rotation: " + (tc.actionModes[ActionMode.AutoRotation] ? Utl.Colored("ON") : "OFF");
					});
				}
				return info;
			});
			pictMenuItem?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				if (TCameras.Length != 0)
				{
					bool flag = !TCameras.Any((TCamera tc) => tc.actionModes[ActionMode.AutoSwitching]);
					NotificationCenter.ShowMessage(flag ? Utl.Colored("Start") : "Stop");
					IntervalStart(TCameras, flag);
				}
			}).AddTo(this);
			PictMenuItem pmi = pictMenu.Item(PictType.RESET);
			pmi?.SetInfoFunc((PictMenuItem _) => "Reset All Camera Settings...");
			pmi?.OnPointerLeftClickAsObservable().Select((PointerEventData _) => (!UIUtl.RectContainsMousePosition(pmi?.ImageRect)) ? new Vector2Int?(Vector2Int.zero) : ((Vector2Int?)null)).SelectMany((Vector2Int? pos) => Observable.Defer(() => UIParts.ConfirmDialog("Reset All Camera Settings?")))
				.Subscribe(delegate
				{
					if (TCameras.Length != 0)
					{
						UniTask.Void(async delegate
						{
							NotificationCenter.ShowMessage("Reset All Camera Settings");
							await UniTask.Yield();
							Array.ForEach(TCameras, delegate(TCamera tc)
							{
								TCamera.Settings.Reflect(tc.initialSettings, tc);
							});
						});
					}
				})
				.AddTo(this);
			PictMenuItem pmi2 = pictMenu.Item(PictType.CHANGE);
			pmi2?.SetInfoFunc((PictMenuItem _) => "Restart All Camera and Start Play, Auto Switching and Rotation...");
			pmi2?.OnPointerLeftClickAsObservable().Where((PointerEventData _) => TCameras.Length != 0).Select((PointerEventData _) => (!UIUtl.RectContainsMousePosition(pmi2?.ImageRect)) ? new Vector2Int?(Vector2Int.zero) : ((Vector2Int?)null))
				.SelectMany((Vector2Int? pos) => Observable.Defer(() => UIParts.ConfirmDialog("Restart All Camera and Start Play, Auto Switching and Rotation?")))
				.Subscribe(delegate
				{
					if (ConfigManager.Config.privateUse)
					{
						NotificationCenter.ShowMessage("Restart All Camera and Start Play.");
						OnAfterFadeOutAsObservable.Take(1).Subscribe(delegate
						{
							if (null != GVar.UICanvas && GVar.UICanvas.enabled)
							{
								GVar.UICanvas.enabled = false;
							}
							foreach (Heroine heroine in GVar.HFlag?.lstHeroine?.Where((Heroine heroine2) => heroine2 != null))
							{
								UniTask.Void(async delegate
								{
									ClothesSetting.ChangeClothesStep(heroine.chaCtrl, ClothesSetting.Step.Half_Off);
									await TCameraManager.ForceChangeUTSShader(heroine.chaCtrl);
									ClothesSetting.ChangeClothesStep(heroine.chaCtrl, ClothesSetting.Step.All_On);
									TCameraManager.ForceChangeUTSShader(heroine.chaCtrl).Forget();
								});
							}
						});
					}
					Array.ForEach(TCameras, delegate(TCamera tc)
					{
						tc.ChangeActionModes(ActionMode.AutoRotation, tc.ChangeActionModes(ActionMode.AutoSwitching));
					});
					OnActiveCompleteAsObservable.Take(1).Delay(TimeSpan.FromSeconds(0.5), Scheduler.MainThreadIgnoreTimeScale).Do(delegate
					{
						UIUtl.BandicamStartAndStop();
					})
						.ContinueWith(Observable.Timer(TimeSpan.FromSeconds(1.0), Scheduler.MainThreadIgnoreTimeScale))
						.Subscribe(delegate
						{
							UIUtl.PointerClick(TCameraManager.StatusBarPlayImage);
						});
					ReOpen();
				})
				.AddTo(this);
			PictMenuItem pictMenuItem2 = pictMenu.Item(PictType.CANCEL);
			pictMenuItem2?.SetInfoFunc((PictMenuItem _) => "Close All Camera");
			pictMenuItem2?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				Toggle();
			}).AddTo(this);
			PictMenuItem pictMenuItem3 = pictMenu.Item(PictType.FEMALE);
			pictMenuItem3?.SetInfoFunc((PictMenuItem _) => "Select Target Female");
			pictMenuItem3?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				SelectTargetFemalePanel.Toggle();
			}).AddTo(this);
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.R)
					select KeyCode.R).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate
			{
				pictMenu?.Item(PictType.RESET)?.Click();
			}).AddTo(this);
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.C)
					select KeyCode.C).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate
			{
				pictMenu?.Item(PictType.CHANGE)?.Click();
			}).AddTo(this);
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.Escape)
					select KeyCode.Escape).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where base.gameObject.GetComponentsInChildren<UIUtl.GenericWindow>().Length == 0
				where base.gameObject.GetComponentsInChildren<UIParts.DragPanel>().Length == 0
				where GVar.RootObj.GetComponentsInChildren<UIUtl.GenericWindow>().Length == 0
				where GVar.RootCanvas.GetComponentsInChildren<UIParts.DragPanel>().Length == 0
				select _).Subscribe(delegate
			{
				Toggle();
			}).AddTo(this);
			OnActiveCompleteAsObservable.Subscribe(delegate
			{
				addedColliders = tCameras?.SelectMany((TCamera tc) => tc.maleObjs?.SelectMany((MaleShader.MaleObj mo) => mo.cloneObj?.GetComponentsInChildren<Collider>())).ToArray();
			}).AddTo(this);
			benchmarkTimer.Display();
		}

		public void ChangePictMenuStopImage(bool value)
		{
			pictMenu?.Item(PictType.STOP)?.ChangeImage(value ? PictType.STOP : PictType.PLAY2);
		}

		private void OnDestroy()
		{
			if (null != GVar.HFlag && 1 < GVar.HFlag.lstHeroine.Count)
			{
				GVar.HFlag.lstHeroine[1].chaCtrl.gameObject.ChangeLayerRecursively(3, 10);
			}
			CameraCoverMap.DisableMapCollider();
			if (HideMapObjArray != null)
			{
				foreach (Renderer item in HideMapObjArray.Where((Renderer rd) => null != rd && !rd.enabled))
				{
					item.enabled = true;
				}
				HideMapObjArray = new Renderer[0];
			}
			MaleShader.Inst?.Destroy();
			mainCameraState?.Restore();
			m_OnDestroyComplete_Subject.OnNext(Unit.Default);
			Inst = null;
		}

		public void AllResetCameraRect()
		{
			foreach (TCamera item in tCameras.Where((TCamera tc) => null != tc))
			{
				item.SetCameraRect(item.initialSettings.cameraRect);
			}
		}

		public void BringToFront(TCamera tCamera)
		{
			ChangeCameraDepth(tCamera);
		}

		public void SendToBack(TCamera tCamera)
		{
			ChangeCameraDepth(tCamera, front: false);
		}

		private void ChangeCameraDepth(TCamera tCamera, bool front = true)
		{
			if (0 > Array.FindIndex(tCameras, (TCamera tc) => tc == tCamera))
			{
				return;
			}
			int num = (front ? 1 : 2);
			foreach (TCamera item in from tc in tCameras
				where null != tc
				orderby tc.camera.depth
				select tc)
			{
				float num2 = ((!(tCamera == item)) ? num++ : ((!front) ? 1 : tCameras.Length));
				item?.SetCameraDepth(num2 / 10f);
			}
		}

		public bool ContainsAddedMaleCollider(Collider collider)
		{
			if (tCameras == null)
			{
				return false;
			}
			return addedColliders.Contains(collider);
		}

		public static TCamera.TCameraStatus GetOrAddTCameraStatus(TCamera tCamera)
		{
			TCamera.TCameraStatus tCameraStatus = GetTCameraStatus(tCamera);
			if (tCameraStatus != null)
			{
				return tCameraStatus;
			}
			tCameraStatusArray = tCameraStatusArray.Concat(new TCamera.TCameraStatus[1]
			{
				new TCamera.TCameraStatus(tCamera)
			}).ToArray();
			return tCameraStatusArray.Last();
		}

		public static TCamera.TCameraStatus GetTCameraStatus(TCamera tCamera)
		{
			if (null == tCamera)
			{
				return null;
			}
			if (tCamera.initialSettings == null)
			{
				return null;
			}
			return GetTCameraStatus(new TCamera.TCameraStatus(tCamera));
		}

		public static TCamera.TCameraStatus GetTCameraStatus(TCamera.TCameraStatus tcameraStatus)
		{
			int num = Array.FindIndex(tCameraStatusArray, (TCamera.TCameraStatus ts) => ts.CompareTo(tcameraStatus) == 0);
			if (-1 < num)
			{
				return tCameraStatusArray[num];
			}
			return null;
		}

		private static void HActionBase_SetPlay_Action(string nextAnimation, TCamera[] tCameras, TCameraBase tCameraBase)
		{
			if (!(nextAnimation == "Drop"))
			{
				if (!(nextAnimation == "OUT_A"))
				{
					return;
				}
				float num = 10f;
				foreach (TCamera tc in tCameras.Where((TCamera tCamera) => CameraCoverPlayer.EnabledSelf(tCamera)))
				{
					Observable.Timer(TimeSpan.FromSeconds(num + 3.5f), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
					{
						tc.cullingMaskControl?.Show(tc.maleLayer);
					}).AddTo(tCameraBase);
				}
				if (!ConfigManager.Config.privateUse)
				{
					return;
				}
				Observable.Timer(TimeSpan.FromSeconds(num + 3f), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
				{
					UIUtl.BandicamStartAndStop();
				}).AddTo(tCameraBase);
				Observable.Timer(TimeSpan.FromSeconds(num + 4f), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
				{
					AllCloseAsync().Forget();
					ClothesSetting.ChangeClothesStepAll(ClothesSetting.Step.All_On);
					if (null != GVar.UICanvas && !GVar.UICanvas.enabled)
					{
						GVar.UICanvas.enabled = true;
					}
				}).AddTo(tCameraBase);
				return;
			}
			foreach (TCamera item in tCameras.Where((TCamera tCamera) => CameraCoverPlayer.EnabledSelf(tCamera)))
			{
				item.cullingMaskControl.Hide(item.maleLayer);
			}
		}

		private static void HideMapObjects()
		{
			HideMapObjArray = (from path in Utl.LoadStringListFile(Def.FILEPATH_MAPOBJCOVERLIST)
				where !string.IsNullOrWhiteSpace(path)
				select GameObject.Find(path) into go
				where null != go
				select go).SelectMany((GameObject go) => from rd in go.GetComponentsInChildren<Renderer>()
				where rd.enabled
				select rd).ToArray();
			if (HideMapObjArray == null || HideMapObjArray.Length == 0)
			{
				return;
			}
			foreach (Renderer item in HideMapObjArray.Where((Renderer rd) => null != rd && rd.enabled))
			{
				item.enabled = false;
			}
		}

		public static void Toggle(bool next = false, int step = 0, bool stopSwitch = false)
		{
			UniTask.Void(async delegate
			{
				if (!(await semaphoreToggle.WaitAsync(0)))
				{
					return;
				}
				try
				{
					await ToggleAsync(next, step, stopSwitch);
				}
				finally
				{
					semaphoreToggle.Release();
				}
			});
		}

		private static async UniTask<bool> ToggleAsync(bool next = false, int step = 0, bool stopSwitch = false)
		{
			UIUtl.ScreenFade screenFade = new UIUtl.ScreenFade();
			if (!(await AllCloseAsync(screenFade)))
			{
				await screenFade.FadeOut();
			}
			else if (!next)
			{
				goto IL_00b6;
			}
			if (!(null == Singleton<SharedData>.Instance) && Singleton<SharedData>.Instance.GirlInfos != null && Singleton<SharedData>.Instance.GirlInfos.Length > 0 && !(null == Camera.main))
			{
				m_AfterFadeOut_Subject.OnNext(Unit.Default);
				OnActiveCompleteAsObservable.Take(1).Subscribe(delegate
				{
					screenFade.FadeIn().Forget();
				}).AddTo(screenFade.PanelObj);
				TCameraBase component = Utl.NewGameObject("TCameraBase", GVar.RootObj.transform).AddComponent<TCameraBase>();
				bool flag = 0 > layoutIndex && Def.Debug;
				if (-1 == layoutIndex)
				{
					layoutIndex = step;
				}
				else
				{
					layoutIndex += step;
				}
				TCameraInfo[][] array = TCameraInfo.List();
				int num = array.Length;
				layoutIndex = ((num > layoutIndex) ? ((0 > layoutIndex) ? (num - 1) : layoutIndex) : 0);
				if (!flag)
				{
					flag = layoutIndex == 0 && Def.Debug;
				}
				GirlInfo[] girlInfos = Singleton<SharedData>.Instance.GirlInfos;
				tCameras = new TCamera[0];
				TargetFemales targetFemales = TargetFemales.Load();
				TCameraInfo[] array2 = array[layoutIndex];
				foreach (TCameraInfo tCameraInfo in array2)
				{
					int num3 = 0;
					if (1 < girlInfos.Length)
					{
						num3 = targetFemales.FemaleIndex(tCameraInfo.screenIndex, tCameraInfo.cameraIndex);
						if (0 > num3 || girlInfos.Length <= num3)
						{
							num3 = 0;
						}
					}
					if (!flag || 2 > tCameraInfo.cameraIndex)
					{
						TCamera tCamera = Utl.NewGameObject($"{typeof(TCamera).Name}_{tCameraInfo.screenIndex}-{tCameraInfo.cameraIndex}", Inst.transform).AddComponent<TCamera>().Initialize(girlInfos[num3], tCameraInfo.screenIndex, tCameraInfo.cameraIndex, tCameraInfo.rect, tCameraInfo.layer, tCameraInfo.dutch);
						tCameras = tCameras.Concat(new TCamera[1] { tCamera }).ToArray();
					}
				}
				if (stopSwitch)
				{
					Observable.NextFrame().Subscribe(delegate
					{
						Array.ForEach(tCameras, delegate(TCamera tc)
						{
							tc.ChangeActionModes(ActionMode.AutoRotation, tc.ChangeActionModes(ActionMode.AutoSwitching, mode: false));
						});
					});
				}
				else
				{
					ShiftAutoStartTiming(tCameras);
				}
				tCameras[0].ActiveAsObservable.Subscribe(delegate
				{
					Inst.ChangePictMenuStopImage(tCameras[0].actionModes[ActionMode.AutoSwitching]);
					Inst.pictMenu?.Show();
					(from d in tCameras[0].actionModes.ObserveReplace()
						where d.Key == ActionMode.AutoSwitching
						select d).Subscribe(delegate(DictionaryReplaceEvent<ActionMode, bool> d)
					{
						Inst?.ChangePictMenuStopImage(d.NewValue);
					}).AddTo(Inst);
				}).AddTo(Inst);
				CancellationToken cancellationTokenOnDestroy = component.GetCancellationTokenOnDestroy();
				await UniTask.WaitUntil(() => !tCameras.Any((TCamera tc) => !tc.active), PlayerLoopTiming.Update, cancellationTokenOnDestroy);
				await UniTask.NextFrame();
				if (MaleShader.CanToggleMaleShader && null != GVar.HFlag?.player?.chaCtrl)
				{
					TCameraManager.Settings settings = TCameraManager.Settings.Load();
					if (settings.setMaleKKUTSShaderAtSceneLoad)
					{
						await UniTask.NextFrame();
						Singleton<SharedData>.Instance?.MaleUTSManager?.ChangeAllShaders(UTSManager.ShaderType.UTS, settings.setMaleKKUTSPartsState);
					}
				}
				m_ActiveComplete_Subject.OnNext(tCameras[0].screenIndex);
				return true;
			}
			goto IL_00b6;
			IL_00b6:
			screenFade.FadeIn().Forget();
			return false;
		}

		public static async UniTask<bool> AllCloseAsync(UIUtl.ScreenFade screenFade = null, bool fade = true)
		{
			if (!(await semaphoreAllClose.WaitAsync(0)))
			{
				return false;
			}
			try
			{
				return await AllCloseAsyncProc(screenFade, fade);
			}
			finally
			{
				semaphoreAllClose.Release();
			}
		}

		private static async UniTask<bool> AllCloseAsyncProc(UIUtl.ScreenFade screenFade = null, bool fade = true)
		{
			if (null == Inst)
			{
				return false;
			}
			if (fade)
			{
				if (screenFade != null)
				{
					await screenFade.FadeOut();
				}
				else
				{
					screenFade = new UIUtl.ScreenFade();
					await screenFade.FadeOut();
					OnDestroyCompleteAsObservable.Take(1).Subscribe(delegate
					{
						screenFade.FadeIn().Forget();
					}).AddTo(screenFade.PanelObj);
				}
			}
			foreach (TCamera item in tCameras.Where((TCamera tCamera) => null != tCamera))
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			await UniTask.NextFrame();
			UnityEngine.Object.Destroy(Inst?.gameObject);
			CancellationTokenSource cts = new CancellationTokenSource();
			Observable.TimerFrame(10).Subscribe(delegate
			{
				cts.Cancel();
			});
			await UniTask.WaitUntil(() => null == Inst, PlayerLoopTiming.Update, cts.Token);
			return true;
		}

		public static void ReOpen(int screenIndex = 0)
		{
			if (!(null != Inst))
			{
				return;
			}
			int step = 0;
			if (0 < screenIndex)
			{
				screenIndex--;
				if (layoutIndex == screenIndex)
				{
					return;
				}
				step = screenIndex - layoutIndex;
			}
			Toggle(next: true, step);
		}

		public static void ShiftAutoStartTiming(TCamera[] tCameras)
		{
			if (2 > tCameras.Length)
			{
				return;
			}
			Observable.NextFrame().Subscribe(delegate
			{
				TCamera[] array = tCameras.Where((TCamera t) => t.actionModes[ActionMode.AutoSwitching]).ToArray();
				if (2 <= array.Length)
				{
					float totalTime = array[0].intervalTime.totalTime;
					if (!array.Any((TCamera v) => totalTime != v.intervalTime.totalTime))
					{
						Array.ForEach(array, delegate(TCamera tc)
						{
							tc.ChangeActionModes(ActionMode.AutoRotation, tc.ChangeActionModes(ActionMode.AutoSwitching, mode: false));
						});
						IntervalStart(array);
					}
				}
			});
		}

		public static void IntervalStart(TCamera[] tCameras, bool mode = true)
		{
			int num = 0;
			foreach (int item in Enumerable.Range(0, tCameras.Length))
			{
				TCamera tc = tCameras[item];
				Observable.Timer(TimeSpan.FromSeconds(mode ? (tc.intervalTime.totalTime / (float)tCameras.Length * (float)num) : 0f), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
				{
					tc?.ChangeActionModes(ActionMode.AutoRotation, tc.ChangeActionModes(ActionMode.AutoSwitching, mode));
				});
				if (mode)
				{
					num++;
				}
			}
		}
	}
}
