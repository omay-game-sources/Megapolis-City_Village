using System.Collections.Generic;

namespace UnityEngine.UI
{
	public class LetterSpacing : BaseMeshEffect, ILayoutElement
	{
		[SerializeField]
		private float m_spacing;

		public float spacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private Text text => null;

		public float minWidth => 0f;

		public float preferredWidth => 0f;

		public float flexibleWidth => 0f;

		public float minHeight => 0f;

		public float preferredHeight => 0f;

		public float flexibleHeight => 0f;

		public int layoutPriority => 0;

		protected LetterSpacing()
		{
		}

		public void CalculateLayoutInputHorizontal()
		{
		}

		public void CalculateLayoutInputVertical()
		{
		}

		private string[] GetLines()
		{
			return null;
		}

		public override void ModifyMesh(VertexHelper vertexHelper)
		{
		}

		public void ModifyVertices(List<UIVertex> verts)
		{
		}
	}
}
