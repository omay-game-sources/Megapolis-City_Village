using System;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	public class Test_UIProgressBar : MonoBehaviour
	{
		public enum TextVariant
		{
			Percent = 0,
			Value = 1,
			ValueMax = 2
		}

		public UIProgressBar bar;

		public float Duration;

		public TweenEasing Easing;

		public Text m_Text;

		public TextVariant m_TextVariant;

		public int m_TextValue;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		protected Test_UIProgressBar()
		{
		}

		protected void OnEnable()
		{
		}

		protected void SetFillAmount(float amount)
		{
		}

		protected void OnTweenFinished()
		{
		}

		protected void StartTween(float targetFloat, float duration)
		{
		}
	}
}
