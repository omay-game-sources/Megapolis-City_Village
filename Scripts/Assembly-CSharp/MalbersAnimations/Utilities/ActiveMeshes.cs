using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class ActiveMeshes : MonoBehaviour
	{
		[SerializeField]
		public List<ActiveSMesh> Meshes;

		[HideInInspector]
		[SerializeField]
		public bool showMeshesList;

		public virtual void ChangeMesh(int index)
		{
		}

		public virtual void ChangeMesh(int indexList, int IndexMesh)
		{
		}

		public virtual void ChangeMesh(string name)
		{
		}

		public virtual void ChangeMesh(int index, bool next)
		{
		}

		public virtual void ChangeMesh(bool next = true)
		{
		}

		public virtual ActiveSMesh GetActiveMesh(string name)
		{
			return null;
		}

		public virtual ActiveSMesh GetActiveMesh(int index)
		{
			return null;
		}
	}
}
