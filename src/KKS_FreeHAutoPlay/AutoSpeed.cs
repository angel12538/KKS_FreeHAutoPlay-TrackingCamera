using System;
using Manager;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_FreeHAutoPlay
{
	internal class AutoSpeed : MonoBehaviour
	{
		public enum Mode
		{
			range,
			range_halfHalf,
			range_halfFull,
			point
		}

		private static readonly float sinCycle = (float)Math.PI * 2f;

		private float dest;

		private float dest2;

		private float dest2Speed;

		private float dest2Range;

		public bool isAutoSW;

		private float slideSpeed;

		private float destTimer;

		private float swTimer;

		private float destTimerMin = 2f;

		private float destTimerMax = 10f;

		private float swTimerMin = 10f;

		private float swTimerMax = 30f;

		private float sliderSpeedMin = 0.005f;

		private float sliderSpeedMax = 0.05f;

		private Action<bool> onSWChanged;

		public static readonly float speedMin = 0.05f;

		public static readonly float halfLow = 0.4999f;

		public static readonly float halfHigh = 0.5001f;

		public Mode mode { get; set; }

		public float now { get; private set; }

		public float min { get; private set; }

		public float max { get; private set; }

		public bool sw { get; private set; }

		private void Awake()
		{
			min = speedMin;
			max = speedMin;
			dest = speedMin;
			isAutoSW = true;
		}

		private void Start()
		{
			(from _ in this.UpdateAsObservable()
				where "HProc" == Scene.NowSceneNames[0]
				select _).Subscribe(delegate
			{
				if (0f >= (destTimer -= Time.deltaTime))
				{
					OnDestTimer();
				}
				if (isAutoSW && 0f >= (swTimer -= Time.deltaTime))
				{
					OnSWTimer();
				}
				dest2 = Mathf.Sin(Time.time * dest2Speed % sinCycle) * dest2Range;
				if (Mode.point == mode)
				{
					now = Mathf.Clamp(Mathf.Lerp(now, dest + dest2, slideSpeed), speedMin, 1f);
				}
				else
				{
					now = Mathf.Clamp(Mathf.Lerp(now, dest + dest2, slideSpeed), min, max);
				}
			}).AddTo(this);
		}

		private void OnEnable()
		{
			OnDestTimer();
			OnSWTimer(swRandom: true);
		}

		public void Init(Action<bool> onSWChanged, float autoSWTimerMin, float autoSWTimerMax, bool isAutoSW)
		{
			if (swTimerMin > 0f || swTimerMax > 0f)
			{
				swTimerMin = ((autoSWTimerMin < 0f) ? 0f : autoSWTimerMin);
				swTimerMax = ((autoSWTimerMax < 0f) ? 0f : autoSWTimerMax);
			}
			this.isAutoSW = isAutoSW;
			this.onSWChanged = onSWChanged;
			base.enabled = false;
		}

		public void SetMinMax(float min, float max)
		{
			float a = Mathf.Clamp(min, speedMin, 1f);
			float b = Mathf.Clamp(max, speedMin, 1f);
			this.min = Mathf.Min(a, b);
			this.max = Mathf.Max(a, b);
		}

		public void SetSW(bool sw)
		{
			if (this.sw != sw)
			{
				this.sw = sw;
				swTimer = UnityEngine.Random.Range(swTimerMin, swTimerMax);
			}
		}

		public void SetDest(float val)
		{
			if (mode == Mode.point)
			{
				dest = Mathf.Clamp(val, speedMin, 1f);
			}
		}

		public void SetDest(float val1, float val2)
		{
			if (mode == Mode.point)
			{
				dest = Mathf.Lerp(Mathf.Clamp(val1, speedMin, 1f), Mathf.Clamp(val2, speedMin, 1f), 0.5f);
			}
		}

		public void OnDestTimer()
		{
			if (mode == Mode.range_halfFull && UnityEngine.Random.Range(0, 5) == 0)
			{
				if (max >= 5f)
				{
					min = speedMin;
					max = halfLow;
				}
				else
				{
					min = halfHigh;
					max = 1f;
				}
			}
			dest = UnityEngine.Random.Range(min, max);
			slideSpeed = UnityEngine.Random.Range(sliderSpeedMin, sliderSpeedMax);
			destTimer = UnityEngine.Random.Range(destTimerMin, destTimerMax);
			dest2Range = UnityEngine.Random.Range(0.05f, 0.2f);
			dest2Speed = UnityEngine.Random.Range(0.5f, 1.5f);
		}

		private void OnSWTimer(bool swRandom = false)
		{
			SetSW(swRandom ? (UnityEngine.Random.Range(0, 2) == 0) : (!sw));
			if (onSWChanged != null)
			{
				onSWChanged(sw);
			}
		}
	}
}
