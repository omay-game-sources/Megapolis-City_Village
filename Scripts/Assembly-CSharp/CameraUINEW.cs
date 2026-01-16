using UnityEngine;
using UnityEngine.UI;

public class CameraUINEW : MonoBehaviour
{
	public Transform camWithBothScriptsTransform;

	public ARPGCameraController myARPGCameraController;

	public ARPGFollowCameraController myARPGFollowCameraController;

	public Slider rdSlider;

	public Text labelChange;

	private void Start()
	{
	}

	public void OnRotationDampingChange()
	{
	}

	public void OnFollowCamChecked()
	{
	}

	public void OnNormalARPGCamChecked()
	{
	}
}
