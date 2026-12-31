using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Cysharp.Threading.Tasks;
using KK_Plugins.MaterialEditor;
using MaterialEditorAPI;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace KKS_Common
{
	public class UTSManager
	{
		public class RendererStore
		{
			private class MaterialStore
			{
				private Material material;

				private Shader shader;

				private int renderQueue;

				public MaterialStore(Material material, Shader shader)
				{
					this.material = material;
					this.shader = shader;
					renderQueue = material.renderQueue;
				}

				public void Restore()
				{
					if (!(null == material))
					{
						if (material.shader != shader)
						{
							material.shader = shader;
						}
						if (material.renderQueue != renderQueue)
						{
							material.renderQueue = renderQueue;
						}
					}
				}
			}

			private Renderer renderer;

			private MaterialStore[] materialStores;

			public Renderer Renderer => renderer;

			public RendererStore(Renderer renderer)
			{
				this.renderer = renderer;
				materialStores = new MaterialStore[0];
				Material[] sharedMaterials = renderer.sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					materialStores = materialStores.Concat(new MaterialStore[1]
					{
						new MaterialStore(material, material.shader)
					}).ToArray();
				}
			}

			public void Restore()
			{
				if (!(null == renderer))
				{
					renderer.ClearPropertyBlock();
					MaterialStore[] array = materialStores;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Restore();
					}
				}
			}
		}

		private class UTSPartSet
		{
			private ChaControl chaCtrl;

			public bool change;

			public Part part { get; private set; }

			public MaterialEditorPluginBase.ShaderData ussSD { get; private set; }

			public MaterialEditorPluginBase.ShaderData utsSD { get; private set; }

			public MaterialEditorPluginBase.ShaderData utsTessSD { get; private set; }

			public UTSRenderer[] utsRenderers { get; private set; }

			public UTSPartSet(ChaControl chaCtrl, Part part, MaterialEditorPluginBase.ShaderData ussSD, MaterialEditorPluginBase.ShaderData utsSD, MaterialEditorPluginBase.ShaderData utsTessSD)
			{
				this.chaCtrl = chaCtrl;
				this.part = part;
				this.ussSD = ussSD;
				this.utsSD = utsSD;
				this.utsTessSD = utsTessSD;
				Init();
			}

			public void Init()
			{
				change = false;
				utsRenderers = UTSRenderers(chaCtrl, part);
			}

			private static UTSRenderer[] UTSRenderers(ChaControl chara, Part part)
			{
				UTSRenderer[] array = new UTSRenderer[0];
				switch (part)
				{
				case Part.eyeline:
				case Part.mayuge:
					if (null != chara.objHead)
					{
						GameObject obj13 = chara.objHead;
						array = array.Concat(from rd in obj13.GetComponentsInChildren<Renderer>(includeInactive: false)
							where rd.name.Contains($"{part}")
							select new UTSRenderer(part, obj13, rd, MaterialEditorCharaController.ObjectType.Character, 0)).ToArray();
					}
					break;
				case Part.hitomi:
				case Part.sirome:
					if (null != chara.objHead)
					{
						GameObject obj7 = chara.objHead;
						array = array.Concat(from rd in obj7.GetComponentsInChildren<Renderer>(includeInactive: false)
							where rd.name.Contains($"{Part.hitomi}")
							where (Part.hitomi != part) ? (!rd.GetFullPath().Contains("/n_hitomi/")) : rd.GetFullPath().Contains("/n_hitomi/")
							select new UTSRenderer(part, obj7, rd, MaterialEditorCharaController.ObjectType.Character, 0)).ToArray();
					}
					break;
				case Part.face:
				{
					if (!(null != chara.objHead))
					{
						break;
					}
					GameObject obj5 = chara.objHead;
					array = array.Concat(from rd in obj5.GetComponentsInChildren<Renderer>(includeInactive: false)
						where !new string[3]
						{
							$"{Part.eyeline}",
							$"{Part.mayuge}",
							$"{Part.hitomi}"
						}.Any((string s) => rd.name.Contains(s))
						select new UTSRenderer(part, obj5, rd, MaterialEditorCharaController.ObjectType.Character, 0)).ToArray();
					break;
				}
				case Part.body:
					if (null != chara.objBody)
					{
						GameObject obj6 = chara.objBody;
						array = array.Concat(from rd in obj6.GetComponentsInChildren<Renderer>(includeInactive: false)
							select new UTSRenderer(part, obj6, rd, MaterialEditorCharaController.ObjectType.Character, 0)).ToArray();
					}
					break;
				case Part.hair:
				{
					GameObject[] objClothes;
					if (chara.objHair != null && chara.objHair.Length != 0)
					{
						int index2 = 0;
						objClothes = chara.objHair;
						foreach (GameObject obj3 in objClothes)
						{
							if (null != obj3)
							{
								array = array.Concat(from rd in obj3.GetComponentsInChildren<Renderer>(includeInactive: false)
									select new UTSRenderer(part, obj3, rd, MaterialEditorCharaController.ObjectType.Hair, index2)).ToArray();
							}
							int num2 = index2;
							index2 = num2 + 1;
						}
					}
					if (chara.objAccessory == null || chara.objAccessory.Length == 0)
					{
						break;
					}
					int index3 = 0;
					objClothes = chara.objAccessory;
					foreach (GameObject obj4 in objClothes)
					{
						if (null != obj4)
						{
							ChaFileAccessory.PartsInfo info = chara.nowCoordinate.accessory.parts[index3];
							array = array.Concat(from rd in obj4.GetComponentsInChildren<Renderer>(includeInactive: false)
								where info.partsOfHead || 123 == info.type
								select new UTSRenderer(part, obj4, rd, MaterialEditorCharaController.ObjectType.Accessory, index3)).ToArray();
						}
						int num2 = index3;
						index3 = num2 + 1;
					}
					break;
				}
				case Part.Clothes:
				{
					GameObject[] objClothes;
					if (chara.objClothes != null && chara.objClothes.Length != 0)
					{
						int index7 = 0;
						objClothes = chara.objClothes;
						foreach (GameObject obj11 in objClothes)
						{
							if (null != obj11 && !ChaUtl.underwareKinds.Contains((ChaFileDefine.ClothesKind)index7))
							{
								string[] excepts = new string[0];
								if (ConfigManager.Config.privateUse && index7 == 0)
								{
									excepts = new string[1] { "o_emblem" };
								}
								array = array.Concat(from rd in obj11.GetComponentsInChildren<Renderer>(includeInactive: false)
									where !excepts.Any((string except) => rd.name.StartsWith(except))
									where rd.materials.Any((Material mt) => !mt.shader.name.Contains("alpha"))
									select new UTSRenderer(part, obj11, rd, MaterialEditorCharaController.ObjectType.Clothing, index7)).ToArray();
							}
							int num2 = index7;
							index7 = num2 + 1;
						}
					}
					if (chara.objAccessory == null || chara.objAccessory.Length == 0)
					{
						break;
					}
					int index8 = 0;
					objClothes = chara.objAccessory;
					foreach (GameObject obj12 in objClothes)
					{
						if (null != obj12)
						{
							array = array.Concat(from rd in obj12.GetComponentsInChildren<Renderer>(includeInactive: false)
								where CheckClothesAccessory(index8)
								where rd.materials.Any((Material mt) => !mt.shader.name.Contains("alpha"))
								select new UTSRenderer(part, obj12, rd, MaterialEditorCharaController.ObjectType.Accessory, index8)).ToArray();
						}
						int num2 = index8;
						index8 = num2 + 1;
					}
					break;
				}
				case Part.Clothesalpha:
				{
					GameObject[] objClothes;
					if (chara.objClothes != null && chara.objClothes.Length != 0)
					{
						int index4 = 0;
						objClothes = chara.objClothes;
						foreach (GameObject obj8 in objClothes)
						{
							if (null != obj8 && !ChaUtl.underwareKinds.Contains((ChaFileDefine.ClothesKind)index4))
							{
								array = array.Concat(from rd in obj8.GetComponentsInChildren<Renderer>(includeInactive: false)
									where rd.materials.Any((Material mt) => mt.shader.name.Contains("alpha"))
									select new UTSRenderer(part, obj8, rd, MaterialEditorCharaController.ObjectType.Clothing, index4)).ToArray();
							}
							int num2 = index4;
							index4 = num2 + 1;
						}
					}
					if (chara.objAccessory == null || chara.objAccessory.Length == 0)
					{
						break;
					}
					int index5 = 0;
					objClothes = chara.objAccessory;
					foreach (GameObject obj9 in objClothes)
					{
						if (null != obj9)
						{
							array = array.Concat(from rd in obj9.GetComponentsInChildren<Renderer>(includeInactive: false)
								where CheckClothesAccessory(index5)
								where rd.materials.Any((Material mt) => mt.shader.name.Contains("alpha"))
								select new UTSRenderer(part, obj9, rd, MaterialEditorCharaController.ObjectType.Accessory, index5)).ToArray();
						}
						int num2 = index5;
						index5 = num2 + 1;
					}
					break;
				}
				case Part.underware:
				{
					if (chara.objClothes == null || chara.objClothes.Length == 0)
					{
						break;
					}
					int index = 0;
					GameObject[] objClothes = chara.objClothes;
					foreach (GameObject obj2 in objClothes)
					{
						if (null != obj2 && ChaUtl.underwareKinds.Contains((ChaFileDefine.ClothesKind)index))
						{
							array = array.Concat(from rd in obj2.GetComponentsInChildren<Renderer>(includeInactive: false)
								where rd.materials.Any((Material mt) => !mt.shader.name.Contains("alpha"))
								select new UTSRenderer(part, obj2, rd, MaterialEditorCharaController.ObjectType.Clothing, index)).ToArray();
						}
						int num2 = index;
						index = num2 + 1;
					}
					break;
				}
				case Part.underwarealpha:
				{
					if (chara.objClothes == null || chara.objClothes.Length == 0)
					{
						break;
					}
					int index6 = 0;
					GameObject[] objClothes = chara.objClothes;
					foreach (GameObject obj10 in objClothes)
					{
						if (null != obj10 && ChaUtl.underwareKinds.Contains((ChaFileDefine.ClothesKind)index6))
						{
							array = array.Concat(from rd in obj10.GetComponentsInChildren<Renderer>(includeInactive: false)
								where rd.materials.Any((Material mt) => mt.shader.name.Contains("alpha"))
								select new UTSRenderer(part, obj10, rd, MaterialEditorCharaController.ObjectType.Clothing, index6)).ToArray();
						}
						int num2 = index6;
						index6 = num2 + 1;
					}
					break;
				}
				case Part.dankon:
				{
					GameObject obj = Array.Find(chara.gameObject.GetComponentsInChildren<Transform>(includeInactive: false), (Transform t) => "n_dankon" == t.name)?.gameObject;
					if (null != obj)
					{
						array = array.Concat(from rd in obj.GetComponentsInChildren<Renderer>(includeInactive: false)
							select new UTSRenderer(part, obj, rd, MaterialEditorCharaController.ObjectType.Character, 0)).ToArray();
					}
					break;
				}
				}
				return array;
				bool CheckClothesAccessory(int num3)
				{
					if (chara?.nowCoordinate?.accessory?.parts == null)
					{
						return false;
					}
					ChaFileAccessory.PartsInfo partsInfo = chara.nowCoordinate.accessory.parts[num3];
					if (partsInfo == null)
					{
						return false;
					}
					if (partsInfo.partsOfHead)
					{
						return false;
					}
					if (123 == partsInfo.type)
					{
						return false;
					}
					return true;
				}
			}
		}

		private class UTSRenderer
		{
			private Material[] materials;

			private MaterialEditorCharaController.ObjectType type;

			private int slot;

			private (Material material, Shader shader, int renderQueue)[] originals;

			public Part part { get; private set; }

			public GameObject obj { get; private set; }

			public Renderer renderer { get; private set; }

			public UTSRenderer(Part part, GameObject obj, Renderer renderer, MaterialEditorCharaController.ObjectType type, int slot)
			{
				this.part = part;
				this.obj = obj;
				this.renderer = renderer;
				materials = renderer.sharedMaterials;
				this.type = type;
				this.slot = slot;
				originals = materials.Select((Material mat) => (mat: mat, shader: mat.shader, renderQueue: mat.renderQueue)).ToArray();
			}

			public void ChangeShader(Shader shader, int? renderQueue)
			{
				if (null == renderer)
				{
					return;
				}
				foreach (Material item in renderer.sharedMaterials.Where((Material mat) => null != mat))
				{
					try
					{
						MaterialEditorCharaController.ObjectType[] source = new MaterialEditorCharaController.ObjectType[2]
						{
							MaterialEditorCharaController.ObjectType.Clothing,
							MaterialEditorCharaController.ObjectType.Accessory
						};
						Part[] source2 = new Part[2]
						{
							Part.Clothes,
							Part.underware
						};
						bool flag = source.Contains(type) && source2.Contains(part) && !item.shader.name.Contains("alpha");
						if (!flag)
						{
							Part[] source3 = new Part[2]
							{
								Part.Clothesalpha,
								Part.underwarealpha
							};
							flag = source.Contains(type) && source3.Contains(part) && item.shader.name.Contains("alpha");
						}
						if (!flag)
						{
							flag = new MaterialEditorCharaController.ObjectType[2]
							{
								MaterialEditorCharaController.ObjectType.Hair,
								MaterialEditorCharaController.ObjectType.Accessory
							}.Contains(type) && Part.hair == part;
						}
						if (!flag)
						{
							flag = item.name.Contains($"{part}");
						}
						if (flag)
						{
							if (item.shader != shader)
							{
								item.shader = shader;
							}
							if (renderQueue.HasValue && item.renderQueue != renderQueue.Value)
							{
								item.renderQueue = renderQueue.Value;
							}
						}
					}
					catch
					{
						Utl.LogOutput("Some error occurred.");
					}
				}
			}

			public void Restore()
			{
				foreach (int index in Enumerable.Range(0, renderer.sharedMaterials.Length))
				{
					int num = Array.FindIndex(originals, ((Material material, Shader shader, int renderQueue) org) => org.material == renderer.sharedMaterials[index]);
					if (-1 < num)
					{
						if (renderer.sharedMaterials[index].shader != originals[num].shader)
						{
							renderer.sharedMaterials[index].shader = originals[num].shader;
						}
						if (renderer.sharedMaterials[index].renderQueue != originals[num].renderQueue)
						{
							renderer.sharedMaterials[index].renderQueue = originals[num].renderQueue;
						}
					}
				}
			}
		}

		public enum Part
		{
			face,
			body,
			Clothes,
			Clothesalpha,
			hair,
			hitomi,
			sirome,
			eyeline,
			mayuge,
			dankon,
			underware,
			underwarealpha
		}

		public enum ShaderType
		{
			USS,
			UTS,
			UTSTESS
		}

		[Serializable]
		public class PropertyRP
		{
			[Serializable]
			public class Property
			{
				public int id;

				public string name;

				public MaterialAPI.ShaderPropertyType type;

				public Color colorCurrent;

				public float floatCurrent;

				[NonSerialized]
				public Color colorInitial;

				[NonSerialized]
				public float floatInitial;

				[NonSerialized]
				public Color colorDefault;

				[NonSerialized]
				public float floatDefault;

				[NonSerialized]
				public float minValue;

				[NonSerialized]
				public float maxValue;

				[NonSerialized]
				public ReactiveProperty<Color> colorRP;

				[NonSerialized]
				public ReactiveProperty<float> floatRP;

				public bool modified
				{
					get
					{
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							return colorInitial != colorCurrent;
						case MaterialAPI.ShaderPropertyType.Float:
							return floatInitial != floatCurrent;
						default:
							return false;
						}
					}
				}

				public Property(MaterialEditorPluginBase.ShaderPropertyData propertyData, ShaderProperties shaderProperties)
				{
					name = propertyData.Name;
					type = propertyData.Type;
					switch (type)
					{
					case MaterialAPI.ShaderPropertyType.Color:
						colorDefault = propertyData.DefaultValue.ToColor();
						colorInitial = colorDefault;
						colorCurrent = colorDefault;
						colorRP = new ReactiveProperty<Color>(colorCurrent);
						colorRP.Subscribe(delegate(Color value)
						{
							colorCurrent = value;
						});
						break;
					case MaterialAPI.ShaderPropertyType.Float:
						floatDefault = propertyData.DefaultValue.ToFloat();
						floatInitial = floatDefault;
						floatCurrent = floatDefault;
						floatRP = new ReactiveProperty<float>(floatCurrent);
						floatRP.Subscribe(delegate(float value)
						{
							floatCurrent = value;
						});
						minValue = propertyData.MinValue.Value;
						maxValue = propertyData.MaxValue.Value;
						break;
					}
					id = 0;
					int num = Array.FindIndex(shaderProperties.shaderProperties, (ShaderProperties.ShaderProperty sp) => sp.name == "_" + name);
					if (-1 < num)
					{
						bool flag = false;
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							flag = shaderProperties.shaderProperties[num].type == ShaderPropertyType.Color;
							break;
						case MaterialAPI.ShaderPropertyType.Float:
							flag = shaderProperties.shaderProperties[num].type == ShaderPropertyType.Float || shaderProperties.shaderProperties[num].type == ShaderPropertyType.Range;
							break;
						}
						if (flag)
						{
							id = shaderProperties.shaderProperties[num].id;
						}
					}
				}

				public void Reset(bool initial = true)
				{
					switch (type)
					{
					case MaterialAPI.ShaderPropertyType.Color:
						if (initial)
						{
							colorRP.Value = colorInitial;
						}
						else
						{
							colorRP.Value = colorDefault;
						}
						break;
					case MaterialAPI.ShaderPropertyType.Float:
						if (initial)
						{
							floatRP.Value = floatInitial;
						}
						else
						{
							floatRP.Value = floatDefault;
						}
						break;
					}
				}

				public void SetInitial(Property prop)
				{
					if (!(prop.name != name) && prop.type == type)
					{
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							SetInitial(prop.colorCurrent);
							break;
						case MaterialAPI.ShaderPropertyType.Float:
							SetInitial(prop.floatCurrent);
							break;
						}
					}
				}

				public void SetInitial(Color color)
				{
					if (MaterialAPI.ShaderPropertyType.Color == type)
					{
						colorInitial = color;
						colorRP.Value = color;
					}
				}

				public void SetInitial(float value)
				{
					if (MaterialAPI.ShaderPropertyType.Float == type)
					{
						floatInitial = value;
						floatRP.Value = value;
					}
				}

				public void SetInitial(Material material)
				{
					if (id != 0 && !(null == material) && material.HasProperty(id))
					{
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							SetInitial(material.GetColor("_" + name));
							break;
						case MaterialAPI.ShaderPropertyType.Float:
							SetInitial(material.GetFloat("_" + name));
							break;
						}
					}
				}

				public void SetInitial(string value)
				{
					if (id != 0 && !string.IsNullOrWhiteSpace(value))
					{
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							SetInitial(value.ToColor());
							break;
						case MaterialAPI.ShaderPropertyType.Float:
							SetInitial(value.ToFloat());
							break;
						}
					}
				}

				public void SetCurrent(string value)
				{
					if (id != 0 && !string.IsNullOrWhiteSpace(value))
					{
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							colorRP.Value = value.ToColor();
							break;
						case MaterialAPI.ShaderPropertyType.Float:
							floatRP.Value = value.ToFloat();
							break;
						}
					}
				}

				public void SetPropertyBlock(Renderer renderer)
				{
					if (!(null == renderer))
					{
						switch (type)
						{
						case MaterialAPI.ShaderPropertyType.Color:
							renderer.SetColorPropertyBlock(name, colorCurrent);
							break;
						case MaterialAPI.ShaderPropertyType.Float:
							renderer.SetFloatPropertyBlock(name, floatCurrent);
							break;
						}
					}
				}

				public string ToJson()
				{
					return JsonUtility.ToJson(this);
				}

				public static Property FromJson(string json)
				{
					return JsonUtility.FromJson<Property>(json);
				}

				public override string ToString()
				{
					string text = $"{id}, {name}, {type}";
					switch (type)
					{
					case MaterialAPI.ShaderPropertyType.Color:
						text += $", {colorCurrent}, {colorInitial}, {colorDefault}";
						break;
					case MaterialAPI.ShaderPropertyType.Float:
						text += $", {floatCurrent}, {floatInitial}, {floatDefault}, ({minValue}, {maxValue})";
						break;
					}
					return text;
				}
			}

			public ShaderType shaderType;

			public string shaderName;

			public string[] propertiesJsons;

			[NonSerialized]
			public Property[] properties;

			[NonSerialized]
			public Renderer[] renderers;

			[NonSerialized]
			private GameObject panelObj;

			public PropertyRP(ShaderType shaderType, Shader shader)
			{
				this.shaderType = shaderType;
				shaderName = shader.name;
				renderers = new Renderer[0];
				panelObj = null;
				SortedDictionary<string, Dictionary<string, MaterialEditorPluginBase.ShaderPropertyData>> xMLShaderProperties = MaterialEditorPluginBase.XMLShaderProperties;
				if (xMLShaderProperties.ContainsKey(shader.name))
				{
					MaterialEditorPluginBase.ShaderPropertyData[] source = (from pd in xMLShaderProperties[shader.name].Values
						where !string.IsNullOrWhiteSpace(pd.DefaultValue)
						where MaterialAPI.ShaderPropertyType.Color == pd.Type || MaterialAPI.ShaderPropertyType.Float == pd.Type
						orderby pd.Type, pd.Name
						select pd).ToArray();
					ShaderProperties shaderProperties = new ShaderProperties(shader);
					properties = (from pd in source
						select new Property(pd, shaderProperties) into pp
						where 0 < pp.id
						orderby pp.id
						select pp).ToArray();
				}
			}

			public GameObject CreateControl(GameObject parentObj, Vector2Int pos)
			{
				if (null != panelObj)
				{
					return panelObj;
				}
				Image image = UICreator.CreateInsidePanel(parentObj, pos);
				if (null != GVar.HFlag)
				{
					image.rectTransform.sizeDelta -= Vector2.up * (UIParts.lineHeight + 10);
					image.rectTransform.localPosition += Vector3.up * (UIParts.lineHeight + 10) / 2f;
				}
				pos = UIParts.leftTop;
				Dictionary<string, string> buttons = new Dictionary<string, string>();
				ShaderType shaderType = this.shaderType;
				if (shaderType != ShaderType.USS && (uint)(shaderType - 1) <= 1u)
				{
					buttons.Add("Preset1", "UTS_Default");
					buttons.Add("Preset2", "UTS_Real");
					buttons.Add("Preset3", "UTS_Anime");
				}
				Text text = UIParts.Heading(image.gameObject, pos, "Preset:", TextAnchor.UpperRight);
				pos.x += (int)text.preferredWidth + 5;
				foreach (string key in buttons.Keys)
				{
					Button button = UIParts.Button(image.gameObject, key, pos);
					button.OnClickAsObservable().Subscribe(delegate
					{
						Preset(buttons[key]);
					}).AddTo(image);
					pos.x += (int)button.GetComponent<RectTransform>().sizeDelta.x + 5;
				}
				Button button2 = UIParts.Button(image.gameObject, "Reset", pos);
				button2.OnClickAsObservable().Subscribe(delegate
				{
					Array.ForEach(properties, delegate(Property prop)
					{
						prop.Reset();
					});
				}).AddTo(image);
				RectTransform component = button2.GetComponent<RectTransform>();
				pos.x = (int)(image.rectTransform.sizeDelta.x - component.rect.width * 2f - 5f - 10f);
				UICreator.LeftTopPosition(component, pos);
				pos.x += (int)component.sizeDelta.x + 5;
				UIParts.Button(image.gameObject, "Default", pos).OnClickAsObservable().Subscribe(delegate
				{
					Array.ForEach(properties, delegate(Property prop)
					{
						prop.Reset(initial: false);
					});
				})
					.AddTo(image);
				pos = new Vector2Int(0, UIParts.lineHeight + 10);
				ScrollRect scrollRect = UICreator.CreateScrollView(image.gameObject);
				RectTransform component2 = scrollRect.GetComponent<RectTransform>();
				component2.sizeDelta = new Vector2(image.rectTransform.sizeDelta.x, image.rectTransform.sizeDelta.y - (float)pos.y);
				UICreator.LeftTopPosition(component2, pos);
				VerticalLayoutGroup component3 = scrollRect.content.GetComponent<VerticalLayoutGroup>();
				component3.childControlHeight = false;
				component3.padding = new RectOffset(0, 0, 10, 10);
				component3.childAlignment = TextAnchor.UpperLeft;
				int num = 0;
				Text text2 = UIParts.Heading(parentObj, Vector2Int.zero);
				num = (int)properties.Select(delegate(Property pt)
				{
					text2.text = pt.name;
					return text2.preferredWidth;
				}).Max();
				UnityEngine.Object.Destroy(text2.gameObject);
				num += 10;
				pos = Vector2Int.zero;
				Property[] array = properties;
				foreach (Property property in array)
				{
					GameObject gameObject = UIParts.CreateBGObject(property.name, scrollRect.content.gameObject, pos);
					pos.y += UIParts.lineHeight;
					switch (property.type)
					{
					case MaterialAPI.ShaderPropertyType.Color:
					{
						UIParts.Heading(gameObject, Vector2Int.zero, property.name + ":", num, TextAnchor.UpperRight);
						UIParts.HSVButtons hsvButtons = new UIParts.HSVButtons(gameObject, new Vector2Int(num, 0), property.colorCurrent, property.colorCurrent, property.colorDefault);
						hsvButtons.OnChangeColorAsObservable.Subscribe(delegate(Color color)
						{
							property.colorRP.Value = color;
							Array.ForEach(renderers, delegate(Renderer rd)
							{
								property.SetPropertyBlock(rd);
							});
						}).AddTo(image);
						property.colorRP.Subscribe(delegate(Color color)
						{
							hsvButtons.Color = color;
						}).AddTo(image);
						break;
					}
					case MaterialAPI.ShaderPropertyType.Float:
					{
						Slider slider = UIParts.SliderFloat(gameObject, Vector2Int.zero, property.floatCurrent, property.name, num, delegate(float val)
						{
							property.floatRP.Value = val;
							Array.ForEach(renderers, delegate(Renderer rd)
							{
								property.SetPropertyBlock(rd);
							});
						}, property.minValue, property.maxValue, property.floatDefault);
						property.floatRP.Subscribe(delegate(float value)
						{
							slider.value = value;
						}).AddTo(image.gameObject).AddTo(image);
						break;
					}
					}
				}
				scrollRect.content.sizeDelta = new Vector2(scrollRect.content.sizeDelta.x, pos.y + UIParts.lineHeight);
				panelObj = image.gameObject;
				panelObj.OnDestroyAsObservable().Subscribe(delegate
				{
					panelObj = null;
				});
				return panelObj;
			}

			public void SetActivePanel(bool active)
			{
				panelObj?.SetActive(active);
			}

			public void Preset(int sex = 1)
			{
				Preset("UTS_Default", sex);
			}

			public void Preset(string presetName, int sex = 1)
			{
				Dictionary<string, string> dictionary = UTSManager.Preset(presetName, sex);
				foreach (string key in dictionary.Keys)
				{
					Array.Find(properties, (Property pp) => pp.name == key)?.SetCurrent(dictionary[key]);
				}
			}

			public void SetInitial(PropertyRP source)
			{
				if (shaderName != source.shaderName || source.propertiesJsons == null)
				{
					return;
				}
				foreach (Property prop in from json in source.propertiesJsons
					where !string.IsNullOrWhiteSpace(json)
					select Property.FromJson(json) into property
					where property != null
					select property)
				{
					Array.Find(properties, (Property pp) => prop.name == pp.name)?.SetInitial(prop);
				}
			}

			public void SetAllPropertyBlock()
			{
				Array.ForEach(properties, delegate(Property prop)
				{
					Array.ForEach(renderers, delegate(Renderer rd)
					{
						prop.SetPropertyBlock(rd);
					});
				});
			}

			public string ToJson()
			{
				propertiesJsons = (from prop in properties
					where prop.modified
					select prop.ToJson()).ToArray();
				return JsonUtility.ToJson(this);
			}

			public static PropertyRP FromJson(string json)
			{
				return JsonUtility.FromJson<PropertyRP>(json);
			}
		}

		public class ShaderProperties
		{
			public class ShaderProperty
			{
				public string name;

				public int id;

				public ShaderPropertyType type;

				public Vector2 rangeValue;

				public float floatValue;

				public ShaderProperty(Shader shader, int index)
				{
					name = shader.GetPropertyName(index);
					id = shader.GetPropertyNameId(index);
					type = shader.GetPropertyType(index);
					switch (type)
					{
					case ShaderPropertyType.Float:
						floatValue = shader.GetPropertyDefaultFloatValue(index);
						break;
					case ShaderPropertyType.Range:
						floatValue = shader.GetPropertyDefaultFloatValue(index);
						rangeValue = shader.GetPropertyRangeLimits(index);
						break;
					case ShaderPropertyType.Color:
					case ShaderPropertyType.Vector:
						break;
					}
				}

				public override string ToString()
				{
					string text = $"{id}, {name}, {type}";
					switch (type)
					{
					case ShaderPropertyType.Float:
						text += $", {floatValue}";
						break;
					case ShaderPropertyType.Range:
						text += $", {floatValue}({rangeValue})";
						break;
					}
					return text;
				}
			}

			private Shader shader;

			public ShaderProperty[] shaderProperties { get; private set; }

			public ShaderProperties(Shader shader)
			{
				this.shader = shader;
				shaderProperties = GetShaderProperties(shader);
				Array.Sort(shaderProperties, (ShaderProperty a, ShaderProperty b) => a.id.CompareTo(b.id));
			}

			private static ShaderProperty[] GetShaderProperties(Shader shader)
			{
				return (from index in Enumerable.Range(0, shader.GetPropertyCount())
					select new ShaderProperty(shader, index)).ToArray();
			}

			public void Log()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(shader.name + Environment.NewLine);
				ShaderProperty[] array = shaderProperties;
				foreach (ShaderProperty arg in array)
				{
					stringBuilder.Append($"{arg}{Environment.NewLine}");
				}
				Utl.LogOutput(stringBuilder.ToString());
			}
		}

		private UTSPartSet[] utsPartSets;

		private ChaControl chara;

		private RendererStore[] rendererStores;

		public Dictionary<ShaderType, PropertyRP> propertyRPDic;

		public UTSManager(ChaControl chara)
		{
			this.chara = chara;
			rendererStores = new RendererStore[0];
			string[] keys = new string[2] { "KKUTS", "KKUSS" };
			Dictionary<string, MaterialEditorPluginBase.ShaderData> dictionary = MaterialEditorPluginBase.LoadedShaders.Where((KeyValuePair<string, MaterialEditorPluginBase.ShaderData> ls) => keys.Any((string key) => ls.Key.StartsWith(key))).ToDictionary((KeyValuePair<string, MaterialEditorPluginBase.ShaderData> ls) => ls.Key, (KeyValuePair<string, MaterialEditorPluginBase.ShaderData> sd) => sd.Value);
			MaterialEditorPluginBase.ShaderData shaderData = null;
			shaderData = ((!dictionary.ContainsKey("KKUTSclothes")) ? dictionary["KKUTSitem"] : dictionary["KKUTSclothes"]);
			MaterialEditorPluginBase.ShaderData shaderData2 = null;
			shaderData2 = ((!dictionary.ContainsKey("KKUTSclothes_Tess")) ? dictionary["KKUTSitem_Tess"] : dictionary["KKUTSclothes_Tess"]);
			utsPartSets = new UTSPartSet[11]
			{
				new UTSPartSet(chara, Part.body, dictionary["KKUSS"], dictionary["KKUTS"], dictionary["KKUTS_Tess"]),
				new UTSPartSet(chara, Part.face, dictionary["KKUSS"], dictionary["KKUTS"], dictionary["KKUTS_Tess"]),
				new UTSPartSet(chara, Part.hitomi, null, dictionary["KKUTSeye"], dictionary["KKUTSeye"]),
				new UTSPartSet(chara, Part.sirome, null, dictionary["KKUTSeyew"], dictionary["KKUTSeyew"]),
				new UTSPartSet(chara, Part.eyeline, null, dictionary["KKUTSeyew"], dictionary["KKUTSeyew"]),
				new UTSPartSet(chara, Part.mayuge, null, dictionary["KKUTSeyew"], dictionary["KKUTSeyew"]),
				new UTSPartSet(chara, Part.hair, dictionary["KKUSShair"], dictionary["KKUTShair"], dictionary["KKUTShair_Tess"]),
				new UTSPartSet(chara, Part.Clothes, dictionary["KKUSSitem"], shaderData, shaderData2),
				new UTSPartSet(chara, Part.Clothesalpha, dictionary["KKUSSalpha"], dictionary["KKUTSalpha"], dictionary["KKUTSalpha_Tess"]),
				new UTSPartSet(chara, Part.underware, dictionary["KKUSSitem"], shaderData, shaderData2),
				new UTSPartSet(chara, Part.underwarealpha, dictionary["KKUSSalpha"], dictionary["KKUTSalpha"], dictionary["KKUTSalpha_Tess"])
			};
			if (chara.sex == 0)
			{
				utsPartSets = utsPartSets.Concat(new UTSPartSet[1]
				{
					new UTSPartSet(chara, Part.dankon, dictionary["KKUSS"], dictionary["KKUTS"], dictionary["KKUTS_Tess"])
				}).ToArray();
			}
			propertyRPDic = new Dictionary<ShaderType, PropertyRP>
			{
				{
					ShaderType.USS,
					new PropertyRP(ShaderType.USS, dictionary["KKUSS"].Shader)
				},
				{
					ShaderType.UTS,
					new PropertyRP(ShaderType.UTS, dictionary["KKUTS"].Shader)
				},
				{
					ShaderType.UTSTESS,
					new PropertyRP(ShaderType.UTSTESS, dictionary["KKUTS_Tess"].Shader)
				}
			};
		}

		public void ChangeAllShaders(ShaderType type = ShaderType.UTS, bool[] partsState = null)
		{
			partsState = partsState ?? (from part in Utl.EnumToArray<Part>()
				select true).ToArray();
			Part[] array = (from i in partsState.Select((bool b, int i) => (!b) ? (-1) : i)
				where i != -1
				select (Part)i).ToArray();
			if (array.Length != 0)
			{
				ChangeShaders(type, array);
			}
		}

		public void ChangeShaders(ShaderType type = ShaderType.UTS, params Part[] parts)
		{
			Utl.LogOutput(string.Format("ChangeShaders: {0}, {1}", type, string.Join(", ", parts.Select((Part part) => $"{part}"))));
			BenchmarkTimer benchmarkTimer = new BenchmarkTimer(auto: true, log: false, null, "ChangeShaders").DoNoting();
			foreach (UTSPartSet item in utsPartSets.Where((UTSPartSet uts) => parts.Contains(uts.part)))
			{
				item.Init();
				MaterialEditorPluginBase.ShaderData shaderData = null;
				switch (type)
				{
				case ShaderType.USS:
					shaderData = item.ussSD;
					break;
				case ShaderType.UTSTESS:
					shaderData = item.utsTessSD;
					break;
				default:
					shaderData = item.utsSD;
					break;
				}
				if (shaderData == null || null == shaderData.Shader)
				{
					continue;
				}
				UTSRenderer[] utsRenderers = item.utsRenderers;
				foreach (UTSRenderer rds in utsRenderers)
				{
					if (!rendererStores.Any((RendererStore rs) => rs.Renderer == rds.renderer))
					{
						rendererStores = rendererStores.Concat(new RendererStore[1]
						{
							new RendererStore(rds.renderer)
						}).ToArray();
					}
					rds.ChangeShader(shaderData.Shader, shaderData.RenderQueue);
				}
				item.change = true;
			}
			propertyRPDic[type].renderers = (from rs in rendererStores
				select rs.Renderer into rd
				where null != rd
				select rd).Distinct().ToArray();
			if (chara.sex == 0)
			{
				propertyRPDic[type].Preset(chara.sex);
			}
			UniTask.Void(async delegate
			{
				await UniTask.NextFrame();
				propertyRPDic[type].SetAllPropertyBlock();
			});
			benchmarkTimer.Display();
		}

		public void SetPropertyTest()
		{
			propertyRPDic[ShaderType.UTS].Preset();
			propertyRPDic[ShaderType.UTS].SetAllPropertyBlock();
		}

		public void Restore()
		{
			Array.ForEach(rendererStores, delegate(RendererStore rs)
			{
				rs.Restore();
			});
			rendererStores = new RendererStore[0];
		}

		public void Restore(params Part[] parts)
		{
			foreach (UTSPartSet item in utsPartSets.Where((UTSPartSet uts) => parts.Contains(uts.part) && uts.utsRenderers != null))
			{
				foreach (UTSRenderer rds in item.utsRenderers.Where((UTSRenderer uTSRenderer) => uTSRenderer != null))
				{
					foreach (RendererStore item2 in rendererStores.Where((RendererStore rs) => rs.Renderer == rds.renderer))
					{
						item2.Restore();
					}
				}
				item.change = false;
			}
		}

		public static Dictionary<string, string> Preset(string presetName, int sex = 1)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (1 == sex)
			{
				dictionary.Add("ShadowColor", "0.9, 0.9, 0.9, 1");
			}
			switch (presetName)
			{
			case "UTS_Default":
				dictionary.Add("1st_ShadeColor", "0.6, 0.6, 0.6, 1");
				dictionary.Add("2nd_ShadeColor", "0.85, 0.85, 0.85, 1");
				dictionary.Add("1st_ShadeColor_Feather", "0.75");
				dictionary.Add("1st_ShadeColor_Step", "1");
				dictionary.Add("2nd_ShadeColor_Feather", "1");
				dictionary.Add("2nd_ShadeColor_Step", "1");
				dictionary.Add("HighColor_Power", "0.2");
				dictionary.Add("Is_SpecularToHighColor", "0.14");
				break;
			case "UTS_Real":
				dictionary.Add("1st_ShadeColor", "0.5357141, 0.528061, 0.528061, 1");
				dictionary.Add("2nd_ShadeColor", "0.3285713, 0.3285713, 0.3285713, 1");
				dictionary.Add("1st_ShadeColor_Feather", "1");
				dictionary.Add("1st_ShadeColor_Step", "1");
				dictionary.Add("2nd_ShadeColor_Feather", "1");
				dictionary.Add("2nd_ShadeColor_Step", "1");
				dictionary.Add("HighColor_Power", "0.2029668");
				dictionary.Add("Is_SpecularToHighColor", "0.1360383");
				break;
			case "UTS_Anime":
				dictionary.Add("1st_ShadeColor", "0.75, 0.75, 0.75, 1");
				dictionary.Add("2nd_ShadeColor", "0.6, 0.6, 0.6, 1");
				dictionary.Add("1st_ShadeColor_Feather", "0.0001");
				dictionary.Add("1st_ShadeColor_Step", "0.6");
				dictionary.Add("2nd_ShadeColor_Feather", "0.2");
				dictionary.Add("2nd_ShadeColor_Step", "0.3");
				dictionary.Add("HighColor_Power", "0.2029668");
				dictionary.Add("Is_SpecularToHighColor", "0.01");
				break;
			}
			return dictionary;
		}
	}
}
