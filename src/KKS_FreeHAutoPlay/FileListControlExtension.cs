using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Illusion.Extensions;
using KKS_Common;
using Manager;
using TMPro;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace KKS_FreeHAutoPlay
{
	public class FileListControlExtension
	{
		public enum MapSortType
		{
			[Description("通常")]
			Normal,
			[Description("種類")]
			Category,
			[Description("★")]
			Star,
			[Description("回数")]
			Times
		}

		private class MapInfoAndThumbButton
		{
			public MapInfo.Param info;

			public string fileName;

			public MapThumbnailButton thumbButton;

			public MapInfoAndThumbButton(MapInfo.Param info, MapThumbnailButton thumbButton)
			{
				this.info = info;
				fileName = MapInfoFileNameToStarName(info);
				this.thumbButton = thumbButton;
			}
		}

		public static void MapSelectAdditions(BaseMap baseMap, MapSelectMenuScene mapSelectMenuScene)
		{
			Utl.LogOutput("baseMap: " + baseMap?.GetFullPath() + ", mapSelectMenuScene: " + mapSelectMenuScene?.GetFullPath());
			if (null == baseMap || null == mapSelectMenuScene)
			{
				return;
			}
			if (Def.Debug)
			{
				RectTransform rectTransform = (from t in mapSelectMenuScene.GetComponentsInChildren<RectTransform>()
					where "Panel" == t.name
					select t).First();
				if (null != rectTransform)
				{
					rectTransform.GetOrAddComponent<CanvasGroup>().alpha = 0.022f;
					rectTransform.localScale = Vector3.one * 0.5f;
				}
			}
			MapInfo.Param[] infos = new MapInfo.Param[0];
			foreach (MapInfo.Param info in mapSelectMenuScene.infos)
			{
				if (!info.isFreeH)
				{
					continue;
				}
				switch (info.No)
				{
				case 9:
					if (!Game.globalData.buyList.Contains(3) || !Game.globalData.isSecretBeachInvasion || GetThumbnailInfo(info) == null)
					{
						continue;
					}
					break;
				case 36:
					if (!Game.globalData.buyList.Contains(5) || !Game.globalData.isSuiteRoomInvasion || GetThumbnailInfo(info) == null)
					{
						continue;
					}
					break;
				default:
					if (GetThumbnailInfo(info) == null)
					{
						continue;
					}
					break;
				}
				infos = infos.Concat(new MapInfo.Param[1] { info }).ToArray();
			}
			UniTask.Void(async delegate
			{
				await UniTask.NextFrame();
				GridLayoutGroup glg = mapSelectMenuScene.GetComponentInChildren<GridLayoutGroup>();
				if (!(null == glg))
				{
					Utl.LogOutput("GridLayoutGroup: " + glg.GetFullPath());
					MapThumbnailButton[] thumbButtons = glg.GetComponentsInChildren<MapThumbnailButton>();
					if (infos.Length == thumbButtons.Length)
					{
						MapInfoAndThumbButton[] mapInfoButtons = (from index in Enumerable.Range(0, infos.Length)
							select new MapInfoAndThumbButton(infos[index], thumbButtons[index])).ToArray();
						Singleton<FreeHAutoPlay.ChaFileStars>.Instance.Init(mapInfoButtons.Select((MapInfoAndThumbButton mib) => mib.fileName).ToArray());
						MapInfoAndThumbButton[] array = mapInfoButtons;
						foreach (MapInfoAndThumbButton mapInfoAndThumbButton in array)
						{
							RectTransform rectTransform2 = mapInfoAndThumbButton.thumbButton.transform.Find("Thumbnail")?.GetComponent<RectTransform>();
							RectTransform component = UICreator.CreateUIObject("ThumbExpansion", mapInfoAndThumbButton.thumbButton.gameObject).GetComponent<RectTransform>();
							component.SetAsLastSibling();
							component.sizeDelta = rectTransform2.rect.size;
							string[] first = new string[1] { mapInfoAndThumbButton.info.MapName };
							first = first.Concat(new string[1] { mapInfoAndThumbButton.info.isOutdoors ? Utl.Colored("屋外", "#00ff00") : "屋内" }).ToArray();
							FreeHAutoPlay.FileInfoThumbExpansion(component, mapInfoAndThumbButton.fileName, string.Join(", ", first));
						}
						MapSortType currentSortType = MapSortType.Normal;
						FreeHAutoPlay.Settings settings = FreeHAutoPlay.Settings.LoadSettings();
						currentSortType = settings.mapSortType;
						GameObject gameObject = null;
						RectTransform rectTransform3 = null;
						ToggleGroup toggleGroup = Array.Find(Resources.FindObjectsOfTypeAll(typeof(ToggleGroup)) as ToggleGroup[], (ToggleGroup tg) => "TimeZone" == tg.transform.parent.name);
						if (null != toggleGroup)
						{
							GameObject parent = Array.Find(mapSelectMenuScene.GetComponentsInChildren<TextMeshProUGUI>(), (TextMeshProUGUI tmp) => "Title" == tmp.name)?.transform.parent.gameObject;
							gameObject = UIUtl.CopyAndSetParent(toggleGroup.gameObject, parent, worldPositionStays: false);
							rectTransform3 = gameObject.GetComponent<RectTransform>();
							rectTransform3.SetAnchor(AnchorPresets.TopRight, -20, -(int)rectTransform3.rect.height);
							rectTransform3.SetPivot(PivotPresets.TopRight);
							gameObject.name = "SortToggles";
							MapSortType[] array2 = Utl.EnumToArray<MapSortType>();
							int num2 = 0;
							Toggle[] componentsInChildren = gameObject.GetComponentsInChildren<Toggle>();
							foreach (Toggle toggle in componentsInChildren)
							{
								if (array2.Length > num2)
								{
									MapSortType mapSortType = (MapSortType)num2;
									if (mapSortType == currentSortType)
									{
										toggle.isOn = true;
									}
									toggle.name = $"{mapSortType}";
									TextMeshProUGUI componentInChildren = toggle.GetComponentInChildren<TextMeshProUGUI>();
									if (null != componentInChildren)
									{
										componentInChildren.text = mapSortType.GetDescription();
									}
									toggle.gameObject.SetActiveIfDifferent(mapSortType != MapSortType.Category);
									if (mapSortType != MapSortType.Category)
									{
										MapSortType sortType = (MapSortType)num2;
										(from isOn in toggle.OnValueChangedAsObservable().Skip(1)
											where isOn
											select isOn).Subscribe(delegate
										{
											SortPosition(sortType, glg.gameObject, mapInfoButtons);
											currentSortType = sortType;
										}).AddTo(toggle);
									}
								}
								else
								{
									UnityEngine.Object.Destroy(toggle.gameObject);
								}
								num2++;
							}
							if (currentSortType != MapSortType.Normal)
							{
								SortPosition(currentSortType, glg.gameObject, mapInfoButtons);
							}
						}
						mapSelectMenuScene.OnDestroyAsObservable().Subscribe(delegate
						{
							FreeHAutoPlay.Settings settings2 = FreeHAutoPlay.Settings.LoadSettings();
							if (settings2.mapSortType != currentSortType)
							{
								settings2.mapSortType = currentSortType;
								settings2.Save();
							}
						});
						if (null != gameObject)
						{
							RawImage rawImage = UICreator.CreateRawImage(gameObject.transform.parent.gameObject);
							rawImage.rectTransform.sizeDelta = new Vector2(48f, 24f);
							rawImage.rectTransform.SetAnchor(AnchorPresets.TopRight, (int)rectTransform3.anchoredPosition.x, (int)rectTransform3.anchoredPosition.y - 4);
							rawImage.rectTransform.SetPivot(PivotPresets.TopRight);
							Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.sizeDelta.x, (int)rawImage.rectTransform.sizeDelta.y);
							texture2D.LoadImage(Convert.FromBase64String(Utl.PictMenuBase64tex(PictType.RELOAD)));
							rawImage.texture = texture2D;
							Button button = rawImage.gameObject.AddComponent<Button>();
							button.OnClickAsObservable().Subscribe(delegate
							{
								SortPosition(currentSortType, glg.gameObject, mapInfoButtons);
							}).AddTo(button);
							rectTransform3.anchoredPosition = new Vector2(rectTransform3.anchoredPosition.x - rawImage.rectTransform.rect.width * 1.2f, rectTransform3.anchoredPosition.y);
						}
					}
				}
			});
			MapThumbnailInfo.Param GetThumbnailInfo(MapInfo.Param info)
			{
				int? num = info.FindThumbnailID();
				if (num.HasValue)
				{
					mapSelectMenuScene.mapThumbnailInfoTable.TryGetValue(num.Value, out var value);
					return value;
				}
				return null;
			}
		}

		private static void SortPosition(MapSortType sortType, GameObject putParentObj, MapInfoAndThumbButton[] mapInfoButtons)
		{
			switch (sortType)
			{
			case MapSortType.Star:
				foreach (Transform item in from Transform node in putParentObj.transform
					orderby Array.FindIndex(mapInfoButtons, (MapInfoAndThumbButton info) => info.thumbButton.gameObject == node.gameObject)
					select node)
				{
					item.SetAsFirstSibling();
				}
				foreach (Transform item2 in from Transform node in putParentObj.transform
					orderby TimesOrder(node)
					select node)
				{
					item2.SetAsLastSibling();
				}
				{
					foreach (Transform item3 in from Transform node in putParentObj.transform
						orderby StarOrder(node)
						select node)
					{
						item3.SetAsFirstSibling();
					}
					return;
				}
			case MapSortType.Times:
				foreach (Transform item4 in from Transform node in putParentObj.transform
					orderby Array.FindIndex(mapInfoButtons, (MapInfoAndThumbButton info) => info.thumbButton.gameObject == node.gameObject)
					select node)
				{
					item4.SetAsFirstSibling();
				}
				foreach (Transform item5 in from Transform node in putParentObj.transform
					orderby StarOrder(node)
					select node)
				{
					item5.SetAsLastSibling();
				}
				{
					foreach (Transform item6 in from Transform node in putParentObj.transform
						orderby TimesOrder(node)
						select node)
					{
						item6.SetAsFirstSibling();
					}
					return;
				}
			}
			foreach (Transform item7 in from Transform node in putParentObj.transform
				orderby Array.FindIndex(mapInfoButtons, (MapInfoAndThumbButton info) => info.thumbButton.gameObject == node.gameObject)
				select node)
			{
				item7.SetAsLastSibling();
			}
			int StarOrder(Transform transform)
			{
				MapInfoAndThumbButton mapInfoAndThumbButton = Array.Find(mapInfoButtons, (MapInfoAndThumbButton info) => info.thumbButton.gameObject == transform.gameObject);
				return Singleton<FreeHAutoPlay.ChaFileStars>.Instance.Rank(mapInfoAndThumbButton?.fileName);
			}
			int TimesOrder(Transform transform)
			{
				MapInfoAndThumbButton mapInfoAndThumbButton = Array.Find(mapInfoButtons, (MapInfoAndThumbButton info) => info.thumbButton.gameObject == transform.gameObject);
				return Singleton<FreeHAutoPlay.ChaFileStars>.Instance.PlayTimes(mapInfoAndThumbButton?.fileName);
			}
		}

		public static string MapInfoFileNameToStarName(MapInfo.Param info)
		{
			if (info == null)
			{
				return null;
			}
			if (string.IsNullOrWhiteSpace(info?.AssetBundleName))
			{
				return null;
			}
			return Path.GetFileName(info.AssetBundleName).Replace(".", "_");
		}
	}
}
