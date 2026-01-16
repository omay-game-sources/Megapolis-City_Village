using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	[ExecuteInEditMode]
	public class InstantiateRandom : MonoBehaviour
	{
		public EnergyBarSpawnerUGUI prefab;

		public Bounds bounds;

		private List<GameObject> instances;

		private void OnGUI()
		{
		}

		private Vector3 RandomPosition()
		{
			return default(Vector3);
		}
	}
}
