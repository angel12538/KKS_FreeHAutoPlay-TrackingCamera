using System;
using System.Xml.Serialization;
using UnityEngine;

namespace AnimationLoader
{
	[Serializable]
	[XmlRoot("Animation")]
	public class SwapAnimationInfo
	{
		[XmlIgnore]
		public string Guid;

		[XmlElement]
		public int StudioId = -1;

		[XmlElement]
		public string PathFemale;

		[XmlElement]
		public string ControllerFemale;

		[XmlElement]
		public string PathMale;

		[XmlElement]
		public string ControllerMale;

		[XmlElement]
		public string AnimationName;

		[XmlElement]
		public HFlag.EMode Mode;

		[XmlElement]
		public KindHoushi kindHoushi;

		[XmlArray]
		[XmlArrayItem("category", Type = typeof(PositionCategory))]
		public PositionCategory[] categories = new PositionCategory[0];

		[XmlElement]
		public int DonorPoseId;

		[XmlElement]
		public int NeckDonorId = -1;

		[XmlElement]
		public string FileMotionNeck;

		[XmlElement]
		public bool? IsFemaleInitiative;

		[XmlElement]
		public string FileSiruPaste;

		[XmlElement]
		public int MotionIKDonor = -1;

		[XmlElement]
		public Vector3 PositionHeroine = Vector3.zero;

		[XmlElement]
		public Vector3 PositionPlayer = Vector3.zero;
	}
}
