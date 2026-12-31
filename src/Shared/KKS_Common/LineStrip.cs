using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	public class LineStrip : Graphic
	{
		public int CornerDivisionCount = 1;

		public float LineWidth = 1f;

		public Vector2[] Positions;

		public LineStrip Initialize(Vector2[] points, float lineWidth = 1f)
		{
			return Initialize(points, lineWidth, Color.blue);
		}

		public LineStrip Initialize(Vector2[] points, float lineWidth, Color color)
		{
			LineWidth = lineWidth;
			this.color = color;
			Vector2 offset = new Vector2(base.rectTransform.rect.width, base.rectTransform.rect.height) / 2f;
			Positions = points.Select((Vector2 p) => p / base.canvas.scaleFactor + offset).ToArray();
			SetLayoutDirty();
			return this;
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			CornerDivisionCount = Mathf.Max(CornerDivisionCount, 1);
			Vector2 pivot = base.rectTransform.pivot;
			Vector2 vector = Vector2.Scale(b: base.rectTransform.rect.size, a: -pivot);
			vh.Clear();
			int num = ((Positions != null) ? Positions.Length : 0);
			if (num < 2)
			{
				return;
			}
			int num2 = num - 1;
			for (int i = 0; i < num2; i++)
			{
				Vector2 vector2 = vector + Positions[i];
				Vector2 vector3 = vector + Positions[i + 1];
				AddSegment(vh, vector2, color, LineWidth, vector3, color, LineWidth);
				if (i < num2 - 1)
				{
					Vector2 vector4 = vector + Positions[i + 2];
					Vector2 tangentFrom = (vector3 - vector2).normalized;
					Vector2 normalized = (vector4 - vector3).normalized;
					int tangentCount = CornerDivisionCount + 1;
					float tangentAngle = (0f - Vector2.SignedAngle(tangentFrom, normalized)) * ((float)Math.PI / 180f);
					Vector2[] array = Enumerable.Range(0, tangentCount).Select(delegate(int index)
					{
						float f = Mathf.Lerp(0f, tangentAngle, (float)index / ((float)tangentCount - 1f));
						float num4 = Mathf.Cos(f);
						float num5 = Mathf.Sin(f);
						return new Vector2(num4 * tangentFrom.x + num5 * tangentFrom.y, num4 * tangentFrom.y - num5 * tangentFrom.x);
					}).ToArray();
					for (int num3 = 0; num3 < CornerDivisionCount; num3++)
					{
						AddJoint(vh, vector3, array[num3], array[num3 + 1], color, LineWidth);
					}
				}
			}
		}

		private static void AddJoint(VertexHelper vh, Vector2 p, Vector2 tangentFrom, Vector2 tangentTo, Color color, float width)
		{
			Vector2 vector = width * 0.5f * new Vector2(0f - tangentFrom.y, tangentFrom.x);
			Vector2 vector2 = width * 0.5f * new Vector2(0f - tangentTo.y, tangentTo.x);
			int currentVertCount = vh.currentVertCount;
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.position = p - vector;
			simpleVert.color = color;
			vh.AddVert(simpleVert);
			simpleVert.position = p + vector;
			vh.AddVert(simpleVert);
			simpleVert.position = p + vector2;
			vh.AddVert(simpleVert);
			simpleVert.position = p - vector2;
			vh.AddVert(simpleVert);
			vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			vh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
		}

		private static void AddSegment(VertexHelper vh, Vector2 a, Color colorA, float widthA, Vector2 b, Color colorB, float widthB)
		{
			Vector2 normalized = (b - a).normalized;
			Vector2 vector = new Vector2(0f - normalized.y, normalized.x);
			Vector2 vector2 = widthA * 0.5f * vector;
			Vector2 vector3 = widthB * 0.5f * vector;
			int currentVertCount = vh.currentVertCount;
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.position = a - vector2;
			simpleVert.color = colorA;
			vh.AddVert(simpleVert);
			simpleVert.position = a + vector2;
			vh.AddVert(simpleVert);
			simpleVert.position = b + vector3;
			simpleVert.color = colorB;
			vh.AddVert(simpleVert);
			simpleVert.position = b - vector3;
			vh.AddVert(simpleVert);
			vh.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
			vh.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
		}

		public static Vector2[] Rect2LinePoints(Rect rect)
		{
			return Rect2LinePoints(rect, Vector2.zero);
		}

		public static Vector2[] Rect2LinePoints(Rect rect, Vector2 offset)
		{
			return new Vector2[5]
			{
				new Vector2(rect.x + offset.x, rect.y + offset.y),
				new Vector2(rect.x + offset.x, rect.y + offset.y + rect.height),
				new Vector2(rect.x + offset.x + rect.width, rect.y + offset.y + rect.height),
				new Vector2(rect.x + offset.x + rect.width, rect.y + offset.y),
				new Vector2(rect.x + offset.x, rect.y + offset.y)
			};
		}
	}
}
