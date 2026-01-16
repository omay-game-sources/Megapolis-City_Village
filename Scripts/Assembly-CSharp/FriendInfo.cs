public class FriendInfo
{
	public string Name { get; protected internal set; }

	public bool IsOnline { get; protected internal set; }

	public string Room { get; protected internal set; }

	public bool IsInRoom => false;

	public override string ToString()
	{
		return null;
	}
}
