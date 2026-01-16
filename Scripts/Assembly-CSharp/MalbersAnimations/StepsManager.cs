using UnityEngine;

namespace MalbersAnimations
{
	public class StepsManager : MonoBehaviour
	{
		public ParticleSystem Tracks;

		public ParticleSystem Dust;

		public float StepsVolume;

		public int DustParticles;

		public Vector3 Scale;

		public AudioClip[] clips;

		public float trackOffset;

		protected bool active;

		public void EnterStep(StepTrigger foot)
		{
		}

		public virtual void EnableSteps(bool value)
		{
		}
	}
}
