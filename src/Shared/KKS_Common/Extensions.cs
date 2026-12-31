using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace KKS_Common
{
	internal static class Extensions
	{
		public static void SetTextWithResize(this Text self, string text, float maxWidth = 0f, float maxHeight = 0f)
		{
			if (!(self.text == text))
			{
				self.text = text;
				self.rectTransform.sizeDelta = (string.IsNullOrEmpty(text) ? Vector2.zero : new Vector2(self.preferredWidth, self.preferredHeight));
				self.rectTransform.sizeDelta = (string.IsNullOrEmpty(text) ? Vector2.zero : new Vector2(self.preferredWidth, self.preferredHeight));
				if (0f < maxWidth && maxWidth < self.rectTransform.rect.width)
				{
					self.rectTransform.sizeDelta = new Vector2(maxWidth, self.rectTransform.rect.height);
				}
				if (0f < maxHeight && maxHeight < self.rectTransform.rect.height)
				{
					self.rectTransform.sizeDelta = new Vector2(self.rectTransform.rect.width, maxHeight);
				}
			}
		}

		public static void SetTextWithResize(this TextMeshProUGUI self, string text)
		{
			if (!(self.text == text))
			{
				self.text = text;
				self.rectTransform.sizeDelta = (string.IsNullOrEmpty(text) ? Vector2.zero : new Vector2(self.preferredWidth, self.preferredHeight));
				self.rectTransform.sizeDelta = (string.IsNullOrEmpty(text) ? Vector2.zero : new Vector2(self.preferredWidth, self.preferredHeight));
			}
		}

		public static Vector2 CalcSize(this GUIStyle self, string text)
		{
			GUIContent content = new GUIContent(text);
			return self.CalcSize(content);
		}

		public static void SetLayerRecursively(this GameObject self, int layer)
		{
			self.layer = layer;
			Array.ForEach(self.GetComponentsInChildren<Transform>(includeInactive: true), delegate(Transform t)
			{
				t.gameObject.layer = layer;
			});
		}

		public static void ChangeLayerRecursively(this GameObject self, int fromLayer, int toLayer)
		{
			if (self.layer == fromLayer)
			{
				self.layer = toLayer;
			}
			foreach (GameObject item in from tr in self.GetComponentsInChildren<Transform>(includeInactive: true)
				select tr.gameObject into obj
				where fromLayer == obj.layer
				select obj)
			{
				item.layer = toLayer;
			}
		}

		public static bool SetLayerIfDifferent(this GameObject self, Def.Layer layer)
		{
			return self.SetLayerIfDifferent((int)layer);
		}

		public static bool SetLayerIfDifferent(this GameObject self, int layer)
		{
			if (self.layer == layer)
			{
				return false;
			}
			self.layer = layer;
			return true;
		}

		public static string GetFullPath(this UnityEngine.Component self, int maxLength = 0)
		{
			return self.transform.GetFullPath(maxLength);
		}

		public static string GetFullPath(this GameObject self, int maxLength = 0)
		{
			return self.transform.GetFullPath(maxLength);
		}

		public static string GetFullPath(this Transform self, int maxLength = 0)
		{
			return Utl.FullPathTransform(self, maxLength);
		}

		public static int GetRuntimeEventCount(this UnityEventBase unityEvent)
		{
			Type typeFromHandle = typeof(UnityEventBase);
			Assembly assembly = Assembly.GetAssembly(typeFromHandle);
			Type type = assembly.GetType("UnityEngine.Events.InvokableCallList");
			Type type2 = assembly.GetType("UnityEngine.Events.BaseInvokableCall");
			Type type3 = typeof(List<>).MakeGenericType(type2);
			FieldInfo field = typeFromHandle.GetField("m_Calls", BindingFlags.Instance | BindingFlags.NonPublic);
			FieldInfo field2 = type.GetField("m_RuntimeCalls", BindingFlags.Instance | BindingFlags.NonPublic);
			object value = field.GetValue(unityEvent);
			object value2 = field2.GetValue(value);
			return (int)type3.GetProperty("Count").GetValue(value2, null);
		}

		public static TV GetOrDefault<TK, TV>(this Dictionary<TK, TV> dic, TK key, TV defaultValue = default(TV))
		{
			if (!dic.TryGetValue(key, out var value))
			{
				return defaultValue;
			}
			return value;
		}

		public static GameObject FindLoop(this Transform transform, string name)
		{
			if (string.Compare(name, transform.gameObject.name) == 0)
			{
				return transform.gameObject;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				GameObject gameObject = transform.GetChild(i).FindLoop(name);
				if (null != gameObject)
				{
					return gameObject;
				}
			}
			return null;
		}

		public static void RemoveAll<T>(this T[] values)
		{
			values.DisposeAll();
			values = new T[0];
		}

		public static void DisposeAll<T>(this IEnumerable<T> values)
		{
			if (values == null)
			{
				return;
			}
			foreach (T value in values)
			{
				if (value is IDisposable disposable)
				{
					disposable.Dispose();
					IDisposable disposable2 = null;
				}
			}
		}

		public static Color ChangeAlpha(this Color self, float alpha)
		{
			self = new Color(self.r, self.g, self.b, alpha);
			return self;
		}

		public static void NewOrder<T>(this List<T> list, Predicate<T> match, int newOrder, Func<T, T> clone)
		{
			if (newOrder > list.Count)
			{
				throw new ArgumentOutOfRangeException("newOrder");
			}
			T val = list.Find((T c) => match(c));
			if (val == null)
			{
				throw new KeyNotFoundException("There are no elements.");
			}
			int num = list.IndexOf(val, 0);
			if (newOrder != num + 1)
			{
				int index = ((newOrder > num) ? newOrder : (newOrder - 1));
				T item = clone(val);
				list.Insert(index, item);
				list.Remove(val);
			}
		}

		public static IEnumerable<IEnumerable<T>> Chunks<T>(this IEnumerable<T> list, int size)
		{
			while (list.Any())
			{
				yield return list.Take(size);
				list = list.Skip(size);
			}
		}

		public static Vector2Int PositionRightTop(this RectTransform self, float scale = 0f)
		{
			return self.PositionCenter(scale) + Vector2Int.right * (int)self.rect.width / 2 - Vector2Int.up * (int)self.rect.height / 2;
		}

		public static Vector2Int PositionCenter(this RectTransform self, float scale = 0f)
		{
			scale = ((0f == scale) ? self.GetComponentInParent<Canvas>().scaleFactor : scale);
			return Vector2Int.CeilToInt(new Vector2(self.position.x / scale, (float)Screen.height / scale - self.position.y / scale));
		}

		public static RectTransform ParentRectTransform(this RectTransform self)
		{
			RectTransform[] componentsInParent = self.parent.GetComponentsInParent<RectTransform>(includeInactive: true);
			int num = 0;
			if (num < componentsInParent.Length)
			{
				return componentsInParent[num];
			}
			return null;
		}

		public static Vector3 GetTotalScale(this Transform self)
		{
			float min = 0.01f;
			Vector3 vector = Vector3.one;
			foreach (Transform item in from tr in self.GetComponentsInParent<Transform>(includeInactive: true)
				where min < tr.localScale.x || min < tr.localScale.y || min < tr.localScale.z
				select tr)
			{
				vector = Vector3.Scale(vector, item.localScale);
			}
			return vector;
		}

		internal static string GetDescription(this ChaUtl.ClothesState clothesState)
		{
			return ((DescriptionAttribute)clothesState.GetType().GetMember(clothesState.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0]).Description;
		}

		internal static string GetDescription(this ChaUtl.CoordinateType coordinateType)
		{
			return ((DescriptionAttribute)coordinateType.GetType().GetMember(coordinateType.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0]).Description;
		}

		internal static string GetDescription(this MaleShader.Part part)
		{
			return ((DescriptionAttribute)part.GetType().GetMember(part.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0]).Description;
		}

		public static void SetColorPropertyBlock(this Renderer renderer, string propertyName, Color color)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetColor(propertyName.StartsWith("_") ? propertyName : ("_" + propertyName), color);
			renderer.SetPropertyBlock(materialPropertyBlock);
		}

		public static void SetFloatPropertyBlock(this Renderer renderer, string propertyName, float value)
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			renderer.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetFloat(propertyName.StartsWith("_") ? propertyName : ("_" + propertyName), value);
			renderer.SetPropertyBlock(materialPropertyBlock);
		}

		public static void ClearPropertyBlock(this Renderer renderer)
		{
			renderer.SetPropertyBlock(new MaterialPropertyBlock());
		}

		public static T CopyFrom<T>(this T self, T other) where T : UnityEngine.Component
		{
			Type typeFromHandle = typeof(T);
			FieldInfo[] fields = typeFromHandle.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsStatic)
				{
					fieldInfo.SetValue(self, fieldInfo.GetValue(other));
				}
			}
			PropertyInfo[] properties = typeFromHandle.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite && propertyInfo.CanRead && !(propertyInfo.Name == "name"))
				{
					propertyInfo.SetValue(self, propertyInfo.GetValue(other));
				}
			}
			return self;
		}

		public static T AddComponent<T>(this GameObject self, T other) where T : UnityEngine.Component
		{
			return self.AddComponent<T>().CopyFrom(other);
		}

		public static bool IsIndexOutOfRange<T>(this T[] array, int index)
		{
			if (array != null && index >= 0)
			{
				return index >= array.Length;
			}
			return true;
		}

		public static bool IsIndexOutOfRange<T>(this List<T> list, int index)
		{
			if (list != null && index >= 0)
			{
				return index >= list.Count;
			}
			return true;
		}

		public static bool IsIndexOutOfRangeOrNull<T>(this T[] array, int index)
		{
			if (array != null && index >= 0 && index < array.Length)
			{
				return array[index] == null;
			}
			return true;
		}

		public static bool IsIndexOutOfRangeOrNull<T>(this List<T> list, int index)
		{
			if (list != null && index >= 0 && index < list.Count)
			{
				return list[index] == null;
			}
			return true;
		}

		public static bool TryGetValue<T>(this T[] array, int index, out T value)
		{
			if (array.IsIndexOutOfRangeOrNull(index))
			{
				value = default(T);
				return false;
			}
			value = array[index];
			return true;
		}

		public static bool TryGetValue<T>(this List<T> list, int index, out T value)
		{
			if (list.IsIndexOutOfRangeOrNull(index))
			{
				value = default(T);
				return false;
			}
			value = list[index];
			return true;
		}
	}
}
