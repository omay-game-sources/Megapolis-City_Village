using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIToggle_OnOff : MonoBehaviour, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		[SerializeField]
		private Image m_Target;

		[SerializeField]
		private Sprite m_ActiveSprite;

		[SerializeField]
		private Image m_InactivePress;

		[SerializeField]
		private Image m_ActivePress;

		[SerializeField]
		private bool m_InstaOut;

		public Toggle toggle => null;

		protected void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		public void OnValueChanged(bool state)
		{
		}

		private void DoTransition(bool pressed, bool instant)
		{
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}
	}
}
