using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadRootNode : MadNode
	{
		public enum ResizeMode
		{
			PixelPerfect = 0,
			FixedSize = 1
		}

		public ResizeMode resizeMode;

		public int manualHeight;

		public int minimumHeight;

		public int maximumHeight;

		public float pixelSize => 0f;

		public float screenHeight => 0f;

		public float screenWidth => 0f;

		private void OnEnable()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void UpdateScale()
		{
		}

		public Vector3 ScreenToLocal(Vector3 v)
		{
			return default(Vector3);
		}

		public Vector3 ScreenGlobal(float x, float y)
		{
			return default(Vector3);
		}
	}
}
