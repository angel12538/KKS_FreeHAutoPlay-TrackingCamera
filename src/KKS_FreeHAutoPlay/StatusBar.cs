using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using ActionGame;
using Cysharp.Threading.Tasks;
using Illusion.Component;
using Illusion.Extensions;
using InputAsRx.Triggers;
using KKS_Common;
using Manager;
using SaveData;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KKS_FreeHAutoPlay
{
	public class StatusBar : MonoBehaviour
	{
		private RectTransform indicatorRT;

		private Image circleImage;

		private Text circleText;

		private Text circleDescriptionText;

		private static readonly Vector2 ImageSize = new Vector2(64f, 64f);

		private static readonly Color DefaultColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0.6f);

		private static readonly int DefaultFontSize = 24;

		private Image gearImage;

		private Text gearText;

		private float gearTimer;

		private Image playImage;

		private Text infoText;

		private Button sceneEndButton;

		private static readonly float Offset = 5f;

		private FreeHAutoPlay.Settings settings;

		private CanvasGroup indicatorCG;

		private CanvasGroup infoTextCG;

		private bool pointerEnter;

		public LogText logText { get; private set; }

		public static StatusBar Instance => GVar.RootCanvas.GetComponentInChildren<StatusBar>();

		public Text InformationText => infoText;

		public Image PlayImage => playImage;

		public static void Toggle(bool add = true)
		{
			StatusBar instance = Instance;
			if (null != instance)
			{
				UnityEngine.Object.Destroy(instance.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("StatusBar", GVar.RootCanvas.transform, worldPositionStays: false).AddComponent<StatusBar>();
			}
		}

		public StatusBar()
		{
			circleImage = null;
			circleText = null;
			circleDescriptionText = null;
			gearImage = null;
			gearText = null;
			gearTimer = 0f;
			playImage = null;
			infoText = null;
			sceneEndButton = null;
			pointerEnter = false;
			(from scene in ObservableSceneEvent.SceneUnloadedAsObservable()
				where "HProc" == scene.name
				select scene).Subscribe(delegate
			{
				Toggle(add: false);
			}).AddTo(this);
		}

		private void Start()
		{
			FreeHAutoPlay.ResetInitialAccessoryDic();
			settings = FreeHAutoPlay.Settings.LoadSettings();
			if (!settings.enableToggleHUI && null != GVar.UICanvas && !GVar.UICanvas.enabled)
			{
				MainController.ToggleShowHInterface();
			}
			GVar.HFlag = Manager.Scene.GetRootComponent<HFlag>("HProc");
			GVar.HSceneProc = Manager.Scene.GetRootComponent<HSceneProc>("HProc");
			GVar.ShortcutKey = Manager.Scene.GetRootComponent<ShortcutKey>("HProc");
			sceneEndButton = GVar.HSceneProc.sprite.btnEnd;
			indicatorRT = UICreator.CreateUIObject("Indicator", base.gameObject).GetComponent<RectTransform>();
			indicatorRT.sizeDelta = ImageSize;
			indicatorRT.pivot = Utl.Pivot(TextAnchor.LowerLeft);
			indicatorCG = indicatorRT.gameObject.AddComponent<CanvasGroup>();
			circleImage = CreateImage(PictType.CIRCLE, ImageSize, DefaultColor, indicatorRT);
			circleImage.type = Image.Type.Filled;
			circleImage.fillMethod = Image.FillMethod.Radial360;
			circleImage.fillOrigin = 2;
			circleImage.fillAmount = 0f;
			circleImage.fillClockwise = false;
			circleText = CreateText($"{PictType.CIRCLE}", ImageSize, DefaultColor, DefaultFontSize, TextAnchor.MiddleCenter, indicatorRT);
			circleText.rectTransform.localPosition += new Vector3(0f, (float)circleText.fontSize / 3f, 0f);
			circleDescriptionText = CreateText("Description", ImageSize, DefaultColor, 12, TextAnchor.MiddleCenter, indicatorRT);
			circleDescriptionText.rectTransform.localPosition -= new Vector3(0f, (float)circleDescriptionText.fontSize * 1.2f, 0f);
			gearImage = CreateImage(PictType.GEAR, ImageSize, DefaultColor, indicatorRT);
			gearImage.enabled = false;
			gearText = CreateText($"{PictType.GEAR}", ImageSize, new Color(Color.gray.r, Color.gray.g, Color.gray.b, 0.6f), (int)((float)DefaultFontSize * 0.6f), TextAnchor.MiddleCenter, indicatorRT);
			gearText.rectTransform.localPosition += new Vector3(0f, (float)gearText.fontSize * -1f, 0f);
			gearText.enabled = false;
			playImage = CreateImage(PictType.PLAY, ImageSize, DefaultColor, indicatorRT);
			infoText = CreateText("Information", new Vector2(Screen.width * 2, ImageSize.y), DefaultColor, Def.Debug ? 12 : ((int)((float)DefaultFontSize * 0.8f)), TextAnchor.LowerLeft, base.gameObject.transform);
			infoText.rectTransform.pivot = Utl.Pivot(TextAnchor.LowerLeft);
			infoText.enabled = settings.showInformation;
			infoText.transform.SetAsFirstSibling();
			infoTextCG = infoText.gameObject.AddComponent<CanvasGroup>();
			Refresh();
			FreeHAutoPlay ap = GVar.RootObj.AddComponent<FreeHAutoPlay>().Initialize(this);
			circleImage.raycastTarget = true;
			circleImage.GetOrAddComponent<EventTrigger>();
			circleImage.OnPointerClickAsObservable().Subscribe(delegate
			{
				ap.CancelH();
			}).AddTo(this);
			playImage.raycastTarget = true;
			playImage.GetOrAddComponent<EventTrigger>();
			playImage.OnPointerClickAsObservable().Subscribe(delegate
			{
				ap.PlayHExclusive().Forget();
			}).AddTo(this);
			infoText.raycastTarget = true;
			ObservableEventTrigger orAddComponent = indicatorRT.GetOrAddComponent<ObservableEventTrigger>();
			(from _ in infoText.OnPointerEnterAsObservable().Merge(from _ in orAddComponent.OnPointerEnterAsObservable()
					where FreeHAutoPlay.CanAutoPlay
					select _)
				where !settings.showIndicator
				select _).Subscribe(delegate
			{
				pointerEnter = true;
				ShowIndicator();
			}).AddTo(this);
			(from _ in infoText.OnPointerExitAsObservable().Merge(from _ in orAddComponent.OnPointerExitAsObservable()
					where FreeHAutoPlay.CanAutoPlay
					select _)
				where !settings.showIndicator
				select _).Subscribe(delegate
			{
				pointerEnter = false;
				HideIndicator();
			}).AddTo(this);
			if (!settings.showIndicator)
			{
				HideIndicator(0f);
			}
			Hooks.HSceneProc_ChangeAnimator_PostFixAsObservable.Subscribe(delegate
			{
				Refresh();
			}).AddTo(this);
			ReactiveProperty<bool> canvasEnabledRP = new ReactiveProperty<bool>(GVar.UICanvas.enabled);
			(from _ in this.UpdateAsObservable()
				where null != GVar.UICanvas
				select _).Subscribe(delegate
			{
				canvasEnabledRP.Value = GVar.UICanvas.enabled;
			}).AddTo(this);
			canvasEnabledRP.Subscribe(delegate
			{
				RefreshPosition();
			}).AddTo(this);
			if (settings.unlockAllAnimations)
			{
				FreeHAutoPlay.UnlockAllAnimations();
			}
			if (settings.extendActionSubMenu)
			{
				new FreeHAutoPlay.AnimInfoStars();
			}
			Hooks.OnHSprite_CreateMotionList_PostfixAsObservable.Subscribe(delegate((int kind, HSprite hSprite) val)
			{
				FreeHAutoPlay.AdjustActionSubMenuSize(val.kind, val.hSprite, !settings.extendActionSubMenu);
			}).AddTo(this);
			(from _ in this.UpdateAsObservable()
				where null != gearImage && gearImage.enabled
				select _).Subscribe(delegate
			{
				gearImage.transform.rotation *= Quaternion.AngleAxis(1f, Vector3.back);
				gearText.text = $"{(int)(gearTimer += Time.deltaTime)}";
			}).AddTo(this);
			(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.Space)
					select KeyCode.Space).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where settings != null && settings.enableToggleHUI
				select _).Subscribe(delegate
			{
				MainController.ToggleShowHInterface();
			}).AddTo(this);
			string pictMenuPath = "/KKS_TrackingCamera/Canvas/AdjustAndSettingsPictMenu/PictMenuItem_";
			UniTask.Void(async delegate
			{
				CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
				GameObject obj = null;
				await UniTask.WaitUntil(delegate
				{
					obj = GameObject.Find($"{pictMenuPath}{PictType.GEAR}");
					return null != obj;
				}, PlayerLoopTiming.Update, cancellationTokenOnDestroy);
				obj?.GetComponentInChildren<RawImage>()?.OnPointerClickAsObservable().Subscribe(delegate
				{
					RawImage rawImage = GameObject.Find($"{pictMenuPath}{PictType.FEMALE}")?.GetComponentInChildren<RawImage>();
					Vector2Int vector2Int = ((null == rawImage) ? Vector2Int.zero : (rawImage.rectTransform.PositionRightTop() - Vector2Int.up * 80));
					FreeHAutoPlay.SettingsWindow.Toggle(open: true, vector2Int.x, vector2Int.y);
				}).AddTo(this);
			});
			if (Def.Debug)
			{
				Rect rect = new Rect(0f, circleImage.rectTransform.rect.height, Screen.width, Screen.height);
				logText = LogText.New(rect, base.gameObject.transform, TextAnchor.LowerLeft);
				Camera.main.GetComponent<CameraControl_Ver2>();
				this.UpdateAsObservable().Subscribe(delegate
				{
				}).AddTo(this);
				Observable.Interval(TimeSpan.FromSeconds(1.0)).Subscribe(delegate
				{
				}).AddTo(this);
				Utl.LogOutput(string.Format("Statusbar: {0}, {1}, [{2}]", SceneManager.GetActiveScene().name, SceneManager.sceneCount, string.Join(", ", Manager.Scene.NowSceneNames)));
			}
			base.transform.SetAsFirstSibling();
		}

		[Conditional("DEBUG")]
		public void Log(string key, string value = "")
		{
			logText?.Log(key, value);
		}

		private void OnDestroy()
		{
			FreeHAutoPlay.SettingsWindow.Toggle(open: false);
			FreeHAutoPlay component = GVar.RootObj.GetComponent<FreeHAutoPlay>();
			if (null != component)
			{
				UnityEngine.Object.Destroy(component);
			}
		}

		public static Image CreateImage(PictType pictType, Vector2 imageSize, Color color, Transform parent)
		{
			GameObject obj = Utl.CreateUIElementRoot($"Image_{pictType}", imageSize, parent, worldPositionStays: false);
			Texture2D texture2D = new Texture2D((int)imageSize.x, (int)imageSize.y);
			texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(pictType)));
			Image image = obj.AddComponent<Image>();
			image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), Vector2.zero);
			image.type = Image.Type.Simple;
			image.preserveAspect = true;
			image.color = color;
			image.raycastTarget = false;
			return image;
		}

		public static Text CreateText(string name, Vector2 size, Color color, int fontSize, TextAnchor anchor, Transform parent)
		{
			GameObject obj = Utl.CreateUIElementRoot("Text_" + name, size);
			obj.transform.SetParent(parent, worldPositionStays: false);
			Text text = obj.AddComponent<Text>();
			obj.AddComponent<Outline>();
			text.text = "";
			text.font = Utl.DefaultFont;
			text.color = color;
			text.fontSize = fontSize;
			text.alignment = anchor;
			text.raycastTarget = false;
			return text;
		}

		public void Refresh()
		{
			RefreshPosition();
			RefreshCharaNameText();
		}

		private void RefreshPosition()
		{
			if (!(null == GVar.HFlag) && !(null == GVar.UICanvas) && !(null == sceneEndButton))
			{
				RectTransform component = sceneEndButton.GetComponent<RectTransform>();
				Vector3 localScale = component.localScale;
				if (GVar.UICanvas.enabled)
				{
					indicatorRT.localPosition = component.localPosition + new Vector3((1f - component.pivot.x) * component.rect.width * localScale.x + Offset, 0f - Offset, 0f);
				}
				else
				{
					indicatorRT.localPosition = component.localPosition + new Vector3(0f - component.pivot.x * component.rect.width * localScale.x + Offset, 0f - Offset, 0f);
				}
				if (FreeHAutoPlay.CanAutoPlay)
				{
					infoText.rectTransform.position = indicatorRT.position + new Vector3(indicatorRT.rect.width * GVar.RootCanvas.scaleFactor + Offset, 0f, 0f);
					RefreshImage();
				}
				else
				{
					infoText.rectTransform.position = indicatorRT.position + new Vector3(Offset, 0f, 0f);
					RefreshImage(show: false);
				}
			}
		}

		private void RefreshImage(bool show = true)
		{
			if (!(null == circleImage) && !(null == GVar.HFlag) && !(null == GVar.UICanvas))
			{
				if (!show)
				{
					ActivePlayImage(show);
					circleImage.enabled = show;
					circleText.enabled = show;
					circleDescriptionText.enabled = show;
					gearImage.enabled = show;
					gearText.enabled = show;
				}
				else if ("Idle" == GVar.HFlag.nowAnimStateName)
				{
					ActivePlayImage();
					circleImage.enabled = false;
					circleText.enabled = false;
					circleDescriptionText.enabled = false;
					gearImage.enabled = false;
					gearText.enabled = false;
				}
				else
				{
					ActivePlayImage(active: false);
				}
			}
		}

		private void ActivePlayImage(bool active = true)
		{
			playImage?.gameObject.SetActiveIfDifferent(active);
		}

		public void SettingsShowIndicator(bool show)
		{
			settings.showIndicator = show;
			if (show)
			{
				ShowIndicator();
			}
			else
			{
				HideIndicator(0f);
			}
		}

		public void ShowIndicator()
		{
			if (!(null == indicatorCG) && !(null == infoTextCG))
			{
				indicatorCG.alpha = 1f;
				infoTextCG.alpha = 1f;
			}
		}

		public void HideIndicator(float seconds = 0.3f)
		{
			if (null == indicatorCG || null == infoTextCG)
			{
				return;
			}
			if (0f == seconds)
			{
				indicatorCG.alpha = 0f;
				infoTextCG.alpha = 0f;
				return;
			}
			UniTask.Void(async delegate
			{
				float before = indicatorCG.alpha;
				float dt = 0f;
				while (1f > dt && null != indicatorCG && null != infoTextCG)
				{
					if (pointerEnter)
					{
						return;
					}
					dt += 1f / seconds * Time.deltaTime;
					indicatorCG.alpha = Mathf.Lerp(before, 0f, dt);
					infoTextCG.alpha = indicatorCG.alpha;
					await UniTask.Yield();
				}
				if (null != indicatorCG && null != infoTextCG)
				{
					indicatorCG.alpha = 0f;
					infoTextCG.alpha = 0f;
				}
			});
		}

		private void RefreshCharaNameText()
		{
			infoText.SetTextWithResize(InfoText());
		}

		private static string InfoText()
		{
			string text = string.Empty;
			if (null == GVar.HFlag)
			{
				return text;
			}
			string text2 = "  ";
			foreach (Heroine item in GVar.HFlag.lstHeroine)
			{
				if (GVar.HFlag.lstHeroine.First() != item)
				{
					text += "、";
				}
				string empty = string.Empty;
				empty = ((!Utl.IsHalfByRegex(item.firstname) || !Utl.IsHalfByRegex(item.lastname)) ? (empty + item.lastname.Trim() + item.firstname.Trim()) : (empty + item.firstname.Trim() + " " + item.lastname.Trim()));
				if (!string.IsNullOrEmpty(item.nickname) && empty != item.nickname && item.firstname.Trim() != item.nickname && item.lastname.Trim() != item.nickname)
				{
					empty = empty + "(" + item.nickname + ")";
				}
				if (!string.IsNullOrEmpty(empty))
				{
					empty = Utl.Colored(empty, "#ffff00a0");
				}
				if (0 <= item.personality && Enum.GetNames(typeof(Def.Personality)).Length > item.personality)
				{
					empty += text2;
					empty += Utl.Colored($"{Enum.ToObject(typeof(Def.Personality), item.personality)}({item.HExperience.ToString()})", "#00ff00a0");
				}
				float bust = ChaUtl.BustSizeBySlider(item.chaCtrl);
				float num = ChaUtl.Height(item.chaCtrl);
				(float, string, string) tuple = ChaUtl.BustSlider(num, bust);
				empty = empty + text2 + Utl.Colored($"{num:0}cm", "#f5f5f5a0");
				empty = empty + text2 + Utl.Colored(bust.ToString("0.0") + "cm(" + tuple.Item3 + ")", "#ffff00a0");
				if (GVar.HFlag.nowAnimationInfo != null && !string.IsNullOrEmpty(GVar.HFlag.nowAnimationInfo.nameAnimation))
				{
					text = Utl.Colored(GVar.HFlag.nowAnimationInfo.nameAnimation, "#00ffffa0") + text2;
				}
				text += empty;
				ActionMap component = GVar.HFlag.gameObject.GetComponent<ActionMap>();
				if (null != component)
				{
					string text3 = component.ConvertDisplayName(component.no);
					if (!string.IsNullOrEmpty(text3))
					{
						text = text + text2 + Utl.Colored(text3, "#9933FFa0");
					}
				}
			}
			return text;
		}

		private static string NameAnimation(HFlag hFlag)
		{
			if (Utl.IsJapanese(GVar.HFlag.nowAnimationInfo.nameAnimation))
			{
				return GVar.HFlag.nowAnimationInfo.nameAnimation;
			}
			string text = Utl.KpAnimName(GVar.HFlag.nowAnimationInfo.paramFemale.path.file);
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return GVar.HFlag.nowAnimationInfo.nameAnimation;
		}

		public void SetCircle(float current, float max, string description, Color color)
		{
			if (null == gearImage)
			{
				return;
			}
			ActivePlayImage(active: false);
			if (gearImage.enabled)
			{
				gearImage.enabled = false;
				gearText.enabled = false;
			}
			if (!circleImage.enabled)
			{
				circleImage.enabled = true;
				circleText.enabled = true;
				circleDescriptionText.enabled = true;
			}
			circleText.color = DefaultColor;
			circleImage.color = new Color(color.r, color.g, color.b, DefaultColor.a);
			circleDescriptionText.color = circleImage.color;
			circleDescriptionText.text = description;
			float num = 0f;
			int num2 = 0;
			if (0f < max)
			{
				num = 1f - current / max;
				num2 = (int)max - (int)current;
			}
			if (circleImage.fillAmount != num)
			{
				circleImage.fillAmount = num;
			}
			if (!(circleText.text != num2.ToString()))
			{
				return;
			}
			if (0 < num2)
			{
				string text = num2.ToString();
				circleText.text = text;
				switch (text.Length)
				{
				case 1:
					circleText.fontSize = DefaultFontSize + 2;
					break;
				case 2:
					circleText.fontSize = DefaultFontSize;
					break;
				case 3:
					circleText.fontSize = DefaultFontSize - 2;
					break;
				default:
					circleText.fontSize = DefaultFontSize - 4;
					break;
				}
			}
			else
			{
				circleText.text = "";
				circleDescriptionText.text = "";
			}
		}

		public void ShowGear()
		{
			if (!(null == gearImage) && !gearImage.enabled)
			{
				gearImage.enabled = true;
				gearText.enabled = true;
				gearTimer = 0f;
				ActivePlayImage(active: false);
				circleImage.enabled = false;
				circleText.enabled = false;
				circleDescriptionText.enabled = false;
				circleImage.fillAmount = 0f;
				circleText.text = "GEAR";
			}
		}

		public void FadeOut(float seconds)
		{
			if (!(null == circleImage))
			{
				StartCoroutine(FadeOutCorouthine(seconds));
			}
		}

		private IEnumerator FadeOutCorouthine(float seconds)
		{
			FadeCircle(0f, seconds);
			yield return new WaitForSeconds(seconds);
			ClearCircle();
			RefreshImage();
		}

		public void FadeCircle(float alpha, float seconds)
		{
			if (!(null == circleImage))
			{
				circleImage.CrossFadeAlpha(alpha, seconds, ignoreTimeScale: true);
				circleText.CrossFadeAlpha(alpha, seconds, ignoreTimeScale: true);
				circleDescriptionText.CrossFadeAlpha(alpha, seconds, ignoreTimeScale: true);
				gearImage.CrossFadeAlpha(alpha, seconds, ignoreTimeScale: true);
				gearText.CrossFadeAlpha(alpha, seconds, ignoreTimeScale: true);
			}
		}

		public void ClearCircle()
		{
			if (!(null == gearImage))
			{
				if (gearImage.enabled)
				{
					gearImage.enabled = false;
					gearText.enabled = false;
					circleImage.enabled = true;
					circleText.enabled = true;
					circleDescriptionText.enabled = true;
				}
				if (0f != circleImage.fillAmount || "" != circleText.text)
				{
					circleImage.fillAmount = 0f;
					circleText.text = "";
					circleDescriptionText.text = "";
				}
				gearImage.color = DefaultColor;
				circleImage.color = DefaultColor;
				circleText.color = DefaultColor;
				circleDescriptionText.color = DefaultColor;
			}
		}
	}
}
