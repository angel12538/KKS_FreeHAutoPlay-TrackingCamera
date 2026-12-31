using System;
using System.Linq;
using ActionGame;
using KKS_Common;
using Manager;
using UnityEngine;

namespace KKS_TrackingCamera
{
	internal static class LightUtl
	{
		public class LightItem
		{
			private bool enabled;

			public Light light { get; private set; }

			public string name { get; private set; }

			public float intensity { get; private set; }

			public bool Valid => null != light;

			public LightItem(Light light)
			{
				this.light = light;
				if (KKS_TrackingCamera.PLUGIN_NAME == light.transform.root.name)
				{
					TCamera componentInParent = light.gameObject.GetComponentInParent<TCamera>();
					if (null != componentInParent)
					{
						name = $"Tracking Camera {componentInParent.screenIndex}-{componentInParent.cameraIndex}";
					}
					else
					{
						switch (light.name)
						{
						case "KeyLight":
						case "FillLight":
						case "BackLight":
							name = light.name;
							break;
						default:
							name = light.transform.parent.name;
							break;
						}
					}
				}
				else
				{
					name = light.transform.parent.name;
				}
				enabled = light.enabled;
				intensity = light.intensity;
			}

			public void Reset()
			{
				if (Valid)
				{
					light.enabled = enabled;
					light.intensity = intensity;
				}
			}

			public void SetDefault(LightItem lightItem)
			{
				SetDefault(lightItem.enabled, lightItem.intensity);
			}

			public void SetDefault(bool enabled, float intensity)
			{
				this.enabled = enabled;
				this.intensity = intensity;
			}

			public bool CullingMaskStat(Def.Layer layer)
			{
				if (!(null != light))
				{
					return false;
				}
				return Utl.CullingMaskStat(light.cullingMask, layer);
			}
		}

		public static void DeltaLightIntensity(LightItem[] lightItems = null, float delta = 0f, Def.Layer layerMask = Def.Layer.Default)
		{
			if (0f == delta)
			{
				return;
			}
			if (lightItems == null)
			{
				lightItems = LightItems();
			}
			if (layerMask != Def.Layer.Default)
			{
				lightItems = lightItems.Where((LightItem item) => item.CullingMaskStat(layerMask)).ToArray();
			}
			lightItems.Select((LightItem item) => item.light).ToList().ForEach(delegate(Light light)
			{
				light.intensity += delta;
			});
		}

		public static void RatioLightIntensity(LightItem[] lightItems = null, float ratio = 0.75f, Def.Layer layerMask = Def.Layer.Default)
		{
			if (lightItems == null)
			{
				lightItems = LightItems();
			}
			if (layerMask != Def.Layer.Default)
			{
				lightItems = lightItems.Where((LightItem item) => item.CullingMaskStat(layerMask)).ToArray();
			}
			lightItems.Select((LightItem item) => item.light).ToList().ForEach(delegate(Light light)
			{
				light.intensity *= ratio;
			});
		}

		public static void ResetLightIntensity(LightItem[] lightItems = null, Def.Layer layerMask = Def.Layer.Default)
		{
			if (lightItems == null)
			{
				lightItems = LightItems();
			}
			if (layerMask != Def.Layer.Default)
			{
				lightItems = lightItems.Where((LightItem item) => item.CullingMaskStat(layerMask)).ToArray();
			}
			Light[] lights = lightItems.Select((LightItem li) => li.light).ToArray();
			if (lights != null && lights.Length != 0)
			{
				TCameraManager.Inst?.lightStatusStore?.Lights?.Where((LightStatusStore.LightStatus ls) => lights.Contains(ls.light)).ToList().ForEach(delegate(LightStatusStore.LightStatus ls)
				{
					ls.Restore();
				});
			}
		}

		public static void DeltaAmbientIntensity(float delta)
		{
			RenderSettings.ambientIntensity += delta;
			RenderSettings.reflectionIntensity += delta;
		}

		public static void RatioAmbientIntensity(float ratio)
		{
			RenderSettings.ambientIntensity *= ratio;
			RenderSettings.reflectionIntensity *= ratio;
		}

		public static void ResetAmbientIntensity()
		{
			if (TCameraManager.Inst?.lightStatusStore != null)
			{
				RenderSettings.ambientIntensity = TCameraManager.Inst.lightStatusStore.ambientIntensity;
				RenderSettings.reflectionIntensity = TCameraManager.Inst.lightStatusStore.reflectionIntensity;
			}
		}

		public static void DeltaEmissionColor(ActionMap actionMap = null, float delta = 0f)
		{
			if (0f == delta)
			{
				return;
			}
			if (null == actionMap)
			{
				actionMap = Scene.GetRootComponent<ActionMap>("HProc");
			}
			if (null == actionMap?.mapRoot)
			{
				return;
			}
			Renderer[] componentsInChildren = actionMap.mapRoot.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] materials = componentsInChildren[i].materials;
				foreach (Material material in materials)
				{
					if (material.IsKeywordEnabled("_EMISSION") && material.HasProperty("_EmissionColor"))
					{
						Color.RGBToHSV(material.GetColor("_EmissionColor"), out var H, out var S, out var V);
						material.SetColor("_EmissionColor", Color.HSVToRGB(H, S, Mathf.Clamp01(V + delta)));
					}
				}
			}
		}

		public static void RatioEmissionColor(ActionMap actionMap, float ratio)
		{
			if (null == actionMap?.mapRoot)
			{
				return;
			}
			Renderer[] componentsInChildren = actionMap.mapRoot.GetComponentsInChildren<Renderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] materials = componentsInChildren[i].materials;
				foreach (Material material in materials)
				{
					if (material.IsKeywordEnabled("_EMISSION") && material.HasProperty("_EmissionColor"))
					{
						Color.RGBToHSV(material.GetColor("_EmissionColor"), out var H, out var S, out var V);
						material.SetColor("_EmissionColor", Color.HSVToRGB(H, S, Mathf.Clamp01(V * ratio)));
					}
				}
			}
		}

		public static void ResetEmissionColor()
		{
			TCameraManager.Inst?.lightStatusStore?.Restore(1);
		}

		public static LightItem[] MapLightItems()
		{
			return (from li in LightItems()
				where li.Valid && li.CullingMaskStat(Def.Layer.Map)
				orderby li.light.intensity descending
				select li).ToArray();
		}

		public static LightItem[] LightItems()
		{
			LightItem[] array = (from light in (from com in Resources.FindObjectsOfTypeAll(typeof(Light))
					select com as Light into light
					where HideFlags.NotEditable != light.hideFlags && HideFlags.HideAndDontSave != light.hideFlags
					select light).Distinct()
				select new LightItem(light)).ToArray();
			Array.Sort(array, delegate(LightItem a, LightItem b)
			{
				int num = Utl.CullingMaskStat(b.light.cullingMask, 10).CompareTo(Utl.CullingMaskStat(a.light.cullingMask, 10));
				return (num != 0) ? num : Utl.FullPathTransform(a.light.transform).CompareTo(Utl.FullPathTransform(b.light.transform));
			});
			return array;
		}
	}
}
