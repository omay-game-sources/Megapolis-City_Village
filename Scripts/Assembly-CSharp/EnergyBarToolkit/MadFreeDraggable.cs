using System;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadFreeDraggable : MadDraggable
	{
		public enum ScaleMode
		{
			None = 0,
			FitToAreaWidth = 1,
			FitToAreaHeight = 2,
			Free = 3
		}

		public Bounds dragBounds;

		public ScaleMode scaleMode;

		public float scalingMax;

		public float scalingMin;

		public bool moveEasing;

		public bool scaleEasing;

		public MadiTween.EaseType scaleEasingType;

		public float scaleEasingDuration;

		private Vector3 scaleSource;

		private Vector3 scaleTarget;

		private float scaleStartTime;

		private bool moveAnim;

		private Vector3 moveAnimStartPosition;

		private Vector3 moveAnimEndPosition;

		private float moveAnimStartTime;

		private float moveAnimDuration;

		private MadiTween.EaseType moveAnimEaseType;

		[Obsolete]
		public Rect dragArea;

		[Obsolete]
		public bool scaling;

		public override Vector2 progress => default(Vector2);

		private void OnValidate()
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		protected override void OnEnable()
		{
		}

		private void Upgrade()
		{
		}

		protected override void Start()
		{
		}

		private void StartScaleMode()
		{
		}

		protected override void Update()
		{
		}

		private void UpdateMoving()
		{
		}

		public void MoveToLocal(Vector2 position)
		{
		}

		public void MoveToLocal(Vector2 position, MadiTween.EaseType easeType, float time)
		{
		}

		private void StopMoving()
		{
		}

		private void ClampPosition()
		{
		}

		private Vector3 ClampLocalScale(Vector3 scale)
		{
			return default(Vector3);
		}

		private float ScaleModifier()
		{
			return 0f;
		}
	}
}
