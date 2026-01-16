using System;
using UnityEngine.Events;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	public class UILoadingBar : MonoBehaviour
	{
		[Serializable]
		public class OnChangeEvent : UnityEvent<float>
		{
		}

		public enum Type
		{
			Normal = 0,
			Masked = 1
		}

		[SerializeField]
		private float m_FillAmount;

		[SerializeField]
		private Type m_Type;

		[SerializeField]
		private Image m_TargetImage;

		[SerializeField]
		private RectTransform m_TargetTransform;

		[SerializeField]
		private float m_TransformWidth;

		[SerializeField]
		private Text m_TextComponent;

		[SerializeField]
		private bool m_IsDemo;

		[SerializeField]
		private float m_Duration;

		[SerializeField]
		private string m_LoadScene;

		[SerializeField]
		private OnChangeEvent m_OnChange;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		protected UILoadingBar()
		{
		}

		protected void OnEnable()
		{
		}

		protected void SetFillAmount(float amount)
		{
		}

		protected void FillAmountChanged()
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
