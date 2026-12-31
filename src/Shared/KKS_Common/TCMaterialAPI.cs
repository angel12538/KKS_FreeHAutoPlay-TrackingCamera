using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace KKS_Common
{
	public static class TCMaterialAPI
	{
		public enum ShaderPropertyType
		{
			Texture,
			Color,
			Float
		}

		public enum RendererProperties
		{
			Enabled,
			ShadowCastingMode,
			ReceiveShadows
		}

		public static HashSet<string> BodyParts = new HashSet<string>
		{
			"cf_O_tooth", "cf_O_canine", "cf_O_tang", "o_tang", "n_tang", "n_tang_silhouette", "cf_O_eyeline", "cf_O_eyeline_low", "cf_O_mayuge", "cf_Ohitomi_L",
			"cf_Ohitomi_R", "cf_Ohitomi_L02", "cf_Ohitomi_R02", "cf_O_noseline", "cf_O_namida_L", "cf_O_namida_M", "o_dankon", "o_gomu", "o_dan_f", "cf_O_namida_S",
			"cf_O_gag_eye_00", "cf_O_gag_eye_01", "cf_O_gag_eye_02", "o_shadowcaster", "o_shadowcaster_cm", "o_mnpa", "o_mnpb", "n_body_silhouette", "o_body_a", "cf_O_face"
		};

		public static List<Renderer> GetRendererList(GameObject gameObject)
		{
			List<Renderer> list = new List<Renderer>();
			if (gameObject == null)
			{
				return list;
			}
			if (gameObject.GetComponent<ChaControl>() != null)
			{
				_GetRendererList(gameObject, list);
			}
			else
			{
				list = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true).ToList();
			}
			return list;
		}

		private static void _GetRendererList(GameObject gameObject, List<Renderer> rendList)
		{
			if (!(gameObject == null))
			{
				Renderer component = gameObject.GetComponent<Renderer>();
				if (component != null && BodyParts.Contains(component.NameFormatted()))
				{
					rendList.Add(component);
				}
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					_GetRendererList(gameObject.transform.GetChild(i).gameObject, rendList);
				}
			}
		}

		public static List<Material> GetMaterials(Renderer renderer)
		{
			if (BodyParts.Contains(renderer.NameFormatted()))
			{
				return renderer.sharedMaterials.Where((Material x) => x != null).ToList();
			}
			return renderer.materials.Where((Material x) => x != null).ToList();
		}

		private static List<Material> GetMaterials(GameObject gameObject, string materialName)
		{
			List<Material> list = new List<Material>();
			foreach (Renderer renderer in GetRendererList(gameObject))
			{
				Material[] array = ((!(gameObject.GetComponent<ChaControl>() == null)) ? renderer.sharedMaterials : renderer.materials);
				Material[] array2 = array;
				foreach (Material material in array2)
				{
					if (material.NameFormatted() == materialName)
					{
						list.Add(material);
					}
				}
			}
			return list;
		}

		public static bool SetFloat(ChaControl chaControl, string materialName, string propertyName, float value)
		{
			return SetFloat(chaControl.gameObject, materialName, propertyName, value);
		}

		public static bool SetFloat(GameObject gameObject, string materialName, string propertyName, float value)
		{
			bool result = false;
			foreach (Material material in GetMaterials(gameObject, materialName))
			{
				if (SetFloat(material, propertyName, value))
				{
					result = true;
				}
			}
			return result;
		}

		public static bool SetFloat(Material material, string propertyName, float value)
		{
			if (material.HasProperty("_" + propertyName))
			{
				material.SetFloat("_" + propertyName, value);
				return true;
			}
			return false;
		}

		public static bool SetColor(ChaControl chaControl, string materialName, string propertyName, string value)
		{
			return SetColor(chaControl.gameObject, materialName, propertyName, value.ToColor());
		}

		public static bool SetColor(ChaControl chaControl, string materialName, string propertyName, Color value)
		{
			return SetColor(chaControl.gameObject, materialName, propertyName, value);
		}

		public static bool SetColor(GameObject gameObject, string materialName, string propertyName, string value)
		{
			return SetColor(gameObject, materialName, propertyName, value.ToColor());
		}

		public static bool SetColor(GameObject gameObject, string materialName, string propertyName, Color value)
		{
			bool result = false;
			foreach (Material material in GetMaterials(gameObject, materialName))
			{
				if (SetColor(material, propertyName, value))
				{
					result = true;
				}
			}
			return result;
		}

		public static bool SetColor(Material material, string propertyName, Color value)
		{
			if (material.HasProperty("_" + propertyName))
			{
				material.SetColor("_" + propertyName, value);
				return true;
			}
			return false;
		}

		public static Color GetColor(Material material, string propertyName)
		{
			if (material.HasProperty("_" + propertyName))
			{
				return material.GetColor("_" + propertyName);
			}
			return Color.white;
		}

		public static bool SetRendererProperty(ChaControl chaControl, string rendererName, RendererProperties propertyName, string value)
		{
			return SetRendererProperty(chaControl.gameObject, rendererName, propertyName, int.Parse(value));
		}

		public static bool SetRendererProperty(ChaControl chaControl, string rendererName, RendererProperties propertyName, int value)
		{
			return SetRendererProperty(chaControl.gameObject, rendererName, propertyName, value);
		}

		public static bool SetRendererProperty(GameObject gameObject, string rendererName, RendererProperties propertyName, string value)
		{
			return SetRendererProperty(gameObject, rendererName, propertyName, int.Parse(value));
		}

		public static bool SetRendererProperty(GameObject gameObject, string rendererName, RendererProperties propertyName, int value)
		{
			switch (propertyName)
			{
			case RendererProperties.Enabled:
				return SetRendererEnabled(gameObject, rendererName, value == 1);
			case RendererProperties.ShadowCastingMode:
				return SetRendererShadowCastingMode(gameObject, rendererName, (ShadowCastingMode)value);
			case RendererProperties.ReceiveShadows:
				return SetRendererReceiveShadows(gameObject, rendererName, value == 1);
			default:
				return false;
			}
		}

		public static bool SetRendererEnabled(ChaControl chaControl, string rendererName, bool value)
		{
			return SetRendererEnabled(chaControl.gameObject, rendererName, value);
		}

		public static bool SetRendererEnabled(GameObject gameObject, string rendererName, bool value)
		{
			bool result = false;
			foreach (Renderer renderer in GetRendererList(gameObject))
			{
				if (renderer.NameFormatted() == rendererName)
				{
					renderer.enabled = value;
					result = true;
				}
			}
			return result;
		}

		public static bool SetRendererShadowCastingMode(ChaControl chaControl, string rendererName, ShadowCastingMode value)
		{
			return SetRendererShadowCastingMode(chaControl.gameObject, rendererName, value);
		}

		public static bool SetRendererShadowCastingMode(GameObject gameObject, string rendererName, ShadowCastingMode value)
		{
			bool result = false;
			foreach (Renderer renderer in GetRendererList(gameObject))
			{
				if (renderer.NameFormatted() == rendererName)
				{
					renderer.shadowCastingMode = value;
					result = true;
				}
			}
			return result;
		}

		public static bool SetRendererReceiveShadows(ChaControl chaControl, string rendererName, bool value)
		{
			return SetRendererReceiveShadows(chaControl.gameObject, rendererName, value);
		}

		public static bool SetRendererReceiveShadows(GameObject gameObject, string rendererName, bool value)
		{
			bool result = false;
			foreach (Renderer renderer in GetRendererList(gameObject))
			{
				if (renderer.NameFormatted() == rendererName)
				{
					renderer.receiveShadows = value;
					result = true;
				}
			}
			return result;
		}

		public static bool SetTexture(ChaControl chaControl, string materialName, string propertyName, Texture2D value)
		{
			return SetTexture(chaControl.gameObject, materialName, propertyName, value);
		}

		public static bool SetTexture(GameObject gameObject, string materialName, string propertyName, Texture2D value)
		{
			bool result = false;
			foreach (Material material in GetMaterials(gameObject, materialName))
			{
				if (material.HasProperty("_" + propertyName))
				{
					TextureWrapMode? textureWrapMode = material.GetTexture("_" + propertyName)?.wrapMode;
					if (textureWrapMode.HasValue)
					{
						value.wrapMode = textureWrapMode.Value;
					}
					material.SetTexture("_" + propertyName, value);
					result = true;
				}
			}
			return result;
		}

		public static bool SetTextureOffset(ChaControl chaControl, string materialName, string propertyName, Vector2? value)
		{
			if (value.HasValue)
			{
				return SetTextureOffset(chaControl.gameObject, materialName, propertyName, value.Value);
			}
			return false;
		}

		public static bool SetTextureOffset(GameObject gameObject, string materialName, string propertyName, Vector2? value)
		{
			if (!value.HasValue)
			{
				return false;
			}
			bool result = false;
			foreach (Material material in GetMaterials(gameObject, materialName))
			{
				if (material.HasProperty("_" + propertyName))
				{
					material.SetTextureOffset("_" + propertyName, value.Value);
					result = true;
				}
			}
			return result;
		}

		public static bool SetTextureScale(ChaControl chaControl, string materialName, string propertyName, Vector2? value)
		{
			if (value.HasValue)
			{
				return SetTextureScale(chaControl.gameObject, materialName, propertyName, value.Value);
			}
			return false;
		}

		public static bool SetTextureScale(GameObject gameObject, string materialName, string propertyName, Vector2? value)
		{
			if (!value.HasValue)
			{
				return false;
			}
			bool result = false;
			foreach (Material material in GetMaterials(gameObject, materialName))
			{
				if (material.HasProperty("_" + propertyName))
				{
					material.SetTextureScale("_" + propertyName, value.Value);
					result = true;
				}
			}
			return result;
		}

		public static bool SetRenderQueue(ChaControl chaControl, string materialName, int? value)
		{
			return SetRenderQueue(chaControl.gameObject, materialName, value);
		}

		public static bool SetRenderQueue(GameObject gameObject, string materialName, int? value)
		{
			bool result = false;
			if (!value.HasValue)
			{
				return false;
			}
			foreach (Material material in GetMaterials(gameObject, materialName))
			{
				material.renderQueue = value.Value;
				result = true;
			}
			return result;
		}

		public static string NameFormatted(this Material go)
		{
			return go?.name.Replace("(Instance)", "").Replace(" Instance", "").Trim();
		}

		public static string NameFormatted(this Renderer go)
		{
			return go?.name.Replace("(Instance)", "").Replace(" Instance", "").Trim();
		}

		public static Color ToColor(this string color)
		{
			string[] array = color.Split(',');
			if (color.Length >= 3 && float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
			{
				Color result4 = new Color(result, result2, result3);
				if (array.Length == 4 && float.TryParse(array[3], out var result5))
				{
					result4.a = result5;
				}
				return result4;
			}
			return Color.white;
		}

		public static float ToFloat(this string value)
		{
			return float.Parse(value);
		}
	}
}
