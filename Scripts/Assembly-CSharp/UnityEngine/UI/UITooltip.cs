using System;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class UITooltip : MonoBehaviour
	{
		public enum Transition
		{
			None = 0,
			Fade = 1
		}

		public enum VisualState
		{
			Shown = 0,
			Hidden = 1
		}

		public enum Corner
		{
			BottomLeft = 0,
			TopLeft = 1,
			TopRight = 2,
			BottomRight = 3
		}

		public enum TextEffectType
		{
			None = 0,
			Shadow = 1,
			Outline = 2
		}

		private static UITooltip mInstance;

		public const ContentSizeFitter.FitMode DefaultHorizontalFitMode = ContentSizeFitter.FitMode.Unconstrained;

		[SerializeField]
		private float m_DefaultWidth;

		[SerializeField]
		private bool m_followMouse;

		[SerializeField]
		private Vector2 m_Offset;

		[SerializeField]
		private Vector2 m_AnchoredOffset;

		[SerializeField]
		private Graphic m_AnchorGraphic;

		[SerializeField]
		private Vector2 m_AnchorGraphicOffset;

		[SerializeField]
		private Transition m_Transition;

		[SerializeField]
		private TweenEasing m_TransitionEasing;

		[SerializeField]
		private float m_TransitionDuration;

		[SerializeField]
		private Font m_TitleFont;

		[SerializeField]
		private FontStyle m_TitleFontStyle;

		[SerializeField]
		private int m_TitleFontSize;

		[SerializeField]
		private float m_TitleFontLineSpacing;

		[SerializeField]
		private Color m_TitleFontColor;

		[SerializeField]
		private TextEffectType m_TitleTextEffect;

		[SerializeField]
		private Color m_TitleTextEffectColor;

		[SerializeField]
		private Vector2 m_TitleTextEffectDistance;

		[SerializeField]
		private bool m_TitleTextEffectUseGraphicAlpha;

		[SerializeField]
		private Font m_DescriptionFont;

		[SerializeField]
		private FontStyle m_DescriptionFontStyle;

		[SerializeField]
		private int m_DescriptionFontSize;

		[SerializeField]
		private float m_DescriptionFontLineSpacing;

		[SerializeField]
		private Color m_DescriptionFontColor;

		[SerializeField]
		private TextEffectType m_DescriptionTextEffect;

		[SerializeField]
		private Color m_DescriptionTextEffectColor;

		[SerializeField]
		private Vector2 m_DescriptionTextEffectDistance;

		[SerializeField]
		private bool m_DescriptionTextEffectUseGraphicAlpha;

		[SerializeField]
		private Font m_AttributeFont;

		[SerializeField]
		private FontStyle m_AttributeFontStyle;

		[SerializeField]
		private int m_AttributeFontSize;

		[SerializeField]
		private float m_AttributeFontLineSpacing;

		[SerializeField]
		private Color m_AttributeFontColor;

		[SerializeField]
		private TextEffectType m_AttributeTextEffect;

		[SerializeField]
		private Color m_AttributeTextEffectColor;

		[SerializeField]
		private Vector2 m_AttributeTextEffectDistance;

		[SerializeField]
		private bool m_AttributeTextEffectUseGraphicAlpha;

		private RectTransform m_Rect;

		private CanvasGroup m_CanvasGroup;

		private ContentSizeFitter m_SizeFitter;

		private Canvas m_Canvas;

		private VisualState m_VisualState;

		private RectTransform m_AnchorToTarget;

		private UITooltipLines m_LinesTemplate;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		public float defaultWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool followMouse
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public Vector2 offset
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public Vector2 anchoredOffset
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public float alpha => 0f;

		public VisualState visualState => default(VisualState);

		public Camera uiCamera => null;

		public Transition transition
		{
			get
			{
				return default(Transition);
			}
			set
			{
			}
		}

		public TweenEasing transitionEasing
		{
			get
			{
				return default(TweenEasing);
			}
			set
			{
			}
		}

		public float transitionDuration
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		protected UITooltip()
		{
		}

		protected virtual void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void OnCanvasGroupChanged()
		{
		}

		public virtual bool IsActive()
		{
			return false;
		}

		protected virtual void Update()
		{
		}

		public virtual void UpdatePositionAndPivot()
		{
		}

		public void UpdatePivot()
		{
		}

		protected void SetPivot(Corner point)
		{
		}

		protected void UpdateAnchorGraphicPosition()
		{
		}

		protected virtual void Internal_Show()
		{
		}

		protected virtual void Internal_Hide()
		{
		}

		protected virtual void Internal_AnchorToRect(RectTransform targetRect)
		{
		}

		protected void Internal_SetWidth(float width)
		{
		}

		protected void Internal_SetHorizontalFitMode(ContentSizeFitter.FitMode mode)
		{
		}

		private void EvaluateAndTransitionToState(bool state, bool instant)
		{
		}

		public void SetAlpha(float alpha)
		{
		}

		public void StartAlphaTween(float targetAlpha, float duration)
		{
		}

		protected virtual void OnTweenFinished()
		{
		}

		private void InternalOnHide()
		{
		}

		private void EvaluateAndCreateTooltipLines()
		{
		}

		private GameObject CreateLine(RectOffset padding)
		{
			return null;
		}

		private void CreateLineColumn(Transform parent, string content, bool isLeft, UITooltipLines.LineStyle style)
		{
		}

		protected virtual void CleanupLines()
		{
		}

		protected void Internal_SetLines(UITooltipLines lines)
		{
		}

		protected void Internal_AddLine(string a, RectOffset padding)
		{
		}

		protected void Internal_AddLine(string a, RectOffset padding, UITooltipLines.LineStyle style)
		{
		}

		protected void Internal_AddLine(string a, string b, RectOffset padding)
		{
		}

		protected void Internal_AddLine(string a, string b, RectOffset padding, UITooltipLines.LineStyle style)
		{
		}

		protected void Internal_AddLineColumn(string a)
		{
		}

		protected virtual void Internal_AddTitle(string title)
		{
		}

		protected virtual void Internal_AddDescription(string description)
		{
		}

		public static void AddTitle(string title)
		{
		}

		public static void AddDescription(string description)
		{
		}

		public static void SetLines(UITooltipLines lines)
		{
		}

		public static void AddLine(string content)
		{
		}

		public static void AddLine(string content, RectOffset padding)
		{
		}

		public static void AddLine(string content, RectOffset padding, UITooltipLines.LineStyle style)
		{
		}

		public static void AddLine(string leftContent, string rightContent)
		{
		}

		public static void AddLine(string leftContent, string rightContent, RectOffset padding)
		{
		}

		public static void AddLine(string leftContent, string rightContent, RectOffset padding, UITooltipLines.LineStyle style)
		{
		}

		public static void AddLineColumn(string content)
		{
		}

		public static void Show()
		{
		}

		public static void Hide()
		{
		}

		public static void AnchorToRect(RectTransform targetRect)
		{
		}

		public static void SetHorizontalFitMode(ContentSizeFitter.FitMode mode)
		{
		}

		protected void SetWidth(float width)
		{
		}

		public static Corner VectorPivotToCorner(Vector2 pivot)
		{
			return default(Corner);
		}

		public static Corner GetOppositeCorner(Corner corner)
		{
			return default(Corner);
		}
	}
}
