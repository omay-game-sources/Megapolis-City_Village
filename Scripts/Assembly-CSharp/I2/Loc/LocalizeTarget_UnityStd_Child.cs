using UnityEngine;

namespace I2.Loc
{
	public class LocalizeTarget_UnityStd_Child : LocalizeTarget<GameObject>
	{
		static LocalizeTarget_UnityStd_Child()
		{
		}

		[I2RuntimeInitialize]
		private static void AutoRegister()
		{
		}

		public override string GetName()
		{
			return null;
		}

		public override eTermType GetPrimaryTermType(Localize cmp)
		{
			return default(eTermType);
		}

		public override eTermType GetSecondaryTermType(Localize cmp)
		{
			return default(eTermType);
		}

		public override bool CanUseSecondaryTerm()
		{
			return false;
		}

		public override bool AllowMainTermToBeRTL()
		{
			return false;
		}

		public override bool AllowSecondTermToBeRTL()
		{
			return false;
		}

		public override bool FindTarget(Localize cmp)
		{
			return false;
		}

		public override bool HasTarget(Localize cmp)
		{
			return false;
		}

		public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
		{
			primaryTerm = null;
			secondaryTerm = null;
		}

		public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
		{
		}

		public override bool CanLocalize(Localize cmp)
		{
			return false;
		}
	}
}
