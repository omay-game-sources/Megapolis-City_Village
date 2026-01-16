using System.Collections.Generic;

namespace UnityEngine.UI
{
	[DisallowMultipleComponent]
	public class UIFlippable : MonoBehaviour, IMeshModifier
	{
		[SerializeField]
		private bool m_Horizontal;

		[SerializeField]
		private bool m_Veritical;

		public bool horizontal
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool vertical
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void ModifyMesh(VertexHelper vertexHelper)
		{
		}

		public void ModifyMesh(Mesh mesh)
		{
		}

		public void ModifyVertices(List<UIVertex> verts)
		{
		}
	}
}
