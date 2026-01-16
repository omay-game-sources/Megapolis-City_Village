using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_FX_Grid : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Material SCMaterial;

	public float Distortion;

	public static float ChangeDistortion;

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
