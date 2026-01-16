using System;

namespace MalbersAnimations
{
	[Serializable]
	public class Speeds
	{
		public float position;

		public float animator;

		public float lerpPosition;

		public float lerpAnimator;

		public float rotation;

		public float lerpRotation;

		public Speeds()
		{
		}

		public Speeds(float lerpPos, float lerpanim, float lerpTurn)
		{
		}
	}
}
