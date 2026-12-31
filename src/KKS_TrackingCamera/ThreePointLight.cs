using System;
using System.Linq;
using KKS_Common;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class ThreePointLight : MonoBehaviour
	{
		private (Light light, Transform tracking)[] lights;

		private Transform target;

		private LightUtl.LightItem[] storeLightItems;

		private bool canChangeTarget;

		public static ThreePointLight Inst => TCameraManager.Inst?.GetComponentInChildren<ThreePointLight>();

		public Transform Target => target;

		public bool CanChangeTarget
		{
			get
			{
				return canChangeTarget;
			}
			set
			{
				canChangeTarget = value;
			}
		}

		public ThreePointLight()
		{
			lights = new(Light, Transform)[3];
			canChangeTarget = true;
			storeLightItems = (from li in LightUtl.LightItems()
				where Utl.CullingMaskStat(li.light.cullingMask, 10)
				select li).ToArray();
			Array.ForEach(storeLightItems, delegate(LightUtl.LightItem lis)
			{
				if (new string[2]
				{
					KKS_TrackingCamera.PLUGIN_NAME,
					"HScene"
				}.Contains(lis.light.transform.root.name))
				{
					lis.light.enabled = false;
				}
			});
		}

		private void Start()
		{
			Transform target = Singleton<SharedData>.Instance.GirlInfos[0].face_follow;
			string[] array = new string[3] { "KeyLight", "FillLight", "BackLight" };
			float[] array2 = new float[3] { 1f, 0.7f, 0.7f };
			foreach (int item in Enumerable.Range(0, lights.Length))
			{
				lights[item].light = Utl.NewGameObject(array[item], base.transform).AddComponent<Light>();
				lights[item].light.type = LightType.Directional;
				lights[item].light.intensity = array2[item];
				lights[item].tracking = Utl.NewGameObject(lights[item].light.name + "_tracking").transform;
			}
			SetParent(target);
			this.UpdateAsObservable().Subscribe(delegate
			{
				Array.ForEach(lights, delegate((Light light, Transform tracking) l)
				{
					l.light.transform.position = Vector3.Lerp(l.light.transform.position, l.tracking.position, Time.deltaTime);
					l.light.transform.LookAt(target);
				});
			}).AddTo(this);
		}

		private void OnDestroy()
		{
			Array.ForEach(lights, delegate((Light light, Transform tracking) l)
			{
				UnityEngine.Object.Destroy(l.light.gameObject);
				UnityEngine.Object.Destroy(l.tracking.gameObject);
			});
			Array.ForEach(storeLightItems, delegate(LightUtl.LightItem li)
			{
				li.Reset();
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
					Utl.NewGameObject("ThreePointLight", TCameraManager.Inst.transform, worldPositionStays: false).AddComponent<ThreePointLight>();
				}
			}
		}

		public void SetParent(Transform target, float bias = 0f)
		{
			if (canChangeTarget)
			{
				this.target = target;
				float[] angles = new float[3] { -45f, 45f, 135f };
				int index = 0;
				Array.ForEach(lights, delegate((Light light, Transform tracking) l)
				{
					l.tracking.SetParent(target);
					l.tracking.SetPositionAndRotation(target.position, target.rotation);
					l.tracking.Translate(Vector3.forward * 2f);
					l.tracking.Rotate(new Vector3(0f, 180f, 0f));
					l.tracking.RotateAround(target.position, target.up, Utl.CollectAngle(angles[index++] + bias));
				});
			}
		}
	}
}
