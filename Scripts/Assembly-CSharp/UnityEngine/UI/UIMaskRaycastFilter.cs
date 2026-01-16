namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIMaskRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
	{
		private Image m_Image;

		private Sprite m_Sprite;

		[SerializeField]
		private float m_AlphaTreshold;

		protected void Awake()
		{
		}

		public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			return false;
		}
	}
}
