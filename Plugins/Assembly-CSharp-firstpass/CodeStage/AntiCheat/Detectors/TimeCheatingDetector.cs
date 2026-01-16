using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Detectors
{
	public class TimeCheatingDetector : ActDetectorBase
	{
		public enum TimeCheatingDetectorResult
		{
			Unknown = 0,
			CheckPassed = 5,
			CheatDetected = 10,
			Error = 15
		}

		public enum ErrorKind
		{
			NoError = 0,
			CantResolveHost = 5,
			Unknown = 10
		}

		internal const string ComponentName = "Time Cheating Detector";

		private const string LogPrefix = "[ACTk] Time Cheating Detector: ";

		private static int instancesInScene;

		private const int NtpDataBufferLength = 48;

		public float interval;

		public int threshold;

		public string timeServer;

		private readonly DateTime date1900;

		private readonly WaitForEndOfFrame cachedEndOfFrame;

		private Socket asyncSocket;

		private byte[] ntpData;

		private byte[] targetIP;

		private IPEndPoint targetEndpoint;

		private SocketAsyncEventArgs connectArgs;

		private SocketAsyncEventArgs sendArgs;

		private SocketAsyncEventArgs receiveArgs;

		private float timeElapsed;

		private double lastOnlineTime;

		private bool gettingOnlineTimeAsync;

		private ErrorKind asyncError;

		public bool IsCheckingForCheat { get; private set; }

		public ErrorKind LastError { get; private set; }

		public TimeCheatingDetectorResult LastResult { get; private set; }

		public static TimeCheatingDetector Instance { get; private set; }

		private static TimeCheatingDetector GetOrCreateInstance => null;

		public event Action<ErrorKind> Error
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action CheckPassed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[Obsolete]
		public static void StartDetection(Action detectionCallback, int interval)
		{
		}

		[Obsolete]
		public static void StartDetection(Action detectionCallback, Action<ErrorKind> errorCallback, int interval)
		{
		}

		public static TimeCheatingDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		public static void StartDetection(Action detectionCallback = null, Action<ErrorKind> errorCallback = null, Action checkPassedCallback = null)
		{
		}

		public static void StartDetection(float intervalMinutes, Action detectionCallback = null, Action<ErrorKind> errorCallback = null, Action checkPassedCallback = null)
		{
		}

		public static void StopDetection()
		{
		}

		[Obsolete]
		public static void SetErrorCallback(Action<ErrorKind> errorCallback)
		{
		}

		public static void Dispose()
		{
		}

		private void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void OnLevelWasLoadedNew(Scene scene, LoadSceneMode mode)
		{
		}

		private void OnLevelLoadedCallback()
		{
		}

		private void OnApplicationPause(bool pauseStatus)
		{
		}

		private void Update()
		{
		}

		public bool ForceCheck()
		{
			return false;
		}

		public IEnumerator ForceCheckEnumerator()
		{
			return null;
		}

		public Task<TimeCheatingDetectorResult> ForceCheckTask()
		{
			return null;
		}

		private void StartDetectionInternal(float checkInterval, Action detectionCallback, Action checkPassedCallback, Action<ErrorKind> errorCallback)
		{
		}

		protected override void StartDetectionAutomatically()
		{
		}

		protected override bool DetectorHasCallbacks()
		{
			return false;
		}

		protected override void PauseDetector()
		{
		}

		protected override void StopDetectionInternal()
		{
		}

		protected override void DisposeInternal()
		{
		}

		private IEnumerator CheckForCheat()
		{
			return null;
		}

		private IEnumerator GetOnlineTimeInternal()
		{
			return null;
		}

		private void OnSocketConnectedOrSent(object sender, SocketAsyncEventArgs e)
		{
		}

		private void OnSocketReceive(object sender, SocketAsyncEventArgs e)
		{
		}

		private void CloseSocket()
		{
		}

		private void HandleSocketException(Exception exception)
		{
		}

		private double GetLocalTime()
		{
			return 0.0;
		}

		public static double GetOnlineTime(string server)
		{
			return 0.0;
		}
	}
}
