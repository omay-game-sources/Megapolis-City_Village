using System.Collections;
using UnityEngine;

internal class WFXSpriteSheetAnimation : MonoBehaviour
{
	public int TilesX;

	public int TilesY;

	public float AnimationFPS;

	public bool IsInterpolateFrames;

	public int StartFrameOffset;

	public bool IsLoop;

	public float StartDelay;

	public string[] ShaderProperties;

	public AnimationCurve FrameOverTime;

	private bool isInizialised;

	private int index;

	private int count;

	private int allCount;

	private float animationLifeTime;

	private bool isVisible;

	private bool isCorutineStarted;

	private WFX_MeshMaterialEffect wfxMeshMaterialEffect;

	private float currentInterpolatedTime;

	private float animationStartTime;

	private bool animationStoped;

	private void Start()
	{
	}

	private void InitDefaultVariables()
	{
	}

	private void Play()
	{
	}

	private void PlayDelay()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private IEnumerator UpdateCorutine()
	{
		return null;
	}

	private void UpdateFrame()
	{
	}

	private void Update()
	{
	}
}
