using System;
using System.IO;
using UnityEngine;

namespace KKS_Common
{
	public static class ConfigManager
	{
		private static Config config;

		public static Config Config => config;

		static ConfigManager()
		{
			config = default(Config);
			if (string.IsNullOrEmpty(config.maleShaderType))
			{
				config.maleShaderType = string.Empty;
			}
		}

		public static void Save()
		{
			Utl.WriteTextFile(Def.FILEPATH_CONFIG, JsonUtility.ToJson(config, prettyPrint: true));
		}

		public static void Load()
		{
			if (!File.Exists(Def.FILEPATH_CONFIG))
			{
				return;
			}
			try
			{
				using (FileStream stream = new FileStream(Def.FILEPATH_CONFIG, FileMode.Open))
				{
					using (StreamReader streamReader = new StreamReader(stream))
					{
						config = JsonUtility.FromJson<Config>(streamReader.ReadToEnd());
					}
				}
				if (string.IsNullOrEmpty(config.maleShaderType))
				{
					config.maleShaderType = string.Empty;
				}
			}
			catch (Exception)
			{
			}
		}

		public static void SetMaleShaderType(string shaderType)
		{
			config.maleShaderType = shaderType;
		}
	}
}
