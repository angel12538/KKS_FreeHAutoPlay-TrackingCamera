using System;

namespace UnityEngine.UI.Extensions.EasingCore
{
	public static class Easing
	{
		public static EasingFunction Get(Ease type)
		{
			switch (type)
			{
			case Ease.Linear:
				return linear;
			case Ease.InBack:
				return inBack;
			case Ease.InBounce:
				return inBounce;
			case Ease.InCirc:
				return inCirc;
			case Ease.InCubic:
				return inCubic;
			case Ease.InElastic:
				return inElastic;
			case Ease.InExpo:
				return inExpo;
			case Ease.InQuad:
				return inQuad;
			case Ease.InQuart:
				return inQuart;
			case Ease.InQuint:
				return inQuint;
			case Ease.InSine:
				return inSine;
			case Ease.OutBack:
				return outBack;
			case Ease.OutBounce:
				return outBounce;
			case Ease.OutCirc:
				return outCirc;
			case Ease.OutCubic:
				return outCubic;
			case Ease.OutElastic:
				return outElastic;
			case Ease.OutExpo:
				return outExpo;
			case Ease.OutQuad:
				return outQuad;
			case Ease.OutQuart:
				return outQuart;
			case Ease.OutQuint:
				return outQuint;
			case Ease.OutSine:
				return outSine;
			case Ease.InOutBack:
				return inOutBack;
			case Ease.InOutBounce:
				return inOutBounce;
			case Ease.InOutCirc:
				return inOutCirc;
			case Ease.InOutCubic:
				return inOutCubic;
			case Ease.InOutElastic:
				return inOutElastic;
			case Ease.InOutExpo:
				return inOutExpo;
			case Ease.InOutQuad:
				return inOutQuad;
			case Ease.InOutQuart:
				return inOutQuart;
			case Ease.InOutQuint:
				return inOutQuint;
			case Ease.InOutSine:
				return inOutSine;
			default:
				return linear;
			}
			float inBack(float t)
			{
				return t * t * t - t * Mathf.Sin(t * (float)Math.PI);
			}
			float inBounce(float t)
			{
				return 1f - outBounce(1f - t);
			}
			float inCirc(float t)
			{
				return 1f - Mathf.Sqrt(1f - t * t);
			}
			float inCubic(float t)
			{
				return t * t * t;
			}
			float inElastic(float t)
			{
				return Mathf.Sin(20.420353f * t) * Mathf.Pow(2f, 10f * (t - 1f));
			}
			float inExpo(float t)
			{
				if (!Mathf.Approximately(0f, t))
				{
					return Mathf.Pow(2f, 10f * (t - 1f));
				}
				return t;
			}
			float inOutBack(float t)
			{
				if (!(t < 0.5f))
				{
					return 0.5f * outBack(2f * t - 1f) + 0.5f;
				}
				return 0.5f * inBack(2f * t);
			}
			float inOutBounce(float t)
			{
				if (!(t < 0.5f))
				{
					return 0.5f * outBounce(2f * t - 1f) + 0.5f;
				}
				return 0.5f * inBounce(2f * t);
			}
			float inOutCirc(float t)
			{
				if (!(t < 0.5f))
				{
					return 0.5f * (Mathf.Sqrt((0f - (2f * t - 3f)) * (2f * t - 1f)) + 1f);
				}
				return 0.5f * (1f - Mathf.Sqrt(1f - 4f * (t * t)));
			}
			float inOutCubic(float t)
			{
				if (!(t < 0.5f))
				{
					return 0.5f * inCubic(2f * t - 2f) + 1f;
				}
				return 4f * t * t * t;
			}
			float inOutElastic(float t)
			{
				if (!(t < 0.5f))
				{
					return 0.5f * (Mathf.Sin(-20.420353f * (2f * t - 1f + 1f)) * Mathf.Pow(2f, -10f * (2f * t - 1f)) + 2f);
				}
				return 0.5f * Mathf.Sin(20.420353f * (2f * t)) * Mathf.Pow(2f, 10f * (2f * t - 1f));
			}
			float inOutExpo(float v)
			{
				if (!Mathf.Approximately(0f, v) && !Mathf.Approximately(1f, v))
				{
					if (!(v < 0.5f))
					{
						return -0.5f * Mathf.Pow(2f, -20f * v + 10f) + 1f;
					}
					return 0.5f * Mathf.Pow(2f, 20f * v - 10f);
				}
				return v;
			}
			float inOutQuad(float t)
			{
				if (!(t < 0.5f))
				{
					return -2f * t * t + 4f * t - 1f;
				}
				return 2f * t * t;
			}
			float inOutQuart(float t)
			{
				if (!(t < 0.5f))
				{
					return -8f * inQuart(t - 1f) + 1f;
				}
				return 8f * inQuart(t);
			}
			float inOutQuint(float t)
			{
				if (!(t < 0.5f))
				{
					return 0.5f * inQuint(2f * t - 2f) + 1f;
				}
				return 16f * inQuint(t);
			}
			float inOutSine(float t)
			{
				return 0.5f * (1f - Mathf.Cos(t * (float)Math.PI));
			}
			float inQuad(float t)
			{
				return t * t;
			}
			float inQuart(float t)
			{
				return t * t * t * t;
			}
			float inQuint(float t)
			{
				return t * t * t * t * t;
			}
			float inSine(float t)
			{
				return Mathf.Sin((t - 1f) * ((float)Math.PI / 2f)) + 1f;
			}
			float linear(float t)
			{
				return t;
			}
			float outBack(float t)
			{
				return 1f - inBack(1f - t);
			}
			float outBounce(float t)
			{
				if (!(t < 0.36363637f))
				{
					if (!(t < 0.72727275f))
					{
						if (!(t < 0.9f))
						{
							return 10.8f * t * t - 20.52f * t + 10.72f;
						}
						return 12.066482f * t * t - 19.635458f * t + 8.898061f;
					}
					return 9.075f * t * t - 9.9f * t + 3.4f;
				}
				return 121f * t * t / 16f;
			}
			float outCirc(float t)
			{
				return Mathf.Sqrt((2f - t) * t);
			}
			float outCubic(float t)
			{
				return inCubic(t - 1f) + 1f;
			}
			float outElastic(float t)
			{
				return Mathf.Sin(-20.420353f * (t + 1f)) * Mathf.Pow(2f, -10f * t) + 1f;
			}
			float outExpo(float t)
			{
				if (!Mathf.Approximately(1f, t))
				{
					return 1f - Mathf.Pow(2f, -10f * t);
				}
				return t;
			}
			float outQuad(float t)
			{
				return (0f - t) * (t - 2f);
			}
			float outQuart(float t)
			{
				float num = t - 1f;
				return num * num * num * (1f - t) + 1f;
			}
			float outQuint(float t)
			{
				return inQuint(t - 1f) + 1f;
			}
			float outSine(float t)
			{
				return Mathf.Sin(t * ((float)Math.PI / 2f));
			}
		}
	}
}
