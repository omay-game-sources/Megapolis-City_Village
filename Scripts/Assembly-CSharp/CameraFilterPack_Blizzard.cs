using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Blizzard : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float _Speed;

	public float _Size;

	public float _Fade;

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
