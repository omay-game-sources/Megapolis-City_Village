using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_AAA_BloodOnScreen : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Blood_On_Screen;

	public Color Blood_Color;

	public float Blood_Intensify;

	public float Blood_Darkness;

	public float Blood_Distortion_Speed;

	public float Blood_Fade;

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
