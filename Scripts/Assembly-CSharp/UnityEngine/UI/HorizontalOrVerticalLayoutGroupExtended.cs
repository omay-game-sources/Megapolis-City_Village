namespace UnityEngine.UI
{
	public abstract class HorizontalOrVerticalLayoutGroupExtended : HorizontalOrVerticalLayoutGroup
	{
		[SerializeField]
		private bool m_SubtractMarginHorizontal;

		[SerializeField]
		private bool m_SubtractMarginVertical;

		protected void CalcAlongAxisExtended(int axis, bool isVertical)
		{
		}

		protected void SetChildrenAlongAxisExtended(int axis, bool isVertical)
		{
		}
	}
}
