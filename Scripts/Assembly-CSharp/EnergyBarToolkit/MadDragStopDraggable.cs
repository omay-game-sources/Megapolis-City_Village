using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadDragStopDraggable : MadDraggable
	{
		public delegate void DragStopCallback(int index);

		public enum Direction
		{
			Horizontal = 0,
			Vertical = 1
		}

		public DragStopCallback dragStopCallback;

		private List<Vector2> dragStops;

		private int forcedDragStopIndex;

		public Direction direction;

		public bool directionInvert;

		private float avarageDistance;

		public float swipeVirtualDistanceModifier;

		public bool limitSwipeToSinglePage;

		public float switchAfterDistance;

		public int dragStopCount => 0;

		public int dragStopCurrentIndex { get; private set; }

		public override Vector2 progress => default(Vector2);

		public bool animating { get; private set; }

		protected override void Update()
		{
		}

		private float ComputeDrag()
		{
			return 0f;
		}

		public void ClearDragStops()
		{
		}

		public int AddDragStop(float x, float y)
		{
			return 0;
		}

		private void ComputeAvarageDistance()
		{
		}

		public void MoveTo(int dragStop, bool now)
		{
		}

		private void ReturnToDragStop()
		{
		}

		private int IntendedDragStopIndex()
		{
			return 0;
		}

		private int IndexChange(float force, float thredshold)
		{
			return 0;
		}

		private float GetInertiaForce()
		{
			return 0f;
		}

		private int ClosestDragStopIndex(int skip = -1)
		{
			return 0;
		}

		private int ClosestNeighborTo(int index)
		{
			return 0;
		}

		public float GetProgress()
		{
			return 0f;
		}
	}
}
