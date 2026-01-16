using UnityEngine;

[ExecuteInEditMode]
public class bl_SnapShot : MonoBehaviour
{
	public int resWidth;

	public int resHeight;

	public int msaa;

	[Space]
	public string m_TakeSnapShot;

	private static string _folderPath;

	public static string FolderPath => null;

	private string SnapshotName(int width, int height)
	{
		return null;
	}

	private string GetFullFolderPath()
	{
		return null;
	}

	public void TakeSnapshot()
	{
	}
}
