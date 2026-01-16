using UnityEngine;
using UnityEngine.UI;

namespace Ricimi
{
	public class LevelScene : MonoBehaviour
	{
		public GameObject prevLevelButton;

		public GameObject nextLevelButton;

		public GameObject levelGroup;

		public Text levelText;

		private const int numLevelIndexes = 3;

		private int m_currentLevelIndex;

		private Animator m_animator;

		private void Awake()
		{
		}

		public void ShowPreviousLevels()
		{
		}

		public void ShowNextLevels()
		{
		}

		public void EnablePrevLevelButton()
		{
		}

		public void DisablePrevLevelButton()
		{
		}

		public void EnableNextLevelButton()
		{
		}

		public void DisableNextLevelButton()
		{
		}

		private void SetLevelText(int level)
		{
		}
	}
}
