using System.Collections.Generic;

namespace UnityEngine.UI
{
	public class UISliderExtended : Slider
	{
		public enum TextEffectType
		{
			None = 0,
			Shadow = 1,
			Outline = 2
		}

		public new enum Transition
		{
			None = 0,
			ColorTint = 1
		}

		public enum TransitionTarget
		{
			Image = 0,
			Text = 1
		}

		[SerializeField]
		private List<string> m_Options;

		[SerializeField]
		private List<GameObject> m_OptionGameObjects;

		[SerializeField]
		private GameObject m_OptionsContGameObject;

		[SerializeField]
		private RectTransform m_OptionsContRect;

		[SerializeField]
		private GridLayoutGroup m_OptionsContGrid;

		private GameObject m_CurrentOptionGameObject;

		[SerializeField]
		private RectOffset m_OptionsPadding;

		[SerializeField]
		private Sprite m_OptionSprite;

		[SerializeField]
		private Font m_OptionTextFont;

		[SerializeField]
		private FontStyle m_OptionTextStyle;

		[SerializeField]
		private int m_OptionTextSize;

		[SerializeField]
		private Color m_OptionTextColor;

		[SerializeField]
		private TextEffectType m_OptionTextEffect;

		[SerializeField]
		private Color m_OptionTextEffectColor;

		[SerializeField]
		private Vector2 m_OptionTextEffectDistance;

		[SerializeField]
		private bool m_OptionTextEffectUseGraphicAlpha;

		[SerializeField]
		private Vector2 m_OptionTextOffset;

		[SerializeField]
		private Transition m_OptionTransition;

		[SerializeField]
		private TransitionTarget m_OptionTransitionTarget;

		[SerializeField]
		private Color m_OptionTransitionColorNormal;

		[SerializeField]
		private Color m_OptionTransitionColorActive;

		[SerializeField]
		private float m_OptionTransitionMultiplier;

		[SerializeField]
		private float m_OptionTransitionDuration;

		public List<string> options
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject selectedOptionGameObject => null;

		public int selectedOptionIndex => 0;

		public RectOffset optionsPadding
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool HasOptions()
		{
			return false;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnRectTransformDimensionsChange()
		{
		}

		public void OnValueChanged(float value)
		{
		}

		private void StartColorTween(Graphic target, Color targetColor, float duration)
		{
		}

		protected void ValidateOptions()
		{
		}

		public void UpdateGridProperties()
		{
		}

		public void UpdateOptionsProperties()
		{
		}

		protected void RebuildOptions()
		{
		}

		private void AddTextEffect(GameObject gObject)
		{
		}

		private void UpdateTextEffect(GameObject gObject)
		{
		}

		public void RebuildTextEffects()
		{
		}

		protected void DestroyOptions()
		{
		}

		protected void CreateOptionsContainer()
		{
		}
	}
}
