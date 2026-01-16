using UnityEngine;

namespace Ricimi
{
	public class PopupOpener : MonoBehaviour
	{
		public GameObject popupPrefab;

		public GameObject popup;

		protected void Awake()
		{
		}

		public virtual void OpenPopup()
		{
		}

		public virtual void ClosePopup()
		{
		}
	}
}
