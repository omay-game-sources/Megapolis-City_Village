using System.Collections;
using UnityEngine;

namespace Ricimi
{
	public class BackgroundMusic : MonoBehaviour
	{
		private enum Fade
		{
			In = 0,
			Out = 1
		}

		public static BackgroundMusic Instance;

		private AudioSource m_audioSource;

		private void Awake()
		{
		}

		public void FadeIn()
		{
		}

		public void FadeOut()
		{
		}

		private IEnumerator FadeAudio(float time, Fade fadeType)
		{
			return null;
		}
	}
}
