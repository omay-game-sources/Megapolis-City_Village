using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI.Tweens;

namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	public class UIWindow : MonoBehaviour, IEventSystemHandler, ISelectHandler, IPointerDownHandler
	{
		public enum Transition
		{
			Instant = 0,
			Fade = 1
		}

		public enum VisualState
		{
			Shown = 0,
			Hidden = 1
		}

		public enum EscapeKeyAction
		{
			None = 0,
			Hide = 1,
			HideIfFocused = 2,
			Toggle = 3
		}

		[Serializable]
		public class TransitionBeginEvent : UnityEvent<UIWindow, VisualState, bool>
		{
		}

		[Serializable]
		public class TransitionCompleteEvent : UnityEvent<UIWindow, VisualState>
		{
		}

		protected static UIWindow m_FucusedWindow;

		[SerializeField]
		private UIWindowID m_WindowId;

		[SerializeField]
		private int m_CustomWindowId;

		[SerializeField]
		private VisualState m_StartingState;

		[SerializeField]
		private EscapeKeyAction m_EscapeKeyAction;

		[SerializeField]
		private Transition m_Transition;

		[SerializeField]
		private TweenEasing m_TransitionEasing;

		[SerializeField]
		private float m_TransitionDuration;

		protected bool m_IsFocused;

		private VisualState m_CurrentVisualState;

		private CanvasGroup m_CanvasGroup;

		public TransitionBeginEvent onTransitionBegin;

		public TransitionCompleteEvent onTransitionComplete;

		[NonSerialized]
		private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

		public static UIWindow FocusedWindow
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public UIWindowID ID
		{
			get
			{
				return default(UIWindowID);
			}
			set
			{
			}
		}

		public int CustomID
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public EscapeKeyAction escapeKeyAction
		{
			get
			{
				return default(EscapeKeyAction);
			}
			set
			{
			}
		}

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

		public bool IsVisible => false;

		public bool IsOpen => false;

		public bool IsFocused => false;

		public static int NextUnusedCustomID => 0;

		protected UIWindow()
		{
		}

		protected virtual void Awake()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual bool IsActive()
		{
			return false;
		}

		public virtual void OnSelect(BaseEventData eventData)
		{
		}

		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		public virtual void Focus()
		{
		}

		public virtual void Toggle()
		{
		}

		public virtual void Show()
		{
		}

		public virtual void Show(bool instant)
		{
		}

		public virtual void Hide()
		{
		}

		public virtual void Hide(bool instant)
		{
		}

		protected virtual void EvaluateAndTransitionToVisualState(VisualState state, bool instant)
		{
		}

		public void StartAlphaTween(float targetAlpha, float duration, bool ignoreTimeScale)
		{
		}

		protected void SetCanvasAlpha(float alpha)
		{
		}

		protected virtual void OnTweenFinished()
		{
		}

		public static List<UIWindow> GetWindows()
		{
			return null;
		}

		public static int SortByCustomWindowID(UIWindow w1, UIWindow w2)
		{
			return 0;
		}

		public static UIWindow GetWindow(UIWindowID id)
		{
			return null;
		}

		public static UIWindow GetWindowByCustomID(int customId)
		{
			return null;
		}

		public static void FocusWindow(UIWindowID id)
		{
		}

		protected static void OnBeforeFocusWindow(UIWindow window)
		{
		}
	}
}
