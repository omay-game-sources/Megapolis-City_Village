using System.Collections;

public class PhotonPingManager
{
	public bool UseNative;

	public static int Attempts;

	public static bool IgnoreInitialAttempt;

	public static int MaxMilliseconsPerPing;

	private const string wssProtocolString = "wss://";

	private int PingsRunning;

	public Region BestRegion => null;

	public bool Done => false;

	public IEnumerator PingSocket(Region region)
	{
		return null;
	}

	public static string ResolveHost(string hostName)
	{
		return null;
	}
}
