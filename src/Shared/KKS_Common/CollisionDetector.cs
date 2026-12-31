using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_Common
{
	public class CollisionDetector : MonoBehaviour
	{
		private Subject<Collision> _onCollisionEnterSubject = new Subject<Collision>();

		private Subject<Collision> _onCollisionStaySbuject = new Subject<Collision>();

		private Subject<Collision> _onCollisionExitSubject = new Subject<Collision>();

		private Collision _otherOnEnter;

		private Collision _otherOnStay;

		private Collision _otherOnExit;

		public bool checkOtherTag;

		public string targetTag;

		[SerializeField]
		private float _cutOffFrequency = 30f;

		private float _filterConstant;

		private float _fixedDeltaTimeObserved;

		[Range(0f, 1f)]
		public float detectionThresholdUpper = 0.9f;

		[Range(0f, 1f)]
		public float detectionThresholdLower = 0.1f;

		private bool _onCollision;

		[SerializeField]
		private bool _onCollisionEnter;

		[SerializeField]
		private bool _onCollisionStay;

		[SerializeField]
		private bool _onCollisionExit;

		private bool _onCollisionRaw;

		private float _onCollisionFloat;

		public IObservable<Collision> OnCollisionEnterSmoothedAsObservable => _onCollisionEnterSubject;

		public IObservable<Collision> OnCollisionStaySmoothedAsObservable => _onCollisionStaySbuject;

		public IObservable<Collision> OnCollisionExitSmoothedAsObservable => _onCollisionExitSubject;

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

		public bool OnCollisionEnter => _onCollisionEnter;

		public bool OnCollisionStay => _onCollisionStay;

		public bool OnCollisionExit => _onCollisionExit;

		public void CalculateFilterConstant()
		{
			_filterConstant = Mathf.Exp((0f - CutOffFrequency) * _fixedDeltaTimeObserved);
		}

		private void OnValidate()
		{
			CalculateFilterConstant();
		}

		private void Start()
		{
			if (_onCollision)
			{
				_onCollisionFloat = 1f;
			}
			else
			{
				_onCollisionFloat = 0f;
			}
			_fixedDeltaTimeObserved = Time.fixedDeltaTime;
			CalculateFilterConstant();
			this.OnCollisionEnterAsObservable().Subscribe(delegate(Collision other)
			{
				if (!checkOtherTag || other.gameObject.CompareTag(targetTag))
				{
					_onCollisionRaw = true;
					_otherOnEnter = other;
					_otherOnStay = other;
				}
			});
			this.OnCollisionStayAsObservable().Subscribe(delegate(Collision other)
			{
				if (!checkOtherTag || other.gameObject.CompareTag(targetTag))
				{
					_otherOnStay = other;
				}
			});
			this.OnCollisionExitAsObservable().Subscribe(delegate(Collision other)
			{
				if (!checkOtherTag || other.gameObject.CompareTag(targetTag))
				{
					_onCollisionRaw = false;
					_otherOnExit = other;
				}
			});
			this.FixedUpdateAsObservable().Subscribe(delegate
			{
				if (!Mathf.Approximately(Time.fixedDeltaTime, _fixedDeltaTimeObserved))
				{
					_fixedDeltaTimeObserved = Time.fixedDeltaTime;
					CalculateFilterConstant();
				}
				bool onCollision = _onCollision;
				int num = 0;
				if (_onCollisionRaw)
				{
					num = 1;
				}
				_onCollisionFloat = (1f - _filterConstant) * (float)num + _filterConstant * _onCollisionFloat;
				if (_onCollisionFloat > 1f)
				{
					_onCollisionFloat = 1f;
				}
				else if (_onCollisionFloat < 0f)
				{
					_onCollisionFloat = 0f;
				}
				if (onCollision)
				{
					if (_onCollisionFloat <= detectionThresholdLower)
					{
						_onCollision = false;
					}
					else
					{
						_onCollision = true;
					}
				}
				else if (_onCollisionFloat >= detectionThresholdUpper)
				{
					_onCollision = true;
				}
				else
				{
					_onCollision = false;
				}
				if (_onCollision == onCollision)
				{
					_onCollisionEnter = false;
					_onCollisionExit = false;
				}
				else if (_onCollision)
				{
					_onCollisionEnter = true;
					_onCollisionEnterSubject.OnNext(_otherOnEnter);
				}
				else
				{
					_onCollisionExit = true;
					_onCollisionExitSubject.OnNext(_otherOnExit);
				}
				_onCollisionStay = _onCollision;
				if (_onCollisionStay)
				{
					_onCollisionStaySbuject.OnNext(_otherOnStay);
				}
			});
		}
	}
}
