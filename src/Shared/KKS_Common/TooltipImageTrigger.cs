using UnityEngine;
using UnityEngine.EventSystems;

namespace KKS_Common
{
	public class TooltipImageTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		private string imagePath;

		private RectTransform rectTransform;

		private Vector3 offset;

		public TooltipImageTrigger()
		{
			imagePath = string.Empty;
			rectTransform = GetComponent<RectTransform>();
			offset = Vector3.zero;
		}

		public TooltipImageTrigger Setup(string imagePath, Vector3 offset = default(Vector3))
		{
			this.imagePath = imagePath;
			this.offset = offset;
			return this;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			StartHover(UIParts.GetLeftTopScreenPosition(rectTransform, scale: true));
		}

		public void OnSelect(BaseEventData eventData)
		{
			StartHover(UIParts.GetLeftTopScreenPosition(rectTransform, scale: true));
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			StopHover();
		}

		public void OnDeselect(BaseEventData eventData)
		{
			StopHover();
		}

		private void StartHover(Vector3 position)
		{
			TooltipImage.Instance?.ShowTooltip(imagePath, position + offset);
		}

		private void StopHover()
		{
			TooltipImage.Instance?.HideTooltip();
		}
	}
}
