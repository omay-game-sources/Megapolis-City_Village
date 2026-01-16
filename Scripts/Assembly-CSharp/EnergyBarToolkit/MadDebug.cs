using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadDebug
	{
		public class AssertException : Exception
		{
			public AssertException(string message)
			{
			}
		}

		public const string internalPostfix = "\nThis is an internal error. Please report this to support@madpixelmachine.com";

		private static HashSet<string> messages;

		public static void Assert(bool condition, string message)
		{
		}

		public static void Log(string message)
		{
		}

		public static void Log(string message, UnityEngine.Object context)
		{
		}

		public static void LogOnce(string message)
		{
		}

		public static void LogOnce(string message, UnityEngine.Object context)
		{
		}

		public static void LogWarningOnce(string message)
		{
		}

		public static void LogWarningOnce(string message, UnityEngine.Object context)
		{
		}

		public static void LogErrorOnce(string message)
		{
		}

		public static void LogErrorOnce(string message, UnityEngine.Object context)
		{
		}

		public static void Internal(string message)
		{
		}

		public static void Internal(string message, UnityEngine.Object context)
		{
		}
	}
}
