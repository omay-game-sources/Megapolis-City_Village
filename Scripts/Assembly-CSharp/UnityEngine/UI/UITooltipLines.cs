using System.Collections.Generic;

namespace UnityEngine.UI
{
	public class UITooltipLines
	{
		public enum LineStyle
		{
			Title = 0,
			Attribute = 1,
			Description = 2
		}

		public class Line
		{
			public string left;

			public string right;

			public bool isComplete;

			public RectOffset padding;

			public LineStyle style;

			public Line(string left, string right, bool isComplete, RectOffset padding, LineStyle style)
			{
			}
		}

		public class Lines : List<Line>
		{
		}

		public Lines lineList;

		public void AddLine(string leftContent, string rightContent)
		{
		}

		public void AddLine(string leftContent, string rightContent, RectOffset padding)
		{
		}

		public void AddLine(string content)
		{
		}

		public void AddLine(string content, RectOffset padding)
		{
		}

		public void AddLine(string content, RectOffset padding, LineStyle style)
		{
		}

		public void AddLine(string leftContent, string rightContent, RectOffset padding, LineStyle style)
		{
		}

		public void AddColumn(string content)
		{
		}
	}
}
