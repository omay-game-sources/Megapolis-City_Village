using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class ActiveMesh : MonoBehaviour
	{
		public string Name;

		public Transform[] meshes;

		[SerializeField]
		protected int current;

		public virtual void ToogleMesh()
		{
		}
	}
}
