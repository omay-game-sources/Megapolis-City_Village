using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UISpellSlot : UISlotBase
	{
		[Serializable]
		public class OnAssignEvent : UnityEvent<UISpellSlot>
		{
		}

		[Serializable]
		public class OnUnassignEvent : UnityEvent<UISpellSlot>
		{
		}

		[Serializable]
		public class OnClickEvent : UnityEvent<UISpellSlot>
		{
		}

		[SerializeField]
		private UISpellSlot_Group m_SlotGroup;

		[SerializeField]
		private int m_ID;

		public OnAssignEvent onAssign;

		public OnUnassignEvent onUnassign;

		public OnClickEvent onClick;

		private UISpellInfo m_SpellInfo;

		private UISlotCooldown m_Cooldown;

		public UISpellSlot_Group slotGroup
		{
			get
			{
				return default(UISpellSlot_Group);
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

		public UISpellInfo GetSpellInfo()
		{
			return null;
		}

		public override bool IsAssigned()
		{
			return false;
		}

		public bool Assign(UISpellInfo spellInfo)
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

		public override void OnPointerClick(PointerEventData eventData)
		{
		}

		public override void OnTooltip(bool show)
		{
		}

		public void AssignCooldownComponent(UISlotCooldown cooldown)
		{
		}

		public static void PrepareTooltip(UISpellInfo spellInfo)
		{
		}

		public static List<UISpellSlot> GetSlots()
		{
			return null;
		}

		public static List<UISpellSlot> GetSlotsWithID(int ID)
		{
			return null;
		}

		public static List<UISpellSlot> GetSlotsInGroup(UISpellSlot_Group group)
		{
			return null;
		}

		public static UISpellSlot GetSlot(int ID, UISpellSlot_Group group)
		{
			return null;
		}
	}
}
