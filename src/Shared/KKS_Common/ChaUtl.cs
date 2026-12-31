using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using ChaCustom;
using HarmonyLib;
using SaveData;
using UnityEngine;

namespace KKS_Common
{
	public class ChaUtl
	{
		public class Result
		{
			public float slider { get; private set; }

			public string braSize { get; private set; }

			public Result(float slider, string braSize)
			{
				this.slider = slider;
				this.braSize = braSize;
			}
		}

		public static class BraSizes
		{
			private class BraSize
			{
				public string type { get; private set; }

				public string typeName { get; private set; }

				public float difference { get; private set; }

				public int idealRank { get; private set; }

				public BraSize(string type, string typeName, float difference, int idealRank)
				{
					this.type = type;
					this.typeName = typeName;
					this.difference = difference;
					this.idealRank = idealRank;
				}
			}

			private static BraSize[] BraSizeArray = new BraSize[19]
			{
				new BraSize("A4", "AAAカップ未満(無乳)", -13.75f, -6),
				new BraSize("A3", "AAAカップ(微乳)", -11.25f, -5),
				new BraSize("A2", "AAカップ(微乳)", -8.75f, -4),
				new BraSize("A", "Aカップ(微乳)", -6.25f, -3),
				new BraSize("B", "Bカップ(普乳)", -3.75f, -2),
				new BraSize("C", "Cカップ(普乳)", -1.25f, -1),
				new BraSize("D", "Dカップ(適乳)", 1.25f, 0),
				new BraSize("E", "Eカップ(巨乳)", 3.75f, 1),
				new BraSize("F", "Fカップ(巨乳)", 6.25f, 2),
				new BraSize("G", "Gカップ(爆乳)", 8.75f, 3),
				new BraSize("H", "Hカップ(爆乳)", 11.25f, 4),
				new BraSize("I", "Iカップ(爆乳)", 13.75f, 5),
				new BraSize("J", "Jカップ(魔乳)", 16.25f, 6),
				new BraSize("K", "Kカップ(魔乳)", 18.75f, 7),
				new BraSize("L", "Lカップ(魔乳)", 21.25f, 8),
				new BraSize("M", "Mカップ(魔乳)", 23.75f, 9),
				new BraSize("N", "Nカップ(超乳)", 26.25f, 10),
				new BraSize("O", "Oカップ(超乳)", 28.75f, 11),
				new BraSize("P", "Pカップ(超乳)", 31.25f, 12)
			};

			public static string[] BraSizeNames => BraSizeArray.Select((BraSize b) => b.typeName).ToArray().Concat(new string[1] { "Qカップ(神乳)" })
				.ToArray();

			public static string[] BraSizeTypes => BraSizeArray.Select((BraSize b) => b.type).ToArray().Concat(new string[1] { "Q" })
				.ToArray();

			public static float DifferenceByType(string type)
			{
				if (type.Length == 0)
				{
					return 0f;
				}
				if (type.StartsWith("A"))
				{
					switch (type.Length)
					{
					case 2:
						if ('A' == type[1])
						{
							type = "A2";
						}
						break;
					case 3:
						type = "A3";
						break;
					default:
						type = "A4";
						break;
					case 1:
						break;
					}
				}
				BraSize[] braSizeArray = BraSizeArray;
				foreach (BraSize braSize in braSizeArray)
				{
					if (braSize.type == type)
					{
						return braSize.difference - 1.25f;
					}
				}
				return BraSizeArray.Last().difference + 1.25f;
			}

			public static (string type, string name) GetBraSizeTypeAndName(float difference)
			{
				BraSize[] braSizeArray = BraSizeArray;
				foreach (BraSize braSize in braSizeArray)
				{
					if (braSize.difference > difference)
					{
						return (type: braSize.type, name: braSize.typeName);
					}
				}
				return (type: BraSizeTypes[BraSizeTypes.Length - 1], name: BraSizeNames[BraSizeNames.Length - 1]);
			}

			public static string GetIdealRankType(int rank)
			{
				BraSize[] braSizeArray = BraSizeArray;
				foreach (BraSize braSize in braSizeArray)
				{
					if (braSize.idealRank == rank)
					{
						return braSize.type;
					}
				}
				if (0 > rank)
				{
					return "A4";
				}
				if (0 < rank)
				{
					return "Q";
				}
				return "";
			}
		}

		[Serializable]
		public class ChaInfoJson
		{
			public float height;

			public float bust;

			public float waist;

			public float hip;

			public string braSize = "";

			public List<string> names = new List<string>();

			public string fileNameStartsWith = string.Empty;

			public string InfoString
			{
				get
				{
					string[] array = new string[0];
					if (0f < height)
					{
						array = array.Concat(new string[1] { height.ToString("0.0") ?? "" }).ToArray();
					}
					if (0f < bust)
					{
						array = array.Concat(new string[1] { "B" + bust.ToString("0.0") }).ToArray();
					}
					if (0f < waist)
					{
						array = array.Concat(new string[1] { "W" + waist.ToString("0.0") }).ToArray();
					}
					if (0f < hip)
					{
						array = array.Concat(new string[1] { "H" + hip.ToString("0.0") }).ToArray();
					}
					if (!string.IsNullOrWhiteSpace(braSize))
					{
						array = array.Concat(new string[1] { braSize }).ToArray();
					}
					if (names != null && 0 < names.Count)
					{
						array = array.Concat(names).ToArray();
					}
					if (!string.IsNullOrWhiteSpace(fileNameStartsWith))
					{
						array = array.Concat(new string[1] { fileNameStartsWith }).ToArray();
					}
					if (array.Length == 0)
					{
						return string.Empty;
					}
					return string.Join(", ", array);
				}
			}

			public ChaInfoJson(float height, float bust, float waist, float hip, string braSize, string[] names, string fileNameStartsWith)
			{
				this.height = height;
				this.bust = bust;
				this.waist = waist;
				this.hip = hip;
				this.braSize = braSize;
				foreach (string item in names)
				{
					this.names.Add(item);
				}
				this.fileNameStartsWith = fileNameStartsWith;
			}

			public string ToJson()
			{
				return JsonUtility.ToJson(this);
			}
		}

		public enum ClothesState
		{
			[Description("着衣")]
			Clothes,
			[Description("下着")]
			Underwear,
			[Description("全裸")]
			Naked
		}

		public enum CoordinateType
		{
			[Description("私服")]
			Plain,
			[Description("水着")]
			Swim,
			[Description("寝間着")]
			Pajamas,
			[Description("風呂場")]
			Bathing,
			[Description("制服（校内）")]
			School01,
			[Description("体操")]
			Gym,
			[Description("部活")]
			Club
		}

		public class ChaPartFileControl : ChaFileControl
		{
			public static ChaFileFace LoadPartFace(string path)
			{
				ChaPartFileControl chaPartFileControl = new ChaPartFileControl();
				if (chaPartFileControl.LoadFile(path))
				{
					return chaPartFileControl.custom.face;
				}
				return null;
			}

			public static ChaFileBody LoadPartBody(string path)
			{
				ChaPartFileControl chaPartFileControl = new ChaPartFileControl();
				if (chaPartFileControl.LoadFile(path))
				{
					return chaPartFileControl.custom.body;
				}
				return null;
			}
		}

		public class ChaFileLoadParam
		{
			public string filename;

			public byte sex;

			public bool face;

			public bool body;

			public bool hair;

			public bool parameter;

			public bool coordinate;

			public bool extension;

			public ChaFileLoadParam(string filename, byte sex = byte.MaxValue, bool face = true, bool body = true, bool hair = true, bool parameter = true, bool coordinate = true, bool extension = true)
			{
				this.filename = filename;
				this.sex = sex;
				this.face = face;
				this.body = body;
				this.hair = hair;
				this.parameter = parameter;
				this.coordinate = coordinate;
				this.extension = extension;
			}
		}

		public enum BlendMode
		{
			Opaque,
			Cutout,
			Fade,
			Transparent
		}

		private static readonly float MIN_HEIGHT = 147.6f;

		private static readonly float MAX_HEIGHT = 172.9f;

		private static readonly float RANGE = 100f;

		private static readonly float RATIO = 103.09278f;

		public static readonly float IDEAL_B_RATIO = 0.54f;

		public static readonly float IDEAL_W_RATIO = 0.38f;

		public static readonly float IDEAL_H_RATIO = 0.54f;

		public static readonly ChaFileDefine.ClothesKind[] underwareKinds = new ChaFileDefine.ClothesKind[5]
		{
			ChaFileDefine.ClothesKind.bra,
			ChaFileDefine.ClothesKind.shorts,
			ChaFileDefine.ClothesKind.gloves,
			ChaFileDefine.ClothesKind.panst,
			ChaFileDefine.ClothesKind.socks
		};

		public static float HeightSlider(float height)
		{
			return (height / (RATIO / 100f) - MIN_HEIGHT) / ((MAX_HEIGHT - MIN_HEIGHT) / RANGE) / 100f;
		}

		public static bool SetBustByBraSize(ChaControl chaCtrl, string braSizeType)
		{
			if (string.IsNullOrEmpty(braSizeType))
			{
				return false;
			}
			float height = Height(chaCtrl);
			Result result = BustSliderByBraSize(braSizeType, height, IdealWaist(height));
			if (result == null)
			{
				return false;
			}
			return SetBustBySlider(chaCtrl, result.slider);
		}

		public static bool SetBustBySlider(ChaControl chaCtrl, float slider)
		{
			try
			{
				chaCtrl.SetShapeBodyValue(4, slider);
			}
			catch (Exception arg)
			{
				Utl.LogOutput($"{arg}");
				return false;
			}
			return true;
		}

		public static Result BustSliderByBraSize(string braSize, float height, float waist)
		{
			if (string.IsNullOrEmpty(braSize))
			{
				return null;
			}
			float bust = BustSizeByBraSize(braSize, height, waist);
			(float, string, string) tuple = BustSlider(height, bust, waist);
			if (0f < tuple.Item1)
			{
				return new Result(tuple.Item1, tuple.Item3);
			}
			return null;
		}

		public static float BustSizeByBraSize(string braSize, float height, float waist)
		{
			if (0f >= waist)
			{
				waist = height * IDEAL_W_RATIO;
			}
			if (braSize.StartsWith("IDEAL"))
			{
				int num = braSize.Length - braSize.Replace("+", "").Length;
				if (num == 0)
				{
					num = (braSize.Length - braSize.Replace("-", "").Length) * -1;
				}
				braSize = BraSizes.GetIdealRankType(num);
			}
			return BraSizes.DifferenceByType(braSize) + height * IDEAL_B_RATIO - (height * IDEAL_W_RATIO - waist) * 0.73f - (height - 158.8f) * 0.1087f;
		}

		public static float Height(Heroine heroine)
		{
			return Height(heroine.chaCtrl);
		}

		public static float Height(ChaControl chaCtrl)
		{
			return Height(chaCtrl.GetShapeBodyValue(0));
		}

		public static float Height(float slider)
		{
			return (slider * 100f * ((MAX_HEIGHT - MIN_HEIGHT) / RANGE) + MIN_HEIGHT) * (RATIO / 100f);
		}

		public static float IdealWaist(float height)
		{
			return height * IDEAL_W_RATIO;
		}

		public static float BustSizeBySlider(Heroine heroine)
		{
			return BustSizeBySlider(heroine.chaCtrl);
		}

		public static float BustSizeBySlider(ChaControl chaCtrl)
		{
			return BustSizeBySlider(chaCtrl.GetShapeBodyValue(4), Height(chaCtrl));
		}

		public static float BustSizeBySlider(float slider, float height)
		{
			return BustSizeBySlider(slider, height, height * IDEAL_W_RATIO);
		}

		public static float BustSizeBySlider(float slider, float height, float waist)
		{
			float num = slider * 100f;
			float num2 = -13.75f;
			float num3 = 31.25f;
			return (num - 20f) / 5f * ((num3 - num2) / 18f) + num2 + height * IDEAL_B_RATIO - (height * IDEAL_W_RATIO - waist) * 0.73f - (height - 158.8f) * 0.1087f;
		}

		public static (float size, string type, string name) BustSlider(float height, float bust, float waist = 0f)
		{
			if (0f >= height || 0f >= bust)
			{
				return (size: 0f, type: string.Empty, name: string.Empty);
			}
			waist = ((0f >= waist) ? (height * IDEAL_W_RATIO) : waist);
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "BustSlider").DoNoting();
			float num = bust - height * IDEAL_B_RATIO + (height * IDEAL_W_RATIO - waist) * 0.73f + (height - 158.8f) * 0.1087f;
			(string, string) braSizeTypeAndName = BraSizes.GetBraSizeTypeAndName(num);
			float num2 = -13.75f;
			float num3 = 31.25f;
			float item = ((num - num2) / ((num3 - num2) / 18f) * 5f + 20f) / 100f;
			benchmarkTimer.Display();
			return (size: item, type: braSizeTypeAndName.Item1, name: braSizeTypeAndName.Item2);
		}

		public static ChaInfoJson[] LoadChaInfoFromJsonFile()
		{
			ChaInfoJson[] array = new ChaInfoJson[0];
			string fILEPATH_CHAINFOLIST = Def.FILEPATH_CHAINFOLIST;
			if (!File.Exists(fILEPATH_CHAINFOLIST))
			{
				return array;
			}
			foreach (string item in File.ReadLines(fILEPATH_CHAINFOLIST))
			{
				if (!item.StartsWith("{\"height\":"))
				{
					continue;
				}
				string text = item.Substring(0, item.IndexOf("\"}") + 2);
				if (text.EndsWith("\"}"))
				{
					ChaInfoJson chaInfoJson = JsonUtility.FromJson<ChaInfoJson>(text);
					if (chaInfoJson != null)
					{
						array = array.Concat(new ChaInfoJson[1] { chaInfoJson }).ToArray();
					}
				}
			}
			return array;
		}

		public static CustomFileWindow.FileWindowType FileWindowType(CustomFileListCtrl listCtrl)
		{
			CustomFileWindow value = Traverse.Create(listCtrl).Field("cfWindow").GetValue<CustomFileWindow>();
			if (null != value)
			{
				return value.fwType;
			}
			string name = listCtrl.name;
			if (!(name == "charaFileWindow"))
			{
				if (name == "clothesFileWindow")
				{
					return CustomFileWindow.FileWindowType.CoordinateLoad;
				}
				return (CustomFileWindow.FileWindowType)(-1);
			}
			return CustomFileWindow.FileWindowType.CharaLoad;
		}

		public static List<CustomFileInfo> CustomFileInfoList(CustomFileListCtrl listCtrl)
		{
			return Traverse.Create(listCtrl).Property("lstFileInfo").GetValue<List<CustomFileInfo>>();
		}

		public static void ChangeClothesState(ChaControl chaCtrl, int state)
		{
			ChangeClothesState(chaCtrl, (ClothesState)state);
		}

		public static void ChangeClothesState(ChaControl chaCtrl, ClothesState state = ClothesState.Clothes)
		{
			byte[,] array = new byte[3, 9]
			{
				{ 0, 0, 0, 0, 0, 0, 0, 0, 0 },
				{ 3, 3, 0, 0, 0, 0, 0, 3, 3 },
				{ 3, 3, 3, 3, 3, 3, 3, 3, 3 }
			};
			if ((bool)chaCtrl && array.Length > (int)state && ClothesState.Clothes <= state)
			{
				int num = Enum.GetNames(typeof(ChaFileDefine.ClothesKind)).Length;
				for (int i = 0; i < num; i++)
				{
					chaCtrl.SetClothesState(i, array[(int)state, i]);
				}
				switch (state)
				{
				case ClothesState.Clothes:
					ShowAccessoryByCategory(chaCtrl);
					break;
				case ClothesState.Underwear:
				case ClothesState.Naked:
					HideAccessoryByCategory(chaCtrl);
					break;
				}
			}
		}

		public static void HideAccessoryByCategory(ChaControl chaCtrl, ChaListDefine.CategoryNo categoryNo = ChaListDefine.CategoryNo.ao_waist)
		{
			ShowAccessoryByCategory(chaCtrl, categoryNo, show: false);
		}

		public static void ShowAccessoryByCategory(ChaControl chaCtrl, ChaListDefine.CategoryNo categoryNo = ChaListDefine.CategoryNo.ao_waist, bool show = true)
		{
			if (!ConfigManager.Config.privateUse || null == chaCtrl)
			{
				return;
			}
			ChaBody chaBody = null;
			bool flag = false;
			int[] array = new int[0];
			if (show)
			{
				Heroine heroine = Heroine(chaCtrl);
				if (heroine != null)
				{
					chaBody = ChaBody.Load(heroine.charFile.charaFileName);
					if (chaBody != null)
					{
						Utl.LogOutput($"ShowAccessoryByCategory(Coordinate): {heroine.NowCoordinate}, {(int)chaBody.showAccessoryCoordinateType}, {(int)chaBody.coordinateType}");
					}
					if (chaBody != null && heroine.NowCoordinate == (int)chaBody.showAccessoryCoordinateType)
					{
						flag = true;
						array = (from slotNo in Enumerable.Range(0, chaBody.showAccessory.Length)
							where chaBody.showAccessory[slotNo]
							select slotNo).ToArray();
					}
				}
				Utl.LogOutput($"ShowAccessoryByCategory: {flag}, {array.Length}");
			}
			int[] array2 = (from slotNo in Enumerable.Range(0, chaCtrl.fileStatus.showAccessory.Length)
				where chaCtrl.IsAccessory(slotNo)
				select slotNo).ToArray();
			if (array2 == null || array2.Length == 0)
			{
				return;
			}
			int[] array3 = array2;
			foreach (int num2 in array3)
			{
				ChaFileAccessory.PartsInfo partsInfo = chaCtrl.nowCoordinate.accessory.parts[num2];
				bool flag2 = partsInfo != null && categoryNo == (ChaListDefine.CategoryNo)partsInfo.type;
				if (!flag2)
				{
					flag2 = chaCtrl.infoAccessory[num2]?.Name != null && chaCtrl.infoAccessory[num2].Name.ToLower().Contains("tail");
				}
				if (flag2 && chaCtrl.fileStatus.showAccessory[num2] != show)
				{
					if ((show & flag) && !array.Contains(num2))
					{
						continue;
					}
					chaCtrl.fileStatus.showAccessory[num2] = show;
				}
				if (chaBody != null)
				{
					ChaBody.AccessoryState accState = new ChaBody.AccessoryState(chaCtrl, num2);
					ChaBody.AccessoryState accessoryState = Array.Find(chaBody.accessoryStateArray, (ChaBody.AccessoryState accs) => accs.CompareTo(accState) == 0);
					if (accessoryState != null && !accessoryState.show && chaCtrl.fileStatus.showAccessory[num2] != accessoryState.show)
					{
						chaCtrl.fileStatus.showAccessory[num2] = accessoryState.show;
					}
				}
			}
		}

		public static void HideUmaTail(ChaControl chaCtrl)
		{
			ShowUmaTail(chaCtrl, show: false);
		}

		public static void ShowUmaTail(ChaControl chaCtrl, bool show = true)
		{
			int[] array = (from slotNo in Enumerable.Range(0, chaCtrl.fileStatus.showAccessory.Length)
				where chaCtrl.IsAccessory(slotNo)
				select slotNo).ToArray();
			if (array == null || array.Length == 0)
			{
				return;
			}
			int[] array2 = array;
			foreach (int num2 in array2)
			{
				ChaFileAccessory.PartsInfo partsInfo = chaCtrl.nowCoordinate.accessory.parts[num2];
				if (partsInfo != null && 126 == partsInfo.type && chaCtrl.infoAccessory[num2]?.Name != null && chaCtrl.infoAccessory[num2].Name.ToLower().Contains("tail") && chaCtrl.fileStatus.showAccessory[num2] != show)
				{
					chaCtrl.fileStatus.showAccessory[num2] = show;
				}
			}
		}

		public static string CoordinateTypeName(int type)
		{
			if (Utl.EnumToList<CoordinateType>().Count <= type)
			{
				return $"服装 {type + 1}";
			}
			return ((CoordinateType)type).GetDescription() ?? "";
		}

		public static bool FuncUpdateSkinMainColor(ChaControl chaCtrl)
		{
			if (null != GVar.HFlag)
			{
				chaCtrl.AddUpdateCMFaceTexFlags(inpBase: false, inpSub: true, inpPaint01: false, inpPaint02: false, inpCheek: false, inpLipLine: false, inpMole: false);
			}
			chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: false, inpPaint01: false, inpPaint02: false, inpCheek: false, inpLipLine: false, inpMole: false);
			int num = (int)(1u | (chaCtrl.CreateFaceTexture() ? 1u : 0u)) | (chaCtrl.SetFaceBaseMaterial() ? 1 : 0);
			chaCtrl.AddUpdateCMBodyColorFlags(inpBase: true, inpSub: false, inpPaint01: false, inpPaint02: false, inpSunburn: false, inpNail: false);
			return (byte)((uint)num | (chaCtrl.CreateBodyTexture() ? 1u : 0u) | (chaCtrl.SetBodyBaseMaterial() ? 1u : 0u)) != 0;
		}

		public static bool FuncUpdateSkinSubColor(ChaControl chaCtrl)
		{
			if (null != GVar.HFlag)
			{
				chaCtrl.AddUpdateCMFaceTexFlags(inpBase: false, inpSub: true, inpPaint01: false, inpPaint02: false, inpCheek: false, inpLipLine: false, inpMole: false);
			}
			chaCtrl.AddUpdateCMFaceColorFlags(inpBase: false, inpSub: true, inpPaint01: false, inpPaint02: false, inpCheek: false, inpLipLine: false, inpMole: false);
			int num = (int)(1u | (chaCtrl.CreateFaceTexture() ? 1u : 0u)) | (chaCtrl.SetFaceBaseMaterial() ? 1 : 0);
			chaCtrl.AddUpdateCMBodyColorFlags(inpBase: false, inpSub: true, inpPaint01: false, inpPaint02: false, inpSunburn: false, inpNail: false);
			return (byte)((uint)num | (chaCtrl.CreateBodyTexture() ? 1u : 0u) | (chaCtrl.SetBodyBaseMaterial() ? 1u : 0u)) != 0;
		}

		private static void OverwriteFaceTexByBodyTex(ChaControl chaCtrl)
		{
		}

		private static void DumpTex(ChaControl chaCtrl, string title = "")
		{
			RenderTexture element = (RenderTexture)typeof(CustomTextureControl).GetField("createTex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlBody);
			Texture element2 = (Texture)typeof(CustomTextureControl).GetField("texMain", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlBody);
			RenderTexture element3 = (RenderTexture)typeof(CustomTextureControl).GetField("createTex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlFace);
			Texture element4 = (Texture)typeof(CustomTextureControl).GetField("texMain", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(chaCtrl.customTexCtrlFace);
			title = (string.IsNullOrWhiteSpace(title) ? "" : (title + ": "));
			Utl.LogOutput(title + "createTex(body): " + Utl.ObjectDumper.Dump(element));
			Utl.LogOutput(title + "texMain(body): " + Utl.ObjectDumper.Dump(element2));
			Utl.LogOutput(title + "createTex(face): " + Utl.ObjectDumper.Dump(element3));
			Utl.LogOutput(title + "texMain(face): " + Utl.ObjectDumper.Dump(element4));
		}

		public static void SetBlendMode(Material material, BlendMode blendMode)
		{
			material.SetFloat("_Mode", (float)blendMode);
			switch (blendMode)
			{
			case BlendMode.Opaque:
				material.SetOverrideTag("RenderType", "");
				material.SetInt("_SrcBlend", 1);
				material.SetInt("_DstBlend", 0);
				material.SetInt("_ZWrite", 1);
				material.DisableKeyword("_ALPHATEST_ON");
				material.DisableKeyword("_ALPHABLEND_ON");
				material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
				material.renderQueue = -1;
				break;
			case BlendMode.Cutout:
				material.SetOverrideTag("RenderType", "TransparentCutout");
				material.SetInt("_SrcBlend", 1);
				material.SetInt("_DstBlend", 0);
				material.SetInt("_ZWrite", 1);
				material.EnableKeyword("_ALPHATEST_ON");
				material.DisableKeyword("_ALPHABLEND_ON");
				material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
				material.renderQueue = 2450;
				break;
			case BlendMode.Fade:
				material.SetOverrideTag("RenderType", "Transparent");
				material.SetInt("_SrcBlend", 5);
				material.SetInt("_DstBlend", 10);
				material.SetInt("_ZWrite", 0);
				material.DisableKeyword("_ALPHATEST_ON");
				material.EnableKeyword("_ALPHABLEND_ON");
				material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
				material.renderQueue = 3000;
				break;
			case BlendMode.Transparent:
				material.SetOverrideTag("RenderType", "Transparent");
				material.SetInt("_SrcBlend", 1);
				material.SetInt("_DstBlend", 10);
				material.SetInt("_ZWrite", 0);
				material.DisableKeyword("_ALPHATEST_ON");
				material.DisableKeyword("_ALPHABLEND_ON");
				material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
				material.renderQueue = 3000;
				break;
			}
		}

		public static string GetListInfoKey(ListInfoBase info)
		{
			return info.Name + "_" + info.GetInfo(ChaListDefine.KeyType.ThumbTex);
		}

		public static Heroine Heroine(ChaControl chaCtrl)
		{
			return GVar.HFlag?.lstHeroine?.Find((Heroine heroine) => heroine.chaCtrl == chaCtrl);
		}

		public static bool FuncUpdateSunburnKind(ChaControl chaCtrl)
		{
			chaCtrl.AddUpdateCMBodyTexFlags(inpBase: false, inpSub: false, inpPaint01: false, inpPaint02: false, inpSunburn: true);
			return (byte)(1u | (chaCtrl.CreateBodyTexture() ? 1u : 0u) | (chaCtrl.SetBodyBaseMaterial() ? 1u : 0u)) != 0;
		}

		public static bool FuncUpdateSunburnColor(ChaControl chaCtrl)
		{
			chaCtrl.AddUpdateCMBodyColorFlags(inpBase: false, inpSub: false, inpPaint01: false, inpPaint02: false, inpSunburn: true, inpNail: false);
			return (byte)(1u | (chaCtrl.CreateBodyTexture() ? 1u : 0u) | (chaCtrl.SetBodyBaseMaterial() ? 1u : 0u)) != 0;
		}
	}
}
