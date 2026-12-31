using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Manager;
using MaterialEditorAPI;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_Common
{
	public class MaleShader
	{
		private class CreateSkinedMeshCollider : MonoBehaviour
		{
			private MeshCollider meshCollider;

			private SkinnedMeshRenderer skinnedMeshRenderer;

			private int interval;

			private int skipFrame;

			private CreateSkinedMeshCollider()
			{
				interval = 30;
				skipFrame = 0;
			}

			public CreateSkinedMeshCollider Initialize(int interval, int skip = 0)
			{
				this.interval = interval;
				skipFrame = skip;
				return this;
			}

			private void Start()
			{
				meshCollider = GetComponent<MeshCollider>();
				if (null == meshCollider)
				{
					return;
				}
				skinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
				if (!(null == skinnedMeshRenderer))
				{
					this.UpdateAsObservable().Skip(skipFrame).ThrottleFirstFrame(interval)
						.Subscribe(delegate
						{
							Mesh mesh = new Mesh();
							skinnedMeshRenderer.BakeMesh(mesh);
							meshCollider.sharedMesh = null;
							meshCollider.sharedMesh = mesh;
						})
						.AddTo(this);
				}
			}
		}

		[Serializable]
		public class MaleObj
		{
			public Part part;

			public bool[] stateShaderTypes;

			[NonSerialized]
			public ShaderType shaderType;

			[NonSerialized]
			public int hitCount;

			[NonSerialized]
			public int minHitCount;

			public GameObject cloneObj { get; private set; }

			public GameObject[] matchObjs { get; private set; }

			public string Json => JsonUtility.ToJson(this);

			private MaleObj()
			{
				stateShaderTypes = Enumerable.Repeat(element: true, Enum.GetNames(typeof(ShaderType)).Length).ToArray();
				shaderType = ShaderType.NORMAL;
				cloneObj = null;
				matchObjs = new GameObject[0];
				hitCount = 0;
				minHitCount = 0;
			}

			public MaleObj(Part part)
				: this()
			{
				this.part = part;
				SetDefaultStateShaderTypes();
			}

			public void SetDefaultStateShaderTypes()
			{
				if (stateShaderTypes == null || Enum.GetNames(typeof(ShaderType)).Length != stateShaderTypes.Length)
				{
					stateShaderTypes = Enumerable.Repeat(element: true, Enum.GetNames(typeof(ShaderType)).Length).ToArray();
				}
				foreach (int item in Enumerable.Range(0, stateShaderTypes.Length))
				{
					bool state = true;
					switch (part)
					{
					case Part.DAN:
						if (item != 1 && item == 2)
						{
							state = false;
						}
						break;
					case Part.DAN_F:
						if (item == 2)
						{
							state = false;
						}
						break;
					}
					SetState(item, state);
				}
			}

			public void SetState(int type, bool state)
			{
				SetState((ShaderType)type, state);
			}

			public void SetState(ShaderType type, bool state)
			{
				if (stateShaderTypes[(int)type] != state)
				{
					stateShaderTypes[(int)type] = state;
				}
			}

			public bool GetState(int type)
			{
				return GetState((ShaderType)type);
			}

			public bool GetState(ShaderType type)
			{
				return stateShaderTypes[(int)type];
			}

			public MaleObj Copy(MaleObj source)
			{
				if (source == null || source.stateShaderTypes == null || source.stateShaderTypes.Length == 0)
				{
					return this;
				}
				part = source.part;
				stateShaderTypes = new bool[source.stateShaderTypes.Length];
				foreach (int item in Enumerable.Range(0, source.stateShaderTypes.Length))
				{
					stateShaderTypes[item] = source.stateShaderTypes[item];
				}
				return this;
			}

			public void SetObj(GameObject obj)
			{
				cloneObj = obj;
				if (part == Part.HEAD)
				{
					string[] array = new string[3] { "cf_O_face", "ct_hairB", "ct_hairF" };
					foreach (string name in array)
					{
						SkinnedMeshRenderer skinnedMeshRenderer = Array.Find(obj.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true), (SkinnedMeshRenderer smr) => smr.transform.GetFullPath().Contains(name));
						if (null != skinnedMeshRenderer)
						{
							matchObjs = matchObjs.Concat(new GameObject[1] { skinnedMeshRenderer.gameObject }).ToArray();
						}
					}
				}
				else
				{
					matchObjs = new GameObject[1] { obj };
				}
			}

			public static GameObject OriginalObj(Part part)
			{
				string name;
				switch (part)
				{
				case Part.HEAD:
					name = "/HScene/chaM_001/BodyTop/p_cf_body_bone/cf_j_root/cf_n_height/cf_j_hips/cf_j_spine01/cf_j_spine02/cf_j_spine03/cf_j_neck/cf_j_head/cf_s_head/p_cf_head_bone";
					break;
				case Part.DAN:
					name = "/HScene/chaM_001/BodyTop/p_cm_body_00/cf_o_root/n_cm_body/n_dankon/o_dankon";
					break;
				case Part.DAN_F:
					name = "/HScene/chaM_001/BodyTop/p_cm_body_00/cf_o_root/n_cm_body/n_dankon/o_dan_f";
					break;
				default:
					name = "/HScene/chaM_001/BodyTop/p_cm_body_00/cf_o_root/n_cm_body/o_body_a";
					break;
				}
				return GameObject.Find(name);
			}

			public static MaleObj CreateFromJSON(string json)
			{
				MaleObj maleObj = null;
				try
				{
					maleObj = JsonUtility.FromJson<MaleObj>(json);
					if (maleObj != null)
					{
						if (!Enum.IsDefined(typeof(Part), maleObj.part))
						{
							maleObj = null;
						}
						if (maleObj.stateShaderTypes == null || Enum.GetNames(typeof(ShaderType)).Length != maleObj.stateShaderTypes.Length)
						{
							maleObj.SetDefaultStateShaderTypes();
						}
					}
				}
				catch (Exception)
				{
				}
				return maleObj;
			}
		}

		public enum ShaderType
		{
			NORMAL,
			GOO,
			NONE
		}

		public enum Part
		{
			[Description("Head")]
			HEAD,
			[Description("Body")]
			BODY,
			[Description("Right Arm")]
			ARM_RIGHT,
			[Description("Left Arm")]
			ARM_LEFT,
			[Description("Right Leg")]
			LEG_RIGHT,
			[Description("Left Leg")]
			LEG_LEFT,
			[Description("Penis")]
			DAN,
			[Description("Scrotum")]
			DAN_F
		}

		private static readonly string[] malePaths = new string[2] { "/HScene/chaM_001", "/HScene/chaM_002" };

		private static readonly int TEX_SIZE = 4096;

		private Dictionary<Renderer, (bool enable, Material[] materials)> rendererDict;

		private static Dictionary<GameObject, int> ChangeLayerDict = new Dictionary<GameObject, int>();

		private Shader gooShader;

		public static MaleShader Inst { get; private set; } = null;

		public bool active { get; private set; }

		public Dictionary<Renderer, (bool enable, Material[] materials)> RendererDict => rendererDict;

		public static bool CanToggleMaleShader
		{
			get
			{
				if (null == GVar.HFlag)
				{
					return false;
				}
				return !new HFlag.EMode[5]
				{
					HFlag.EMode.none,
					HFlag.EMode.aibu,
					HFlag.EMode.masturbation,
					HFlag.EMode.peeping,
					HFlag.EMode.lesbian
				}.Contains(GVar.HFlag.mode);
			}
		}

		public MaleShader()
		{
			Inst = this;
			active = false;
			rendererDict = new Dictionary<Renderer, (bool, Material[])>();
			gooShader = null;
			string[] array = malePaths;
			Renderer[] componentsInChildren;
			foreach (string text in array)
			{
				GameObject gameObject = GameObject.Find(text);
				if ((bool)gameObject)
				{
					componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
					foreach (Renderer renderer in componentsInChildren)
					{
						rendererDict.Add(renderer, (renderer.enabled, new Material[0].Concat(renderer.materials).ToArray()));
					}
				}
				ChangeLayerDict = ChangeLayerDict.Concat(ChangeLayerMale(text)).GroupBy((KeyValuePair<GameObject, int> pair) => pair.Key, (GameObject _, IEnumerable<KeyValuePair<GameObject, int>> pairs) => pairs.First()).ToDictionary((KeyValuePair<GameObject, int> pair) => pair.Key, (KeyValuePair<GameObject, int> pair) => pair.Value);
			}
			componentsInChildren = HandItemRenderers();
			foreach (Renderer renderer2 in componentsInChildren)
			{
				rendererDict.Add(renderer2, (renderer2.enabled, new Material[0].Concat(renderer2.materials).ToArray()));
			}
			string key = null;
			switch (ConfigManager.Config.maleShaderType)
			{
			case "Translucency":
				key = "AIT/Skin Translucency";
				break;
			case "Translucency simple":
				key = "AIT/Skin Translucency simple";
				break;
			case "Alpha":
				key = "Shader Forge/main_alpha";
				break;
			case "Liquid":
				key = "AIT/Liquid";
				break;
			default:
				key = "Goo";
				ConfigManager.SetMaleShaderType(key);
				break;
			}
			if (!string.IsNullOrWhiteSpace(key))
			{
				gooShader = (from sd in MaterialEditorPluginBase.LoadedShaders
					where key == sd.Key
					select sd.Value.Shader).First();
			}
			if (!(null == gooShader))
			{
				active = true;
			}
		}

		public void Destroy()
		{
			foreach (KeyValuePair<GameObject, int> item in ChangeLayerDict.Where((KeyValuePair<GameObject, int> d) => null != d.Key))
			{
				item.Key.layer = item.Value;
			}
			Inst = null;
		}

		public static void VisibleMale(bool visible = true, int delay = 0)
		{
			if (CanToggleMaleShader && Manager.Config.HData.VisibleBody != visible)
			{
				Observable.Timer(TimeSpan.FromSeconds(delay), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
				{
					Manager.Config.HData.VisibleBody = visible;
					Manager.Config.HData.VisibleSon = visible;
				});
			}
		}

		public void ChangeShader(MaleObj maleObj)
		{
			ChangeShader(maleObj, maleObj.hitCount);
		}

		public void ChangeShader(MaleObj maleObj, int hitCount)
		{
			if (!active)
			{
				return;
			}
			maleObj.hitCount = Math.Max(hitCount, maleObj.minHitCount);
			ShaderType type = ShaderType.NORMAL;
			(ShaderType, bool)[] array = (from state in maleObj.stateShaderTypes
				select (type++, state: state) into val
				where val.state
				select val).ToArray();
			ShaderType[] array2 = (from st in Enumerable.Range(0, Enum.GetNames(typeof(ShaderType)).Length)
				select (ShaderType)st).ToArray();
			if (array.Length != 0)
			{
				int num = 0;
				foreach (int item in Enumerable.Range(0, array2.Length))
				{
					array2[item] = array[num].Item1;
					if (array.Length > num + 1)
					{
						num++;
					}
				}
			}
			ShaderType shaderType = array2[0];
			if (maleObj.part == Part.BODY)
			{
				if (2 < maleObj.hitCount)
				{
					shaderType = array2[2];
				}
				else if (0 < maleObj.hitCount)
				{
					shaderType = array2[1];
				}
			}
			else if (1 < maleObj.hitCount)
			{
				shaderType = array2[2];
			}
			else if (0 < maleObj.hitCount)
			{
				shaderType = array2[1];
			}
			if (maleObj.shaderType != shaderType)
			{
				maleObj.shaderType = shaderType;
				switch (shaderType)
				{
				case ShaderType.GOO:
					ChangeGooShader(maleObj, copy: true);
					break;
				case ShaderType.NORMAL:
					ChangeOrgShader(maleObj);
					break;
				case ShaderType.NONE:
					ChangeNoneShader(maleObj);
					break;
				}
			}
		}

		private void ChangeNoneShader(MaleObj maleObj)
		{
			if (!active || null == maleObj.cloneObj)
			{
				return;
			}
			Renderer[] componentsInChildren = maleObj.cloneObj.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (rendererDict.ContainsKey(renderer))
				{
					renderer.enabled = false;
				}
			}
		}

		private void ChangeGooShader(MaleObj maleObj, bool copy = false, float alpha = 0.5f)
		{
			if (!active || null == maleObj.cloneObj)
			{
				return;
			}
			int num = 3990;
			Renderer[] componentsInChildren = maleObj.cloneObj.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (rendererDict.ContainsKey(renderer))
				{
					renderer.enabled = rendererDict[renderer].enable;
				}
				bool flag = Part.DAN == maleObj.part || Part.DAN_F == maleObj.part;
				Material[] materials = renderer.materials;
				for (int j = 0; j < materials.Length; j++)
				{
					Material material = ((!copy) ? materials[j] : new Material(gooShader));
					material = SetGooMaterialParameter(material, alpha);
					if (flag)
					{
						material.renderQueue = num;
					}
					else
					{
						material.renderQueue = num + 1;
					}
					materials[j] = material;
				}
				renderer.materials = materials;
			}
		}

		private void ChangeOrgShader(MaleObj maleObj)
		{
			if (!active || null == maleObj.cloneObj)
			{
				return;
			}
			Renderer[] componentsInChildren = maleObj.cloneObj.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (rendererDict.ContainsKey(renderer))
				{
					renderer.enabled = rendererDict[renderer].enable;
					renderer.materials = rendererDict[renderer].materials;
				}
			}
			componentsInChildren = HandItemRenderers();
			foreach (Renderer renderer2 in componentsInChildren)
			{
				if (rendererDict.ContainsKey(renderer2))
				{
					renderer2.enabled = rendererDict[renderer2].enable;
					renderer2.materials = rendererDict[renderer2].materials;
				}
			}
		}

		public static void ChangeHandItemShader(Shader shader)
		{
			Material material = new Material(shader);
			material = SetGooMaterialParameter(material);
			Renderer[] array = HandItemRenderers();
			foreach (Renderer renderer in array)
			{
				Material[] materials = renderer.materials;
				for (int j = 0; j < materials.Length; j++)
				{
					materials[j] = material;
				}
				renderer.materials = materials;
			}
		}

		public static Renderer[] HandItemRenderers()
		{
			List<Renderer> list = new List<Renderer>();
			HandCtrl[] array = UnityEngine.Object.FindObjectsOfType<HandCtrl>();
			foreach (HandCtrl handCtrl in array)
			{
				foreach (KeyValuePair<int, HandCtrl.AibuItem> item in (Dictionary<int, HandCtrl.AibuItem>)handCtrl.GetType().InvokeMember("dicItem", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.GetField, null, handCtrl, null))
				{
					list.AddRange(item.Value.obj.GetComponentsInChildren<Renderer>(includeInactive: true));
				}
			}
			return list.ToArray();
		}

		private static Material SetGooMaterialParameter(Material material, float alpha = 0.5f)
		{
			string maleShaderType = ConfigManager.Config.maleShaderType;
			if (!(maleShaderType == "Liquid"))
			{
				if (maleShaderType == "Goo")
				{
					if (0f == alpha)
					{
						TCMaterialAPI.SetColor(material, "Albedo", new Color(0.7f, 0.7f, 0.7f, alpha));
					}
					else
					{
						TCMaterialAPI.SetColor(material, "Albedo", new Color(0.7f, 0.7f, 0.7f, 1f));
					}
					TCMaterialAPI.SetFloat(material, "Alpha", alpha);
					TCMaterialAPI.SetFloat(material, "FresnelAlpha", 0f);
					TCMaterialAPI.SetFloat(material, "FresnelBias", 0f);
					TCMaterialAPI.SetFloat(material, "FresnelPower", 0f);
					TCMaterialAPI.SetFloat(material, "FresnelScale", 0f);
					TCMaterialAPI.SetFloat(material, "MatcapAlpha", 0.3f);
					TCMaterialAPI.SetFloat(material, "Metallic", 0f);
					TCMaterialAPI.SetFloat(material, "Sh", 0.3f);
					TCMaterialAPI.SetFloat(material, "Smoothness", 0.3f);
					TCMaterialAPI.SetFloat(material, "_Cull", 0f);
					Texture2D texture2D = CommonLib.LoadAsset<Texture2D>("chara/goo_defaults.unity3d", "matcap3-");
					string text = "Matcap";
					if (material.HasProperty("_" + text))
					{
						TextureWrapMode? textureWrapMode = material.GetTexture("_" + text)?.wrapMode;
						if (textureWrapMode.HasValue)
						{
							texture2D.wrapMode = textureWrapMode.Value;
						}
						material.SetTexture("_" + text, texture2D);
					}
				}
			}
			else
			{
				TCMaterialAPI.SetFloat(material, "Cutoff", 0f);
			}
			return material;
		}

		public static MaleObj[] CreateMaleFps(Def.Layer layer)
		{
			MaleObj[] array = new Part[8]
			{
				Part.HEAD,
				Part.BODY,
				Part.ARM_RIGHT,
				Part.ARM_LEFT,
				Part.LEG_RIGHT,
				Part.LEG_LEFT,
				Part.DAN,
				Part.DAN_F
			}.Select((Part part) => new MaleObj(part)).ToArray();
			foreach (int item in Enumerable.Range(0, array.Length))
			{
				MaleFps(array[item], layer, array);
			}
			return array;
		}

		private static GameObject MaleFps(MaleObj maleObj, Def.Layer layer, MaleObj[] maleObjs)
		{
			GameObject gameObject = MaleObj.OriginalObj(maleObj.part);
			if (null == gameObject)
			{
				return null;
			}
			GameObject gameObject2 = Utl.Clone(gameObject);
			gameObject2.name = $"{gameObject.name}_{maleObj.part}_{layer}";
			maleObj.SetObj(gameObject2);
			Mesh mesh = null;
			SkinnedMeshRenderer component = gameObject2.GetComponent<SkinnedMeshRenderer>();
			if (null != component)
			{
				component.sharedMesh = UnityEngine.Object.Instantiate(component.sharedMesh);
				mesh = component.sharedMesh;
			}
			Renderer[] componentsInChildren = gameObject2.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				Inst.rendererDict.Add(renderer, (renderer.enabled, new Material[0].Concat(renderer.materials).ToArray()));
			}
			Rect[] array = new Rect[0];
			switch (maleObj.part)
			{
			case Part.ARM_RIGHT:
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 0f, 2406f, TEX_SIZE)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2407f, 333f, TEX_SIZE - 2407, 752f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3561f, 1085f, TEX_SIZE - 3561, TEX_SIZE - 1085)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3784f, 0f, TEX_SIZE - 3466, 400f)) }).ToArray();
				break;
			case Part.ARM_LEFT:
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 0f, 2406f, TEX_SIZE)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2407f, 1085f, TEX_SIZE - 2407, TEX_SIZE - 1085)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2407f, 0f, 535f, 1085f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3784f, 0f, TEX_SIZE - 3784, 290f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3466f, 0f, 314f, 333f)) }).ToArray();
				break;
			case Part.BODY:
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2991f, 0f, TEX_SIZE - 2991, 1085f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2406f, 1085f, 1094f, TEX_SIZE - 1085)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 1827f, 550f, TEX_SIZE - 1827)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(732f, 1827f, TEX_SIZE - 732, TEX_SIZE - 1827)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2973f, 469f, 100f, 191f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3406f, 1252f, 107f, 218f)) }).ToArray();
				break;
			case Part.LEG_RIGHT:
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(550f, 1500f, 1284f, TEX_SIZE - 1500)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(547f, 1650f, 188f, 623f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(1392f, 1602f, 883f, 195f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 0f, 3472f, 500f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3778f, 281f, TEX_SIZE - 3778, 500f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 333f, TEX_SIZE, 1452f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2417f, 1500f, TEX_SIZE - 2417, TEX_SIZE - 1500)) }).ToArray();
				break;
			case Part.LEG_LEFT:
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 1785f, 737f, TEX_SIZE - 1785)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(1833f, 1785f, TEX_SIZE - 1833, TEX_SIZE - 1785)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(547f, 1650f, 188f, 623f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(1392f, 1602f, 883f, 195f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 0f, 3472f, 500f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(3778f, 281f, TEX_SIZE - 3778, 500f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(0f, 333f, TEX_SIZE, 1452f)) }).ToArray();
				array = array.Concat(new Rect[1] { TransMeshUVRect(new Rect(2417f, 1500f, TEX_SIZE - 2417, TEX_SIZE - 1500)) }).ToArray();
				break;
			}
			(int, Rect, List<int>)[] array2 = new(int, Rect, List<int>)[3]
			{
				(1, TransMeshUVRect(new Rect(3285f, 16f, 171f, 302f)), new List<int>()),
				(2, TransMeshUVRect(new Rect(3481f, 5f, 283f, 323f)), new List<int>()),
				(3, TransMeshUVRect(new Rect(3807f, 44f, 247f, 220f)), new List<int>())
			};
			if (null != mesh && array.Length != 0)
			{
				Vector2[] uv = mesh.uv;
				List<int> list = new List<int>();
				foreach (int item2 in Enumerable.Range(0, uv.Length))
				{
					Rect[] array3 = array;
					foreach (Rect rect in array3)
					{
						if (rect.Contains(uv[item2]))
						{
							list.Add(item2);
						}
					}
				}
				Part[] source = new Part[4]
				{
					Part.ARM_RIGHT,
					Part.ARM_LEFT,
					Part.LEG_RIGHT,
					Part.LEG_LEFT
				};
				if (source.Contains(maleObj.part))
				{
					foreach (int item3 in Enumerable.Range(0, uv.Length))
					{
						(int, Rect, List<int>)[] array4 = array2;
						for (int i = 0; i < array4.Length; i++)
						{
							(int, Rect, List<int>) tuple = array4[i];
							Rect item = tuple.Item2;
							if (item.Contains(uv[item3]))
							{
								tuple.Item3.Add(item3);
							}
						}
					}
				}
				int[] triangles = mesh.triangles;
				List<int> list2 = new List<int>();
				int[] unit = new int[3];
				int num = 0;
				int[] array5 = triangles;
				foreach (int num2 in array5)
				{
					unit[num % 3] = num2;
					num++;
					if (num % 3 != 0 || -1 < list.BinarySearch(unit[0]) || -1 < list.BinarySearch(unit[1]) || -1 < list.BinarySearch(unit[2]))
					{
						continue;
					}
					if (source.Contains(maleObj.part))
					{
						Part part = maleObj.part;
						if ((uint)(part - 2) <= 1u)
						{
							if (array2.Where(((int number, Rect rect, List<int> index) nail) => 1 != nail.number).Any(((int number, Rect rect, List<int> index) nail) => -1 < nail.index.BinarySearch(unit[0]) || -1 < nail.index.BinarySearch(unit[1]) || -1 < nail.index.BinarySearch(unit[2])))
							{
								continue;
							}
							if (array2.Where(((int number, Rect rect, List<int> index) nail) => 1 == nail.number).Any(((int number, Rect rect, List<int> index) nail) => -1 < nail.index.BinarySearch(unit[0]) || -1 < nail.index.BinarySearch(unit[1]) || -1 < nail.index.BinarySearch(unit[2])))
							{
								switch (maleObj.part)
								{
								case Part.ARM_RIGHT:
									if (1000 > unit[0] || 4600 > unit[0] || (5000 <= unit[0] && 6300 > unit[0]))
									{
										continue;
									}
									break;
								case Part.ARM_LEFT:
									if (1000 > unit[0] || (4600 <= unit[0] && (5000 > unit[0] || 6300 <= unit[0])))
									{
										continue;
									}
									break;
								}
							}
						}
						else
						{
							if (array2.Where(((int number, Rect rect, List<int> index) nail) => 1 == nail.number).Any(((int number, Rect rect, List<int> index) nail) => -1 < nail.index.BinarySearch(unit[0]) || -1 < nail.index.BinarySearch(unit[1]) || -1 < nail.index.BinarySearch(unit[2])))
							{
								continue;
							}
							if (array2.Where(((int number, Rect rect, List<int> index) nail) => 1 != nail.number).Any(((int number, Rect rect, List<int> index) nail) => -1 < nail.index.BinarySearch(unit[0]) || -1 < nail.index.BinarySearch(unit[1]) || -1 < nail.index.BinarySearch(unit[2])))
							{
								switch (maleObj.part)
								{
								case Part.LEG_RIGHT:
									if (1000 > unit[0] || 4895 > unit[0] || 4904 > unit[0])
									{
										continue;
									}
									if (4913 <= unit[0])
									{
										if (4922 > unit[0] || 4931 > unit[0] || 5737 > unit[0])
										{
											continue;
										}
										if (5749 <= unit[0] && 5758 <= unit[0] && 5767 <= unit[0])
										{
										}
									}
									break;
								case Part.LEG_LEFT:
									if (1000 > unit[0] || 4895 > unit[0] || 4904 > unit[0])
									{
										break;
									}
									if (4913 > unit[0])
									{
										continue;
									}
									if (4922 <= unit[0] && 4931 <= unit[0] && 5737 <= unit[0])
									{
										if (5749 <= unit[0] && 5758 <= unit[0] && 5767 <= unit[0])
										{
										}
										continue;
									}
									break;
								}
							}
						}
					}
					list2.AddRange(unit);
				}
				mesh.SetTriangles(list2.ToArray(), 0);
				mesh.RecalculateBounds();
				mesh.RecalculateNormals();
			}
			gameObject2.SetLayerRecursively((int)layer);
			int num3 = Array.IndexOf(new Def.Layer[5]
			{
				Def.Layer.MALE01_CAM1,
				Def.Layer.MALE01_CAM2,
				Def.Layer.MALE01_CAM3,
				Def.Layer.MALE01_CAM4,
				Def.Layer.MALE01_CAM5
			}, layer);
			num3 = ((-1 != num3) ? num3 : 0);
			int num4 = 5;
			int num5 = Array.IndexOf(maleObjs, maleObj);
			GameObject[] matchObjs = maleObj.matchObjs;
			foreach (GameObject obj in matchObjs)
			{
				obj.AddComponent<MeshCollider>();
				obj.AddComponent<CreateSkinedMeshCollider>().Initialize(maleObjs.Length * num4, (-1 < num5) ? (num3 + num5 * num4) : 0);
			}
			return gameObject2;
		}

		private static bool CheckMeshUVRect(Vector2 uv, Rect rect)
		{
			if (rect.x < uv.x && rect.x + rect.width > uv.x)
			{
				if (rect.y < uv.y)
				{
					return rect.y + rect.height > uv.y;
				}
				return false;
			}
			return false;
		}

		private static Rect TransMeshUVRect(Rect rect)
		{
			rect.x /= TEX_SIZE;
			rect.y = ((float)TEX_SIZE - (rect.y + rect.height)) / (float)TEX_SIZE;
			rect.width /= TEX_SIZE;
			rect.height /= TEX_SIZE;
			return rect;
		}

		private static Dictionary<GameObject, int> ChangeLayerMale(string path)
		{
			GameObject gameObject = GameObject.Find(path);
			if (!gameObject)
			{
				return new Dictionary<GameObject, int>();
			}
			return ChangeLayerOnlyRenderer(gameObject, 1);
		}

		private static Dictionary<GameObject, int> ChangeLayerOnlyRendererForced(GameObject gameObject, int to)
		{
			Dictionary<GameObject, int> dic = new Dictionary<GameObject, int>();
			Array.ForEach((from r in gameObject.GetComponentsInChildren<Renderer>(includeInactive: true)
				select r.gameObject).ToArray(), delegate(GameObject g)
			{
				dic.Add(g, g.layer);
				g.layer = to;
			});
			return dic;
		}

		private static Dictionary<GameObject, int> ChangeLayerOnlyRenderer(GameObject gameObject, int to, int from = 10)
		{
			Dictionary<GameObject, int> dic = new Dictionary<GameObject, int>();
			if (to == from)
			{
				return dic;
			}
			Array.ForEach((from r in gameObject.GetComponentsInChildren<Renderer>(includeInactive: true)
				where r.gameObject.layer == @from
				select r.gameObject).ToArray(), delegate(GameObject g)
			{
				dic.Add(g, g.layer);
				g.layer = to;
			});
			return dic;
		}
	}
}
