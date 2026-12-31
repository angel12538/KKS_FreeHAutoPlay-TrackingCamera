using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using ActionGame;
using AnimationLoader;
using ChaCustom;
using Cysharp.Threading.Tasks;
using HarmonyLib;
using Illusion.Extensions;
using InputAsRx.Triggers;
using KKS_Common;
using Localize.Translate;
using Manager;
using MessagePack;
using SaveData;
using Sideloader;
using TMPro;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace KKS_FreeHAutoPlay
{
	public class FreeHAutoPlay : MonoBehaviour
	{
		private enum PlayState
		{
			loop,
			spurt_male,
			spurt_female,
			spurt_same,
			o_male,
			o_female,
			o_same
		}

		public enum AutoSpeedType
		{
			none,
			half,
			range,
			interlock
		}

		public enum AutoSpeedLinkageType
		{
			range,
			max
		}

		public class StepTimer
		{
			public string stepName { get; private set; }

			public TimeSpan duration { get; private set; }

			public DateTime startTime { get; private set; }

			public DateTime endTime { get; private set; }

			public int voiceCount { get; private set; }

			public HVoiceCtrl.VoiceKind nowVoiceKind { get; private set; }

			public StepTimer(string name, int seconds)
			{
				stepName = name;
				duration = TimeSpan.FromSeconds(seconds);
			}

			public StepTimer(string name)
			{
				stepName = name;
				startTime = DateTime.Now;
			}

			public void SetStartTime()
			{
				startTime = DateTime.Now;
			}

			public void SetEndTime()
			{
				endTime = DateTime.Now;
			}

			public float ElapsedTime()
			{
				if (default(DateTime) == startTime)
				{
					return 0f;
				}
				if (default(DateTime) != endTime)
				{
					return (float)(endTime - startTime).TotalSeconds;
				}
				return (float)(DateTime.Now - startTime).TotalSeconds;
			}

			public void VoiceCheck()
			{
				if (nowVoiceKind != GVar.HSceneProc.voice.nowVoices[0].state)
				{
					nowVoiceKind = GVar.HSceneProc.voice.nowVoices[0].state;
					HVoiceCtrl.VoiceKind voiceKind = nowVoiceKind;
					if ((uint)(voiceKind - 2) <= 1u)
					{
						voiceCount++;
					}
				}
			}
		}

		[Serializable]
		public class Settings
		{
			[Serializable]
			public class PlaySettings : IComparable<PlaySettings>
			{
				public HFlag.EMode eMode;

				public int secondsWLoop;

				public int secondsMLoop;

				public int secondsSLoop;

				public int maxSpurtCount;

				public string[] spurtType;

				public int maxFinishCount;

				public string[] finishType;

				public int countdown;

				public PlaySettings()
				{
					secondsWLoop = (Def.Debug ? 10 : 40);
					secondsMLoop = (Def.Debug ? 10 : 40);
					secondsSLoop = (Def.Debug ? 10 : 40);
					maxSpurtCount = 3;
					spurtType = new string[0];
					maxFinishCount = 3;
					finishType = new string[0];
					countdown = 3;
				}

				public PlaySettings(HFlag.EMode mode)
					: this()
				{
					eMode = mode;
				}

				public static PlaySettings CreateFromJSON(string json)
				{
					PlaySettings result = null;
					try
					{
						result = JsonUtility.FromJson<PlaySettings>(json);
					}
					catch (Exception)
					{
					}
					return result;
				}

				public int CompareTo(PlaySettings compare)
				{
					return eMode.CompareTo(compare.eMode);
				}
			}

			public bool showInformation;

			public bool enableToggleHUI;

			public bool unlockAllAnimations;

			public bool extendActionSubMenu;

			public bool charaFileListAdditions;

			public bool clothesFileListAdditions;

			public bool mapSelectAdditions;

			public int[] speedRange;

			public bool showIndicator;

			public SortType sortType;

			public AutoSpeedType autoSpeedType;

			public FileListControlExtension.MapSortType mapSortType;

			[NonSerialized]
			public PlaySettings[] playSettingsArray;

			[NonSerialized]
			public SortControl[] sortControls;

			private static readonly string FILEPATH = Def.FILEPATH_BASE + "_Settings.json";

			public Settings()
			{
				showIndicator = true;
				showInformation = false;
				enableToggleHUI = false;
				unlockAllAnimations = false;
				extendActionSubMenu = false;
				charaFileListAdditions = false;
				sortType = SortType.Normal;
				autoSpeedType = AutoSpeedType.range;
				speedRange = new int[2] { 30, 90 };
				playSettingsArray = new PlaySettings[0];
				sortControls = new SortControl[0];
				mapSelectAdditions = false;
				mapSortType = FileListControlExtension.MapSortType.Normal;
			}

			public Settings(HFlag.EMode mode)
				: this()
			{
				playSettingsArray = playSettingsArray.Concat(new PlaySettings[1]
				{
					new PlaySettings(mode)
				}).ToArray();
			}

			public void Save()
			{
				string jsonSerializedData = JsonUtility.ToJson(this) + Environment.NewLine;
				Array.ForEach(playSettingsArray, delegate(PlaySettings ps)
				{
					jsonSerializedData = jsonSerializedData + JsonUtility.ToJson(ps) + Environment.NewLine;
				});
				Array.ForEach(sortControls, delegate(SortControl sc)
				{
					jsonSerializedData = jsonSerializedData + JsonUtility.ToJson(sc) + Environment.NewLine;
				});
				Utl.WriteTextFile(FILEPATH, jsonSerializedData);
			}

			public static Settings CreateFromJSON(string json)
			{
				Settings result = null;
				try
				{
					result = JsonUtility.FromJson<Settings>(json);
				}
				catch (Exception)
				{
				}
				return result;
			}

			public static Settings LoadSettings()
			{
				Settings settings = new Settings();
				if (!File.Exists(FILEPATH))
				{
					return settings;
				}
				foreach (string item in File.ReadLines(FILEPATH))
				{
					if (string.IsNullOrEmpty(item))
					{
						continue;
					}
					if (item.StartsWith("{\"showInformation\":"))
					{
						settings = CreateFromJSON(item);
						if (settings == null)
						{
							settings = new Settings();
						}
					}
					else if (item.StartsWith("{\"eMode\":") && settings != null)
					{
						PlaySettings playSettings = PlaySettings.CreateFromJSON(item);
						if (playSettings != null)
						{
							settings.playSettingsArray = settings.playSettingsArray.Concat(new PlaySettings[1] { playSettings }).ToArray();
						}
					}
					else if (item.StartsWith("{\"windowType\":") && settings != null)
					{
						SortControl sortControl = SortControl.CreateFromJSON(item);
						if (sortControl != null)
						{
							settings.sortControls = settings.sortControls.Concat(new SortControl[1] { sortControl }).ToArray();
						}
					}
				}
				return settings;
			}

			public PlaySettings GetPlaySettings(HFlag.EMode mode)
			{
				PlaySettings compare = new PlaySettings(mode);
				using (IEnumerator<PlaySettings> enumerator = playSettingsArray.Where((PlaySettings ps) => ps.CompareTo(compare) == 0).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						return enumerator.Current;
					}
				}
				return compare;
			}

			public void SetPlaySettings(PlaySettings playSettings)
			{
				for (int i = 0; playSettingsArray.Length > i; i++)
				{
					if (playSettings.CompareTo(playSettingsArray[i]) == 0)
					{
						playSettingsArray[i] = playSettings;
						return;
					}
				}
				playSettingsArray = playSettingsArray.Concat(new PlaySettings[1] { playSettings }).ToArray();
			}
		}

		public enum SortType
		{
			Normal,
			Category,
			Star,
			Times
		}

		public class AnimInfoStars
		{
			[Serializable]
			public class AnimInfoStar : IComparable<AnimInfoStar>
			{
				public HFlag.EMode mode;

				public int id;

				public string name;

				public int rank;

				public int playTimes;

				private static SemaphoreSlim semaphoreOnSave = new SemaphoreSlim(1, 1);

				public AnimInfoStar(HSceneProc.AnimationListInfo info)
				{
					mode = info.mode;
					id = info.id;
					name = info.nameAnimation;
					rank = 0;
					playTimes = 0;
				}

				public string ToJson()
				{
					return JsonUtility.ToJson(this);
				}

				public int CompareTo(AnimInfoStar compare)
				{
					int num = mode.CompareTo(compare.mode);
					if (num == 0)
					{
						num = id.CompareTo(compare.id);
					}
					if (num == 0)
					{
						num = name.CompareTo(compare.name);
					}
					return num;
				}

				public void Save()
				{
					semaphoreOnSave.Wait();
					try
					{
						_Save();
					}
					finally
					{
						semaphoreOnSave.Release();
					}
				}

				private void _Save()
				{
					string fILEPATH_ANIMINFOSTARS = Def.FILEPATH_ANIMINFOSTARS;
					StringBuilder stringBuilder = new StringBuilder();
					if (0 < rank || 0 < playTimes)
					{
						stringBuilder.Append(ToJson() + Environment.NewLine);
					}
					if (File.Exists(fILEPATH_ANIMINFOSTARS))
					{
						foreach (string item in File.ReadLines(fILEPATH_ANIMINFOSTARS))
						{
							if (!item.StartsWith("{\"mode\":"))
							{
								stringBuilder.Append(item + Environment.NewLine);
								continue;
							}
							if (!item.EndsWith("}"))
							{
								stringBuilder.Append(item + Environment.NewLine);
								continue;
							}
							AnimInfoStar animInfoStar = JsonUtility.FromJson<AnimInfoStar>(item);
							if (animInfoStar == null || animInfoStar.CompareTo(this) != 0)
							{
								stringBuilder.Append(item + Environment.NewLine);
							}
						}
					}
					Utl.WriteTextFile(fILEPATH_ANIMINFOSTARS, stringBuilder);
				}
			}

			public static AnimInfoStars Inst = null;

			private AnimInfoStar[] stars;

			private static readonly Vector2Int rankRange = new Vector2Int(0, 3);

			private Subject<(HSceneProc.AnimationListInfo, int)> m_OnCountUp;

			public IObservable<(HSceneProc.AnimationListInfo info, int times)> OnCountUp => m_OnCountUp;

			public AnimInfoStars()
			{
				Inst = null;
				m_OnCountUp = new Subject<(HSceneProc.AnimationListInfo, int)>();
				stars = new AnimInfoStar[0];
				HSceneProc rootComponent = Scene.GetRootComponent<HSceneProc>("HProc");
				if (null == rootComponent)
				{
					return;
				}
				FieldInfo field = rootComponent.GetType().GetField("lstUseAnimInfo", BindingFlags.Instance | BindingFlags.NonPublic);
				if (null == field)
				{
					return;
				}
				List<HSceneProc.AnimationListInfo>[] array = (List<HSceneProc.AnimationListInfo>[])field.GetValue(rootComponent);
				if (array == null)
				{
					return;
				}
				Inst = this;
				Array.ForEach(array, delegate(List<HSceneProc.AnimationListInfo> animInfos)
				{
					animInfos.ForEach(delegate(HSceneProc.AnimationListInfo info)
					{
						AddStar(info);
					});
				});
				Load();
			}

			public AnimInfoStar AddStar(HSceneProc.AnimationListInfo info)
			{
				stars = stars.Concat(new AnimInfoStar[1]
				{
					new AnimInfoStar(info)
				}).ToArray();
				return stars.Last();
			}

			public int Rank(HSceneProc.AnimationListInfo info)
			{
				if (info == null)
				{
					return 0;
				}
				int num = Array.FindIndex(stars, (AnimInfoStar s) => s.CompareTo(new AnimInfoStar(info)) == 0);
				if (-1 < num)
				{
					return stars[num].rank;
				}
				return 0;
			}

			public void Rank(HSceneProc.AnimationListInfo info, int rank)
			{
				if (info != null)
				{
					int num = Array.FindIndex(stars, (AnimInfoStar s) => s.CompareTo(new AnimInfoStar(info)) == 0);
					if (-1 < num)
					{
						stars[num].rank = Mathf.Clamp(rank, rankRange.x, rankRange.y);
						stars[num].Save();
					}
				}
			}

			public int PlayTimes(HSceneProc.AnimationListInfo info)
			{
				if (info == null)
				{
					return 0;
				}
				int num = Array.FindIndex(stars, (AnimInfoStar s) => s.CompareTo(new AnimInfoStar(info)) == 0);
				if (-1 < num)
				{
					return stars[num].playTimes;
				}
				return 0;
			}

			public void CountUp(HSceneProc.AnimationListInfo info)
			{
				if (info != null)
				{
					int num = Array.FindIndex(stars, (AnimInfoStar s) => s.CompareTo(new AnimInfoStar(info)) == 0);
					if (-1 < num)
					{
						stars[num].playTimes++;
						stars[num].Save();
						m_OnCountUp.OnNext((info, stars[num].playTimes));
					}
				}
			}

			public void Load()
			{
				string fILEPATH_ANIMINFOSTARS = Def.FILEPATH_ANIMINFOSTARS;
				if (!File.Exists(fILEPATH_ANIMINFOSTARS))
				{
					return;
				}
				foreach (string item in File.ReadLines(fILEPATH_ANIMINFOSTARS))
				{
					if (!item.StartsWith("{\"mode\":") || !item.EndsWith("}"))
					{
						continue;
					}
					AnimInfoStar animInfoStar = JsonUtility.FromJson<AnimInfoStar>(item);
					if (animInfoStar != null)
					{
						int num = Array.FindIndex(stars, (AnimInfoStar s) => s.CompareTo(animInfoStar) == 0);
						if (-1 < num)
						{
							stars[num].rank = Mathf.Clamp(animInfoStar.rank, rankRange.x, rankRange.y);
							stars[num].playTimes = animInfoStar.playTimes;
						}
					}
				}
			}
		}

		public class MenuActionPositionSize
		{
			public class PositionSize
			{
				public Vector3 position;

				public Vector2 size;

				public PositionSize(Vector3 position, Vector2 size)
					: this()
				{
					this.position = position;
					this.size = size;
				}

				public PositionSize()
				{
					position = Vector3.zero;
					size = Vector2.zero;
				}
			}

			public PositionSize menu;

			public PositionSize toggle;

			public PositionSize mask;

			public MenuActionPositionSize()
			{
				menu = null;
				toggle = null;
				mask = null;
			}
		}

		public class SettingsWindow : MonoBehaviour
		{
			private Rect windowRect;

			private Settings settings;

			private Settings defaultSettings;

			private Settings.PlaySettings playSettings;

			private Settings.PlaySettings defaultPlaySettings;

			private static readonly RangeFloat TimeRange = new RangeFloat(10f, 300f);

			private static readonly RangeFloat CountRange = new RangeFloat(1f, 10f);

			public Action SaveSettingsEventAction;

			public static void Toggle(bool open = true, int x = 0, int y = 0)
			{
				SettingsWindow componentInChildren = GVar.RootObj.GetComponentInChildren<SettingsWindow>();
				if (null != componentInChildren)
				{
					UnityEngine.Object.Destroy(componentInChildren.gameObject);
				}
				else if (open)
				{
					Utl.NewGameObject("SettingsWindow", GVar.RootObj.transform).AddComponent<SettingsWindow>().Initialize(x, y);
				}
			}

			public SettingsWindow()
			{
				windowRect = new Rect(0f, 0f, 500f, 720f);
				windowRect.position = Event.current.mousePosition / GVar.RootCanvas.scaleFactor + new Vector2Int(10, -80);
				settings = Settings.LoadSettings();
				playSettings = settings.GetPlaySettings(GVar.HFlag.mode);
				playSettings.countdown = Mathf.Clamp(playSettings.countdown, 3, 10);
				defaultSettings = new Settings();
				defaultPlaySettings = new Settings.PlaySettings(GVar.HFlag.mode);
			}

			public SettingsWindow Initialize(int x, int y)
			{
				if (0 < x && 0 < y)
				{
					windowRect.position = new Vector2(x, y);
				}
				return this;
			}

			private void Start()
			{
				UIUtl.GenericWindow genericWindow = base.gameObject.AddComponent<UIUtl.GenericWindow>().Initialize(windowRect, "Settings");
				genericWindow.OnCloseActionAsObservable.Subscribe(delegate
				{
					UnityEngine.Object.Destroy(base.gameObject);
				}).AddTo(this);
				MainPanel(genericWindow.OnMainActionAsObservable);
			}

			private void OnDestroy()
			{
				settings.SetPlaySettings(playSettings);
				settings.Save();
				SaveSettingsEventAction?.Invoke();
			}

			private void MainPanel(IObservable<Rect> stream)
			{
				float labelWidth = 0f;
				stream.Where((Rect _) => 0f == labelWidth).Take(1).Subscribe(delegate
				{
					labelWidth = GUI.skin.label.CalcSize("Finish repeat times: ").x;
				})
					.AddTo(this);
				stream = stream.Where((Rect _) => 0f < labelWidth);
				FreeHAutoPlay fhap = Inst;
				Inst?.GetComponent<AutoSpeed>();
				stream.Subscribe(delegate
				{
					if (1 == UIUtl.Button("", "All Reset"))
					{
						playSettings = new Settings.PlaySettings(playSettings.eMode);
						settings.speedRange = defaultSettings.speedRange;
					}
					playSettings.countdown = UIUtl.ValueControllerInt(labelWidth, "Countdown", playSettings.countdown, 1, 3, 10, reset: true, 3);
					using (new GUILayout.HorizontalScope())
					{
						UIUtl.Label(false, "Loop speed range:");
						int num = ((AutoSpeedType.range != fhap.NowAutoSpeedType) ? 1 : 0);
						string[] array = new string[2] { "ON", "OFF" };
						int num2 = UIUtl.ArrayToggle(horizontal: false, array, num);
						if (num != num2)
						{
							settings.autoSpeedType = ((num2 == 0) ? AutoSpeedType.range : AutoSpeedType.none);
							fhap.ChangeAutoSpeedType(settings.autoSpeedType);
						}
						UIUtl.Label(false, "(Experimental)");
						GUILayout.FlexibleSpace();
					}
					settings.speedRange[0] = UIUtl.ValueControllerInt(labelWidth, "Min", settings.speedRange[0], 5, 0, 100, reset: true, defaultSettings.speedRange[0]);
					settings.speedRange[1] = UIUtl.ValueControllerInt(labelWidth, "Max", settings.speedRange[1], 5, 0, 100, reset: true, defaultSettings.speedRange[1]);
					UIUtl.Label("Loop time(seconds):");
					playSettings.secondsWLoop = UIUtl.ValueControllerInt(labelWidth, "W", playSettings.secondsWLoop, 5, (int)TimeRange.MinValue, (int)TimeRange.MaxValue, reset: true, defaultPlaySettings.secondsWLoop);
					if (new HFlag.EMode[2]
					{
						HFlag.EMode.masturbation,
						HFlag.EMode.lesbian
					}.Contains(playSettings.eMode))
					{
						playSettings.secondsMLoop = UIUtl.ValueControllerInt(labelWidth, "M", playSettings.secondsMLoop, 5, (int)TimeRange.MinValue, (int)TimeRange.MaxValue, reset: true, defaultPlaySettings.secondsMLoop);
					}
					playSettings.secondsSLoop = UIUtl.ValueControllerInt(labelWidth, "S", playSettings.secondsSLoop, 5, (int)TimeRange.MinValue, (int)TimeRange.MaxValue, reset: true, defaultPlaySettings.secondsSLoop);
					playSettings.maxSpurtCount = UIUtl.ValueControllerInt(labelWidth, "Spurt repeat times", playSettings.maxSpurtCount, 1, (int)CountRange.MinValue, (int)CountRange.MaxValue, reset: true, defaultPlaySettings.maxSpurtCount);
					playSettings.maxFinishCount = UIUtl.ValueControllerInt(labelWidth, "Finish repeat times", playSettings.maxFinishCount, 1, (int)CountRange.MinValue, (int)CountRange.MaxValue, reset: true, defaultPlaySettings.maxFinishCount);
					UIUtl.HorizontalLine();
					bool flag = UIUtl.CheckBox(settings.showIndicator, "Show Indicator (Off: Show on Mouse Over)");
					if (settings.showIndicator != flag)
					{
						settings.showIndicator = flag;
						StatusBar.Instance?.SettingsShowIndicator(flag);
					}
					bool flag2 = UIUtl.CheckBox(settings.showInformation, "Show Information");
					if (settings.showInformation != flag2)
					{
						settings.showInformation = flag2;
						if (null != StatusBar.Instance)
						{
							StatusBar.Instance.InformationText.enabled = flag2;
						}
					}
					bool flag3 = UIUtl.CheckBox(settings.enableToggleHUI, "Toggle Show/Hide UI by Space key");
					if (settings.enableToggleHUI != flag3)
					{
						settings.enableToggleHUI = flag3;
					}
					bool flag4 = UIUtl.CheckBox(settings.unlockAllAnimations, "Unlock All Animations");
					if (settings.unlockAllAnimations != flag4)
					{
						settings.unlockAllAnimations = flag4;
						if (flag4)
						{
							UnlockAllAnimations();
						}
					}
					bool flag5 = UIUtl.CheckBox(settings.extendActionSubMenu, "Extend ActionSubMenu (Effective next load)");
					if (settings.extendActionSubMenu != flag5)
					{
						settings.extendActionSubMenu = flag5;
					}
					bool flag6 = UIUtl.CheckBox(settings.charaFileListAdditions, "Extend Select Female List (Effective next load)");
					if (settings.charaFileListAdditions != flag6)
					{
						settings.charaFileListAdditions = flag6;
					}
					bool flag7 = UIUtl.CheckBox(settings.clothesFileListAdditions, "Extend Select Clothes List (Effective next load)");
					if (settings.clothesFileListAdditions != flag7)
					{
						settings.clothesFileListAdditions = flag7;
					}
					bool flag8 = UIUtl.CheckBox(settings.mapSelectAdditions, "Extend Select Map List (Effective next load)");
					if (settings.mapSelectAdditions != flag8)
					{
						settings.mapSelectAdditions = flag8;
					}
				}).AddTo(this);
				stream.Subscribe(delegate
				{
					UIUtl.HorizontalLine();
					UIUtl.Label("Usage");
					UIUtl.Label("  [H] key: Toggle Play/Stop");
					UIUtl.Label("  [Space] key: Toggle Show/Hide UI");
					UIUtl.Label("  [Y] key: Toggle Show/Hide Camera");
					UIUtl.Label("  [Shift] + [Y] key: Next Camera");
					UIUtl.Label("  [Control] + [Y] key: Previous Camera");
				}).AddTo(this);
				stream.Where((Rect _) => ConfigManager.Config.privateUse).Subscribe(delegate
				{
					GUILayout.FlexibleSpace();
					UIUtl.HorizontalLine();
					EnableHooks = UIUtl.CheckBox(EnableHooks, "Enable Hooks");
				}).AddTo(this);
			}
		}

		private enum MoveMode
		{
			MOVE,
			COPY,
			TRASH
		}

		private class SortControls
		{
			public SortControl[] sortControls { get; private set; }

			public SortControls()
			{
				sortControls = new SortControl[4]
				{
					new SortControl(CustomFileWindow.FileWindowType.CharaLoad),
					new SortControl(CustomFileWindow.FileWindowType.CharaSave),
					new SortControl(CustomFileWindow.FileWindowType.CoordinateLoad),
					new SortControl(CustomFileWindow.FileWindowType.CoordinateSave)
				};
				Load();
			}

			public void Save()
			{
				Settings settings = Settings.LoadSettings();
				if (settings != null)
				{
					settings.sortControls = sortControls;
					settings.Save();
				}
			}

			private void Load()
			{
				Settings settings = Settings.LoadSettings();
				if (settings?.sortControls != null && sortControls.Length == settings.sortControls.Length)
				{
					sortControls = settings.sortControls;
				}
			}

			public SortControl SortControl(CustomFileWindow.FileWindowType windowType)
			{
				return Array.Find(sortControls, (SortControl sc) => windowType == sc.windowType);
			}

			public bool Update(CustomFileWindow.FileWindowType windowType, int sortType, bool sortAscend)
			{
				SortControl sortControl = SortControl(windowType);
				if (sortControl == null)
				{
					return false;
				}
				bool flag = sortControl.Update(sortType, sortAscend);
				switch (windowType)
				{
				case CustomFileWindow.FileWindowType.CharaLoad:
					return Copy(windowType, CustomFileWindow.FileWindowType.CharaSave) | flag;
				case CustomFileWindow.FileWindowType.CharaSave:
					return Copy(windowType, CustomFileWindow.FileWindowType.CharaLoad) | flag;
				case CustomFileWindow.FileWindowType.CoordinateLoad:
					return Copy(windowType, CustomFileWindow.FileWindowType.CoordinateSave) | flag;
				case CustomFileWindow.FileWindowType.CoordinateSave:
					return Copy(windowType, CustomFileWindow.FileWindowType.CoordinateLoad) | flag;
				default:
					return false;
				}
			}

			private bool Copy(CustomFileWindow.FileWindowType from, CustomFileWindow.FileWindowType to)
			{
				bool result = false;
				SortControl sortControl = SortControl(from);
				SortControl sortControl2 = SortControl(to);
				if (sortControl != null && sortControl2 != null)
				{
					if (sortControl2.sortMode != sortControl.sortMode)
					{
						sortControl2.sortMode = sortControl.sortMode;
						result = true;
					}
					if (sortControl2.sortType != sortControl.sortType)
					{
						sortControl2.sortType = sortControl.sortType;
						result = true;
					}
					if (sortControl2.sortAscend != sortControl.sortAscend)
					{
						sortControl2.sortAscend = sortControl.sortAscend;
						result = true;
					}
				}
				return result;
			}

			public override string ToString()
			{
				return string.Join(Environment.NewLine, sortControls.Select((SortControl sc) => $"{sc}"));
			}
		}

		[Serializable]
		public class SortControl
		{
			public enum Mode
			{
				NORMAL,
				STAR,
				TIMES,
				FILENAME
			}

			public CustomFileWindow.FileWindowType windowType;

			public int sortType;

			public bool sortAscend;

			public Mode sortMode;

			[NonSerialized]
			public bool sync;

			private Toggle[] toggles;

			public SortControl Clone => (SortControl)MemberwiseClone();

			public SortControl(CustomFileWindow.FileWindowType windowType)
			{
				this.windowType = windowType;
				sortMode = Mode.NORMAL;
				sortType = 1;
				sortAscend = false;
				sync = false;
				toggles = new Toggle[0];
			}

			public void SetToggles(Toggle[] toggles)
			{
				this.toggles = toggles;
			}

			public bool Update(int sortType, bool sortAscend)
			{
				bool result = false;
				Mode mode = SortMode();
				if (sortMode != mode)
				{
					sortMode = mode;
					result = true;
				}
				if (this.sortType != sortType)
				{
					this.sortType = sortType;
					result = true;
				}
				if (this.sortAscend != sortAscend)
				{
					this.sortAscend = sortAscend;
					result = true;
				}
				return result;
			}

			private Mode SortMode()
			{
				if (toggles == null || toggles.Length == 0)
				{
					return sortMode;
				}
				foreach (int item in Enumerable.Range(0, toggles.Length))
				{
					if (toggles[item].isOn)
					{
						switch (item)
						{
						case 0:
							return Mode.STAR;
						case 1:
							return Mode.TIMES;
						case 2:
							return Mode.FILENAME;
						}
					}
				}
				return Mode.NORMAL;
			}

			public static SortControl CreateFromJSON(string json)
			{
				SortControl result = null;
				try
				{
					result = JsonUtility.FromJson<SortControl>(json);
				}
				catch (Exception)
				{
				}
				return result;
			}

			public override string ToString()
			{
				return $"{windowType}({(int)windowType}), {sortMode}, {sortType}, {sortAscend}";
			}
		}

		public class ChaFileStars : Singleton<ChaFileStars>
		{
			[Serializable]
			public class ChaFileStar : IComparable<ChaFileStar>
			{
				public string fileName;

				public int rank;

				public int playTimes;

				private static SemaphoreSlim semaphoreOnSave = new SemaphoreSlim(1, 1);

				private ChaFileStar()
				{
					fileName = string.Empty;
					rank = 0;
					playTimes = 0;
				}

				public ChaFileStar(string fileName)
					: this()
				{
					this.fileName = Path.GetFileNameWithoutExtension(fileName);
				}

				public int CountUp()
				{
					return ++playTimes;
				}

				public static void CountUpAndSave(string fileName)
				{
					if (!string.IsNullOrWhiteSpace(fileName))
					{
						ChaFileStar chaFileStar = Load(fileName);
						chaFileStar?.CountUp();
						chaFileStar?.Save();
					}
				}

				public string ToJson()
				{
					return JsonUtility.ToJson(this);
				}

				public int CompareTo(ChaFileStar compare)
				{
					return fileName.CompareTo(compare.fileName);
				}

				public bool Empty()
				{
					if (0 >= rank)
					{
						return 0 >= playTimes;
					}
					return false;
				}

				public static ChaFileStar Load(string fileName)
				{
					if (string.IsNullOrWhiteSpace(fileName))
					{
						return null;
					}
					ChaFileStar chaFileStar = new ChaFileStar(fileName);
					string fILEPATH_CHAFILESTARS = Def.FILEPATH_CHAFILESTARS;
					if (!File.Exists(fILEPATH_CHAFILESTARS))
					{
						return chaFileStar;
					}
					foreach (string item in File.ReadLines(fILEPATH_CHAFILESTARS))
					{
						if (item.StartsWith("{\"fileName\":") && item.EndsWith("}"))
						{
							ChaFileStar chaFileStar2 = JsonUtility.FromJson<ChaFileStar>(item);
							if (chaFileStar2 != null && chaFileStar.CompareTo(chaFileStar2) == 0)
							{
								return chaFileStar2;
							}
						}
					}
					return chaFileStar;
				}

				public void Save()
				{
					semaphoreOnSave.Wait();
					try
					{
						_Save();
					}
					finally
					{
						semaphoreOnSave.Release();
					}
				}

				private void _Save()
				{
					string fILEPATH_CHAFILESTARS = Def.FILEPATH_CHAFILESTARS;
					StringBuilder stringBuilder = new StringBuilder();
					if (!Empty())
					{
						stringBuilder.Append(ToJson() + Environment.NewLine);
					}
					if (File.Exists(fILEPATH_CHAFILESTARS))
					{
						foreach (string item in File.ReadLines(fILEPATH_CHAFILESTARS))
						{
							if (!item.StartsWith("{\"fileName\":"))
							{
								stringBuilder.Append(item + Environment.NewLine);
								continue;
							}
							if (!item.EndsWith("}"))
							{
								stringBuilder.Append(item + Environment.NewLine);
								continue;
							}
							ChaFileStar chaFileStar = JsonUtility.FromJson<ChaFileStar>(item);
							if (chaFileStar == null || chaFileStar.CompareTo(this) != 0)
							{
								stringBuilder.Append(item + Environment.NewLine);
							}
						}
					}
					Utl.WriteTextFile(fILEPATH_CHAFILESTARS, stringBuilder);
				}
			}

			private ChaFileStar[] stars;

			public static readonly int MaxRange = 3;

			private static readonly Vector2Int rankRange = new Vector2Int(0, MaxRange);

			private Subject<ChaFileStar> m_OnCountUp;

			private Subject<ChaFileStar> m_OnChangeRank;

			public IObservable<ChaFileStar> OnCountUpAsObservable => m_OnCountUp;

			public IObservable<ChaFileStar> OnChangeRankAsObservable => m_OnChangeRank;

			public ChaFileStars()
			{
				stars = new ChaFileStar[0];
				m_OnCountUp = new Subject<ChaFileStar>();
				m_OnChangeRank = new Subject<ChaFileStar>();
			}

			public void Init(List<CustomFileInfo> lstFileInfo)
			{
				Init(lstFileInfo.Select((CustomFileInfo info) => info.FileName).ToArray());
			}

			public void Init(params string[] fileNames)
			{
				foreach (string item in fileNames.Where((string fileName) => !string.IsNullOrWhiteSpace(fileName) && Find(fileName) == null))
				{
					stars = stars.Concat(new ChaFileStar[1]
					{
						new ChaFileStar(item)
					}).ToArray();
				}
				Load();
			}

			public int Rank(string fileName)
			{
				return Find(fileName)?.rank ?? 0;
			}

			public void Rank(string fileName, int rank)
			{
				ChaFileStar chaFileStar = Find(fileName);
				if (chaFileStar != null)
				{
					chaFileStar.rank = Mathf.Clamp(rank, rankRange.x, rankRange.y);
					chaFileStar.Save();
					m_OnChangeRank.OnNext(chaFileStar);
				}
			}

			public int PlayTimes(string fileName)
			{
				return Find(fileName)?.playTimes ?? 0;
			}

			public void CountUp(string fileName)
			{
				ChaFileStar chaFileStar = Find(fileName);
				if (chaFileStar != null)
				{
					chaFileStar.playTimes++;
					chaFileStar.Save();
					m_OnCountUp.OnNext(chaFileStar);
				}
			}

			public ChaFileStar Find(string fileName)
			{
				if (string.IsNullOrWhiteSpace(fileName))
				{
					return null;
				}
				ChaFileStar ChaFileStar = new ChaFileStar(fileName);
				return Array.Find(stars, (ChaFileStar star) => star.CompareTo(ChaFileStar) == 0);
			}

			public void Load()
			{
				string fILEPATH_CHAFILESTARS = Def.FILEPATH_CHAFILESTARS;
				if (!File.Exists(fILEPATH_CHAFILESTARS))
				{
					return;
				}
				foreach (string item in File.ReadLines(fILEPATH_CHAFILESTARS))
				{
					if (!item.StartsWith("{\"fileName\":") || !item.EndsWith("}"))
					{
						continue;
					}
					ChaFileStar chaFileStar = JsonUtility.FromJson<ChaFileStar>(item);
					if (chaFileStar != null)
					{
						int num = Array.FindIndex(stars, (ChaFileStar s) => s.CompareTo(chaFileStar) == 0);
						if (-1 < num)
						{
							stars[num].rank = Mathf.Clamp(chaFileStar.rank, rankRange.x, rankRange.y);
							stars[num].playTimes = chaFileStar.playTimes;
						}
					}
				}
			}
		}

		private AutoSpeed autoSpeed;

		private StatusBar statusBar;

		public static bool EnableHooks = true;

		private GameObject inAutoPlayObj;

		private SortType currentSortType;

		private readonly int[] AIBUVOICEARRAY1 = new int[7] { 0, 1, 1, 2, 3, 4, 4 };

		private readonly int[,] AIBUVOICEARRAY2 = new int[10, 6]
		{
			{ -1, 111, 113, 115, 117, -1 },
			{ -1, 123, 119, 121, -1, -1 },
			{ -1, 131, 125, 127, 129, -1 },
			{ -1, 137, 133, -1, 135, -1 },
			{ -1, -1, 139, -1, -1, -1 },
			{ -1, -1, -1, -1, -1, -1 },
			{ -1, -1, -1, -1, -1, -1 },
			{ -1, -1, -1, -1, -1, -1 },
			{ -1, -1, -1, -1, -1, -1 },
			{ -1, -1, -1, -1, -1, -1 }
		};

		private HFlag.EMode eMode;

		private float maleGauge;

		private float femaleGauge;

		private float loopSpeed;

		private bool isSW;

		private static readonly BindingFlags BF = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private AutoSpeedType autoSpeedType;

		private AutoSpeedLinkageType autoSpeedLinkageType;

		private int autoSpeedHalfVal;

		private float autoSpeedMin;

		private float autoSpeedMax;

		private float autoSpeedAibuClickTimer;

		private bool autoSpeedAibuClickFlag;

		private bool autoRestart;

		private bool autoRestartWait;

		public bool autoOrgaMale;

		public bool autoOrgaFemale;

		private Coroutine coAutoRestart;

		private Coroutine coAutoRestartInsert;

		private bool isHookSpeed;

		public List<StepTimer> stepTimerList = new List<StepTimer>();

		public List<StepTimer> playLog = new List<StepTimer>();

		private static SemaphoreSlim semaphorePlayH = new SemaphoreSlim(1, 1);

		private string nowAutoPlayName;

		private int spurtCount = 99;

		private int maxSpurtCount;

		private HFlag.FinishKind lastFinishKind;

		private int finishCount = 99;

		private int maxFinishCount;

		private DateTime autoPlayStartTime;

		private int autoPlayStartFrame;

		private HFlag.EMode lastEMode;

		private ReactiveProperty<bool> inAutoPlayRP;

		private bool cancel;

		private bool startAutoPlaySonyu;

		private static List<HSceneProc.AnimationListInfo>[] lstAnimInfo;

		private static List<HSceneProc.AnimationListInfo>[] lstUseAnimInfo;

		private static List<HSceneProc.AnimationListInfo>[] lstUseAnimInfoBackup;

		private static readonly Color starColorOn = Color.yellow;

		private static readonly Color starColorOff = new Color(Color.white.r, Color.white.g, Color.white.b, 0.7f);

		private static MenuActionPositionSize menuActionPositionSize = null;

		private static CompositeDisposable timesTextDisposables = new CompositeDisposable(200);

		private static Transform[] initialOrder = new Transform[0];

		private static Transform[] addedAnimations = new Transform[0];

		private static ReactiveProperty<string> appendMenuFilterRP = new ReactiveProperty<string>(string.Empty);

		private static SortControls sortControls = new SortControls();

		private static Dictionary<int, byte[]> initialAccessoryDic = null;

		public static FreeHAutoPlay Inst { get; private set; } = null;

		public string nowAnimStateName { get; private set; } = "";

		public bool changeAnimStateName { get; private set; }

		public AutoSpeedType NowAutoSpeedType => autoSpeedType;

		public static bool CanAutoPlay
		{
			get
			{
				if (null == GVar.HFlag)
				{
					return false;
				}
				switch (GVar.HFlag.mode)
				{
				case HFlag.EMode.sonyu:
				case HFlag.EMode.masturbation:
				case HFlag.EMode.lesbian:
				case HFlag.EMode.sonyu3P:
				case HFlag.EMode.sonyu3PMMF:
					return true;
				default:
					return false;
				}
			}
		}

		public FreeHAutoPlay()
		{
			Inst = this;
			autoSpeed = null;
			statusBar = null;
			lstAnimInfo = null;
			lstUseAnimInfo = null;
			lstUseAnimInfoBackup = null;
		}

		public FreeHAutoPlay Initialize(StatusBar statusBar)
		{
			this.statusBar = statusBar;
			return this;
		}

		private void Start()
		{
			currentSortType = Settings.LoadSettings().sortType;
			autoSpeed = base.gameObject.AddComponent<AutoSpeed>();
			LoadIni();
			if (Def.Debug)
			{
				(from _ in this.UpdateAsObservable()
					where "HProc" == Scene.NowSceneNames[0]
					select _).Subscribe(delegate
				{
				}).AddTo(this);
			}
			inAutoPlayRP = new ReactiveProperty<bool>(initialValue: false);
			inAutoPlayObj = Utl.NewGameObject("inAutoPlay", GVar.RootObj.transform);
			inAutoPlayObj.SetActive(inAutoPlayRP.Value);
			inAutoPlayRP.Subscribe(delegate(bool on)
			{
				inAutoPlayObj.SetActive(on);
			}).AddTo(this);
		}

		private void OnDestroy()
		{
			Settings settings = Settings.LoadSettings();
			if (settings.sortType != currentSortType)
			{
				settings.sortType = currentSortType;
				settings.Save();
			}
			UnityEngine.Object.Destroy(inAutoPlayObj);
			UnityEngine.Object.Destroy(autoSpeed);
			Inst = null;
		}

		private void Update()
		{
			isHookSpeed = false;
			if ("HProc" != Scene.NowSceneNames[0])
			{
				return;
			}
			changeAnimStateName = nowAnimStateName != GVar.HFlag.nowAnimStateName;
			if (changeAnimStateName)
			{
				if (0 < playLog.Count)
				{
					playLog.Last().SetEndTime();
					SeqLog($"{nowAnimStateName}: End({playLog.Last().ElapsedTime():G3})");
				}
				else if (!string.IsNullOrEmpty(nowAnimStateName))
				{
					SeqLog(nowAnimStateName + ": End");
				}
				SeqLog(GVar.HFlag.nowAnimStateName + ": Start");
				nowAnimStateName = GVar.HFlag.nowAnimStateName;
				playLog.Add(new StepTimer(nowAnimStateName));
			}
			AutoRestart();
			if (eMode != GVar.HFlag.mode)
			{
				Utl.LogOutput($"Change EMode: {eMode} -> {GVar.HFlag.mode}({GVar.HFlag.nowAnimStateName})");
				eMode = GVar.HFlag.mode;
				if (CanAutoSpeed())
				{
					autoSpeed.enabled = autoSpeedType > AutoSpeedType.none;
					if (autoSpeed.enabled)
					{
						autoSpeed.OnDestTimer();
					}
				}
				else
				{
					autoSpeed.enabled = false;
				}
				autoRestartWait = false;
			}
			ProcAutoSpeed();
			AutoOrga();
			UpdateGauge();
			AutoPlaySonyu();
			void SeqLog(string log)
			{
				TimeSpan timeSpan = DateTime.Now - autoPlayStartTime;
				Utl.LogOutput(timeSpan.ToString("mm\\:ss\\.ff") + " " + log);
			}
		}

		private void LoadIni()
		{
			autoSpeed.Init(ChangeSW, 10f, 20f, isAutoSW: false);
			ChangeAutoOrga(male: true, enabled: false);
			ChangeAutoOrga(male: false, enabled: false);
			ChangeAutoRestart(enabled: false);
			autoSpeedMin = 0.3f;
			autoSpeedMax = 0.9f;
			autoSpeedLinkageType = AutoSpeedLinkageType.range;
			ChangeSpeedHalf(1);
			Settings settings = Settings.LoadSettings();
			AutoSpeedType autoSpeedType = settings.autoSpeedType;
			if (autoSpeedType == AutoSpeedType.none || autoSpeedType == AutoSpeedType.range)
			{
				ChangeAutoSpeedType(settings.autoSpeedType);
			}
			else
			{
				ChangeAutoSpeedType(AutoSpeedType.range);
			}
		}

		private bool CanSpeed()
		{
			HFlag.EMode eMode = this.eMode;
			if ((uint)(eMode - 1) <= 1u || (uint)(eMode - 6) <= 3u)
			{
				return true;
			}
			return false;
		}

		private bool CanAutoSpeed()
		{
			HFlag.EMode eMode = this.eMode;
			if ((uint)eMode <= 2u || (uint)(eMode - 6) <= 3u)
			{
				return true;
			}
			return false;
		}

		private bool CanAutoSpeedProc()
		{
			string text = GVar.HFlag.nowAnimStateName;
			if (eMode == HFlag.EMode.aibu)
			{
				return text.Contains("_Idle");
			}
			if (eMode == HFlag.EMode.houshi || eMode == HFlag.EMode.houshi3P || eMode == HFlag.EMode.houshi3PMMF)
			{
				if (!GVar.HFlag.rely)
				{
					if (!text.Contains("WLoop"))
					{
						return text.Contains("SLoop");
					}
					return true;
				}
				return false;
			}
			if (eMode == HFlag.EMode.sonyu || eMode == HFlag.EMode.sonyu3P || eMode == HFlag.EMode.sonyu3PMMF)
			{
				if (!text.Contains("WLoop"))
				{
					return text.Contains("SLoop");
				}
				return true;
			}
			return false;
		}

		internal void ApplySpeed()
		{
			if (isHookSpeed && eMode != HFlag.EMode.aibu)
			{
				GVar.HFlag.speedCalc = autoSpeed.now;
			}
		}

		private void ProcAutoSpeed()
		{
			if (!autoSpeed.enabled || !CanAutoSpeedProc())
			{
				return;
			}
			if (autoSpeedType == AutoSpeedType.interlock)
			{
				switch (eMode)
				{
				case HFlag.EMode.aibu:
					GVar.HFlag.speed = autoSpeed.now;
					AibuAuto();
					autoSpeed.SetDest(GVar.HFlag.gaugeFemale * 0.01f);
					return;
				case HFlag.EMode.houshi:
				case HFlag.EMode.houshi3P:
				case HFlag.EMode.houshi3PMMF:
					isHookSpeed = true;
					autoSpeed.SetDest(GVar.HFlag.gaugeMale / 0.7f * 0.01f);
					return;
				}
				isHookSpeed = true;
				if (autoSpeedLinkageType == AutoSpeedLinkageType.range)
				{
					autoSpeed.SetDest(GVar.HFlag.gaugeMale * 0.01f, GVar.HFlag.gaugeFemale * 0.01f);
				}
				else
				{
					autoSpeed.SetDest(Mathf.Max(GVar.HFlag.gaugeMale * 0.01f, GVar.HFlag.gaugeFemale * 0.01f));
				}
			}
			else if (eMode == HFlag.EMode.aibu)
			{
				AibuAuto();
			}
			else
			{
				isHookSpeed = true;
			}
		}

		private void AibuAuto()
		{
			if (autoSpeedAibuClickFlag)
			{
				autoSpeedAibuClickFlag = false;
				GVar.HFlag.FinishDrag();
				GVar.HSceneProc.hand.action = HandCtrl.HandAction.none;
			}
			if ((autoSpeedAibuClickTimer -= Time.deltaTime) <= 0f && (nowAnimStateName == "M_Idle" || nowAnimStateName == "A_Idle" || nowAnimStateName == "S_Idle"))
			{
				HandCtrl.AibuItem[] value = Traverse.Create(GVar.HSceneProc.hand).Field("useAreaItems").GetValue<HandCtrl.AibuItem[]>();
				for (int i = 0; i < value.Length; i++)
				{
					if (value[i] == null)
					{
						continue;
					}
					HandCtrl.AibuColliderKind kindTouch = value[i].kindTouch;
					if (MathfEx.IsRange(HandCtrl.AibuColliderKind.muneL, kindTouch, HandCtrl.AibuColliderKind.siriR, isEqual: true))
					{
						Traverse.Create(GVar.HSceneProc.hand).Field("actionUseItem").SetValue(value[i].idUse);
						GVar.HFlag.DragStart();
						GVar.HSceneProc.hand.action = HandCtrl.HandAction.judge;
						autoSpeedAibuClickTimer = UnityEngine.Random.Range(0.7f, 3f);
						autoSpeedAibuClickFlag = true;
						HandCtrl.AibuItem[] value2 = Traverse.Create(GVar.HSceneProc.hand).Field("useItems").GetValue<HandCtrl.AibuItem[]>();
						int num = (int)(value2[value[i].idUse].kindTouch - 1);
						if (GVar.HSceneProc.voice.nowVoices[0].state == HVoiceCtrl.VoiceKind.breath)
						{
							GVar.HFlag.voice.playVoices[0] = AIBUVOICEARRAY2[value2[value[i].idUse].idObj, AIBUVOICEARRAY1[num]];
						}
						break;
					}
				}
			}
			GVar.HFlag.speed = autoSpeed.now;
			GVar.HFlag.FemaleGaugeUp(GVar.HFlag.speed * 5f * GVar.HFlag.rateDragGauge, _force: false, GVar.HSceneProc.hand.nowMES.stateMotion == 0);
		}

		private void ChangeAutoSpeedEnable(bool enabled)
		{
			if (CanAutoSpeed())
			{
				autoSpeed.enabled = enabled;
			}
		}

		public void ChangeAutoSpeedType(AutoSpeedType type)
		{
			if (!CanAutoSpeed())
			{
				return;
			}
			autoSpeedType = type;
			autoSpeed.enabled = type > AutoSpeedType.none;
			switch (type)
			{
			case AutoSpeedType.half:
				if (autoSpeedHalfVal == 1)
				{
					autoSpeed.mode = AutoSpeed.Mode.range_halfFull;
				}
				else
				{
					autoSpeed.mode = AutoSpeed.Mode.range_halfHalf;
				}
				autoSpeed.SetMinMax((autoSpeedHalfVal != 2) ? 0f : AutoSpeed.halfHigh, (autoSpeedHalfVal != 0) ? 1f : AutoSpeed.halfLow);
				autoSpeed.OnDestTimer();
				break;
			default:
				autoSpeed.mode = AutoSpeed.Mode.point;
				break;
			case AutoSpeedType.range:
				autoSpeed.mode = AutoSpeed.Mode.range;
				autoSpeed.SetMinMax(autoSpeedMin, autoSpeedMax);
				autoSpeed.OnDestTimer();
				break;
			}
		}

		private void ChangeSW(bool isOn)
		{
			isSW = isOn;
			bool flag;
			if (GVar.HFlag.mode == HFlag.EMode.houshi || GVar.HFlag.mode == HFlag.EMode.houshi3P || GVar.HFlag.mode == HFlag.EMode.houshi3PMMF)
			{
				flag = GVar.HFlag.voice.loopMotionAorB;
			}
			else
			{
				HActionBase hActionBase = NowActionProc();
				if (hActionBase == null)
				{
					return;
				}
				if (GVar.HFlag.mode == HFlag.EMode.sonyu)
				{
					flag = Traverse.Create((HSonyu)hActionBase).Field("isSW").GetValue<bool>();
				}
				else if (GVar.HFlag.mode == HFlag.EMode.sonyu3P)
				{
					flag = Traverse.Create((H3PSonyu)hActionBase).Field("isSW").GetValue<bool>();
				}
				else
				{
					if (GVar.HFlag.mode != HFlag.EMode.sonyu3PMMF)
					{
						return;
					}
					flag = Traverse.Create((H3PDarkSonyu)hActionBase).Field("isSW").GetValue<bool>();
				}
			}
			if (isOn != flag)
			{
				GVar.HFlag.click = HFlag.ClickKind.motionchange;
				autoSpeed.SetSW(isOn);
			}
		}

		private void ChangeSpeed(float speed)
		{
			loopSpeed = speed;
			GVar.HFlag.speedCalc = loopSpeed;
		}

		private void ChangeSpeedHalf(int speed)
		{
			autoSpeedHalfVal = speed;
			ChangeAutoSpeedType(AutoSpeedType.half);
		}

		private void ChangeMaleGauge(float val)
		{
			maleGauge = val;
			GVar.HFlag.gaugeMale = val;
		}

		private void ChangeFemaleGauge(float val)
		{
			femaleGauge = val;
			GVar.HFlag.gaugeFemale = val;
		}

		private void UpdateGauge()
		{
			maleGauge = GVar.HFlag.gaugeMale;
			femaleGauge = GVar.HFlag.gaugeFemale;
			loopSpeed = GVar.HFlag.speedCalc;
		}

		private void ChangeAutoRestart(bool enabled)
		{
			autoRestart = enabled;
			autoRestartWait = false;
		}

		private void ChangeAutoOrga(bool male, bool enabled)
		{
			if (male)
			{
				autoOrgaMale = enabled;
			}
			else
			{
				autoOrgaFemale = enabled;
			}
		}

		private void AutoOrga()
		{
			if (autoOrgaMale && !(GVar.HFlag.gaugeMale < 100f))
			{
				switch (eMode)
				{
				case HFlag.EMode.houshi:
					AutoOrgaMale(!GVar.HSceneProc.sprite.IsHoushiAutoFinish());
					break;
				case HFlag.EMode.sonyu:
					AutoOrgaMale(!GVar.HSceneProc.sprite.IsSonyuAutoFinish(), ignoreTaii: true);
					break;
				case HFlag.EMode.houshi3P:
					AutoOrgaMale(!GVar.HSceneProc.sprite.Is3PHoushiAutoFinish());
					break;
				case HFlag.EMode.sonyu3P:
					AutoOrgaMale(!GVar.HSceneProc.sprite.IsSonyu3PAutoFinish(), ignoreTaii: true);
					break;
				case HFlag.EMode.houshi3PMMF:
					AutoOrgaMale(!GVar.HSceneProc.sprite.IsHoushi3PDarkAutoFinish());
					break;
				case HFlag.EMode.sonyu3PMMF:
					AutoOrgaMale(!GVar.HSceneProc.sprite.IsSonyu3PDarkAutoFinish(), ignoreTaii: true);
					break;
				case HFlag.EMode.masturbation:
				case HFlag.EMode.peeping:
				case HFlag.EMode.lesbian:
					break;
				}
			}
		}

		private void AutoOrgaMale(bool inside, bool ignoreTaii = false)
		{
			if (!ignoreTaii && (GVar.HFlag.nowAnimationInfo.sysTaii == 0 || GVar.HFlag.nowAnimationInfo.sysTaii == 1))
			{
				inside = false;
			}
			GVar.HFlag.click = (inside ? HFlag.ClickKind.inside : HFlag.ClickKind.outside);
		}

		internal void Postfix_FemaleGaugeUp()
		{
			if (!autoOrgaFemale && GVar.HFlag.gaugeFemale >= 100f)
			{
				GVar.HFlag.gaugeFemale = 99f;
			}
		}

		private bool Is3P()
		{
			HFlag.EMode mode = GVar.HFlag.mode;
			if ((uint)(mode - 6) <= 3u)
			{
				return true;
			}
			return false;
		}

		private void MyStopAllCoroutines()
		{
			if (coAutoRestart != null)
			{
				StopCoroutine(coAutoRestart);
			}
			if (coAutoRestartInsert != null)
			{
				StopCoroutine(coAutoRestartInsert);
			}
			coAutoRestart = null;
			coAutoRestartInsert = null;
		}

		private void AutoRestart()
		{
			if (autoRestart && CanSpeed())
			{
				if (nowAnimStateName.Contains("Loop"))
				{
					autoRestartWait = false;
				}
				else if (((eMode != HFlag.EMode.houshi && eMode != HFlag.EMode.houshi3P && eMode != HFlag.EMode.houshi3PMMF) || !GVar.HFlag.rely) && !autoRestartWait && nowAnimStateName.EndsWith("_A"))
				{
					autoRestartWait = true;
					MyStopAllCoroutines();
					coAutoRestart = StartCoroutine(CoAutoRestart());
				}
			}
		}

		private IEnumerator CoAutoRestart()
		{
			if (!autoRestartWait)
			{
				yield break;
			}
			yield return new WaitForSeconds(10f);
			if (!autoRestartWait)
			{
				yield break;
			}
			while (GVar.HSceneProc.voice.nowVoices[0].state != HVoiceCtrl.VoiceKind.breath)
			{
				yield return new WaitForSeconds(3f);
			}
			while (Is3P() && GVar.HSceneProc.voice.nowVoices[1].state != HVoiceCtrl.VoiceKind.breath)
			{
				yield return new WaitForSeconds(3f);
			}
			if (!autoRestartWait)
			{
				yield break;
			}
			if (eMode == HFlag.EMode.houshi || eMode == HFlag.EMode.houshi3P || eMode == HFlag.EMode.houshi3PMMF)
			{
				GVar.HFlag.click = HFlag.ClickKind.again;
				autoRestartWait = false;
			}
			else if (nowAnimStateName.EndsWith("OUT_A"))
			{
				if (((GVar.HFlag.selectAnimationListInfo == null) ? GVar.HFlag.nowAnimationInfo.paramFemale.isAnal : GVar.HFlag.selectAnimationListInfo.paramFemale.isAnal) && GVar.HFlag.isAnalInsertOK && Utl.RandomBool)
				{
					GVar.HFlag.click = (Utl.RandomBool ? HFlag.ClickKind.insert_anal : HFlag.ClickKind.insert_anal_voice);
				}
				else
				{
					int num = ((GVar.HFlag.mode >= HFlag.EMode.houshi3P) ? (GVar.HFlag.nowAnimationInfo.id % 2) : 0);
					if (!GVar.HFlag.isInsertOK[num])
					{
						GVar.HFlag.isCondom = true;
						ChaControl value = Traverse.Create(GVar.HSceneProc).Field("male").GetValue<ChaControl>();
						if (null != value)
						{
							value.chaFile.status.visibleGomu = true;
						}
						GVar.HSceneProc.sprite.SetCondom(_isOn: true);
					}
					GVar.HFlag.click = (Utl.RandomBool ? HFlag.ClickKind.insert : HFlag.ClickKind.insert_voice);
				}
				if (coAutoRestartInsert != null)
				{
					StopCoroutine(coAutoRestartInsert);
				}
				StartCoroutine(CoAutoRestartInsert());
			}
			else
			{
				GVar.HFlag.click = HFlag.ClickKind.speedup;
				autoRestartWait = false;
			}
		}

		private IEnumerator CoAutoRestartInsert()
		{
			yield return new WaitForSeconds(3f);
			if (autoRestartWait)
			{
				while (GVar.HSceneProc.voice.nowVoices[0].state != HVoiceCtrl.VoiceKind.breath)
				{
					yield return new WaitForSeconds(3f);
				}
				while (Is3P() && GVar.HSceneProc.voice.nowVoices[1].state != HVoiceCtrl.VoiceKind.breath)
				{
					yield return new WaitForSeconds(3f);
				}
				if (autoRestartWait)
				{
					GVar.HFlag.click = HFlag.ClickKind.speedup;
					autoRestartWait = false;
				}
			}
		}

		private void ForcePlayAibu(PlayState state, HActionBase proc)
		{
			if (state == PlayState.o_female)
			{
				Voice.StopAll(isLoopStop: false);
				GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
				GVar.HSceneProc.hand.ForceFinish();
				for (int i = 0; i < 3; i++)
				{
					GVar.HSceneProc.hand.DetachItemByUseItem(i);
				}
				proc.SetPlay("Orgasm_Start");
				GVar.HFlag.AddAibuOrg();
				GVar.HFlag.voice.playVoices[0] = 142;
			}
		}

		private void ForcePlayHoushi(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			switch (state)
			{
			case PlayState.loop:
				proc.SetPlay(isSW ? "SLoop" : "WLoop");
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetHoushiActionButtonActive(_active: false);
				GVar.HSceneProc.sprite.SetHoushiActionButtonActive(_active: true, 2);
				GVar.HSceneProc.sprite.SetHoushiActionButtonActive(_active: true, 3);
				GVar.HSceneProc.sprite.houshi.imageCtrlPad.OnChangeValue(1);
				GVar.HFlag.speedHoushi = 0;
				GVar.HFlag.SetHoushiPlay();
				GVar.HFlag.voice.SetHoushiIdleTime();
				if (GVar.HFlag.gaugeMale >= 70f)
				{
					GVar.HFlag.gaugeMale = 35f;
				}
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_male:
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 70f;
				}
				GVar.HFlag.click = HFlag.ClickKind.OLoop;
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.o_male:
				if (GVar.HFlag.nowAnimationInfo.sysTaii != 0 && GVar.HFlag.nowAnimationInfo.sysTaii != 1 && !GVar.HSceneProc.sprite.IsHoushiAutoFinish())
				{
					proc.SetPlay("IN_Start");
					GVar.HFlag.voice.playVoices[0] = 205;
				}
				else
				{
					proc.SetPlay("M_OUT_Start");
					GVar.HFlag.voice.playVoices[0] = (Utl.RandomBool ? 204 : 206);
				}
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetHoushiActionButtonActive(_active: false);
				GVar.HSceneProc.sprite.houshi.imageCtrlPad.OnChangeValue(-1);
				GVar.HFlag.timeDecreaseGaugeCalc = 0f;
				break;
			case PlayState.spurt_female:
			case PlayState.spurt_same:
				break;
			}
		}

		private void ForcePlayHoushi3P(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			GVar.HSceneProc.voice.nowVoices[1].state = HVoiceCtrl.VoiceKind.breath;
			switch (state)
			{
			case PlayState.loop:
				proc.SetPlay(isSW ? "SLoop" : "WLoop");
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetHoushi3PActionButtonActive(_active: false);
				GVar.HSceneProc.sprite.SetHoushi3PActionButtonActive(_active: true, 2);
				GVar.HSceneProc.sprite.SetHoushi3PActionButtonActive(_active: true, 3);
				GVar.HSceneProc.sprite.houshi3P.imageCtrlPad.OnChangeValue(1);
				GVar.HFlag.speedHoushi = 0;
				GVar.HFlag.SetHoushiPlay();
				GVar.HFlag.voice.SetHoushiIdleTime();
				if (GVar.HFlag.gaugeMale >= 70f)
				{
					GVar.HFlag.gaugeMale = 35f;
				}
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_male:
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 70f;
				}
				GVar.HFlag.click = HFlag.ClickKind.OLoop;
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.o_male:
			{
				bool num = GVar.HFlag.nowAnimationInfo.sysTaii != 0 && GVar.HFlag.nowAnimationInfo.sysTaii != 1 && !GVar.HSceneProc.sprite.Is3PHoushiAutoFinish();
				int random = Utl.Random01;
				if (num)
				{
					proc.SetPlay("IN_Start");
					GVar.HFlag.voice.playVoices[random] = (Utl.RandomBool ? 707 : 713);
					GVar.HFlag.voice.playVoices[random ^ 1] = 713;
				}
				else
				{
					proc.SetPlay("M_OUT_Start");
					GVar.HFlag.voice.playVoices[0] = (Utl.RandomBool ? 706 : 708);
					GVar.HFlag.voice.playVoices[1] = (Utl.RandomBool ? 706 : 708);
				}
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetHoushi3PActionButtonActive(_active: false);
				GVar.HSceneProc.sprite.houshi3P.imageCtrlPad.OnChangeValue(-1);
				GVar.HFlag.timeDecreaseGaugeCalc = 0f;
				break;
			}
			case PlayState.spurt_female:
			case PlayState.spurt_same:
				break;
			}
		}

		private void ForcePlayHoushi3PMMF(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			GVar.HSceneProc.voice.nowVoices[1].state = HVoiceCtrl.VoiceKind.breath;
			switch (state)
			{
			case PlayState.loop:
				proc.SetPlay(isSW ? "SLoop" : "WLoop");
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetHoushi3PDarkActionButtonActive(_active: false);
				GVar.HSceneProc.sprite.SetHoushi3PDarkActionButtonActive(_active: true, 9);
				GVar.HSceneProc.sprite.SetHoushi3PDarkActionButtonActive(_active: true, 10);
				GVar.HSceneProc.sprite.houshi3PDark.imageCtrlPad.OnChangeValue(1);
				GVar.HFlag.speedHoushi = 0;
				GVar.HFlag.SetHoushiPlay();
				GVar.HFlag.voice.SetHoushiIdleTime();
				if (GVar.HFlag.gaugeMale >= 70f)
				{
					GVar.HFlag.gaugeMale = 35f;
				}
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_male:
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 70f;
				}
				GVar.HFlag.click = HFlag.ClickKind.OLoop;
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.o_male:
				if (GVar.HFlag.nowAnimationInfo.sysTaii != 0 && GVar.HFlag.nowAnimationInfo.sysTaii != 1 && !GVar.HSceneProc.sprite.IsHoushi3PDarkAutoFinish())
				{
					proc.SetPlay("IN_Start");
					GVar.HFlag.voice.playVoices[0] = 907;
				}
				else
				{
					proc.SetPlay("M_OUT_Start");
					GVar.HFlag.voice.playVoices[0] = (Utl.RandomBool ? 908 : 906);
				}
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetHoushi3PDarkActionButtonActive(_active: false);
				GVar.HSceneProc.sprite.houshi3PDark.imageCtrlPad.OnChangeValue(-1);
				GVar.HFlag.timeDecreaseGaugeCalc = 0f;
				break;
			case PlayState.spurt_female:
			case PlayState.spurt_same:
				break;
			}
		}

		private void ForcePlaySonyu(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			int num = ((Game.isAddH && GVar.HFlag.nowAnimationInfo.isFemaleInitiative) ? 38 : 0);
			switch (state)
			{
			case PlayState.loop:
				proc.SetPlay((!GVar.HFlag.isAnalPlay) ? (isSW ? "SLoop" : "WLoop") : (isSW ? "A_SLoop" : "A_WLoop"));
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetSonyuActionButtonActive(_active: false);
				SetHActionIsAuto(GVar.HFlag.mode, proc, isAuto: true);
				GVar.HSceneProc.sprite.sonyu.imageCtrlPad.OnChangeValue(1);
				GVar.HFlag.voice.SetSonyuIdleTime();
				GVar.HFlag.voice.SetSonyuWaitTime(_isIdle: true);
				if (!GVar.HFlag.isAnalPlay)
				{
					GVar.HFlag.SetInsertKokanVoiceCondition();
				}
				else
				{
					GVar.HFlag.SetInsertAnalVoiceCondition();
				}
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_male:
				GVar.HFlag.finish = ((!GVar.HSceneProc.sprite.IsSonyuAutoFinish()) ? HFlag.FinishKind.inside : HFlag.FinishKind.outside);
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 70f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.spurt_female:
				GVar.HFlag.finish = (Utl.RandomBool ? HFlag.FinishKind.orgW : HFlag.FinishKind.orgS);
				if (GVar.HFlag.gaugeFemale < 70f)
				{
					GVar.HFlag.gaugeFemale = 70f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.spurt_same:
				if (inAutoPlayRP.Value)
				{
					GVar.HFlag.finish = ((spurtCount % 2 == 0) ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
					lastFinishKind = GVar.HFlag.finish;
				}
				else
				{
					GVar.HFlag.finish = (Utl.RandomBool ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				}
				Utl.LogOutput($"Spurt: {state}, spurtCount: {spurtCount}, HFlag.finish: {GVar.HFlag.finish}");
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 100f;
				}
				if (GVar.HFlag.gaugeFemale < 70f)
				{
					GVar.HFlag.gaugeFemale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.o_male:
				if (GVar.HSceneProc.sprite.IsSonyuAutoFinish())
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_M_OUT_Start" : "M_OUT_Start");
					GVar.HFlag.voice.playVoices[0] = 334 + num;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_M_IN_Start" : "M_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 324 + num;
					GVar.HFlag.isInsideFinish = true;
				}
				break;
			case PlayState.o_female:
				if (Utl.RandomBool)
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_WF_IN_Start" : "WF_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 325 + num;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_SF_IN_Start" : "SF_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 326 + num;
				}
				Traverse.Create((HSonyu)proc).Field("gotoInAfter").SetValue(0);
				break;
			case PlayState.o_same:
			{
				HFlag.FinishKind finishKind = (Utl.RandomBool ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				if (inAutoPlayRP.Value)
				{
					finishKind = ((finishCount % 2 == 0) ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				}
				Utl.LogOutput($"Finish: {state}, finishCount: {finishCount}, finishKind: {finishKind}");
				if (HFlag.FinishKind.sameW == finishKind)
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_WS_IN_Start" : "WS_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 325 + num;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_SS_IN_Start" : "SS_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 326 + num;
				}
				Traverse.Create((HSonyu)proc).Field("gotoInAfter").SetValue(0);
				GVar.HFlag.isInsideFinish = true;
				break;
			}
			}
		}

		private void ForcePlaySonyu3P(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			GVar.HSceneProc.voice.nowVoices[1].state = HVoiceCtrl.VoiceKind.breath;
			int num = GVar.HFlag.nowAnimationInfo.id % 2;
			int num2 = (GVar.HFlag.nowAnimationInfo.isFemaleInitiative ? 38 : 0);
			switch (state)
			{
			case PlayState.loop:
				proc.SetPlay((!GVar.HFlag.isAnalPlay) ? (isSW ? "SLoop" : "WLoop") : (isSW ? "A_SLoop" : "A_WLoop"));
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetSonyu3PActionButtonActive(_active: false);
				SetHActionIsAuto(GVar.HFlag.mode, proc, isAuto: true);
				GVar.HSceneProc.sprite.sonyu3P.imageCtrlPad.OnChangeValue(1);
				GVar.HFlag.voice.SetSonyuIdleTime();
				GVar.HFlag.voice.SetSonyuWaitTime(_isIdle: true);
				if (!GVar.HFlag.isAnalPlay)
				{
					GVar.HFlag.SetInsertKokanVoiceCondition();
				}
				else
				{
					GVar.HFlag.SetInsertAnalVoiceCondition();
				}
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_male:
				GVar.HFlag.finish = ((!GVar.HSceneProc.sprite.IsSonyu3PAutoFinish()) ? HFlag.FinishKind.inside : HFlag.FinishKind.outside);
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.spurt_female:
				GVar.HFlag.finish = (Utl.RandomBool ? HFlag.FinishKind.orgW : HFlag.FinishKind.orgS);
				if (GVar.HFlag.gaugeFemale < 70f)
				{
					GVar.HFlag.gaugeFemale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.spurt_same:
				if (inAutoPlayRP.Value)
				{
					GVar.HFlag.finish = ((spurtCount % 2 == 0) ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
					lastFinishKind = GVar.HFlag.finish;
				}
				else
				{
					GVar.HFlag.finish = (Utl.RandomBool ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				}
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 100f;
				}
				if (GVar.HFlag.gaugeFemale < 70f)
				{
					GVar.HFlag.gaugeFemale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.o_male:
				if (GVar.HSceneProc.sprite.IsSonyu3PAutoFinish())
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_M_OUT_Start" : "M_OUT_Start");
					GVar.HFlag.voice.playVoices[num] = 834 + num2;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_M_IN_Start" : "M_IN_Start");
					GVar.HFlag.voice.playVoices[num] = 824 + num2;
					GVar.HFlag.isInsideFinish = true;
				}
				break;
			case PlayState.o_female:
				if (Utl.RandomBool)
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_WF_IN_Start" : "WF_IN_Start");
					GVar.HFlag.voice.playVoices[0] = (GVar.HFlag.voice.playVoices[1] = 825 + num2);
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_SF_IN_Start" : "SF_IN_Start");
					GVar.HFlag.voice.playVoices[0] = (GVar.HFlag.voice.playVoices[1] = 826 + num2);
				}
				Traverse.Create((H3PSonyu)proc).Field("gotoInAfter").SetValue(0);
				break;
			case PlayState.o_same:
			{
				HFlag.FinishKind finishKind = (Utl.RandomBool ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				if (inAutoPlayRP.Value)
				{
					finishKind = ((finishCount % 2 == 0) ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				}
				if (HFlag.FinishKind.sameW == finishKind)
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_WS_IN_Start" : "WS_IN_Start");
					GVar.HFlag.voice.playVoices[0] = (GVar.HFlag.voice.playVoices[1] = 825 + num2);
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_SS_IN_Start" : "SS_IN_Start");
					GVar.HFlag.voice.playVoices[0] = (GVar.HFlag.voice.playVoices[1] = 826 + num2);
				}
				Traverse.Create((H3PSonyu)proc).Field("gotoInAfter").SetValue(0);
				GVar.HFlag.isInsideFinish = true;
				break;
			}
			}
		}

		private void ForcePlaySonyu3PMMF(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			GVar.HSceneProc.voice.nowVoices[1].state = HVoiceCtrl.VoiceKind.breath;
			switch (state)
			{
			case PlayState.loop:
				proc.SetPlay((!GVar.HFlag.isAnalPlay) ? (isSW ? "SLoop" : "WLoop") : (isSW ? "A_SLoop" : "A_WLoop"));
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HSceneProc.sprite.SetSonyu3PDarkActionButtonActive(_active: false);
				SetHActionIsAuto(GVar.HFlag.mode, proc, isAuto: true);
				GVar.HSceneProc.sprite.sonyu3PDark.imageCtrlPad.OnChangeValue(1);
				GVar.HFlag.voice.SetSonyuIdleTime();
				GVar.HFlag.voice.SetSonyuWaitTime(_isIdle: true);
				if (!GVar.HFlag.isAnalPlay)
				{
					GVar.HFlag.SetInsertKokanVoiceCondition();
				}
				else
				{
					GVar.HFlag.SetInsertAnalVoiceCondition();
				}
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_male:
				GVar.HFlag.finish = ((!GVar.HSceneProc.sprite.IsSonyu3PDarkAutoFinish()) ? HFlag.FinishKind.inside : HFlag.FinishKind.outside);
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.spurt_female:
				GVar.HFlag.finish = (Utl.RandomBool ? HFlag.FinishKind.orgW : HFlag.FinishKind.orgS);
				if (GVar.HFlag.gaugeFemale < 70f)
				{
					GVar.HFlag.gaugeFemale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.spurt_same:
				if (inAutoPlayRP.Value)
				{
					GVar.HFlag.finish = ((spurtCount % 2 == 0) ? HFlag.FinishKind.sameW : HFlag.FinishKind.sameS);
					lastFinishKind = GVar.HFlag.finish;
				}
				else
				{
					GVar.HFlag.finish = (Utl.RandomBool ? HFlag.FinishKind.sameW : HFlag.FinishKind.sameS);
				}
				if (GVar.HFlag.gaugeMale < 70f)
				{
					GVar.HFlag.gaugeMale = 100f;
				}
				if (GVar.HFlag.gaugeFemale < 70f)
				{
					GVar.HFlag.gaugeFemale = 100f;
				}
				proc.GetType().GetMethod("LoopProc", BF).Invoke(proc, new object[1] { false });
				break;
			case PlayState.o_male:
				if (GVar.HSceneProc.sprite.IsSonyu3PDarkAutoFinish())
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_M_OUT_Start" : "M_OUT_Start");
					GVar.HFlag.voice.playVoices[0] = 1034;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_M_IN_Start" : "M_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 1024;
					GVar.HFlag.isInsideFinish = true;
				}
				break;
			case PlayState.o_female:
				if (Utl.RandomBool)
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_WF_IN_Start" : "WF_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 1025;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_SF_IN_Start" : "SF_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 1026;
				}
				Traverse.Create((H3PDarkSonyu)proc).Field("gotoInAfter").SetValue(0);
				break;
			case PlayState.o_same:
			{
				HFlag.FinishKind finishKind = (Utl.RandomBool ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				if (inAutoPlayRP.Value)
				{
					finishKind = ((finishCount % 2 == 0) ? HFlag.FinishKind.sameS : HFlag.FinishKind.sameW);
				}
				if (HFlag.FinishKind.sameW == finishKind)
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_WS_IN_Start" : "WS_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 1025;
				}
				else
				{
					proc.SetPlay(GVar.HFlag.isAnalPlay ? "A_SS_IN_Start" : "SS_IN_Start");
					GVar.HFlag.voice.playVoices[0] = 1026;
				}
				Traverse.Create((H3PDarkSonyu)proc).Field("gotoInAfter").SetValue(0);
				GVar.HFlag.isInsideFinish = true;
				break;
			}
			}
		}

		private void ForcePlayMasturbation(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			switch (state)
			{
			case PlayState.loop:
				if (GVar.HFlag.gaugeFemale >= 70f)
				{
					proc.SetPlay("SLoop");
					GVar.HFlag.voice.playVoices[0] = 403;
				}
				else if (GVar.HFlag.gaugeFemale >= 40f)
				{
					proc.SetPlay("MLoop");
					GVar.HFlag.voice.playVoices[0] = 402;
				}
				else
				{
					proc.SetPlay("WLoop");
					GVar.HFlag.voice.playVoices[0] = 401;
				}
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HFlag.speedCalc = loopSpeed;
				break;
			case PlayState.spurt_female:
				proc.SetPlay("OLoop");
				GVar.HFlag.voice.playVoices[0] = 404;
				break;
			case PlayState.o_female:
				proc.SetPlay("Orgasm");
				GVar.HFlag.voice.playVoices[0] = 406;
				GVar.HFlag.timeDecreaseGaugeCalc = 0f;
				break;
			}
		}

		private void ForcePlayLesbian(PlayState state, HActionBase proc)
		{
			Voice.StopAll(isLoopStop: false);
			GVar.HSceneProc.voice.nowVoices[0].state = HVoiceCtrl.VoiceKind.breath;
			GVar.HSceneProc.voice.nowVoices[1].state = HVoiceCtrl.VoiceKind.breath;
			switch (state)
			{
			case PlayState.loop:
				if (GVar.HFlag.gaugeFemale >= 70f)
				{
					proc.SetPlay("SLoop");
				}
				else if (GVar.HFlag.gaugeFemale >= 40f)
				{
					proc.SetPlay("MLoop");
				}
				else
				{
					proc.SetPlay("WLoop");
				}
				GVar.HFlag.click = HFlag.ClickKind.none;
				GVar.HFlag.finish = HFlag.FinishKind.none;
				GVar.HFlag.voiceWait = false;
				GVar.HFlag.timeLesbian.SetIdleTime();
				Traverse.Create((HLesbian)proc).Field("voiceGaugeTiming").SetValue(UnityEngine.Random.Range(0, 3));
				Traverse.Create((HLesbian)proc).Field("speek").SetValue(false);
				break;
			case PlayState.spurt_female:
				proc.SetPlay("OLoop");
				GVar.HFlag.voice.playVoices[0] = (GVar.HFlag.voice.playVoices[1] = 603);
				Traverse.Create((HLesbian)proc).Field("speek").SetValue(false);
				GVar.HFlag.speed = 0f;
				break;
			case PlayState.o_female:
				proc.SetPlay("Orgasm");
				GVar.HFlag.voice.playVoices[0] = (GVar.HFlag.voice.playVoices[1] = 604);
				GVar.HFlag.timeDecreaseGaugeCalc = 0f;
				break;
			}
		}

		private void ForcePlay(PlayState state)
		{
			if (new HFlag.EMode[2]
			{
				HFlag.EMode.peeping,
				HFlag.EMode.none
			}.Contains(GVar.HFlag.mode))
			{
				return;
			}
			HActionBase hActionBase = NowActionProc();
			if (hActionBase != null)
			{
				switch (GVar.HFlag.mode)
				{
				case HFlag.EMode.aibu:
					ForcePlayAibu(state, hActionBase);
					break;
				case HFlag.EMode.houshi:
					ForcePlayHoushi(state, hActionBase);
					break;
				case HFlag.EMode.sonyu:
					ForcePlaySonyu(state, hActionBase);
					break;
				case HFlag.EMode.masturbation:
					ForcePlayMasturbation(state, hActionBase);
					break;
				case HFlag.EMode.lesbian:
					ForcePlayLesbian(state, hActionBase);
					break;
				case HFlag.EMode.houshi3P:
					ForcePlayHoushi3P(state, hActionBase);
					break;
				case HFlag.EMode.sonyu3P:
					ForcePlaySonyu3P(state, hActionBase);
					break;
				case HFlag.EMode.houshi3PMMF:
					ForcePlayHoushi3PMMF(state, hActionBase);
					break;
				case HFlag.EMode.sonyu3PMMF:
					ForcePlaySonyu3PMMF(state, hActionBase);
					break;
				case HFlag.EMode.peeping:
					break;
				}
			}
		}

		private HActionBase NowActionProc()
		{
			HActionBase proc = null;
			Traverse.Create(GVar.HSceneProc)?.Field("lstProc")?.GetValue<List<HActionBase>>()?.SafeProc((int)GVar.HFlag.mode, delegate(HActionBase _proc)
			{
				proc = _proc;
			});
			return proc;
		}

		private void InitAutoPlayStepTimer()
		{
			stepTimerList.Clear();
			playLog.Clear();
			Settings settings = Settings.LoadSettings();
			Settings.PlaySettings playSettings = settings.GetPlaySettings(this.eMode);
			autoSpeed.SetMinMax((float)settings.speedRange[0] / 100f, (float)settings.speedRange[1] / 100f);
			HFlag.EMode eMode = this.eMode;
			if (eMode == HFlag.EMode.masturbation || eMode == HFlag.EMode.lesbian)
			{
				stepTimerList.Add(new StepTimer("WLoop", playSettings.secondsWLoop));
				stepTimerList.Add(new StepTimer("MLoop", playSettings.secondsMLoop));
				stepTimerList.Add(new StepTimer("SLoop", playSettings.secondsSLoop));
				stepTimerList.Add(new StepTimer("OLoop", 0));
				stepTimerList.Add(new StepTimer("Orgasm", 0));
				stepTimerList.Add(new StepTimer("Orgasm_A", 0));
				stepTimerList.Add(new StepTimer("Orgasm_B", 0));
				maxSpurtCount = playSettings.maxSpurtCount;
				maxFinishCount = playSettings.maxSpurtCount;
			}
			else
			{
				stepTimerList.Add(new StepTimer("Insert", 0));
				stepTimerList.Add(new StepTimer("InsertIdle", 4));
				stepTimerList.Add(new StepTimer("WLoop", playSettings.secondsWLoop));
				stepTimerList.Add(new StepTimer("SLoop", playSettings.secondsSLoop));
				stepTimerList.Add(new StepTimer("OLoop", 0));
				stepTimerList.Add(new StepTimer("SS_IN_Start", 0));
				stepTimerList.Add(new StepTimer("SS_IN_Loop", 0));
				stepTimerList.Add(new StepTimer("SS_IN_A", 0));
				stepTimerList.Add(new StepTimer("IN_A", 0));
				stepTimerList.Add(new StepTimer("Pull", 0));
				stepTimerList.Add(new StepTimer("Drop", 0));
				stepTimerList.Add(new StepTimer("OUT_A", 0));
				maxSpurtCount = playSettings.maxSpurtCount;
				maxFinishCount = playSettings.maxFinishCount;
			}
		}

		public async UniTaskVoid PlayHExclusive()
		{
			if (!(await semaphorePlayH.WaitAsync(0)))
			{
				return;
			}
			try
			{
				PlayH();
			}
			finally
			{
				semaphorePlayH.Release();
			}
		}

		public void CancelH()
		{
			cancel = true;
			StopH();
		}

		public void StopH()
		{
			PlayH(play: false);
		}

		public void PlayH(bool play = true)
		{
			if (play && CanPlayH())
			{
				UniTask.Void(async delegate
				{
					if (ConfigManager.Config.privateUse)
					{
						NotificationCenter.ShowMessage("Start Playing...");
						await UniTask.Yield();
					}
					cancel = false;
					StartAutoPlaySonyu().Forget();
				});
			}
			else
			{
				if (!inAutoPlayRP.Value)
				{
					return;
				}
				nowAutoPlayName = null;
				inAutoPlayRP.Value = false;
				statusBar.ShowGear();
				statusBar.FadeOut(3.5f);
				TimeSpan timeSpan = DateTime.Now - autoPlayStartTime;
				int num = Time.frameCount - autoPlayStartFrame;
				Utl.LogOutput(string.Format("End: {0}, {1}, {2:0.0}fps", DateTime.Now.ToString("HH:mm:ss.ff"), timeSpan.ToString("mm\\:ss\\.ff"), (double)num / timeSpan.TotalSeconds));
				Utl.LogOutput("STEP,\tTIME,\tVOICE COUNT");
				foreach (StepTimer item in playLog)
				{
					Utl.LogOutput(item.stepName + ",\t" + item.ElapsedTime().ToString("0.0") + ",\t" + item.voiceCount);
				}
				if (!cancel)
				{
					AnimInfoStars.Inst?.CountUp(GVar.HFlag?.nowAnimationInfo);
					GVar.HFlag.lstHeroine.ForEach(delegate(Heroine heroine)
					{
						ChaFileStars.ChaFileStar.CountUpAndSave(heroine.charFile.charaFileName);
					});
					ChaFileStars.ChaFileStar.CountUpAndSave(FileListControlExtension.MapInfoFileNameToStarName(GVar.HFlag.gameObject.GetComponent<ActionMap>()?.Info));
				}
				HActionBase hactionBase = NowActionProc();
				if (hactionBase == null)
				{
					return;
				}
				UniTask.Void(async delegate
				{
					if (cancel && ConfigManager.Config.privateUse)
					{
						NotificationCenter.ShowMessage(Utl.Colored("Cancel Playing..."));
						await UniTask.Yield();
					}
					switch (eMode)
					{
					case HFlag.EMode.sonyu:
					case HFlag.EMode.sonyu3P:
					case HFlag.EMode.sonyu3PMMF:
						hactionBase.SetPlay("Idle");
						break;
					case HFlag.EMode.masturbation:
					case HFlag.EMode.lesbian:
						GVar.HFlag.gaugeMale = 0f;
						GVar.HFlag.gaugeFemale = 0f;
						GVar.HFlag.lockGugeFemale = false;
						GVar.HSceneProc.sprite.OnFemaleGaugeLockOnGauge();
						ForcePlay(PlayState.loop);
						break;
					default:
						ForcePlay(PlayState.loop);
						break;
					}
				});
			}
		}

		private void AutoPlaySonyu()
		{
			if (lastEMode != this.eMode)
			{
				lastEMode = this.eMode;
				switch (lastEMode)
				{
				case HFlag.EMode.masturbation:
				case HFlag.EMode.lesbian:
					GVar.HFlag.gaugeMale = 0f;
					GVar.HFlag.lockGugeFemale = true;
					GVar.HSceneProc.sprite.OnFemaleGaugeLockOnGauge();
					break;
				}
			}
			if (Input.GetKeyUp(KeyCode.H))
			{
				UIUtl.PointerClick(StatusBar.Instance?.PlayImage?.gameObject);
			}
			if (string.IsNullOrEmpty(nowAnimStateName) || string.IsNullOrEmpty(nowAutoPlayName))
			{
				return;
			}
			HFlag.EMode eMode;
			string text;
			if (inAutoPlayRP.Value)
			{
				if (0 < playLog.Count)
				{
					playLog.Last().VoiceCheck();
				}
				if (nowAnimStateName.EndsWith("OLoop"))
				{
					statusBar.SetCircle(spurtCount - 1, maxSpurtCount, "times", Color.yellow);
				}
				else if (nowAnimStateName.EndsWith("_IN_Loop") || "Orgasm" == nowAnimStateName)
				{
					if (maxSpurtCount == spurtCount)
					{
						statusBar.SetCircle(finishCount - 1, maxFinishCount, "times", Color.red);
					}
				}
				else
				{
					switch (nowAnimStateName)
					{
					case "Insert":
					case "Pull":
					case "Drop":
					case "Orgasm_A":
						statusBar.ShowGear();
						break;
					case "WS_IN_A":
					case "SS_IN_A":
						if (maxFinishCount <= finishCount)
						{
							statusBar.ShowGear();
						}
						break;
					}
				}
				if (changeAnimStateName)
				{
					text = nowAnimStateName;
					switch (text)
					{
					default:
						_ = text == "WS_IN_Loop";
						break;
					case "Insert":
					case "Pull":
					case "Drop":
					case "SS_IN_Loop":
						break;
					}
				}
				if (spurtCount < maxSpurtCount)
				{
					ForcePlaySpurt();
					return;
				}
				if (finishCount < maxFinishCount)
				{
					eMode = this.eMode;
					if (eMode == HFlag.EMode.sonyu || eMode == HFlag.EMode.sonyu3P || eMode == HFlag.EMode.sonyu3PMMF)
					{
						if (finishCount == 0)
						{
							if (!nowAnimStateName.EndsWith("IN_Start"))
							{
								return;
							}
						}
						else if (!nowAnimStateName.EndsWith("_A"))
						{
							return;
						}
						ForcePlay(PlayState.o_same);
						finishCount++;
					}
					else if (nowAnimStateName.EndsWith("_A"))
					{
						ForcePlay(PlayState.o_female);
						finishCount++;
					}
					return;
				}
			}
			if (!inAutoPlayRP.Value && "StartAutoPlaySonyu" == nowAutoPlayName)
			{
				nowAutoPlayName = null;
				HActionBase hActionBase = NowActionProc();
				if (hActionBase != null)
				{
					switch (this.eMode)
					{
					case HFlag.EMode.sonyu:
					case HFlag.EMode.sonyu3P:
					case HFlag.EMode.sonyu3PMMF:
						hActionBase.SetPlay("Insert");
						break;
					case HFlag.EMode.masturbation:
					case HFlag.EMode.lesbian:
						GVar.HFlag.gaugeMale = 0f;
						GVar.HFlag.gaugeFemale = 0f;
						GVar.HFlag.lockGugeFemale = false;
						GVar.HSceneProc.sprite.OnFemaleGaugeLockOnGauge();
						ForcePlay(PlayState.loop);
						break;
					default:
						ForcePlay(PlayState.loop);
						break;
					}
					nowAutoPlayName = "AutoPlayInProgress";
					InitAutoPlayStepTimer();
					autoPlayStartTime = DateTime.Now;
					autoPlayStartFrame = Time.frameCount;
					Utl.LogOutput(Environment.NewLine);
					Utl.LogOutput("Start: " + autoPlayStartTime.ToString("HH:mm:ss.ff"));
					inAutoPlayRP.Value = true;
				}
				return;
			}
			switch (nowAnimStateName)
			{
			case "Idle":
			case "OUT_A":
			case "Orgasm_B":
				nowAutoPlayName = null;
				spurtCount = 99;
				maxSpurtCount = 0;
				finishCount = 99;
				maxFinishCount = 0;
				if (inAutoPlayRP.Value)
				{
					StopH();
				}
				return;
			}
			StepTimer stepTimer = stepTimerList.Find((StepTimer x) => x.stepName == nowAnimStateName);
			if (nowAutoPlayName != nowAnimStateName)
			{
				nowAutoPlayName = nowAnimStateName;
				stepTimer?.SetStartTime();
			}
			if (stepTimer == null || !(default(DateTime) != stepTimer.startTime))
			{
				return;
			}
			bool flag = "IN_A" == stepTimer.stepName;
			stepTimer.SetEndTime();
			TimeSpan timeSpan = stepTimer.endTime - stepTimer.startTime;
			if (default(DateTime) == stepTimer.startTime)
			{
				return;
			}
			float num = (Def.Debug ? 5f : 22f);
			if (!flag && "SS_IN_A" == stepTimer.stepName && (double)num < timeSpan.TotalSeconds)
			{
				Utl.LogOutput($"Timeout({num}s): {timeSpan.TotalSeconds:G3}");
				NowActionProc().SetPlay("IN_A");
			}
			if (0.0 >= stepTimer.duration.TotalSeconds && !flag)
			{
				return;
			}
			if (!flag)
			{
				Color color = Color.white;
				if (nowAnimStateName.EndsWith("Loop"))
				{
					color = (("SLoop" == nowAnimStateName) ? Color.magenta : ((!("MLoop" == nowAnimStateName)) ? Color.cyan : Color.green));
				}
				statusBar.SetCircle((float)timeSpan.TotalSeconds, (float)stepTimer.duration.TotalSeconds, "seconds", color);
			}
			bool flag2 = false;
			if (flag)
			{
				if (0 < playLog.Count)
				{
					flag2 = 0 < playLog.Last().voiceCount && playLog.Last().nowVoiceKind == HVoiceCtrl.VoiceKind.breath;
					if (flag2)
					{
						Utl.LogOutput("forceNext(voice): " + flag2, timeSpan.TotalSeconds.ToString("0.0"));
					}
				}
				if (!flag2 && num < (float)timeSpan.TotalSeconds)
				{
					flag2 = true;
					Utl.LogOutput("forceNext({timeout}s): " + flag2, timeSpan.TotalSeconds.ToString("0.0"));
				}
			}
			if ((!flag && timeSpan > stepTimer.duration) | flag2)
			{
				StepTimer stepTimer2 = null;
				int num2 = stepTimerList.IndexOf(stepTimer);
				num2++;
				if (num2 < stepTimerList.Take(num2 + 1).Count())
				{
					stepTimer2 = stepTimerList[num2];
				}
				if (stepTimer2 == null || string.IsNullOrEmpty(stepTimer2.stepName))
				{
					return;
				}
				HActionBase hActionBase2 = NowActionProc();
				if (hActionBase2 == null)
				{
					return;
				}
				eMode = this.eMode;
				if (eMode == HFlag.EMode.masturbation || eMode == HFlag.EMode.lesbian)
				{
					switch (stepTimer.stepName)
					{
					case "WLoop":
						if (GVar.HFlag.gaugeFemale < 40f)
						{
							GVar.HFlag.gaugeFemale = 40f;
						}
						return;
					case "MLoop":
						if (GVar.HFlag.gaugeFemale < 70f)
						{
							GVar.HFlag.gaugeFemale = 70f;
						}
						return;
					case "SLoop":
						if (GVar.HFlag.gaugeFemale < 100f)
						{
							GVar.HFlag.gaugeFemale = 100f;
						}
						break;
					}
				}
				switch (stepTimer2.stepName)
				{
				case "Insert":
					break;
				case "InsertIdle":
					break;
				case "SS_IN_Start":
					break;
				case "SS_IN_Loop":
					break;
				case "SS_IN_A":
					break;
				case "IN_A":
					break;
				case "Drop":
					break;
				case "OUT_A":
					break;
				case "WLoop":
				case "SLoop":
					eMode = this.eMode;
					if (eMode == HFlag.EMode.sonyu || eMode == HFlag.EMode.sonyu3P || eMode == HFlag.EMode.sonyu3PMMF)
					{
						hActionBase2.SetPlay(stepTimer2.stepName);
						GVar.HFlag.click = HFlag.ClickKind.none;
						GVar.HFlag.finish = HFlag.FinishKind.none;
						GVar.HFlag.voiceWait = false;
						GVar.HSceneProc.sprite.SetSonyuActionButtonActive(_active: false);
						SetHActionIsAuto(GVar.HFlag.mode, hActionBase2, isAuto: true);
						GVar.HSceneProc.sprite.sonyu.imageCtrlPad.OnChangeValue(1);
						GVar.HFlag.voice.SetSonyuIdleTime();
						GVar.HFlag.voice.SetSonyuWaitTime(_isIdle: true);
						if (!GVar.HFlag.isAnalPlay)
						{
							GVar.HFlag.SetInsertKokanVoiceCondition();
						}
						else
						{
							GVar.HFlag.SetInsertAnalVoiceCondition();
						}
						GVar.HFlag.speedCalc = loopSpeed;
					}
					break;
				case "OLoop":
					spurtCount = 0;
					finishCount = 0;
					ForcePlaySpurt();
					break;
				case "Pull":
					hActionBase2.SetPlay(stepTimer2.stepName);
					break;
				}
				return;
			}
			eMode = this.eMode;
			if (eMode == HFlag.EMode.sonyu || eMode == HFlag.EMode.sonyu3P || eMode == HFlag.EMode.sonyu3PMMF)
			{
				return;
			}
			text = stepTimer.stepName;
			if (!(text == "WLoop"))
			{
				if (text == "MLoop" && GVar.HFlag.gaugeFemale >= 69f)
				{
					GVar.HFlag.gaugeFemale = 68f;
				}
			}
			else if (GVar.HFlag.gaugeFemale >= 39f)
			{
				GVar.HFlag.gaugeFemale = 38f;
			}
		}

		private static void SetHActionIsAuto(HFlag.EMode eMode, HActionBase hActionBase, bool isAuto)
		{
			switch (eMode)
			{
			case HFlag.EMode.sonyu:
				Traverse.Create((HSonyu)hActionBase).Field("isAuto").SetValue(isAuto);
				break;
			case HFlag.EMode.sonyu3P:
				Traverse.Create((H3PSonyu)hActionBase).Field("isAuto").SetValue(isAuto);
				break;
			case HFlag.EMode.sonyu3PMMF:
				Traverse.Create((H3PDarkSonyu)hActionBase).Field("isAuto").SetValue(isAuto);
				break;
			}
		}

		public bool ForcePlaySpurt()
		{
			if (spurtCount >= maxSpurtCount)
			{
				return false;
			}
			HFlag.EMode eMode = this.eMode;
			if (eMode == HFlag.EMode.sonyu || eMode == HFlag.EMode.sonyu3P || eMode == HFlag.EMode.sonyu3PMMF)
			{
				if (spurtCount == 0)
				{
					if (!nowAnimStateName.EndsWith("SLoop"))
					{
						return false;
					}
				}
				else if (!nowAnimStateName.EndsWith("IN_Start"))
				{
					return false;
				}
				ForcePlay(PlayState.spurt_same);
				spurtCount++;
				return true;
			}
			if ("Orgasm" != nowAnimStateName)
			{
				return false;
			}
			ForcePlay(PlayState.spurt_female);
			spurtCount++;
			return true;
		}

		private async UniTaskVoid StartAutoPlaySonyu()
		{
			if (startAutoPlaySonyu)
			{
				return;
			}
			startAutoPlaySonyu = true;
			Settings.PlaySettings playSettings = Settings.LoadSettings().GetPlaySettings(eMode);
			float waitTime = Mathf.Clamp(playSettings.countdown, 3, 10);
			float totalTime = 0f;
			while (true)
			{
				float num;
				totalTime = (num = totalTime + Time.deltaTime);
				if (!(waitTime > num))
				{
					break;
				}
				statusBar?.SetCircle(totalTime, waitTime, "seconds", Color.white);
				await UniTask.Yield();
			}
			nowAutoPlayName = "StartAutoPlaySonyu";
			startAutoPlaySonyu = false;
		}

		public bool CanPlayH()
		{
			if (CanAutoPlay)
			{
				return !inAutoPlayRP.Value;
			}
			return false;
		}

		private bool CanProc(PlayState state)
		{
			switch (state)
			{
			case PlayState.loop:
				return GVar.HFlag.mode > HFlag.EMode.aibu;
			case PlayState.spurt_male:
			case PlayState.o_male:
				if (GVar.HFlag.mode != HFlag.EMode.houshi && GVar.HFlag.mode != HFlag.EMode.houshi3P && GVar.HFlag.mode != HFlag.EMode.sonyu && GVar.HFlag.mode != HFlag.EMode.sonyu3P && GVar.HFlag.mode != HFlag.EMode.houshi3PMMF)
				{
					return GVar.HFlag.mode == HFlag.EMode.sonyu3PMMF;
				}
				return true;
			case PlayState.spurt_female:
				if (GVar.HFlag.mode != HFlag.EMode.sonyu && GVar.HFlag.mode != HFlag.EMode.sonyu3P && GVar.HFlag.mode != HFlag.EMode.sonyu3PMMF && GVar.HFlag.mode != HFlag.EMode.masturbation)
				{
					return GVar.HFlag.mode == HFlag.EMode.lesbian;
				}
				return true;
			case PlayState.spurt_same:
			case PlayState.o_same:
				if (GVar.HFlag.mode != HFlag.EMode.sonyu && GVar.HFlag.mode != HFlag.EMode.sonyu3P)
				{
					return GVar.HFlag.mode == HFlag.EMode.sonyu3PMMF;
				}
				return true;
			case PlayState.o_female:
				if (GVar.HFlag.mode != HFlag.EMode.aibu && GVar.HFlag.mode != HFlag.EMode.sonyu && GVar.HFlag.mode != HFlag.EMode.sonyu3P && GVar.HFlag.mode != HFlag.EMode.sonyu3PMMF && GVar.HFlag.mode != HFlag.EMode.masturbation)
				{
					return GVar.HFlag.mode == HFlag.EMode.lesbian;
				}
				return true;
			default:
				return false;
			}
		}

		public static void UnlockAllAnimations()
		{
			if (lstUseAnimInfo != null)
			{
				return;
			}
			lstUseAnimInfoBackup = new List<HSceneProc.AnimationListInfo>[0];
			HSceneProc hsp = Scene.GetRootComponent<HSceneProc>("HProc");
			if (!(null != hsp))
			{
				return;
			}
			string[] varNames = new string[2] { "lstAnimInfo", "lstUseAnimInfo" };
			Array.ForEach(varNames, delegate(string name)
			{
				List<HSceneProc.AnimationListInfo>[] array = (List<HSceneProc.AnimationListInfo>[])hsp.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(hsp);
				if (varNames[0] == name)
				{
					lstAnimInfo = array;
				}
				else
				{
					lstUseAnimInfo = array;
				}
			});
			if (lstAnimInfo == null || lstUseAnimInfo == null || lstAnimInfo.Length != lstUseAnimInfo.Length)
			{
				return;
			}
			foreach (int index in Enumerable.Range(0, lstUseAnimInfo.Length))
			{
				lstUseAnimInfoBackup = lstUseAnimInfoBackup.Concat(new List<HSceneProc.AnimationListInfo>[1]
				{
					new List<HSceneProc.AnimationListInfo>()
				}).ToArray();
				if (0 < lstUseAnimInfo[index].Count)
				{
					lstUseAnimInfoBackup[index].AddRange(lstUseAnimInfo[index]);
					lstUseAnimInfo[index].Clear();
					lstAnimInfo[index].ForEach(delegate(HSceneProc.AnimationListInfo ai)
					{
						lstUseAnimInfo[index].Add(ai);
					});
				}
			}
		}

		public static void SetAnimationNameJP()
		{
			if (!Utl.CheckSideloaderExists())
			{
				return;
			}
			HSceneProc rootComponent = Scene.GetRootComponent<HSceneProc>("HProc");
			if (null == rootComponent)
			{
				return;
			}
			FieldInfo field = rootComponent.GetType().GetField("lstUseAnimInfo", BindingFlags.Instance | BindingFlags.NonPublic);
			if (null == field)
			{
				return;
			}
			List<HSceneProc.AnimationListInfo>[] array = (List<HSceneProc.AnimationListInfo>[])field.GetValue(rootComponent);
			if (array == null)
			{
				return;
			}
			SwapAnimationInfo[] array2 = LoadXmls(global::Sideloader.Sideloader.Manifests.Values.Select((Manifest x) => x.manifestDocument));
			if (array2 != null && array2.Length != 0)
			{
				Array.ForEach(array, delegate(List<HSceneProc.AnimationListInfo> animInfos)
				{
					animInfos.ForEach(delegate
					{
					});
				});
			}
		}

		private static SwapAnimationInfo[] GetSwapAnimationInfo()
		{
			SwapAnimationInfo[] result = new SwapAnimationInfo[0];
			if (!Utl.CheckSideloaderExists())
			{
				return result;
			}
			SwapAnimationInfo[] array = LoadXmls(global::Sideloader.Sideloader.Manifests.Values.Select((Manifest x) => x.manifestDocument));
			if (array == null || array.Length == 0)
			{
				return result;
			}
			return array;
		}

		private static SwapAnimationInfo[] LoadXmls(IEnumerable<XDocument> manifests)
		{
			string text = "AnimationLoader";
			string text2 = "KoikatsuSunshine";
			SwapAnimationInfo[] array = new SwapAnimationInfo[0];
			foreach (XElement item in manifests.Select((XDocument x) => x.Root))
			{
				string value = item.Element("guid").Value;
				XElement xElement = item.Element(text)?.Element(text2);
				XElement xElement2 = item?.Element(text);
				if (xElement2 == null && xElement == null)
				{
					continue;
				}
				array = array.Concat(ProcessArray(xElement2, value)).ToArray();
				if (xElement == null)
				{
					continue;
				}
				foreach (XElement item2 in xElement2.Elements(text2))
				{
					if (item2 != null)
					{
						array = array.Concat(ProcessArray(item2, value)).ToArray();
					}
				}
			}
			return array;
		}

		private static SwapAnimationInfo[] ProcessArray(XElement root, string guid)
		{
			string text = "Animation";
			string text2 = "GameSpecificOverrides";
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(SwapAnimationInfo));
			XmlSerializer xmlSerializer2 = new XmlSerializer(typeof(OverrideInfo));
			SwapAnimationInfo[] array = new SwapAnimationInfo[0];
			foreach (XElement item in root.Elements(text))
			{
				if (item != null)
				{
					XmlReader xmlReader = item.CreateReader();
					SwapAnimationInfo data = (SwapAnimationInfo)xmlSerializer.Deserialize(xmlReader);
					data.Guid = guid;
					xmlReader.Close();
					XElement xElement = item?.Element(text2)?.Element("KoikatsuSunshine");
					if (xElement != null)
					{
						XmlReader xmlReader2 = xElement.CreateReader();
						OverrideInfo overrides = (OverrideInfo)xmlSerializer2.Deserialize(xmlReader2);
						xmlReader2.Close();
						DoOverrides(ref data, overrides);
					}
					if (data != null)
					{
						array = array.Concat(new SwapAnimationInfo[1] { data }).ToArray();
					}
				}
			}
			return array;
		}

		private static void DoOverrides(ref SwapAnimationInfo data, OverrideInfo overrides)
		{
			if (overrides.PathFemale != null)
			{
				data.PathFemale = string.Copy(overrides.PathFemale);
			}
			if (overrides.ControllerFemale != null)
			{
				data.ControllerFemale = string.Copy(overrides.ControllerFemale);
			}
			if (overrides.PathMale != null)
			{
				data.PathMale = string.Copy(overrides.PathMale);
			}
			if (overrides.ControllerMale != null)
			{
				data.ControllerMale = string.Copy(overrides.ControllerMale);
			}
			if (overrides.AnimationName != null)
			{
				data.AnimationName = string.Copy(overrides.AnimationName);
			}
			if (overrides.Mode >= HFlag.EMode.aibu)
			{
				data.Mode = overrides.Mode;
			}
			if (overrides.kindHoushi >= KindHoushi.Hand)
			{
				data.kindHoushi = overrides.kindHoushi;
			}
			if (overrides.categories != null)
			{
				overrides.categories.CopyTo(data.categories, 0);
			}
			if (overrides.DonorPoseId >= 0)
			{
				data.DonorPoseId = overrides.DonorPoseId;
			}
			if (overrides.NeckDonorId >= 0)
			{
				data.NeckDonorId = overrides.NeckDonorId;
			}
			if (overrides.FileMotionNeck != null)
			{
				data.FileMotionNeck = string.Copy(overrides.FileMotionNeck);
			}
			if (overrides.IsFemaleInitiative.HasValue)
			{
				data.IsFemaleInitiative = overrides.IsFemaleInitiative;
			}
			if (overrides.FileSiruPaste != null)
			{
				data.FileSiruPaste = string.Copy(overrides.FileSiruPaste);
			}
			if (overrides.MotionIKDonor >= 0)
			{
				data.MotionIKDonor = overrides.MotionIKDonor;
			}
			if (overrides.PositionHeroine != Vector3.zero)
			{
				data.PositionHeroine = overrides.PositionHeroine;
			}
			if (overrides.PositionPlayer != Vector3.zero)
			{
				data.PositionPlayer = overrides.PositionPlayer;
			}
		}

		public static void AdjustActionSubMenuSize(int eMode, HSprite hSprite, bool onlySortPosition = false)
		{
			if (2 != eMode || null == hSprite)
			{
				return;
			}
			Utl.LogOutput($"AdjustActionSubMenuSize: {(HFlag.EMode)eMode}({eMode}), hSprite.flags.mode: {hSprite.flags.mode}({(int)hSprite.flags.mode}), {hSprite.GetFullPath()}");
			int num = ((eMode != 0) ? 5 : 0);
			if (hSprite.menuActionSub.GetActive(num))
			{
				hSprite.menuActionSub.SetActive(_active: false, num);
				if (new HFlag.EMode[3]
				{
					HFlag.EMode.aibu,
					HFlag.EMode.houshi,
					HFlag.EMode.sonyu
				}.Contains(hSprite.flags.mode))
				{
					AdjustActionSubMenuSizeSonyuAsync(eMode, hSprite, num, onlySortPosition).Forget();
				}
				else if (new HFlag.EMode[2]
				{
					HFlag.EMode.houshi3P,
					HFlag.EMode.sonyu3P
				}.Contains(hSprite.flags.mode))
				{
					AdjustActionSubMenuSizeSonyu3PAsync(eMode, hSprite, num, onlySortPosition).Forget();
				}
			}
		}

		private static async UniTaskVoid AdjustActionSubMenuSizeSonyu3PAsync(int eMode, HSprite hSprite, int num, bool onlySortPosition = false)
		{
			await UniTask.NextFrame();
			hSprite.menuActionSub.SetActiveToggle(num);
			GameObject gameObject = hSprite.menuActionSub.GetObject(num);
			if (null == gameObject)
			{
				return;
			}
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (null == component)
			{
				return;
			}
			GameObject putParent = hSprite.menuActionSub.GetPutParent(num);
			if (null == putParent)
			{
				return;
			}
			Toggle[] componentsInChildren = putParent.GetComponentsInChildren<Toggle>(includeInactive: true);
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				RectTransform component2 = componentsInChildren.First().GetComponent<RectTransform>();
				float num2 = putParent.GetComponent<RectTransform>().rect.height % component2.rect.height;
				float num3 = component2.rect.height * 16f + num2;
				component.anchoredPosition += Vector2.up * component2.rect.height * 5f;
				if (num3 > component.rect.height)
				{
					component.sizeDelta = new Vector2(component.rect.width, num3);
				}
			}
		}

		private static async UniTaskVoid AdjustActionSubMenuSizeSonyuAsync(int eMode, HSprite hSprite, int num, bool onlySortPosition = false)
		{
			BenchmarkTimer bt = new BenchmarkTimer(auto: true, log: false, null, "AdjustActionSubMenuSizeSonyuAsync").DoNoting();
			await UniTask.NextFrame();
			hSprite.menuActionSub.SetActiveToggle(num);
			GameObject gameObject = hSprite.menuActionSub.GetObject(num);
			if (null == gameObject)
			{
				return;
			}
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (null == component)
			{
				return;
			}
			GameObject putParentObj = hSprite.menuActionSub.GetPutParent(num);
			if (null == putParentObj)
			{
				return;
			}
			Toggle[] componentsInChildren = putParentObj.GetComponentsInChildren<Toggle>(includeInactive: true);
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				return;
			}
			Utl.LogOutput("menuActionSub: " + gameObject.GetFullPath() + ", GetPutParent:" + putParentObj.GetFullPath());
			initialOrder = putParentObj.transform.OfType<Transform>().ToArray();
			byte a = byte.MaxValue;
			Color color = new Color32(byte.MaxValue, 192, 203, a);
			Color color2 = new Color32(byte.MaxValue, byte.MaxValue, 0, a);
			Color color3 = new Color32(byte.MaxValue, 215, 0, a);
			Color[] addedAnimColors = new Color[3] { color, color2, color3 };
			addedAnimations = (from transform in putParentObj.transform.OfType<Transform>()
				where addedAnimColors.Contains(GetActionSubMenuToggleText(transform).color)
				select transform).ToArray();
			if (Inst.currentSortType != SortType.Normal)
			{
				SortPosition(Inst.currentSortType, putParentObj);
			}
			if (onlySortPosition)
			{
				return;
			}
			Settings.LoadSettings();
			ScrollRect component2 = gameObject.GetComponent<ScrollRect>();
			if (null != component2)
			{
				component2.scrollSensitivity = 100f;
			}
			if (menuActionPositionSize == null)
			{
				menuActionPositionSize = new MenuActionPositionSize();
			}
			if (menuActionPositionSize.menu == null)
			{
				menuActionPositionSize.menu = new MenuActionPositionSize.PositionSize(component.localPosition, component.sizeDelta);
			}
			timesTextDisposables.Clear();
			int expandWidth = 80;
			int num2 = 60;
			Vector3 vector = Vector3.left * expandWidth;
			Vector2 vector2 = Vector2.right * expandWidth;
			Rect rect = componentsInChildren.First().GetComponent<RectTransform>().rect;
			float height = rect.height;
			float num3 = putParentObj.GetComponent<RectTransform>().rect.height % rect.height;
			float num4 = rect.height * 24f + num3;
			component.anchoredPosition += Vector2.up * (height * 10f);
			if (num4 > component.rect.height)
			{
				component.sizeDelta = new Vector2(component.rect.width + (float)expandWidth + (float)num2, num4);
			}
			TextMeshProUGUI[] componentsInChildren2 = putParentObj.GetComponentsInChildren<TextMeshProUGUI>(includeInactive: true);
			for (int num5 = 0; num5 < componentsInChildren2.Length; num5++)
			{
				componentsInChildren2[num5].alignment = TextAlignmentOptions.MidlineLeft;
			}
			float num6 = 0f;
			string text = Def.BASEDIRECTORY + "thumbs";
			if (!Directory.Exists(text))
			{
				text = string.Empty;
			}
			Toggle[] array = componentsInChildren;
			foreach (Toggle toggle in array)
			{
				RectTransform component3 = toggle.GetComponent<RectTransform>();
				if (null != component3)
				{
					if (menuActionPositionSize.toggle == null)
					{
						menuActionPositionSize.toggle = new MenuActionPositionSize.PositionSize(component3.localPosition, component3.sizeDelta);
					}
					component3.localPosition = menuActionPositionSize.toggle.position + vector;
					component3.sizeDelta = menuActionPositionSize.toggle.size + vector2;
				}
				Mask componentInChildren = toggle.GetComponentInChildren<Mask>();
				if (null != componentInChildren)
				{
					if (menuActionPositionSize.mask == null)
					{
						menuActionPositionSize.mask = new MenuActionPositionSize.PositionSize(componentInChildren.rectTransform.localPosition, componentInChildren.rectTransform.sizeDelta);
					}
					componentInChildren.rectTransform.localPosition = menuActionPositionSize.mask.position + vector / 2f;
					componentInChildren.rectTransform.sizeDelta = menuActionPositionSize.mask.size + vector2;
				}
				GameObject gameObject2 = toggle.transform.FindLoop("New");
				if (!(null != gameObject2))
				{
					continue;
				}
				gameObject2.SetActive(value: false);
				RectTransform component4 = gameObject2.GetComponent<RectTransform>();
				component4.sizeDelta = new Vector2(96f, component4.sizeDelta.y);
				Vector2 sizeDelta = new Vector2(24f, 24f);
				string text2 = "AnimInfoStar";
				GameObject gameObject3 = GVar.PrefabRoot.transform.FindLoop(text2);
				if (null == gameObject3)
				{
					RawImage rawImage = UICreator.CreateRawImage(GVar.PrefabRoot, text2);
					rawImage.rectTransform.sizeDelta = sizeDelta;
					Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.sizeDelta.x, (int)rawImage.rectTransform.sizeDelta.y);
					texture2D.LoadImage(Convert.FromBase64String(Icons.base64texStar));
					rawImage.texture = texture2D;
					gameObject3 = rawImage.gameObject;
				}
				TextMeshProUGUI componentInChildren2 = toggle.GetComponentInChildren<TextMeshProUGUI>();
				string text3 = ((null == componentInChildren2) ? string.Empty : componentInChildren2.text);
				HSceneProc.AnimationListInfo info = toggle.GetComponent<HSprite.AnimationInfoComponent>()?.info;
				int num7 = 3;
				RawImage[] starImages = new RawImage[num7];
				foreach (int rank in Enumerable.Range(1, num7))
				{
					GameObject obj = UIUtl.CopyAndSetParent(gameObject3, toggle.gameObject, worldPositionStays: false);
					obj.name = $"Star{rank}";
					obj.transform.position = gameObject2.transform.position;
					obj.transform.localPosition += Vector3.down * (sizeDelta.y / 2f + 8f);
					obj.transform.localPosition += Vector3.left * ((sizeDelta.x + 2f) * (float)(num7 + 1 - rank));
					RawImage component5 = obj.GetComponent<RawImage>();
					Color color4 = starColorOff;
					if (AnimInfoStars.Inst != null)
					{
						color4 = ((AnimInfoStars.Inst.Rank(info) >= rank) ? starColorOn : starColorOff);
					}
					component5.color = color4;
					starImages[rank - 1] = component5;
					obj.AddComponent<Button>().OnClickAsObservable().Subscribe(delegate
					{
						ClickStars(info, rank, starImages);
					})
						.AddTo(timesTextDisposables);
				}
				string text4 = "AnimInfoPlayTimes";
				GameObject gameObject4 = GVar.PrefabRoot.transform.FindLoop(text4);
				if (null == gameObject4)
				{
					Text text5 = UICreator.CreateText(GVar.PrefabRoot, text4);
					text5.fontSize = 18;
					text5.alignment = TextAnchor.UpperRight;
					text5.color = Color.white;
					text5.raycastTarget = false;
					text5.gameObject.AddComponent<Outline>().effectColor = Color.black;
					text5.SetTextWithResize("999");
					text5.text = string.Empty;
					gameObject4 = text5.gameObject;
				}
				GameObject gameObject5 = UIUtl.CopyAndSetParent(gameObject4, starImages[0].gameObject, worldPositionStays: false);
				Text timesText = gameObject5.GetComponent<Text>();
				if (null != timesText)
				{
					timesText.rectTransform.localPosition = new Vector2(Vector2.left.x * (timesText.rectTransform.sizeDelta.x / 2f + starImages[0].rectTransform.sizeDelta.x / 2f + 4f), Vector2.down.y * (starImages[0].rectTransform.sizeDelta.y / 2f) + 10f);
					int num8 = ((AnimInfoStars.Inst != null) ? AnimInfoStars.Inst.PlayTimes(info) : 0);
					timesText.text = ((0 < num8) ? $"{num8}" : string.Empty);
					AnimInfoStars.Inst?.OnCountUp.Where(((HSceneProc.AnimationListInfo info, int times) val) => info == val.info).Subscribe(delegate((HSceneProc.AnimationListInfo info, int times) val)
					{
						if (null != timesText)
						{
							timesText.text = $"{val.times}";
						}
					}).AddTo(timesTextDisposables);
					if (0f == num6)
					{
						Rect rect2 = UIParts.CalcurateScreenSpaceRect(timesText.rectTransform);
						num6 = UIParts.CalcurateScreenSpaceRect(component3).x - rect2.x;
					}
				}
				if (info == null || string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] files = Directory.GetFiles(text, $"*_{info.nameAnimation}_{info.id}.png");
				if ((files == null || files.Length == 0) && !string.IsNullOrWhiteSpace(text3))
				{
					files = Directory.GetFiles(text, $"*_{text3}_{info.id}.png");
				}
				if (files != null && files.Length != 0)
				{
					toggle.gameObject.AddComponent<TooltipImageTrigger>().Setup(files[0], Vector3.right * num6);
				}
				else
				{
					Utl.LogOutput($"file not found: XX_{info.nameAnimation}_{info.id}.png, {text3}");
				}
				if (ConfigManager.Config.privateUse && files != null && 1 < files.Length)
				{
					NotificationCenter.ShowMessage(string.Format("{0}: {1}", files.Length, string.Join(", ", files.Select((string file) => Path.GetFileName(file)))));
				}
			}
			List<Image> lines = new List<Image>();
			appendMenuFilterRP.Subscribe(delegate(string label)
			{
				lines.ForEach(delegate(Image line)
				{
					UnityEngine.Object.Destroy(line.gameObject);
				});
				lines.Clear();
				bool flag = SortType.Category == Inst?.currentSortType && (string.IsNullOrWhiteSpace(label) || new string[2] { "他", "全" }.Contains(label));
				RectTransform rectTransform = null;
				bool flag2 = false;
				int num9 = 0;
				Toggle[] componentsInChildren3 = putParentObj.GetComponentsInChildren<Toggle>();
				foreach (Toggle toggle2 in componentsInChildren3)
				{
					RectTransform component6 = toggle2.GetComponent<RectTransform>();
					TextMeshProUGUI actionSubMenuToggleText = GetActionSubMenuToggleText(component6);
					if (!(null == actionSubMenuToggleText))
					{
						if (flag)
						{
							int num11 = Utl.PositionCategory(actionSubMenuToggleText.text);
							if (num9 != num11)
							{
								flag2 = false;
								if (0 < num9)
								{
									lines.Add(DrawLine(component6, Color.white));
								}
								num9 = num11;
							}
						}
						if (!flag2 && null != rectTransform && addedAnimations.Contains(toggle2.transform))
						{
							flag2 = true;
							lines.Add(DrawLine(rectTransform, Color.yellow));
							lines.Last().rectTransform.localPosition += Vector3.down * rectTransform.rect.height;
							if (!flag)
							{
								break;
							}
						}
						rectTransform = component6;
					}
				}
			}).AddTo(timesTextDisposables);
			AppendMenuFilter(gameObject, putParentObj);
			bt.Display();
			Image DrawLine(RectTransform rectTransform, Color color5)
			{
				int num9 = 32;
				int num10 = expandWidth + num9;
				Vector2Int pos = Vector2Int.left * (num10 - 2) - Vector2Int.down * ((int)rectTransform.rect.height + 1);
				Image image = UIParts.Line(rectTransform.gameObject, pos, num10);
				image.rectTransform.sizeDelta = new Vector2(image.rectTransform.sizeDelta.x, 4f);
				image.color = color5;
				return image;
			}
		}

		private static TextMeshProUGUI GetActionSubMenuToggleText(Transform transform)
		{
			return Array.Find(transform.GetComponentsInChildren<TextMeshProUGUI>(includeInactive: true), (TextMeshProUGUI tmp) => "TextMeshPro Text" == tmp.name);
		}

		private static void AppendMenuFilter(GameObject parentObj, GameObject putParentObj)
		{
			Dictionary<string, int> filterDic = new Dictionary<string, int>
			{
				{ "正", 1 },
				{ "騎", 2 },
				{ "後", 3 },
				{ "側", 4 },
				{ "駅", 5 },
				{ "立", 6 },
				{ "座", 8 },
				{ "他", 999 },
				{ "全", 0 }
			};
			string n = "FilterButtons";
			GameObject gameObject = parentObj.transform.Find(n)?.gameObject;
			if (null != gameObject)
			{
				if (!string.IsNullOrWhiteSpace(appendMenuFilterRP.Value))
				{
					MenuFilterToggles(appendMenuFilterRP.Value);
				}
				return;
			}
			RectTransform component = parentObj.GetComponent<RectTransform>();
			gameObject = UICreator.CreateUIObject(n, parentObj);
			RectTransform component2 = gameObject.GetComponent<RectTransform>();
			component2.sizeDelta = new Vector2(component.rect.width, 35f);
			component2.localPosition += Vector3.up * (component.rect.height + component2.rect.height) / 2f;
			Vector2Int value = new Vector2Int(95, 0);
			foreach (string label in filterDic.Keys)
			{
				Button button = UIParts.Button(gameObject, label, 32f, value);
				value.x += (int)button.GetComponent<RectTransform>().rect.width + 5;
				button.OnClickAsObservable().Subscribe(delegate
				{
					MenuFilterToggles(label);
				});
			}
			if (!(null != Inst))
			{
				return;
			}
			value.x = 20;
			Button but = UIParts.Button(gameObject, $"{Inst.currentSortType}", 70f, value);
			but.OnClickAsObservable().Subscribe(delegate
			{
				Inst.currentSortType++;
				if (Utl.EnumToList<SortType>().Count <= (int)Inst.currentSortType)
				{
					Inst.currentSortType = SortType.Normal;
				}
				but.GetComponentInChildren<Text>().text = $"{Inst.currentSortType}";
				SortPosition(Inst.currentSortType, putParentObj);
				appendMenuFilterRP.SetValueAndForceNotify(appendMenuFilterRP.Value);
			});
			void MenuFilterToggles(string text)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					foreach (Transform item in putParentObj.transform)
					{
						int num = Utl.PositionCategory(GetActionSubMenuToggleText(item)?.text);
						bool active = true;
						if (!(text == "全"))
						{
							active = ((!(text == "他")) ? (num == filterDic[text]) : new int[3] { 7, 9, 999 }.Contains(num));
						}
						item.gameObject.SetActiveIfDifferent(active);
					}
					appendMenuFilterRP.SetValueAndForceNotify(text);
				}
			}
		}

		private static void SortPosition(SortType sortType, GameObject putParentObj)
		{
			switch (sortType)
			{
			case SortType.Normal:
			{
				foreach (Transform item in from Transform node in putParentObj.transform
					orderby Array.FindIndex(initialOrder, (Transform info) => info == node)
					select node)
				{
					item.SetAsLastSibling();
				}
				break;
			}
			case SortType.Category:
			{
				foreach (Transform item2 in from Transform node in putParentObj.transform
					orderby Utl.PositionCategory(GetActionSubMenuToggleText(node)?.text)
					select node)
				{
					item2.SetAsLastSibling();
				}
				break;
			}
			case SortType.Star:
				foreach (Transform item3 in from Transform node in putParentObj.transform
					orderby TimesOrder(node)
					select node)
				{
					item3.SetAsLastSibling();
				}
				if (SortType.Star != sortType)
				{
					break;
				}
				{
					foreach (Transform item4 in from Transform node in putParentObj.transform
						orderby StarOrder(node)
						select node)
					{
						item4.SetAsFirstSibling();
					}
					break;
				}
			case SortType.Times:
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
					break;
				}
			}
			int StarOrder(Transform transform)
			{
				int num = AnimInfoStars.Inst.Rank(transform.GetComponent<HSprite.AnimationInfoComponent>()?.info);
				if (!addedAnimations.Contains(transform))
				{
					num += 100000;
				}
				return num;
			}
			int TimesOrder(Transform transform)
			{
				int num = AnimInfoStars.Inst.PlayTimes(transform.GetComponent<HSprite.AnimationInfoComponent>()?.info);
				if (!addedAnimations.Contains(transform))
				{
					num += 100000;
				}
				return num;
			}
		}

		private static void ClickStars(HSceneProc.AnimationListInfo info, int rank, RawImage[] starImages)
		{
			if (starColorOn == starImages[rank - 1].color && (3 <= rank || !(starColorOn == starImages[rank].color)))
			{
				rank--;
			}
			AnimInfoStars.Inst?.Rank(info, rank);
			foreach (int item in Enumerable.Range(1, starImages.Length))
			{
				starImages[item - 1].color = ((rank >= item) ? starColorOn : starColorOff);
			}
		}

		public static void ChaFileListAdditions(CustomFileListCtrl listCtrl, Subject<List<CustomFileInfo>> subject)
		{
			CustomFileListSelecter component = listCtrl.transform.parent.GetComponent<CustomFileListSelecter>();
			if (null != component && 1 != component.sex)
			{
				return;
			}
			CustomFileWindow.FileWindowType fileWindowType = ChaUtl.FileWindowType(listCtrl);
			if (!new CustomFileWindow.FileWindowType[2]
			{
				CustomFileWindow.FileWindowType.CharaLoad,
				CustomFileWindow.FileWindowType.CharaSave
			}.Contains(fileWindowType))
			{
				return;
			}
			List<CustomFileInfo> list = ChaUtl.CustomFileInfoList(listCtrl);
			if (list == null)
			{
				return;
			}
			if (Def.Debug)
			{
				RectTransform component2 = listCtrl.GetComponent<RectTransform>();
				if (null != component2 && Vector3.one == component2.localScale)
				{
					component2.localScale = Vector3.one * 0.5f;
					component2.localPosition += Vector3.down * component2.rect.height * 0.25f;
				}
			}
			Utl.LogOutput($"ChaFileListAdditions({fileWindowType}): {listCtrl.GetFullPath()}");
			Singleton<ChaFileStars>.Instance.Init(list);
			foreach (CustomFileInfo item in list)
			{
				FileInfoThumbExpansion(item, item.FileName);
			}
			subject.OnNext(list);
			UniTask.Void(async delegate
			{
				await UniTask.NextFrame();
				UpdateSort(listCtrl);
			});
		}

		public static void FileInfoThumbExpansion(CustomFileInfo info, string name)
		{
			FileInfoThumbExpansion(info.fic.imgThumb.rectTransform, info.FileName, name);
		}

		public static void FileInfoThumbExpansion(RectTransform frameRT, string fileName, string name = "")
		{
			Color colorOff = starColorOff;
			Color colorOn = starColorOn;
			colorOff.ChangeAlpha(0.5f);
			colorOn.ChangeAlpha(0.8f);
			GameObject gameObject = UICreator.CreateUIObject("Stars", frameRT.gameObject);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.SetAsLastSibling();
			component.SetAnchor(AnchorPresets.TopRight);
			component.SetPivot(PivotPresets.TopRight);
			HorizontalLayoutGroup horizontalLayoutGroup = gameObject.AddComponent<HorizontalLayoutGroup>();
			horizontalLayoutGroup.childAlignment = TextAnchor.UpperRight;
			horizontalLayoutGroup.childControlWidth = false;
			horizontalLayoutGroup.childControlHeight = false;
			horizontalLayoutGroup.childForceExpandWidth = false;
			horizontalLayoutGroup.childForceExpandHeight = false;
			int num = Singleton<ChaFileStars>.Instance.Rank(fileName);
			RawImage rawImage = FileListPrefabStarImage();
			RawImage[] starImages = null;
			foreach (int index in Enumerable.Range(0, ChaFileStars.MaxRange))
			{
				GameObject obj = UIUtl.CopyAndSetParent(rawImage.gameObject, gameObject, worldPositionStays: false);
				obj.GetComponent<RawImage>().color = ((num > index) ? colorOn : colorOff);
				obj.AddComponent<Button>().OnClickAsObservable().Subscribe(delegate
				{
					ClickStars(fileName, index + 1);
				});
			}
			starImages = gameObject.GetComponentsInChildren<RawImage>();
			Singleton<ChaFileStars>.Instance.OnChangeRankAsObservable.Where((ChaFileStars.ChaFileStar x) => x.fileName == fileName).Subscribe(delegate(ChaFileStars.ChaFileStar x)
			{
				Enumerable.Range(0, starImages.Length).ToList().ForEach(delegate(int i)
				{
					starImages[i].color = ((x.rank > i) ? colorOn : colorOff);
				});
			}).AddTo(gameObject);
			Text text = UIUtl.CopyAndSetParent(FileListPrefabNameText().gameObject, frameRT.gameObject, worldPositionStays: false).GetComponent<Text>();
			text.text = name;
			Text countText = UIUtl.CopyAndSetParent(FileListPrefabCountText(-(int)rawImage.rectTransform.rect.height).gameObject, frameRT.gameObject, worldPositionStays: false).GetComponent<Text>();
			countText.text = PlayTimesString();
			Singleton<ChaFileStars>.Instance?.OnCountUpAsObservable.Where((ChaFileStars.ChaFileStar chaFileStar) => fileName == chaFileStar.fileName).Subscribe(delegate
			{
				countText.text = PlayTimesString();
			}).AddTo(countText);
			UpdateTextWidth();
			Rect before = frameRT.rect;
			(from _ in frameRT.OnRectTransformDimensionsChangeAsObservable()
				select frameRT.rect.width into width
				where before.width != width
				select width).Subscribe(delegate
			{
				UpdateTextWidth();
			}).AddTo(frameRT);
			void ClickStars(string starFileName, int starRank)
			{
				if (colorOn == starImages[starRank - 1].color && (starImages.Length <= starRank || !(colorOn == starImages[starRank].color)))
				{
					starRank--;
				}
				Singleton<ChaFileStars>.Instance.Rank(starFileName, starRank);
			}
			string PlayTimesString()
			{
				string text2 = Singleton<ChaFileStars>.Instance?.PlayTimes(fileName).ToString();
				if (!string.IsNullOrWhiteSpace(text2) && !(0.ToString() == text2))
				{
					return text2;
				}
				return string.Empty;
			}
			void UpdateTextWidth()
			{
				text.rectTransform.sizeDelta = new Vector2(frameRT.rect.width, text.rectTransform.rect.height);
				countText.rectTransform.sizeDelta = new Vector2(frameRT.rect.width, countText.rectTransform.rect.height);
			}
		}

		private static RawImage FileListPrefabStarImage()
		{
			string text = "FileListPrefabStarImage";
			RawImage rawImage = GVar.PrefabRoot.transform.FindLoop(text)?.GetComponent<RawImage>();
			if (null == rawImage)
			{
				rawImage = UICreator.CreateRawImage(GVar.PrefabRoot, text);
				rawImage.rectTransform.sizeDelta = Vector2.one * 20f;
				Texture2D texture2D = new Texture2D((int)rawImage.rectTransform.sizeDelta.x, (int)rawImage.rectTransform.sizeDelta.y);
				texture2D.LoadImage(Convert.FromBase64String(Icons.base64texStar));
				rawImage.texture = texture2D;
			}
			return rawImage;
		}

		private static Text FileListPrefabNameText()
		{
			string text = "FileListPrefabNameText";
			Text text2 = GVar.PrefabRoot.transform.FindLoop(text)?.GetComponent<Text>();
			if (null == text2)
			{
				text2 = UICreator.CreateText(GVar.PrefabRoot.gameObject, text);
				text2.color = Color.cyan;
				text2.fontSize = 16;
				text2.resizeTextMaxSize = text2.fontSize;
				text2.resizeTextMinSize = text2.resizeTextMaxSize - 2;
				text2.resizeTextForBestFit = true;
				text2.horizontalOverflow = HorizontalWrapMode.Wrap;
				text2.verticalOverflow = VerticalWrapMode.Overflow;
				text2.alignment = TextAnchor.LowerLeft;
				text2.rectTransform.SetAnchor(AnchorPresets.BottomLeft);
				text2.rectTransform.SetPivot(PivotPresets.BottomLeft);
				text2.gameObject.AddComponent<NicerOutline>().effectColor = Color.black;
				ContentSizeFitter orAddComponent = text2.GetOrAddComponent<ContentSizeFitter>();
				orAddComponent.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
				orAddComponent.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
			}
			return text2;
		}

		private static Text FileListPrefabCountText(int offsetY)
		{
			string text = "FileListPrefabCountText";
			Text text2 = GVar.PrefabRoot.transform.FindLoop(text)?.GetComponent<Text>();
			if (null == text2)
			{
				text2 = UICreator.CreateText(GVar.PrefabRoot.gameObject, text);
				text2.color = Color.cyan;
				text2.fontSize = 16;
				text2.resizeTextMaxSize = text2.fontSize;
				text2.resizeTextMinSize = text2.resizeTextMaxSize - 2;
				text2.resizeTextForBestFit = true;
				text2.alignment = TextAnchor.UpperRight;
				text2.rectTransform.SetAnchor(AnchorPresets.TopRight, -3, offsetY);
				text2.rectTransform.SetPivot(PivotPresets.TopRight);
				text2.gameObject.AddComponent<NicerOutline>().effectColor = Color.black;
			}
			return text2;
		}

		public static void CustomCharaFileAdditions(CustomCharaFile customCharaFile, IObservable<List<CustomFileInfo>> onCreateList)
		{
			CustomFileWindow fileWindow = Traverse.Create(customCharaFile).Field("fileWindow").GetValue<CustomFileWindow>();
			if (null == fileWindow || null == fileWindow.btnChaLoadLoad)
			{
				return;
			}
			CustomFileListCtrl listCtrl = Traverse.Create(customCharaFile).Field("listCtrl").GetValue<CustomFileListCtrl>();
			if (null == listCtrl)
			{
				return;
			}
			List<CustomFileInfo> lstFileInfo = ChaUtl.CustomFileInfoList(listCtrl);
			if (lstFileInfo == null)
			{
				return;
			}
			Utl.LogOutput($"CustomCharaFileAdditions({fileWindow.fwType}({(int)fileWindow.fwType})): {fileWindow.GetFullPath()}, {listCtrl.GetFullPath()}");
			Toggle value = Traverse.Create(listCtrl).Field("tglAddInfo").GetValue<Toggle>();
			if (null != value)
			{
				value.isOn = false;
			}
			AddSortToggle(listCtrl);
			Button prevButton = CloneButton(fileWindow.btnChaLoadLoad, "前へ", 10, right: true);
			if (ConfigManager.Config.privateUse)
			{
				prevButton.GetComponent<RectTransform>().sizeDelta += Vector2.left * 40f;
			}
			Button nextButton = CloneButton(prevButton, "次へ", 10, right: true);
			Button copyButton = null;
			Button moveButton = null;
			Button trashButton = null;
			if (ConfigManager.Config.privateUse)
			{
				Button button = CloneButton(fileWindow.btnChaLoadLoad, "化粧のみ", 20);
				button.OnClickAsObservable().Subscribe(delegate
				{
					CustomFileInfoComponent selectTopItem = listCtrl.GetSelectTopItem();
					if (!(null == selectTopItem))
					{
						ChaFileFace chaFileFace = ChaUtl.ChaPartFileControl.LoadPartFace(selectTopItem.fileInfo.FullPath);
						if (chaFileFace != null)
						{
							ChaControl chaCtrl = Singleton<CustomBase>.Instance.chaCtrl;
							chaCtrl.chaFile.custom.face.baseMakeup = chaFileFace.baseMakeup;
							chaCtrl.Reload(noChangeClothes: true, noChangeHead: false, noChangeHair: true, noChangeBody: true);
							Singleton<CustomBase>.Instance.updateCustomUI = true;
						}
					}
				});
				Button button2 = CloneButton(button, "肌の色");
				button2.OnClickAsObservable().Subscribe(delegate
				{
					CustomFileInfoComponent selectTopItem = listCtrl.GetSelectTopItem();
					if (!(null == selectTopItem))
					{
						ChaFileBody chaFileBody = ChaUtl.ChaPartFileControl.LoadPartBody(selectTopItem.fileInfo.FullPath);
						if (chaFileBody != null)
						{
							ChaControl chaCtrl = Singleton<CustomBase>.Instance.chaCtrl;
							chaCtrl.chaFile.custom.body.skinMainColor = chaFileBody.skinMainColor;
							chaCtrl.chaFile.custom.body.skinSubColor = chaFileBody.skinSubColor;
							chaCtrl.Reload(noChangeClothes: true, noChangeHead: true, noChangeHair: true);
							Singleton<CustomBase>.Instance.updateCustomUI = true;
						}
					}
				});
				copyButton = CloneButton(nextButton, "Copy", 10, right: true);
				(from _ in copyButton.OnClickAsObservable()
					select listCtrl.GetSelectTopItem()?.info into cfInfo
					where cfInfo != null
					select cfInfo).Subscribe(delegate(CustomFileInfo cfInfo)
				{
					MoveCardFile(true, MoveMode.COPY, listCtrl, delegate
					{
						fileWindow?.btnChaLoadLoad?.onClick.Invoke();
					}, cfInfo);
				}).AddTo(copyButton);
				moveButton = CloneButton(copyButton, "Move", 10, right: true);
				(from _ in moveButton.OnClickAsObservable()
					select listCtrl.GetSelectTopItem()?.info into cfInfo
					where cfInfo != null
					select cfInfo).Subscribe(delegate(CustomFileInfo cfInfo)
				{
					MoveCardFile(true, MoveMode.MOVE, listCtrl, delegate
					{
						fileWindow?.btnChaLoadLoad?.onClick.Invoke();
					}, cfInfo);
				}).AddTo(moveButton);
				trashButton = CloneButton(moveButton, "Delete", 10, right: true);
				(from _ in trashButton.OnClickAsObservable()
					select listCtrl.GetSelectTopItem()?.info into cfInfo
					where cfInfo != null
					select cfInfo).Subscribe(delegate(CustomFileInfo cfInfo)
				{
					MoveCardFile(true, MoveMode.TRASH, listCtrl, delegate
					{
						fileWindow?.btnChaLoadLoad?.onClick.Invoke();
					}, cfInfo);
				}).AddTo(trashButton);
				UniTask.Void(async delegate
				{
					CancellationToken cancellationTokenOnDestroy = listCtrl.GetCancellationTokenOnDestroy();
					await UniTask.WaitUntil(() => listCtrl.categories != null, PlayerLoopTiming.Update, cancellationTokenOnDestroy);
					Toggle source = listCtrl.categories.Last();
					RectTransform component = source.GetComponent<RectTransform>();
					GameObject obj = UIUtl.CopyAndSetParent(source.gameObject, component.parent.parent.gameObject, worldPositionStays: false);
					obj.GetComponentInChildren<TextMeshProUGUI>().text = "★";
					RectTransform component2 = obj.GetComponent<RectTransform>();
					component2.sizeDelta = new Vector2(60f, component2.rect.height);
					component2.localPosition = component.localPosition;
					component2.localPosition += Vector3.right * component.rect.width;
					Toggle component3 = obj.GetComponent<Toggle>();
					component3.isOn = false;
					component3.OnValueChangedAsObservable().Subscribe(delegate(bool isOn)
					{
						lstFileInfo.Where((CustomFileInfo info) => Singleton<ChaFileStars>.Instance.Rank(info.FileName) == 0).ToList().ForEach(delegate(CustomFileInfo info)
						{
							info.fic.gameObject.SetActiveIfDifferent(!isOn);
						});
					}).AddTo(component3);
					await UniTask.NextFrame();
					source.isOn = false;
				});
				Button[] buttons = new Button[5] { button, button2, copyButton, moveButton, trashButton }.Where((Button b) => null != b).ToArray();
				onCreateList.Subscribe(delegate(List<CustomFileInfo> list)
				{
					Button[] array2 = buttons;
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i].interactable = false;
					}
					foreach (Toggle toggle in from info in list
						where null != info?.fic?.tgl
						select info.fic.tgl)
					{
						IObservable<bool> source = toggle.OnValueChangedAsObservable().Skip(1);
						source.Where((bool flag) => !flag && listCtrl.GetSelectIndex().Length == 0).Subscribe(delegate
						{
							toggle.isOn = true;
							fileWindow.btnChaLoadLoad.onClick.Invoke();
						});
						(from flag in source
							where flag && 1 == listCtrl.GetSelectIndex().Length
							where Input.GetKey(KeyCode.LeftControl)
							select flag).Subscribe(delegate
						{
							fileWindow.btnChaLoadLoad.onClick.Invoke();
						});
						source.Subscribe(delegate
						{
							bool interactable = listCtrl.GetSelectIndex().Length != 0;
							foreach (Button item in buttons.Where((Button b) => interactable != b.interactable))
							{
								item.interactable = interactable;
							}
						});
					}
				}).AddTo(customCharaFile);
			}
			Subject<Unit> m_SelectNextCard_Subject = new Subject<Unit>();
			m_SelectNextCard_Subject.Throttle(TimeSpan.FromSeconds(0.6000000238418579)).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					if (ConfigManager.Config.privateUse)
					{
						NotificationCenter.ShowMessage("Start Loading...");
						await UniTask.Yield();
					}
					fileWindow.btnChaLoadLoad.onClick.Invoke();
				});
			}).AddTo(customCharaFile);
			nextButton.OnClickAsObservable().Subscribe(delegate
			{
				SelectNextCard();
			});
			prevButton.OnClickAsObservable().Subscribe(delegate
			{
				SelectNextCard(prev: true);
			});
			CustomScene rootComponent = Scene.GetRootComponent<CustomScene>("CustomScene");
			if (!(null != rootComponent) || !ConfigManager.Config.privateUse)
			{
				return;
			}
			CustomChangeSystemMenu customChangeSystemMenu = null;
			CustomChangeMainMenu componentInChildren = rootComponent.GetComponentInChildren<CustomChangeMainMenu>();
			if (null != componentInChildren)
			{
				customChangeSystemMenu = Traverse.Create(componentInChildren).Field("ccSystemMenu").GetValue<CustomChangeSystemMenu>();
			}
			Toggle tglLoadChara = null;
			if (null != customChangeSystemMenu)
			{
				tglLoadChara = Array.Find(customChangeSystemMenu.items, (UI_ToggleGroupCtrl.ItemInfo item) => "tglLoadChara" == item.tglItem.name)?.tglItem;
			}
			if (!(null != tglLoadChara))
			{
				return;
			}
			KeyCode[] array = new KeyCode[2]
			{
				KeyCode.N,
				KeyCode.P
			};
			foreach (KeyCode keyCode in array)
			{
				(from _ in (from _ in tglLoadChara.OnKeyDownAsObservable(keyCode)
						select keyCode).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where tglLoadChara.isOn
					where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
					select _).Subscribe(delegate
				{
					((KeyCode.N == keyCode) ? nextButton : prevButton).onClick.Invoke();
				});
			}
			KeyCode[] keyCodes = new KeyCode[4]
			{
				KeyCode.Alpha0,
				KeyCode.Alpha1,
				KeyCode.Alpha2,
				KeyCode.Alpha3
			};
			array = keyCodes;
			foreach (KeyCode keyCode2 in array)
			{
				(from _ in (from _ in tglLoadChara.OnKeyDownAsObservable(keyCode2)
						select keyCode2).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where tglLoadChara.isOn
					where listCtrl.GetSelectTopItem()
					select _).Subscribe(delegate
				{
					Singleton<ChaFileStars>.Instance.Rank(listCtrl.GetSelectTopItem().fileInfo.FileName, Array.FindIndex(keyCodes, (KeyCode k) => keyCode2 == k));
				});
			}
			(from _ in (from _ in tglLoadChara.OnKeyDownAsObservable(KeyCode.C)
					select KeyCode.C).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where tglLoadChara.isOn
				select _).Subscribe(delegate
			{
				copyButton?.onClick.Invoke();
			});
			(from _ in (from _ in tglLoadChara.OnKeyDownAsObservable(KeyCode.M)
					select KeyCode.M).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where tglLoadChara.isOn
				select _).Subscribe(delegate
			{
				moveButton?.onClick.Invoke();
			});
			(from _ in (from _ in tglLoadChara.OnKeyDownAsObservable(KeyCode.D)
					select KeyCode.D).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where tglLoadChara.isOn
				select _).Subscribe(delegate
			{
				trashButton?.onClick.Invoke();
			});
			(from _ in (from _ in tglLoadChara.OnKeyDownAsObservable(KeyCode.L)
					select KeyCode.L).Do(delegate(KeyCode key)
				{
					UIUtl.DisableShortcutKeyInCurrentFrame(key);
				})
				where tglLoadChara.isOn
				select _).Subscribe(delegate
			{
				fileWindow?.btnChaLoadLoad?.onClick.Invoke();
			});
			void SelectNextCard(bool prev = false)
			{
				List<CustomFileInfo> list = lstFileInfo.Where((CustomFileInfo info) => info.fic.gameObject.activeSelf).ToList();
				if (list.Count != 0)
				{
					CustomFileInfoComponent selectTopItem = listCtrl.GetSelectTopItem();
					if (selectTopItem == null)
					{
						listCtrl.SelectItem(prev ? list.Last().index : list.First().index);
					}
					else
					{
						int num2 = list.FindIndex((CustomFileInfo info) => listCtrl.GetSelectIndex().First() == info.index);
						if (-1 < num2)
						{
							num2 += ((!prev) ? 1 : (-1));
							if (list.Count <= num2)
							{
								listCtrl.SelectItem(list.First().index);
							}
							else if (0 > num2)
							{
								listCtrl.SelectItem(list.Last().index);
							}
							else
							{
								listCtrl.SelectItem(list[num2].index);
							}
						}
						else
						{
							listCtrl.SelectItem(prev ? list.Last().index : list.First().index);
						}
					}
					selectTopItem = listCtrl.GetSelectTopItem();
					if (null != selectTopItem)
					{
						ScrollRect componentInChildren2 = customCharaFile.GetComponentInChildren<ScrollRect>();
						if (null != componentInChildren2)
						{
							componentInChildren2.ScrollToCentering(selectTopItem.gameObject);
						}
						m_SelectNextCard_Subject.OnNext(Unit.Default);
					}
				}
			}
		}

		public static void FreeHCharaSelectAdditions(FreeHCharaSelect freeHCharaSelect, IObservable<List<CustomFileInfo>> onCreateList)
		{
			GameObject go = freeHCharaSelect.gameObject;
			UniTask.Void(async delegate
			{
				await UniTask.DelayFrame(2);
				UIUtl.SetToggle(Array.Find(go.GetComponentsInChildren<Toggle>(), (Toggle t) => "tglAddInfo" == t.name), value: false);
				UIUtl.SetToggle(Array.Find(go.GetComponentsInChildren<TextMeshProUGUI>(), (TextMeshProUGUI t) => "プリセット" == t.text)?.GetComponentInParent<Toggle>(), value: false);
			});
			CustomFileListSelecter value = Traverse.Create(freeHCharaSelect).Field("_customFileListSelecter").GetValue<CustomFileListSelecter>();
			if (null == value)
			{
				return;
			}
			CustomFileListCtrl listCtrl = Traverse.Create(value).Field("listCtrl").GetValue<CustomFileListCtrl>();
			if (null == listCtrl)
			{
				return;
			}
			if (Def.Debug)
			{
				go.GetOrAddComponent<CanvasGroup>().alpha = 0.022f;
			}
			AddSortToggle(listCtrl);
			if (!ConfigManager.Config.privateUse)
			{
				return;
			}
			Button btnEnter = Array.Find(go.GetComponentsInChildren<Button>(), (Button b) => "btnEnter" == b.name);
			Button button = CloneButton(btnEnter, "Copy", 60);
			button.GetComponent<RectTransform>().sizeDelta += Vector2.left * 40f;
			Button moveButton = CloneButton(button, "Move");
			Button trashButton = CloneButton(moveButton, "Delete");
			(from _ in button.OnClickAsObservable()
				select listCtrl.GetSelectTopItem()?.info into cfInfo
				where cfInfo != null
				select cfInfo).Subscribe(delegate(CustomFileInfo cfInfo)
			{
				MoveCardFile(true, MoveMode.COPY, listCtrl, null, cfInfo);
			}).AddTo(button);
			(from _ in moveButton.OnClickAsObservable()
				select listCtrl.GetSelectTopItem()?.info into cfInfo
				where cfInfo != null
				select cfInfo).Subscribe(delegate(CustomFileInfo cfInfo)
			{
				MoveCardFile(true, MoveMode.MOVE, listCtrl, null, cfInfo);
			}).AddTo(moveButton);
			(from _ in trashButton.OnClickAsObservable()
				select listCtrl.GetSelectTopItem()?.info into cfInfo
				where cfInfo != null
				select cfInfo).Subscribe(delegate(CustomFileInfo cfInfo)
			{
				MoveCardFile(true, MoveMode.TRASH, listCtrl, null, cfInfo);
			}).AddTo(trashButton);
			ReactiveProperty<bool> interactable = new ReactiveProperty<bool>(btnEnter.interactable);
			(from _ in btnEnter.UpdateAsObservable()
				select btnEnter.interactable).Subscribe(delegate(bool val)
			{
				if (interactable.Value != val)
				{
					interactable.Value = val;
				}
			}).AddTo(btnEnter);
			interactable.Subscribe(delegate(bool val)
			{
				moveButton.interactable = val;
			}).AddTo(moveButton);
			interactable.Subscribe(delegate(bool val)
			{
				trashButton.interactable = val;
			}).AddTo(trashButton);
			KeyCode[] keyCodes = new KeyCode[4]
			{
				KeyCode.Alpha0,
				KeyCode.Alpha1,
				KeyCode.Alpha2,
				KeyCode.Alpha3
			};
			KeyCode[] array = keyCodes;
			foreach (KeyCode keyCode in array)
			{
				(from _ in (from _ in listCtrl.OnKeyDownAsObservable(keyCode)
						select keyCode).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where listCtrl.GetSelectTopItem()
					select _).Subscribe(delegate
				{
					Singleton<ChaFileStars>.Instance.Rank(listCtrl.GetSelectTopItem().fileInfo.FileName, Array.FindIndex(keyCodes, (KeyCode k) => keyCode == k));
				}).AddTo(listCtrl);
			}
		}

		private static List<CustomFileInfo> MoveCardFile(bool chara = true, MoveMode mode = MoveMode.MOVE, CustomFileListCtrl listCtrl = null, Action postProc = null, params CustomFileInfo[] infos)
		{
			List<CustomFileInfo> moveList = new List<CustomFileInfo>();
			if (infos == null || !infos.Where((CustomFileInfo info) => info != null).Any())
			{
				NotificationCenter.ShowMessage(Utl.Colored("移動するカードがありません。"));
				return moveList;
			}
			string folder = Path.Combine(UserData.Path, chara ? "chara/female/" : "coordinate/");
			if (!Directory.Exists(folder))
			{
				return moveList;
			}
			folder = Path.Combine(folder, (mode == MoveMode.MOVE) ? "[Move]/" : ((MoveMode.COPY == mode) ? "[Copy]/" : "[Trash]/"));
			if (!Directory.Exists(folder))
			{
				Directory.CreateDirectory(folder);
			}
			folder = Path.Combine(folder, DateTime.Now.ToString("[yyyyMMdd]/"));
			if (!Directory.Exists(folder))
			{
				Directory.CreateDirectory(folder);
			}
			UniTask.Void(async delegate
			{
				int count = 0;
				CustomFileInfo[] array = infos;
				foreach (CustomFileInfo customFileInfo in array)
				{
					string text = Path.Combine(folder, Path.GetFileName(customFileInfo.FullPath));
					if (File.Exists(customFileInfo.FullPath) && !File.Exists(text))
					{
						if (MoveMode.COPY == mode)
						{
							File.Copy(customFileInfo.FullPath, text);
						}
						else
						{
							File.Move(customFileInfo.FullPath, text);
						}
						moveList.Add(customFileInfo);
						count++;
					}
				}
				int notMovedCount = infos.Length - count;
				await UniTask.NextFrame();
				string text2 = ((MoveMode.COPY == mode) ? "コピー" : "移動");
				NotificationCenter.ShowMessage(text2 + "した件数: " + Utl.Colored($"{count}") + ((0 < notMovedCount) ? (", " + text2 + "できなかった件数: " + Utl.Colored($"{notMovedCount}")) : ""), (0 < notMovedCount) ? 5 : 2);
				if (MoveMode.COPY != mode)
				{
					foreach (CustomFileInfo item in moveList)
					{
						item.fic.gameObject.SetActiveIfDifferent(active: false);
					}
					if (0 < moveList.Count && null != listCtrl)
					{
						CustomFileInfo customFileInfo2 = moveList.First();
						CustomFileInfoComponent customFileInfoComponent = null;
						bool flag = false;
						CustomFileInfoComponent[] componentsInChildren = customFileInfo2.fic.transform.parent.GetComponentsInChildren<CustomFileInfoComponent>(includeInactive: true);
						foreach (CustomFileInfoComponent customFileInfoComponent2 in componentsInChildren)
						{
							if (customFileInfo2.fic != customFileInfoComponent2)
							{
								if (customFileInfoComponent2.gameObject.activeSelf)
								{
									customFileInfoComponent = customFileInfoComponent2;
									if (flag)
									{
										break;
									}
								}
							}
							else
							{
								flag = true;
							}
						}
						if (null != customFileInfoComponent)
						{
							listCtrl.SelectItem(customFileInfoComponent.info.index);
							if (postProc != null)
							{
								postProc();
							}
						}
					}
				}
			});
			return moveList;
		}

		public static void ClothesFileListAdditions(CustomFileListCtrl listCtrl, Subject<List<CustomFileInfo>> subject)
		{
			if ("clothesFileWindow" != listCtrl.name && "cosFileControl" != listCtrl.transform.parent.name)
			{
				return;
			}
			CustomFileWindow.FileWindowType fileWindowType = ChaUtl.FileWindowType(listCtrl);
			if (!new CustomFileWindow.FileWindowType[2]
			{
				CustomFileWindow.FileWindowType.CoordinateLoad,
				CustomFileWindow.FileWindowType.CoordinateSave
			}.Contains(fileWindowType))
			{
				return;
			}
			List<CustomFileInfo> list = ChaUtl.CustomFileInfoList(listCtrl);
			if (list == null)
			{
				return;
			}
			Utl.LogOutput($"ClothesFileListAdditions({fileWindowType}({(int)fileWindowType})): {listCtrl.GetFullPath()}");
			Singleton<ChaFileStars>.Instance.Init(list);
			foreach (CustomFileInfo item in list.Where((CustomFileInfo fileInfo) => null != fileInfo?.fic?.imgThumb))
			{
				FileInfoThumbExpansion(item, item.name);
			}
			subject?.OnNext(list);
			UniTask.Void(async delegate
			{
				await UniTask.NextFrame();
				UpdateSort(listCtrl);
			});
		}

		private static void AddSortToggle(CustomFileListCtrl listCtrl)
		{
			Toggle[] value = Traverse.Create(listCtrl).Property("sortToggles").GetValue<Toggle[]>();
			if (value == null || value.Length == 0)
			{
				return;
			}
			HorizontalLayoutGroup component = value.First().transform.parent.parent.GetComponent<HorizontalLayoutGroup>();
			if (null != component && !component.enabled)
			{
				component.enabled = true;
			}
			RectTransform component2 = value.Last().transform.parent.GetComponent<RectTransform>();
			Utl.LogOutput($"before: {component2?.rect}, {component2.GetFullPath()}");
			CustomFileWindow.FileWindowType windowType = ChaUtl.FileWindowType(listCtrl);
			List<Toggle> list = new List<Toggle>();
			string[] array = new string[3] { "★", "回数", "ファイル名" };
			string[] array2 = array;
			foreach (string text in array2)
			{
				Toggle component3 = UIUtl.CopyAndSetParent(value.Last().gameObject, value.Last().transform.parent.gameObject, worldPositionStays: false).GetComponent<Toggle>();
				component3.transform.SetSiblingIndex(component3.transform.GetSiblingIndex() - 1);
				component3.gameObject.SetActiveIfDifferent(active: true);
				TextMeshProUGUI componentInChildren = component3.GetComponentInChildren<TextMeshProUGUI>();
				if (null != componentInChildren)
				{
					componentInChildren.text = text;
				}
				(from result in component3.OnValueChangedAsObservable()
					where result
					select result).Subscribe(delegate
				{
					UpdateSort(listCtrl);
				}).AddTo(component3);
				list.Add(component3);
			}
			Utl.LogOutput($"after: {component2?.rect}, {component2.GetFullPath()}");
			SortControl sortControl = sortControls.SortControl(windowType);
			if (sortControl == null || array.Length != list.Count)
			{
				return;
			}
			sortControl.SetToggles(list.ToArray());
			sortControl.sync = true;
			SortControl clone = sortControl.Clone;
			switch (clone.sortMode)
			{
			case SortControl.Mode.NORMAL:
				if (clone.sortType < value.Length)
				{
					value[clone.sortType].isOn = true;
					IntReactiveProperty value2 = Traverse.Create(listCtrl).Property("_sortType").GetValue<IntReactiveProperty>();
					if (value2 != null && value2.Value != clone.sortType)
					{
						value2.Value = clone.sortType;
					}
				}
				break;
			case SortControl.Mode.STAR:
				list[0].isOn = true;
				break;
			case SortControl.Mode.TIMES:
				list[1].isOn = true;
				break;
			case SortControl.Mode.FILENAME:
				list[2].isOn = true;
				break;
			}
			SortAscend value3 = Traverse.Create(listCtrl).Field("sortAscend").GetValue<SortAscend>();
			if (value3 != null && value3.Ascend != clone.sortAscend)
			{
				BoolReactiveProperty value4 = Traverse.Create(value3).Field("_ascend").GetValue<BoolReactiveProperty>();
				if (value4 != null && value4.Value != clone.sortAscend)
				{
					value4.Value = clone.sortAscend;
				}
			}
		}

		public static bool UpdateSort(CustomFileListCtrl listCtrl)
		{
			CustomFileListSelecter component = listCtrl.transform.parent.GetComponent<CustomFileListSelecter>();
			if (null != component && 1 != component.sex)
			{
				return true;
			}
			CustomFileWindow.FileWindowType fileWindowType = ChaUtl.FileWindowType(listCtrl);
			if (!new CustomFileWindow.FileWindowType[4]
			{
				CustomFileWindow.FileWindowType.CharaLoad,
				CustomFileWindow.FileWindowType.CharaSave,
				CustomFileWindow.FileWindowType.CoordinateLoad,
				CustomFileWindow.FileWindowType.CoordinateSave
			}.Contains(fileWindowType))
			{
				return true;
			}
			SortControl sortCtrl = sortControls.SortControl(fileWindowType);
			if (sortCtrl == null)
			{
				return true;
			}
			IntReactiveProperty value = Traverse.Create(listCtrl).Property("_sortType").GetValue<IntReactiveProperty>();
			if (value == null)
			{
				return true;
			}
			SortAscend value2 = Traverse.Create(listCtrl).Field("sortAscend").GetValue<SortAscend>();
			if (value2 == null)
			{
				return true;
			}
			Utl.LogOutput($"UpdateSort(0): {sortCtrl}");
			if (!sortCtrl.sync)
			{
				sortCtrl.sync = true;
				if (value.Value != sortCtrl.sortType)
				{
					value.Value = sortCtrl.sortType;
				}
				BoolReactiveProperty value3 = Traverse.Create(value2).Field("_ascend").GetValue<BoolReactiveProperty>();
				if (value3 != null && value3.Value != sortCtrl.sortAscend)
				{
					value3.Value = sortCtrl.sortAscend;
				}
			}
			else if (sortControls.Update(fileWindowType, value.Value, value2.Ascend))
			{
				sortControls.Save();
			}
			if (sortCtrl.sortMode == SortControl.Mode.NORMAL)
			{
				return true;
			}
			List<CustomFileInfo> lstFileInfo = ChaUtl.CustomFileInfoList(listCtrl);
			if (lstFileInfo == null)
			{
				return true;
			}
			if (value2.Ascend)
			{
				listCtrl.Sort(delegate
				{
					lstFileInfo.Sort((CustomFileInfo a, CustomFileInfo b) => Compare(a, b));
				});
			}
			else
			{
				listCtrl.Sort(delegate
				{
					lstFileInfo.Sort((CustomFileInfo a, CustomFileInfo b) => Compare(b, a));
				});
			}
			return false;
			int Compare(CustomFileInfo a, CustomFileInfo b)
			{
				int num = 0;
				switch (sortCtrl.sortMode)
				{
				case SortControl.Mode.STAR:
					num = Singleton<ChaFileStars>.Instance.Rank(a.FileName).CompareTo(Singleton<ChaFileStars>.Instance.Rank(b.FileName));
					break;
				case SortControl.Mode.TIMES:
					num = Singleton<ChaFileStars>.Instance.PlayTimes(a.FileName).CompareTo(Singleton<ChaFileStars>.Instance.PlayTimes(b.FileName));
					break;
				case SortControl.Mode.FILENAME:
					return a.FileName.CompareTo(b.FileName);
				}
				if (num == 0)
				{
					switch (sortCtrl.sortMode)
					{
					case SortControl.Mode.STAR:
						num = Singleton<ChaFileStars>.Instance.PlayTimes(a.FileName).CompareTo(Singleton<ChaFileStars>.Instance.PlayTimes(b.FileName));
						break;
					case SortControl.Mode.TIMES:
						num = Singleton<ChaFileStars>.Instance.Rank(a.FileName).CompareTo(Singleton<ChaFileStars>.Instance.Rank(b.FileName));
						break;
					}
				}
				if (num == 0)
				{
					num = a.FileName.CompareTo(b.FileName);
				}
				if (num == 0)
				{
					num = a.time.CompareTo(b.time);
				}
				return num;
			}
		}

		public static void ClothesFileControlAdditions(clothesFileControl clothesFileControl, IObservable<List<CustomFileInfo>> onCreateList)
		{
			if (clothesFileControl.kindSet != clothesFileControl.SettingKind.load)
			{
				return;
			}
			Button value = Traverse.Create(clothesFileControl).Field("btnLoad").GetValue<Button>();
			if (null == value)
			{
				return;
			}
			Utl.LogOutput("ClothesFileControlAdditions: " + clothesFileControl.GetFullPath());
			if (clothesFileControl.listCtrl?.categories != null && 1 < clothesFileControl.listCtrl.categories.Length)
			{
				clothesFileControl.listCtrl.categories[1].isOn = false;
			}
			AddSortToggle(clothesFileControl.listCtrl);
			Button clothesOnlyButton = CloneButton(value, "服のみ", 20);
			RectTransform component = clothesOnlyButton.GetComponent<RectTransform>();
			Toggle toggleAcc = null;
			int num = 10;
			if (clothesFileControl.listCtrl?.categories != null && 1 < clothesFileControl.listCtrl.categories.Length)
			{
				CustomFileListCtrl listCtrl = clothesFileControl.listCtrl;
				toggleAcc = UIUtl.CopyAndSetParent(((object)listCtrl != null) ? listCtrl.categories[1].gameObject : null, clothesOnlyButton.transform.parent.gameObject, worldPositionStays: false).GetComponent<Toggle>();
				toggleAcc.gameObject.SetActiveIfDifferent(active: true);
				toggleAcc.isOn = true;
				TextMeshProUGUI componentInChildren = toggleAcc.GetComponentInChildren<TextMeshProUGUI>();
				if (null != componentInChildren)
				{
					componentInChildren.overflowMode = TextOverflowModes.Overflow;
					componentInChildren.enableWordWrapping = false;
					componentInChildren.text = "アクセサリ(服)";
				}
				RectTransform component2 = toggleAcc.GetComponent<RectTransform>();
				component2.localPosition = component.localPosition;
				component2.anchorMax = component.anchorMax;
				component2.anchorMin = component.anchorMin;
				component2.pivot = component.pivot;
				component2.localPosition = component.localPosition + Vector3.left * (component2.rect.width / 2f + component.rect.width / 2f);
				component2.localPosition += Vector3.right * 15f + Vector3.up * 3f;
				num += (int)component2.rect.width + 5;
			}
			Button button = CloneButton(clothesOnlyButton, "下着のみ", num);
			Button button2 = (ConfigManager.Config.privateUse ? CloneButton(button, "Copy") : null);
			if (null != button2)
			{
				button2.GetComponent<RectTransform>().sizeDelta += Vector2.left * 50f;
			}
			Button button3 = ((null != button2) ? CloneButton(button2, "Move") : null);
			Button button4 = ((null != button2) ? CloneButton(button3, "Del") : null);
			Button[] buttons = new Button[5] { clothesOnlyButton, button, button2, button3, button4 }.Where((Button b) => null != b).ToArray();
			clothesOnlyButton.OnClickAsObservable().Subscribe(delegate
			{
				CustomFileInfoComponent selectTopItem = clothesFileControl.listCtrl.GetSelectTopItem();
				if (null != selectTopItem && (bool)clothesFileControl.chaCtrl)
				{
					if (null != toggleAcc && toggleAcc.isOn)
					{
						LoadSelectedCoordinate(clothesFileControl);
					}
					else
					{
						LoadCoordinateOnlyClothes(clothesFileControl.listCtrl, clothesFileControl.chaCtrl);
					}
				}
			}).AddTo(clothesFileControl);
			string currentSelectFileName = string.Empty;
			value.OnClickAsObservable().Merge(clothesOnlyButton.OnClickAsObservable()).Subscribe(delegate
			{
				currentSelectFileName = clothesFileControl.listCtrl?.GetSelectTopItem()?.info.FileName;
			})
				.AddTo(clothesFileControl);
			GVar.HSceneProc?.sprite?.clothCusutomCtrl?.OnDisableAsObservable().Where((Unit _) => !string.IsNullOrWhiteSpace(currentSelectFileName)).Subscribe(delegate
			{
				if (Singleton<ChaFileStars>.Instance?.Find(currentSelectFileName) != null)
				{
					Singleton<ChaFileStars>.Instance?.CountUp(currentSelectFileName);
				}
				else
				{
					ChaFileStars.ChaFileStar.CountUpAndSave(currentSelectFileName);
				}
				currentSelectFileName = string.Empty;
			})
				.AddTo(clothesFileControl);
			button.OnClickAsObservable().Subscribe(delegate
			{
				LoadCoordinate(clothesFileControl.listCtrl, clothesFileControl.chaCtrl, ChaUtl.underwareKinds);
			}).AddTo(clothesFileControl);
			if (null != button2)
			{
				button2?.OnClickAsObservable().Select((Unit _) => clothesFileControl.listCtrl.GetSelectTopItem().info).Where((CustomFileInfo cfInfo) => cfInfo != null)
					.Subscribe(delegate(CustomFileInfo cfInfo)
					{
						MoveCardFile(false, MoveMode.COPY, clothesFileControl.listCtrl, null, cfInfo);
					})
					.AddTo(button2);
				button3?.OnClickAsObservable().Select((Unit _) => clothesFileControl.listCtrl.GetSelectTopItem().info).Where((CustomFileInfo cfInfo) => cfInfo != null)
					.Subscribe(delegate(CustomFileInfo cfInfo)
					{
						MoveCardFile(false, MoveMode.MOVE, clothesFileControl.listCtrl, null, cfInfo);
					})
					.AddTo(button3);
				button4?.OnClickAsObservable().Select((Unit _) => clothesFileControl.listCtrl.GetSelectTopItem().info).Where((CustomFileInfo cfInfo) => cfInfo != null)
					.Subscribe(delegate(CustomFileInfo cfInfo)
					{
						MoveCardFile(false, MoveMode.TRASH, clothesFileControl.listCtrl, null, cfInfo);
					})
					.AddTo(button4);
			}
			CreateToggleAction(ChaUtl.CustomFileInfoList(clothesFileControl.listCtrl));
			onCreateList.Subscribe(delegate(List<CustomFileInfo> list)
			{
				CreateToggleAction(list);
			}).AddTo(clothesFileControl);
			RectTransform rectTransform = clothesFileControl.transform.Find("Window")?.GetComponent<RectTransform>();
			if (null != rectTransform)
			{
				float width = rectTransform.rect.width;
				float num2 = width * 0.37f;
				float num3 = width - num2;
				rectTransform.sizeDelta = new Vector2(num2, rectTransform.rect.height);
				rectTransform.localPosition += Vector3.left * ((width - num2) / 2f) * 1.2f;
				clothesFileControl.transform.Find("Panel")?.gameObject.SetActive(value: false);
				RectTransform rectTransform2 = rectTransform.Find("BasePanel")?.Find("MenuTitle")?.GetComponent<RectTransform>();
				RectTransform rectTransform3 = rectTransform2?.Find("btnClose")?.GetComponent<RectTransform>();
				rectTransform3.localPosition = new Vector3(rectTransform2.rect.width - rectTransform3.rect.width / 2f, rectTransform3.localPosition.y, 0f);
				RectTransform rectTransform4 = rectTransform.Find("WinRect")?.Find("imgBack")?.GetComponent<RectTransform>();
				RectTransform rectTransform5 = rectTransform4?.Find("imgName")?.GetComponent<RectTransform>();
				RectTransform rectTransform6 = rectTransform4?.Find("Header")?.GetComponent<RectTransform>();
				RectTransform rectTransform7 = rectTransform4?.Find("SortButtons")?.GetComponent<RectTransform>();
				if (null != rectTransform4 && null != rectTransform5 && null != rectTransform6 && null != rectTransform7)
				{
					rectTransform4.sizeDelta += Vector2.left * num3;
					rectTransform5.sizeDelta += Vector2.left * num3;
					rectTransform6.localPosition += Vector3.left * num3;
					rectTransform7.localPosition += Vector3.left * 80f;
				}
			}
			if (!ConfigManager.Config.privateUse)
			{
				return;
			}
			Subject<Unit> m_SelectNextCard_Subject = new Subject<Unit>();
			KeyCode[] array = new KeyCode[2]
			{
				KeyCode.N,
				KeyCode.P
			};
			foreach (KeyCode keyCode in array)
			{
				(from _ in (from _ in clothesFileControl.OnKeyDownAsObservable(keyCode)
						select keyCode).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
					where clothesFileControl.gameObject.activeSelf
					select _).Subscribe(delegate
				{
					SelectNextCard(KeyCode.P == keyCode);
				});
			}
			m_SelectNextCard_Subject.Throttle(TimeSpan.FromSeconds(0.6000000238418579)).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					NotificationCenter.ShowMessage("Start Loading...");
					await UniTask.Yield();
					clothesOnlyButton.onClick.Invoke();
				});
			}).AddTo(clothesFileControl);
			KeyCode[] keyCodes = new KeyCode[4]
			{
				KeyCode.Alpha0,
				KeyCode.Alpha1,
				KeyCode.Alpha2,
				KeyCode.Alpha3
			};
			array = keyCodes;
			foreach (KeyCode keyCode2 in array)
			{
				(from _ in (from _ in clothesFileControl.listCtrl.OnKeyDownAsObservable(keyCode2)
						select keyCode2).Do(delegate(KeyCode key)
					{
						UIUtl.DisableShortcutKeyInCurrentFrame(key);
					})
					where clothesFileControl.listCtrl.GetSelectTopItem()
					where null != Singleton<ChaFileStars>.Instance
					select _).Subscribe(delegate
				{
					int rank = Array.FindIndex(keyCodes, (KeyCode k) => keyCode2 == k);
					Singleton<ChaFileStars>.Instance.Rank(clothesFileControl.listCtrl.GetSelectTopItem().fileInfo.FileName, rank);
				}).AddTo(clothesFileControl.listCtrl);
			}
			void CreateToggleAction(List<CustomFileInfo> list)
			{
				if (list == null)
				{
					return;
				}
				Button[] array2 = buttons;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].interactable = false;
				}
				foreach (Toggle toggle in from info in list
					where null != info?.fic?.tgl
					select info.fic.tgl)
				{
					IObservable<bool> source = toggle.OnValueChangedAsObservable().Skip(1);
					source.Where((bool flag) => !flag && clothesFileControl.listCtrl.GetSelectIndex().Length == 0).Subscribe(delegate
					{
						toggle.isOn = true;
						clothesOnlyButton.onClick.Invoke();
					});
					(from flag in source
						where flag && 1 == clothesFileControl.listCtrl.GetSelectIndex().Length
						where Input.GetKey(KeyCode.LeftControl)
						select flag).Subscribe(delegate
					{
						clothesOnlyButton.onClick.Invoke();
					});
					source.Subscribe(delegate
					{
						bool interactable = clothesFileControl.listCtrl.GetSelectIndex().Length != 0;
						foreach (Button item in buttons.Where((Button b) => interactable != b.interactable))
						{
							item.interactable = interactable;
						}
					});
				}
			}
			void SelectNextCard(bool prev = false)
			{
				if (clothesFileControl.gameObject.activeSelf)
				{
					CustomFileListCtrl listCtrl2 = clothesFileControl.listCtrl;
					List<CustomFileInfo> list = ChaUtl.CustomFileInfoList(listCtrl2)?.Where((CustomFileInfo info) => info.show).ToList();
					if (list != null && list.Count != 0)
					{
						CustomFileInfoComponent selectTopItem = listCtrl2.GetSelectTopItem();
						if (selectTopItem == null)
						{
							listCtrl2.SelectItem(prev ? list.Last().index : list.First().index);
						}
						else
						{
							int num5 = list.FindIndex((CustomFileInfo info) => listCtrl2.GetSelectIndex().First() == info.index);
							if (-1 < num5)
							{
								num5 += ((!prev) ? 1 : (-1));
								if (list.Count <= num5)
								{
									listCtrl2.SelectItem(list.First().index);
								}
								else if (0 > num5)
								{
									listCtrl2.SelectItem(list.Last().index);
								}
								else
								{
									listCtrl2.SelectItem(list[num5].index);
								}
							}
							else
							{
								listCtrl2.SelectItem(prev ? list.Last().index : list.First().index);
							}
						}
						selectTopItem = listCtrl2.GetSelectTopItem();
						if (null != selectTopItem)
						{
							selectTopItem.GetComponentInParent<ScrollRect>()?.ScrollToCentering(selectTopItem.gameObject);
							m_SelectNextCard_Subject.OnNext(Unit.Default);
						}
					}
				}
			}
		}

		public static void ResetInitialAccessoryDic()
		{
			initialAccessoryDic = null;
		}

		private static void LoadSelectedCoordinate(clothesFileControl clothesFileControl)
		{
			CustomFileInfoComponent selectTopItem = clothesFileControl.listCtrl.GetSelectTopItem();
			if (null == selectTopItem || null == clothesFileControl.chaCtrl)
			{
				return;
			}
			NotificationCenter.ShowMessage("Load Coordinate: " + Utl.Colored(selectTopItem.info.name ?? ""));
			ChaControl chaCtrl = clothesFileControl.chaCtrl;
			ChaFileCoordinate nowCoordinate = chaCtrl.nowCoordinate;
			(int, Material, Shader)[] array = (from tuple3 in (from index in Enumerable.Range(0, chaCtrl.objAccessory.Length)
					select (index: index, obj: chaCtrl.objAccessory[index]) into tuple3
					where null != tuple3.obj
					select tuple3).SelectMany(((int index, GameObject obj) tuple3) => from rd in tuple3.obj.GetComponentsInChildren<Renderer>()
					select (index: tuple3.index, rd: rd)).SelectMany(((int index, Renderer rd) tuple3) => tuple3.rd.materials.Select((Material ml) => (index: tuple3.index, ml: ml)))
				select (index: tuple3.index, ml: tuple3.ml, shader: tuple3.ml.shader)).ToArray();
			byte[] bytes = (true ? null : MessagePackSerializer.Serialize(nowCoordinate.clothes));
			bool flag = false;
			byte[] array2 = (flag ? null : MessagePackSerializer.Serialize(nowCoordinate.accessory));
			if (initialAccessoryDic == null || !initialAccessoryDic.ContainsKey(chaCtrl.fileStatus.coordinateType))
			{
				if (initialAccessoryDic == null)
				{
					initialAccessoryDic = new Dictionary<int, byte[]>();
				}
				initialAccessoryDic.Add(chaCtrl.fileStatus.coordinateType, array2);
			}
			else
			{
				array2 = initialAccessoryDic[chaCtrl.fileStatus.coordinateType];
			}
			nowCoordinate.LoadFile(selectTopItem.info.FullPath);
			if (1 == 0)
			{
				nowCoordinate.clothes = MessagePackSerializer.Deserialize<ChaFileClothes>(bytes);
			}
			if (!flag)
			{
				ChaFileAccessory loadAccessory = nowCoordinate.accessory;
				nowCoordinate.accessory = MessagePackSerializer.Deserialize<ChaFileAccessory>(array2);
				int[] array3 = (from no in Enumerable.Range(0, nowCoordinate.accessory.parts.Length)
					where !chaCtrl.IsAccessory(no)
					select no).ToArray();
				int[] array4 = (from no in Enumerable.Range(0, loadAccessory.parts.Length)
					where loadAccessory.parts[no] != null && 0 < loadAccessory.parts[no].id && 120 != loadAccessory.parts[no].type && 122 != loadAccessory.parts[no].type && 123 != loadAccessory.parts[no].type && 121 != loadAccessory.parts[no].type && 130 != loadAccessory.parts[no].type && !loadAccessory.parts[no].partsOfHead
					select no).ToArray();
				foreach (int item2 in Enumerable.Range(0, Math.Min(array3.Length, array4.Length)))
				{
					nowCoordinate.accessory.parts[array3[item2]] = loadAccessory.parts[array4[item2]];
				}
			}
			Heroine heroine = GVar.HFlag?.lstHeroine?.Find((Heroine h) => chaCtrl == h.chaCtrl);
			if (heroine != null && heroine.charFile.charaFileName.StartsWith("Haruki Misora_"))
			{
				chaCtrl.ChangeClothes(forceChange: true);
				chaCtrl.ChangeAccessory();
				chaCtrl.UpdateShapeBodyValueFromCustomInfo();
				chaCtrl.UpdateShapeFaceValueFromCustomInfo();
				chaCtrl.updateBustSize = true;
				chaCtrl.reSetupDynamicBoneBust = true;
				chaCtrl.UpdateClothesStateAll();
				if (Character.enableCharaLoadGCClear)
				{
					Resources.UnloadUnusedAssets();
					GC.Collect();
				}
			}
			else
			{
				chaCtrl.Reload(noChangeClothes: false, noChangeHead: true, noChangeHair: true, noChangeBody: true);
			}
			foreach (var item in (from index in Enumerable.Range(0, chaCtrl.objAccessory.Length)
				select (index: index, obj: chaCtrl.objAccessory[index]) into tuple3
				where null != tuple3.obj
				select tuple3).SelectMany(((int index, GameObject obj) tuple3) => from rd in tuple3.obj.GetComponentsInChildren<Renderer>()
				select (index: tuple3.index, obj: tuple3.obj, rd: rd)).SelectMany(((int index, GameObject obj, Renderer rd) tuple3) => tuple3.rd.materials.Select((Material ml) => (index: tuple3.index, obj: tuple3.obj, rd: tuple3.rd, ml: ml))))
			{
				(int, Material, Shader) tuple = Array.Find(array, ((int index, Material material, Shader shader) org) => item.index == org.index && item.ml.name == org.material.name && item.ml.shader.name != org.shader.name);
				var (num, material, shader) = tuple;
				if (num != 0 || null != material || null != shader)
				{
					Utl.LogOutput($"Restore({item.index}): {item.ml.shader.name} => {tuple.Item3.name}, {item.rd.name}, {item.ml.name}, {item.obj.name}, {item.rd.GetFullPath()}");
					item.ml.shader = tuple.Item3;
				}
			}
		}

		private static Button CloneButton(Button source, string label, int offset = 10, bool right = false)
		{
			RectTransform component = source.GetComponent<RectTransform>();
			GameObject obj = UIUtl.CopyAndSetParent(source.gameObject, source.transform.parent.gameObject, worldPositionStays: false);
			Button component2 = obj.GetComponent<Button>();
			RectTransform component3 = obj.GetComponent<RectTransform>();
			TextMeshProUGUI componentInChildren = obj.GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);
			component3.position = source.transform.position;
			componentInChildren.overflowMode = TextOverflowModes.Overflow;
			componentInChildren.enableWordWrapping = false;
			componentInChildren.text = label;
			float num = 10f;
			if (component3.rect.width < componentInChildren.preferredWidth + num)
			{
				float num2 = componentInChildren.preferredWidth + num - component3.rect.width;
				component3.sizeDelta += Vector2.right * num2;
				component3.localPosition += Vector3.left * (num2 / 2f);
			}
			component3.localPosition += (right ? Vector3.right : Vector3.left) * (component.rect.width / 2f + component3.rect.width / 2f + (float)offset);
			return component2;
		}

		private static void LoadCoordinate(CustomFileListCtrl listCtrl, ChaControl chaCtrl, params ChaFileDefine.ClothesKind[] kinds)
		{
			CustomFileInfoComponent selectTopItem = listCtrl.GetSelectTopItem();
			if (selectTopItem == null)
			{
				return;
			}
			ChaFileCoordinate chaFileCoordinate = new ChaFileCoordinate();
			chaFileCoordinate.LoadFile(selectTopItem.info.FullPath);
			if (chaCtrl.nowCoordinate.clothes.parts.Length != chaFileCoordinate.clothes.parts.Length)
			{
				return;
			}
			(int, Material, Shader)[] array = (from tuple3 in (from index in Enumerable.Range(0, chaCtrl.objAccessory.Length)
					select (index: index, obj: chaCtrl.objAccessory[index]) into tuple3
					where null != tuple3.obj
					select tuple3).SelectMany(((int index, GameObject obj) tuple3) => from rd in tuple3.obj.GetComponentsInChildren<Renderer>()
					select (index: tuple3.index, rd: rd)).SelectMany(((int index, Renderer rd) tuple3) => tuple3.rd.materials.Select((Material ml) => (index: tuple3.index, ml: ml)))
				select (index: tuple3.index, ml: tuple3.ml, shader: tuple3.ml.shader)).ToArray();
			foreach (int item2 in Enumerable.Range(0, kinds.Length))
			{
				if (chaCtrl.nowCoordinate.clothes.parts.Length > (int)kinds[item2])
				{
					chaCtrl.nowCoordinate.clothes.parts[(int)kinds[item2]] = chaFileCoordinate.clothes.parts[(int)kinds[item2]];
				}
			}
			chaCtrl.Reload(noChangeClothes: false, noChangeHead: true, noChangeHair: true, noChangeBody: true);
			foreach (var item in (from index in Enumerable.Range(0, chaCtrl.objAccessory.Length)
				select (index: index, obj: chaCtrl.objAccessory[index]) into tuple3
				where null != tuple3.obj
				select tuple3).SelectMany(((int index, GameObject obj) tuple3) => from rd in tuple3.obj.GetComponentsInChildren<Renderer>()
				select (index: tuple3.index, obj: tuple3.obj, rd: rd)).SelectMany(((int index, GameObject obj, Renderer rd) tuple3) => tuple3.rd.materials.Select((Material ml) => (index: tuple3.index, obj: tuple3.obj, rd: tuple3.rd, ml: ml))))
			{
				(int, Material, Shader) tuple = Array.Find(array, ((int index, Material material, Shader shader) org) => item.index == org.index && item.ml.name == org.material.name && item.ml.shader.name != org.shader.name);
				var (num, material, shader) = tuple;
				if (num != 0 || null != material || null != shader)
				{
					Utl.LogOutput($"Restore({item.index}): {item.ml.shader.name} => {tuple.Item3.name}, {item.rd.name}, {item.ml.name}, {item.obj.name}, {item.rd.GetFullPath()}");
					item.ml.shader = tuple.Item3;
				}
			}
			if (null == GVar.HFlag)
			{
				chaCtrl.AssignCoordinate((ChaFileDefine.CoordinateType)chaCtrl.chaFile.status.coordinateType);
			}
		}

		private static void LoadCoordinateOnlyClothes(CustomFileListCtrl listCtrl, ChaControl chaCtrl)
		{
			CustomFileInfoComponent selectTopItem = listCtrl.GetSelectTopItem();
			if (selectTopItem == null)
			{
				return;
			}
			(int, Material, Shader)[] array = (from tuple3 in (from index in Enumerable.Range(0, chaCtrl.objAccessory.Length)
					select (index: index, obj: chaCtrl.objAccessory[index]) into tuple3
					where null != tuple3.obj
					select tuple3).SelectMany(((int index, GameObject obj) tuple3) => from rd in tuple3.obj.GetComponentsInChildren<Renderer>()
					select (index: tuple3.index, rd: rd)).SelectMany(((int index, Renderer rd) tuple3) => tuple3.rd.materials.Select((Material ml) => (index: tuple3.index, ml: ml)))
				select (index: tuple3.index, ml: tuple3.ml, shader: tuple3.ml.shader)).ToArray();
			ChaFileCoordinate chaFileCoordinate = new ChaFileCoordinate();
			chaFileCoordinate.LoadFile(selectTopItem.info.FullPath);
			chaCtrl.nowCoordinate.clothes = chaFileCoordinate.clothes;
			chaCtrl.Reload(noChangeClothes: false, noChangeHead: true, noChangeHair: true, noChangeBody: true);
			foreach (var item in (from index in Enumerable.Range(0, chaCtrl.objAccessory.Length)
				select (index: index, obj: chaCtrl.objAccessory[index]) into tuple3
				where null != tuple3.obj
				select tuple3).SelectMany(((int index, GameObject obj) tuple3) => from rd in tuple3.obj.GetComponentsInChildren<Renderer>()
				select (index: tuple3.index, obj: tuple3.obj, rd: rd)).SelectMany(((int index, GameObject obj, Renderer rd) tuple3) => tuple3.rd.materials.Select((Material ml) => (index: tuple3.index, obj: tuple3.obj, rd: tuple3.rd, ml: ml))))
			{
				(int, Material, Shader) tuple = Array.Find(array, ((int index, Material material, Shader shader) org) => item.index == org.index && item.ml.name == org.material.name && item.ml.shader.name != org.shader.name);
				var (num, material, shader) = tuple;
				if (num != 0 || null != material || null != shader)
				{
					Utl.LogOutput($"Restore({item.index}): {item.ml.shader.name} => {tuple.Item3.name}, {item.rd.name}, {item.ml.name}, {item.obj.name}, {item.rd.GetFullPath()}");
					item.ml.shader = tuple.Item3;
				}
			}
		}

		public static void CustomCoordinateFileAdditions(CustomCoordinateFile customCoordinateFile, IObservable<List<CustomFileInfo>> onCreateList)
		{
			CustomFileWindow fileWindow = Traverse.Create(customCoordinateFile).Field("fileWindow").GetValue<CustomFileWindow>();
			if (null == fileWindow)
			{
				return;
			}
			if (CustomFileWindow.FileWindowType.CoordinateLoad == fileWindow.fwType && null != fileWindow.tglCoordeLoadAcs)
			{
				fileWindow.tglCoordeLoadAcs.isOn = false;
			}
			CustomFileListCtrl listCtrl = Traverse.Create(customCoordinateFile).Field("listCtrl").GetValue<CustomFileListCtrl>();
			if (null == listCtrl)
			{
				return;
			}
			List<CustomFileInfo> lstFileInfo = ChaUtl.CustomFileInfoList(listCtrl);
			if (lstFileInfo == null)
			{
				return;
			}
			Utl.LogOutput($"CustomCoordinateFileAdditions({fileWindow.fwType}({(int)fileWindow.fwType})): {lstFileInfo.Count}");
			AddSortToggle(listCtrl);
			Subject<Unit> m_SelectNextCard_Subject = new Subject<Unit>();
			Button prevButton = CloneButton(fileWindow.btnCoordeLoadLoad, "前へ", 10, right: true);
			Button nextButton = CloneButton(prevButton, "次へ", 10, right: true);
			prevButton.OnClickAsObservable().Subscribe(delegate
			{
				SelectNextCard(prev: true);
			});
			nextButton.OnClickAsObservable().Subscribe(delegate
			{
				SelectNextCard();
			});
			m_SelectNextCard_Subject.Throttle(TimeSpan.FromSeconds(0.6000000238418579)).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					if (ConfigManager.Config.privateUse)
					{
						NotificationCenter.ShowMessage("Start Loading...");
						await UniTask.Yield();
					}
					fileWindow.btnCoordeLoadLoad.onClick.Invoke();
				});
			}).AddTo(customCoordinateFile);
			Toggle tglLoadCos = null;
			foreach (Transform item in customCoordinateFile.transform.parent)
			{
				if ("tglLoadCos" == item.name)
				{
					tglLoadCos = item.GetComponent<Toggle>();
					break;
				}
			}
			if (null != tglLoadCos && ConfigManager.Config.privateUse)
			{
				KeyCode[] array = new KeyCode[2]
				{
					KeyCode.N,
					KeyCode.P
				};
				foreach (KeyCode keyCode in array)
				{
					(from _ in (from _ in tglLoadCos.OnKeyDownAsObservable(keyCode)
							select keyCode).Do(delegate(KeyCode key)
						{
							UIUtl.DisableShortcutKeyInCurrentFrame(key);
						})
						where tglLoadCos.isOn
						where !Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.LeftControl)
						select _).Subscribe(delegate
					{
						((KeyCode.N == keyCode) ? nextButton : prevButton).onClick.Invoke();
					});
				}
				KeyCode[] keyCodes = new KeyCode[4]
				{
					KeyCode.Alpha0,
					KeyCode.Alpha1,
					KeyCode.Alpha2,
					KeyCode.Alpha3
				};
				array = keyCodes;
				foreach (KeyCode keyCode2 in array)
				{
					(from _ in (from _ in tglLoadCos.OnKeyDownAsObservable(keyCode2)
							select keyCode2).Do(delegate(KeyCode key)
						{
							UIUtl.DisableShortcutKeyInCurrentFrame(key);
						})
						where tglLoadCos.isOn
						where listCtrl.GetSelectTopItem()
						where null != Singleton<ChaFileStars>.Instance
						select _).Subscribe(delegate
					{
						int rank = Array.FindIndex(keyCodes, (KeyCode k) => keyCode2 == k);
						Singleton<ChaFileStars>.Instance.Rank(listCtrl.GetSelectTopItem().fileInfo.FileName, rank);
					});
				}
			}
			Button button = CloneButton(fileWindow.btnCoordeLoadLoad, "下着のみ", 20);
			button.OnClickAsObservable().Subscribe(delegate
			{
				ChaControl value = Traverse.Create(customCoordinateFile).Property("chaCtrl").GetValue<ChaControl>();
				if (null != value)
				{
					LoadCoordinate(listCtrl, value, ChaUtl.underwareKinds);
				}
			}).AddTo(customCoordinateFile);
			Button button2 = (ConfigManager.Config.privateUse ? CloneButton(button, "Delete") : null);
			button2?.OnClickAsObservable().Select((Unit _) => listCtrl.GetSelectTopItem().info).Where((CustomFileInfo cfInfo) => cfInfo != null)
				.Subscribe(delegate(CustomFileInfo cfInfo)
				{
					MoveCardFile(false, MoveMode.TRASH, listCtrl, delegate
					{
						fileWindow.btnCoordeLoadLoad.onClick.Invoke();
					}, cfInfo);
				})
				.AddTo(button2);
			Button[] buttons = new Button[2] { button, button2 }.Where((Button b) => null != b).ToArray();
			CloneButton(fileWindow.btnOverwrite, "上着なし", 20, right: true).OnClickAsObservable().Subscribe(delegate
			{
				ChaControl value = Traverse.Create(customCoordinateFile).Property("chaCtrl").GetValue<ChaControl>();
				if (null != value)
				{
					EraseClothes(value);
				}
			}).AddTo(customCoordinateFile);
			onCreateList.Subscribe(delegate(List<CustomFileInfo> list)
			{
				Button[] array2 = buttons;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].interactable = false;
				}
				foreach (Toggle toggle in from info in list
					where null != info?.fic?.tgl
					select info.fic.tgl)
				{
					IObservable<bool> source = toggle.OnValueChangedAsObservable().Skip(1);
					source.Where((bool value) => !value && listCtrl.GetSelectIndex().Length == 0).Subscribe(delegate
					{
						toggle.isOn = true;
						fileWindow.btnCoordeLoadLoad.onClick.Invoke();
					});
					(from _ in source
						where _ && 1 == listCtrl.GetSelectIndex().Length
						where Input.GetKey(KeyCode.LeftControl)
						select _).Subscribe(delegate
					{
						fileWindow.btnCoordeLoadLoad.onClick.Invoke();
					});
					source.Subscribe(delegate
					{
						bool interactable = listCtrl.GetSelectIndex().Length != 0;
						foreach (Button item2 in buttons.Where((Button b) => interactable != b.interactable))
						{
							item2.interactable = interactable;
						}
					});
				}
			}).AddTo(customCoordinateFile);
			void SelectNextCard(bool prev = false)
			{
				List<CustomFileInfo> list = lstFileInfo.Where((CustomFileInfo info) => info.fic.gameObject.activeSelf).ToList();
				if (list.Count != 0)
				{
					CustomFileInfoComponent selectTopItem = listCtrl.GetSelectTopItem();
					if (selectTopItem == null)
					{
						listCtrl.SelectItem(prev ? list.Last().index : list.First().index);
					}
					else
					{
						int num2 = list.FindIndex((CustomFileInfo info) => listCtrl.GetSelectIndex().First() == info.index);
						if (-1 < num2)
						{
							num2 += ((!prev) ? 1 : (-1));
							if (list.Count <= num2)
							{
								listCtrl.SelectItem(list.First().index);
							}
							else if (0 > num2)
							{
								listCtrl.SelectItem(list.Last().index);
							}
							else
							{
								listCtrl.SelectItem(list[num2].index);
							}
						}
						else
						{
							listCtrl.SelectItem(prev ? list.Last().index : list.First().index);
						}
					}
					selectTopItem = listCtrl.GetSelectTopItem();
					if (null != selectTopItem)
					{
						ScrollRect componentInChildren = customCoordinateFile.GetComponentInChildren<ScrollRect>();
						if (null != componentInChildren)
						{
							componentInChildren.ScrollToCentering(selectTopItem.gameObject);
						}
						m_SelectNextCard_Subject.OnNext(Unit.Default);
					}
				}
			}
		}

		private static void EraseClothes(ChaControl chaCtrl)
		{
			ChaFileDefine.ClothesKind[] underware = new ChaFileDefine.ClothesKind[5]
			{
				ChaFileDefine.ClothesKind.bra,
				ChaFileDefine.ClothesKind.shorts,
				ChaFileDefine.ClothesKind.gloves,
				ChaFileDefine.ClothesKind.panst,
				ChaFileDefine.ClothesKind.socks
			};
			ChaFileClothes clothes = chaCtrl.chaFile.coordinate[chaCtrl.fileStatus.coordinateType].clothes;
			foreach (int item in from i in Enumerable.Range(0, Enum.GetNames(typeof(ChaFileDefine.ClothesKind)).Length)
				where !underware.Contains((ChaFileDefine.ClothesKind)i)
				select i)
			{
				clothes.parts[item] = new ChaFileClothes.PartsInfo();
				if (item == 0)
				{
					for (int num = 0; num < clothes.subPartsId.Length; num++)
					{
						clothes.subPartsId[num] = 0;
					}
				}
			}
			chaCtrl.ChangeCoordinateType();
			chaCtrl.Reload(noChangeClothes: false, noChangeHead: true, noChangeHair: true, noChangeBody: true);
		}
	}
}
