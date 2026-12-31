using UnityEngine;
using UnityEngine.UI;

namespace Sharkbomb.View
{
	public class TooltipView : MonoBehaviour
	{
		public Text tooltipText;

		private static TooltipView instance;

		public bool IsActive => base.gameObject.activeSelf;

		public static TooltipView Instance
		{
			get
			{
				if (instance == null)
				{
					instance = Object.FindObjectOfType<TooltipView>();
				}
				return instance;
			}
		}

		private void Awake()
		{
			instance = this;
			HideTooltip();
		}

		public void ShowTooltip(string text, Vector3 pos)
		{
			if (tooltipText.text != text)
			{
				tooltipText.text = text;
			}
			base.transform.position = pos;
			base.gameObject.SetActive(value: true);
		}

		public void HideTooltip()
		{
			base.gameObject.SetActive(value: false);
		}
	}
}
