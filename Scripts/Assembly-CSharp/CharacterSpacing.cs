using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSpacing : BaseMeshEffect
{
	private const string REGEX_TAGS = "<b>|</b>|<i>|</i>|<size=.*?>|</size>|<color=.*?>|</color>|<material=.*?>|</material>";

	[SerializeField]
	private float m_Offset;

	public float offset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	protected CharacterSpacing()
	{
	}

	public override void ModifyMesh(VertexHelper vh)
	{
	}

	private MatchCollection GetRegexMatchedTags(string text, out int lengthWithoutTags)
	{
		lengthWithoutTags = default(int);
		return null;
	}
}
