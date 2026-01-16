using UnityEngine;

namespace Werewolf.SpellIndicators
{
	public class Splat : MonoBehaviour
	{
		[SerializeField]
		private TrackingMethod tracking;

		[SerializeField]
		private ScalingType scaling;

		[SerializeField]
		private float scale;

		[SerializeField]
		private float width;

		[SerializeField]
		private float offset;

		[SerializeField]
		private Vector3 origin;

		[SerializeField]
		private float range;

		[SerializeField]
		private bool showRangeIndicator;

		[SerializeField]
		private bool restrictCursorToRange;

		private Projector Projector => null;

		public virtual bool IsVisible => false;

		public SplatManager Manager { get; set; }

		public TrackingMethod Tracking
		{
			get
			{
				return default(TrackingMethod);
			}
			set
			{
			}
		}

		public ScalingType Scaling
		{
			get
			{
				return default(ScalingType);
			}
			set
			{
			}
		}

		public float Scale
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Width
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Offset
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector3 Origin
		{
			get
			{
				return default(Vector3);
			}
			set
			{
			}
		}

		public float Range
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void Select()
		{
		}

		public void SetVisible(bool visible)
		{
		}

		private void Start()
		{
		}

		public void Update()
		{
		}

		public void SetScale(float scale, float width)
		{
		}

		public void SetTrackingMethod(TrackingMethod tracking)
		{
		}

		private Vector3 FlattenVector(Vector3 target)
		{
			return default(Vector3);
		}

		public static Vector3 Get3DMousePosition()
		{
			return default(Vector3);
		}

		public void UpdateScale()
		{
		}

		public void SetRange(float range)
		{
		}

		private void UpdateRangeIndicatorSize()
		{
		}

		private void RestrictCursorToRange()
		{
		}
	}
}
