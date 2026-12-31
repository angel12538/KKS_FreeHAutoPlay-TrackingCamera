using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ChaCustom;
using Cysharp.Threading.Tasks;
using KKS_Common;
using Localize.Translate;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KKS_TrackingCamera
{
	public class AdjustBody
	{
		private class CvsSelect<T> where T : MonoBehaviour
		{
			private T cvs;

			private CustomSelectKind kind;

			private CustomSelectInfo[] selectInfoArray;

			public bool valid { get; private set; }

			public T Cvs => cvs;

			public CvsSelect(string fieldName = null)
			{
				cvs = Singleton<CustomBase>.Instance.GetComponentInChildren<T>();
				if (null == cvs)
				{
					return;
				}
				if (!string.IsNullOrEmpty(fieldName))
				{
					kind = (CustomSelectKind)typeof(T).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cvs);
				}
				else
				{
					kind = cvs.GetComponentInChildren<CustomSelectKind>();
				}
				if (null == kind)
				{
					return;
				}
				CustomSelectListCtrl componentInChildren = cvs.GetComponentInChildren<CustomSelectListCtrl>(includeInactive: true);
				if (!(null == componentInChildren))
				{
					List<CustomSelectInfo> list = (List<CustomSelectInfo>)typeof(CustomSelectListCtrl).GetField("lstSelectInfo", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(componentInChildren);
					if (list != null)
					{
						selectInfoArray = list.ToArray();
						valid = true;
					}
				}
			}

			public string Name(int index)
			{
				if (!valid)
				{
					return string.Empty;
				}
				string text = Array.Find(selectInfoArray, (CustomSelectInfo si) => index == si.index)?.name;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
				return string.Empty;
			}

			public int Index(string name)
			{
				if (!valid)
				{
					return -1;
				}
				if (string.IsNullOrEmpty(name))
				{
					return -1;
				}
				return Array.Find(selectInfoArray, (CustomSelectInfo si) => name == si.name)?.index ?? (-1);
			}

			public bool Select(string name)
			{
				if (!valid)
				{
					return false;
				}
				int num = Index(name);
				if (0 > num)
				{
					return false;
				}
				if (null == kind)
				{
					return false;
				}
				kind.OnSelect(num);
				return true;
			}
		}

		public enum TopMenu
		{
			tglFace,
			tglBody,
			tglHair,
			tglCoordinate,
			tglAccessories,
			tglParameter,
			tglSystem,
			tgl_BGM
		}

		public enum SystemMenu
		{
			tglLoadChara,
			tglSaveChara
		}

		public enum BodyMenu
		{
			tglAll,
			tglBreast,
			tglUnderhair,
			tglShape
		}

		public static async UniTask<bool> AdjustAll(CustomFileInfoComponent cfi)
		{
			if (!SelectTopMenu(TopMenu.tglBody))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			await AdjustBodyShapeAll();
			(string bust, string personality, string nipKind, string underhairKind) option = FilenameOption(cfi.info.FileName);
			if (!string.IsNullOrEmpty(option.nipKind) && "Y" == option.nipKind && !(await ChangeNipKind()))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(option.underhairKind) && "Y" == option.underhairKind && !(await ChangeUnderhairKind()))
			{
				return false;
			}
			return true;
		}

		public static async UniTask<bool> AdjustBodyShapeAll()
		{
			if (!SelectTopMenu(TopMenu.tglBody))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			if (!ToggleBodyMenu(BodyMenu.tglShape))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			CvsBodyShapeAll componentInChildren = Singleton<CustomBase>.Instance.GetComponentInChildren<CvsBodyShapeAll>();
			if (null == componentInChildren)
			{
				return false;
			}
			int[] array = (int[])typeof(CvsBodyShapeAll).GetField("arrIndex", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(componentInChildren);
			if (array == null)
			{
				return false;
			}
			ChaFileControl chaFileControl = new ChaFileControl();
			string path = "custom/presets_f_00.unity3d";
			Localize.Translate.Manager.DefaultData.GetBundlePath(ref path);
			string assetName = "ill_Default_Female";
			chaFileControl.LoadFromAssetBundle(path, assetName);
			float[] shapeValueBody = chaFileControl.custom.body.shapeValueBody;
			Utl.LogOutput("shapeValueBody; " + ((shapeValueBody != null) ? shapeValueBody.Length.ToString() : "null"));
			Array.ForEach(array, delegate(int index)
			{
				float num = shapeValueBody[index];
				Singleton<CustomBase>.Instance.chaCtrl.GetShapeBodyValue(index);
				Utl.LogOutput($"{index}, {ChaFileDefine.cf_bodyshapename[index]}, {num}");
			});
			await UniTask.DelayFrame(1);
			return true;
		}

		public static void AdjustDefaultBodyShapeValue(ChaControl chaCtrl)
		{
			ChaFileControl chaFileControl = new ChaFileControl();
			string path = "custom/presets_f_00.unity3d";
			Localize.Translate.Manager.DefaultData.GetBundlePath(ref path);
			string assetName = "ill_Default_Female";
			chaFileControl.LoadFromAssetBundle(path, assetName);
			float[] array = chaFileControl?.custom?.body?.shapeValueBody;
			if (array == null)
			{
				return;
			}
			string[] source = new string[2] { "身長", "頭サイズ" };
			foreach (int item in Enumerable.Range(0, array.Length))
			{
				if (!source.Contains(ChaFileDefine.cf_bodyshapename[item]))
				{
					float shapeBodyValue = chaCtrl.GetShapeBodyValue(item);
					float num = array[item] - shapeBodyValue;
					if (0f != num)
					{
						chaCtrl.SetShapeBodyValue(item, array[item]);
						Utl.LogOutput(string.Format("{0}, {1}, {2} -> {3}, {4}", item, ChaFileDefine.cf_bodyshapename[item], shapeBodyValue.ToString("0.00"), array[item].ToString("0.00"), num));
					}
				}
			}
		}

		public static async UniTask<bool> Save()
		{
			if (!SelectTopMenu(TopMenu.tglSystem))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!ToggleSystemMenu(SystemMenu.tglSaveChara))
			{
				return false;
			}
			if (!UIUtl.IsInteractableButton("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup/CvsMenuTree/06_SystemTop/charaFileControl/charaFileWindow/WinRect/Save/btnOverride"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.InvokeButton("/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup/CvsMenuTree/06_SystemTop/charaFileControl/charaFileWindow/WinRect/Save/btnOverride"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.InvokeButton("/CustomScene/CustomRoot/FrontUIGroup/CvsCheck/type03/btnScreenshot"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.SetToggle("/CustomScene/CustomRoot/FrontUIGroup/CvsCaptureFront/rbCap/imgRbCard"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.InvokeButton("/CustomScene/CustomRoot/FrontUIGroup/CvsCaptureFront/btnCap"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.SetToggle("/CustomScene/CustomRoot/FrontUIGroup/CvsCaptureFront/rbCap/imgRbFace"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.InvokeButton("/CustomScene/CustomRoot/FrontUIGroup/CvsCaptureFront/btnCap"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!UIUtl.InvokeButton("/CustomScene/CustomRoot/FrontUIGroup/CvsCaptureFront/btnSave"))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			if (!ToggleSystemMenu(SystemMenu.tglLoadChara))
			{
				return false;
			}
			await UIUtl.WaitForFrame();
			return true;
		}

		private static async UniTask<bool> PointerClick(GameObject gameObject)
		{
			if (null == gameObject)
			{
				return false;
			}
			PointerEventData eventData = new PointerEventData(EventSystem.current);
			ExecuteEvents.Execute(gameObject, eventData, ExecuteEvents.pointerClickHandler);
			await UIUtl.WaitForFrame();
			return true;
		}

		public static async UniTask<bool> ChangeUnderhairKind(bool nothingOnly = false, string underhair = null)
		{
			if (!SelectTopMenu(TopMenu.tglBody))
			{
				return false;
			}
			if (!ToggleBodyMenu(BodyMenu.tglUnderhair))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			CvsSelect<CvsUnderhair> cvsSelect = new CvsSelect<CvsUnderhair>();
			if (!cvsSelect.valid)
			{
				return false;
			}
			int underhairId = Singleton<CustomBase>.Instance.chaCtrl.chaFile.custom.body.underhairId;
			if (nothingOnly && 0 < underhairId)
			{
				return true;
			}
			string before = cvsSelect.Name(underhairId);
			string[] array = Def.underhairKind.Where((string s) => before != s).ToArray();
			if (string.IsNullOrEmpty(underhair))
			{
				underhair = array[UnityEngine.Random.Range(0, array.Length)];
			}
			if (!cvsSelect.Select(underhair))
			{
				return false;
			}
			Button button = (Button)typeof(CvsUnderhair).GetField("btnHairColor", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(cvsSelect.Cvs);
			if (null == button)
			{
				return false;
			}
			button.onClick.Invoke();
			return true;
		}

		public static async UniTask<bool> ChangeNipKind(string nip = null)
		{
			if (!SelectTopMenu(TopMenu.tglBody))
			{
				return false;
			}
			if (!ToggleBodyMenu(BodyMenu.tglBreast))
			{
				return false;
			}
			await UniTask.DelayFrame(1);
			CvsSelect<CvsBreast> cvsSelect = new CvsSelect<CvsBreast>();
			if (!cvsSelect.valid)
			{
				return false;
			}
			string before = cvsSelect.Name(Singleton<CustomBase>.Instance.chaCtrl.chaFile.custom.body.nipId);
			string[] array = Def.nipKind.Where((string s) => before != s).ToArray();
			if (string.IsNullOrEmpty(nip))
			{
				nip = array[UnityEngine.Random.Range(0, array.Length)];
			}
			return cvsSelect.Select(nip);
		}

		public static bool SelectTopMenu(TopMenu menu)
		{
			CustomChangeMainMenu componentInChildren = Singleton<CustomBase>.Instance.GetComponentInChildren<CustomChangeMainMenu>();
			if (null == componentInChildren)
			{
				return false;
			}
			UI_ToggleGroupCtrl.ItemInfo itemInfo = Array.Find(componentInChildren.items, (UI_ToggleGroupCtrl.ItemInfo item) => $"{menu}" == item.tglItem.name);
			if (itemInfo == null)
			{
				return false;
			}
			itemInfo.tglItem.isOn = true;
			return true;
		}

		public static bool ToggleSystemMenu(SystemMenu menu)
		{
			return UIUtl.SetToggle($"/CustomScene/CustomRoot/FrontUIGroup/CustomUIGroup/CvsMenuTree/06_SystemTop/{menu}");
		}

		public static bool ToggleBodyMenu(BodyMenu menu)
		{
			CustomChangeBodyMenu componentInChildren = Singleton<CustomBase>.Instance.GetComponentInChildren<CustomChangeBodyMenu>();
			if (null == componentInChildren)
			{
				return false;
			}
			Utl.LogOutput(string.Join(", ", componentInChildren.items.Select((UI_ToggleGroupCtrl.ItemInfo itm) => itm.tglItem.name)));
			UI_ToggleGroupCtrl.ItemInfo itemInfo = Array.Find(componentInChildren.items, (UI_ToggleGroupCtrl.ItemInfo item) => $"{menu}" == item.tglItem.name);
			if (itemInfo == null)
			{
				return false;
			}
			itemInfo.tglItem.isOn = true;
			return true;
		}

		private static (string bust, string personality, string nipKind, string underhairKind) FilenameOption(string filename)
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			string text4 = "";
			if (!filename.EndsWith("]"))
			{
				return (bust: text, personality: text2, nipKind: text3, underhairKind: text4);
			}
			string text5 = "";
			string[] array = filename.Split('[');
			if (1 < array.Length)
			{
				text5 = array[array.Length - 1].Substring(0, array[array.Length - 1].IndexOf("]"));
			}
			string text6 = text5;
			for (int i = 0; i < text6.Length; i++)
			{
				char c = text6[i];
				if ("" == text)
				{
					text += c;
				}
				else if ("" == text2)
				{
					if ('A' == c)
					{
						text += c;
					}
					else
					{
						text2 += c;
					}
				}
				else if ("" == text3)
				{
					text3 += c;
				}
				else if ("" == text4)
				{
					text4 += c;
				}
			}
			if (!new string[20]
			{
				"AAAA", "AAA", "AA", "A", "B", "C", "D", "E", "F", "G",
				"H", "I", "J", "K", "L", "M", "N", "O", "P", "Q"
			}.Contains(text))
			{
				text = "";
			}
			if (!new string[2] { "D", "R" }.Contains(text2))
			{
				text2 = "";
			}
			return (bust: text, personality: text2, nipKind: text3, underhairKind: text4);
		}
	}
}
