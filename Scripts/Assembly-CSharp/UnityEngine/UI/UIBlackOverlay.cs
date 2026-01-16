namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIBlackOverlay : MonoBehaviour
	{
		private Image m_Image;

		private CanvasGroup m_CanvasGroup;

		private int m_WindowsCount;

		protected void Awake()
		{
		}

		protected void Start()
		{
		}

		protected void OnEnable()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public bool IsActive()
		{
			return false;
		}

		public bool IsVisible()
		{
			return false;
		}

		public void OnTransitionBegin(UIWindow window, UIWindow.VisualState state, bool instant)
		{
		}

		public void SetAlpha(float alpha)
		{
		}
	}
}
