using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class SoundByMaterial : MonoBehaviour
	{
		public AudioClip DefaultSound;

		public List<MaterialSound> materialSounds;

		private AudioSource audioSource;

		protected AudioSource Audio_Source
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public virtual void PlayMaterialSound(RaycastHit hitSurface)
		{
		}

		public virtual void PlayMaterialSound(GameObject hitSurface)
		{
		}

		public virtual void PlayMaterialSound(Collider hitSurface)
		{
		}

		public virtual void PlayMaterialSound(PhysicMaterial hitSurface)
		{
		}
	}
}
