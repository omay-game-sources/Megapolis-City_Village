using UnityEngine;
using UnityEngine.UI;

public class HyperbitBeamScript : MonoBehaviour
{
	public GameObject[] beamLineRendererPrefab;

	public GameObject[] beamStartPrefab;

	public GameObject[] beamEndPrefab;

	private int currentBeam;

	private GameObject beamStart;

	private GameObject beamEnd;

	private GameObject beam;

	private LineRenderer line;

	public float beamEndOffset;

	public float textureScrollSpeed;

	public float textureLengthScale;

	public Slider endOffSetSlider;

	public Slider scrollSpeedSlider;

	public Text textBeamName;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void nextBeam()
	{
	}

	public void previousBeam()
	{
	}

	public void UpdateEndOffset()
	{
	}

	public void UpdateScrollSpeed()
	{
	}

	private void ShootBeamInDir(Vector3 start, Vector3 dir)
	{
	}
}
