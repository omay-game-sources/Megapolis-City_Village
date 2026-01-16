using UnityEngine;

namespace ControlFreak2
{
	public struct DebugConsole
	{
		private int maxItems;

		public int itemCount;

		public int startItem;

		public string[] items;

		public Vector2 scrollPos;

		public bool showLineNumbers;

		private int itemCountAtUpdate;

		private int lastDrawFrame;

		public void Init(int maxItems, bool showLineNumbers = false)
		{
		}

		public void AddItem(string v)
		{
		}

		public void DrawGUI()
		{
		}
	}
}
