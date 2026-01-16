using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class ActiveSMesh
	{
		[HideInInspector]
		public string Name;

		public Transform[] meshes;

		[HideInInspector]
		[SerializeField]
		public int Current;

		public virtual void ChangeMesh(bool next = true)
		{
		}

		public virtual void ChangeMesh(int Index)
		{
		}
	}
}
