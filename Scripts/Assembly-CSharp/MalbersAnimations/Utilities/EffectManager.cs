using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class EffectManager : MonoBehaviour, IAnimatorListener
	{
		public List<Effect> Effects;

		private void Awake()
		{
		}

		public virtual void PlayEffect(int ID)
		{
		}

		private IEnumerator IPlayEffect(Effect e)
		{
			return null;
		}

		private IEnumerator Life(Effect e)
		{
			return null;
		}

		private void Play(Effect effect)
		{
		}

		public virtual void OnAnimatorBehaviourMessage(string message, object value)
		{
		}

		public virtual void _DisableEffect(string name)
		{
		}

		public virtual void _DisableEffect(int ID)
		{
		}

		public virtual void _EnableEffect(string name)
		{
		}

		public virtual void _EnableEffect(int ID)
		{
		}

		public virtual void _EnableEffectPrefab(int ID)
		{
		}

		public virtual void _DisableEffectPrefab(int ID)
		{
		}
	}
}
