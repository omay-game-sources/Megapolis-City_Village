using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Convert_Normal : MonoBehaviour
{
	public Shader SCShader;

	public float _Heigh;

	public float _Intervale;

	private Vector4 ScreenResolution;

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
