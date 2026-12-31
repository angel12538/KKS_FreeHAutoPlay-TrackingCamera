using System.Linq;
using ChaCustom;
using Manager;
using UnityEngine;

namespace KKS_TrackingCamera
{
	public class CustomAcsSelectKind : MonoBehaviour
	{
		public ChaControl chaCtrl;

		public ChaListDefine.CategoryNo cate = ChaListDefine.CategoryNo.mt_nip;

		[SerializeField]
		public CustomSelectWindow selWin;

		[SerializeField]
		public CustomSelectListCtrl listCtrl;

		public int slotNo;

		private ChaFileAccessory accessory => chaCtrl.nowCoordinate.accessory;

		public CustomAcsSelectKind Initialize(ChaControl chaCtrl)
		{
			this.chaCtrl = chaCtrl;
			return this;
		}

		private void Start()
		{
			base.enabled = false;
		}

		public void Initialize()
		{
			listCtrl = base.gameObject.AddComponent<CustomSelectListCtrl>();
			Character.chaListCtrl.GetCategoryInfo(cate).Values.ToList().ForEach(delegate(ListInfoBase info)
			{
				listCtrl.AddList(info.Category, info.Id, info.Name, info.GetInfo(ChaListDefine.KeyType.ThumbAB), info.GetInfo(ChaListDefine.KeyType.ThumbTex));
			});
			listCtrl.Create(OnSelect);
			base.enabled = true;
		}

		public void UpdateCustomUI(int param = 0)
		{
			listCtrl.SelectItem(accessory.parts[slotNo].id);
		}

		public void OnSelect(int index)
		{
		}
	}
}
