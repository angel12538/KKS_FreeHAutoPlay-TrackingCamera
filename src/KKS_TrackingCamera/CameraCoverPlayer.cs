using System;
using System.Collections.Generic;
using System.Linq;
using KKS_Common;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class CameraCoverPlayer : MonoBehaviour
	{
		public static float sphereRadius = 0.05f;

		public static float offset = 0f;

		private int frameInterval = 3;

		private int layerMask;

		private (MaleShader.MaleObj maleObj, int hit, int count, int last, ReactiveProperty<int> rpHit)[] covers;

		private (Vector3 position, string hitName, int hitCount)[] rayPos;

		private MaleShader.MaleObj[] maleObjs;

		private Subject<(MaleShader.Part, int)[]> m_OnAnyHit_Subject;

		private Subject<Unit> m_OnEnable_Subject;

		private Subject<Unit> m_OnDisable_Subject;

		private Subject<Unit> m_OnGUI_Subject;

		public IObservable<(MaleShader.Part part, int count)[]> OnAnyHitAsObservable => m_OnAnyHit_Subject.TakeUntilDestroy(base.gameObject);

		public IObservable<Unit> OnEnableAsObservable => m_OnEnable_Subject.TakeUntilDestroy(base.gameObject);

		public IObservable<Unit> OnDisableAsObservable => m_OnDisable_Subject.TakeUntilDestroy(base.gameObject);

		public static bool Toggle(TCamera tCamera, Def.Layer layerMask, MaleShader.MaleObj[] maleObjs)
		{
			CameraCoverPlayer cameraCoverPlayer = Instance(tCamera);
			if (null != cameraCoverPlayer)
			{
				cameraCoverPlayer.ClearCovers();
				cameraCoverPlayer.enabled = !cameraCoverPlayer.enabled;
				return cameraCoverPlayer.enabled;
			}
			cameraCoverPlayer = tCamera.camera.gameObject.AddComponent<CameraCoverPlayer>();
			cameraCoverPlayer.maleObjs = maleObjs;
			cameraCoverPlayer.layerMask |= 1 << (int)layerMask;
			return true;
		}

		public CameraCoverPlayer()
		{
			m_OnAnyHit_Subject = new Subject<(MaleShader.Part, int)[]>();
			m_OnEnable_Subject = new Subject<Unit>();
			m_OnDisable_Subject = new Subject<Unit>();
			m_OnGUI_Subject = new Subject<Unit>();
			layerMask = 0;
		}

		private void Start()
		{
			TCamera component = base.transform.parent.GetComponent<TCamera>();
			covers = maleObjs.Select((MaleShader.MaleObj maleObj) => (maleObj, 0, 0, 0, new ReactiveProperty<int>(0))).ToArray();
			foreach (int index in Enumerable.Range(0, covers.Length))
			{
				(from c in covers[index].rpHit.Buffer(3, 1)
					where 3 == c.Count && 1 == c.Distinct().Take(2).Count()
					select c).Subscribe(delegate
				{
					covers[index].count = covers[index].rpHit.Value;
				}).AddTo(this);
			}
			Transform[] subjects = new Transform[9]
			{
				component.trackedPoint,
				component.girlInfo.headTop,
				component.girlInfo.eyeBridge,
				component.girlInfo.neck,
				component.girlInfo.chest,
				component.girlInfo.waist,
				component.girlInfo.pee,
				component.girlInfo.thigh02_R,
				component.girlInfo.thigh02_L
			};
			rayPos = new(Vector3, string, int)[subjects.Length];
			(from _ in this.UpdateAsObservable().Skip(component.cameraIndex).ThrottleFirstFrame(frameInterval)
				where base.enabled
				select _).Subscribe(delegate
			{
				foreach (int item in Enumerable.Range(0, covers.Length))
				{
					covers[item].hit = 0;
				}
				GameObject[] first = new GameObject[0];
				foreach (int item2 in Enumerable.Range(0, subjects.Length))
				{
					Vector3 vector = subjects[item2].position - base.transform.position;
					Ray ray = new Ray(base.transform.position, vector.normalized);
					RaycastHit[] array = Physics.SphereCastAll(ray, sphereRadius, vector.magnitude - offset, layerMask);
					GameObject[] second = array.Select((RaycastHit hit) => hit.collider.gameObject).ToArray();
					foreach (int item3 in Enumerable.Range(0, covers.Length))
					{
						covers[item3].hit += (covers[item3].maleObj.matchObjs.Intersect(second).Any() ? 1 : 0);
					}
					first = first.Concat(second).ToArray();
					rayPos[item2].position = ray.GetPoint(vector.magnitude - offset);
					rayPos[item2].hitName = string.Join(", ", array.Select((RaycastHit h) => h.collider.gameObject.name));
					rayPos[item2].hitCount = array.Length;
				}
				foreach (int item4 in Enumerable.Range(0, covers.Length))
				{
					covers[item4].rpHit.SetValueAndForceNotify(covers[item4].hit);
				}
				if (covers.Any(((MaleShader.MaleObj maleObj, int hit, int count, int last, ReactiveProperty<int> rpHit) cover) => cover.last != cover.count))
				{
					m_OnAnyHit_Subject.OnNext((from c in covers
						where 0 < c.count
						select (part: c.maleObj.part, count: c.count)).ToArray());
				}
				Array.ForEach(covers, delegate((MaleShader.MaleObj maleObj, int hit, int count, int last, ReactiveProperty<int> rpHit) cover)
				{
					cover.last = cover.count;
				});
				_ = ConfigManager.Config.privateUse;
			}).AddTo(this);
		}

		private void OnEnable()
		{
			m_OnEnable_Subject.OnNext(Unit.Default);
		}

		private void OnDisable()
		{
			m_OnDisable_Subject.OnNext(Unit.Default);
		}

		private void OnGUI()
		{
			m_OnGUI_Subject.OnNext(Unit.Default);
		}

		private void ClearCovers()
		{
			foreach (int item in Enumerable.Range(0, covers.Length))
			{
				covers[item].count = 0;
			}
		}

		public static bool EnabledSelf(TCamera tCamera)
		{
			CameraCoverPlayer cameraCoverPlayer = Instance(tCamera);
			if (null == cameraCoverPlayer)
			{
				return false;
			}
			return cameraCoverPlayer.enabled;
		}

		public static CameraCoverPlayer Instance(TCamera tCamera)
		{
			return tCamera.camera.gameObject.GetComponent<CameraCoverPlayer>();
		}
	}
}
