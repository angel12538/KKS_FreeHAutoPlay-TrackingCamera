using System.Text;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KKS_Common
{
	public class DebugLogItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		[SerializeField]
		private RectTransform transformComponent;

		[SerializeField]
		private Image imageComponent;

		[SerializeField]
		private CanvasGroup canvasGroupComponent;

		[SerializeField]
		private Text logText;

		[SerializeField]
		private Image logTypeImage;

		[SerializeField]
		private GameObject logCountParent;

		[SerializeField]
		private Text logCountText;

		[SerializeField]
		private RectTransform copyLogButton;

		private DebugLogEntry logEntry;

		private DebugLogEntryTimestamp? logEntryTimestamp;

		private int entryIndex;

		private bool isExpanded;

		private Vector2 logTextOriginalPosition;

		private Vector2 logTextOriginalSize;

		private float copyLogButtonHeight;

		private DebugLogRecycledListView listView;

		private bool active;

		public RectTransform Transform => transformComponent;

		public Image Image => imageComponent;

		public CanvasGroup CanvasGroup => canvasGroupComponent;

		public DebugLogEntry Entry => logEntry;

		public DebugLogEntryTimestamp? Timestamp => logEntryTimestamp;

		public int Index => entryIndex;

		public bool Expanded => isExpanded;

		private DebugLogItem()
		{
			copyLogButtonHeight = 0f;
		}

		public DebugLogItem Setup()
		{
			transformComponent = GetComponent<RectTransform>();
			imageComponent = GetComponent<Image>();
			canvasGroupComponent = GetComponent<CanvasGroup>();
			logText = base.transform.Find("LogText")?.GetComponent<Text>();
			logTypeImage = base.transform.Find("LogType")?.GetComponent<Image>();
			logCountParent = base.transform.Find("LogCount")?.gameObject;
			logCountText = logCountParent?.GetComponentInChildren<Text>();
			copyLogButton = base.transform.Find("CopyLogButton")?.GetComponent<RectTransform>();
			copyLogButton.GetComponent<Button>().OnClickAsObservable().Subscribe(delegate
			{
				CopyLog();
			});
			return this;
		}

		public void Initialize(DebugLogRecycledListView listView)
		{
			Setup();
			this.listView = listView;
			logTextOriginalPosition = logText.rectTransform.anchoredPosition;
			logTextOriginalSize = logText.rectTransform.sizeDelta;
			copyLogButtonHeight = copyLogButton.anchoredPosition.y + copyLogButton.sizeDelta.y + 2f;
			active = true;
		}

		public static Color LogTypeColor(LogType logType)
		{
			switch (logType)
			{
			case LogType.Log:
				return new Color32(13, 84, 144, 48);
			case LogType.Warning:
				return new Color32(152, 116, 0, 48);
			default:
				return new Color32(144, 13, 13, 48);
			}
		}

		public void SetContent(DebugLogEntry logEntry, DebugLogEntryTimestamp? logEntryTimestamp, int entryIndex, bool isExpanded)
		{
			if (!active)
			{
				return;
			}
			this.logEntry = logEntry;
			this.logEntryTimestamp = logEntryTimestamp;
			this.entryIndex = entryIndex;
			this.isExpanded = isExpanded;
			Vector2 sizeDelta = transformComponent.sizeDelta;
			if (isExpanded)
			{
				logText.horizontalOverflow = HorizontalWrapMode.Wrap;
				sizeDelta.y = listView.SelectedItemHeight;
				if (!copyLogButton.gameObject.activeSelf)
				{
					copyLogButton.gameObject.SetActive(value: true);
					logText.rectTransform.anchoredPosition = new Vector2(logTextOriginalPosition.x, logTextOriginalPosition.y + copyLogButtonHeight * 0.5f);
					logText.rectTransform.sizeDelta = logTextOriginalSize - new Vector2(0f, copyLogButtonHeight);
				}
			}
			else
			{
				logText.horizontalOverflow = HorizontalWrapMode.Overflow;
				sizeDelta.y = listView.ItemHeight;
				if (copyLogButton.gameObject.activeSelf)
				{
					copyLogButton.gameObject.SetActive(value: false);
					logText.rectTransform.anchoredPosition = logTextOriginalPosition;
					logText.rectTransform.sizeDelta = logTextOriginalSize;
				}
			}
			transformComponent.sizeDelta = sizeDelta;
			SetText(logEntry, logEntryTimestamp, isExpanded);
			logTypeImage.sprite = logEntry.logTypeSpriteRepresentation;
			logTypeImage.color = LogTypeColor(logEntry.LogType);
		}

		public void ShowCount()
		{
			logCountText.text = logEntry.count.ToString();
			if (!logCountParent.activeSelf)
			{
				logCountParent.SetActive(value: true);
			}
		}

		public void HideCount()
		{
			if (logCountParent.activeSelf)
			{
				logCountParent.SetActive(value: false);
			}
		}

		public void UpdateTimestamp(DebugLogEntryTimestamp timestamp)
		{
			logEntryTimestamp = timestamp;
			if (isExpanded || listView.manager.alwaysDisplayTimestamps)
			{
				SetText(logEntry, timestamp, isExpanded);
			}
		}

		private void SetText(DebugLogEntry logEntry, DebugLogEntryTimestamp? logEntryTimestamp, bool isExpanded)
		{
			if (!active)
			{
				return;
			}
			if (!logEntryTimestamp.HasValue || (!isExpanded && !listView.manager.alwaysDisplayTimestamps))
			{
				logText.text = (isExpanded ? logEntry.ToString() : logEntry.logString);
				return;
			}
			StringBuilder sharedStringBuilder = listView.manager.sharedStringBuilder;
			sharedStringBuilder.Length = 0;
			if (isExpanded)
			{
				logEntryTimestamp.Value.AppendFullTimestamp(sharedStringBuilder);
				sharedStringBuilder.Append(": ").Append(logEntry.ToString());
			}
			else
			{
				logEntryTimestamp.Value.AppendTime(sharedStringBuilder);
				sharedStringBuilder.Append(" ").Append(logEntry.logString);
			}
			logText.text = sharedStringBuilder.ToString();
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			listView.OnLogItemClicked(this);
		}

		public void CopyLog()
		{
			string copyContent = GetCopyContent();
			if (!string.IsNullOrEmpty(copyContent))
			{
				GUIUtility.systemCopyBuffer = copyContent;
			}
		}

		internal string GetCopyContent()
		{
			if (!logEntryTimestamp.HasValue)
			{
				return logEntry.ToString();
			}
			StringBuilder sharedStringBuilder = listView.manager.sharedStringBuilder;
			sharedStringBuilder.Length = 0;
			logEntryTimestamp.Value.AppendFullTimestamp(sharedStringBuilder);
			sharedStringBuilder.Append(": ").Append(logEntry.ToString());
			return sharedStringBuilder.ToString();
		}

		public float CalculateExpandedHeight(DebugLogEntry logEntry, DebugLogEntryTimestamp? logEntryTimestamp)
		{
			string text = logText.text;
			HorizontalWrapMode horizontalOverflow = logText.horizontalOverflow;
			SetText(logEntry, logEntryTimestamp, isExpanded: true);
			logText.horizontalOverflow = HorizontalWrapMode.Wrap;
			float b = logText.preferredHeight + copyLogButtonHeight;
			logText.text = text;
			logText.horizontalOverflow = horizontalOverflow;
			return Mathf.Max(listView.ItemHeight, b);
		}

		public override string ToString()
		{
			return logEntry.ToString();
		}
	}
}
