using UnityEngine;
using UnityEngine.UI;

public class CameraButton : MonoBehaviour
{
	public static CameraButton Instance;

	private ARPGCameraController top;

	private ARPGFollowCameraController follow;

	public GameObject topText;

	public GameObject followText;

	public Sprite topSprite;

	public Sprite followSprite;

	public GameObject hint;

	private Image m_image;

	public bool isTop { get; set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void SwapCamera()
	{
	}

	private void Top()
	{
	}

	private void Follow()
	{
	}
}
