using System.Collections;
using UnityEngine;

namespace Ricimi
{
	public class Popup : MonoBehaviour
	{
		public Color backgroundColor;

		private GameObject m_background;

		public bool dontDestroyPopup;

		public Material blur;

		public bool instantClose;

		public bool withBackground;

		public AudioSource audio;

		private void OnEnable()
		{
		}

		public void Open()
		{
		}

		public void Close()
		{
		}

		private IEnumerator RunPopupDestroy()
		{
			return null;
		}

		private void AddBackground()
		{
		}

		private void RemoveBackground()
		{
		}
	}
}
