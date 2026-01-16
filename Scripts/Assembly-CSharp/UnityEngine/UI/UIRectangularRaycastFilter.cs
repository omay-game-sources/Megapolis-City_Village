namespace UnityEngine.UI
{
	public class UIRectangularRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
	{
		[SerializeField]
		private Vector2 m_Offset;

		[SerializeField]
		private RectOffset m_Borders;

		[SerializeField]
		private float m_ScaleX;

		[SerializeField]
		private float m_ScaleY;

		public Vector2 offset
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public RectOffset borders
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public float scaleX
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float scaleY
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Rect scaledRect => default(Rect);

		public Vector3[] scaledWorldCorners => null;

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return false;
		}
	}
}
