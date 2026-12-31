using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Illusion.Component;
using Manager;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KKS_Common
{
	public static class UIUtl
	{
		internal static class Style
		{
			internal static readonly GUIStyle RadioStyle;

			internal static readonly GUIStyle RadioStyleYellow;

			internal static readonly GUIStyle CheckBoxStyle;

			internal static readonly GUIStyle CheckBoxStyleYellow;

			internal static readonly GUIStyle CheckBoxStyleCyan;

			internal static readonly GUIStyle WindowStyle;

			internal static readonly GUIStyle LabelStyleR;

			internal static readonly GUIStyle LabelStyleRYellow;

			internal static readonly GUIStyle LabelStyleLYellow;

			internal static readonly GUIStyle LabelStyleM;

			internal static readonly GUIStyle HorizontalSliderStyle;

			internal static readonly GUIStyle HorizontalLineStyle;

			internal static readonly GUIStyle BoxStyle;

			internal static readonly Color backgroundColor;

			internal static readonly bool custom;

			private static readonly Texture2D[] texture2Ds;

			static Style()
			{
				backgroundColor = new Color(1f, 1f, 1f, 0.6f);
				custom = true;
				HorizontalLineStyle = new GUIStyle();
				HorizontalLineStyle.normal.background = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false);
				HorizontalLineStyle.margin = new RectOffset(0, 0, 10, 8);
				HorizontalLineStyle.fixedHeight = 1f;
				Texture2D[] tmpTexture2Ds = new Texture2D[1] { HorizontalLineStyle.normal.background };
				LabelStyleR = new GUIStyle(GUI.skin.label);
				LabelStyleR.alignment = TextAnchor.UpperRight;
				LabelStyleRYellow = new GUIStyle(LabelStyleR);
				ChangeColor(LabelStyleRYellow, Color.yellow);
				LabelStyleLYellow = new GUIStyle(GUI.skin.label);
				ChangeColor(LabelStyleLYellow, Color.yellow);
				LabelStyleM = new GUIStyle(GUI.skin.label);
				LabelStyleM.alignment = TextAnchor.MiddleCenter;
				HorizontalSliderStyle = new GUIStyle(GUI.skin.horizontalSlider);
				HorizontalSliderStyle.margin.top += 4;
				Texture2D texture2D = new Texture2D(32, 32);
				tmpTexture2Ds = tmpTexture2Ds.Concat(new Texture2D[1] { texture2D }).ToArray();
				texture2D.LoadImage(Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAC30lEQVRYCe1XTUhUURg9M9PMMIY5E2iTGmZTEsHQIkNCXFZEWEqLlhll0iYoiHJVuySIop2l5NJWitKqpaugH9AIiwSDyrIfhzRlZtTpnPveU7FxIJl5bfzg3Hvf/fnOuXfuvfNdD65mkMPK2dZENBCHCH37iVw2w8ZPxCtiiOgjJois5llDQCl73yZaso7698oeDrlGTK4emk1AIzs9IKJIz2bwpieBsYEEfozOIDWdxuJiziWDz+9FsCSASKwIsZNh7DsThr/IQ39fiVZikFiy1QI62XLBtI50JfDs1kfM/Uwu9V5PIbQ1iLrrlYi3hu3hmlyb42qlAM18wMzw6fnPeNf3xemUl7ymOYrDXeXwerUaJwizEl7beZR5tykXglyONSH5tkxc4oQj4C7LpRjunMr7zMXimESIQ1zAPVXrJ6hiPm423KO9r5GcTqmhYBYs9uPsaNzemNVaAZ1zYOThVMHJxZPkSRoxq6CvJgnQJQOMDSZM7kYy9sThapCAg4Yz8f63G9yruGolwOxGpGbSrgnQhWbZdgkImPLiQu4bzh6Rl2z5NuW1+Z9tQ8DGCmysgFZAMRzgC/hM7kZixQRiSkuAFTAG+C/lli1zTUjAsOEt2Rlyix/h3ZttrucSoNAZiDWGTe5GEjvucA1JQL/hjLdGECy2/hcKKUIBSbwtYlP0S8AHotdEKHXtlYXkNr7r2nfY0dBjfo9LgOwK8R37L0awp2mbqSlEIt/iEBdwWRSOAJ2Ec6rAke4K7DpWZsr5TKqPlhrflk9xmdPnQ/1Nh+YtC+XweGpRc6oEoUgIky9nMT+34HRYV66HSf2NKjR0ROlbbwI9TO44vlY+TJy60yzcJ8pMpKxgVfGiQrbkrzQymdyBi0iCW/zmqOlkaXNbT7Nv9HmJ6CWWLJsANWofdBAtRD6sh07aib9eW2sJcEj1ZmgmFDkfICqITUQum2ejnucvCN0xep7rpGW1P973x0/I+zfWAAAAAElFTkSuQmCC"));
				WindowStyle = new GUIStyle("window");
				WindowStyle.onNormal.background = texture2D;
				WindowStyle.normal.background = texture2D;
				BoxStyle = new GUIStyle("box")
				{
					padding = new RectOffset(),
					margin = new RectOffset()
				};
				Dictionary<BGStatus, string> radioBase64tex = new Dictionary<BGStatus, string>
				{
					{
						BGStatus.active,
						"iVBORw0KGgoAAAANSUhEUgAAAA4AAAAOCAQAAAC1QeVaAAAAu0lEQVR4nHyQSw6EIBBEeyEh6Y9KTFzqDg+mB9H7eAHY4sGmGXQ+GTOpRZN6gS4KEAgc1ECVZR21ZapqdQgQoEARnHG3wQbccRb5gE2Pq0tD9MGHIbqEa9OfEC1u3TGFKWSYZ3fgpi4AG5pd8icq2AeXaGEDlnEf4xsVPEZNwKD5vsAlGzT7X/j3WTJ4GwgXMnpXbr8iVlc6VftTQttnX/vJQqFcX8z16UmKmxt6il/Fc3V5DwAAAP//AwBZhGQuBOBu4wAAAABJRU5ErkJggg=="
					},
					{
						BGStatus.normal,
						"iVBORw0KGgoAAAANSUhEUgAAAA4AAAAOCAQAAAC1QeVaAAAAsklEQVR4nHyQPQ6EIBCFp9DQIKHgJwpoZaPHcg+i9+ECQ4sH23GJCdndmFfxvuSF+WCCERwEcI3mUkihuWvoRe0EUKDv+s1GhQpt7DffVXAwZnd5TgsuOCeXzT6YGzJzhPMCd8JpjpERdC3N5BVruKLP/cu1oLmNZbDOnGzUHKRQ+I2uKJTiGT7OPn4ogGf25xR7eBboFMo/CVdPfj4p+lLRN3alJUMltfi7ewMAAP//AwDZjmxqAn8SKwAAAABJRU5ErkJggg=="
					},
					{
						BGStatus.onActive,
						"iVBORw0KGgoAAAANSUhEUgAAAA4AAAAOCAQAAAC1QeVaAAAA2ElEQVR4nHyQXQrCMBCE96ElsJutBqFP/kAFvY9XaA9ST6AH6QU2PtZrSD2Kk1ZFUGQesnxDspMhJqFABUnmPI7CeckKECEmmkxVrrlz5ow7rlU/zFnJbejXcWc7W8fQczsrnyY7Pi6ue6tsBVW2t8WVj6BEPpc69Mk62Bk6jHbopfE5Oc/dJm4BL3aHLpi2tolI4An5sGlpJxvsBg2YliDOkP2v+fdZyflnIG4kx139+RV1WBmg+VcJ8zJx9JPEKqm+mOrDpBNNDY3y7+J99mIPAAAA//8DAGaEc1a52F8LAAAAAElFTkSuQmCC"
					},
					{
						BGStatus.onNormal,
						"iVBORw0KGgoAAAANSUhEUgAAAA4AAAAOCAQAAAC1QeVaAAAA00lEQVR4nHyQQQqDMBBFZ2Fxo+JCEzSJ4kIFvY8XsAfRI7Tn8AKjS71GwaP0t0EQWuRtfv6HycynnDJSZEg5sRcGYRB7ysELbk5kQ+0nvZwijlhOSa/9U5gKMai1nBtuuJzVKoZUHKErRrO1XHEBKm7ZbGLMXITqhjFryyV3/AQdVMt6Te7qRrEnp3KuYS68gwWqxnA5xR6FQYSfCn4geIEdqoATcRhch5djLxcypF35c4octWtwCvhXwsdHP19sfbOtL/Oti4Ys5+IP7w0AAP//AwCzrntSIwS3ZwAAAABJRU5ErkJggg=="
					}
				};
				Dictionary<BGStatus, string> checkBoxBase64tex = new Dictionary<BGStatus, string>
				{
					{
						BGStatus.active,
						"iVBORw0KGgoAAAANSUhEUgAAABAAAAAPCAQAAABHeoekAAAAqUlEQVR4nKyKSw6CQBBEe+keEy7DgjMAOo6/gKJCgFNxAnHDihvUnRwa50MyS/ulOt2VR0Rt2L1bNJiz7BaqCUlPM4g+RYqEs2zRN4MRamSYhYyjqWGESr07RcbRVFZ4Ye/haYUHBFeCo3GEEgdGcMTvKq1wg/Rwt0Kh3qOD5BRWyHHykFvhMiafM9aoZjRCFMvpijVyimJyZkMBbR0C1fxtvgAAAP//AwAUOaNFnmn7wwAAAABJRU5ErkJggg=="
					},
					{
						BGStatus.normal,
						"iVBORw0KGgoAAAANSUhEUgAAABAAAAAPCAQAAABHeoekAAAAsUlEQVR4nGJgYJgsPmnjpLNocONkcQYY6NuUszjhLCrMWdy3Ca6g7WwMCowF47azcAV1ZyPORgJhBBjDYB1CQdnZUCywDKEg72zg2QAgDARjGMxHKEg/63vWDwh9wRgG0xAK4s56nfUEQi8w9oKy4hEKws+6YoHhCAV+Z52wQH+EArcdVpvtzqJCq81uO+AKdB0c9jmfRYUO+3QdGJAAB4MwgwgSFAaKUA0AAAAA//8DAF3VoUF20VPkAAAAAElFTkSuQmCC"
					},
					{
						BGStatus.onActive,
						"iVBORw0KGgoAAAANSUhEUgAAABAAAAAPCAQAAABHeoekAAAA70lEQVR4nKyNO27CQBRFX0kPEpuhYAUU2OAMmAgQX2EUBVaCSBOKNFlBoEHiUyBR3gUg8VkDaXDJnTHYhpp39MZ+7x7NiIiX7v956EF3cHoYTLfWRTSs3tT5tWAhbzpgs/Jxyd2ELuwnRvDxj51oWB2uCsQ2beMDZwo/kHu1GRRDXBwYL9COhCYcBt9o8HSwZHxABa1HYcL1Hk2M+T3jE2/UQ6EORV9ffDKvf3FWqEdCjWOJb2rFx8pMCrVIqHJRJlo5MigbYoI7z89caLoYIvjjZh4Kmaxav+MRtc5kJVYJSUoqRpKbl9UVAAD//wMA9FO9uJpkboQAAAAASUVORK5CYII="
					},
					{
						BGStatus.onNormal,
						"iVBORw0KGgoAAAANSUhEUgAAABAAAAAPCAQAAABHeoekAAAA+klEQVR4nKyPsUoDQRRFX2kfwa/IDwQCC2FBhYQExay4gukiRAsrbaysBBGi5gcsrUwQImI+QDiVVaJ+RLDIlt6d6Oxu7z3MzL55Z2ZYM7tZ6z/2KTIYvm8tLEW5HvbuO3Q4cGM5v70mLBq/wgV7BWIGJHwztRTlnIhdEbkRccJcwgP2lzN2csR8qf3CaSYc0RR37Lv1We1P2hxnQpc6t9r+0OkrrXMOadDNhJgNXT1zJ9PXL1WvS/ZCm1BsM1Uz4clVoR7xQouaoyVlxqavvBCOK6MqKXX96PKrMgrHXigHwaRGkWBSDiyXFSvZao6Sdv4tPwAAAP//AwBjObxD5Bz+QgAAAABJRU5ErkJggg=="
					}
				};
				RadioStyle = new GUIStyle(GUI.skin.toggle);
				RadioStyle.name = "custom_radio";
				RadioStyle.contentOffset = new Vector2(4f, RadioStyle.contentOffset.y);
				RadioStyle.margin.right = RadioStyle.margin.right + 6;
				Utl.EnumToList<BGStatus>().ForEach(delegate(BGStatus s)
				{
					Texture2D texture2D2 = new Texture2D(14, 14);
					tmpTexture2Ds = tmpTexture2Ds.Concat(new Texture2D[1] { texture2D2 }).ToArray();
					texture2D2.LoadImage(Convert.FromBase64String(radioBase64tex[s]));
					ChangeTexture2D(RadioStyle, s, texture2D2);
				});
				RadioStyleYellow = new GUIStyle(RadioStyle);
				ChangeColor(RadioStyleYellow, Color.yellow);
				CheckBoxStyle = new GUIStyle(GUI.skin.toggle);
				CheckBoxStyle.name = "custom_checkbox";
				CheckBoxStyle.contentOffset = new Vector2(2f, CheckBoxStyle.contentOffset.y);
				Utl.EnumToList<BGStatus>().ForEach(delegate(BGStatus s)
				{
					Texture2D texture2D2 = new Texture2D(16, 15);
					tmpTexture2Ds = tmpTexture2Ds.Concat(new Texture2D[1] { texture2D2 }).ToArray();
					texture2D2.LoadImage(Convert.FromBase64String(checkBoxBase64tex[s]));
					ChangeTexture2D(CheckBoxStyle, s, texture2D2);
				});
				CheckBoxStyleYellow = new GUIStyle(CheckBoxStyle);
				ChangeColor(CheckBoxStyleYellow, Color.yellow);
				CheckBoxStyleCyan = new GUIStyle(CheckBoxStyle);
				ChangeColor(CheckBoxStyleCyan, Color.cyan);
				texture2Ds = tmpTexture2Ds;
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
				void ChangeTexture2D(GUIStyle style, BGStatus status, Texture2D background)
				{
					switch (status)
					{
					case BGStatus.active:
						style.active.background = background;
						style.hover.background = background;
						break;
					case BGStatus.normal:
						style.normal.background = background;
						break;
					case BGStatus.onActive:
						style.onActive.background = background;
						style.onHover.background = background;
						break;
					case BGStatus.onNormal:
						style.onNormal.background = background;
						break;
					}
				}
			}
		}

		public enum BGStatus
		{
			active,
			normal,
			onActive,
			onNormal
		}

		public class GenericWindow : MonoBehaviour
		{
			internal Rect windowRect;

			private string windowTitle;

			private Vector2 scrollPosition;

			private PanelMessage message;

			private Text blockLayer;

			private Texture2D closeBoxTexture;

			private Texture2D closeBoxTextureHover;

			private static readonly Vector2Int closeBoxSize = Vector2Int.one * 16;

			private Subject<Unit> m_CloseAction_Subject;

			private Subject<Rect> m_MainAction_Subject;

			private bool active;

			private bool closeBoxHover;

			public int windowID { get; private set; }

			public IObservable<Unit> OnCloseActionAsObservable => m_CloseAction_Subject.TakeUntilDestroy(base.gameObject);

			public IObservable<Rect> OnMainActionAsObservable => m_MainAction_Subject.TakeUntilDestroy(base.gameObject);

			public string Message
			{
				get
				{
					return message.Message;
				}
				set
				{
					message.SetMessage(value);
				}
			}

			public GenericWindow()
			{
				active = false;
				windowID = GetHashCode();
				message = new PanelMessage();
				scrollPosition = Vector2.zero;
				m_MainAction_Subject = new Subject<Rect>();
				m_CloseAction_Subject = new Subject<Unit>();
			}

			public GenericWindow Initialize(Rect windowRect, string windowTitle)
			{
				this.windowRect = windowRect;
				this.windowTitle = windowTitle;
				return this;
			}

			private void Start()
			{
				message.Clear();
				blockLayer = Utl.CreateUIElementRoot(base.name, windowRect.size, GVar.RootCanvas.transform, worldPositionStays: false).AddComponent<Text>();
				blockLayer.alignment = TextAnchor.MiddleCenter;
				blockLayer.raycastTarget = true;
				blockLayer.gameObject.AddComponent<UI_NoControlCamera>();
				closeBoxTexture = new Texture2D(closeBoxSize.x, closeBoxSize.y);
				closeBoxTexture.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.CLOSE)));
				closeBoxTextureHover = UnityEngine.Object.Instantiate(closeBoxTexture);
				closeBoxTextureHover.SetPixels((from p in closeBoxTexture.GetPixels()
					select (!(0f < p.a)) ? p : new Color(Color.red.r, Color.red.g, Color.red.b, p.a)).ToArray());
				closeBoxTextureHover.Apply();
				active = true;
			}

			private void OnDestroy()
			{
				if (null != blockLayer)
				{
					UnityEngine.Object.Destroy(blockLayer.gameObject);
				}
			}

			private void WindowFunction(int window_ID)
			{
				using (new GUILayout.VerticalScope(Style.BoxStyle))
				{
					HorizontalLine();
					Func();
				}
				GUI.DragWindow();
			}

			private void Func()
			{
				if (!active)
				{
					return;
				}
				if (m_CloseAction_Subject.HasObservers)
				{
					string text = "CloseBox";
					GUIContent content = new GUIContent(closeBoxHover ? closeBoxTextureHover : closeBoxTexture, "CloseBox");
					Rect position = new Rect(windowRect.width - (float)(closeBoxSize.x + 6), 5f, closeBoxSize.x, closeBoxSize.y);
					if (GUI.Button(position, content, GUIStyle.none))
					{
						active = false;
						m_CloseAction_Subject.OnNext(Unit.Default);
						return;
					}
					if (Event.current.type == EventType.Repaint)
					{
						closeBoxHover = position.Contains(Event.current.mousePosition) && text == GUI.tooltip;
					}
				}
				using (new GUILayout.VerticalScope())
				{
					using (GUILayout.ScrollViewScope scrollViewScope = new GUILayout.ScrollViewScope(scrollPosition))
					{
						scrollPosition = scrollViewScope.scrollPosition;
						m_MainAction_Subject.OnNext(windowRect);
					}
					message.Display();
				}
			}

			private void OnGUI()
			{
				if (!active)
				{
					return;
				}
				if (m_CloseAction_Subject.HasObservers && Input.GetKeyDown(KeyCode.Escape))
				{
					active = false;
					m_CloseAction_Subject.OnNext(Unit.Default);
					DisableShortcutKeyInCurrentFrame();
					return;
				}
				Color backgroundColor = GUI.backgroundColor;
				GUI.backgroundColor = Style.backgroundColor;
				Matrix4x4 matrix = GUI.matrix;
				GUI.matrix = CurrentMatrix;
				if (Style.custom)
				{
					windowRect = GUILayout.Window(windowID, windowRect, WindowFunction, windowTitle, Style.WindowStyle);
				}
				else
				{
					windowRect = GUILayout.Window(windowID, windowRect, WindowFunction, windowTitle);
				}
				GUI.matrix = matrix;
				GUI.backgroundColor = backgroundColor;
				if ((EventType.MouseDrag == Event.current.type || Event.current.type == EventType.MouseDown) && Event.current.button == 0)
				{
					Event.current.Use();
				}
				if (null != blockLayer)
				{
					Vector3 localScale = GVar.RootCanvas.transform.localScale;
					blockLayer.rectTransform.position = new Vector2(windowRect.x - blockLayer.rectTransform.rect.x, NativeScreenSize.y - windowRect.y + blockLayer.rectTransform.rect.y) * localScale;
					blockLayer.rectTransform.sizeDelta = windowRect.size;
				}
			}
		}

		public class ModalDialog : MonoBehaviour
		{
			private int windowID;

			private Action okAction;

			private string message;

			private Rect windowRect;

			private Rect parentRect;

			private GUIStyle style;

			private bool init;

			public ModalDialog()
			{
				windowID = GetHashCode();
				windowRect = new Rect(0f, 0f, 200f, 100f);
				init = false;
				windowRect.position = Event.current.mousePosition;
			}

			public ModalDialog Initialize(string message, Rect parentRect, Action okAction = null)
			{
				this.message = message;
				this.okAction = okAction;
				this.parentRect = parentRect;
				windowRect.position += parentRect.position;
				return this;
			}

			private void Init()
			{
				if (init)
				{
					return;
				}
				init = !init;
				windowRect.width = Mathf.Max(GUI.skin.label.CalcSize(message).x + 20f, windowRect.width);
				Vector2 vector = new Vector2(10f, 20f);
				switch (PointRectCorner(windowRect.position, parentRect))
				{
				case GridLayoutGroup.Corner.UpperLeft:
					windowRect.x += vector.x;
					windowRect.y += vector.y;
					break;
				case GridLayoutGroup.Corner.UpperRight:
					windowRect.x -= windowRect.width + vector.x;
					windowRect.y += vector.y;
					break;
				case GridLayoutGroup.Corner.LowerRight:
					windowRect.x -= windowRect.width + vector.x;
					windowRect.y -= windowRect.height + vector.y;
					break;
				case GridLayoutGroup.Corner.LowerLeft:
					windowRect.x += vector.x;
					windowRect.y -= windowRect.height + vector.y;
					break;
				}
				Texture2D ng = Style.WindowStyle.normal.background;
				Texture2D texture = new Texture2D(ng.width, ng.height, TextureFormat.ARGB32, mipChain: false);
				Color color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
				Array.ForEach(Enumerable.Range(0, ng.width).ToArray(), delegate(int x)
				{
					Array.ForEach(Enumerable.Range(0, ng.height).ToArray(), delegate(int y)
					{
						float a = ng.GetPixel(x, y).a;
						if (0f < a)
						{
							color.a = ((0.8f <= a) ? 1f : a);
							texture.SetPixel(x, y, color);
						}
						else
						{
							texture.SetPixel(x, y, Color.clear);
						}
					});
				});
				texture.Apply();
				style = new GUIStyle(GUI.skin.window);
				style.normal.background = texture;
				GridLayoutGroup.Corner PointRectCorner(Vector2 pos, Rect rect)
				{
					if (new Rect(rect.x, rect.y, rect.width / 2f, rect.height / 2f).Contains(pos))
					{
						return GridLayoutGroup.Corner.UpperLeft;
					}
					if (new Rect(rect.x + rect.width / 2f, rect.y, rect.width / 2f, rect.height / 2f).Contains(pos))
					{
						return GridLayoutGroup.Corner.UpperRight;
					}
					if (new Rect(rect.x + rect.width / 2f, rect.y + rect.height / 2f, rect.width / 2f, rect.height / 2f).Contains(pos))
					{
						return GridLayoutGroup.Corner.LowerRight;
					}
					return GridLayoutGroup.Corner.LowerLeft;
				}
			}

			private void OnGUI()
			{
				Matrix4x4 matrix = GUI.matrix;
				GUI.matrix = CurrentMatrix;
				Init();
				windowRect = GUI.ModalWindow(windowID, windowRect, DoMyWindow, "", style);
				if ((EventType.MouseDrag == Event.current.type || Event.current.type == EventType.MouseDown) && Event.current.button == 0)
				{
					Event.current.Use();
				}
				GUI.matrix = matrix;
			}

			private void DoMyWindow(int windowID)
			{
				int num = 0;
				using (new GUILayout.VerticalScope())
				{
					Label(message);
					GUILayout.FlexibleSpace();
					num = Button(GUI.skin.button.CalcSize("Cancel").x, "", "OK", "Cancel");
				}
				if (0 < num)
				{
					if (1 == num)
					{
						okAction?.Invoke();
					}
					UnityEngine.Object.Destroy(this);
				}
			}
		}

		public class ModalDialog2 : MonoBehaviour
		{
			private int windowID;

			private Action okAction;

			private string message;

			private Rect windowRect;

			private Rect parentRect;

			private GUIStyle style;

			private bool init;

			public ModalDialog2()
			{
				windowID = GetHashCode();
				windowRect = new Rect(0f, 0f, 200f, 100f);
				init = false;
				windowRect.position = Event.current.mousePosition;
				Utl.LogOutput($"mousePosition: {windowRect.position}");
			}

			public ModalDialog2 Initialize(string message, Rect parentRect, Action okAction = null)
			{
				this.message = message;
				this.okAction = okAction;
				this.parentRect = parentRect;
				windowRect.position += parentRect.position;
				Utl.LogOutput($"windowRect: {windowRect}, parentRect: {parentRect}");
				return this;
			}

			private void Init()
			{
				if (init)
				{
					return;
				}
				init = !init;
				windowRect.width = Mathf.Max(GUI.skin.label.CalcSize(message).x + 20f, windowRect.width);
				Vector2 vector = new Vector2(10f, 20f);
				switch (PointRectCorner(windowRect.position, parentRect))
				{
				case GridLayoutGroup.Corner.UpperLeft:
					windowRect.x += vector.x;
					windowRect.y += vector.y;
					break;
				case GridLayoutGroup.Corner.UpperRight:
					windowRect.x -= windowRect.width + vector.x;
					windowRect.y += vector.y;
					break;
				case GridLayoutGroup.Corner.LowerRight:
					windowRect.x -= windowRect.width + vector.x;
					windowRect.y -= windowRect.height + vector.y;
					break;
				case GridLayoutGroup.Corner.LowerLeft:
					windowRect.x += vector.x;
					windowRect.y -= windowRect.height + vector.y;
					break;
				}
				Texture2D ng = Style.WindowStyle.normal.background;
				Texture2D texture = new Texture2D(ng.width, ng.height, TextureFormat.ARGB32, mipChain: false);
				Color color = Color.gray;
				Array.ForEach(Enumerable.Range(0, ng.width).ToArray(), delegate(int x)
				{
					Array.ForEach(Enumerable.Range(0, ng.height).ToArray(), delegate(int y)
					{
						float a = ng.GetPixel(x, y).a;
						if (0f < a)
						{
							color.a = ((0.8f <= a) ? 1f : a);
							texture.SetPixel(x, y, color);
						}
						else
						{
							texture.SetPixel(x, y, Color.clear);
						}
					});
				});
				texture.Apply();
				style = new GUIStyle(GUI.skin.window);
				style.normal.background = texture;
				GridLayoutGroup.Corner PointRectCorner(Vector2 pos, Rect rect)
				{
					if (new Rect(rect.x, rect.y, rect.width / 2f, rect.height / 2f).Contains(pos))
					{
						return GridLayoutGroup.Corner.UpperLeft;
					}
					if (new Rect(rect.x + rect.width / 2f, rect.y, rect.width / 2f, rect.height / 2f).Contains(pos))
					{
						return GridLayoutGroup.Corner.UpperRight;
					}
					if (new Rect(rect.x + rect.width / 2f, rect.y + rect.height / 2f, rect.width / 2f, rect.height / 2f).Contains(pos))
					{
						return GridLayoutGroup.Corner.LowerRight;
					}
					return GridLayoutGroup.Corner.LowerLeft;
				}
			}

			private void OnGUI()
			{
				Init();
				Texture2D ng = Style.WindowStyle.normal.background;
				Texture2D texture = new Texture2D(ng.width, ng.height, TextureFormat.ARGB32, mipChain: false);
				Color color = Color.gray;
				Array.ForEach(Enumerable.Range(0, ng.width).ToArray(), delegate(int x)
				{
					Array.ForEach(Enumerable.Range(0, ng.height).ToArray(), delegate(int y)
					{
						float a = ng.GetPixel(x, y).a;
						if (0f < a)
						{
							color.a = ((0.8f <= a) ? 1f : a);
							texture.SetPixel(x, y, color);
						}
						else
						{
							texture.SetPixel(x, y, Color.clear);
						}
					});
				});
				texture.Apply();
				style = new GUIStyle(GUI.skin.window);
				style.normal.background = texture;
				Matrix4x4 matrix = GUI.matrix;
				GUI.matrix = CurrentMatrix;
				windowRect = GUI.ModalWindow(windowID, windowRect, DoMyWindow, "", style);
				GUI.matrix = matrix;
				if ((EventType.MouseDrag == Event.current.type || Event.current.type == EventType.MouseDown) && Event.current.button == 0)
				{
					Event.current.Use();
				}
			}

			private void DoMyWindow(int windowID)
			{
				int num = 0;
				using (new GUILayout.VerticalScope())
				{
					Label(message);
					GUILayout.FlexibleSpace();
					num = Button(GUI.skin.button.CalcSize("Cancel").x, "", "OK", "Cancel");
				}
				if (0 < num)
				{
					if (1 == num)
					{
						okAction?.Invoke();
					}
					UnityEngine.Object.Destroy(this);
				}
			}
		}

		public class SimpleWindow : MonoBehaviour
		{
			private Action okAction;

			private string message;

			private Rect windowRect;

			private SimpleWindow()
			{
				windowRect = new Rect(0f, 0f, 200f, 100f);
			}

			public SimpleWindow Initialize(string message, Rect parentRect, Action okAction = null)
			{
				this.message = message;
				this.okAction = okAction;
				windowRect.width = Mathf.Max(GUI.skin.label.CalcSize(message).x + 20f, windowRect.width);
				windowRect.position = Event.current.mousePosition + parentRect.position;
				Vector2 vector = new Vector2(10f, 20f);
				switch (PointRectCorner(windowRect.position, parentRect))
				{
				case GridLayoutGroup.Corner.UpperLeft:
					windowRect.x += vector.x;
					windowRect.y += vector.y;
					break;
				case GridLayoutGroup.Corner.UpperRight:
					windowRect.x -= windowRect.width + vector.x;
					windowRect.y += vector.y;
					break;
				case GridLayoutGroup.Corner.LowerRight:
					windowRect.x -= windowRect.width + vector.x;
					windowRect.y -= windowRect.height + vector.y;
					break;
				case GridLayoutGroup.Corner.LowerLeft:
					windowRect.x += vector.x;
					windowRect.y -= windowRect.height + vector.y;
					break;
				}
				return this;
			}

			private void Start()
			{
				base.gameObject.AddComponent<GenericWindow>().Initialize(windowRect, "Test").OnCloseActionAsObservable.Subscribe(delegate
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}).AddTo(this);
			}

			private GridLayoutGroup.Corner PointRectCorner(Vector2 pos, Rect rect)
			{
				if (new Rect(rect.x, rect.y, rect.width / 2f, rect.height / 2f).Contains(pos))
				{
					return GridLayoutGroup.Corner.UpperLeft;
				}
				if (new Rect(rect.x + rect.width / 2f, rect.y, rect.width / 2f, rect.height / 2f).Contains(pos))
				{
					return GridLayoutGroup.Corner.UpperRight;
				}
				if (new Rect(rect.x + rect.width / 2f, rect.y + rect.height / 2f, rect.width / 2f, rect.height / 2f).Contains(pos))
				{
					return GridLayoutGroup.Corner.LowerRight;
				}
				return GridLayoutGroup.Corner.LowerLeft;
			}
		}

		public class TestPanel : MonoBehaviour
		{
			private Rect windowRect;

			private TestPanel()
			{
				windowRect = new Rect(80f, 50f, 500f, 500f);
			}

			public static void Toggle(bool add = true)
			{
				TestPanel componentInChildren = GVar.RootObj.GetComponentInChildren<TestPanel>();
				if (null != componentInChildren)
				{
					UnityEngine.Object.Destroy(componentInChildren.gameObject);
				}
				else if (add)
				{
					Utl.NewGameObject("TestPanel", GVar.RootObj.transform).AddComponent<TestPanel>();
				}
			}

			private void Start()
			{
				base.gameObject.AddComponent<GenericWindow>().Initialize(windowRect, "Test").OnCloseActionAsObservable.Subscribe(delegate
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}).AddTo(this);
			}
		}

		public class PanelMessage
		{
			private string message;

			private string prefix;

			private string suffix;

			private GUIStyle style;

			public string Message
			{
				get
				{
					return message;
				}
				set
				{
					SetMessage(value);
				}
			}

			public PanelMessage()
			{
				message = "";
				prefix = "";
				suffix = "";
				GUIStyleState normal = new GUIStyleState
				{
					textColor = Color.yellow
				};
				style = new GUIStyle();
				style.normal = normal;
			}

			public void SetMessage(string message)
			{
				this.message = message;
			}

			public void SetMessage(string prefix, string message)
			{
				this.prefix = prefix;
				this.message = message;
			}

			public void SetPrefix(string prefix)
			{
				this.prefix = prefix;
			}

			public void SetSuffix(string suffix)
			{
				this.suffix = suffix;
			}

			public void Clear()
			{
				prefix = "";
				message = "";
				suffix = "";
			}

			public void Display(bool horizontal = true)
			{
				if ("" == message)
				{
					return;
				}
				if (horizontal)
				{
					GUILayout.FlexibleSpace();
					HorizontalLine();
				}
				string text = "";
				if ("" != prefix)
				{
					text = prefix + " ";
				}
				string text2 = "";
				if ("" != suffix)
				{
					text2 = " " + suffix;
				}
				using (new GUILayout.HorizontalScope(GUI.skin.box))
				{
					GUILayout.Label(text + message, style, GUILayout.ExpandWidth(expand: false));
					GUILayout.FlexibleSpace();
					GUILayout.Label(text2, style, GUILayout.ExpandWidth(expand: false));
				}
			}
		}

		public class PointerClickComponent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
		{
			private Subject<Unit> m_OnPointerClick;

			public IObservable<Unit> OnPointerClickAsObservable => m_OnPointerClick.TakeUntilDestroy(base.gameObject);

			public PointerClickComponent()
			{
				m_OnPointerClick = new Subject<Unit>();
			}

			public void OnNext()
			{
				Utl.LogOutput("OnNext");
				m_OnPointerClick.OnNext(Unit.Default);
			}

			public void OnPointerClick(PointerEventData eventData)
			{
				OnNext();
			}
		}

		public class UI_NoControlCameraTest : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
		{
			private CameraControl_Ver2 camCtrl;

			private bool over;

			private void Start()
			{
				if (null == camCtrl)
				{
					GameObject gameObject = GameObject.FindGameObjectWithTag("MainCamera");
					if ((bool)gameObject)
					{
						camCtrl = gameObject.GetComponent<CameraControl_Ver2>();
					}
				}
				(from _ in this.OnMouseUpAsObservable()
					where null != camCtrl
					where Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)
					select _).Subscribe(delegate
				{
					camCtrl.NoCtrlCondition = () => false;
				}).AddTo(this);
				(from _ in this.OnMouseDownAsObservable()
					where null != camCtrl
					where Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)
					where over
					select _).Subscribe(delegate
				{
					camCtrl.NoCtrlCondition = () => true;
				}).AddTo(this);
			}

			public void OnPointerEnter(PointerEventData eventData)
			{
				over = true;
				Utl.LogOutput("Enter");
			}

			public void OnPointerExit(PointerEventData eventData)
			{
				over = false;
				Utl.LogOutput("Exit");
			}
		}

		public class ScreenFade
		{
			private GameObject panelObj;

			private CanvasGroup canvasGroup;

			private SemaphoreSlim semaphoreNowFading;

			private Image panelImage;

			public GameObject PanelObj => panelObj;

			public bool NowFading => 1 > semaphoreNowFading.CurrentCount;

			public ScreenFade(Color color)
				: this()
			{
				panelImage.color = color;
			}

			public ScreenFade()
			{
				panelImage = UICreator.CreatePanel(((null != GVar.UICanvas && GVar.UICanvas.enabled) ? GVar.UICanvas : GVar.RootCanvas).gameObject, "FadePanel");
				panelImage.transform.SetAsFirstSibling();
				panelObj = panelImage.gameObject;
				RectTransform rectTransform = panelImage.rectTransform;
				rectTransform.anchorMin = new Vector2(0f, 0f);
				rectTransform.anchorMax = new Vector2(1f, 1f);
				rectTransform.offsetMin = new Vector2(0f, 0f);
				rectTransform.offsetMax = new Vector2(0f, 0f);
				panelImage.sprite = UICreator.GetStandardResources.fill;
				panelImage.color = new Color32(74, 74, 74, byte.MaxValue);
				canvasGroup = panelObj.AddComponent<CanvasGroup>();
				canvasGroup.alpha = 0f;
				semaphoreNowFading = new SemaphoreSlim(1, 1);
			}

			public void Destroy()
			{
				if (null != panelObj)
				{
					UnityEngine.Object.Destroy(panelObj);
				}
			}

			public async UniTask FadeOut(float seconds = 0.12f)
			{
				if (null == canvasGroup)
				{
					return;
				}
				if (0f >= seconds)
				{
					canvasGroup.alpha = 1f;
					return;
				}
				await semaphoreNowFading.WaitAsync();
				try
				{
					canvasGroup.alpha = 0f;
					await CanvasGroupFadeIn(canvasGroup, seconds);
				}
				finally
				{
					semaphoreNowFading.Release();
				}
			}

			public async UniTask FadeIn(float seconds = 0.12f, bool destroy = true)
			{
				if (null == canvasGroup)
				{
					return;
				}
				if (0f >= seconds)
				{
					canvasGroup.alpha = 0f;
					return;
				}
				await semaphoreNowFading.WaitAsync();
				try
				{
					canvasGroup.alpha = 1f;
					await CanvasGroupFadeOut(canvasGroup, seconds);
					if (destroy)
					{
						Destroy();
					}
				}
				finally
				{
					semaphoreNowFading.Release();
				}
			}
		}

		internal static readonly Vector2 NativeScreenSize = new Vector2(1920f, 1080f);

		internal static readonly Matrix4x4 CurrentMatrix = Matrix4x4.TRS(new Vector3(0f, 0f, 0f), Quaternion.identity, new Vector3((float)Screen.width / NativeScreenSize.x, (float)Screen.height / NativeScreenSize.y, 1f));

		internal static float sliderOffset = 201f;

		private static List<KeyCode> disableKeyCodes = new List<KeyCode>();

		private static Texture2D ColorToAlpha(Texture2D src, float alpha)
		{
			Texture2D texture2D = new Texture2D(src.width, src.height, src.format, src.mipmapCount == -1);
			for (int i = 0; i < src.width; i++)
			{
				for (int j = 0; j < src.height; j++)
				{
					Color pixel = src.GetPixel(i, j);
					if (true)
					{
						pixel.a = alpha;
					}
					texture2D.SetPixel(i, j, pixel);
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static void DrawLabelWithOutline(Rect rect, string text)
		{
			DrawLabelWithOutline(rect, text, Style.LabelStyleM, Color.white, Color.black);
		}

		public static void DrawLabelWithOutline(Rect rect, string text, GUIStyle style, Color txtColor, Color outlineColor, int outlineThickness = 1)
		{
			Color textColor = style.normal.textColor;
			Color color = GUI.color;
			style.normal.textColor = outlineColor;
			GUI.color = outlineColor;
			Rect position = rect;
			rect.x -= outlineThickness;
			rect.y -= outlineThickness;
			while (rect.x++ < position.x + (float)outlineThickness)
			{
				GUI.Label(rect, text, style);
			}
			rect.x--;
			while (rect.y++ < position.y + (float)outlineThickness)
			{
				GUI.Label(rect, text, style);
			}
			rect.y--;
			while (rect.x-- > position.x - (float)outlineThickness)
			{
				GUI.Label(rect, text, style);
			}
			rect.x++;
			while (rect.y-- > position.y - (float)outlineThickness)
			{
				GUI.Label(rect, text, style);
			}
			style.normal.textColor = txtColor;
			GUI.color = txtColor;
			GUI.Label(position, text, style);
			style.normal.textColor = textColor;
			GUI.color = color;
		}

		public static bool SetToggle(string path, bool value = true)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return !value;
			}
			return SetToggle(GameObject.Find(path), value);
		}

		public static bool SetToggle(GameObject go, bool value = true)
		{
			return SetToggle(go?.GetComponent<Toggle>(), value);
		}

		public static bool SetToggle(Toggle toggle, bool value = true)
		{
			if (null == toggle)
			{
				Utl.LogOutput("not found: Toggle");
				return !value;
			}
			if (toggle.isOn != value)
			{
				toggle.isOn = value;
			}
			return toggle.isOn;
		}

		public static async UniTask<bool> WaitForSceneLoaded<T>(string name = null, [CallerMemberName] string callerMemberName = "", [CallerFilePath] string callerFilePath = "") where T : Behaviour
		{
			float startTime = Time.realtimeSinceStartup;
			int startFrame = Time.frameCount;
			if (string.IsNullOrWhiteSpace(name))
			{
				string[] array = (from i in Enumerable.Range(0, SceneManager.sceneCount)
					select SceneManager.GetSceneAt(i) into s
					where s.GetRootGameObjects().Any((GameObject o) => null != o.GetComponent<T>())
					select s.name).ToArray();
				if (array != null && !string.IsNullOrWhiteSpace(array.First()))
				{
					name = array.First();
				}
				else
				{
					name = typeof(T).Name;
				}
			}
			Utl.LogOutput($"WaitForSceneLoaded({name}): Start({Path.GetFileName(callerFilePath)}), {SceneManager.GetActiveScene().name}, IsNowLoadingFade: {Manager.Scene.IsNowLoadingFade}");
			await UniTask.WaitUntil(() => null != Manager.Scene.GetRootComponent<T>(name) && Manager.Scene.GetRootComponent<T>(name).enabled);
			Utl.LogOutput($"WaitForSceneLoaded({name}): End({Path.GetFileName(callerFilePath)}), {Time.realtimeSinceStartup - startTime:00.00}({Time.frameCount - startFrame}), {SceneManager.GetActiveScene().name}, IsNowLoadingFade: {Manager.Scene.IsNowLoadingFade}");
			return true;
		}

		public static async UniTask<bool> WaitForInteractable<T>(string path)
		{
			bool result = false;
			await UniTask.WaitForEndOfFrame();
			GameObject go = null;
			foreach (int item in Enumerable.Range(0, 50))
			{
				_ = item;
				if (null == go)
				{
					go = GameObject.Find(path);
				}
				if (null != go && go.activeSelf)
				{
					if (typeof(T) == typeof(Button))
					{
						Button component = go.GetComponent<Button>();
						if (null != component)
						{
							result = component.enabled && component.IsInteractable();
						}
					}
					else if (typeof(T) == typeof(Toggle))
					{
						Toggle component2 = go.GetComponent<Toggle>();
						if (null != component2)
						{
							result = component2.enabled && component2.IsInteractable();
						}
					}
				}
				if (result)
				{
					return result;
				}
				await UniTask.WaitForEndOfFrame();
			}
			return result;
		}

		public static bool InvokeButton(string path)
		{
			return InvokeButton(GameObject.Find(path));
		}

		public static bool InvokeButton(GameObject go)
		{
			if (null == go)
			{
				return false;
			}
			Button component = go.GetComponent<Button>();
			if (null == component)
			{
				return false;
			}
			if (!component.IsActive())
			{
				return false;
			}
			if (component.onClick.GetPersistentEventCount() + component.onClick.GetRuntimeEventCount() == 0)
			{
				return false;
			}
			component.onClick.Invoke();
			return true;
		}

		public static bool IsInteractableButton(string path)
		{
			return IsInteractableButton(GameObject.Find(path));
		}

		public static bool IsInteractableButton(GameObject go)
		{
			if (null == go)
			{
				return false;
			}
			Button component = go.GetComponent<Button>();
			if (null == component)
			{
				return false;
			}
			return component.IsInteractable();
		}

		public static void SpaceEM(int count = 1)
		{
			GUILayout.Space(count * 6);
		}

		public static string ButtonS(params string[] buttonLabels)
		{
			return ButtonS(horizontal: true, 0f, null, buttonLabels);
		}

		public static string ButtonS(float width = 0f, params string[] buttonLabels)
		{
			return ButtonS(horizontal: true, width, null, buttonLabels);
		}

		public static string ButtonS(bool horizontal = true, params string[] buttonLabels)
		{
			return ButtonS(horizontal, 0f, null, buttonLabels);
		}

		public static string ButtonS(bool horizontal = true, float width = 0f, GUIStyle style = null, params string[] buttonLabels)
		{
			int num = Button(horizontal, width, style, buttonLabels);
			if (0 < num)
			{
				return buttonLabels.Where((string l) => !string.IsNullOrEmpty(l)).ToArray()[num - 1];
			}
			return string.Empty;
		}

		public static int Button(params string[] buttonLabels)
		{
			return Button(horizontal: true, 0f, null, buttonLabels);
		}

		public static int Button(float width = 0f, params string[] buttonLabels)
		{
			return Button(horizontal: true, width, null, buttonLabels);
		}

		public static int Button(bool horizontal = true, params string[] buttonLabels)
		{
			return Button(horizontal, 0f, null, buttonLabels);
		}

		public static int Button(bool horizontal = true, float width = 0f, GUIStyle style = null, params string[] buttonLabels)
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			int result = 0;
			int num = 0;
			foreach (string text in buttonLabels)
			{
				if (string.Empty == text)
				{
					if (0 < num && buttonLabels.Length > num + 1)
					{
						SpaceEM(2);
					}
					else
					{
						GUILayout.FlexibleSpace();
					}
					continue;
				}
				if (num > 0)
				{
					SpaceEM();
				}
				if (0f == width)
				{
					width = GUI.skin.button.CalcSize("MM").x;
				}
				if (style == null)
				{
					style = GUI.skin.button;
				}
				if (GUILayout.Button(text, style, GUILayout.MinWidth(width), GUILayout.ExpandWidth(expand: false)))
				{
					result = num + 1;
				}
				num++;
			}
			if (horizontal)
			{
				GUILayout.EndHorizontal();
			}
			return result;
		}

		public static float ButtonPlusMinusDelta(bool horizontal = true, float delta = 1f)
		{
			switch (ButtonPlusMinus(horizontal))
			{
			case 1:
				return delta;
			case 2:
				return 0f - delta;
			default:
				return 0f;
			}
		}

		public static int ButtonPlusMinus(bool horizontal = true)
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			GUI.skin.button.CalcSize("+");
			bool flag = ButtonMinus(horizontal: false);
			bool num = ButtonPlus(horizontal: false);
			if (horizontal)
			{
				GUILayout.EndHorizontal();
			}
			if (!num)
			{
				if (!flag)
				{
					return 0;
				}
				return 2;
			}
			return 1;
		}

		public static bool ButtonMinus(bool horizontal = true)
		{
			return ButtonPlus(horizontal, plus: false);
		}

		public static bool ButtonPlus(bool horizontal = true, bool plus = true)
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			bool result = GUILayout.Button(plus ? "+" : "-", GUILayout.MinWidth(GUI.skin.button.CalcSize("+").x), GUILayout.ExpandWidth(expand: false));
			if (horizontal)
			{
				GUILayout.EndHorizontal();
			}
			return result;
		}

		public static float Slider(float value, float left, float right, float width = 80f)
		{
			return GUILayout.HorizontalSlider(value, left, right, Style.HorizontalSliderStyle, GUI.skin.horizontalSliderThumb, GUILayout.MinWidth(width), GUILayout.ExpandWidth(expand: false));
		}

		public static float ValueControllerAngle(float labelWidth = 0f, string label = "", float angle = 0f, bool reset = false, float resetValue = 0f, float contentWidth = 0f)
		{
			return ValueControllerAngle(labelWidth, label, angle, -180f, 180f, reset, resetValue, contentWidth);
		}

		public static float ValueControllerAngle(string label = "", float angle = 0f, float min = -180f, float max = 180f, bool reset = false, float resetValue = 0f, float contentWidth = 0f)
		{
			return ValueControllerAngle(label, angle, min, max, reset, resetValue, contentWidth);
		}

		public static float ValueControllerAngle(float labelWidth = 0f, string label = "", float angle = 0f, float min = -180f, float max = 180f, bool reset = false, float resetValue = 0f, float contentWidth = 0f)
		{
			using (new GUILayout.HorizontalScope())
			{
				float num = LabelAndValueFloat(horizontal: false, labelWidth, label, angle);
				if (angle != num)
				{
					angle = Utl.CollectAngle(num);
				}
				GUILayout.Space(2f);
				if (ButtonMinus(horizontal: false))
				{
					angle = Utl.CollectAngle(angle + -5f);
				}
				float num2 = ((!(0f < contentWidth)) ? Slider(angle, min, max) : Slider(angle, min, max, contentWidth - labelWidth - sliderOffset));
				if (angle != num2)
				{
					angle = num2;
				}
				if (ButtonPlus(horizontal: false))
				{
					angle = Utl.CollectAngle(angle + 5f);
				}
				if (reset)
				{
					GUILayout.FlexibleSpace();
					if (1 == Button(false, "Reset"))
					{
						angle = resetValue;
						GUI.FocusControl(string.Empty);
					}
				}
			}
			return angle;
		}

		public static float ValueControllerFloat(string label, float value, float delta, float min, float max, bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerFloat(horizontal: true, 0f, label, value, delta, min, max, "0.0", reset, resetValue, contentWidth, slider);
		}

		public static float ValueControllerFloat(float labelWidth, string label, float value, float delta, float min, float max, bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerFloat(horizontal: true, labelWidth, label, value, delta, min, max, "0.0", reset, resetValue, contentWidth, slider);
		}

		public static float ValueControllerFloat(float labelWidth, string label, float value, float delta, float min, float max, string format = "0.0", bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerFloat(horizontal: true, labelWidth, label, value, delta, min, max, format, reset, resetValue, contentWidth, slider);
		}

		public static float ValueControllerFloat(string label, float value, float delta, float min, float max, string format = "0.0", bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerFloat(horizontal: true, 0f, label, value, delta, min, max, format, reset, resetValue, contentWidth, slider);
		}

		public static float ValueControllerFloat(bool horizontal, float labelWidth, string label, float value, float delta, float min, float max, bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerFloat(horizontal, labelWidth, label, value, delta, min, max, "0.0", reset, resetValue, contentWidth, slider);
		}

		public static float ValueControllerFloat(bool horizontal, string label, float value, float delta, float min, float max, string format = "0.0", bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerFloat(horizontal, 0f, label, value, delta, min, max, format, reset, resetValue, contentWidth, slider);
		}

		public static float ValueControllerFloat(bool horizontal, float labelWidth, string label, float value, float delta, float min, float max, string format = "0.0", bool reset = false, float resetValue = 0f, float contentWidth = 0f, bool slider = true)
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			float num = LabelAndValueFloat(horizontal: false, labelWidth, label, value, format);
			if (value != num)
			{
				value = Mathf.Clamp(num, min, max);
			}
			if (ButtonMinus(horizontal: false))
			{
				value = Mathf.Clamp(value - delta, min, max);
			}
			if (slider)
			{
				float num2 = ((!(0f < contentWidth)) ? Slider(value, min, max) : Slider(value, min, max, contentWidth - labelWidth - sliderOffset));
				if (value != num2)
				{
					value = num2;
				}
			}
			if (ButtonPlus(horizontal: false))
			{
				value = Mathf.Clamp(value + delta, min, max);
			}
			if (reset)
			{
				GUILayout.FlexibleSpace();
				if (1 == Button(false, "Reset"))
				{
					value = resetValue;
					GUI.FocusControl(string.Empty);
				}
			}
			if (horizontal)
			{
				GUILayout.EndHorizontal();
			}
			return value;
		}

		public static int ValueControllerInt(float labelWidth, string label, int value, int delta, int min, int max, bool reset = false, int resetValue = 0, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerInt(horizontal: true, labelWidth, label, value, delta, min, max, reset, resetValue, contentWidth, slider);
		}

		public static int ValueControllerInt(string label, int value, int delta, int min, int max, bool reset = false, int resetValue = 0, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerInt(horizontal: true, 0f, label, value, delta, min, max, reset, resetValue, contentWidth, slider);
		}

		public static int ValueControllerInt(bool horizontal, string label, int value, int delta, int min, int max, bool reset = false, int resetValue = 0, float contentWidth = 0f, bool slider = true)
		{
			return ValueControllerInt(horizontal, 0f, label, value, delta, min, max, reset, resetValue, contentWidth, slider);
		}

		public static int ValueControllerInt(bool horizontal, float labelWidth, string label, int value, int delta, int min, int max, bool reset = false, int resetValue = 0, float contentWidth = 0f, bool slider = true)
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			int num = LabelAndValueInt(horizontal: false, labelWidth, label, value);
			if (value != num)
			{
				value = Mathf.Clamp(num, min, max);
			}
			if (ButtonMinus(horizontal: false))
			{
				value = Mathf.Clamp(value - delta, min, max);
			}
			if (slider)
			{
				int num2 = ((!(0f < contentWidth)) ? ((int)Slider(value, min, max)) : ((int)Slider(value, min, max, contentWidth - labelWidth - sliderOffset)));
				if (value != num2)
				{
					value = num2;
				}
			}
			if (ButtonPlus(horizontal: false))
			{
				value = Mathf.Clamp(value + delta, min, max);
			}
			if (reset)
			{
				GUILayout.FlexibleSpace();
				if (1 == Button(false, "Reset"))
				{
					value = resetValue;
					GUI.FocusControl(string.Empty);
				}
			}
			if (horizontal)
			{
				GUILayout.EndHorizontal();
			}
			return value;
		}

		public static async UniTask WaitForFrame(int count = 8)
		{
			await UniTask.DelayFrame(count);
		}

		public static void HorizontalLine()
		{
			GUILayout.Box(GUIContent.none, Style.HorizontalLineStyle);
		}

		public static float LabelAndValueFloat(string label = "", float value = 0f, string format = "0.0")
		{
			return LabelAndValueFloat(horizontal: true, 0f, label, value, format);
		}

		public static float LabelAndValueFloat(bool horizontal = true, string label = "", float value = 0f, string format = "0.0")
		{
			return LabelAndValueFloat(horizontal, 0f, label, value, format);
		}

		public static float LabelAndValueFloat(bool horizontal = true, float labelWidth = 0f, string label = "", float value = 0f, string format = "0.0")
		{
			string text = value.ToString(format);
			string text2 = LabelAndValue(horizontal, labelWidth, label, text);
			if (text != text2 && float.TryParse(text2, out var result))
			{
				value = result;
			}
			return value;
		}

		public static int LabelAndValueInt(string label = "", int value = 0)
		{
			return LabelAndValueInt(horizontal: true, 0f, label, value);
		}

		public static int LabelAndValueInt(bool horizontal = true, string label = "", int value = 0)
		{
			return LabelAndValueInt(horizontal, 0f, label, value);
		}

		public static int LabelAndValueInt(float labelWidth = 0f, string label = "", int value = 0)
		{
			return LabelAndValueInt(horizontal: true, labelWidth, label, value);
		}

		public static int LabelAndValueInt(bool horizontal = true, float labelWidth = 0f, string label = "", int value = 0)
		{
			string text = value.ToString();
			string text2 = LabelAndValue(horizontal, labelWidth, label, text);
			if (text != text2 && int.TryParse(text2, out var result))
			{
				value = result;
			}
			return value;
		}

		public static void LabelR(params string[] texts)
		{
			Label(horizontal: true, 0f, Style.LabelStyleR, texts);
		}

		public static void LabelR(bool horizontal = true, params string[] texts)
		{
			Label(horizontal, 0f, Style.LabelStyleR, texts);
		}

		public static void LabelR(bool horizontal = true, float width = 0f, params string[] texts)
		{
			Label(horizontal, width, Style.LabelStyleR, texts);
		}

		public static void Label(params string[] texts)
		{
			Label(horizontal: true, 0f, null, texts);
		}

		public static void Label(bool horizontal, params string[] texts)
		{
			Label(horizontal, 0f, null, texts);
		}

		public static void Label(bool horizontal, GUIStyle style, params string[] texts)
		{
			Label(horizontal, 0f, style, texts);
		}

		public static void Label(bool horizontal, float width, params string[] texts)
		{
			Label(horizontal, width, null, texts);
		}

		public static void Label(bool horizontal = true, float width = 0f, GUIStyle style = null, params string[] texts)
		{
			if (texts.Length == 0)
			{
				return;
			}
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			if (style == null)
			{
				style = GUI.skin.label;
			}
			int index = 0;
			Array.ForEach(texts, delegate(string text)
			{
				if (string.IsNullOrEmpty(text))
				{
					if (0 < index && texts.Length > index + 1)
					{
						SpaceEM(2);
					}
					else
					{
						GUILayout.FlexibleSpace();
					}
				}
				else
				{
					if (0f >= width)
					{
						width = style.CalcSize(text).x * 1.05f;
					}
					GUILayout.Label(text, style, GUILayout.MinWidth(width), GUILayout.MaxWidth(width), GUILayout.ExpandWidth(expand: false), GUILayout.ExpandHeight(expand: false));
				}
				index++;
			});
			if (horizontal)
			{
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
		}

		public static string LabelAndValue(params string[] items)
		{
			return LabelAndValue(horizontal: true, 0f, 0f, items);
		}

		public static string LabelAndValue(bool horizontal = true, params string[] items)
		{
			return LabelAndValue(horizontal, 0f, 0f, items);
		}

		public static string LabelAndValue(bool horizontal = true, float labelWidth = 0f, params string[] items)
		{
			return LabelAndValue(horizontal, labelWidth, 0f, items);
		}

		public static string LabelAndValue(bool horizontal = true, float labelWidth = 0f, float fieldWidth = 0f, params string[] items)
		{
			if (1 > items.Length)
			{
				return string.Empty;
			}
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			for (int i = 0; items.Length > i; i++)
			{
				if (i == 0)
				{
					if (!string.IsNullOrWhiteSpace(items[i]))
					{
						string text = (items[i].EndsWith(": ") ? items[i] : (items[i] + ": "));
						if (0f < labelWidth)
						{
							GUILayout.Label(text, Style.LabelStyleR, GUILayout.MinWidth(labelWidth), GUILayout.ExpandWidth(expand: false));
						}
						else
						{
							GUILayout.Label(text, Style.LabelStyleR, GUILayout.ExpandWidth(expand: false));
						}
					}
				}
				else
				{
					if (0f == fieldWidth)
					{
						fieldWidth = GUI.skin.textField.CalcSize("-000.0").x;
					}
					items[i] = GUILayout.TextField(items[i], GUILayout.MinWidth(fieldWidth), GUILayout.ExpandWidth(expand: false));
				}
			}
			if (horizontal)
			{
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
			if (1 < items.Length)
			{
				return items[1];
			}
			return string.Empty;
		}

		public static T RandomEnumValue<T>() where T : struct
		{
			Array values = Enum.GetValues(typeof(T));
			return (T)values.GetValue(UnityEngine.Random.Range(0, values.Length));
		}

		public static int ArrayToggle<T>(T[] array, int val = 0, int rows = 0, float width = 0f, Action<int> mouseOverAction = null, Action<int> mouseOutAction = null)
		{
			return ArrayToggle(horizontal: true, array, val, rows, width, mouseOverAction, mouseOutAction);
		}

		public static int ArrayToggle<T>(bool horizontal, T[] array, int val = 0, int rows = 0, float width = 0f, Action<int> mouseOverAction = null, Action<int> mouseOutAction = null)
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			GUILayoutOption[] array2 = new GUILayoutOption[1] { GUILayout.ExpandWidth(expand: false) };
			if (0f < width)
			{
				array2 = array2.Union(new GUILayoutOption[1] { GUILayout.MinWidth(width) }).ToArray();
			}
			string text = "RadioButtonHover";
			int num = 0;
			foreach (T val2 in array)
			{
				if (0 < rows && 0 < num && num % rows == 0)
				{
					GUILayout.FlexibleSpace();
					GUILayout.EndHorizontal();
					GUILayout.BeginHorizontal();
				}
				if (GUILayout.Toggle(val == num, new GUIContent($"{val2}", text), Style.RadioStyle, array2) && val != num)
				{
					val = num;
				}
				if (Event.current.type == EventType.Repaint)
				{
					if (GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition) && text == GUI.tooltip)
					{
						mouseOverAction?.Invoke(num);
					}
					else
					{
						mouseOutAction?.Invoke(num);
					}
				}
				num++;
			}
			if (horizontal)
			{
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
			return val;
		}

		public static T EnumToggle<T>(bool horizontal, T val, bool alignWidth) where T : struct
		{
			return EnumToggle(horizontal: true, val, 0, alignWidth);
		}

		public static T EnumToggle<T>(T val, int cols = 0, bool alignWidth = true) where T : struct
		{
			return EnumToggle(horizontal: true, val, cols, alignWidth);
		}

		public static T EnumToggle<T>(bool horizontal, T val, int cols = 0, bool alignWidth = true) where T : struct
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			GUILayoutOption[] array = new GUILayoutOption[1] { GUILayout.ExpandWidth(expand: false) };
			if (alignWidth)
			{
				float num = Mathf.Max((from e in Utl.EnumToList<T>()
					select Style.RadioStyle.CalcSize($"{e}").x).ToArray());
				array = array.Union(new GUILayoutOption[1] { GUILayout.MinWidth(num + 4f) }).ToArray();
			}
			int num2 = 0;
			foreach (T item in Utl.EnumToList<T>())
			{
				if (0 < cols && 0 < num2 && num2 % cols == 0)
				{
					GUILayout.FlexibleSpace();
					GUILayout.EndHorizontal();
					GUILayout.BeginHorizontal();
				}
				if (GUILayout.Toggle($"{item}" == $"{val}", $"{item}", Style.RadioStyle, array) && $"{item}" != $"{val}")
				{
					val = item;
				}
				num2++;
			}
			if (horizontal)
			{
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
			return val;
		}

		public static T EnumArrayToggle<T>(T[] vals, T val, int cols = 0, bool alignWidth = true) where T : struct
		{
			return EnumArrayToggle(horizontal: true, vals, val, cols, alignWidth);
		}

		public static T EnumArrayToggle<T>(bool horizontal, T[] vals, T val, int cols = 0, bool alignWidth = true) where T : struct
		{
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			GUILayoutOption[] array = new GUILayoutOption[1] { GUILayout.ExpandWidth(expand: false) };
			if (alignWidth)
			{
				float num = Mathf.Max(vals.Select((T e) => Style.RadioStyle.CalcSize($"{e}").x).ToArray());
				array = array.Union(new GUILayoutOption[1] { GUILayout.MinWidth(num + 4f) }).ToArray();
			}
			int num2 = 0;
			foreach (T val2 in vals)
			{
				if (0 < cols && 0 < num2 && num2 % cols == 0)
				{
					GUILayout.FlexibleSpace();
					GUILayout.EndHorizontal();
					GUILayout.BeginHorizontal();
				}
				if (GUILayout.Toggle($"{val2}" == $"{val}", $"{val2}", Style.RadioStyle, array) && $"{val2}" != $"{val}")
				{
					val = val2;
				}
				num2++;
			}
			if (horizontal)
			{
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
			return val;
		}

		public static Dictionary<T, bool> DictCheckBox<T>(Dictionary<T, bool> dic) where T : struct
		{
			return DictCheckBox(horizontal: true, dic, 0);
		}

		public static Dictionary<T, bool> DictCheckBox<T>(bool horizontal, Dictionary<T, bool> dic) where T : struct
		{
			return DictCheckBox(horizontal, dic, 0);
		}

		public static Dictionary<T, bool> DictCheckBox<T>(Dictionary<T, bool> dic, int rows) where T : struct
		{
			return DictCheckBox(horizontal: true, dic, rows);
		}

		public static Dictionary<T, bool> DictCheckBox<T>(bool horizontal, Dictionary<T, bool> dic, int rows) where T : struct
		{
			Dictionary<T, bool> dictionary = new Dictionary<T, bool>();
			if (horizontal)
			{
				GUILayout.BeginHorizontal();
			}
			int num = 0;
			foreach (KeyValuePair<T, bool> item in dic)
			{
				if (0 < rows && 0 < num && num % rows == 0)
				{
					GUILayout.FlexibleSpace();
					GUILayout.EndHorizontal();
					GUILayout.BeginHorizontal();
				}
				dictionary.Add(item.Key, GUILayout.Toggle(item.Value, $"{item.Key}", Style.CheckBoxStyle, GUILayout.ExpandWidth(expand: false)));
				num++;
			}
			if (horizontal)
			{
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
			return dictionary;
		}

		public static bool CheckBox(bool value = true)
		{
			return CheckBox(value, 0f, "", "", Style.CheckBoxStyle);
		}

		public static bool CheckBox(bool value = true, params GUILayoutOption[] options)
		{
			return CheckBox(value, 0f, "", "", Style.CheckBoxStyle, options);
		}

		public static bool CheckBox(bool value = true, string text = "", params GUILayoutOption[] options)
		{
			return CheckBox(value, 0f, text, "", Style.CheckBoxStyle, options);
		}

		public static bool CheckBox(bool value = true, float width = 0f, string text = "", params GUILayoutOption[] options)
		{
			return CheckBox(value, width, text, "", Style.CheckBoxStyle, options);
		}

		public static bool CheckBox(bool value, float width, string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return CheckBox(value, width, text, "", style, options);
		}

		public static bool CheckBox(bool value, string text, GUIStyle style, params GUILayoutOption[] options)
		{
			return CheckBox(value, 0f, text, "", style, options);
		}

		public static bool CheckBox(bool value, string text, string tooltip, GUIStyle style, params GUILayoutOption[] options)
		{
			return CheckBox(value, 0f, text, tooltip, style, options);
		}

		public static bool CheckBox(bool value, float width, string text, string tooltip, GUIStyle style, params GUILayoutOption[] options)
		{
			options = options.Union(new GUILayoutOption[1] { GUILayout.ExpandWidth(expand: false) }).ToArray();
			if (0f < width)
			{
				options = options.Union(new GUILayoutOption[1] { GUILayout.Width(width) }).ToArray();
			}
			if (string.IsNullOrEmpty(text))
			{
				options = options.Union(new GUILayoutOption[1] { GUILayout.Width(16f) }).ToArray();
			}
			if (string.IsNullOrEmpty(tooltip))
			{
				return GUILayout.Toggle(value, text, style, options);
			}
			return GUILayout.Toggle(value, new GUIContent(text, tooltip), style, options);
		}

		public static Texture2D CreateReadabeTexture2D(Texture2D texture2d)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(texture2d.width, texture2d.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
			Graphics.Blit(texture2d, temporary);
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = temporary;
			Texture2D texture2D = new Texture2D(texture2d.width, texture2d.height);
			texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			return texture2D;
		}

		public static GameObject CopyAndSetParent(GameObject source, GameObject parent, bool worldPositionStays = true, string name = null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(source);
			gameObject.transform.SetParent(parent.transform, worldPositionStays);
			if (!string.IsNullOrWhiteSpace(name))
			{
				gameObject.name = name;
			}
			return gameObject;
		}

		public static bool DisableShortcutKeyInCurrentFrame(KeyCode keyCode = KeyCode.Escape)
		{
			bool result = !disableKeyCodes.Any((KeyCode kc) => keyCode == kc);
			DisableShortcutKey();
			Observable.NextFrame().Subscribe(delegate
			{
				DisableShortcutKey(mode: true);
			});
			return result;
			void DisableShortcutKey(bool mode = false)
			{
				if (mode)
				{
					if (disableKeyCodes.Any((KeyCode kc) => keyCode == kc))
					{
						disableKeyCodes.Remove(keyCode);
					}
				}
				else
				{
					disableKeyCodes.Add(keyCode);
				}
				if (!(null == GVar.ShortcutKey) && GVar.ShortcutKey.procList != null)
				{
					int num = GVar.ShortcutKey.procList.FindIndex((ShortcutKey.Proc proc) => proc.keyCode == keyCode);
					if (-1 < num)
					{
						GVar.ShortcutKey.procList[num].enabled = mode;
					}
				}
			}
		}

		public static Vector2 MousePositionLeftBottomOrigin()
		{
			return (new Vector2(0f, Screen.height) - Event.current.mousePosition) * new Vector2(-1f, 1f);
		}

		public static bool RectContainsMousePosition(RectTransform rectTransform)
		{
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, MousePositionLeftBottomOrigin(), null, out localPoint);
			return rectTransform.rect.Contains(localPoint);
		}

		public static bool PointerClick(GameObject gameObject)
		{
			if (null == gameObject || !gameObject.activeSelf)
			{
				return false;
			}
			PointerEventData eventData = new PointerEventData(EventSystem.current);
			ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerClickHandler);
			return true;
		}

		[DllImport("user32.dll")]
		public static extern bool SetCursorPos(int X, int Y);

		public static void SetMousePosition(Vector2Int pos)
		{
			SetCursorPos(pos.x, pos.y);
		}

		public static void BandicamStartAndStop()
		{
			if (!Def.Debug && ConfigManager.Config.privateUse && new string[2] { "C:\\Program Files\\Bandicam\\bdcam.exe", "C:\\Program Files (x86)\\Bandicam\\bdcam.exe" }.Any((string path) => File.Exists(path)))
			{
				short key = (short)0;
				short key2 = (short)192;
				INPUT[] array = new INPUT[4]
				{
					NewInput(key, 0),
					NewInput(key2, 0),
					NewInput(key2, 2),
					NewInput(key, 2)
				};
				NativeMethods.SendInput(array.Length, ref array[0], Marshal.SizeOf(array[0]));
			}
			INPUT NewInput(short num, int method)
			{
				return new INPUT
				{
					type = 1,
					ui = new INPUT_UNION
					{
						keyboard = new KEYBDINPUT
						{
							wVk = num,
							wScan = (short)NativeMethods.MapVirtualKey(num, 0),
							dwFlags = (1 | method),
							dwExtraInfo = IntPtr.Zero,
							time = 0
						}
					}
				};
			}
		}

		public static GameObject DrawRect(RectTransform rectTransform)
		{
			return DrawRect(rectTransform, Color.blue);
		}

		public static GameObject DrawRect(RectTransform rectTransform, Color color)
		{
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>();
			float num = ((null != componentInParent) ? componentInParent.scaleFactor : 1f);
			Vector2[] points = LineStrip.Rect2LinePoints(new Rect(rectTransform.rect.x * num, rectTransform.rect.y * num, rectTransform.rect.width * num, rectTransform.rect.height * num), rectTransform.localPosition * num);
			return Utl.NewGameObject("LineStrip", rectTransform.parent, worldPositionStays: false).AddComponent<LineStrip>().Initialize(points, 1.5f, color)
				.gameObject;
		}

		public static Image DrawBox(RectTransform rectTransform)
		{
			return DrawBox(rectTransform, Color.white.ChangeAlpha(0.5f));
		}

		public static Image DrawBox(RectTransform rectTransform, Color color, bool child = false)
		{
			if (null == rectTransform)
			{
				return null;
			}
			RectTransform rectTransform2;
			if (child)
			{
				rectTransform2 = UICreator.CreateUIObject("", rectTransform.gameObject).GetComponent<RectTransform>();
				rectTransform2.sizeDelta = rectTransform.sizeDelta;
			}
			else
			{
				rectTransform2 = rectTransform;
			}
			Image image = rectTransform2.gameObject.AddComponent<Image>();
			image.sprite = UICreator.GetStandardResources.background;
			image.type = Image.Type.Sliced;
			image.color = color;
			return image;
		}

		public static async UniTask CanvasGroupFadeOut(CanvasGroup canvasGroup, float seconds = 0.12f)
		{
			while (null != canvasGroup && 0f < canvasGroup.alpha)
			{
				canvasGroup.alpha -= 1f / seconds * Time.deltaTime;
				await UniTask.Yield();
			}
			if (null != canvasGroup)
			{
				canvasGroup.alpha = 0f;
			}
		}

		public static async UniTask CanvasGroupFadeIn(CanvasGroup canvasGroup, float seconds = 0.12f)
		{
			while (null != canvasGroup && 1f > canvasGroup.alpha)
			{
				canvasGroup.alpha += 1f / seconds * Time.deltaTime;
				await UniTask.Yield();
			}
			if (null != canvasGroup)
			{
				canvasGroup.alpha = 1f;
			}
		}
	}
}
