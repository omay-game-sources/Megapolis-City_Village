using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine.SceneManagement;

namespace CodeStage.AntiCheat.Detectors
{
	public class InjectionDetector : ActDetectorBase
	{
		private class AllowedAssembly
		{
			public readonly string name;

			public readonly int[] hashes;

			public AllowedAssembly(string name, int[] hashes)
			{
			}
		}

		internal const string ComponentName = "Injection Detector";

		internal const string FinalLogPrefix = "[ACTk] Injection Detector: ";

		private static int instancesInScene;

		private bool signaturesAreNotGenuine;

		private AllowedAssembly[] allowedAssemblies;

		private string[] hexTable;

		public static InjectionDetector Instance { get; private set; }

		private static InjectionDetector GetOrCreateInstance => null;

		public new event Action<string> CheatDetected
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

		public static InjectionDetector AddToSceneOrGetExisting()
		{
			return null;
		}

		public static void StartDetection()
		{
		}

		public static void StartDetection(Action<string> callback)
		{
		}

		public static void StopDetection()
		{
		}

		public static void Dispose()
		{
		}

		private InjectionDetector()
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

		private void StartDetectionInternal(Action<string> callback)
		{
		}

		protected override void StartDetectionAutomatically()
		{
		}

		protected override void PauseDetector()
		{
		}

		protected override bool ResumeDetector()
		{
			return false;
		}

		protected override bool DetectorHasCallbacks()
		{
			return false;
		}

		protected override void StopDetectionInternal()
		{
		}

		protected override void DisposeInternal()
		{
		}

		private void OnCheatingDetected(string cause)
		{
		}

		private void OnNewAssemblyLoaded(object sender, AssemblyLoadEventArgs args)
		{
		}

		private bool FindInjectionInCurrentAssemblies(out string cause)
		{
			cause = null;
			return false;
		}

		private bool AssemblyAllowed(Assembly ass)
		{
			return false;
		}

		private void LoadAndParseAllowedAssemblies()
		{
		}

		private int GetAssemblyHash(Assembly ass)
		{
			return 0;
		}

		private string PublicKeyTokenToString(byte[] bytes)
		{
			return null;
		}
	}
}
