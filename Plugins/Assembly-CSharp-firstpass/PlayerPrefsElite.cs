using System.Collections;
using UnityEngine;

public class PlayerPrefsElite : MonoBehaviour
{
	public static string prefix;

	public static string _prefix;

	public static string prefix2;

	public static string _prefix2;

	public static string[] key;

	private static int id;

	public static void SetInt(string Prefs, int Value)
	{
	}

	public static void SetInt(string Prefs, int Value, int id)
	{
	}

	public static void SetFloat(string Prefs, float Value)
	{
	}

	public static void SetFloat(string Prefs, float Value, int id)
	{
	}

	public static void SetString(string Prefs, string Value)
	{
	}

	public static void SetString(string Prefs, string Value, int id)
	{
	}

	public static int GetInt(string Prefs)
	{
		return 0;
	}

	public static float GetFloat(string Prefs)
	{
		return 0f;
	}

	public static string GetString(string Prefs)
	{
		return null;
	}

	public static bool VerifyString(string Prefs)
	{
		return false;
	}

	public static bool VerifyString(string Prefs, int id)
	{
		return false;
	}

	public static bool VerifyInt(string Prefs)
	{
		return false;
	}

	public static bool VerifyInt(string Prefs, int id)
	{
		return false;
	}

	public static bool VerifyFloat(string Prefs)
	{
		return false;
	}

	public static bool VerifyFloat(string Prefs, int id)
	{
		return false;
	}

	public static void Encrypt(string Prefs, string Value)
	{
	}

	public static void Encrypt(string Prefs, string Value, int id)
	{
	}

	public static bool CompareEncrypt(string Prefs, string Value)
	{
		return false;
	}

	public static bool CompareEncrypt(string Prefs, string Value, int id)
	{
		return false;
	}

	public static void setKeys(string[] keys)
	{
	}

	public static string sum(string strToEncrypt, string key)
	{
		return null;
	}

	public static void SetStringArray(string Prefs, string[] _Value)
	{
	}

	public static void SetStringArray(string Prefs, string[] _Value, int id)
	{
	}

	public static void SetStringArray(string Prefs, ArrayList _Value)
	{
	}

	public static void SetStringArray(string Prefs, ArrayList _Value, int id)
	{
	}

	public static void SetIntArray(string Prefs, int[] _Value)
	{
	}

	public static void SetIntArray(string Prefs, int[] _Value, int id)
	{
	}

	public static void SetIntArray(string Prefs, ArrayList _Value)
	{
	}

	public static void SetIntArray(string Prefs, ArrayList _Value, int id)
	{
	}

	public static void SetFloatArray(string Prefs, float[] _Value)
	{
	}

	public static void SetFloatArray(string Prefs, float[] _Value, int id)
	{
	}

	public static void SetFloatArray(string Prefs, ArrayList _Value)
	{
	}

	public static void SetFloatArray(string Prefs, ArrayList _Value, int id)
	{
	}

	public static string[] GetStringArray(string Prefs)
	{
		return null;
	}

	public static int[] GetIntArray(string Prefs)
	{
		return null;
	}

	public static float[] GetFloatArray(string Prefs)
	{
		return null;
	}

	public static bool VerifyArray(string Prefs)
	{
		return false;
	}

	public static bool VerifyArray(string Prefs, int id)
	{
		return false;
	}

	public static void SetVector2(string Prefs, Vector2 _Value)
	{
	}

	public static void SetVector2(string Prefs, Vector2 _Value, int id)
	{
	}

	public static Vector2 GetVector2(string Prefs)
	{
		return default(Vector2);
	}

	public static bool VerifyVector2(string Prefs)
	{
		return false;
	}

	public static bool VerifyVector2(string Prefs, int id)
	{
		return false;
	}

	public static void SetVector3(string Prefs, Vector3 _Value)
	{
	}

	public static void SetVector3(string Prefs, Vector3 _Value, int id)
	{
	}

	public static Vector3 GetVector3(string Prefs)
	{
		return default(Vector3);
	}

	public static bool VerifyVector3(string Prefs)
	{
		return false;
	}

	public static bool VerifyVector3(string Prefs, int id)
	{
		return false;
	}

	public static void SetVector4(string Prefs, Vector4 _Value)
	{
	}

	public static void SetVector4(string Prefs, Vector4 _Value, int id)
	{
	}

	public static Vector4 GetVector4(string Prefs)
	{
		return default(Vector4);
	}

	public static bool VerifyVector4(string Prefs)
	{
		return false;
	}

	public static bool VerifyVector4(string Prefs, int id)
	{
		return false;
	}

	public static void SetBoolean(string Prefs, bool _Value)
	{
	}

	public static void SetBoolean(string Prefs, bool _Value, int id)
	{
	}

	public static bool GetBoolean(string Prefs)
	{
		return false;
	}

	public static bool VerifyBoolean(string Prefs)
	{
		return false;
	}

	public static bool VerifyBoolean(string Prefs, int id)
	{
		return false;
	}

	public static void DeleteKey(string Prefs)
	{
	}

	public static void DeleteSecureKey(string Prefs)
	{
	}

	public static void DeleteSecureKey(string Prefs, int id)
	{
	}

	public static string EncryptString(string strToEncrypt)
	{
		return null;
	}

	public static string EncryptString(string strToEncrypt, int id)
	{
		return null;
	}

	public static string DecryptString(string strToEncrypt)
	{
		return null;
	}

	public static string DecryptString(string strToEncrypt, int id)
	{
		return null;
	}
}
