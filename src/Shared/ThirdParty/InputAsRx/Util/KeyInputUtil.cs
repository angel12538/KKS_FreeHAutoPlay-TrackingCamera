using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;

namespace InputAsRx.Util
{
	internal static class KeyInputUtil
	{
		internal enum InputType
		{
			GetKey,
			GetKeyDown,
			GetKeyUp,
			anyKey,
			anyKeyDown
		}

		private static readonly Dictionary<InputType, Func<KeyCode, bool>> inputTable = new Dictionary<InputType, Func<KeyCode, bool>>
		{
			{
				InputType.GetKey,
				Input.GetKey
			},
			{
				InputType.GetKeyDown,
				Input.GetKeyDown
			},
			{
				InputType.GetKeyUp,
				Input.GetKeyUp
			},
			{
				InputType.anyKey,
				(KeyCode _) => Input.anyKey
			},
			{
				InputType.anyKeyDown,
				(KeyCode _) => Input.anyKeyDown
			}
		};

		internal static IObservable<Unit> CreateSubject(InputType inputType, KeyCode keyCode = KeyCode.None)
		{
			return (from _ in Observable.EveryUpdate()
				where inputTable[inputType](keyCode)
				select _).AsUnitObservable();
		}
	}
}
