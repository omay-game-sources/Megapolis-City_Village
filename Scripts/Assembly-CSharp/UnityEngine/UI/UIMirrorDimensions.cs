namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIMirrorDimensions : MonoBehaviour
	{
		[SerializeField]
		private RectTransform m_Target;

		protected void OnRectTransformDimensionsChange()
		{
		}
	}
}
