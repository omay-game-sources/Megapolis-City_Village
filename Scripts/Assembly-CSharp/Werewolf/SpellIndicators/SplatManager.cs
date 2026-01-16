using UnityEngine;

namespace Werewolf.SpellIndicators
{
	public class SplatManager : MonoBehaviour
	{
		public Splat RangeIndicator;

		public Splat Direction;

		public Splat Cone;

		public Splat Point;

		public bool HideCursor;

		public Splat[] Splats { get; set; }

		public Splat CurrentSplat { get; set; }

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void Cancel()
		{
		}
	}
}
