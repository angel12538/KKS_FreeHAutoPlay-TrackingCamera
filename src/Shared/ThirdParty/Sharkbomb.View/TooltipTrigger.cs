using UnityEngine;
using UnityEngine.EventSystems;

namespace Sharkbomb.View
{
	public class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		public string text;

		public void OnPointerEnter(PointerEventData eventData)
		{
			StartHover(new Vector3(base.transform.position.x - 18f, base.transform.position.y + 8f, 0f));
		}

		public void OnSelect(BaseEventData eventData)
		{
			StartHover(base.transform.position);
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
			TooltipView.Instance?.ShowTooltip(text, position);
		}

		private void StopHover()
		{
			TooltipView.Instance?.HideTooltip();
		}
	}
}
