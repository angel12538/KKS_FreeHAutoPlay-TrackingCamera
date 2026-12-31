using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ActionGame;
using ChaCustom;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Illusion.Component;
using KKS_Common;
using Localize.Translate;
using Manager;
using SaveData;
using SceneAssist;
using TMPro;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace KKS_TrackingCamera
{
	public class TestPanel : MonoBehaviour
	{
		private Rect windowRect;

		private TestCamera testCamera;

		private int clothState;

		public static void Toggle(bool add = true)
		{
			TestPanel componentInChildren = GVar.RootObj.GetComponentInChildren<TestPanel>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("TestPanel", GVar.RootObj.transform).AddComponent<TestPanel>();
			}
		}

		private TestPanel()
		{
			windowRect = new Rect(80f, 50f, 600f, 500f);
		}

		private void Start()
		{
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Test");
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			});
			IObservable<Rect> onMainActionAsObservable = genericWindow.OnMainActionAsObservable;
			(from _ in onMainActionAsObservable
				select UIUtl.Button("Find TopTop") into button
				where 1 == button
				select button).Subscribe(delegate
			{
				Utl.LogOutput("TopTop(Find): " + GameObject.Find("TopTop")?.GetFullPath());
				GVar.HFlag.lstHeroine.ForEach(delegate(Heroine heroine)
				{
					foreach (Transform item in from tr in heroine.chaCtrl.objRoot.GetComponentsInChildren<Transform>(includeInactive: true)
						where "TopTop" == tr.name
						select tr)
					{
						Utl.LogOutput("TopTop(objRoot): " + item.GetFullPath());
					}
				});
			}).AddTo(this);
			(from _ in onMainActionAsObservable
				select UIUtl.Button("Accessory List") into button
				where 1 == button
				select button).Subscribe(delegate
			{
				GVar.HFlag.lstHeroine.ForEach(delegate(Heroine heroine)
				{
					ChaControl chaCtrl = heroine.chaCtrl;
					IEnumerable<int> enumerable = from slotNo in Enumerable.Range(0, chaCtrl.fileStatus.showAccessory.Length)
						where chaCtrl.IsAccessory(slotNo)
						select slotNo;
					if (enumerable == null || !enumerable.Any())
					{
						return;
					}
					foreach (var item2 in from no in enumerable
						select (slotNo: no, partsInfo: chaCtrl.nowCoordinate.accessory.parts[no]) into item
						where item.partsInfo != null
						select item)
					{
						string text = $"slot: {item2.slotNo}";
						text += $", type: {(ChaListDefine.CategoryNo)item2.partsInfo.type}({item2.partsInfo.type})";
						text += $", id: {item2.partsInfo.id}";
						text = text + ", parentKey: " + item2.partsInfo.parentKey;
						text += $", hideCategory: {item2.partsInfo.hideCategory}";
						text += $", noShake: {item2.partsInfo.noShake}";
						text = text + ", Name: " + chaCtrl.infoAccessory[item2.slotNo]?.Name;
						text += $", Category: {chaCtrl.infoAccessory[item2.slotNo]?.Category}";
						text += $", Id: {chaCtrl.infoAccessory[item2.slotNo]?.Id}";
						text += $", Kind: {chaCtrl.infoAccessory[item2.slotNo]?.Kind}";
						Utl.LogOutput(text);
					}
				});
			}).AddTo(this);
			(from _ in onMainActionAsObservable
				select UIUtl.Button("Screen Resolution") into button
				where 1 == button
				select button).Subscribe(delegate
			{
				Utl.LogOutput($"Screen: {UnityEngine.Screen.width}, {UnityEngine.Screen.height}, {UnityEngine.Screen.currentResolution}");
				CanvasScaler[] array = Resources.FindObjectsOfTypeAll(typeof(CanvasScaler)) as CanvasScaler[];
				foreach (CanvasScaler canvasScaler in array)
				{
					Utl.LogOutput($"CanvasScaler: {canvasScaler.scaleFactor}, {canvasScaler.referenceResolution}, {canvasScaler.GetFullPath()}");
				}
			}).AddTo(this);
			onMainActionAsObservable.Select((Rect _) => UIUtl.Button("Check Canvas Sorting Order", "Copy Canvas")).Subscribe(delegate(int button)
			{
				switch (button)
				{
				case 1:
				{
					foreach (Canvas item3 in (from canvas3 in Resources.FindObjectsOfTypeAll(typeof(Canvas)) as Canvas[]
						orderby canvas3.renderMode, canvas3.sortingLayerID, canvas3.sortingOrder, canvas3.renderOrder
						select canvas3).ThenBy((Canvas self) => self.GetFullPath()))
					{
						string text = $"{item3.renderMode}, {item3.sortingLayerID}, {item3.sortingLayerName}, {item3.sortingOrder}, {item3.renderOrder}";
						if (RenderMode.ScreenSpaceCamera == item3.renderMode)
						{
							text += $", {item3.worldCamera?.depth}";
						}
						Utl.LogOutput(text + ", " + item3.GetFullPath());
					}
					break;
				}
				case 2:
				{
					string n = "ScreenFadeCanvas";
					GameObject gameObject = GVar.RootObj.transform.Find(n)?.gameObject;
					Canvas canvas2 = null;
					if (null == gameObject && null != GVar.UICanvas)
					{
						gameObject = Utl.NewGameObject(n, GVar.RootObj.transform, worldPositionStays: false);
						gameObject.layer = 5;
						canvas2 = gameObject.AddComponent(GVar.UICanvas.GetComponent<Canvas>());
						canvas2.enabled = true;
						canvas2.worldCamera = Camera.main;
						gameObject.AddComponent(GVar.UICanvas.GetComponent<CanvasScaler>());
						gameObject.AddComponent(GVar.UICanvas.GetComponent<GraphicRaycaster>());
					}
					else if (null != gameObject)
					{
						canvas2 = gameObject.GetComponent<Canvas>();
					}
					Text text2 = UICreator.CreateText(canvas2.gameObject, "Test");
					text2.fontSize = 24;
					text2.alignment = TextAnchor.MiddleCenter;
					text2.color = Color.cyan;
					text2.text = $"{Time.realtimeSinceStartup:00.00}({Time.frameCount})";
					break;
				}
				case 3:
					if (null != Singleton<CustomBase>.Instance)
					{
						CustomBase instance2 = Singleton<CustomBase>.Instance;
						Utl.LogOutput("customBase: " + instance2.GetFullPath());
						Utl.LogOutput("customCtrl: " + instance2.customCtrl.GetFullPath());
					}
					break;
				}
			}).AddTo(this);
			CameraControl_Ver2 camCtrl = Camera.main?.GetComponent<CameraControl_Ver2>();
			if (null != camCtrl)
			{
				Vector3 initialPos = camCtrl.GetCameraData().Pos;
				onMainActionAsObservable.Subscribe(delegate
				{
					using (new GUILayout.HorizontalScope())
					{
						int num = UIUtl.Button(false, "X+", "X-", "Y+", "Y-", "Z+", "Z-", "Reset");
						UIUtl.Label(false, (camCtrl.GetCameraData().Pos - initialPos).ToString("0.00") ?? "");
						Vector3 vector = Vector3.zero;
						switch (num)
						{
						case 1:
							vector = Vector3.right;
							break;
						case 2:
							vector = Vector3.left;
							break;
						case 3:
							vector = Vector3.up;
							break;
						case 4:
							vector = Vector3.down;
							break;
						case 5:
							vector = Vector3.forward;
							break;
						case 6:
							vector = Vector3.back;
							break;
						case 7:
							camCtrl.Reset(0);
							initialPos = camCtrl.GetCameraData().Pos;
							break;
						}
						if (Vector3.zero != vector)
						{
							Utl.SetMainCameraPosition(vector * (Input.GetKey(KeyCode.LeftShift) ? 0.1f : 0.01f), addition: true);
						}
						GUILayout.FlexibleSpace();
					}
				}).AddTo(this);
			}
			onMainActionAsObservable.Subscribe(delegate
			{
				if (1 == UIUtl.Button("Rename Card file name"))
				{
					AddProfName2FileName();
				}
			}).AddTo(this);
			Canvas canvas = GameObject.Find("/Canvas")?.GetComponent<Canvas>();
			RenderMode renderMode = ((!(null != canvas)) ? RenderMode.ScreenSpaceCamera : canvas.renderMode);
			(from _ in onMainActionAsObservable.Where((Rect _) => null != canvas).Do(delegate
				{
					UIUtl.Label($"{canvas.renderMode}");
				})
				where renderMode != canvas.renderMode
				select _).Subscribe(delegate
			{
				RenderMode renderMode2 = renderMode;
				renderMode = canvas.renderMode;
				Utl.LogOutput($"{renderMode2} -> {renderMode}");
				NotificationCenter.ShowMessage($"{renderMode2} -> {renderMode}");
			}).AddTo(this);
			HSceneProc hSceneProc = Scene.GetRootComponent<HSceneProc>("HProc");
			HFlag hFlag = hSceneProc.flags;
			SharedData instance = Singleton<SharedData>.Instance;
			object obj;
			if ((object)instance == null)
			{
				obj = null;
			}
			else
			{
				GirlInfo[] girlInfos = instance.GirlInfos;
				obj = ((girlInfos != null) ? girlInfos[0] : null);
			}
			GirlInfo girlInfo = (GirlInfo)obj;
			CameraControl_Ver2 camCtrl2 = Camera.main.GetComponent<CameraControl_Ver2>();
			bool inProgress = false;
			onMainActionAsObservable.Where((Rect _) => null != hSceneProc && null != hFlag).Subscribe(delegate
			{
				int num = 0;
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, $"CamCtrl: {camCtrl2?.enabled}");
					num = UIUtl.Button(false, "Toggle CamCtrl", "MoveCamera", "Capture", "All Capture", "Export List");
					GUILayout.FlexibleSpace();
				}
				switch (num)
				{
				case 1:
					if (null != camCtrl2)
					{
						camCtrl2.enabled = !camCtrl2.enabled;
					}
					break;
				case 2:
					MoveCamera2CapturePosition();
					break;
				case 3:
					hSceneProc.gss.UnityCapture(CreateCaptureFileName());
					break;
				case 4:
					if (!inProgress)
					{
						inProgress = true;
						camCtrl2.enabled = false;
						CancellationTokenSource m_source = new CancellationTokenSource();
						IDisposable dispose = this.OnDestroyAsObservable().Subscribe(delegate
						{
							m_source.Cancel();
						});
						UniTask.Void(async delegate
						{
							await AnimThumbCapture(m_source.Token);
							inProgress = false;
							dispose.Dispose();
							camCtrl2.enabled = true;
						});
					}
					break;
				case 5:
				{
					GameObject gameObject = GameObject.Find("/Canvas/ActionSubMenu/Sonyu/Viewport/SonyuCategory");
					if (null != gameObject)
					{
						Toggle[] componentsInChildren = gameObject.GetComponentsInChildren<Toggle>();
						foreach (Toggle toggle in componentsInChildren)
						{
							Utl.LogOutput(toggle.GetComponentInChildren<TextMeshProUGUI>()?.text ?? "");
						}
					}
					break;
				}
				}
			}).AddTo(this);
			onMainActionAsObservable.Subscribe(delegate
			{
				switch (UIUtl.Button("set property", "export chaCtrl Obj Path"))
				{
				case 1:
				{
					SharedData instance3 = Singleton<SharedData>.Instance;
					if ((object)instance3 != null)
					{
						GirlInfo[] girlInfos4 = instance3.GirlInfos;
						if (girlInfos4 != null)
						{
							girlInfos4[0]?.materialManager.SetPropertyTest();
						}
					}
					break;
				}
				case 2:
				{
					SharedData instance2 = Singleton<SharedData>.Instance;
					object obj2;
					if ((object)instance2 == null)
					{
						obj2 = null;
					}
					else
					{
						GirlInfo[] girlInfos3 = instance2.GirlInfos;
						obj2 = ((girlInfos3 == null) ? null : girlInfos3[0]?.chaCtrl);
					}
					ChaControl chaControl = (ChaControl)obj2;
					if (null != chaControl)
					{
						string newLine = Environment.NewLine;
						newLine = newLine + "objHead: " + chaControl.objHead?.GetFullPath() + Environment.NewLine;
						newLine = newLine + "objHeadBone: " + chaControl.objHeadBone?.GetFullPath() + Environment.NewLine;
						newLine = newLine + "objHitHead: " + chaControl.objHitHead?.GetFullPath() + Environment.NewLine;
						newLine = newLine + "objBody: " + chaControl.objBody?.GetFullPath() + Environment.NewLine;
						newLine = newLine + "objBodyBone: " + chaControl.objBodyBone?.GetFullPath() + Environment.NewLine;
						newLine = newLine + "objHitBody: " + chaControl.objHitBody?.GetFullPath() + Environment.NewLine;
						GameObject[] objHair = chaControl.objHair;
						for (int i = 0; i < objHair.Length; i++)
						{
							newLine = newLine + "objHair: " + objHair[i]?.GetFullPath() + Environment.NewLine;
						}
						objHair = chaControl.objClothes;
						for (int i = 0; i < objHair.Length; i++)
						{
							newLine = newLine + "objClothes: " + objHair[i]?.GetFullPath() + Environment.NewLine;
						}
						objHair = chaControl.objAccessory;
						for (int i = 0; i < objHair.Length; i++)
						{
							newLine = newLine + "objAccessory: " + objHair[i]?.GetFullPath() + Environment.NewLine;
						}
						Utl.LogOutput(newLine);
					}
					break;
				}
				}
				UIUtl.HorizontalLine();
			}).AddTo(this);
			onMainActionAsObservable.Subscribe(delegate
			{
				string key = "Shader Forge/main_alpha";
				switch (UIUtl.Button(key, "BlendMode.Fade"))
				{
				case 1:
				{
					GirlInfo[] girlInfos4 = Singleton<SharedData>.Instance.GirlInfos;
					Renderer[] array = ((girlInfos4 == null) ? null : girlInfos4[0]?.chaCtrl.objRoot.GetComponentsInChildren<Renderer>(includeInactive: true));
					foreach (Renderer renderer in array)
					{
						foreach (Material item4 in renderer.materials.Where((Material mt) => mt.shader?.name == key))
						{
							Utl.LogOutput(item4.name + ", " + renderer.GetFullPath());
							for (int num = 0; num < item4.shader.GetPropertyCount(); num++)
							{
								string propertyName = item4.shader.GetPropertyName(num);
								int propertyNameId = item4.shader.GetPropertyNameId(num);
								ShaderPropertyType propertyType = item4.shader.GetPropertyType(num);
								switch (propertyType)
								{
								case ShaderPropertyType.Float:
								case ShaderPropertyType.Range:
									Utl.LogOutput($"{propertyNameId}, {propertyName}, {propertyType}, {item4.GetFloat(propertyName)}");
									break;
								case ShaderPropertyType.Color:
									Utl.LogOutput($"{propertyNameId}, {propertyName}, {propertyType}, {item4.GetColor(propertyName).ToString()}");
									break;
								default:
									Utl.LogOutput($"{propertyNameId}, {propertyName}, {propertyType}");
									break;
								}
							}
						}
					}
					break;
				}
				case 2:
				{
					GirlInfo[] girlInfos3 = Singleton<SharedData>.Instance.GirlInfos;
					Renderer[] array = ((girlInfos3 == null) ? null : girlInfos3[0]?.chaCtrl.objRoot.GetComponentsInChildren<Renderer>(includeInactive: true));
					for (int i = 0; i < array.Length; i++)
					{
						Material[] materials = array[i].materials;
						for (int j = 0; j < materials.Length; j++)
						{
							ChaUtl.SetBlendMode(materials[j], ChaUtl.BlendMode.Fade);
						}
					}
					break;
				}
				}
				UIUtl.HorizontalLine();
			}).AddTo(this);
			onMainActionAsObservable.Subscribe(delegate
			{
				if (0 < UIUtl.Button("chaM_001 Transform"))
				{
					Renderer[] array = GameObject.Find("/HScene/chaM_001/BodyTop")?.GetComponentsInChildren<Renderer>(includeInactive: true);
					foreach (Renderer self in array)
					{
						Utl.LogOutput(self.GetFullPath() ?? "");
					}
				}
				UIUtl.HorizontalLine();
			}).AddTo(this);
			if (TCameraBase.TCameras.Length != 0)
			{
				float time = TCameraBase.TCameras.First().brain.m_DefaultBlend.m_Time;
				onMainActionAsObservable.Where((Rect _) => TCameraBase.TCameras.Length != 0).Subscribe(delegate
				{
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label($"Blend Time: {time:0.00}");
						time += UIUtl.ButtonPlusMinusDelta(horizontal: false);
						if (TCameraBase.TCameras.First().brain.m_DefaultBlend.m_Time != time)
						{
							TCamera[] tCameras = TCameraBase.TCameras;
							for (int i = 0; i < tCameras.Length; i++)
							{
								tCameras[i].brain.m_DefaultBlend.m_Time = time;
							}
						}
					}
					UIUtl.HorizontalLine();
				}).AddTo(this);
			}
			float perlinNoiseSpeed = 5f;
			onMainActionAsObservable.Subscribe(delegate
			{
				float num = Mathf.Clamp01(Mathf.PerlinNoise(Time.time / perlinNoiseSpeed, 0f));
				UIUtl.Label($"PerlinNoise: {num:0.000}, speed: {1f / perlinNoiseSpeed:0.00}({perlinNoiseSpeed:0.0}), {Time.frameCount}");
				int num2 = UIUtl.Button("+", "-", "Reset");
				switch (num2)
				{
				case 1:
				case 2:
					perlinNoiseSpeed += (float)((1 != num2) ? 1 : (-1)) * 0.5f;
					if (0f >= perlinNoiseSpeed)
					{
						perlinNoiseSpeed = 0.5f;
					}
					break;
				case 3:
					perlinNoiseSpeed = 5f;
					break;
				}
				UIUtl.HorizontalLine();
			}).AddTo(this);
			CancellationTokenSource cts = null;
			onMainActionAsObservable.Subscribe(delegate
			{
				switch (UIUtl.Button("Cancel Test", "Cancel", "WaitUntil"))
				{
				case 1:
					if (cts == null)
					{
						cts = new CancellationTokenSource();
						ExampleAsync(cts.Token).Forget();
					}
					break;
				case 2:
					if (cts != null)
					{
						cts.Cancel();
						cts = null;
					}
					break;
				case 3:
					if (cts == null)
					{
						cts = new CancellationTokenSource();
						bool until = false;
						Observable.Timer(TimeSpan.FromSeconds(5.0), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
						{
							Utl.LogOutput("UniTask.WaitUntil: until = true");
							until = true;
						}).AddTo(this);
						UniTask.Void(async delegate
						{
							cts.Token.ThrowIfCancellationRequested();
							Utl.LogOutput("UniTask.WaitUntil: Start");
							float start = Time.realtimeSinceStartup;
							await UniTask.WaitUntil(() => until, PlayerLoopTiming.Update, cts.Token);
							Utl.LogOutput($"UniTask.WaitUntil: End({Time.realtimeSinceStartup - start:0.0})");
							cts = null;
						});
					}
					break;
				}
				UIUtl.HorizontalLine();
			}).AddTo(this);
			onMainActionAsObservable.Subscribe(delegate
			{
				UIUtl.Label($"shaderType: {Manager.Config.GraphicData.shaderType}");
				int num = UIUtl.Button("0", "1");
				if (0 < num)
				{
					Manager.Config.GraphicData.shaderType = num - 1;
				}
				UIUtl.HorizontalLine();
				if (1 == UIUtl.Button("Check Process"))
				{
					UniTask.Void(async delegate
					{
						await UniTask.Yield();
						Process[] processes = Process.GetProcesses();
						foreach (Process process in processes)
						{
							try
							{
								Utl.LogOutput($"{process.ProcessName}, {process.Id}, {process.MainModule?.FileName}");
							}
							catch (Exception ex)
							{
								Utl.LogOutput("エラー: " + ex.Message);
							}
						}
					});
				}
				if (1 == UIUtl.Button("SendKeys"))
				{
					Observable.Timer(TimeSpan.FromSeconds(3.0), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
					{
						NotificationCenter.ShowMessage("SendKeys");
						SendKeys.Send("%({~})");
					});
				}
				if (1 == UIUtl.Button("SendInput"))
				{
					Observable.Timer(TimeSpan.FromSeconds(3.0), Scheduler.MainThreadIgnoreTimeScale).Subscribe(delegate
					{
						NotificationCenter.ShowMessage("SendInput");
						UIUtl.BandicamStartAndStop();
					});
				}
				if (1 == UIUtl.Button("Convert PNG to base64 string"))
				{
					ConvertPngToBase64String();
				}
				UIUtl.HorizontalLine();
				if (1 == UIUtl.Button("Layer Name"))
				{
					foreach (int item5 in Enumerable.Range(0, 32))
					{
						Utl.LogOutput($"{item5}, {LayerMask.LayerToName(item5)}");
					}
				}
				UIUtl.HorizontalLine();
				if (1 == UIUtl.Button("Export Pose"))
				{
					CustomBase customBase = Singleton<CustomBase>.Instance;
					Array.ForEach(customBase.lstPose, delegate(CustomBase.PosePattern posePattern)
					{
						string text = $"{posePattern.Name}({posePattern.ID}), Bundle: {posePattern.Bundle}, Asset: {posePattern.Asset}, State: {posePattern.State}";
						text += $", useFemale: {posePattern.useFemale}";
						text += $", {customBase.animeAssetBundleName != posePattern.Bundle || customBase.animeAssetName != posePattern.Asset}";
						Utl.LogOutput(text);
					});
				}
				UIUtl.HorizontalLine();
				if (1 == UIUtl.Button("Test AddRange"))
				{
					List<int> list = new List<int>();
					int[] array = new int[3];
					foreach (int item6 in Enumerable.Range(0, 20))
					{
						array[item6 % 3] = item6;
						if ((item6 + 1) % 3 == 0)
						{
							list.AddRange(array);
						}
					}
					Utl.LogOutput(string.Join(", ", list.Select((int i) => $"{i}")) ?? "");
				}
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, $"Ray Offset: {CameraCoverPlayer.offset:0.00}");
					CameraCoverPlayer.offset += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.05f);
					UIUtl.Label(false, $"Radius: {CameraCoverPlayer.sphereRadius:0.00}");
					CameraCoverPlayer.sphereRadius += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.01f);
					GUILayout.FlexibleSpace();
				}
			}).AddTo(this);
			GirlInfo.SmoothFollowPosition[] sfps = null;
			GirlInfo[] girlInfos2 = Singleton<SharedData>.Instance.GirlInfos;
			GirlInfo girlInfo2 = ((girlInfos2 != null) ? girlInfos2[0] : null);
			if (girlInfo2 != null)
			{
				sfps = (from t in new Transform[2] { girlInfo2.povEye_follow, girlInfo2.povDan_follow }
					where null != t
					select t.GetComponent<GirlInfo.SmoothFollowPosition>() into s
					where null != s
					select s).ToArray();
			}
			onMainActionAsObservable.Where((Rect _) => null != GVar.HFlag).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				if (null != GVar.HSceneProc?.sprite)
				{
					clothesFileControl clothCusutomCtrl = GVar.HSceneProc.sprite.clothCusutomCtrl;
					UIUtl.Label($"clothCusutomCtrl: {clothCusutomCtrl.gameObject.activeSelf}, clothCusutomOpen: {GVar.HSceneProc.sprite.clothCusutomOpen}");
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, $"clothCusutomCtrl: {clothCusutomCtrl.transform.localPosition:0.0}");
						float num = UIUtl.ButtonPlusMinusDelta(horizontal: false, 5f);
						if (0f != num)
						{
							clothCusutomCtrl.transform.localPosition += Vector3.left * num;
						}
						GUILayout.FlexibleSpace();
					}
				}
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, $"CameraCoverMap.volumeLimit: {CameraCoverMap.volumeLimit:0}");
					CameraCoverMap.volumeLimit += UIUtl.ButtonPlusMinusDelta(horizontal: false, 5f);
					GUILayout.FlexibleSpace();
				}
				TCameraBase.TCameras.ToList().ForEach(delegate(TCamera tc)
				{
					UIUtl.HorizontalLine();
					CinemachineOrbitalTransposer cinemachineOrbitalTransposer = tc.currentVcam?.orbitalTransposer;
					if (null != cinemachineOrbitalTransposer)
					{
						UIUtl.Label(tc.name ?? "");
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.SpaceEM(2);
							UIUtl.Label(false, "AngularDampingMode: ");
							cinemachineOrbitalTransposer.m_AngularDampingMode = UIUtl.EnumToggle(horizontal: false, cinemachineOrbitalTransposer.m_AngularDampingMode, alignWidth: false);
							UIUtl.Label(false, $"Value: {cinemachineOrbitalTransposer.m_AngularDamping:0.0}");
							cinemachineOrbitalTransposer.m_AngularDamping += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
							GUILayout.FlexibleSpace();
						}
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.SpaceEM(2);
							UIUtl.Label(false, $"Damping X: {cinemachineOrbitalTransposer.m_XDamping:0.0}", $"Y: {cinemachineOrbitalTransposer.m_YDamping:0.0}", $"Z: {cinemachineOrbitalTransposer.m_ZDamping:0.0}");
							cinemachineOrbitalTransposer.m_XDamping += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
							cinemachineOrbitalTransposer.m_YDamping = cinemachineOrbitalTransposer.m_XDamping;
							cinemachineOrbitalTransposer.m_ZDamping = cinemachineOrbitalTransposer.m_XDamping;
							GUILayout.FlexibleSpace();
						}
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.SpaceEM(2);
							UIUtl.Label(false, $"Damping Pitch: {cinemachineOrbitalTransposer.m_PitchDamping:0.0}", $"Yaw: {cinemachineOrbitalTransposer.m_YawDamping:0.0}", $"Roll: {cinemachineOrbitalTransposer.m_RollDamping:0.0}");
							cinemachineOrbitalTransposer.m_PitchDamping += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
							cinemachineOrbitalTransposer.m_YawDamping = cinemachineOrbitalTransposer.m_PitchDamping;
							cinemachineOrbitalTransposer.m_RollDamping = cinemachineOrbitalTransposer.m_PitchDamping;
							GUILayout.FlexibleSpace();
						}
					}
					if (sfps != null)
					{
						sfps.Where((GirlInfo.SmoothFollowPosition sfp) => sfp.transform == tc.currentVcam.virtualCamera.Follow).ToList().ForEach(delegate(GirlInfo.SmoothFollowPosition sfp)
						{
							UIUtl.HorizontalLine();
							using (new GUILayout.HorizontalScope())
							{
								UIUtl.Label(false, $"{sfp.name} smoothTime: {sfp.smoothTime:0.0}");
								sfp.smoothTime += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
								UIUtl.Label(false, $"maxSpeed: {sfp.maxSpeed:0.0}");
								sfp.maxSpeed += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
								GUILayout.FlexibleSpace();
							}
						});
					}
					if (null != tc.brain)
					{
						UIUtl.HorizontalLine();
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.Label(false, $"DefaultBlend: {tc.brain.m_DefaultBlend.m_Style}");
							switch (UIUtl.Button(false, "Cut", "Default"))
							{
							case 1:
								tc.brain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
								break;
							case 2:
								tc.brain.m_DefaultBlend = tc.defaultBlend;
								break;
							}
							GUILayout.FlexibleSpace();
						}
					}
				});
			}).AddTo(this);
			onMainActionAsObservable.Where((Rect _) => null != Singleton<CustomBase>.Instance).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				if (1 == UIUtl.Button("Log CustomFileList"))
				{
					CustomFileListCtrl[] componentsInChildren = Singleton<CustomBase>.Instance.GetComponentsInChildren<CustomFileListCtrl>();
					foreach (CustomFileListCtrl listCtrl in componentsInChildren)
					{
						if (CustomFileWindow.FileWindowType.CharaLoad == ChaUtl.FileWindowType(listCtrl))
						{
							List<CustomFileInfo> list = ChaUtl.CustomFileInfoList(listCtrl);
							if (list != null)
							{
								RenameCustomFile(list.ToArray());
								break;
							}
						}
					}
				}
			}).AddTo(this);
			async UniTask<bool> AnimThumbCapture(CancellationToken token)
			{
				GameObject gameObject = GameObject.Find("/Canvas/ActionSubMenu/Sonyu/Viewport/SonyuCategory");
				if (null == gameObject)
				{
					return false;
				}
				int startNumber = 159;
				string[] names = new string[1] { "押し付け壁バック" };
				Toggle[] toggles = (from toggle2 in gameObject.GetComponentsInChildren<Toggle>()
					where names.Contains(toggle2.GetComponentInChildren<TextMeshProUGUI>()?.text)
					select toggle2).ToArray();
				foreach (int index in Enumerable.Range(0, toggles.Length))
				{
					if (token.IsCancellationRequested)
					{
						return false;
					}
					Toggle toggle = toggles[index];
					HSceneProc.AnimationListInfo animationListInfo = toggle.GetComponent<HSprite.AnimationInfoComponent>()?.info;
					if (animationListInfo != null)
					{
						string text = $"{index + 1}/{toggles.Length}";
						NotificationCenter.ShowMessage(text);
						Utl.LogOutput($"{text}, {animationListInfo.nameAnimation}, {animationListInfo.id}");
						(string name, int id) before = (name: hFlag.nowAnimationInfo.nameAnimation, id: hFlag.nowAnimationInfo.id);
						toggle.isOn = true;
						toggle.GetComponent<PointerAction>()?.listClickAction?.ForEach(delegate(UnityAction action)
						{
							action();
						});
						if (!(animationListInfo.nameAnimation == before.name) || animationListInfo.id != before.id)
						{
							do
							{
								if (token.IsCancellationRequested)
								{
									return false;
								}
								await UniTask.Delay(1000);
							}
							while (hFlag.nowAnimationInfo.nameAnimation == before.name && hFlag.nowAnimationInfo.id == before.id);
						}
						if (token.IsCancellationRequested)
						{
							return false;
						}
						await UniTask.Delay(1000);
						if (token.IsCancellationRequested)
						{
							return false;
						}
						MoveCamera2CapturePosition();
						if (token.IsCancellationRequested)
						{
							return false;
						}
						string prefix = $"{index + startNumber:000}_{hFlag.nowAnimationInfo.nameAnimation}_{GVar.HFlag.nowAnimationInfo.id}";
						hSceneProc.gss.UnityCapture(CreateCaptureFileName(prefix));
						await UniTask.NextFrame();
					}
				}
				return true;
			}
			string CreateCaptureFileName(string prefix = "")
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				stringBuilder.Append(UserData.Create("cap"));
				if (!string.IsNullOrWhiteSpace(prefix))
				{
					stringBuilder.Append(prefix ?? "");
				}
				else
				{
					DateTime now = DateTime.Now;
					stringBuilder.Append(now.Year.ToString("0000"));
					stringBuilder.Append(now.Month.ToString("00"));
					stringBuilder.Append(now.Day.ToString("00"));
					stringBuilder.Append(now.Hour.ToString("00"));
					stringBuilder.Append(now.Minute.ToString("00"));
					stringBuilder.Append(now.Second.ToString("00"));
					stringBuilder.Append(now.Millisecond.ToString("000"));
				}
				stringBuilder.Append(".png");
				return stringBuilder.ToString();
			}
			async UniTask ExampleAsync(CancellationToken cancellationToken = default(CancellationToken))
			{
				cancellationToken.ThrowIfCancellationRequested();
				Utl.LogOutput("Cancel Test: Start");
				for (int i = 0; i < 10; i++)
				{
					await UniTask.Delay(1000).WithCancellation(cancellationToken);
					Utl.LogOutput($"Cancel Test: {i}");
				}
				Utl.LogOutput("Cancel Test: End");
			}
			void MoveCamera2CapturePosition()
			{
				if (null != camCtrl2)
				{
					if (camCtrl2.enabled)
					{
						camCtrl2.enabled = false;
					}
					Transform transform = girlInfo.chaCtrl.objRoot.transform;
					Transform spine = girlInfo.spine2;
					float num = 5f;
					Vector3 position = transform.position + transform.forward * (0f - num) + transform.right * num + transform.up * 2f;
					Camera.main.transform.position = position;
					Camera.main.transform.LookAt(spine);
				}
			}
			void RenameCustomFile(CustomFileInfo[] infos)
			{
				if (infos == null || infos.Length == 0)
				{
					NotificationCenter.ShowMessage("書き出すカードがありません。");
				}
				else
				{
					string folder = UserData.Path + "chara/female/";
					if (Directory.Exists(folder))
					{
						folder += "[Rename]/";
						if (!Directory.Exists(folder))
						{
							Directory.CreateDirectory(folder);
						}
						folder += DateTime.Now.ToString("[yyyyMMdd]/");
						if (!Directory.Exists(folder))
						{
							Directory.CreateDirectory(folder);
						}
						Utl.Progress progress = new Utl.Progress(infos.Length);
						NotificationCenter.SetActive();
						UniTask.Void(async delegate
						{
							await UniTask.Yield();
							int count = 0;
							CustomFileInfo[] array = infos;
							foreach (CustomFileInfo customFileInfo in array)
							{
								NotificationCenter.Inst?.SetMessage(progress.Add() ?? "");
								string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(customFileInfo.FullPath);
								string extension = Path.GetExtension(customFileInfo.FullPath);
								string text = customFileInfo.name.Trim();
								string text2 = folder + (fileNameWithoutExtension.StartsWith(text) ? "" : (text + "_")) + fileNameWithoutExtension.Replace(".", "_") + extension;
								if (File.Exists(customFileInfo.FullPath) && !File.Exists(text2))
								{
									File.Copy(customFileInfo.FullPath, text2);
									count++;
									await UniTask.Yield();
								}
							}
							Observable.NextFrame().Subscribe(delegate
							{
								NotificationCenter.ShowMessage($"書き出した件数: {count}");
							});
						});
					}
				}
			}
		}

		private void MainFunction(Rect windowRect)
		{
			if (1 == UIUtl.Button("Screen.currentResolution"))
			{
				(from com in Resources.FindObjectsOfTypeAll(typeof(CanvasScaler))
					select com as CanvasScaler into canvasScaler
					where HideFlags.NotEditable != canvasScaler.hideFlags && HideFlags.HideAndDontSave != canvasScaler.hideFlags
					select canvasScaler).ToList().ForEach(delegate(CanvasScaler cs)
				{
					Utl.LogOutput($"{cs.referenceResolution}, {Utl.FullPathTransform(cs.transform)}");
				});
			}
			if (1 == UIUtl.Button("Dump WindowStyle"))
			{
				Utl.LogOutput("GUI.skin.box: " + Utl.ObjectDumper.Dump(GUI.skin.box));
			}
			if (1 == UIUtl.Button("Exp Assembly"))
			{
				AssemblyName[] referencedAssemblies = Assembly.GetExecutingAssembly().GetReferencedAssemblies();
				foreach (AssemblyName assemblyName in referencedAssemblies)
				{
					bool flag = true;
					try
					{
						Assembly.Load(assemblyName.Name);
					}
					catch (Exception)
					{
						flag = false;
					}
					Utl.LogOutput((flag ? "Load" : "Not Load") + ": " + assemblyName.Name + ", " + assemblyName.FullName);
				}
			}
			if (null == GVar.HFlag)
			{
				return;
			}
			if (1 == UIUtl.Button("Animation Default Cloth"))
			{
				Array.ForEach(Enumerable.Range(0, Singleton<SharedData>.Instance.GirlInfos.Length).ToArray(), delegate(int clothStateStartMotion)
				{
					SetClothStateStartMotion(clothStateStartMotion);
				});
			}
			if (1 == UIUtl.Button("SetAllClothState"))
			{
				ChaControl chaCtrl = Singleton<SharedData>.Instance.GirlInfos[0].chaCtrl;
				switch (clothState)
				{
				case 0:
					GlobalMethod.SetAllClothState(chaCtrl, _isUpper: true, 2, _isForce: true);
					break;
				case 1:
					GlobalMethod.SetAllClothState(chaCtrl, _isUpper: true, 0, _isForce: true);
					break;
				case 2:
					GlobalMethod.SetAllClothState(chaCtrl, _isUpper: false, 2, _isForce: true);
					break;
				case 3:
					GlobalMethod.SetAllClothState(chaCtrl, _isUpper: false, 0, _isForce: true);
					break;
				}
				clothState = ((3 != clothState) ? (clothState + 1) : 0);
			}
			if (1 == UIUtl.Button("BtSpriteFemaleCoodeSub"))
			{
				int index = 0;
				Array.ForEach(GVar.HSceneProc.sprite.BtSpriteFemaleCoodeSub, delegate(ButtonSpriteChangeCtrl sub)
				{
					Utl.LogOutput($"BtSpriteFemaleCoodeSub: {index++}, {sub.name}, {sub.tag}");
				});
			}
			if (1 == UIUtl.Button("Click PlayImage"))
			{
				UIUtl.PointerClick(TCameraManager.StatusBarPlayImage);
			}
			if (1 == UIUtl.Button("ShortcutKey"))
			{
				foreach (ShortcutKey item in from com in Resources.FindObjectsOfTypeAll(typeof(ShortcutKey))
					select com as ShortcutKey into shortcutKey
					where HideFlags.NotEditable != shortcutKey.hideFlags && HideFlags.HideAndDontSave != shortcutKey.hideFlags
					select shortcutKey)
				{
					Utl.LogOutput(item.GetFullPath() ?? "");
				}
			}
			if (1 == UIUtl.Button("export meshFilters"))
			{
				GVar.HFlag.lstHeroine.ForEach(delegate(Heroine h)
				{
					Array.ForEach(h.chaCtrl.gameObject.GetComponentsInChildren<Collider>(includeInactive: true), delegate(Collider mf)
					{
						Utl.LogOutput($"{h.Name}, {mf.name}, {mf.gameObject.layer}, {mf.gameObject.activeSelf}, {mf.enabled}, {Utl.FullPathTransform(mf.transform)}");
					});
				});
				Utl.LogOutput(Environment.NewLine);
				GVar.HFlag.lstHeroine.ForEach(delegate(Heroine h)
				{
					Array.ForEach(h.chaCtrl.gameObject.GetComponentsInChildren<MeshCollider>(includeInactive: true), delegate(MeshCollider mf)
					{
						Utl.LogOutput($"{h.Name}, {mf.name}, {mf.gameObject.layer}, {mf.gameObject.activeSelf}, {mf.enabled}, {Utl.FullPathTransform(mf.transform)}");
					});
				});
				Utl.LogOutput(Environment.NewLine);
				if (GVar.HFlag.player != null)
				{
					Array.ForEach(GVar.HFlag.player.chaCtrl.gameObject.GetComponentsInChildren<Collider>(includeInactive: true), delegate(Collider mf)
					{
						Utl.LogOutput($"{GVar.HFlag.player.Name}, {mf.name}, {mf.gameObject.layer}, {mf.gameObject.activeSelf}, {mf.enabled}, {Utl.FullPathTransform(mf.transform)}");
					});
					Utl.LogOutput(Environment.NewLine);
					Array.ForEach(GVar.HFlag.player.chaCtrl.gameObject.GetComponentsInChildren<MeshCollider>(includeInactive: true), delegate(MeshCollider mf)
					{
						Utl.LogOutput($"{GVar.HFlag.player.Name}, {mf.name}, {mf.gameObject.layer}, {mf.gameObject.activeSelf}, {mf.enabled}, {Utl.FullPathTransform(mf.transform)}");
					});
					Utl.LogOutput(Environment.NewLine);
				}
			}
			switch (UIUtl.Button("defChaInfo", "clothesState", "Bloom"))
			{
			case 1:
			{
				ChaFileControl chaFileControl = new ChaFileControl();
				string path = "custom/presets_f_00.unity3d";
				Localize.Translate.Manager.DefaultData.GetBundlePath(ref path);
				string assetName = "ill_Default_Female";
				chaFileControl.LoadFromAssetBundle(path, assetName);
				if (chaFileControl?.custom?.body.shapeValueBody != null)
				{
					Utl.LogOutput("shapeValueBody: " + string.Join(", ", chaFileControl.custom.body.shapeValueBody.Select((float sv) => sv.ToString("0.00"))));
				}
				break;
			}
			case 2:
			{
				ChaControl chaCtrl2 = GVar.HFlag.lstHeroine[0].chaCtrl;
				foreach (ChaFileDefine.ClothesKind item2 in Utl.EnumToList<ChaFileDefine.ClothesKind>())
				{
					if (chaCtrl2.fileStatus.clothesState.Length > (int)item2)
					{
						Utl.LogOutput($"{item2}, {chaCtrl2.fileStatus.clothesState[(int)item2]}");
					}
				}
				break;
			}
			}
			foreach (Heroine item3 in GVar.HFlag.lstHeroine)
			{
				UIUtl.Label($"GetNowClothesType: {item3.chaCtrl.GetNowClothesType()}");
				UIUtl.Label($"IsKokanHide: {item3.chaCtrl.IsKokanHide()}");
			}
			if (1 == UIUtl.Button("dictStateType"))
			{
				foreach (Heroine item4 in GVar.HFlag.lstHeroine)
				{
					foreach (KeyValuePair<int, Dictionary<byte, string>> item5 in item4.chaCtrl.dictStateType)
					{
						foreach (KeyValuePair<byte, string> item6 in item5.Value)
						{
							Utl.LogOutput($"{item5.Key}, {item6.Key}, {item6.Value}");
						}
					}
				}
			}
			int num2 = UIUtl.Button("SetClothesStateAll(0)", "1", "2", "3", "ChangeMaterialParameter");
			switch (num2)
			{
			case 1:
			case 2:
			case 3:
			case 4:
				foreach (Heroine item7 in GVar.HFlag.lstHeroine)
				{
					item7.chaCtrl.SetClothesStateAll((byte)(num2 - 1));
				}
				break;
			case 5:
				foreach (Heroine item8 in GVar.HFlag.lstHeroine)
				{
					GirlInfo.ChangeMaterialParameter(item8.chaCtrl);
				}
				break;
			}
			if (1 == UIUtl.Button("Export Renderer"))
			{
				foreach (Heroine item9 in GVar.HFlag.lstHeroine)
				{
					Utl.LogOutput("objTop: " + Utl.FullPathTransform(item9.chaCtrl.objTop.transform));
					Utl.LogOutput("objHead: " + Utl.FullPathTransform(item9.chaCtrl.objHead.transform));
					Renderer[] componentsInChildren = item9.chaCtrl.objRoot.GetComponentsInChildren<Renderer>();
					Array.Sort(componentsInChildren, (Renderer a, Renderer b) => b.transform.position.y.CompareTo(a.transform.position.y));
					Array.ForEach(componentsInChildren, delegate(Renderer rd)
					{
						Utl.LogOutput(rd.name + ", " + string.Join(", ", rd.materials.Select((Material ma) => ma.shader.name)) + ", " + Utl.FullPathTransform(rd.transform));
					});
				}
			}
			if (1 == UIUtl.Button("Modal Test"))
			{
				base.gameObject.AddComponent<UIUtl.ModalDialog>().Initialize("初期状態に戻します。よろしいですか？", this.windowRect);
			}
			if (TCameraBase.TCameras.Length != 0)
			{
				UIUtl.HorizontalLine();
				Array.ForEach(TCameraBase.TCameras, delegate(TCamera tc)
				{
					UIUtl.Label($"{tc.Name} {tc.brain.m_DefaultBlend.m_Time}");
					Array.ForEach(tc.VCams, delegate(CamUtl.VCam vc)
					{
						using (new GUILayout.HorizontalScope())
						{
							string text = "  " + vc.virtualCamera.name;
							text = text + ", " + vc.orbitalTransposer.m_XDamping.ToString("0.0");
							text = text + ", " + vc.orbitalTransposer.m_YawDamping.ToString("0.0");
							text = text + ", " + vc.composer.m_GroupFramingSize.ToString("0.00");
							text = text + ", " + vc.orbitalTransposer.m_FollowOffset.ToString("0.00");
							text = text + ", " + vc.orbitalTransposer.m_Heading.m_Bias.ToString("0.0");
							if (tc.currentVcam == vc)
							{
								UIUtl.Label(false, UIUtl.Style.LabelStyleLYellow, text);
							}
							else
							{
								UIUtl.Label(false, text);
							}
						}
					});
				});
			}
			UIUtl.HorizontalLine();
			if (1 == UIUtl.Button("TestCamera"))
			{
				if (null != testCamera)
				{
					UnityEngine.Object.Destroy(testCamera.gameObject);
					return;
				}
				testCamera = Utl.NewGameObject("Test Camera", base.gameObject.transform).AddComponent<TestCamera>();
			}
			if (null != testCamera && null != testCamera.Transposer)
			{
				int num3 = ((!(testCamera.VirtualCamera.Follow == testCamera.GirlInfo.playerInfo.eyeBridge)) ? 1 : 0);
				int num4 = UIUtl.ArrayToggle(new string[2] { "eyeBridge", "dankon" }, num3);
				if (num3 != num4)
				{
					testCamera.VirtualCamera.Follow = ((num4 == 0) ? testCamera.GirlInfo.playerInfo.eyeBridge : testCamera.GirlInfo.playerInfo.dankon);
				}
				Vector3 zero = Vector3.zero;
				zero.x = UIUtl.ValueControllerFloat("Follow X", testCamera.Transposer.m_FollowOffset.x, 0.05f, -2f, 2f, true);
				zero.y = UIUtl.ValueControllerFloat("Follow Y", testCamera.Transposer.m_FollowOffset.y, 0.05f, -2f, 2f, true);
				zero.z = UIUtl.ValueControllerFloat("Follow Z", testCamera.Transposer.m_FollowOffset.z, 0.05f, -2f, 2f, true);
				if (zero != testCamera.Transposer.m_FollowOffset)
				{
					testCamera.Transposer.m_FollowOffset = zero;
				}
			}
			void SetClothStateStartMotion(int _cha)
			{
				ChaControl chaCtrl3 = Singleton<SharedData>.Instance.GirlInfos[_cha].chaCtrl;
				HSceneProc.AnimationListInfo nowAnimationInfo = GVar.HFlag.nowAnimationInfo;
				GlobalMethod.SetAllClothState(chaCtrl3, _isUpper: true, (_cha == 0) ? nowAnimationInfo.numFemaleUpperCloth : nowAnimationInfo.numFemaleUpperCloth1);
				GlobalMethod.SetAllClothState(chaCtrl3, _isUpper: false, (_cha == 0) ? nowAnimationInfo.numFemaleLowerCloth : nowAnimationInfo.numFemaleLowerCloth1);
			}
		}

		private void EmissionCheck()
		{
			ActionMap rootComponent = Scene.GetRootComponent<ActionMap>("HProc");
			if (null == rootComponent || null == rootComponent.mapRoot)
			{
				return;
			}
			Renderer[] componentsInChildren = rootComponent.mapRoot.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				Material[] materials = renderer.materials;
				foreach (Material material in materials)
				{
					if (material.IsKeywordEnabled("_EMISSION"))
					{
						Color color = material.GetColor("_EmissionColor");
						Utl.LogOutput($"EmissionColor: {color}, {Utl.FullPathTransform(renderer.transform)}");
						material.SetColor("_EmissionColor", color / 2f);
					}
				}
			}
		}

		private static void AddProfName2FileName(string path = "")
		{
			if (string.IsNullOrEmpty(path))
			{
				path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
				path += "\\female";
			}
			if (!Directory.Exists(path))
			{
				return;
			}
			string[] files = Directory.GetFiles(path, "*.png");
			foreach (string text in files)
			{
				ChaFileControl chaFileControl = new ChaFileControl();
				if ((bool)chaFileControl.GetType().GetMethod("LoadFile", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, new Type[3]
				{
					typeof(string),
					typeof(bool),
					typeof(bool)
				}, null)?.Invoke(chaFileControl, new object[3] { text, false, true }) && !string.IsNullOrWhiteSpace(chaFileControl.parameter.fullname) && !Path.GetFileName(text).StartsWith("+"))
				{
					string text2 = "+" + chaFileControl.parameter.lastname.Trim();
					text2 += chaFileControl.parameter.firstname.Trim();
					if (!string.IsNullOrWhiteSpace(chaFileControl.parameter.nickname))
					{
						text2 = text2 + "_(" + chaFileControl.parameter.nickname.Trim() + ")";
					}
					text2 = text2 + "_" + Path.GetFileName(text);
					string text3 = Path.Combine(Path.GetDirectoryName(text), text2);
					if (!File.Exists(text3))
					{
						Utl.LogOutput(text3 ?? "");
						File.Move(text, text3);
					}
				}
			}
		}

		private static void ConvertPngToBase64String(string path = "")
		{
			if (string.IsNullOrEmpty(path))
			{
				path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
				path += "\\icons_256";
			}
			if (Directory.Exists(path))
			{
				Array.ForEach(Directory.GetFiles(path, "*.png"), delegate(string file)
				{
					string contents = Convert.ToBase64String(File.ReadAllBytes(file ?? ""));
					File.WriteAllText(path + "\\" + Path.GetFileNameWithoutExtension(file) + ".txt", contents);
				});
			}
		}

		private void MapChecker()
		{
			ActionMap rootComponent = Scene.GetRootComponent<ActionMap>("HProc");
			if (!(null != rootComponent) || !(null != rootComponent.mapRoot))
			{
				return;
			}
			(MeshFilter, Renderer)[] array = new(MeshFilter, Renderer)[0];
			MeshFilter[] componentsInChildren = rootComponent.mapRoot.GetComponentsInChildren<MeshFilter>(includeInactive: true);
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				if (null == meshFilter.gameObject.GetComponent<Collider>())
				{
					Renderer component = meshFilter.gameObject.GetComponent<Renderer>();
					if (!(null == component))
					{
						array = array.Concat(new(MeshFilter, Renderer)[1] { (meshFilter, component) }).ToArray();
						_ = meshFilter.mesh;
					}
				}
			}
			Array.Sort(array, ((MeshFilter mf, Renderer rd) a, (MeshFilter mf, Renderer rd) b) => a.rd.bounds.center.y.CompareTo(b.rd.bounds.center.y));
			Array.ForEach(array, delegate((MeshFilter mf, Renderer rd) mf)
			{
				string text = $"{mf.mf.name}, {mf.rd.bounds.center}, {mf.mf.mesh.bounds.center}";
				text += $", {mf.rd.bounds.size}, {mf.mf.mesh.bounds.size}, {Utl.FullPathTransform(mf.mf.transform)}";
				Utl.LogOutput(text);
			});
		}

		private async UniTaskVoid CheckMissionary()
		{
			GirlInfo girlInfo = new GirlInfo(GameObject.Find("/HScene/chaF_001"));
			GameObject gameObject = GameObject.Find("/Canvas/ActionSubMenu/Sonyu/Viewport/SonyuCategory");
			if (null == gameObject)
			{
				return;
			}
			Toggle[] componentsInChildren = gameObject.GetComponentsInChildren<Toggle>(includeInactive: true);
			foreach (Toggle obj in componentsInChildren)
			{
				string before = GVar.HFlag.nowAnimationInfo.paramFemale.path.file;
				obj.isOn = true;
				PointerAction component = obj.gameObject.GetComponent<PointerAction>();
				if (null != component)
				{
					component.listClickAction.ForEach(delegate(UnityAction a)
					{
						a();
					});
				}
				do
				{
					await UniTask.Delay(1000);
				}
				while (GVar.HFlag.nowAnimationInfo.paramFemale.path.file == before);
				await UIUtl.WaitForFrame();
				string text = $"{GVar.HFlag.nowAnimationInfo.paramFemale.path.file}, {GVar.HFlag.nowAnimationInfo.nameAnimation}, {girlInfo.PlayPosition}";
				text = text + ", spine1: " + girlInfo.spine1.forward.ToString("0.00") + ", spine2: " + girlInfo.spine2.forward.ToString("0.00") + ", root: " + girlInfo.root.forward.ToString("0.00");
				Utl.LogOutput(text);
			}
		}
	}
}
