using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Typewriter : MonoBehaviour
{
	public float delayBetweenSymbols;

	public AudioClip[] typeSoundEffects;

	public AudioSource audioSourceForTypeEffect;

	private float _timer;

	private LimitVisibleCharacters _limitVisibleCharactersComponent;

	private Text _textComponent;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private IEnumerator PlayTypewriter()
	{
		return null;
	}
}
