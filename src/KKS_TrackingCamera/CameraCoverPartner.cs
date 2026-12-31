using System.Linq;
using KKS_Common;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class CameraCoverPartner : MonoBehaviour
	{
		private static readonly float sphereRadius = 0.03f;

		private static readonly float offset = 0f;

		private BooleanDetector detector;

		private Camera camera;

		private Def.Layer coverLayer;

		private bool lastHit;

		public bool active { get; private set; }

		public static void On(TCamera tCamera)
		{
			CameraCoverPartner component = tCamera.camera.gameObject.GetComponent<CameraCoverPartner>();
			if (null != component)
			{
				if (!component.enabled)
				{
					component.enabled = true;
					component.active = component.enabled;
				}
				else
				{
					component.Refresh();
				}
			}
			else
			{
				component = tCamera.camera.gameObject.AddComponent<CameraCoverPartner>();
				component.active = true;
			}
		}

		public static void Off(TCamera tCamera)
		{
			CameraCoverPartner component = tCamera.camera.gameObject.GetComponent<CameraCoverPartner>();
			if (null != component && component.enabled)
			{
				component.enabled = false;
				component.active = component.enabled;
			}
		}

		private void Start()
		{
			TCamera component = base.transform.parent.GetComponent<TCamera>();
			camera = component.camera;
			Transform[] subjects = new Transform[4]
			{
				component.trackedPoint,
				component.girlInfo.eyeBridge,
				component.girlInfo.waist,
				component.girlInfo.kokan
			};
			coverLayer = component.girlInfo.partnerLayer;
			int layerMask = 0;
			layerMask |= 1 << (int)coverLayer;
			detector = base.gameObject.AddComponent<BooleanDetector>();
			detector.CutOffFrequency = 6f;
			(from _ in this.UpdateAsObservable().Skip(component.cameraIndex).ThrottleFirstFrame(20)
				where base.enabled
				where subjects != null && subjects.Length != 0
				select _).Subscribe(delegate
			{
				RaycastHit[] array = new RaycastHit[0];
				foreach (int item in Enumerable.Range(0, subjects.Length))
				{
					Vector3 vector = subjects[item].position - base.transform.position;
					Ray ray = new Ray(base.transform.position, vector.normalized);
					array = array.Concat(Physics.SphereCastAll(ray, sphereRadius, vector.magnitude - offset, layerMask)).ToArray();
				}
				GameObject[] source = array.Select((RaycastHit hit) => hit.collider.gameObject).Distinct().ToArray();
				detector.Value = source.Any((GameObject obj) => coverLayer == (Def.Layer)obj.layer);
			}).AddTo(this);
			lastHit = false;
			(from _ in detector.OnEnterSmoothedAsObservable.Merge(detector.OnExitSmoothedAsObservable)
				where base.enabled
				select _).Subscribe(delegate(bool hit)
			{
				SetCameraCullingMask(hit);
				lastHit = hit;
			}).AddTo(this);
		}

		private void SetCameraCullingMask(bool hit)
		{
			if (!(null == camera))
			{
				if (hit)
				{
					camera.cullingMask = Utl.CullingMaskHide(camera.cullingMask, coverLayer);
				}
				else
				{
					camera.cullingMask = Utl.CullingMaskShow(camera.cullingMask, coverLayer);
				}
			}
		}

		private void Refresh()
		{
			SetCameraCullingMask(lastHit);
		}

		private void OnDestroy()
		{
			Object.Destroy(detector);
		}
	}
}
