using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using ActionGame;
using KKS_Common;
using Manager;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class CameraCoverMap : MonoBehaviour
	{
		public static class GlobalHits
		{
			private enum Operation
			{
				ADD,
				REMOVE,
				CONTAINS,
				REMOVEANDCONTAINS
			}

			private static SemaphoreSlim semaphoreSlim;

			private static List<GameObject> grobalHits;

			private static GameObject[] totalHits;

			private static GameObject[] overLimits;

			public static int Count => grobalHits.Count;

			public static GameObject[] Hits => grobalHits.ToArray();

			static GlobalHits()
			{
				semaphoreSlim = new SemaphoreSlim(1, 1);
				Clear();
			}

			public static void Clear()
			{
				grobalHits = new List<GameObject>();
				totalHits = new GameObject[0];
				overLimits = new GameObject[0];
			}

			public static bool Add(GameObject gameObject)
			{
				return Do(gameObject, Operation.ADD);
			}

			public static bool Remove(GameObject gameObject)
			{
				return Do(gameObject, Operation.REMOVE);
			}

			public static bool Contains(GameObject gameObject)
			{
				return Do(gameObject, Operation.CONTAINS);
			}

			public static bool RemoveAndContains(GameObject gameObject)
			{
				return Do(gameObject, Operation.REMOVEANDCONTAINS);
			}

			private static bool Do(GameObject gameObject, Operation operation)
			{
				semaphoreSlim.Wait();
				try
				{
					switch (operation)
					{
					case Operation.ADD:
						grobalHits.Add(gameObject);
						if (!totalHits.Contains(gameObject))
						{
							totalHits = totalHits.Concat(new GameObject[1] { gameObject }).ToArray();
						}
						return true;
					case Operation.REMOVE:
						if (grobalHits.Contains(gameObject))
						{
							return grobalHits.Remove(gameObject);
						}
						return true;
					case Operation.CONTAINS:
						return grobalHits.Contains(gameObject);
					case Operation.REMOVEANDCONTAINS:
						grobalHits.Remove(gameObject);
						return grobalHits.Contains(gameObject);
					}
				}
				finally
				{
					semaphoreSlim.Release();
				}
				return false;
			}

			public static void AddOverLimits(GameObject[] overs)
			{
				semaphoreSlim.Wait();
				try
				{
					if (overs != null && overs.Length != 0)
					{
						overLimits = overLimits.Union(overs).ToArray();
					}
				}
				finally
				{
					semaphoreSlim.Release();
				}
			}

			public static void Export(bool clear = true)
			{
				if (totalHits == null || totalHits.Length == 0)
				{
					return;
				}
				int mapNo = 0;
				string mapName = string.Empty;
				ActionMap rootComponent = Scene.GetRootComponent<ActionMap>("HProc");
				if (null != rootComponent)
				{
					mapName = rootComponent.ConvertDisplayName(rootComponent.no);
					mapNo = rootComponent.no;
				}
				List<Collider> list = (from obj in totalHits
					where null != obj
					select obj?.GetComponent<Collider>() into col
					where null != col
					select col).ToList();
				if (list != null && 0 < list.Count)
				{
					foreach (Collider item in list.OrderByDescending((Collider col) => Volume(col.bounds.size)))
					{
						File.AppendAllText(Def.FILEPATH_MAPOBJHITSLIST, Log(item, "Hit"));
					}
				}
				overLimits = (from obj in overLimits
					where null != obj
					select obj?.GetComponent<Collider>() into col
					where null != col
					orderby Volume(col.bounds.size) descending
					select col.gameObject).ToArray();
				if (overLimits != null && overLimits.Length != 0)
				{
					foreach (Collider item2 in from obj in overLimits
						select obj?.GetComponent<Collider>() into col
						where null != col
						select col)
					{
						File.AppendAllText(Def.FILEPATH_MAPOBJHITSLIST, Log(item2, "OverLimit"));
					}
				}
				if (clear)
				{
					Clear();
				}
				string Log(Collider col, string tag)
				{
					string[] value = new string[8]
					{
						DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss.ff"),
						$"{mapNo}",
						mapName,
						tag,
						$"{Volume(col.bounds.size):0.0}",
						$"{col.bounds.size}",
						$"{col.bounds.center}",
						Utl.FullPathTransform(col.transform)
					};
					return string.Join(", ", value) + Environment.NewLine;
				}
			}
		}

		public class NotHideMapObj
		{
			public string name;

			public bool notHide;

			public NotHideMapObj(string name, bool notHide)
			{
				this.name = name;
				this.notHide = notHide;
			}
		}

		private static readonly float sphereRadius = 0.05f;

		private static readonly float offset = 0f;

		public static float volumeLimit = 500f;

		private Transform camera;

		private TCamera tCamera;

		private List<GameObject> hitList;

		private List<GameObject> prevHitList;

		private List<GameObject> excludeObjList;

		private GameObject[] overLimits;

		private static BoxCollider[] addedMapColliderArray;

		private static SemaphoreSlim semaphoreAddMapCollider = new SemaphoreSlim(1, 1);

		private static int lastMapNo = -1;

		public static NotHideMapObj[] notHideMapObjs = new NotHideMapObj[3]
		{
			new NotHideMapObj("_yuka", notHide: true),
			new NotHideMapObj("_floor", notHide: true),
			new NotHideMapObj("_wall", notHide: false)
		};

		public CameraCoverMap()
		{
			hitList = new List<GameObject>();
			prevHitList = new List<GameObject>();
			excludeObjList = new List<GameObject>();
			overLimits = new GameObject[0];
		}

		private void Start()
		{
			AddMapCollider();
			camera = base.transform;
			tCamera = base.transform.parent.GetComponent<TCamera>();
			Transform[] subjects = new Transform[4]
			{
				tCamera.trackedPoint,
				tCamera.girlInfo.eyeBridge,
				tCamera.girlInfo.waist,
				tCamera.girlInfo.kokan
			};
			int layerMask = 0;
			Array.ForEach(new int[2] { 11, 1 }, delegate(int layer)
			{
				layerMask |= 1 << layer;
			});
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			string[] array = Utl.LoadStringListFile(Def.FILEPATH_MAPOBJWHITELIST);
			foreach (string text in array)
			{
				if (text.StartsWith("/Map/"))
				{
					list2.Add(text);
				}
				else
				{
					list.Add(text);
				}
			}
			excludeObjList.Clear();
			ActionMap rootComponent = Scene.GetRootComponent<ActionMap>("HProc");
			if (null != rootComponent?.mapRoot)
			{
				Collider[] componentsInChildren = rootComponent.mapRoot.GetComponentsInChildren<Collider>(includeInactive: true);
				foreach (Collider col in componentsInChildren)
				{
					if (list2.Contains(col.GetFullPath()) || list.Exists((string s) => col.name.EndsWith(s)))
					{
						excludeObjList.Add(col.gameObject);
					}
				}
			}
			IObservable<Unit> source = from _ in this.UpdateAsObservable().Skip(tCamera.cameraIndex).ThrottleFirstFrame(20)
				where base.enabled && subjects != null && subjects.Length != 0
				select _;
			source.Subscribe(delegate
			{
				RaycastHit[] array2 = new RaycastHit[0];
				Transform[] array3 = subjects;
				for (int i = 0; i < array3.Length; i++)
				{
					Vector3 vector = array3[i].position - camera.position;
					Ray ray = new Ray(camera.position, vector.normalized);
					array2 = array2.Concat(Physics.SphereCastAll(ray, sphereRadius, vector.magnitude - offset, layerMask)).ToArray();
				}
				prevHitList = new List<GameObject>(hitList);
				hitList.Clear();
				GameObject[] array4 = (from obj in array2.Select((RaycastHit hit) => hit.collider.gameObject).Distinct()
					where !excludeObjList.Contains(obj)
					select obj).ToArray();
				if (1f <= volumeLimit)
				{
					overLimits = overLimits.Concat(array4.Where((GameObject obj) => volumeLimit < Volume(obj.GetComponent<Collider>().bounds.size))).Distinct().ToArray();
				}
				array4 = array4.Except(overLimits).ToArray();
				GameObject[] array5 = array4;
				foreach (GameObject gameObject in array5)
				{
					hitList.Add(gameObject);
					gameObject.SetLayerIfDifferent(Def.Layer.TransparentFX);
					if (!prevHitList.Contains(gameObject))
					{
						GlobalHits.Add(gameObject);
					}
				}
				foreach (GameObject item in prevHitList.Where((GameObject obj) => !hitList.Contains(obj)))
				{
					if (!GlobalHits.RemoveAndContains(item))
					{
						item.SetLayerIfDifferent(Def.Layer.Map);
					}
				}
				overLimits = overLimits.OrderByDescending((GameObject obj) => Volume(obj.GetComponent<Collider>().bounds.size)).ToArray();
			}).AddTo(this);
			source.Subscribe(delegate
			{
			}).AddTo(this);
		}

		private void OnDisable()
		{
			ClearRendererList();
		}

		private void ClearRendererList()
		{
			hitList.Union(prevHitList).ToList().ForEach(delegate(GameObject obj)
			{
				if (!GlobalHits.RemoveAndContains(obj))
				{
					obj.SetLayerIfDifferent(Def.Layer.Map);
				}
			});
			hitList.Clear();
			prevHitList.Clear();
			Array.ForEach(GlobalHits.Hits, delegate(GameObject obj)
			{
				Utl.LogOutput("GlobalHits(" + tCamera.Name + "): " + Utl.FullPathTransform(obj));
			});
			GlobalHits.AddOverLimits(overLimits);
			Array.ForEach(overLimits, delegate(GameObject obj)
			{
				Utl.LogOutput($"OverLimits({tCamera.Name}): {Volume(obj.GetComponent<Collider>().bounds.size):0.0}, {Utl.FullPathTransform(obj)}");
			});
			overLimits = new GameObject[0];
		}

		private static float Volume(Vector3 size)
		{
			float[] array = new float[3]
			{
				Mathf.Abs(size.x),
				Mathf.Abs(size.y),
				Mathf.Abs(size.z)
			}.OrderByDescending((float f) => f).ToArray();
			return array[0] * array[1];
		}

		public static void InitMapCollider()
		{
			addedMapColliderArray = new BoxCollider[0];
		}

		public static void EnableMapCollider()
		{
			if (addedMapColliderArray == null || addedMapColliderArray.Length == 0)
			{
				return;
			}
			int num = 0;
			foreach (BoxCollider item in addedMapColliderArray.Where((BoxCollider bc) => null != bc))
			{
				item.enabled = true;
				num++;
			}
			Hooks.CleanUpListCollider(Camera.main.GetComponent<CameraControl_Ver2>(), "EnableMapCollider");
		}

		public static void DisableMapCollider()
		{
			if (addedMapColliderArray == null || addedMapColliderArray.Length == 0)
			{
				return;
			}
			GlobalHits.Export();
			Hooks.CleanUpListCollider(Camera.main?.GetComponent<CameraControl_Ver2>(), "DisableMapCollider");
			int num = 0;
			foreach (BoxCollider item in addedMapColliderArray.Where((BoxCollider mapCollider) => null != mapCollider))
			{
				item.enabled = false;
				num++;
			}
		}

		public static bool ContainsAddedMapColliderArray(Collider collider)
		{
			if (addedMapColliderArray == null || addedMapColliderArray.Length == 0)
			{
				return false;
			}
			return addedMapColliderArray.Contains(collider);
		}

		public static void AddMapCollider()
		{
			semaphoreAddMapCollider.Wait();
			try
			{
				AddMapCollider_();
			}
			finally
			{
				semaphoreAddMapCollider.Release();
			}
		}

		private static void AddMapCollider_()
		{
			if (addedMapColliderArray.Length != 0)
			{
				return;
			}
			ActionMap rootComponent = Scene.GetRootComponent<ActionMap>("HProc");
			if (null == rootComponent || null == rootComponent.mapRoot)
			{
				return;
			}
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "AddMapCollider_").DoNoting();
			if (lastMapNo != rootComponent.Info.No)
			{
				Array.ForEach(notHideMapObjs, delegate(NotHideMapObj mo)
				{
					mo.notHide = mo.name != "_wall";
				});
				lastMapNo = rootComponent.Info.No;
			}
			MeshFilter[] source = rootComponent.mapRoot.GetComponentsInChildren<MeshFilter>(includeInactive: true);
			foreach (NotHideMapObj nhmo in notHideMapObjs.Where((NotHideMapObj notHideMapObj) => notHideMapObj.notHide))
			{
				source = source.Where((MeshFilter mf) => 0 > mf.name.IndexOf(nhmo.name, StringComparison.OrdinalIgnoreCase)).ToArray();
			}
			List<BoxCollider> list = new List<BoxCollider>();
			foreach (MeshFilter item in source.Where((MeshFilter mf) => null == mf.gameObject.GetComponent<Collider>()))
			{
				BoxCollider boxCollider = item.gameObject.AddComponent<BoxCollider>();
				boxCollider.center = item.mesh.bounds.center;
				boxCollider.size = item.mesh.bounds.size;
				list.Add(boxCollider);
			}
			addedMapColliderArray = list.ToArray();
			Utl.LogOutput($"Add Map BoxCollider: {addedMapColliderArray.Length}");
			benchmarkTimer.Display();
		}
	}
}
