using UnityEngine.Events;

namespace UnityEngine.UI
{
	public class UIUnitFrame_Bar : MonoBehaviour
	{
		[SerializeField]
		private RectTransform m_TargetTransform;

		[SerializeField]
		private int m_MaxValue;

		[SerializeField]
		private int m_CurValue;

		[SerializeField]
		private float m_MinWidth;

		[SerializeField]
		private float m_MaxWidth;

		[SerializeField]
		private Text m_CurValueText;

		[SerializeField]
		private Text m_MaxValueText;

		[SerializeField]
		private bool m_TextInPct;

		[SerializeField]
		private UnityEvent m_OnChange;

		public int maxValue
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public void SetMaxValue(int value)
		{
		}

		public void SetValue(int value)
		{
		}

		public void UpdateText()
		{
		}

		public void UpdateBarFill()
		{
		}
	}
}
