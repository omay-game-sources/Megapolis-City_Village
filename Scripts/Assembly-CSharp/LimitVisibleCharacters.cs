using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class LimitVisibleCharacters : BaseMeshEffect
{
	private const string REGEX_TAGS = "<b>|</b>|<i>|</i>|<size=.*?>|</size>|<color=.*?>|</color>|<material=.*?>|</material>";

	[SerializeField]
	private int m_VisibleCharacterCount;

	public int visibleCharacterCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	protected LimitVisibleCharacters()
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
