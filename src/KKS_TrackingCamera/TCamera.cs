using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Illusion.Extensions;
using InputAsRx.Triggers;
using KKS_Common;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

namespace KKS_TrackingCamera
{
	public class TCamera : MonoBehaviour
	{
		private class ModalPanelButtons
		{
			private Button[] buttons;

			private RectTransform[] buttonRTs;

			private Vector2Int startPos;

			private Text titleText;

			private string title;

			private Subject<string> subject;

			public Button[] Buttons => buttons;

			private ModalPanelButtons()
			{
				titleText = null;
				title = string.Empty;
				subject = new Subject<string>();
			}

			public ModalPanelButtons(string title, RectTransform panelRT, Vector2Int pos, params string[] buttonLabels)
				: this(title, panelRT, pos, 0, buttonLabels)
			{
			}

			public ModalPanelButtons(string title, RectTransform panelRT, Vector2Int pos, int width = 0, params string[] buttonLabels)
				: this()
			{
				startPos = pos;
				List<Button> list = new List<Button>();
				float num = 0f;
				if (!string.IsNullOrWhiteSpace(title))
				{
					this.title = title;
					titleText = LabelL(panelRT.gameObject, title, pos);
				}
				foreach (string buttonLabel in buttonLabels)
				{
					Button button = UIParts.Button(panelRT.gameObject, buttonLabel, Vector2Int.zero);
					RectTransform component = button.GetComponent<RectTransform>();
					component.SetAnchor(AnchorPresets.TopLeft);
					component.SetPivot(PivotPresets.TopLeft);
					num = Mathf.Max(num, component.rect.width);
					list.Add(button);
					button.OnClickAsObservable().Subscribe(delegate
					{
						subject.OnNext(buttonLabel);
					}).AddTo(button);
				}
				buttons = list.ToArray();
				buttonRTs = buttons.Select((Button bt) => bt.transform as RectTransform).ToArray();
				num = ((width == 0) ? num : ((float)width));
				foreach (RectTransform item in buttons.Select((Button button2) => button2.transform as RectTransform))
				{
					if (num != item.rect.width)
					{
						item.sizeDelta += Vector2.right * (num - item.rect.width);
					}
				}
				AlignInGrid();
			}

			public void SetTitleValue(string value)
			{
				SetTitleValue(titleText, title, value);
			}

			public static void SetTitleValue(Text text, string title, string value)
			{
				text.text = Utl.InfoString(title, value);
			}

			public IObservable<string> OnClickAsObservable()
			{
				return subject;
			}

			public Button Button(int index)
			{
				if (-1 >= index || buttons.Length <= index)
				{
					return null;
				}
				return buttons[index];
			}

			public void AlignInGrid(int maxColumns = 5, int padding = 5)
			{
				Vector2Int vector2Int = startPos;
				if (null != titleText)
				{
					titleText.rectTransform.anchoredPosition = vector2Int;
					vector2Int.y -= (int)(titleText.rectTransform.rect.height * 5f / 6f);
				}
				foreach (int item in Enumerable.Range(0, buttons.Length))
				{
					if (item != 0 && item % maxColumns == 0)
					{
						vector2Int.x = startPos.x;
						vector2Int.y -= (int)buttonRTs.First().rect.height + padding;
					}
					RectTransform rectTransform = buttonRTs[item];
					rectTransform.anchoredPosition = vector2Int;
					vector2Int.x += (int)rectTransform.rect.width + padding;
				}
			}

			public void ChangeButtonSize(int index = 0, int width = 0, int height = 0, bool align = true)
			{
				if (0 <= index && buttonRTs.Length > index && (0 < width || 0 < height))
				{
					if (0 < width)
					{
						buttonRTs[index].sizeDelta = new Vector2Int(width, (int)buttonRTs[index].rect.height);
					}
					if (0 < height)
					{
						buttonRTs[index].sizeDelta = new Vector2Int((int)buttonRTs[index].rect.width, height);
					}
					if (align)
					{
						AlignInGrid();
					}
				}
			}

			public Vector2 MaxSize(Vector2 maxSize)
			{
				Rect rect = WholeRect();
				maxSize.x = Mathf.Max(maxSize.x, rect.xMax);
				maxSize.y = Mathf.Max(maxSize.y, Mathf.Abs(rect.yMin));
				return maxSize;
			}

			public Rect WholeRect()
			{
				return WholeRect((null != titleText) ? buttonRTs.Concat(new RectTransform[1] { titleText.rectTransform }).ToArray() : buttonRTs);
			}

			public static Rect WholeRect(RectTransform[] rectTransforms)
			{
				return Rect.MinMaxRect(Mathf.Min(rectTransforms.Select((RectTransform rt) => rt.anchoredPosition.x + rt.rect.xMin).ToArray()), Mathf.Min(rectTransforms.Select((RectTransform rt) => rt.anchoredPosition.y + rt.rect.yMin).ToArray()), Mathf.Max(rectTransforms.Select((RectTransform rt) => rt.anchoredPosition.x + rt.rect.xMax).ToArray()), Mathf.Max(rectTransforms.Select((RectTransform rt) => rt.anchoredPosition.y + rt.rect.yMax).ToArray()));
			}

			public static Rect WholeRect(Rect[] rects)
			{
				return Rect.MinMaxRect(Mathf.Min(rects.Select((Rect rect) => rect.xMin).ToArray()), Mathf.Min(rects.Select((Rect rect) => rect.yMin).ToArray()), Mathf.Max(rects.Select((Rect rect) => rect.xMax).ToArray()), Mathf.Max(rects.Select((Rect rect) => rect.yMax).ToArray()));
			}

			public static Text LabelR(GameObject parentObj, string label, Vector2Int pos, int width = 60)
			{
				Text text = UICreator.CreateText(parentObj);
				text.text = label;
				text.color = UICreator.s_TextColor;
				text.raycastTarget = false;
				text.rectTransform.SetAnchor(AnchorPresets.TopLeft, pos.x, pos.y);
				text.rectTransform.SetPivot(PivotPresets.TopLeft);
				text.alignment = TextAnchor.MiddleRight;
				text.rectTransform.sizeDelta = new Vector2(width, text.rectTransform.rect.height);
				return text;
			}

			public static Text LabelL(GameObject parentObj, string label, Vector2Int pos)
			{
				Text text = UICreator.CreateText(parentObj);
				text.text = label;
				text.color = UICreator.s_TextColor;
				text.raycastTarget = false;
				text.rectTransform.SetAnchor(AnchorPresets.TopLeft, pos.x, pos.y);
				text.rectTransform.SetPivot(PivotPresets.TopLeft);
				text.alignment = TextAnchor.MiddleLeft;
				ContentSizeFitter orAddComponent = text.GetOrAddComponent<ContentSizeFitter>();
				orAddComponent.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
				orAddComponent.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
				return text;
			}
		}

		private class MoveOrResizeCameraRect
		{
			private RawImage rawImage;

			private Vector2 mouseOffset;

			public MoveOrResizeCameraRect(TCamera tCamera, AnchorPresets anchor)
			{
				Canvas cameraCanvas = tCamera.cameraCanvas;
				Camera canvasCamera = cameraCanvas.worldCamera;
				Color colorOn = Color.cyan.ChangeAlpha(0.2f);
				Color colorOff = colorOn.ChangeAlpha(0f);
				string text = ((AnchorPresets.HorStretchTop == anchor) ? "Move" : "Resize");
				int num = ((AnchorPresets.BottomRight == anchor) ? 16 : ((AnchorPresets.HorStretchTop == anchor) ? 12 : 6));
				if (!Def.Debug)
				{
					num *= 2;
				}
				PictType pictType = ((AnchorPresets.BottomRight == anchor) ? PictType.EXPAND : PictType.FILL);
				Vector2Int vector2Int = new Vector2Int(num, num);
				Texture2D texture2D = new Texture2D(vector2Int.x, vector2Int.y);
				texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(pictType)));
				rawImage = UICreator.CreateRawImage(cameraCanvas.gameObject, $"{text}_{anchor}");
				rawImage.texture = texture2D;
				rawImage.rectTransform.sizeDelta = vector2Int;
				rawImage.color = colorOff;
				rawImage.rectTransform.SetAnchor(anchor);
				if ("Move" == text)
				{
					Transform transform = rawImage.rectTransform.parent.Find("PictMenu");
					if (null != transform)
					{
						rawImage.rectTransform.SetSiblingIndex(transform.GetSiblingIndex());
					}
				}
				switch (anchor)
				{
				case AnchorPresets.BottomRight:
					rawImage.rectTransform.SetPivot(PivotPresets.BottomRight);
					break;
				case AnchorPresets.HorStretchTop:
					rawImage.rectTransform.SetPivot(PivotPresets.TopLeft);
					break;
				case AnchorPresets.HorStretchBottom:
					rawImage.rectTransform.SetPivot(PivotPresets.BottomLeft);
					break;
				case AnchorPresets.VertStretchRight:
					rawImage.rectTransform.SetPivot(PivotPresets.TopRight);
					break;
				case AnchorPresets.VertStretchLeft:
					rawImage.rectTransform.SetPivot(PivotPresets.TopLeft);
					break;
				}
				rawImage.GetOrAddComponent<UI_NoControlCamera>();
				rawImage.OnDragAsObservable().Subscribe(delegate
				{
					rawImage.color = colorOn;
				}).AddTo(rawImage);
				rawImage.OnEndDragAsObservable().Subscribe(delegate(PointerEventData eventData)
				{
					Rect rect = UIParts.CalcurateScreenSpaceRect(rawImage.rectTransform);
					rawImage.color = (rect.Contains(eventData.position) ? colorOn : colorOff);
					nowDragging = null;
				}).AddTo(rawImage);
				(from _ in rawImage.OnPointerEnterAsObservable()
					where nowDragging == null
					select _).Subscribe(delegate
				{
					rawImage.color = colorOn;
				}).AddTo(rawImage);
				rawImage.OnPointerExitAsObservable().Subscribe(delegate
				{
					rawImage.color = colorOff;
				}).AddTo(rawImage);
				rawImage.OnBeginDragAsObservable().Subscribe(delegate
				{
					nowDragging = this;
				}).AddTo(rawImage);
				mouseOffset = Vector2.zero;
				rawImage.OnPointerDownAsObservable().Subscribe(delegate(PointerEventData eventData)
				{
					mouseOffset = (Vector2)canvasCamera.WorldToScreenPoint(rawImage.transform.position) - eventData.position;
				}).AddTo(rawImage);
			}

			public IObservable<Vector2> OnDragAsObservable()
			{
				return from eventData in rawImage.OnDragAsObservable()
					select eventData.position + mouseOffset;
			}

			public IObservable<Unit> OnPointerLeftDoubleClickAsObservable()
			{
				IObservable<PointerEventData> source = from eventData in rawImage.OnPointerClickAsObservable()
					where eventData.button == PointerEventData.InputButton.Left
					select eventData;
				return from _ in source.Select((PointerEventData _) => false).Take(1).Concat(source.Select((PointerEventData _) => true).Take(TimeSpan.FromSeconds(0.4000000059604645)).Take(1))
						.RepeatSafe()
					where _
					select Unit.Default;
			}

			public IObservable<PointerEventData> OnPointerLeftClickAsObservable()
			{
				return from eventData in rawImage.OnPointerClickAsObservable()
					where eventData.button == PointerEventData.InputButton.Left && nowDragging == null
					select eventData;
			}

			public IObservable<PointerEventData> OnPointerRightClickAsObservable()
			{
				return from eventData in rawImage.OnPointerClickAsObservable()
					where PointerEventData.InputButton.Right == eventData.button
					select eventData;
			}

			public IObservable<PointerEventData> OnPointerRightClickTopAsObservable()
			{
				return OnPointerRightClickAsObservable().Do(delegate(PointerEventData eventData)
				{
					eventData.position = new Vector2(eventData.position.x, UIParts.CalcurateScreenSpaceRect(rawImage.rectTransform).yMax);
				});
			}
		}

		private class PresetInfo
		{
			public Transform follow;

			public GirlInfo.DisplayRange range;

			public Vector2 bias;

			public CinemachineTransposer.BindingMode bindingMode;

			public CinemachineVirtualCameraBase.BlendHint blendHint;

			public PresetInfo(Transform follow, GirlInfo.DisplayRange range, Vector2 bias, CinemachineTransposer.BindingMode bindingMode = CinemachineTransposer.BindingMode.LockToTargetNoRoll, CinemachineVirtualCameraBase.BlendHint blendHint = CinemachineVirtualCameraBase.BlendHint.SphericalPosition)
			{
				this.follow = follow;
				this.range = range;
				this.bias = bias;
				this.bindingMode = bindingMode;
				this.blendHint = blendHint;
			}
		}

		public enum PresetType
		{
			[Description("Std")]
			Std,
			[Description("Fixed(1)")]
			Fixed,
			[Description("Face(1)")]
			Face_1,
			[Description("Face(2)")]
			Face_2,
			[Description("Pov(1)")]
			Pov_1,
			[Description("Pov(2)")]
			Pov_2,
			[Description("Fixed(2)")]
			Fixed_2,
			[Description("Fixed(3)")]
			Fixed_3
		}

		[Serializable]
		public class Settings : IComparable<Settings>
		{
			public enum CameraCoverPartnerMode
			{
				Show,
				Auto,
				Hide
			}

			public HFlag.EMode eMode;

			public string animationFileName;

			public int screenIndex;

			public int cameraIndex;

			public Rect cameraRect;

			public Rect pixelRect;

			public Rect lastCameraRect;

			public float cameraDepth;

			public int cullingMask;

			public float dutchAngle;

			public CinemachineBrain.UpdateMethod updateMethod;

			public CinemachineTransposer.BindingMode bindingMode;

			public bool autoBindingMode;

			public CinemachineTransposer.BindingMode autoBindingModeValue;

			public bool worldUpOverride;

			public bool autoSwitching;

			public Utl.RandomSelectMode autoSwitchingMode;

			public float intervalTime;

			public bool autoRotation;

			public Vector2 rotationSpeed;

			public Vector2 rotationLimit;

			public float dampingFactor;

			public string animationName;

			public bool cameraShake;

			public int currentIndex;

			public string dateCreated;

			public string dateModified;

			public bool cameraCoverTransparent;

			public CameraCoverPartnerMode cameraCoverPartnerMode;

			public string enableCameraLight;

			public int cameraLightCullingMask;

			[NonSerialized]
			public CamUtl.VCam.Settings[] virtualCameraSettingsArray;

			[NonSerialized]
			public MaleShader.MaleObj[] maleObjs;

			private TCamera tCamera;

			private static readonly string FILEPATH = Def.FILEPATH_BASE + "_Settings.json";

			public string Json => JsonUtility.ToJson(this);

			public Settings()
			{
				cameraCoverTransparent = true;
				cameraCoverPartnerMode = CameraCoverPartnerMode.Auto;
				autoBindingMode = false;
				worldUpOverride = false;
				enableCameraLight = string.Empty;
				cameraLightCullingMask = 0;
				lastCameraRect = Rect.zero;
				cameraDepth = 0f;
				virtualCameraSettingsArray = new CamUtl.VCam.Settings[0];
				maleObjs = new MaleShader.MaleObj[0];
			}

			public Settings(TCamera tCamera, bool initial = false)
				: this()
			{
				TCameraStatus tCameraStatus = new TCameraStatus(tCamera);
				eMode = tCameraStatus.eMode;
				animationFileName = tCameraStatus.animationFileName;
				animationName = tCameraStatus.animationName;
				this.tCamera = tCamera;
				screenIndex = tCamera.screenIndex;
				cameraIndex = tCamera.cameraIndex;
				cameraRect = tCamera.cameraRect;
				pixelRect = tCamera.camera.pixelRect;
				lastCameraRect = (initial ? Rect.zero : tCamera.camera.rect);
				cameraDepth = (initial ? ((float)tCamera.cameraIndex / 10f) : tCamera.camera.depth);
				cullingMask = tCamera.camera.cullingMask;
				dutchAngle = tCamera.dutchAngle;
				updateMethod = tCamera.brain.m_UpdateMethod;
				bindingMode = tCamera.currentVcam.BindingMode;
				worldUpOverride = null != tCamera.brain.m_WorldUpOverride;
				autoSwitching = tCamera.actionModes[ActionMode.AutoSwitching];
				autoSwitchingMode = tCamera.autoSwitchingMode;
				intervalTime = tCamera.intervalTime.totalTime;
				autoRotation = tCamera.actionModes[ActionMode.AutoRotation];
				rotationSpeed = tCamera.rotationSpeed;
				rotationLimit = tCamera.rotationLimit;
				autoBindingMode = tCamera.autoBindingMode;
				autoBindingModeValue = tCamera.autoBindingModeValue;
				dampingFactor = tCamera.dampingFactor;
				cameraShake = tCamera.actionModes[ActionMode.CameraShake];
				currentIndex = Array.FindIndex(tCamera.vcamArray, (CamUtl.VCam v) => v == tCamera.currentVcam);
				virtualCameraSettingsArray = tCamera.vcamArray.Select((CamUtl.VCam v) => new CamUtl.VCam.Settings(v)).ToArray();
				if (!initial)
				{
					cameraCoverTransparent = null != tCamera.cameraCoverMap && tCamera.cameraCoverMap.enabled;
				}
				if (!initial)
				{
					CameraCoverPartner component = this.tCamera.camera.GetComponent<CameraCoverPartner>();
					if (null != component && component.active)
					{
						cameraCoverPartnerMode = CameraCoverPartnerMode.Auto;
					}
					else if (this.tCamera.cullingMaskControl.Stat(this.tCamera.girlInfo.partnerLayer))
					{
						cameraCoverPartnerMode = CameraCoverPartnerMode.Show;
					}
					else
					{
						cameraCoverPartnerMode = CameraCoverPartnerMode.Hide;
					}
				}
				if (tCamera.maleObjs != null && tCamera.maleObjs.Length != 0)
				{
					maleObjs = new MaleShader.MaleObj[tCamera.maleObjs.Length];
					foreach (int item in Enumerable.Range(0, tCamera.maleObjs.Length))
					{
						maleObjs[item] = new MaleShader.MaleObj(tCamera.maleObjs[item].part).Copy(tCamera.maleObjs[item]);
					}
				}
				if (!initial && null != tCamera.cameraLight)
				{
					enableCameraLight = $"{tCamera.cameraLight.enabled}";
					cameraLightCullingMask = tCamera.cameraLight.cullingMask;
				}
			}

			public override string ToString()
			{
				return $"({eMode}, {animationFileName}, {screenIndex}, {cameraIndex}, {animationName})";
			}

			public void Save()
			{
				if (!(Enum.IsDefined(typeof(HFlag.EMode), eMode) & !string.IsNullOrEmpty(animationFileName) & !string.IsNullOrEmpty(animationName) & (0 < screenIndex) & (0 < cameraIndex)))
				{
					return;
				}
				string text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.ff");
				if (string.IsNullOrEmpty(dateCreated))
				{
					dateCreated = text;
				}
				dateModified = text;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(JsonSB(this));
				foreach (Settings item in from settings in LoadAllSettings()
					where CompareTo(settings) != 0
					select settings)
				{
					stringBuilder.Append(JsonSB(item));
				}
				Utl.WriteTextFile(FILEPATH, stringBuilder);
				StringBuilder JsonSB(Settings settings)
				{
					StringBuilder sb = new StringBuilder();
					sb.Append(settings.Json + Environment.NewLine);
					Array.ForEach(settings.virtualCameraSettingsArray, delegate(CamUtl.VCam.Settings vs)
					{
						sb.Append(vs.Json + Environment.NewLine);
					});
					if (settings.maleObjs != null && settings.maleObjs.Length != 0)
					{
						Array.ForEach(settings.maleObjs, delegate(MaleShader.MaleObj mo)
						{
							sb.Append(mo.Json + Environment.NewLine);
						});
					}
					return sb;
				}
			}

			public static Settings CreateFromJSON(string json)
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

			public static Settings LoadSettings(Settings filter)
			{
				if (filter == null)
				{
					return null;
				}
				Settings[] array = LoadAllSettings(filter);
				if (array.Length != 0)
				{
					return array[0];
				}
				return null;
			}

			public static Settings[] LoadAllSettings(Settings filter = null)
			{
				Settings[] array = new Settings[0];
				if (!File.Exists(FILEPATH))
				{
					return array;
				}
				Settings settings = null;
				foreach (string item in File.ReadLines(FILEPATH))
				{
					if (string.IsNullOrEmpty(item))
					{
						continue;
					}
					if (item.StartsWith("{\"eMode\":"))
					{
						settings = CreateFromJSON(item);
						if (settings == null)
						{
							continue;
						}
						if (filter != null)
						{
							if (array.Length != 0)
							{
								break;
							}
							if (settings.CompareTo(filter) != 0)
							{
								settings = null;
								continue;
							}
						}
						array = array.Concat(new Settings[1] { settings }).ToArray();
					}
					else
					{
						if (settings == null)
						{
							continue;
						}
						if (item.StartsWith("{\"followName\":"))
						{
							CamUtl.VCam.Settings settings2 = CamUtl.VCam.Settings.CreateFromJSON(item);
							if (settings2 != null)
							{
								settings.virtualCameraSettingsArray = settings.virtualCameraSettingsArray.Concat(new CamUtl.VCam.Settings[1] { settings2 }).ToArray();
								if (!item.Contains("\"bindingMode\":"))
								{
									settings.virtualCameraSettingsArray.Last().bindingMode = settings.bindingMode;
								}
							}
						}
						else if (item.StartsWith("{\"part\":"))
						{
							MaleShader.MaleObj maleObj = MaleShader.MaleObj.CreateFromJSON(item);
							if (maleObj != null)
							{
								settings.maleObjs = settings.maleObjs.Concat(new MaleShader.MaleObj[1] { maleObj }).ToArray();
							}
						}
					}
				}
				return array.OrderByDescending((Settings setting) => setting.dateModified).ToArray();
			}

			public int CompareTo(Settings compare)
			{
				return new TCameraStatus(this).CompareTo(new TCameraStatus(compare));
			}

			public static bool Reflect(Settings settings, TCamera tCamera, bool ignoreRectAndDepth = false)
			{
				if (settings == null || null == tCamera)
				{
					return false;
				}
				if (ConfigManager.Config.privateUse && settings.cullingMask != 0)
				{
					tCamera.camera.cullingMask = settings.cullingMask;
					tCamera.cullingMaskControl.Hide(Def.Layer.VCAM1, Def.Layer.VCAM2, Def.Layer.VCAM3, Def.Layer.VCAM4, Def.Layer.VCAM5);
					tCamera.cullingMaskControl.Show(tCamera.cameraLayer);
					tCamera.cullingMaskControl.Show(Singleton<SharedData>.Instance.GirlInfos.Select((GirlInfo gi) => gi.layer).ToArray());
				}
				if (!ignoreRectAndDepth)
				{
					if (Rect.zero != settings.lastCameraRect && settings.cameraRect != settings.lastCameraRect)
					{
						tCamera.SetCameraRect(settings.lastCameraRect, shrink: false);
					}
					if (0f < settings.cameraDepth && 1f > settings.cameraDepth)
					{
						tCamera.SetCameraDepth(settings.cameraDepth);
					}
					else
					{
						tCamera.SetCameraDepth((float)settings.cameraIndex / 10f);
					}
				}
				tCamera.brain.m_UpdateMethod = settings.updateMethod;
				Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
				{
					v.BindingMode = settings.bindingMode;
				});
				tCamera.ChangeIntervalTime(settings.intervalTime);
				tCamera.rotationSpeed = settings.rotationSpeed;
				tCamera.rotationLimit = settings.rotationLimit;
				tCamera.dampingFactor = settings.dampingFactor;
				tCamera.ChangeActionModes(ActionMode.AutoSwitching, settings.autoSwitching);
				tCamera.ChangeActionModes(ActionMode.AutoRotation, settings.autoRotation);
				tCamera.ChangeActionModes(ActionMode.CameraShake, settings.cameraShake);
				tCamera.autoSwitchingMode = settings.autoSwitchingMode;
				tCamera.autoBindingMode = settings.autoBindingMode;
				tCamera.autoBindingModeValue = settings.autoBindingModeValue;
				if (settings.virtualCameraSettingsArray.Length <= tCamera.vcamArray.Length)
				{
					for (int num = 0; settings.virtualCameraSettingsArray.Length > num; num++)
					{
						CamUtl.VCam.Settings settings2 = new CamUtl.VCam.Settings(tCamera.vcamArray[num]);
						settings2.Load(settings.virtualCameraSettingsArray[num]);
						settings2.ResetVirtualCamera(tCamera.girlInfo);
						tCamera.vcamArray[num].currentSettings = settings2;
						tCamera.vcamArray[num].DampingFactor = tCamera.dampingFactor;
					}
				}
				if (!tCamera.actionModes[ActionMode.AutoSwitching] && 0 <= settings.currentIndex && tCamera.vcamArray.Length > settings.currentIndex)
				{
					tCamera.UpdateVcamAutoChangeList(tCamera.vcamArray[settings.currentIndex]);
				}
				else
				{
					tCamera.UpdateVcamAutoChangeList();
				}
				if (settings.maleObjs != null && tCamera.maleObjs != null && settings.maleObjs.Length != 0 && settings.maleObjs.Length == tCamera.maleObjs.Length)
				{
					foreach (int item in Enumerable.Range(0, tCamera.maleObjs.Length))
					{
						tCamera.maleObjs[item].Copy(settings.maleObjs[item]);
						MaleShader.Inst.ChangeShader(tCamera.maleObjs[item]);
					}
				}
				if (!string.IsNullOrWhiteSpace(settings.enableCameraLight))
				{
					if (null != tCamera.cameraLight)
					{
						tCamera.cameraLight.enabled = $"{true}" == settings.enableCameraLight;
						if (settings.cameraLightCullingMask != 0)
						{
							tCamera.cameraLight.cullingMask = settings.cameraLightCullingMask;
						}
					}
				}
				else
				{
					tCamera.SetupCameraLight();
				}
				tCamera.SetupCameraCoverPartner(settings.cameraCoverPartnerMode);
				return true;
			}
		}

		public class ImportSettings : MonoBehaviour
		{
			private Rect windowRect;

			private TCamera tCamera;

			public static void Toggle(TCamera tCamera, bool add = true)
			{
				ImportSettings componentInChildren = tCamera.GetComponentInChildren<ImportSettings>();
				if (null != componentInChildren)
				{
					UnityEngine.Object.Destroy(componentInChildren.gameObject);
				}
				else if (add)
				{
					TCameraSettings.Toggle(tCamera, add: false);
					MaleSettings.Toggle(tCamera, add: false);
					Utl.NewGameObject("ImportSettings", tCamera.transform, worldPositionStays: false).AddComponent<ImportSettings>().Initialize(tCamera);
				}
			}

			private ImportSettings()
			{
				windowRect = new Rect(0f, 0f, 450f, 450f);
			}

			public ImportSettings Initialize(TCamera tCamera)
			{
				this.tCamera = tCamera;
				windowRect = TCameraSettings.CalcTCameraWindowRect(tCamera, windowRect);
				if (0f == windowRect.y)
				{
					PictMenuItem pictMenuItem = Array.Find(tCamera.GetComponentsInChildren<PictMenuItem>(), (PictMenuItem pi) => PictType.IMPORT == pi.pictType);
					if (null != pictMenuItem)
					{
						Rect rect = UIParts.CalcurateScreenSpaceRect(pictMenuItem.PictImage.rectTransform, scale: true);
						rect.y = UIUtl.NativeScreenSize.y - rect.y - rect.height;
						windowRect.y = Mathf.Min(rect.y - windowRect.height / 4f, UIUtl.NativeScreenSize.y - windowRect.height);
					}
				}
				return this;
			}

			private void Start()
			{
				Settings[] settingsArray = (from settings in Settings.LoadAllSettings()
					where GVar.HFlag.mode == settings.eMode
					orderby settings.dateModified descending
					select settings).ToArray();
				Settings[] groupArray = (from s in settingsArray
					group s by s.animationFileName + "_" + s.animationName into g
					select g.First()).ToArray();
				Settings currentGroup = null;
				string[] labelName = new string[3];
				labelName[0] = (from g in groupArray
					select g.animationName into s
					orderby s.Length descending
					select s).First() + "▲";
				labelName[1] = tCamera.girlInfo.TransformName(tCamera.girlInfo.chest_follow) + "...";
				labelName[2] = new Vector2(180f, 180f).ToString("0");
				string windowTitle = $"Camera {tCamera.screenIndex}-{tCamera.cameraIndex} Import Other Camera Settings";
				UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, windowTitle);
				genericWindow.OnCloseActionAsObservable.Subscribe(delegate
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}).AddTo(this);
				genericWindow.OnMainActionAsObservable.Subscribe(delegate
				{
					Settings[] array = groupArray;
					foreach (Settings group in array)
					{
						using (new GUILayout.HorizontalScope())
						{
							GUILayoutOption[] array2 = new GUILayoutOption[1] { GUILayout.ExpandWidth(expand: false) };
							GUIStyle gUIStyle = ((tCamera.initialSettings.animationFileName == group.animationFileName && tCamera.initialSettings.animationName == group.animationName) ? UIUtl.Style.LabelStyleLYellow : GUI.skin.label);
							if (!string.IsNullOrEmpty(labelName[0]))
							{
								array2 = array2.Concat(new GUILayoutOption[1] { GUILayout.Width(gUIStyle.CalcSize(labelName[0]).x + 3f) }).ToArray();
							}
							string text = ((currentGroup == group) ? "▼" : "▲") + group.animationName;
							bool flag = GUILayout.Toggle(currentGroup == group, text, gUIStyle, array2);
							if (currentGroup == group != flag)
							{
								currentGroup = (flag ? group : null);
							}
							UIUtl.SpaceEM(2);
							if (1 == UIUtl.Button(false, "Import"))
							{
								TCamera[] tCameras = TCameraBase.TCameras;
								foreach (TCamera tc in tCameras)
								{
									Settings[] array3 = settingsArray.Where((Settings s) => group.animationFileName == s.animationFileName && group.animationName == s.animationName && s.screenIndex == tc.screenIndex && s.cameraIndex == tc.cameraIndex).ToArray();
									if (array3.Length != 0)
									{
										Settings.Reflect(array3[0], tc);
									}
								}
							}
							UIUtl.Label(false, gUIStyle, group.dateModified.Split('.').First());
							GUILayout.FlexibleSpace();
						}
						if (currentGroup == group)
						{
							float x = UIUtl.Style.LabelStyleR.CalcSize("99-9").x;
							float x2 = UIUtl.Style.LabelStyleR.CalcSize(labelName[1]).x;
							float x3 = UIUtl.Style.LabelStyleR.CalcSize(labelName[2]).x;
							foreach (Settings item in settingsArray.Where((Settings s) => group.animationFileName == s.animationFileName && group.animationName == s.animationName))
							{
								using (new GUILayout.HorizontalScope())
								{
									UIUtl.SpaceEM(2);
									string text2 = $"{item.screenIndex}-{item.cameraIndex}";
									bool flag2 = item.CompareTo(tCamera.initialSettings) == 0;
									GUIStyle style = (flag2 ? UIUtl.Style.LabelStyleLYellow : GUI.skin.label);
									UIUtl.Label(false, x, style, text2);
									UIUtl.SpaceEM();
									if (1 == UIUtl.Button(false, "Import"))
									{
										int cullingMask = tCamera.camera.cullingMask;
										int cullingMask2 = 0;
										bool flag3 = false;
										if (null != tCamera.cameraLight)
										{
											cullingMask2 = tCamera.cameraLight.cullingMask;
											flag3 = tCamera.cameraLight.enabled;
										}
										Settings.Reflect(item, tCamera, ignoreRectAndDepth: true);
										if (null != tCamera.cameraLight)
										{
											tCamera.cameraLight.cullingMask = cullingMask2;
											tCamera.cameraLight.enabled = flag3;
										}
										tCamera.camera.cullingMask = cullingMask;
									}
									UIUtl.SpaceEM();
									IEnumerable<CamUtl.VCam.Settings> enumerable = item.virtualCameraSettingsArray?.Where((CamUtl.VCam.Settings vcs) => vcs.includeAutoChange);
									if (enumerable != null && enumerable.Any())
									{
										UIUtl.Label(false, x2, style, enumerable.First().followName + ((1 < enumerable.Take(2).Count()) ? "..." : ""));
										UIUtl.Label(false, x3, flag2 ? UIUtl.Style.LabelStyleRYellow : UIUtl.Style.LabelStyleR, enumerable.First().Bias.ToString("0") ?? "");
										UIUtl.Label(false, style, item.dateModified.Split('.').First());
									}
									GUILayout.FlexibleSpace();
								}
							}
						}
					}
				}).AddTo(this);
			}

			private void OnDestroy()
			{
				tCamera.SaveSettings();
			}
		}

		public class TCameraSettings : MonoBehaviour
		{
			private class EditTargetGroup
			{
				private class Tr
				{
					public Transform transform;

					public string name;

					public bool within;

					public bool inMember;

					public bool mouseOver;

					public bool gizmo;

					public Tr(Transform transform, string name)
					{
						this.transform = transform;
						this.name = name ?? "";
						inMember = !name.StartsWith("(");
					}
				}

				private Vector2 scrollPosition = Vector2.zero;

				private Tr[] trArray;

				private Tr[] dispArray;

				private bool IncludingAll;

				private bool expandTargetGroup;

				private GirlInfo.DisplayRange lastRange;

				private TCamera tCamera;

				public bool Expand => expandTargetGroup;

				public EditTargetGroup(TCamera tCamera)
				{
					this.tCamera = tCamera;
					trArray = new Tr[0];
					Transform[] transforms = this.tCamera.girlInfo.Transforms.ToArray();
					Array.ForEach(transforms, delegate(Transform t)
					{
						trArray = trArray.Concat(new Tr[1]
						{
							new Tr(t, this.tCamera.girlInfo.TransformName(t) + "(" + t.name + ")")
						}).ToArray();
					});
					Array.ForEach((from t in this.tCamera.girlInfo.root.gameObject.GetComponentsInChildren<Transform>()
						where !transforms.Contains(t)
						select t).ToArray(), delegate(Transform t)
					{
						trArray = trArray.Concat(new Tr[1]
						{
							new Tr(t, "(" + this.tCamera.girlInfo.TransformName(t) + ")")
						}).ToArray();
					});
					Array.Sort(trArray, (Tr a, Tr b) => b.transform.position.y.CompareTo(a.transform.position.y));
					Array.ForEach(this.tCamera.currentVcam.targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
					{
						Array.Find(trArray, (Tr r) => r.transform == t.target).within = true;
					});
					lastRange = this.tCamera.currentVcam.displayRange;
					if (!IncludingAll)
					{
						dispArray = Array.FindAll(trArray, (Tr t) => t.inMember);
					}
					else
					{
						dispArray = trArray;
					}
				}

				public void MainFunction(Rect windowRect)
				{
					GirlInfo.DisplayRange displayRange = tCamera.currentVcam.displayRange;
					if (lastRange != displayRange)
					{
						Array.ForEach(trArray, delegate(Tr t)
						{
							t.within = false;
						});
						Array.ForEach(tCamera.currentVcam.targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
						{
							Array.Find(trArray, (Tr r) => r.transform == t.target).within = true;
						});
						lastRange = displayRange;
					}
					UIUtl.HorizontalLine();
					using (new GUILayout.VerticalScope())
					{
						bool change = false;
						int button = 0;
						using (new GUILayout.HorizontalScope())
						{
							if (Expand)
							{
								button = UIUtl.Button(false, "All ON", "All OFF", "Sort");
								bool includingAll = IncludingAll;
								IncludingAll = UIUtl.CheckBox(IncludingAll, "Include All");
								if (includingAll != IncludingAll)
								{
									if (!IncludingAll)
									{
										dispArray = Array.FindAll(trArray, (Tr t) => t.inMember);
									}
									else
									{
										dispArray = trArray;
									}
								}
								GUILayout.FlexibleSpace();
							}
							if (expandTargetGroup && 1 == UIUtl.Button("Export"))
							{
								Array.ForEach(dispArray.Where((Tr tr) => tr?.within ?? false).ToArray(), delegate(Tr tr)
								{
									Utl.LogOutput($"{tr.name}, {tr.transform.position}");
								});
							}
							expandTargetGroup = GUILayout.Toggle(expandTargetGroup, expandTargetGroup ? "Shrink" : "Edit Target Group", GUI.skin.button, GUILayout.ExpandWidth(expand: false));
						}
						switch (button)
						{
						case 1:
						case 2:
							Array.ForEach(dispArray, delegate(Tr t)
							{
								t.within = 1 == button;
							});
							change = true;
							break;
						case 3:
							Array.Sort(trArray, (Tr a, Tr b) => b.transform.position.y.CompareTo(a.transform.position.y));
							if (!IncludingAll)
							{
								dispArray = Array.FindAll(trArray, (Tr t) => t.inMember);
							}
							else
							{
								dispArray = trArray;
							}
							break;
						}
						if (Expand)
						{
							scrollPosition = GUILayout.BeginScrollView(scrollPosition);
						}
						if (Expand)
						{
							Array.ForEach(dispArray.Where((Tr tr) => tr != null).ToArray(), delegate(Tr tr)
							{
								using (new GUILayout.HorizontalScope())
								{
									GUIStyle style = (tr.within ? UIUtl.Style.CheckBoxStyleYellow : ((!IncludingAll || !tr.inMember) ? UIUtl.Style.CheckBoxStyle : UIUtl.Style.CheckBoxStyleCyan));
									string text = "CheckBoxHover";
									bool flag = UIUtl.CheckBox(tr.within, tr.transform.position.ToString("0.00") + " " + tr.name, text, style);
									if (tr.within != flag)
									{
										tr.within = flag;
										change = true;
									}
									if (Event.current.type == EventType.Repaint)
									{
										if (GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition) && text == GUI.tooltip)
										{
											if (!tr.mouseOver)
											{
												if (null == tr.transform.gameObject.GetComponent<GizmoCross>())
												{
													tr.transform.gameObject.AddComponent<GizmoCross>().Initialize(tCamera.camera);
												}
												tr.mouseOver = true;
											}
										}
										else if (tr.mouseOver)
										{
											if (!tr.gizmo)
											{
												Array.ForEach(tr.transform.gameObject.GetComponents<GizmoCross>(), delegate(GizmoCross g)
												{
													UnityEngine.Object.Destroy(g);
												});
											}
											tr.mouseOver = false;
										}
									}
									GUILayout.FlexibleSpace();
									bool gizmo = tr.gizmo;
									tr.gizmo = UIUtl.CheckBox(tr.gizmo, GUILayout.ExpandWidth(expand: false));
									if (gizmo != tr.gizmo)
									{
										if (tr.gizmo)
										{
											if (null == tr.transform.gameObject.GetComponent<GizmoCross>())
											{
												tr.transform.gameObject.AddComponent<GizmoCross>();
											}
										}
										else
										{
											Array.ForEach(tr.transform.gameObject.GetComponents<GizmoCross>(), delegate(GizmoCross g)
											{
												UnityEngine.Object.Destroy(g);
											});
										}
									}
									UIUtl.SpaceEM();
									if (1 == UIUtl.Button("Log"))
									{
										Utl.LogOutput($"{tr.name}, {tr.transform.position:0.00}, {Utl.FullPathTransform(tr.transform)}");
									}
									UIUtl.SpaceEM();
								}
							});
						}
						if (Expand)
						{
							GUILayout.EndScrollView();
						}
						if (change)
						{
							tCamera.currentVcam.SetTargets((from tr in dispArray
								where tr.within
								select tr.transform).ToArray());
						}
					}
				}
			}

			public class GizmoCross : MonoBehaviour
			{
				private GameObject horizontal;

				private GameObject vertical;

				private GizmoMarker gizmoMarker;

				private Camera camera;

				public GizmoCross Initialize(Camera camera)
				{
					this.camera = camera;
					gizmoMarker = base.gameObject.AddComponent<GizmoMarker>();
					horizontal = GizmoMarker.CreateCapsule(new Vector3(0.01f, 0.05f, 0.01f), Color.yellow, base.transform);
					horizontal.transform.position += base.transform.forward * (gizmoMarker.LocalScale.y * 0.75f);
					horizontal.transform.Rotate(-90f, 90f, 0f);
					vertical = GizmoMarker.CreateCapsule(new Vector3(0.01f, 0.05f, 0.01f), Color.green, base.transform);
					vertical.transform.position += base.transform.forward * (gizmoMarker.LocalScale.y * 0.75f);
					return this;
				}

				public void SetRelativeScale(float scale)
				{
					horizontal.transform.localScale *= scale;
					vertical.transform.localScale *= scale;
					gizmoMarker.SetRelativeScale(scale);
				}

				private void OnGUI()
				{
					if (!(null == camera))
					{
						Vector3 vector = RectTransformUtility.WorldToScreenPoint(camera, base.transform.position);
						vector.y = (float)Screen.height - vector.y;
						vector.y *= UIUtl.NativeScreenSize.y / (float)Screen.height;
						vector.x *= UIUtl.NativeScreenSize.x / (float)Screen.width;
						Matrix4x4 matrix = GUI.matrix;
						GUI.matrix = UIUtl.CurrentMatrix;
						string text = base.transform.name + Environment.NewLine + base.transform.position.ToString("0.00") + Environment.NewLine + base.transform.eulerAngles.ToString("0.0");
						Vector2 vector2 = GUI.skin.label.CalcSize(text);
						UIUtl.DrawLabelWithOutline(new Rect(vector.x, vector.y, vector2.x, vector2.y), text, GUI.skin.label, Color.white, Color.black);
						GUI.matrix = matrix;
					}
				}

				private void OnDestroy()
				{
					UnityEngine.Object.Destroy(horizontal);
					UnityEngine.Object.Destroy(vertical);
					UnityEngine.Object.Destroy(gizmoMarker);
				}
			}

			public class GizmoMarker : MonoBehaviour
			{
				private GameObject spear;

				private GameObject cross;

				public Vector3 LocalScale => spear.transform.localScale;

				public GizmoMarker()
				{
					spear = CreateCapsule(new Vector3(0.01f, 0.35f, 0.01f), Color.cyan, base.transform);
					spear.transform.Rotate(-90f, 0f, 0f);
					cross = CreateCapsule(spear.transform.localScale, Color.red, base.transform);
					cross.transform.Rotate(-90f, 90f, 0f);
				}

				public void SetRelativeScale(float scale)
				{
					spear.transform.localScale *= scale;
					cross.transform.localScale *= scale;
				}

				public static GameObject CreateCapsule(Vector3 scale, Color color, Transform parent)
				{
					GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
					obj.layer = 10;
					obj.transform.SetParent(parent);
					obj.transform.position = parent.position;
					obj.transform.rotation = parent.rotation;
					obj.transform.localScale = scale;
					Renderer component = obj.GetComponent<Renderer>();
					if (null != component)
					{
						component.material.color = color;
					}
					return obj;
				}

				private void OnDestroy()
				{
					UnityEngine.Object.Destroy(spear);
					UnityEngine.Object.Destroy(cross);
				}
			}

			public Rect windowRect;

			private bool active;

			private TCamera tCamera;

			private EditTargetGroup editTargetGroup;

			private string[] followNames = new string[0];

			private bool[] mouseOverStats;

			private IDisposable[] mouseOverDisposables;

			private CameraControl_Ver2 camCtrl;

			private TCameraSettings()
			{
				windowRect = new Rect(0f, 0f, 500f, 800f);
			}

			public TCameraSettings Initialize(TCamera tCamera)
			{
				this.tCamera = tCamera;
				windowRect = CalcTCameraWindowRect(tCamera, windowRect, expand: true);
				followNames = tCamera.girlInfo.Transforms.Select((Transform t) => tCamera.girlInfo.TransformName(t)).ToArray();
				int num = tCamera.girlInfo.Transforms.Count();
				mouseOverStats = new bool[num];
				mouseOverDisposables = new IDisposable[num];
				foreach (int item in Enumerable.Range(0, num))
				{
					mouseOverStats[item] = false;
					mouseOverDisposables[item] = null;
				}
				return this;
			}

			public static TCameraSettings Inst(TCamera tCamera)
			{
				return tCamera.GetComponentInChildren<TCameraSettings>();
			}

			public static void Toggle(TCamera tCamera, bool add = true)
			{
				TCameraSettings tCameraSettings = Inst(tCamera);
				if (null != tCameraSettings)
				{
					UnityEngine.Object.Destroy(tCameraSettings.gameObject);
				}
				else if (add)
				{
					ImportSettings.Toggle(tCamera, add: false);
					MaleSettings.Toggle(tCamera, add: false);
					Utl.NewGameObject("TCameraSettings", tCamera.transform, worldPositionStays: false).AddComponent<TCameraSettings>().Initialize(tCamera);
				}
			}

			public static Rect CalcTCameraWindowRect(TCamera tCamera, Rect windowRect, bool expand = false)
			{
				float scaleFactor = GVar.RootCanvas.scaleFactor;
				Rect rect = new Rect(tCamera.camera.pixelRect.x / scaleFactor, tCamera.camera.pixelRect.y / scaleFactor, tCamera.camera.pixelRect.width / scaleFactor, tCamera.camera.pixelRect.height / scaleFactor);
				Vector2 zero = Vector2.zero;
				if (UIUtl.NativeScreenSize.x > rect.x + rect.width + windowRect.width)
				{
					zero.x = rect.x + rect.width + windowRect.width;
				}
				else if (rect.x > windowRect.width)
				{
					zero.x = rect.x;
				}
				else
				{
					PictMenuItem componentInChildren = tCamera.GetComponentInChildren<PictMenuItem>();
					float num = ((null != componentInChildren) ? componentInChildren.IconSize.x : 0f);
					if (rect.width > windowRect.width + num)
					{
						zero.x = rect.x + rect.width - num;
					}
					else
					{
						zero.x = rect.x + windowRect.width - num;
					}
				}
				zero.y = 0f;
				windowRect.x = zero.x - windowRect.width;
				windowRect.y = zero.y;
				CustomScenePanel componentInChildren2 = GVar.RootObj.GetComponentInChildren<CustomScenePanel>();
				if (null != componentInChildren2)
				{
					UIUtl.GenericWindow component = componentInChildren2.GetComponent<UIUtl.GenericWindow>();
					if (null != component && component.windowRect.Overlaps(windowRect))
					{
						windowRect.y = component.windowRect.y + component.windowRect.height;
					}
				}
				if (expand)
				{
					windowRect.height = Mathf.Max(windowRect.height, UIUtl.NativeScreenSize.y - windowRect.y);
				}
				return windowRect;
			}

			private void Start()
			{
				camCtrl = Camera.main.GetComponent<CameraControl_Ver2>();
				tCamera.ChangeActionModes(ActionMode.AutoRotation, tCamera.ChangeActionModes(ActionMode.AutoSwitching, mode: false));
				string windowTitle = $"Camera {tCamera.screenIndex}-{tCamera.cameraIndex} Settings";
				UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, windowTitle);
				genericWindow.OnCloseActionAsObservable.Subscribe(delegate
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}).AddTo(this);
				editTargetGroup = new EditTargetGroup(tCamera);
				active = true;
				if (ConfigManager.Config.privateUse)
				{
					tCamera.OnGUIAsObservable.Subscribe(delegate
					{
						tCamera.DrawCurrentVCPoint();
					}).AddTo(this);
				}
				if (!Def.Debug)
				{
					tCamera.logText?.Show();
				}
				IObservable<Rect> onMainActionAsObservable = genericWindow.OnMainActionAsObservable;
				int mode = 1;
				onMainActionAsObservable.Subscribe(delegate
				{
					string[] array = new string[2] { "Setting 1", "Setting 2" };
					if (ConfigManager.Config.privateUse)
					{
						array = array.Concat(new string[1] { "Setting 3" }).ToArray();
					}
					using (new GUILayout.HorizontalScope())
					{
						int num = GUILayout.Toolbar(mode, array, GUI.skin.button, GUI.ToolbarButtonSize.FitToContents);
						if (mode != num)
						{
							mode = num;
						}
						GUILayout.FlexibleSpace();
						if (1 == UIUtl.Button(false, "", "All Reset...", ""))
						{
							base.gameObject.AddComponent<UIUtl.ModalDialog>().Initialize("Reset settings?", windowRect, delegate
							{
								Settings.Reflect(tCamera.initialSettings, tCamera);
							});
						}
					}
				}).AddTo(this);
				MainPanel(onMainActionAsObservable.Where((Rect _) => mode == 0 && active));
				ExtraPanel(onMainActionAsObservable.Where((Rect _) => 1 == mode && active));
				PlayerPanel(onMainActionAsObservable.Where((Rect _) => 2 == mode && active));
				onMainActionAsObservable.Subscribe(delegate
				{
					using (new GUILayout.VerticalScope())
					{
						GUILayout.FlexibleSpace();
					}
				}).AddTo(this);
				SettingsWindowShortcutKey(genericWindow, tCamera);
			}

			private void OnDestroy()
			{
				tCamera.SaveSettings();
				if (null != camCtrl)
				{
					camCtrl.NoCtrlCondition = () => false;
				}
				Array.ForEach(tCamera.girlInfo.root.GetComponentsInChildren<GizmoCross>(), delegate(GizmoCross c)
				{
					UnityEngine.Object.Destroy(c);
				});
				if (!Def.Debug && !CustomScenePanel.InChaCustomScene)
				{
					tCamera.logText?.Hide();
				}
			}

			private void MainPanel(IObservable<Rect> stream)
			{
				IObservable<Rect> source = stream.Where((Rect _) => !editTargetGroup.Expand);
				source.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					tCamera.brain.m_UpdateMethod = UIUtl.EnumToggle(tCamera.brain.m_UpdateMethod);
					UIUtl.HorizontalLine();
					CinemachineVirtualCameraBase.BlendHint newVal = UIUtl.EnumToggle(tCamera.currentVcam.virtualCamera.m_Transitions.m_BlendHint, 2, alignWidth: false);
					if (newVal != tCamera.currentVcam.virtualCamera.m_Transitions.m_BlendHint)
					{
						Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
						{
							v.virtualCamera.m_Transitions.m_BlendHint = newVal;
						});
					}
				}).AddTo(this);
				source.Where((Rect _) => null != tCamera.currentVcam.orbitalTransposer).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					CinemachineTransposer.BindingMode newVal = UIUtl.EnumToggle(tCamera.currentVcam.orbitalTransposer.m_BindingMode, 2);
					if (newVal != tCamera.currentVcam.orbitalTransposer.m_BindingMode)
					{
						Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
						{
							v.BindingMode = newVal;
						});
					}
				}).AddTo(this);
				float[] rowWidths = null;
				source.Where((Rect _) => rowWidths == null).Take(1).Subscribe(delegate
				{
					rowWidths = new float[5]
					{
						UIUtl.Style.RadioStyle.CalcSize(tCamera.girlInfo.TransformName(tCamera.girlInfo.chest_follow) ?? "").x,
						GUI.skin.label.CalcSize($"{GirlInfo.DisplayRange.LOWER2}").x,
						GUI.skin.label.CalcSize($"{new Vector3(-0.1f, -0.1f, -0.1f):0.0}").x,
						GUI.skin.label.CalcSize("-000").x,
						GUI.skin.label.CalcSize("0.00").x
					};
					rowWidths = rowWidths.Select((float w) => w + 8f).ToArray();
				})
					.AddTo(this);
				source.Where((Rect _) => rowWidths != null).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.VerticalScope())
					{
						CamUtl.VCam[] vcamArray = tCamera.vcamArray;
						foreach (CamUtl.VCam vc in vcamArray)
						{
							using (new GUILayout.HorizontalScope())
							{
								bool flag = UIUtl.CheckBox(vc.includeAutoChange, GUILayout.ExpandWidth(expand: false));
								if (vc.includeAutoChange != flag)
								{
									if (flag)
									{
										vc.includeAutoChange = flag;
										if (tCamera.currentVcam != vc)
										{
											tCamera.UpdateVcamAutoChangeList(vc);
										}
										if (Input.GetKey(KeyCode.LeftShift))
										{
											Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => !v.includeAutoChange).ToArray(), delegate(CamUtl.VCam v)
											{
												v.includeAutoChange = true;
											});
										}
									}
									else
									{
										CamUtl.VCam[] array = tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray();
										if (1 < array.Length)
										{
											vc.includeAutoChange = flag;
											if (Input.GetKey(KeyCode.LeftShift))
											{
												bool first = true;
												Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray(), delegate(CamUtl.VCam v)
												{
													if (!first)
													{
														v.includeAutoChange = false;
													}
													first = false;
												});
												tCamera.UpdateVcamAutoChangeList();
											}
											else if (tCamera.currentVcam == vc)
											{
												int num = Array.IndexOf(array, vc);
												if (-1 < num)
												{
													if (array.Length > num + 1)
													{
														tCamera.UpdateVcamAutoChangeList(array[num + 1]);
													}
													else if (-1 < num - 1)
													{
														tCamera.UpdateVcamAutoChangeList(array[num - 1]);
													}
												}
											}
										}
									}
								}
								if (GUILayout.Toggle(tCamera.currentVcam == vc, tCamera.girlInfo.TransformName(vc.virtualCamera.Follow), UIUtl.Style.RadioStyle, GUILayout.Width(rowWidths[0]), GUILayout.ExpandWidth(expand: false)) && tCamera.currentVcam != vc)
								{
									tCamera.ChangeVcam(vc);
								}
								GUILayout.Label($"{vc.displayRange}", GUILayout.Width(rowWidths[1]), GUILayout.ExpandWidth(expand: false));
								if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
								{
									Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
									{
										v.SetTargets(vc.displayRange);
									});
								}
								if (null != vc.orbitalTransposer)
								{
									GUILayout.Label($"{vc.Bias.x:0}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[3]), GUILayout.ExpandWidth(expand: false));
									if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
									{
										Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
										{
											v.Bias = new Vector2(vc.Bias.x, v.Bias.y);
										});
									}
									GUILayout.Label($"{vc.Bias.y:0}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[3]), GUILayout.ExpandWidth(expand: false));
									if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
									{
										Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
										{
											v.Bias = new Vector2(v.Bias.x, vc.Bias.y);
										});
									}
								}
								GUILayout.Label($"{vc.GroupFramingSize:0.00}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[4]), GUILayout.ExpandWidth(expand: false));
								GUILayout.FlexibleSpace();
								if (1 == UIUtl.Button(false, "Reset"))
								{
									if (Input.GetKey(KeyCode.LeftShift))
									{
										vc.Bias = Vector2.zero;
									}
									else
									{
										vc.initialSettings.ResetVirtualCamera();
										vc.currentSettings = vc.initialSettings.ShallowCopy;
									}
								}
							}
						}
					}
				}).AddTo(this);
				float cw = 0f;
				float lw = 0f;
				source.Where((Rect _) => 0f == cw).Take(1).Subscribe(delegate
				{
					cw = UIUtl.Style.CheckBoxStyle.CalcSize(ActionMode.AutoSwitching.GetDescription() ?? "").x;
					lw = UIUtl.Style.LabelStyleR.CalcSize("  Interval: ").x;
				})
					.AddTo(this);
				source.Where((Rect _) => 0f < cw).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						bool flag = UIUtl.CheckBox(tCamera.actionModes[ActionMode.AutoSwitching], cw, ActionMode.AutoSwitching.GetDescription() ?? "");
						if (tCamera.actionModes[ActionMode.AutoSwitching] != flag)
						{
							tCamera.ToggleActionModes(ActionMode.AutoSwitching);
						}
						float num = UIUtl.ValueControllerFloat(horizontal: false, lw, "Interval", tCamera.intervalTime.totalTime, 1f, 3f, 30f, reset: true, tCamera.initialSettings.intervalTime);
						if (tCamera.intervalTime.totalTime != num)
						{
							tCamera.ChangeIntervalTime(num);
						}
					}
					using (new GUILayout.HorizontalScope())
					{
						GUILayout.Space(8f);
						UIUtl.Label(false, cw + lw, UIUtl.Style.LabelStyleR, "Mode: ");
						tCamera.autoSwitchingMode = UIUtl.EnumToggle(horizontal: false, tCamera.autoSwitchingMode);
					}
					using (new GUILayout.HorizontalScope())
					{
						bool flag2 = UIUtl.CheckBox(tCamera.actionModes[ActionMode.AutoRotation], cw, ActionMode.AutoRotation.GetDescription() ?? "");
						if (tCamera.actionModes[ActionMode.AutoRotation] != flag2)
						{
							tCamera.ToggleActionModes(ActionMode.AutoRotation);
						}
						tCamera.rotationSpeed.y = UIUtl.ValueControllerFloat(horizontal: false, lw, "Speed Y", tCamera.rotationSpeed.y, 1f, 0f, 30f, reset: true, tCamera.initialSettings.rotationSpeed.y);
					}
					float pixels = cw + 8f;
					using (new GUILayout.HorizontalScope())
					{
						GUILayout.Space(pixels);
						tCamera.rotationLimit.y = UIUtl.ValueControllerFloat(horizontal: false, lw, "Limit Y", tCamera.rotationLimit.y, 5f, 0f, 360f, reset: true, tCamera.initialSettings.rotationLimit.y);
					}
					using (new GUILayout.HorizontalScope())
					{
						GUILayout.Space(pixels);
						tCamera.rotationSpeed.x = UIUtl.ValueControllerFloat(horizontal: false, lw, "Speed X", tCamera.rotationSpeed.x, 1f, 0f, 30f, reset: true, tCamera.initialSettings.rotationSpeed.x);
					}
					using (new GUILayout.HorizontalScope())
					{
						GUILayout.Space(pixels);
						tCamera.rotationLimit.x = UIUtl.ValueControllerFloat(horizontal: false, lw, "Limit X", tCamera.rotationLimit.x, 5f, 0f, 360f, reset: true, tCamera.initialSettings.rotationLimit.x);
					}
					if (ConfigManager.Config.privateUse)
					{
						bool num2 = null != tCamera.cameraCoverMap && tCamera.cameraCoverMap.enabled;
						bool flag3 = UIUtl.CheckBox(num2, "Hide obstruction between camera to subject");
						if (num2 != flag3)
						{
							tCamera.StartCameraCoverMap(flag3);
						}
					}
				}).AddTo(this);
				IObservable<Rect> source2 = source.Where((Rect _) => !tCamera.actionModes[ActionMode.AutoSwitching]);
				float nameWidth = 0f;
				source2.Where((Rect _) => 0f == nameWidth).Take(1).Subscribe(delegate
				{
					nameWidth = Mathf.Max(followNames.Select((string n) => GUI.skin.toggle.CalcSize(n).x).ToArray());
				})
					.AddTo(this);
				Transform[] transforms = tCamera.girlInfo.Transforms.ToArray();
				Vector2 scrollPosition = Vector2.zero;
				source2.Where((Rect _) => 0f < nameWidth).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (GUILayout.ScrollViewScope scrollViewScope = new GUILayout.ScrollViewScope(scrollPosition, GUILayout.Height(GUI.skin.toggle.CalcSize("Dummy").y * 6f)))
					{
						scrollPosition = scrollViewScope.scrollPosition;
						int num = Array.IndexOf(transforms, tCamera.currentVcam.virtualCamera.Follow);
						int num2 = UIUtl.ArrayToggle(followNames, num, 3, nameWidth + 2f, MouseOverFollowTarget, MouseOutFollowTarget);
						if (num != num2)
						{
							if (Input.GetKey(KeyCode.LeftShift))
							{
								tCamera.currentVcam.SetFollow(transforms[num2]);
								tCamera.currentVcam.Bias = Vector2.zero;
							}
							else
							{
								tCamera.currentVcam.SetFollow(transforms[num2]);
							}
						}
					}
					UIUtl.HorizontalLine();
					GirlInfo.DisplayRange newVal = UIUtl.EnumToggle(tCamera.currentVcam.displayRange, 5);
					if (tCamera.currentVcam.displayRange != newVal)
					{
						if (Input.GetKey(KeyCode.LeftShift))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
							{
								v.SetTargets(newVal);
							});
						}
						else
						{
							tCamera.currentVcam.SetTargets(newVal);
						}
					}
				}).AddTo(this);
				IObservable<Rect> source3 = source2.Where((Rect _) => !tCamera.actionModes[ActionMode.AutoRotation] && null != tCamera.currentVcam.orbitalTransposer);
				float labelWidth = 0f;
				source3.Where((Rect _) => 0f == labelWidth).Take(1).Subscribe(delegate
				{
					labelWidth = UIUtl.Style.LabelStyleR.CalcSize("Bias(Y): ").x;
				})
					.AddTo(this);
				source3.Where((Rect _) => 0f < labelWidth).Subscribe(delegate
				{
					CamUtl.VCam currentVcam = tCamera.currentVcam;
					UIUtl.HorizontalLine();
					float x = currentVcam.Bias.x;
					float num = UIUtl.ValueControllerAngle(labelWidth, "Bias(X)", x, reset: true, currentVcam.initialSettings.Bias.x, windowRect.width);
					if (num != currentVcam.Bias.x)
					{
						currentVcam.RotateBiasXSmooth(x, num);
						currentVcam.currentSettings.Bias.x = num;
					}
					float y = currentVcam.Bias.y;
					float num2 = UIUtl.ValueControllerAngle(labelWidth, "Bias(Y)", y, reset: true, currentVcam.initialSettings.Bias.y, windowRect.width);
					if (num2 != currentVcam.Bias.y)
					{
						currentVcam.RotateBiasYSmooth(y, num2);
						currentVcam.currentSettings.Bias.y = num2;
					}
				}).AddTo(this);
				IObservable<Rect> source4 = source.Where((Rect _) => null != tCamera.currentVcam.composer);
				float labelWidth2 = 0f;
				source4.Where((Rect _) => 0f == labelWidth2).Take(1).Subscribe(delegate
				{
					labelWidth2 = UIUtl.Style.LabelStyleR.CalcSize("TrackedObjectOffset(up): ").x;
				})
					.AddTo(this);
				source4.Where((Rect _) => 0f < labelWidth2).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					CamUtl.VCam currentVcam = tCamera.currentVcam;
					float num = UIUtl.ValueControllerFloat(labelWidth2, "GroupFramingSize", currentVcam.GroupFramingSize, 0.05f, 0.1f, 4f, "0.00", reset: true, currentVcam.initialSettings.GroupFramingSize, windowRect.width);
					if (currentVcam.GroupFramingSize != num)
					{
						currentVcam.GroupFramingSize = num;
					}
					float trackedObjectOffsetUp = currentVcam.currentSettings.TrackedObjectOffsetUp;
					currentVcam.currentSettings.TrackedObjectOffsetUp = UIUtl.ValueControllerFloat(labelWidth2, "TrackedObjectOffset(up)", currentVcam.currentSettings.TrackedObjectOffsetUp, 0.01f, -2f, 2f, "0.00", reset: true, 0f, windowRect.width);
					if (trackedObjectOffsetUp != currentVcam.currentSettings.TrackedObjectOffsetUp)
					{
						currentVcam.composer.m_TrackedObjectOffset = currentVcam.composer.FollowTarget.up * currentVcam.currentSettings.TrackedObjectOffsetUp;
					}
					UIUtl.HorizontalLine();
					float num2 = UIUtl.ValueControllerFloat(labelWidth2, "Damping Factor", tCamera.dampingFactor, 0.1f, 0f, 20f, reset: true, 0.5f, windowRect.width);
					if (tCamera.dampingFactor != num2)
					{
						tCamera.dampingFactor = num2;
						Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
						{
							v.DampingFactor = tCamera.dampingFactor;
						});
					}
				}).AddTo(this);
				if (ConfigManager.Config.privateUse)
				{
					source.Subscribe(delegate
					{
						if (1 == UIUtl.Button("Toggle LogText"))
						{
							tCamera.logText?.Toggle();
						}
					}).AddTo(this);
				}
				if (ConfigManager.Config.privateUse)
				{
					stream.Where((Rect _) => !tCamera.actionModes[ActionMode.AutoSwitching]).Subscribe(delegate
					{
						editTargetGroup.MainFunction(windowRect);
					});
				}
			}

			private void ExtraPanel(IObservable<Rect> stream)
			{
				float[] rowWidths = null;
				stream.Where((Rect _) => rowWidths == null).Take(1).Subscribe(delegate
				{
					rowWidths = new float[6]
					{
						UIUtl.Style.RadioStyle.CalcSize(tCamera.girlInfo.TransformName(tCamera.girlInfo.chest_follow) ?? "").x,
						GUI.skin.label.CalcSize($"{GirlInfo.DisplayRange.LOWER2}").x,
						GUI.skin.label.CalcSize($"{new Vector3(-0.1f, -0.1f, -0.1f):0.0}").x,
						GUI.skin.label.CalcSize("-000").x,
						GUI.skin.label.CalcSize($"{CinemachineTransposer.BindingMode.SimpleFollowWithWorldUp}").x,
						GUI.skin.label.CalcSize("0.00").x
					}.Select((float w) => w + 5f).ToArray();
				})
					.AddTo(this);
				stream = stream.Where((Rect _) => null != tCamera.currentVcam && rowWidths != null);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					CinemachineVirtualCameraBase.BlendHint newVal = UIUtl.EnumToggle(tCamera.currentVcam.virtualCamera.m_Transitions.m_BlendHint, 2, alignWidth: false);
					if (newVal != tCamera.currentVcam.virtualCamera.m_Transitions.m_BlendHint)
					{
						Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
						{
							v.virtualCamera.m_Transitions.m_BlendHint = newVal;
						});
					}
				}).AddTo(this);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.VerticalScope())
					{
						CamUtl.VCam[] vcamArray = tCamera.vcamArray;
						foreach (CamUtl.VCam vc in vcamArray)
						{
							using (new GUILayout.HorizontalScope())
							{
								DispVcSetting(vc);
								GUILayout.FlexibleSpace();
							}
						}
					}
				}).AddTo(this);
				stream.Where((Rect _) => null != tCamera.currentVcam.orbitalTransposer).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						CinemachineTransposer.BindingMode newVal = UIUtl.EnumToggle(horizontal: false, tCamera.currentVcam.orbitalTransposer.m_BindingMode, 2);
						if (newVal != tCamera.currentVcam.orbitalTransposer.m_BindingMode)
						{
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
								{
									v.BindingMode = newVal;
								});
							}
							else
							{
								tCamera.currentVcam.BindingMode = newVal;
							}
						}
						if (1 == UIUtl.Button(false, "", "Apply Sim", ""))
						{
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => !v.Pov).ToArray(), delegate(CamUtl.VCam v)
								{
									v.BindingMode = newVal;
								});
							}
							else
							{
								Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => tCamera.currentVcam.virtualCamera.Follow == v.virtualCamera.Follow).ToArray(), delegate(CamUtl.VCam v)
								{
									v.BindingMode = newVal;
								});
							}
						}
					}
				}).AddTo(this);
				Transform[] followsAndFixes = tCamera.girlInfo.FollowsAndFixes;
				string[] followNames = followsAndFixes.Select((Transform t) => tCamera.girlInfo.TransformName(t)).ToArray();
				float followNameWidth = 0f;
				stream.Where((Rect _) => 0f == followNameWidth).Take(1).Subscribe(delegate
				{
					followNameWidth = Mathf.Max(followNames.Select((string n) => GUI.skin.toggle.CalcSize(n).x).ToArray());
				})
					.AddTo(this);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						int num = Array.IndexOf(followsAndFixes, tCamera.currentVcam.virtualCamera.Follow);
						int newVal = UIUtl.ArrayToggle(horizontal: false, followNames, num, 3, followNameWidth + 2f);
						if (num != newVal)
						{
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam vcam)
								{
									vcam.SetFollow(followsAndFixes[newVal], GirlInfo.DisplayRange.UPPER2, Vector2.zero, vcam.InitialBindingMode(followsAndFixes[newVal]), vcam.IsPov(followsAndFixes[newVal]) ? 0.7f : 0.9f, vcam.includeAutoChange);
								});
							}
							else if (Input.GetKey(KeyCode.LeftControl))
							{
								tCamera.currentVcam.SetFollow(followsAndFixes[newVal], GirlInfo.DisplayRange.UPPER2, Vector2.zero, tCamera.currentVcam.InitialBindingMode(followsAndFixes[newVal]), tCamera.currentVcam.IsPov(followsAndFixes[newVal]) ? 0.7f : 0.9f, tCamera.currentVcam.includeAutoChange);
							}
							else
							{
								tCamera.currentVcam.SetFollow(followsAndFixes[newVal], tCamera.currentVcam.displayRange, tCamera.currentVcam.Bias, tCamera.currentVcam.BindingMode, tCamera.currentVcam.GroupFramingSize, tCamera.currentVcam.includeAutoChange);
							}
						}
						if (1 == UIUtl.Button(false, "", "Apply Sim", ""))
						{
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
								{
									v.SetFollow(followsAndFixes[newVal]);
								});
							}
							else
							{
								Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => tCamera.currentVcam.BindingMode == v.BindingMode).ToArray(), delegate(CamUtl.VCam v)
								{
									v.SetFollow(followsAndFixes[newVal]);
								});
							}
						}
					}
				}).AddTo(this);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						GirlInfo.DisplayRange newVal = UIUtl.EnumToggle(horizontal: false, tCamera.currentVcam.displayRange, 4);
						if (tCamera.currentVcam.displayRange != newVal)
						{
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
								{
									v.SetTargets(newVal);
								});
							}
							else
							{
								tCamera.currentVcam.SetTargets(newVal);
							}
						}
						if (1 == UIUtl.Button(false, "", "Apply All", ""))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
							{
								v.SetTargets(newVal);
							});
						}
					}
				}).AddTo(this);
				float[] widths = null;
				Vector2 start = Vector2.zero;
				Vector2 step = new Vector2(0f, 30f);
				Vector2Int clamp = new Vector2Int(0, tCamera.vcamArray.Length - 1);
				Vector2Int rangeX = new Vector2Int(clamp.x, clamp.y);
				Vector2Int rangeY = new Vector2Int(clamp.x, clamp.y);
				stream.Subscribe(delegate
				{
					if (widths == null)
					{
						widths = new float[4]
						{
							UIUtl.Style.LabelStyleR.CalcSize("Bias(X)").x,
							GUI.skin.label.CalcSize("Angle").x,
							GUI.skin.label.CalcSize("Start: ").x,
							GUI.skin.label.CalcSize("Step: ").x
						};
						widths = widths.Select((float w) => w + 5f).ToArray();
					}
					BiasControl("X", ref start.x, ref step.x, ref rangeX, clamp, widths);
					BiasControl("Y", ref start.y, ref step.y, ref rangeY, clamp, widths);
				}).AddTo(this);
				Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam vc)
				{
					vc.rpBias.Where((Vector2 value) => start.x != value.x).Subscribe(delegate(Vector2 value)
					{
						start.x = value.x;
					}).AddTo(this);
				});
				float labelWidth = 0f;
				stream.Where((Rect _) => 0f == labelWidth).Take(1).Subscribe(delegate
				{
					labelWidth = GUI.skin.label.CalcSize("GroupFramingSize: ").x;
				})
					.AddTo(this);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						CamUtl.VCam currentVcam = tCamera.currentVcam;
						float after = UIUtl.ValueControllerFloat(horizontal: false, labelWidth, "GroupFramingSize", currentVcam.GroupFramingSize, 0.05f, 0.1f, 4f, "0.00", reset: false, 0f, 0f, slider: false);
						UIUtl.SpaceEM();
						if (1 == UIUtl.Button(false, "Reset"))
						{
							after = currentVcam.initialSettings.GroupFramingSize;
						}
						if (currentVcam.GroupFramingSize != after)
						{
							currentVcam.GroupFramingSize = after;
						}
						if (1 == UIUtl.Button(false, "", "Apply All", ""))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam vcam)
							{
								vcam.GroupFramingSize = after;
							});
						}
					}
				}).AddTo(this);
				List<PresetType[]> ptList = new List<PresetType[]>();
				ptList.Add(new PresetType[5]
				{
					PresetType.Std,
					PresetType.Fixed,
					PresetType.Fixed_2,
					PresetType.Fixed_3,
					PresetType.Face_1
				});
				if (MaleShader.CanToggleMaleShader)
				{
					ptList.Add(new PresetType[2]
					{
						PresetType.Pov_1,
						PresetType.Pov_2
					});
				}
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					ptList.ForEach(delegate(PresetType[] pts)
					{
						using (new GUILayout.HorizontalScope())
						{
							int num = UIUtl.Button(horizontal: false, pts.Select((PresetType pt) => pt.GetDescription()).ToArray());
							if (0 < num)
							{
								bool missionary = Input.GetKey(KeyCode.LeftControl) || tCamera.Missionary;
								bool key = Input.GetKey(KeyCode.LeftShift);
								tCamera.Preset(pts[num - 1], init: false, missionary, tCamera.BackStyle, key);
							}
							if (ConfigManager.Config.privateUse && ptList.First() == pts)
							{
								UIUtl.SpaceEM();
								if (0 < UIUtl.Button(false, "spine"))
								{
									Vector2[] array = new Vector2[3]
									{
										Vector2.zero,
										new Vector2(0f, -90f),
										new Vector2(0f, 180f)
									};
									foreach (int item in Enumerable.Range(0, array.Length))
									{
										CamUtl.VCam obj = tCamera.vcamArray[item + tCamera.vcamArray.Length - array.Length - 2];
										obj.SetFollow(tCamera.girlInfo.spine_follow);
										obj.Bias = array[item];
										obj.GroupFramingSize = CamUtl.VCam.CalcGroupFramingSize(obj.displayRange);
									}
								}
							}
							GUILayout.FlexibleSpace();
						}
					});
				}).AddTo(this);
				int val = 0;
				(string name, Transform transform)[] overrides = new(string, Transform)[6]
				{
					("None", null),
					("TrackedPoint", tCamera.trackedPoint),
					("spine1", tCamera.girlInfo.spine1),
					("spine2", tCamera.girlInfo.spine2),
					("waist", tCamera.girlInfo.waist),
					("root_90", tCamera.girlInfo.root_90)
				};
				stream.Where((Rect _) => ConfigManager.Config.privateUse).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, "World Up Override");
						int num = UIUtl.ArrayToggle(horizontal: false, overrides.Select(((string name, Transform transform) or) => or.name).ToArray(), val, 4);
						if (val != num)
						{
							val = num;
							tCamera.brain.m_WorldUpOverride = overrides[val].transform;
							if (0 < val)
							{
								tCamera.currentVcam.BindingMode = CinemachineTransposer.BindingMode.LockToTargetWithWorldUp;
							}
							else
							{
								tCamera.currentVcam.BindingMode = CinemachineTransposer.BindingMode.LockToTarget;
							}
						}
					}
				}).AddTo(this);
				void BiasControl(string type, ref float reference, ref float reference2, ref Vector2Int range, Vector2Int vector2Int, float[] array)
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, array[0], "Bias(" + type + ")");
						UIUtl.Label(false, array[1], "Angle");
						reference = UIUtl.ValueControllerFloat(horizontal: false, array[2], "Start", reference, 5f, -180f, 180f, reset: false, 0f, 0f, slider: false);
						reference2 = UIUtl.ValueControllerFloat(horizontal: false, array[3], "Step", reference2, 5f, -180f, 180f, reset: false, 0f, 0f, slider: false);
						if ("Y" == type && ConfigManager.Config.privateUse && 1 == UIUtl.Button(false, "", "Fix90", ""))
						{
							foreach (CamUtl.VCam item2 in tCamera.vcamArray.Where((CamUtl.VCam vcam) => tCamera.girlInfo.waist_fix == vcam.virtualCamera.Follow))
							{
								item2.Bias += new Vector2(0f, 90f);
							}
						}
					}
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, array[0], string.Empty);
						UIUtl.Label(false, array[1], "Index");
						range.x = UIUtl.ValueControllerInt(horizontal: false, array[2], "Start", range.x, 1, vector2Int.x, range.y, reset: false, 0, 0f, slider: false);
						range.y = UIUtl.ValueControllerInt(horizontal: false, array[3], "End", range.y, 1, range.x, vector2Int.y, reset: false, 0, 0f, slider: false);
						if (1 == UIUtl.Button(false, "", "Apply", "") && 0 <= range.y - range.x)
						{
							for (int num = range.x; range.y >= num; num++)
							{
								Vector2 bias = tCamera.vcamArray[num].Bias;
								if ("Y" == type)
								{
									tCamera.vcamArray[num].Bias = new Vector2(bias.x, reference + reference2 * (float)(num - range.x));
								}
								else
								{
									tCamera.vcamArray[num].Bias = new Vector2(reference + reference2 * (float)(num - range.x), bias.y);
								}
							}
						}
					}
				}
				void DispVcSetting(CamUtl.VCam vc)
				{
					bool flag = UIUtl.CheckBox(vc.includeAutoChange, GUILayout.ExpandWidth(expand: false));
					if (vc.includeAutoChange != flag)
					{
						if (flag)
						{
							vc.includeAutoChange = flag;
							if (tCamera.currentVcam != vc)
							{
								tCamera.UpdateVcamAutoChangeList(vc);
							}
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => !v.includeAutoChange).ToArray(), delegate(CamUtl.VCam v)
								{
									v.includeAutoChange = true;
								});
							}
						}
						else
						{
							CamUtl.VCam[] array = tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray();
							if (1 < array.Length)
							{
								vc.includeAutoChange = flag;
								if (Input.GetKey(KeyCode.LeftShift))
								{
									bool first = true;
									Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray(), delegate(CamUtl.VCam v)
									{
										if (!first)
										{
											v.includeAutoChange = false;
										}
										first = false;
									});
									tCamera.UpdateVcamAutoChangeList();
								}
								else
								{
									if (tCamera.currentVcam == vc)
									{
										int num = Array.IndexOf(array, vc);
										if (-1 < num)
										{
											if (array.Length > num + 1)
											{
												tCamera.UpdateVcamAutoChangeList(array[num + 1]);
											}
											else if (-1 < num - 1)
											{
												tCamera.UpdateVcamAutoChangeList(array[num - 1]);
											}
										}
									}
									tCamera.UpdateVcamAutoChangeList();
								}
							}
						}
					}
					if (GUILayout.Toggle(tCamera.currentVcam == vc, tCamera.girlInfo.TransformName(vc.virtualCamera.Follow), UIUtl.Style.RadioStyle, GUILayout.Width(rowWidths[0]), GUILayout.ExpandWidth(expand: false)) && tCamera.currentVcam != vc)
					{
						tCamera.ChangeVcam(vc);
					}
					GUILayout.Label($"{vc.displayRange}", GUILayout.Width(rowWidths[1]), GUILayout.ExpandWidth(expand: false));
					if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
					{
						Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
						{
							v.SetTargets(vc.displayRange);
						});
					}
					if (null != vc.orbitalTransposer)
					{
						GUILayout.Label($"{vc.Bias.x:0}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[3]), GUILayout.ExpandWidth(expand: false));
						if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
							{
								v.Bias = new Vector2(vc.Bias.x, v.Bias.y);
							});
						}
						GUILayout.Label($"{vc.Bias.y:0}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[3]), GUILayout.ExpandWidth(expand: false));
						if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
							{
								v.Bias = new Vector2(v.Bias.x, vc.Bias.y);
							});
						}
						GUILayout.Label($"{vc.GroupFramingSize:0.00}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[5]), GUILayout.ExpandWidth(expand: false));
						UIUtl.SpaceEM();
						GUILayout.Label($"{vc.orbitalTransposer.m_BindingMode}", GUILayout.Width(rowWidths[4]), GUILayout.ExpandWidth(expand: false));
					}
				}
			}

			private void PlayerPanel(IObservable<Rect> stream)
			{
				IObservable<Rect> source = stream.Where((Rect _) => MaleShader.CanToggleMaleShader);
				float[] rowWidths = null;
				stream.Where((Rect _) => rowWidths == null).Take(1).Subscribe(delegate
				{
					rowWidths = new float[5]
					{
						UIUtl.Style.RadioStyle.CalcSize(tCamera.girlInfo.TransformName(tCamera.girlInfo.chest_follow) ?? "").x,
						GUI.skin.label.CalcSize($"{GirlInfo.DisplayRange.LOWER2}").x,
						GUI.skin.label.CalcSize("-000").x,
						GUI.skin.label.CalcSize("0.00").x,
						GUI.skin.label.CalcSize("(-0.00, -0.00, -0.00").x
					};
					rowWidths = rowWidths.Select((float w) => w + 3f).ToArray();
				})
					.AddTo(this);
				stream = stream.Where((Rect _) => null != tCamera.currentVcam && rowWidths != null);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.VerticalScope())
					{
						CamUtl.VCam[] vcamArray = tCamera.vcamArray;
						foreach (CamUtl.VCam vc in vcamArray)
						{
							using (new GUILayout.HorizontalScope())
							{
								DispVcSetting(vc);
							}
						}
					}
				}).AddTo(this);
				source.Where((Rect _) => ConfigManager.Config.privateUse).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						Vector3 vector = ValueControllerVector("FollowOffset", tCamera.currentVcam.FollowOffset, 0.05f, -3f, 3f);
						if (tCamera.currentVcam.FollowOffset != vector)
						{
							tCamera.currentVcam.FollowOffset = vector;
						}
						GUILayout.FlexibleSpace();
					}
				}).AddTo(this);
				void DispVcSetting(CamUtl.VCam vc)
				{
					bool flag = UIUtl.CheckBox(vc.includeAutoChange, GUILayout.ExpandWidth(expand: false));
					if (vc.includeAutoChange != flag)
					{
						if (flag)
						{
							vc.includeAutoChange = flag;
							if (tCamera.currentVcam != vc)
							{
								tCamera.UpdateVcamAutoChangeList(vc);
							}
							if (Input.GetKey(KeyCode.LeftShift))
							{
								Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => !v.includeAutoChange).ToArray(), delegate(CamUtl.VCam v)
								{
									v.includeAutoChange = true;
								});
							}
						}
						else
						{
							CamUtl.VCam[] array = tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray();
							if (1 < array.Length)
							{
								vc.includeAutoChange = flag;
								if (Input.GetKey(KeyCode.LeftShift))
								{
									bool first = true;
									Array.ForEach(tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray(), delegate(CamUtl.VCam v)
									{
										if (!first)
										{
											v.includeAutoChange = false;
										}
										first = false;
									});
									tCamera.UpdateVcamAutoChangeList();
								}
								else if (tCamera.currentVcam == vc)
								{
									int num = Array.IndexOf(array, vc);
									if (-1 < num)
									{
										if (array.Length > num + 1)
										{
											tCamera.UpdateVcamAutoChangeList(array[num + 1]);
										}
										else if (-1 < num - 1)
										{
											tCamera.UpdateVcamAutoChangeList(array[num - 1]);
										}
									}
								}
								else
								{
									tCamera.UpdateVcamAutoChangeList();
								}
							}
						}
					}
					if (GUILayout.Toggle(tCamera.currentVcam == vc, tCamera.girlInfo.TransformName(vc.virtualCamera.Follow), UIUtl.Style.RadioStyle, GUILayout.Width(rowWidths[0]), GUILayout.ExpandWidth(expand: false)) && tCamera.currentVcam != vc)
					{
						tCamera.ChangeVcam(vc);
					}
					GUILayout.Label($"{vc.displayRange}", GUILayout.Width(rowWidths[1]), GUILayout.ExpandWidth(expand: false));
					if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
					{
						Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
						{
							v.SetTargets(vc.displayRange);
						});
					}
					if (null != vc.orbitalTransposer)
					{
						GUILayout.Label($"{vc.Bias.x:0}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[2]), GUILayout.ExpandWidth(expand: false));
						if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
							{
								v.Bias = new Vector2(vc.Bias.x, v.Bias.y);
							});
						}
						GUILayout.Label($"{vc.Bias.y:0}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[2]), GUILayout.ExpandWidth(expand: false));
						if (Input.GetKey(KeyCode.LeftShift) && Event.current.type == EventType.MouseUp && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition))
						{
							Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam v)
							{
								v.Bias = new Vector2(v.Bias.x, vc.Bias.y);
							});
						}
						GUILayout.Label($"{vc.GroupFramingSize:0.00}", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[3]), GUILayout.ExpandWidth(expand: false));
						GUILayout.Label(vc.FollowOffset.ToString("0.00") ?? "", UIUtl.Style.LabelStyleR, GUILayout.Width(rowWidths[4]), GUILayout.ExpandWidth(expand: false));
					}
				}
				Vector3 ValueControllerVector(string label, Vector3 value, float step, float min, float max)
				{
					UIUtl.Label(false, label + ": ");
					float x = UIUtl.ValueControllerFloat(horizontal: false, "x", value.x, step, min, max, "0.00", reset: false, 0f, 0f, slider: false);
					float y = UIUtl.ValueControllerFloat(horizontal: false, "y", value.y, step, min, max, "0.00", reset: false, 0f, 0f, slider: false);
					float z = UIUtl.ValueControllerFloat(horizontal: false, "z", value.z, step, min, max, "0.00", reset: false, 0f, 0f, slider: false);
					return new Vector3(x, y, z);
				}
			}

			private void MouseOverFollowTarget(int index)
			{
				if (mouseOverStats[index])
				{
					return;
				}
				mouseOverStats[index] = true;
				Transform[] transforms = tCamera.girlInfo.Transforms.ToArray();
				if (-1 < index && transforms.Length > index)
				{
					mouseOverDisposables[index] = tCamera.OnGUIAsObservable.Subscribe(delegate
					{
						DrawPoint(transforms[index]);
					}).AddTo(this);
				}
				void DrawPoint(Transform target)
				{
					DrawLabelScreenPosition(tCamera.camera, target.position, "★", Color.yellow, 20);
					string text = tCamera.girlInfo.TransformName(target) + " " + target.position.ToString("0.00");
					DrawLabelScreenPosition(tCamera.camera, target.position, text, Color.yellow, 20);
				}
			}

			private void MouseOutFollowTarget(int index)
			{
				if (mouseOverStats[index])
				{
					mouseOverDisposables[index]?.Dispose();
					mouseOverDisposables[index] = null;
					mouseOverStats[index] = false;
				}
			}
		}

		private class MoveZeroPoint
		{
			private static GameObject[] originals = new GameObject[0];

			private static string[] names = new string[2] { "/HScene/chaF_001", "/HScene/chaM_001" };

			public bool Zero => originals.Length == 0;

			public void Toggle()
			{
				if (Zero)
				{
					Array.ForEach(names, delegate(string n)
					{
						GameObject gameObject = GameObject.Find(n);
						if ((bool)gameObject)
						{
							originals = originals.Concat(new GameObject[1]
							{
								new GameObject()
							}).ToArray();
							originals.Last().transform.position = gameObject.transform.position;
							originals.Last().transform.rotation = gameObject.transform.rotation;
							gameObject.transform.position = Vector3.zero;
							gameObject.transform.rotation = Quaternion.identity;
						}
					});
					return;
				}
				int index = 0;
				Array.ForEach(names, delegate(string n)
				{
					GameObject gameObject = GameObject.Find(n);
					if ((bool)gameObject)
					{
						gameObject.transform.position = originals[index].transform.position;
						gameObject.transform.rotation = originals[index].transform.rotation;
						index++;
					}
				});
				originals = new GameObject[0];
			}

			public static void MoveZero()
			{
				Array.ForEach(names, delegate(string n)
				{
					GameObject gameObject = GameObject.Find(n);
					if ((bool)gameObject)
					{
						gameObject.transform.position = Vector3.zero;
						gameObject.transform.rotation = Quaternion.identity;
					}
				});
			}
		}

		public class TCameraStatus : IComparable<TCameraStatus>
		{
			private int screenIndex;

			private int cameraIndex;

			public HFlag.EMode eMode { get; private set; }

			public string animationFileName { get; private set; }

			public string animationName { get; private set; }

			private TCameraStatus()
			{
				eMode = HFlag.EMode.none;
				animationFileName = string.Empty;
				animationName = string.Empty;
				screenIndex = 0;
				cameraIndex = 0;
			}

			public TCameraStatus(int screenIndex, int cameraIndex)
				: this()
			{
				this.screenIndex = screenIndex;
				this.cameraIndex = cameraIndex;
			}

			public TCameraStatus(TCamera tCamera)
				: this(tCamera.screenIndex, tCamera.cameraIndex)
			{
				if (null != GVar.HFlag)
				{
					if (tCamera.initialSettings != null)
					{
						eMode = tCamera.initialSettings.eMode;
						animationFileName = tCamera.initialSettings.animationFileName;
						animationName = tCamera.initialSettings.animationName;
						return;
					}
					eMode = GVar.HFlag.mode;
					animationFileName = GVar.HFlag.nowAnimationInfo.paramFemale.path.file;
					animationName = GVar.HFlag.nowAnimationInfo.nameAnimation;
					if (string.IsNullOrEmpty(animationName))
					{
						animationName = animationFileName;
					}
				}
				else
				{
					eMode = HFlag.EMode.none;
					animationFileName = Path.GetFileNameWithoutExtension(SceneManager.GetActiveScene().path);
					animationName = SceneManager.GetActiveScene().name;
				}
			}

			public TCameraStatus(Settings settings)
				: this(settings.screenIndex, settings.cameraIndex)
			{
				eMode = settings.eMode;
				animationFileName = settings.animationFileName;
				animationName = settings.animationName;
			}

			public int CompareTo(TCameraStatus compare)
			{
				int num = eMode.CompareTo(compare.eMode);
				if (num == 0)
				{
					num = animationFileName.CompareTo(compare.animationFileName);
				}
				if (num == 0)
				{
					num = animationName.CompareTo(compare.animationName);
				}
				if (num == 0)
				{
					num = screenIndex.CompareTo(compare.screenIndex);
				}
				if (num != 0)
				{
					return num;
				}
				return cameraIndex.CompareTo(compare.cameraIndex);
			}
		}

		public class CullingMaskControl
		{
			private Camera camera;

			private static readonly int maxCount = 32;

			public CullingMaskControl(Camera camera)
			{
				this.camera = camera;
			}

			public void Show(Def.Layer layer, bool show)
			{
				if (Utl.Contains((int)layer, maxCount))
				{
					camera.cullingMask = Utl.CullingMaskShow(camera.cullingMask, layer, show);
				}
			}

			public void Show(params Def.Layer[] layers)
			{
				Show(layers.Select((Def.Layer l) => (int)l).ToArray());
			}

			public void Show(params int[] layers)
			{
				Utl.LayerCullingShow(camera, layers.Where((int l) => Utl.Contains(l, maxCount)).ToArray());
			}

			public void Hide(params Def.Layer[] layers)
			{
				Hide(layers.Select((Def.Layer l) => (int)l).ToArray());
			}

			public void Hide(params int[] layers)
			{
				Utl.LayerCullingHide(camera, layers.Where((int l) => Utl.Contains(l, maxCount)).ToArray());
			}

			public bool Stat(Def.Layer layer)
			{
				return Utl.CullingMaskStat(camera.cullingMask, layer);
			}

			public override string ToString()
			{
				return Utl.CullingMaskStatStr(camera.cullingMask);
			}
		}

		private Rect cameraRect;

		private int cameraLayer;

		private float dutchAngle;

		private Vector2 rotationSpeed;

		private ReactiveProperty<Vector2> rotationSpeedRP;

		private bool rotationSpeedFluctuation;

		private float rotationSpeedFluctuationRange;

		private Vector2 rotationLimit;

		private ReactiveProperty<Vector2> rotationLimitRP;

		private bool rotationDirectionX;

		private bool rotationDirectionY;

		private float dampingFactor;

		public bool worldUpOverride;

		private CamUtl.VCam[] vcamArray;

		private Utl.RandomSelectByIndex<CamUtl.VCam> randomVCam;

		private CamUtl.VCam prevVcam;

		private Utl.RandomSelectMode autoSwitchingMode;

		private bool autoBindingMode;

		private CinemachineTransposer.BindingMode autoBindingModeValue;

		private CameraCoverMap cameraCoverMap;

		private Canvas cameraCanvas;

		private Text middleCenterText;

		private Subject<Unit> m_Active_Subject;

		private Subject<Unit> m_OnGUI_Subject;

		public CullingMaskControl cullingMaskControl;

		private PresetType presetType;

		private static MoveOrResizeCameraRect nowDragging = null;

		private bool dampingFactorRangeEnabled;

		private RangeFloat dampingFactorRange = new RangeFloat(1f, 10f);

		private static SemaphoreSlim semaphoreSaveSettings = new SemaphoreSlim(1, 1);

		private int changeCount;

		private Utl.IntervalTime noiseInterval = new Utl.IntervalTime(0.5f);

		private bool isBlending;

		private Vector2 rotateVelocity = Vector2.zero;

		private float zoomVelocity;

		private float resetTime = Time.time;

		private Vector3 lastPos = Vector3.zero;

		private static SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);

		private static readonly Vector3 ShowerNozokiInnerMin = new Vector3(1.766f, 0.000f, -2.023f);

		private static readonly Vector3 ShowerNozokiInnerMax = new Vector3(3.419f, 2.286f, 0.016f);

		private Transform showerNozokiRoot;

		private bool showerNozokiClampSubscribed;

		private bool showerNozokiDestroyed;

		private bool showerNozokiRetryScheduled;

		public int screenIndex { get; private set; }

		public int cameraIndex { get; private set; }

		public string Name => $"{screenIndex}-{cameraIndex}";

		public Camera camera { get; private set; }

		public Light cameraLight { get; private set; }

		public GirlInfo girlInfo { get; private set; }

		public Utl.IntervalTime intervalTime { get; private set; }

		public CinemachineBrain brain { get; private set; }

		public CamUtl.VCam currentVcam { get; private set; }

		public ReactiveProperty<CamUtl.VCam> CurrentVcamRP { get; }

		public Settings initialSettings { get; private set; }

		public ReactiveDictionary<ActionMode, bool> actionModes { get; private set; }

		public LogText logText { get; private set; }

		public Transform trackedPoint { get; private set; }

		public IObservable<Unit> ActiveAsObservable => m_Active_Subject.TakeUntilDestroy(base.gameObject);

		public IObservable<Unit> OnGUIAsObservable => m_OnGUI_Subject.TakeUntilDestroy(base.gameObject);

		public MaleShader.MaleObj[] maleObjs { get; private set; }

		public Def.Layer maleLayer { get; private set; }

		public CinemachineBlendDefinition defaultBlend { get; private set; }

		public bool active { get; private set; }

		public CamUtl.VCam[] VCams => vcamArray;

		public Settings InitialSettings => initialSettings;

		public CinemachineTransposer.BindingMode BindingMode
		{
			get
			{
				if (!(null != currentVcam) || !(null != currentVcam.orbitalTransposer))
				{
					return CinemachineTransposer.BindingMode.LockToTargetNoRoll;
				}
				return currentVcam.orbitalTransposer.m_BindingMode;
			}
			set
			{
				Array.ForEach(vcamArray, delegate(CamUtl.VCam vcam)
				{
					vcam.BindingMode = value;
				});
			}
		}

		private bool Missionary
		{
			get
			{
				if (!(null != GVar.HFlag))
				{
					return false;
				}
				return 1 == Utl.PositionCategory(GVar.HFlag.nowAnimationInfo.nameAnimation);
			}
		}

		private bool BackStyle
		{
			get
			{
				if (!(null != GVar.HFlag))
				{
					return false;
				}
				return new string[9] { "逆", "背", "バック", "側", "後", "Back", "Reverse", "Doggy", "Spooning" }.Any((string s) => GVar.HFlag.nowAnimationInfo.nameAnimation.Contains(s));
			}
		}

		private bool SidePosition
		{
			get
			{
				if (!(null != GVar.HFlag))
				{
					return false;
				}
				return 4 == Utl.PositionCategory(GVar.HFlag.nowAnimationInfo.nameAnimation);
			}
		}

		public bool IsMainGirl => Singleton<SharedData>.Instance.GirlInfos[0] == girlInfo;

		public TCamera()
		{
			active = false;
			m_Active_Subject = new Subject<Unit>();
			m_OnGUI_Subject = new Subject<Unit>();
			CurrentVcamRP = new ReactiveProperty<CamUtl.VCam>();
			worldUpOverride = false;
			intervalTime = new Utl.IntervalTime(Def.Debug ? 10f : 10f);
			vcamArray = new CamUtl.VCam[0];
			actionModes = new ReactiveDictionary<ActionMode, bool>
			{
				{
					ActionMode.AutoSwitching,
					false
				},
				{
					ActionMode.AutoRotation,
					false
				},
				{
					ActionMode.ShowMarker,
					false
				},
				{
					ActionMode.CameraShake,
					false
				}
			};
			(from d in actionModes.ObserveReplace()
				where ActionMode.AutoRotation == d.Key
				select d).Subscribe(delegate
			{
				rotateVelocity = Vector2.zero;
			}).AddTo(this);
			autoSwitchingMode = Utl.RandomSelectMode.Random;
			autoBindingMode = false;
			autoBindingModeValue = CinemachineTransposer.BindingMode.LockToTargetNoRoll;
			rotationSpeed = new Vector2(2.5f, 2.5f);
			rotationSpeedRP = new ReactiveProperty<Vector2>(rotationSpeed);
			rotationSpeedFluctuation = true;
			rotationSpeedFluctuationRange = 1f;
			rotationLimit = new Vector2(15f, 20f);
			rotationLimitRP = new ReactiveProperty<Vector2>(rotationLimit);
			rotationDirectionX = true;
			rotationDirectionY = false;
			dampingFactor = 0.5f;
			maleObjs = new MaleShader.MaleObj[0];
		}

		public TCamera Initialize(GirlInfo girlInfo, int screenIndex, int cameraIndex, Rect rect, int layer = 30, float dutch = 0f)
		{
			this.screenIndex = screenIndex;
			this.cameraIndex = cameraIndex;
			cameraRect = rect;
			cameraLayer = layer;
			dutchAngle = dutch;
			this.girlInfo = girlInfo;
			rotationDirectionX = 1 == (1 & this.cameraIndex);
			rotationDirectionY = (1 & this.cameraIndex) == 0;
			return this;
		}

		[Conditional("DEBUG")]
		public void Log(string key, string value = "")
		{
			logText?.Log(key, value);
		}

		private void Start()
		{
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "Start").DoNoting();
			logText = LogText.New(new Rect((cameraIndex - 1) * Screen.width / 2, 0f, Screen.width, Screen.height), base.transform);
			base.transform.SetPositionAndRotation(girlInfo.root.position, girlInfo.root.rotation);
			camera = CamUtl.NewCamera($"{typeof(Camera).Name}_L{cameraLayer}", cameraRect, base.transform);
			cullingMaskControl = new CullingMaskControl(camera);
			cullingMaskControl.Show(cameraLayer);
			SetupCameraLight();
			switch (cameraIndex)
			{
			case 2:
				maleLayer = Def.Layer.MALE01_CAM2;
				cullingMaskControl.Hide(Def.Layer.MALE01_CAM1, Def.Layer.MALE01_CAM3, Def.Layer.MALE01_CAM4, Def.Layer.MALE01_CAM5);
				break;
			case 3:
				maleLayer = Def.Layer.MALE01_CAM3;
				cullingMaskControl.Hide(Def.Layer.MALE01_CAM1, Def.Layer.MALE01_CAM2, Def.Layer.MALE01_CAM4, Def.Layer.MALE01_CAM5);
				break;
			case 4:
				maleLayer = Def.Layer.MALE01_CAM4;
				cullingMaskControl.Hide(Def.Layer.MALE01_CAM1, Def.Layer.MALE01_CAM2, Def.Layer.MALE01_CAM3, Def.Layer.MALE01_CAM5);
				break;
			case 5:
				maleLayer = Def.Layer.MALE01_CAM5;
				cullingMaskControl.Hide(Def.Layer.MALE01_CAM1, Def.Layer.MALE01_CAM2, Def.Layer.MALE01_CAM3, Def.Layer.MALE01_CAM4);
				break;
			default:
				maleLayer = Def.Layer.MALE01_CAM1;
				cullingMaskControl.Hide(Def.Layer.MALE01_CAM2, Def.Layer.MALE01_CAM3, Def.Layer.MALE01_CAM4, Def.Layer.MALE01_CAM5);
				break;
			}
			cullingMaskControl.Show(maleLayer);
			changeCount = 0;
			brain = camera.gameObject.AddComponent<CinemachineBrain>();
			defaultBlend = brain.m_DefaultBlend;
			brain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
			InitShowerNozokiClamp();
			GameObject gameObject = Utl.NewGameObject("VCams", base.transform, worldPositionStays: false);
			foreach (int item in Enumerable.Range(0, 12))
			{
				_ = item;
				CamUtl.VCam vCam = gameObject.AddComponent<CamUtl.VCam>().Initialize(vcamArray.Length, girlInfo, girlInfo.face_follow, Vector2.zero, GirlInfo.DisplayRange.UPPER2, includeAutoChange: true, CinemachineTransposer.BindingMode.LockToTargetNoRoll, dampingFactor, cameraLayer, dutchAngle);
				vcamArray = vcamArray.Concat(new CamUtl.VCam[1] { vCam }).ToArray();
			}
			currentVcam = Array.Find(vcamArray, (CamUtl.VCam v) => v.includeAutoChange);
			CurrentVcamRP.Value = currentVcam;
			presetType = InitialPreset();
			if (MaleShader.CanToggleMaleShader)
			{
				maleObjs = MaleShader.CreateMaleFps(maleLayer);
				if (TCameraManager.Settings.Load().setMaleKKUTSShaderAtSceneLoad)
				{
					bool flag = false;
					switch (screenIndex)
					{
					case 2:
						flag = 2 == cameraIndex;
						break;
					case 3:
						flag = 1 == cameraIndex;
						break;
					case 6:
						flag = 3 == cameraIndex;
						break;
					case 7:
						flag = 4 == cameraIndex;
						break;
					case 8:
					case 9:
						flag = ((!ConfigManager.Config.privateUse) ? new int[2] { 1, 2 }.Contains(cameraIndex) : (1 == cameraIndex));
						break;
					case 10:
						flag = new int[3] { 1, 2, 5 }.Contains(cameraIndex);
						break;
					}
					if (flag)
					{
						Array.Find(maleObjs, (MaleShader.MaleObj mo) => MaleShader.Part.DAN == mo.part)?.SetState(MaleShader.ShaderType.GOO, state: false);
					}
				}
				if (ConfigManager.Config.privateUse)
				{
					if (new int[3] { 8, 9, 10 }.Contains(screenIndex))
					{
						Array.Find(maleObjs, (MaleShader.MaleObj mObj) => MaleShader.Part.DAN_F == mObj.part)?.SetState(MaleShader.ShaderType.NONE, state: true);
					}
					MaleShader.Part[] parts = new MaleShader.Part[4]
					{
						MaleShader.Part.ARM_LEFT,
						MaleShader.Part.ARM_RIGHT,
						MaleShader.Part.LEG_LEFT,
						MaleShader.Part.LEG_RIGHT
					};
					foreach (MaleShader.MaleObj item2 in maleObjs.Where((MaleShader.MaleObj obj) => parts.Contains(obj.part)))
					{
						item2.SetState(MaleShader.ShaderType.NONE, state: false);
					}
				}
				MaleShader.Part[] parts2 = new MaleShader.Part[6]
				{
					MaleShader.Part.HEAD,
					MaleShader.Part.BODY,
					MaleShader.Part.LEG_RIGHT,
					MaleShader.Part.LEG_LEFT,
					MaleShader.Part.DAN,
					MaleShader.Part.DAN_F
				};
				CurrentVcamRP.Where((CamUtl.VCam vcam) => null != vcam).Subscribe(delegate(CamUtl.VCam vcam)
				{
					foreach (MaleShader.MaleObj item3 in maleObjs.Where((MaleShader.MaleObj maleObj) => parts2.Contains(maleObj.part)))
					{
						switch (item3.part)
						{
						case MaleShader.Part.DAN:
						case MaleShader.Part.DAN_F:
							item3.minHitCount = (new Transform[2] { girlInfo.povDan_follow, girlInfo.spine_follow }.Contains(vcam.virtualCamera.Follow) ? 1 : 0);
							break;
						case MaleShader.Part.HEAD:
						case MaleShader.Part.BODY:
							item3.minHitCount = (vcam.Pov ? 2 : 0);
							break;
						case MaleShader.Part.LEG_RIGHT:
						case MaleShader.Part.LEG_LEFT:
							item3.minHitCount = ((girlInfo.spine_follow == vcam.virtualCamera.Follow || vcam.Pov) ? 1 : 0);
							break;
						default:
							item3.minHitCount = (vcam.Pov ? 1 : 0);
							break;
						}
					}
				}).AddTo(this);
			}
			initialSettings = new Settings(this, initial: true);
			Settings settings = Settings.LoadSettings(initialSettings);
			if (settings != null)
			{
				Settings.Reflect(settings, this);
				cullingMaskControl.Hide(Def.Layer.MALE01_CAM1, Def.Layer.MALE01_CAM2, Def.Layer.MALE01_CAM3, Def.Layer.MALE01_CAM4, Def.Layer.MALE01_CAM5);
				cullingMaskControl.Show(maleLayer);
			}
			else
			{
				UpdateVcamAutoChangeList();
			}
			cameraCanvas = Utl.CreateCanvas(base.transform, "CameraCanvas", RenderMode.ScreenSpaceCamera, camera, addCamera: true);
			UniTask.Void(async delegate
			{
				await UniTask.DelayFrame(2);
				CreateBlockImage(this);
				PictType[] first = new PictType[6]
				{
					PictType.CANCEL,
					PictType.NEXT,
					PictType.STOP,
					PictType.ROUND_AXIS,
					PictType.GEAR,
					PictType.IMPORT
				};
				if (MaleShader.CanToggleMaleShader)
				{
					first = first.Concat(new PictType[1]).ToArray();
				}
				if (1 < Singleton<SharedData>.Instance.GirlInfos.Length && null != GVar.HFlag)
				{
					first = first.Concat(new PictType[2]
					{
						PictType.FEMALE,
						PictType.CHANGE
					}).ToArray();
				}
				if (null != GVar.HFlag)
				{
					first = first.Concat(new PictType[1] { PictType.INVISIBLE }).ToArray();
				}
				if (ConfigManager.Config.privateUse)
				{
					first = first.Concat(new PictType[2]
					{
						PictType.ORIENTATION,
						PictType.RESET
					}).ToArray();
				}
				if (new PresetType[3]
				{
					PresetType.Fixed,
					PresetType.Fixed_2,
					PresetType.Fixed_3
				}.Contains(presetType))
				{
					first = first.Concat(new PictType[1] { PictType.DEG180 }).ToArray();
				}
				first = first.Concat(new PictType[1] { PictType.LIGHT }).ToArray();
				PictMenu pictMenu = new PictMenu(base.gameObject, string.Empty, cameraCanvas, first);
				Observable.NextFrame().Merge(pictMenu.Obj.OnRectTransformDimensionsChangeAsObservable()).Subscribe(delegate
				{
					pictMenu.SetPadding(0, 2, 2, (int)pictMenu.PictMenuItems.First().PictImage.rectTransform.rect.height);
				})
					.AddTo(pictMenu.Obj);
				PictMenuItemSetupObserver(pictMenu);
				ChangeStopImage(actionModes[ActionMode.AutoSwitching]);
				(from d in actionModes.ObserveReplace()
					where d.Key == ActionMode.AutoSwitching
					select d).Subscribe(delegate(DictionaryReplaceEvent<ActionMode, bool> d)
				{
					ChangeStopImage(d.NewValue);
				}).AddTo(this);
				MoveOrResizeCameraRectUI(cameraCanvas);
				middleCenterText = ShowLayoutNumber(cameraCanvas, Name);
				void ChangeStopImage(bool mode)
				{
					pictMenu.Item(PictType.STOP)?.ChangeImage(mode ? PictType.STOP : PictType.PLAY2);
				}
			});
			trackedPoint = Utl.NewGameObject("trackedPoint", base.transform, worldPositionStays: false).transform;
			trackedPoint.position = girlInfo.spine2.position;
			trackedPoint.rotation = girlInfo.spine2.rotation;
			Settings settings2 = ((settings == null) ? initialSettings : settings);
			if (null != GVar.HFlag && (settings2.cameraCoverTransparent || ConfigManager.Config.privateUse))
			{
				StartCameraCoverMap();
			}
			ChangeIntervalTime();
			if (CustomScenePanel.InChaCustomScene)
			{
				logText?.Show();
			}
			if (settings == null)
			{
				SetupCameraCoverPartner(settings2.cameraCoverPartnerMode);
			}
			if (MaleShader.CanToggleMaleShader)
			{
				ToggleCameraCoverPlayer(settings2);
			}
			TCameraBase.GetOrAddTCameraStatus(this);
			camera.enabled = false;
			UniTask.Void(async delegate
			{
				await UniTask.DelayFrame(5);
				float time = brain.m_DefaultBlend.m_Time;
				brain.m_DefaultBlend = defaultBlend;
				brain.m_DefaultBlend.m_Time = ClampBlendTime(time);
				camera.enabled = true;
				active = true;
				m_Active_Subject.OnNext(Unit.Default);
			});
			RangeFloatDetector detector = base.gameObject.AddComponent<RangeFloatDetector>();
			detector.CutOffFrequency = 3f;
			detector.SetRange(0.65f, 0.75f);
			detector.OnRangeFloatExitSmoothedAsObservable.Where((float _) => autoBindingMode).Subscribe(delegate(float exitValue)
			{
				CinemachineTransposer.BindingMode mode = ((detector.Range.MidValue > exitValue) ? CinemachineTransposer.BindingMode.LockToTarget : autoBindingModeValue);
				if (BindingMode != mode)
				{
					GameObject gameObject2 = currentVcam.virtualCamera.gameObject;
					GameObject tmpObj = UIUtl.CopyAndSetParent(gameObject2, gameObject2.transform.parent.gameObject);
					CinemachineVirtualCamera vc = tmpObj?.GetComponent<CinemachineVirtualCamera>();
					CinemachineOrbitalTransposer cinemachineOrbitalTransposer = vc?.GetCinemachineComponent<CinemachineOrbitalTransposer>();
					if (null != vc && null != cinemachineOrbitalTransposer)
					{
						cinemachineOrbitalTransposer.m_BindingMode = mode;
						vc.Priority = 12;
						float time = brain.m_DefaultBlend.m_Time;
						Observable.Timer(TimeSpan.FromSeconds(time), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
						{
							BindingMode = mode;
							vc.Priority = 10;
						}).AddTo(this);
						Observable.Timer(TimeSpan.FromSeconds(time * 2f), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
						{
							UnityEngine.Object.Destroy(tmpObj);
						}).AddTo(this);
					}
					else
					{
						UnityEngine.Object.Destroy(tmpObj);
					}
				}
			}).AddTo(this);
			IObservable<Unit> source = from _ in this.UpdateAsObservable()
				where active && null != camera
				select _;
			source.Where((Unit _) => rotationLimitRP.Value != rotationLimit).Subscribe(delegate
			{
				rotationLimitRP.Value = rotationLimit;
			}).AddTo(this);
			source.Where((Unit _) => rotationSpeedRP.Value != rotationSpeed).Subscribe(delegate
			{
				rotationSpeedRP.Value = rotationSpeed;
			}).AddTo(this);
			source.Subscribe(delegate
			{
				detector.Value = new Vector2(currentVcam.virtualCamera.transform.forward.x, currentVcam.virtualCamera.transform.forward.z).magnitude;
			}).AddTo(this);
			source.Where((Unit _) => brain.IsBlending != isBlending).Subscribe(delegate
			{
				isBlending = brain.IsBlending;
				if (!isBlending && null != prevVcam)
				{
					prevVcam.composer.m_GroupFramingSize = prevVcam.GroupFramingSize;
					if (null != prevVcam.orbitalTransposer)
					{
						prevVcam.orbitalTransposer.m_Heading.m_Bias = prevVcam.Bias.y;
					}
					prevVcam.RotateBiasX(prevVcam.Bias.x);
					prevVcam.noise.m_AmplitudeGain = 0f;
					prevVcam.noise.m_FrequencyGain = 0f;
				}
			}).AddTo(this);
			float noiseOffset = 20f;
			(from _ in source
				where actionModes[ActionMode.AutoRotation] && !brain.IsBlending
				where 0f < rotationSpeed.y && null != currentVcam.orbitalTransposer
				where !currentVcam.Pov
				select _).Subscribe(delegate
			{
				float num = rotationSpeed.y;
				if (rotationSpeedFluctuation)
				{
					float t = Mathf.PerlinNoise((float)cameraIndex * noiseOffset, Time.time / noiseOffset);
					num = Mathf.Lerp(num - rotationSpeedFluctuationRange / 2f, num + rotationSpeedFluctuationRange / 2f, t);
				}
				if (Def.Debug)
				{
					num *= 2f;
				}
				currentVcam.orbitalTransposer.m_Heading.m_Bias = CalcRotationAngle(currentVcam.orbitalTransposer.m_Heading.m_Bias, currentVcam.Bias.y, currentVcam.followAxisAngle, num, rotationLimit.y, resetTime, ref rotateVelocity.y, rotationDirectionY);
			}).AddTo(this);
			(from _ in source
				where actionModes[ActionMode.AutoRotation] && !brain.IsBlending
				where 0f < rotationSpeed.x
				where !currentVcam.Pov
				select _).Subscribe(delegate
			{
				float num = rotationSpeed.x;
				if (rotationSpeedFluctuation)
				{
					float t = Mathf.PerlinNoise(Time.time / noiseOffset, (float)cameraIndex * noiseOffset);
					num = Mathf.Lerp(num - rotationSpeedFluctuationRange / 2f, num + rotationSpeedFluctuationRange / 2f, t);
				}
				if (Def.Debug)
				{
					num *= 2f;
				}
				currentVcam.RotateBiasX(CalcRotationAngle(currentVcam.rotationBiasX, currentVcam.Bias.x, 0f, num, rotationLimit.x, resetTime, ref rotateVelocity.x, rotationDirectionX));
			}).AddTo(this);
			bool zoomIn = Utl.RandomBool;
			source.Where((Unit _) => actionModes[ActionMode.AutoSwitching] && 1 < randomVCam.List.Length).Subscribe(delegate
			{
				if (intervalTime.Next())
				{
					CamUtl.VCam vCam2 = randomVCam.Next(autoSwitchingMode);
					ChangeVcam(vCam2);
					resetTime = Time.time;
					rotateVelocity = Vector2.zero;
					zoomVelocity = 0f;
					zoomIn = Utl.RandomBool;
				}
				else if (1 < randomVCam.List.Length && 4f < intervalTime.totalTime && Mathf.Min(intervalTime.totalTime * 2f / 5f, 3.5f) > intervalTime.timeLeft && 0f < intervalTime.timeLeft)
				{
					float groupFramingSize = currentVcam.composer.m_GroupFramingSize;
					float num = Mathf.PerlinNoise(Time.time / 20f, (float)cameraIndex * noiseOffset);
					float target = groupFramingSize + 0.2f * (num - 0.5f);
					currentVcam.composer.m_GroupFramingSize = Mathf.SmoothDamp(groupFramingSize, target, ref zoomVelocity, 2f);
				}
			}).AddTo(this);
			(from _ in source
				where noiseInterval.Next()
				where actionModes[ActionMode.CameraShake]
				select _).Subscribe(delegate
			{
				float magnitude = (camera.transform.position - lastPos).magnitude;
				currentVcam.noise.m_AmplitudeGain = Mathf.Clamp01(magnitude);
				currentVcam.noise.m_FrequencyGain = Mathf.Clamp01(magnitude);
			}).AddTo(this);
			bool flag2 = actionModes[ActionMode.AutoSwitching] && autoSwitchingMode == Utl.RandomSelectMode.Random;
			if (flag2)
			{
				switch (screenIndex)
				{
				case 3:
					flag2 = 2 == cameraIndex;
					break;
				default:
					flag2 = 1 == cameraIndex;
					break;
				case 10:
					break;
				}
			}
			if (flag2)
			{
				(from _ in Hooks.HActionBase_SetPlay_PostfixAsObservable
					where _.EndsWith("_IN_Loop")
					where 1 < vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange && !vc.Pov).Take(2).Count()
					select _).ThrottleFirst(TimeSpan.FromSeconds(60.0), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate(string nextAnimation)
				{
					ChangeVcamPovDan(nextAnimation);
				}).AddTo(this);
				(from _ in Hooks.HActionBase_SetPlay_PostfixAsObservable
					where "Pull" == _ || "Insert" == _
					where 1 < vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange && !vc.Pov).Take(2).Count()
					select _).Subscribe(delegate(string nextAnimation)
				{
					ChangeVcamPovDan(nextAnimation);
				}).AddTo(this);
			}
			benchmarkTimer.Display();
			void ChangeVcamPovDan(string animation = null)
			{
				IEnumerable<CamUtl.VCam> enumerable = vcamArray.Where((CamUtl.VCam v) => v.virtualCamera.Follow == girlInfo.povDan_follow);
				if (enumerable != null && enumerable.Any())
				{
					intervalTime.Reset();
					if (!string.IsNullOrWhiteSpace(animation) && "Insert" != animation)
					{
						intervalTime.ShortenTime(Mathf.Max(intervalTime.totalTime - 5f, intervalTime.totalTime / 2.5f));
					}
					ChangeVcam(enumerable.First());
					rotateVelocity = Vector2.zero;
					zoomVelocity = 0f;
					resetTime = Time.time;
				}
			}
		}

		public CamUtl.VCam VCam(int index)
		{
			if (!vcamArray.IsIndexOutOfRangeOrNull(index))
			{
				return vcamArray[index];
			}
			return null;
		}

		public static void RotationModalMenu(TCamera tCamera, PointerEventData eventData)
		{
			RectTransform panelRT = ModalPanel(tCamera.gameObject, eventData);
			int num = 5;
			Vector2Int pos = new Vector2Int(num, -num);
			Vector2 maxSize = Vector2.zero;
			LimitButtons("Y");
			SpeedButtons("Y");
			LimitButtons("X");
			SpeedButtons("X");
			ModalPanelButtons modalPanelButtons = ((!ConfigManager.Config.privateUse) ? new ModalPanelButtons("Reset", panelRT, pos, "Reset") : new ModalPanelButtons("Preset", panelRT, pos, "Go Around(Speed 10)", "Reset"));
			modalPanelButtons.ChangeButtonSize(1, 70);
			maxSize = modalPanelButtons.MaxSize(maxSize);
			pos.y -= (int)modalPanelButtons.WholeRect().height;
			modalPanelButtons.OnClickAsObservable().Subscribe(delegate(string label)
			{
				if (!(label == "Go Around(Speed 10)"))
				{
					if (label == "Reset")
					{
						tCamera.rotationLimit = tCamera.initialSettings.rotationLimit;
						tCamera.rotationSpeed = tCamera.initialSettings.rotationSpeed;
					}
				}
				else
				{
					Array.ForEach(tCamera.vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = vc == tCamera.currentVcam;
					});
					tCamera.UpdateVcamAutoChangeList(null, change: false);
					tCamera.rotationLimit.y = 0f;
					tCamera.rotationSpeed.y = 10f;
				}
				ShowInfo();
			}).AddTo(panelRT);
			panelRT.sizeDelta = new Vector2Int((int)maxSize.x, (int)maxSize.y) + Vector2Int.one * num;
			void LimitButtons(string axis)
			{
				bool isAxisX = "X" == axis;
				string title = (isAxisX ? "Pitch" : "Yaw") + "(" + axis + ") Limit";
				ModalPanelButtons mpb = new ModalPanelButtons(title, panelRT, pos, 40, "0", "120", "90", "60", "45", "30", "15", "-5", "+5");
				mpb.AlignInGrid(6);
				(from value in tCamera.rotationLimitRP
					select (!isAxisX) ? value.y : value.x into value
					select $"{value:0}" into value
					select (!("0" == value)) ? value : "0(No Limit)").Subscribe(delegate(string value)
				{
					mpb?.SetTitleValue(value);
				}).AddTo(panelRT);
				maxSize = mpb.MaxSize(maxSize);
				pos.y -= (int)mpb.WholeRect().height;
				mpb.OnClickAsObservable().Subscribe(delegate(string label)
				{
					float num2 = 0f;
					switch (label)
					{
					case "+5":
					case "-5":
						num2 = (isAxisX ? tCamera.rotationLimit.x : tCamera.rotationLimit.y);
						num2 += 5f * (("+5" == label) ? 1f : (-1f));
						num2 = ((0f > num2) ? 355f : ((360f <= num2) ? 0f : num2));
						break;
					default:
						num2 = float.Parse(label);
						break;
					case "360":
					case "0":
						break;
					}
					if (isAxisX)
					{
						tCamera.rotationLimit.x = num2;
					}
					else
					{
						tCamera.rotationLimit.y = num2;
					}
					ShowInfo();
				}).AddTo(panelRT);
			}
			void ShowInfo()
			{
				string text = Utl.InfoString("Limit", $"{tCamera.rotationLimit}");
				text += Environment.NewLine;
				text += Utl.InfoString("Speed", $"{tCamera.rotationSpeed}");
				tCamera.ShowMessageMiddleCenter(text);
			}
			void SpeedButtons(string axis)
			{
				bool isAxisX = "X" == axis;
				string title = (isAxisX ? "Pitch" : "Yaw") + "(" + axis + ") Speed";
				ModalPanelButtons mpb = new ModalPanelButtons(title, panelRT, pos, 40, "0", "2.5", "5", "10", "15", "20");
				mpb.AlignInGrid(6);
				(from value in tCamera.rotationSpeedRP
					select (!isAxisX) ? value.y : value.x into value
					select $"{value:0.0}" into value
					select (!("0.0" == value)) ? value : "0.0(Stop)").Subscribe(delegate(string value)
				{
					mpb?.SetTitleValue(value);
				}).AddTo(panelRT);
				maxSize = mpb.MaxSize(maxSize);
				pos.y -= (int)mpb.WholeRect().height;
				mpb.OnClickAsObservable().Subscribe(delegate(string label)
				{
					if (isAxisX)
					{
						tCamera.rotationSpeed.x = float.Parse(label);
					}
					else
					{
						tCamera.rotationSpeed.y = float.Parse(label);
					}
					ShowInfo();
				}).AddTo(panelRT);
			}
		}

		public static void SettingsModalMenu(TCamera tCamera, PointerEventData eventData)
		{
			RectTransform rectTransform = ModalPanel(tCamera.gameObject, eventData);
			IObservable<Unit> source = rectTransform.GetOrAddComponent<EventTrigger>().UpdateAsObservable().ThrottleFirstFrame(10);
			int num = 5;
			Vector2Int pos = new Vector2Int(num, -num);
			Vector2 zero = Vector2.zero;
			string[] array = new string[6] { "Fix", "Face", "Face(Close-up)", "Bust", "Kokan", "Back" };
			if (MaleShader.CanToggleMaleShader)
			{
				array = array.Concat(new string[2] { "Pov(Eye)", "Pov(Dan)" }).ToArray();
			}
			ModalPanelButtons modalPanelButtons = new ModalPanelButtons("Preset", rectTransform, pos, array);
			modalPanelButtons.AlignInGrid(3);
			zero = modalPanelButtons.MaxSize(zero);
			pos.y -= (int)modalPanelButtons.WholeRect().height;
			modalPanelButtons.OnClickAsObservable().Subscribe(delegate(string label)
			{
				CamUtl.VCam vCam = tCamera.currentVcam;
				switch (label)
				{
				case "Fix":
					vCam.SetFollow(tCamera.girlInfo.waist_fix, GirlInfo.DisplayRange.UPPER1, Vector2.zero, CinemachineTransposer.BindingMode.LockToTargetNoRoll, 1f, vCam.includeAutoChange);
					break;
				case "Face":
				case "Face(Close-up)":
					vCam.SetFollow(tCamera.girlInfo.face_follow, ("Face" == label) ? GirlInfo.DisplayRange.UPPER2 : GirlInfo.DisplayRange.FACE, new Vector2(5f, 0f), CinemachineTransposer.BindingMode.LockToTarget, 1f, vCam.includeAutoChange);
					break;
				case "Bust":
					vCam.SetFollow(tCamera.girlInfo.chest_follow, GirlInfo.DisplayRange.BUST2, Vector2.zero, CinemachineTransposer.BindingMode.LockToTarget, 1f, vCam.includeAutoChange);
					break;
				case "Kokan":
					vCam.SetFollow(tCamera.girlInfo.spine_follow, GirlInfo.DisplayRange.KOKAN, new Vector2(25f, 0f), CinemachineTransposer.BindingMode.LockToTarget, 1f, vCam.includeAutoChange);
					break;
				case "Back":
					vCam.SetFollow(tCamera.girlInfo.spine_follow, GirlInfo.DisplayRange.KOKAN, new Vector2(40f, 180f), CinemachineTransposer.BindingMode.LockToTarget, 1f, vCam.includeAutoChange);
					break;
				case "Pov(Eye)":
					vCam.SetFollow(tCamera.girlInfo.povEye_follow, GirlInfo.DisplayRange.UPPER1, Vector2.zero, CinemachineTransposer.BindingMode.LockToTargetNoRoll, 1f, vCam.includeAutoChange);
					break;
				case "Pov(Dan)":
					vCam.SetFollow(tCamera.girlInfo.povDan_follow, GirlInfo.DisplayRange.KOKAN, Vector2.zero, CinemachineTransposer.BindingMode.LockToTargetNoRoll, 1f, vCam.includeAutoChange);
					break;
				}
				tCamera.ShowMessageMiddleCenter(Utl.InfoString("Preset", label));
			}).AddTo(rectTransform);
			Transform[] followsAndFixes = tCamera.girlInfo.FollowsAndFixes;
			string[] followsAndFixeNames = followsAndFixes.Select((Transform tr) => tCamera.girlInfo.TransformName(tr)).ToArray();
			ModalPanelButtons mpb = new ModalPanelButtons("Target", rectTransform, pos, followsAndFixeNames);
			mpb.AlignInGrid(3);
			zero = mpb.MaxSize(zero);
			pos.y -= (int)mpb.WholeRect().height;
			Transform follow = null;
			source.Where((Unit _) => tCamera.currentVcam?.virtualCamera?.Follow != follow).Subscribe(delegate
			{
				follow = tCamera.currentVcam?.virtualCamera?.Follow;
				mpb.SetTitleValue(tCamera.girlInfo.TransformName(follow));
			}).AddTo(rectTransform);
			mpb.OnClickAsObservable().Subscribe(delegate(string label)
			{
				int num2 = Array.FindIndex(followsAndFixeNames, (string nm) => label == nm);
				if (-1 < num2 && tCamera.currentVcam.virtualCamera.Follow != followsAndFixes[num2])
				{
					tCamera.currentVcam.SetFollow(followsAndFixes[num2]);
					tCamera.ShowMessageMiddleCenter(Utl.InfoString("Target", followsAndFixeNames[num2]));
				}
			}).AddTo(rectTransform);
			GirlInfo.DisplayRange[] ranges = Utl.EnumToList<GirlInfo.DisplayRange>().ToArray();
			string[] rangeNames = ranges.Select((GirlInfo.DisplayRange rg) => $"{rg}").ToArray();
			ModalPanelButtons mpb2 = new ModalPanelButtons("Range", rectTransform, pos, rangeNames);
			zero = mpb2.MaxSize(zero);
			pos.y -= (int)mpb2.WholeRect().height;
			GirlInfo.DisplayRange range = (GirlInfo.DisplayRange)(-1);
			(from _ in source
				where null != tCamera.currentVcam
				where tCamera.currentVcam.displayRange != range
				select _).Subscribe(delegate
			{
				range = tCamera.currentVcam.displayRange;
				mpb2.SetTitleValue($"{range}");
			}).AddTo(rectTransform);
			mpb2.OnClickAsObservable().Subscribe(delegate(string label)
			{
				int num2 = Array.FindIndex(rangeNames, (string nm) => label == nm);
				if (-1 < num2 && tCamera.currentVcam.displayRange != ranges[num2])
				{
					tCamera.currentVcam.SetTargets(ranges[num2]);
					tCamera.ShowMessageMiddleCenter(Utl.InfoString("Range", rangeNames[num2]));
				}
			}).AddTo(rectTransform);
			ModalPanelButtons mpb3 = new ModalPanelButtons("Bias", rectTransform, pos, "(0,0)", "(0,180)");
			zero = mpb3.MaxSize(zero);
			pos.y -= (int)mpb3.WholeRect().height;
			Vector2 bias = Vector2.one * 999f;
			(from _ in source
				where null != tCamera.currentVcam
				where tCamera.currentVcam.Bias != bias
				select _).Subscribe(delegate
			{
				bias = tCamera.currentVcam.Bias;
				mpb3.SetTitleValue(tCamera.currentVcam.Bias.ToString("0"));
			}).AddTo(rectTransform);
			mpb3.OnClickAsObservable().Subscribe(delegate(string label)
			{
				if (!(label == "(0,0)"))
				{
					if (label == "(0,180)")
					{
						tCamera.currentVcam.Bias = new Vector2(0f, 180f);
					}
				}
				else
				{
					tCamera.currentVcam.Bias = Vector2.zero;
				}
				tCamera.ShowMessageMiddleCenter(Utl.InfoString("Bias", tCamera.currentVcam.Bias.ToString("0")));
			}).AddTo(rectTransform);
			CinemachineTransposer.BindingMode[] modes = Utl.EnumToArray<CinemachineTransposer.BindingMode>();
			string[] modeNames = modes.Select((CinemachineTransposer.BindingMode mode) => $"{mode}").ToArray();
			ModalPanelButtons mpb4 = new ModalPanelButtons("BindingMode", rectTransform, pos, modeNames);
			mpb4.AlignInGrid(2);
			zero = mpb4.MaxSize(zero);
			pos.y -= (int)mpb4.WholeRect().height;
			CinemachineTransposer.BindingMode bindingMode = (CinemachineTransposer.BindingMode)(-1);
			(from _ in source
				where null != tCamera.currentVcam
				where tCamera.currentVcam.BindingMode != bindingMode
				select _).Subscribe(delegate
			{
				bindingMode = tCamera.currentVcam.BindingMode;
				mpb4.SetTitleValue($"{bindingMode}");
			}).AddTo(rectTransform);
			mpb4.OnClickAsObservable().Subscribe(delegate(string label)
			{
				int num2 = Array.FindIndex(modeNames, (string modeName) => label == modeName);
				if (-1 < num2 && null != tCamera.currentVcam && tCamera.currentVcam.BindingMode != modes[num2])
				{
					tCamera.currentVcam.BindingMode = modes[num2];
					tCamera.ShowMessageMiddleCenter(Utl.InfoString("BindingMode", $"{modes[num2]}"));
				}
			}).AddTo(rectTransform);
			string title = "FramingSize";
			Text text = ModalPanelButtons.LabelL(rectTransform.gameObject, title, pos);
			zero.y += text.rectTransform.rect.height;
			pos.y -= (int)text.rectTransform.rect.height;
			float framingSize = 0f;
			(from _ in source
				where null != tCamera.currentVcam
				select tCamera.currentVcam.GroupFramingSize into value
				where value != framingSize
				select value).Subscribe(delegate(float value)
			{
				framingSize = value;
				ModalPanelButtons.SetTitleValue(text, title, $"{framingSize}");
			}).AddTo(rectTransform);
			string title2 = "Auto Switch Count";
			Text text2 = ModalPanelButtons.LabelL(rectTransform.gameObject, title2, pos);
			zero.y += text2.rectTransform.rect.height;
			int count = 0;
			(from _ in source
				where tCamera.vcamArray != null
				select tCamera.vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange).Count() into value
				where value != count
				select value).Subscribe(delegate(int value)
			{
				count = value;
				ModalPanelButtons.SetTitleValue(text2, title2, $"{count}");
			}).AddTo(rectTransform);
			rectTransform.sizeDelta = new Vector2Int((int)zero.x, (int)zero.y) + Vector2Int.one * num;
		}

		public static void ResizeCameraModalMenu(TCamera tCamera, PointerEventData eventData)
		{
			RectTransform rectTransform = ModalPanel(tCamera.gameObject, eventData);
			int num = 5;
			Vector2Int pos = new Vector2Int(num, -num);
			Vector2 zero = Vector2.zero;
			ModalPanelButtons modalPanelButtons = new ModalPanelButtons("Arrange", rectTransform, pos, "Bring to Front", "Send to Back");
			zero = modalPanelButtons.MaxSize(zero);
			pos.y -= (int)modalPanelButtons.WholeRect().height;
			modalPanelButtons.OnClickAsObservable().Subscribe(delegate(string label)
			{
				if (!(label == "Bring to Front"))
				{
					if (label == "Send to Back")
					{
						TCameraBase.Inst?.SendToBack(tCamera);
					}
				}
				else
				{
					TCameraBase.Inst?.BringToFront(tCamera);
				}
				tCamera.ShowMessageMiddleCenter(label);
			}).AddTo(rectTransform);
			ModalPanelButtons modalPanelButtons2 = new ModalPanelButtons("Preset", rectTransform, pos, 50, "1/1", "1/2", "1/3", "1/4", "1/6", "1/8", "1/9", "1/10", "1/12", "1/15");
			zero = modalPanelButtons2.MaxSize(zero);
			pos.y -= (int)modalPanelButtons2.WholeRect().height;
			modalPanelButtons2.OnClickAsObservable().Subscribe(delegate(string label)
			{
				float num2 = int.Parse(label.Split('/').Last());
				if (0f < num2)
				{
					Rect zero2 = Rect.zero;
					float num3;
					float num4;
					if (num2 != 2f && num2 != 3f)
					{
						if (num2 != 6f && num2 != 8f && num2 != 10f)
						{
							if (num2 == 12f || num2 == 15f)
							{
								num3 = 1f / (num2 / 3f);
								num4 = 1f / 3f;
							}
							else
							{
								num3 = 1f / Mathf.Sqrt(num2);
								num4 = num3;
							}
						}
						else
						{
							num3 = 1f / (num2 / 2f);
							num4 = 0.5f;
						}
					}
					else
					{
						num3 = 1f / num2;
						num4 = 1f;
					}
					zero2 = (Def.Debug ? CamUtl.ExpandCameraRect(tCamera.camera.rect) : tCamera.camera.rect);
					zero2 = new Rect(zero2.x, zero2.y + (zero2.height - num4), num3, num4);
					if (Rect.zero != zero2)
					{
						tCamera.SetCameraRect(zero2);
						tCamera.ShowMessageMiddleCenter(Utl.InfoString("Preset Size", label));
					}
				}
			}).AddTo(rectTransform);
			ModalPanelButtons modalPanelButtons3 = new ModalPanelButtons("Width", rectTransform, pos, 50, "1/1", "1/2", "1/3", "1/4", "1/5", "3/4", "3/5", "2/5", "to 1/2");
			zero = modalPanelButtons3.MaxSize(zero);
			pos.y -= (int)modalPanelButtons3.WholeRect().height;
			modalPanelButtons3.OnClickAsObservable().Subscribe(delegate(string label)
			{
				float num2 = int.Parse(label.Split('/').Last());
				if (0f < num2)
				{
					Rect zero2 = Rect.zero;
					if (label == "to 1/2")
					{
						zero2 = tCamera.camera.rect;
						zero2 = new Rect(zero2.x, zero2.y, zero2.width / num2, zero2.height);
					}
					else
					{
						float num3 = int.Parse(label.Split('/').First());
						zero2 = (Def.Debug ? CamUtl.ExpandCameraRect(tCamera.camera.rect) : tCamera.camera.rect);
						zero2 = new Rect(zero2.x, zero2.y, num3 / num2, zero2.height);
					}
					if (Rect.zero != zero2)
					{
						tCamera.SetCameraRect(zero2, "to 1/2" != label);
						tCamera.ShowMessageMiddleCenter(Utl.InfoString("Width", label));
					}
				}
			}).AddTo(rectTransform);
			ModalPanelButtons modalPanelButtons4 = new ModalPanelButtons("Height", rectTransform, pos, 50, "1/1", "1/2", "1/3", "1/4", "1/5");
			zero = modalPanelButtons4.MaxSize(zero);
			pos.y -= (int)modalPanelButtons4.WholeRect().height;
			modalPanelButtons4.OnClickAsObservable().Subscribe(delegate(string label)
			{
				float num2 = int.Parse(label.Split('/').Last());
				if (0f < num2)
				{
					Rect rect = (Def.Debug ? CamUtl.ExpandCameraRect(tCamera.camera.rect) : tCamera.camera.rect);
					float num3 = 1f / num2;
					rect = new Rect(rect.x, rect.y + (rect.height - num3), rect.width, num3);
					if (Rect.zero != rect)
					{
						tCamera.SetCameraRect(rect);
						tCamera.ShowMessageMiddleCenter(Utl.InfoString("Height", label));
					}
				}
			}).AddTo(rectTransform);
			ModalPanelButtons modalPanelButtons5 = new ModalPanelButtons("Reset", rectTransform, pos, "Reset", "All Reset");
			zero = modalPanelButtons5.MaxSize(zero);
			modalPanelButtons5.OnClickAsObservable().Subscribe(delegate(string label)
			{
				if (!(label == "Reset"))
				{
					if (label == "All Reset")
					{
						TCameraBase.Inst?.AllResetCameraRect();
						NotificationCenter.ShowMessage("All Reset Camera Rect");
					}
				}
				else
				{
					tCamera.SetCameraRect(tCamera.initialSettings.cameraRect);
					tCamera.ShowMessageMiddleCenter(Utl.InfoString("Size", label));
				}
			}).AddTo(rectTransform);
			rectTransform.sizeDelta = new Vector2Int((int)zero.x, (int)zero.y) + Vector2Int.one * num;
		}

		private void MoveOrResizeCameraRectUI(Canvas cameraCanvas)
		{
			MoveOrResizeCameraRect moveOrResizeCameraRect = new MoveOrResizeCameraRect(this, AnchorPresets.HorStretchTop);
			moveOrResizeCameraRect.OnDragAsObservable().Subscribe(delegate(Vector2 screenPos)
			{
				float value = Mathf.Min(screenPos.x, Screen.width - camera.pixelWidth) / (float)Screen.width;
				float value2 = Mathf.Min(screenPos.y - (float)camera.pixelHeight, Screen.height - camera.pixelHeight) / (float)Screen.height;
				SetCameraRect(SnapMove(new Rect(Mathf.Clamp01(value), Mathf.Clamp01(value2), camera.rect.width, camera.rect.height)), shrink: false);
			}).AddTo(this);
			_ = Rect.zero;
			(from _ in moveOrResizeCameraRect.OnPointerLeftDoubleClickAsObservable()
				where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate
			{
				if (0.1f >= camera.depth)
				{
					TCameraBase.Inst?.BringToFront(this);
					ShowMessageMiddleCenter("Bring to Front");
				}
				else
				{
					TCameraBase.Inst?.SendToBack(this);
					ShowMessageMiddleCenter("Send to Back");
				}
			}).AddTo(this);
			(from _ in moveOrResizeCameraRect.OnPointerRightClickTopAsObservable()
				where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate(PointerEventData eventData)
			{
				ResizeCameraModalMenu(this, eventData);
			}).AddTo(this);
			float minLimit = (Def.Debug ? 50 : 150);
			new MoveOrResizeCameraRect(this, AnchorPresets.BottomRight).OnDragAsObservable().Subscribe(delegate(Vector2 screenPos)
			{
				float num = camera.rect.width;
				float num2 = camera.rect.height;
				if (screenPos.x > camera.pixelRect.x + minLimit)
				{
					num = (screenPos.x - camera.pixelRect.x) / (float)Screen.width;
				}
				if (screenPos.y < camera.pixelRect.y + (float)camera.pixelHeight - minLimit)
				{
					num2 = (camera.pixelRect.y + (float)camera.pixelHeight - screenPos.y) / (float)Screen.height;
				}
				if (camera.rect.width != num || camera.rect.height != num2)
				{
					SetCameraRect(SnapResize(new Rect(camera.rect.x, camera.rect.y + camera.rect.height - num2, Mathf.Clamp01(num), Mathf.Clamp01(num2))), shrink: false);
				}
			}).AddTo(this);
			new MoveOrResizeCameraRect(this, AnchorPresets.VertStretchRight).OnDragAsObservable().Subscribe(delegate(Vector2 screenPos)
			{
				if (screenPos.x > camera.pixelRect.x + minLimit)
				{
					float value = (screenPos.x - camera.pixelRect.x) / (float)Screen.width;
					SetCameraRect(SnapResize(new Rect(camera.rect.x, camera.rect.y, Mathf.Clamp01(value), camera.rect.height), left: false, top: false, right: true, bottom: false), shrink: false);
				}
			}).AddTo(this);
			new MoveOrResizeCameraRect(this, AnchorPresets.VertStretchLeft).OnDragAsObservable().Subscribe(delegate(Vector2 screenPos)
			{
				if (screenPos.x < camera.pixelRect.xMax - minLimit)
				{
					float num = (camera.pixelRect.xMax - screenPos.x) / (float)Screen.width;
					SetCameraRect(SnapResize(new Rect(camera.rect.x - (num - camera.rect.width), camera.rect.y, Mathf.Clamp01(num), camera.rect.height), left: true, top: false, right: false, bottom: false), shrink: false);
				}
			}).AddTo(this);
			new MoveOrResizeCameraRect(this, AnchorPresets.HorStretchBottom).OnDragAsObservable().Subscribe(delegate(Vector2 screenPos)
			{
				if (screenPos.y < camera.pixelRect.y + (float)camera.pixelHeight - minLimit)
				{
					float num = (camera.pixelRect.y + (float)camera.pixelHeight - screenPos.y) / (float)Screen.height;
					SetCameraRect(SnapResize(new Rect(camera.rect.x, camera.rect.y + camera.rect.height - num, camera.rect.width, Mathf.Clamp01(num)), left: false, top: false, right: false), shrink: false);
				}
			}).AddTo(this);
		}

		public static RectTransform ModalPanel(GameObject parentObj, PointerEventData eventData, string objName = "ModalPanel")
		{
			Canvas canvas = GVar.RootCanvas;
			new Subject<string>();
			UIParts.ExistAndDestroy(objName, canvas.transform);
			GameObject topObj = UICreator.CreateUIObject(objName, canvas.gameObject);
			topObj.GetComponent<RectTransform>().SetAnchor(AnchorPresets.StretchAll);
			parentObj.OnDestroyAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(topObj);
			Image image = UICreator.CreatePanel(topObj);
			GameObject gameObject = image.gameObject;
			(from _ in image.OnKeyDownAsObservable(KeyCode.Escape)
				select KeyCode.Escape).Do(delegate(KeyCode key)
			{
				UIUtl.DisableShortcutKeyInCurrentFrame(key);
			}).Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(image);
			gameObject.AddComponent<UI_NoControlCamera>();
			gameObject.AddComponent<UIParts.DragPanel>();
			RectTransform panelRT = gameObject.GetComponent<RectTransform>();
			panelRT.SetAnchor(AnchorPresets.TopLeft);
			panelRT.SetPivot(PivotPresets.TopLeft);
			panelRT.localPosition = UIParts.GetLocalPosition(canvas, eventData.position);
			panelRT.sizeDelta = Vector2.one * 200f;
			Button button = UIParts.CloseBox(gameObject);
			button.OnClickAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(topObj);
			}).AddTo(gameObject);
			RectTransform component = button.GetComponent<RectTransform>();
			component.SetAnchor(AnchorPresets.TopRight, -5, -5);
			component.SetPivot(PivotPresets.TopRight);
			Vector2 eventPos = eventData.position;
			RectTransform eventRT = eventData.pointerPress?.GetComponent<RectTransform>();
			panelRT.OnRectTransformDimensionsChangeAsObservable().Take(1).Subscribe(delegate
			{
				Rect rect = UIParts.CalcurateScreenSpaceRect(panelRT);
				if (canvas.pixelRect.xMax < rect.xMax)
				{
					panelRT.anchoredPosition += Vector2.left * ((rect.xMax - eventPos.x) / canvas.scaleFactor);
					if (null != eventRT && eventRT.rect.width == eventRT.rect.height && panelRT.rect.width > eventRT.rect.width)
					{
						panelRT.anchoredPosition += Vector2.left * eventRT.rect.width;
					}
				}
				if (0f > rect.yMin)
				{
					panelRT.anchoredPosition += Vector2.up * (Mathf.Abs(rect.yMin) / canvas.scaleFactor);
				}
			})
				.AddTo(panelRT);
			return panelRT;
		}

		private Rect SnapMove(Rect rect, bool horizontal = true, bool vertical = true)
		{
			if (!horizontal && !vertical)
			{
				return rect;
			}
			float snapLimit = 0.005f;
			if (horizontal)
			{
				float[] source = TCameraBase.TCameras.Where((TCamera tc) => null != tc && this != tc).SelectMany((TCamera tc) => new float[2]
				{
					tc.camera.rect.xMin,
					tc.camera.rect.xMax
				}).ToArray();
				float num = 0f;
				using (IEnumerator<float> enumerator = (from x in source
					where snapLimit > Mathf.Abs(x - rect.xMin)
					orderby Mathf.Abs(x - rect.xMin)
					select x).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current = enumerator.Current;
						num = Mathf.Abs(current - rect.xMin);
						rect.x = current;
					}
				}
				using (IEnumerator<float> enumerator = (from x in source
					where snapLimit > Mathf.Abs(x - rect.xMax)
					orderby Mathf.Abs(x - rect.xMax)
					select x).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current2 = enumerator.Current;
						if (0f == num || (0f < num && num > Mathf.Abs(current2 - rect.xMax)))
						{
							rect.x = current2 - rect.width;
						}
					}
				}
			}
			if (vertical)
			{
				float[] source2 = TCameraBase.TCameras.Where((TCamera tc) => null != tc && this != tc).SelectMany((TCamera tc) => new float[2]
				{
					tc.camera.rect.yMin,
					tc.camera.rect.yMax
				}).ToArray();
				float num2 = 0f;
				using (IEnumerator<float> enumerator = (from y in source2
					where snapLimit > Mathf.Abs(y - rect.yMin)
					orderby Mathf.Abs(y - rect.yMin)
					select y).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current3 = enumerator.Current;
						num2 = Mathf.Abs(current3 - rect.yMin);
						rect.y = current3;
					}
				}
				using (IEnumerator<float> enumerator = (from y in source2
					where snapLimit > Mathf.Abs(y - rect.yMax)
					orderby Mathf.Abs(y - rect.yMax)
					select y).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current4 = enumerator.Current;
						if (0f == num2 || (0f < num2 && num2 > Mathf.Abs(current4 - rect.yMax)))
						{
							rect.y = current4 - rect.height;
						}
					}
				}
			}
			return rect;
		}

		private Rect SnapResize(Rect rect, bool left = false, bool top = false, bool right = true, bool bottom = true)
		{
			if (!left && !top && !right && !bottom)
			{
				return rect;
			}
			float snapLimit = 0.005f;
			if (left)
			{
				using (IEnumerator<float> enumerator = (from x in TCameraBase.TCameras.Where((TCamera tc) => null != tc && this != tc).SelectMany((TCamera tc) => new float[2]
					{
						tc.camera.rect.xMin,
						tc.camera.rect.xMax
					})
					where snapLimit > Mathf.Abs(x - rect.xMin)
					orderby Mathf.Abs(x - rect.xMin)
					select x).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current = enumerator.Current;
						float num = rect.xMax - current;
						rect.x = rect.xMax - num;
						rect.width = num;
					}
				}
			}
			if (right)
			{
				using (IEnumerator<float> enumerator = (from x in TCameraBase.TCameras.Where((TCamera tc) => null != tc && this != tc).SelectMany((TCamera tc) => new float[2]
					{
						tc.camera.rect.xMin,
						tc.camera.rect.xMax
					})
					where snapLimit > Mathf.Abs(x - rect.xMax)
					orderby Mathf.Abs(x - rect.xMax)
					select x).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current2 = enumerator.Current;
						rect.width = current2 - rect.x;
					}
				}
			}
			if (top)
			{
				using (IEnumerator<float> enumerator = (from y in TCameraBase.TCameras.Where((TCamera tc) => null != tc && this != tc).SelectMany((TCamera tc) => new float[2]
					{
						tc.camera.rect.yMin,
						tc.camera.rect.yMax
					})
					where snapLimit > Mathf.Abs(y - rect.yMax)
					orderby Mathf.Abs(y - rect.yMax)
					select y).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current3 = enumerator.Current;
						rect.height = current3 - rect.y;
					}
				}
			}
			if (bottom)
			{
				using (IEnumerator<float> enumerator = (from y in TCameraBase.TCameras.Where((TCamera tc) => null != tc && this != tc).SelectMany((TCamera tc) => new float[2]
					{
						tc.camera.rect.yMin,
						tc.camera.rect.yMax
					})
					where snapLimit > Mathf.Abs(y - rect.yMin)
					orderby Mathf.Abs(y - rect.yMin)
					select y).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						float current4 = enumerator.Current;
						float num2 = rect.yMax - current4;
						rect.y = rect.yMax - num2;
						rect.height = num2;
					}
				}
			}
			return rect;
		}

		public void SetCameraRect(Rect rect, bool shrink = true)
		{
			rect.x = Mathf.Clamp01(rect.x);
			rect.y = Mathf.Clamp01(rect.y);
			rect.width = Mathf.Clamp01(rect.width);
			rect.height = Mathf.Clamp01(rect.height);
			if (1f < rect.xMax)
			{
				rect.x = 1f - rect.width;
			}
			if (1f < rect.yMax)
			{
				rect.y = 1f - rect.height;
			}
			if (Def.Debug & shrink)
			{
				rect = CamUtl.ShrinkCameraRect(rect);
			}
			camera.rect = rect;
			if (null != cameraCanvas?.worldCamera && cameraCanvas.worldCamera.rect != rect)
			{
				cameraCanvas.worldCamera.rect = rect;
			}
		}

		public void SetCameraDepth(float depth)
		{
			if (1f <= depth)
			{
				depth /= 10f;
			}
			camera.depth = depth;
			if (null != cameraCanvas?.worldCamera)
			{
				cameraCanvas.worldCamera.depth = depth + 0.01f;
			}
		}

		private void SetupCameraCoverPartner(Settings.CameraCoverPartnerMode mode)
		{
			cullingMaskControl.Show(Singleton<SharedData>.Instance.GirlInfos.Select((GirlInfo gi) => gi.layer).ToArray());
			if (!(null != GVar.HFlag) || 1 >= Singleton<SharedData>.Instance.GirlInfos.Length)
			{
				return;
			}
			switch (mode)
			{
			case Settings.CameraCoverPartnerMode.Show:
			case Settings.CameraCoverPartnerMode.Hide:
				CameraCoverPartner.Off(this);
				if (mode == Settings.CameraCoverPartnerMode.Show)
				{
					cullingMaskControl.Show(girlInfo.partnerLayer);
				}
				else
				{
					cullingMaskControl.Hide(girlInfo.partnerLayer);
				}
				break;
			case Settings.CameraCoverPartnerMode.Auto:
				CameraCoverPartner.On(this);
				break;
			}
		}

		private void OnDestroy()
		{
			showerNozokiDestroyed = true;
			if (showerNozokiClampSubscribed)
			{
				CinemachineCore.CameraUpdatedEvent.RemoveListener(OnShowerNozokiCameraUpdated);
				showerNozokiClampSubscribed = false;
				showerNozokiRoot = null;
			}
			SaveSettings();
			foreach (MaleShader.MaleObj item in maleObjs.Where((MaleShader.MaleObj obj) => null != obj.cloneObj))
			{
				UnityEngine.Object.Destroy(item.cloneObj);
			}
			Array.ForEach(vcamArray, delegate(CamUtl.VCam vcam)
			{
				UnityEngine.Object.Destroy(vcam);
			});
		}

		private static ActionGame.ActionMap ResolveActionMap()
		{
			ActionScene actionScene = SingletonInitializer<ActionScene>.instance;
			if (null != actionScene)
			{
				ActionGame.ActionMap map = actionScene.GetComponent<ActionGame.ActionMap>();
				if (null != map)
				{
					return map;
				}
				if (null != actionScene.Map)
				{
					return actionScene.Map;
				}
			}
			if (null != GVar.HSceneProc)
			{
				ActionGame.ActionMap map = GVar.HSceneProc.GetComponent<ActionGame.ActionMap>();
				if (null != map)
				{
					return map;
				}
				return HarmonyLib.Traverse.Create(GVar.HSceneProc).Field("map").GetValue<ActionGame.ActionMap>();
			}
			return null;
		}

		private void InitShowerNozokiClamp()
		{
			if (showerNozokiDestroyed || showerNozokiClampSubscribed || null == camera || null == GVar.HFlag || HFlag.EMode.peeping != GVar.HFlag.mode)
			{
				return;
			}
			if (TryActivateShowerNozokiClamp())
			{
				return;
			}
			ActionGame.ActionMap actionMap = ResolveActionMap();
			if (null != actionMap && !actionMap.isMapLoading && 15 != actionMap.no)
			{
				return;
			}
			if (showerNozokiRetryScheduled)
			{
				return;
			}
			showerNozokiRetryScheduled = true;
			UniTask.Void(async delegate
			{
				for (int i = 0; i < 120; i++)
				{
					await UniTask.Yield();
					if (showerNozokiDestroyed || null == this || null == camera || showerNozokiClampSubscribed || null == GVar.HFlag || HFlag.EMode.peeping != GVar.HFlag.mode)
					{
						return;
					}
					if (TryActivateShowerNozokiClamp())
					{
						return;
					}
					ActionGame.ActionMap currentMap = ResolveActionMap();
					if (null != currentMap && !currentMap.isMapLoading && 15 != currentMap.no)
					{
						return;
					}
				}
			});
		}

		private bool TryActivateShowerNozokiClamp()
		{
			ActionGame.ActionMap actionMap = ResolveActionMap();
			if (null == actionMap || actionMap.isMapLoading || 15 != actionMap.no || null == actionMap.mapRoot)
			{
				return false;
			}
			Transform root = actionMap.mapRoot.transform.Find("p_ks_r04_nozoki");
			if (null == root)
			{
				root = Array.Find(actionMap.mapRoot.GetComponentsInChildren<Transform>(true), (Transform t) => "p_ks_r04_nozoki" == t.name);
			}
			if (null == root || showerNozokiClampSubscribed)
			{
				return false;
			}
			CameraEffectorConfig effectorConfig = camera.GetComponent<CameraEffectorConfig>();
			if (null != effectorConfig)
			{
				effectorConfig.SetFog(false);
			}
			GlobalFog globalFog = camera.GetComponent<GlobalFog>();
			if (null != globalFog)
			{
				globalFog.enabled = false;
			}
			showerNozokiRoot = root;
			CinemachineCore.CameraUpdatedEvent.AddListener(OnShowerNozokiCameraUpdated);
			showerNozokiClampSubscribed = true;
			return true;
		}

		private bool TryGetShowerNozokiTargetWorldPos(out Vector3 targetWorld)
		{
			if (null != currentVcam && null != currentVcam.virtualCamera && null != currentVcam.virtualCamera.LookAt)
			{
				targetWorld = currentVcam.virtualCamera.LookAt.position;
				return true;
			}
			if (null != currentVcam && null != currentVcam.virtualCamera && null != currentVcam.virtualCamera.Follow)
			{
				targetWorld = currentVcam.virtualCamera.Follow.position;
				return true;
			}
			if (null != girlInfo && null != girlInfo.spine2)
			{
				targetWorld = girlInfo.spine2.position;
				return true;
			}
			if (null != girlInfo && null != girlInfo.root)
			{
				targetWorld = girlInfo.root.position + Vector3.up * 1.0f;
				return true;
			}
			targetWorld = Vector3.zero;
			return false;
		}

		private void OnShowerNozokiCameraUpdated(CinemachineBrain updatedBrain)
		{
			if (updatedBrain != brain || null == camera || null == showerNozokiRoot || null == GVar.HFlag || HFlag.EMode.peeping != GVar.HFlag.mode)
			{
				return;
			}
			if (0.05f < camera.nearClipPlane)
			{
				camera.nearClipPlane = 0.05f;
			}
			float margin = Mathf.Max(camera.nearClipPlane * 1.5f + 0.03f, 0.10f);
			Vector3 boxMin = ShowerNozokiInnerMin + new Vector3(margin, margin, margin);
			Vector3 boxMax = ShowerNozokiInnerMax - new Vector3(margin, margin, margin);
			if (boxMin.x >= boxMax.x || boxMin.y >= boxMax.y || boxMin.z >= boxMax.z)
			{
				return;
			}
			if (!TryGetShowerNozokiTargetWorldPos(out Vector3 targetWorld))
			{
				return;
			}
			Vector3 camWorld = camera.transform.position;
			Vector3 targetLocal = showerNozokiRoot.InverseTransformPoint(targetWorld);
			Vector3 camLocal = showerNozokiRoot.InverseTransformPoint(camWorld);
			Vector3 p0 = new Vector3(Mathf.Clamp(targetLocal.x, boxMin.x, boxMax.x), Mathf.Clamp(targetLocal.y, boxMin.y, boxMax.y), Mathf.Clamp(targetLocal.z, boxMin.z, boxMax.z));
			Vector3 delta = camLocal - p0;
			if (delta.sqrMagnitude < 1e-6f)
			{
				return;
			}
			float tHit = 1f;
			if (delta.x > 1e-6f)
			{
				tHit = Mathf.Min(tHit, (boxMax.x - p0.x) / delta.x);
			}
			else if (delta.x < -1e-6f)
			{
				tHit = Mathf.Min(tHit, (boxMin.x - p0.x) / delta.x);
			}
			if (delta.y > 1e-6f)
			{
				tHit = Mathf.Min(tHit, (boxMax.y - p0.y) / delta.y);
			}
			else if (delta.y < -1e-6f)
			{
				tHit = Mathf.Min(tHit, (boxMin.y - p0.y) / delta.y);
			}
			if (delta.z > 1e-6f)
			{
				tHit = Mathf.Min(tHit, (boxMax.z - p0.z) / delta.z);
			}
			else if (delta.z < -1e-6f)
			{
				tHit = Mathf.Min(tHit, (boxMin.z - p0.z) / delta.z);
			}
			tHit = Mathf.Clamp01(tHit);
			if (tHit >= 0.9999f)
			{
				return;
			}
			Vector3 clampedLocal = p0 + delta * tHit;
			clampedLocal = new Vector3(Mathf.Clamp(clampedLocal.x, boxMin.x, boxMax.x), Mathf.Clamp(clampedLocal.y, boxMin.y, boxMax.y), Mathf.Clamp(clampedLocal.z, boxMin.z, boxMax.z));
			Vector3 clampedWorld = showerNozokiRoot.TransformPoint(clampedLocal);
			float origDist = Vector3.Distance(targetWorld, camWorld);
			float clampedDist = Vector3.Distance(targetWorld, clampedWorld);
			camera.transform.position = clampedWorld;
			Vector3 lookDir = targetWorld - clampedWorld;
			if (lookDir.sqrMagnitude > 1e-6f)
			{
				Vector3 forward = lookDir.normalized;
				Vector3 up = Vector3.ProjectOnPlane(camera.transform.up, forward);
				if (up.sqrMagnitude < 1e-6f)
				{
					up = Vector3.ProjectOnPlane(Vector3.up, forward);
				}
				if (up.sqrMagnitude < 1e-6f)
				{
					up = Vector3.up;
				}
				camera.transform.rotation = Quaternion.LookRotation(forward, up.normalized);
			}
			float origFov = camera.fieldOfView;
			if (1f < origFov && origFov < 120f && origDist > clampedDist)
			{
				float ratio = Mathf.Clamp(origDist / Mathf.Max(clampedDist, 0.25f), 1f, 1.45f);
				float halfRad = origFov * 0.5f * Mathf.Deg2Rad;
				float compFov = 2f * Mathf.Atan(Mathf.Tan(halfRad) * ratio) * Mathf.Rad2Deg;
				camera.fieldOfView = Mathf.Clamp(compFov, origFov, Mathf.Max(origFov, 55f));
			}
		}

		private void ToggleCameraCoverPlayer(Settings settings = null)
		{
			CameraCoverPlayer cameraCoverPlayer = CameraCoverPlayer.Instance(this);
			CameraCoverPlayer.Toggle(this, maleLayer, maleObjs);
			if (null != cameraCoverPlayer)
			{
				return;
			}
			cameraCoverPlayer = CameraCoverPlayer.Instance(this);
			if (null == cameraCoverPlayer)
			{
				return;
			}
			cameraCoverPlayer.OnAnyHitAsObservable.Subscribe(delegate((MaleShader.Part part, int count)[] hits)
			{
				MaleShader ms = MaleShader.Inst;
				if (ms != null)
				{
					Array.ForEach(maleObjs, delegate(MaleShader.MaleObj mo)
					{
						int num = Array.FindIndex(hits, ((MaleShader.Part part, int count) h) => mo.part == h.part);
						ms.ChangeShader(mo, (-1 < num) ? hits[num].count : 0);
					});
				}
			}).AddTo(this);
		}

		private PresetType InitialPreset()
		{
			int girlsCount = Singleton<SharedData>.Instance.GirlInfos.Length;
			bool missionary = Missionary;
			PresetType presetType = PresetType.Std;
			switch (screenIndex)
			{
			case 2:
			case 3:
				switch (cameraIndex)
				{
				case 1:
					presetType = ((!MaleShader.CanToggleMaleShader) ? ((2 != screenIndex) ? PresetType.Fixed : presetType) : ((2 != screenIndex) ? PresetType.Pov_1 : (missionary ? PresetType.Fixed : presetType)));
					break;
				case 2:
					presetType = ((!MaleShader.CanToggleMaleShader) ? ((2 == screenIndex) ? PresetType.Fixed : presetType) : ((2 == screenIndex) ? PresetType.Pov_1 : (missionary ? PresetType.Fixed : presetType)));
					break;
				}
				Preset(presetType, init: true);
				if (PresetType.Pov_1 != presetType)
				{
					InitialAutoChange();
				}
				break;
			case 6:
				switch (cameraIndex)
				{
				case 1:
					presetType = PresetType.Fixed;
					Preset(presetType, init: true);
					break;
				case 2:
					presetType = PresetType.Face_2;
					Preset(presetType, init: true);
					break;
				case 3:
				{
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					CamUtl.VCam[] array = vcamArray;
					foreach (CamUtl.VCam vCam8 in array)
					{
						vCam8.includeAutoChange = girlInfo.spine_follow == vCam8.virtualCamera.Follow && GirlInfo.DisplayRange.MIDDLE == vCam8.displayRange;
						if (vCam8.includeAutoChange)
						{
							if (missionary && 0f < vCam8.Bias.y)
							{
								vCam8.includeAutoChange = false;
							}
							else
							{
								vCam8.Bias += new Vector2(10f, 0f);
							}
						}
						else if (girlInfo.povDan_follow == vCam8.virtualCamera.Follow)
						{
							vCam8.includeAutoChange = true;
						}
					}
					foreach (CamUtl.VCam item in vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange))
					{
						item.SetTargets(GirlInfo.DisplayRange.KOKAN);
						item.GroupFramingSize = 1f;
					}
					break;
				}
				}
				break;
			case 7:
				switch (cameraIndex)
				{
				case 1:
					presetType = PresetType.Fixed;
					Preset(presetType, init: true);
					InitialAutoChange();
					break;
				case 2:
				{
					if (1 < girlsCount)
					{
						presetType = (missionary ? PresetType.Fixed : PresetType.Std);
						Preset(presetType, init: true);
						InitialAutoChange();
						break;
					}
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.chest_follow == vc.virtualCamera.Follow;
					});
					CamUtl.VCam vCam7 = Array.Find(vcamArray, (CamUtl.VCam vc) => vc.includeAutoChange);
					if (null != vCam7)
					{
						vCam7.SetTargets(GirlInfo.DisplayRange.BUST1);
					}
					break;
				}
				case 3:
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.spine_follow == vc.virtualCamera.Follow && GirlInfo.DisplayRange.MIDDLE == vc.displayRange && ((1 < girlsCount) ? 0f : 180f) == vc.Bias.y;
					});
					break;
				case 4:
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.spine_follow == vc.virtualCamera.Follow && GirlInfo.DisplayRange.MIDDLE == vc.displayRange && 0f == vc.Bias.y;
					});
					break;
				}
				break;
			case 8:
			case 9:
				switch (cameraIndex)
				{
				case 1:
					presetType = ((9 == screenIndex) ? PresetType.Fixed_3 : PresetType.Fixed_2);
					Preset(presetType, init: true);
					InitialAutoChange();
					break;
				case 2:
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.face_follow == vc.virtualCamera.Follow && GirlInfo.DisplayRange.UPPER2 == vc.displayRange && CinemachineTransposer.BindingMode.LockToTarget == vc.BindingMode && 0f == vc.Bias.y;
					});
					break;
				case 3:
				{
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.chest_follow == vc.virtualCamera.Follow;
					});
					CamUtl.VCam vCam6 = Array.Find(vcamArray, (CamUtl.VCam vc) => vc.includeAutoChange);
					if (null != vCam6)
					{
						vCam6.SetTargets(GirlInfo.DisplayRange.BUST2);
						vCam6.GroupFramingSize = 1f;
					}
					rotationLimit.y = 30f;
					break;
				}
				case 4:
				{
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					CamUtl.VCam[] array = vcamArray;
					foreach (CamUtl.VCam vCam5 in array)
					{
						vCam5.includeAutoChange = girlInfo.spine_follow == vCam5.virtualCamera.Follow && GirlInfo.DisplayRange.MIDDLE == vCam5.displayRange;
						if (vCam5.includeAutoChange)
						{
							if (missionary && 0f < vCam5.Bias.y)
							{
								vCam5.includeAutoChange = false;
							}
							else
							{
								vCam5.Bias += new Vector2(10f, 0f);
							}
						}
						else if (girlInfo.povDan_follow == vCam5.virtualCamera.Follow)
						{
							vCam5.includeAutoChange = true;
						}
					}
					foreach (CamUtl.VCam item2 in vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange))
					{
						item2.SetTargets(GirlInfo.DisplayRange.KOKAN);
						item2.GroupFramingSize = 1f;
					}
					break;
				}
				}
				break;
			case 10:
				Utl.LogOutput($"rotationLimit({cameraIndex}): {rotationLimit}");
				switch (cameraIndex)
				{
				case 1:
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.face_follow == vc.virtualCamera.Follow && GirlInfo.DisplayRange.UPPER2 == vc.displayRange && CinemachineTransposer.BindingMode.LockToTarget == vc.BindingMode && 0f == vc.Bias.y;
					});
					break;
				case 2:
				{
					rotationLimit.y = 0f;
					rotationSpeed.y = 10f;
					presetType = PresetType.Fixed_3;
					Preset(presetType, init: true);
					CamUtl.VCam vCam4 = vcamArray[0];
					vCam4.Bias = new Vector2(-15f, vCam4.Bias.y);
					int[] ons2 = new int[1];
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = ons2.Contains(vc.index);
					});
					break;
				}
				case 5:
				{
					rotationLimit.y = 0f;
					rotationSpeed.y = 10f;
					presetType = PresetType.Fixed_3;
					Preset(presetType, init: true);
					CamUtl.VCam vCam3 = vcamArray[9];
					vCam3.Bias = new Vector2(45f, vCam3.Bias.y);
					vCam3.SetTargets(GirlInfo.DisplayRange.MIDDLE);
					int[] ons = new int[1] { 9 };
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = ons.Contains(vc.index);
					});
					break;
				}
				case 3:
				{
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
					{
						vc.includeAutoChange = girlInfo.chest_follow == vc.virtualCamera.Follow;
					});
					CamUtl.VCam vCam2 = Array.Find(vcamArray, (CamUtl.VCam vc) => vc.includeAutoChange);
					if (null != vCam2)
					{
						vCam2.SetTargets(GirlInfo.DisplayRange.BUST2);
						vCam2.GroupFramingSize = 1f;
					}
					rotationLimit.y = 30f;
					break;
				}
				case 4:
				{
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					CamUtl.VCam[] array = vcamArray;
					foreach (CamUtl.VCam vCam in array)
					{
						vCam.includeAutoChange = girlInfo.spine_follow == vCam.virtualCamera.Follow && GirlInfo.DisplayRange.MIDDLE == vCam.displayRange;
						if (vCam.includeAutoChange)
						{
							if (missionary && 0f < vCam.Bias.y)
							{
								vCam.includeAutoChange = false;
							}
							else
							{
								vCam.Bias += new Vector2(10f, 0f);
							}
						}
						else if (girlInfo.povDan_follow == vCam.virtualCamera.Follow)
						{
							vCam.includeAutoChange = true;
						}
					}
					foreach (CamUtl.VCam item3 in vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange))
					{
						item3.SetTargets(GirlInfo.DisplayRange.KOKAN);
						item3.GroupFramingSize = 1f;
					}
					break;
				}
				}
				break;
			default:
				switch (cameraIndex)
				{
				case 1:
					presetType = PresetType.Std;
					Preset(presetType, init: true);
					InitialAutoChange();
					break;
				case 2:
					if (1 < girlsCount)
					{
						presetType = PresetType.Std;
						Preset(presetType, init: true);
						InitialAutoChange();
					}
					else
					{
						presetType = PresetType.Fixed;
						Preset(presetType, init: true);
					}
					break;
				}
				break;
			}
			return presetType;
			void InitialAutoChange()
			{
				Array.ForEach(vcamArray, delegate(CamUtl.VCam vc)
				{
					vc.includeAutoChange = 8 > vc.index;
				});
				vcamArray[6].includeAutoChange = false;
			}
		}

		public PresetType Preset(PresetType presetType, bool init = false)
		{
			return Preset(presetType, init, Missionary || SidePosition, BackStyle);
		}

		public PresetType Preset(PresetType presetType, bool init, bool missionary, bool backStyle, bool inverse = false)
		{
			autoBindingMode = false;
			CinemachineVirtualCameraBase.BlendHint blendHint = CinemachineVirtualCameraBase.BlendHint.SphericalPosition;
			PresetInfo[] array = new PresetInfo[10]
			{
				new PresetInfo(girlInfo.face_follow, GirlInfo.DisplayRange.UPPER2, new Vector2(5f, 0f)),
				new PresetInfo(girlInfo.face_follow, GirlInfo.DisplayRange.UPPER2, new Vector2(5f, -35f)),
				new PresetInfo(girlInfo.face_follow, GirlInfo.DisplayRange.UPPER2, new Vector2(5f, 35f)),
				new PresetInfo(girlInfo.waist_fix, GirlInfo.DisplayRange.WHOLE, new Vector2(0f, BackStyle ? 180f : 0f)),
				new PresetInfo(girlInfo.waist_fix, GirlInfo.DisplayRange.UPPER2, new Vector2(0f, 90f * (BackStyle ? 1f : (-1f)))),
				new PresetInfo(girlInfo.face_follow, GirlInfo.DisplayRange.UPPER2, new Vector2(5f, 0f), CinemachineTransposer.BindingMode.LockToTarget),
				new PresetInfo(girlInfo.chest_follow, GirlInfo.DisplayRange.UPPER2, Vector2.zero),
				new PresetInfo(girlInfo.spine_follow, GirlInfo.DisplayRange.UPPER2, new Vector2(15f, 0f)),
				new PresetInfo(girlInfo.spine_follow, GirlInfo.DisplayRange.MIDDLE, new Vector2(15f, 0f)),
				new PresetInfo(girlInfo.spine_follow, GirlInfo.DisplayRange.MIDDLE, new Vector2(30f, 180f))
			};
			if (PresetType.Fixed == presetType)
			{
				int num = 5;
				foreach (int item in Enumerable.Range(0, num))
				{
					array[item].follow = girlInfo.waist_fix;
					array[item].range = GirlInfo.DisplayRange.UPPER2;
					float[] array2 = ((!missionary) ? new float[3] { 0f, 10f, 20f } : new float[3] { -50f, -40f, -30f });
					array[item].bias = new Vector2(array2[item % array2.Length], (item == 0) ? 0f : (360f / (float)(num - 1) * (float)item + ((2 == item) ? (-90f) : (-45f))));
					if (inverse)
					{
						array[item].bias.y *= -1f;
					}
					if (backStyle)
					{
						array[item].bias += new Vector2(0f, 180f);
					}
					array[item].blendHint = blendHint;
				}
			}
			else if (PresetType.Fixed_2 == presetType || PresetType.Fixed_3 == presetType)
			{
				int num2 = 6;
				foreach (int item2 in Enumerable.Range(0, num2))
				{
					array[item2].follow = girlInfo.waist_fix;
					array[item2].range = ((PresetType.Fixed_2 != presetType) ? GirlInfo.DisplayRange.UPPER1 : GirlInfo.DisplayRange.UPPER2);
					float[] array3 = ((!missionary) ? new float[3] { 0f, 10f, 20f } : new float[3] { -50f, -40f, -30f });
					array[item2].bias = new Vector2(array3[item2 % array3.Length], 45f * (float)item2 + ((num2 - 1 == item2) ? 90f : 0f));
					if (inverse)
					{
						array[item2].bias.y *= -1f;
					}
					if (backStyle)
					{
						array[item2].bias += new Vector2(0f, 180f);
					}
					array[item2].blendHint = blendHint;
				}
			}
			PresetInfo[] array4 = new PresetInfo[2]
			{
				new PresetInfo(girlInfo.povEye_follow ?? girlInfo.waist_fix, GirlInfo.DisplayRange.UPPER2, Vector2.zero),
				new PresetInfo(girlInfo.povDan_follow ?? girlInfo.waist_fix, GirlInfo.DisplayRange.UPPER2, new Vector2(15f, 0f))
			};
			array = ((!init || !presetType.Pov()) ? array.Concat(array4).ToArray() : array4.Concat(array).ToArray());
			foreach (int item3 in Enumerable.Range(0, vcamArray.Length))
			{
				CamUtl.VCam vCam = vcamArray[item3];
				bool flag = false;
				switch (presetType)
				{
				case PresetType.Face_1:
				case PresetType.Face_2:
					flag = (vCam.includeAutoChange = item3 == 0);
					if (!flag && !init)
					{
						continue;
					}
					if (PresetType.Face_2 == presetType)
					{
						array[item3].range = GirlInfo.DisplayRange.BUST1;
					}
					break;
				case PresetType.Pov_1:
				case PresetType.Pov_2:
					flag = girlInfo.Pov(array[item3].follow);
					if (!flag)
					{
						if (girlInfo.spine_follow == array[item3].follow && new GirlInfo.DisplayRange[2]
						{
							GirlInfo.DisplayRange.UPPER2,
							GirlInfo.DisplayRange.MIDDLE
						}.Contains(array[item3].range) && 0f == array[item3].bias.y)
						{
							flag = true;
						}
						else if (girlInfo.chest_follow == array[item3].follow && new GirlInfo.DisplayRange[1] { GirlInfo.DisplayRange.UPPER2 }.Contains(array[item3].range) && Vector2.zero == array[item3].bias)
						{
							flag = true;
						}
					}
					vCam.includeAutoChange = flag;
					if (!flag && !init)
					{
						continue;
					}
					break;
				default:
					flag = vcamArray.Length / 2 > item3;
					break;
				}
				if (array.Length > item3)
				{
					CinemachineTransposer.BindingMode bindingMode = array[item3].bindingMode;
					if (CinemachineTransposer.BindingMode.LockToTargetNoRoll == bindingMode)
					{
						bindingMode = vCam.InitialBindingMode(array[item3].follow, array[item3].range, missionary);
					}
					float groupFramingSize = ((!vCam.IsPov(array[item3].follow)) ? CamUtl.VCam.CalcGroupFramingSize(array[item3].range) : ((girlInfo.povDan_follow == array[item3].follow) ? 0.65f : 0.75f));
					vCam.SetFollow(array[item3].follow, array[item3].range, array[item3].bias, bindingMode, groupFramingSize, init ? flag : vCam.includeAutoChange);
					vCam.virtualCamera.m_Transitions.m_BlendHint = array[item3].blendHint;
				}
			}
			UpdateVcamAutoChangeList();
			return presetType;
		}

		private static void CreateBlockImage(TCamera tCamera)
		{
			Image blockImage = UICreator.CreateImage(tCamera.cameraCanvas.gameObject, "BlockImage");
			blockImage.rectTransform.SetAnchor(AnchorPresets.StretchAll);
			blockImage.color = Color.black.ChangeAlpha(Def.Debug ? 0.6f : 0f);
			blockImage.gameObject.AddComponent<UI_NoControlCamera>();
			bool pointerOver = false;
			(from _ in (from _ in blockImage.OnKeyDownAsObservable(KeyCode.Alpha0)
					select KeyCode.Alpha0).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
				where Pause()
				select _).Subscribe(delegate
			{
				tCamera.BiasToZero();
			}).AddTo(blockImage);
			float threshold = 0.2f;
			float keyDownAt = 0f;
			KeyCode[] source = new KeyCode[4]
			{
				KeyCode.UpArrow,
				KeyCode.DownArrow,
				KeyCode.LeftArrow,
				KeyCode.RightArrow
			};
			(from _ in source.Select((KeyCode key) => from _ in blockImage.OnKeyDownAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Pause()
				select _).Subscribe(delegate
			{
				keyDownAt = Time.realtimeSinceStartup;
			}).AddTo(blockImage);
			(from item in (from keyCode in source.Select((KeyCode key) => from _ in blockImage.OnKeyUpAsObservable(key)
						select key).Merge().Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where Pause()
					select (keyCode: keyCode, duration: Time.realtimeSinceStartup - keyDownAt)).Do(delegate
				{
					keyDownAt = 0f;
				})
				where threshold > item.duration
				select item).Subscribe(delegate((KeyCode keyCode, float duration) item)
			{
				tCamera.ArrowRotation(step: true, item.keyCode);
			}).AddTo(blockImage);
			(from _ in source.Select((KeyCode key) => from _ in blockImage.OnKeyAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Pause()
				where 0f < keyDownAt
				select Time.realtimeSinceStartup - keyDownAt into duration
				where threshold < duration
				select duration).Subscribe(delegate
			{
				tCamera.ArrowRotation();
			}).AddTo(blockImage);
			(from _ in (from _ in blockImage.OnKeyDownAsObservable(KeyCode.S)
					select KeyCode.S).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where (null != tCamera?.currentVcam) & pointerOver
				select _).Subscribe(delegate
			{
				TCameraSettings.Toggle(tCamera);
			}).AddTo(blockImage);
			(from _ in (from _ in blockImage.OnKeyDownAsObservable(KeyCode.I)
					select KeyCode.I).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where (null != tCamera?.currentVcam) & pointerOver
				select _).Subscribe(delegate
			{
				ImportSettings.Toggle(tCamera);
			}).AddTo(blockImage);
			(from _ in (from _ in blockImage.OnKeyDownAsObservable(KeyCode.P)
					select KeyCode.P).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where (null != tCamera?.currentVcam) & pointerOver
				select _).Subscribe(delegate
			{
				tCamera.ChangeActionModes(ActionMode.AutoRotation, tCamera.ToggleActionModes(ActionMode.AutoSwitching));
			}).AddTo(blockImage);
			blockImage.OnPointerEnterAsObservable().Subscribe(delegate
			{
				pointerOver = true;
			}).AddTo(blockImage);
			blockImage.OnPointerExitAsObservable().Subscribe(delegate
			{
				pointerOver = false;
			}).AddTo(blockImage);
			(from _ in blockImage.OnDragAsObservable()
				where null != tCamera?.currentVcam
				select _).Subscribe(delegate(PointerEventData eventData)
			{
				float num = 0.5f;
				tCamera.currentVcam.Bias += new Vector2(eventData.delta.y * num, eventData.delta.x * num);
				tCamera.ShowMessageMiddleCenter($"{tCamera.currentVcam.Bias}");
			}).AddTo(blockImage);
			(from _ in blockImage.OnEndDragAsObservable()
				where null != tCamera?.currentVcam
				select _).Subscribe(delegate
			{
				Vector2 bias = tCamera.currentVcam.Bias;
				tCamera.currentVcam.Bias = new Vector2(Mathf.Round(bias.x), Mathf.Round(bias.y));
				tCamera.ShowMessageMiddleCenter($"{tCamera.currentVcam.Bias}");
			}).AddTo(blockImage);
			(from _ in blockImage.OnScrollAsObservable()
				where null != tCamera?.currentVcam
				select _).Subscribe(delegate(PointerEventData eventData)
			{
				float num = 0.05f;
				CamUtl.VCam vCam = tCamera.currentVcam;
				vCam.GroupFramingSize += eventData.scrollDelta.y * num;
				vCam.GroupFramingSize = Mathf.Round(vCam.GroupFramingSize * 100f / 5f) * 5f / 100f;
				tCamera.ShowMessageMiddleCenter($"{vCam.GroupFramingSize}");
			}).AddTo(blockImage);
			bool OpenSettings()
			{
				if (TCameraBase.TCameras != null)
				{
					return TCameraBase.TCameras.Any((TCamera tc) => null != TCameraSettings.Inst(tc));
				}
				return false;
			}
			bool Pause()
			{
				if ((null != tCamera?.currentVcam && !tCamera.actionModes[ActionMode.AutoSwitching] && !tCamera.actionModes[ActionMode.AutoRotation]) & pointerOver)
				{
					return !OpenSettings();
				}
				return false;
			}
		}

		public void BiasToZero()
		{
			CamUtl.VCam vCam = currentVcam;
			vCam.RotateBiasXSmooth(vCam.Bias.x, 0f);
			vCam.currentSettings.Bias.x = 0f;
			vCam.RotateBiasYSmooth(vCam.Bias.y, 0f);
			vCam.currentSettings.Bias.y = 0f;
		}

		public void ArrowRotation(bool step = false, KeyCode keyCode = KeyCode.None)
		{
			if (!step)
			{
				KeyCode[] array = new KeyCode[4]
				{
					KeyCode.UpArrow,
					KeyCode.DownArrow,
					KeyCode.LeftArrow,
					KeyCode.RightArrow
				};
				int num = Array.FindIndex(array, (KeyCode key) => Input.GetKey(key));
				if (0 > num)
				{
					return;
				}
				keyCode = array[num];
			}
			float num2 = 50f;
			CamUtl.VCam vCam = currentVcam;
			string message = null;
			if (KeyCode.UpArrow == keyCode || KeyCode.DownArrow == keyCode)
			{
				if (Input.GetKey(KeyCode.LeftControl))
				{
					float groupFramingSize = vCam.GroupFramingSize;
					float num3 = (step ? 5f : Time.deltaTime) * ((KeyCode.UpArrow == keyCode) ? 1f : (-1f));
					groupFramingSize = (step ? (Mathf.Round((groupFramingSize * 100f + num3) / 5f) * 5f / 100f) : (groupFramingSize + num3));
					vCam.GroupFramingSize = Mathf.Clamp(groupFramingSize, 0.1f, 4f);
					message = $"{vCam.GroupFramingSize}";
				}
				else
				{
					float num4 = (step ? 5f : (Time.deltaTime * num2)) * ((KeyCode.DownArrow == keyCode) ? 1f : (-1f));
					num4 *= ((0f > vCam.FollowOffset.z) ? (-1f) : 1f);
					num4 *= (Input.GetKey(KeyCode.LeftShift) ? 3f : 1f);
					vCam.Bias += new Vector2(num4, 0f);
					if (step)
					{
						vCam.Bias = new Vector2(Mathf.Round(vCam.Bias.x / 5f) * 5f, vCam.Bias.y);
					}
					message = $"{vCam.Bias}";
				}
			}
			else if (KeyCode.RightArrow == keyCode || KeyCode.LeftArrow == keyCode)
			{
				float num5 = (step ? 5f : (Time.deltaTime * num2)) * ((KeyCode.LeftArrow == keyCode) ? 1f : (-1f));
				num5 *= (Input.GetKey(KeyCode.LeftShift) ? 3f : 1f);
				vCam.Bias += new Vector2(0f, num5);
				if (step)
				{
					vCam.Bias = new Vector2(vCam.Bias.x, Mathf.Round(vCam.Bias.y / 5f) * 5f);
				}
				message = $"{vCam.Bias}";
			}
			ShowMessageMiddleCenter(message);
		}

		private static Text ShowLayoutNumber(Canvas cameraCanvas, string cameraName)
		{
			bool flag = !Def.Debug && false;
			if (Def.Debug)
			{
				Image image = UICreator.CreateImage(cameraCanvas.gameObject, "FillImage");
				image.rectTransform.SetAnchor(AnchorPresets.StretchAll);
				image.color = (flag ? ((Color)new Color32(126, 127, 128, byte.MaxValue)) : Color.gray.ChangeAlpha(0.5f));
				image.raycastTarget = false;
				if (flag)
				{
					image.rectTransform.SetAsLastSibling();
				}
				int num = (flag ? 16 : 2);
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
					RawImage rawImage = UICreator.CreateRawImage(cameraCanvas.gameObject, "Frame");
					rawImage.texture = texture2D;
					rawImage.raycastTarget = false;
					rawImage.rectTransform.sizeDelta = vector2Int;
					rawImage.color = (Color.gray / 2f).ChangeAlpha(1f);
					rawImage.rectTransform.SetAnchor(tuple.Item1);
					rawImage.rectTransform.SetPivot(tuple.Item2);
					if (flag)
					{
						rawImage.rectTransform.SetAsLastSibling();
					}
					else
					{
						rawImage.rectTransform.SetAsFirstSibling();
					}
				}
				if (!flag)
				{
					image.rectTransform.SetAsFirstSibling();
				}
			}
			Text text = Utl.CreateText(cameraCanvas.transform, "CameraCenterText", cameraName, 48, Color.white.ChangeAlpha(0.8f));
			text.rectTransform.SetAnchor(AnchorPresets.MiddleCenter);
			text.rectTransform.SetPivot(PivotPresets.MiddleCenter);
			text.alignment = TextAnchor.MiddleCenter;
			text.raycastTarget = false;
			text.GetOrAddComponent<Outline>();
			ContentSizeFitter orAddComponent = text.GetOrAddComponent<ContentSizeFitter>();
			orAddComponent.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			orAddComponent.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
			if (!flag)
			{
				text.CrossFadeAlpha(0f, 2f, ignoreTimeScale: true);
			}
			return text;
		}

		private void ShowMessageMiddleCenter(string message)
		{
			if (!string.IsNullOrWhiteSpace(message))
			{
				if (48 == middleCenterText.fontSize)
				{
					middleCenterText.fontSize = 32;
				}
				middleCenterText.text = message;
				middleCenterText.CrossFadeAlpha(0.8f, 0f, ignoreTimeScale: true);
				middleCenterText.CrossFadeAlpha(0f, 2f, ignoreTimeScale: true);
			}
		}

		private void StartCameraCoverMap(bool enabled = true)
		{
			if (!(null == GVar.HFlag))
			{
				if (null != cameraCoverMap)
				{
					cameraCoverMap.enabled = enabled;
				}
				else if (!(null == trackedPoint))
				{
					cameraCoverMap = camera.gameObject.AddComponent<CameraCoverMap>();
				}
			}
		}

		private void ChangeIntervalTime(float seconds = 0f)
		{
			if (0f < seconds)
			{
				intervalTime.ChangeIntervalTime(seconds);
			}
			brain.m_DefaultBlend.m_Time = ClampBlendTime(intervalTime.totalTime / 3f);
		}

		private float ClampBlendTime(float time)
		{
			return Mathf.Clamp(time, Mathf.Min(4f, intervalTime.totalTime), Mathf.Min(6f, intervalTime.totalTime));
		}

		public override string ToString()
		{
			return base.name ?? "";
		}

		private void CameraCutEvent(CinemachineBrain brain)
		{
			Utl.LogOutput("CameraCutEvent: " + ((null != prevVcam) ? prevVcam.name : "") + ", " + currentVcam.name);
		}

		private void CameraActivatedEvent(ICinemachineCamera liveCamera, ICinemachineCamera lastCamera)
		{
			ActivateTCamera().Forget();
		}

		private async UniTaskVoid ActivateTCamera()
		{
			if (brain.m_DefaultBlend.m_Style == CinemachineBlendDefinition.Style.Cut || !dampingFactorRangeEnabled)
			{
				return;
			}
			float timeLeft = brain.m_DefaultBlend.m_Time;
			if (0f >= timeLeft)
			{
				return;
			}
			do
			{
				timeLeft -= Time.deltaTime;
				float t = (brain.m_DefaultBlend.m_Time - timeLeft) / brain.m_DefaultBlend.m_Time;
				if (null != prevVcam)
				{
					float num = Mathf.Lerp(dampingFactorRange.MaxValue, dampingFactorRange.MinValue, t);
					if (null != prevVcam.orbitalTransposer)
					{
						prevVcam.orbitalTransposer.m_XDamping = num;
						prevVcam.orbitalTransposer.m_YDamping = num;
						prevVcam.orbitalTransposer.m_ZDamping = num;
						prevVcam.orbitalTransposer.m_YawDamping = num;
						prevVcam.orbitalTransposer.m_RollDamping = num;
						prevVcam.orbitalTransposer.m_PitchDamping = num;
					}
				}
				if (null != currentVcam)
				{
					float num2 = Mathf.Lerp(dampingFactorRange.MinValue, dampingFactorRange.MaxValue, t);
					if (null != currentVcam.orbitalTransposer)
					{
						currentVcam.orbitalTransposer.m_XDamping = num2;
						currentVcam.orbitalTransposer.m_YDamping = num2;
						currentVcam.orbitalTransposer.m_ZDamping = num2;
						currentVcam.orbitalTransposer.m_YawDamping = num2;
						currentVcam.orbitalTransposer.m_RollDamping = num2;
						currentVcam.orbitalTransposer.m_PitchDamping = num2;
					}
				}
				await UniTask.Yield();
			}
			while (0f < timeLeft);
		}

		public void SaveSettings()
		{
			semaphoreSaveSettings.Wait();
			try
			{
				new Settings(this).Save();
			}
			finally
			{
				semaphoreSaveSettings.Release();
			}
		}

		public void UpdateVcamAutoChangeList(CamUtl.VCam vCam = null, bool change = true)
		{
			CamUtl.VCam[] array = vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray();
			if (array.Length != 0)
			{
				randomVCam = new Utl.RandomSelectByIndex<CamUtl.VCam>(array, autoSwitchingMode);
				if (null != vCam && array.Contains(vCam))
				{
					randomVCam.Add(vCam);
				}
				else if (array.Contains(currentVcam))
				{
					randomVCam.Add(currentVcam);
				}
				else
				{
					randomVCam.Add(array[0]);
				}
				if (change)
				{
					ChangeVcam(randomVCam.Now);
				}
			}
		}

		public void ChangeVcam(CamUtl.VCam vCam)
		{
			changeCount++;
			prevVcam = currentVcam;
			currentVcam = vCam;
			CurrentVcamRP.Value = currentVcam;
			currentVcam.Bias = currentVcam.Bias;
			currentVcam.composer.m_GroupFramingSize = currentVcam.GroupFramingSize;
			Array.ForEach(vcamArray, delegate(CamUtl.VCam v)
			{
				v.virtualCamera.Priority = ((v.virtualCamera == vCam.virtualCamera) ? 11 : 10);
			});
			DepthOfField component = camera.gameObject.GetComponent<DepthOfField>();
			if ((bool)component)
			{
				component.focalTransform = vCam.virtualCamera.Follow;
			}
		}

		private static float CalcRotationAngle(float from, float baseBias, float followAngle, float speed, float limit, float startTime, ref float velocity, bool reverse = false)
		{
			float num = baseBias;
			float num2 = Mathf.Lerp(0f, 30f, speed / 50f);
			if (0f < limit)
			{
				float num3 = Time.time - startTime;
				num2 *= Mathf.Max(1f, 180f / limit) / 500f;
				num += Mathf.Sin((float)Math.PI * 2f * num2 * num3) * (reverse ? (-1f) : 1f) * limit;
			}
			else
			{
				num = from + 45f * Time.deltaTime * num2 * (float)((0f > baseBias) ? (-1) : ((!(0f > followAngle)) ? 1 : (-1))) * (reverse ? (-1f) : 1f);
			}
			return Utl.CollectAngle(Mathf.SmoothDampAngle(from, num, ref velocity, 2f));
		}

		public bool ToggleActionModes(ActionMode actionMode)
		{
			return ChangeActionModes(actionMode, !actionModes[actionMode]);
		}

		public bool ChangeActionModes(ActionMode actionMode, bool mode = true)
		{
			if (actionModes[actionMode] == mode)
			{
				return mode;
			}
			actionModes[actionMode] = mode;
			switch (actionMode)
			{
			case ActionMode.AutoSwitching:
				if (!actionModes[actionMode])
				{
					currentVcam.composer.m_GroupFramingSize = currentVcam.GroupFramingSize;
				}
				break;
			case ActionMode.AutoRotation:
				if (!actionModes[actionMode])
				{
					currentVcam.Bias = currentVcam.Bias;
				}
				break;
			}
			return actionModes[actionMode];
		}

		private void PictMenuItemSetupObserver(PictMenu pictMenu)
		{
			PictMenuItem pictMenuItem = pictMenu.Item(PictType.CANCEL);
			pictMenuItem?.SetInfoFunc((PictMenuItem _) => Utl.InfoString("Close", Name));
			pictMenuItem?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				if (1 < TCameraBase.TCameras.Length)
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}
				else
				{
					TCameraBase.AllCloseAsync().Forget();
				}
			}).AddTo(this);
			PictMenuItem pictMenuItem2 = pictMenu.Item(PictType.STOP);
			pictMenuItem2?.SetInfoFunc(delegate
			{
				string empty = string.Empty;
				empty = ((!actionModes[ActionMode.AutoSwitching]) ? (empty + Utl.InfoString("Auto Switch", value: false) + Environment.NewLine + Utl.InfoString("Interval", $"{intervalTime.totalTime:0.0}")) : (empty + Utl.InfoString("Auto Switch", value: true) + Environment.NewLine + Utl.InfoString("Left", $"{intervalTime.timeLeft:0.0}") + Environment.NewLine + Utl.InfoString("Interval", $"{intervalTime.totalTime:0.0}")));
				empty += Environment.NewLine;
				empty += RoundAxisInfo();
				_ = ConfigManager.Config.privateUse;
				return empty;
			});
			pictMenuItem2?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				if (Input.GetKey(KeyCode.LeftShift))
				{
					bool mode = !actionModes[ActionMode.AutoSwitching];
					Array.ForEach(TCameraBase.TCameras, delegate(TCamera tc)
					{
						tc.ChangeActionModes(ActionMode.AutoRotation, tc.ChangeActionModes(ActionMode.AutoSwitching, mode));
					});
				}
				else
				{
					ChangeActionModes(ActionMode.AutoRotation, ToggleActionModes(ActionMode.AutoSwitching));
				}
			}).AddTo(this);
			PictMenuItem pictMenuItem3 = pictMenu.Item(PictType.ROUND_AXIS);
			pictMenuItem3?.SetInfoFunc((PictMenuItem _) => RoundAxisInfo() + Environment.NewLine + Utl.InfoString("Limit", $"{rotationLimit}") + Environment.NewLine + Utl.InfoString("Speed", $"{rotationSpeed}"));
			pictMenuItem3?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				ToggleActionModes(ActionMode.AutoRotation);
			}).AddTo(this);
			pictMenuItem3?.OnPointerRightClickTopRightAsObservable().Subscribe(delegate(PointerEventData eventData)
			{
				RotationModalMenu(this, eventData);
			}).AddTo(this);
			PictMenuItem pictMenuItem4 = pictMenu.Item(PictType.GEAR);
			pictMenuItem4?.SetInfoFunc((PictMenuItem _) => Info());
			pictMenuItem4?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				TCameraSettings.Toggle(this);
			}).AddTo(this);
			pictMenuItem4?.OnPointerRightClickTopRightAsObservable().Subscribe(delegate(PointerEventData eventData)
			{
				SettingsModalMenu(this, eventData);
			}).AddTo(this);
			PictMenuItem pictMenuItem5 = pictMenu.Item(PictType.IMPORT);
			pictMenuItem5?.SetInfoFunc((PictMenuItem _) => "Import Other Camera Settings");
			pictMenuItem5?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				ImportSettings.Toggle(this);
			}).AddTo(this);
			if (ConfigManager.Config.privateUse)
			{
				pictMenuItem5?.OnPointerRightClickTopRightAsObservable().Subscribe(delegate(PointerEventData eventData)
				{
					ImportSettingModalMenu(eventData);
				}).AddTo(this);
			}
			PictMenuItem pictMenuItem6 = pictMenu.Item(PictType.NEXT);
			pictMenuItem6?.SetInfoFunc((PictMenuItem _) => string.Concat(Utl.InfoString("Name", Name) + Environment.NewLine, Utl.InfoString("Rect", camera.pixelRect.ToString("0") ?? "")));
			pictMenuItem6?.OnPointerLeftClickTopRightAsObservable().Subscribe(delegate(PointerEventData eventData)
			{
				RectTransform rectTransform = ModalPanel(base.gameObject, eventData);
				int num = 5;
				Vector2Int vector2Int = new Vector2Int(num, -num);
				Text text = ModalPanelButtons.LabelL(rectTransform.gameObject, "Layout", vector2Int);
				vector2Int.y -= (int)text.rectTransform.rect.height;
				Vector2Int vector2Int2 = new Vector2Int(128, 72);
				PictType[] obj = new PictType[13]
				{
					PictType.SCREEN01,
					PictType.SCREEN02,
					PictType.SCREEN03,
					PictType.NEXT,
					PictType.SCREEN04,
					PictType.SCREEN05,
					PictType.NEXT,
					PictType.SCREEN06,
					PictType.SCREEN07,
					PictType.NEXT,
					PictType.SCREEN08,
					PictType.SCREEN09,
					PictType.SCREEN10
				};
				float num2 = 0f;
				Color selectColor = Color.cyan.ChangeAlpha(0.7f);
				PictType[] array = obj;
				foreach (PictType pictType in array)
				{
					if (PictType.NEXT == pictType)
					{
						vector2Int.x = num;
						vector2Int.y -= vector2Int2.y + num;
					}
					else
					{
						Texture2D texture2D = new Texture2D(vector2Int2.x, vector2Int2.y);
						texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(pictType)));
						RawImage rawImage = UICreator.CreateRawImage(rectTransform.gameObject, $"Image_{pictType}");
						rawImage.texture = texture2D;
						rawImage.rectTransform.sizeDelta = vector2Int2;
						rawImage.rectTransform.SetAnchor(AnchorPresets.TopLeft);
						rawImage.rectTransform.SetPivot(PivotPresets.TopLeft);
						rawImage.rectTransform.anchoredPosition = vector2Int;
						vector2Int.x += vector2Int2.x + num;
						num2 = Mathf.Max(num2, vector2Int.x);
						int screenNumber = int.Parse($"{pictType}".Replace("SCREEN", ""));
						Color textColor = ((screenNumber == screenIndex) ? Color.blue : Color.white).ChangeAlpha(0.7f);
						Text text2 = Utl.CreateText(rawImage.transform, "ScreenNumber", $"{screenNumber}", 48, textColor);
						text2.rectTransform.SetAnchor(AnchorPresets.MiddleCenter);
						text2.rectTransform.SetPivot(PivotPresets.MiddleCenter);
						text2.alignment = TextAnchor.MiddleCenter;
						text2.raycastTarget = false;
						if (screenNumber != screenIndex)
						{
							rawImage.OnPointerEnterAsObservable().Subscribe(delegate
							{
								text2.color = selectColor;
							}).AddTo(rawImage);
							rawImage.OnPointerExitAsObservable().Subscribe(delegate
							{
								text2.color = textColor;
							}).AddTo(rawImage);
							Button button = rawImage.gameObject.AddComponent<Button>();
							button.OnClickAsObservable().Subscribe(delegate
							{
								TCameraBase.ReOpen(screenNumber);
							}).AddTo(button);
						}
					}
				}
				rectTransform.sizeDelta = new Vector2(num2, -vector2Int.y + vector2Int2.y + num);
			}).AddTo(this);
			PictMenuItem pictMenuItem7 = pictMenu.Item(PictType.HUMAN);
			pictMenuItem7?.SetInfoFunc(delegate
			{
				string text = "Male Display Settings";
				MaleShader.MaleObj[] array = maleObjs;
				foreach (MaleShader.MaleObj maleObj in array)
				{
					text += $"{Environment.NewLine}{maleObj.part}: ";
					text += string.Join(", ", from index in Enumerable.Range(0, maleObj.stateShaderTypes.Length)
						select Utl.InfoString($"{(MaleShader.ShaderType)index}", maleObj.stateShaderTypes[index]));
				}
				return text;
			});
			pictMenuItem7?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				MaleSettings.Toggle(this);
			}).AddTo(this);
			MaleShader.ShaderType[] shaderTypes = Utl.EnumToArray<MaleShader.ShaderType>();
			pictMenuItem7?.OnPointerRightClickTopRightAsObservable().Subscribe(delegate(PointerEventData eventData)
			{
				RectTransform rectTransform = ModalPanel(base.gameObject, eventData);
				int num = 5;
				Vector2Int pos = new Vector2Int(num, -num);
				Vector2 zero = Vector2.zero;
				string[] names = shaderTypes.Select((MaleShader.ShaderType st) => $"{st}").ToArray();
				ModalPanelButtons modalPanelButtons = new ModalPanelButtons($"Shader Type({MaleShader.Part.DAN})", rectTransform, pos, names);
				zero = modalPanelButtons.MaxSize(zero);
				pos.y -= (int)modalPanelButtons.WholeRect().height;
				modalPanelButtons.OnClickAsObservable().Subscribe(delegate(string label)
				{
					int num2 = Array.FindIndex(names, (string name) => label == name);
					if (-1 < num2)
					{
						MaleShader.MaleObj maleObj = Array.Find(maleObjs, (MaleShader.MaleObj mo) => MaleShader.Part.DAN == mo.part);
						switch (shaderTypes[num2])
						{
						case MaleShader.ShaderType.NORMAL:
							maleObj?.SetState(MaleShader.ShaderType.NORMAL, state: true);
							maleObj?.SetState(MaleShader.ShaderType.GOO, state: false);
							maleObj?.SetState(MaleShader.ShaderType.NONE, state: false);
							break;
						case MaleShader.ShaderType.GOO:
							maleObj?.SetState(MaleShader.ShaderType.NORMAL, state: true);
							maleObj?.SetState(MaleShader.ShaderType.GOO, state: true);
							maleObj?.SetState(MaleShader.ShaderType.NONE, state: false);
							break;
						case MaleShader.ShaderType.NONE:
							maleObj?.SetState(MaleShader.ShaderType.NORMAL, state: true);
							maleObj?.SetState(MaleShader.ShaderType.GOO, state: true);
							maleObj?.SetState(MaleShader.ShaderType.NONE, state: true);
							break;
						}
						if (maleObj != null)
						{
							ShowMessageMiddleCenter(Utl.InfoString($"Shader Type({MaleShader.Part.DAN})", $"{shaderTypes[num2]}"));
						}
					}
				}).AddTo(rectTransform);
				rectTransform.sizeDelta = new Vector2Int((int)zero.x, (int)zero.y) + Vector2Int.one * num;
			}).AddTo(this);
			pictMenu.Item(PictType.UP)?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				Vector3 vector = currentVcam.virtualCamera.Follow.position - camera.transform.position;
				Vector3 normalized = vector.normalized;
				Array.ForEach(Physics.SphereCastAll(new Ray(camera.transform.position, normalized), 1f, vector.magnitude, Utl.CullingMaskShow(0, Def.Layer.Map)), delegate(RaycastHit h)
				{
					h.collider.gameObject.layer = 2;
					Renderer component = h.collider.gameObject.GetComponent<Renderer>();
					if (null != component)
					{
						component.enabled = false;
					}
				});
				Array.ForEach(Physics.OverlapSphere(camera.transform.position, 0f, Utl.CullingMaskShow(0, Def.Layer.Map)), delegate(Collider h)
				{
					h.gameObject.layer = 2;
					Renderer component = h.gameObject.GetComponent<Renderer>();
					if (null != component)
					{
						component.enabled = false;
					}
				});
			}).AddTo(this);
			GirlInfo[] girlInfos = Singleton<SharedData>.Instance.GirlInfos;
			PictMenuItem pictMenuItem8 = pictMenu.Item(PictType.FEMALE);
			pictMenuItem8?.SetInfoFunc(delegate
			{
				string text = "Show/Hide partner";
				if (1 < girlInfos.Length)
				{
					text += Utl.InfoString("Mode", $"{Mode()}");
					text += Environment.NewLine;
					text = text + "(" + (cullingMaskControl.Stat(girlInfo.partnerLayer) ? Utl.Colored("Show") : "Hide") + ")";
					text += Environment.NewLine;
					CameraCoverPartner component = camera.gameObject.GetComponent<CameraCoverPartner>();
					text = text + "[Shift+]Hide partner between camera to heroine: " + ((!(null != component)) ? "OFF" : (component.enabled ? Utl.Colored("ON") : "OFF"));
				}
				return text;
			});
			pictMenuItem8?.OnPointerLeftClickAsObservable().Where((PointerEventData _) => 1 < girlInfos.Length).Subscribe(delegate
			{
				Settings.CameraCoverPartnerMode cameraCoverPartnerMode = Mode();
				switch (cameraCoverPartnerMode)
				{
				case Settings.CameraCoverPartnerMode.Show:
					cameraCoverPartnerMode = Settings.CameraCoverPartnerMode.Auto;
					break;
				case Settings.CameraCoverPartnerMode.Auto:
					cameraCoverPartnerMode = Settings.CameraCoverPartnerMode.Hide;
					break;
				case Settings.CameraCoverPartnerMode.Hide:
					cameraCoverPartnerMode = Settings.CameraCoverPartnerMode.Show;
					break;
				}
				switch (cameraCoverPartnerMode)
				{
				case Settings.CameraCoverPartnerMode.Show:
				case Settings.CameraCoverPartnerMode.Hide:
					CameraCoverPartner.Off(this);
					if (cameraCoverPartnerMode == Settings.CameraCoverPartnerMode.Show)
					{
						cullingMaskControl.Show(girlInfo.partnerLayer);
					}
					else
					{
						cullingMaskControl.Hide(girlInfo.partnerLayer);
					}
					break;
				case Settings.CameraCoverPartnerMode.Auto:
					CameraCoverPartner.On(this);
					break;
				}
			})
				.AddTo(this);
			if (1 < girlInfos.Length)
			{
				PictMenuItem pmi = pictMenu.Item(PictType.CHANGE);
				pmi?.SetInfoFunc(delegate
				{
					if (null != TCameraBase.SelectTargetFemalePanel.Inst)
					{
						return string.Empty;
					}
					string text = ((girlInfo.index == 0) ? girlInfos[1].charaName : girlInfos[0].charaName);
					return "Change Target to " + text + Environment.NewLine + "[Control+]Open Select Target Female Panel";
				});
				pmi?.OnPointerLeftClickAsObservable().Where((PointerEventData _) => 1 < girlInfos.Length && null == TCameraBase.SelectTargetFemalePanel.Inst).Subscribe(delegate
				{
					if (Input.GetKey(KeyCode.LeftControl))
					{
						TCameraBase.SelectTargetFemalePanel.Toggle(this);
					}
					else
					{
						TCameraBase.TargetFemales targetFemales = TCameraBase.TargetFemales.Load();
						targetFemales.AddOrUpdate(this, (girlInfo.index == 0) ? 1 : 0);
						targetFemales.Save();
						TCameraBase.ReOpen();
					}
				})
					.AddTo(this);
				TCameraBase.SelectTargetFemalePanel.StartCompleteAsObservable().Subscribe(delegate
				{
					pmi?.gameObject.SetActiveIfDifferent(active: false);
				}).AddTo(this);
				TCameraBase.SelectTargetFemalePanel.OnDestroyCompleteAsObservable().Subscribe(delegate
				{
					pmi?.gameObject.SetActiveIfDifferent(active: true);
				}).AddTo(this);
			}
			PictMenuItem pictMenuItem9 = pictMenu.Item(PictType.INVISIBLE);
			pictMenuItem9?.SetInfoFunc((PictMenuItem _) => Utl.InfoString("Hide obstruction between camera to subject", null != cameraCoverMap && cameraCoverMap.enabled));
			pictMenuItem9?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				bool flag = null != cameraCoverMap && cameraCoverMap.enabled;
				StartCameraCoverMap(!flag);
			}).AddTo(this);
			PictMenuItem pictMenuItem10 = pictMenu.Item(PictType.ORIENTATION);
			pictMenuItem10?.SetInfoFunc((PictMenuItem _) => "Toggle Camera Orientation");
			pictMenuItem10?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				CamUtl.VCam[] array = vcamArray;
				foreach (CamUtl.VCam vCam in array)
				{
					vCam.virtualCamera.m_Lens.Dutch = ((0f == vCam.virtualCamera.m_Lens.Dutch) ? (-90f) : 0f);
				}
			}).AddTo(this);
			PictMenuItem pictMenuItem11 = pictMenu.Item(PictType.RESET);
			pictMenuItem11?.SetInfoFunc((PictMenuItem _) => Utl.InfoString("Reset", $"{presetType}") + Environment.NewLine + "+Control: Force Missionary" + Environment.NewLine + "(+Shift: Inverse)");
			pictMenuItem11?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				bool flag = Input.GetKey(KeyCode.LeftControl) || Missionary;
				bool key = Input.GetKey(KeyCode.LeftShift);
				Preset(presetType, init: false, flag, BackStyle, key);
				string text = Utl.InfoString("Missionary", flag, $"{flag}", $"{flag}");
				text += Environment.NewLine;
				text += Utl.InfoString("Inverse", key, $"{key}", $"{key}");
				ShowMessageMiddleCenter(text);
			}).AddTo(this);
			PictMenuItem pictMenuItem12 = pictMenu.Item(PictType.DEG180);
			pictMenuItem12?.SetInfoFunc((PictMenuItem _) => "Round 180" + Environment.NewLine + "(+Control: Round 90)");
			pictMenuItem12?.OnPointerLeftClickAsObservable().Subscribe(delegate
			{
				bool key = Input.GetKey(KeyCode.LeftControl);
				foreach (CamUtl.VCam item in vcamArray.Where((CamUtl.VCam vcam) => girlInfo.waist_fix == vcam.virtualCamera.Follow))
				{
					item.Bias += new Vector2(0f, key ? 90f : 180f);
				}
			}).AddTo(this);
			PictMenuItem pictMenuItem13 = pictMenu.Item(PictType.LIGHT);
			pictMenuItem13?.SetInfoFunc(delegate
			{
				string text = Utl.InfoString("Toggle Camera Light", null != cameraLight && cameraLight.enabled);
				if (null != cameraLight)
				{
					text = text + Environment.NewLine + Utl.InfoString("Intensity", $"{cameraLight.intensity:0.0}");
					if (cameraLight.enabled && 1 < girlInfos.Length && cameraLight.enabled)
					{
						bool flag = Utl.CullingMaskStat(cameraLight.cullingMask, girlInfos[0].layer);
						bool flag2 = Utl.CullingMaskStat(cameraLight.cullingMask, girlInfos[1].layer);
						text = text + Environment.NewLine + "(" + girlInfos[0].charaName + ": " + (flag ? Utl.Colored("ON") : "OFF") + ", " + girlInfos[1].charaName + ": " + (flag2 ? Utl.Colored("ON") : "OFF") + ")";
					}
				}
				return text + Environment.NewLine + "(+Shift: All others OFF)";
			});
			pictMenuItem13?.OnPointerLeftClickAsObservable().Where((PointerEventData _) => null != cameraLight).Subscribe(delegate
			{
				if (Input.GetKey(KeyCode.LeftControl) && cameraLight.enabled)
				{
					if (0f >= cameraLight.intensity)
					{
						cameraLight.intensity = 1f;
					}
					else
					{
						cameraLight.intensity += (Input.GetKey(KeyCode.LeftShift) ? 0.1f : (-0.1f));
					}
					if (0f > cameraLight.intensity)
					{
						cameraLight.intensity = 0f;
					}
				}
				else if (Input.GetKey(KeyCode.LeftShift))
				{
					foreach (TCamera item2 in TCameraBase.TCameras.Where((TCamera tcam) => null != tcam.cameraLight))
					{
						item2.cameraLight.enabled = this == item2;
					}
				}
				else if (1 < girlInfos.Length)
				{
					Def.Layer layer = girlInfos[0].layer;
					Def.Layer layer2 = girlInfos[1].layer;
					if (!cameraLight.enabled)
					{
						cameraLight.enabled = !cameraLight.enabled;
						cameraLight.cullingMask = Utl.CullingMaskShow(cameraLight.cullingMask, layer, layer2);
					}
					else
					{
						bool flag = Utl.CullingMaskStat(cameraLight.cullingMask, layer);
						bool flag2 = Utl.CullingMaskStat(cameraLight.cullingMask, layer2);
						if (flag & flag2)
						{
							cameraLight.cullingMask = Utl.CullingMaskHide(cameraLight.cullingMask, layer2);
						}
						else if (flag)
						{
							cameraLight.cullingMask = Utl.CullingMaskShow(cameraLight.cullingMask, layer2);
							cameraLight.cullingMask = Utl.CullingMaskHide(cameraLight.cullingMask, layer);
						}
						else
						{
							cameraLight.enabled = !cameraLight.enabled;
							cameraLight.cullingMask = Utl.CullingMaskHide(cameraLight.cullingMask, layer, layer2);
						}
					}
				}
				else
				{
					cameraLight.enabled = !cameraLight.enabled;
				}
				ShowMessageMiddleCenter(Utl.InfoString("Light", cameraLight.enabled) + Environment.NewLine + Utl.InfoString("Intensity", $"{cameraLight.intensity:0.0}"));
			})
				.AddTo(this);
			string Info()
			{
				string text = Utl.InfoString("Target", girlInfo.TransformName(currentVcam?.virtualCamera?.Follow)) ?? "";
				text = text + Environment.NewLine + Utl.InfoString("Range", $"{currentVcam?.displayRange}");
				if (null != currentVcam?.orbitalTransposer)
				{
					text = text + Environment.NewLine + Utl.InfoString("Bias", $"{currentVcam.Bias}");
					text = text + Environment.NewLine + Utl.InfoString("BindingMode", $"{currentVcam.orbitalTransposer.m_BindingMode}");
					text = text + Environment.NewLine + Utl.InfoString("FramingSize", $"{currentVcam.GroupFramingSize}");
				}
				return text + Environment.NewLine + Utl.InfoString("Auto Switch Count", $"{vcamArray.Where((CamUtl.VCam vc) => vc.includeAutoChange).Count()}");
			}
			Settings.CameraCoverPartnerMode Mode()
			{
				CameraCoverPartner component = camera.gameObject.GetComponent<CameraCoverPartner>();
				if (null != component && component.active)
				{
					return Settings.CameraCoverPartnerMode.Auto;
				}
				if (cullingMaskControl.Stat(girlInfo.partnerLayer))
				{
					return Settings.CameraCoverPartnerMode.Show;
				}
				return Settings.CameraCoverPartnerMode.Hide;
			}
			string RoundAxisInfo()
			{
				if (actionModes[ActionMode.AutoRotation])
				{
					if (null != currentVcam.orbitalTransposer)
					{
						return Utl.InfoString("Rotation", value: true) + Environment.NewLine + Utl.InfoString("Bias", $"{new Vector2(currentVcam.rotationBiasX, currentVcam.orbitalTransposer.m_Heading.m_Bias):G3}") + Environment.NewLine + Utl.InfoString("Velocity", $"{rotateVelocity:G3}");
					}
					return Utl.InfoString("Rotation", value: true) + Environment.NewLine + Utl.InfoString("Bias", $"{new Vector2(currentVcam.rotationBiasX, 0f):G3}") + Environment.NewLine + Utl.InfoString("Velocity", $"{rotateVelocity:G3}");
				}
				return Utl.InfoString("Rotation", value: false);
			}
		}

		private bool ToggleNoise()
		{
			return ToggleNoise(!actionModes[ActionMode.CameraShake]);
		}

		private bool ToggleNoise(bool noise)
		{
			if (actionModes[ActionMode.CameraShake] == noise)
			{
				return noise;
			}
			actionModes[ActionMode.CameraShake] = noise;
			if (!actionModes[ActionMode.CameraShake])
			{
				currentVcam.noise.m_AmplitudeGain = 0f;
				currentVcam.noise.m_FrequencyGain = 0f;
			}
			return actionModes[ActionMode.CameraShake];
		}

		private async UniTaskVoid Noise(float amplitudeGain = 1f, float frequencyGain = 1f, int millisecondsDelay = 500)
		{
			if (!(await semaphore.WaitAsync(0)))
			{
				return;
			}
			try
			{
				currentVcam.noise.m_AmplitudeGain = amplitudeGain;
				currentVcam.noise.m_FrequencyGain = frequencyGain;
				await UniTask.Delay(millisecondsDelay);
				currentVcam.noise.m_AmplitudeGain = 0f;
				currentVcam.noise.m_FrequencyGain = 0f;
			}
			finally
			{
				semaphore.Release();
			}
		}

		private void OnGUI()
		{
			m_OnGUI_Subject.OnNext(Unit.Default);
		}

		private void DrawCurrentVCPoint()
		{
			Array.ForEach(currentVcam.targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
			{
				DrawLabelScreenPosition(camera, t.target.position, "▲", Color.white);
				string text3 = girlInfo.TransformName(t.target) ?? "";
				DrawLabelScreenPosition(camera, t.target.position, text3, Color.white);
			});
			DrawLabelScreenPosition(camera, currentVcam.composer.TrackedPoint, "●", Color.cyan, 16);
			string text = "TrackedPoint " + currentVcam.composer.TrackedPoint.ToString("0.00");
			DrawLabelScreenPosition(camera, currentVcam.composer.TrackedPoint, text, Color.cyan, 16);
			DrawLabelScreenPosition(camera, currentVcam.composer.FollowTargetPosition, "★", Color.red, 20);
			string text2 = girlInfo.TransformName(currentVcam.composer.FollowTarget) + " " + currentVcam.composer.FollowTargetPosition.ToString("0.00");
			text2 += $"{Environment.NewLine}{currentVcam.displayRange}";
			DrawLabelScreenPosition(camera, currentVcam.composer.FollowTargetPosition, text2, Color.red, 20);
		}

		public static void DrawLabelScreenPosition(Camera camera, Vector3 position, string text, Color color, int fontSize = 0)
		{
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(camera, position);
			vector.y = (float)Screen.height - vector.y;
			vector.y *= UIUtl.NativeScreenSize.y / (float)Screen.height;
			vector.x *= UIUtl.NativeScreenSize.x / (float)Screen.width;
			GUIStyle gUIStyle = ((0 < fontSize) ? new GUIStyle(GUI.skin.label) : GUI.skin.label);
			if (0 < fontSize)
			{
				gUIStyle.fontSize = fontSize;
			}
			Vector2 vector2 = gUIStyle.CalcSize(text);
			if (new string[3] { "●", "★", "▲" }.Contains(text))
			{
				vector.x -= vector2.x / 2f;
				vector.y -= vector2.y / 2f;
			}
			Matrix4x4 matrix = GUI.matrix;
			GUI.matrix = UIUtl.CurrentMatrix;
			UIUtl.DrawLabelWithOutline(new Rect(vector.x, vector.y, vector2.x * 2f, vector2.y), text, gUIStyle, color, Color.black);
			GUI.matrix = matrix;
		}

		private void ImportSettingModalMenu(PointerEventData eventData)
		{
			Settings[] settingsArray = (from settings in Settings.LoadAllSettings()
				where GVar.HFlag.mode == settings.eMode
				where screenIndex == settings.screenIndex
				orderby settings.dateModified descending
				select settings).ToArray();
			Settings[] groupArray = (from ga in settingsArray
				group ga by ga.animationFileName + "_" + ga.animationName into ga
				select ga.First()).ToArray();
			string[] animationNames = groupArray.Select((Settings ga) => ga.animationName).ToArray();
			RectTransform rectTransform = ModalPanel(base.gameObject, eventData);
			int num = 5;
			Vector2Int pos = new Vector2Int(num, -num);
			ModalPanelButtons modalPanelButtons = new ModalPanelButtons("Import Settings", rectTransform, pos, animationNames);
			modalPanelButtons.AlignInGrid(3);
			modalPanelButtons.OnClickAsObservable().Subscribe(delegate(string label)
			{
				int index = Array.IndexOf(animationNames, label);
				if (-1 < index)
				{
					TCamera[] tCameras = TCameraBase.TCameras;
					foreach (TCamera tCamera in tCameras)
					{
						Settings settings = Array.Find(settingsArray, (Settings st) => groupArray[index].animationFileName == st.animationFileName && groupArray[index].animationName == st.animationName && st.screenIndex == tCamera.screenIndex && st.cameraIndex == tCamera.cameraIndex);
						if (settings != null)
						{
							Settings.Reflect(settings, tCamera);
						}
					}
				}
			}).AddTo(rectTransform);
			rectTransform.sizeDelta = new Vector2Int((int)modalPanelButtons.WholeRect().max.x, (int)(modalPanelButtons.WholeRect().min.y * -1f)) + Vector2Int.one * num;
		}

		private static void ConfigAutoBindingMode(TCamera tCamera)
		{
			bool flag = false;
			UIUtl.HorizontalLine();
			bool flag2 = UIUtl.CheckBox(tCamera.autoBindingMode, "Auto BindingMode");
			if (tCamera.autoBindingMode != flag2)
			{
				tCamera.autoBindingMode = flag2;
				flag = true;
			}
			CinemachineTransposer.BindingMode[] array = new CinemachineTransposer.BindingMode[2]
			{
				CinemachineTransposer.BindingMode.LockToTargetNoRoll,
				CinemachineTransposer.BindingMode.LockToTargetWithWorldUp
			};
			int num = Array.IndexOf(array, tCamera.autoBindingModeValue);
			int num2 = UIUtl.ArrayToggle(array, (0 <= num) ? num : 0);
			if (num != num2)
			{
				tCamera.autoBindingModeValue = array[num2];
				flag = true;
			}
			if (flag && tCamera.autoBindingMode && tCamera.BindingMode != array[num2])
			{
				tCamera.BindingMode = array[num2];
			}
		}

		private static void SettingsWindowShortcutKey(UIUtl.GenericWindow window, TCamera tCamera)
		{
			(from _ in (from _ in window.OnKeyDownAsObservable(KeyCode.Alpha0)
					select KeyCode.Alpha0).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftControl)
				where Pause()
				select _).Subscribe(delegate
			{
				tCamera.BiasToZero();
			}).AddTo(window);
			(from _ in (from _ in window.OnKeyDownAsObservable(KeyCode.Alpha0)
					select KeyCode.Alpha0).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Input.GetKey(KeyCode.LeftControl)
				select _).Subscribe(delegate
			{
				tCamera.ChangeActionModes(ActionMode.AutoRotation, tCamera.ChangeActionModes(ActionMode.AutoSwitching, !tCamera.actionModes[ActionMode.AutoSwitching]));
			}).AddTo(window);
			(from _ in (from _ in window.OnKeyDownAsObservable(KeyCode.N)
					select KeyCode.N).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Pause()
				select _).Subscribe(delegate
			{
				int num = Array.IndexOf(tCamera.vcamArray, tCamera.currentVcam);
				num = ((tCamera.vcamArray.Length != ++num) ? num : 0);
				tCamera.ChangeVcam(tCamera.vcamArray[num]);
			}).AddTo(window);
			(from _ in (from _ in window.OnKeyDownAsObservable(KeyCode.P)
					select KeyCode.P).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Pause()
				select _).Subscribe(delegate
			{
				int num = Array.IndexOf(tCamera.vcamArray, tCamera.currentVcam);
				num = ((0 > --num) ? (tCamera.vcamArray.Length - 1) : num);
				tCamera.ChangeVcam(tCamera.vcamArray[num]);
			}).AddTo(window);
			(from _ in (from _ in window.OnKeyDownAsObservable(KeyCode.O)
					select KeyCode.O).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Pause()
				select _).Subscribe(delegate
			{
				CamUtl.VCam[] array = tCamera.vcamArray.Where((CamUtl.VCam v) => v.includeAutoChange).ToArray();
				if (1 < array.Length || !tCamera.currentVcam.includeAutoChange)
				{
					tCamera.currentVcam.includeAutoChange = !tCamera.currentVcam.includeAutoChange;
					tCamera.UpdateVcamAutoChangeList(null, change: false);
				}
			}).AddTo(window);
			(from _ in new KeyCode[2]
				{
					KeyCode.PageUp,
					KeyCode.PageDown
				}.Select((KeyCode key) => from _ in window.OnKeyDownAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where !Input.GetKey(KeyCode.LeftControl)
				where Pause()
				select _).Subscribe(delegate
			{
				Transform[] followsAndFixes = tCamera.girlInfo.FollowsAndFixes;
				CamUtl.VCam vCam = tCamera.currentVcam;
				int num = Array.IndexOf(followsAndFixes, vCam.virtualCamera.Follow);
				int num2 = num;
				num += (Input.GetKeyUp(KeyCode.PageDown) ? 1 : (-1));
				if (followsAndFixes.Length <= num)
				{
					num = 0;
				}
				else if (0 > num)
				{
					num = followsAndFixes.Length - 1;
				}
				if (num2 != num)
				{
					vCam.SetFollow(followsAndFixes[num]);
				}
			}).AddTo(window);
			(from _ in new KeyCode[2]
				{
					KeyCode.PageUp,
					KeyCode.PageDown
				}.Select((KeyCode key) => from _ in window.OnKeyDownAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where Input.GetKey(KeyCode.LeftControl)
				where Pause()
				select _).Subscribe(delegate
			{
				CamUtl.VCam vc = tCamera.currentVcam;
				List<GirlInfo.DisplayRange> list = Utl.EnumToList<GirlInfo.DisplayRange>();
				int num = list.FindIndex((GirlInfo.DisplayRange dr) => dr == vc.displayRange);
				num += (Input.GetKeyUp(KeyCode.PageDown) ? 1 : (-1));
				if (list.Count <= num)
				{
					num = 0;
				}
				else if (0 > num)
				{
					num = list.Count - 1;
				}
				GirlInfo.DisplayRange displayRange = list[num];
				if (vc.displayRange != displayRange)
				{
					vc.SetTargets(displayRange);
				}
			}).AddTo(window);
			CameraControl_Ver2 camCtrl = Camera.main.GetComponent<CameraControl_Ver2>();
			float threshold = 0.2f;
			float keyDownAt = 0f;
			KeyCode[] source = new KeyCode[4]
			{
				KeyCode.UpArrow,
				KeyCode.DownArrow,
				KeyCode.LeftArrow,
				KeyCode.RightArrow
			};
			(from _ in source.Select((KeyCode key) => from _ in window.OnKeyDownAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
					.Do(delegate
					{
						NoCtrlCondition();
					})
				where Pause()
				select _).Subscribe(delegate
			{
				keyDownAt = Time.realtimeSinceStartup;
			}).AddTo(window);
			(from item in (from keyCode in source.Select((KeyCode key) => from _ in window.OnKeyUpAsObservable(key)
						select key).Merge().Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
						.Do(delegate
						{
							NoCtrlCondition();
						})
					where Pause()
					select (keyCode: keyCode, duration: Time.realtimeSinceStartup - keyDownAt)).Do(delegate
				{
					keyDownAt = 0f;
				})
				where threshold > item.duration
				select item).Subscribe(delegate((KeyCode keyCode, float duration) item)
			{
				tCamera.ArrowRotation(step: true, item.keyCode);
			}).AddTo(window);
			(from _ in source.Select((KeyCode key) => from _ in window.OnKeyAsObservable(key)
					select key).Merge().Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
					.Do(delegate
					{
						NoCtrlCondition();
					})
				where Pause()
				where 0f < keyDownAt
				select Time.realtimeSinceStartup - keyDownAt into duration
				where threshold < duration
				select duration).Subscribe(delegate
			{
				tCamera.ArrowRotation();
			}).AddTo(window);
			void NoCtrlCondition()
			{
				if (null != camCtrl)
				{
					camCtrl.NoCtrlCondition = () => true;
				}
			}
			bool Pause()
			{
				if (null != tCamera && null != tCamera.currentVcam && !tCamera.actionModes[ActionMode.AutoSwitching])
				{
					return !tCamera.actionModes[ActionMode.AutoRotation];
				}
				return false;
			}
		}

		public void SetupCameraLight()
		{
			if (null == cameraLight)
			{
				cameraLight = camera.GetComponentInChildren<Light>(includeInactive: true);
			}
			if (!(null == cameraLight))
			{
				if (Def.Debug)
				{
					cameraLight.enabled = false;
					cameraLight.intensity = 0.7f;
				}
				else
				{
					int[] source = ((1 >= Singleton<SharedData>.Instance.GirlInfos.Length) ? new int[1] { (!new int[2] { 8, 9 }.Contains(screenIndex)) ? 1 : 2 } : new int[2] { 1, 2 });
					cameraLight.enabled = source.Contains(cameraIndex);
				}
				CameraLightMask();
			}
		}

		public void CameraLightMask()
		{
			if (!(null == cameraLight))
			{
				Light light = cameraLight;
				int cullingMask = cameraLight.cullingMask;
				Def.Layer[] obj = new Def.Layer[7]
				{
					Def.Layer.Default,
					Def.Layer.MALE02,
					Def.Layer.MALE01_CAM1,
					Def.Layer.MALE01_CAM2,
					Def.Layer.MALE01_CAM3,
					Def.Layer.MALE01_CAM4,
					Def.Layer.MALE01_CAM5
				};
				obj[0] = girlInfo.layer;
				light.cullingMask = Utl.CullingMaskShow(cullingMask, obj);
				if (!new int[2] { 4, 5 }.Contains(screenIndex))
				{
					cameraLight.cullingMask = Utl.CullingMaskHide(cameraLight.cullingMask, (Def.Layer.Chara == girlInfo.layer) ? Def.Layer.FEMALE02 : Def.Layer.Chara);
				}
			}
		}

		public static int LightMask(Light light)
		{
			return Utl.CullingMaskShow(light.cullingMask, Def.Layer.Chara, Def.Layer.FEMALE02, Def.Layer.MALE02, Def.Layer.MALE01_CAM1, Def.Layer.MALE01_CAM2, Def.Layer.MALE01_CAM3, Def.Layer.MALE01_CAM4, Def.Layer.MALE01_CAM5);
		}
	}
}
