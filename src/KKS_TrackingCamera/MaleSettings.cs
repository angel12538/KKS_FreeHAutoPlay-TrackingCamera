using System;
using System.Linq;
using KKS_Common;
using UniRx;
using UnityEngine;

namespace KKS_TrackingCamera
{
	internal class MaleSettings : MonoBehaviour
	{
		private Rect windowRect;

		private TCamera tCamera;

		public static void Toggle(TCamera tCamera, bool add = true)
		{
			MaleSettings componentInChildren = tCamera.GetComponentInChildren<MaleSettings>();
			if (null != componentInChildren)
			{
				UnityEngine.Object.Destroy(componentInChildren.gameObject);
			}
			else if (add)
			{
				TCamera.TCameraSettings.Toggle(tCamera, add: false);
				TCamera.ImportSettings.Toggle(tCamera, add: false);
				Utl.NewGameObject("MaleSettings", tCamera.transform, worldPositionStays: false).AddComponent<MaleSettings>().Initialize(tCamera);
			}
		}

		private MaleSettings()
		{
			windowRect = new Rect(0f, 0f, 400f, 300f);
		}

		public MaleSettings Initialize(TCamera tCamera)
		{
			this.tCamera = tCamera;
			windowRect = TCamera.TCameraSettings.CalcTCameraWindowRect(tCamera, windowRect);
			return this;
		}

		private void Start()
		{
			string windowTitle = $"Camera {tCamera.screenIndex}-{tCamera.cameraIndex} Male Display Settings";
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, windowTitle);
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}).AddTo(this);
			MainPanel(genericWindow.OnMainActionAsObservable);
		}

		private void OnDestroy()
		{
			tCamera.SaveSettings();
		}

		private void MainPanel(IObservable<Rect> stream)
		{
			MaleShader.MaleObj[] maleObjs = tCamera.maleObjs;
			Subject<MaleShader.MaleObj> m_Change = new Subject<MaleShader.MaleObj>();
			float[] rowWidths = null;
			stream.Where((Rect _) => rowWidths == null).Take(1).Subscribe(delegate
			{
				rowWidths = new float[1] { GUI.skin.label.CalcSize(MaleShader.Part.ARM_RIGHT.GetDescription() ?? "").x };
				rowWidths = rowWidths.Select((float w) => w + 3f).ToArray();
			})
				.AddTo(this);
			(new MaleShader.ShaderType[2])[1] = MaleShader.ShaderType.GOO;
			stream.Subscribe(delegate
			{
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.Label(false, rowWidths[0], UIUtl.Style.LabelStyleR, "All");
					UIUtl.SpaceEM(2);
					foreach (int index in Enumerable.Range(0, Enum.GetNames(typeof(MaleShader.ShaderType)).Length))
					{
						if (0 < index)
						{
							UIUtl.SpaceEM();
						}
						bool flag = maleObjs.Any((MaleShader.MaleObj maleObj) => maleObj.stateShaderTypes[index]);
						bool newVal = UIUtl.CheckBox(flag, $"{(MaleShader.ShaderType)index}");
						if (flag != newVal)
						{
							Array.ForEach(maleObjs, delegate(MaleShader.MaleObj maleObj)
							{
								ChangeStateShaderType(maleObj, index, newVal);
							});
						}
					}
					if (1 == UIUtl.Button(false, string.Empty, "Reset"))
					{
						TCamera.Settings initialSettings = tCamera.InitialSettings;
						if (initialSettings.maleObjs != null && tCamera.maleObjs != null && initialSettings.maleObjs.Length != 0 && initialSettings.maleObjs.Length == tCamera.maleObjs.Length)
						{
							foreach (int item in Enumerable.Range(0, tCamera.maleObjs.Length))
							{
								tCamera.maleObjs[item].Copy(initialSettings.maleObjs[item]);
								m_Change.OnNext(tCamera.maleObjs[item]);
							}
						}
					}
				}
				UIUtl.HorizontalLine();
				Array.ForEach(maleObjs, delegate(MaleShader.MaleObj maleObj)
				{
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, rowWidths[0], UIUtl.Style.LabelStyleR, maleObj.part.GetDescription() ?? "");
						UIUtl.SpaceEM(2);
						foreach (int item2 in Enumerable.Range(0, maleObj.stateShaderTypes.Length))
						{
							if (0 < item2)
							{
								UIUtl.SpaceEM();
							}
							bool newVal2 = UIUtl.CheckBox(maleObj.stateShaderTypes[item2], $"{(MaleShader.ShaderType)item2}");
							ChangeStateShaderType(maleObj, item2, newVal2);
						}
						GUILayout.FlexibleSpace();
					}
				});
			}).AddTo(this);
			m_Change.Subscribe(delegate(MaleShader.MaleObj maleObj)
			{
				MaleShader.Inst?.ChangeShader(maleObj);
			});
			void ChangeStateShaderType(MaleShader.MaleObj maleObj, int index, bool newVal)
			{
				if ((maleObj.stateShaderTypes.Length > index || 0 <= index) && maleObj.stateShaderTypes[index] != newVal)
				{
					maleObj.stateShaderTypes[index] = newVal;
					if (!maleObj.stateShaderTypes.Any((bool v) => v))
					{
						int num = maleObj.stateShaderTypes.Length - 1;
						maleObj.stateShaderTypes[(num != index) ? num : 0] = true;
					}
					m_Change.OnNext(maleObj);
				}
			}
		}
	}
}
