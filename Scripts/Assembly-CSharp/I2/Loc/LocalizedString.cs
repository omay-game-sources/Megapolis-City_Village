using System;

namespace I2.Loc
{
	[Serializable]
	public struct LocalizedString
	{
		public string mTerm;

		public bool mRTL_IgnoreArabicFix;

		public int mRTL_MaxLineLength;

		public bool mRTL_ConvertNumbers;

		public static implicit operator string(LocalizedString s)
		{
			return null;
		}

		public static implicit operator LocalizedString(string term)
		{
			return default(LocalizedString);
		}

		public override string ToString()
		{
			return null;
		}
	}
}
