using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Sideloader;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_Common
{
	public static class Utl
	{
		public class IntervalTime
		{
			private float min;

			private float max;

			public float timeLeft { get; private set; }

			public float elapsedTime { get; private set; }

			public float totalTime { get; private set; }

			public IntervalTime()
				: this(4.5f, 7.5f)
			{
			}

			public IntervalTime(float interval)
				: this(interval, interval)
			{
			}

			public IntervalTime(float min, float max)
			{
				this.min = min;
				this.max = max;
				Reset();
			}

			public void Reset()
			{
				if (min == max)
				{
					Reset(max);
				}
				else
				{
					Reset(UnityEngine.Random.Range(min, max));
				}
			}

			public void Reset(float seconds)
			{
				totalTime = seconds;
				timeLeft = seconds;
				elapsedTime = 0f;
			}

			public void ShortenTime(float seconds)
			{
				if (timeLeft > seconds)
				{
					timeLeft -= seconds;
					elapsedTime += seconds;
				}
				else
				{
					Reset();
				}
			}

			public void ExtendTime(float seconds)
			{
				totalTime += seconds;
				timeLeft += seconds;
			}

			public void ChangeIntervalTime(float seconds)
			{
				ChangeIntervalTime(seconds, seconds);
			}

			public void ChangeIntervalTime(float min, float max)
			{
				this.min = min;
				this.max = max;
				Reset();
			}

			public bool Next()
			{
				timeLeft -= Time.deltaTime;
				elapsedTime += Time.deltaTime;
				if (0f >= timeLeft)
				{
					Reset();
					return true;
				}
				return false;
			}
		}

		public class RandomSelect<T>
		{
			private List<T> history = new List<T>();

			private T[] list;

			private int limit;

			private int index;

			private RandomSelectMode mode;

			private RandomSelect()
			{
				limit = 0;
				index = 0;
				mode = RandomSelectMode.Random;
			}

			public RandomSelect(T[] list, RandomSelectMode mode = RandomSelectMode.Random)
				: this(list, list.Length - 2, mode)
			{
			}

			public RandomSelect(params T[] list)
				: this(list, list.Length - 2, RandomSelectMode.Random)
			{
			}

			public RandomSelect(T[] list, int limit, RandomSelectMode mode = RandomSelectMode.Random)
				: this()
			{
				this.list = list;
				this.limit = ((0 < limit) ? limit : 0);
				this.mode = mode;
			}

			public T Next()
			{
				return Next(mode);
			}

			public T Next(RandomSelectMode mode)
			{
				if (mode == RandomSelectMode.Random)
				{
					switch (list.Length)
					{
					case 1:
						return list[index];
					case 2:
						index++;
						if (list.Length <= index)
						{
							index = 0;
						}
						return list[index];
					default:
						if (0 < limit)
						{
							T val;
							do
							{
								val = list[UnityEngine.Random.Range(0, list.Length)];
							}
							while (history.Contains(val));
							Add(val);
							return val;
						}
						return list[UnityEngine.Random.Range(0, list.Length)];
					}
				}
				if (list.Length == 1)
				{
					return list[index];
				}
				index++;
				if (list.Length <= index)
				{
					index = 0;
				}
				return list[index];
			}

			public void Add(T val)
			{
				history.Add(val);
				if (limit < history.Count)
				{
					history.RemoveRange(0, history.Count - limit);
				}
			}

			public T Max()
			{
				return list.Max();
			}
		}

		public enum RandomSelectMode
		{
			Random,
			Sequential
		}

		public class RandomSelectByIndex<T>
		{
			private T[] list;

			private RandomSelect<int> randomIndex;

			private T lastVal;

			private int index;

			private RandomSelectMode mode;

			public T Now => lastVal;

			public T[] List => list;

			private RandomSelectByIndex()
			{
				index = 0;
			}

			public RandomSelectByIndex(T[] list, RandomSelectMode mode = RandomSelectMode.Random)
				: this()
			{
				Reset(mode, list);
			}

			public void Reset(params T[] list)
			{
				Reset(RandomSelectMode.Random, list);
			}

			public void Reset(RandomSelectMode mode = RandomSelectMode.Random, params T[] list)
			{
				this.mode = mode;
				this.list = list;
				randomIndex = new RandomSelect<int>(Enumerable.Range(0, this.list.Length).ToArray());
				if (mode == RandomSelectMode.Random)
				{
					lastVal = list[UnityEngine.Random.Range(0, this.list.Length)];
				}
				else
				{
					lastVal = list[0];
				}
			}

			public T Next()
			{
				return Next(mode);
			}

			public T Next(RandomSelectMode mode)
			{
				T result;
				if (mode == RandomSelectMode.Random)
				{
					int num = list.Length;
					if (num != 1)
					{
						if (num == 2)
						{
							index++;
							if (list.Length <= index)
							{
								index = 0;
							}
							result = list[index];
						}
						else
						{
							object obj;
							do
							{
								result = list[randomIndex.Next()];
								obj = lastVal;
							}
							while (result.Equals(obj));
						}
					}
					else
					{
						result = list[index];
					}
				}
				else if (list.Length == 1)
				{
					result = list[index];
				}
				else
				{
					index++;
					if (list.Length <= index)
					{
						index = 0;
					}
					result = list[index];
				}
				lastVal = result;
				return result;
			}

			public void Add(T val)
			{
				randomIndex.Add(Array.IndexOf(list, val));
				lastVal = val;
			}
		}

		public class ObjectDumper
		{
			private int _level;

			private readonly int _indentSize;

			private readonly StringBuilder _stringBuilder;

			private readonly List<int> _hashListOfFoundElements;

			private ObjectDumper(int indentSize)
			{
				_indentSize = indentSize;
				_stringBuilder = new StringBuilder();
				_hashListOfFoundElements = new List<int>();
			}

			public static string Dump(object element)
			{
				return Dump(element, 2);
			}

			public static string Dump(object element, int indentSize)
			{
				return new ObjectDumper(indentSize).DumpElement(element);
			}

			private string DumpElement(object element)
			{
				if (element == null || element is ValueType || element is string)
				{
					Write(FormatValue(element));
				}
				else
				{
					Type type = element.GetType();
					if (!typeof(IEnumerable).IsAssignableFrom(type))
					{
						Write("{{{0}}}", type.FullName);
						_hashListOfFoundElements.Add(element.GetHashCode());
						_level++;
					}
					if (element is IEnumerable enumerable)
					{
						foreach (object item in enumerable)
						{
							if (item is IEnumerable && !(item is string))
							{
								_level++;
								DumpElement(item);
								_level--;
							}
							else if (!AlreadyTouched(item))
							{
								DumpElement(item);
							}
							else
							{
								Write("{{{0}}} <-- bidirectional reference found", item.GetType().FullName);
							}
						}
					}
					else
					{
						MemberInfo[] members = element.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public);
						foreach (MemberInfo memberInfo in members)
						{
							FieldInfo fieldInfo = memberInfo as FieldInfo;
							PropertyInfo propertyInfo = memberInfo as PropertyInfo;
							if (fieldInfo == null && propertyInfo == null)
							{
								continue;
							}
							Type type2 = ((fieldInfo != null) ? fieldInfo.FieldType : propertyInfo.PropertyType);
							object obj = ((fieldInfo != null) ? fieldInfo.GetValue(element) : propertyInfo.GetValue(element, null));
							if (type2.IsValueType || type2 == typeof(string))
							{
								Write("{0}: {1}", memberInfo.Name, FormatValue(obj));
								continue;
							}
							bool flag = typeof(IEnumerable).IsAssignableFrom(type2);
							Write("{0}: {1}", memberInfo.Name, flag ? "..." : "{ }");
							bool num = !flag && AlreadyTouched(obj);
							_level++;
							if (!num)
							{
								DumpElement(obj);
							}
							else
							{
								Write("{{{0}}} <-- bidirectional reference found", obj.GetType().FullName);
							}
							_level--;
						}
					}
					if (!typeof(IEnumerable).IsAssignableFrom(type))
					{
						_level--;
					}
				}
				return _stringBuilder.ToString();
			}

			private bool AlreadyTouched(object value)
			{
				if (value == null)
				{
					return false;
				}
				int hashCode = value.GetHashCode();
				for (int i = 0; i < _hashListOfFoundElements.Count; i++)
				{
					if (_hashListOfFoundElements[i] == hashCode)
					{
						return true;
					}
				}
				return false;
			}

			private void Write(string value, params object[] args)
			{
				string text = new string(' ', _level * _indentSize);
				if (args != null)
				{
					value = string.Format(value, args);
				}
				_stringBuilder.AppendLine(text + value);
			}

			private string FormatValue(object o)
			{
				if (o == null)
				{
					return "null";
				}
				if (o is DateTime dateTime)
				{
					return dateTime.ToShortDateString();
				}
				if (o is string)
				{
					return $"\"{o}\"";
				}
				if (o is char && (char)o == '\0')
				{
					return string.Empty;
				}
				if (o is ValueType)
				{
					return o.ToString();
				}
				if (o is IEnumerable)
				{
					return "...";
				}
				return "{ }";
			}
		}

		public class Progress
		{
			public int count;

			public DateTime start;

			public DateTime lastProcessEnd;

			public TimeSpan average;

			public TimeSpan remaining;

			public TimeSpan total;

			private List<TimeSpan> processTimes;

			private Progress()
			{
				average = TimeSpan.Zero;
				remaining = TimeSpan.Zero;
				total = TimeSpan.Zero;
				processTimes = new List<TimeSpan>();
			}

			public Progress(int count)
				: this()
			{
				this.count = count;
				start = DateTime.Now;
				lastProcessEnd = start;
			}

			public string Add()
			{
				processTimes.Add(DateTime.Now - lastProcessEnd);
				int num = processTimes.Count();
				lastProcessEnd = DateTime.Now;
				total = lastProcessEnd - start;
				average = TimeSpan.FromTicks(total.Ticks / num);
				remaining = TimeSpan.FromTicks(average.Ticks * (count - num));
				if (count > num)
				{
					return $"{num}/{count}" + $" {processTimes.Last().TotalSeconds:0.0}s" + " " + ((1 < num) ? ("(" + AverageString() + ")") : "") + " " + TotalString() + "<" + RemainingString() + "(" + DateTime.Now.Add(remaining).ToString("HH:mm:ss") + ") " + ((float)num / (float)count * 100f).ToString("0") + "%";
				}
				return $"{num}/{count}" + " " + AverageString() + " " + TotalString() + " (" + DateTime.Now.ToString("HH:mm:ss") + ") " + ((float)num / (float)count * 100f).ToString("0") + "%";
			}

			public string TotalString()
			{
				return TimeSpanString(total);
			}

			public string RemainingString()
			{
				return TimeSpanString(remaining);
			}

			public string AverageString()
			{
				return average.TotalSeconds.ToString("0.0") + "s/it";
			}
		}

		public static readonly Font DefaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

		private static readonly string LogFileName = "log_" + Assembly.GetExecutingAssembly().GetName().Name + ".txt";

		public static readonly BindingFlags bfAll = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

		public static bool RandomBool => Random01 == 0;

		public static int Random01 => UnityEngine.Random.Range(0, 2);

		public static Vector3 GetWorldScale(Transform transform, bool skipZero = false)
		{
			Vector3 vector = transform.localScale;
			Transform parent = transform.parent;
			while (parent != null)
			{
				if ($"{Vector3.zero}" != $"{parent.localScale}" || !skipZero)
				{
					vector = Vector3.Scale(vector, parent.localScale);
				}
				parent = parent.parent;
			}
			return vector;
		}

		public static Vector2 GetRectSize(RectTransform self)
		{
			RectTransform rectTransform = self.parent as RectTransform;
			if (rectTransform == null)
			{
				return new Vector2(self.rect.width, self.rect.height);
			}
			if (rectTransform.anchorMin == rectTransform.anchorMax)
			{
				return rectTransform.sizeDelta;
			}
			Vector2 rectSize = GetRectSize(rectTransform);
			Vector2 vector = self.anchorMax - self.anchorMin;
			float x = rectSize.x * vector.x + self.sizeDelta.x;
			float y = rectSize.y * vector.y + self.sizeDelta.y;
			return new Vector2(x, y);
		}

		public static FieldInfo GetFieldInfo<T>(string name)
		{
			return typeof(T).GetField(name, bfAll);
		}

		public static bool IsJapanese(string text)
		{
			return Regex.IsMatch(text, "[\\p{IsHiragana}\\p{IsKatakana}\\p{IsCJKUnifiedIdeographs}]+");
		}

		public static TResult GetFieldValue<T, TResult>(T inst, string name)
		{
			if (inst == null)
			{
				return default(TResult);
			}
			FieldInfo fieldInfo = GetFieldInfo<T>(name);
			if (fieldInfo.Equals(null))
			{
				return default(TResult);
			}
			return (TResult)fieldInfo.GetValue(inst);
		}

		public static void SetFieldValue<T>(object inst, string name, object val)
		{
			FieldInfo fieldInfo = GetFieldInfo<T>(name);
			if (fieldInfo != null)
			{
				fieldInfo.SetValue(inst, val);
			}
		}

		public static TResult GetPropertyValue<T, TResult>(T inst, string name)
		{
			if (inst == null)
			{
				return default(TResult);
			}
			PropertyInfo property = typeof(T).GetProperty(name, bfAll);
			if (property.Equals(null))
			{
				return default(TResult);
			}
			return (TResult)property.GetValue(inst);
		}

		public static int GetPix(int i)
		{
			return (int)((1f + ((float)Screen.width / 1280f - 1f) * 0.6f) * (float)i);
		}

		public static T CopyComponent<T>(T original, GameObject destination) where T : Component
		{
			Type type = original.GetType();
			T val = destination.GetComponent(type) as T;
			if (!val)
			{
				val = destination.AddComponent(type) as T;
			}
			FieldInfo[] fields = type.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsStatic)
				{
					fieldInfo.SetValue(val, fieldInfo.GetValue(original));
				}
			}
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite && propertyInfo.CanWrite && !(propertyInfo.Name == "name"))
				{
					propertyInfo.SetValue(val, propertyInfo.GetValue(original, null), null);
				}
			}
			return val;
		}

		public static bool IsHalfByRegex(string target)
		{
			return new Regex("^[ -~ｦ-ﾟ]+$").IsMatch(target);
		}

		public static Text CreateText(Transform parent, string name, string text, int fontSize, Color color, TextAnchor anchor = TextAnchor.UpperLeft)
		{
			GameObject gameObject = CreateUIElementRoot(name, Vector2.zero, parent, worldPositionStays: false);
			Text text2 = gameObject.AddComponent<Text>();
			gameObject.AddComponent<Outline>();
			text2.font = DefaultFont;
			text2.color = color;
			text2.fontSize = fontSize;
			text2.alignment = anchor;
			text2.rectTransform.pivot = Pivot(anchor);
			text2.raycastTarget = false;
			text2.SetTextWithResize(text);
			return text2;
		}

		public static Vector2 Pivot(TextAnchor anchor)
		{
			Vector2 result = new Vector2(0.5f, 0.5f);
			switch (anchor)
			{
			case TextAnchor.UpperLeft:
			case TextAnchor.MiddleLeft:
			case TextAnchor.LowerLeft:
				result.x = 0f;
				break;
			case TextAnchor.UpperRight:
			case TextAnchor.MiddleRight:
			case TextAnchor.LowerRight:
				result.x = 1f;
				break;
			}
			switch (anchor)
			{
			case TextAnchor.UpperLeft:
			case TextAnchor.UpperCenter:
			case TextAnchor.UpperRight:
				result.y = 1f;
				break;
			case TextAnchor.LowerLeft:
			case TextAnchor.LowerCenter:
			case TextAnchor.LowerRight:
				result.y = 0f;
				break;
			}
			return result;
		}

		public static string PictMenuBase64tex(PictType pictType)
		{
			switch (pictType)
			{
			case PictType.HUMAN:
				return Icons.base64texHuman;
			case PictType.RIGHT:
				return Icons.base64texRight;
			case PictType.LEFT:
				return Icons.base64texLeft;
			case PictType.UP:
				return Icons.base64texUp;
			case PictType.DOWN:
				return Icons.base64texDown;
			case PictType.ZOOMIN:
				return Icons.base64texZoomIn;
			case PictType.ZOOMOUT:
				return Icons.base64texZoomOut;
			case PictType.PLAY:
				return Icons.base64texPlay;
			case PictType.LIGHT:
				return Icons.base64texLight;
			case PictType.DEG90:
				return Icons.base64texDeg90;
			case PictType.DEG180:
				return Icons.base64texDeg180;
			case PictType.FEMALE:
				return Icons.base64texFemale;
			case PictType.CHECK:
				return Icons.base64texCheck;
			case PictType.MENU:
				return Icons.base64texMenu;
			case PictType.DROPDOWN:
				return Icons.base64texDropdown;
			case PictType.PLAY2:
				return Icons.base64texPlay2;
			case PictType.PAUSE:
				return Icons.base64texPause;
			case PictType.STOP:
				return Icons.base64texStop;
			case PictType.RESET:
				return Icons.base64texReset;
			case PictType.GEAR:
				return Icons.base64texGear;
			case PictType.IMPORT:
				return Icons.base64texImport;
			case PictType.EXPORT:
				return Icons.base64texExport;
			case PictType.NEXT:
				return Icons.base64texNext;
			case PictType.CANCEL:
				return Icons.base64texCancel;
			case PictType.ROUND_AXIS:
				return Icons.base64texRoundAxis;
			case PictType.INVISIBLE:
				return Icons.base64texInvisible;
			case PictType.CLOSE:
				return Icons.base64texClose;
			case PictType.CHANGE:
				return Icons.base64texChange;
			case PictType.VIDEOCAMERA:
				return Icons.base64texVideoCamera;
			case PictType.CLOTHES:
				return Icons.base64texClothes;
			case PictType.ORIENTATION:
				return Icons.base64texOrientation;
			case PictType.CIRCLE:
				return Icons.base64texCircle;
			case PictType.INFO:
				return Icons.base64texIconInfo;
			case PictType.WARNING:
				return Icons.base64texIconWarning;
			case PictType.ERROR:
				return Icons.base64texIconError;
			case PictType.TRASH:
				return Icons.base64texIconTrash;
			case PictType.TOP:
				return Icons.base64texIconTop;
			case PictType.BOTTOM:
				return Icons.base64texIconBottom;
			case PictType.SHRINK:
				return Icons.base64texIconShrink;
			case PictType.RELOAD:
				return Icons.base64texIconReload;
			case PictType.FILL:
				return Icons.base64texIconFill;
			case PictType.EXPAND:
				return Icons.base64texIconExpand;
			case PictType.RESIZE:
				return Icons.base64texIconResize;
			case PictType.SCREEN01:
				return Icons.base64texIconScreen01;
			case PictType.SCREEN02:
				return Icons.base64texIconScreen02;
			case PictType.SCREEN03:
				return Icons.base64texIconScreen03;
			case PictType.SCREEN04:
				return Icons.base64texIconScreen04;
			case PictType.SCREEN05:
				return Icons.base64texIconScreen05;
			case PictType.SCREEN06:
				return Icons.base64texIconScreen06;
			case PictType.SCREEN07:
				return Icons.base64texIconScreen07;
			case PictType.SCREEN08:
				return Icons.base64texIconScreen08;
			case PictType.SCREEN09:
				return Icons.base64texIconScreen09;
			case PictType.SCREEN10:
				return Icons.base64texIconScreen10;
			default:
				return Icons.base64texGear;
			}
		}

		public static GameObject CreateUIElementRoot(string name, Vector2 size, Transform parent = null, bool worldPositionStays = true)
		{
			GameObject gameObject = NewGameObject(name, parent, worldPositionStays);
			gameObject.AddComponent<RectTransform>().sizeDelta = size;
			return gameObject;
		}

		public static byte[] GetEmbeddedResource(string resourceFileName, Assembly containingAssembly = null)
		{
			if (containingAssembly == null)
			{
				containingAssembly = Assembly.GetCallingAssembly();
			}
			string name = containingAssembly.GetManifestResourceNames().Single((string str) => str.EndsWith(resourceFileName));
			using (Stream stream = containingAssembly.GetManifestResourceStream(name))
			{
				return (stream ?? throw new InvalidOperationException("The resource " + resourceFileName + " was not found")).ReadAllBytes();
			}
		}

		public static byte[] ReadAllBytes(this Stream input)
		{
			byte[] array = new byte[16384];
			using (MemoryStream memoryStream = new MemoryStream())
			{
				int count;
				while ((count = input.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
				return memoryStream.ToArray();
			}
		}

		public static Texture2D LoadTexture(byte[] texData)
		{
			Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false);
			MethodInfo method = typeof(Texture2D).GetMethod("LoadImage", new Type[1] { typeof(byte[]) });
			if (method != null)
			{
				method.Invoke(texture2D, new object[1] { texData });
			}
			else
			{
				Type type = Type.GetType("UnityEngine.ImageConversion, UnityEngine.ImageConversionModule");
				if (type == null)
				{
					throw new ArgumentNullException("converter");
				}
				MethodInfo method2 = type.GetMethod("LoadImage", new Type[2]
				{
					typeof(Texture2D),
					typeof(byte[])
				});
				if (method2 == null)
				{
					throw new ArgumentNullException("converterMethod");
				}
				method2.Invoke(null, new object[2] { texture2D, texData });
			}
			return texture2D;
		}

		public static Texture2D CreateReadabeTexture2D(Texture2D texture2d)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(texture2d.width, texture2d.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
			Graphics.Blit(texture2d, temporary);
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = temporary;
			Texture2D texture2D = new Texture2D(texture2d.width, texture2d.height);
			texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			return texture2D;
		}

		public static Canvas CreateCanvas(Transform parent, string name = null, RenderMode renderMode = RenderMode.ScreenSpaceOverlay, Camera camera = null, bool addCamera = false)
		{
			GameObject gameObject = NewGameObject(string.IsNullOrWhiteSpace(name) ? "Canvas" : name, parent, worldPositionStays: false);
			gameObject.layer = LayerMask.NameToLayer("UI");
			Canvas canvas = gameObject.AddComponent<Canvas>();
			if (RenderMode.ScreenSpaceCamera == renderMode)
			{
				if (addCamera)
				{
					Camera camera2 = NewGameObject("Camera", gameObject.transform, worldPositionStays: false).AddComponent<Camera>();
					if (null != camera)
					{
						camera2.rect = camera.rect;
					}
					camera2.nearClipPlane = -10f;
					camera2.farClipPlane = 10f;
					camera2.allowHDR = false;
					camera2.allowMSAA = false;
					camera2.orthographicSize = 1f;
					camera2.orthographic = true;
					camera2.useOcclusionCulling = false;
					camera2.clearFlags = CameraClearFlags.Depth;
					camera2.cullingMask = CullingMaskShow(0, gameObject.layer);
					if (null != camera)
					{
						camera2.depth = camera.depth;
					}
					camera2.depth += 0.01f;
					canvas.worldCamera = camera2;
					canvas.planeDistance = 0f;
					canvas.sortingOrder = -1;
				}
				else
				{
					canvas.worldCamera = camera;
				}
			}
			canvas.renderMode = renderMode;
			CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
			canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			canvasScaler.referenceResolution = UIUtl.NativeScreenSize;
			gameObject.AddComponent<GraphicRaycaster>();
			if ((bool)(gameObject.transform.parent as RectTransform))
			{
				RectTransform obj = gameObject.transform as RectTransform;
				obj.anchorMin = Vector2.zero;
				obj.anchorMax = Vector2.one;
				obj.anchoredPosition = Vector2.zero;
				obj.sizeDelta = Vector2.zero;
			}
			return canvas;
		}

		public static void SetMainCameraPosition(Vector3 pos, bool addition = false)
		{
			CameraControl_Ver2 component = Camera.main.GetComponent<CameraControl_Ver2>();
			if (null != component)
			{
				BaseCameraControl_Ver2.CameraData cameraData = component.GetCameraData();
				if (addition)
				{
					cameraData.Pos += pos;
				}
				else
				{
					cameraData.Pos = pos;
				}
				component.SetCameraData(cameraData);
			}
		}

		public static GameObject NewGameObject(string name, Transform parent = null, bool worldPositionStays = true)
		{
			GameObject gameObject = new GameObject(name);
			if (null != parent)
			{
				gameObject.transform.SetParent(parent, worldPositionStays);
			}
			return gameObject;
		}

		public static void LogOutput(bool newLine)
		{
			if (newLine)
			{
				LogOutput(Environment.NewLine);
			}
			LogOutput(Environment.NewLine);
		}

		public static void LogOutput(bool newLine, params string[] s)
		{
			if (newLine)
			{
				LogOutput(Environment.NewLine);
			}
			LogOutput(s);
		}

		public static void LogOutput(params string[] s)
		{
			LogOutput(LogType.Log, s);
		}

		public static void LogWarning(params string[] s)
		{
			LogOutput(LogType.Warning, s);
		}

		public static void LogError(params string[] s)
		{
			LogOutput(LogType.Error, s);
		}

		public static void LogOutput(LogType logType, params string[] s)
		{
			if ((!Def.Debug && !ConfigManager.Config.privateUse) || s == null || s.Length == 0)
			{
				return;
			}
			string text = LogText(s);
			if (!Singleton<DebugLogManager>.IsInstance() || string.IsNullOrWhiteSpace(text) || Environment.NewLine == text)
			{
				return;
			}
			string text2 = text;
			string stackTrace = string.Empty;
			if (text.Contains(Environment.NewLine))
			{
				string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
				text2 = array.FirstOrDefault();
				if (1 < array.Length)
				{
					stackTrace = string.Join(Environment.NewLine, array.Skip(1).ToArray());
				}
			}
			if (!string.IsNullOrWhiteSpace(text2))
			{
				Singleton<DebugLogManager>.Instance?.ReceivedLog(text2, stackTrace, logType);
			}
		}

		[Conditional("DEBUG")]
		private static void LogOutputAppendText(string s)
		{
			File.AppendAllText(LogFileName, s);
		}

		public static string LogText(params string[] s)
		{
			if (s.Length == 1 && s[0] == Environment.NewLine)
			{
				return s[0];
			}
			return string.Format("{0:00.00}({1}) {2}{3}", Time.realtimeSinceStartup, Time.frameCount, string.Join(", ", s), Environment.NewLine);
		}

		public static string InfoString(string label, bool value, string on = "ON", string off = "OFF")
		{
			return label + ": " + (value ? Colored(on) : off);
		}

		public static string InfoString(string label, string value)
		{
			return label + ": " + Colored(value);
		}

		public static string Colored(string msg, string color = "red")
		{
			if (string.IsNullOrWhiteSpace(color))
			{
				return msg;
			}
			return "<color=" + color + ">" + msg + "</color>";
		}

		public static string FullPathTransformParent(Transform transform)
		{
			return FullPathTransform(transform, 0, parentPathOnly: true);
		}

		public static string FullPathTransform2(Transform transform)
		{
			return transform.name + "(" + FullPathTransformParent(transform) + ")";
		}

		public static string FullPathTransform(GameObject go)
		{
			return FullPathTransform(go?.transform);
		}

		public static string FullPathTransform(Transform transform, int maxLength = 0, bool parentPathOnly = false)
		{
			if (null == transform)
			{
				return string.Empty;
			}
			string text = (parentPathOnly ? "" : transform.name);
			Transform transform2 = transform;
			while (null != transform2.parent)
			{
				transform2 = transform2.parent;
				text = transform2.name + (("" != text) ? ("/" + text) : "");
			}
			if (0 < maxLength)
			{
				return TruncatePath("/" + text, maxLength);
			}
			return "/" + text;
		}

		private static string TruncatePath(string path, int length)
		{
			if (0 > length || path == null || length >= path.Length)
			{
				return path;
			}
			int num = path.LastIndexOf('/');
			string text = path.Substring(num, path.Length - num);
			string text2 = "\\...";
			return path.Substring(0, length - (text.Length + text2.Length)) + text2 + text;
		}

		public static float CollectAngle(float angle)
		{
			return Mathf.DeltaAngle(0f, angle);
		}

		public static Vector3 CollectAngle(Vector2 angle)
		{
			return new Vector2(CollectAngle(angle.x), CollectAngle(angle.y));
		}

		public static Vector3 CollectAngle(Vector3 angle)
		{
			return new Vector3(CollectAngle(angle.x), CollectAngle(angle.y), CollectAngle(angle.z));
		}

		public static string CullingMaskStatStr(int cullingMask)
		{
			string result = "";
			Enumerable.Range(0, 32).ToList().ForEach(delegate(int i)
			{
				result += (CullingMaskStat(cullingMask, i) ? (i % 10).ToString() : ((i % 10 == 0) ? "+" : "·"));
			});
			return result;
		}

		public static void LayerCullingShow(Camera camera, params Def.Layer[] layerMasks)
		{
			layerMasks.ToList().ForEach(delegate(Def.Layer l)
			{
				camera.cullingMask = CullingMaskShow(camera.cullingMask, (int)l);
			});
		}

		public static void LayerCullingShow(Camera camera, params int[] layerMasks)
		{
			camera.cullingMask = CullingMaskShow(camera.cullingMask, layerMasks);
		}

		public static int CullingMaskShow(int cullingMask, Def.Layer layerMask, bool show)
		{
			if (show)
			{
				return CullingMaskShow(cullingMask, layerMask);
			}
			return CullingMaskHide(cullingMask, layerMask);
		}

		public static int CullingMaskShow(int cullingMask, params Def.Layer[] layerMasks)
		{
			foreach (Def.Layer layer in layerMasks)
			{
				cullingMask = CullingMaskShow(cullingMask, (int)layer);
			}
			return cullingMask;
		}

		public static int CullingMaskShow(int cullingMask, params int[] layerMasks)
		{
			foreach (int num in layerMasks)
			{
				cullingMask |= 1 << num;
			}
			return cullingMask;
		}

		public static void LayerCullingHide(Camera camera, params Def.Layer[] layerMasks)
		{
			foreach (Def.Layer layer in layerMasks)
			{
				camera.cullingMask = CullingMaskHide(camera.cullingMask, (int)layer);
			}
		}

		public static void LayerCullingHide(Camera camera, params int[] layerMasks)
		{
			camera.cullingMask = CullingMaskHide(camera.cullingMask, layerMasks);
		}

		public static int CullingMaskHide(int cullingMask, params Def.Layer[] layerMasks)
		{
			foreach (Def.Layer layer in layerMasks)
			{
				cullingMask = CullingMaskHide(cullingMask, (int)layer);
			}
			return cullingMask;
		}

		public static int CullingMaskHide(int cullingMask, params int[] layerMasks)
		{
			foreach (int num in layerMasks)
			{
				cullingMask &= ~(1 << num);
			}
			return cullingMask;
		}

		public static bool LayerCullingStat(Camera camera, Def.Layer layerMask)
		{
			return CullingMaskStat(camera.cullingMask, (int)layerMask);
		}

		public static bool LayerCullingStat(Camera camera, int layerMask)
		{
			return CullingMaskStat(camera.cullingMask, layerMask);
		}

		public static bool CullingMaskStat(int cullingMask, Def.Layer layerMask)
		{
			return CullingMaskStat(cullingMask, (int)layerMask);
		}

		public static bool CullingMaskStat(int cullingMask, int layerMask)
		{
			return ((1 << layerMask) & cullingMask) != 0;
		}

		public static bool CheckRange<T>(T value, T min, T max) where T : IComparable
		{
			if (0 <= value.CompareTo(min))
			{
				return 0 >= value.CompareTo(max);
			}
			return false;
		}

		public static List<T> EnumToList<T>() where T : struct
		{
			return Enum.GetValues(typeof(T)).Cast<T>().ToList();
		}

		public static T[] EnumToArray<T>() where T : struct
		{
			return Enum.GetValues(typeof(T)).Cast<T>().ToArray();
		}

		public static T RandomEnumValue<T>() where T : struct
		{
			Array values = Enum.GetValues(typeof(T));
			return (T)values.GetValue(UnityEngine.Random.Range(0, values.Length));
		}

		public static T RandomListValue<T>(List<T> list)
		{
			return list[UnityEngine.Random.Range(0, list.Count)];
		}

		public static T RandomArrayValue<T>(params T[] items)
		{
			return items[UnityEngine.Random.Range(0, items.Length)];
		}

		public static bool CheckSideloaderExists()
		{
			try
			{
				Assembly.Load("KKS_Sideloader");
			}
			catch (Exception)
			{
				LogOutput("KKS_Sideloader: Not Exists");
				return false;
			}
			return true;
		}

		public static bool CheckMaterialEditorExists()
		{
			try
			{
				Assembly.Load("KKS_MaterialEditor");
			}
			catch (Exception)
			{
				LogOutput("KKS_MaterialEditor: Not Exists");
				return false;
			}
			return true;
		}

		public static Shader LoadMEShader(string shaderName)
		{
			foreach (Manifest value in global::Sideloader.Sideloader.Manifests.Values)
			{
				Shader shader = LoadMEShader(value.manifestDocument?.Root?.Element("KK_MaterialEditor"), shaderName);
				if (null != shader)
				{
					return shader;
				}
				shader = LoadMEShader(value.manifestDocument?.Root?.Element("MaterialEditor"), shaderName);
				if (null != shader)
				{
					return shader;
				}
			}
			return null;
		}

		public static Shader LoadMEShader(XElement materialEditorElement, string shaderName)
		{
			if (materialEditorElement == null)
			{
				return null;
			}
			using (IEnumerator<XElement> enumerator = materialEditorElement.Elements("Shader").GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					XElement current = enumerator.Current;
					if (shaderName != current.Attribute("Name").Value)
					{
						return null;
					}
					ShaderData shaderData = new ShaderData(shaderName, current.Attribute("AssetBundle")?.Value, current.Attribute("RenderQueue")?.Value, current.Attribute("Asset")?.Value);
					LogOutput(shaderName + ", " + current.Attribute("AssetBundle")?.Value + ", " + current.Attribute("RenderQueue")?.Value + ", " + current.Attribute("Asset")?.Value);
					return shaderData?.Shader;
				}
			}
			return null;
		}

		public static GameObject Clone(GameObject gameObject)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
			gameObject2.transform.parent = gameObject.transform.parent;
			gameObject2.transform.localPosition = gameObject.transform.localPosition;
			gameObject2.transform.localRotation = gameObject.transform.localRotation;
			gameObject2.transform.localScale = gameObject.transform.localScale;
			return gameObject2;
		}

		public static string[] LoadStringListFile(string path)
		{
			string[] array = new string[0];
			if (!File.Exists(path))
			{
				return array;
			}
			bool flag = false;
			foreach (string item in File.ReadLines(path))
			{
				if (item.StartsWith("//") || item.StartsWith("#"))
				{
					continue;
				}
				if (item.StartsWith("/*"))
				{
					flag = true;
				}
				if (flag)
				{
					if (item.EndsWith("*/"))
					{
						flag = false;
					}
				}
				else if (0 < item.Trim().Length)
				{
					array = array.Concat(new string[1] { item.Trim() }).ToArray();
				}
			}
			return array;
		}

		public static void ChangeMaterialParameterColor(ChaControl chaControl, Material material, string propertyName, Color value)
		{
			ChangeMaterialParameterColor(chaControl.gameObject, material, propertyName, value);
		}

		public static void ChangeMaterialParameterColor(GameObject gameObject, Material material, string propertyName, Color value)
		{
			if (material.GetColor("_" + propertyName) != value)
			{
				TCMaterialAPI.SetColor(gameObject, material.NameFormatted(), propertyName, value);
			}
		}

		public static Color GetMaterialParameterColor(Material material, string propertyName)
		{
			return material.GetColor("_" + propertyName);
		}

		public static void ChangeMaterialParameterFloat(ChaControl chaControl, Material material, string propertyName, float value)
		{
			ChangeMaterialParameterFloat(chaControl.gameObject, material, propertyName, value);
		}

		public static void ChangeMaterialParameterFloat(GameObject gameObject, Material material, string propertyName, float value)
		{
			if (material.GetFloat("_" + propertyName) != value)
			{
				TCMaterialAPI.SetFloat(gameObject, material.NameFormatted(), propertyName, value);
			}
		}

		public static float GetMaterialParameterFloat(Material material, string propertyName)
		{
			return material.GetFloat("_" + propertyName);
		}

		internal static T GetRandom<T>(params T[] Params)
		{
			return Params[UnityEngine.Random.Range(0, Params.Length)];
		}

		internal static T GetRandom<T>(List<T> Params)
		{
			return Params[UnityEngine.Random.Range(0, Params.Count)];
		}

		public static string KpAnimName(string toTranslate)
		{
			if (!Def.AnimNameMapper_H().TryGetValue(toTranslate, out var value))
			{
				return string.Empty;
			}
			if (Def.KpPoseNames.TryGetValue(value, out var value2))
			{
				return value2;
			}
			return string.Empty;
		}

		public static string KpTranslateAnimName(string toTranslate)
		{
			string text = "";
			string path = "BepInEx/plugins/ksPlug/UIText/English_poseNames.txt";
			if (!File.Exists(path))
			{
				return string.Empty;
			}
			StreamReader streamReader = new StreamReader(path);
			string text2 = streamReader.ReadToEnd();
			streamReader.Close();
			string[] array = text2.Split(new string[1] { "\n" }, StringSplitOptions.None);
			foreach (string text3 in array)
			{
				if (text3.Contains("mapper") && text3.Contains("=") && GetStringAtIndex(GetStringAtIndex(text3, "=", 2), "\"", 2) == toTranslate)
				{
					text = GetStringAtIndex(GetStringAtIndex(text3, "=", 1), "\"", 2);
				}
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return string.Empty;
			}
			string path2 = "BepInEx/plugins/ksPlug/UIText/日本語_poseNames.txt";
			if (!File.Exists(path2))
			{
				return string.Empty;
			}
			StreamReader streamReader2 = new StreamReader(path2);
			string text4 = streamReader2.ReadToEnd();
			streamReader2.Close();
			array = text4.Split(new string[1] { "\n" }, StringSplitOptions.None);
			foreach (string text5 in array)
			{
				if (text5.Contains("mapper") && text5.Contains("=") && GetStringAtIndex(GetStringAtIndex(text5, "=", 1), "\"", 2) == text)
				{
					return GetStringAtIndex(GetStringAtIndex(text5, "=", 2), "\"", 2);
				}
			}
			return string.Empty;
		}

		public static string GetStringAtIndex(string toSplit, string sep, int index)
		{
			return toSplit.Split(new string[1] { sep }, StringSplitOptions.None)[index - 1];
		}

		public static string TimeSpanString(TimeSpan duration)
		{
			if (1.0 <= duration.TotalHours)
			{
				return new DateTime(0L).Add(duration).ToString("HH:mm:ss");
			}
			if (1.0 <= duration.TotalMinutes)
			{
				return new DateTime(0L).Add(duration).ToString("mm:ss");
			}
			return duration.TotalSeconds.ToString("0") + "s";
		}

		public static bool Contains(int value, int max)
		{
			return Contains(value, 0, max);
		}

		public static bool Contains(int value, int min, int max)
		{
			return Enumerable.Range(min, max).Contains(value);
		}

		public static bool WriteTextFile(string path, string data)
		{
			bool result = true;
			using (StreamWriter streamWriter = new StreamWriter(path, append: false))
			{
				try
				{
					streamWriter.Write(data);
				}
				catch (Exception)
				{
					result = false;
				}
			}
			return result;
		}

		public static bool WriteTextFile(string path, StringBuilder data)
		{
			bool result = true;
			using (StreamWriter streamWriter = new StreamWriter(path, append: false))
			{
				try
				{
					streamWriter.Write(data);
				}
				catch (Exception)
				{
					result = false;
				}
			}
			return result;
		}

		public static int PositionCategory(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return 999;
			}
			(string[], int)[] array = new(string[], int)[9]
			{
				(new string[6] { "正常", "寝位", "プレス", "ホールド", "Missionary", "Desk Facing the Girl" }, 1),
				(new string[1] { "騎乗" }, 2),
				(new string[2] { "後背", "バック" }, 3),
				(new string[3] { "側位", "Spooning", "Side Position" }, 4),
				(new string[2] { "立位", "Desk Against the Table" }, 6),
				(new string[1] { "駅弁" }, 5),
				(new string[2] { "杭打ち", "マングリ" }, 7),
				(new string[2] { "座位", "着座" }, 8),
				(new string[2] { "背面", "対面" }, 9)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(string[], int) tuple = array[i];
				if (tuple.Item1.Any((string keyword) => name.Contains(keyword)))
				{
					return tuple.Item2;
				}
			}
			return 999;
		}
	}
}
