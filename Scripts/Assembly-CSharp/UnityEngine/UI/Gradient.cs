using System.Collections.Generic;

namespace UnityEngine.UI
{
	public class Gradient : BaseMeshEffect
	{
		[SerializeField]
		private Color topColor;

		[SerializeField]
		private Color bottomColor;

		public override void ModifyMesh(VertexHelper vertexHelper)
		{
		}

		public void ModifyVertices(List<UIVertex> vertexList)
		{
		}
	}
}
