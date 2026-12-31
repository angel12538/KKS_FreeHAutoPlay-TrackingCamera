using System;
using System.Linq;
using System.Reflection;
using ChaCustom;
using HarmonyLib;
using KKS_Common;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_TrackingCamera
{
	internal class CustomSceneTestPanel : MonoBehaviour
	{
		private Rect windowRect;

		public static void Toggle(bool add = true)
		{
			CustomSceneTestPanel componentInChildren = GVar.RootObj.GetComponentInChildren<CustomSceneTestPanel>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				Utl.NewGameObject("CustomSceneTestPanel", GVar.RootObj.transform).AddComponent<CustomSceneTestPanel>();
			}
		}

		private CustomSceneTestPanel()
		{
			windowRect = new Rect(80f, 50f, 800f, 400f);
		}

		private void Start()
		{
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "CustomSceneTestPanel");
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			});
			IObservable<Rect> onMainActionAsObservable = genericWindow.OnMainActionAsObservable;
			ChaControl chaCtrl = Singleton<CustomBase>.Instance.chaCtrl;
			int cheekId = 2;
			Color cheekColor = new Color(1f, 0.701f, 0.701f, 0.634f);
			(from _ in onMainActionAsObservable
				where null != chaCtrl
				select UIUtl.Button("Find TopTop") into button
				where 1 == button
				select button).Subscribe(delegate
			{
				Utl.LogOutput("TopTop(Find): " + GameObject.Find("TopTop")?.GetFullPath());
				foreach (Transform item in from tr in chaCtrl.objRoot.GetComponentsInChildren<Transform>(includeInactive: true)
					where "TopTop" == tr.name
					select tr)
				{
					Utl.LogOutput("TopTop(objRoot): " + item.GetFullPath());
				}
			}).AddTo(this);
			(from _ in onMainActionAsObservable
				select UIUtl.Button("Screen Resolution") into button
				where 1 == button
				select button).Subscribe(delegate
			{
				Utl.LogOutput($"Screen: {Screen.width}, {Screen.height}, {Screen.currentResolution}");
				CanvasScaler[] array = Resources.FindObjectsOfTypeAll(typeof(CanvasScaler)) as CanvasScaler[];
				foreach (CanvasScaler canvasScaler in array)
				{
					Utl.LogOutput($"CanvasScaler: {canvasScaler.scaleFactor}, {canvasScaler.referenceResolution}, {canvasScaler.GetFullPath()}");
				}
			}).AddTo(this);
			(from _ in onMainActionAsObservable
				select UIUtl.Button("CvsClothesCopy") into button
				where 0 < button
				select button).Subscribe(delegate(int button)
			{
				if (button == 1)
				{
					CvsClothesCopy[] array = Resources.FindObjectsOfTypeAll(typeof(CvsClothesCopy)) as CvsClothesCopy[];
					foreach (CvsClothesCopy cvsClothesCopy in array)
					{
						Utl.LogOutput("CvsClothesCopy: " + cvsClothesCopy.GetFullPath());
						TMP_Dropdown[] value = Traverse.Create(cvsClothesCopy).Field("ddCoordeType").GetValue<TMP_Dropdown[]>();
						if (value != null)
						{
							foreach (int item2 in Enumerable.Range(0, value.Length))
							{
								Utl.LogOutput($"ddCoordeType[{item2}]: {value[item2].GetFullPath()}");
							}
						}
					}
				}
			}).AddTo(this);
			(from _ in onMainActionAsObservable
				select UIUtl.Button("Check Canvas Sorting Order", "customBase") into button
				where 0 < button
				select button).Subscribe(delegate(int button)
			{
				switch (button)
				{
				case 1:
				{
					Canvas[] array = Resources.FindObjectsOfTypeAll(typeof(Canvas)) as Canvas[];
					foreach (Canvas canvas in array)
					{
						string text = $"{canvas.renderMode}, {canvas.sortingLayerID}, {canvas.sortingLayerName}, {canvas.sortingOrder}, {canvas.renderOrder}";
						Utl.LogOutput(text + ", " + canvas.GetFullPath());
					}
					break;
				}
				case 2:
					if (null != Singleton<CustomBase>.Instance)
					{
						CustomBase instance = Singleton<CustomBase>.Instance;
						Utl.LogOutput("customBase: " + instance.GetFullPath());
						Utl.LogOutput("customCtrl: " + instance.customCtrl.GetFullPath());
					}
					break;
				}
			}).AddTo(this);
			onMainActionAsObservable.Where((Rect _) => null != chaCtrl).Subscribe(delegate
			{
				ChaFileMakeup baseMakeup = chaCtrl.fileFace.baseMakeup;
				string text = $"baseMakeup, cheekId: {baseMakeup.cheekId}, cheekColor: {baseMakeup.cheekColor}";
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, text);
					if (1 == UIUtl.Button(false, "Copy"))
					{
						cheekId = chaCtrl.fileFace.baseMakeup.cheekId;
						cheekColor = chaCtrl.fileFace.baseMakeup.cheekColor;
					}
					GUILayout.FlexibleSpace();
				}
				baseMakeup = chaCtrl.nowCoordinate.makeup;
				string text2 = $"nowCoordinate.makeup({chaCtrl.nowCoordinate.enableMakeup}), cheekId: {baseMakeup.cheekId}, cheekColor: {baseMakeup.cheekColor}";
				text = text + Environment.NewLine + text2;
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, text2);
					if (1 == UIUtl.Button(false, "Copy"))
					{
						cheekId = chaCtrl.nowCoordinate.makeup.cheekId;
						cheekColor = chaCtrl.nowCoordinate.makeup.cheekColor;
					}
					GUILayout.FlexibleSpace();
				}
				foreach (int item3 in Enumerable.Range(0, chaCtrl.chaFile.coordinate.Length))
				{
					ChaFileCoordinate chaFileCoordinate = chaCtrl.chaFile.coordinate[item3];
					baseMakeup = chaFileCoordinate.makeup;
					string text3 = $"{ChaUtl.CoordinateTypeName(item3)} makeup({chaFileCoordinate.enableMakeup}), cheekId: {baseMakeup.cheekId}, cheekColor: {baseMakeup.cheekColor}";
					UIUtl.Label(text3);
					text = text + Environment.NewLine + text3;
				}
				using (new GUILayout.HorizontalScope())
				{
					int num = UIUtl.Button(false, "Log", "Set Cheek");
					UIUtl.Label(false, $"Id: {cheekId}, Color: {cheekColor}");
					GUILayout.FlexibleSpace();
					switch (num)
					{
					case 1:
						Utl.LogOutput(text);
						break;
					case 2:
						typeof(ChaControl).GetMethod("SetCreateTexture", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(chaCtrl, new object[7]
						{
							chaCtrl.customTexCtrlFace,
							false,
							ChaListDefine.CategoryNo.mt_cheek,
							cheekId,
							ChaListDefine.KeyType.MainAB,
							ChaListDefine.KeyType.CheekTex,
							ChaShader._Texture4
						});
						chaCtrl.customTexCtrlFace.SetNewCreateTexture();
						chaCtrl.customTexCtrlFace.SetColor(ChaShader._Color4, cheekColor);
						chaCtrl.AddUpdateCMFaceColorFlags(inpBase: false, inpSub: false, inpPaint01: false, inpPaint02: false, inpCheek: true, inpLipLine: false, inpMole: false);
						break;
					}
				}
			});
		}
	}
}
