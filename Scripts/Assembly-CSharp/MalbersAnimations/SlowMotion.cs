using System.Collections;
using UnityEngine;

namespace MalbersAnimations
{
	public class SlowMotion : MonoBehaviour
	{
		[Space]
		public InputRow ISlowMotion;

		[Space]
		[SerializeField]
		private float slowMoTimeScale;

		[SerializeField]
		private float slowMoSpeed;

		private void Update()
		{
		}

		private IEnumerator SlowTime()
		{
			return null;
		}

		private IEnumerator RestartTime()
		{
			return null;
		}
	}
}
