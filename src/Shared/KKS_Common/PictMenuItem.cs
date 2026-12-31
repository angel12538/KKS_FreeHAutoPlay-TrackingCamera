using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KKS_Common
{
	public class PictMenuItem : MonoBehaviour
	{
		private RawImage pictImage;

		private Text infoText;

		private static readonly Color DefaultColor = new Color(Color.white.r, Color.white.g, Color.white.b, 0f);

		private float scale;

		private GameObject rootObj;

		private RectTransform rootRT;

		private bool pointerEnter;

		private Func<PictMenuItem, string> pictInfoFunc;

		private static readonly float imageAlpha = 0.5f;

		private CanvasGroup parentCG;

		private CanvasGroup infoTextCG;

		public PictType pictType { get; private set; }

		public Vector2 IconSize => pictImage.rectTransform.sizeDelta;

		public Vector2Int PositionRightTop => pictImage.rectTransform.PositionRightTop(scale);

		public Vector2Int PositionCenter => pictImage.rectTransform.PositionCenter(scale);

		public Vector3 Position
		{
			get
			{
				return rootRT.position;
			}
			set
			{
				rootRT.position = value;
			}
		}

		public RawImage PictImage => pictImage;

		public RectTransform ImageRect => pictImage.rectTransform;

		public bool Enable
		{
			get
			{
				if (!(null != pictImage))
				{
					return false;
				}
				return pictImage.enabled;
			}
			set
			{
				pictImage.enabled = value;
				infoText.enabled = value;
			}
		}

		public PictMenuItem()
		{
			pointerEnter = false;
			pictInfoFunc = null;
		}

		public PictMenuItem Initialize(PictType pictType, Rect frameRect, TextAnchor pivot = TextAnchor.UpperRight, int itemCount = 8, bool show = true)
		{
			this.pictType = pictType;
			parentCG = base.transform.parent.GetComponent<CanvasGroup>();
			Canvas componentInParent = GetComponentInParent<Canvas>();
			scale = componentInParent.scaleFactor;
			float num = 48f;
			Vector2 sizeDelta = new Vector2(num, num);
			rootObj = base.gameObject;
			rootRT = GetComponent<RectTransform>();
			rootRT.sizeDelta = sizeDelta;
			Texture2D texture2D = new Texture2D((int)sizeDelta.x, (int)sizeDelta.y);
			texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(this.pictType)));
			pictImage = UICreator.CreateRawImage(rootObj, $"{this.pictType}_Image");
			pictImage.texture = texture2D;
			pictImage.rectTransform.sizeDelta = sizeDelta;
			pictImage.color = DefaultColor.ChangeAlpha(imageAlpha);
			CamUtl.VerticalAlignment verticalAlignment = CamUtl.GetVerticalAlignment(pivot);
			CamUtl.HorizontalAlignment horizontalAlignment = CamUtl.GetHorizontalAlignment(pivot);
			pictImage.raycastTarget = true;
			pictImage.OnPointerEnterAsObservable().Subscribe(delegate
			{
				pointerEnter = true;
				ShowImage((PictType.CANCEL == pictType) ? Color.red : Color.cyan);
				ShowInfo();
			});
			pictImage.OnPointerExitAsObservable().Subscribe(delegate
			{
				pointerEnter = false;
				pictImage.color = DefaultColor.ChangeAlpha(imageAlpha);
				HideInfo();
				if (!GroupItems().Any((PictMenuItem item) => item.pointerEnter))
				{
					HideImage();
				}
			});
			infoText = Utl.CreateText(pictImage.transform, $"{this.pictType}_InfoText", string.Empty, 18, DefaultColor.ChangeAlpha(imageAlpha), (CamUtl.HorizontalAlignment.Center == horizontalAlignment) ? TextAnchor.LowerCenter : ((horizontalAlignment == CamUtl.HorizontalAlignment.Left) ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight));
			infoTextCG = infoText.gameObject.AddComponent<CanvasGroup>();
			if (CamUtl.HorizontalAlignment.Center == horizontalAlignment)
			{
				infoText.transform.localPosition += -new Vector3(0f, scale * rootRT.sizeDelta.x * 0.8f, 0f) * ((CamUtl.VerticalAlignment.Lower == verticalAlignment) ? (-1f) : 1f);
			}
			else
			{
				infoText.transform.localPosition += -new Vector3(scale * rootRT.sizeDelta.x * 0.8f, 0f, 0f) * ((horizontalAlignment == CamUtl.HorizontalAlignment.Left) ? (-1f) : 1f);
			}
			if (show)
			{
				ShowImage();
				HideImage(1.5f);
			}
			else
			{
				HideImage(0f);
			}
			return this;
		}

		public IObservable<PointerEventData> OnPointerLeftClickAsObservable()
		{
			return from eventData in pictImage.OnPointerClickAsObservable()
				where eventData.button == PointerEventData.InputButton.Left
				select eventData;
		}

		public IObservable<PointerEventData> OnPointerLeftClickTopRightAsObservable()
		{
			return OnPointerLeftClickAsObservable().Do(delegate(PointerEventData eventData)
			{
				eventData.position = UIParts.CalcurateScreenSpaceRect(pictImage.rectTransform).max;
			});
		}

		public IObservable<PointerEventData> OnPointerRightClickAsObservable()
		{
			return from eventData in pictImage.OnPointerClickAsObservable()
				where PointerEventData.InputButton.Right == eventData.button
				select eventData;
		}

		public IObservable<PointerEventData> OnPointerRightClickTopRightAsObservable()
		{
			return OnPointerRightClickAsObservable().Do(delegate(PointerEventData eventData)
			{
				eventData.position = UIParts.CalcurateScreenSpaceRect(pictImage.rectTransform).max;
			});
		}

		private void Start()
		{
			(from _ in this.UpdateAsObservable()
				where pointerEnter && pictInfoFunc != null
				select _).Subscribe(delegate
			{
				infoText.SetTextWithResize(pictInfoFunc(this));
			}).AddTo(this);
		}

		private void OnDisable()
		{
			pointerEnter = false;
			HideInfo();
			HideImage();
		}

		public void Click()
		{
			UIUtl.PointerClick(pictImage.gameObject);
		}

		public void SetInfoFunc(Func<PictMenuItem, string> func)
		{
			pictInfoFunc = func;
		}

		public void ChangeImage(PictType pictType)
		{
			Texture2D texture2D = new Texture2D((int)pictImage.rectTransform.sizeDelta.x, (int)pictImage.rectTransform.sizeDelta.y);
			texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(pictType)));
			pictImage.texture = texture2D;
		}

		public void ShowImage()
		{
			ShowImage(DefaultColor);
		}

		public void ShowImage(Color color)
		{
			if (!(null == pictImage) && !(null == parentCG))
			{
				pictImage.color = color.ChangeAlpha(imageAlpha);
				parentCG.alpha = 1f;
			}
		}

		public void HideImage(float seconds = 0.3f)
		{
			if (null == parentCG || 0f == parentCG.alpha)
			{
				return;
			}
			float alpha = (Def.Debug ? 0f : 0f);
			if (0f == seconds)
			{
				parentCG.alpha = alpha;
				return;
			}
			UniTask.Void(async delegate
			{
				float before = parentCG.alpha;
				float dt = 0f;
				while (1f > dt && null != parentCG)
				{
					if (GroupItems().Any((PictMenuItem pmi) => pmi.pointerEnter))
					{
						return;
					}
					dt += 1f / seconds * Time.deltaTime;
					parentCG.alpha = Mathf.Lerp(before, alpha, dt);
					await UniTask.Yield();
				}
				if (null != parentCG)
				{
					parentCG.alpha = alpha;
				}
			});
		}

		private void ShowInfo()
		{
			if (!(null == infoTextCG))
			{
				infoTextCG.alpha = 1f;
			}
		}

		private void HideInfo(float seconds = 0.3f)
		{
			if (null == infoTextCG)
			{
				return;
			}
			if (0f == seconds)
			{
				infoTextCG.alpha = 0f;
				return;
			}
			UniTask.Void(async delegate
			{
				float before = infoTextCG.alpha;
				float dt = 0f;
				while (1f > dt && null != infoTextCG)
				{
					if (pointerEnter)
					{
						return;
					}
					dt += 1f / seconds * Time.deltaTime;
					infoTextCG.alpha = Mathf.Lerp(before, 0f, dt);
					await UniTask.Yield();
				}
				if (null != infoTextCG)
				{
					infoTextCG.alpha = 0f;
				}
			});
		}

		private PictMenuItem[] GroupItems()
		{
			return base.transform.parent.GetComponentsInChildren<PictMenuItem>();
		}
	}
}
