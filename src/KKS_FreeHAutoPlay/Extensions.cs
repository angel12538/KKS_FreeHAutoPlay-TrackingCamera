using System.ComponentModel;

namespace KKS_FreeHAutoPlay
{
	internal static class Extensions
	{
		internal static string GetDescription(this FileListControlExtension.MapSortType sortType)
		{
			return ((DescriptionAttribute)sortType.GetType().GetMember(sortType.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0]).Description;
		}
	}
}
