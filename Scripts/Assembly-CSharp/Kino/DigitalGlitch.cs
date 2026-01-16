using UnityEngine;

namespace Kino
{
	[ExecuteInEditMode]
	public class DigitalGlitch : MonoBehaviour
	{
		[SerializeField]
		private float _intensity;

		[SerializeField]
		private Shader _shader;

		private Material _material;

		private Texture2D _noiseTexture;

		private RenderTexture _trashFrame1;

		private RenderTexture _trashFrame2;

		public float intensity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private static Color RandomColor()
		{
			return default(Color);
		}

		private void SetUpResources()
		{
		}

		private void UpdateNoiseTexture()
		{
		}

		private void Update()
		{
		}

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
		}
	}
}
