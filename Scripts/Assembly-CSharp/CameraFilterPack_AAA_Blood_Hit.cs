using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_AAA_Blood_Hit : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public float Hit_Left;

	public float Hit_Up;

	public float Hit_Right;

	public float Hit_Down;

	public float Blood_Hit_Left;

	public float Blood_Hit_Up;

	public float Blood_Hit_Right;

	public float Blood_Hit_Down;

	public float Hit_Full;

	public float Blood_Hit_Full_1;

	public float Blood_Hit_Full_2;

	public float Blood_Hit_Full_3;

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
