using System;
using UnityEngine;

namespace KKS_Common
{
	[Serializable]
	public struct RangeFloat : IRange<float>
	{
		[SerializeField]
		private float m_minValue;

		[SerializeField]
		private float m_maxValue;

		public float MinValue
		{
			get
			{
				return m_minValue;
			}
			set
			{
				m_minValue = Mathf.Min(value, m_maxValue);
			}
		}

		public float MaxValue
		{
			get
			{
				return m_maxValue;
			}
			set
			{
				m_maxValue = Mathf.Max(value, m_minValue);
			}
		}

		public float MidValue => m_minValue + (m_maxValue - m_minValue) / 2f;

		public float Length => Mathf.Abs(m_maxValue - m_minValue);

		public float RandomValue
		{
			get
			{
				if (!(m_minValue < m_maxValue))
				{
					return m_minValue;
				}
				return UnityEngine.Random.Range(m_minValue, m_maxValue);
			}
		}

		public RangeFloat(float i_value)
		{
			m_minValue = i_value;
			m_maxValue = i_value;
		}

		public RangeFloat(float i_min, float i_max)
		{
			m_minValue = Mathf.Min(i_min, i_max);
			m_maxValue = Mathf.Max(i_min, i_max);
		}

		public void Reset(float i_min, float i_max)
		{
			m_minValue = Mathf.Min(i_min, i_max);
			m_maxValue = Mathf.Max(i_min, i_max);
		}

		public bool Contains(float value)
		{
			if (m_minValue <= value)
			{
				return m_maxValue >= value;
			}
			return false;
		}

		public override string ToString()
		{
			return $"({m_minValue}, {m_maxValue})";
		}
	}
}
