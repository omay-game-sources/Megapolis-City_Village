using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class MadAnchor : MadNode
	{
		public enum Mode
		{
			ScreenAnchor = 0,
			ObjectAnchor = 1
		}

		public enum Position
		{
			Left = 0,
			Top = 1,
			Right = 2,
			Bottom = 3,
			TopLeft = 4,
			TopRight = 5,
			BottomRight = 6,
			BottomLeft = 7,
			Center = 8
		}

		public Mode mode;

		public Position position;

		public GameObject anchorObject;

		public Camera anchorCamera;

		private MadRootNode _root;

		private MadPanel _panel;

		private MadRootNode root => null;

		private MadPanel panel => null;

		private void Start()
		{
		}

		public void Update()
		{
		}

		private void UpdateScreenAnchor()
		{
		}

		private Vector3 FromPosition(Position position)
		{
			return default(Vector3);
		}

		private void UpdateObjectAnchor()
		{
		}
	}
}
