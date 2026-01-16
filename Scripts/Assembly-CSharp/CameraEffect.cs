using System.Collections;
using Thinksquirrel.CShake;
using UnityEngine;

public class CameraEffect : MonoBehaviour
{
	public static CameraEffect Instance;

	public CameraShake shake;

	public CameraFilterPack_Blur_Radial_Fast blur;

	public CameraFilterPack_Drawing_Manga_Flash_Color flash;

	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		return null;
	}

	public void ShakeOnce()
	{
	}

	public void Shake()
	{
	}

	public void Rage(bool on)
	{
	}
}
