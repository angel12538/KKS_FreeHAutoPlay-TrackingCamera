using System;
using System.Linq;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;

namespace KKS_Common
{
	public class ObjectBlinkTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		private GameObject obj;

		private (Renderer renderer, bool enabled)[] renderers;

		private CompositeDisposable disposables;

		public ObjectBlinkTrigger Setup(GameObject obj)
		{
			this.obj = obj;
			return this;
		}

		private void Start()
		{
			disposables = new CompositeDisposable();
			renderers = ((null != obj) ? (from rd in obj.GetComponentsInChildren<Renderer>(includeInactive: true)
				select (rd: rd, enabled: rd.enabled)).ToArray() : new(Renderer, bool)[0]);
		}

		private void OnDestroy()
		{
			StopHover();
			disposables.Dispose();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			StartHover();
		}

		public void OnSelect(BaseEventData eventData)
		{
			StartHover();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			StopHover();
		}

		public void OnDeselect(BaseEventData eventData)
		{
			StopHover();
		}

		private void StartHover()
		{
			if (null == obj || !obj.activeSelf)
			{
				return;
			}
			Observable.Interval(TimeSpan.FromSeconds(0.30000001192092896)).Subscribe(delegate
			{
				foreach (var item in renderers.Where(((Renderer renderer, bool enabled) rd) => null != rd.renderer))
				{
					item.renderer.enabled = !item.renderer.enabled;
				}
			}).AddTo(disposables);
		}

		private void StopHover()
		{
			disposables.Clear();
			foreach (var item in renderers.Where(((Renderer renderer, bool enabled) rd) => null != rd.renderer))
			{
				item.renderer.enabled = item.enabled;
			}
		}
	}
}
