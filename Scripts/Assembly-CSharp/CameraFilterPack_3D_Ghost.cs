using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Ghost : MonoBehaviour
{
	public Shader SCShader;

	private float TimeX;

	public bool _Visualize;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float Ghost_Near;

	public float Ghost_Far;

	public float Intensity;

	public float GhostWithoutObject;

	public float GhostPosX;

	public float GhostPosY;

	public float GhostFade2;

	public float GhostFade;

	public float GhostSize;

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
