using UnityEngine;

public class DCVirtualCurrency
{
	private static string JAVA_CLASS;

	private static AndroidJavaObject virtualCurrency;

	public static void paymentSuccess(string orderId, string iapId, double currencyAmount, string currencyType, string paymentType)
	{
	}

	public static void paymentSuccessInLevel(string orderId, string iapId, double currencyAmount, string currencyType, string paymentType, string levelId)
	{
	}
}
