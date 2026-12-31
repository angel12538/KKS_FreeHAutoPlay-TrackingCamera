using UnityEngine;

namespace KKS_Common
{
	internal struct HSV
	{
		public float H;

		public float S;

		public float V;

		public HSV(float h, float s, float v)
		{
			H = h;
			S = s;
			V = v;
		}

		public static HSV ToHSV(Color color)
		{
			Color.RGBToHSV(new Color(color.r, color.g, color.b, color.a), out var H, out var S, out var V);
			return new HSV(H, S, V);
		}

		public Color ToRGB()
		{
			return ToRGB(this);
		}

		public static Color ToRGB(HSV hsv)
		{
			return Color.HSVToRGB(hsv.H, hsv.S, hsv.V);
		}

		public override string ToString()
		{
			return "(" + H.ToString("f2") + ", " + S.ToString("f2") + ", " + V.ToString("f2") + ")";
		}
	}
}
