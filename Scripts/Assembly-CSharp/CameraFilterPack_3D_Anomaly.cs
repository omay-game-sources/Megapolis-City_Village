using UnityEngine;

[ExecuteInEditMode]
public class CameraFilterPack_3D_Anomaly : MonoBehaviour
{
	public Shader SCShader;

	public bool _Visualize;

	private float TimeX;

	private Vector4 ScreenResolution;

	private Material SCMaterial;

	public float _FixDistance;

	public float Anomaly_Near;

	public float Anomaly_Far;

	public float Intensity;

	public float AnomalyWithoutObject;

	public float Anomaly_Distortion;

	public float Anomaly_Distortion_Size;

	public float Anomaly_Intensity;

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
