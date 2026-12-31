using System.ComponentModel;

namespace KKS_TrackingCamera
{
	public enum ActionMode
	{
		[Description("Auto Switching")]
		AutoSwitching,
		[Description("Auto Rotation")]
		AutoRotation,
		[Description("Show Marker")]
		ShowMarker,
		[Description("Camera Shake")]
		CameraShake
	}
}
