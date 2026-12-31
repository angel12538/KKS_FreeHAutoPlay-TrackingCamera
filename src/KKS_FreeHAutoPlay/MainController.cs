using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ChaCustom;
using Cysharp.Threading.Tasks;
using InputAsRx.Triggers;
using KKS_Common;
using Localize.Translate;
using Manager;
using SaveData;
using Studio;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace KKS_FreeHAutoPlay
{
	public class MainController : MonoBehaviour
	{
		private static Dictionary<string, int> SceneLoadCount = new Dictionary<string, int>();

		private void Start()
		{
			int loadCount = 0;
			IObservable<(UnityEngine.SceneManagement.Scene, LoadSceneMode)> source = ObservableSceneEvent.SceneLoadedAsObservable();
			source.Subscribe<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(delegate((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x)
			{
				loadCount = 0;
				string key = Manager.Scene.NowSceneNames[0];
				if (SceneLoadCount.ContainsKey(key))
				{
					loadCount = ++SceneLoadCount[key];
				}
				else
				{
					SceneLoadCount.Add(key, loadCount);
				}
				Utl.LogOutput(string.Format("Load: {0}, {1}, {2}, [{3}], {4}", x.scene.name, x.scene.path, x.mode, string.Join(", ", Manager.Scene.NowSceneNames), loadCount));
			}).AddTo(this);
			source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "HProc" == x.scene.name).Subscribe(delegate
			{
				GVar.UICanvas = GameObject.Find("/Canvas")?.GetComponent<Canvas>();
			}).AddTo(this);
			if (Def.Debug)
			{
				source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "Logo" == x.scene.name).Subscribe(delegate
				{
					SetCanvasGroupAlpha("/LogoScene/Canvas");
				}).AddTo(this);
				source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => new string[2] { "Title", "FreeH" }.Contains(x.scene.name)).Subscribe(delegate
				{
					SetAllCanvasGroupAlpha(0.008f);
				}).AddTo(this);
				source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "HProc" == x.scene.name).Subscribe(delegate
				{
					ToggleShowHInterface();
				}).AddTo(this);
			}
			if (ConfigManager.Config.privateUse)
			{
				source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "Title" == x.scene.name && loadCount == 0).Subscribe(delegate
				{
					if (ConfigManager.Config.forceTransitionCustomScene)
					{
						ForceTransitionCustomScene();
					}
					else
					{
						ForceTransitionFreeH();
					}
				}).AddTo(this);
			}
			if (ConfigManager.Config.privateUse)
			{
				source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "FreeH" == x.scene.name && loadCount == 0).Subscribe(delegate
				{
					FreeHSceneRandomSelectToggle();
					FreeHSceneRandomSelectMapAndChara();
					ForceTransitionHProc();
				}).AddTo(this);
			}
			if (Def.Debug)
			{
				source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "HProc" == x.scene.name).Subscribe(delegate
				{
					ShrinkMenuItem();
				}).AddTo(this);
			}
			source.Where<(UnityEngine.SceneManagement.Scene, LoadSceneMode)>(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) s) => "HProc" != s.scene.name && "HProc" == Manager.Scene.NowSceneNames[0]).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					await UIUtl.WaitForSceneLoaded<HSceneProc>(null, "Start", "C:\\Rin\\KK_MOD_DEV\\KKS_FreeHAutoPlay\\KKS_FreeHAutoPlay\\MainController.cs");
					StatusBar.Toggle();
				});
			}).AddTo(this);
			if (ConfigManager.Config.privateUse)
			{
				(from _ in (from _ in this.OnKeyDownAsObservable(KeyCode.T)
						select KeyCode.T).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where Input.GetKey(KeyCode.LeftControl)
					select _).Subscribe(delegate
				{
					TestPanel.Toggle();
				}).AddTo(this);
			}
			FreeHAutoPlay.Settings settings = FreeHAutoPlay.Settings.LoadSettings();
			if (settings.charaFileListAdditions)
			{
				Subject<List<CustomFileInfo>> m_CreateLstFileInfo = new Subject<List<CustomFileInfo>>();
				Hooks.OnCustomFileListCtrl_Create_PostfixAsObservable.Subscribe(delegate(CustomFileListCtrl listCtrl)
				{
					FreeHAutoPlay.ChaFileListAdditions(listCtrl, m_CreateLstFileInfo);
				}).AddTo(this);
				Hooks.OnCustomCharaFile_Start_PostfixAsObservable.Subscribe(delegate(CustomCharaFile customCharaFile)
				{
					FreeHAutoPlay.CustomCharaFileAdditions(customCharaFile, m_CreateLstFileInfo);
				}).AddTo(this);
				Hooks.OnFreeHCharaSelect_Create_PostfixAsObservable.Subscribe(delegate(FreeHCharaSelect freeHCharaSelect)
				{
					FreeHAutoPlay.FreeHCharaSelectAdditions(freeHCharaSelect, m_CreateLstFileInfo);
				}).AddTo(this);
			}
			if (settings.clothesFileListAdditions)
			{
				Subject<List<CustomFileInfo>> m_CreateLstFileInfo2 = new Subject<List<CustomFileInfo>>();
				Hooks.OnCustomFileListCtrl_Create_PostfixAsObservable.Subscribe(delegate(CustomFileListCtrl listCtrl)
				{
					FreeHAutoPlay.ClothesFileListAdditions(listCtrl, m_CreateLstFileInfo2);
				}).AddTo(this);
				Hooks.OnCustomCoordinateFile_Start_PostfixAsObservable.Subscribe(delegate(CustomCoordinateFile customCoordinateFile)
				{
					FreeHAutoPlay.CustomCoordinateFileAdditions(customCoordinateFile, m_CreateLstFileInfo2);
				}).AddTo(this);
				Hooks.OnClothesFileControl_Start_PostfixAsObservable.Subscribe(delegate(clothesFileControl clothesFileControl2)
				{
					FreeHAutoPlay.ClothesFileControlAdditions(clothesFileControl2, m_CreateLstFileInfo2);
				}).AddTo(this);
			}
			if (settings.mapSelectAdditions)
			{
				Hooks.OnMapSelectMenuScene_CreateFreeH_PostfixAsObservable.Subscribe(delegate((BaseMap baseMap, MapSelectMenuScene mapSelectMenuScene) val)
				{
					FileListControlExtension.MapSelectAdditions(val.baseMap, val.mapSelectMenuScene);
				}).AddTo(this);
			}
		}

		public static void ShrinkMenuItem()
		{
			if (null == GVar.UICanvas)
			{
				return;
			}
			string[] source = new string[3] { "ActionSubMenu", "MainManuNode", "clothesFileWindow" };
			foreach (Transform item in GVar.UICanvas.transform)
			{
				if ((bool)item.gameObject.GetComponent<RectTransform>() && !source.Contains(item.name))
				{
					item.transform.localScale = Vector3.one * 0.65f;
				}
			}
		}

		public static bool ToggleShowHInterface(bool toggle = true)
		{
			if (null == GVar.UICanvas)
			{
				return false;
			}
			if (toggle)
			{
				GVar.UICanvas.enabled = !GVar.UICanvas.enabled;
			}
			return GVar.UICanvas.enabled;
		}

		public static void SetAllCanvasGroupAlpha(float alpha)
		{
			string[] paths = new string[3] { "/Manager", "/TitleScene", "/FreeHScene" };
			foreach (CanvasGroup item in from cg in UnityEngine.Object.FindObjectsOfType<CanvasGroup>()
				where paths.Any((string path) => cg.GetFullPath().StartsWith(path))
				select cg)
			{
				if (item.enabled && alpha < item.alpha)
				{
					item.alpha = alpha;
				}
			}
		}

		public static void SetCanvasGroupAlpha(string path, float alpha = 0f)
		{
			GameObject gameObject = GameObject.Find(path);
			if ((bool)gameObject && !gameObject.GetComponent<CanvasGroup>())
			{
				gameObject.AddComponent<CanvasGroup>().alpha = alpha;
			}
		}

		private static void ForceTransitionFreeH()
		{
			if ("Title" != Manager.Scene.NowSceneNames[0])
			{
				return;
			}
			UniTask.Void(async delegate
			{
				await UIUtl.WaitForFrame();
				string path = "/TitleScene/Canvas/Panel/Buttons/FirstButtons/Button Other";
				if (await UIUtl.WaitForInteractable<Button>(path) && UIUtl.InvokeButton(path))
				{
					await UniTask.Yield();
					path = "/TitleScene/Canvas/Panel/Buttons/OtherButtons/Button FreeH";
					if (await UIUtl.WaitForInteractable<Button>(path) && UIUtl.InvokeButton(path))
					{
					}
				}
			});
		}

		private static void FreeHSceneRandomSelectToggle()
		{
			if (!("FreeH" != Manager.Scene.NowSceneNames[0]))
			{
				UniTask.Void(async delegate
				{
					await UIUtl.WaitForFrame();
					UIUtl.SetToggle("/FreeHScene/Canvas/Panel/Normal/Stage/Group/" + Utl.GetRandom<string>("Inexperience", "Experience"));
					UIUtl.SetToggle("/FreeHScene/Canvas/Panel/Normal/TimeZone/Group/" + (Def.Debug ? "night" : "morning"));
				});
			}
		}

		private static void FreeHSceneRandomSelectMapAndChara()
		{
			UniTask.Void(async delegate
			{
				await UIUtl.WaitForFrame();
				FreeHScene freeHScene = GameObject.Find("/FreeHScene")?.GetComponent<FreeHScene>();
				if (!(null == freeHScene))
				{
					FreeHScene.Member member = (FreeHScene.Member)typeof(FreeHScene).GetField("member", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(freeHScene);
					if (member != null)
					{
						MapInfo.Param[] array = (from mi in member.map.infoDic.Values.ToArray()
							where mi.isFreeH
							select mi).ToArray();
						MapInfo.Param param;
						if (Def.Debug)
						{
							array = array.Where((MapInfo.Param mi) => 0 < mi.ThumbnailNightID).ToArray();
							param = Array.Find(array, (MapInfo.Param mi) => "備品倉庫" == mi.MapName);
							if (param == null)
							{
								param = array[UnityEngine.Random.Range(0, array.Length)];
							}
						}
						else
						{
							Singleton<FreeHAutoPlay.ChaFileStars>.Instance.Init(array.Select((MapInfo.Param info) => FileListControlExtension.MapInfoFileNameToStarName(info)).ToArray());
							MapInfo.Param[] array2 = array.Where((MapInfo.Param info) => 0 < Singleton<FreeHAutoPlay.ChaFileStars>.Instance.Rank(FileListControlExtension.MapInfoFileNameToStarName(info))).ToArray();
							if (Def.Debug)
							{
								MapInfo.Param[] array3 = array2.Where((MapInfo.Param mi) => 0 < mi.ThumbnailNightID).ToArray();
								if (array3.Length != 0)
								{
									array2 = array3;
								}
							}
							param = Utl.GetRandom((array2.Length != 0) ? array2 : array);
						}
						Utl.LogOutput(string.Format("Random Select Map: {0}, {1}{2}, {3}, {4}, MorningID: {5}, DayTimeID: {6}, EveningID: {7}, NightID: {8}", param.No, param.DisplayName, (param.DisplayName != param.MapName) ? ("(" + param.MapName + ")") : "", param.AssetName, param.AssetBundleName, param.ThumbnailMorningID, param.ThumbnailDayTimeID, param.ThumbnailEveningID, param.ThumbnailNightID));
						MethodInfo method = freeHScene.GetType().GetMethod("SetMapTimeZone", BindingFlags.NonPublic);
						if (null != method)
						{
							method.Invoke(param, null);
						}
						member.resultMapInfo.Value = param;
						RandomizeCharacter(member, AnimeGroupList.SEX.Female);
						RandomizeCharacter(member, AnimeGroupList.SEX.Male);
					}
				}
			});
		}

		private static void RandomizeCharacter(FreeHScene.Member member, AnimeGroupList.SEX sex)
		{
			if (member == null)
			{
				return;
			}
			Localize.Translate.Manager.ChaFileInfo[] array = Localize.Translate.Manager.CreateChaFileInfo((int)sex, sex == AnimeGroupList.SEX.Male);
			if (array == null || array.Length == 0)
			{
				return;
			}
			if (sex == AnimeGroupList.SEX.Male && 1 < array.Length)
			{
				array = array.Where((Localize.Translate.Manager.ChaFileInfo info) => info.info.FileName != "ill_male_03" && info.info.FileName != "ill_male_02").ToArray();
			}
			Localize.Translate.Manager.ChaFileInfo chaFileInfo = array[UnityEngine.Random.Range(0, array.Length)];
			if (sex == AnimeGroupList.SEX.Male)
			{
				member.resultPlayer.Value = new Player(chaFileInfo.chaFile, isRandomize: false);
				return;
			}
			member.resultHeroine.Value = new Heroine(chaFileInfo.chaFile, isRandomize: false);
			chaFileInfo = array[UnityEngine.Random.Range(0, array.Length)];
			member.resultPartner.Value = new Heroine(chaFileInfo.chaFile, isRandomize: false);
		}

		private static void ForceTransitionHProc()
		{
			if ("FreeH" != Manager.Scene.NowSceneNames[0] || !ConfigManager.Config.forceTransitionHProcEnter)
			{
				return;
			}
			UniTask.Void(async delegate
			{
				await UIUtl.WaitForFrame();
				string path = "/FreeHScene/Canvas/Panel/EnterBG/Enter";
				if (await UIUtl.WaitForInteractable<Button>(path))
				{
					UIUtl.InvokeButton(path);
				}
			});
		}

		private static void ForceTransitionCustomScene()
		{
			if ("Title" != Manager.Scene.NowSceneNames[0])
			{
				return;
			}
			UniTask.Void(async delegate
			{
				await UIUtl.WaitForFrame();
				string buttonPath = "/TitleScene/Canvas/Panel/Buttons/FirstButtons/Button Custom";
				if (await UIUtl.WaitForInteractable<Button>(buttonPath) && UIUtl.InvokeButton(buttonPath))
				{
					await UniTask.Yield();
					buttonPath = "/TitleScene/Canvas/Panel/Buttons/CustomButtons/Button Female";
					if (await UIUtl.WaitForInteractable<Button>(buttonPath) && UIUtl.InvokeButton(buttonPath))
					{
					}
				}
			});
		}
	}
}
