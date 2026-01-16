using System;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[Serializable]
	public class MeshBlendShapes
	{
		public string NameID;

		public SkinnedMeshRenderer mesh;

		public float[] blendShapes;

		public bool[] ActiveShape;

		public virtual void UpdateBlendShapes()
		{
		}

		public virtual float[] GetBlendShapeValues()
		{
			return null;
		}
	}
}
