using System;
using System.Linq;
using System.Web.Security;
using KKS_Common;
using UniRx;
using UnityEngine;

namespace KKS_FreeHAutoPlay
{
	public class TestPanel : MonoBehaviour
	{
		private Rect windowRect;

		public static void Toggle(bool add = true)
		{
			TestPanel componentInChildren = GVar.RootObj.GetComponentInChildren<TestPanel>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("TestPanel", GVar.RootObj.transform).AddComponent<TestPanel>();
			}
		}

		private TestPanel()
		{
			windowRect = new Rect(80f, 50f, 500f, 500f);
		}

		private void Start()
		{
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Test");
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			});
			MainPanel(genericWindow.OnMainActionAsObservable);
		}

		private void MainPanel(IObservable<Rect> stream)
		{
			if (1 == UIUtl.Button("Show Message"))
			{
				NotificationCenter.ShowMessage(Membership.GeneratePassword(UnityEngine.Random.Range(10, 100), 0));
			}
			if (1 != UIUtl.Button("Canvas Sorting Layer"))
			{
				return;
			}
			foreach (Canvas item in from com in Resources.FindObjectsOfTypeAll(typeof(Canvas))
				select com as Canvas into canvas
				where HideFlags.NotEditable != canvas.hideFlags && HideFlags.HideAndDontSave != canvas.hideFlags
				select canvas)
			{
				Utl.LogOutput($"{item.sortingLayerID}, {item.sortingLayerName}, {item.sortingOrder}, {Utl.FullPathTransform(item.transform)}");
			}
		}
	}
}
