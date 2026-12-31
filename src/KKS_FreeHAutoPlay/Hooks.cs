using System;
using ChaCustom;
using HarmonyLib;
using KKS_Common;
using Manager;
using UniRx;
using UnityEngine;

namespace KKS_FreeHAutoPlay
{
	public static class Hooks
	{
		private static Subject<Unit> m_HSceneProc_ChangeAnimator_PostFix_Subject = new Subject<Unit>();

		private static Subject<FreeHCharaSelect> m_FreeHCharaSelect_Create_Postfix = new Subject<FreeHCharaSelect>();

		private static Subject<CustomFileListCtrl> m_CustomFileListCtrl_Create_Postfix = new Subject<CustomFileListCtrl>();

		private static Subject<CustomCharaFile> m_CustomCharaFile_Start_Postfix = new Subject<CustomCharaFile>();

		private static Subject<(int, HSprite)> m_HSprite_CreateMotionList_Postfix_Subject = new Subject<(int, HSprite)>();

		private static Subject<(BaseMap, MapSelectMenuScene)> m_MapSelectMenuScene_CreateFreeH_Postfix_Subject = new Subject<(BaseMap, MapSelectMenuScene)>();

		private static Subject<clothesFileControl> m_ClothesFileControl_Start_Postfix_Subject = new Subject<clothesFileControl>();

		private static Subject<CustomCoordinateFile> m_CustomCoordinateFile_Start_Postfix_Subject = new Subject<CustomCoordinateFile>();

		public static IObservable<Unit> HSceneProc_ChangeAnimator_PostFixAsObservable => m_HSceneProc_ChangeAnimator_PostFix_Subject;

		public static IObservable<FreeHCharaSelect> OnFreeHCharaSelect_Create_PostfixAsObservable => m_FreeHCharaSelect_Create_Postfix;

		public static IObservable<CustomFileListCtrl> OnCustomFileListCtrl_Create_PostfixAsObservable => m_CustomFileListCtrl_Create_Postfix;

		public static IObservable<CustomCharaFile> OnCustomCharaFile_Start_PostfixAsObservable => m_CustomCharaFile_Start_Postfix;

		public static IObservable<(int kind, HSprite hSprite)> OnHSprite_CreateMotionList_PostfixAsObservable => m_HSprite_CreateMotionList_Postfix_Subject;

		public static IObservable<(BaseMap baseMap, MapSelectMenuScene mapSelectMenuScene)> OnMapSelectMenuScene_CreateFreeH_PostfixAsObservable => m_MapSelectMenuScene_CreateFreeH_Postfix_Subject;

		public static IObservable<clothesFileControl> OnClothesFileControl_Start_PostfixAsObservable => m_ClothesFileControl_Start_Postfix_Subject;

		public static IObservable<CustomCoordinateFile> OnCustomCoordinateFile_Start_PostfixAsObservable => m_CustomCoordinateFile_Start_Postfix_Subject;

		[HarmonyPostfix]
		[HarmonyPatch(typeof(HSceneProc), "ChangeAnimator")]
		private static void HSceneProc_ChangeAnimator_PostFix()
		{
			if (null != GVar.HFlag && GVar.HFlag.nowAnimationInfo != null)
			{
				m_HSceneProc_ChangeAnimator_PostFix_Subject.OnNext(Unit.Default);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(HFlag), "FemaleGaugeUp", new Type[]
		{
			typeof(float),
			typeof(bool),
			typeof(bool)
		}, null)]
		private static void FemaleGaugeUp_PostFix(float _addPoint, bool _force, bool _isIdle = true)
		{
			FreeHAutoPlay.Inst?.Postfix_FemaleGaugeUp();
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(HFlag), "WaitSpeedProc", new Type[]
		{
			typeof(bool),
			typeof(AnimationCurve)
		}, null)]
		private static void WaitSpeedProc_PostFix(bool _isLock, AnimationCurve _curve)
		{
			FreeHAutoPlay.Inst?.ApplySpeed();
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(HSonyu), "Proc")]
		[HarmonyPatch(typeof(HSonyu), "Proc")]
		private static bool HSonyuPrefix()
		{
			return ForcePlaySpurt();
		}

		private static bool ForcePlaySpurt()
		{
			if (!FreeHAutoPlay.EnableHooks)
			{
				return true;
			}
			if (null != FreeHAutoPlay.Inst && CheckAnimatorStateInfo() && !Voice.IsPlay(GVar.HFlag.transVoiceMouth[0]))
			{
				Utl.LogOutput("Patch: ForcePlaySpurt");
				return !FreeHAutoPlay.Inst.ForcePlaySpurt();
			}
			return true;
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(H3PSonyu), "Proc")]
		[HarmonyPatch(typeof(H3PSonyu), "Proc")]
		private static bool H3PSonyuPrefix()
		{
			return ForcePlaySpurt();
		}

		private static bool CheckAnimatorStateInfo()
		{
			if (null == GVar.HFlag)
			{
				return false;
			}
			AnimatorStateInfo animatorStateInfo = GVar.HFlag.lstHeroine[0].chaCtrl.getAnimatorStateInfo(0);
			if (!animatorStateInfo.IsName("OLoop"))
			{
				return animatorStateInfo.IsName("A_OLoop");
			}
			return true;
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(FreeHCharaSelect), "Create", new Type[]
		{
			typeof(int),
			typeof(bool)
		})]
		private static void FreeHCharaSelect_Create_Postfix(int sex, bool recycle, ref FreeHCharaSelect __result)
		{
			if (1 == sex && m_FreeHCharaSelect_Create_Postfix.HasObservers && !(null == __result))
			{
				m_FreeHCharaSelect_Create_Postfix.OnNext(__result);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomFileListCtrl), "Create")]
		private static void CustomFileListCtrl_Create_Postfix(CustomFileListCtrl __instance)
		{
			if (m_CustomFileListCtrl_Create_Postfix.HasObservers && !(null == __instance))
			{
				m_CustomFileListCtrl_Create_Postfix.OnNext(__instance);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomCharaFile), "Start")]
		private static void CustomCharaFile_Start_Postfix(CustomCharaFile __instance)
		{
			if (m_CustomCharaFile_Start_Postfix.HasObservers && !(null == __instance))
			{
				m_CustomCharaFile_Start_Postfix.OnNext(__instance);
			}
		}

		[HarmonyPrefix]
		[HarmonyPatch(typeof(CustomFileListCtrl), "UpdateSort")]
		private static bool CustomFileListCtrl_UpdateSort_Prefix(CustomFileListCtrl __instance)
		{
			return FreeHAutoPlay.UpdateSort(__instance);
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(HSprite), "CreateMotionList", new Type[] { typeof(int) })]
		private static void HSprite_CreateMotionList_Postfix(int _kind, HSprite __instance)
		{
			if (!(null == __instance))
			{
				m_HSprite_CreateMotionList_Postfix_Subject.OnNext((_kind, __instance));
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(MapSelectMenuScene), "CreateFreeH", new Type[] { typeof(BaseMap) })]
		private static void MapSelectMenuScene_CreateFreeH_Postfix(BaseMap baseMap)
		{
			m_MapSelectMenuScene_CreateFreeH_Postfix_Subject.OnNext((baseMap, SingletonInitializer<MapSelectMenuScene>.instance));
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(clothesFileControl), "Start")]
		internal static void ClothesFileControl_Start_Postfix(clothesFileControl __instance)
		{
			if (!(null == __instance))
			{
				m_ClothesFileControl_Start_Postfix_Subject.OnNext(__instance);
			}
		}

		[HarmonyPostfix]
		[HarmonyPatch(typeof(CustomCoordinateFile), "Start")]
		internal static void CustomCoordinateFile_Start_Postfix(CustomCoordinateFile __instance)
		{
			if (!(null == __instance))
			{
				m_CustomCoordinateFile_Start_Postfix_Subject.OnNext(__instance);
			}
		}
	}
}
