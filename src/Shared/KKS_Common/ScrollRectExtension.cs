using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	public static class ScrollRectExtension
	{
		public static float ScrollToBeBottom(this ScrollRect scrollRect, GameObject go)
		{
			return ScrollToCore(scrollRect, go, 0f);
		}

		public static float ScrollToBeTop(this ScrollRect scrollRect, GameObject go)
		{
			return ScrollToCore(scrollRect, go, 1f);
		}

		public static float ScrollToCentering(this ScrollRect scrollRect, GameObject go, UICreator.LayoutGroupType type = UICreator.LayoutGroupType.Vertical)
		{
			if (UICreator.LayoutGroupType.Vertical == type)
			{
				return ScrollToCore(scrollRect, go, 0.5f);
			}
			return ScrollToCoreHorizontal(scrollRect, go, 0.5f);
		}

		private static float ScrollToCore(ScrollRect scrollRect, GameObject go, float align)
		{
			RectTransform component = go.transform.GetComponent<RectTransform>();
			float height = scrollRect.content.rect.height;
			float height2 = scrollRect.viewport.rect.height;
			if (height < height2)
			{
				return 0f;
			}
			float num = height + GetPosY(component) + component.rect.height * align;
			float num2 = height2 * align;
			float value = (num - num2) / (height - height2);
			return scrollRect.verticalNormalizedPosition = Mathf.Clamp01(value);
		}

		private static float GetPosY(RectTransform transform)
		{
			return transform.localPosition.y + transform.rect.y;
		}

		private static float ScrollToCoreHorizontal(ScrollRect scrollRect, GameObject go, float align)
		{
			RectTransform component = go.transform.GetComponent<RectTransform>();
			float width = scrollRect.content.rect.width;
			float width2 = scrollRect.viewport.rect.width;
			if (width < width2)
			{
				return 0f;
			}
			float num = GetPosX(component) + component.rect.width * align;
			float num2 = width2 * align;
			float value = (num - num2) / (width - width2);
			return scrollRect.horizontalNormalizedPosition = Mathf.Clamp01(value);
		}

		private static float GetPosX(RectTransform transform)
		{
			return transform.localPosition.x + transform.rect.x;
		}
	}
}
