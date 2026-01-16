using UnityEngine;

namespace MalbersAnimations.Utilities
{
	[ExecuteInEditMode]
	public class LinkedBlendShapes : MonoBehaviour
	{
		public SkinnedMeshRenderer master;

		public SkinnedMeshRenderer slave;

		private void Update()
		{
		}

		public virtual void UpdateSlaveBlendShapes()
		{
		}
	}
}
