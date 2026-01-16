using UnityEngine;

namespace ControlFreak2
{
	public class TouchDebug : MonoBehaviour
	{
		public DebugConsole touchConsole;

		public TextLog log;

		private const string LOG_FILENAME = "KageLog.txt";

		public int MARKER_SIZE;

		private InputRig.Touch[] touches;

		private int touchCount;

		public bool displayConsole;

		public bool debugLogTouches;

		public GUIStyle markerStyle;

		private int fpsAccum;

		private int fps;

		private float fpsElapsed;

		private void Start()
		{
		}

		public void Update()
		{
		}

		public void OnGUI()
		{
		}

		public void OnApplicationPause(bool pause)
		{
		}

		public void OnApplicationFocus(bool focus)
		{
		}

		public void OnApplicationQuit()
		{
		}
	}
}
