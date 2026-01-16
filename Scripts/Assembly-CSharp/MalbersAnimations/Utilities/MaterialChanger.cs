using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class MaterialChanger : MonoBehaviour
	{
		[SerializeField]
		public List<MaterialItem> materialList;

		[HideInInspector]
		[SerializeField]
		public bool showMeshesList;

		public virtual void SetAllMaterials(bool Next = true)
		{
		}

		public virtual void SetAllMaterials(int index)
		{
		}

		public virtual void SetMaterial(int indexList, int indexCurrent)
		{
		}

		public virtual void SetAllMaterials(Material mat)
		{
		}

		public virtual void NextMaterialItem(int index)
		{
		}

		public virtual void NextMaterialItem(string name)
		{
		}

		public virtual int CurrentMaterialIndex(int index)
		{
			return 0;
		}

		public virtual int CurrentMaterialIndex(string name)
		{
			return 0;
		}
	}
}
