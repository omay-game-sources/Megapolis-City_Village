using System.Collections;
using UnityEngine;

namespace MalbersAnimations
{
	public class StepTrigger : MonoBehaviour
	{
		private StepsManager _StepsManager;

		public float WaitNextStep;

		[HideInInspector]
		public AudioSource StepAudio;

		private bool hastrack;

		private bool waitrack;

		public bool HasTrack
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		private IEnumerator WaitForStep(float seconds)
		{
			return null;
		}
	}
}
