using UnityEngine;

namespace Kino
{
	[ExecuteInEditMode]
	public class AnalogGlitch : MonoBehaviour
	{
		[SerializeField]
		private float _scanLineJitter;

		[SerializeField]
		private float _verticalJump;

		[SerializeField]
		private float _horizontalShake;

		[SerializeField]
		private float _colorDrift;

		[SerializeField]
		private Shader _shader;

		private Material _material;

		private float _verticalJumpTime;

		public float scanLineJitter
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float verticalJump
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float horizontalShake
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float colorDrift
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
		}
	}
}
