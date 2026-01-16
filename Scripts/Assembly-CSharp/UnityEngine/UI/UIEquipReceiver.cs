using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIEquipReceiver : UIBehaviour, IEventSystemHandler, IDropHandler, IPointerEnterHandler, IPointerExitHandler
	{
		public enum HintState
		{
			Shown = 0,
			Hidden = 1
		}

		[SerializeField]
		private Transform m_SlotsContainer;

		[SerializeField]
		private Text m_HintText;

		[SerializeField]
		private bool m_Fading;

		[SerializeField]
		private float m_FadeDuration;

		[SerializeField]
		private HintState m_HintState;

		protected override void Start()
		{
		}

		public UIEquipSlot GetSlotByType(UIEquipmentType type)
		{
			return null;
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		private void HideHint()
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnDrop(PointerEventData eventData)
		{
		}

		private UISlotBase ExtractSlot(PointerEventData eventData)
		{
			return null;
		}
	}
}
