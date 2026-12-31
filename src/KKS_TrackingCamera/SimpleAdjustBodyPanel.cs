using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Config;
using Cysharp.Threading.Tasks;
using HarmonyLib;
using Illusion.Extensions;
using InputAsRx.Triggers;
using KKS_Common;
using Manager;
using SaveData;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace KKS_TrackingCamera
{
	public class SimpleAdjustBodyPanel : MonoBehaviour
	{
		public class DisplayObjectInfo : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
		{
			private GameObject obj;

			private string info;

			private Camera camera;

			private bool hover;

			public DisplayObjectInfo Setup(GameObject obj, string info, Camera camera = null)
			{
				this.obj = obj;
				this.info = info;
				this.camera = ((null == camera) ? Camera.main : camera);
				return this;
			}

			private void Start()
			{
				hover = false;
			}

			private void OnDestroy()
			{
				StopHover();
			}

			public void OnPointerEnter(PointerEventData eventData)
			{
				StartHover();
			}

			public void OnSelect(BaseEventData eventData)
			{
				StartHover();
			}

			public void OnPointerExit(PointerEventData eventData)
			{
				StopHover();
			}

			public void OnDeselect(BaseEventData eventData)
			{
				StopHover();
			}

			private void StartHover()
			{
				hover = true;
			}

			private void StopHover()
			{
				hover = false;
			}

			private void OnGUI()
			{
				if (hover && null == TCameraBase.Inst)
				{
					TCamera.DrawLabelScreenPosition(camera, obj.transform.position, info, Color.white);
				}
			}
		}

		public class ShapeBodyControl
		{
			public class ShapeSlider
			{
				public Slider slider;

				public InputField inputField;

				public RangeSlider rangeSlider;

				public InputField additionalField;

				public Dropdown additionalDropdown;

				public ChaFileDefine.BodyShapeIdx Index { get; private set; }

				public string Name { get; private set; } = string.Empty;

				public ShapeSlider(ChaFileDefine.BodyShapeIdx index, Slider slider, RangeSlider rangeSlider)
				{
					Index = index;
					this.slider = slider;
					this.rangeSlider = rangeSlider;
				}

				public ShapeSlider(string name, Slider slider, RangeSlider rangeSlider)
				{
					Name = name;
					this.slider = slider;
					this.rangeSlider = rangeSlider;
				}
			}

			public class ShapeBody
			{
				public enum ButtonType
				{
					RESET,
					DEFAULT,
					MINUS,
					PLUS,
					RANGERESET,
					RANGEADJUST,
					RANGERANDOM
				}

				public enum ShapeBodyType
				{
					HEIGHT,
					BREAST,
					AREOLA,
					NECK,
					TORSO,
					WAIST,
					ARM,
					LEG
				}

				private ShapeSlider[] shapeSliders = new ShapeSlider[0];

				private Button resetButton;

				private Button defaultButton;

				private Button minusButton;

				private Button plusButton;

				private Button rangeResetButton;

				private Button rangeAdjustButton;

				private Button rangeRadomButton;

				private static readonly Vector2 itemSize = new Vector2(630f, 30f);

				private ChaControl chaCtrl;

				private ChaUtl.ChaInfoJson chaInfo;

				private ChaFileBody currentBody;

				private ChaFileBody defaultBody;

				private GameObject parentObj;

				private GirlInfo.InitialBodyParam initialBodyParam;

				private static readonly int[] arrHeight = new int[2] { 0, 1 };

				private static readonly int[] arrBreast = new int[7] { 4, 5, 6, 7, 8, 9, 10 };

				private static readonly int[] arrAreola = new int[3] { 11, 12, 13 };

				private static readonly int[] arrNeck = new int[3] { 2, 3, 14 };

				private static readonly int[] arrTorso = new int[5] { 15, 16, 17, 18, 19 };

				private static readonly int[] arrWaist = new int[8] { 20, 21, 22, 23, 24, 25, 26, 27 };

				private static readonly int[] arrArm = new int[7] { 37, 38, 39, 40, 41, 42, 43 };

				private static readonly int[] arrLeg = new int[9] { 28, 29, 30, 31, 32, 33, 34, 35, 36 };

				public ShapeBodyType Type { get; private set; }

				public ShapeBody(ShapeBodyType type, GameObject parentObj, ChaControl chaCtrl, ChaUtl.ChaInfoJson chaInfo)
				{
					Type = type;
					this.parentObj = parentObj;
					this.chaCtrl = chaCtrl;
					this.chaInfo = chaInfo;
					currentBody = chaCtrl.fileBody;
					defaultBody = Singleton<SharedData>.Instance.DefChaInfo.custom.body;
					initialBodyParam = Singleton<SharedData>.Instance.GirlInfo(chaCtrl).initialBodyParam;
				}

				public int CreateSlider(Vector2Int pos, ShapeBody heightShapeBody = null)
				{
					int y = pos.y;
					Array.ForEach(Indexes(Type), delegate(ChaFileDefine.BodyShapeIdx index)
					{
						(float, float) tuple = AdjustRangeValue(index, chaInfo, defaultBody.shapeValueBody);
						(Slider, RangeSlider) tuple2 = UIParts.AddSliderAndRangeSlider($"{index}", parentObj, pos, chaCtrl.GetShapeBodyValue((int)index), ChaFileDefine.cf_bodyshapename[(int)index], delegate(float value)
						{
							chaCtrl.SetShapeBodyValue((int)index, value);
						}, tuple.Item1, tuple.Item2);
						shapeSliders = shapeSliders.Concat(new ShapeSlider[1]
						{
							new ShapeSlider(index, tuple2.Item1, tuple2.Item2)
						}).ToArray();
						pos.y += UIParts.lineHeight;
						pos.y += SliderAdditionalField(index, pos, heightShapeBody);
						pos.y += BustAdditionalSlider(index, pos);
					});
					pos += new Vector2Int(20, 5);
					CreateButton(pos);
					pos.y += UIParts.lineHeight;
					return pos.y - y;
				}

				public void InvokeButton(ButtonType type)
				{
					switch (type)
					{
					case ButtonType.RESET:
						resetButton?.onClick.Invoke();
						break;
					case ButtonType.DEFAULT:
						defaultButton?.onClick.Invoke();
						break;
					case ButtonType.MINUS:
						minusButton?.onClick.Invoke();
						break;
					case ButtonType.PLUS:
						plusButton?.onClick.Invoke();
						break;
					case ButtonType.RANGERESET:
						rangeResetButton?.onClick.Invoke();
						break;
					case ButtonType.RANGEADJUST:
						rangeAdjustButton?.onClick.Invoke();
						break;
					case ButtonType.RANGERANDOM:
						rangeRadomButton?.onClick.Invoke();
						break;
					}
				}

				public void Refresh()
				{
					Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
					{
						ss.slider.value = chaCtrl.GetShapeBodyValue((int)ss.Index);
					});
					switch (Type)
					{
					case ShapeBodyType.BREAST:
						SetShapeSliderValue("bustSoftness", currentBody.bustSoftness);
						SetShapeSliderValue("bustWeight", currentBody.bustWeight);
						break;
					case ShapeBodyType.AREOLA:
						SetShapeSliderValue("areolaSize", currentBody.areolaSize);
						break;
					}
				}

				private void CreateButton(Vector2Int pos)
				{
					GameObject gameObject = UIParts.CreateBGObject("Button", parentObj, pos);
					pos = Vector2Int.right * 20;
					Button button = (resetButton = UIParts.Button(gameObject, "Reset", pos));
					button.OnClickAsObservable().Subscribe(delegate
					{
						Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
						{
							ss.slider.value = initialBodyParam.ShapeValueBody[(int)ss.Index];
						});
						switch (Type)
						{
						case ShapeBodyType.BREAST:
							SetShapeSliderValue("bustSoftness", initialBodyParam.BustSoftness);
							SetShapeSliderValue("bustWeight", initialBodyParam.BustWeight);
							break;
						case ShapeBodyType.AREOLA:
							SetShapeSliderValue("areolaSize", initialBodyParam.AreolaSize);
							break;
						}
					});
					pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 10;
					Button button2 = (defaultButton = UIParts.Button(gameObject, "Default", pos));
					button2.OnClickAsObservable().Subscribe(delegate
					{
						Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
						{
							ss.slider.value = defaultBody.shapeValueBody[(int)ss.Index];
						});
						switch (Type)
						{
						case ShapeBodyType.BREAST:
							SetShapeSliderValue("bustSoftness", defaultBody.bustSoftness);
							SetShapeSliderValue("bustWeight", defaultBody.bustWeight);
							break;
						case ShapeBodyType.AREOLA:
							SetShapeSliderValue("areolaSize", defaultBody.areolaSize);
							break;
						}
					});
					pos.x += (int)button2.GetComponent<RectTransform>().sizeDelta.x + 10;
					Button button3 = (minusButton = UIParts.Button(gameObject, "-", 30f, pos));
					button3.OnClickAsObservable().Subscribe(delegate
					{
						DeltaPlus(-0.05f);
					});
					pos.x += (int)button3.GetComponent<RectTransform>().sizeDelta.x + 5;
					Button button4 = (plusButton = UIParts.Button(gameObject, "+", 30f, pos));
					button4.OnClickAsObservable().Subscribe(delegate
					{
						DeltaPlus(0.05f);
					});
					pos.x += (int)button4.GetComponent<RectTransform>().sizeDelta.x + 10;
					pos.x += 145;
					Button button5 = (rangeResetButton = UIParts.Button(gameObject, "Reset", pos));
					button5.OnClickAsObservable().Subscribe(delegate
					{
						Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
						{
							(float, float) tuple = AdjustRangeValue(ss.Index, chaInfo, defaultBody.shapeValueBody);
							ss.rangeSlider.LowValue = Mathf.Max(tuple.Item1, ss.rangeSlider.MinValue);
							ss.rangeSlider.HighValue = Mathf.Min(tuple.Item2, ss.rangeSlider.MaxValue);
						});
						switch (Type)
						{
						case ShapeBodyType.BREAST:
							SetShapeSliderRangeValue("bustSoftness", defaultBody.bustSoftness);
							SetShapeSliderRangeValue("bustWeight", defaultBody.bustWeight);
							break;
						case ShapeBodyType.AREOLA:
							SetShapeSliderRangeValue("areolaSize", defaultBody.areolaSize);
							break;
						}
					});
					pos.x += (int)button5.GetComponent<RectTransform>().sizeDelta.x + 10;
					Button button6 = (rangeAdjustButton = UIParts.Button(gameObject, "Adjust", pos));
					button6.OnClickAsObservable().Subscribe(delegate
					{
						Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
						{
							ss.slider.value = Mathf.Clamp(ss.slider.value, ss.rangeSlider.LowValue, ss.rangeSlider.HighValue);
						});
						switch (Type)
						{
						case ShapeBodyType.BREAST:
							AdjustShapeSliderRangeValue("bustSoftness");
							AdjustShapeSliderRangeValue("bustWeight");
							break;
						case ShapeBodyType.AREOLA:
							AdjustShapeSliderRangeValue("areolaSize");
							break;
						}
					});
					pos.x += (int)button6.GetComponent<RectTransform>().sizeDelta.x + 10;
					(rangeRadomButton = UIParts.Button(gameObject, "Random", pos)).OnClickAsObservable().Subscribe(delegate
					{
						Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
						{
							ss.slider.value = UnityEngine.Random.Range(ss.rangeSlider.LowValue, ss.rangeSlider.HighValue);
						});
						switch (Type)
						{
						case ShapeBodyType.BREAST:
							RandomShapeSliderRangeValue("bustSoftness");
							RandomShapeSliderRangeValue("bustWeight");
							break;
						case ShapeBodyType.AREOLA:
							RandomShapeSliderRangeValue("areolaSize");
							break;
						}
					});
					void DeltaPlus(float delta)
					{
						Array.ForEach(shapeSliders, delegate(ShapeSlider ss)
						{
							ss.slider.value += delta;
						});
						switch (Type)
						{
						case ShapeBodyType.BREAST:
							SetShapeSliderValue("bustSoftness", currentBody.bustSoftness + delta);
							SetShapeSliderValue("bustWeight", currentBody.bustWeight + delta);
							break;
						case ShapeBodyType.AREOLA:
							SetShapeSliderValue("areolaSize", currentBody.areolaSize + delta);
							break;
						}
					}
				}

				private int SliderAdditionalField(ChaFileDefine.BodyShapeIdx index, Vector2Int pos, ShapeBody heightShapeBody)
				{
					if (index != ChaFileDefine.BodyShapeIdx.Height && ChaFileDefine.BodyShapeIdx.BustSize != index)
					{
						return 0;
					}
					GameObject gameObject = UICreator.CreateUIObject($"Brank_{index}", parentObj);
					RectTransform component = gameObject.GetComponent<RectTransform>();
					component.sizeDelta = new Vector2(itemSize.x, UIParts.lineHeight);
					UICreator.LeftTopPosition(component, pos);
					ShapeSlider shapeSlider = GetShapeSlider(index);
					Slider slider = shapeSlider.slider;
					RectTransform component2 = slider.GetComponent<RectTransform>();
					pos = Vector2Int.right * (int)(component2.localPosition.x + component2.sizeDelta.x / 2f + 3f);
					InputField field = UICreator.CreateInputField(gameObject);
					RectTransform component3 = field.GetComponent<RectTransform>();
					component3.sizeDelta += Vector2.left * (component3.sizeDelta.x - 60f);
					UICreator.LeftTopPosition(component3, pos);
					shapeSlider.additionalField = field;
					field.contentType = InputField.ContentType.DecimalNumber;
					switch (index)
					{
					case ChaFileDefine.BodyShapeIdx.Height:
						field.text = ChaUtl.Height(slider.value).ToString("0.0");
						field.OnEndEditAsObservable().Subscribe(delegate(string value)
						{
							if (float.TryParse(value, out var result))
							{
								result = ChaUtl.HeightSlider(result);
								result = Mathf.Clamp(result, slider.minValue, slider.maxValue);
								if (slider.value != result)
								{
									slider.value = result;
									string text = ChaUtl.Height(slider.value).ToString("0.0");
									if (field.text != text)
									{
										field.text = text;
									}
								}
							}
							else
							{
								field.text = ChaUtl.Height(slider.value).ToString("0.0");
							}
						});
						slider.OnValueChangedAsObservable().Subscribe(delegate
						{
							field.text = ChaUtl.Height(slider.value).ToString("0.0");
						});
						if (chaInfo != null)
						{
							pos.x += (int)component3.sizeDelta.x + 5;
							UIParts.Heading(gameObject, pos, chaInfo.InfoString ?? "").color = Color.blue;
						}
						break;
					case ChaFileDefine.BodyShapeIdx.BustSize:
					{
						field.text = ChaUtl.BustSizeBySlider(chaCtrl).ToString("0.0");
						Dropdown dropdown = (shapeSlider.additionalDropdown = BustSizeDropdown(gameObject, pos + Vector2Int.left * 190, chaCtrl));
						if (heightShapeBody != null)
						{
							ShapeSlider shapeSlider2 = heightShapeBody.GetShapeSlider(ChaFileDefine.BodyShapeIdx.Height);
							if (shapeSlider2 != null)
							{
								SetBustSizeControlEvent(slider, field, dropdown, chaCtrl, shapeSlider2.slider);
							}
						}
						parentObj.OnEnableAsObservable().Merge(Inst.OnSelectChaInfoAsObservable.Select((ChaUtl.ChaInfoJson _) => Unit.Default)).Subscribe(delegate
						{
							slider.value = chaCtrl.GetShapeBodyValue(4);
						});
						break;
					}
					}
					return UIParts.lineHeight;
				}

				private int BustAdditionalSlider(ChaFileDefine.BodyShapeIdx index, Vector2Int pos)
				{
					switch (index)
					{
					case ChaFileDefine.BodyShapeIdx.BustForm:
					{
						string name2 = "bustSoftness";
						float bustSoftness = currentBody.bustSoftness;
						float bustSoftness2 = defaultBody.bustSoftness;
						(Slider, RangeSlider) tuple2 = UIParts.AddSliderAndRangeSlider(name2, parentObj, pos, bustSoftness, "胸の柔らかさ", delegate(float val)
						{
							currentBody.bustSoftness = val;
							chaCtrl.UpdateBustSoftness();
						}, bustSoftness2 - RangeDifference.MinValue, bustSoftness2 + RangeDifference.MaxValue);
						shapeSliders = shapeSliders.Concat(new ShapeSlider[1]
						{
							new ShapeSlider(name2, tuple2.Item1, tuple2.Item2)
						}).ToArray();
						pos.y += UIParts.lineHeight;
						string name3 = "bustWeight";
						float bustWeight = currentBody.bustWeight;
						float bustWeight2 = defaultBody.bustWeight;
						(Slider, RangeSlider) tuple3 = UIParts.AddSliderAndRangeSlider(name3, parentObj, pos, bustWeight, "胸の重さ", delegate(float val)
						{
							currentBody.bustWeight = val;
							chaCtrl.UpdateBustGravity();
						}, bustWeight2 - RangeDifference.MinValue, bustWeight2 + RangeDifference.MaxValue);
						shapeSliders = shapeSliders.Concat(new ShapeSlider[1]
						{
							new ShapeSlider(name3, tuple3.Item1, tuple3.Item2)
						}).ToArray();
						return UIParts.lineHeight * 2;
					}
					case ChaFileDefine.BodyShapeIdx.NipStand:
					{
						string name = "areolaSize";
						float areolaSize = currentBody.areolaSize;
						float areolaSize2 = defaultBody.areolaSize;
						(Slider, RangeSlider) tuple = UIParts.AddSliderAndRangeSlider(name, parentObj, pos, areolaSize, "乳輪の大きさ", delegate(float val)
						{
							currentBody.areolaSize = val;
							chaCtrl.ChangeSettingAreolaSize();
						}, areolaSize2 - RangeDifference.MinValue, areolaSize2 + RangeDifference.MaxValue);
						shapeSliders = shapeSliders.Concat(new ShapeSlider[1]
						{
							new ShapeSlider(name, tuple.Item1, tuple.Item2)
						}).ToArray();
						return UIParts.lineHeight;
					}
					default:
						return 0;
					}
				}

				public ShapeSlider GetShapeSlider(ChaFileDefine.BodyShapeIdx index)
				{
					int num = Array.FindIndex(shapeSliders, (ShapeSlider s) => s.Index == index && s.Name == string.Empty);
					if (-1 < num)
					{
						return shapeSliders[num];
					}
					return null;
				}

				public ShapeSlider GetShapeSlider(string name)
				{
					if (string.IsNullOrWhiteSpace(name))
					{
						return null;
					}
					int num = Array.FindIndex(shapeSliders, (ShapeSlider s) => s.Name == name);
					if (-1 < num)
					{
						return shapeSliders[num];
					}
					return null;
				}

				public void SetShapeSliderValue(ChaFileDefine.BodyShapeIdx index, float value)
				{
					ShapeSlider shapeSlider = GetShapeSlider(index);
					if (shapeSlider != null)
					{
						shapeSlider.slider.value = value;
					}
				}

				public void SetShapeSliderValue(string name, float value)
				{
					ShapeSlider shapeSlider = GetShapeSlider(name);
					if (shapeSlider != null)
					{
						shapeSlider.slider.value = value;
					}
				}

				public void SetShapeSliderRangeValue(string name, float value)
				{
					ShapeSlider shapeSlider = GetShapeSlider(name);
					if (shapeSlider != null)
					{
						shapeSlider.rangeSlider.LowValue = Mathf.Max(value - RangeDifference.MinValue, shapeSlider.rangeSlider.MinValue);
						shapeSlider.rangeSlider.HighValue = Mathf.Min(value + RangeDifference.MaxValue, shapeSlider.rangeSlider.MaxValue);
					}
				}

				public void AdjustShapeSliderRangeValue(string name)
				{
					ShapeSlider shapeSlider = GetShapeSlider(name);
					if (shapeSlider != null)
					{
						shapeSlider.slider.value = Mathf.Clamp(shapeSlider.slider.value, shapeSlider.rangeSlider.MinValue, shapeSlider.rangeSlider.MaxValue);
					}
				}

				public void RandomShapeSliderRangeValue(string name)
				{
					ShapeSlider shapeSlider = GetShapeSlider(name);
					if (shapeSlider != null)
					{
						shapeSlider.slider.value = UnityEngine.Random.Range(shapeSlider.rangeSlider.LowValue, shapeSlider.rangeSlider.HighValue);
					}
				}

				public static ChaFileDefine.BodyShapeIdx[] Indexes(ShapeBodyType type)
				{
					int[] item = Array.Find(new (ShapeBodyType type, int[] indexes)[8]
					{
						(ShapeBodyType.HEIGHT, arrHeight),
						(ShapeBodyType.BREAST, arrBreast),
						(ShapeBodyType.AREOLA, arrAreola),
						(ShapeBodyType.NECK, arrNeck),
						(ShapeBodyType.TORSO, arrTorso),
						(ShapeBodyType.WAIST, arrWaist),
						(ShapeBodyType.ARM, arrArm),
						(ShapeBodyType.LEG, arrLeg)
					}, ((ShapeBodyType type, int[] indexes) ti) => ti.type == type).indexes;
					if (item == null)
					{
						return new ChaFileDefine.BodyShapeIdx[0];
					}
					return item.Select((int index) => (ChaFileDefine.BodyShapeIdx)Enum.ToObject(typeof(ChaFileDefine.BodyShapeIdx), index)).ToArray();
				}
			}

			private GameObject parentObj;

			private ShapeBody[] shapeBodies;

			private ChaControl chaCtrl;

			private ChaUtl.ChaInfoJson chaInfo;

			public ShapeBodyControl(GameObject parentObj, ChaControl chaCtrl, ChaUtl.ChaInfoJson chaInfo)
			{
				this.parentObj = parentObj;
				this.chaCtrl = chaCtrl;
				this.chaInfo = chaInfo;
				shapeBodies = new ShapeBody[0];
			}

			public int CreateSliderAll(Vector2Int pos)
			{
				BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "CreateSliderAll").DoNoting();
				foreach (ShapeBody.ShapeBodyType item in Utl.EnumToList<ShapeBody.ShapeBodyType>())
				{
					ShapeBody shapeBody = new ShapeBody(item, parentObj, chaCtrl, chaInfo);
					if (ShapeBody.ShapeBodyType.BREAST == item)
					{
						pos.y += shapeBody.CreateSlider(pos, GetShapeBody(ShapeBody.ShapeBodyType.HEIGHT));
					}
					else
					{
						pos.y += shapeBody.CreateSlider(pos);
					}
					shapeBodies = shapeBodies.Concat(new ShapeBody[1] { shapeBody }).ToArray();
					if (ShapeBody.ShapeBodyType.LEG != item)
					{
						pos.y += CreateBlankLine(parentObj, pos);
					}
				}
				benchmarkTimer.Display();
				return pos.y;
			}

			public void Refresh()
			{
				Array.ForEach(shapeBodies, delegate(ShapeBody sb)
				{
					sb.Refresh();
				});
			}

			public ShapeBody GetShapeBody(ShapeBody.ShapeBodyType type)
			{
				int num = Array.FindIndex(shapeBodies, (ShapeBody sb) => sb.Type == type);
				if (0 > num)
				{
					return null;
				}
				return shapeBodies[num];
			}

			private static int CreateBlankLine(GameObject parentObj, Vector2Int pos)
			{
				int num = 10;
				GameObject gameObject = UICreator.CreateUIObject("Brank", parentObj);
				RectTransform component = gameObject.GetComponent<RectTransform>();
				component.sizeDelta = new Vector2(UIParts.itemSizeSR.x, num);
				UICreator.LeftTopPosition(component, pos.x, pos.y);
				UIParts.Line(gameObject, new Vector2Int(10, 1), (int)component.sizeDelta.x - 20);
				return num;
			}

			public void InvokeButton(ShapeBody.ButtonType type)
			{
				Array.ForEach(shapeBodies, delegate(ShapeBody sb)
				{
					sb.InvokeButton(type);
				});
			}
		}

		public class CategoryScrollControl
		{
			private class Item
			{
				public GameObject itemObj;

				public Outline outline;

				public int id;

				public RawImage star;

				private ListInfoBase info;

				public string GetKey => ChaUtl.GetListInfoKey(info) ?? "";

				public Item(GameObject itemObj, Outline outline, int id, RawImage star, ListInfoBase info)
				{
					this.itemObj = itemObj;
					this.outline = outline;
					this.id = id;
					this.star = star;
					this.info = info;
				}
			}

			private ChaListDefine.CategoryNo categoryNo;

			private Item[] items = new Item[0];

			private Dictionary<int, ListInfoBase> categoryInfo;

			private ScrollRect scroll;

			public RectTransform scrollRT;

			private Action<int> clickAction;

			private int initialId;

			private int currentId;

			private int defaultId;

			private Stars.Star star;

			private static readonly Color starColorOn = Color.yellow;

			private static readonly Color starColorOff = new Color(Color.white.r, Color.white.g, Color.white.b, 0.7f);

			private static readonly string prefabItemName = "CategoryScrollItem";

			public Button ResetButton { get; private set; }

			public Button DefaultButton { get; private set; }

			public Button RandomButton { get; private set; }

			public Button starButton { get; private set; }

			private static GameObject PrefabItemObj => GVar.PrefabRoot.transform.FindLoop(prefabItemName);

			public CategoryScrollControl(ChaListDefine.CategoryNo categoryNo, int initialId, int defaultId, Stars stars, Action<int> clickAction)
			{
				this.categoryNo = categoryNo;
				this.initialId = initialId;
				currentId = initialId;
				this.defaultId = defaultId;
				this.clickAction = clickAction;
				star = stars.GetOrCreateStar($"category_{categoryNo}");
			}

			public void Create(GameObject parentObj, Vector2Int pos)
			{
				Vector2Int itemSize = Vector2Int.one * 90;
				scroll = UICreator.CreateScrollView(parentObj, "Scroll Horizontal", UICreator.LayoutGroupType.Horizontal);
				scroll.vertical = false;
				scrollRT = scroll.GetComponent<RectTransform>();
				scrollRT.sizeDelta = new Vector2(itemSize.x * 7 + 2, itemSize.y + 17 + 2);
				UICreator.LeftTopPosition(scrollRT, pos);
				HorizontalLayoutGroup component = scroll.content.GetComponent<HorizontalLayoutGroup>();
				component.childControlHeight = true;
				component.padding = new RectOffset(1, 1, 1, 1);
				ContentSizeFitter contentSizeFitter = scroll.content.gameObject.GetComponent<ContentSizeFitter>();
				if (null == contentSizeFitter)
				{
					contentSizeFitter = scroll.content.gameObject.AddComponent<ContentSizeFitter>();
				}
				contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
				contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
				categoryInfo = Character.chaListCtrl.GetCategoryInfo(categoryNo);
				star.UpdateIds(categoryInfo.Values.ToArray());
				Array.ForEach(categoryInfo.Values.ToArray(), delegate(ListInfoBase info)
				{
					items = items.Concat(new Item[1] { AddItem(info, scroll.content.gameObject, itemSize, Click, StarClick, UICreator.LayoutGroupType.Horizontal) }).ToArray();
				});
				Array.ForEach(items, delegate(Item item)
				{
					item.star.color = (star.Contains(item.id) ? starColorOn : starColorOff);
				});
				Observable.NextFrame().Subscribe(delegate
				{
					SelectAndScrollItem(initialId);
				});
				bool privateUse = ConfigManager.Config.privateUse;
				Toggle toggle = UIParts.Checkbox(parentObj, "Checkbox_StarOnly", "★", pos + Vector2Int.right * (int)(scrollRT.rect.width + 5f), privateUse);
				(privateUse ? toggle.OnValueChangedAsObservable() : toggle.OnValueChangedAsObservable().Skip(1)).Subscribe(delegate(bool isOn)
				{
					StarOnly(isOn);
				});
				Text componentInChildren = toggle.GetComponentInChildren<Text>();
				componentInChildren.color = Color.yellow;
				componentInChildren.fontSize += 6;
				Vector2 sizeDelta = componentInChildren.rectTransform.sizeDelta;
				componentInChildren.rectTransform.sizeDelta += new Vector2(componentInChildren.preferredWidth, componentInChildren.preferredHeight) - sizeDelta;
				componentInChildren.rectTransform.localPosition += new Vector3((componentInChildren.preferredWidth - sizeDelta.x) / 2f, 0f - (componentInChildren.preferredHeight - sizeDelta.y) / 2f);
				componentInChildren.rectTransform.localPosition += Vector3.up * 4f;
				componentInChildren.gameObject.AddComponent<Outline>();
				pos.y += (int)scrollRT.sizeDelta.y + 10;
				Button button = (ResetButton = UIParts.Button(parentObj, "Reset", pos));
				button.OnClickAsObservable().Subscribe(delegate
				{
					Click(initialId);
				});
				pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 10;
				Button button3 = (DefaultButton = UIParts.Button(parentObj, "Default", pos));
				button3.OnClickAsObservable().Subscribe(delegate
				{
					Click(defaultId);
				});
				pos.x += (int)button3.GetComponent<RectTransform>().sizeDelta.x + 10;
				Button button5 = (RandomButton = UIParts.Button(parentObj, "Random", pos));
				button5.OnClickAsObservable().Subscribe(delegate
				{
					if (1 < items.Length)
					{
						int id;
						do
						{
							id = items[UnityEngine.Random.Range(0, items.Length)].id;
						}
						while (id == currentId);
						Click(id);
					}
				});
				pos.x += (int)button5.GetComponent<RectTransform>().sizeDelta.x + 5;
				Button button7 = (starButton = UIParts.Button(parentObj, "Star", 60f, pos));
				button7.OnClickAsObservable().Subscribe(delegate
				{
					if (1 < items.Length)
					{
						int[] array = (from item in items
							select item.id into id
							where star.Contains(id)
							select id).ToArray();
						if (1 < array.Length)
						{
							int num = Array.IndexOf(array, currentId);
							if (0 > num)
							{
								Click(array[0]);
							}
							else
							{
								num++;
								if (array.Length <= num)
								{
									Click(array[0]);
								}
								else
								{
									Click(array[num]);
								}
							}
						}
						else if (1 == array.Length)
						{
							Click(array[0]);
						}
					}
				});
			}

			private static GameObject PrefabItem(Vector2Int size, UICreator.LayoutGroupType type)
			{
				GameObject prefabItemObj = PrefabItemObj;
				if (null != prefabItemObj)
				{
					return prefabItemObj;
				}
				Image image = UICreator.CreatePanel(GVar.PrefabRoot);
				image.rectTransform.sizeDelta = size;
				image.gameObject.name = prefabItemName;
				image.gameObject.AddComponent<UIUtl.PointerClickComponent>();
				Outline outline = image.gameObject.AddComponent<Outline>();
				outline.effectColor = Color.red;
				outline.enabled = false;
				LayoutElement layoutElement = image.gameObject.GetComponent<LayoutElement>();
				if (null == layoutElement)
				{
					layoutElement = image.gameObject.AddComponent<LayoutElement>();
				}
				layoutElement.preferredWidth = size.x;
				layoutElement.preferredHeight = size.y;
				int num = ((UICreator.LayoutGroupType.Vertical == type) ? size.y : size.x);
				Image image2 = UICreator.CreateImage(image.gameObject);
				image2.rectTransform.sizeDelta = new Vector2(num - 10, num - 10);
				image2.rectTransform.localPosition = Vector2.left * ((image.rectTransform.sizeDelta.x - image2.rectTransform.sizeDelta.x) / 2f - 5f);
				image2.raycastTarget = false;
				Text text = UICreator.CreateText(image2.gameObject);
				text.gameObject.AddComponent<Outline>().effectColor = Color.white;
				text.raycastTarget = false;
				text.alignment = TextAnchor.UpperLeft;
				text.rectTransform.localPosition = new Vector2(Vector2.right.x * (text.rectTransform.sizeDelta.x / 2f - image2.rectTransform.sizeDelta.x / 2f + 8f), Vector2.down.y * (image2.rectTransform.sizeDelta.y / 2f) + 6f);
				StarImage(image2.gameObject);
				return image.gameObject;
			}

			private static Item AddItem(ListInfoBase info, GameObject parentObj, Vector2Int size, Action<int> clickAction, Action<int> starClickAction, UICreator.LayoutGroupType type = UICreator.LayoutGroupType.Vertical)
			{
				GameObject objClone = UIUtl.CopyAndSetParent(PrefabItem(size, type), parentObj, worldPositionStays: false);
				objClone.GetComponent<UIUtl.PointerClickComponent>().OnPointerClickAsObservable.Subscribe(delegate
				{
					clickAction(info.Id);
				});
				Image image = (from ig in objClone.GetComponentsInChildren<Image>()
					where ig.gameObject != objClone
					select ig).First();
				string info2 = info.GetInfo(ChaListDefine.KeyType.ThumbAB);
				string info3 = info.GetInfo(ChaListDefine.KeyType.ThumbTex);
				Texture2D texture2D = CommonLib.LoadAsset<Texture2D>(info2, info3);
				if ((bool)texture2D)
				{
					image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				}
				image.GetComponentInChildren<Text>().text = info.Name;
				image.GetComponentInChildren<UIUtl.PointerClickComponent>().OnPointerClickAsObservable.Subscribe(delegate
				{
					starClickAction(info.Id);
				});
				RawImage componentInChildren = image.GetComponentInChildren<RawImage>();
				UICreator.RightTopPosition(componentInChildren.rectTransform, 5, 5);
				return new Item(objClone, objClone.GetComponent<Outline>(), info.Id, componentInChildren, info);
			}

			private static Item AddItem_bk(ListInfoBase info, GameObject parentObj, Vector2Int size, Action<int> clickAction, Action<int> starClickAction, UICreator.LayoutGroupType type = UICreator.LayoutGroupType.Vertical)
			{
				Image image = UICreator.CreatePanel(parentObj);
				image.rectTransform.sizeDelta = size;
				image.gameObject.AddComponent<UIUtl.PointerClickComponent>().OnPointerClickAsObservable.Subscribe(delegate
				{
					clickAction(info.Id);
				});
				Outline outline = image.gameObject.AddComponent<Outline>();
				outline.effectColor = Color.red;
				outline.enabled = false;
				LayoutElement layoutElement = image.gameObject.GetComponent<LayoutElement>();
				if (null == layoutElement)
				{
					layoutElement = image.gameObject.AddComponent<LayoutElement>();
				}
				layoutElement.preferredWidth = size.x;
				layoutElement.preferredHeight = size.y;
				int num = ((UICreator.LayoutGroupType.Vertical == type) ? size.y : size.x);
				Image image2 = UICreator.CreateImage(image.gameObject);
				image2.rectTransform.sizeDelta = new Vector2(num - 10, num - 10);
				string info2 = info.GetInfo(ChaListDefine.KeyType.ThumbAB);
				string info3 = info.GetInfo(ChaListDefine.KeyType.ThumbTex);
				Texture2D texture2D = CommonLib.LoadAsset<Texture2D>(info2, info3);
				if ((bool)texture2D)
				{
					image2.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
				}
				image2.rectTransform.localPosition = Vector2.left * ((image.rectTransform.sizeDelta.x - image2.rectTransform.sizeDelta.x) / 2f - 5f);
				image2.raycastTarget = false;
				Text text = UICreator.CreateText(image2.gameObject);
				text.text = info.Name;
				text.gameObject.AddComponent<Outline>().effectColor = Color.white;
				text.raycastTarget = false;
				text.alignment = TextAnchor.UpperLeft;
				text.rectTransform.localPosition = new Vector2(Vector2.right.x * (text.rectTransform.sizeDelta.x / 2f - image2.rectTransform.sizeDelta.x / 2f + 8f), Vector2.down.y * (image2.rectTransform.sizeDelta.y / 2f) + 6f);
				RawImage rawImage = StarImage(image2.gameObject, delegate
				{
					starClickAction(info.Id);
				});
				return new Item(image.gameObject, outline, info.Id, rawImage, info);
			}

			private static RawImage StarImage(GameObject parentObj, Action clickAction = null)
			{
				RawImage rawImage = UICreator.CreateRawImage(parentObj, "Star");
				rawImage.rectTransform.sizeDelta = new Vector2(18f, 18f);
				Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.sizeDelta.x, (int)rawImage.rectTransform.sizeDelta.y);
				texture2D.LoadImage(Convert.FromBase64String(Icons.base64texStar));
				rawImage.texture = texture2D;
				rawImage.color = starColorOff;
				UICreator.RightTopPosition(rawImage.rectTransform, 5, 5);
				UIUtl.PointerClickComponent pointerClickComponent = rawImage.gameObject.AddComponent<UIUtl.PointerClickComponent>();
				if (clickAction != null)
				{
					pointerClickComponent.OnPointerClickAsObservable.Subscribe(delegate
					{
						clickAction();
					});
				}
				return rawImage;
			}

			public void StarOnly(bool starOnly)
			{
				Array.ForEach(items.Where((Item item) => !star.Contains(item.id)).ToArray(), delegate(Item item)
				{
					item.itemObj.SetActiveIfDifferent(!starOnly);
				});
			}

			public void Click(int id)
			{
				clickAction?.Invoke(id);
				SelectAndScrollItem(id);
				currentId = id;
			}

			private void StarClick(int id)
			{
				int num = Array.FindIndex(items, (Item item) => item.id == id);
				if (-1 < num)
				{
					items[num].star.color = (star.Toggle(id, items[num].GetKey) ? starColorOn : starColorOff);
				}
			}

			private void SelectAndScrollItem(int id)
			{
				Array.ForEach(items.Where((Item item) => item.outline.enabled = true).ToArray(), delegate(Item item)
				{
					item.outline.enabled = false;
				});
				int num = Array.IndexOf((from v in categoryInfo.Values.ToArray()
					select v.Id).ToArray(), id);
				if (-1 < num)
				{
					scroll.ScrollToCentering(items[num].itemObj, UICreator.LayoutGroupType.Horizontal);
					items[num].outline.enabled = true;
				}
			}
		}

		private static readonly RangeFloat RangeDifference = new RangeFloat(0.15f, 0.15f);

		private ChaControl chaCtrl;

		private string charaFileName;

		private ChaUtl.ChaInfoJson chaInfo;

		private GirlInfo girlInfo;

		private Stars stars;

		private GameObject topObj;

		private Subject<ChaUtl.ChaInfoJson> m_SelectChaInfo_Subject;

		private static readonly Vector2Int initialOffset = new Vector2Int(0, 0);

		private static Rect panelRect = new Rect(0f, 0f, 790f, 820f);

		private TCameraManager.Settings tcmSettings;

		private List<ChaBody.AccessoryState> accessoryStateList;

		private Subject<Unit> m_ActiveComplete_Subject;

		private static SemaphoreSlim semaphoreOnToggle = new SemaphoreSlim(1, 1);

		private ChaBody.OptionParam optionParam;

		private Button saveButton;

		private int currentShaderType = -1;

		public static SimpleAdjustBodyPanel Inst { get; private set; } = null;

		public RectTransform TopPanelRT { get; private set; }

		public IObservable<ChaUtl.ChaInfoJson> OnSelectChaInfoAsObservable => m_SelectChaInfo_Subject.TakeUntilDestroy(base.gameObject);

		public IObservable<Unit> OnActiveCompleteAsObservable => m_ActiveComplete_Subject;

		private Vector2Int LeftTopPosition
		{
			get
			{
				Vector2 v = TopPanelRT.position;
				v.y = GVar.RootCanvas.pixelRect.height - v.y;
				v /= GVar.RootCanvas.scaleFactor;
				v -= panelRect.size / 2f;
				v -= (Vector2)initialOffset;
				return Vector2Int.CeilToInt(v);
			}
		}

		public SimpleAdjustBodyPanel()
		{
			Inst = this;
			m_SelectChaInfo_Subject = new Subject<ChaUtl.ChaInfoJson>();
			TCameraManager.Inst?.OnDestroyAsObservable().Subscribe(delegate
			{
				Toggle(add: false).Forget();
			}).AddTo(this);
		}

		public SimpleAdjustBodyPanel Initialize(GirlInfo girlInfo, Vector2Int pos, TextAnchor pivot)
		{
			this.girlInfo = girlInfo;
			charaFileName = girlInfo.charaFileName;
			chaCtrl = girlInfo.chaCtrl;
			switch (CamUtl.GetHorizontalAlignment(pivot))
			{
			case CamUtl.HorizontalAlignment.Left:
				pos += Vector2Int.right * initialOffset.x;
				break;
			case CamUtl.HorizontalAlignment.Right:
				pos += Vector2Int.left * ((int)panelRect.width + initialOffset.x);
				break;
			}
			switch (CamUtl.GetVerticalAlignment(pivot))
			{
			case CamUtl.VerticalAlignment.Upper:
				pos += Vector2Int.up * initialOffset.y;
				break;
			case CamUtl.VerticalAlignment.Lower:
				pos += Vector2Int.down * ((int)panelRect.height - initialOffset.y);
				break;
			}
			panelRect.position = pos;
			return this;
		}

		private void Start()
		{
			stars = new Stars();
			tcmSettings = TCameraManager.Settings.Load();
			accessoryStateList = new List<ChaBody.AccessoryState>();
			topObj = Utl.NewGameObject(GetType().Name, base.transform, worldPositionStays: false);
			m_ActiveComplete_Subject = new Subject<Unit>();
			CanvasGroup canvasGroup = topObj.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			OnActiveCompleteAsObservable.Take(1).Subscribe(delegate
			{
				UIUtl.CanvasGroupFadeIn(canvasGroup).Forget();
			}).AddTo(this);
			GameObject gameObject = UICreator.CreatePanel(topObj).gameObject;
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.sizeDelta = panelRect.size;
			UICreator.LeftTopPosition(component, Vector2Int.CeilToInt(panelRect.position));
			gameObject.AddComponent<UI_NoControlCamera>();
			gameObject.AddComponent<UIParts.DragPanel>();
			TopPanelRT = component;
			UIParts.CloseBox(gameObject).OnClickAsObservable().Subscribe(delegate
			{
				Toggle(add: false).Forget();
			})
				.AddTo(this);
			chaInfo = LoadChaInfo(charaFileName);
			if (chaInfo == null && ConfigManager.Config.privateUse)
			{
				chaInfo = LoadChaInfo("Ideal_Average_");
			}
			ToggleGroup toggleGroup = TogglePanels(gameObject, new Vector2Int(10, 10));
			Vector2Int vector2Int = UIParts.leftTop - Vector2Int.down * 6;
			Toggle toggle = UIParts.Checkbox(gameObject, "Checkbox_AutoSave", "Auto Save", vector2Int, tcmSettings.autoSaveAdjustBody);
			RectTransform component2 = toggle.GetComponent<RectTransform>();
			vector2Int.x = (int)(component.rect.width - component2.rect.width - 30f);
			UICreator.LeftTopPosition(component2, vector2Int);
			toggle.OnValueChangedAsObservable().Skip(1).Subscribe(delegate(bool on)
			{
				tcmSettings.autoSaveAdjustBody = on;
				tcmSettings.Save();
			});
			(from _ in this.OnKeyDownAsObservable(KeyCode.Escape)
				select KeyCode.Escape).Do(delegate(KeyCode key)
			{
				UIUtl.DisableShortcutKeyInCurrentFrame(key);
			}).Subscribe(delegate
			{
				Toggle(add: false).Forget();
			}).AddTo(this);
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.Tab)
					select KeyCode.Tab).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftShift)
				select _).Subscribe(delegate
			{
				List<Toggle> value = Traverse.Create(toggleGroup).Field("m_Toggles").GetValue<List<Toggle>>();
				int num = value.FindIndex((Toggle toggle2) => toggle2.isOn) + 1;
				num = ((value.Count > num) ? num : 0);
				value[num].isOn = true;
			}).AddTo(this);
			KeyCode[] keyCodes = new KeyCode[5]
			{
				KeyCode.Alpha1,
				KeyCode.Alpha2,
				KeyCode.Alpha3,
				KeyCode.Alpha4,
				KeyCode.Alpha5
			};
			(from _ in keyCodes.Select((KeyCode key) => from _ in this.OnKeyDownAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftShift)
				select _).Subscribe(delegate(KeyCode key)
			{
				int num = Array.FindIndex(keyCodes, (KeyCode keyCode) => keyCode == key);
				List<Toggle> value = Traverse.Create(toggleGroup).Field("m_Toggles").GetValue<List<Toggle>>();
				if (-1 < num && value.Count > num)
				{
					value[num].isOn = true;
				}
			}).AddTo(this);
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.S)
					select KeyCode.S).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where null != saveButton && saveButton.interactable
				select _).Subscribe(delegate
			{
				saveButton.onClick.Invoke();
			}).AddTo(this);
		}

		private void OnDestroy()
		{
			if (tcmSettings.autoSaveAdjustBody && null != saveButton && saveButton.interactable)
			{
				saveButton?.onClick.Invoke();
			}
			SelectChaInfo.Toggle(open: false);
			stars?.Save();
			UniTask.Void(async delegate
			{
				await UIUtl.CanvasGroupFadeOut(topObj?.GetComponent<CanvasGroup>());
				UnityEngine.Object.Destroy(topObj);
				Inst = null;
			});
		}

		private static async void SwitchHeroine(ChaControl chaCtrl)
		{
			if (!(null == GVar.HFlag) && !(null == chaCtrl) && 1 < Singleton<SharedData>.Instance.GirlInfos.Length)
			{
				int index = ((Singleton<SharedData>.Instance.GirlInfos[0].chaCtrl == chaCtrl) ? 1 : 0);
				Vector2Int pos = await Toggle(add: false);
				Observable.NextFrame().Subscribe(delegate
				{
					Toggle(add: true, pos, TextAnchor.UpperLeft, index).Forget();
				});
			}
		}

		public static async UniTask<Vector2Int> Toggle(bool add = true, Vector2Int? pos = null, TextAnchor pivot = TextAnchor.UpperLeft, int index = 0)
		{
			GameObject parentObj = GVar.RootCanvas.gameObject;
			await semaphoreOnToggle.WaitAsync();
			try
			{
				SimpleAdjustBodyPanel componentInChildren = parentObj.GetComponentInChildren<SimpleAdjustBodyPanel>();
				if (ConfigManager.Config.privateUse && null != componentInChildren)
				{
					TCameraManager.Inst?.ChangeClothesState();
				}
				if (null != componentInChildren)
				{
					Vector2Int leftTopPosition = componentInChildren.LeftTopPosition;
					UnityEngine.Object.Destroy(componentInChildren.gameObject);
					if (!Def.Debug)
					{
						TCameraManager.MoveCameraAdjustPosition(adjust: false);
					}
					return leftTopPosition;
				}
				if (add)
				{
					if (Singleton<SharedData>.Instance.GirlInfos == null || index >= Singleton<SharedData>.Instance.GirlInfos.Length)
					{
						return Vector2Int.zero;
					}
					if (!pos.HasValue)
					{
						pos = Vector2Int.CeilToInt(Event.current.mousePosition / GVar.RootCanvas.scaleFactor);
					}
					SimpleAdjustBodyPanel panelCom = Utl.NewGameObject("SimpleAdjustBodyPanel", parentObj.transform, worldPositionStays: false).AddComponent<SimpleAdjustBodyPanel>().Initialize(Singleton<SharedData>.Instance.GirlInfos[index], pos.Value, pivot);
					if (!Def.Debug)
					{
						TCameraManager.MoveCameraAdjustPosition(adjust: true, cloth: false);
					}
					await UniTask.DelayFrame(5);
					return panelCom.LeftTopPosition;
				}
			}
			finally
			{
				semaphoreOnToggle.Release();
			}
			return Vector2Int.zero;
		}

		private ToggleGroup TogglePanels(GameObject panelObj, Vector2Int pos)
		{
			GameObject toggleGroupObj = UICreator.CreateUIObject("Toggle Group", panelObj);
			UICreator.LeftTopPosition(toggleGroupObj.GetComponent<RectTransform>(), pos);
			ToggleGroup toggleGroup = toggleGroupObj.AddComponent<ToggleGroup>();
			(string name, float width, Func<GameObject, Vector2Int, GameObject> func)[] panels = new(string, float, Func<GameObject, Vector2Int, GameObject>)[5]
			{
				("Bust & Underhair", 140f, BustAndUnderhairPanel),
				("Body", 80f, BodyCategoryPanel),
				("All Shape", 80f, BodyAllShapePanel),
				("Face", 80f, FacePanel),
				("Settings", 80f, SettingsPanel)
			};
			if (ConfigManager.Config.privateUse)
			{
				panels = panels.Concat<(string, float, Func<GameObject, Vector2Int, GameObject>)>(new(string, float, Func<GameObject, Vector2Int, GameObject>)[1] { ("Test", 80f, TestPanel) }).ToArray();
			}
			pos = Vector2Int.zero;
			Vector2Int panelLeftTop = new Vector2Int(10, 40);
			Toggle[] toggles = new Toggle[0];
			Array.ForEach(panels, delegate((string name, float width, Func<GameObject, Vector2Int, GameObject> func) panel)
			{
				Toggle toggle = UICreator.CreateToggleButton(toggleGroupObj, panel.width, panel.name ?? "");
				toggles = toggles.Concat(new Toggle[1] { toggle }).ToArray();
				UICreator.LeftTopPosition(toggle.GetComponent<RectTransform>(), pos);
				toggle.group = toggleGroup;
				pos += Vector2Int.right * (int)(toggle.GetComponent<RectTransform>().sizeDelta.x + 5f);
				GameObject insidePanelObj = null;
				if (panel.func != null)
				{
					UniTask.Void(async delegate
					{
						int num = Array.IndexOf(panels, panel);
						if (0 < num)
						{
							await UniTask.DelayFrame(num);
						}
						insidePanelObj = panel.func(panelObj, panelLeftTop);
						GameObject obj = insidePanelObj;
						(string, float, Func<GameObject, Vector2Int, GameObject>) tuple = (Def.Debug ? panels.Last() : panels.First());
						(string, float, Func<GameObject, Vector2Int, GameObject>) tuple2 = panel;
						obj.SetActive(tuple.Item1 == tuple2.Item1 && tuple.Item2 == tuple2.Item2 && tuple.Item3 == tuple2.Item3);
						foreach (Text item in from bt in insidePanelObj.GetComponentsInChildren<Button>()
							select bt.GetComponentInChildren<Text>() into tx
							where null != tx
							where "Adjust" == tx.text
							select tx)
						{
							item.color = Color.blue;
						}
						tuple2 = panels.Last();
						tuple = panel;
						if (tuple2.Item1 == tuple.Item1 && tuple2.Item2 == tuple.Item2 && tuple2.Item3 == tuple.Item3)
						{
							m_ActiveComplete_Subject.OnNext(Unit.Default);
						}
					});
				}
				Text label = toggle.GetComponentInChildren<Text>();
				toggle.OnValueChangedAsObservable().Subscribe(delegate(bool isOn)
				{
					if (null != label)
					{
						label.color = (isOn ? Color.blue : UICreator.s_TextColor);
					}
					if (null != insidePanelObj)
					{
						insidePanelObj.SetActive(isOn);
					}
				}).AddTo(this);
			});
			if (Def.Debug)
			{
				toggles.Last().isOn = true;
			}
			else
			{
				toggles.First().isOn = true;
			}
			return toggleGroup;
		}

		private GameObject BustAndUnderhairPanel(GameObject parentObj, Vector2Int pos)
		{
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "BustAndUnderhairPanel").DoNoting();
			RectTransform panelRT = UICreator.CreateInsidePanel(parentObj, pos).rectTransform;
			GameObject panelObj = panelRT.gameObject;
			Action onEnableAction = delegate
			{
			};
			GirlInfo.InitialBodyParam initialBodyParam = Singleton<SharedData>.Instance.GirlInfo(chaCtrl).initialBodyParam;
			ChaFileControl defChaInfo = Singleton<SharedData>.Instance.DefChaInfo;
			ChaFileBody currentBody = chaCtrl.fileBody;
			ChaFileBody defaultBody = Singleton<SharedData>.Instance.DefChaInfo.custom.body;
			int sliderTitleWidth = 100;
			pos = UIParts.leftTop;
			bool flag = Singleton<SharedData>.Instance.GirlInfos != null && 1 < Singleton<SharedData>.Instance.GirlInfos.Length;
			if (flag)
			{
				Button button = UIParts.Button(panelObj, "Switch", pos);
				button.OnClickAsObservable().Subscribe(delegate
				{
					SwitchHeroine(chaCtrl);
				}).AddTo(this);
				pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 5;
			}
			else
			{
				pos += Vector2Int.right * 10 - Vector2Int.up * 3;
			}
			string text = "File Name: " + charaFileName;
			if (chaInfo != null)
			{
				text = text + ", " + chaInfo.InfoString;
			}
			UIParts.Heading(panelObj, pos, text).color = Color.blue;
			if (ConfigManager.Config.privateUse)
			{
				pos.x = (int)panelRT.sizeDelta.x;
				flag = true;
				Button button2 = UIParts.Button(panelObj, "Select", pos);
				RectTransform component = button2.GetComponent<RectTransform>();
				pos += Vector2Int.left * (int)(component.sizeDelta.x + 10f);
				UICreator.LeftTopPosition(component, pos);
				button2.OnClickAsObservable().Subscribe(delegate
				{
					Vector2Int vector2Int = parentObj.GetComponent<RectTransform>().PositionRightTop();
					SelectChaInfo.Toggle(vector2Int.x, vector2Int.y)?.OnSelectAsObservable.Subscribe(delegate(ChaUtl.ChaInfoJson ci)
					{
						ApplyChaInfo(ci);
					}).AddTo(this);
				}).AddTo(this);
				if (chaInfo != null)
				{
					Button button3 = UIParts.Button(panelObj, "Load", pos);
					RectTransform component2 = button3.GetComponent<RectTransform>();
					pos += Vector2Int.left * (int)(component2.sizeDelta.x + 10f);
					UICreator.LeftTopPosition(component2, pos);
					button3.OnClickAsObservable().Subscribe(delegate
					{
						ApplyChaInfo(chaInfo);
					}).AddTo(this);
				}
			}
			pos = UIParts.leftTop;
			pos.y += UIParts.lineHeight + (flag ? UIParts.blockOffset : 5);
			Line();
			pos.x = UIParts.leftTop.x;
			Slider slider = UIParts.SliderFloat(panelObj, pos, chaCtrl.GetShapeBodyValue(4), ChaFileDefine.cf_bodyshapename[4], sliderTitleWidth, delegate(float value)
			{
				chaCtrl.SetShapeBodyValue(4, value);
			});
			RectTransform component3 = slider.transform.parent.GetComponentInChildren<InputField>().GetComponent<RectTransform>();
			pos.x = (int)((double)component3.localPosition.x + (double)component3.sizeDelta.x * 1.5 + 90.0 + 20.0);
			InputField inputField = UICreator.CreateInputField(panelObj);
			RectTransform component4 = inputField.GetComponent<RectTransform>();
			component4.sizeDelta += Vector2.left * (component4.sizeDelta.x - 60f);
			UICreator.LeftTopPosition(component4, pos);
			inputField.text = ChaUtl.BustSizeBySlider(chaCtrl).ToString("0.0");
			pos.x += (int)component4.sizeDelta.x + 5;
			Dropdown dropdown = BustSizeDropdown(panelObj, pos, chaCtrl);
			SetBustSizeControlEvent(slider, inputField, dropdown, chaCtrl);
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				slider.value = chaCtrl.GetShapeBodyValue(4);
			});
			pos.x = 10;
			pos.y += UIParts.lineHeight;
			Button button4 = UIParts.Button(panelObj, "Reset", pos);
			button4.OnClickAsObservable().Subscribe(delegate
			{
				slider.value = initialBodyParam.BustSize;
			}).AddTo(this);
			pos.x += (int)button4.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button5 = UIParts.Button(panelObj, "Default", pos);
			button5.OnClickAsObservable().Subscribe(delegate
			{
				slider.value = defChaInfo.custom.body.shapeValueBody[4];
			}).AddTo(this);
			pos.x += (int)button5.GetComponent<RectTransform>().sizeDelta.x + 10;
			UIParts.Button(panelObj, "Random", pos).OnClickAsObservable().Subscribe(delegate
			{
				dropdown.value = UnityEngine.Random.Range(0, dropdown.options.Count);
			})
				.AddTo(this);
			RectTransform[] array = new RectTransform[0];
			foreach (ChaUtl.ClothesState clothesState in Enum.GetValues(typeof(ChaUtl.ClothesState)))
			{
				Button button6 = UIParts.Button(panelObj, clothesState.GetDescription(), pos);
				array = array.Concat(new RectTransform[1] { button6.GetComponent<RectTransform>() }).ToArray();
				button6.OnClickAsObservable().Subscribe(delegate
				{
					ChaUtl.ChangeClothesState(chaCtrl, clothesState);
				}).AddTo(this);
			}
			pos.x = (int)(panelRT.sizeDelta.x - array.Select((RectTransform rt) => rt.rect.width).Sum() - (float)(10 * array.Length));
			RectTransform[] array2 = array;
			foreach (RectTransform rectTransform in array2)
			{
				UICreator.LeftTopPosition(rectTransform, pos);
				pos.x += (int)rectTransform.rect.width + 10;
			}
			pos.x = 10;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			CategoryScrollControl nipSC = new CategoryScrollControl(ChaListDefine.CategoryNo.mt_nip, currentBody.nipId, defChaInfo.custom.body.nipId, stars, delegate(int id)
			{
				currentBody.nipId = id;
				chaCtrl.ChangeSettingNip();
			});
			nipSC.Create(panelObj, pos);
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				nipSC.Click(currentBody.nipId);
			});
			pos.y += (int)nipSC.scrollRT.sizeDelta.y + 10;
			RectTransform component5 = nipSC.starButton.GetComponent<RectTransform>();
			pos.x = (int)(panelRT.sizeDelta.x / 2f + component5.localPosition.x + component5.sizeDelta.x / 2f + 10f);
			pos.x = 10;
			pos.y += UIParts.lineHeight;
			Text text2 = UIParts.Heading(panelObj, pos, "乳首の色:", sliderTitleWidth, TextAnchor.UpperRight);
			pos.x += (int)text2.rectTransform.sizeDelta.x + 5;
			new UIParts.HSVButtons(panelObj, pos, currentBody.nipColor, initialBodyParam.NipColor, defaultBody.nipColor).OnChangeColorAsObservable.Subscribe(delegate(Color color)
			{
				currentBody.nipColor = color;
				chaCtrl.ChangeSettingNipColor();
			});
			pos.x = 10;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			Action resetAction = delegate
			{
			};
			Action defaultAction = delegate
			{
			};
			Action randomAction = delegate
			{
			};
			Action rangeResetAction = delegate
			{
			};
			(Slider slider, RangeSlider rangeSlider)[] sliders = new(Slider, RangeSlider)[0];
			Array.ForEach(new int[3] { 11, 12, 13 }, delegate(int shapeIdx)
			{
				(float, float) tuple = AdjustRangeValue((ChaFileDefine.BodyShapeIdx)shapeIdx, chaInfo, defChaInfo.custom.body.shapeValueBody);
				(Slider slider, RangeSlider rangeSlider) result3 = UIParts.SliderAndRangeSlider(panelObj, pos, chaCtrl.GetShapeBodyValue(shapeIdx), ChaFileDefine.cf_bodyshapename[shapeIdx], sliderTitleWidth, delegate(float value)
				{
					chaCtrl.SetShapeBodyValue(shapeIdx, value);
				}, tuple.Item1, tuple.Item2);
				sliders = sliders.Concat<(Slider, RangeSlider)>(new(Slider, RangeSlider)[1] { result3 }).ToArray();
				resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
				{
					result3.slider.value = initialBodyParam.ShapeValueBody[shapeIdx];
				});
				defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
				{
					result3.slider.value = defChaInfo.custom.body.shapeValueBody[shapeIdx];
				});
				randomAction = (Action)Delegate.Combine(randomAction, (Action)delegate
				{
					result3.slider.value = UnityEngine.Random.Range(result3.rangeSlider.LowValue, result3.rangeSlider.HighValue);
				});
				rangeResetAction = (Action)Delegate.Combine(rangeResetAction, (Action)delegate
				{
					result3.rangeSlider.LowValue = Mathf.Max(defaultBody.shapeValueBody[shapeIdx] - RangeDifference.MinValue, result3.rangeSlider.MinValue);
					result3.rangeSlider.HighValue = Mathf.Min(defaultBody.shapeValueBody[shapeIdx] + RangeDifference.MaxValue, result3.rangeSlider.MaxValue);
				});
				onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
				{
					result3.slider.value = chaCtrl.GetShapeBodyValue(shapeIdx);
				});
				pos.y += UIParts.lineHeight;
			});
			(Slider slider, RangeSlider rangeSlider) result = UIParts.SliderAndRangeSlider(panelObj, pos, currentBody.areolaSize, "乳輪の大きさ", sliderTitleWidth, delegate(float val)
			{
				currentBody.areolaSize = val;
				chaCtrl.ChangeSettingAreolaSize();
			}, defaultBody.areolaSize - RangeDifference.MinValue, defaultBody.areolaSize + RangeDifference.MaxValue);
			sliders = sliders.Concat<(Slider, RangeSlider)>(new(Slider, RangeSlider)[1] { result }).ToArray();
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				result.slider.value = currentBody.areolaSize;
			});
			resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
			{
				result.slider.value = initialBodyParam.AreolaSize;
				chaCtrl.ChangeSettingAreolaSize();
			});
			defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
			{
				result.slider.value = defChaInfo.custom.body.areolaSize;
				chaCtrl.ChangeSettingAreolaSize();
			});
			randomAction = (Action)Delegate.Combine(randomAction, (Action)delegate
			{
				result.slider.value = UnityEngine.Random.Range(result.rangeSlider.LowValue, result.rangeSlider.HighValue);
			});
			rangeResetAction = (Action)Delegate.Combine(rangeResetAction, (Action)delegate
			{
				result.rangeSlider.LowValue = Mathf.Max(defaultBody.areolaSize - RangeDifference.MinValue, result.rangeSlider.MinValue);
				result.rangeSlider.HighValue = Mathf.Min(defaultBody.areolaSize + RangeDifference.MaxValue, result.rangeSlider.MaxValue);
			});
			pos.y += UIParts.lineHeight;
			(Slider slider, RangeSlider rangeSlider) result2 = UIParts.SliderAndRangeSlider(panelObj, pos, currentBody.nipGlossPower, "乳首のツヤ強さ", sliderTitleWidth, delegate(float val)
			{
				currentBody.nipGlossPower = val;
				chaCtrl.ChangeSettingNipGlossPower();
			}, defaultBody.nipGlossPower - RangeDifference.MinValue, defaultBody.nipGlossPower + RangeDifference.MaxValue);
			sliders = sliders.Concat<(Slider, RangeSlider)>(new(Slider, RangeSlider)[1] { result2 }).ToArray();
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				result2.slider.value = currentBody.nipGlossPower;
			});
			resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
			{
				result2.slider.value = initialBodyParam.NipGlossPower;
				chaCtrl.ChangeSettingNipGlossPower();
			});
			defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
			{
				result2.slider.value = defChaInfo.custom.body.nipGlossPower;
				chaCtrl.ChangeSettingNipGlossPower();
			});
			randomAction = (Action)Delegate.Combine(randomAction, (Action)delegate
			{
				result2.slider.value = UnityEngine.Random.Range(result2.rangeSlider.LowValue, result2.rangeSlider.HighValue);
			});
			rangeResetAction = (Action)Delegate.Combine(rangeResetAction, (Action)delegate
			{
				result2.rangeSlider.LowValue = Mathf.Max(defaultBody.nipGlossPower - RangeDifference.MinValue, result2.rangeSlider.MinValue);
				result2.rangeSlider.HighValue = Mathf.Min(defaultBody.nipGlossPower + RangeDifference.MaxValue, result2.rangeSlider.MaxValue);
			});
			pos.x = 10;
			pos.y += UIParts.lineHeight;
			Button button7 = UIParts.Button(panelObj, "Reset", pos);
			button7.OnClickAsObservable().Subscribe(delegate
			{
				resetAction();
			}).AddTo(this);
			pos.x += (int)button7.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button8 = UIParts.Button(panelObj, "Default", pos);
			button8.OnClickAsObservable().Subscribe(delegate
			{
				defaultAction();
			}).AddTo(this);
			pos.x += (int)button8.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button9 = UIParts.Button(panelObj, "0.6", 40f, pos);
			button9.OnClickAsObservable().Subscribe(delegate
			{
				Array.ForEach(sliders, delegate((Slider slider, RangeSlider rangeSlider) sd)
				{
					sd.slider.value = 0.6f;
				});
			}).AddTo(this);
			pos.x += (int)button9.GetComponent<RectTransform>().sizeDelta.x + 5;
			Button button10 = UIParts.Button(panelObj, "-", 30f, pos);
			button10.OnClickAsObservable().Subscribe(delegate
			{
				Array.ForEach(sliders, delegate((Slider slider, RangeSlider rangeSlider) sd)
				{
					sd.slider.value -= 0.05f;
				});
			}).AddTo(this);
			pos.x += (int)button10.GetComponent<RectTransform>().sizeDelta.x + 5;
			Button button11 = UIParts.Button(panelObj, "+", 30f, pos);
			button11.OnClickAsObservable().Subscribe(delegate
			{
				Array.ForEach(sliders, delegate((Slider slider, RangeSlider rangeSlider) sd)
				{
					sd.slider.value += 0.05f;
				});
			}).AddTo(this);
			pos.x += (int)button11.GetComponent<RectTransform>().sizeDelta.x + 10;
			pos.x += 120;
			Button button12 = UIParts.Button(panelObj, "Reset", pos);
			button12.OnClickAsObservable().Subscribe(delegate
			{
				rangeResetAction();
			}).AddTo(this);
			pos.x += (int)button12.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button13 = UIParts.Button(panelObj, "Adjust", pos);
			button13.OnClickAsObservable().Subscribe(delegate
			{
				Array.ForEach(sliders, delegate((Slider slider, RangeSlider rangeSlider) sd)
				{
					sd.slider.value = Mathf.Clamp(sd.slider.value, sd.rangeSlider.LowValue, sd.rangeSlider.HighValue);
				});
			}).AddTo(this);
			pos.x += (int)button13.GetComponent<RectTransform>().sizeDelta.x + 10;
			UIParts.Button(panelObj, "Random", pos).OnClickAsObservable().Subscribe(delegate
			{
				randomAction();
			})
				.AddTo(this);
			pos.x = 10;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			CategoryScrollControl underhairSC = new CategoryScrollControl(ChaListDefine.CategoryNo.mt_underhair, currentBody.underhairId, defChaInfo.custom.body.underhairId, stars, delegate(int id)
			{
				currentBody.underhairId = id;
				chaCtrl.ChangeSettingUnderhair();
			});
			underhairSC.Create(panelObj, pos);
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				underhairSC.Click(currentBody.underhairId);
			});
			underhairSC.ResetButton.OnClickAsObservable().Subscribe(delegate
			{
				currentBody.underhairColor = initialBodyParam.UnderhairColor;
				chaCtrl.ChangeSettingUnderhairColor();
			}).AddTo(this);
			underhairSC.DefaultButton.OnClickAsObservable().Subscribe(delegate
			{
				currentBody.underhairColor = defChaInfo.custom.body.underhairColor;
				chaCtrl.ChangeSettingUnderhairColor();
			}).AddTo(this);
			pos.y += (int)underhairSC.scrollRT.sizeDelta.y + 10;
			RectTransform component6 = nipSC.starButton.GetComponent<RectTransform>();
			pos.x = (int)(panelRT.sizeDelta.x / 2f + component6.localPosition.x + component6.sizeDelta.x / 2f + 10f);
			Button button14 = UIParts.Button(panelObj, "UnderhairColor", "髪の色を反映する", 130f, pos);
			button14.OnClickAsObservable().Subscribe(delegate
			{
				currentBody.underhairColor = chaCtrl.chaFile.custom.hair.parts[0].baseColor;
				chaCtrl.ChangeSettingUnderhairColor();
			}).AddTo(this);
			pos.x += (int)button14.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button15 = UIParts.Button(panelObj, "Dark", 60f, pos);
			button15.OnClickAsObservable().Subscribe(delegate
			{
				ChangeUnderhairColor(-0.05f);
			}).AddTo(this);
			pos.x += (int)button15.GetComponent<RectTransform>().sizeDelta.x + 5;
			UIParts.Button(panelObj, "Light", 60f, pos).OnClickAsObservable().Subscribe(delegate
			{
				ChangeUnderhairColor(0.05f);
			})
				.AddTo(this);
			panelObj.OnEnableAsObservable().Merge(OnSelectChaInfoAsObservable.Select((ChaUtl.ChaInfoJson _) => Unit.Default)).Subscribe(delegate
			{
				onEnableAction();
			})
				.AddTo(this);
			benchmarkTimer.Display();
			return panelObj;
			void ApplyChaInfo(ChaUtl.ChaInfoJson chaInfo)
			{
				AdjustHeightAndBustSizeOnly(chaInfo, chaCtrl);
				m_SelectChaInfo_Subject.OnNext(chaInfo);
			}
			void ChangeUnderhairColor(float delta)
			{
				currentBody.underhairColor = UIParts.HSVControlV(currentBody.underhairColor, delta);
				chaCtrl.ChangeSettingUnderhairColor();
			}
			void Line()
			{
				UIParts.Line(panelObj, pos - Vector2Int.up * (UIParts.blockOffset / 2 + 3), (int)panelRT.sizeDelta.x - 20);
			}
		}

		private static void SetBustSizeControlEvent(Slider slider, InputField field, Dropdown dropdown, ChaControl chaCtrl, Slider heightSlider = null)
		{
			field.OnEndEditAsObservable().Subscribe(delegate(string value)
			{
				if (float.TryParse(value, out var result))
				{
					result = ChaUtl.BustSlider(ChaUtl.Height(chaCtrl), result).size;
					result = Mathf.Clamp(result, slider.minValue, slider.maxValue);
					if (slider.value != result)
					{
						slider.value = result;
						string text = ChaUtl.BustSizeBySlider(chaCtrl).ToString("0.0");
						if (field.text != text)
						{
							field.text = text;
						}
						UpdateBustSizeDropdown(dropdown, chaCtrl);
						RefreshStatusBar();
					}
				}
				else
				{
					field.text = ChaUtl.BustSizeBySlider(chaCtrl).ToString("0.0");
				}
			});
			slider.OnValueChangedAsObservable().Subscribe(delegate
			{
				field.text = ChaUtl.BustSizeBySlider(chaCtrl).ToString("0.0");
				UpdateBustSizeDropdown(dropdown, chaCtrl);
				RefreshStatusBar();
			});
			if (null != heightSlider)
			{
				heightSlider.OnValueChangedAsObservable().Subscribe(delegate
				{
					field.text = ChaUtl.BustSizeBySlider(chaCtrl).ToString("0.0");
					UpdateBustSizeDropdown(dropdown, chaCtrl);
					RefreshStatusBar();
				});
			}
			dropdown.OnValueChangedAsObservable().Skip(1).Subscribe(delegate(int value)
			{
				if (IndexOfBustSizeDropdown(chaCtrl) != value)
				{
					if (!ChaUtl.SetBustByBraSize(chaCtrl, ChaUtl.BraSizes.BraSizeTypes[value]))
					{
						UpdateBustSizeDropdown(dropdown, chaCtrl);
					}
					else
					{
						slider.value = chaCtrl.GetShapeBodyValue(4);
						RefreshStatusBar();
					}
				}
			});
		}

		public static void RefreshStatusBar()
		{
			GameObject gameObject = GameObject.Find("/KKS_FreeHAutoPlay/Canvas/StatusBar");
			if (null == gameObject)
			{
				return;
			}
			MonoBehaviour component = gameObject.GetComponent<MonoBehaviour>();
			if (!(null == component))
			{
				Type type = component.GetType();
				if (!("StatusBar" != type?.Name))
				{
					type.GetMethod("RefreshCharaNameText", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod)?.Invoke(component, null);
				}
			}
		}

		public GameObject BodyCategoryPanel(GameObject parentObj, Vector2Int pos)
		{
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "BodyCategoryPanel").DoNoting();
			ChaFileBody currentBody = chaCtrl.fileBody;
			GirlInfo.InitialBodyParam initialBodyParam = Singleton<SharedData>.Instance.GirlInfo(chaCtrl).initialBodyParam;
			ChaFileControl defChaInfo = Singleton<SharedData>.Instance.DefChaInfo;
			ChaFileBody defaultBody = defChaInfo.custom.body;
			RectTransform panelRT = UICreator.CreateInsidePanel(parentObj, pos).rectTransform;
			GameObject panelObj = panelRT.gameObject;
			Action resetAction = delegate
			{
			};
			Action defaultAction = delegate
			{
			};
			Action rangeResetAction = delegate
			{
			};
			Action rangeAdjustAction = delegate
			{
			};
			Action rangeRandomAction = delegate
			{
			};
			Action onEnableAction = delegate
			{
			};
			pos = UIParts.leftTop;
			CategoryScrollControl detailSC = new CategoryScrollControl(ChaListDefine.CategoryNo.mt_body_detail, currentBody.detailId, defChaInfo.custom.body.detailId, stars, delegate(int id)
			{
				currentBody.detailId = id;
				chaCtrl.ChangeSettingBodyDetail();
			});
			detailSC.Create(panelObj, pos);
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				detailSC.Click(currentBody.detailId);
			});
			pos.y += (int)detailSC.scrollRT.sizeDelta.y + UIParts.lineHeight + 10;
			pos.y += UIParts.blockOffset;
			Line();
			float num = 120f;
			string text = "detailPower";
			float detailPower = currentBody.detailPower;
			float detailPower2 = defaultBody.detailPower;
			(Slider slider, RangeSlider rangeSlider) result = UIParts.AddSliderAndRangeSlider(text, panelObj, pos, detailPower, "肉感の強さ", num, delegate(float val)
			{
				currentBody.detailPower = val;
				chaCtrl.ChangeSettingBodyDetailPower();
			}, detailPower2 - RangeDifference.MinValue, detailPower2 + RangeDifference.MaxValue);
			resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
			{
				result.slider.value = initialBodyParam.detailPower;
			});
			defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
			{
				result.slider.value = defaultBody.detailPower;
			});
			rangeResetAction = (Action)Delegate.Combine(rangeResetAction, (Action)delegate
			{
				result.rangeSlider.LowValue = Mathf.Max(defaultBody.detailPower - RangeDifference.MinValue, result.rangeSlider.MinValue);
				result.rangeSlider.HighValue = Mathf.Min(defaultBody.detailPower + RangeDifference.MaxValue, result.rangeSlider.MaxValue);
			});
			rangeAdjustAction = (Action)Delegate.Combine(rangeAdjustAction, (Action)delegate
			{
				result.slider.value = Mathf.Clamp(result.slider.value, result.rangeSlider.LowValue, result.rangeSlider.HighValue);
			});
			rangeRandomAction = (Action)Delegate.Combine(rangeRandomAction, (Action)delegate
			{
				result.slider.value = UnityEngine.Random.Range(result.rangeSlider.LowValue, result.rangeSlider.HighValue);
			});
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				result.slider.value = currentBody.detailPower;
			});
			pos.y += UIParts.lineHeight;
			Text text2 = UIParts.Heading(panelObj, pos, "肌の色:", num, TextAnchor.UpperRight);
			pos.x += (int)text2.rectTransform.sizeDelta.x + 5;
			UIParts.HSVButtons hsvButtons = new UIParts.HSVButtons(panelObj, pos, currentBody.skinMainColor, initialBodyParam.skinMainColor, defaultBody.skinMainColor);
			hsvButtons.OnChangeColorAsObservable.Subscribe(delegate(Color color)
			{
				currentBody.skinMainColor = color;
				ChaUtl.FuncUpdateSkinMainColor(chaCtrl);
			});
			resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
			{
				hsvButtons.Color = initialBodyParam.skinMainColor;
			});
			defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
			{
				hsvButtons.Color = defaultBody.skinMainColor;
			});
			pos.x = UIParts.leftTop.x;
			pos.y += UIParts.lineHeight;
			Text text3 = UIParts.Heading(panelObj, pos, "肌の色(赤み部分):", num, TextAnchor.UpperRight);
			pos.x += (int)text3.rectTransform.sizeDelta.x + 5;
			UIParts.HSVButtons hsvButtons2 = new UIParts.HSVButtons(panelObj, pos, currentBody.skinSubColor, initialBodyParam.skinSubColor, defaultBody.skinSubColor);
			hsvButtons2.OnChangeColorAsObservable.Subscribe(delegate(Color color)
			{
				currentBody.skinSubColor = color;
				ChaUtl.FuncUpdateSkinSubColor(chaCtrl);
			});
			resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
			{
				hsvButtons2.Color = initialBodyParam.skinSubColor;
			});
			defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
			{
				hsvButtons2.Color = defaultBody.skinSubColor;
			});
			pos = hsvButtons2.Pos + Vector2Int.right * 5;
			if (ConfigManager.Config.privateUse)
			{
				Button button = UIParts.Button(panelObj, "Load", 40f, pos);
				Vector2Int size = new Vector2Int(400, 400);
				Vector2Int position = pos + Vector2Int.right * (int)button.GetComponent<RectTransform>().rect.width;
				position += Vector2Int.down * size.y * 1 / 4;
				button.OnClickAsObservable().Subscribe(delegate
				{
					UIParts.SimpleDialog("Load Color", size.x, size.y, panelRT, position);
				});
				_ = button.GetComponent<RectTransform>().rect;
			}
			pos.x = UIParts.leftTop.x;
			pos.y += UIParts.lineHeight;
			string text4 = "skinGlossPower";
			float skinGlossPower = currentBody.skinGlossPower;
			float skinGlossPower2 = defaultBody.skinGlossPower;
			(Slider slider, RangeSlider rangeSlider) result2 = UIParts.AddSliderAndRangeSlider(text4, panelObj, pos, skinGlossPower, "肌のツヤの強さ", num, delegate(float val)
			{
				currentBody.skinGlossPower = val;
				chaCtrl.ChangeSettingSkinGlossPower();
			}, skinGlossPower2 - RangeDifference.MinValue, skinGlossPower2 + RangeDifference.MaxValue);
			resetAction = (Action)Delegate.Combine(resetAction, (Action)delegate
			{
				result2.slider.value = initialBodyParam.skinGlossPower;
			});
			defaultAction = (Action)Delegate.Combine(defaultAction, (Action)delegate
			{
				result2.slider.value = defaultBody.skinGlossPower;
			});
			rangeRandomAction = (Action)Delegate.Combine(rangeRandomAction, (Action)delegate
			{
				result2.slider.value = UnityEngine.Random.Range(result2.rangeSlider.LowValue, result2.rangeSlider.HighValue);
			});
			rangeResetAction = (Action)Delegate.Combine(rangeResetAction, (Action)delegate
			{
				result2.rangeSlider.LowValue = Mathf.Max(defaultBody.skinGlossPower - RangeDifference.MinValue, result2.rangeSlider.MinValue);
				result2.rangeSlider.HighValue = Mathf.Min(defaultBody.skinGlossPower + RangeDifference.MaxValue, result2.rangeSlider.MaxValue);
			});
			onEnableAction = (Action)Delegate.Combine(onEnableAction, (Action)delegate
			{
				result2.slider.value = currentBody.skinGlossPower;
			});
			pos.x = UIParts.leftTop.x;
			pos.y += UIParts.lineHeight;
			Button button2 = UIParts.Button(panelObj, "Reset", pos);
			button2.OnClickAsObservable().Subscribe(delegate
			{
				resetAction();
			});
			pos.x += (int)button2.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button3 = UIParts.Button(panelObj, "Default", pos);
			button3.OnClickAsObservable().Subscribe(delegate
			{
				defaultAction();
			});
			pos.x += (int)button3.GetComponent<RectTransform>().sizeDelta.x + 10;
			pos.x += 260;
			Button button4 = UIParts.Button(panelObj, "Reset", pos);
			button4.OnClickAsObservable().Subscribe(delegate
			{
				rangeResetAction();
			});
			pos.x += (int)button4.GetComponent<RectTransform>().sizeDelta.x + 10;
			Button button5 = UIParts.Button(panelObj, "Adjust", pos);
			button5.OnClickAsObservable().Subscribe(delegate
			{
				rangeAdjustAction();
			});
			pos.x += (int)button5.GetComponent<RectTransform>().sizeDelta.x + 10;
			UIParts.Button(panelObj, "Random", pos).OnClickAsObservable().Subscribe(delegate
			{
				rangeRandomAction();
			});
			pos.x = UIParts.leftTop.x;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			pos.x = UIParts.leftTop.x;
			CategoryScrollControl categoryScrollControl = new CategoryScrollControl(ChaListDefine.CategoryNo.mt_sunburn, currentBody.sunburnId, defChaInfo.custom.body.sunburnId, stars, delegate(int id)
			{
				if (ConfigManager.Config.privateUse)
				{
					currentBody.sunburnColor = defaultBody.sunburnColor.ChangeAlpha(0.18f);
					ChaUtl.FuncUpdateSunburnColor(chaCtrl);
				}
				currentBody.sunburnId = id;
				ChaUtl.FuncUpdateSunburnKind(chaCtrl);
			});
			categoryScrollControl.Create(panelObj, pos);
			pos.y += (int)categoryScrollControl.scrollRT.sizeDelta.y + UIParts.lineHeight + 10;
			Button[] array = new Button[0];
			if (ConfigManager.Config.privateUse)
			{
				Vector2Int value = pos + Vector2Int.down * UIParts.lineHeight;
				value.x = (int)panelRT.sizeDelta.x;
				Button button6 = UIParts.Button(panelObj, "Preset1", value);
				RectTransform component = button6.GetComponent<RectTransform>();
				component.localPosition += Vector3.left * (component.sizeDelta.x + (float)UIParts.leftTop.x);
				array = array.Concat(new Button[1] { button6 }).ToArray();
				RectTransform component2 = array.Last().GetComponent<RectTransform>();
				Button button7 = UIParts.Button(panelObj, "Preset2", Vector2Int.zero);
				button7.transform.localPosition = component2.localPosition;
				component2.localPosition += Vector3.left * (button7.GetComponent<RectTransform>().rect.width + 10f);
				array = array.Concat(new Button[1] { button7 }).ToArray();
			}
			Text text5 = UIParts.Heading(panelObj, pos, "日焼け跡の色:", TextAnchor.UpperRight);
			pos.x += (int)text5.rectTransform.sizeDelta.x + 5;
			UIParts.HSVButtons hsvButtons3 = new UIParts.HSVButtons(panelObj, pos, currentBody.sunburnColor, initialBodyParam.SunburnColor, defaultBody.sunburnColor, enableAlpha: true);
			hsvButtons3.OnChangeColorAsObservable.Subscribe(delegate(Color color)
			{
				currentBody.sunburnColor = color;
				ChaUtl.FuncUpdateSunburnColor(chaCtrl);
				if (currentBody.sunburnId != 0)
				{
					ChaUtl.FuncUpdateSunburnKind(chaCtrl);
				}
			});
			if (array.Length != 0)
			{
				array[0].OnClickAsObservable().Subscribe(delegate
				{
					hsvButtons3.Color = new Color(0.955f, 0.868f, 0.836f, 0.744f);
				});
			}
			if (1 < array.Length)
			{
				array[1].OnClickAsObservable().Subscribe(delegate
				{
					hsvButtons3.Color = defaultBody.sunburnColor.ChangeAlpha(0.18f);
				});
			}
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			pos.x = UIParts.leftTop.x;
			Line();
			List<Slider[]> faces = new List<Slider[]>();
			List<Slider[]> bodies = new List<Slider[]>();
			bool flag = false;
			GameObject parentObj2 = null;
			GirlInfo.MaterialParam materialParam = new GirlInfo.MaterialParam(chaCtrl);
			if (materialParam == null)
			{
				return panelObj;
			}
			ScrollRect scrollRect = UICreator.CreateScrollView(panelObj);
			RectTransform component3 = scrollRect.GetComponent<RectTransform>();
			component3.sizeDelta = new Vector2(panelRT.sizeDelta.x - (float)(pos.x * 2), panelRT.sizeDelta.y - (float)pos.y);
			UICreator.LeftTopPosition(component3, pos);
			VerticalLayoutGroup component4 = scrollRect.content.GetComponent<VerticalLayoutGroup>();
			component4.padding = new RectOffset(10, 0, 10, 10);
			component4.childAlignment = TextAnchor.UpperLeft;
			component4.childControlWidth = false;
			component4.childControlHeight = false;
			component4.childForceExpandWidth = false;
			component4.childForceExpandHeight = false;
			component4.spacing = 0f;
			List<GameObject> bgObjs = new List<GameObject>();
			foreach (GirlInfo.MaterialParam.ObjType item2 in Utl.EnumToList<GirlInfo.MaterialParam.ObjType>())
			{
				bool body = GirlInfo.MaterialParam.ObjType.BODY == item2;
				GirlInfo.MaterialParam.NuruTeka[] array2 = materialParam.NuruTekas(item2);
				if (array2 == null || array2.Length == 0)
				{
					continue;
				}
				GirlInfo.MaterialParam.NuruTeka nuruTeka = array2[0];
				(float value, string title, Action<float> action)[] confs = new(float, string, Action<float>)[7]
				{
					(nuruTeka.SpecularColor.r, "SpecularColor (R)", nuruTeka.SetSpecularColorRed),
					(nuruTeka.SpecularColor.g, "(G)", nuruTeka.SetSpecularColorGreen),
					(nuruTeka.SpecularColor.b, "(B)", nuruTeka.SetSpecularColorBlue),
					(nuruTeka.SpecularColor.a, "(A)", nuruTeka.SetSpecularColorAlpha),
					(nuruTeka.Notusetexspecular, "notusetexspecular", nuruTeka.SetNotusetexspecular),
					(nuruTeka.ShadowExtend, "ShadowExtend", nuruTeka.SetShadowExtend),
					(nuruTeka.SpecularPower, "SpecularPower", nuruTeka.SetSpecularPower)
				};
				int nameWidth = 120;
				if (bgObjs.Count == 0)
				{
					int width = (int)(component3.rect.width - ((float)(component4.padding.left + component4.padding.right) + scrollRect.verticalScrollbar.handleRect.rect.width));
					Vector2Int zero = Vector2Int.zero;
					foreach (int item3 in Enumerable.Range(0, confs.Length + 2))
					{
						int num2 = ((1 == item3) ? UIParts.blockOffset : UIParts.lineHeight);
						GameObject gameObject = UIParts.CreateBGObject($"Ntk_{item3}", scrollRect.content.gameObject, zero, width, num2);
						gameObject.GetComponent<RectTransform>();
						zero.y += num2;
						bgObjs.Add(gameObject);
					}
					parentObj2 = bgObjs[0];
					scrollRect.content.sizeDelta = new Vector2(scrollRect.content.sizeDelta.x, zero.y + (component4.padding.top + component4.padding.bottom));
				}
				UIParts.Heading(bgObjs[1], (body ? (Vector2Int.right * 420) : (Vector2Int.right * nameWidth)) + Vector2Int.right * 10, $"{item2}({materialParam.ObjName(item2)})");
				Slider[] item = (from index in Enumerable.Range(0, confs.Length)
					select UIParts.SliderFloat(bgObjs[index + 2], body ? (Vector2Int.right * 420) : Vector2Int.zero, confs[index].value, body ? "" : confs[index].title, (!body) ? nameWidth : 0, confs[index].action, 0f, 1f, -1f, 140f)).ToArray();
				switch (item2)
				{
				case GirlInfo.MaterialParam.ObjType.FACE:
					faces.Add(item);
					break;
				case GirlInfo.MaterialParam.ObjType.BODY:
					bodies.Add(item);
					break;
				}
				flag = true;
			}
			if (flag)
			{
				pos = Vector2Int.zero;
				float num3 = 80f;
				GirlInfo.MaterialParam materialParam2 = Singleton<SharedData>.Instance.GirlInfo(chaCtrl).initialBodyParam.MaterialParam;
				if (materialParam2 == null)
				{
					return panelObj;
				}
				Button button8 = UIParts.Button(parentObj2, "Reset", num3, pos);
				float[] values = new float[0];
				button8.OnClickAsObservable().Subscribe(delegate
				{
					Utl.EnumToList<GirlInfo.MaterialParam.ObjType>().ForEach(delegate(GirlInfo.MaterialParam.ObjType objType)
					{
						GirlInfo.MaterialParam.NuruTeka[] array3 = materialParam2.NuruTekas(objType);
						if (array3 != null && array3.Length != 0)
						{
							GirlInfo.MaterialParam.NuruTeka nuruTeka2 = array3[0];
							values = new float[7]
							{
								nuruTeka2.SpecularColor.r,
								nuruTeka2.SpecularColor.g,
								nuruTeka2.SpecularColor.b,
								nuruTeka2.SpecularColor.a,
								nuruTeka2.Notusetexspecular,
								nuruTeka2.ShadowExtend,
								nuruTeka2.SpecularPower
							};
							Array.ForEach((objType == GirlInfo.MaterialParam.ObjType.FACE) ? faces.ToArray() : bodies.ToArray(), delegate(Slider[] sliders)
							{
								if (sliders.Length == values.Length)
								{
									foreach (int item4 in Enumerable.Range(0, sliders.Length))
									{
										sliders[item4].value = Mathf.Clamp(values[item4], sliders[item4].minValue, sliders[item4].maxValue);
									}
								}
							});
						}
					});
				});
				pos.x += (int)num3 + 10;
				Button button9 = UIParts.Button(parentObj2, "Preset1", num3, pos);
				float[] values2 = new float[7] { 0f, 0f, 0f, 1f, 0.75f, 0.66f, 0.17f };
				button9.OnClickAsObservable().Subscribe(delegate
				{
					Array.ForEach(faces.Concat(bodies).ToArray(), delegate(Slider[] sliders)
					{
						if (sliders.Length == values2.Length)
						{
							foreach (int item5 in Enumerable.Range(0, sliders.Length))
							{
								if (0f < values2[item5])
								{
									sliders[item5].value = Mathf.Clamp(values2[item5], sliders[item5].minValue, sliders[item5].maxValue);
								}
							}
						}
					});
				});
				pos.x += (int)num3 + 10;
				UIParts.Button(parentObj2, "Preset2", num3, pos).OnClickAsObservable().Subscribe(delegate
				{
					float[] values3 = new float[7] { 0f, 0f, 0f, 1f, 0.75f, 0.66f, 0.25f };
					faces.ForEach(delegate(Slider[] sliders)
					{
						if (sliders.Length == values3.Length)
						{
							foreach (int item6 in Enumerable.Range(0, sliders.Length))
							{
								if (0f < values3[item6])
								{
									sliders[item6].value = Mathf.Clamp(values3[item6], sliders[item6].minValue, sliders[item6].maxValue);
								}
							}
						}
					});
					values3[values3.Length - 1] = 0.5f;
					bodies.ForEach(delegate(Slider[] sliders)
					{
						if (sliders.Length == values3.Length)
						{
							foreach (int item7 in Enumerable.Range(0, sliders.Length))
							{
								if (0f < values3[item7])
								{
									sliders[item7].value = Mathf.Clamp(values3[item7], sliders[item7].minValue, sliders[item7].maxValue);
								}
							}
						}
					});
				});
			}
			panelObj.OnEnableAsObservable().Merge(OnSelectChaInfoAsObservable.Select((ChaUtl.ChaInfoJson _) => Unit.Default)).Subscribe(delegate
			{
				onEnableAction();
			});
			benchmarkTimer.Display();
			return panelObj;
			void Line()
			{
				UIParts.Line(panelObj, pos - Vector2Int.up * (UIParts.blockOffset / 2 + 3), (int)panelRT.sizeDelta.x - 20);
			}
		}

		public GameObject BodyAllShapePanel(GameObject parentObj, Vector2Int pos)
		{
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "BodyAllShapePanel").DoNoting();
			Image panel = UICreator.CreateInsidePanel(parentObj, pos);
			Action onEnableAction = delegate
			{
			};
			pos = UIParts.leftTop;
			ScrollRect scrollRect = UICreator.CreateScrollView(panel.gameObject);
			RectTransform component = scrollRect.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2(UIParts.itemSizeSR.x + 17f + 4f, panel.rectTransform.sizeDelta.y - 70f);
			UICreator.LeftTopPosition(component, pos.x, pos.y);
			VerticalLayoutGroup component2 = scrollRect.content.GetComponent<VerticalLayoutGroup>();
			component2.childControlHeight = false;
			component2.padding = new RectOffset(5, 5, 10, 10);
			ShapeBodyControl shapeBodyControl = new ShapeBodyControl(scrollRect.content.gameObject, chaCtrl, chaInfo);
			pos.y = shapeBodyControl.CreateSliderAll(Vector2Int.zero);
			onEnableAction = (Action)Delegate.Combine(onEnableAction, new Action(shapeBodyControl.Refresh));
			scrollRect.content.sizeDelta = new Vector2(scrollRect.content.sizeDelta.x, pos.y);
			pos = new Vector2Int(30, (int)component.sizeDelta.y + 20);
			Array.ForEach(new(string, ShapeBodyControl.ShapeBody.ButtonType)[7]
			{
				("Reset", ShapeBodyControl.ShapeBody.ButtonType.RESET),
				("Default", ShapeBodyControl.ShapeBody.ButtonType.DEFAULT),
				("-", ShapeBodyControl.ShapeBody.ButtonType.MINUS),
				("+", ShapeBodyControl.ShapeBody.ButtonType.PLUS),
				("Reset", ShapeBodyControl.ShapeBody.ButtonType.RANGERESET),
				("Adjust", ShapeBodyControl.ShapeBody.ButtonType.RANGEADJUST),
				("Random", ShapeBodyControl.ShapeBody.ButtonType.RANGERANDOM)
			}, delegate((string name, ShapeBodyControl.ShapeBody.ButtonType type) button)
			{
				if (ShapeBodyControl.ShapeBody.ButtonType.RANGERESET == button.type)
				{
					pos.x += 152;
				}
				bool flag = ShapeBodyControl.ShapeBody.ButtonType.MINUS == button.type || ShapeBodyControl.ShapeBody.ButtonType.PLUS == button.type;
				Button button2 = UIParts.Button(panel.gameObject, button.name, flag ? 30 : 0, pos);
				button2.OnClickAsObservable().Subscribe(delegate
				{
					shapeBodyControl.InvokeButton(button.type);
				});
				pos.x += (int)button2.GetComponent<RectTransform>().sizeDelta.x + (flag ? 5 : 10);
			});
			panel.gameObject.OnEnableAsObservable().Merge(OnSelectChaInfoAsObservable.Select((ChaUtl.ChaInfoJson _) => Unit.Default)).Subscribe(delegate
			{
				onEnableAction();
			});
			benchmarkTimer.Display();
			return panel.gameObject;
		}

		private static Dropdown BustSizeDropdown(GameObject panelObj, Vector2Int pos, ChaControl chaCtrl)
		{
			Dropdown dropdown = UICreator.CreateDropdown(panelObj);
			RectTransform component = dropdown.GetComponent<RectTransform>();
			component.sizeDelta += Vector2.right * 20f;
			UICreator.LeftTopPosition(component, pos);
			dropdown.options.Clear();
			Array.ForEach(ChaUtl.BraSizes.BraSizeNames, delegate(string name)
			{
				dropdown.options.Add(new Dropdown.OptionData
				{
					text = (name ?? "")
				});
			});
			UpdateBustSizeDropdown(dropdown, chaCtrl);
			return dropdown;
		}

		private static void UpdateBustSizeDropdown(Dropdown dropdown, ChaControl chaCtrl)
		{
			int num = IndexOfBustSizeDropdown(chaCtrl);
			if (-1 < num && dropdown.value != num)
			{
				dropdown.value = num;
			}
		}

		private static int IndexOfBustSizeDropdown(ChaControl chaCtrl)
		{
			(float, string, string) tuple = ChaUtl.BustSlider(ChaUtl.Height(chaCtrl), ChaUtl.BustSizeBySlider(chaCtrl));
			return Array.IndexOf(ChaUtl.BraSizes.BraSizeTypes, tuple.Item2);
		}

		private static (float low, float high) AdjustRangeValue(ChaFileDefine.BodyShapeIdx index, ChaUtl.ChaInfoJson info = null, float[] defShapeValueBody = null)
		{
			float num = 0f;
			float value = 1f;
			switch (index)
			{
			case ChaFileDefine.BodyShapeIdx.Height:
				if (info != null)
				{
					num = ChaUtl.HeightSlider(info.height);
					value = num;
				}
				break;
			case ChaFileDefine.BodyShapeIdx.HeadSize:
				num = 0f;
				value = num;
				break;
			case ChaFileDefine.BodyShapeIdx.BustSize:
				if (info != null)
				{
					if (0f < info.bust)
					{
						num = ((!(0f < info.waist)) ? ChaUtl.BustSlider(info.height, info.bust).size : ChaUtl.BustSlider(info.height, info.bust, info.waist).size);
						value = num;
					}
					else if (!string.IsNullOrWhiteSpace(info.braSize))
					{
						num = ((!(0f < info.waist)) ? ChaUtl.BustSliderByBraSize(info.braSize, info.height, ChaUtl.IdealWaist(info.height)).slider : ChaUtl.BustSliderByBraSize(info.braSize, info.height, info.waist).slider);
						value = num;
					}
				}
				break;
			default:
				if (defShapeValueBody != null && defShapeValueBody.Length > (int)index && ChaFileDefine.BodyShapeIdx.Height <= index)
				{
					num = defShapeValueBody[(int)index] - RangeDifference.MinValue;
					value = defShapeValueBody[(int)index] + RangeDifference.MaxValue;
				}
				break;
			}
			return (low: Mathf.Clamp01(num), high: Mathf.Clamp01(value));
		}

		public static ChaUtl.ChaInfoJson LoadChaInfo(string fileName)
		{
			if (string.IsNullOrWhiteSpace(fileName))
			{
				return null;
			}
			return Array.Find(ChaUtl.LoadChaInfoFromJsonFile(), (ChaUtl.ChaInfoJson cij) => fileName.StartsWith(cij.fileNameStartsWith));
		}

		public static void AdjustHeightAndBustSizeOnly(ChaUtl.ChaInfoJson info, ChaControl chaCtrl)
		{
			if (info != null)
			{
				float num = ChaUtl.Height(chaCtrl);
				float num2 = ChaUtl.BustSizeBySlider(chaCtrl);
				float shapeBodyValue = chaCtrl.GetShapeBodyValue(1);
				(float, string, string) tuple = ChaUtl.BustSlider(num, num2);
				float voiceRate = chaCtrl.chaFile.parameter.voiceRate;
				(float, float) tuple2 = AdjustRangeValue(ChaFileDefine.BodyShapeIdx.Height, info);
				if (tuple2.Item2 == tuple2.Item1)
				{
					chaCtrl.SetShapeBodyValue(0, tuple2.Item2);
				}
				(float, float) tuple3 = AdjustRangeValue(ChaFileDefine.BodyShapeIdx.HeadSize, info);
				if (tuple3.Item2 == tuple3.Item1)
				{
					chaCtrl.SetShapeBodyValue(1, tuple3.Item2);
				}
				(float, float) tuple4 = AdjustRangeValue(ChaFileDefine.BodyShapeIdx.BustSize, info);
				if (tuple4.Item2 == tuple4.Item1)
				{
					chaCtrl.SetShapeBodyValue(4, tuple4.Item2);
				}
				chaCtrl.chaFile.parameter.voiceRate = Mathf.Clamp(chaCtrl.chaFile.parameter.voiceRate, 0.4f, 0.6f);
				if (Def.Debug)
				{
					string text = "Adjust";
					float num3 = ChaUtl.Height(chaCtrl);
					text += $", Height: {num3:0.0}[{info.height:0.0}]({num:0.0})";
					text += $", Head: {chaCtrl.GetShapeBodyValue(1) * 100f:0}({shapeBodyValue * 100f:0})";
					float num4 = ChaUtl.BustSizeBySlider(chaCtrl);
					(float, string, string) tuple5 = ChaUtl.BustSlider(num3, num4);
					text += $", Bust: {num4:0.0}({tuple5.Item2})[{info.bust:0.0}]({num2:0.0}({tuple.Item2}))";
					text += $", Voice: {chaCtrl.chaFile.parameter.voiceRate * 100f:0}({voiceRate * 100f:0})";
					Utl.LogOutput(text);
				}
			}
		}

		public GameObject SettingsPanel(GameObject parentObj, Vector2Int pos)
		{
			bool saveDataAvailable = false;
			optionParam = new ChaBody.OptionParam();
			_ = chaCtrl.fileBody;
			Action interactableSaveDataAvailableAction = delegate
			{
			};
			RectTransform panelRT = UICreator.CreateInsidePanel(parentObj, pos).rectTransform;
			GameObject panelObj = panelRT.gameObject;
			Toggle toggle = null;
			RectTransform coordinateDropdownRT = null;
			pos.y = UIParts.leftTop.y;
			List<string> source = (from num7 in Enumerable.Range(0, chaCtrl.chaFile.coordinate.Length)
				select $"{num7 + 1}/{chaCtrl.chaFile.coordinate.Length} {ChaUtl.CoordinateTypeName(num7)}").ToList();
			float num = pos.x;
			Dropdown dropdown = UICreator.CreateDropdown(panelObj);
			Text text = dropdown.GetComponentInChildren<Text>();
			RectTransform component = dropdown.GetComponent<RectTransform>();
			int num2 = Mathf.Max(source.Select(delegate(string option)
			{
				text.text = option;
				return (int)text.preferredWidth;
			}).ToArray());
			num2 += (int)text.rectTransform.offsetMin.x + 20 + 10;
			component.sizeDelta += Vector2.right * ((float)num2 - component.rect.width);
			UICreator.LeftTopPosition(component, pos);
			coordinateDropdownRT = component;
			dropdown.options.Clear();
			dropdown.options.AddRange(source.Select((string option) => new Dropdown.OptionData(option)));
			dropdown.value = chaCtrl.fileStatus.coordinateType;
			dropdown.OnValueChangedAsObservable().Skip(1).Subscribe(delegate(int type2)
			{
				TCameraManager.ChangeCoordinateType(GVar.HFlag.lstHeroine.Find((Heroine he) => he.chaCtrl == chaCtrl), (ChaFileDefine.CoordinateType)type2);
			});
			pos.x += (int)dropdown.GetComponent<RectTransform>().sizeDelta.x + 5;
			Button button = UIParts.Button(panelObj, "-", 28f, pos);
			button.OnClickAsObservable().Subscribe(delegate
			{
				PrevNext(-1);
			});
			RectTransform component2 = button.GetComponent<RectTransform>();
			pos.x += (int)component2.sizeDelta.x + 2;
			Button button2 = UIParts.Button(panelObj, "+", 28f, pos);
			button2.OnClickAsObservable().Subscribe(delegate
			{
				PrevNext(1);
			});
			RectTransform component3 = button2.GetComponent<RectTransform>();
			int num3 = 320;
			float num4 = (float)pos.x - num + component3.sizeDelta.x;
			float num5 = panelRT.sizeDelta.x - num - (num4 + 10f);
			component.localPosition += Vector3.right * num5;
			component2.localPosition += Vector3.right * num5;
			component3.localPosition += Vector3.right * num5;
			num += panelRT.sizeDelta.x - num - (float)(num3 + 10);
			Hooks.ChaControl_ChangeCoordinateType_PostfixAsObservable.Subscribe(delegate(ChaControl cc)
			{
				dropdown.value = cc.fileStatus.coordinateType;
			}).AddTo(this);
			Vector2Int pos2 = new Vector2Int((int)num, pos.y + (int)(component.rect.height + 5f));
			int height = UIParts.lineHeight * (2 + ((4 < chaCtrl.chaFile.coordinate.Length) ? 1 : 0)) + UIParts.blockOffset + UIParts.blockOffset / 2;
			AccessoryScroll(chaCtrl, panelObj, accessoryStateList, pos2, num3, height);
			pos = UIParts.leftTop;
			Text text2 = null;
			ReactiveProperty<string> saveDataText = new ReactiveProperty<string>();
			Button button3 = UIParts.Button(panelObj, "Save", pos);
			button3.interactable = !string.IsNullOrWhiteSpace(charaFileName);
			button3.OnClickAsObservable().Subscribe(delegate
			{
				ChaBody chaBody2 = new ChaBody(charaFileName, chaCtrl, optionParam);
				chaBody2?.Save(accessoryStateList);
				if (null != text2)
				{
					UIParts.ChangeHeadingText(text2, SaveDataSummary(chaBody2));
					saveDataText.Value = text2.text;
				}
				saveDataAvailable = true;
				interactableSaveDataAvailableAction();
				NotificationCenter.ShowMessage("Settings saved successfully.");
			}).AddTo(button3);
			saveButton = button3;
			pos.x = (int)panelRT.sizeDelta.x;
			RectTransform component4 = button3.GetComponent<RectTransform>();
			pos += Vector2Int.left * (int)(component4.sizeDelta.x + 10f);
			UICreator.LeftTopPosition(component4, pos);
			pos.x = UIParts.leftTop.x;
			ChaBody chaBody = ChaBody.Load(charaFileName);
			Button but = UIParts.Button(panelObj, "Load", pos + Vector2Int.right * 15);
			but.OnClickAsObservable().Subscribe(delegate
			{
				chaBody?.Refrect(chaCtrl);
			});
			float lastWidth = 0f;
			saveDataText.Where((string _) => null != text2).Subscribe(delegate
			{
				float num7 = coordinateDropdownRT.localPosition.x + coordinateDropdownRT.rect.x - panelRT.rect.x;
				RectTransform component6 = but.GetComponent<RectTransform>();
				RectTransform component7 = saveButton.GetComponent<RectTransform>();
				float num8 = text2.preferredWidth;
				float num9 = text2.rectTransform.localPosition.x + text2.rectTransform.rect.x - panelRT.rect.x;
				num9 += num8 + 15f + component6.rect.width + 10f + component7.rect.width + 10f;
				if (num7 < num9)
				{
					num8 += num7 - num9;
				}
				component6.localPosition += Vector3.right * (num8 - lastWidth);
				saveButton.GetComponent<RectTransform>().localPosition = component6.localPosition + Vector3.right * (component6.rect.width + 10f);
				lastWidth = num8;
			});
			string heading = ((chaBody == null) ? "No save data available" : SaveDataSummary(chaBody));
			text2 = UIParts.Heading(panelObj, pos + Vector2Int.right * 5 - Vector2Int.up * 6, heading, TextAnchor.MiddleLeft);
			text2.color = Color.blue;
			text2.raycastTarget = false;
			saveDataText.Value = text2.text;
			saveDataAvailable = chaBody != null;
			if (saveDataAvailable)
			{
				optionParam = chaBody.GetOptionParam();
			}
			else
			{
				but.interactable = saveDataAvailable;
				interactableSaveDataAvailableAction = (Action)Delegate.Combine(interactableSaveDataAvailableAction, (Action)delegate
				{
					but.interactable = saveDataAvailable;
				});
			}
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight + 5;
			Toggle toggle2 = UIParts.Checkbox(panelObj, "Checkbox_Coordinate", "シーン読み込み時に設定をロードする", pos, optionParam.loadAtSceneLoad);
			toggle2.OnValueChangedAsObservable().Skip(1).Subscribe(delegate(bool on)
			{
				optionParam.loadAtSceneLoad = on;
			});
			toggle = toggle2;
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight;
			Toggle toggle3 = UIParts.Checkbox(panelObj, "Checkbox_Coordinate", "シーン読み込み時にコーディネートを設定する", pos, optionParam.setCoordinateAtSceneLoad);
			pos.x += (int)toggle3.GetComponent<RectTransform>().sizeDelta.x + 10;
			if (null != GVar.HFlag)
			{
				Button button4 = UIParts.Button(panelObj, "Change", pos);
				pos.x += (int)button4.GetComponent<RectTransform>().sizeDelta.x + 10;
				button4.OnClickAsObservable().Subscribe(delegate
				{
					TCameraManager.ChangeCoordinateType(GVar.HFlag.lstHeroine.Find((Heroine he) => he.chaCtrl == chaCtrl), optionParam.coordinateType);
				});
			}
			pos.x = UIParts.leftTop.x + UIParts.blockOffset + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight - 5;
			GameObject gameObject = UICreator.CreateUIObject("Toggle Group", panelObj);
			UICreator.LeftTopPosition(gameObject.GetComponent<RectTransform>(), pos);
			ToggleGroup toggleGroup = gameObject.AddComponent<ToggleGroup>();
			(Toggle toggle, ChaFileDefine.CoordinateType type)[] toggles = new(Toggle, ChaFileDefine.CoordinateType)[0];
			Vector2Int value = Vector2Int.zero;
			foreach (int item in Enumerable.Range(0, chaCtrl.chaFile.coordinate.Length))
			{
				if (0 < item && item % 4 == 0)
				{
					value = new Vector2Int(0, value.y + UIParts.lineHeight - 5);
					pos.y += UIParts.lineHeight - 5;
				}
				string label = ChaUtl.CoordinateTypeName(item);
				Toggle toggle4 = UIParts.RadioButton(gameObject, $"Toggle_Type{item}", label, value);
				toggle4.group = toggleGroup;
				value += Vector2Int.right * (int)(toggle4.GetComponent<RectTransform>().sizeDelta.x + 5f);
				toggles = toggles.Concat<(Toggle, ChaFileDefine.CoordinateType)>(new(Toggle, ChaFileDefine.CoordinateType)[1] { (toggle4, (ChaFileDefine.CoordinateType)item) }).ToArray();
			}
			toggle3.OnValueChangedAsObservable().Subscribe(delegate(bool on)
			{
				optionParam.setCoordinateAtSceneLoad = on;
				Array.ForEach(toggles, delegate((Toggle toggle, ChaFileDefine.CoordinateType type) tuple)
				{
					tuple.toggle.interactable = optionParam.setCoordinateAtSceneLoad;
				});
			});
			SetState((int)optionParam.coordinateType);
			Array.ForEach(toggles, delegate((Toggle toggle, ChaFileDefine.CoordinateType type) tg)
			{
				tg.toggle.OnValueChangedAsObservable().Skip(1).Subscribe(delegate(bool isOn)
				{
					if (isOn && optionParam.coordinateType != tg.type)
					{
						optionParam.coordinateType = tg.type;
					}
				});
			});
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			(Slider slider, RangeSlider rangeSlider) result = UIParts.AddSliderAndRangeSlider("voice", panelObj, pos, chaCtrl.chaFile.parameter.voiceRate, "音声調整(低-高)", delegate(float voiceRate)
			{
				chaCtrl.chaFile.parameter.voiceRate = voiceRate;
			}, 0.4f, 0.6f, adjustButton: true);
			result.rangeSlider.transform.parent.GetComponentInChildren<Button>()?.OnClickAsObservable().Subscribe(delegate
			{
				result.slider.value = Mathf.Clamp(result.slider.value, result.rangeSlider.LowValue, result.rangeSlider.HighValue);
			});
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			pos.x += (int)UIParts.Heading(panelObj, pos, "KKUTS Shader:").preferredWidth + 5;
			UTSManager.Part[] array = new UTSManager.Part[5]
			{
				UTSManager.Part.body,
				UTSManager.Part.face,
				UTSManager.Part.hair,
				UTSManager.Part.Clothes,
				UTSManager.Part.underware
			};
			foreach (UTSManager.Part part in array)
			{
				Toggle toggle5 = UIParts.Checkbox(panelObj, $"Checkbox_{part}", $"{part}", pos, optionParam.utsPartsState[(int)part]);
				toggle5.OnValueChangedAsObservable().Subscribe(delegate(bool on)
				{
					UTSManager.Part[] array3;
					switch (part)
					{
					case UTSManager.Part.face:
					{
						UTSManager.Part[] obj2 = new UTSManager.Part[5]
						{
							UTSManager.Part.face,
							UTSManager.Part.mayuge,
							UTSManager.Part.eyeline,
							UTSManager.Part.sirome,
							UTSManager.Part.hitomi
						};
						obj2[0] = part;
						array3 = obj2;
						break;
					}
					case UTSManager.Part.Clothes:
						array3 = new UTSManager.Part[2]
						{
							part,
							UTSManager.Part.Clothesalpha
						};
						break;
					case UTSManager.Part.underware:
						array3 = new UTSManager.Part[2]
						{
							part,
							UTSManager.Part.underwarealpha
						};
						break;
					default:
						array3 = new UTSManager.Part[1] { part };
						break;
					}
					UTSManager.Part[] array4 = array3;
					foreach (UTSManager.Part part3 in array4)
					{
						optionParam.utsPartsState[(int)part3] = on;
					}
					if (-1 < currentShaderType)
					{
						if (on)
						{
							girlInfo.materialManager.ChangeShaders(optionParam.setKKUTSShaderType, array3);
						}
						else
						{
							girlInfo.materialManager.Restore(array3);
						}
					}
				});
				pos.x += (int)toggle5.GetComponent<RectTransform>().sizeDelta.x + 5;
			}
			pos.x = UIParts.leftTop.x + UIParts.blockOffset;
			pos.y += UIParts.lineHeight;
			Vector2Int scrollLeftTopPos = new Vector2Int(UIParts.leftTop.x, pos.y + UIParts.lineHeight);
			GameObject graphicDataControl = null;
			UTSManager.ShaderType[] obj = new UTSManager.ShaderType[3]
			{
				UTSManager.ShaderType.UTS,
				UTSManager.ShaderType.UTSTESS,
				UTSManager.ShaderType.USS
			};
			Dictionary<UTSManager.ShaderType, Button> buttonDic = new Dictionary<UTSManager.ShaderType, Button>();
			UTSManager.ShaderType[] array2 = obj;
			foreach (UTSManager.ShaderType type in array2)
			{
				Button button5 = UIParts.Button(panelObj, $"{type}", pos);
				buttonDic.Add(type, button5);
				button5.OnClickAsObservable().Subscribe(delegate
				{
					optionParam.setKKUTSShaderType = type;
					girlInfo.materialManager.ChangeAllShaders(type, optionParam.utsPartsState);
					UniTask.Void(async delegate
					{
						await UniTask.NextFrame();
						if (ConfigManager.Config.privateUse)
						{
							girlInfo.materialManager.propertyRPDic[type].Preset();
						}
						girlInfo.materialManager.propertyRPDic[type].CreateControl(panelObj, scrollLeftTopPos);
						SetActiveScrollPanel(type);
					});
				});
				pos.x += (int)button5.GetComponent<RectTransform>().sizeDelta.x + 5;
			}
			graphicDataControl = GraphicDataControl(panelObj, scrollLeftTopPos, chaCtrl);
			if (optionParam.setKKUTSShaderAtSceneLoad)
			{
				girlInfo.materialManager.propertyRPDic[optionParam.setKKUTSShaderType]?.CreateControl(panelObj, scrollLeftTopPos);
				SetActiveScrollPanel(optionParam.setKKUTSShaderType);
			}
			pos.x += 10;
			Toggle check = UIParts.Checkbox(panelObj, "Checkbox_SetKKUTSShader", "シーン読み込み時に設定する", pos, optionParam.setKKUTSShaderAtSceneLoad);
			check.OnValueChangedAsObservable().Subscribe(delegate(bool on)
			{
				optionParam.setKKUTSShaderAtSceneLoad = on;
			});
			toggle.OnValueChangedAsObservable().Subscribe(delegate(bool on)
			{
				check.interactable = on;
			}).AddTo(check);
			pos.x = (int)panelRT.sizeDelta.x;
			Button button6 = UIParts.Button(panelObj, "Reset", pos);
			RectTransform component5 = button6.GetComponent<RectTransform>();
			pos += Vector2Int.left * (int)(component5.sizeDelta.x + 10f);
			UICreator.LeftTopPosition(component5, pos);
			button6.OnClickAsObservable().Subscribe(delegate
			{
				girlInfo.materialManager.Restore();
				SetActiveScrollPanel((UTSManager.ShaderType)(-1));
			});
			if (null != GVar.HFlag)
			{
				pos.y = (int)(panelRT.rect.height - (float)UIParts.lineHeight - (float)(UIParts.blockOffset / 2));
				pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
				pos.x += (int)UIParts.Heading(panelObj, pos, "Male:").preferredWidth + 5;
				array = new UTSManager.Part[5]
				{
					UTSManager.Part.body,
					UTSManager.Part.face,
					UTSManager.Part.hair,
					UTSManager.Part.Clothes,
					UTSManager.Part.dankon
				};
				foreach (UTSManager.Part part2 in array)
				{
					Toggle toggle6 = UIParts.Checkbox(panelObj, $"Checkbox_{part2}", $"{part2}", pos, tcmSettings.setMaleKKUTSPartsState[(int)part2]);
					toggle6.OnValueChangedAsObservable().Subscribe(delegate(bool on)
					{
						UTSManager.Part[] array3;
						switch (part2)
						{
						case UTSManager.Part.face:
						{
							UTSManager.Part[] obj3 = new UTSManager.Part[5]
							{
								UTSManager.Part.face,
								UTSManager.Part.mayuge,
								UTSManager.Part.eyeline,
								UTSManager.Part.sirome,
								UTSManager.Part.hitomi
							};
							obj3[0] = part2;
							array3 = obj3;
							break;
						}
						case UTSManager.Part.Clothes:
						{
							UTSManager.Part[] obj2 = new UTSManager.Part[4]
							{
								UTSManager.Part.face,
								UTSManager.Part.Clothesalpha,
								UTSManager.Part.underware,
								UTSManager.Part.underwarealpha
							};
							obj2[0] = part2;
							array3 = obj2;
							break;
						}
						default:
							array3 = new UTSManager.Part[1] { part2 };
							break;
						}
						UTSManager.Part[] array4 = array3;
						foreach (UTSManager.Part part3 in array4)
						{
							tcmSettings.setMaleKKUTSPartsState[(int)part3] = on;
						}
						tcmSettings.Save();
						if (MaleShader.CanToggleMaleShader && null != GVar.HFlag?.player?.chaCtrl)
						{
							if (on)
							{
								Singleton<SharedData>.Instance?.MaleUTSManager?.ChangeShaders(UTSManager.ShaderType.UTS, array3);
							}
							else
							{
								Singleton<SharedData>.Instance?.MaleUTSManager?.Restore(array3);
							}
						}
					});
					pos.x += (int)toggle6.GetComponent<RectTransform>().sizeDelta.x + 5;
				}
				pos.x += 5;
				UIParts.Checkbox(panelObj, "Checkbox_SetMaleKKUTSShader", "シーン読み込み時に設定する", pos, tcmSettings.setMaleKKUTSShaderAtSceneLoad).OnValueChangedAsObservable().Subscribe(delegate(bool on)
				{
					tcmSettings.setMaleKKUTSShaderAtSceneLoad = on;
					tcmSettings.Save();
				});
				pos.y += UIParts.lineHeight;
			}
			return panelObj;
			void Line()
			{
				UIParts.Line(panelObj, new Vector2Int(UIParts.leftTop.x, pos.y) - Vector2Int.up * (UIParts.blockOffset / 2 + 3), (int)panelRT.sizeDelta.x - 20);
			}
			void PrevNext(int delta)
			{
				int num7 = dropdown.value;
				if (-1 < num7)
				{
					num7 += delta;
				}
				if (0 > num7)
				{
					num7 = dropdown.options.Count - 1;
				}
				else if (dropdown.options.Count <= num7)
				{
					num7 = 0;
				}
				dropdown.value = num7;
			}
			string SaveDataSummary(ChaBody chaBody2)
			{
				string text3 = chaBody2.fullname + ", " + chaBody2.height.ToString("0.0") + "cm, " + chaBody2.bustSize.ToString("0.0") + "cm(" + chaBody2.bustSizeName + ")";
				return text3 + Environment.NewLine + chaBody2.charaFileName + ", " + chaBody2.dateSaved;
			}
			void SetActiveScrollPanel(UTSManager.ShaderType selectedType)
			{
				currentShaderType = (int)selectedType;
				foreach (UTSManager.ShaderType key in buttonDic.Keys)
				{
					girlInfo.materialManager?.propertyRPDic[key]?.SetActivePanel(selectedType == key);
					Text text3 = buttonDic[key]?.GetComponentInChildren<Text>();
					if (null != text3)
					{
						text3.color = ((selectedType == key) ? Color.blue : UICreator.s_TextColor);
					}
				}
				graphicDataControl?.SetActive((UTSManager.ShaderType)(-1) == selectedType);
			}
			void SetState(int num7)
			{
				int index = 0;
				Array.ForEach(toggles, delegate((Toggle toggle, ChaFileDefine.CoordinateType type) tg)
				{
					tg.toggle.isOn = num7 == index++;
				});
			}
		}

		public static GameObject GraphicDataControl(GameObject parentObj, Vector2Int pos, ChaControl chaCtrl)
		{
			Image image = UICreator.CreateInsidePanel(parentObj, pos);
			if (null != GVar.HFlag)
			{
				image.rectTransform.sizeDelta -= Vector2.up * (UIParts.lineHeight + 10);
				image.rectTransform.localPosition += Vector3.up * (UIParts.lineHeight + 10) / 2f;
			}
			GameObject gameObject = image.gameObject;
			pos = UIParts.leftTop;
			GraphicSystem graphicData = Manager.Config.GraphicData;
			Text text = UIParts.Heading(gameObject, pos, "Shading:");
			pos.x += (int)text.preferredWidth + 5;
			GameObject gameObject2 = UICreator.CreateUIObject("Toggle Group ShaderType", gameObject);
			UICreator.LeftTopPosition(gameObject2.GetComponent<RectTransform>(), pos);
			ToggleGroup toggleGroup = gameObject2.AddComponent<ToggleGroup>();
			(string, int)[] array = new(string, int)[2]
			{
				("A", 0),
				("B", 1)
			};
			Vector2Int zero = Vector2Int.zero;
			foreach (int item in Enumerable.Range(0, array.Length))
			{
				int type = array[item].Item2;
				Toggle toggle = UIParts.RadioButton(gameObject2, "Toggle_" + array[item].Item1, array[item].Item1, zero);
				toggle.group = toggleGroup;
				zero += Vector2Int.right * (int)toggle.GetComponent<RectTransform>().sizeDelta.x;
				(from isOn in toggle.OnValueChangedAsObservable().Skip(1)
					where isOn
					select isOn).Subscribe(delegate
				{
					graphicData.shaderType = type;
				});
				toggle.isOn = graphicData.shaderType == type;
			}
			pos.x += zero.x;
			Text text2 = UIParts.Heading(gameObject, pos, "Shadow Type:");
			pos.x += (int)text2.preferredWidth + 5;
			Dropdown dropdown = UICreator.CreateDropdown(gameObject);
			RectTransform component = dropdown.GetComponent<RectTransform>();
			component.sizeDelta += Vector2.right * 20f;
			UICreator.LeftTopPosition(component, pos);
			Dictionary<int, ListInfoBase> dictInfo = chaCtrl.lstCtrl.GetCategoryInfo(ChaListDefine.CategoryNo.mt_ramp);
			List<int> lstRampId = dictInfo.Select(delegate(KeyValuePair<int, ListInfoBase> dict)
			{
				KeyValuePair<int, ListInfoBase> keyValuePair = dict;
				return keyValuePair.Value.Id;
			}).ToList();
			int index = 0;
			List<string> source = (from id in lstRampId
				select dictInfo[id].Name into op
				select $"{++index}/{dictInfo.Keys.Count} {op}").ToList();
			dropdown.options.Clear();
			dropdown.options.AddRange(source.Select((string op) => new Dropdown.OptionData(op)));
			dropdown.value = lstRampId.IndexOf(graphicData.rampId);
			dropdown.OnValueChangedAsObservable().Skip(1).Subscribe(delegate(int value)
			{
				graphicData.rampId = lstRampId[value];
				if (Character.chaListCtrl.GetFilePath(ChaListDefine.CategoryNo.mt_ramp, graphicData.rampId, ChaListDefine.KeyType.MainTexAB, ChaListDefine.KeyType.MainTex, out var bundle, out var asset) && !string.IsNullOrWhiteSpace(bundle) && "0" != bundle && !string.IsNullOrWhiteSpace(asset) && "0" != asset)
				{
					Texture2D texture2D = CommonLib.LoadAsset<Texture2D>(bundle, asset);
					if (null != texture2D)
					{
						ChaShader.ChangeRampTexture(texture2D);
					}
				}
			});
			pos.x += (int)dropdown.GetComponent<RectTransform>().sizeDelta.x + 5;
			Button button = UIParts.Button(gameObject, "-", 28f, pos);
			button.OnClickAsObservable().Subscribe(delegate
			{
				PrevNext(-1);
			});
			pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 2;
			UIParts.Button(gameObject, "+", 28f, pos).OnClickAsObservable().Subscribe(delegate
			{
				PrevNext(1);
			});
			int num = 0;
			Text text3 = UIParts.Heading(parentObj, Vector2Int.zero, "Outline Thickness: ");
			num = (int)text3.preferredWidth;
			UnityEngine.Object.Destroy(text3.gameObject);
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight;
			UIParts.SliderFloat(gameObject, pos, 1f - graphicData.shadowDepth, 1f - ChaShader.defShadowDepth, "Shadow Density", num, delegate(float val)
			{
				graphicData.shadowDepth = 1f - val;
				ChaShader.ChangeAmbientShaodwColor(graphicData.shadowDepth);
			});
			pos.y += UIParts.lineHeight;
			UIParts.SliderFloat(gameObject, pos, graphicData.lineDepth, ChaShader.defLineDepth, "Outline Density", num, delegate(float val)
			{
				graphicData.lineDepth = val;
				ChaShader.ChangeLineColor(graphicData.lineDepth);
			});
			pos.y += UIParts.lineHeight;
			UIParts.SliderFloat(gameObject, pos, graphicData.lineWidth, ChaShader.defLineWidth, "Outline Thickness", num, delegate(float val)
			{
				graphicData.lineWidth = val;
				ChaShader.ChangeLineWidth(graphicData.lineWidth);
			});
			return gameObject;
			void PrevNext(int delta)
			{
				int num2 = dropdown.value;
				if (-1 < num2)
				{
					num2 += delta;
				}
				if (0 > num2)
				{
					num2 = lstRampId.Count - 1;
				}
				else if (lstRampId.Count <= num2)
				{
					num2 = 0;
				}
				dropdown.value = num2;
			}
		}

		public GameObject FacePanel(GameObject parentObj, Vector2Int pos)
		{
			RectTransform panelRT = UICreator.CreateInsidePanel(parentObj, pos).rectTransform;
			GameObject panelObj = panelRT.gameObject;
			ChaFileControl defChaInfo = Singleton<SharedData>.Instance.DefChaInfo;
			GirlInfo.InitialBodyParam initialBodyParam = Singleton<SharedData>.Instance.GirlInfo(chaCtrl).initialBodyParam;
			ChaFileMakeup makeup = (chaCtrl.nowCoordinate.enableMakeup ? chaCtrl.nowCoordinate.makeup : chaCtrl.fileFace.baseMakeup);
			ChaFileFace currentFace = chaCtrl.fileFace;
			pos = UIParts.leftTop;
			pos.x = UIParts.leftTop.x;
			CategoryScrollControl categoryScrollControl = new CategoryScrollControl(ChaListDefine.CategoryNo.mt_cheek, makeup.cheekId, defChaInfo.custom.face.baseMakeup.cheekId, stars, delegate(int id)
			{
				makeup.cheekId = id;
				chaCtrl.AddUpdateCMFaceTexFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				if (ConfigManager.Config.privateUse)
				{
					makeup.cheekColor = defChaInfo.custom.face.baseMakeup.cheekColor.ChangeAlpha(defChaInfo.custom.face.baseMakeup.cheekColor.a - 0.3f);
					chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				}
				chaCtrl.CreateFaceTexture();
				chaCtrl.SetFaceBaseMaterial();
			});
			categoryScrollControl.Create(panelObj, pos);
			pos.y += (int)categoryScrollControl.scrollRT.sizeDelta.y + UIParts.lineHeight + 10;
			Button[] array = new Button[0];
			if (ConfigManager.Config.privateUse)
			{
				Vector2Int value = pos + Vector2Int.down * UIParts.lineHeight;
				value.x = (int)panelRT.sizeDelta.x;
				Button button = UIParts.Button(panelObj, "Preset1", value);
				RectTransform component = button.GetComponent<RectTransform>();
				component.localPosition += Vector3.left * (component.sizeDelta.x + (float)UIParts.leftTop.x);
				array = array.Concat(new Button[1] { button }).ToArray();
				RectTransform component2 = array.Last().GetComponent<RectTransform>();
				Button button2 = UIParts.Button(panelObj, "Preset2", Vector2Int.zero);
				button2.transform.localPosition = component2.localPosition;
				component2.localPosition += Vector3.left * (button2.GetComponent<RectTransform>().rect.width + 10f);
				array = array.Concat(new Button[1] { button2 }).ToArray();
			}
			Text text = UIParts.Heading(panelObj, pos, "チークの色:", TextAnchor.UpperRight);
			pos.x += (int)text.rectTransform.sizeDelta.x + 5;
			UIParts.HSVButtons hsvButtons = new UIParts.HSVButtons(panelObj, pos, makeup.cheekColor, initialBodyParam.CheekColor, defChaInfo.custom.face.baseMakeup.cheekColor, enableAlpha: true);
			hsvButtons.OnChangeColorAsObservable.Subscribe(delegate(Color color)
			{
				makeup.cheekColor = color;
				chaCtrl.AddUpdateCMFaceTexFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				chaCtrl.CreateFaceTexture();
				chaCtrl.SetFaceBaseMaterial();
			});
			if (array.Length != 0)
			{
				array[0].OnClickAsObservable().Subscribe(delegate
				{
					hsvButtons.Color = new Color(1f, 0.701f, 0.701f, 0.634f);
				});
			}
			if (1 < array.Length)
			{
				array[1].OnClickAsObservable().Subscribe(delegate
				{
					hsvButtons.Color = defChaInfo.custom.face.baseMakeup.cheekColor.ChangeAlpha(defChaInfo.custom.face.baseMakeup.cheekColor.a - 0.3f);
				});
			}
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			pos.x = UIParts.leftTop.x;
			CategoryScrollControl categoryScrollControl2 = new CategoryScrollControl(ChaListDefine.CategoryNo.mt_nose, currentFace.noseId, defChaInfo.custom.face.noseId, stars, delegate(int id)
			{
				currentFace.noseId = id;
				chaCtrl.ChangeSettingNose();
			});
			categoryScrollControl2.Create(panelObj, pos);
			pos.y += (int)categoryScrollControl2.scrollRT.sizeDelta.y + UIParts.lineHeight + UIParts.blockOffset;
			Line();
			return panelObj;
			void Line()
			{
				UIParts.Line(panelObj, new Vector2Int(UIParts.leftTop.x, pos.y) - Vector2Int.up * (UIParts.blockOffset / 2 + 3), (int)panelRT.sizeDelta.x - 20);
			}
		}

		public GameObject TestPanel(GameObject parentObj, Vector2Int pos)
		{
			_ = chaCtrl.fileBody;
			RectTransform panelRT = UICreator.CreateInsidePanel(parentObj, pos).rectTransform;
			GameObject panelObj = panelRT.gameObject;
			pos = UIParts.leftTop;
			Button button = UIParts.Button(panelObj, "ChangeHead", pos);
			button.OnClickAsObservable().Subscribe(delegate
			{
				chaCtrl?.ChangeHead(forceChange: true);
			});
			pos.x += (int)button.GetComponent<RectTransform>().rect.width + 10;
			Button button2 = UIParts.Button(panelObj, "SimpleDialog", pos);
			button2.OnClickAsObservable().Subscribe(delegate
			{
				UIParts.SimpleDialog();
			});
			pos.x += (int)button2.GetComponent<RectTransform>().rect.width + 10;
			Button button3 = UIParts.Button(panelObj, "Output Body & Face Tex", pos);
			button3.OnClickAsObservable().Subscribe(delegate
			{
				RenderTexture renderTexture = (RenderTexture)typeof(CustomTextureControl).GetField("createTex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlBody);
				Utl.LogOutput($"customTexCtrlBody.createTex: {renderTexture.name}, {renderTexture.GetInstanceID()}");
				Texture texture = (Texture)typeof(CustomTextureControl).GetField("texMain", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlBody);
				Utl.LogOutput($"customTexCtrlBody.texMain: {texture.name}, {texture.GetInstanceID()}");
				RenderTexture renderTexture2 = (RenderTexture)typeof(CustomTextureControl).GetField("createTex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlFace);
				Utl.LogOutput($"customTexCtrlFace.createTex: {renderTexture2.name}, {renderTexture2.GetInstanceID()}");
				Texture texture2 = (Texture)typeof(CustomTextureControl).GetField("texMain", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlFace);
				Utl.LogOutput($"customTexCtrlFace.texMain: {texture2.name}, {texture2.GetInstanceID()}");
			});
			pos.x += (int)button3.GetComponent<RectTransform>().rect.width + 10;
			Button button4 = UIParts.Button(panelObj, "Toggle Cheek", pos);
			button4.OnClickAsObservable().Subscribe(delegate
			{
				ChaFileMakeup chaFileMakeup = (chaCtrl.nowCoordinate.enableMakeup ? chaCtrl.nowCoordinate.makeup : chaCtrl.fileFace.baseMakeup);
				chaFileMakeup.cheekId = ((0 >= chaFileMakeup.cheekId) ? 2 : 0);
				chaCtrl.AddUpdateCMFaceTexFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				if (0 < chaFileMakeup.cheekId)
				{
					chaFileMakeup.cheekColor = new Color(1f, 0.701f, 0.701f, 0.634f);
					chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				}
				chaCtrl.CreateFaceTexture();
				chaCtrl.SetFaceBaseMaterial();
			});
			pos.x += (int)button4.GetComponent<RectTransform>().rect.width + 10;
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			Text text = UIParts.Heading(panelObj, pos, "Not Hide Map Object:");
			pos.x += (int)text.preferredWidth + 5;
			Array.ForEach(CameraCoverMap.notHideMapObjs, delegate(CameraCoverMap.NotHideMapObj nhmo)
			{
				Toggle toggle = UIParts.Checkbox(panelObj, "Checkbox_" + nhmo.name, nhmo.name ?? "", pos, nhmo.notHide);
				toggle.OnValueChangedAsObservable().Subscribe(delegate(bool on)
				{
					nhmo.notHide = on;
				});
				pos.x += (int)toggle.GetComponent<RectTransform>().sizeDelta.x + 5;
			});
			pos.x = UIParts.leftTop.x + UIParts.blockOffset / 2;
			pos.y += UIParts.lineHeight + UIParts.blockOffset;
			Line();
			return panelObj;
			void Line()
			{
				UIParts.Line(panelObj, new Vector2Int(UIParts.leftTop.x, pos.y) - Vector2Int.up * (UIParts.blockOffset / 2 + 3), (int)panelRT.sizeDelta.x - 20);
			}
		}

		private static void AccessoryScroll(ChaControl chaCtrl, GameObject panelObj, List<ChaBody.AccessoryState> accessoryStateList, Vector2Int pos, int width = 420, int height = 420)
		{
			ScrollRect scroll = UICreator.CreateScrollView(panelObj);
			RectTransform scrollRT = scroll.GetComponent<RectTransform>();
			scrollRT.sizeDelta = new Vector2Int(width, height);
			UICreator.LeftTopPosition(scrollRT, pos);
			VerticalLayoutGroup vlg = scroll.content.GetComponent<VerticalLayoutGroup>();
			vlg.padding = new RectOffset(10, 0, 10, 10);
			vlg.childAlignment = TextAnchor.UpperLeft;
			vlg.childControlWidth = false;
			vlg.childControlHeight = false;
			vlg.childForceExpandWidth = false;
			vlg.childForceExpandHeight = false;
			vlg.spacing = 0f;
			ShowAccessory().Forget();
			Hooks.ChaControl_ReloadOnlyClothes_PostfixAsObservable.Subscribe(delegate
			{
				ShowAccessory("Reload").Forget();
			}).AddTo(scroll);
			string AccessoryName(int slotNo)
			{
				return $"{slotNo + 1:00} {chaCtrl.infoAccessory[slotNo]?.Name ?? $"(アクセサリ{slotNo + 1})"}";
			}
			async UniTaskVoid ShowAccessory(string msg = "")
			{
				foreach (Transform item in scroll.content.Children())
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
				await UniTask.NextFrame();
				int[] array = (from slotNo2 in Enumerable.Range(0, chaCtrl.fileStatus.showAccessory.Length)
					where chaCtrl.IsAccessory(slotNo2)
					select slotNo2).ToArray();
				if (array != null && array.Length != 0)
				{
					Toggle toggle = UIParts.Checkbox(scroll.gameObject);
					Text text = toggle.GetComponentInChildren<Text>();
					int num = (int)Mathf.Max(array.Select(delegate(int slotNo2)
					{
						text.text = AccessoryName(slotNo2);
						return text.preferredWidth;
					}).ToArray());
					num += (int)text.rectTransform.offsetMin.x + 10;
					UnityEngine.Object.Destroy(toggle.gameObject);
					int width2 = (int)(scrollRT.rect.width - ((float)(vlg.padding.left + vlg.padding.right) + scroll.verticalScrollbar.handleRect.rect.width));
					int blockOffset = UIParts.blockOffset;
					Vector2Int zero = Vector2Int.zero;
					int[] array2 = array;
					foreach (int slotNo in array2)
					{
						GameObject obj = UIParts.CreateBGObject($"Accessory_{slotNo + 1}", scroll.content.gameObject, zero, width2, blockOffset);
						obj.GetComponent<RectTransform>();
						zero.y += blockOffset;
						Vector2Int vector2Int = Vector2Int.down * 6;
						Toggle toggle2 = UIParts.Checkbox(obj, $"Checkbox_{slotNo + 1}", AccessoryName(slotNo), vector2Int, chaCtrl.fileStatus.showAccessory[slotNo]);
						vector2Int += Vector2Int.right * num;
						ChaFileAccessory.PartsInfo partsInfo = chaCtrl.nowCoordinate.accessory.parts[slotNo];
						UIParts.Heading(heading: string.Format("{0}, {1}({2})", partsInfo.id, ChaListDefine.GetCategoryName(partsInfo.type).Replace("アクセサリ", string.Empty), partsInfo.type) ?? "", panelObj: toggle2.gameObject, pos: vector2Int);
						toggle2.OnValueChangedAsObservable().Subscribe(delegate(bool on)
						{
							chaCtrl.fileStatus.showAccessory[slotNo] = on;
							ChaBody.AccessoryState aState = new ChaBody.AccessoryState(chaCtrl, slotNo);
							ChaBody.AccessoryState accessoryState = accessoryStateList.Find((ChaBody.AccessoryState state) => aState.CompareTo(state) == 0);
							if (accessoryState != null)
							{
								accessoryState.show = on;
							}
							else
							{
								accessoryStateList.Add(aState);
							}
						});
						obj.AddComponent<ObjectBlinkTrigger>().Setup(chaCtrl.objAccessory[slotNo]);
						obj.AddComponent<DisplayObjectInfo>().Setup(chaCtrl.objAccessory[slotNo], "● " + AccessoryName(slotNo));
					}
					scroll.content.sizeDelta = new Vector2(scroll.content.sizeDelta.x, zero.y + (vlg.padding.top + vlg.padding.bottom));
				}
			}
		}
	}
}
