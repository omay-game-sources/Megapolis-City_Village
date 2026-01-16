using UnityEngine;
using UnityEngine.UI;

public class SkewEffect : BaseMeshEffect
{
	public enum SkewMode
	{
		TextArea = 0,
		FullRect = 1
	}

	[SerializeField]
	private SkewMode m_SkewMode;

	[SerializeField]
	private Vector2 m_UpperLeftOffset;

	[SerializeField]
	private Vector2 m_UpperRightOffset;

	[SerializeField]
	private Vector2 m_LowerLeftOffset;

	[SerializeField]
	private Vector2 m_LowerRightOffset;

	public Vector2 upperLeftOffset
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public Vector2 upperRightOffset
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public Vector2 lowerLeftOffset
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	public Vector2 lowerRightOffset
	{
		get
		{
			return default(Vector2);
		}
		set
		{
		}
	}

	protected SkewEffect()
	{
	}

	public override void ModifyMesh(VertexHelper vh)
	{
	}
}
