using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class MaterialItem
	{
		[SerializeField]
		[HideInInspector]
		public string Name;

		public Renderer mesh;

		public Material[] materials;

		[HideInInspector]
		[SerializeField]
		public int current;

		public bool HasLODs;

		public Renderer[] LODs;

		public int indexM;

		public MaterialItem()
		{
		}

		public MaterialItem(MeshRenderer MR)
		{
		}

		public MaterialItem(string name, MeshRenderer MR, Material[] mats)
		{
		}

		public MaterialItem(string name, MeshRenderer MR)
		{
		}

		public virtual void ChangeMaterial()
		{
		}

		internal void ChangeLOD(int index)
		{
		}

		internal void ChangeLOD(Material mat)
		{
		}

		public virtual void NextMaterial()
		{
		}

		public virtual void ChangeMaterial(int index)
		{
		}

		public virtual void PreviousMaterial()
		{
		}

		public virtual void ChangeMaterial(Material mat)
		{
		}

		public virtual void ChangeMaterial(bool Next = true)
		{
		}
	}
}
