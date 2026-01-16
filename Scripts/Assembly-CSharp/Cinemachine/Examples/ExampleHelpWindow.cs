using UnityEngine;

namespace Cinemachine.Examples
{
	public class ExampleHelpWindow : MonoBehaviour
	{
		public string m_Title;

		[Multiline]
		public string m_Description;

		private bool mShowingHelpWindow;

		private const float kPadding = 40f;

		private void OnGUI()
		{
		}

		private void DrawWindow(int id, float maxWidth)
		{
		}
	}
}
