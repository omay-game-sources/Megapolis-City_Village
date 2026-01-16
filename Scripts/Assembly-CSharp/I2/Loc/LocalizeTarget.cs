using UnityEngine;

namespace I2.Loc
{
	public abstract class LocalizeTarget<T> : ILocalizeTarget where T : Object
	{
		public override bool CanLocalize(Localize cmp)
		{
			return false;
		}

		public override bool FindTarget(Localize cmp)
		{
			return false;
		}

		public T GetTarget(Localize cmp)
		{
			return null;
		}

		public override bool HasTarget(Localize cmp)
		{
			return false;
		}

		public override ILocalizeTarget Clone(Localize cmp)
		{
			return null;
		}

		public static H FindInParents<H>(Transform tr) where H : Component
		{
			return null;
		}
	}
}
