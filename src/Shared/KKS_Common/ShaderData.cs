using UnityEngine;

namespace KKS_Common
{
	public class ShaderData
	{
		public string ShaderName;

		public Shader Shader;

		public int? RenderQueue;

		public ShaderData(string shaderName, string assetBundlePath = "", string renderQueue = "", string assetPath = "")
		{
			ShaderName = shaderName;
			int result;
			if (string.IsNullOrEmpty(renderQueue))
			{
				RenderQueue = null;
			}
			else if (int.TryParse(renderQueue, out result))
			{
				RenderQueue = result;
			}
			else
			{
				RenderQueue = null;
			}
			if (string.IsNullOrEmpty(assetBundlePath))
			{
				Shader = null;
				return;
			}
			if (string.IsNullOrEmpty(assetPath))
			{
				try
				{
					if (assetBundlePath.StartsWith("Resources."))
					{
						AssetBundle assetBundle = AssetBundle.LoadFromMemory(Resource.LoadEmbeddedResource("KK_Plugins." + assetBundlePath));
						Shader = assetBundle.LoadAsset<Shader>(shaderName);
						assetBundle.Unload(unloadAllLoadedObjects: false);
					}
					else
					{
						Shader = CommonLib.LoadAsset<Shader>(assetBundlePath, shaderName ?? "");
					}
					return;
				}
				catch
				{
					Shader = null;
					return;
				}
			}
			try
			{
				Renderer[] componentsInChildren;
				if (assetBundlePath.StartsWith("Resources."))
				{
					AssetBundle assetBundle2 = AssetBundle.LoadFromMemory(Resource.LoadEmbeddedResource("KK_Plugins." + assetBundlePath));
					Shader = assetBundle2.LoadAsset<Shader>(shaderName);
					GameObject gameObject = assetBundle2.LoadAsset<GameObject>(assetPath);
					componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						Material[] materials = componentsInChildren[i].materials;
						foreach (Material material in materials)
						{
							if (material.shader.name == ShaderName)
							{
								Shader = material.shader;
							}
						}
					}
					Object.Destroy(gameObject);
					assetBundle2.Unload(unloadAllLoadedObjects: false);
					return;
				}
				GameObject gameObject2 = CommonLib.LoadAsset<GameObject>(assetBundlePath, assetPath);
				componentsInChildren = gameObject2.GetComponentsInChildren<Renderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					Material[] materials = componentsInChildren[i].materials;
					foreach (Material material2 in materials)
					{
						if (material2.shader.name == ShaderName)
						{
							Shader = material2.shader;
						}
					}
				}
				Object.Destroy(gameObject2);
			}
			catch
			{
				Shader = null;
			}
		}
	}
}
