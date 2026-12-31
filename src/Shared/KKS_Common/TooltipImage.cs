using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	internal class TooltipImage : MonoBehaviour
	{
		private static TooltipImage instance;

		private string imagePath;

		private RawImage rawImage;

		private Canvas parentCanvas;

		private Image panel;

		public static TooltipImage Instance => instance;

		public static TooltipImage Create()
		{
			return Utl.NewGameObject("TooltipImage", GVar.RootCanvas.transform, worldPositionStays: false).gameObject.AddComponent<TooltipImage>();
		}

		public TooltipImage()
		{
			imagePath = string.Empty;
			parentCanvas = GVar.RootCanvas;
		}

		private void Awake()
		{
			instance = this;
		}

		private void Start()
		{
			panel = UICreator.CreatePanel(base.gameObject);
			panel.GetComponent<Image>().color = Color.cyan;
			rawImage = UICreator.CreateRawImage(base.gameObject);
			rawImage.rectTransform.sizeDelta = new Vector2(192f, 192f);
			Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.rect.width, (int)rawImage.rectTransform.rect.height);
			texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.CLOSE)));
			rawImage.texture = texture2D;
			panel.rectTransform.sizeDelta = rawImage.rectTransform.sizeDelta + Vector2.one * 8f;
			HideTooltip();
		}

		public void ShowTooltip(string imagePath, Vector3 pos)
		{
			if (this.imagePath != imagePath)
			{
				this.imagePath = imagePath;
				if (!string.IsNullOrWhiteSpace(imagePath))
				{
					Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.rect.width, (int)rawImage.rectTransform.rect.height);
					texture2D.LoadImage(File.ReadAllBytes(imagePath));
					rawImage.texture = texture2D;
				}
			}
			UICreator.LeftTopPosition(panel.rectTransform, Vector2Int.CeilToInt(pos));
			panel.rectTransform.localPosition += Vector3.left * (panel.rectTransform.rect.width * 2f);
			panel.rectTransform.localPosition += Vector3.up * (panel.rectTransform.rect.height / 2f);
			rawImage.rectTransform.localPosition = panel.transform.localPosition;
			base.gameObject.SetActive(value: true);
		}

		public void HideTooltip()
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
