using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Colors_HSV : MonoBehaviour
{
	public Shader SCShader;

	public float _HueShift;

	public float _Saturation;

	public float _ValueBrightness;

	private Material SCMaterial;

	private Material material => null;

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture sourceTexture, RenderTexture destTexture)
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}
}
