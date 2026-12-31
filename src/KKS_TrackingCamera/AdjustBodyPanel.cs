using System;
using System.Linq;
using InputAsRx.Triggers;
using KKS_Common;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_TrackingCamera
{
	internal class AdjustBodyPanel : MonoBehaviour
	{
		private Rect panelRect;

		private GameObject topObj;

		public AdjustBodyPanel()
		{
			panelRect = new Rect(0f, 0f, 790f, 820f);
		}

		public AdjustBodyPanel Initialize(Vector2Int pos, TextAnchor pivot)
		{
			Vector2Int vector2Int = new Vector2Int(20, 10);
			switch (CamUtl.GetHorizontalAlignment(pivot))
			{
			case CamUtl.HorizontalAlignment.Left:
				pos += Vector2Int.right * vector2Int.x;
				break;
			case CamUtl.HorizontalAlignment.Right:
				pos += Vector2Int.left * ((int)panelRect.width + vector2Int.x);
				break;
			}
			switch (CamUtl.GetVerticalAlignment(pivot))
			{
			case CamUtl.VerticalAlignment.Upper:
				pos += Vector2Int.up * vector2Int.y;
				break;
			case CamUtl.VerticalAlignment.Lower:
				pos += Vector2Int.down * ((int)panelRect.height + vector2Int.y);
				break;
			}
			panelRect.position = pos;
			return this;
		}

		private void Start()
		{
			topObj = Utl.NewGameObject(GetType().Name, base.transform, worldPositionStays: false);
			GameObject gameObject = UICreator.CreatePanel(topObj).gameObject;
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.sizeDelta = panelRect.size;
			UICreator.LeftTopPosition(component, Vector2Int.CeilToInt(panelRect.position));
			gameObject.AddComponent<UI_NoControlCamera>();
			gameObject.AddComponent<UIParts.DragPanel>();
			UIParts.CloseBox(gameObject).OnClickAsObservable().Subscribe(delegate
			{
				Toggle(add: false);
			})
				.AddTo(this);
			TogglePanels(gameObject, new Vector2Int(10, 10));
			(from _ in this.OnKeyDownAsObservable(KeyCode.Escape)
				select KeyCode.Escape).Do(delegate(KeyCode key)
			{
				UIUtl.DisableShortcutKeyInCurrentFrame(key);
			}).Subscribe(delegate
			{
				Toggle(add: false);
			}).AddTo(this);
		}

		private void OnDestroy()
		{
			UnityEngine.Object.Destroy(topObj);
		}

		public static void Toggle(bool add = true, Vector2Int? pos = null, GameObject parentObj = null)
		{
			if (null == parentObj)
			{
				parentObj = GVar.RootCanvas.gameObject;
			}
			if (!pos.HasValue)
			{
				pos = Vector2Int.FloorToInt(Event.current.mousePosition / GVar.RootCanvas.scaleFactor);
			}
			AdjustBodyPanel component = parentObj.GetComponent<AdjustBodyPanel>();
			if (null != component)
			{
				UnityEngine.Object.Destroy(component);
			}
			else if (add)
			{
				parentObj.AddComponent<AdjustBodyPanel>().Initialize(pos.Value, TextAnchor.LowerRight);
			}
		}

		private void TogglePanels(GameObject panelObj, Vector2Int pos)
		{
			GameObject toggleGroupObj = UICreator.CreateUIObject("Toggle Group", panelObj);
			UICreator.LeftTopPosition(toggleGroupObj.GetComponent<RectTransform>(), pos);
			ToggleGroup toggleGroup = toggleGroupObj.AddComponent<ToggleGroup>();
			(string, float, Func<GameObject, Vector2Int, GameObject>)[] array = new(string, float, Func<GameObject, Vector2Int, GameObject>)[4]
			{
				("Bust & Underhair", 140f, null),
				("Body Category", 0f, null),
				("All Shape", 0f, null),
				("Settings", 0f, null)
			};
			pos = Vector2Int.zero;
			Vector2Int panelLeftTop = new Vector2Int(10, 40);
			Toggle[] toggles = new Toggle[0];
			Array.ForEach(array, delegate((string name, float width, Func<GameObject, Vector2Int, GameObject> func) panel)
			{
				Toggle toggle = UICreator.CreateToggleButton(toggleGroupObj, panel.width, panel.name ?? "");
				toggles = toggles.Concat(new Toggle[1] { toggle }).ToArray();
				UICreator.LeftTopPosition(toggle.GetComponent<RectTransform>(), pos);
				toggle.group = toggleGroup;
				pos += Vector2Int.right * (int)(toggle.GetComponent<RectTransform>().sizeDelta.x + 5f);
				GameObject insidePanelObj = null;
				toggle.OnValueChangedAsObservable().Subscribe(delegate(bool isOn)
				{
					if (panel.func != null)
					{
						if ((null == insidePanelObj) & isOn)
						{
							insidePanelObj = panel.func(panelObj, panelLeftTop);
						}
						if (null != insidePanelObj)
						{
							insidePanelObj.SetActive(isOn);
						}
					}
				}).AddTo(this);
			});
			toggles.First().isOn = true;
		}
	}
}
