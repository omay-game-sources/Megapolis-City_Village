using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class MWayPoint : MonoBehaviour
	{
		public static List<MWayPoint> WayPoints;

		public Transform NextWaypoint;

		public float StoppingDistance;

		public bool debug;

		public bool dConnect;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
