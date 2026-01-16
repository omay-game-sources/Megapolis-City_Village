using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SuperSelector
{
	public abstract class Selector : MonoBehaviour
	{
		public enum eDirection
		{
			None = 0,
			Forward = 1,
			Backward = 2
		}

		public enum eSelectionAxis
		{
			Horizontal = 0,
			Vertical = 1
		}

		[SerializeField]
		protected bool mouse;

		[SerializeField]
		protected bool touch;

		[SerializeField]
		protected bool controller;

		[SerializeField]
		protected bool is2D;

		[SerializeField]
		protected eSelectionAxis selectionAxis;

		[SerializeField]
		protected bool flippedControls;

		[SerializeField]
		protected float spacing;

		[SerializeField]
		protected float selectorSpeed;

		[SerializeField]
		protected bool loopItems;

		[SerializeField]
		protected bool slideItems;

		[SerializeField]
		protected bool scrollOnHold;

		[SerializeField]
		public int visibility;

		[SerializeField]
		protected int selectedItemIndex;

		[SerializeField]
		protected float rotateVertically;

		[SerializeField]
		protected float rotateHorizontally;

		protected Vector3 angle;

		[SerializeField]
		protected float maxScale;

		[SerializeField]
		protected float minScale;

		protected GameObject selectedItem;

		protected GameObject priorSelectedItem;

		protected List<GameObject> items;

		protected Transform itemsTransform;

		protected Vector3 mousePosition;

		protected Vector3 trackerPosition;

		protected Vector3 initialItemPosition;

		protected Vector3 initialItemScale;

		protected float controllerPressValue;

		protected float controllerHoldValue;

		protected bool mouseDisabled;

		protected bool controllerDisabled;

		public UnityEvent onSelect;

		public UnityEvent onDeselect;

		protected bool itemIsReady;

		public Vector3 TrackerPosition => default(Vector3);

		public void SetSelectedItemIndex(int index)
		{
		}

		public int GetSelectedItemIndex()
		{
			return 0;
		}

		public void MoveTo(int index)
		{
		}

		public void MoveTo(GameObject item)
		{
		}

		public void MoveToBeginning()
		{
		}

		public void MoveToEnd()
		{
		}

		public GameObject GetSelectedItem()
		{
			return null;
		}

		public GameObject GetPriorSelectedItem()
		{
			return null;
		}

		public virtual int GetItemCount()
		{
			return 0;
		}

		public bool Is2D()
		{
			return false;
		}

		public abstract void Add(GameObject item);

		protected abstract void OnSelect();

		protected abstract void OnDeselect();

		protected abstract IEnumerator NextItem(bool forward);

		protected abstract bool SlideItems(bool forward, bool slideToNext = false);

		protected abstract bool ScaleItems(bool forward, bool slide = false);

		protected abstract void FirstToLast();

		protected abstract void LastToFirst();

		protected abstract void MoveTracker(bool forward);

		protected abstract void UpdateVisibility();

		protected virtual void InitItems()
		{
		}

		protected virtual void InitMenuPosition()
		{
		}

		protected virtual float ControllerAxis()
		{
			return 0f;
		}

		protected virtual bool ControllerIsSelecting()
		{
			return false;
		}

		protected virtual bool ControllerIsNotHolding()
		{
			return false;
		}

		protected virtual eDirection GetControllerDirection()
		{
			return default(eDirection);
		}

		protected virtual eDirection GetDragDirection(Vector3 dragVector)
		{
			return default(eDirection);
		}

		protected eSelectionAxis GetDragAxis(Vector3 dragVector)
		{
			return default(eSelectionAxis);
		}

		protected Vector3 GetSelectorAngle()
		{
			return default(Vector3);
		}

		protected static float MapValues(float value1, float low1, float high1, float low2, float high2)
		{
			return 0f;
		}

		protected static Vector3 MultiplyVector(Vector3 lh, Vector3 rh)
		{
			return default(Vector3);
		}

		protected virtual IEnumerator ScrollTo(int index)
		{
			return null;
		}

		protected virtual IEnumerator ScrollOnHold(bool forward)
		{
			return null;
		}
	}
}
