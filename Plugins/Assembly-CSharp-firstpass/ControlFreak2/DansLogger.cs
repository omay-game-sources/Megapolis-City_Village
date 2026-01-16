using UnityEngine;

namespace ControlFreak2
{
	public class DansLogger : MonoBehaviour
	{
		private TextLog log;

		private DebugConsole debugConsole;

		private static DansLogger mInst;

		public GUISkin customConsoleSkin;

		public bool runOnStandalone;

		public bool runInEditor;

		public bool runOnAndroid;

		public string logFilePrefix;

		public string logFileExt;

		public bool addDateToLogFile;

		public bool displayDebugConsole;

		public bool displayDebugConsoleOnError;

		public int debugConsoleMaxItems;

		private bool debugConsoleVisible;

		private bool textLogActive;

		private bool errorEncountered;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnGUI()
		{
		}

		private void LogCallback(string logString, string stackTrace, LogType logType)
		{
		}
	}
}
