using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_EXTRA_SHOWFPS : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Size;

	private int FPS;

	private float Value3;

	private float Value4;

	private float accum;

	private int frames;

	public float frequency;

	private Material material => null;

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
	}

	private IEnumerator FPSX()
	{
		return null;
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}
}
