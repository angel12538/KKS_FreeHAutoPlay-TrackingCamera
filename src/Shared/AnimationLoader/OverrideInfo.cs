using System;
using System.Xml.Serialization;
using UnityEngine;

namespace AnimationLoader
{
	[Serializable]
	[XmlRoot("KoikatsuSunshine")]
	public class OverrideInfo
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
		public HFlag.EMode Mode = HFlag.EMode.none;

		[XmlElement]
		public KindHoushi kindHoushi = KindHoushi.none;

		[XmlArray]
		[XmlArrayItem("category", Type = typeof(PositionCategory))]
		public PositionCategory[] categories = new PositionCategory[0];

		[XmlElement]
		public int DonorPoseId = -1;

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
