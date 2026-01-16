using System;
using UnityEngine;

namespace ControlFreakExtra
{
	[ExecuteInEditMode]
	public class CFMaskManager : MonoBehaviour
	{
		[Serializable]
		public class MaskAreaParams
		{
			public bool enabled;

			public Color maskColor;

			public float minX;

			public float maxX;

			public float minY;

			public float maxY;

			public MaskAreaParams(float minX, float maxX, float minY, float maxY)
			{
			}

			public bool IsActive()
			{
				return false;
			}

			public Rect GetRect()
			{
				return default(Rect);
			}

			public void AddToController(TouchController ctrl)
			{
			}
		}

		public TouchController ctrl;

		public bool hideWhenPlaying;

		public MaskAreaParams[] maskAreas;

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

		public void UpdateMasks()
		{
		}
	}
}
