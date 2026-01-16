using UnityEngine;

public class DCItem
{
	private static string JAVA_CLASS;

	private static AndroidJavaObject item;

	public static void buy(string itemId, string itemType, int itemCount, long virturalCurrency, string currencyType, string consumePoint)
	{
	}

	public static void buyInLevel(string itemId, string itemType, int itemCount, long virturalCurrency, string currencyType, string consumePoint, string levelId)
	{
	}

	public static void get(string itemId, string itemType, int itemCount, string reason)
	{
	}

	public static void getInLevel(string itemId, string itemType, int itemCount, string reason, string levelId)
	{
	}

	public static void consume(string itemId, string itemType, int itemCount, string reason)
	{
	}

	public static void consumeInLevel(string itemId, string itemType, int itemCount, string reason, string levelId)
	{
	}
}
