using System;
using Cinemachine;
using KKS_Common;
using Manager;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class TestCamera : MonoBehaviour
	{
		private GirlInfo girlInfo;

		private Camera camera;

		private CinemachineBrain brain;

		private CinemachineVirtualCamera virtualCamera;

		private CinemachineOrbitalTransposer transposer;

		private CinemachineTargetGroup targetGroup;

		private CinemachineGroupComposer composer;

		private LineStrip lineStrip;

		public CinemachineOrbitalTransposer Transposer => transposer;

		public GirlInfo GirlInfo => girlInfo;

		public CinemachineVirtualCamera VirtualCamera => virtualCamera;

		public void Start()
		{
			if (!ConfigManager.Config.privateUse || !MaleShader.CanToggleMaleShader)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			girlInfo = new GirlInfo(GameObject.Find(("HProc" == Scene.NowSceneNames[0]) ? "/HScene/chaF_001" : "/chaF_001"));
			girlInfo.playerInfo = new PlayerInfo(GVar.HFlag?.player.chaCtrl);
			camera = CamUtl.NewCamera("TestCamera", new Rect(0f, 0f, 0.5f, 1f), base.transform);
			camera.cullingMask = Utl.CullingMaskShow(camera.cullingMask, Def.Layer.VCAM3);
			brain = camera.gameObject.AddComponent<CinemachineBrain>();
			_ = brain.m_DefaultBlend;
			virtualCamera = Utl.NewGameObject("vCam", base.transform, worldPositionStays: false).AddComponent<CinemachineVirtualCamera>();
			virtualCamera.gameObject.layer = 28;
			virtualCamera.Follow = girlInfo.playerInfo.eyeBridge;
			transposer = virtualCamera.AddCinemachineComponent<CinemachineOrbitalTransposer>();
			transposer.m_Heading.m_Definition = CinemachineOrbitalTransposer.Heading.HeadingDefinition.TargetForward;
			transposer.m_BindingMode = CinemachineTransposer.BindingMode.LockToTarget;
			transposer.m_XAxis.m_InputAxisName = string.Empty;
			transposer.m_FollowOffset = Vector3.zero;
			transposer.m_YawDamping = 1f;
			transposer.m_RollDamping = transposer.m_YawDamping;
			transposer.m_PitchDamping = transposer.m_YawDamping;
			targetGroup = Utl.NewGameObject(virtualCamera.name + "_targets", base.transform, worldPositionStays: false).AddComponent<CinemachineTargetGroup>();
			targetGroup.m_PositionMode = CinemachineTargetGroup.PositionMode.GroupCenter;
			virtualCamera.LookAt = targetGroup.transform;
			targetGroup.m_Targets = new CinemachineTargetGroup.Target[0];
			Array.ForEach(girlInfo.DisplayRangeTransformList(GirlInfo.DisplayRange.UPPER1), delegate(Transform t)
			{
				targetGroup.AddMember(t, 1f, 0.04f);
			});
			composer = virtualCamera.AddCinemachineComponent<CinemachineGroupComposer>();
			composer.m_GroupFramingSize = 0.9f;
			composer.m_AdjustmentMode = CinemachineGroupComposer.AdjustmentMode.ZoomOnly;
			if (Def.Debug)
			{
				Vector2[] points = LineStrip.Rect2LinePoints(camera.pixelRect, new Vector2(-Screen.width, -Screen.height) / 2f);
				lineStrip = Utl.NewGameObject("LineStrip", GVar.RootCanvas.transform, worldPositionStays: false).AddComponent<LineStrip>().Initialize(points, 1.5f);
			}
		}

		private void OnDestroy()
		{
			if (null != lineStrip)
			{
				UnityEngine.Object.Destroy(lineStrip.gameObject);
			}
		}
	}
}
