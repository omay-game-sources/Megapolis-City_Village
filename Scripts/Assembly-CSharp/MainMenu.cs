using System.Collections;
using System.Collections.Generic;
using Ricimi;
using SuperSelector;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
	public static MainMenu Instance;

	public CanvasScaler cs;

	public GameObject hudPrefab;

	public Transform hudRoot;

	public Transform t1;

	public Transform t2;

	public Transform t3;

	public Transform characterRoot;

	public GameObject weaponActiveMessage;

	public Text weaponMessageLabel;

	public SkillItem[] skills;

	public GameObject skillActiveMessage1;

	public Text skillMessageLabel1;

	public GameObject skillActiveMessage2;

	public Text skillMessageLabel2;

	public Text skillPointLabel;

	public Image newSkillIcon;

	public Text newSkillName;

	public Text newSkillLevel;

	public Text newSkillDesc;

	public LinearSelector selector;

	public Transform selectorRoot;

	public RuntimeAnimatorController anim;

	public RuntimeAnimatorController animFemale;

	private bool selectorInitialized;

	public PopupOpener leavePopup;

	public PopupOpener rewardPopup;

	public Text rewardLabel;

	public PopupOpener singlePlayerPopup;

	public PopupOpener multiplayerPopup;

	public PopupOpener advancedGuidePopup;

	public PopupOpener guidePopup;

	public PopupOpener buyCreditPopup;

	public PopupOpener storePopup;

	public PopupOpener skillPopup;

	public PopupOpener newSkillPopup;

	public PopupOpener shopPopup;

	public PopupOpener buyPiecePopup;

	public PopupOpener weaponEvolvePopup;

	public PopupOpener weaponPopup;

	public PopupOpener settingPopup;

	public PopupOpener statusPopup;

	public TutorialManager tutorial;

	public PopupOpener loadingPopup;

	public PopupOpener menuPopup;

	public PopupOpener loginRewardPopup;

	public GameObject activeMessage;

	public Text messageLabel;

	public NumberEffect money;

	public NumberEffect cash;

	public Text scoreLabel;

	public Text surviverLabel;

	public Text onlineSurviverLabel;

	public Text dmLabel;

	public Text tdmLabel;

	public Text bossLabel;

	public float duration;

	public Color fadeColor;

	public ModelData[] data;

	private List<ModelHud> hudList;

	public WeaponData[] axeData;

	public WeaponData[] swordData;

	public WeaponData[] shieldData;

	public InputField nicknameInput;

	public Text nicknamePlaceholder;

	public PopupOpener inputError;

	public AudioSource buyAudio;

	public AudioClip diamondClip;

	public Material gray;

	public Material grayText;

	public Text versionLabel;

	public GameObject guideButtonActive;

	public GameObject guideButtonNormal;

	private int diamondAdd;

	public GameObject avatar { get; set; }

	public Camera cam { get; set; }

	public ModelHud lastSelected { get; set; }

	public bool slide { get; set; }

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void Quit()
	{
	}

	private void HandleRemoteUpdate()
	{
	}

	private void InitSocial()
	{
	}

	private void HandleAuthenticated(bool success)
	{
	}

	private void Start()
	{
	}

	public void Click_AdvancedGuide()
	{
	}

	public void CheckLoginReward()
	{
	}

	private IEnumerator FirstTutorial()
	{
		return null;
	}

	public void ValidateText()
	{
	}

	public void InitCharacter()
	{
	}

	public void AvatarOn(bool on)
	{
	}

	public void UpdatePrice()
	{
	}

	public void Shop()
	{
	}

	private IEnumerator ShopRoutine()
	{
		return null;
	}

	public void UpdateSkill()
	{
	}

	public void Open_Weapon()
	{
	}

	public void Close_Weapon()
	{
	}

	public void Open_Skill()
	{
	}

	public void Close_Skill()
	{
	}

	public void Menu()
	{
	}

	public void SaveModel()
	{
	}

	public void PayStart()
	{
	}

	public void Pay1()
	{
	}

	public void Pay2()
	{
	}

	public void Pay3()
	{
	}

	public void Pay4()
	{
	}

	public void Pay5()
	{
	}

	public void PayComplete()
	{
	}

	public void PayComplete(int add)
	{
	}

	public void PlayArenaMode()
	{
	}

	public void PlayBattlegroundMode()
	{
	}

	public void PlayDMMode()
	{
	}

	public void PlayTDMMode()
	{
	}

	public void PlaySurvivalOnlineMode()
	{
	}

	public void PlayBossMode()
	{
	}

	public void Slide(bool on)
	{
	}

	public void OnSelect()
	{
	}

	public void OpenGameMode()
	{
	}

	private void reward(bool shutup)
	{
	}

	public void OpenLeaderboard()
	{
	}

	public void OpenTutorial()
	{
	}

	public void SetGray(Transform t, bool on)
	{
	}

	private void InitWeaponData()
	{
	}

	public int GetAxeModelIndex()
	{
		return 0;
	}

	public int GetSwordModelIndex()
	{
		return 0;
	}

	public int GetShieldModelIndex()
	{
		return 0;
	}

	public void UpdateWeaponMessage()
	{
	}

	public void Click_LoginReward()
	{
	}
}
