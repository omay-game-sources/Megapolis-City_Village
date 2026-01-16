using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	public class UITalentSlot : UISlotBase
	{
		[SerializeField]
		private bool m_IsSpecialTalentSlot;

		[SerializeField]
		private Transform m_SpecialBackground;

		[SerializeField]
		private Text m_PointsText;

		[SerializeField]
		private Color m_pointsMinColor;

		[SerializeField]
		private Color m_pointsMaxColor;

		[SerializeField]
		private Color m_pointsActiveColor;

		private UITalentInfo m_TalentInfo;

		private UISpellInfo m_SpellInfo;

		private int m_CurrentPoints;

		public bool IsSpecial
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void Start()
		{
		}

		public UISpellInfo GetSpellInfo()
		{
			return null;
		}

		public UITalentInfo GetTalentInfo()
		{
			return null;
		}

		public override bool IsAssigned()
		{
			return false;
		}

		public void UpdateSpecialBackground()
		{
		}

		public bool Assign(UITalentInfo talentInfo, UISpellInfo spellInfo)
		{
			return false;
		}

		public void UpdatePointsLabel()
		{
		}

		public override void Unassign()
		{
		}

		public override void OnPointerClick(PointerEventData eventData)
		{
		}

		public virtual void OnRightPointerClick(PointerEventData eventData)
		{
		}

		public void AddPoints(int points)
		{
		}

		public override void OnTooltip(bool show)
		{
		}
	}
}
