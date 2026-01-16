using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class EventSound
	{
		public string name;

		public AudioClip[] Clips;

		public float volume;

		public float pitch;

		protected float volumeWeight;

		public float VolumeWeight
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void PlayAudio(AudioSource audio)
		{
		}
	}
}
