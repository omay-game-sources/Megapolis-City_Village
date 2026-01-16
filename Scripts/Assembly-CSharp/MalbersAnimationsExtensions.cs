using System.Collections;
using UnityEngine;

public static class MalbersAnimationsExtensions
{
	public static Transform FindGrandChild(this Transform aParent, string aName)
	{
		return null;
	}

	public static void InvokeWithParams(this MonoBehaviour sender, string method, object args)
	{
	}

	public static void InvokeDelay(this MonoBehaviour behaviour, string method, object options, YieldInstruction wait)
	{
	}

	private static IEnumerator _invoke(this MonoBehaviour behaviour, string method, YieldInstruction wait, object options)
	{
		return null;
	}

	public static void Invoke(this ScriptableObject sender, string method, object args)
	{
	}

	public static void SetLayer(this GameObject parent, int layer, bool includeChildren = true)
	{
	}
}
