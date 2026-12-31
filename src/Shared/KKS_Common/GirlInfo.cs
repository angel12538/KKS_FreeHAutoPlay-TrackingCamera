using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SaveData;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace KKS_Common
{
	public class GirlInfo
	{
		public class SmoothFollowPosition : MonoBehaviour
		{
			private Transform[] follows;

			public float smoothTime = 1f;

			public float maxSpeed = 0.5f;

			private Vector3 velocity = Vector3.zero;

			public SmoothFollowPosition()
			{
				smoothTime = 1f;
				maxSpeed = 0.5f;
			}

			public void Initialize(EyeObject[] eyes)
			{
				follows = eyes.Select((EyeObject eye) => eye.eyeTransform).ToArray();
			}

			public void Initialize(Transform target)
			{
				follows = new Transform[1] { target };
			}

			private void Start()
			{
				(from _ in this.UpdateAsObservable()
					where follows != null && follows.Length != 0
					select _).Subscribe(delegate
				{
					Vector3 target = ((1 < follows.Length) ? Vector3.Lerp(follows[0].position, follows[1].position, 0.5f) : follows[0].position);
					base.transform.position = Vector3.SmoothDamp(base.transform.position, target, ref velocity, smoothTime, maxSpeed);
				}).AddTo(this);
			}
		}

		public class SmoothFollowRotation : MonoBehaviour
		{
			public enum AxisMode
			{
				None,
				OnlyY,
				OnlyXY
			}

			private Transform follow;

			private Vector3 velocity = Vector3.zero;

			private AxisMode axisMode;

			public static float SmoothTime { get; set; } = 1f;

			public void Initialize(Transform target, AxisMode axisMode = AxisMode.None)
			{
				follow = target;
				this.axisMode = axisMode;
			}

			private void Start()
			{
				this.UpdateAsObservable().Subscribe(delegate
				{
					Quaternion target = follow.rotation;
					switch (axisMode)
					{
					case AxisMode.OnlyY:
						target = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
						break;
					case AxisMode.OnlyXY:
						target = Quaternion.Euler(target.eulerAngles.x, target.eulerAngles.y, 0f);
						break;
					}
					base.transform.rotation = SmoothDampQuaternion(base.transform.rotation, target, ref velocity, SmoothTime);
				}).AddTo(this);
			}

			public static Quaternion SmoothDampQuaternion(Quaternion current, Quaternion target, ref Vector3 currentVelocity, float smoothTime)
			{
				return Quaternion.Slerp(current, target, Time.deltaTime * smoothTime);
			}
		}

		public class CharaFitInfo
		{
			public List<Transform> trList = new List<Transform>();

			public float zoomRatio = 1f;

			public void SetFitTransform(float zoomRatio, params Transform[] trList)
			{
				this.zoomRatio = zoomRatio;
				SetFitTransform(trList);
			}

			public void SetFitTransform(params Transform[] trList)
			{
				this.trList.Clear();
				this.trList.AddRange(trList);
			}

			public Vector3 GetCenter()
			{
				if (trList.Count == 0)
				{
					return Vector3.zero;
				}
				Vector3 zero = Vector3.zero;
				foreach (Transform tr in trList)
				{
					zero += tr.position;
				}
				return zero / trList.Count;
			}

			public float GetMaxHeight()
			{
				if (trList.Count == 0)
				{
					return 0f;
				}
				return trList.OrderByDescending((Transform s) => s.position.y).FirstOrDefault().position.y;
			}

			public float GetMinHeight()
			{
				if (trList.Count == 0)
				{
					return 0f;
				}
				return trList.OrderBy((Transform s) => s.position.y).FirstOrDefault().position.y;
			}
		}

		public class InitialBodyParam
		{
			public float BustSize { get; private set; }

			public Color NipColor { get; private set; }

			public float NipGlossPower { get; private set; }

			public Color UnderhairColor { get; private set; }

			public int DetailID { get; private set; }

			public float detailPower { get; private set; }

			public float skinGlossPower { get; private set; }

			public int typeBone { get; private set; }

			public Color skinMainColor { get; private set; }

			public Color skinSubColor { get; private set; }

			public MaterialParam MaterialParam { get; private set; }

			public float[] ShapeValueBody { get; private set; }

			public float BustSoftness { get; private set; }

			public float BustWeight { get; private set; }

			public float AreolaSize { get; private set; }

			public Color SunburnColor { get; private set; }

			public Color CheekColor { get; private set; }

			public InitialBodyParam(ChaControl chaCtrl)
			{
				ChaFileBody body = chaCtrl.chaFile.custom.body;
				BustSize = chaCtrl.GetShapeBodyValue(4);
				ShapeValueBody = body.shapeValueBody.Clone() as float[];
				NipColor = body.nipColor;
				NipGlossPower = body.nipGlossPower;
				UnderhairColor = body.underhairColor;
				DetailID = body.detailId;
				detailPower = body.detailPower;
				skinGlossPower = body.skinGlossPower;
				typeBone = body.typeBone;
				skinMainColor = body.skinMainColor;
				skinSubColor = body.skinSubColor;
				SunburnColor = body.sunburnColor;
				CheekColor = chaCtrl.chaFile.custom.face.baseMakeup.cheekColor;
				MaterialParam = new MaterialParam(chaCtrl);
				BustSoftness = body.bustSoftness;
				BustWeight = body.bustWeight;
				AreolaSize = body.areolaSize;
			}
		}

		public class MaterialParam
		{
			public class NuruTeka
			{
				public enum PropertyName
				{
					SpecularColor,
					notusetexspecular,
					ShadowExtend,
					SpecularPower
				}

				private Renderer renderer;

				private Material material;

				public Color SpecularColor { get; private set; }

				public float Notusetexspecular { get; private set; }

				public float ShadowExtend { get; private set; }

				public float SpecularPower { get; private set; }

				public bool Valid { get; private set; }

				public NuruTeka(Renderer renderer)
				{
					this.renderer = renderer;
					material = renderer.sharedMaterials[0];
					foreach (PropertyName item in Utl.EnumToList<PropertyName>())
					{
						string name = $"_{item}";
						if (!material.HasProperty(name))
						{
							return;
						}
						switch (item)
						{
						case PropertyName.SpecularColor:
							SpecularColor = material.GetColor(name);
							break;
						case PropertyName.notusetexspecular:
							Notusetexspecular = material.GetFloat(name);
							break;
						case PropertyName.ShadowExtend:
							ShadowExtend = material.GetFloat(name);
							break;
						case PropertyName.SpecularPower:
							SpecularPower = material.GetFloat(name);
							break;
						}
					}
					Valid = true;
				}

				public void SetSpecularColorRed(float red)
				{
					string text = $"_{PropertyName.SpecularColor}";
					Color color = material.GetColor(text);
					renderer.SetColorPropertyBlock(text, new Color(red, color.g, color.b, color.a));
				}

				public void SetSpecularColorGreen(float green)
				{
					string text = $"_{PropertyName.SpecularColor}";
					Color color = material.GetColor(text);
					renderer.SetColorPropertyBlock(text, new Color(color.r, green, color.b, color.a));
				}

				public void SetSpecularColorBlue(float blue)
				{
					string text = $"_{PropertyName.SpecularColor}";
					Color color = material.GetColor(text);
					renderer.SetColorPropertyBlock(text, new Color(color.r, color.g, blue, color.a));
				}

				public void SetSpecularColorAlpha(float alpha)
				{
					string text = $"_{PropertyName.SpecularColor}";
					Color color = material.GetColor(text);
					renderer.SetColorPropertyBlock(text, new Color(color.r, color.g, color.b, alpha));
				}

				public void SetSpecularColor(Color color)
				{
					SpecularColor = color;
					renderer.SetColorPropertyBlock($"_{PropertyName.SpecularColor}", color);
				}

				public static void SetSpecularColor(Material material, Color color)
				{
					material.SetColor($"_{PropertyName.SpecularColor}", color);
				}

				public void SetNotusetexspecular(float value)
				{
					Notusetexspecular = value;
					renderer.SetFloatPropertyBlock($"_{PropertyName.notusetexspecular}", value);
				}

				public static void SetNotusetexspecular(Material material, float value)
				{
					material.SetFloat($"_{PropertyName.notusetexspecular}", value);
				}

				public void SetShadowExtend(float value)
				{
					ShadowExtend = value;
					renderer.SetFloatPropertyBlock($"_{PropertyName.ShadowExtend}", value);
				}

				public void SetSpecularPower(float value)
				{
					SpecularPower = value;
					renderer.SetFloatPropertyBlock($"_{PropertyName.SpecularPower}", value);
				}
			}

			public enum ObjType
			{
				FACE,
				BODY
			}

			private (ObjType objType, string objName, NuruTeka[] nuruTekas, bool valid)[] objMPs;

			public MaterialParam(ChaControl chaCtrl)
			{
				objMPs = new(ObjType, string, NuruTeka[], bool)[2]
				{
					(ObjType.FACE, "cf_O_face", new NuruTeka[0], false),
					(ObjType.BODY, "o_body_a", new NuruTeka[0], false)
				};
				Array.ForEach((from r in chaCtrl.gameObject.GetComponentsInChildren<Renderer>()
					where objMPs.Select(((ObjType objType, string objName, NuruTeka[] nuruTekas, bool valid) mp) => mp.objName).Contains(r.name)
					where r.sharedMaterials != null && r.sharedMaterials.Length != 0 && null != r.sharedMaterials[0]
					select r).ToArray(), delegate(Renderer rd)
				{
					int num = Array.FindIndex(objMPs, ((ObjType objType, string objName, NuruTeka[] nuruTekas, bool valid) mp) => mp.objName == rd.name);
					if (-1 < num)
					{
						objMPs[num].nuruTekas = objMPs[num].nuruTekas.Concat(new NuruTeka[1]
						{
							new NuruTeka(rd)
						}).ToArray();
						objMPs[num].valid = !objMPs[num].nuruTekas.Any((NuruTeka n) => !n.Valid);
					}
				});
			}

			public NuruTeka[] NuruTekas(ObjType objType)
			{
				int num = Array.FindIndex(objMPs, ((ObjType objType, string objName, NuruTeka[] nuruTekas, bool valid) mp) => mp.objType == objType);
				if (0 > num || !objMPs[num].valid)
				{
					return null;
				}
				return objMPs[num].nuruTekas;
			}

			public string ObjName(ObjType objType)
			{
				int num = Array.FindIndex(objMPs, ((ObjType objType, string objName, NuruTeka[] nuruTekas, bool valid) mp) => mp.objType == objType);
				if (0 > num || !objMPs[num].valid)
				{
					return string.Empty;
				}
				return objMPs[num].objName;
			}
		}

		public enum DisplayRange
		{
			WHOLE,
			UPPER1,
			UPPER2,
			MIDDLE,
			LOWER1,
			LOWER2,
			FACE,
			BUST1,
			BUST2,
			KOKAN
		}

		private Transform[] transformArray;

		public PlayerInfo playerInfo;

		public string charaFileName;

		public string charaName;

		public UTSManager materialManager;

		private List<Transform> selectHistory = new List<Transform>();

		public CharaFitInfo charaFitInfo = new CharaFitInfo();

		public Transform root { get; private set; }

		public Transform head { get; private set; }

		public Transform headTop { get; private set; }

		public Transform hairPin_L { get; private set; }

		public Transform hairPin_R { get; private set; }

		public Transform hairPony { get; private set; }

		public Transform forehead { get; private set; }

		public Transform face { get; private set; }

		public Transform eyeBridge { get; private set; }

		public Transform ear_L { get; private set; }

		public Transform ear_R { get; private set; }

		public Transform nose { get; private set; }

		public Transform chin { get; private set; }

		public Transform neck { get; private set; }

		public Transform shoulder_L { get; private set; }

		public Transform shoulder_R { get; private set; }

		public Transform bust_L { get; private set; }

		public Transform bust_R { get; private set; }

		public Transform nip_L { get; private set; }

		public Transform nip_R { get; private set; }

		public Transform chest { get; private set; }

		public Transform spine2 { get; private set; }

		public Transform spine1 { get; private set; }

		public Transform waist { get; private set; }

		public Transform kosi { get; private set; }

		public Transform hips { get; private set; }

		public Transform hip_L { get; private set; }

		public Transform hip_R { get; private set; }

		public Transform siri_L { get; private set; }

		public Transform siri_R { get; private set; }

		public Transform kokan { get; private set; }

		public Transform pee { get; private set; }

		public Transform ana { get; private set; }

		public Transform hand_L { get; private set; }

		public Transform elbo_R { get; private set; }

		public Transform elbo_L { get; private set; }

		public Transform hand_R { get; private set; }

		public Transform leg_up_L { get; private set; }

		public Transform leg_up_R { get; private set; }

		public Transform leg_L { get; private set; }

		public Transform leg_R { get; private set; }

		public Transform thigh_L { get; private set; }

		public Transform thigh_R { get; private set; }

		public Transform thigh02_L { get; private set; }

		public Transform thigh02_R { get; private set; }

		public Transform knee_L { get; private set; }

		public Transform knee_R { get; private set; }

		public Transform foot_L { get; private set; }

		public Transform foot_R { get; private set; }

		public Transform waist_fix { get; private set; }

		public Transform face_follow { get; private set; }

		public Transform chest_follow { get; private set; }

		public Transform spine_follow { get; private set; }

		public Transform kokan_follow { get; private set; }

		public Transform pee_follow { get; private set; }

		public Transform face_followY { get; private set; }

		public Transform wf_followY { get; private set; }

		public Transform chest_followY { get; private set; }

		public Transform face_followXY { get; private set; }

		public Transform chest_followXY { get; private set; }

		public Transform povEye_follow { get; private set; }

		public Transform povDan_follow { get; private set; }

		public Transform root_90 { get; private set; }

		public ChaControl chaCtrl { get; private set; }

		public InitialBodyParam initialBodyParam { get; private set; }

		public int index { get; private set; }

		public Def.Layer layer { get; private set; }

		public Def.Layer partnerLayer { get; private set; }

		public string Name => charaName + "(" + charaFileName + ")";

		public IEnumerable<Transform> Transforms => transformArray.Where((Transform t) => null != t);

		public PlayPosition PlayPosition
		{
			get
			{
				if (null == spine1)
				{
					return PlayPosition.Unknown;
				}
				if (0.77f < spine1.forward.y)
				{
					return PlayPosition.Missionary;
				}
				return PlayPosition.Unknown;
			}
		}

		public bool Missionary => PlayPosition.Missionary == PlayPosition;

		public Transform[] FollowsAndFixes
		{
			get
			{
				Transform[] array = new Transform[8] { face_follow, chest_follow, spine_follow, kokan_follow, pee_follow, waist_fix, povEye_follow, povDan_follow };
				if (ConfigManager.Config.privateUse)
				{
					array = array.Concat(new Transform[1] { wf_followY }).ToArray();
				}
				return array.Where((Transform t) => null != t).ToArray();
			}
		}

		public float Height => GetMaxHeight() - GetMinHeight();

		public Vector3 center { get; private set; } = Vector3.zero;

		public float distanceNormal { get; private set; }

		public float distanceLandscape { get; private set; }

		public float distanceDiagonal { get; private set; }

		public float distancePortrait { get; private set; }

		public GirlInfo()
		{
			index = 0;
			transformArray = new Transform[0];
			charaFileName = string.Empty;
			charaName = string.Empty;
			layer = Def.Layer.Chara;
			playerInfo = null;
		}

		public GirlInfo(GameObject girlObj, int index = 0)
			: this(girlObj.GetComponent<ChaControl>(), "", "", index)
		{
		}

		public GirlInfo(Heroine heroine, int index = 0)
			: this(heroine.chaCtrl, heroine.charFile.charaFileName, heroine.Name, index)
		{
		}

		public GirlInfo(ChaControl chaCtrl, string charaFileName = "", string charaName = "", int index = 0)
			: this()
		{
			this.index = index;
			this.chaCtrl = chaCtrl;
			this.charaFileName = charaFileName;
			this.charaName = charaName.Trim();
			if (string.IsNullOrWhiteSpace(this.charaName))
			{
				this.charaName = $"Female{this.index:00}";
			}
			layer = ((index == 0) ? Def.Layer.Chara : Def.Layer.FEMALE02);
			partnerLayer = ((Def.Layer.Chara == layer) ? Def.Layer.FEMALE02 : Def.Layer.Chara);
			FillGirlBones(chaCtrl.gameObject);
			initialBodyParam = new InitialBodyParam(chaCtrl);
			LoadInitialBodyParam();
			materialManager = new UTSManager(chaCtrl);
		}

		public void LoadInitialBodyParam()
		{
			initialBodyParam = new InitialBodyParam(chaCtrl);
		}

		public Transform RandomSelect(params Transform[] transList)
		{
			Transform transform;
			do
			{
				transform = transList[UnityEngine.Random.Range(0, transList.Length)];
			}
			while (selectHistory.Contains(transform));
			if (3 < transList.Length)
			{
				selectHistory.Add(transform);
				int num = 2;
				if (num < selectHistory.Count)
				{
					selectHistory.RemoveRange(0, selectHistory.Count - num);
				}
			}
			return transform;
		}

		public float RandomAngle(params Transform[] transList)
		{
			return TargetAngle(RandomSelect(transList));
		}

		public float TargetAngle(Transform target)
		{
			return Utl.CollectAngle((target.eulerAngles - root.eulerAngles).y);
		}

		public float PositionAngle(Vector3 from, Vector3 to)
		{
			return PositionAngle(from, to, spine2.position);
		}

		public static float PositionAngle(Vector3 from, Vector3 to, Vector3 center)
		{
			Vector3 vector = from - center;
			Vector3 vector2 = to - center;
			return Quaternion.FromToRotation(new Vector3(vector.x, 0f, vector.z), new Vector3(vector2.x, 0f, vector2.z)).eulerAngles.y;
		}

		public float FaceAngle()
		{
			return RandomAngle(nose);
		}

		public float ChestAngle()
		{
			return RandomAngle(chest);
		}

		public float KokanAngle()
		{
			return RandomAngle(kokan);
		}

		public bool WaistDirectionUp()
		{
			Vector3 vector = waist.eulerAngles - root.eulerAngles;
			float num = 180f;
			float num2 = 180f;
			float num3 = 10f;
			if (Utl.CheckRange(Utl.CollectAngle(vector.y), num - num3, num + num3))
			{
				return Utl.CheckRange(Utl.CollectAngle(vector.z), num2 - num3, num2 + num3);
			}
			return false;
		}

		public bool ContainsPlayerInfo(Transform transform)
		{
			if (playerInfo != null)
			{
				return playerInfo.Contains(transform);
			}
			return false;
		}

		public bool Pov(Transform transform)
		{
			if (null == transform || null == povEye_follow || null == povDan_follow)
			{
				return false;
			}
			if (!(povEye_follow == transform))
			{
				return povDan_follow == transform;
			}
			return true;
		}

		public bool Upright()
		{
			Vector3 position = waist.position;
			Vector3 position2 = spine1.position;
			float magnitude = (new Vector3(position.x, 0f, position.z) - new Vector3(position2.x, 0f, position2.z)).magnitude;
			float num = Mathf.Abs(position.y - position2.y);
			return magnitude < num;
		}

		public void FillGirlBones(GameObject girlObj)
		{
			root = girlObj.transform;
			transformArray = (from t in transformArray.Concat(new Transform[1] { root })
				where null != t
				select t).ToArray();
			Transform[] componentsInChildren = girlObj.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				switch (transform.name)
				{
				case "a_n_headtop":
					headTop = transform;
					break;
				case "a_n_hair_pin":
					if ("cf_J_FaceUp_ty" != transform.parent.name)
					{
						continue;
					}
					hairPin_L = transform;
					break;
				case "a_n_hair_pin_R":
					hairPin_R = transform;
					break;
				case "a_n_hair_pony":
					hairPony = transform;
					break;
				case "cf_hit_head":
					head = transform;
					break;
				case "a_n_head":
					forehead = transform;
					break;
				case "cf_J_FaceUp_ty":
					face = transform;
					break;
				case "cf_J_Eye_tz":
					eyeBridge = transform;
					break;
				case "cf_J_EarUp_L":
					ear_L = transform;
					break;
				case "cf_J_EarUp_R":
					ear_R = transform;
					break;
				case "cf_J_NoseBridge_rx":
					nose = transform;
					break;
				case "cf_J_ChinLow":
					chin = transform;
					break;
				case "cf_j_neck":
					neck = transform;
					break;
				case "cf_d_shoulder02_L":
					shoulder_L = transform;
					break;
				case "cf_d_shoulder02_R":
					shoulder_R = transform;
					break;
				case "cf_d_bust01_L":
					bust_L = transform;
					break;
				case "cf_d_bust01_R":
					bust_R = transform;
					break;
				case "cf_d_bnip01_L":
					nip_L = transform;
					break;
				case "cf_d_bnip01_R":
					nip_R = transform;
					break;
				case "cf_d_bust00":
					chest = transform;
					break;
				case "cf_j_spine02":
					spine2 = transform;
					break;
				case "cf_j_spine01":
					spine1 = transform;
					break;
				case "k_f_kosi02_02":
					kosi = transform;
					break;
				case "a_n_waist":
					waist = transform;
					break;
				case "cf_j_sk_04_02":
					hips = transform;
					break;
				case "cf_d_sirihit_L":
					hip_L = transform;
					break;
				case "cf_d_sirihit_R":
					hip_R = transform;
					break;
				case "cf_j_siri_L":
					siri_L = transform;
					break;
				case "cf_j_siri_R":
					siri_R = transform;
					break;
				case "cf_j_kokan":
					kokan = transform;
					break;
				case "cf_n_pee":
					pee = transform;
					break;
				case "cf_j_ana":
					ana = transform;
					break;
				case "cf_s_elbo_L":
					elbo_L = transform;
					break;
				case "cf_s_elbo_R":
					elbo_R = transform;
					break;
				case "cf_j_hand_L":
					hand_L = transform;
					break;
				case "cf_j_hand_R":
					hand_R = transform;
					break;
				case "cf_hit_thigh01_L":
					leg_up_L = transform;
					break;
				case "cf_hit_thigh01_R":
					leg_up_R = transform;
					break;
				case "cf_pv_leg_L":
					leg_L = transform;
					break;
				case "cf_pv_leg_R":
					leg_R = transform;
					break;
				case "cf_j_thigh00_L":
					thigh_L = transform;
					break;
				case "cf_j_thigh00_R":
					thigh_R = transform;
					break;
				case "cf_d_thigh02_L":
					thigh02_L = transform;
					break;
				case "cf_d_thigh02_R":
					thigh02_R = transform;
					break;
				case "cf_d_kneeF_L":
					knee_L = transform;
					break;
				case "cf_d_kneeF_R":
					knee_R = transform;
					break;
				case "cf_pv_foot_L":
					foot_L = transform;
					break;
				case "cf_pv_foot_R":
					foot_R = transform;
					break;
				default:
					continue;
				}
				transformArray = (from t in transformArray.Concat(new Transform[1] { transform })
					where null != t
					select t).ToArray();
			}
			SortTransformArray();
		}

		public void SortTransformArray()
		{
			Transform[] transforms = new Transform[22]
			{
				face_follow, chest_follow, spine_follow, kokan_follow, pee_follow, waist_fix, face_followY, chest_followY, face_followXY, chest_followXY,
				wf_followY, eyeBridge, chest, bust_L, bust_R, nip_L, nip_R, spine2, kokan, pee,
				siri_L, siri_R
			}.Where((Transform t) => null != t).ToArray();
			Array.Sort(transformArray, delegate(Transform a, Transform b)
			{
				int num = Array.IndexOf(transforms, a);
				num = ((0 <= num) ? num : 999);
				int num2 = Array.IndexOf(transforms, b);
				num2 = ((0 <= num2) ? num2 : 999);
				int num3 = num.CompareTo(num2);
				return (num3 != 0) ? num3 : b.position.y.CompareTo(a.position.y);
			});
		}

		public string TransformName(Transform transform)
		{
			if (null == transform)
			{
				return "null";
			}
			PropertyInfo[] properties = GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				if ("UnityEngine.Transform" == propertyInfo.PropertyType.ToString() && propertyInfo.GetValue(this, null) == transform)
				{
					return propertyInfo.Name;
				}
			}
			return transform.name;
		}

		public void AddFollows()
		{
			if (root.gameObject.GetComponentsInChildren<SmoothFollowPosition>().Length != 0)
			{
				return;
			}
			(string, Transform)[] array = new(string, Transform)[5]
			{
				("waist_fix", waist),
				("face_follow", eyeBridge),
				("chest_follow", chest),
				("spine_follow", spine1),
				("kokan_follow", kokan)
			};
			if (playerInfo != null)
			{
				array = array.Concat(new(string, Transform)[3]
				{
					("povEye_follow", playerInfo.chaCtrl.objHeadBone.transform),
					("povDan_follow", playerInfo.dankon),
					("wf_followY", eyeBridge)
				}).ToArray();
			}
			Array.ForEach(array, delegate((string name, Transform target) f)
			{
				bool flag = f.name.Contains("_follow");
				Transform transform = Utl.NewGameObject(f.name, root).transform;
				transform.position = f.target.position;
				transform.rotation = (flag ? f.target.rotation : root.rotation);
				if ("povEye_follow" == f.name)
				{
					transform.gameObject.AddComponent<SmoothFollowPosition>().Initialize(playerInfo.chaCtrl.eyeLookCtrl.eyeLookScript.eyeObjs);
				}
				else if ("wf_followY" == f.name)
				{
					transform.gameObject.AddComponent<SmoothFollowPosition>().Initialize(waist);
				}
				else
				{
					transform.gameObject.AddComponent<SmoothFollowPosition>().Initialize(f.target);
				}
				if (flag)
				{
					transform.gameObject.AddComponent<SmoothFollowRotation>().Initialize(f.target, f.name.EndsWith("_followY") ? SmoothFollowRotation.AxisMode.OnlyY : (f.name.EndsWith("_followXY") ? SmoothFollowRotation.AxisMode.OnlyXY : SmoothFollowRotation.AxisMode.None));
				}
				Array.Find(GetType().GetProperties(), (PropertyInfo p) => f.name == p.Name).SetValue(this, transform);
				transformArray = (from t in transformArray.Concat(new Transform[1] { transform })
					where null != t
					select t).ToArray();
				if (playerInfo != null && playerInfo.Contains(f.target))
				{
					playerInfo.AddTransformArray(transform);
				}
			});
			SortTransformArray();
			root_90 = Utl.NewGameObject("root_90", root).transform;
			root_90.transform.position = root.transform.position;
			root_90.transform.rotation = root.transform.rotation;
			root_90.transform.RotateAround(root_90.transform.position, Vector3.right, -90f);
		}

		public void DestroyFollows()
		{
			if (null != root)
			{
				Array.ForEach(root.gameObject.GetComponentsInChildren<SmoothFollowPosition>(), delegate(SmoothFollowPosition c)
				{
					UnityEngine.Object.Destroy(c.gameObject);
				});
				UnityEngine.Object.Destroy(root_90.gameObject);
			}
		}

		public float GetMaxHeight()
		{
			return (from t in transformArray
				where null != t && t != root
				orderby t.position.y descending
				select t).FirstOrDefault().position.y;
		}

		public float GetMinHeight()
		{
			return (from t in transformArray
				where null != t && t != root
				orderby t.position.y
				select t).FirstOrDefault().position.y;
		}

		public float GetCameraDistanceFitAll(Camera camera, float fov)
		{
			return GetCameraDistanceFitAll(camera, charaFitInfo.zoomRatio, fov, charaFitInfo.trList.ToArray());
		}

		public float GetCameraDistanceFitAll(Camera camera)
		{
			return GetCameraDistanceFitAll(camera, charaFitInfo.zoomRatio, camera.fieldOfView, charaFitInfo.trList.ToArray());
		}

		public float GetCameraDistanceFitAll(Camera camera, float magnification, float fov, params Transform[] transList)
		{
			RefreshCenter();
			return CalcDistance(camera, magnification, fov, transList);
		}

		public float CalcDistance(Camera camera, float fov)
		{
			return CalcDistance(camera, charaFitInfo.zoomRatio, fov, charaFitInfo.trList.ToArray());
		}

		public float CalcDistance(Camera camera)
		{
			return CalcDistance(camera, charaFitInfo.zoomRatio, camera.fieldOfView, charaFitInfo.trList.ToArray());
		}

		public float CalcDistance(Camera camera, float magnification, float fov, params Transform[] transList)
		{
			float num = 0f;
			foreach (Transform transform in transList)
			{
				if (null != transform)
				{
					num = Mathf.Max(num, (transform.position - center).magnitude);
				}
			}
			distanceNormal = num / Mathf.Sin(fov * 0.5f * ((float)Math.PI / 180f));
			if (0f < magnification)
			{
				distanceNormal *= magnification;
			}
			distanceLandscape = distanceNormal / camera.aspect;
			distancePortrait = distanceNormal;
			float num2 = Mathf.Sqrt(Mathf.Pow(camera.pixelWidth, 2f) + Mathf.Pow(camera.pixelHeight, 2f)) / (float)camera.pixelHeight;
			distanceDiagonal = distanceNormal / num2;
			return distanceNormal;
		}

		public static float FitByMove(Camera camera, float fov, Vector3 targetPos, IList<Vector3> points)
		{
			List<Vector3> list = new List<Vector3>();
			Matrix4x4 worldToLocalMatrix = camera.transform.worldToLocalMatrix;
			for (int i = 0; i < points.Count; i++)
			{
				list.Add(worldToLocalMatrix.MultiplyPoint3x4(points[i]));
			}
			float num = Mathf.Tan(fov * 0.5f * ((float)Math.PI / 180f));
			float num2 = 0f - num;
			float num3 = num * camera.aspect;
			float num4 = 0f - num3;
			float num5 = float.MaxValue;
			float num6 = float.MinValue;
			float num7 = float.MaxValue;
			float num8 = float.MinValue;
			for (int j = 0; j < list.Count; j++)
			{
				Vector3 vector = list[j];
				float b = vector.y - num2 * vector.z;
				float b2 = vector.y - num * vector.z;
				float b3 = vector.x - num4 * vector.z;
				float b4 = vector.x - num3 * vector.z;
				num5 = Mathf.Min(num5, b);
				num6 = Mathf.Max(num6, b2);
				num7 = Mathf.Min(num7, b3);
				num8 = Mathf.Max(num8, b4);
			}
			float num9 = (num6 - num5) / (num2 - num);
			float y = num5 + num2 * num9;
			float num10 = (num8 - num7) / (num4 - num3);
			float x = num7 + num4 * num10;
			Vector3 point = new Vector3(x, y, Mathf.Min(num9, num10));
			Vector3 vector2 = camera.transform.localToWorldMatrix.MultiplyPoint3x4(point);
			return (targetPos - vector2).magnitude;
		}

		public static float FitByMove2(Camera camera, float fov, Vector3 targetPos, IList<Vector3> points)
		{
			List<Vector3> list = new List<Vector3>(points);
			float num = Mathf.Tan(fov * 0.5f * ((float)Math.PI / 180f));
			float num2 = 0f - num;
			float num3 = num * camera.aspect;
			float num4 = 0f - num3;
			float num5 = float.MaxValue;
			float num6 = float.MinValue;
			float num7 = float.MaxValue;
			float num8 = float.MinValue;
			for (int i = 0; i < list.Count; i++)
			{
				Vector3 vector = list[i];
				float b = vector.y - num2 * vector.z;
				float b2 = vector.y - num * vector.z;
				float b3 = vector.x - num4 * vector.z;
				float b4 = vector.x - num3 * vector.z;
				num5 = Mathf.Min(num5, b);
				num6 = Mathf.Max(num6, b2);
				num7 = Mathf.Min(num7, b3);
				num8 = Mathf.Max(num8, b4);
			}
			float num9 = (num6 - num5) / (num2 - num);
			float y = num5 + num2 * num9;
			float num10 = (num8 - num7) / (num4 - num3);
			float x = num7 + num4 * num10;
			Vector3 vector2 = new Vector3(x, y, Mathf.Min(num9, num10));
			return (targetPos - vector2).magnitude;
		}

		public void RefreshCenter()
		{
			center = GetFitCenter();
		}

		public void SetCenter(Vector3 center)
		{
			this.center = center;
		}

		public void SetFitTransform(float zoomRatio, params Transform[] trList)
		{
			charaFitInfo.SetFitTransform(zoomRatio, trList);
			center = GetFitCenter();
		}

		public void SetFitTransform(params Transform[] trList)
		{
			charaFitInfo.SetFitTransform(trList);
			center = GetFitCenter();
		}

		public Vector3 GetFitCenter()
		{
			return charaFitInfo.GetCenter();
		}

		public float GetFitMaxHeight()
		{
			return charaFitInfo.GetMaxHeight();
		}

		public float GetFitMinHeight()
		{
			return charaFitInfo.GetMinHeight();
		}

		public void SetDisplayRange(DisplayRange displayRange)
		{
			SetFitTransform(1f, DisplayRangeTransformList(displayRange));
		}

		public Transform[] DisplayRangeTransformList(DisplayRange displayRange)
		{
			switch (displayRange)
			{
			case DisplayRange.UPPER1:
				return new Transform[17]
				{
					hairPin_R, hairPin_L, head, eyeBridge, nose, neck, shoulder_R, shoulder_L, nip_L, nip_R,
					chest, spine1, kokan, leg_up_R, leg_up_L, thigh02_R, thigh02_L
				};
			case DisplayRange.UPPER2:
				return new Transform[13]
				{
					head, eyeBridge, nose, neck, shoulder_R, shoulder_L, nip_L, nip_R, chest, spine1,
					kokan, leg_up_R, leg_up_L
				};
			case DisplayRange.MIDDLE:
				return new Transform[11]
				{
					nip_R, nip_L, bust_R, bust_L, chest, spine1, kokan, pee, ana, leg_up_R,
					leg_up_L
				};
			case DisplayRange.LOWER1:
				return new Transform[12]
				{
					waist, kokan, siri_R, siri_L, pee, ana, leg_up_R, leg_up_L, thigh02_L, thigh02_R,
					knee_R, knee_L
				};
			case DisplayRange.LOWER2:
				return new Transform[10] { waist, kokan, siri_R, siri_L, pee, ana, leg_up_R, leg_up_L, thigh02_L, thigh02_R };
			case DisplayRange.FACE:
				return new Transform[11]
				{
					headTop, forehead, eyeBridge, ear_R, ear_L, nose, face, chin, neck, shoulder_R,
					shoulder_L
				};
			case DisplayRange.BUST1:
				return new Transform[13]
				{
					head, forehead, eyeBridge, face, neck, shoulder_R, shoulder_L, nip_R, nip_L, bust_R,
					bust_L, chest, spine2
				};
			case DisplayRange.BUST2:
				return new Transform[7] { shoulder_R, shoulder_L, nip_R, nip_L, bust_R, bust_L, spine2 };
			case DisplayRange.KOKAN:
				return new Transform[10] { waist, siri_L, siri_R, hip_L, hip_R, kokan, ana, pee, leg_up_L, leg_up_R };
			default:
				return new Transform[22]
				{
					headTop, forehead, eyeBridge, nip_R, nip_L, shoulder_L, shoulder_R, elbo_L, elbo_R, hand_R,
					hand_L, hip_L, hip_R, kokan, pee, ana, leg_up_R, leg_up_L, knee_R, knee_L,
					foot_R, foot_L
				};
			}
		}

		public static bool ChangeMaterialParameter(Heroine heroine)
		{
			if (heroine == null)
			{
				return false;
			}
			return ChangeMaterialParameter(heroine.chaCtrl);
		}

		public static bool ChangeMaterialParameter(ChaControl chaCtrl, float notusetexspecular = 0.75f, float shadowExtend = 0.66f, float specularPower = 0.17f)
		{
			if (null == chaCtrl)
			{
				return false;
			}
			if (3 != chaCtrl.GetNowClothesType())
			{
				return false;
			}
			string[] names = new string[2] { "o_body_a", "cf_O_face" };
			Color color = new Color(0.8823529f, 0.8823529f, 0.8823529f, 1f);
			Array.ForEach((from r in chaCtrl.gameObject.GetComponentsInChildren<Renderer>()
				where names.Contains(r.name)
				where r.sharedMaterials != null && r.sharedMaterials.Length != 0 && null != r.sharedMaterials[0]
				select r).ToArray(), delegate(Renderer rd)
			{
				rd.SetColorPropertyBlock("SpecularColor", color);
				rd.SetFloatPropertyBlock("notusetexspecular", notusetexspecular);
				rd.SetFloatPropertyBlock("ShadowExtend", shadowExtend);
				rd.SetFloatPropertyBlock("SpecularPower", (3f < specularPower && names[1] == rd.name) ? (specularPower / 2f) : specularPower);
			});
			return true;
		}
	}
}
