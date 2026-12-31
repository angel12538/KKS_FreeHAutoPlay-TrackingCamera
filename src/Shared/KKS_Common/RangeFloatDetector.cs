using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_Common
{
	public class RangeFloatDetector : MonoBehaviour
	{
		private ReactiveProperty<float> rpValue;

		private RangeFloat range;

		private Subject<float> _onRangeFloatEnterSubject;

		private Subject<float> _onRangeFloatStaySbuject;

		private Subject<float> _onRangeFloatExitSubject;

		private float _otherOnEnter;

		private float _otherOnStay;

		private float _otherOnExit;

		[SerializeField]
		private float _cutOffFrequency = 30f;

		private float _filterConstant;

		private float _fixedDeltaTimeObserved;

		[Range(0f, 1f)]
		public float detectionThresholdUpper = 0.9f;

		[Range(0f, 1f)]
		public float detectionThresholdLower = 0.1f;

		private bool _onRangeFloat;

		[SerializeField]
		private bool _onRangeFloatEnter;

		[SerializeField]
		private bool _onRangeFloatStay;

		[SerializeField]
		private bool _onRangeFloatExit;

		private bool _onRangeFloatRaw;

		private float _onRangeFloatFloat;

		public IObservable<float> OnRangeFloatEnterSmoothedAsObservable => _onRangeFloatEnterSubject;

		public IObservable<float> OnRangeFloatStaySmoothedAsObservable => _onRangeFloatStaySbuject;

		public IObservable<float> OnRangeFloatExitSmoothedAsObservable => _onRangeFloatExitSubject;

		public float CutOffFrequency
		{
			get
			{
				return _cutOffFrequency;
			}
			set
			{
				_cutOffFrequency = value;
				CalculateFilterConstant();
			}
		}

		public bool OnRangeFloatEnter => _onRangeFloatEnter;

		public bool OnRangeFloatStay => _onRangeFloatStay;

		public bool OnRangeFloatExit => _onRangeFloatExit;

		public float Value
		{
			get
			{
				return rpValue.Value;
			}
			set
			{
				rpValue.Value = value;
			}
		}

		public RangeFloat Range => range;

		public void SetRange(float min, float max)
		{
			range.Reset(min, max);
		}

		public void CalculateFilterConstant()
		{
			_filterConstant = Mathf.Exp((0f - CutOffFrequency) * _fixedDeltaTimeObserved);
		}

		private void OnValidate()
		{
			CalculateFilterConstant();
		}

		public RangeFloatDetector()
		{
			rpValue = new ReactiveProperty<float>();
			range = new RangeFloat(0f, 0f);
			_onRangeFloatEnterSubject = new Subject<float>();
			_onRangeFloatStaySbuject = new Subject<float>();
			_onRangeFloatExitSubject = new Subject<float>();
			_cutOffFrequency = 30f;
			_filterConstant = 0f;
			_fixedDeltaTimeObserved = 0f;
			detectionThresholdUpper = 0.9f;
			detectionThresholdLower = 0.1f;
			_otherOnEnter = 0f;
			_otherOnStay = 0f;
			_otherOnExit = 0f;
			_onRangeFloat = false;
			_onRangeFloatEnter = false;
			_onRangeFloatStay = false;
			_onRangeFloatExit = false;
			_onRangeFloatRaw = false;
			_onRangeFloatFloat = 0f;
		}

		private void Start()
		{
			if (_onRangeFloat)
			{
				_onRangeFloatFloat = 1f;
			}
			else
			{
				_onRangeFloatFloat = 0f;
			}
			_fixedDeltaTimeObserved = Time.fixedDeltaTime;
			CalculateFilterConstant();
			(from value in rpValue
				where 0f < range.Length
				where !_onRangeFloatRaw
				where range.Contains(value)
				select value).Subscribe(delegate(float other)
			{
				_onRangeFloatRaw = true;
				_otherOnEnter = other;
				_otherOnStay = other;
			});
			(from value in rpValue
				where 0f < range.Length
				where _onRangeFloatRaw
				where range.Contains(value)
				select value).Subscribe(delegate(float other)
			{
				_otherOnStay = other;
			});
			(from value in rpValue
				where 0f < range.Length
				where _onRangeFloatRaw
				where !range.Contains(value)
				select value).Subscribe(delegate(float other)
			{
				_onRangeFloatRaw = false;
				_otherOnExit = other;
			});
			(from _ in this.FixedUpdateAsObservable()
				where 0f < range.Length
				select _).Subscribe(delegate
			{
				if (!Mathf.Approximately(Time.fixedDeltaTime, _fixedDeltaTimeObserved))
				{
					_fixedDeltaTimeObserved = Time.fixedDeltaTime;
					CalculateFilterConstant();
				}
				bool onRangeFloat = _onRangeFloat;
				int num = 0;
				if (_onRangeFloatRaw)
				{
					num = 1;
				}
				_onRangeFloatFloat = (1f - _filterConstant) * (float)num + _filterConstant * _onRangeFloatFloat;
				_onRangeFloatFloat = Mathf.Clamp01(_onRangeFloatFloat);
				if (onRangeFloat)
				{
					if (_onRangeFloatFloat <= detectionThresholdLower)
					{
						_onRangeFloat = false;
					}
					else
					{
						_onRangeFloat = true;
					}
				}
				else if (_onRangeFloatFloat >= detectionThresholdUpper)
				{
					_onRangeFloat = true;
				}
				else
				{
					_onRangeFloat = false;
				}
				if (_onRangeFloat == onRangeFloat)
				{
					_onRangeFloatEnter = false;
					_onRangeFloatExit = false;
				}
				else if (_onRangeFloat)
				{
					_onRangeFloatEnter = true;
					_onRangeFloatEnterSubject.OnNext(_otherOnEnter);
				}
				else
				{
					_onRangeFloatExit = true;
					_onRangeFloatExitSubject.OnNext(_otherOnExit);
				}
				_onRangeFloatStay = _onRangeFloat;
				if (_onRangeFloatStay)
				{
					_onRangeFloatStaySbuject.OnNext(_otherOnStay);
				}
			});
		}
	}
}
