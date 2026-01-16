using System.Collections.Generic;
using UnityEngine;

namespace ControlFreak2
{
	public class DebugConsoleEx
	{
		private struct Entry
		{
			public string msg;

			public Color color;

			public float time;
		}

		private int maxItems;

		private List<Entry> items;

		public Vector2 scrollPos;

		public bool showLineNumbers;

		private float curTime;

		private bool enableFading;

		private float fadeTime;

		private Color normalColor;

		private Color freshColor;

		private int itemCountAtUpdate;

		private int lastDrawFrame;

		public GUIStyle itemStyle;

		public DebugConsoleEx(int maxItems, GUIStyle itemStyle, bool enableFading = true, float fadeTime = 2f)
		{
		}

		public void Reset()
		{
		}

		public void Clear()
		{
		}

		public void Update()
		{
		}

		public void Log(string s)
		{
		}

		public void Log(Color color, string s)
		{
		}

		private Color GetItemColor(Entry entry)
		{
			return default(Color);
		}

		public void DrawGUI()
		{
		}
	}
}
