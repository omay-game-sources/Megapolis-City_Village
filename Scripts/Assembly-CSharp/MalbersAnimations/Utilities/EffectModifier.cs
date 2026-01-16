using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class EffectModifier : ScriptableObject
	{
		[TextArea]
		public string Description;

		public virtual void AwakeEffect(Effect effect)
		{
		}

		public virtual void StartEffect(Effect effect)
		{
		}

		public virtual void UpdateEffect(Effect effect)
		{
		}

		public virtual void LateUpdateEffect(Effect effect)
		{
		}

		public virtual void StopEffect(Effect effect)
		{
		}
	}
}
