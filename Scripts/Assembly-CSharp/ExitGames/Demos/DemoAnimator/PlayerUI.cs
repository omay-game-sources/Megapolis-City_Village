using UnityEngine;
using UnityEngine.UI;

namespace ExitGames.Demos.DemoAnimator
{
	public class PlayerUI : MonoBehaviour
	{
		public Vector3 ScreenOffset;

		public Text PlayerNameText;

		public Slider PlayerHealthSlider;

		private PlayerManager _target;

		private float _characterControllerHeight;

		private Transform _targetTransform;

		private Renderer _targetRenderer;

		private Vector3 _targetPosition;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		public void SetTarget(PlayerManager target)
		{
		}
	}
}
