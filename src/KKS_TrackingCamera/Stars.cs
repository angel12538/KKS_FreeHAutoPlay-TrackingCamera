using System;
using System.IO;
using System.Linq;
using System.Text;
using KKS_Common;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class Stars
	{
		[Serializable]
		public class Star
		{
			public string name;

			public string[] keys;

			[NonSerialized]
			private int[] ids;

			public Star()
			{
				name = string.Empty;
				keys = new string[0];
				ids = new int[0];
			}

			public Star(string name)
				: this()
			{
				this.name = name;
			}

			public string ToJson()
			{
				return JsonUtility.ToJson(this);
			}

			public bool Contains(int id)
			{
				return ids.Contains(id);
			}

			public bool Toggle(int id, string key)
			{
				if (Contains(id))
				{
					ids = ids.Where((int o) => o != id).ToArray();
					keys = keys.Where((string o) => o != key).ToArray();
					return false;
				}
				ids = ids.Concat(new int[1] { id }).ToArray();
				keys = keys.Concat(new string[1] { key }).ToArray();
				return true;
			}

			public void UpdateIds(ListInfoBase[] infos)
			{
				int[] array = infos.Select((ListInfoBase info) => info.Id).ToArray();
				string[] array2 = infos.Select((ListInfoBase info) => ChaUtl.GetListInfoKey(info)).ToArray();
				if (ids.Length != keys.Length)
				{
					ids = Enumerable.Repeat(-1, keys.Length).ToArray();
				}
				foreach (int item in Enumerable.Range(0, keys.Length))
				{
					int num = Array.IndexOf(array2, keys[item]);
					if (0 > num)
					{
						keys[item] = string.Empty;
						ids[item] = -1;
					}
					else
					{
						ids[item] = array[num];
					}
				}
				ids = ids.Where((int o) => -1 < o).ToArray();
				keys = keys.Where((string o) => !string.IsNullOrEmpty(o)).ToArray();
			}
		}

		private Star[] stars;

		public Stars()
		{
			stars = Load();
		}

		public Star GetOrCreateStar(string name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return null;
			}
			int num = Array.FindIndex(stars, (Star star) => star.name == name);
			if (0 > num)
			{
				stars = stars.Concat(new Star[1]
				{
					new Star(name)
				}).ToArray();
				return stars.Last();
			}
			return stars[num];
		}

		private static Star[] Load()
		{
			Star[] array = new Star[0];
			string fILEPATH_STARS = Def.FILEPATH_STARS;
			if (!File.Exists(fILEPATH_STARS))
			{
				return array;
			}
			foreach (string item in File.ReadLines(fILEPATH_STARS))
			{
				if (!item.StartsWith("{\"name\":"))
				{
					continue;
				}
				string text = item.Substring(0, item.IndexOf("]}") + 2);
				if (text.EndsWith("]}"))
				{
					Star star = JsonUtility.FromJson<Star>(text);
					if (star != null)
					{
						array = array.Concat(new Star[1] { star }).ToArray();
					}
				}
			}
			return array;
		}

		public void Save()
		{
			StringBuilder sb = new StringBuilder();
			Array.ForEach(stars, delegate(Star star)
			{
				sb.Append(star.ToJson() + Environment.NewLine);
			});
			Utl.WriteTextFile(Def.FILEPATH_STARS, sb);
		}
	}
}
