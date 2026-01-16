using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_TV_BrokenGlass : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Broken_Small;

	public float Broken_Medium;

	public float Broken_High;

	public float Broken_Big;

	public float LightReflect;

	private Material SCMaterial;

	private Texture2D Texture2;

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
