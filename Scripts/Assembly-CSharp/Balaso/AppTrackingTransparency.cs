using System;

namespace Balaso
{
	public class AppTrackingTransparency
	{
		public enum AuthorizationStatus
		{
			NOT_DETERMINED = 0,
			RESTRICTED = 1,
			DENIED = 2,
			AUTHORIZED = 3
		}

		public static Action<AuthorizationStatus> OnAuthorizationRequestDone;

		public static AuthorizationStatus TrackingAuthorizationStatus => default(AuthorizationStatus);

		public static void UpdateConversionValue(int value)
		{
		}

		public static void RegisterAppForAdNetworkAttribution()
		{
		}

		public static void RequestTrackingAuthorization()
		{
		}

		public static string IdentifierForAdvertising()
		{
			return null;
		}
	}
}
