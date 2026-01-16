using UnityEngine;

namespace Cinemachine.Examples
{
	public class ActivateObject : MonoBehaviour
	{
		public GameObject cartToMove;

		public CinemachineVirtualCameraBase switchToCam;

		public CinemachinePathBase.PositionUnits positionUnits;

		public float speed;

		private CinemachineDollyCart dCartComp;

		private void Start()
		{
		}

		private void OnTriggerEnter(Collider col)
		{
		}

		private void OnTriggerExit(Collider col)
		{
		}
	}
}
