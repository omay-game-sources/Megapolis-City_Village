using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UI
{
	public class UISlotCooldown : MonoBehaviour
	{
		public class CooldownInfo
		{
			public float duration;

			public float startTime;

			public float endTime;

			public CooldownInfo(float duration, float startTime, float endTime)
			{
			}
		}

		private static Dictionary<int, CooldownInfo> spellCooldowns;

		[SerializeField]
		private UISlotBase m_TargetSlot;

		[SerializeField]
		private Image m_TargetGraphic;

		[SerializeField]
		private Text m_TargetText;

		[SerializeField]
		private Image m_FinishGraphic;

		[SerializeField]
		private float m_FinishOffsetY;

		[SerializeField]
		private float m_FinishFadingPct;

		private bool m_IsOnCooldown;

		private int m_CurrentSpellId;

		public bool IsOnCooldown => false;

		protected void Start()
		{
		}

		protected void OnDisable()
		{
		}

		public void OnAssignSpell(UISpellSlot spellSlot)
		{
		}

		public void OnUnassignSpell(UISpellSlot spellSlot)
		{
		}

		public void StartCooldown(int spellId, float duration)
		{
		}

		public void ResumeCooldown(int spellId)
		{
		}

		public void InterruptCooldown()
		{
		}

		private IEnumerator _StartCooldown(CooldownInfo cooldownInfo)
		{
			return null;
		}

		private void OnCooldownCompleted()
		{
		}

		private void OnCooldownFinished()
		{
		}

		protected void UpdateFinishPosition(float RemainingTimePct)
		{
		}
	}
}
