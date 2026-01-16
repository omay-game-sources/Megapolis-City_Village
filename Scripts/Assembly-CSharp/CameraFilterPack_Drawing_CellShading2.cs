using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Drawing_CellShading2 : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float EdgeSize;

	public float ColorLevel;

	public float Blur;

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
