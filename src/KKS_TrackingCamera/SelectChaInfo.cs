using System;
using System.Linq;
using KKS_Common;
using UniRx;
using UnityEngine;

namespace KKS_TrackingCamera
{
	internal class SelectChaInfo : MonoBehaviour
	{
		private Rect windowRect;

		private ChaUtl.ChaInfoJson[] chaInfoArray;

		private Subject<ChaUtl.ChaInfoJson> m_Select_Subject;

		public IObservable<ChaUtl.ChaInfoJson> OnSelectAsObservable => m_Select_Subject.TakeUntilDestroy(base.gameObject);

		public static SelectChaInfo Toggle(bool open = true)
		{
			return Toggle(0, 0, open);
		}

		public static SelectChaInfo Toggle(int x, int y, bool add = true)
		{
			SelectChaInfo[] componentsInChildren = GVar.RootObj.GetComponentsInChildren<SelectChaInfo>();
			if (componentsInChildren.Length != 0)
			{
				Array.ForEach(componentsInChildren, delegate(SelectChaInfo info)
				{
					UnityEngine.Object.Destroy(info.gameObject);
				});
			}
			else if (add)
			{
				return Utl.NewGameObject("SelectChaInfo", GVar.RootObj.transform).AddComponent<SelectChaInfo>().Initialize(x, y);
			}
			return null;
		}

		private SelectChaInfo()
		{
			windowRect = new Rect(0f, 0f, 560f, 560f);
			m_Select_Subject = new Subject<ChaUtl.ChaInfoJson>();
			Vector2Int vector2Int = Vector2Int.CeilToInt(Event.current.mousePosition / GVar.RootCanvas.transform.localScale);
			windowRect.position = vector2Int + new Vector2Int(80, -80);
			chaInfoArray = (from ci in ChaUtl.LoadChaInfoFromJsonFile()
				where ci.names != null && 0 < ci.names.Count && !string.IsNullOrWhiteSpace(ci.names.First())
				select ci).ToArray();
		}

		public SelectChaInfo Initialize(int x, int y)
		{
			if (0 < x && 0 < y)
			{
				windowRect.position = new Vector2(x, y);
			}
			return this;
		}

		private void Start()
		{
			UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Select ChaInfo");
			genericWindow.OnCloseActionAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			});
			OnSelectAsObservable.Subscribe(delegate
			{
				UnityEngine.Object.Destroy(base.gameObject);
			});
			float nameWidth = 0f;
			float sizeWidth = 0f;
			IObservable<Rect> onMainActionAsObservable = genericWindow.OnMainActionAsObservable;
			GUIStyle style = null;
			onMainActionAsObservable.Where((Rect _) => 0f == nameWidth).Take(1).Subscribe(delegate
			{
				style = new GUIStyle(GUI.skin.label);
				style.wordWrap = false;
				sizeWidth = GUI.skin.label.CalcSize("123.45").x;
				nameWidth = windowRect.width - (sizeWidth * 5f + GUI.skin.button.CalcSize("反映する").x + 17f + 70f);
			});
			string filter = string.Empty;
			ChaUtl.ChaInfoJson[] dispChaInfoArray = chaInfoArray;
			Vector2 scrollPosition = Vector2.zero;
			onMainActionAsObservable.Where((Rect _) => 0f < nameWidth).Subscribe(delegate
			{
				using (new GUILayout.HorizontalScope())
				{
					UIUtl.SpaceEM(2);
					string text = UIUtl.LabelAndValue(false, 0f, 240f, "Filter", filter);
					if (text != filter)
					{
						filter = text;
						if (string.IsNullOrWhiteSpace(filter))
						{
							dispChaInfoArray = chaInfoArray;
						}
						else
						{
							string upper = filter.ToUpper();
							dispChaInfoArray = chaInfoArray.Where((ChaUtl.ChaInfoJson ci) => ci.fileNameStartsWith.ToUpper().Contains(upper) || ci.names.Any((string name) => name.ToUpper().Contains(upper))).ToArray();
						}
					}
				}
				UIUtl.HorizontalLine();
				using (GUILayout.ScrollViewScope scrollViewScope = new GUILayout.ScrollViewScope(scrollPosition))
				{
					scrollPosition = scrollViewScope.scrollPosition;
					Array.ForEach(dispChaInfoArray, delegate(ChaUtl.ChaInfoJson ci)
					{
						GUILayout.Space(2f);
						using (new GUILayout.HorizontalScope())
						{
							UIUtl.SpaceEM();
							if (1 == UIUtl.Button(false, "反映する"))
							{
								m_Select_Subject.OnNext(ci);
							}
							UIUtl.SpaceEM();
							UIUtl.Label(false, nameWidth, style, ci.names.First() ?? "");
							SizeLabel(ci.height);
							SizeLabel(ci.bust);
							SizeLabel(ci.waist);
							SizeLabel(ci.hip);
							UIUtl.SpaceEM();
							UIUtl.Label(false, ci.braSize ?? "");
						}
						GUILayout.Space(2f);
					});
				}
			});
			void SizeLabel(float size)
			{
				UIUtl.LabelR(false, sizeWidth, (0f < size) ? $"{size:0.0}" : " ");
			}
		}
	}
}
