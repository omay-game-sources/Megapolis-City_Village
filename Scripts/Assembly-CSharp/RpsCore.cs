using System.Collections;
using Photon;
using UnityEngine;
using UnityEngine.UI;

public class RpsCore : PunBehaviour, IPunTurnManagerCallbacks
{
	public enum Hand
	{
		None = 0,
		Rock = 1,
		Paper = 2,
		Scissors = 3
	}

	public enum ResultType
	{
		None = 0,
		Draw = 1,
		LocalWin = 2,
		LocalLoss = 3
	}

	[SerializeField]
	private RectTransform ConnectUiView;

	[SerializeField]
	private RectTransform GameUiView;

	[SerializeField]
	private CanvasGroup ButtonCanvasGroup;

	[SerializeField]
	private RectTransform TimerFillImage;

	[SerializeField]
	private Text TurnText;

	[SerializeField]
	private Text TimeText;

	[SerializeField]
	private Text RemotePlayerText;

	[SerializeField]
	private Text LocalPlayerText;

	[SerializeField]
	private Image WinOrLossImage;

	[SerializeField]
	private Image localSelectionImage;

	public Hand localSelection;

	[SerializeField]
	private Image remoteSelectionImage;

	public Hand remoteSelection;

	[SerializeField]
	private Sprite SelectedRock;

	[SerializeField]
	private Sprite SelectedPaper;

	[SerializeField]
	private Sprite SelectedScissors;

	[SerializeField]
	private Sprite SpriteWin;

	[SerializeField]
	private Sprite SpriteLose;

	[SerializeField]
	private Sprite SpriteDraw;

	[SerializeField]
	private RectTransform DisconnectedPanel;

	private ResultType result;

	private PunTurnManager turnManager;

	public Hand randomHand;

	private bool IsShowingResults;

	public void Start()
	{
	}

	public void Update()
	{
	}

	public void OnTurnBegins(int turn)
	{
	}

	public void OnTurnCompleted(int obj)
	{
	}

	public void OnPlayerMove(PhotonPlayer photonPlayer, int turn, object move)
	{
	}

	public void OnPlayerFinished(PhotonPlayer photonPlayer, int turn, object move)
	{
	}

	public void OnTurnTimeEnds(int obj)
	{
	}

	private void UpdateScores()
	{
	}

	public void StartTurn()
	{
	}

	public void MakeTurn(Hand selection)
	{
	}

	public void OnEndTurn()
	{
	}

	public IEnumerator ShowResultsBeginNextTurnCoroutine()
	{
		return null;
	}

	public void EndGame()
	{
	}

	private void CalculateWinAndLoss()
	{
	}

	private Sprite SelectionToSprite(Hand hand)
	{
		return null;
	}

	private void UpdatePlayerTexts()
	{
	}

	public IEnumerator CycleRemoteHandCoroutine()
	{
		return null;
	}

	public void OnClickRock()
	{
	}

	public void OnClickPaper()
	{
	}

	public void OnClickScissors()
	{
	}

	public void OnClickConnect()
	{
	}

	public void OnClickReConnectAndRejoin()
	{
	}

	private void RefreshUIViews()
	{
	}

	public override void OnLeftRoom()
	{
	}

	public override void OnJoinedRoom()
	{
	}

	public override void OnPhotonPlayerConnected(PhotonPlayer newPlayer)
	{
	}

	public override void OnPhotonPlayerDisconnected(PhotonPlayer otherPlayer)
	{
	}

	public override void OnConnectionFail(DisconnectCause cause)
	{
	}
}
