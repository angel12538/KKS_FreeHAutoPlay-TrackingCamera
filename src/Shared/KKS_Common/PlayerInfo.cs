using System.Linq;
using UnityEngine;

namespace KKS_Common
{
	public class PlayerInfo
	{
		private Transform[] transformArray = new Transform[0];

		public Transform root { get; private set; }

		public Transform eyeBridge { get; private set; }

		public Transform dankon { get; private set; }

		public ChaControl chaCtrl { get; private set; }

		public PlayerInfo(ChaControl chaCtrl, int layer = 0)
		{
			this.chaCtrl = chaCtrl;
			root = chaCtrl.objRoot.transform;
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				string name = transform.name;
				if (!(name == "cf_J_Eye_tz"))
				{
					if (!(name == "cf_d_kokan"))
					{
						continue;
					}
					dankon = transform;
				}
				else
				{
					eyeBridge = transform;
				}
				transformArray = (from t in transformArray.Concat(new Transform[1] { transform })
					where null != t
					select t).ToArray();
			}
			transformArray = (from t in transformArray.Concat(new Transform[2]
				{
					chaCtrl.objHead?.transform,
					chaCtrl.objHeadBone?.transform
				})
				where null != t
				select t).ToArray();
		}

		public void AddTransformArray(Transform transform)
		{
			transformArray = (from t in transformArray.Concat(new Transform[1] { transform })
				where null != t
				select t).ToArray();
		}

		public bool Contains(Transform transfomrm)
		{
			return transformArray.Contains(transfomrm);
		}
	}
}
