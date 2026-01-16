using System;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	[ExecuteInEditMode]
	public class UIProgressBar : MonoBehaviour
	{
		[Serializable]
		public class ChangeEvent : UnityEvent<float>
		{
		}

		public enum Type
		{
			Filled = 0,
			Resize = 1
		}

		public enum FillSizing
		{
			Parent = 0,
			Fixed = 1
		}

		public enum FillDirection
		{
			Horizontal = 0,
			Vertical = 1
		}

		[SerializeField]
		private Type m_Type;

		[SerializeField]
		private Image m_TargetImage;

		[SerializeField]
		private RectTransform m_TargetTransform;

		[SerializeField]
		private FillSizing m_FillSizing;

		[SerializeField]
		private FillDirection m_FillDirection;

		[SerializeField]
		private float m_MinWidth;

		[SerializeField]
		private float m_MaxWidth;

		[SerializeField]
		private float m_MinHeight;

		[SerializeField]
		private float m_MaxHeight;

		[SerializeField]
		private float m_FillAmount;

		[SerializeField]
		private int m_Steps;

		public ChangeEvent onChange;

		public Type type
		{
			get
			{
				return default(Type);
			}
			set
			{
			}
		}

		public Image targetImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public RectTransform targetTransform
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public FillSizing fillSizing
		{
			get
			{
				return default(FillSizing);
			}
			set
			{
			}
		}

		public FillDirection fillDirection
		{
			get
			{
				return default(FillDirection);
			}
			set
			{
			}
		}

		public float minWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float maxWidth
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float fillAmount
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public int steps
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int currentStep
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected void OnRectTransformDimensionsChange()
		{
		}

		public void UpdateBarFill()
		{
		}

		public void AddFill()
		{
		}

		public void RemoveFill()
		{
		}
	}
}
