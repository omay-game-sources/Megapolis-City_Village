using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Vision_Blood_Fast : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float HoleSize;

	public float HoleSmooth;

	public float Color1;

	public float Color2;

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
