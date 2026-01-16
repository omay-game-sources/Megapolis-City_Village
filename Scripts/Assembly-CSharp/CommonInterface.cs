using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Ricimi;
using UnityEngine;
using UnityEngine.UI;

public class CommonInterface : MonoBehaviour
{
	public delegate void UpgradeAction(int level);

	public delegate void FrontShieldAction(string name, string desc, int requiredLevel, int currentLevel);

	public delegate void ShieldAction(bool on);

	public delegate void SwordAction(bool on);

	public delegate void FireAction(bool on);

	private static CommonInterface mInstance;

	public PopupOpener pausePopup;

	public GameObject controlRoot;

	public GameObject statsRoot;

	public GameObject leaderboardButton;

	public GameObject mask;

	public int adsPerGame;

	public Text reviveCountdown;

	public Text revivePriceLabel;

	public Text reviveInfoLabel;

	public AnimatedButton reviveButton;

	public EnergyBar rollBar;

	public EnergyBar energyBar;

	public EnergyBar rageBar;

	public EnergyBar rageFullBar;

	public Text levelLabel;

	public GameObject[] icons;

	public GameObject swordButton;

	public Material gray;

	public Material grayText;

	private List<LeaderboardItem> list;

	public Transform leaderboardRoot;

	public GameObject leaderboardItem;

	public Text playerRank;

	public Text playerName;

	public Text playerScore;

	public Text surviverLabel;

	public NumberEffect score;

	public Text kills;

	public Text time;

	public Transform rewardRoot;

	public Transform rewardPrefab;

	public Transform killInfoRoot;

	public Transform killInfoPrefab;

	public Color selfColor;

	public CanvasScaler cs;

	public Transform hudRoot;

	public GameObject hudPrefab;

	public Transform tipPrefab;

	public BossHud bossHud;

	public LeaderboardItem[] blueItems;

	public LeaderboardItem[] redItems;

	public Text blueScore;

	public Text redScore;

	private int blueTotal;

	private int redTotal;

	public ChartItem[] blueChartItems;

	public ChartItem[] redChartItems;

	public Text blueChartScore;

	public Text redChartScore;

	public PopupOpener chartRoot;

	public RectTransform chartContentRoot;

	public GameObject chartPrefab;

	public PopupOpener reviveRoot;

	public PopupOpener endRoot;

	public PopupOpener chestRoot;

	public Text endScore;

	public NumberEffect endReward;

	public Text endKills;

	public Text endTime;

	public Text endRank;

	public GameObject star1;

	public GameObject star2;

	public GameObject star3;

	public GameObject best;

	public AnimatedButton rewardButton;

	public GameObject joystick;

	public GameObject attackButton;

	private int playerLevel;

	private bool playerFrontShield;

	private bool playerShield;

	private bool playerSword;

	private bool playerFire;

	private int adIndex;

	private bool willPlayAds;

	public static CommonInterface Instance => null;

	public bool gamepad { get; set; }

	public int reward { get; set; }

	public static event UpgradeAction OnUpgrade
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event FrontShieldAction OnFrontShield
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event ShieldAction OnShield
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event SwordAction OnSword
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event FireAction OnFire
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void Click_Leave()
	{
	}

	public void Click_Leave_Yes()
	{
	}

	public void Click_Leave_No()
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void Update()
	{
	}

	private IEnumerator CheckForGamepad()
	{
		return null;
	}

	private void HandleRemoteUpdate()
	{
	}

	private void Start()
	{
	}

	public void CreateReward(int value)
	{
	}

	public void ShowRevive()
	{
	}

	public IEnumerator ReviveCountdown()
	{
		return null;
	}

	public void DespawnHud(TipHud hud)
	{
	}

	public TipHud CreateShieldTip(Transform t)
	{
		return null;
	}

	public TipHud CreateSwordTip(Transform t)
	{
		return null;
	}

	public TipHud CreateFireTip(Transform t)
	{
		return null;
	}

	public TipHud CreateBarrelTip(Transform t)
	{
		return null;
	}

	public ClientHud CreateHud(Transform t, bool isPlayer, string name, int level, int tid)
	{
		return null;
	}

	public void CreateKillInfo(string name1, string name2, bool isPlayer)
	{
	}

	public void CreateJoinInfo(string name)
	{
	}

	public void ShowChart(List<PlayerInfo> playerList, PlayerInfo info)
	{
	}

	public void UpdateLeaderboard(List<PlayerInfo> playerList, PlayerInfo info)
	{
	}

	public void UpdateSurviver()
	{
	}

	public void UpdateTime()
	{
	}

	public void UpdateRoll(float value)
	{
	}

	public void InitLevel(int level, int energy)
	{
	}

	public void UpdateLevel(int level, int energy)
	{
	}

	private void UpgradeNull(int level)
	{
	}

	private void FrontShieldNull(string name, string desc, int requiredLevel, int currentLevel)
	{
	}

	private void ShieldNull(bool on)
	{
	}

	private void SwordNull(bool on)
	{
	}

	private void FireNull(bool on)
	{
	}

	public void ShowFrontShield(bool on)
	{
	}

	public void ShowShield(bool on)
	{
	}

	public void ShowSword(bool on)
	{
	}

	public void ShowFire(bool on)
	{
	}

	public void InitBullet(int level, int bullet)
	{
	}

	public void AddBullet(int bullet)
	{
	}

	public void RemoveBullet(int bullet)
	{
	}

	public void UpdateRage(float value, bool isRage)
	{
	}

	public void SetGray(Transform t, bool on)
	{
	}

	public void OpenLeaderboard()
	{
	}

	private void SaveKill()
	{
	}

	public void EndMatchSurvival(int surviver, int score, int time, int kills, int level)
	{
	}

	public void EndMatch(int score, int time, int kills, int level)
	{
	}

	public void EndMatchBoss(int rank, int score, int kills, int level)
	{
	}

	public void EndMatchTeam(int rank, int score, int kills, int level)
	{
	}

	public void EndMatchOnline(int rank, int score, int kills, int level)
	{
	}

	private void ShowInterstitial()
	{
	}

	private void Rewvie()
	{
	}

	public void ShowRewardedVideo1()
	{
	}

	public void ReviveVideo()
	{
	}

	public void CloseRevive()
	{
	}

	public void Revive()
	{
	}

	public void ShowRewardedVideo2()
	{
	}

	public void HandleShowResult1(bool isComplete)
	{
	}

	public void HandleShowResult2(bool isComplete)
	{
	}

	public void Quit()
	{
	}
}
