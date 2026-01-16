using System;

namespace I2.Loc
{
	[Serializable]
	public class TermData
	{
		public string Term;

		public eTermType TermType;

		public string Description;

		public string[] Languages;

		public string[] Languages_Touch;

		public byte[] Flags;

		public string GetTranslation(int idx, eTransTag_Input input = eTransTag_Input.Any)
		{
			return null;
		}

		public bool IsAutoTranslated(int idx, bool IsTouch)
		{
			return false;
		}

		public bool HasTouchTranslations()
		{
			return false;
		}

		public void Validate()
		{
		}

		public static bool IsTouchType()
		{
			return false;
		}

		public bool IsTerm(string name, bool allowCategoryMistmatch)
		{
			return false;
		}
	}
}
