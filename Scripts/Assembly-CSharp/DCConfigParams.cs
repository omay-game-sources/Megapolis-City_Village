using UnityEngine;

public class DCConfigParams
{
	public static string DATAEYE_CONFIG_PARAMS_UPDATE_COMPLETE;

	private static string JAVA_CLASS;

	private static AndroidJavaObject config;

	public static void update()
	{
	}

	public static void setUpdateCallBack(string objectName, string functionName)
	{
	}

	public static string getParameterString(string key, string defaultValue)
	{
		return null;
	}

	public static int getParameterInt(string key, int defaultValue)
	{
		return 0;
	}

	public static long getParameterLong(string key, long defaultValue)
	{
		return 0L;
	}

	public static bool getParameterBoolean(string key, bool defaultValue)
	{
		return false;
	}
}
