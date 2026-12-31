using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Manager;
using SaveData;
using UnityEngine;

namespace KKS_Common
{
	[Serializable]
	public class ChaBody
	{
		public class OptionParam
		{
			public bool loadAtSceneLoad;

			public bool setCoordinateAtSceneLoad;

			public ChaFileDefine.CoordinateType coordinateType;

			public bool setKKUTSShaderAtSceneLoad;

			public UTSManager.ShaderType setKKUTSShaderType;

			public bool[] utsPartsState;

			public OptionParam()
			{
				loadAtSceneLoad = false;
				setCoordinateAtSceneLoad = false;
				coordinateType = ChaFileDefine.CoordinateType.Plain;
				setKKUTSShaderAtSceneLoad = false;
				setKKUTSShaderType = UTSManager.ShaderType.UTS;
				utsPartsState = (from part in Utl.EnumToArray<UTSManager.Part>()
					select part != UTSManager.Part.hair).ToArray();
			}
		}

		[Serializable]
		public class AccessoryState : IComparable<AccessoryState>
		{
			public int coordinateType;

			public int slotNo;

			public int type;

			public string name;

			public bool show;

			private AccessoryState()
			{
				coordinateType = 0;
				slotNo = 0;
				type = 0;
				name = "empty";
			}

			public AccessoryState(ChaControl chaCtrl, int slotNo)
			{
				coordinateType = chaCtrl.fileStatus.coordinateType;
				this.slotNo = slotNo;
				type = chaCtrl.nowCoordinate.accessory.parts[slotNo].type;
				name = chaCtrl.infoAccessory[slotNo].Name;
				show = chaCtrl.fileStatus.showAccessory[slotNo];
			}

			public int CompareTo(AccessoryState compare)
			{
				int num = coordinateType.CompareTo(compare.coordinateType);
				if (num == 0)
				{
					num = slotNo.CompareTo(compare.slotNo);
				}
				if (num == 0)
				{
					num = type.CompareTo(compare.type);
				}
				if (num != 0)
				{
					return num;
				}
				return name.CompareTo(compare.name);
			}
		}

		[Serializable]
		public struct NuruTekaStruct
		{
			public Color specularColor;

			public float notusetexspecular;

			public float shadowExtend;

			public float specularPower;

			public string ToJson()
			{
				return JsonUtility.ToJson(this);
			}

			public static NuruTekaStruct FromJson(string json)
			{
				return JsonUtility.FromJson<NuruTekaStruct>(json);
			}
		}

		public string charaFileName;

		public string lastname;

		public string firstname;

		public string fullname;

		public string nickname;

		public float voiceRate;

		public float height;

		public float bustSize;

		public string bustSizeName;

		public float[] shapeValueBody;

		public float bustSoftness;

		public float bustWeight;

		public string detailKey;

		public float detailPower;

		public Color skinMainColor;

		public Color skinSubColor;

		public float skinGlossPower;

		public string nipKey;

		public Color nipColor;

		public float nipGlossPower;

		public float areolaSize;

		public string underhairKey;

		public Color underhairColor;

		public string sunburnKey;

		public Color sunburnColor;

		public string cheekKey;

		public Color cheekColor;

		public string noseKey;

		public string faceNuruTekaJson;

		public string bodyNuruTekaJson;

		public string[] KKUTSPropertiesJson;

		public bool loadAtSceneLoad;

		public bool setCoordinateAtSceneLoad;

		public ChaFileDefine.CoordinateType coordinateType;

		public bool setKKUTSShaderAtSceneLoad;

		public UTSManager.ShaderType setKKUTSShaderType;

		public bool[] utsPartsState;

		public bool[] showAccessory;

		public ChaFileDefine.CoordinateType showAccessoryCoordinateType;

		public string dateSaved;

		public string[] accessoryStates;

		public AccessoryState[] accessoryStateArray;

		private ChaBody()
		{
			shapeValueBody = new float[0];
			charaFileName = string.Empty;
			lastname = string.Empty;
			firstname = string.Empty;
			fullname = string.Empty;
			nickname = string.Empty;
			showAccessory = new bool[0];
			showAccessoryCoordinateType = ChaFileDefine.CoordinateType.Plain;
			KKUTSPropertiesJson = new string[0];
			CopyOptionParam(new OptionParam());
			accessoryStates = new string[0];
			accessoryStateArray = new AccessoryState[0];
		}

		public void CopyOptionParam(OptionParam option)
		{
			loadAtSceneLoad = option.loadAtSceneLoad;
			setCoordinateAtSceneLoad = option.setCoordinateAtSceneLoad;
			coordinateType = option.coordinateType;
			setKKUTSShaderAtSceneLoad = option.setKKUTSShaderAtSceneLoad;
			setKKUTSShaderType = option.setKKUTSShaderType;
			utsPartsState = option.utsPartsState;
		}

		public OptionParam GetOptionParam()
		{
			return new OptionParam
			{
				loadAtSceneLoad = loadAtSceneLoad,
				setCoordinateAtSceneLoad = setCoordinateAtSceneLoad,
				coordinateType = coordinateType,
				setKKUTSShaderAtSceneLoad = setKKUTSShaderAtSceneLoad,
				setKKUTSShaderType = setKKUTSShaderType,
				utsPartsState = utsPartsState
			};
		}

		public ChaBody(string charaFileName, ChaControl chaCtrl, OptionParam optionParam)
			: this()
		{
			this.charaFileName = charaFileName;
			lastname = chaCtrl.chaFile.parameter.lastname;
			firstname = chaCtrl.chaFile.parameter.firstname;
			fullname = chaCtrl.chaFile.parameter.fullname;
			nickname = chaCtrl.chaFile.parameter.nickname;
			voiceRate = chaCtrl.chaFile.parameter.voiceRate;
			height = ChaUtl.Height(chaCtrl);
			bustSize = ChaUtl.BustSizeBySlider(chaCtrl);
			bustSizeName = ChaUtl.BustSlider(height, bustSize).name;
			ChaFileBody fileBody = chaCtrl.fileBody;
			ChaFileFace fileFace = chaCtrl.fileFace;
			shapeValueBody = fileBody.shapeValueBody.Clone() as float[];
			bustSoftness = fileBody.bustSoftness;
			bustWeight = fileBody.bustWeight;
			detailKey = GetCurrentKey(fileBody.detailId, ChaListDefine.CategoryNo.mt_body_detail);
			detailPower = fileBody.detailPower;
			skinMainColor = fileBody.skinMainColor;
			skinSubColor = fileBody.skinSubColor;
			skinGlossPower = fileBody.skinGlossPower;
			nipKey = GetCurrentKey(fileBody.nipId, ChaListDefine.CategoryNo.mt_nip);
			nipColor = fileBody.nipColor;
			nipGlossPower = fileBody.nipGlossPower;
			areolaSize = fileBody.areolaSize;
			underhairKey = GetCurrentKey(fileBody.underhairId, ChaListDefine.CategoryNo.mt_underhair);
			underhairColor = fileBody.underhairColor;
			sunburnKey = GetCurrentKey(fileBody.sunburnId, ChaListDefine.CategoryNo.mt_sunburn);
			sunburnColor = fileBody.sunburnColor;
			cheekKey = GetCurrentKey(fileFace.baseMakeup.cheekId, ChaListDefine.CategoryNo.mt_cheek);
			cheekColor = fileFace.baseMakeup.cheekColor;
			noseKey = GetCurrentKey(fileFace.noseId, ChaListDefine.CategoryNo.mt_nose);
			GirlInfo.MaterialParam materialParam = new GirlInfo.MaterialParam(chaCtrl);
			if (materialParam != null)
			{
				GirlInfo.MaterialParam.NuruTeka[] array = materialParam.NuruTekas(GirlInfo.MaterialParam.ObjType.FACE);
				if (array != null)
				{
					NuruTekaStruct nuruTekaStruct = new NuruTekaStruct
					{
						specularColor = array[0].SpecularColor,
						notusetexspecular = array[0].Notusetexspecular,
						shadowExtend = array[0].ShadowExtend,
						specularPower = array[0].SpecularPower
					};
					faceNuruTekaJson = nuruTekaStruct.ToJson();
				}
				GirlInfo.MaterialParam.NuruTeka[] array2 = materialParam.NuruTekas(GirlInfo.MaterialParam.ObjType.BODY);
				if (array2 != null)
				{
					NuruTekaStruct nuruTekaStruct2 = new NuruTekaStruct
					{
						specularColor = array2[0].SpecularColor,
						notusetexspecular = array2[0].Notusetexspecular,
						shadowExtend = array2[0].ShadowExtend,
						specularPower = array2[0].SpecularPower
					};
					bodyNuruTekaJson = nuruTekaStruct2.ToJson();
				}
			}
			KKUTSPropertiesJson = new string[0];
			foreach (UTSManager.PropertyRP item in Singleton<SharedData>.Instance?.GirlInfo(chaCtrl)?.materialManager?.propertyRPDic.Values)
			{
				KKUTSPropertiesJson = KKUTSPropertiesJson.Concat(new string[1] { item.ToJson() }).ToArray();
			}
			CopyOptionParam(optionParam);
			showAccessory = chaCtrl.fileStatus.showAccessory.Clone() as bool[];
			Heroine heroine = ChaUtl.Heroine(chaCtrl);
			if (heroine != null)
			{
				showAccessoryCoordinateType = (ChaFileDefine.CoordinateType)heroine.NowCoordinate;
			}
			if (string.IsNullOrEmpty(dateSaved))
			{
				dateSaved = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
			}
		}

		private string GetCurrentKey(int id, ChaListDefine.CategoryNo categoryNo)
		{
			if (0 > id)
			{
				return string.Empty;
			}
			Dictionary<int, ListInfoBase> categoryInfo = Character.chaListCtrl.GetCategoryInfo(categoryNo);
			int num = Array.IndexOf(categoryInfo.Values.Select((ListInfoBase info) => info.Id).ToArray(), id);
			if (0 > num)
			{
				return string.Empty;
			}
			return ChaUtl.GetListInfoKey(categoryInfo.Values.ToArray()[num]);
		}

		private int GetCurrentId(string key, ChaListDefine.CategoryNo categoryNo)
		{
			if (string.IsNullOrWhiteSpace(key))
			{
				return -1;
			}
			Dictionary<int, ListInfoBase> categoryInfo = Character.chaListCtrl.GetCategoryInfo(categoryNo);
			int num = Array.IndexOf(categoryInfo.Values.Select((ListInfoBase info) => ChaUtl.GetListInfoKey(info)).ToArray(), key);
			if (0 > num)
			{
				return -1;
			}
			return categoryInfo.Values.ToArray()[num].Id;
		}

		public void Refrect(ChaControl chaCtrl)
		{
			chaCtrl.chaFile.parameter.voiceRate = voiceRate;
			foreach (int item in Enumerable.Range(0, shapeValueBody.Length))
			{
				if (chaCtrl.GetShapeBodyValue(item) != shapeValueBody[item])
				{
					chaCtrl.SetShapeBodyValue(item, shapeValueBody[item]);
				}
			}
			ChaFileBody fileBody = chaCtrl.fileBody;
			ChaFileFace fileFace = chaCtrl.fileFace;
			if (fileBody.bustSoftness != bustSoftness)
			{
				fileBody.bustSoftness = bustSoftness;
				chaCtrl.UpdateBustSoftness();
			}
			if (fileBody.bustWeight != bustWeight)
			{
				fileBody.bustWeight = bustWeight;
				chaCtrl.UpdateBustGravity();
			}
			int currentId = GetCurrentId(detailKey, ChaListDefine.CategoryNo.mt_body_detail);
			if (-1 < currentId && fileBody.detailId != currentId)
			{
				fileBody.detailId = currentId;
				chaCtrl.ChangeSettingBodyDetail();
			}
			if (fileBody.detailPower != detailPower)
			{
				fileBody.detailPower = detailPower;
				chaCtrl.ChangeSettingBodyDetailPower();
			}
			if (fileBody.skinMainColor != skinMainColor)
			{
				fileBody.skinMainColor = skinMainColor;
				ChaUtl.FuncUpdateSkinMainColor(chaCtrl);
			}
			if (fileBody.skinSubColor != skinSubColor)
			{
				fileBody.skinSubColor = skinSubColor;
				ChaUtl.FuncUpdateSkinSubColor(chaCtrl);
			}
			if (fileBody.skinGlossPower != skinGlossPower)
			{
				fileBody.skinGlossPower = skinGlossPower;
				chaCtrl.ChangeSettingSkinGlossPower();
			}
			if (!string.IsNullOrWhiteSpace(nipKey))
			{
				int currentId2 = GetCurrentId(nipKey, ChaListDefine.CategoryNo.mt_nip);
				if (-1 < currentId2 && fileBody.nipId != currentId2)
				{
					fileBody.nipId = currentId2;
					chaCtrl.ChangeSettingNip();
				}
			}
			if (Color.clear != nipColor && fileBody.nipColor != nipColor)
			{
				fileBody.nipColor = nipColor;
				chaCtrl.ChangeSettingNipColor();
			}
			if (fileBody.nipGlossPower != nipGlossPower)
			{
				fileBody.nipGlossPower = nipGlossPower;
				chaCtrl.ChangeSettingNipGlossPower();
			}
			if (fileBody.areolaSize != areolaSize)
			{
				fileBody.areolaSize = areolaSize;
				chaCtrl.ChangeSettingAreolaSize();
			}
			if (!string.IsNullOrWhiteSpace(underhairKey))
			{
				int currentId3 = GetCurrentId(underhairKey, ChaListDefine.CategoryNo.mt_underhair);
				if (-1 < currentId3 && fileBody.underhairId != currentId3)
				{
					fileBody.underhairId = currentId3;
					chaCtrl.ChangeSettingUnderhair();
				}
			}
			if (Color.clear != underhairColor && fileBody.underhairColor != underhairColor)
			{
				fileBody.underhairColor = underhairColor;
				chaCtrl.ChangeSettingUnderhairColor();
			}
			if (Color.clear != sunburnColor && fileBody.sunburnColor != sunburnColor)
			{
				fileBody.sunburnColor = sunburnColor;
				ChaUtl.FuncUpdateSunburnColor(chaCtrl);
			}
			if (!string.IsNullOrWhiteSpace(sunburnKey))
			{
				int currentId4 = GetCurrentId(sunburnKey, ChaListDefine.CategoryNo.mt_sunburn);
				if (-1 < currentId4 && fileBody.sunburnId != currentId4)
				{
					fileBody.sunburnId = currentId4;
					ChaUtl.FuncUpdateSunburnKind(chaCtrl);
				}
			}
			if (!string.IsNullOrWhiteSpace(cheekKey))
			{
				int currentId5 = GetCurrentId(cheekKey, ChaListDefine.CategoryNo.mt_cheek);
				if (-1 < currentId5 && fileFace.baseMakeup.cheekId != currentId5)
				{
					fileFace.baseMakeup.cheekId = currentId5;
					chaCtrl.AddUpdateCMFaceTexFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
					chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
					chaCtrl.CreateFaceTexture();
					chaCtrl.SetFaceBaseMaterial();
				}
			}
			if (Color.clear != cheekColor && fileFace.baseMakeup.cheekColor != cheekColor)
			{
				fileFace.baseMakeup.cheekColor = cheekColor;
				chaCtrl.AddUpdateCMFaceTexFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				chaCtrl.AddUpdateCMFaceColorFlags(inpBase: true, inpSub: true, inpPaint01: true, inpPaint02: true, inpCheek: true, inpLipLine: true, inpMole: true);
				chaCtrl.CreateFaceTexture();
				chaCtrl.SetFaceBaseMaterial();
			}
			if (!string.IsNullOrWhiteSpace(noseKey))
			{
				int currentId6 = GetCurrentId(noseKey, ChaListDefine.CategoryNo.mt_nose);
				if (-1 < currentId6 && fileFace.noseId != currentId6)
				{
					fileFace.noseId = currentId6;
					chaCtrl.ChangeSettingNose();
				}
			}
			if (!string.IsNullOrWhiteSpace(faceNuruTekaJson) || !string.IsNullOrWhiteSpace(bodyNuruTekaJson))
			{
				GirlInfo.MaterialParam materialParam = new GirlInfo.MaterialParam(chaCtrl);
				if (materialParam != null)
				{
					if (!string.IsNullOrWhiteSpace(faceNuruTekaJson))
					{
						GirlInfo.MaterialParam.NuruTeka[] array = materialParam.NuruTekas(GirlInfo.MaterialParam.ObjType.FACE);
						NuruTekaStruct value = NuruTekaStruct.FromJson(faceNuruTekaJson);
						if (array != null && array.Length != 0 && !value.IsDefault())
						{
							array[0].SetSpecularColor(value.specularColor);
							array[0].SetNotusetexspecular(value.notusetexspecular);
							array[0].SetShadowExtend(value.shadowExtend);
							array[0].SetSpecularPower(value.specularPower);
						}
					}
					if (!string.IsNullOrWhiteSpace(bodyNuruTekaJson))
					{
						GirlInfo.MaterialParam.NuruTeka[] array2 = materialParam.NuruTekas(GirlInfo.MaterialParam.ObjType.BODY);
						NuruTekaStruct value2 = NuruTekaStruct.FromJson(bodyNuruTekaJson);
						if (array2 != null && array2.Length != 0 && !value2.IsDefault())
						{
							array2[0].SetSpecularColor(value2.specularColor);
							array2[0].SetNotusetexspecular(value2.notusetexspecular);
							array2[0].SetShadowExtend(value2.shadowExtend);
							array2[0].SetSpecularPower(value2.specularPower);
						}
					}
				}
			}
			GirlInfo girlInfo = Singleton<SharedData>.Instance.GirlInfo(chaCtrl);
			if (KKUTSPropertiesJson == null || girlInfo == null)
			{
				return;
			}
			Dictionary<UTSManager.ShaderType, UTSManager.PropertyRP> dictionary = girlInfo.materialManager?.propertyRPDic;
			if (dictionary == null)
			{
				return;
			}
			foreach (int item2 in Enumerable.Range(0, KKUTSPropertiesJson.Length))
			{
				UTSManager.PropertyRP propertyRP = UTSManager.PropertyRP.FromJson(KKUTSPropertiesJson[item2]);
				if (propertyRP != null && dictionary.ContainsKey(propertyRP.shaderType))
				{
					dictionary[propertyRP.shaderType].SetInitial(propertyRP);
				}
			}
		}

		public static ChaBody Load(string charaFileName)
		{
			if (string.IsNullOrWhiteSpace(charaFileName))
			{
				return null;
			}
			string fILEPATH_CHABODY = Def.FILEPATH_CHABODY;
			if (!File.Exists(fILEPATH_CHABODY))
			{
				return null;
			}
			foreach (string item in File.ReadLines(fILEPATH_CHABODY))
			{
				if (!item.StartsWith("{\"charaFileName\":") || !item.EndsWith("}"))
				{
					continue;
				}
				ChaBody chaBody = JsonUtility.FromJson<ChaBody>(item);
				if (chaBody == null || !(chaBody.charaFileName == charaFileName))
				{
					continue;
				}
				if (chaBody.accessoryStates != null && chaBody.accessoryStates.Any())
				{
					chaBody.accessoryStateArray = chaBody.accessoryStates.Select((string ha) => JsonUtility.FromJson<AccessoryState>(ha)).ToArray();
				}
				return chaBody;
			}
			return null;
		}

		public void Save(List<AccessoryState> accessoryStateList)
		{
			accessoryStateList.AddRange(accessoryStateArray.Where((AccessoryState state) => !accessoryStateList.Any((AccessoryState asd) => asd.CompareTo(state) == 0)));
			accessoryStateArray = accessoryStateList.Where((AccessoryState state) => !state.show).ToArray();
			Save();
		}

		public void Save()
		{
			if (string.IsNullOrWhiteSpace(charaFileName))
			{
				return;
			}
			string fILEPATH_CHABODY = Def.FILEPATH_CHABODY;
			if (accessoryStateArray != null && accessoryStateArray.Any())
			{
				accessoryStates = accessoryStateArray.Select((AccessoryState ha) => JsonUtility.ToJson(ha)).ToArray();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ToJson() + Environment.NewLine);
			if (File.Exists(fILEPATH_CHABODY))
			{
				foreach (string item in File.ReadLines(fILEPATH_CHABODY))
				{
					if (!item.StartsWith("{\"charaFileName\":"))
					{
						stringBuilder.Append(item + Environment.NewLine);
						continue;
					}
					if (!item.EndsWith("}"))
					{
						stringBuilder.Append(item + Environment.NewLine);
						continue;
					}
					ChaBody chaBody = JsonUtility.FromJson<ChaBody>(item);
					if (chaBody != null && !string.IsNullOrWhiteSpace(chaBody.charaFileName) && !(chaBody.charaFileName == charaFileName))
					{
						stringBuilder.Append(item + Environment.NewLine);
					}
				}
			}
			Utl.WriteTextFile(fILEPATH_CHABODY, stringBuilder);
		}

		public string ToJson()
		{
			return JsonUtility.ToJson(this);
		}
	}
}
