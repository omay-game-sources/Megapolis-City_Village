using System.Collections;
using UnityEngine;

namespace SuperSelector
{
	public class LinearSelector : Selector
	{
		private enum eVisibilityAnchor
		{
			Left = 0,
			Right = 1,
			None = 2
		}

		[SerializeField]
		private eVisibilityAnchor visibilityAnchor;

		private void Awake()
		{
		}

		public void Init()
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

		protected override void UpdateVisibility()
		{
		}
	}
}
