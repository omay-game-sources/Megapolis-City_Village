using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_EyesVision_2 : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float _EyeWave;

	public float _EyeSpeed;

	public float _EyeMove;

	public float _EyeBlink;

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
