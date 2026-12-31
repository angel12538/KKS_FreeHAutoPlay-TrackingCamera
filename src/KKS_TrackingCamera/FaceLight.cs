using System;
using System.Linq;
using KKS_Common;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class FaceLight : MonoBehaviour
	{
		private (Light light, ReactiveProperty<int> layer)[] lights;

		public static FaceLight Inst => TCameraManager.Inst?.GetComponentInChildren<FaceLight>();

		public float Intensity
		{
			get
			{
				if (lights == null || lights.Length == 0)
				{
					return 0f;
				}
				return lights.First().light.intensity;
			}
			set
			{
				Array.ForEach(lights, delegate((Light light, ReactiveProperty<int> layer) light)
				{
					light.light.intensity = value;
				});
			}
		}

		public FaceLight()
		{
			lights = new(Light, ReactiveProperty<int>)[0];
		}

		private void Start()
		{
			GirlInfo[] girlInfos = Singleton<SharedData>.Instance.GirlInfos;
			foreach (GirlInfo girlInfo in girlInfos)
			{
				Transform eyeBridge = girlInfo.eyeBridge;
				Light light = Utl.NewGameObject("FaceLight_" + girlInfo.root.name, eyeBridge).AddComponent<Light>();
				light.type = LightType.Directional;
				light.intensity = 0.7f;
				light.cullingMask = 0;
				light.gameObject.layer = eyeBridge.gameObject.layer;
				light.transform.SetPositionAndRotation(eyeBridge.position, eyeBridge.rotation);
				light.transform.Translate(Vector3.forward * 0.5f);
				light.transform.Rotate(new Vector3(0f, 180f, 0f));
				lights = lights.Concat<(Light, ReactiveProperty<int>)>(new(Light, ReactiveProperty<int>)[1] { (light, new ReactiveProperty<int>(light.gameObject.layer)) }).ToArray();
			}
			foreach (int index in Enumerable.Range(0, lights.Length))
			{
				lights[index].layer.Subscribe(delegate(int layer)
				{
					lights[index].light.cullingMask = Utl.CullingMaskShow(0, layer);
				}).AddTo(this);
			}
			this.UpdateAsObservable().ThrottleFirstFrame(60).Subscribe(delegate
			{
				foreach (int item in Enumerable.Range(0, lights.Length))
				{
					if (lights[item].layer.Value != lights[item].light.gameObject.layer)
					{
						lights[item].layer.Value = lights[item].light.gameObject.layer;
					}
				}
			})
				.AddTo(this);
		}

		private void OnDestroy()
		{
			lights.Where(((Light light, ReactiveProperty<int> layer) l) => null != l.light).ToList().ForEach(delegate((Light light, ReactiveProperty<int> layer) l)
			{
				UnityEngine.Object.Destroy(l.light.gameObject);
			});
		}

		public static void Toggle(bool add = true)
		{
			if (!(null == TCameraManager.Inst))
			{
				if (null != Inst)
				{
					UnityEngine.Object.Destroy(Inst.gameObject);
				}
				else if (add)
				{
					Utl.NewGameObject("FaceLight", TCameraManager.Inst.transform, worldPositionStays: false).AddComponent<FaceLight>();
				}
			}
		}
	}
}
