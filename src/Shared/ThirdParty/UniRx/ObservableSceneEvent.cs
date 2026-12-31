using System;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace UniRx
{
	internal static class ObservableSceneEvent
	{
		public static IObservable<(Scene current, Scene next)> ActiveSceneChangedAsObservable()
		{
			return Observable.FromEvent<UnityAction<Scene, Scene>, (Scene, Scene)>((Action<(Scene, Scene)> h) => delegate(Scene x, Scene y)
			{
				h((x, y));
			}, delegate(UnityAction<Scene, Scene> h)
			{
				SceneManager.activeSceneChanged += h;
			}, delegate(UnityAction<Scene, Scene> h)
			{
				SceneManager.activeSceneChanged -= h;
			});
		}

		public static IObservable<(Scene scene, LoadSceneMode mode)> SceneLoadedAsObservable()
		{
			return Observable.FromEvent<UnityAction<Scene, LoadSceneMode>, (Scene, LoadSceneMode)>((Action<(Scene scene, LoadSceneMode mode)> h) => delegate(Scene x, LoadSceneMode y)
			{
				h((x, y));
			}, delegate(UnityAction<Scene, LoadSceneMode> h)
			{
				SceneManager.sceneLoaded += h;
			}, delegate(UnityAction<Scene, LoadSceneMode> h)
			{
				SceneManager.sceneLoaded -= h;
			});
		}

		public static IObservable<Scene> SceneUnloadedAsObservable()
		{
			return Observable.FromEvent<UnityAction<Scene>, Scene>((Action<Scene> h) => h.Invoke, delegate(UnityAction<Scene> h)
			{
				SceneManager.sceneUnloaded += h;
			}, delegate(UnityAction<Scene> h)
			{
				SceneManager.sceneUnloaded -= h;
			});
		}
	}
}
