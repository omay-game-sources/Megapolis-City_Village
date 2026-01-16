using UnityEngine;

namespace MalbersAnimations
{
	[CreateAssetMenu]
	public class FreeLookCameraState : ScriptableObject
	{
		public string Name;

		public Vector3 PivotPos;

		public Vector3 CamPos;

		public float CamFOV;

		public FreeLookCameraState(string name)
		{
		}
	}
}
