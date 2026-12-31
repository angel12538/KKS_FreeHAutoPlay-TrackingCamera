using System;
using System.Linq;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	public class LogText : MonoBehaviour
	{
		private Rect rect;

		private Text textKey;

		private Text textValue;

		private (string key, string value)[] logArray;

		private string parentName;

		private Transform parent;

		private Canvas canvas;

		private TextAnchor pivot;

		public LogText()
		{
			logArray = new(string, string)[0];
		}

		private LogText Initialize(Rect rect, TextAnchor pivot = TextAnchor.UpperLeft)
		{
			this.rect = rect;
			this.pivot = pivot;
			parentName = base.transform.parent.name;
			parent = base.transform.parent;
			canvas = GetComponentInParent<Canvas>();
			if (null == canvas)
			{
				canvas = canvas ?? GVar.RootCanvas;
				parent = canvas.transform;
			}
			return this;
		}

		public static LogText New(Rect rect, Transform parent, TextAnchor pivot = TextAnchor.UpperLeft)
		{
			return Utl.NewGameObject("LogText_" + parent.name, parent).AddComponent<LogText>().Initialize(rect, pivot);
		}

		private void Start()
		{
			int fontSize = 18;
			CamUtl.VerticalAlignment verticalAlignment = CamUtl.GetVerticalAlignment(pivot);
			TextAnchor anchor;
			switch (verticalAlignment)
			{
			case CamUtl.VerticalAlignment.Middle:
				anchor = TextAnchor.MiddleLeft;
				break;
			case CamUtl.VerticalAlignment.Lower:
				anchor = TextAnchor.LowerLeft;
				break;
			default:
				anchor = TextAnchor.UpperLeft;
				break;
			}
			textKey = Utl.CreateText(parent, "LogTextKey_" + parentName, string.Empty, fontSize, Color.gray.ChangeAlpha(0.2f), anchor);
			textValue = Utl.CreateText(parent, "LogTextValue_" + parentName, string.Empty, fontSize, Color.gray.ChangeAlpha(0.3f), anchor);
			if (!(null == textKey) && !(null == textValue))
			{
				float num;
				switch (verticalAlignment)
				{
				case CamUtl.VerticalAlignment.Middle:
					textKey.alignment = TextAnchor.MiddleRight;
					textValue.alignment = TextAnchor.MiddleLeft;
					num = rect.height / 2f;
					break;
				case CamUtl.VerticalAlignment.Lower:
					textKey.alignment = TextAnchor.LowerRight;
					textValue.alignment = TextAnchor.LowerLeft;
					num = 0f;
					break;
				default:
					textKey.alignment = TextAnchor.UpperRight;
					textValue.alignment = TextAnchor.UpperLeft;
					num = rect.height;
					break;
				}
				if (CamUtl.HorizontalAlignment.Center == CamUtl.GetHorizontalAlignment(pivot))
				{
					textKey.rectTransform.position = new Vector3(rect.width / 2f, rect.y + num, 0f);
				}
				else
				{
					textKey.rectTransform.position = new Vector3(rect.x, rect.y + num, 0f) + new Vector3(2f, 0f, 0f);
				}
				textValue.rectTransform.position = textKey.rectTransform.position;
				if (!Def.Debug)
				{
					Hide();
				}
				this.LateUpdateAsObservable().Subscribe(delegate
				{
					Refresh();
				}).AddTo(this);
			}
		}

		private void OnDestroy()
		{
			UnityEngine.Object.Destroy(textKey?.gameObject);
			UnityEngine.Object.Destroy(textValue?.gameObject);
		}

		public void ShowAsync()
		{
			Observable.TimerFrame(3).Subscribe(delegate
			{
				Show();
			});
		}

		public void Hide()
		{
			Show(show: false);
		}

		public void Show(bool show = true)
		{
			if (!(null == textKey))
			{
				textKey.enabled = show;
				if (!(null == textValue))
				{
					textValue.enabled = show;
				}
			}
		}

		public void Toggle()
		{
			if (!(null == textKey))
			{
				textKey.enabled = !textKey.enabled;
				if (!(null == textValue))
				{
					textValue.enabled = textKey.enabled;
				}
			}
		}

		public void Log(string key, string value = "")
		{
			if (string.IsNullOrEmpty(key))
			{
				logArray = logArray.Concat<(string, string)>(new(string, string)[1] { (string.Empty, string.Empty) }).ToArray();
				return;
			}
			int num = Array.FindIndex(logArray, ((string key, string value) l) => l.key == key);
			if (-1 == num)
			{
				logArray = logArray.Concat<(string, string)>(new(string, string)[1] { (key, value) }).ToArray();
			}
			else
			{
				logArray[num].value = value;
			}
		}

		public void Refresh()
		{
			if (null == textKey || null == textValue || !textKey.enabled || !textValue.enabled)
			{
				return;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (int item in Enumerable.Range(0, logArray.Length))
			{
				string text3 = ((0 < item) ? Environment.NewLine : string.Empty);
				text = text + text3 + logArray[item].key + (string.IsNullOrEmpty(logArray[item].key) ? string.Empty : ": ");
				text2 = text2 + text3 + logArray[item].value;
			}
			float width = textKey.rectTransform.rect.width;
			textKey.SetTextWithResize(text);
			textValue.SetTextWithResize(text2);
			if (width != textKey.rectTransform.rect.width)
			{
				if (CamUtl.HorizontalAlignment.Center == CamUtl.GetHorizontalAlignment(pivot))
				{
					textKey.rectTransform.position += Vector3.right * (width - textKey.rectTransform.rect.width) * canvas.scaleFactor;
				}
				textValue.rectTransform.position = textKey.rectTransform.position + Vector3.right * textKey.rectTransform.sizeDelta.x * canvas.scaleFactor;
			}
		}
	}
}
