using System;
using System.IO;
using System.Reflection;

namespace KKS_Common
{
	internal static class Resource
	{
		public static string Namespace { get; set; }

		public static byte[] DefaultResourceKOI => LoadEmbeddedResource(Namespace + ".Resources.DefaultResourcesKOI.unity3d");

		public static byte[] LoadEmbeddedResource(string resourceName)
		{
			try
			{
				using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
				{
					_ = new byte[16384];
					return ReadFully(input);
				}
			}
			catch (Exception)
			{
				Console.WriteLine("Error accessing resources (" + resourceName + ")");
				throw;
			}
		}

		public static byte[] ReadFully(Stream input)
		{
			byte[] array = new byte[16384];
			using (MemoryStream memoryStream = new MemoryStream())
			{
				int count;
				while ((count = input.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
				return memoryStream.ToArray();
			}
		}
	}
}
