using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_TV_PlanetMars : MonoBehaviour
{
	public Shader SCShader;

	private Vector4 ScreenResolution;

	public float Fade;

	private float TimeX;

	public float Distortion;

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
