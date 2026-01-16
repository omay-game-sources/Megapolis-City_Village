namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class LayoutElementExtended : LayoutElement, ILayoutElementExtended
	{
		[SerializeField]
		private RectOffset m_Margin;

		public virtual RectOffset margin
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public override void CalculateLayoutInputHorizontal()
		{
		}

		public override void CalculateLayoutInputVertical()
		{
		}
	}
}
