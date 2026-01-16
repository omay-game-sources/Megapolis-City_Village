using System.Collections.Generic;
using UnityEngine;

public class DCEvent
{
	private static string JAVA_CLASS;

	private static AndroidJavaObject dcEvent;

	public static void onEventBeforeLogin(string eventId, Dictionary<string, string> dictionary, long duration)
	{
	}

	public static void onEventCount(string eventId, int count)
	{
	}

	public static void onEvent(string eventId)
	{
	}

	public static void onEvent(string eventId, string label)
	{
	}

	public static void onEvent(string eventId, Dictionary<string, string> dictionary)
	{
	}

	public static void onEventDuration(string eventId, long duration)
	{
	}

	public static void onEventDuration(string eventId, string label, long duration)
	{
	}

	public static void onEventDuration(string eventId, Dictionary<string, string> dictionary, long duration)
	{
	}

	public static void onEventBegin(string eventId)
	{
	}

	public static void onEventBegin(string eventId, Dictionary<string, string> dictionary)
	{
	}

	public static void onEventEnd(string eventId)
	{
	}

	public static void onEventBegin(string eventId, Dictionary<string, string> dictionary, string flag)
	{
	}

	public static void onEventEnd(string eventId, string flag)
	{
	}

	public static AndroidJavaObject dicToMap(Dictionary<string, string> dictionary)
	{
		return null;
	}
}
