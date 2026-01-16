using ControlFreak2;
using UnityEngine;

namespace ControlFreak2Test
{
	public class TestGestures : MonoBehaviour
	{
		public SuperTouchZone zone;

		private DebugConsoleEx dbgConsole;

		private bool displayConsole;

		public GUIStyle consoleItemStyle;

		private static TestGestures mInst;

		public bool printPress;

		public bool printRelease;

		public bool printPressEx;

		public bool printReleaseEx;

		public bool printHoldPress;

		public bool printHoldRelease;

		public bool printSwipeStart;

		public bool printTaps;

		public bool printLongTap;

		private string dbgMsg;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void LogMsg(string msg)
		{
		}

		public static void Log(string msg)
		{
		}

		private void OnGUI()
		{
		}
	}
}
