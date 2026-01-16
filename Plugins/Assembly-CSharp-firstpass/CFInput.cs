using UnityEngine;

public class CFInput
{
	public static TouchController ctrl;

	public static Vector3 mousePosition => default(Vector3);

	public static bool ControllerActive()
	{
		return false;
	}

	public static bool GetKey(KeyCode key)
	{
		return false;
	}

	public static bool GetKeyDown(KeyCode key)
	{
		return false;
	}

	public static bool GetKeyUp(KeyCode key)
	{
		return false;
	}

	public static bool GetButton(string axisName)
	{
		return false;
	}

	public static bool GetButtonDown(string axisName)
	{
		return false;
	}

	public static bool GetButtonUp(string axisName)
	{
		return false;
	}

	public static float GetAxis(string axisName)
	{
		return 0f;
	}

	public static float GetAxisRaw(string axisName)
	{
		return 0f;
	}

	public static bool GetMouseButton(int i)
	{
		return false;
	}

	public static bool GetMouseButtonDown(int i)
	{
		return false;
	}

	public static bool GetMouseButtonUp(int i)
	{
		return false;
	}

	public static void ResetInputAxes()
	{
	}
}
