using System;
using System.Linq;
using ActionGame;
using InputAsRx.Triggers;
using KKS_Common;
using Manager;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace KKS_TrackingCamera
{
	public class LightSettings : MonoBehaviour
	{
		private class Emission
		{
			public Renderer renderer;

			public Material material;

			public Color color;

			public Color resetColor;

			public Emission(Renderer renderer, Material material, Color color, Color resetColor)
			{
				this.renderer = renderer;
				this.material = material;
				this.color = color;
				this.resetColor = resetColor;
			}
		}

		private Rect windowRect;

		private LightUtl.LightItem[] lightItems;

		private CameraControl_Ver2 camCtrl;

		private ActionMap actionMap;

		public static void TogglePos()
		{
			Toggle(add: true, Vector2Int.CeilToInt(Event.current.mousePosition / GVar.RootCanvas.scaleFactor));
		}

		public static void Toggle(bool add = true, Vector2Int? pos = null)
		{
			LightSettings componentInChildren = GVar.RootObj.GetComponentInChildren<LightSettings>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				pos = pos ?? new Vector2Int?(Vector2Int.zero);
				Utl.NewGameObject("LightSettings", GVar.RootObj.transform).AddComponent<LightSettings>().Initialize(pos.Value);
			}
		}

		private LightSettings()
		{
			windowRect = new Rect(50f, 100f, 540f, 800f);
			TCameraManager.Inst?.OnDestroyAsObservable().Subscribe(delegate
			{
				Toggle(add: false);
			}).AddTo(this);
		}

		public LightSettings Initialize(Vector2Int pos)
		{
			windowRect.position = pos;
			return this;
		}

		private void Start()
		{
			if (ConfigManager.Config.privateUse)
			{
				Hooks.CameraControl_Ver2_LateUpdate_Prefix_Deter_Counter++;
			}
			camCtrl = Camera.main.GetComponent<CameraControl_Ver2>();
			actionMap = Scene.GetRootComponent<ActionMap>("HProc");
			lightItems = LightUtl.LightItems();
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Light Settings");
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}).AddTo(this);
			int mode = 0;
			if (ConfigManager.Config.privateUse)
			{
				genericWindow.OnMainActionAsObservable.Subscribe(delegate
				{
					int num = GUILayout.Toolbar(mode, new string[2] { "Light Settings", "Info" }, GUI.skin.button, GUI.ToolbarButtonSize.FitToContents);
					if (mode != num)
					{
						mode = num;
					}
					UIUtl.HorizontalLine();
				}).AddTo(this);
			}
			MainPanel(genericWindow.OnMainActionAsObservable.Where((Rect _) => mode == 0));
			if (ConfigManager.Config.privateUse)
			{
				InfoPanel(genericWindow.OnMainActionAsObservable.Where((Rect _) => 1 == mode));
			}
			if (ConfigManager.Config.privateUse)
			{
				this.OnKeyDownAsObservable(KeyCode.UpArrow).Merge(this.OnKeyDownAsObservable(KeyCode.DownArrow)).Subscribe(delegate
				{
					float delta = 0.05f * (Input.GetKeyDown(KeyCode.UpArrow) ? 1f : (-1f));
					LightUtl.DeltaAmbientIntensity(delta);
					DeltaEmissionColor(delta);
					LightUtl.DeltaLightIntensity(lightItems, delta, Def.Layer.Map);
				})
					.AddTo(this);
			}
		}

		private void OnDestroy()
		{
			if (ConfigManager.Config.privateUse)
			{
				Hooks.CameraControl_Ver2_LateUpdate_Prefix_Deter_Counter--;
			}
		}

		private void MainPanel(IObservable<Rect> stream)
		{
			LightUtl.LightItem[] mapLightArray = (from li in lightItems
				where li.Valid && li.CullingMaskStat(Def.Layer.Map)
				orderby li.light.intensity descending
				select li).ToArray();
			LightUtl.LightItem[] charaLightArray = (from li in lightItems
				where li.Valid && li.CullingMaskStat(Def.Layer.Chara)
				orderby li.light.intensity descending
				select li).ToArray();
			LightUtl.LightItem[] otherLightArray = (from li in lightItems.Except(charaLightArray).Except(mapLightArray)
				orderby li.light.intensity descending
				select li).ToArray();
			LightUtl.LightItem[] mapDirectionalLightArray = mapLightArray.Where((LightUtl.LightItem l) => !new LightType[2]
			{
				LightType.Point,
				LightType.Spot
			}.Contains(l.light.type)).ToArray();
			LightUtl.LightItem[] mapPointLightArray = mapLightArray.Where((LightUtl.LightItem l) => new LightType[2]
			{
				LightType.Point,
				LightType.Spot
			}.Contains(l.light.type)).ToArray();
			ReactiveProperty<float> allDelta = new ReactiveProperty<float>(0f);
			ReactiveProperty<int> allHalfButton = new ReactiveProperty<int>(0);
			ReactiveProperty<int> allResetButton = new ReactiveProperty<int>(0);
			ReactiveProperty<float> reactiveProperty = new ReactiveProperty<float>(0f);
			new ReactiveProperty<int>(0);
			new ReactiveProperty<int>(0);
			ReactiveProperty<float> ambientDelta = new ReactiveProperty<float>(0f);
			ReactiveProperty<int> ambientHalfButton = new ReactiveProperty<int>(0);
			ReactiveProperty<int> ambientResetButton = new ReactiveProperty<int>(0);
			ReactiveProperty<float> emissionDelta = new ReactiveProperty<float>(0f);
			ReactiveProperty<int> emissionHalfButton = new ReactiveProperty<int>(0);
			ReactiveProperty<int> emissionResetButton = new ReactiveProperty<int>(0);
			stream.Subscribe(delegate
			{
				using (new GUILayout.HorizontalScope())
				{
					if (ConfigManager.Config.privateUse)
					{
						if (0 < UIUtl.Button(false, "FaceLight"))
						{
							FaceLight.Toggle();
						}
						else
						{
							FaceLight inst = FaceLight.Inst;
							if (null != inst)
							{
								UIUtl.SpaceEM();
								UIUtl.Label(false, $"{inst.Intensity:0.0}");
								UIUtl.SpaceEM();
								float num = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
								if (0f != num)
								{
									inst.Intensity += num;
								}
							}
						}
						UIUtl.SpaceEM(2);
						if (1 == UIUtl.Button(false, "Adjust"))
						{
							ambientDelta.Value += -0.25f;
							emissionDelta.Value += -0.25f;
							LightUtl.RatioLightIntensity(mapLightArray);
						}
					}
					UIUtl.Label(false, "", "All: ");
					allDelta.Value = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					UIUtl.SpaceEM(2);
					allHalfButton.Value = UIUtl.Button(false, "/2", "*2");
					UIUtl.SpaceEM(2);
					allResetButton.Value = UIUtl.Button(false, "Reset");
				}
			}).AddTo(this);
			if (ConfigManager.Config.privateUse)
			{
				float offset = 10f;
				float width = 0f;
				stream.Where((Rect _) => null != actionMap && null != actionMap.sunLightInfo).Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					int num = UIUtl.ArrayToggle(Utl.EnumToArray<Cycle.Type>(), (int)actionMap.nowCycle, 4);
					if (actionMap.nowCycle != (Cycle.Type)num)
					{
						actionMap.nowCycle = (Cycle.Type)num;
						actionMap.SetCycleToSunLight();
					}
					SunLightInfo.Info.Type type = ActionMap.CycleToType(actionMap.nowCycle);
					int num2 = Array.FindIndex(actionMap.sunLightInfo.infos, (SunLightInfo.Info info2) => type == info2.type);
					if (-1 < num2)
					{
						if (0f == width)
						{
							width = GUI.skin.label.CalcSize("0.0").x + offset;
						}
						SunLightInfo.Info info = actionMap.sunLightInfo.infos[num2];
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.Label(false, $"Type: {type}");
							UIUtl.SpaceEM(2);
							UIUtl.Label(false, width, $"{info.intensity:0.0}");
							float num3 = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
							if (0f != num3)
							{
								info.intensity += num3;
								info.SetLight(actionMap.sunLightInfo.targetLight);
							}
							if (null != Camera.main.GetComponent<SunShafts>())
							{
								UIUtl.SpaceEM(2);
								UIUtl.Label(false, width, $"{info.sunShaftIntensity:0.0}");
								float num4 = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
								if (0f != num4)
								{
									info.sunShaftIntensity += num4;
									info.SetSunShafts(Camera.main.GetComponent<SunShafts>());
								}
							}
							if (null != Camera.main.GetComponent<BloomAndFlares>())
							{
								UIUtl.SpaceEM(2);
								UIUtl.Label(false, width, $"{info.bafBloomIntensity:0.0}");
								float num5 = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
								if (0f != num5)
								{
									info.bafBloomIntensity += num5;
									info.SetBloomAndFlares(Camera.main.GetComponent<BloomAndFlares>());
								}
							}
							if (null != Camera.main.GetComponent<VignetteAndChromaticAberration>())
							{
								UIUtl.SpaceEM(2);
								UIUtl.Label(false, width, $"{info.vignetteIntensity:0.0}");
								float num6 = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
								if (0f != num6)
								{
									info.vignetteIntensity += num6;
									info.SetVignette(Camera.main.GetComponent<VignetteAndChromaticAberration>());
								}
							}
						}
					}
				}).AddTo(this);
				(from delta in ambientDelta.Merge(allDelta)
					where 0f != delta
					select delta).Subscribe(delegate(float delta)
				{
					LightUtl.DeltaAmbientIntensity(delta);
				}).AddTo(this);
				(from button in ambientHalfButton.Merge(allHalfButton)
					where 0 < button
					select button).Subscribe(delegate(int button)
				{
					LightUtl.RatioAmbientIntensity((1 == button) ? 0.5f : 2f);
				}).AddTo(this);
				(from button in ambientResetButton.Merge(allResetButton)
					where 0 < button
					select button).Subscribe(delegate
				{
					LightUtl.ResetAmbientIntensity();
				}).AddTo(this);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, $"ambientIntensity: {RenderSettings.ambientIntensity:0.0}, {RenderSettings.reflectionIntensity:0.0}");
						ambientDelta.Value = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
						UIUtl.SpaceEM();
						ambientHalfButton.Value = UIUtl.Button(false, "/2", "*2");
						if (null != TCameraManager.Inst)
						{
							UIUtl.SpaceEM();
							ambientResetButton.Value = UIUtl.Button(false, "Reset");
						}
					}
				}).AddTo(this);
			}
			(from delta in emissionDelta.Merge(allDelta)
				where 0f != delta
				select delta).Subscribe(delegate(float delta)
			{
				DeltaEmissionColor(delta);
			}).AddTo(this);
			(from button in emissionHalfButton.Merge(allHalfButton)
				where 0 < button
				select button).Subscribe(delegate(int button)
			{
				HalfEmissionColor(2 == button);
			}).AddTo(this);
			(from button in emissionResetButton.Merge(allResetButton)
				where 0 < button
				select button).Subscribe(delegate
			{
				LightUtl.ResetEmissionColor();
			}).AddTo(this);
			stream.Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, "Emission Color:");
					emissionDelta.Value = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					UIUtl.SpaceEM();
					emissionHalfButton.Value = UIUtl.Button(false, "/2", "*2");
					if (null != TCameraManager.Inst)
					{
						UIUtl.SpaceEM();
						emissionResetButton.Value = UIUtl.Button(false, "Reset");
					}
				}
			}).AddTo(this);
			ReactiveProperty<float> mapDirectionalLightDelta = new ReactiveProperty<float>(0f);
			mapDirectionalLightDelta.Merge(reactiveProperty, allDelta).Subscribe(delegate(float delta)
			{
				LightUtl.DeltaLightIntensity(mapDirectionalLightArray, delta);
			}).AddTo(this);
			ReactiveProperty<int> mapDirectionalLightHalfButton = new ReactiveProperty<int>(0);
			(from button in mapDirectionalLightHalfButton.Merge(allHalfButton)
				where 0 < button
				select button).Subscribe(delegate(int button)
			{
				LightUtl.RatioLightIntensity(mapDirectionalLightArray, (1 == button) ? 0.5f : 2f);
			}).AddTo(this);
			ReactiveProperty<int> mapDirectionalLightResetButton = new ReactiveProperty<int>(0);
			(from button in mapDirectionalLightResetButton.Merge(allResetButton)
				where 0 < button
				select button).Subscribe(delegate
			{
				LightUtl.ResetLightIntensity(mapDirectionalLightArray);
			}).AddTo(this);
			ReactiveProperty<float> mapPointLightDelta = new ReactiveProperty<float>(0f);
			mapPointLightDelta.Merge(reactiveProperty, allDelta).Subscribe(delegate(float delta)
			{
				LightUtl.DeltaLightIntensity(mapPointLightArray, delta);
			}).AddTo(this);
			ReactiveProperty<int> mapPointLightHalfButton = new ReactiveProperty<int>(0);
			(from button in mapPointLightHalfButton.Merge(allHalfButton)
				where 0 < button
				select button).Subscribe(delegate(int button)
			{
				LightUtl.RatioLightIntensity(mapPointLightArray, (1 == button) ? 0.5f : 2f);
			}).AddTo(this);
			ReactiveProperty<int> mapPointLightResetButton = new ReactiveProperty<int>(0);
			(from button in mapPointLightResetButton.Merge(allResetButton)
				where 0 < button
				select button).Subscribe(delegate
			{
				LightUtl.ResetLightIntensity(mapPointLightArray);
			}).AddTo(this);
			ReactiveProperty<float> otherLightDelta = new ReactiveProperty<float>(0f);
			(from delta in otherLightDelta.Merge(reactiveProperty, allDelta)
				where 0f != delta
				select delta).Subscribe(delegate(float delta)
			{
				LightUtl.DeltaLightIntensity(otherLightArray, delta);
			}).AddTo(this);
			ReactiveProperty<int> otherLightHalfButton = new ReactiveProperty<int>(0);
			(from button in otherLightHalfButton.Merge(allHalfButton)
				where 0 < button
				select button).Subscribe(delegate(int button)
			{
				LightUtl.RatioLightIntensity(otherLightArray, (1 == button) ? 0.5f : 2f);
			}).AddTo(this);
			ReactiveProperty<int> otherLightResetButton = new ReactiveProperty<int>(0);
			(from _ in otherLightResetButton.Merge(allResetButton)
				where 0 < _
				where null != TCameraManager.Inst
				select _).Subscribe(delegate
			{
				LightUtl.ResetLightIntensity(otherLightArray);
			}).AddTo(this);
			float[] widthArray = null;
			stream.Where((Rect _) => widthArray == null).Take(1).Subscribe(delegate
			{
				widthArray = new float[4]
				{
					Mathf.Max(lightItems.Select((LightUtl.LightItem item) => UIUtl.Style.CheckBoxStyle.CalcSize(item.name).x).ToArray()),
					GUI.skin.label.CalcSize($"{LightType.Directional}").x,
					UIUtl.Style.LabelStyleR.CalcSize("Intensity: ").x,
					UIUtl.Style.LabelStyleR.CalcSize("Intensity: 00.0").x
				};
				widthArray = widthArray.Select((float w) => w + 5f).ToArray();
			})
				.AddTo(this);
			(from _ in stream
				where widthArray != null
				where null != TCameraManager.Inst
				select _).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, "Chara Light:");
					float num = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					if (0f != num)
					{
						LightUtl.DeltaLightIntensity(charaLightArray, num);
					}
					UIUtl.SpaceEM();
					if (null != TCameraManager.Inst && 1 == UIUtl.Button(false, "Reset"))
					{
						LightUtl.ResetLightIntensity(charaLightArray);
					}
				}
				UIUtl.HorizontalLine();
				Array.ForEach(charaLightArray, delegate(LightUtl.LightItem item)
				{
					ShowLightItemRow(item);
				});
			}).AddTo(this);
			stream.Where((Rect _) => widthArray != null && mapPointLightArray.Length != 0).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, "Map Light(Point, Spot):");
					mapPointLightDelta.Value = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					UIUtl.SpaceEM();
					mapPointLightHalfButton.Value = UIUtl.Button(false, "/2", "*2");
					if (null != TCameraManager.Inst)
					{
						UIUtl.SpaceEM();
						mapPointLightResetButton.Value = UIUtl.Button(false, "Reset");
					}
					UIUtl.SpaceEM();
					int button = UIUtl.Button(false, "ON", "OFF");
					if (0 < button)
					{
						Array.ForEach(mapPointLightArray, delegate(LightUtl.LightItem item)
						{
							item.light.enabled = 1 == button;
						});
					}
				}
				UIUtl.HorizontalLine();
				Array.ForEach(mapPointLightArray, delegate(LightUtl.LightItem item)
				{
					ShowLightItemRow(item);
				});
			}).AddTo(this);
			stream.Where((Rect _) => widthArray != null && mapDirectionalLightArray.Length != 0).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, "Map Light(Directional):");
					mapDirectionalLightDelta.Value = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					UIUtl.SpaceEM();
					mapDirectionalLightHalfButton.Value = UIUtl.Button(false, "/2", "*2");
					if (null != TCameraManager.Inst)
					{
						UIUtl.SpaceEM();
						mapDirectionalLightResetButton.Value = UIUtl.Button(false, "Reset");
					}
				}
				UIUtl.HorizontalLine();
				Array.ForEach(mapDirectionalLightArray, delegate(LightUtl.LightItem item)
				{
					ShowLightItemRow(item);
				});
			}).AddTo(this);
			stream.Where((Rect _) => widthArray != null && otherLightArray.Length != 0).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, "Map Light(Other):");
					otherLightDelta.Value = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					UIUtl.SpaceEM();
					otherLightHalfButton.Value = UIUtl.Button(false, "/2", "*2");
					if (null != TCameraManager.Inst)
					{
						UIUtl.SpaceEM();
						otherLightResetButton.Value = UIUtl.Button(false, "Reset");
					}
				}
				UIUtl.HorizontalLine();
				Array.ForEach(otherLightArray, delegate(LightUtl.LightItem item)
				{
					ShowLightItemRow(item);
				});
			}).AddTo(this);
			void ShowLightItemRow(LightUtl.LightItem item)
			{
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.SpaceEM(2);
					item.light.enabled = UIUtl.CheckBox(item.light.enabled, widthArray[0] + 5f, " " + item.name);
					UIUtl.Label(false, widthArray[1], $"{item.light.type}");
					if (ConfigManager.Config.privateUse)
					{
						UIUtl.Label(false, $"{(item.CullingMaskStat(Def.Layer.Chara) ? 1 : 0)}{(item.CullingMaskStat(Def.Layer.Map) ? 1 : 0)}");
					}
					UIUtl.Label(false, widthArray[3], $"Intensity: {item.light.intensity:0.0}");
					item.light.intensity += UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
					UIUtl.SpaceEM();
					int num = UIUtl.Button(false, "/2", "*2");
					if (0 < num)
					{
						item.light.intensity *= ((1 == num) ? 0.5f : 2f);
					}
					if (null != TCameraManager.Inst)
					{
						GUILayout.FlexibleSpace();
						if (1 == UIUtl.Button(false, "Reset"))
						{
							item.Reset();
						}
					}
				}
			}
		}

		private void InfoPanel(IObservable<Rect> stream)
		{
			stream.Subscribe(delegate
			{
				UIUtl.Label($"ambientMode : {RenderSettings.ambientMode}");
				UIUtl.Label($"ambientSkyColor : {RenderSettings.ambientSkyColor}");
				UIUtl.Label($"ambientEquatorColor : {RenderSettings.ambientEquatorColor}");
				UIUtl.Label($"ambientGroundColor : {RenderSettings.ambientGroundColor}");
				UIUtl.Label($"ambientLight : {RenderSettings.ambientLight}");
				UIUtl.Label($"ambientIntensity : {RenderSettings.ambientIntensity:0.0}");
				UIUtl.Label($"reflectionIntensity : {RenderSettings.reflectionIntensity:0.0}");
				UIUtl.Label($"defaultReflectionMode : {RenderSettings.defaultReflectionMode}");
				UIUtl.Label($"reflectionBounces   : {RenderSettings.reflectionBounces}");
			}).AddTo(this);
			Emission[] emissions = new Emission[0];
			if (null != actionMap?.mapRoot)
			{
				Renderer[] componentsInChildren = actionMap.mapRoot.GetComponentsInChildren<Renderer>(includeInactive: true);
				foreach (Renderer rd in componentsInChildren)
				{
					foreach (int item in Enumerable.Range(0, rd.materials.Length))
					{
						Material material = rd.materials[item];
						if (material.IsKeywordEnabled("_EMISSION") && material.HasProperty("_EmissionColor") && TCameraManager.Inst?.lightStatusStore != null)
						{
							LightStatusStore.LightStatus lightStatus = TCameraManager.Inst?.lightStatusStore?.Emissions.ToList().Find((LightStatusStore.LightStatus ls) => rd == ls.renderer);
							if (lightStatus != null && lightStatus.emissionColors.Length >= item)
							{
								emissions = emissions.Concat(new Emission[1]
								{
									new Emission(rd, material, material.GetColor("_EmissionColor"), lightStatus.emissionColors[item])
								}).ToArray();
							}
						}
					}
				}
			}
			Utl.LogOutput($"emissions: {emissions.Length}");
			if (emissions.Length != 0)
			{
				emissions = emissions.OrderByDescending((Emission emission) => HSV.ToHSV(emission.resetColor).V).ToArray();
			}
			stream.Where((Rect _) => emissions.Length != 0).Subscribe(delegate
			{
				UIUtl.HorizontalLine();
				UIUtl.Label("EmissionColor(V) :");
				foreach (int item2 in Enumerable.Range(0, emissions.Length))
				{
					Emission emission = emissions[item2];
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.SpaceEM(2);
						UIUtl.Label(false, $"{HSV.ToHSV(emission.color).V:0.0}");
						UIUtl.SpaceEM();
						float num2 = UIUtl.ButtonPlusMinusDelta(horizontal: false, 0.1f);
						if (0f != num2)
						{
							emission.color = UIParts.HSVControlV(emission.color, num2);
							emission.material.SetColor("_EmissionColor", emission.color);
						}
						UIUtl.SpaceEM();
						int num3 = UIUtl.Button(false, "/2", "*2");
						if (0 < num3)
						{
							float deltaV = HSV.ToHSV(emission.color).V * ((1 == num3) ? 0.5f : 2f) - HSV.ToHSV(emission.color).V;
							emission.color = UIParts.HSVControlV(emission.color, deltaV);
							emission.material.SetColor("_EmissionColor", emission.color);
						}
						UIUtl.SpaceEM();
						UIUtl.Label(false, "(" + Utl.FullPathTransform(emission.renderer.transform, 36) + ")");
						if (1 == UIUtl.Button(false, "", "Reset"))
						{
							emission.material.SetColor("_EmissionColor", emission.resetColor);
						}
					}
				}
			}).AddTo(this);
		}

		private void DeltaEmissionColor(float delta)
		{
			LightUtl.DeltaEmissionColor(actionMap, delta);
		}

		private void HalfEmissionColor(bool up = false)
		{
			LightUtl.RatioEmissionColor(actionMap, up ? 2f : 0.5f);
		}
	}
}
