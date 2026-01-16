using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UIEquipSlot : UISlotBase
	{
		[Serializable]
		public class OnAssignEvent : UnityEvent<UIEquipSlot>
		{
		}

		[Serializable]
		public class OnUnassignEvent : UnityEvent<UIEquipSlot>
		{
		}

		[SerializeField]
		private UIEquipmentType m_EquipType;

		private UIItemInfo m_ItemInfo;

		public OnAssignEvent onAssign;

		public OnUnassignEvent onUnassign;

		public UIEquipmentType equipType
		{
			get
			{
				return default(UIEquipmentType);
			}
			set
			{
			}
		}

		public UIItemInfo GetItemInfo()
		{
			return null;
		}

		public override bool IsAssigned()
		{
			return false;
		}

		public bool Assign(UIItemInfo itemInfo)
		{
			return false;
		}

		public override bool Assign(Object source)
		{
			return false;
		}

		public virtual bool CheckEquipType(UIItemInfo info)
		{
			return false;
		}

		public override void Unassign()
		{
		}

		public override bool CanSwapWith(Object target)
		{
			return false;
		}

		public override bool PerformSlotSwap(Object sourceObject)
		{
			return false;
		}

		public override void OnTooltip(bool show)
		{
		}

		public static string EquipTypeToString(UIEquipmentType type)
		{
			return null;
		}

		public static List<UIEquipSlot> GetSlots()
		{
			return null;
		}

		public static UIEquipSlot GetSlotWithType(UIEquipmentType type)
		{
			return null;
		}

		public static List<UIEquipSlot> GetSlotsWithType(UIEquipmentType type)
		{
			return null;
		}
	}
}
