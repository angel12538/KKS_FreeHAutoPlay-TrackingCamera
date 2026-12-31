using System.Runtime.InteropServices;

namespace KKS_Common
{
	public static class NativeMethods
	{
		public const int INPUT_MOUSE = 0;

		public const int INPUT_KEYBOARD = 1;

		public const int INPUT_HARDWARE = 2;

		public const int MOUSEEVENTF_MOVE = 1;

		public const int MOUSEEVENTF_ABSOLUTE = 32768;

		public const int MOUSEEVENTF_LEFTDOWN = 2;

		public const int MOUSEEVENTF_LEFTUP = 4;

		public const int MOUSEEVENTF_RIGHTDOWN = 8;

		public const int MOUSEEVENTF_RIGHTUP = 16;

		public const int MOUSEEVENTF_MIDDLEDOWN = 32;

		public const int MOUSEEVENTF_MIDDLEUP = 64;

		public const int MOUSEEVENTF_WHEEL = 2048;

		public const int WHEEL_DELTA = 120;

		public const int KEYEVENTF_KEYDOWN = 0;

		public const int KEYEVENTF_KEYUP = 2;

		public const int KEYEVENTF_EXTENDEDKEY = 1;

		[DllImport("user32.dll")]
		public static extern void SendInput(int nInputs, ref INPUT pInputs, int cbsize);

		[DllImport("user32.dll", EntryPoint = "MapVirtualKeyA")]
		public static extern int MapVirtualKey(int wCode, int wMapType);
	}
}
