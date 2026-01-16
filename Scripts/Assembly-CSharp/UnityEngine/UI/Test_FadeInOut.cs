using System;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	public class Test_FadeInOut : MonoBehaviour
	{
		[SerializeField]
		private float m_Duration;

		[SerializeField]
		private TweenEasing m_Easing;

		private CanvasGroup m_Group;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		protected Test_FadeInOut()
		{
		}

		protected void OnEnable()
		{
		}

		private void StartAlphaTween(float targetAlpha, float duration, bool ignoreTimeScale)
		{
		}

		private void SetAlpha(float alpha)
		{
		}

		protected virtual void OnTweenFinished()
		{
		}
	}
}
