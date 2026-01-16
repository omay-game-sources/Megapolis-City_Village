using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_Vision_Hell_Blood : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float Hole_Size;

	public float Hole_Smooth;

	public float Hole_Speed;

	public float Intensity;

	public Color ColorBlood;

	public float BloodAlternative1;

	public float BloodAlternative2;

	public float BloodAlternative3;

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
