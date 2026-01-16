using System.Collections;
using UnityEngine;

namespace SuperSelector
{
	public class RadialSelector : Selector
	{
		private enum eVisibilityAnchor
		{
			Clockwise = 0,
			CounterClockwise = 1,
			None = 2
		}

		[SerializeField]
		private float radius;

		private Vector3 circleCenter;

		[SerializeField]
		private eVisibilityAnchor visibilityAnchor;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Start()
		{
		}

		private Vector3 CalculatePosition(Vector3 itemPosition, float distance, int direction)
		{
			return default(Vector3);
		}

		private static Vector3 SphericalToCartesian(float r, float polar, float elevation)
		{
			return default(Vector3);
		}

		private static Vector3 FindPerpendicular(Vector3 vector)
		{
			return default(Vector3);
		}

		private static float CalculateAngle(Vector3 p1, Vector3 p2, float r)
		{
			return 0f;
		}

		private static float CalculateAngle(Vector3 p1, Vector3 p2, Vector3 p3)
		{
			return 0f;
		}

		private void Update()
		{
		}

		public override void Add(GameObject item)
		{
		}

		protected override void OnSelect()
		{
		}

		protected override void OnDeselect()
		{
		}

		protected override void InitMenuPosition()
		{
		}

		protected override IEnumerator NextItem(bool forward)
		{
			return null;
		}

		protected override bool SlideItems(bool forward, bool slideToNext = false)
		{
			return false;
		}

		protected override bool ScaleItems(bool forward, bool slide = false)
		{
			return false;
		}

		protected override void FirstToLast()
		{
		}

		protected override void LastToFirst()
		{
		}

		protected override void MoveTracker(bool forward)
		{
		}

		protected override void UpdateVisibility()
		{
		}
	}
}
