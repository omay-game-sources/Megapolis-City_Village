using UnityEngine;

public class CameraUI : MonoBehaviour
{
	public Transform camWithBothScriptsTransform;

	public ARPGCameraController myARPGCameraController;

	public ARPGFollowCameraController myARPGFollowCameraController;

	public int selGridInt;

	private int currentCameraSelected;

	private string[] selStrings;

	private string[] scenes;

	private string[] descriptionText;

	private int currScene;

	public float rotationDamping;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
	}

	private void drawCamUI()
	{
	}

	private void drawDescription()
	{
	}

	private void drawSceneButtons()
	{
	}
}
