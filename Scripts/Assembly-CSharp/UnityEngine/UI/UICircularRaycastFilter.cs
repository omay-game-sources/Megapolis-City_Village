namespace UnityEngine.UI
{
	public class UICircularRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
	{
		[SerializeField]
		private bool m_RadiusInPercents;

		[SerializeField]
		private float m_Radius;

		[SerializeField]
		private Vector2 m_Offset;

		public bool radiusInPercents
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float radius
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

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

		public Vector2 center => default(Vector2);

		private float rectMaxRadius => 0f;

		public float operationalRadius => 0f;

		public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return false;
		}
	}
}
