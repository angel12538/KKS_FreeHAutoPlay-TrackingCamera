using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_Common
{
	public class BooleanDetector : MonoBehaviour
	{
		private ReactiveProperty<bool> rpValue;

		private Subject<bool> _onEnterSubject;

		private Subject<bool> _onStaySbuject;

		private Subject<bool> _onExitSubject;

		private bool _otherOnEnter;

		private bool _otherOnStay;

		private bool _otherOnExit;

		[SerializeField]
		private float _cutOffFrequency = 30f;

		private float _filterConstant;

		private float _fixedDeltaTimeObserved;

		[Range(0f, 1f)]
		public float detectionThresholdUpper = 0.9f;

		[Range(0f, 1f)]
		public float detectionThresholdLower = 0.1f;

		private bool _onBoolean;

		[SerializeField]
		private bool _onBooleanEnter;

		[SerializeField]
		private bool _onBooleanStay;

		[SerializeField]
		private bool _onBooleanExit;

		private bool _onBooleanRaw;

		private float _onBooleanFloat;

		public IObservable<bool> OnEnterSmoothedAsObservable => _onEnterSubject;

		public IObservable<bool> OnStaySmoothedAsObservable => _onStaySbuject;

		public IObservable<bool> OnExitSmoothedAsObservable => _onExitSubject;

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

		public bool OnBooleanEnter => _onBooleanEnter;

		public bool OnBooleanStay => _onBooleanStay;

		public bool OnBooleanExit => _onBooleanExit;

		public bool Value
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

		public void CalculateFilterConstant()
		{
			_filterConstant = Mathf.Exp((0f - CutOffFrequency) * _fixedDeltaTimeObserved);
		}

		private void OnValidate()
		{
			CalculateFilterConstant();
		}

		public BooleanDetector()
		{
			rpValue = new ReactiveProperty<bool>();
			_onEnterSubject = new Subject<bool>();
			_onStaySbuject = new Subject<bool>();
			_onExitSubject = new Subject<bool>();
			_cutOffFrequency = 30f;
			_filterConstant = 0f;
			_fixedDeltaTimeObserved = 0f;
			detectionThresholdUpper = 0.9f;
			detectionThresholdLower = 0.1f;
			_otherOnEnter = false;
			_otherOnStay = false;
			_otherOnExit = false;
			_onBoolean = false;
			_onBooleanEnter = false;
			_onBooleanStay = false;
			_onBooleanExit = false;
			_onBooleanRaw = false;
			_onBooleanFloat = 0f;
		}

		private void Start()
		{
			if (_onBoolean)
			{
				_onBooleanFloat = 1f;
			}
			else
			{
				_onBooleanFloat = 0f;
			}
			_fixedDeltaTimeObserved = Time.fixedDeltaTime;
			CalculateFilterConstant();
			(from value in rpValue
				where !_onBooleanRaw
				where value
				select value).Subscribe(delegate(bool other)
			{
				_onBooleanRaw = true;
				_otherOnEnter = other;
				_otherOnStay = other;
			});
			(from value in rpValue
				where _onBooleanRaw
				where value
				select value).Subscribe(delegate(bool other)
			{
				_otherOnStay = other;
			});
			(from value in rpValue
				where _onBooleanRaw
				where !value
				select value).Subscribe(delegate(bool other)
			{
				_onBooleanRaw = false;
				_otherOnExit = other;
			});
			(from _ in this.FixedUpdateAsObservable()
				where base.enabled
				select _).Subscribe(delegate
			{
				if (!Mathf.Approximately(Time.fixedDeltaTime, _fixedDeltaTimeObserved))
				{
					_fixedDeltaTimeObserved = Time.fixedDeltaTime;
					CalculateFilterConstant();
				}
				bool onBoolean = _onBoolean;
				int num = 0;
				if (_onBooleanRaw)
				{
					num = 1;
				}
				_onBooleanFloat = (1f - _filterConstant) * (float)num + _filterConstant * _onBooleanFloat;
				_onBooleanFloat = Mathf.Clamp01(_onBooleanFloat);
				if (onBoolean)
				{
					if (_onBooleanFloat <= detectionThresholdLower)
					{
						_onBoolean = false;
					}
					else
					{
						_onBoolean = true;
					}
				}
				else if (_onBooleanFloat >= detectionThresholdUpper)
				{
					_onBoolean = true;
				}
				else
				{
					_onBoolean = false;
				}
				if (_onBoolean == onBoolean)
				{
					_onBooleanEnter = false;
					_onBooleanExit = false;
				}
				else if (_onBoolean)
				{
					_onBooleanEnter = true;
					_onEnterSubject.OnNext(_otherOnEnter);
				}
				else
				{
					_onBooleanExit = true;
					_onExitSubject.OnNext(_otherOnExit);
				}
				_onBooleanStay = _onBoolean;
				if (_onBooleanStay)
				{
					_onStaySbuject.OnNext(_otherOnStay);
				}
			});
		}
	}
}
