using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	public class UISelectField : Toggle
	{
		public enum Direction
		{
			Auto = 0,
			Down = 1,
			Up = 2
		}

		public enum VisualState
		{
			Normal = 0,
			Highlighted = 1,
			Pressed = 2,
			Active = 3,
			ActiveHighlighted = 4,
			ActivePressed = 5,
			Disabled = 6
		}

		public enum ListAnimationType
		{
			None = 0,
			Fade = 1,
			Animation = 2
		}

		public enum OptionTextTransitionType
		{
			None = 0,
			CrossFade = 1
		}

		public enum OptionTextEffectType
		{
			None = 0,
			Shadow = 1,
			Outline = 2
		}

		[Serializable]
		public class ChangeEvent : UnityEvent<int, string>
		{
		}

		[HideInInspector]
		[SerializeField]
		private string m_SelectedItem;

		[SerializeField]
		private Direction m_Direction;

		private List<UISelectField_Option> m_OptionObjects;

		private VisualState m_CurrentVisualState;

		private bool m_PointerWasUsedOnOption;

		private GameObject m_ListObject;

		private CanvasGroup m_ListCanvasGroup;

		private Vector2 m_LastListSize;

		public UISelectField_Arrow arrow;

		public UISelectField_Label label;

		public List<string> options;

		public new ColorBlockExtended colors;

		public new SpriteStateExtended spriteState;

		public new AnimationTriggersExtended animationTriggers;

		public Sprite listBackgroundSprite;

		public Image.Type listBackgroundSpriteType;

		public Color listBackgroundColor;

		public RectOffset listMargins;

		public RectOffset listPadding;

		public float listSpacing;

		public ListAnimationType listAnimationType;

		public float listAnimationDuration;

		public RuntimeAnimatorController listAnimatorController;

		public string listAnimationOpenTrigger;

		public string listAnimationCloseTrigger;

		public Font optionFont;

		public int optionFontSize;

		public FontStyle optionFontStyle;

		public Color optionColor;

		public OptionTextTransitionType optionTextTransitionType;

		public ColorBlockExtended optionTextTransitionColors;

		public RectOffset optionPadding;

		public OptionTextEffectType optionTextEffectType;

		public Color optionTextEffectColor;

		public Vector2 optionTextEffectDistance;

		public bool optionTextEffectUseGraphicAlpha;

		public Sprite optionBackgroundSprite;

		public Color optionBackgroundSpriteColor;

		public Image.Type optionBackgroundSpriteType;

		public Transition optionBackgroundTransitionType;

		public ColorBlockExtended optionBackgroundTransColors;

		public SpriteStateExtended optionBackgroundSpriteStates;

		public AnimationTriggersExtended optionBackgroundAnimationTriggers;

		public RuntimeAnimatorController optionBackgroundAnimatorController;

		public Sprite listSeparatorSprite;

		public Image.Type listSeparatorType;

		public Color listSeparatorColor;

		public float listSeparatorHeight;

		public ChangeEvent onChange;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		public Direction direction
		{
			get
			{
				return default(Direction);
			}
			set
			{
			}
		}

		public string value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int selectedOptionIndex => 0;

		public bool IsOpen => false;

		protected UISelectField()
		{
		}

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public void Open()
		{
		}

		public void Close()
		{
		}

		public int GetOptionIndex(string optionValue)
		{
			return 0;
		}

		public void SelectOptionByIndex(int index)
		{
		}

		public void SelectOption(string optionValue)
		{
		}

		public void AddOption(string optionValue)
		{
		}

		public void AddOptionAtIndex(string optionValue, int index)
		{
		}

		public void RemoveOption(string optionValue)
		{
		}

		public void RemoveOptionAtIndex(int index)
		{
		}

		public void ValidateSelectedOption()
		{
		}

		public void OnOptionSelect(string option)
		{
		}

		public void OnOptionPointerUp(BaseEventData eventData)
		{
		}

		protected virtual void TriggerChangeEvent()
		{
		}

		private void OnToggleValueChanged(bool state)
		{
		}

		public override void OnDeselect(BaseEventData eventData)
		{
		}

		public override void OnMove(AxisEventData eventData)
		{
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}

		private void StartColorTween(Color color, float duration)
		{
		}

		private void DoSpriteSwap(Sprite newSprite)
		{
		}

		private void TriggerAnimation(string trigger)
		{
		}

		protected virtual void ToggleList(bool state)
		{
		}

		protected void CreateList()
		{
		}

		protected void CreateOption(int index, ToggleGroup toggleGroup)
		{
		}

		protected void CreateSeparator(int index)
		{
		}

		protected virtual void ListCleanup()
		{
		}

		public virtual void PositionListForDirection(Direction direction)
		{
		}

		protected virtual void ListDimensionsChanged()
		{
		}

		private void TweenListAlpha(float targetAlpha, float duration, bool ignoreTimeScale)
		{
		}

		private void SetListAlpha(float alpha)
		{
		}

		private void TriggerListAnimation(string trigger)
		{
		}

		protected virtual void OnListTweenFinished()
		{
		}

		protected virtual void OnListAnimationFinish(UISelectField_List.State state)
		{
		}
	}
}
