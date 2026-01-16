using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UIItemSlot : UISlotBase
	{
		[Serializable]
		public class OnAssignEvent : UnityEvent<UIItemSlot>
		{
		}

		[Serializable]
		public class OnUnassignEvent : UnityEvent<UIItemSlot>
		{
		}

		[SerializeField]
		private UIItemSlot_Group m_SlotGroup;

		[SerializeField]
		private int m_ID;

		private UIItemInfo m_ItemInfo;

		public OnAssignEvent onAssign;

		public OnUnassignEvent onUnassign;

		public UIItemSlot_Group slotGroup
		{
			get
			{
				return default(UIItemSlot_Group);
			}
			set
			{
			}
		}

		public int ID
		{
			get
			{
				return 0;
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

		public static void PrepareTooltip(UIItemInfo itemInfo)
		{
		}

		public override void OnTooltip(bool show)
		{
		}

		public static List<UIItemSlot> GetSlots()
		{
			return null;
		}

		public static List<UIItemSlot> GetSlotsWithID(int ID)
		{
			return null;
		}

		public static List<UIItemSlot> GetSlotsInGroup(UIItemSlot_Group group)
		{
			return null;
		}

		public static UIItemSlot GetSlot(int ID, UIItemSlot_Group group)
		{
			return null;
		}
	}
}
