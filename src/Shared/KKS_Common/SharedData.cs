using System;
using System.Linq;
using System.Threading;
using ChaCustom;
using Cysharp.Threading.Tasks;
using Localize.Translate;
using Manager;
using UniRx;
using UnityEngine.SceneManagement;

namespace KKS_Common
{
	internal class SharedData : Singleton<SharedData>
	{
		private GirlInfo[] girlInfos;

		private ChaFileControl defChaInfo;

		private UTSManager maleUTSManager;

		public GirlInfo[] GirlInfos => girlInfos;

		public ChaFileControl DefChaInfo => defChaInfo;

		public UTSManager MaleUTSManager
		{
			get
			{
				if (girlInfos == null)
				{
					return null;
				}
				if (maleUTSManager == null && null != GVar.HFlag?.player?.chaCtrl)
				{
					maleUTSManager = new UTSManager(GVar.HFlag?.player?.chaCtrl);
				}
				return maleUTSManager;
			}
		}

		private void Start()
		{
			girlInfos = null;
			defChaInfo = null;
			maleUTSManager = null;
			IObservable<(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)> source = ObservableSceneEvent.SceneLoadedAsObservable();
			source.Where(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "CustomScene" == x.scene.name).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					await UIUtl.WaitForSceneLoaded<CustomScene>(null, "Start", "C:\\Rin\\KK_MOD_DEV\\KKS_FreeHAutoPlay\\KKS_Common\\SharedData.cs");
					LoadGirlInfos();
					LoadDefChaInfo();
				});
			}).AddTo(this);
			source.Where(((UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) x) => "HProc" != x.scene.name && "HProc" == Manager.Scene.NowSceneNames[0]).Subscribe(delegate
			{
				UniTask.Void(async delegate
				{
					CancellationToken token = this.GetCancellationTokenOnDestroy();
					await UIUtl.WaitForSceneLoaded<HSceneProc>(null, "Start", "C:\\Rin\\KK_MOD_DEV\\KKS_FreeHAutoPlay\\KKS_Common\\SharedData.cs");
					await UniTask.WaitUntil(() => null != GVar.HFlag, PlayerLoopTiming.Update, token);
					LoadGirlInfos();
					LoadDefChaInfo();
				});
			}).AddTo(this);
			string[] names = new string[2] { "HProc", "CustomScene" };
			(from _ in ObservableSceneEvent.SceneUnloadedAsObservable()
				where names.Contains(_.name)
				where girlInfos != null && girlInfos.Length != 0
				select _).Subscribe(delegate
			{
				Array.ForEach(girlInfos, delegate(GirlInfo gi)
				{
					gi.DestroyFollows();
				});
				girlInfos = null;
				defChaInfo = null;
				maleUTSManager = null;
			}).AddTo(this);
		}

		private void LoadGirlInfos()
		{
			girlInfos = new GirlInfo[0];
			if ("HProc" == Manager.Scene.NowSceneNames[0])
			{
				foreach (int item in Enumerable.Range(0, GVar.HFlag.lstHeroine.Count))
				{
					girlInfos = girlInfos.Concat(new GirlInfo[1]
					{
						new GirlInfo(GVar.HFlag.lstHeroine[item], item)
					}).ToArray();
				}
			}
			else
			{
				girlInfos = girlInfos.Concat(new GirlInfo[1]
				{
					new GirlInfo(Singleton<CustomBase>.Instance.chaCtrl)
				}).ToArray();
			}
			Array.ForEach(girlInfos, delegate(GirlInfo girlInfo)
			{
				if (null != GVar.HFlag?.player?.chaCtrl)
				{
					girlInfo.playerInfo = new PlayerInfo(GVar.HFlag.player.chaCtrl);
				}
				girlInfo.AddFollows();
			});
			Utl.LogOutput("Load: " + string.Join(", ", girlInfos.Select((GirlInfo gi) => gi.charaFileName)));
		}

		private void LoadDefChaInfo()
		{
			defChaInfo = new ChaFileControl();
			string path = "custom/presets_f_00.unity3d";
			Localize.Translate.Manager.DefaultData.GetBundlePath(ref path);
			string assetName = "ill_Default_Female";
			defChaInfo.LoadFromAssetBundle(path, assetName);
		}

		public GirlInfo GirlInfo(ChaControl chaCtrl)
		{
			if (girlInfos == null)
			{
				return null;
			}
			return Array.Find(girlInfos, (GirlInfo girlInfo) => girlInfo.chaCtrl == chaCtrl);
		}
	}
}
