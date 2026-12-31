using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using KKS_Common;
using SaveData;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class ClothesSetting : MonoBehaviour
	{
		public enum Step
		{
			All_On,
			StartMotion,
			Half_Off,
			Tops_Off,
			Bottoms_Off,
			All_Off,
			Only_Tops_Off,
			Only_Bottoms_Off
		}

		[Serializable]
		public class ClothesStateSteps
		{
			[Serializable]
			public class ClothesStateStep
			{
				public float interval;

				public Step step;

				public ClothesStateStep ShallowCopy => (ClothesStateStep)MemberwiseClone();

				public ClothesStateStep()
				{
					interval = 0f;
					step = Step.All_On;
				}

				public ClothesStateStep(float interval, Step step)
					: this()
				{
					this.interval = interval;
					this.step = step;
				}
			}

			public bool enableFreeH;

			[NonSerialized]
			public ClothesStateStep[] steps;

			public ClothesStateSteps()
			{
				enableFreeH = false;
				steps = new ClothesStateStep[0];
			}

			public ClothesStateStep Add(ClothesStateStep step = null)
			{
				if (step == null)
				{
					if (steps.Length != 0)
					{
						step = steps.Last().ShallowCopy;
					}
					else
					{
						step = new ClothesStateStep();
					}
					steps = steps.Concat(new ClothesStateStep[1] { step }).ToArray();
					return steps.Last();
				}
				List<ClothesStateStep> list = steps.ToList();
				int num = list.FindIndex((ClothesStateStep s) => step == s);
				if (-1 < num)
				{
					if (list.Last() == step)
					{
						list.Add(step.ShallowCopy);
					}
					else
					{
						list.Insert(num, step.ShallowCopy);
					}
					steps = list.ToArray();
					return steps[num + 1];
				}
				return step;
			}

			public ClothesStateStep Insert(ClothesStateStep step)
			{
				List<ClothesStateStep> list = steps.ToList();
				int num = list.FindIndex((ClothesStateStep s) => step == s);
				if (-1 < num)
				{
					list.Insert(num, step.ShallowCopy);
					steps = list.ToArray();
					return steps[num];
				}
				return step;
			}

			public ClothesStateStep MoveUp(ClothesStateStep step)
			{
				List<ClothesStateStep> list = steps.ToList();
				int num = list.FindIndex((ClothesStateStep s) => step == s);
				if (0 < num)
				{
					list.NewOrder((ClothesStateStep s) => step == s, num, (ClothesStateStep s) => s.ShallowCopy);
					steps = list.ToArray();
					return steps[num - 1];
				}
				return step;
			}

			public ClothesStateStep MoveDown(ClothesStateStep step)
			{
				List<ClothesStateStep> list = steps.ToList();
				int num = list.FindIndex((ClothesStateStep s) => step == s);
				if (-1 < num && steps.Length > num + 1)
				{
					list.NewOrder((ClothesStateStep s) => step == s, num + 2, (ClothesStateStep s) => s.ShallowCopy);
					steps = list.ToArray();
					return steps[num + 1];
				}
				return step;
			}

			public ClothesStateStep Remove(ClothesStateStep step)
			{
				List<ClothesStateStep> list = steps.ToList();
				int num = list.FindIndex((ClothesStateStep s) => step == s);
				if (-1 < num)
				{
					if (1 < list.Take(2).Count())
					{
						list.RemoveAt(num);
						steps = list.ToArray();
						if (steps.Length <= num)
						{
							return steps.Last();
						}
						return steps[num];
					}
					steps = new ClothesStateStep[0];
					return null;
				}
				return step;
			}

			public ClothesStateStep Reset()
			{
				steps = new ClothesStateStep[8]
				{
					new ClothesStateStep(0f, Step.All_On),
					new ClothesStateStep(6f, Step.StartMotion),
					new ClothesStateStep(8f, Step.Half_Off),
					new ClothesStateStep(8f, Step.Only_Bottoms_Off),
					new ClothesStateStep(8f, Step.Only_Tops_Off),
					new ClothesStateStep(8f, Step.Bottoms_Off),
					new ClothesStateStep(8f, Step.Tops_Off),
					new ClothesStateStep(8f, Step.All_Off)
				};
				return steps.First();
			}

			public static ClothesStateSteps Load()
			{
				ClothesStateSteps clothesStateSteps = new ClothesStateSteps();
				string fILEPATH_CLOTHESSTATESTEPS = Def.FILEPATH_CLOTHESSTATESTEPS;
				if (!File.Exists(fILEPATH_CLOTHESSTATESTEPS))
				{
					clothesStateSteps.Reset();
					return clothesStateSteps;
				}
				foreach (string item in File.ReadLines(fILEPATH_CLOTHESSTATESTEPS))
				{
					if (string.IsNullOrWhiteSpace(item))
					{
						continue;
					}
					if (item.StartsWith("{\"enableFreeH\":"))
					{
						ClothesStateSteps clothesStateSteps2 = JsonUtility.FromJson<ClothesStateSteps>(item);
						if (clothesStateSteps2 != null)
						{
							clothesStateSteps.enableFreeH = clothesStateSteps2.enableFreeH;
						}
					}
					else if (item.StartsWith("{\"interval\":") && item.EndsWith("}"))
					{
						ClothesStateStep clothesStateStep = JsonUtility.FromJson<ClothesStateStep>(item);
						if (clothesStateStep != null && 0f <= clothesStateStep.interval && Enum.IsDefined(typeof(Step), clothesStateStep.step))
						{
							clothesStateSteps.steps = clothesStateSteps.steps.Concat(new ClothesStateStep[1] { clothesStateStep }).ToArray();
						}
					}
				}
				return clothesStateSteps;
			}

			public void Save()
			{
				string jsonSerializedData = JsonUtility.ToJson(this) + Environment.NewLine;
				Array.ForEach(steps, delegate(ClothesStateStep ps)
				{
					jsonSerializedData = jsonSerializedData + JsonUtility.ToJson(ps) + Environment.NewLine;
				});
				Utl.WriteTextFile(Def.FILEPATH_CLOTHESSTATESTEPS, jsonSerializedData);
			}
		}

		private Rect windowRect;

		public static void TogglePos()
		{
			Toggle(add: true, Vector2Int.CeilToInt(Event.current.mousePosition / GVar.RootCanvas.scaleFactor));
		}

		public static void Toggle(bool add = true, Vector2Int? pos = null)
		{
			ClothesSetting componentInChildren = GVar.RootObj.GetComponentInChildren<ClothesSetting>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				pos = pos ?? new Vector2Int?(Vector2Int.zero);
				Utl.NewGameObject("ClothesSetting", GVar.RootObj.transform).AddComponent<ClothesSetting>().Initialize(pos.Value);
			}
		}

		private ClothesSetting()
		{
			windowRect = new Rect(50f, 145f, 530f, 800f);
			TCameraManager.Inst?.OnDestroyAsObservable().Subscribe(delegate
			{
				Toggle(add: false);
			}).AddTo(this);
		}

		public void Initialize(Vector2Int pos)
		{
			if (Vector2Int.zero != pos)
			{
				windowRect.position = pos;
			}
		}

		private void Start()
		{
			Dictionary<Heroine, List<ChaBody.AccessoryState>> accessoryStateListDic = new Dictionary<Heroine, List<ChaBody.AccessoryState>>();
			GVar.HFlag.lstHeroine.ForEach(delegate(Heroine key)
			{
				accessoryStateListDic.Add(key, new List<ChaBody.AccessoryState>());
			});
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Clothes Setting");
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				foreach (Heroine key in accessoryStateListDic.Keys)
				{
					ChaBody chaBody = ChaBody.Load(key.charFile.charaFileName);
					if (chaBody != null && accessoryStateListDic[key].Any())
					{
						chaBody.Save(accessoryStateListDic[key]);
					}
				}
				UnityEngine.Object.Destroy(base.gameObject);
			}).AddTo(this);
			IObservable<Rect> source = genericWindow.OnMainActionAsObservable.Where((Rect _) => null != GVar.HFlag && GVar.HFlag.lstHeroine.Any());
			int mode = 0;
			source.Subscribe(delegate
			{
				int num = GUILayout.Toolbar(mode, new string[2] { "State", "Step" }, GUI.skin.button, GUI.ToolbarButtonSize.FitToContents);
				if (mode != num)
				{
					mode = num;
				}
			}).AddTo(this);
			float labelWidth = 0f;
			float buttonWidth = 0f;
			Heroine heroine = TCameraManager.CurrentHeroines().First();
			IObservable<Rect> source2 = source.Where((Rect _) => mode == 0);
			source2.Where((Rect _) => 1 < GVar.HFlag.lstHeroine.Count).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				int num = GVar.HFlag.lstHeroine.FindIndex((Heroine h) => heroine == h);
				int num2 = UIUtl.ArrayToggle(GVar.HFlag.lstHeroine.Select((Heroine h) => (!string.IsNullOrWhiteSpace(h.Name)) ? h.Name : "(不明)").ToArray(), num);
				if (num != num2)
				{
					heroine = GVar.HFlag.lstHeroine[num2];
					labelWidth = 0f;
				}
			}).AddTo(this);
			string[] coordinateTypes = (from type in Utl.EnumToList<ChaFileDefine.CoordinateType>()
				select type.ToString()).ToArray();
			Enumerable.Range(coordinateTypes.Length + 1, heroine.chaCtrl.chaFile.coordinate.Length - coordinateTypes.Length).ToList().ForEach(delegate(int index)
			{
				coordinateTypes = coordinateTypes.Concat(new string[1] { $"服装 {index}" }).ToArray();
			});
			float colWidth = 0f;
			source2.Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				if (0f == colWidth && 7 < coordinateTypes.Length)
				{
					colWidth = Mathf.Max(coordinateTypes.Select((string type) => UIUtl.Style.RadioStyle.CalcSize(type ?? "").x).ToArray());
				}
				int num = UIUtl.ArrayToggle(coordinateTypes, heroine.chaCtrl.fileStatus.coordinateType, 7, colWidth);
				if (heroine.chaCtrl.fileStatus.coordinateType != num)
				{
					heroine.chaCtrl.ChangeCoordinateTypeAndReload((ChaFileDefine.CoordinateType)num);
				}
			}).AddTo(this);
			Step[] steps = new Step[8]
			{
				Step.All_On,
				Step.StartMotion,
				Step.Half_Off,
				Step.Only_Bottoms_Off,
				Step.Only_Tops_Off,
				Step.Bottoms_Off,
				Step.Tops_Off,
				Step.All_Off
			};
			source2.Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				Step step = UIUtl.EnumArrayToggle(steps, TCameraManager.Inst.clothesStepIndex, 3);
				if (TCameraManager.Inst.clothesStepIndex != step)
				{
					TCameraManager.Inst.clothesStepIndex = step;
					ChangeClothesStepAll(TCameraManager.Inst.clothesStepIndex);
				}
			}).AddTo(this);
			GUIStyle styleOn = null;
			GUIStyle styleOff = null;
			source2.Where((Rect _) => 0f == labelWidth).Subscribe(delegate
			{
				labelWidth = Mathf.Max((from name in Enum.GetNames(typeof(ChaFileDefine.ClothesKind))
					select GUI.skin.label.CalcSize(name).x).ToArray());
				labelWidth += GUI.skin.label.CalcSize("(9)").x;
				if (0f == buttonWidth)
				{
					buttonWidth = GUI.skin.button.CalcSize("半脱１").x;
				}
				styleOn = new GUIStyle(GUI.skin.button);
				styleOff = new GUIStyle(GUI.skin.button);
				ChangeColor(styleOn, Color.yellow);
			}).AddTo(this);
			Vector2 accessoryScrollPosition = Vector2.zero;
			source2.Where((Rect _) => 0f < labelWidth && 0f < buttonWidth).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				Observable.Range(0, Enum.GetNames(typeof(ChaFileDefine.ClothesKind)).Length).Subscribe(delegate(int index)
				{
					using (new GUILayout.HorizontalScope())
					{
						byte b = heroine.chaCtrl.fileStatus.clothesState[index];
						UIUtl.Label(false, labelWidth + 5f, $"{(ChaFileDefine.ClothesKind)index}({b})");
						Dictionary<byte, string> clothesStateKind = heroine.chaCtrl.GetClothesStateKind(index);
						if (clothesStateKind != null)
						{
							int num = 0;
							{
								foreach (KeyValuePair<byte, string> item in clothesStateKind)
								{
									if (num != item.Key)
									{
										GUILayout.Space((buttonWidth + 5f) * (float)(item.Key - num));
										num = item.Key;
									}
									if (1 == UIUtl.Button(false, buttonWidth, (b == item.Key) ? styleOn : styleOff, item.Value))
									{
										heroine.chaCtrl.SetClothesState(index, item.Key);
									}
									num++;
								}
								return;
							}
						}
					}
				});
				UIUtl.HorizontalLine();
				float width = 0f;
				(from slotNo in Observable.Range(0, heroine.chaCtrl.fileStatus.showAccessory.Length)
					where heroine.chaCtrl.IsAccessory(slotNo)
					select heroine.chaCtrl.objAccessory[slotNo]?.GetComponent<ListInfoComponent>().data.Name ?? string.Empty).Subscribe(delegate(string name)
				{
					width = Mathf.Max(width, UIUtl.Style.CheckBoxStyle.CalcSize(name).x);
				}).AddTo(this);
				using (GUILayout.ScrollViewScope scrollViewScope = new GUILayout.ScrollViewScope(accessoryScrollPosition, GUILayout.Height(254f)))
				{
					accessoryScrollPosition = scrollViewScope.scrollPosition;
					(from slotNo in Observable.Range(0, heroine.chaCtrl.fileStatus.showAccessory.Length)
						where heroine.chaCtrl.IsAccessory(slotNo)
						select slotNo).Subscribe(delegate(int slotNo)
					{
						using (new GUILayout.HorizontalScope())
						{
							ChaBody.AccessoryState accessoryState = new ChaBody.AccessoryState(heroine.chaCtrl, slotNo);
							accessoryState.show = UIUtl.CheckBox(heroine.chaCtrl.fileStatus.showAccessory[slotNo], width, accessoryState.name);
							if (heroine.chaCtrl.fileStatus.showAccessory[slotNo] != accessoryState.show)
							{
								heroine.chaCtrl.fileStatus.showAccessory[slotNo] = accessoryState.show;
								ChaBody.AccessoryState accessoryState2 = accessoryStateListDic[heroine].Find((ChaBody.AccessoryState state) => accessoryState.CompareTo(state) == 0);
								if (accessoryState2 != null)
								{
									accessoryState2.show = accessoryState.show;
								}
								else
								{
									accessoryStateListDic[heroine].Add(accessoryState);
								}
							}
							GUILayout.Space(10f);
							ChaFileAccessory.PartsInfo partsInfo = heroine.chaCtrl.nowCoordinate.accessory.parts[slotNo];
							UIUtl.Label(false, string.Format("{0}, {1}, {2}, {3}({4}))", partsInfo.id, partsInfo.hideCategory, partsInfo.partsOfHead, ChaListDefine.GetCategoryName(partsInfo.type).Replace("アクセサリ", string.Empty), partsInfo.type));
							GUILayout.FlexibleSpace();
						}
					}).AddTo(this);
				}
			}).AddTo(this);
			IObservable<Rect> source3 = source.Where((Rect _) => 1 == mode);
			ClothesStateSteps clothesStateSteps = ClothesStateSteps.Load();
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				clothesStateSteps?.Save();
			});
			CompositeDisposable runDisposables = null;
			source3.Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					bool flag = UIUtl.CheckBox(clothesStateSteps.enableFreeH, "Enable Start FreeH");
					if (clothesStateSteps.enableFreeH != flag)
					{
						clothesStateSteps.enableFreeH = flag;
					}
					if (clothesStateSteps.steps.Length != 0)
					{
						GUILayout.FlexibleSpace();
						bool flag2 = runDisposables == null || runDisposables.IsDisposed;
						if (1 == UIUtl.Button(false, flag2 ? "Run" : "Stop"))
						{
							if (flag2)
							{
								runDisposables = TCameraManager.ClothesStatusStepProc(clothesStateSteps);
							}
							else
							{
								runDisposables?.Dispose();
							}
						}
					}
				}
			}).AddTo(this);
			float steplabelWidth = 0f;
			source3.Where((Rect _) => 0f == steplabelWidth).Take(1).Subscribe(delegate
			{
				steplabelWidth = Mathf.Max((from name in Enum.GetNames(typeof(Step))
					select GUI.skin.label.CalcSize(name).x).ToArray());
			})
				.AddTo(this);
			Vector2 stepsScrollPosition = Vector2.zero;
			int currentIndex = 0;
			source3.Where((Rect _) => 0f < steplabelWidth && clothesStateSteps.steps.Length != 0).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (GUILayout.ScrollViewScope scrollViewScope = new GUILayout.ScrollViewScope(stepsScrollPosition, GUILayout.Height(204f)))
				{
					stepsScrollPosition = scrollViewScope.scrollPosition;
					Array.ForEach(clothesStateSteps.steps, delegate(ClothesStateSteps.ClothesStateStep step)
					{
						using (new GUILayout.HorizontalScope())
						{
							bool flag = clothesStateSteps.steps[currentIndex] == step;
							bool flag2 = GUILayout.Toggle(flag, string.Empty);
							if (flag2 && flag != flag2)
							{
								currentIndex = Array.FindIndex(clothesStateSteps.steps, (ClothesStateSteps.ClothesStateStep s) => step == s);
							}
							UIUtl.SpaceEM(2);
							step.interval = UIUtl.ValueControllerFloat(string.Empty, step.interval, 1f, 0f, 60f, false, 0f, 0f, true);
							UIUtl.SpaceEM(2);
							UIUtl.Label(false, steplabelWidth, $"{step.step}");
							UIUtl.SpaceEM(2);
							if (1 == UIUtl.Button(false, "Set"))
							{
								TCameraManager.Inst.clothesStepIndex = step.step;
								ChangeClothesStepAll(TCameraManager.Inst.clothesStepIndex);
							}
							GUILayout.FlexibleSpace();
						}
					});
				}
			}).AddTo(this);
			Step[] steps2 = new Step[8]
			{
				Step.All_On,
				Step.StartMotion,
				Step.Half_Off,
				Step.Only_Bottoms_Off,
				Step.Only_Tops_Off,
				Step.Bottoms_Off,
				Step.Tops_Off,
				Step.All_Off
			};
			(from _ in source3
				where clothesStateSteps.steps.Length != 0
				select clothesStateSteps.steps[currentIndex]).Subscribe(delegate(ClothesStateSteps.ClothesStateStep step)
			{
				UIUtl.HorizontalLine();
				step.step = UIUtl.EnumArrayToggle(steps2, step.step, 3);
			}).AddTo(this);
			source3.Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				int num = 0;
				using (new GUILayout.HorizontalScope())
				{
					num = ((clothesStateSteps.steps.Length == 0) ? UIUtl.Button(false, "Add") : UIUtl.Button(false, "Add", "Insert", "↑", "↓", string.Empty, "Delete"));
					if (1 == UIUtl.Button(false, string.Empty, "Reset") && num == 0)
					{
						num = 6;
					}
				}
				if (0 < num)
				{
					ClothesStateSteps.ClothesStateStep step = ((clothesStateSteps.steps.Length != 0) ? clothesStateSteps.steps[currentIndex] : null);
					switch (num)
					{
					case 1:
						step = clothesStateSteps.Add(step);
						break;
					case 2:
						step = clothesStateSteps.Insert(step);
						break;
					case 3:
						step = clothesStateSteps.MoveUp(step);
						break;
					case 4:
						step = clothesStateSteps.MoveDown(step);
						break;
					case 5:
						step = clothesStateSteps.Remove(step);
						break;
					case 6:
						step = clothesStateSteps.Reset();
						break;
					}
					if (step != null)
					{
						currentIndex = Array.FindIndex(clothesStateSteps.steps, (ClothesStateSteps.ClothesStateStep s) => step == s);
					}
				}
				GUILayout.FlexibleSpace();
			}).AddTo(this);
			void ChangeColor(GUIStyle style, Color color)
			{
				style.normal.textColor = color;
				style.onNormal.textColor = color;
				style.active.textColor = color;
				style.onActive.textColor = color;
				style.focused.textColor = color;
				style.onFocused.textColor = color;
				style.hover.textColor = color;
				style.onHover.textColor = color;
			}
		}

		public static void ChangeClothesStepAll(Step step, bool log = true)
		{
			GVar.HFlag?.lstHeroine.ForEach(delegate(Heroine h)
			{
				ChangeClothesStep(h.chaCtrl, step);
			});
			if (null != TCameraManager.Inst)
			{
				TCameraManager.Inst.clothesStepIndex = step;
			}
		}

		public static void ChangeClothesStep(ChaControl chaCtrl, Step step)
		{
			switch (step)
			{
			case Step.StartMotion:
			{
				ChaControl chaCtrl2 = Singleton<SharedData>.Instance.GirlInfos[0].chaCtrl;
				HSceneProc.AnimationListInfo nowAnimationInfo = GVar.HFlag.nowAnimationInfo;
				GlobalMethod.SetAllClothState(chaCtrl, _isUpper: true, (chaCtrl2 == chaCtrl) ? nowAnimationInfo.numFemaleUpperCloth : nowAnimationInfo.numFemaleUpperCloth1);
				GlobalMethod.SetAllClothState(chaCtrl, _isUpper: false, (chaCtrl2 == chaCtrl) ? nowAnimationInfo.numFemaleLowerCloth : nowAnimationInfo.numFemaleLowerCloth1);
				break;
			}
			case Step.Tops_Off:
				GlobalMethod.SetAllClothState(chaCtrl, _isUpper: true, 2, _isForce: true);
				ChaUtl.HideAccessoryByCategory(chaCtrl);
				break;
			case Step.Bottoms_Off:
				GlobalMethod.SetAllClothState(chaCtrl, _isUpper: false, 2, _isForce: true);
				ChaUtl.HideAccessoryByCategory(chaCtrl);
				break;
			case Step.All_On:
				chaCtrl.SetClothesStateAll(0);
				ChaUtl.ShowAccessoryByCategory(chaCtrl);
				if (ConfigManager.Config.privateUse)
				{
					ChaUtl.HideUmaTail(chaCtrl);
				}
				break;
			case Step.Half_Off:
				chaCtrl.SetClothesStateAll(1);
				break;
			case Step.All_Off:
				chaCtrl.SetClothesStateAll(3);
				ChaUtl.HideAccessoryByCategory(chaCtrl);
				break;
			case Step.Only_Tops_Off:
				SetClothesStateKind(chaCtrl, ChaFileDefine.ClothesKind.top, 3);
				break;
			case Step.Only_Bottoms_Off:
				SetClothesStateKind(chaCtrl, ChaFileDefine.ClothesKind.bot, 3);
				break;
			}
		}

		private static void SetClothesStateKind(ChaControl chaCtrl, ChaFileDefine.ClothesKind kind, int state)
		{
			if (!(null == chaCtrl) && chaCtrl.IsClothesStateKind((int)kind))
			{
				byte[] array = chaCtrl.GetClothesStateKind((int)kind).Keys.Where((byte key) => key >= state).ToArray();
				if (array != null && array.Length != 0)
				{
					chaCtrl.SetClothesState((int)kind, array[0]);
				}
			}
		}
	}
}
