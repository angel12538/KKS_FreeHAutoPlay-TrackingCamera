using System;
using System.Linq;
using ActionGame;
using KKS_Common;
using Manager;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class LightStatusStore
	{
		public class LightStatus
		{
			public enum Type
			{
				Light,
				Emission
			}

			public Type type { get; private set; }

			public Light light { get; private set; }

			public float intensity { get; private set; }

			public Renderer renderer { get; private set; }

			public Color[] emissionColors { get; private set; }

			public bool enabled { get; private set; }

			private LightStatus()
			{
				light = null;
				renderer = null;
				enabled = false;
				emissionColors = new Color[0];
				intensity = 0f;
			}

			public LightStatus(Light light)
				: this()
			{
				type = Type.Light;
				this.light = light;
				enabled = light.enabled;
				intensity = light.intensity;
			}

			public LightStatus(Renderer renderer)
				: this()
			{
				type = Type.Emission;
				this.renderer = renderer;
				enabled = renderer.enabled;
				Array.ForEach(renderer.materials, delegate(Material m)
				{
					emissionColors = emissionColors.Concat(new Color[1] { (m.HasProperty("_EmissionColor") && m.IsKeywordEnabled("_EMISSION")) ? m.GetColor("_EmissionColor") : Color.clear }).ToArray();
				});
			}

			public void Restore()
			{
				switch (type)
				{
				case Type.Light:
					if (!(null == light))
					{
						light.enabled = enabled;
						light.intensity = intensity;
					}
					break;
				case Type.Emission:
					if (null == renderer)
					{
						break;
					}
					{
						foreach (int item in Enumerable.Range(0, renderer.materials.Length))
						{
							if (renderer.materials[item].HasProperty("_EmissionColor") && emissionColors.Length >= item && renderer.materials[item].IsKeywordEnabled("_EMISSION") && Color.clear != emissionColors[item])
							{
								renderer.materials[item].SetColor("_EmissionColor", emissionColors[item]);
							}
						}
						break;
					}
				}
			}

			public override string ToString()
			{
				switch (type)
				{
				case Type.Light:
					return $"({type}, {enabled}, {intensity}, {light?.enabled}, {light.intensity}, {light.cullingMask}, {light?.GetFullPath()})";
				case Type.Emission:
					return $"{type}, {enabled}, {renderer.GetFullPath()}";
				default:
					return "error";
				}
			}
		}

		private LightStatus[] lightStatusArray;

		public float ambientIntensity { get; private set; }

		public float reflectionIntensity { get; private set; }

		public LightStatus[] Lights => lightStatusArray.Where((LightStatus ls) => ls.type == LightStatus.Type.Light).ToArray();

		public LightStatus[] Emissions => lightStatusArray.Where((LightStatus ls) => LightStatus.Type.Emission == ls.type).ToArray();

		public LightStatusStore()
		{
			ambientIntensity = RenderSettings.ambientIntensity;
			reflectionIntensity = RenderSettings.reflectionIntensity;
			lightStatusArray = (from light in (from com in Resources.FindObjectsOfTypeAll(typeof(Light))
					select com as Light into light
					where HideFlags.NotEditable != light.hideFlags && HideFlags.HideAndDontSave != light.hideFlags
					select light).Distinct()
				select new LightStatus(light)).ToArray();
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
					if (material.HasProperty("_EmissionColor") && material.IsKeywordEnabled("_EMISSION"))
					{
						break;
					}
				}
				lightStatusArray = lightStatusArray.Concat(new LightStatus[1]
				{
					new LightStatus(renderer)
				}).ToArray();
			}
		}

		public void Restore(int type = -1)
		{
			if (-1 < type)
			{
				Array.ForEach(lightStatusArray.Where((LightStatus ls) => type == (int)ls.type).ToArray(), delegate(LightStatus ls)
				{
					ls.Restore();
				});
			}
			else
			{
				Array.ForEach(lightStatusArray, delegate(LightStatus ls)
				{
					ls.Restore();
				});
			}
		}
	}
}
