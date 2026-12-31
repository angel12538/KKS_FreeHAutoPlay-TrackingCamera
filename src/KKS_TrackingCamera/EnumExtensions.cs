using System.ComponentModel;

namespace KKS_TrackingCamera
{
	internal static class EnumExtensions
	{
		internal static string GetDescription(this ActionMode actionMode)
		{
			return ((DescriptionAttribute)actionMode.GetType().GetMember(actionMode.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0]).Description;
		}

		internal static string GetDescription(this TCamera.PresetType presetType)
		{
			return ((DescriptionAttribute)presetType.GetType().GetMember(presetType.ToString())[0].GetCustomAttributes(typeof(DescriptionAttribute), inherit: false)[0]).Description;
		}

		internal static bool Pov(this TCamera.PresetType type)
		{
			if (TCamera.PresetType.Pov_1 != type)
			{
				return TCamera.PresetType.Pov_1 == type;
			}
			return true;
		}
	}
}
