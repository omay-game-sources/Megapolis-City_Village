using UnityEngine;

public class DCAgent : MonoBehaviour
{
	private static DCAgent instance;

	private static string JAVA_CLASS;

	private static string UNITY_CLASS;

	private static AndroidJavaObject agent;

	static DCAgent()
	{
	}

	public static DCAgent getInstance()
	{
		return null;
	}

	public void initWithAppIdAndChannelId(string appId, string channelId)
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	public static void setReportMode(DCReportMode mode)
	{
	}

	public static void setUploadInterval(uint time)
	{
	}

	public static void setVersion(string appVersion)
	{
	}

	public static void reportError(string titile, string error)
	{
	}

	public static void attachCurrentThread()
	{
	}

	public static void detachCurrentThread()
	{
	}

	private void initConfig(string appId, string channelId)
	{
	}

	private void onResume()
	{
	}

	private void onPause()
	{
	}

	public static void onKillProcessOrExit()
	{
	}

	public static void setDebugMode(bool mode)
	{
	}

	public static void uploadNow()
	{
	}

	public static string getUID()
	{
		return null;
	}
}
