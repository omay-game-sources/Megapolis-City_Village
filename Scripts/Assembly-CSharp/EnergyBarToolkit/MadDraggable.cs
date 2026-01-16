using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadDraggable : MadNode
	{
		private enum DragMode
		{
			Free = 0,
			DragStop = 1
		}

		public MadiTween.EaseType moveEasingType;

		public float moveEasingDuration;

		protected Vector2 lastPosition;

		protected Vector2 inertiaForce;

		private LinkedList<Vector2> lastDeltas;

		private int lastDeltasCount;

		protected float dragDistance;

		protected float deadDistance;

		protected Vector2 cachedCamPos;

		protected Vector2 estaminatedPos;

		private Touch? singleTouch;

		private bool singleTouchEnded;

		protected List<Touch> multiTouches;

		protected MadRootNode root;

		[SerializeField]
		private DragMode dragMode;

		[SerializeField]
		private Rect freeDragArea;

		[SerializeField]
		private bool allowScaling;

		[SerializeField]
		private float scaleMax;

		[SerializeField]
		private float scaleMin;

		protected float lastDoubleTouchDistance;

		private bool addInteriaForce;

		protected float lastTouchTime { get; set; }

		protected Vector2 lastTouchCameraPos { get; set; }

		public bool dragging { get; protected set; }

		protected Vector2 cameraPos
		{
			get
			{
				return default(Vector2);
			}
			set
			{
			}
		}

		public virtual Vector2 progress => default(Vector2);

		protected virtual void OnEnable()
		{
		}

		private void Upgrade()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual void Update()
		{
		}

		protected virtual void FixedUpdate()
		{
		}

		protected virtual void LateUpdate()
		{
		}

		private void UpdateTouchClassification()
		{
		}

		protected bool IsTouchingSingle()
		{
			return false;
		}

		protected bool IsTouchingJustStarted()
		{
			return false;
		}

		protected bool IsTouchingJustEnded()
		{
			return false;
		}

		protected Vector2 TouchPosition()
		{
			return default(Vector2);
		}

		protected void RegisterDelta(Vector2 delta)
		{
		}

		protected Vector2 ApplyScreenAspect(Vector2 delta)
		{
			return default(Vector2);
		}

		protected void Clear()
		{
		}

		private void ComputeInertiaForce()
		{
		}

		protected Vector2 Ease(MadiTween.EaseType type, Vector2 start, Vector2 end, float percentage)
		{
			return default(Vector2);
		}

		protected Vector3 Ease(MadiTween.EaseType type, Vector3 start, Vector3 end, float percentage)
		{
			return default(Vector3);
		}
	}
}
