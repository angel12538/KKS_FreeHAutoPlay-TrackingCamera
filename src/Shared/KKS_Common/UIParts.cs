using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using InputAsRx.Triggers;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace KKS_Common
{
	internal class UIParts
	{
		public class DragPanel : MonoBehaviour, IDragHandler, IEventSystemHandler
		{
			public void OnDrag(PointerEventData e)
			{
				base.transform.position += new Vector3(e.delta.x, e.delta.y, 0f);
			}
		}

		private class ContentEventListener : MonoBehaviour, IDragHandler, IEventSystemHandler
		{
			private CameraControl_Ver2 camCtrl;

			private void Start()
			{
				camCtrl = Camera.main.GetComponent<CameraControl_Ver2>();
			}

			private void OnDestroy()
			{
				if (null != camCtrl)
				{
					camCtrl.NoCtrlCondition = () => false;
				}
			}

			public void OnPointerClick(PointerEventData eventData)
			{
				EventProc(MethodBase.GetCurrentMethod().Name);
			}

			public void OnPointerDown(PointerEventData eventData)
			{
				EventProc(MethodBase.GetCurrentMethod().Name);
			}

			public void OnPointerUp(PointerEventData eventData)
			{
				EventProc(MethodBase.GetCurrentMethod().Name);
			}

			public void OnDrag(PointerEventData eventData)
			{
				EventProc(MethodBase.GetCurrentMethod().Name);
			}

			public void OnDrop(PointerEventData eventData)
			{
				EventProc(MethodBase.GetCurrentMethod().Name);
			}

			private void EventProc(string methodName)
			{
				if (null != camCtrl)
				{
					camCtrl.NoCtrlCondition = () => true;
				}
			}
		}

		public class RawImageHoverComponent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
		{
			private RawImage image;

			private Color enterColor;

			private Color exitColor;

			public Color EnterColor
			{
				get
				{
					return enterColor;
				}
				set
				{
					enterColor = value;
				}
			}

			public Color ExitColor
			{
				get
				{
					return exitColor;
				}
				set
				{
					exitColor = value;
				}
			}

			private RawImageHoverComponent()
			{
				image = null;
				enterColor = Color.red.ChangeAlpha(0.7f);
				exitColor = Color.white.ChangeAlpha(0.7f);
			}

			private void Start()
			{
				image = GetComponent<RawImage>();
				if (null != image)
				{
					image.color = exitColor;
				}
			}

			private void SetColor(Color enter, Color exit)
			{
				enterColor = enter;
				exitColor = exit;
			}

			public void OnPointerEnter(PointerEventData eventData)
			{
				if (!(null == image))
				{
					image.color = enterColor;
				}
			}

			public void OnPointerExit(PointerEventData eventData)
			{
				if (!(null == image))
				{
					image.color = exitColor;
				}
			}
		}

		public class ImageHoverComponent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
		{
			private Image image;

			private Color enterColor;

			private Color exitColor;

			public Color EnterColor
			{
				get
				{
					return enterColor;
				}
				set
				{
					enterColor = value;
				}
			}

			public Color ExitColor
			{
				get
				{
					return exitColor;
				}
				set
				{
					exitColor = value;
				}
			}

			private ImageHoverComponent()
			{
				image = null;
				enterColor = Color.red.ChangeAlpha(0.7f);
				exitColor = Color.white.ChangeAlpha(0.7f);
			}

			private void Start()
			{
				image = GetComponent<Image>();
				if (null != image)
				{
					image.color = exitColor;
				}
			}

			private void SetColor(Color enter, Color exit)
			{
				enterColor = enter;
				exitColor = exit;
			}

			public void OnPointerEnter(PointerEventData eventData)
			{
				if (!(null == image))
				{
					image.color = enterColor;
				}
			}

			public void OnPointerExit(PointerEventData eventData)
			{
				if (!(null == image))
				{
					image.color = exitColor;
				}
			}
		}

		public class CloseBoxClickComponent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
		{
			public Action clickAction;

			private RawImage image;

			private void Start()
			{
				image = GetComponent<RawImage>();
			}

			public void OnPointerClick(PointerEventData eventData)
			{
				clickAction?.Invoke();
			}

			public void OnPointerEnter(PointerEventData eventData)
			{
				if (!(null == image))
				{
					image.color = new Color(Color.red.r, Color.red.g, Color.red.b, 0.7f);
				}
			}

			public void OnPointerExit(PointerEventData eventData)
			{
				if (!(null == image))
				{
					image.color = new Color(Color.white.r, Color.white.g, Color.white.b, 0.7f);
				}
			}
		}

		public class HSVButtons
		{
			private Subject<Color> m_Subject;

			private Color color;

			private Color initialColor;

			private Color defaultColor;

			private Vector2Int pos;

			private Text text;

			private InputField[] fields;

			private RawImage image;

			private float alpha;

			private bool enableAlpha;

			public IObservable<Color> OnChangeColorAsObservable => m_Subject;

			public Color Color
			{
				get
				{
					return color;
				}
				set
				{
					Utl.LogOutput($"color: {color} => {value}");
					if (color != value)
					{
						color = value;
						if (alpha != color.a)
						{
							alpha = color.a;
						}
						fields[0].text = HSV.H.ToString("0.00");
						fields[1].text = HSV.S.ToString("0.00");
						fields[2].text = HSV.V.ToString("0.00");
						if (enableAlpha)
						{
							fields[3].text = color.a.ToString("0.00");
						}
						image.color = color;
						m_Subject.OnNext(color);
					}
				}
			}

			public HSV HSV => HSV.ToHSV(color);

			public Vector2Int Pos => pos;

			private HSVButtons()
			{
				m_Subject = new Subject<Color>();
				fields = new InputField[0];
			}

			public HSVButtons(GameObject parentObj, Vector2Int pos, Color color, Color initialColor, Color defaultColor, bool enableAlpha = false)
				: this()
			{
				this.pos = pos;
				this.color = color;
				alpha = color.a;
				this.initialColor = initialColor;
				this.defaultColor = defaultColor;
				this.enableAlpha = enableAlpha;
				Init(parentObj);
			}

			private void Init(GameObject parentObj)
			{
				image = UICreator.CreateRawImage(parentObj);
				image.rectTransform.sizeDelta = new Vector2(28f, 30f);
				UICreator.LeftTopPosition(image.rectTransform, pos);
				Texture2D texture2D = new Texture2D((int)image.rectTransform.sizeDelta.x, (int)image.rectTransform.sizeDelta.y);
				texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.STOP)));
				image.texture = texture2D;
				image.color = color;
				pos.x += (int)image.rectTransform.sizeDelta.x + 3;
				string[] array = new string[3] { "H", "S", "V" };
				if (enableAlpha)
				{
					array = array.Concat(new string[1] { "A" }).ToArray();
				}
				string[] array2 = array;
				foreach (string label in array2)
				{
					text = Heading(parentObj, pos, label);
					pos.x += (int)text.rectTransform.sizeDelta.x + 5;
					float num = 0f;
					switch (label[0])
					{
					case 'H':
						num = HSV.H;
						break;
					case 'S':
						num = HSV.S;
						break;
					case 'V':
						num = HSV.V;
						break;
					case 'A':
						num = color.a;
						break;
					}
					InputField field = UICreator.CreateInputField(parentObj);
					RectTransform component = field.GetComponent<RectTransform>();
					component.sizeDelta += Vector2.left * (component.sizeDelta.x - 50f);
					UICreator.LeftTopPosition(component, pos);
					field.contentType = InputField.ContentType.DecimalNumber;
					field.text = num.ToString("0.00");
					pos.x += (int)component.sizeDelta.x + 2;
					float delta = 0.01f;
					Button button = Button(parentObj, "-", 28f, pos);
					button.OnClickAsObservable().Subscribe(delegate
					{
						OnClick(0f - delta);
					});
					pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 2;
					Button button2 = Button(parentObj, "+", 28f, pos);
					button2.OnClickAsObservable().Subscribe(delegate
					{
						OnClick(delta);
					});
					pos.x += (int)button2.GetComponent<RectTransform>().sizeDelta.x + 5;
					field.OnEndEditAsObservable().Subscribe(delegate(string v)
					{
						HSV hSV = HSV;
						float num2 = 0f;
						switch (label[0])
						{
						case 'H':
							num2 = hSV.H;
							break;
						case 'S':
							num2 = hSV.S;
							break;
						case 'V':
							num2 = hSV.V;
							break;
						case 'A':
							num2 = color.a;
							break;
						}
						if (float.TryParse(v, out var result))
						{
							switch (label[0])
							{
							case 'H':
								Color = Color.HSVToRGB(Mathf.Clamp01(result), hSV.S, hSV.V).ChangeAlpha(alpha);
								break;
							case 'S':
								Color = Color.HSVToRGB(hSV.H, Mathf.Clamp01(result), hSV.V).ChangeAlpha(alpha);
								break;
							case 'V':
								Color = Color.HSVToRGB(hSV.H, hSV.S, Mathf.Clamp01(result)).ChangeAlpha(alpha);
								break;
							case 'A':
								Color = color.ChangeAlpha(Mathf.Clamp01(result));
								break;
							}
							num2 = result;
						}
						else
						{
							field.text = num2.ToString("0.00");
						}
					});
					fields = fields.Concat(new InputField[1] { field }).ToArray();
					void OnClick(float d)
					{
						d *= (Input.GetKey(KeyCode.LeftShift) ? 10f : (Input.GetKey(KeyCode.LeftControl) ? 5f : 1f));
						switch (label[0])
						{
						case 'H':
							Color = HSVControlH(color, d).ChangeAlpha(alpha);
							break;
						case 'S':
							Color = HSVControlS(color, d).ChangeAlpha(alpha);
							break;
						case 'V':
							Color = HSVControlV(color, d).ChangeAlpha(alpha);
							break;
						case 'A':
							Color = color.ChangeAlpha(Mathf.Clamp01(alpha + d));
							break;
						}
					}
				}
				Button button3 = Button(parentObj, "R", 28f, pos);
				button3.OnClickAsObservable().Subscribe(delegate
				{
					Color = initialColor;
				});
				pos.x += (int)button3.GetComponent<RectTransform>().sizeDelta.x + 2;
				Button button4 = Button(parentObj, "D", 28f, pos);
				button4.OnClickAsObservable().Subscribe(delegate
				{
					Color = defaultColor;
				});
				pos.x += (int)button4.GetComponent<RectTransform>().sizeDelta.x;
			}
		}

		public class UIFocusController : MonoBehaviour
		{
			public enum SelectedChangeMethod
			{
				ByTabKey,
				ByArrowKey,
				ByUpDownKeyLikeTabKey,
				ByRightLeftKeyLikeTabKey,
				ByReverseUpDownKeyLikeTabKey,
				ByReverseRightLeftKeyLikeTabKey
			}

			public SelectedChangeMethod selectedchangemethod;

			private List<Selectable> SelectableList = new List<Selectable>();

			private EventSystem eventsystem;

			private void Awake()
			{
				Selectable[] componentsInChildren = GetComponentsInChildren<Selectable>();
				foreach (Selectable item in componentsInChildren)
				{
					SelectableList.Add(item);
				}
				eventsystem = EventSystem.current;
			}

			private void ChangeSelectedByTabKey(bool Tab, bool S_Tab)
			{
				if (!(Tab | S_Tab))
				{
					return;
				}
				int num = SelectableList.Count((Selectable s) => s != null && s.IsActive());
				if (num <= 1)
				{
					return;
				}
				GameObject currentSelectedGameObject = eventsystem.currentSelectedGameObject;
				if (currentSelectedGameObject == null)
				{
					return;
				}
				Selectable selected = currentSelectedGameObject.GetComponent<Selectable>();
				int num2 = SelectableList.FindIndex((Selectable s) => s.Equals(selected));
				if (S_Tab)
				{
					int num3 = 0;
					int num4 = num2 - 1;
					while (num3 < num)
					{
						if (num4 < 0)
						{
							num4 = SelectableList.Count - 1;
						}
						if (SelectableList[num4] != null && SelectableList[num4].IsActive())
						{
							SelectableList[num4].Select();
							break;
						}
						num3++;
						num4--;
					}
				}
				else
				{
					if (!Tab)
					{
						return;
					}
					int num5 = 0;
					int num6 = num2 + 1;
					while (num5 < num)
					{
						if (num6 >= SelectableList.Count)
						{
							num6 = 0;
						}
						if (SelectableList[num6] != null && SelectableList[num6].IsActive())
						{
							SelectableList[num6].Select();
							break;
						}
						num5++;
						num6++;
					}
				}
			}

			private void ChangeSelectedByArrowKey()
			{
				GameObject currentSelectedGameObject = eventsystem.currentSelectedGameObject;
				if (!(currentSelectedGameObject == null))
				{
					Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
					Selectable selectable = null;
					if (Input.GetKeyDown(KeyCode.DownArrow))
					{
						selectable = component.FindSelectableOnDown();
					}
					else if (Input.GetKeyDown(KeyCode.UpArrow))
					{
						selectable = component.FindSelectableOnUp();
					}
					else if (Input.GetKeyDown(KeyCode.RightArrow))
					{
						selectable = component.FindSelectableOnRight();
					}
					else if (Input.GetKeyDown(KeyCode.LeftArrow))
					{
						selectable = component.FindSelectableOnLeft();
					}
					if ((bool)selectable)
					{
						selectable.Select();
					}
				}
			}

			private void Update()
			{
				switch (selectedchangemethod)
				{
				case SelectedChangeMethod.ByTabKey:
					ChangeSelectedByTabKey(Input.GetKeyDown(KeyCode.Tab) && !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift), Input.GetKeyDown(KeyCode.Tab) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)));
					break;
				case SelectedChangeMethod.ByUpDownKeyLikeTabKey:
					ChangeSelectedByTabKey(Input.GetKeyDown(KeyCode.DownArrow), Input.GetKeyDown(KeyCode.UpArrow));
					break;
				case SelectedChangeMethod.ByRightLeftKeyLikeTabKey:
					ChangeSelectedByTabKey(Input.GetKeyDown(KeyCode.RightArrow), Input.GetKeyDown(KeyCode.LeftArrow));
					break;
				case SelectedChangeMethod.ByReverseUpDownKeyLikeTabKey:
					ChangeSelectedByTabKey(Input.GetKeyDown(KeyCode.UpArrow), Input.GetKeyDown(KeyCode.DownArrow));
					break;
				case SelectedChangeMethod.ByReverseRightLeftKeyLikeTabKey:
					ChangeSelectedByTabKey(Input.GetKeyDown(KeyCode.LeftArrow), Input.GetKeyDown(KeyCode.RightArrow));
					break;
				case SelectedChangeMethod.ByArrowKey:
					ChangeSelectedByArrowKey();
					break;
				}
			}
		}

		public class FocusRequired : MonoBehaviour
		{
			private class SelectionHooker : MonoBehaviour, IDeselectHandler, IEventSystemHandler
			{
				public FocusRequired Restrictor;

				public void OnDeselect(BaseEventData eventData)
				{
					Restrictor.PreviousSelection = eventData.selectedObject;
				}
			}

			[SerializeField]
			private GameObject[] NotSelectables;

			private GameObject PreviousSelection;

			private GameObject[] _selectables;

			private FocusRequired()
			{
				NotSelectables = null;
				PreviousSelection = null;
			}

			private void Awake()
			{
				List<Selectable> list = (UnityEngine.Object.FindObjectsOfType(typeof(Selectable)) as Selectable[]).ToList();
				GameObject[] notSelectables;
				if (NotSelectables != null)
				{
					notSelectables = NotSelectables;
					for (int i = 0; i < notSelectables.Length; i++)
					{
						Selectable selectable = notSelectables[i]?.GetComponent<Selectable>();
						if (selectable != null)
						{
							list.Remove(selectable);
						}
					}
				}
				_selectables = list.Select((Selectable x) => x.gameObject).ToArray();
				notSelectables = _selectables;
				for (int i = 0; i < notSelectables.Length; i++)
				{
					notSelectables[i].AddComponent<SelectionHooker>().Restrictor = this;
				}
				StartCoroutine(RestrictSelection());
			}

			private IEnumerator RestrictSelection()
			{
				while (true)
				{
					yield return new WaitUntil(() => EventSystem.current != null && EventSystem.current.currentSelectedGameObject != PreviousSelection);
					if (!(PreviousSelection == null) && !_selectables.Contains(EventSystem.current.currentSelectedGameObject))
					{
						EventSystem.current.SetSelectedGameObject(PreviousSelection);
					}
				}
			}
		}

		public static readonly Vector2Int leftTop = Vector2Int.one * 10;

		public static readonly int lineHeight = 35;

		public static readonly Vector2 itemSizeSR = new Vector2(715f, 30f);

		public static readonly int blockOffset = 20;

		public static Toggle Checkbox(GameObject parentObj, string name = "Checkbox", string label = "Checkbox", Vector2Int? pos = null, bool isOn = true)
		{
			Toggle toggle = UICreator.CreateCheckbox(parentObj, name, label, isOn);
			RectTransform component = toggle.GetComponent<RectTransform>();
			float b = 0f;
			if (!string.IsNullOrEmpty(label))
			{
				Text componentInChildren = toggle.GetComponentInChildren<Text>();
				b = componentInChildren.preferredWidth + componentInChildren.rectTransform.offsetMin.x - componentInChildren.rectTransform.offsetMax.x;
			}
			component.sizeDelta += Vector2.right * (Mathf.Max(70f, b) - component.sizeDelta.x);
			UICreator.LeftTopPosition(component, (pos ?? Vector2Int.zero) + Vector2Int.up * 6);
			return toggle;
		}

		public static Toggle RadioButton(GameObject parentObj, string name = "RadioButton", string label = "RadioButton", Vector2Int? pos = null, bool isOn = true)
		{
			Toggle toggle = UICreator.CreateRadioButton(parentObj, name, label, isOn);
			RectTransform component = toggle.GetComponent<RectTransform>();
			float b = 0f;
			if (!string.IsNullOrEmpty(label))
			{
				Text componentInChildren = toggle.GetComponentInChildren<Text>();
				b = componentInChildren.preferredWidth + componentInChildren.rectTransform.offsetMin.x - componentInChildren.rectTransform.offsetMax.x;
			}
			component.sizeDelta += Vector2.right * (Mathf.Max(70f, b) - component.sizeDelta.x);
			UICreator.LeftTopPosition(component, (pos ?? Vector2Int.zero) + Vector2Int.up * 6);
			return toggle;
		}

		public static Image Line(GameObject parentObj, Vector2Int pos, int length)
		{
			RectTransform component = parentObj.GetComponent<RectTransform>();
			if (null == component)
			{
				return null;
			}
			Image image = UICreator.CreateUIObject("Line", parentObj).AddComponent<Image>();
			image.sprite = UICreator.GetStandardResources.standard;
			image.type = Image.Type.Sliced;
			image.color = HSVControlV(Color.gray, 0.2f);
			image.rectTransform.sizeDelta = Vector2.right * length + Vector2.up * 1.5f;
			UICreator.LeftTopPosition(image.rectTransform, pos);
			return image;
		}

		public static Color HSVControlH(Color color, float deltaV)
		{
			return HSVControl(color, deltaV, 0f, 0f);
		}

		public static Color HSVControlS(Color color, float deltaV)
		{
			return HSVControl(color, 0f, deltaV, 0f);
		}

		public static Color HSVControlV(Color color, float deltaV)
		{
			return HSVControl(color, 0f, 0f, deltaV);
		}

		public static Color HSVControl(Color color, float deltaH, float deltaS, float deltaV)
		{
			Color.RGBToHSV(color, out var H, out var S, out var V);
			H += deltaH;
			H = ((0f > H) ? (1f - Mathf.Abs(deltaH)) : ((1f < H) ? (0f + Mathf.Abs(deltaH)) : H));
			return Color.HSVToRGB(Mathf.Clamp01(H), Mathf.Clamp01(S + deltaS), Mathf.Clamp01(V + deltaV));
		}

		public static Button Button(GameObject parentObj, string name = "Button", Vector2Int? pos = null)
		{
			return Button(parentObj, name, name, 0f, pos);
		}

		public static Button Button(GameObject parentObj, string name = "Button", string label = "", Vector2Int? pos = null)
		{
			return Button(parentObj, name, label, 0f, pos);
		}

		public static Button Button(GameObject parentObj, string name = "Button", float width = 0f, Vector2Int? pos = null)
		{
			return Button(parentObj, name, name, width, pos);
		}

		public static Button Button(GameObject parentObj, string name = "Button", string label = "", float width = 0f, Vector2Int? pos = null)
		{
			Button button = UICreator.CreateButton(parentObj, name, label, width);
			RectTransform component = button.GetComponent<RectTransform>();
			if (0f == width)
			{
				float num = button.GetComponentInChildren<Text>().preferredWidth + 20f;
				if (component.sizeDelta.x < num)
				{
					component.sizeDelta = new Vector2(num, component.sizeDelta.y);
				}
			}
			UICreator.LeftTopPosition(component, pos ?? Vector2Int.zero);
			return button;
		}

		public static (Slider slider, RangeSlider rangeSlider) AddSliderAndRangeSlider(string name, GameObject parent, Vector2Int pos, float value, string title, Action<float> action, float low, float high, bool adjustButton = false)
		{
			return AddSliderAndRangeSlider(name, parent, pos, value, title, 100f, action, low, high, adjustButton);
		}

		public static (Slider slider, RangeSlider rangeSlider) AddSliderAndRangeSlider(string name, GameObject parent, Vector2Int pos, float value, string title, float titleWidth, Action<float> action, float low, float high, bool adjustButton = false)
		{
			return SliderAndRangeSlider(CreateBGObject(name, parent, pos), Vector2Int.zero, value, title, titleWidth, delegate(float val)
			{
				action(val);
			}, low, high, adjustButton);
		}

		public static GameObject CreateBGObject(string name, GameObject parentObj, Vector2Int pos, int width = 0, int height = 0)
		{
			GameObject gameObject = UICreator.CreateUIObject(name ?? "", parentObj);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (width == 0)
			{
				width = (int)itemSizeSR.x;
			}
			if (height == 0)
			{
				height = lineHeight;
			}
			component.sizeDelta = new Vector2(width, height);
			UICreator.LeftTopPosition(component, pos);
			return gameObject;
		}

		public static (Slider slider, RangeSlider rangeSlider) SliderAndRangeSlider(GameObject parentObj, Vector2Int pos, float value, string title, float titleWidth, Action<float> action, float low, float high, bool adjustButton = false)
		{
			Slider item = SliderFloat(parentObj, pos, value, title, titleWidth, delegate(float val)
			{
				action(val);
			});
			RangeSlider rangeSlider = SliderRangeFloat(parentObj, pos + Vector2Int.right * ((int)titleWidth + 320), low, high);
			if (adjustButton)
			{
				InputField inputField = (from c in rangeSlider.transform.parent.GetComponentsInChildren<InputField>()
					where "HighField" == c.name
					select c).First();
				if (null != inputField)
				{
					Button button = Button(inputField.transform.parent.gameObject, "A", 28f);
					RectTransform component = inputField.GetComponent<RectTransform>();
					button.GetComponent<RectTransform>().localPosition = component.localPosition + Vector3.right * (component.rect.width / 2f + 18f);
				}
			}
			return (slider: item, rangeSlider: rangeSlider);
		}

		private static void ItemName(GameObject parent, string name, Vector2 position, int width)
		{
			Text text = UICreator.CreateText(parent, name, name + ": ");
			text.alignment = TextAnchor.MiddleRight;
			text.color = Color.black;
			text.rectTransform.sizeDelta = new Vector2(width, text.rectTransform.sizeDelta.y);
			UICreator.LeftTopPosition(text.rectTransform, (int)position.x, (int)position.y);
		}

		public static Button CloseBox(GameObject panelObj)
		{
			RawImage rawImage = UICreator.CreateRawImage(panelObj, "CloseBox");
			rawImage.rectTransform.sizeDelta = new Vector2(16f, 16f);
			UICreator.RightTopPosition(rawImage.rectTransform, 5, 5);
			Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.sizeDelta.x, (int)rawImage.rectTransform.sizeDelta.y);
			texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.CLOSE)));
			rawImage.texture = texture2D;
			rawImage.color = new Color(Color.white.r, Color.white.g, Color.white.b, 0.7f);
			rawImage.gameObject.AddComponent<RawImageHoverComponent>();
			return rawImage.gameObject.AddComponent<Button>();
		}

		public static Text Heading(GameObject panelObj, Vector2Int pos, string heading, TextAnchor alignment)
		{
			return Heading(panelObj, pos, heading, 0f, alignment);
		}

		public static Text Heading(GameObject panelObj, Vector2Int pos, string heading = "", float width = 0f, TextAnchor alignment = TextAnchor.UpperLeft)
		{
			Text text = UICreator.CreateText(panelObj);
			text.alignment = alignment;
			text.text = heading ?? "";
			width = ((0f < width) ? width : text.preferredWidth);
			text.rectTransform.sizeDelta += Vector2.left * (text.rectTransform.sizeDelta.x - width);
			UICreator.LeftTopPosition(text.rectTransform, pos);
			text.rectTransform.localPosition += Vector3.down * 8f;
			return text;
		}

		public static void ChangeHeadingText(Text text, string value)
		{
			float x = text.rectTransform.sizeDelta.x;
			text.text = value;
			text.rectTransform.sizeDelta += Vector2.right * (text.preferredWidth - x);
			text.rectTransform.localPosition += Vector3.right * ((text.preferredWidth - x) / 2f);
		}

		public static Slider SliderFloat(GameObject rootObj, Vector2Int pos, float value = 0.5f, float defaultValue = -1f, string title = "", float titleWidth = 0f, Action<float> valueChangeAction = null, float sliderWidth = 0f)
		{
			return SliderFloat(rootObj, pos, value, title, titleWidth, valueChangeAction, 0f, 1f, defaultValue, sliderWidth);
		}

		public static Slider SliderFloat(GameObject rootObj, Vector2Int pos, float value = 0.5f, string title = "", float titleWidth = 0f, Action<float> valueChangeAction = null, float min = 0f, float max = 1f, float defaultValue = -1f, float sliderWidth = 0f)
		{
			GameObject gameObject = UICreator.CreateUIObject("SliderFloat", rootObj);
			UICreator.LeftTopPosition(gameObject.GetComponent<RectTransform>(), pos);
			pos = Vector2Int.zero;
			if (!string.IsNullOrEmpty(title))
			{
				Text text = Heading(gameObject, pos, title + ":", titleWidth, TextAnchor.UpperRight);
				pos.x += (int)text.rectTransform.sizeDelta.x + 5;
			}
			Slider slider = UICreator.CreateSlider(gameObject);
			RectTransform component = slider.GetComponent<RectTransform>();
			if (0f < sliderWidth)
			{
				component.sizeDelta = new Vector2(sliderWidth, component.sizeDelta.y);
			}
			UICreator.LeftTopPosition(component, pos);
			component.localPosition += Vector3.down * 4f;
			slider.minValue = min;
			slider.maxValue = max;
			slider.value = Mathf.Clamp(value, slider.minValue, slider.maxValue);
			pos.x += (int)component.sizeDelta.x + 5;
			InputField field = UICreator.CreateInputField(gameObject);
			RectTransform component2 = field.GetComponent<RectTransform>();
			component2.sizeDelta += Vector2.left * (component2.sizeDelta.x - 50f);
			UICreator.LeftTopPosition(component2, pos);
			field.contentType = InputField.ContentType.DecimalNumber;
			field.text = slider.value.ToString("0.00");
			pos.x += (int)component2.sizeDelta.x + 2;
			Button button = Button(gameObject, "-", 28f, pos);
			button.OnClickAsObservable().Subscribe(delegate
			{
				slider.value -= (slider.maxValue - slider.minValue) / 20f;
			});
			pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 2;
			Button button2 = Button(gameObject, "+", 28f, pos);
			button2.OnClickAsObservable().Subscribe(delegate
			{
				slider.value += (slider.maxValue - slider.minValue) / 20f;
			});
			pos.x += (int)button2.GetComponent<RectTransform>().sizeDelta.x + 2;
			Button button3 = Button(gameObject, "R", 28f, pos);
			button3.OnClickAsObservable().Subscribe(delegate
			{
				slider.value = value;
			});
			pos.x += (int)button3.GetComponent<RectTransform>().sizeDelta.x + 2;
			if (new RangeFloat(min, max).Contains(defaultValue))
			{
				Button(gameObject, "D", 28f, pos).OnClickAsObservable().Subscribe(delegate
				{
					slider.value = defaultValue;
				});
			}
			slider.OnValueChangedAsObservable().Subscribe(delegate(float v)
			{
				field.text = v.ToString("0.00");
				if (valueChangeAction != null)
				{
					valueChangeAction(v);
				}
			});
			field.OnEndEditAsObservable().Subscribe(delegate(string v)
			{
				if (float.TryParse(v, out var result))
				{
					result = Mathf.Clamp(result, slider.minValue, slider.maxValue);
					slider.value = result;
				}
				else
				{
					field.text = slider.value.ToString("0.00");
				}
			});
			return slider;
		}

		public static RangeSlider SliderRangeFloat(GameObject rootObj, Vector2Int pos, float lowValue = 0.3f, float highValue = 0.7f, string title = "", float titleWidth = 0f, Action<float, float> valueChangeAction = null)
		{
			GameObject gameObject = UICreator.CreateUIObject("SliderRangeFloat", rootObj);
			UICreator.LeftTopPosition(gameObject.GetComponent<RectTransform>(), pos);
			pos = Vector2Int.zero;
			if (!string.IsNullOrEmpty(title))
			{
				Text text = Heading(gameObject, pos, title + ":", titleWidth, TextAnchor.UpperRight);
				pos.x += (int)text.rectTransform.sizeDelta.x + 5;
			}
			InputField lowField = UICreator.CreateInputField(gameObject, "LowField");
			RectTransform component = lowField.GetComponent<RectTransform>();
			component.sizeDelta += Vector2.left * (component.sizeDelta.x - 50f);
			UICreator.LeftTopPosition(component, pos);
			lowField.contentType = InputField.ContentType.DecimalNumber;
			pos.x += (int)component.sizeDelta.x + 5;
			RangeSlider range = UICreator.AddRangeSlider(gameObject);
			RectTransform component2 = range.GetComponent<RectTransform>();
			UICreator.LeftTopPosition(component2, pos);
			component2.localPosition += Vector3.down * 4f;
			range.MinValue = 0f;
			range.MaxValue = 1f;
			range.LowValue = Mathf.Clamp(lowValue, range.MinValue, range.MaxValue);
			range.HighValue = Mathf.Clamp(highValue, range.MinValue, range.MaxValue);
			lowField.text = range.LowValue.ToString("0.00");
			pos.x += (int)component2.sizeDelta.x + 5;
			InputField highField = UICreator.CreateInputField(gameObject, "HighField");
			RectTransform component3 = highField.GetComponent<RectTransform>();
			component3.sizeDelta += Vector2.left * (component3.sizeDelta.x - 50f);
			UICreator.LeftTopPosition(component3, pos);
			highField.contentType = InputField.ContentType.DecimalNumber;
			highField.text = range.HighValue.ToString("0.00");
			range.OnValueChanged.AddListener(delegate(float low, float high)
			{
				lowField.text = range.LowValue.ToString("0.00");
				highField.text = range.HighValue.ToString("0.00");
				if (valueChangeAction != null)
				{
					valueChangeAction(low, high);
				}
			});
			lowField.OnEndEditAsObservable().Subscribe(delegate(string v)
			{
				if (float.TryParse(v, out var result))
				{
					result = Mathf.Clamp(result, range.MinValue, range.HighValue);
					range.LowValue = result;
				}
				else
				{
					lowField.text = range.LowValue.ToString("0.00");
				}
			});
			highField.OnEndEditAsObservable().Subscribe(delegate(string v)
			{
				if (float.TryParse(v, out var result))
				{
					result = Mathf.Clamp(result, range.LowValue, range.MaxValue);
					range.HighValue = result;
				}
				else
				{
					highField.text = range.HighValue.ToString("0.00");
				}
			});
			return range;
		}

		public static void RangeFloatControl(GameObject parentObj, Vector2Int pos, float value, float minValue, float maxValue)
		{
			InputField field = UICreator.CreateInputField(parentObj);
			RectTransform component = field.GetComponent<RectTransform>();
			component.sizeDelta += Vector2.left * (component.sizeDelta.x - 50f);
			UICreator.LeftTopPosition(component, pos);
			field.contentType = InputField.ContentType.DecimalNumber;
			field.text = value.ToString("0.00");
			pos.x += (int)component.sizeDelta.x + 2;
			Button button = Button(parentObj, "-", 28f, pos);
			button.OnClickAsObservable().Subscribe(delegate
			{
				value -= (maxValue - minValue) / 20f;
			});
			pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 2;
			Button button2 = Button(parentObj, "+", 28f, pos);
			button2.OnClickAsObservable().Subscribe(delegate
			{
				value += (maxValue - minValue) / 20f;
			});
			pos.x += (int)button2.GetComponent<RectTransform>().sizeDelta.x + 2;
			field.OnEndEditAsObservable().Subscribe(delegate(string v)
			{
				if (float.TryParse(v, out var result))
				{
					result = Mathf.Clamp(result, minValue, maxValue);
					value = result;
				}
				else
				{
					field.text = value.ToString("0.00");
				}
			});
		}

		public static RectTransform SimpleDialog(string name = "SimpleDialog", int width = 200, int height = 100, RectTransform parentRT = null, Vector2Int? pos = null, TextAnchor pivot = TextAnchor.UpperLeft)
		{
			parentRT = parentRT ?? GVar.RootCanvas.GetComponent<RectTransform>();
			if (ExistAndDestroy(name, parentRT))
			{
				return null;
			}
			Canvas componentInParent = parentRT.GetComponentInParent<Canvas>();
			if (null == componentInParent)
			{
				return null;
			}
			pos = pos ?? Vector2Int.CeilToInt(Event.current.mousePosition / componentInParent.scaleFactor);
			GameObject topObj = Utl.NewGameObject(name, parentRT, worldPositionStays: false);
			GameObject gameObject = UICreator.CreatePanel(topObj).gameObject;
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.sizeDelta = new Vector2Int(width, height);
			switch (pivot)
			{
			case TextAnchor.LowerCenter:
				UICreator.CenterBottomPosition(component, pos.Value + new Vector2Int(0, -10));
				break;
			case TextAnchor.LowerLeft:
				UICreator.LeftBottomPosition(component, pos.Value);
				break;
			default:
				UICreator.LeftTopPosition(component, pos.Value);
				break;
			}
			gameObject.AddComponent<UI_NoControlCamera>();
			gameObject.AddComponent<DragPanel>();
			CloseBox(gameObject).OnClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(gameObject);
			return component;
		}

		public static bool ExistAndDestroy(string name, Transform parent = null)
		{
			if (string.IsNullOrEmpty(name))
			{
				return false;
			}
			Transform transform = (parent ?? GVar.RootCanvas.transform).Find(name);
			if (null == transform)
			{
				return false;
			}
			UnityEngine.Object.Destroy(transform.gameObject);
			return true;
		}

		public static IObservable<Unit> MessageDialog(string message, GameObject parentObj = null)
		{
			if (string.IsNullOrWhiteSpace(message))
			{
				return Observable.Never<Unit>();
			}
			string name = "MessageDialog";
			Canvas rootCanvas = GVar.RootCanvas;
			GameObject topObj = UICreator.CreateUIObject(name, rootCanvas.gameObject);
			topObj.GetComponent<RectTransform>().SetAnchor(AnchorPresets.StretchAll);
			parentObj?.OnDestroyAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(topObj);
			Image image = UICreator.CreateImage(topObj, "Background");
			image.rectTransform.SetAnchor(AnchorPresets.StretchAll);
			image.color = Color.black.ChangeAlpha(0f);
			image.OnPointerClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(image);
			(from _ in image.OnKeyDownAsObservable(KeyCode.Escape)
				select KeyCode.Escape).Do(delegate(KeyCode key)
			{
				UIUtl.DisableShortcutKeyInCurrentFrame(key);
			}).Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(image);
			Image image2 = UICreator.CreatePanel(topObj);
			GameObject panelObj = image2.gameObject;
			RectTransform rectTransform = image2.rectTransform;
			rectTransform.SetAnchor(AnchorPresets.MiddleCenter);
			rectTransform.SetPivot(PivotPresets.MiddleCenter);
			panelObj.AddComponent<UI_NoControlCamera>();
			panelObj.AddComponent<DragPanel>();
			CanvasGroup canvasGroup = panelObj.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			UIUtl.CanvasGroupFadeIn(canvasGroup).Forget();
			int num = 20;
			Text text = Heading(panelObj, Vector2Int.zero, message);
			text.alignment = TextAnchor.UpperLeft;
			text.fontSize += 4;
			text.rectTransform.SetAnchor(AnchorPresets.TopLeft, num, -num);
			text.rectTransform.SetPivot(PivotPresets.TopLeft);
			text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
			text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
			rectTransform.sizeDelta = Vector2.Max(text.rectTransform.rect.size + new Vector2(num * 2 + 10, num * 2 + 40), new Vector2(320f, 120f));
			CloseBox(panelObj).OnClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(panelObj);
			}).AddTo(panelObj);
			Button button = Button(panelObj, "OK", Vector2Int.zero);
			RectTransform component = button.GetComponent<RectTransform>();
			component.SetAnchor(AnchorPresets.BottomRight, -num, num);
			component.SetPivot(PivotPresets.BottomRight);
			button.OnClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(panelObj);
			}).AddTo(panelObj);
			button.Select();
			return panelObj.OnDestroyAsObservable();
		}

		public static IObservable<Unit> ConfirmDialog(string message)
		{
			if (string.IsNullOrWhiteSpace(message))
			{
				return Observable.Never<Unit>();
			}
			Canvas rootCanvas = GVar.RootCanvas;
			string name = "ConfirmDialog";
			if (ExistAndDestroy(name, rootCanvas.transform))
			{
				return Observable.Never<Unit>();
			}
			GameObject topObj = UICreator.CreateUIObject(name, rootCanvas.gameObject);
			topObj.GetComponent<RectTransform>().SetAnchor(AnchorPresets.StretchAll);
			Image image = UICreator.CreateImage(topObj, "Background");
			image.rectTransform.SetAnchor(AnchorPresets.StretchAll);
			image.color = Color.black.ChangeAlpha(0f);
			image.OnPointerClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(image);
			(from _ in image.OnKeyDownAsObservable(KeyCode.Escape)
				select KeyCode.Escape).Do(delegate(KeyCode key)
			{
				UIUtl.DisableShortcutKeyInCurrentFrame(key);
			}).Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(image);
			Image image2 = UICreator.CreatePanel(topObj);
			GameObject gameObject = image2.gameObject;
			RectTransform rectTransform = image2.rectTransform;
			rectTransform.SetAnchor(AnchorPresets.MiddleCenter);
			rectTransform.SetPivot(PivotPresets.MiddleCenter);
			gameObject.AddComponent<UI_NoControlCamera>();
			gameObject.AddComponent<DragPanel>();
			CanvasGroup canvasGroup = gameObject.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			UIUtl.CanvasGroupFadeIn(canvasGroup).Forget();
			int num = 20;
			Text text = Heading(gameObject, Vector2Int.zero, message);
			text.alignment = TextAnchor.UpperLeft;
			text.fontSize += 4;
			text.rectTransform.SetAnchor(AnchorPresets.TopLeft, num, -num);
			text.rectTransform.SetPivot(PivotPresets.TopLeft);
			text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
			text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
			rectTransform.sizeDelta = Vector2.Max(text.rectTransform.rect.size + new Vector2(num * 2 + 10, num * 2 + 40), new Vector2(320f, 120f));
			CloseBox(gameObject).OnClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(topObj);
			Button button = Button(gameObject, "Cancel", Vector2Int.zero);
			RectTransform component = button.GetComponent<RectTransform>();
			component.SetAnchor(AnchorPresets.BottomRight, -num, num);
			component.SetPivot(PivotPresets.BottomRight);
			Button button2 = Button(gameObject, "OK", Vector2Int.zero);
			RectTransform component2 = button2.GetComponent<RectTransform>();
			component2.SetAnchor(AnchorPresets.BottomRight, -(num + (int)component.rect.width + 10), num);
			component2.SetPivot(PivotPresets.BottomRight);
			button.OnClickAsObservable().Merge(button2.OnClickAsObservable()).Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			})
				.AddTo(topObj);
			button2.Select();
			return button2.OnClickAsObservable();
		}

		public static Vector3 GetLeftTopScreenPosition(RectTransform rectTransform, bool scale = false)
		{
			Rect rect = CalcurateScreenSpaceRect(rectTransform);
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
			rect.y = componentInParent.pixelRect.height - rect.y;
			if (scale && 0f < componentInParent.scaleFactor)
			{
				rect.x /= componentInParent.scaleFactor;
				rect.y /= componentInParent.scaleFactor;
			}
			return new Vector3(rect.x, rect.y, 0f);
		}

		public static Rect CalcurateScreenSpaceRect(RectTransform rectTrans, bool scale = false)
		{
			Canvas componentInParent = rectTrans.GetComponentInParent<Canvas>();
			Vector3[] array = new Vector3[4];
			rectTrans.GetWorldCorners(array);
			Vector2 vector;
			Vector2 vector2;
			if (componentInParent.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				vector = array[1];
				vector2 = array[3];
			}
			else
			{
				Camera worldCamera = componentInParent.worldCamera;
				vector = RectTransformUtility.WorldToScreenPoint(worldCamera, array[1]);
				vector2 = RectTransformUtility.WorldToScreenPoint(worldCamera, array[3]);
			}
			Rect result = default(Rect);
			result.x = vector.x;
			result.width = vector2.x - result.x;
			result.y = vector2.y;
			result.height = vector.y - result.y;
			if (scale && 0f < componentInParent.scaleFactor)
			{
				result.x /= componentInParent.scaleFactor;
				result.width /= componentInParent.scaleFactor;
				result.y /= componentInParent.scaleFactor;
				result.height /= componentInParent.scaleFactor;
			}
			return result;
		}

		public static Vector3 GetLocalPosition(Canvas canvas, Vector2 screenPosition)
		{
			Vector3 worldPoint = Vector3.zero;
			switch (canvas.renderMode)
			{
			case RenderMode.ScreenSpaceOverlay:
				return canvas.transform.InverseTransformPoint(screenPosition);
			case RenderMode.ScreenSpaceCamera:
			{
				Vector2 localPoint = Vector2.zero;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.GetComponent<RectTransform>(), screenPosition, canvas.worldCamera, out localPoint);
				return localPoint;
			}
			case RenderMode.WorldSpace:
				RectTransformUtility.ScreenPointToWorldPointInRectangle(canvas.GetComponent<RectTransform>(), screenPosition, Camera.main, out worldPoint);
				return worldPoint;
			default:
				return worldPoint;
			}
		}
	}
}
