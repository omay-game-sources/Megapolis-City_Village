using System.Collections;
using UnityEngine;

namespace Ricimi
{
	public class Transition : MonoBehaviour
	{
		private static GameObject m_canvas;

		private GameObject m_overlay;

		private void Awake()
		{
		}

		public static void LoadLevel(string level, float duration, Color color)
		{
		}

		private void StartFade(string level, float duration, Color fadeColor)
		{
		}

		private IEnumerator RunFade(string level, float duration, Color fadeColor)
		{
			return null;
		}
	}
}
