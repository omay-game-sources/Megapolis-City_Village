using System.Collections;
using UnityEngine;

namespace MalbersAnimations
{
	public class ChangeCameraStates : MonoBehaviour
	{
		public MFreeLookCamera mCamera;

		public float transition;

		protected FreeLookCameraState currentState;

		public FreeLookCameraState Default;

		public FreeLookCameraState AimRight;

		public FreeLookCameraState AimLeft;

		public FreeLookCameraState Mounted;

		private FreeLookCameraState NextState;

		private bool inTransition;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetMounted(FreeLookCameraState state)
		{
		}

		private void UpdateState(FreeLookCameraState state)
		{
		}

		public void SetAim(int ID)
		{
		}

		public void SetCameraState(FreeLookCameraState state)
		{
		}

		private IEnumerator StateTransition(float time)
		{
			return null;
		}
	}
}
