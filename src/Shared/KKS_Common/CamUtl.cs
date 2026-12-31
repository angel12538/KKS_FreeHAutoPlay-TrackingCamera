using System;
using System.Linq;
using System.Threading;
using Cinemachine;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace KKS_Common
{
	public static class CamUtl
	{
		public class MainCamTool
		{
			private CameraControl_Ver2 camCtrl;

			private CameraSettings cameraSettings;

			private CameraSettings pushCameraSettings;

			private Rect rect;

			public MainCamTool()
			{
				rect = Camera.main.rect;
				camCtrl = Camera.main.GetComponent<CameraControl_Ver2>();
				if (null != camCtrl)
				{
					cameraSettings = new CameraSettings(camCtrl);
				}
			}

			public void Push(Vector3 position)
			{
				Utl.SetMainCameraPosition(position);
				pushCameraSettings = new CameraSettings(camCtrl);
			}

			public void Pull()
			{
				pushCameraSettings?.Restore();
			}

			public void Reset()
			{
				if (cameraSettings != null)
				{
					Camera.main.rect = rect;
					cameraSettings.Restore();
				}
			}

			public void SetCameraPosition(Vector3 position)
			{
				SetCameraPositionAndRotation(position, camCtrl.transform.rotation);
			}

			public void SetCameraRotation(Quaternion rotation)
			{
				SetCameraPositionAndRotation(camCtrl.transform.position, rotation);
			}

			public void SetCameraPositionAndRotation(Vector3 position, Quaternion rotation)
			{
				if ((bool)camCtrl)
				{
					camCtrl.SetCamera(position, rotation.eulerAngles, rotation, camCtrl.CameraDir);
				}
			}
		}

		public class CameraSettings
		{
			private CameraControl_Ver2 camCtrl;

			private Vector3 pos;

			private Vector3 angle;

			private Quaternion rot;

			private Vector3 dir;

			private float fov;

			private bool light;

			public CameraSettings(CameraControl_Ver2 camCtrl)
			{
				Store(camCtrl);
			}

			public void Store(CameraControl_Ver2 camCtrl)
			{
				if ((bool)camCtrl)
				{
					this.camCtrl = camCtrl;
					pos = camCtrl.transform.position;
					angle = camCtrl.CameraAngle;
					rot = camCtrl.transform.rotation;
					dir = camCtrl.CameraDir;
					fov = camCtrl.CameraFov;
					Light componentInChildren = this.camCtrl.GetComponentInChildren<Light>(includeInactive: true);
					if ((bool)componentInChildren)
					{
						light = componentInChildren.enabled;
					}
				}
			}

			public void Restore()
			{
				if ((bool)camCtrl)
				{
					camCtrl.SetCamera(pos, angle, rot, dir);
					camCtrl.CameraFov = fov;
					Light componentInChildren = camCtrl.GetComponentInChildren<Light>(includeInactive: true);
					if ((bool)componentInChildren)
					{
						componentInChildren.enabled = light;
					}
				}
			}
		}

		public class VCam : MonoBehaviour
		{
			[Serializable]
			public class Settings
			{
				private VCam virtualCamera;

				private Transform Follow;

				public string followName;

				public Vector3 FollowOffset;

				public GirlInfo.DisplayRange displayRange;

				public Vector2 Bias;

				public CinemachineTransposer.BindingMode bindingMode;

				public float GroupFramingSize;

				public float TrackedObjectOffsetUp;

				public bool includeAutoChange;

				public string Json => JsonUtility.ToJson(this);

				public Settings ShallowCopy => (Settings)MemberwiseClone();

				private Settings()
				{
					virtualCamera = null;
					Follow = null;
					followName = string.Empty;
					FollowOffset = Vector3.zero;
					displayRange = GirlInfo.DisplayRange.UPPER2;
					Bias = Vector2.zero;
					bindingMode = CinemachineTransposer.BindingMode.LockToTargetNoRoll;
					GroupFramingSize = 0.9f;
					TrackedObjectOffsetUp = 0f;
					includeAutoChange = false;
				}

				public Settings(VCam virtualCamera)
					: this()
				{
					this.virtualCamera = virtualCamera;
					Follow = this.virtualCamera.virtualCamera.Follow;
					followName = this.virtualCamera.virtualCamera.Follow.name;
					displayRange = this.virtualCamera.displayRange;
					if (this.virtualCamera.currentSettings != null)
					{
						bindingMode = this.virtualCamera.currentSettings.bindingMode;
						FollowOffset = this.virtualCamera.currentSettings.FollowOffset;
						Bias = this.virtualCamera.currentSettings.Bias;
						GroupFramingSize = this.virtualCamera.GroupFramingSize;
						TrackedObjectOffsetUp = this.virtualCamera.currentSettings.TrackedObjectOffsetUp;
					}
					else
					{
						if (null != this.virtualCamera.orbitalTransposer)
						{
							bindingMode = this.virtualCamera.orbitalTransposer.m_BindingMode;
							FollowOffset = this.virtualCamera.orbitalTransposer.m_FollowOffset;
							Bias.y = this.virtualCamera.orbitalTransposer.m_Heading.m_Bias;
						}
						GroupFramingSize = this.virtualCamera.composer.m_GroupFramingSize;
						Bias.x = this.virtualCamera.rotationBiasX;
					}
					includeAutoChange = this.virtualCamera.includeAutoChange;
				}

				public Settings Load(Settings settings)
				{
					followName = settings.followName;
					bindingMode = settings.bindingMode;
					FollowOffset = settings.FollowOffset;
					Bias = settings.Bias;
					GroupFramingSize = settings.GroupFramingSize;
					TrackedObjectOffsetUp = settings.TrackedObjectOffsetUp;
					displayRange = settings.displayRange;
					includeAutoChange = settings.includeAutoChange;
					return this;
				}

				public void ResetVirtualCamera(GirlInfo girlInfo = null)
				{
					Transform follow = Follow;
					if (girlInfo != null && !string.IsNullOrWhiteSpace(followName))
					{
						Transform[] array = girlInfo.Transforms.ToArray();
						int num = Array.FindIndex(array, (Transform t) => t?.name == followName);
						if (-1 < num)
						{
							follow = array[num];
						}
					}
					virtualCamera.SetFollow(follow);
					if (null != virtualCamera.orbitalTransposer)
					{
						virtualCamera.orbitalTransposer.m_BindingMode = bindingMode;
						virtualCamera.orbitalTransposer.m_FollowOffset = FollowOffset;
						virtualCamera.RotateBiasX(Bias.x);
						virtualCamera.orbitalTransposer.m_Heading.m_Bias = Bias.y;
					}
					if (null != virtualCamera.composer)
					{
						virtualCamera.composer.m_GroupFramingSize = GroupFramingSize;
						virtualCamera.composer.m_TrackedObjectOffset = virtualCamera.composer.FollowTarget.up * TrackedObjectOffsetUp;
					}
					virtualCamera.SetTargets(displayRange);
					virtualCamera.includeAutoChange = includeAutoChange;
				}

				public static Settings CreateFromJSON(string json)
				{
					Settings result = null;
					try
					{
						result = JsonUtility.FromJson<Settings>(json);
					}
					catch (Exception)
					{
					}
					return result;
				}
			}

			public CinemachineVirtualCamera virtualCamera;

			public bool includeAutoChange;

			public CinemachineOrbitalTransposer orbitalTransposer;

			public CinemachineTargetGroup targetGroup;

			public CinemachineGroupComposer composer;

			public CinemachineBasicMultiChannelPerlin noise;

			private GirlInfo girlInfo;

			public Settings currentSettings;

			public float rotationBiasX;

			public float rotationBiasY;

			public float followAxisAngle;

			public ReactiveProperty<Vector2> rpBias;

			private SemaphoreSlim[] semaphoreOnRotateBiasY = new SemaphoreSlim[2]
			{
				new SemaphoreSlim(1, 1),
				new SemaphoreSlim(1, 1)
			};

			private SemaphoreSlim[] semaphoreOnRotateBiasX = new SemaphoreSlim[2]
			{
				new SemaphoreSlim(1, 1),
				new SemaphoreSlim(1, 1)
			};

			public int index { get; private set; }

			public GirlInfo.DisplayRange displayRange { get; private set; } = GirlInfo.DisplayRange.UPPER1;

			public Settings initialSettings { get; private set; }

			public float DampingFactor
			{
				set
				{
					if (null != orbitalTransposer)
					{
						orbitalTransposer.m_XDamping = value;
						orbitalTransposer.m_YDamping = value;
						orbitalTransposer.m_ZDamping = value;
						orbitalTransposer.m_YawDamping = value;
						orbitalTransposer.m_RollDamping = value;
						orbitalTransposer.m_PitchDamping = value;
					}
					if (null != composer)
					{
						composer.m_FrameDamping = value;
						composer.m_VerticalDamping = value;
						composer.m_HorizontalDamping = value;
					}
				}
			}

			public Vector2 Bias
			{
				get
				{
					if (currentSettings == null)
					{
						return Vector2.zero;
					}
					return new Vector2(currentSettings.Bias.x, currentSettings.Bias.y);
				}
				set
				{
					SetBias(value);
				}
			}

			public float GroupFramingSize
			{
				get
				{
					if (currentSettings == null)
					{
						if (!(null != composer))
						{
							return 0.9f;
						}
						return composer.m_GroupFramingSize;
					}
					return currentSettings.GroupFramingSize;
				}
				set
				{
					if (null != composer && (currentSettings.GroupFramingSize != value || composer.m_GroupFramingSize != value))
					{
						currentSettings.GroupFramingSize = value;
						composer.m_GroupFramingSize = currentSettings.GroupFramingSize;
					}
				}
			}

			public Vector3 FollowOffset
			{
				get
				{
					if (currentSettings == null)
					{
						if (!(null != orbitalTransposer))
						{
							return Vector3.zero;
						}
						return orbitalTransposer.m_FollowOffset;
					}
					return currentSettings.FollowOffset;
				}
				set
				{
					if (currentSettings != null && currentSettings.FollowOffset != value)
					{
						currentSettings.FollowOffset = value;
					}
					if (null != orbitalTransposer && orbitalTransposer.m_FollowOffset != value)
					{
						orbitalTransposer.m_FollowOffset = value;
					}
				}
			}

			public CinemachineTransposer.BindingMode BindingMode
			{
				get
				{
					if (currentSettings == null)
					{
						if (!(null != orbitalTransposer))
						{
							return CinemachineTransposer.BindingMode.LockToTargetNoRoll;
						}
						return orbitalTransposer.m_BindingMode;
					}
					return currentSettings.bindingMode;
				}
				set
				{
					if (currentSettings != null && currentSettings.bindingMode != value)
					{
						currentSettings.bindingMode = value;
					}
					if (null != orbitalTransposer && orbitalTransposer.m_BindingMode != value)
					{
						orbitalTransposer.m_BindingMode = value;
					}
				}
			}

			public bool Pov => IsPov(virtualCamera.Follow);

			public VCam()
			{
				index = 0;
				includeAutoChange = true;
				rotationBiasX = 0f;
				rotationBiasY = 0f;
				followAxisAngle = 0f;
				rpBias = new ReactiveProperty<Vector2>(Vector2.zero);
				noise = null;
				initialSettings = null;
				currentSettings = null;
			}

			public VCam Initialize(int index, GirlInfo girlInfo, Transform follow, Vector2 bias, GirlInfo.DisplayRange displayRange, bool includeAutoChange, CinemachineTransposer.BindingMode bindingMode, float dampingFactor, int vcamLayer = 30, float dutch = 0f)
			{
				this.index = index;
				this.girlInfo = girlInfo;
				this.displayRange = displayRange;
				this.includeAutoChange = includeAutoChange;
				virtualCamera = Utl.NewGameObject("vcam_" + (index + 1).ToString("00"), base.transform, worldPositionStays: false).AddComponent<CinemachineVirtualCamera>();
				virtualCamera.gameObject.layer = vcamLayer;
				virtualCamera.Priority = ((index == 0) ? 11 : 10);
				virtualCamera.m_Transitions.m_BlendHint = CinemachineVirtualCameraBase.BlendHint.SphericalPosition;
				if (0f != dutch)
				{
					virtualCamera.m_Lens.Dutch = dutch;
				}
				targetGroup = Utl.NewGameObject(virtualCamera.name + "_targets", base.transform, worldPositionStays: false).AddComponent<CinemachineTargetGroup>();
				targetGroup.m_PositionMode = CinemachineTargetGroup.PositionMode.GroupCenter;
				targetGroup.m_RotationMode = CinemachineTargetGroup.RotationMode.Manual;
				SetTargets(this.displayRange);
				virtualCamera.LookAt = targetGroup.transform;
				composer = virtualCamera.AddCinemachineComponent<CinemachineGroupComposer>();
				composer.m_GroupFramingSize = CalcGroupFramingSize(this.displayRange);
				if (0f != dutch)
				{
					composer.m_GroupFramingSize *= UIUtl.NativeScreenSize.x / UIUtl.NativeScreenSize.y;
				}
				DampingFactor = dampingFactor;
				orbitalTransposer = virtualCamera.AddCinemachineComponent<CinemachineOrbitalTransposer>();
				orbitalTransposer.m_AngularDampingMode = CinemachineTransposer.AngularDampingMode.Quaternion;
				orbitalTransposer.m_Heading.m_Definition = CinemachineOrbitalTransposer.Heading.HeadingDefinition.TargetForward;
				orbitalTransposer.m_XAxis.m_InputAxisName = string.Empty;
				SetFollow(follow);
				Bias = bias;
				noise = virtualCamera.AddCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
				noise.m_NoiseProfile = NoiseProfile_6DShake();
				noise.m_AmplitudeGain = 0f;
				noise.m_FrequencyGain = 0f;
				initialSettings = new Settings(this);
				currentSettings = new Settings(this);
				return this;
			}

			public static float CalcGroupFramingSize(GirlInfo.DisplayRange displayRange)
			{
				switch (displayRange)
				{
				case GirlInfo.DisplayRange.WHOLE:
					return 1f;
				case GirlInfo.DisplayRange.KOKAN:
					return 0.6f;
				default:
					return 0.85f;
				}
			}

			private void OnDestroy()
			{
				if (null != virtualCamera)
				{
					UnityEngine.Object.Destroy(virtualCamera.gameObject);
				}
				if (null != targetGroup)
				{
					UnityEngine.Object.Destroy(targetGroup.gameObject);
				}
			}

			public override string ToString()
			{
				return virtualCamera.name + "(" + virtualCamera.Follow.name + ")";
			}

			private static NoiseSettings NoiseProfile_6DShake()
			{
				NoiseSettings noiseSettings = ScriptableObject.CreateInstance<NoiseSettings>();
				(float, float, bool)[] pnv = new(float, float, bool)[9]
				{
					(3.2f, 0.011f, true),
					(1.9f, 0.059f, true),
					(3.33f, 0.021f, true),
					(7.7f, 0.009f, true),
					(9.1f, 0.04f, false),
					(9.22f, 0.009f, true),
					(51.51f, 0.002f, true),
					(55.54f, 0.05f, true),
					(58.55f, 0.017f, true)
				};
				noiseSettings.PositionNoise = Enumerable.Range(0, 3).Select(delegate(int i)
				{
					NoiseSettings.TransformNoiseParams result = default(NoiseSettings.TransformNoiseParams);
					result.X = default(NoiseSettings.NoiseParams);
					result.X.Frequency = pnv[i * 3].Item1;
					result.X.Amplitude = pnv[i * 3].Item2;
					result.X.Constant = pnv[i * 3].Item3;
					result.Y = default(NoiseSettings.NoiseParams);
					result.X.Frequency = pnv[i * 3 + 1].Item1;
					result.X.Amplitude = pnv[i * 3 + 1].Item2;
					result.X.Constant = pnv[i * 3 + 1].Item3;
					result.Z = default(NoiseSettings.NoiseParams);
					result.X.Frequency = pnv[i * 3 + 2].Item1;
					result.X.Amplitude = pnv[i * 3 + 2].Item2;
					result.X.Constant = pnv[i * 3 + 2].Item3;
					return result;
				}).ToArray();
				(float, float, bool)[] onv = new(float, float, bool)[9]
				{
					(5.83f, 0.09f, true),
					(1.8f, 0.059f, true),
					(2.38f, 0.017f, true),
					(9.17f, 0.14f, true),
					(11.35f, 0.041f, true),
					(10.52f, 0.009f, true),
					(57.17f, 0.15f, true),
					(54.17f, 0.048f, true),
					(63.76f, 0.016f, true)
				};
				noiseSettings.OrientationNoise = Enumerable.Range(0, 3).Select(delegate(int i)
				{
					NoiseSettings.TransformNoiseParams result = default(NoiseSettings.TransformNoiseParams);
					result.X = default(NoiseSettings.NoiseParams);
					result.X.Frequency = onv[i * 3].Item1;
					result.X.Amplitude = onv[i * 3].Item2;
					result.X.Constant = onv[i * 3].Item3;
					result.Y = default(NoiseSettings.NoiseParams);
					result.X.Frequency = onv[i * 3 + 1].Item1;
					result.X.Amplitude = onv[i * 3 + 1].Item2;
					result.X.Constant = onv[i * 3 + 1].Item3;
					result.Z = default(NoiseSettings.NoiseParams);
					result.X.Frequency = onv[i * 3 + 2].Item1;
					result.X.Amplitude = onv[i * 3 + 2].Item2;
					result.X.Constant = onv[i * 3 + 2].Item3;
					return result;
				}).ToArray();
				return noiseSettings;
			}

			public void SetFollow(Transform follow, GirlInfo.DisplayRange range, Vector2 bias, CinemachineTransposer.BindingMode bindingMode = CinemachineTransposer.BindingMode.LockToTargetWithWorldUp, float groupFramingSize = 0.9f, bool includeAutoChange = false)
			{
				SetFollow(follow);
				SetTargets(range);
				SetBias(bias, forceSet: true);
				BindingMode = bindingMode;
				GroupFramingSize = groupFramingSize;
				this.includeAutoChange = includeAutoChange;
			}

			public void SetFollow(Transform follow)
			{
				virtualCamera.Follow = follow;
				BindingMode = InitialBindingMode();
				Vector3 followOffset = new Vector3(0f, 0f, 1.8f);
				if (Pov)
				{
					followOffset.z = ((girlInfo.povDan_follow == follow) ? (-0.5f) : (-0.15f));
				}
				FollowOffset = followOffset;
				Vector3 vector = follow.position - girlInfo.spine2.position;
				Vector3 vector2 = Vector3.Cross(girlInfo.spine2.forward, vector);
				float num = Vector3.Angle(girlInfo.spine2.forward, vector) * (float)((!(vector2.y < 0f)) ? 1 : (-1));
				followAxisAngle = num;
			}

			public CinemachineTransposer.BindingMode InitialBindingMode(Transform follow = null, GirlInfo.DisplayRange range = GirlInfo.DisplayRange.UPPER2, bool missionary = false)
			{
				follow = ((null == follow) ? virtualCamera.Follow : follow);
				if (IsPov(follow))
				{
					return CinemachineTransposer.BindingMode.LockToTarget;
				}
				(Transform, CinemachineTransposer.BindingMode)[] array = new(Transform, CinemachineTransposer.BindingMode)[5]
				{
					(girlInfo.face_follow, CinemachineTransposer.BindingMode.LockToTargetNoRoll),
					(girlInfo.chest_follow, CinemachineTransposer.BindingMode.LockToTarget),
					(girlInfo.spine_follow, CinemachineTransposer.BindingMode.LockToTarget),
					(girlInfo.kokan_follow, CinemachineTransposer.BindingMode.LockToTarget),
					(girlInfo.pee_follow, CinemachineTransposer.BindingMode.LockToTarget)
				};
				int num = Array.FindIndex(array, ((Transform follow, CinemachineTransposer.BindingMode bindingMode) f) => f.follow == follow);
				if (-1 < num)
				{
					if (girlInfo.face_follow == follow)
					{
						if (GirlInfo.DisplayRange.BUST1 != range)
						{
							return array[num].Item2;
						}
						return CinemachineTransposer.BindingMode.LockToTarget;
					}
					return array[num].Item2;
				}
				return CinemachineTransposer.BindingMode.LockToTargetNoRoll;
			}

			public void RotateBiasYSmooth(float from, float to)
			{
				UniTask.Void(async delegate
				{
					await semaphoreOnRotateBiasY[0].WaitAsync();
					await semaphoreOnRotateBiasY[1].WaitAsync();
					semaphoreOnRotateBiasY[0].Release();
					try
					{
						int steps = Math.Min((int)(Mathf.Abs(to - from) * 4f), 20);
						foreach (int item in Enumerable.Range(0, steps))
						{
							if (1 > semaphoreOnRotateBiasY[0].CurrentCount)
							{
								break;
							}
							if (null != orbitalTransposer)
							{
								orbitalTransposer.m_Heading.m_Bias = Mathf.Lerp(from, to, ((float)item + 1f) / (float)steps);
							}
							await UniTask.Yield();
						}
					}
					finally
					{
						semaphoreOnRotateBiasY[1].Release();
					}
				});
			}

			public void RotateBiasXSmooth(float from, float to)
			{
				UniTask.Void(async delegate
				{
					await semaphoreOnRotateBiasX[0].WaitAsync();
					await semaphoreOnRotateBiasX[1].WaitAsync();
					semaphoreOnRotateBiasX[0].Release();
					try
					{
						int steps = Math.Min((int)(Mathf.Abs(to - from) * 4f), 20);
						foreach (int item in Enumerable.Range(0, steps))
						{
							if (1 > semaphoreOnRotateBiasX[0].CurrentCount)
							{
								break;
							}
							RotateBiasX(Mathf.Lerp(from, to, ((float)item + 1f) / (float)steps));
							await UniTask.Yield();
						}
					}
					finally
					{
						semaphoreOnRotateBiasX[1].Release();
					}
				});
			}

			public void RotateBiasX(float angle)
			{
				rotationBiasX = angle;
				if (null != orbitalTransposer)
				{
					orbitalTransposer.m_FollowOffset = RotateX(FollowOffset, angle);
				}
			}

			public static Vector3 RotateX(Vector3 position, float angle)
			{
				return Quaternion.Euler(angle, 0f, 0f) * position;
			}

			public void RotateBiasY(float angle)
			{
				rotationBiasY = angle;
				if (null != orbitalTransposer)
				{
					orbitalTransposer.m_FollowOffset = RotateY(FollowOffset, angle);
				}
			}

			public static Vector3 RotateY(Vector3 position, float angle)
			{
				return Quaternion.Euler(0f, angle, 0f) * position;
			}

			public void SetTargets(GirlInfo.DisplayRange displayRange)
			{
				this.displayRange = displayRange;
				SetTargets(girlInfo.DisplayRangeTransformList(displayRange));
				if (null != composer)
				{
					GroupFramingSize = CalcGroupFramingSize(this.displayRange);
				}
			}

			public void SetTargets(params Transform[] targets)
			{
				SetTargets(targetGroup, targets);
			}

			public static void SetTargets(CinemachineTargetGroup targetGroup, params Transform[] targets)
			{
				targetGroup.m_Targets = new CinemachineTargetGroup.Target[0];
				Array.ForEach(targets, delegate(Transform target)
				{
					targetGroup.AddMember(target, 1f, 0.04f);
				});
			}

			public Rect GetTargetSize()
			{
				if (targetGroup.m_Targets.Length == 0)
				{
					return Rect.zero;
				}
				float maxHeight = 0f;
				Array.ForEach(targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
				{
					maxHeight = Mathf.Max(maxHeight, t.target.position.y);
				});
				float minHeight = maxHeight;
				Array.ForEach(targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
				{
					minHeight = Mathf.Min(minHeight, t.target.position.y);
				});
				float maxWidth = 0f;
				Array.ForEach(targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
				{
					maxWidth = Mathf.Max(maxWidth, t.target.position.x);
				});
				float minWidth = maxWidth;
				Array.ForEach(targetGroup.m_Targets, delegate(CinemachineTargetGroup.Target t)
				{
					minWidth = Mathf.Min(minWidth, t.target.position.x);
				});
				return new Rect(minWidth, minHeight, maxWidth - minWidth, maxHeight - minHeight);
			}

			public void SetBias(Vector2 bias, bool forceSet = false)
			{
				bias.x = Utl.CollectAngle(bias.x);
				if (currentSettings != null && currentSettings.Bias.x != bias.x)
				{
					currentSettings.Bias.x = bias.x;
				}
				if (forceSet || rotationBiasX != bias.x)
				{
					RotateBiasX(bias.x);
				}
				bias.y = Utl.CollectAngle(bias.y);
				if (currentSettings != null && currentSettings.Bias.y != bias.y)
				{
					currentSettings.Bias.y = bias.y;
				}
				if (null != orbitalTransposer && orbitalTransposer.m_Heading.m_Bias != bias.y)
				{
					orbitalTransposer.m_Heading.m_Bias = bias.y;
				}
				rpBias.Value = Bias;
			}

			public bool IsPov(Transform follow)
			{
				return girlInfo.ContainsPlayerInfo(follow);
			}
		}

		public enum VerticalAlignment
		{
			Upper,
			Middle,
			Lower
		}

		public enum HorizontalAlignment
		{
			Left,
			Center,
			Right
		}

		public static Camera NewCamera(string name, Rect rect, Transform parent, bool light = false)
		{
			Camera camera = UnityEngine.Object.Instantiate(Camera.main);
			camera.name = name;
			camera.tag = "Untagged";
			camera.transform.SetParent(parent);
			camera.transform.localPosition = Camera.main.transform.localPosition;
			camera.transform.localRotation = Camera.main.transform.localRotation;
			camera.transform.localScale = Camera.main.transform.localScale;
			if (Rect.zero == rect)
			{
				camera.rect = Camera.main.rect;
			}
			else
			{
				camera.rect = (Def.Debug ? ShrinkCameraRect(rect) : rect);
			}
			CameraControl_Ver2 component = camera.GetComponent<CameraControl_Ver2>();
			if (null != component)
			{
				UnityEngine.Object.Destroy(component);
			}
			Light componentInChildren = camera.GetComponentInChildren<Light>(includeInactive: true);
			if (null != componentInChildren)
			{
				if (Def.Debug)
				{
					componentInChildren.enabled = false;
					componentInChildren.intensity = 0.7f;
				}
				else
				{
					componentInChildren.enabled = light;
				}
			}
			return camera;
		}

		public static Rect ShrinkCameraRect()
		{
			return ShrinkCameraRect(new Rect(0f, 0f, 1f, 1f));
		}

		public static Rect ShrinkCameraRect(Rect rect, float ratio = 0.25f)
		{
			Vector2 vector = new Vector2(0.23f, 0.1f);
			return new Rect(rect.x * ratio + vector.x, rect.y * ratio + vector.y, rect.width * ratio, rect.height * ratio);
		}

		public static Rect ExpandCameraRect(Rect rect, float ratio = 0.25f)
		{
			Vector2 vector = new Vector2(0.23f, 0.1f);
			return new Rect((rect.x - vector.x) / ratio, (rect.y - vector.y) / ratio, rect.width / ratio, rect.height / ratio);
		}

		public static VerticalAlignment GetVerticalAlignment(TextAnchor pivot)
		{
			switch (pivot)
			{
			case TextAnchor.UpperLeft:
			case TextAnchor.UpperCenter:
			case TextAnchor.UpperRight:
				return VerticalAlignment.Upper;
			case TextAnchor.MiddleLeft:
			case TextAnchor.MiddleCenter:
			case TextAnchor.MiddleRight:
				return VerticalAlignment.Middle;
			default:
				return VerticalAlignment.Lower;
			}
		}

		public static HorizontalAlignment GetHorizontalAlignment(TextAnchor pivot)
		{
			switch (pivot)
			{
			case TextAnchor.UpperLeft:
			case TextAnchor.MiddleLeft:
			case TextAnchor.LowerLeft:
				return HorizontalAlignment.Left;
			case TextAnchor.UpperCenter:
			case TextAnchor.MiddleCenter:
			case TextAnchor.LowerCenter:
				return HorizontalAlignment.Center;
			default:
				return HorizontalAlignment.Right;
			}
		}
	}
}
