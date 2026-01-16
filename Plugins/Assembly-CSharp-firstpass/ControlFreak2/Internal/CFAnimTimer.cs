namespace ControlFreak2.Internal
{
	public struct CFAnimTimer
	{
		private bool enabled;

		private bool running;

		private float elapsed;

		private float duration;

		private float nt;

		private float ntPrev;

		public bool Enabled => false;

		public bool Running => false;

		public bool Completed => false;

		public float Elapsed => 0f;

		public float Duration => 0f;

		public float Nt => 0f;

		public float NtPrev => 0f;

		public void Reset(float t)
		{
		}

		public void Reset()
		{
		}

		public void Start(float duration)
		{
		}

		public void Update(float dt)
		{
		}

		public void Disable()
		{
		}
	}
}
