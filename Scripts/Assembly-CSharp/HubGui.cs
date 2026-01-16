using UnityEngine;

public class HubGui : MonoBehaviour
{
	private struct DemoBtn
	{
		public string Text;

		public string Link;
	}

	public GUISkin Skin;

	private Vector2 scrollPos;

	private string demoDescription;

	private DemoBtn demoBtn;

	private DemoBtn webLink;

	private GUIStyle m_Headline;

	private void Start()
	{
	}

	private void OnGUI()
	{
	}
}
