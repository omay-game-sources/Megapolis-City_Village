using System;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	public class Test_UIUnitFrame_Bar : MonoBehaviour
	{
		public UIUnitFrame_Bar bar;

		public float duration;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		protected Test_UIUnitFrame_Bar()
		{
		}

		protected void OnEnable()
		{
		}

		protected void SetFillAmount(float amount)
		{
		}

		public void StartDemoTween()
		{
		}

		protected void OnTweenFinished()
		{
		}
	}
}
