using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SuperSelector
{
	public class GridSelector : Selector
	{
		private enum eVisibilityAnchorX
		{
			Left = 0,
			Right = 1,
			None = 2
		}

		private enum eVisibilityAnchorY
		{
			Up = 0,
			Down = 1,
			None = 2
		}

		protected new enum eDirection
		{
			None = 0,
			Forward = 1,
			Backward = 2,
			Up = 3,
			Down = 4
		}

		private GridLayoutGroup grid;

		[SerializeField]
		private int columns;

		[SerializeField]
		private eVisibilityAnchorX visibilityAnchorX;

		[SerializeField]
		private int visibilityX;

		[SerializeField]
		private eVisibilityAnchorY visibilityAnchorY;

		[SerializeField]
		private int visibilityY;

		protected eDirection direction;

		[SerializeField]
		private bool wrapRows;

		[SerializeField]
		private bool wrapColumns;

		protected float Spacing => 0f;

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

		private void Update()
		{
		}

		public override int GetItemCount()
		{
			return 0;
		}

		protected override void InitItems()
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

		protected override float ControllerAxis()
		{
			return 0f;
		}

		protected override bool ControllerIsSelecting()
		{
			return false;
		}

		protected override bool ControllerIsNotHolding()
		{
			return false;
		}

		protected new eDirection GetControllerDirection()
		{
			return default(eDirection);
		}

		protected Vector3 GetControllerDirection(bool flipped)
		{
			return default(Vector3);
		}

		protected new eDirection GetDragDirection(Vector3 dragVector)
		{
			return default(eDirection);
		}

		protected bool DeselectShouldBeInvoked(bool beginning, bool end)
		{
			return false;
		}

		protected override IEnumerator ScrollTo(int index)
		{
			return null;
		}

		protected override IEnumerator ScrollOnHold(bool forward)
		{
			return null;
		}

		protected override void UpdateVisibility()
		{
		}
	}
}
