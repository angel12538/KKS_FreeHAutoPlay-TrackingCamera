using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using ChaCustom;
using HarmonyLib;
using KKS_Common;
using UniRx;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public static class Hooks
	{
		private static Subject<Unit> m_HSceneProc_ChangeAnimator_PostFix_Subject = new Subject<Unit>();

		private static Subject<ChaUtl.ChaFileLoadParam> m_ChaFileControl_LoadFileLimited_Postfix_Subject = new Subject<ChaUtl.ChaFileLoadParam>();

		private static Subject<string> m_HActionBase_SetPlay_Postfix_Subject = new Subject<string>();

		public static int CameraControl_Ver2_LateUpdate_Prefix_Deter_Counter = 0;

		private static Subject<string> m_CvsExit_ExitScene_Prefix_Subject = new Subject<string>();

		public static int DisableKeyboardShortcutCounter = 0;

		private static Subject<ChaControl> m_ChaControl_ChangeCoordinateType_Postfix_Subject = new Subject<ChaControl>();

		private static Subject<ChaControl> m_ChaControl_ReloadOnlyClothes_Postfix_Subject = new Subject<ChaControl>();

		public static IObservable<Unit> HSceneProc_ChangeAnimator_PostFixAsObservable => m_HSceneProc_ChangeAnimator_PostFix_Subject;

		public static IObservable<ChaUtl.ChaFileLoadParam> ChaFileControl_LoadFileLimited_PostfixAsObservable => m_ChaFileControl_LoadFileLimited_Postfix_Subject;

		public static IObservable<string> HActionBase_SetPlay_PostfixAsObservable => m_HActionBase_SetPlay_Postfix_Subject;

		public static IObservable<string> CvsExit_ExitScene_PrefixAsObservable => m_CvsExit_ExitScene_Prefix_Subject;

		public static IObservable<ChaControl> ChaControl_ChangeCoordinateType_PostfixAsObservable => m_ChaControl_ChangeCoordinateType_Postfix_Subject;

		public static IObservable<ChaControl> ChaControl_ReloadOnlyClothes_PostfixAsObservable => m_ChaControl_ReloadOnlyClothes_Postfix_Subject;

		[HarmonyPostfix]
		[HarmonyPatch(typeof(HSceneProc), "ChangeAnimator")]
		private static void HSceneProc_ChangeAnimator_PostFix()
		{
			if (!(null == GVar.HFlag) && GVar.HFlag.nowAnimationInfo != null)
			{
				m_HSceneProc_ChangeAnimator_PostFix_Subject.OnNext(Unit.Default);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(ChaFileControl), "LoadFileLimited", new Type[]
		{
			typeof(string),
			typeof(byte),
			typeof(bool),
			typeof(bool),
			typeof(bool),
			typeof(bool),
			typeof(bool),
			typeof(bool)
		})]
		private static void ChaFileControl_LoadFileLimited_Postfix(ChaFileControl __instance, string filename, byte sex = byte.MaxValue, bool face = true, bool body = true, bool hair = true, bool parameter = true, bool coordinate = true, bool extension = true)
		{
			if (__instance != null && !string.IsNullOrEmpty(filename))
			{
				m_ChaFileControl_LoadFileLimited_Postfix_Subject.OnNext(new ChaUtl.ChaFileLoadParam(filename, sex, face, body, hair, parameter, coordinate, extension));
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(HActionBase), "SetPlay", new Type[]
		{
			typeof(string),
			typeof(bool)
		})]
		private static void HActionBase_SetPlay_Postfix(HActionBase __instance, string _nextAnimation)
		{
			if (__instance != null)
			{
				m_HActionBase_SetPlay_Postfix_Subject.OnNext(_nextAnimation);
			}
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(BaseCameraControl_Ver2), "InputKeyProc")]
		private static bool BaseCameraControl_Ver2_InputKeyProc_Prefix(CameraControl_Ver2 __instance)
		{
			if (null != __instance)
			{
				return 1 > CameraControl_Ver2_LateUpdate_Prefix_Deter_Counter;
			}
			return true;
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(CameraControl_Ver2), "OnTriggerEnter", new Type[] { typeof(Collider) })]
		private static bool CameraControl_Ver2_OnTriggerEnter_Prefix(CameraControl_Ver2 __instance, Collider other)
		{
			if (null == __instance)
			{
				return false;
			}
			if (null == other)
			{
				return false;
			}
			if (CameraCoverMap.ContainsAddedMapColliderArray(other) || (null != TCameraBase.Inst && TCameraBase.Inst.ContainsAddedMaleCollider(other)))
			{
				return false;
			}
			CleanUpListCollider(__instance, "OnTriggerEnter");
			return true;
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(CameraControl_Ver2), "OnTriggerStay", new Type[] { typeof(Collider) })]
		private static bool CameraControl_Ver2_OnTriggerStay_Prefix(CameraControl_Ver2 __instance, Collider other)
		{
			if (null == __instance)
			{
				return false;
			}
			if (null == other)
			{
				return false;
			}
			if (CameraCoverMap.ContainsAddedMapColliderArray(other) || (null != TCameraBase.Inst && TCameraBase.Inst.ContainsAddedMaleCollider(other)))
			{
				return false;
			}
			CleanUpListCollider(__instance, "OnTriggerStay");
			return true;
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(CameraControl_Ver2), "VanishProc")]
		private static bool CameraControl_Ver2_VanishProc_Prefix(CameraControl_Ver2 __instance)
		{
			if (null == __instance)
			{
				return false;
			}
			List<CameraControl_Ver2.VisibleObject> value = Traverse.Create(__instance).Field("lstMapVanish").GetValue<List<CameraControl_Ver2.VisibleObject>>();
			if (value != null)
			{
				int count = value.Count;
				value.RemoveAll((CameraControl_Ver2.VisibleObject item) => item == null);
				if (count != value.Count)
				{
					Utl.LogWarning($"Clean Up lstMapVanish(VanishProc): {count} => {value.Count}");
				}
			}
			CleanUpListCollider(__instance, "VanishProc");
			return true;
		}

		internal static void CleanUpListCollider(CameraControl_Ver2 instance, string procName = "")
		{
			if (null == instance)
			{
				return;
			}
			List<Collider> value = Traverse.Create(instance).Field("listCollider").GetValue<List<Collider>>();
			if (value != null)
			{
				int count = value.Count;
				value.RemoveAll((Collider item) => null == item);
				if (count != value.Count)
				{
					Utl.LogWarning(string.Format("Clean Up listCollider{0}: {1} => {2}", (!string.IsNullOrWhiteSpace(procName)) ? ("(" + procName + ")") : "", count, value.Count));
				}
			}
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(CvsExit), "ExitScene")]
		private static bool ChaCustom_CvsExit_ExitScene_Prefix(CvsExit __instance)
		{
			if (null != __instance)
			{
				m_CvsExit_ExitScene_Prefix_Subject.OnNext("ExitScene");
			}
			return true;
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(HSprite), "OnClickHSceneEnd")]
		private static bool HSprite_OnClickHSceneEnd_Prefix(HSprite __instance)
		{
			if (null != __instance)
			{
				m_CvsExit_ExitScene_Prefix_Subject.OnNext("OnClickHSceneEnd");
			}
			return true;
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(KeyboardShortcut), "IsDown")]
		[HarmonyPatch(typeof(KeyboardShortcut), "IsPressed")]
		[HarmonyPatch(typeof(KeyboardShortcut), "IsDown")]
		private static bool KeyboardShortcut_Prefix(KeyboardShortcut __instance)
		{
			if (0 < DisableKeyboardShortcutCounter)
			{
				KeyCode mainKey = __instance.MainKey;
				if (mainKey == KeyCode.Alpha0 || (uint)(mainKey - 106) <= 1u || (uint)(mainKey - 110) <= 2u)
				{
					return false;
				}
			}
			return true;
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(ChaControl), "ChangeCoordinateType", new Type[]
		{
			typeof(ChaFileDefine.CoordinateType),
			typeof(bool)
		})]
		private static void ChaControl_ChangeCoordinateType_Postfix(ChaControl __instance)
		{
			if (!(null == __instance))
			{
				m_ChaControl_ChangeCoordinateType_Postfix_Subject.OnNext(__instance);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(ChaControl), "Reload", new Type[]
		{
			typeof(bool),
			typeof(bool),
			typeof(bool),
			typeof(bool)
		})]
		private static void ChaControl_ReloadOnlyClothes_Postfix(ChaControl __instance, bool noChangeClothes, bool noChangeHead, bool noChangeHair, bool noChangeBody)
		{
			if (!(null == __instance) && !noChangeClothes && noChangeHead && noChangeHair && noChangeBody)
			{
				m_ChaControl_ReloadOnlyClothes_Postfix_Subject.OnNext(__instance);
			}
		}
	}
}
