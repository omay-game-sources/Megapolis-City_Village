using UnityEngine;
using UnityEngine.UI;

public class FPSMeter : MonoBehaviour
{
	private Text m_text;

	private const float updatePeriod = 0.5f;

	private float m_cycleStartTime;

	private int m_cycleStartFrame;

	private Text p_text => null;

	private void Update()
	{
	}
}
