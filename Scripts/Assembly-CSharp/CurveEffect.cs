using UnityEngine;
using UnityEngine.UI;

public class CurveEffect : BaseMeshEffect
{
	public enum CurveMode
	{
		TextArea = 0,
		FullRect = 1
	}

	[SerializeField]
	private CurveMode m_CurveMode;

	[SerializeField]
	private AnimationCurve m_Curve;

	[SerializeField]
	private float m_Strength;

	public AnimationCurve curve
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public float strength
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	protected CurveEffect()
	{
	}

	public override void ModifyMesh(VertexHelper vh)
	{
	}
}
