using System.Collections.Generic;
using UnityEngine;

namespace EnergyBarToolkit
{
	public class MadMaterialStore : MonoBehaviour
	{
		private class MaterialKey
		{
			private Texture texture;

			private string shaderName;

			private int variation;

			public MaterialKey(Texture texture, string shaderName, int variation)
			{
			}

			public override bool Equals(object obj)
			{
				return false;
			}

			public override int GetHashCode()
			{
				return 0;
			}
		}

		private Dictionary<MaterialKey, Material> materials;

		private int nextVariation;

		private void OnDestroy()
		{
		}

		public Material CreateUnique(Texture texture, string shaderName, out int variation)
		{
			variation = default(int);
			return null;
		}

		public Material MaterialFor(Texture texture, string shaderName)
		{
			return null;
		}

		public Material MaterialFor(Texture texture, string shaderName, int variation)
		{
			return null;
		}

		private Material CreateMaterial(Texture texture, string shaderName, int variation)
		{
			return null;
		}
	}
}
