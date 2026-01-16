using System.Collections.Generic;
using UnityEngine;

namespace MalbersAnimations.Utilities
{
	public class BlendShapes : MonoBehaviour
	{
		[SerializeField]
		public List<MeshBlendShapes> Shapes;

		public virtual void UpdateBlendShapes()
		{
		}
	}
}
