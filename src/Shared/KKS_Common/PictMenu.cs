using System;
using System.Linq;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	public class PictMenu
	{
		private GameObject pmObj;

		public GameObject Obj => pmObj;

		public RectOffset Padding => pmObj.GetComponent<LayoutGroup>().padding;

		public RectTransform RectTransform => pmObj.GetComponent<RectTransform>();

		public PictMenuItem[] PictMenuItems => pmObj?.GetComponentsInChildren<PictMenuItem>();

		private PictMenu()
		{
		}

		public PictMenu(GameObject parentObj, string name, Canvas canvas, PictType[] pictTypes, AnchorPresets anchor = AnchorPresets.TopRight, bool show = false)
			: this()
		{
			pmObj = Create(name, canvas, pictTypes, anchor, show);
			parentObj.OnDestroyAsObservable().Subscribe(delegate
			{
				UnityEngine.Object.Destroy(pmObj);
			}).AddTo(pmObj);
		}

		private static GameObject Create(string name, Canvas canvas, PictType[] pictTypes, AnchorPresets anchor = AnchorPresets.TopRight, bool show = false)
		{
			GameObject gameObject = UICreator.CreateUIObject(string.IsNullOrWhiteSpace(name) ? "PictMenu" : name, canvas.gameObject);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			switch (anchor)
			{
			case AnchorPresets.TopLeft:
			case AnchorPresets.MiddleLeft:
			case AnchorPresets.BottomLeft:
				component.SetAnchor(AnchorPresets.VertStretchLeft);
				component.sizeDelta = new Vector2(48f, 0f);
				break;
			case AnchorPresets.TopRight:
			case AnchorPresets.MiddleRight:
			case AnchorPresets.BottomRight:
				component.SetAnchor(AnchorPresets.VertStretchRight);
				component.sizeDelta = new Vector2(48f, 0f);
				break;
			case AnchorPresets.TopCenter:
				component.SetAnchor(AnchorPresets.HorStretchTop);
				component.sizeDelta = new Vector2(0f, 48f);
				break;
			case AnchorPresets.MiddleCenter:
				component.SetAnchor(AnchorPresets.HorStretchMiddle);
				component.sizeDelta = new Vector2(0f, 48f);
				break;
			case AnchorPresets.BottonCenter:
				component.SetAnchor(AnchorPresets.HorStretchBottom);
				component.sizeDelta = new Vector2(0f, 48f);
				break;
			}
			component.SetPivot((PivotPresets)anchor);
			HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup = null;
			switch (anchor)
			{
			case AnchorPresets.TopLeft:
			case AnchorPresets.TopRight:
			case AnchorPresets.MiddleLeft:
			case AnchorPresets.MiddleRight:
			case AnchorPresets.BottomLeft:
			case AnchorPresets.BottomRight:
				horizontalOrVerticalLayoutGroup = gameObject.AddComponent<VerticalLayoutGroup>();
				break;
			case AnchorPresets.TopCenter:
			case AnchorPresets.MiddleCenter:
			case AnchorPresets.BottonCenter:
				horizontalOrVerticalLayoutGroup = gameObject.AddComponent<HorizontalLayoutGroup>();
				break;
			}
			horizontalOrVerticalLayoutGroup.childAlignment = (TextAnchor)anchor;
			horizontalOrVerticalLayoutGroup.childForceExpandWidth = false;
			horizontalOrVerticalLayoutGroup.childForceExpandHeight = false;
			gameObject.AddComponent<CanvasGroup>();
			foreach (PictType pictType in pictTypes)
			{
				PictMenuItem pictMenuItem = Utl.CreateUIElementRoot($"PictMenuItem_{pictType}", Vector2.zero, gameObject.transform, worldPositionStays: false).AddComponent<PictMenuItem>().Initialize(pictType, canvas.pixelRect, (TextAnchor)anchor, pictTypes.Length, show);
				pictMenuItem.GetComponent<RectTransform>().SetPivot((PivotPresets)anchor);
				RawImage pictImage = pictMenuItem.PictImage;
				float width = pictImage.rectTransform.rect.width;
				float height = pictImage.rectTransform.rect.height;
				float num = 0.1f;
				LayoutElement orAddComponent = pictMenuItem.GetOrAddComponent<LayoutElement>();
				orAddComponent.minWidth = width * num;
				orAddComponent.minHeight = height * num;
				orAddComponent.preferredWidth = width;
				orAddComponent.preferredHeight = height;
				AspectRatioFitter orAddComponent2 = pictMenuItem.GetOrAddComponent<AspectRatioFitter>();
				orAddComponent2.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
				orAddComponent2.aspectRatio = width / height;
				HorizontalOrVerticalLayoutGroup horizontalOrVerticalLayoutGroup2 = null;
				switch (anchor)
				{
				case AnchorPresets.TopLeft:
				case AnchorPresets.TopRight:
				case AnchorPresets.MiddleLeft:
				case AnchorPresets.MiddleRight:
				case AnchorPresets.BottomLeft:
				case AnchorPresets.BottomRight:
					horizontalOrVerticalLayoutGroup2 = pictMenuItem.GetOrAddComponent<HorizontalLayoutGroup>();
					break;
				case AnchorPresets.TopCenter:
				case AnchorPresets.MiddleCenter:
				case AnchorPresets.BottonCenter:
					horizontalOrVerticalLayoutGroup2 = pictMenuItem.GetOrAddComponent<VerticalLayoutGroup>();
					break;
				}
				horizontalOrVerticalLayoutGroup2.childAlignment = (TextAnchor)anchor;
				horizontalOrVerticalLayoutGroup2.childForceExpandWidth = false;
				horizontalOrVerticalLayoutGroup2.childForceExpandHeight = false;
				LayoutElement orAddComponent3 = pictImage.GetOrAddComponent<LayoutElement>();
				orAddComponent3.minWidth = width * num;
				orAddComponent3.minHeight = height * num;
				orAddComponent3.preferredWidth = width;
				orAddComponent3.preferredHeight = height;
				AspectRatioFitter orAddComponent4 = pictImage.GetOrAddComponent<AspectRatioFitter>();
				orAddComponent4.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
				orAddComponent4.aspectRatio = width / height;
			}
			LayoutRebuilder.MarkLayoutForRebuild(component);
			return gameObject;
		}

		public void AnchoredPosition(Vector3 delta)
		{
			RectTransform component = pmObj.GetComponent<RectTransform>();
			if (null != component)
			{
				component.anchoredPosition = delta;
			}
		}

		public void SetPadding(int left, int right, int top, int bottom)
		{
			LayoutGroup component = pmObj.GetComponent<LayoutGroup>();
			if (null != component)
			{
				component.padding = new RectOffset(left, right, top, bottom);
				component.CalculateLayoutInputHorizontal();
				component.CalculateLayoutInputVertical();
				component.SetLayoutHorizontal();
				component.SetLayoutVertical();
			}
		}

		public void SetActive(bool active)
		{
			if (pmObj.activeSelf != active)
			{
				pmObj.SetActive(active);
			}
		}

		public PictMenuItem Item(PictType pictType)
		{
			return Array.Find(PictMenuItems, (PictMenuItem pmi) => pictType == pmi.pictType);
		}

		public void Show()
		{
			SetActive(active: true);
			ShowImage();
			HideImage(1.5f);
		}

		public void Hide()
		{
			HideImage(0f);
			SetActive(active: false);
		}

		private void ShowImage()
		{
			PictMenuItem[] pictMenuItems = PictMenuItems;
			for (int i = 0; i < pictMenuItems.Length; i++)
			{
				pictMenuItems[i].ShowImage();
			}
		}

		private void HideImage(float seconds = 0.3f)
		{
			PictMenuItem[] pictMenuItems = PictMenuItems;
			for (int i = 0; i < pictMenuItems.Length; i++)
			{
				pictMenuItems[i].HideImage(seconds);
			}
		}

		public static void DrawRect(RectTransform rectTransform)
		{
			int num = 4;
			Vector2Int vector2Int = new Vector2Int(num, num);
			Texture2D texture2D = new Texture2D(vector2Int.x, vector2Int.y);
			texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.FILL)));
			AnchorPresets[] array = new AnchorPresets[4]
			{
				AnchorPresets.VertStretchLeft,
				AnchorPresets.HorStretchTop,
				AnchorPresets.VertStretchRight,
				AnchorPresets.HorStretchBottom
			};
			PivotPresets[] array2 = new PivotPresets[4]
			{
				PivotPresets.MiddleLeft,
				PivotPresets.TopCenter,
				PivotPresets.MiddleRight,
				PivotPresets.BottomCenter
			};
			foreach (int item in Enumerable.Range(0, array.Length))
			{
				RawImage rawImage = UICreator.CreateRawImage(rectTransform.gameObject, "RectLine");
				rawImage.texture = texture2D;
				rawImage.rectTransform.sizeDelta = new Vector2(num, num);
				rawImage.color = Color.yellow.ChangeAlpha(0.5f);
				rawImage.rectTransform.SetAnchor(array[item]);
				rawImage.rectTransform.SetPivot(array2[item]);
			}
		}
	}
}
