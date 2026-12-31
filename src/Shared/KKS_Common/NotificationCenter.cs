using System;
using System.Diagnostics;
using Illusion.Extensions;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	internal class NotificationCenter : MonoBehaviour
	{
		public static NotificationCenter Inst;

		private string message;

		private static readonly Vector2 windowSize = new Vector2(240f, 60f);

		private Text text;

		private RectTransform panelRT;

		private CanvasGroup canvasGroup;

		private int fontSize;

		private bool active;

		private static CompositeDisposable disposables = null;

		private NotificationCenter()
		{
			Inst = this;
			active = false;
			message = string.Empty;
		}

		public static NotificationCenter Create()
		{
			NotificationCenter notificationCenter = Utl.NewGameObject("NotificationCenter", GVar.NotificationCanvas.transform).AddComponent<NotificationCenter>();
			notificationCenter.transform.position = GVar.NotificationCanvas.transform.position;
			return notificationCenter;
		}

		private void Start()
		{
			canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
			Image image = UICreator.CreatePanel(base.gameObject);
			GameObject gameObject = image.gameObject;
			panelRT = gameObject.GetComponent<RectTransform>();
			image.raycastTarget = false;
			image.color = new Color(Color.black.r, Color.black.g, Color.black.b, 0.6f);
			panelRT.sizeDelta = windowSize;
			text = UICreator.CreateText(gameObject);
			text.raycastTarget = false;
			text.alignment = TextAnchor.MiddleCenter;
			text.color = new Color(Color.white.r, Color.white.g, Color.white.b, 0.8f);
			text.fontSize += 4;
			text.text = message;
			fontSize = text.fontSize;
			base.gameObject.SetActiveIfDifferent(active: false);
			active = true;
		}

		public void SetMessage(string message)
		{
			if (active)
			{
				this.message = message;
				text.text = message;
				text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
				text.rectTransform.sizeDelta = new Vector2(text.preferredWidth, text.preferredHeight);
				panelRT.sizeDelta = Vector2.Max(text.rectTransform.sizeDelta + new Vector2(40f, 30f), windowSize);
			}
		}

		private void OnDestroy()
		{
			UnityEngine.Object.Destroy(base.gameObject);
			Inst = null;
		}

		[Conditional("DEBUG")]
		public static void Log(string message)
		{
			ShowMessage(message);
		}

		public static void ShowBlinkingMessage(string message)
		{
			ShowMessage(Utl.Colored(message, "yellow"), 4f, blinking: true);
		}

		public static void ShowMessage(string message, float seconds = 2f, bool blinking = false)
		{
			_ShowMessage(message, seconds, blinking);
		}

		private static void _ShowMessage(string message, float seconds, bool blinking = false)
		{
			if (null == Inst || string.IsNullOrWhiteSpace(message))
			{
				return;
			}
			if (disposables == null)
			{
				disposables = new CompositeDisposable();
			}
			else
			{
				disposables.Clear();
			}
			if (blinking && !Def.Debug)
			{
				Inst.text.fontSize = 32;
			}
			Inst.SetMessage(message);
			SetActive();
			float limit = Time.realtimeSinceStartup + seconds;
			if (blinking)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(0.25);
				Observable.Timer(timeSpan, timeSpan, Scheduler.MainThreadIgnoreTimeScale).TakeWhile((long _) => Time.realtimeSinceStartup < limit).Finally(delegate
				{
					Inst.text.gameObject.SetActiveIfDifferent(active: true);
					Inst.text.fontSize = Inst.fontSize;
				})
					.Subscribe(delegate
					{
						Inst.text.gameObject.SetActive(!Inst.text.gameObject.activeSelf);
					})
					.AddTo(disposables);
			}
			float num = seconds * (1f / 3f);
			seconds -= num;
			float start = Time.realtimeSinceStartup + num;
			(from _ in Observable.Timer(TimeSpan.FromSeconds(num), TimeSpan.FromSeconds(0.03333333507180214), Scheduler.MainThreadIgnoreTimeScale)
				select Time.realtimeSinceStartup).TakeWhile((float realtime) => realtime < limit).Finally(delegate
			{
				SetActive(active: false);
				Inst.canvasGroup.alpha = 1f;
			}).Subscribe(delegate(float realtime)
			{
				Inst.canvasGroup.alpha = Mathf.InverseLerp(seconds, 0f, realtime - start);
			})
				.AddTo(disposables);
		}

		public static void SetActive(bool active = true)
		{
			if (!(null == Inst))
			{
				if (active)
				{
					Inst.canvasGroup.alpha = 1f;
					Inst.text.gameObject.SetActiveIfDifferent(active);
				}
				Inst.gameObject.SetActiveIfDifferent(active);
			}
		}
	}
}
