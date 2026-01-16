using System.Collections;
using UnityEngine;

public static class ToolKit
{
	public enum GameMode
	{
		DM = 0,
		TDM = 1,
		Survival = 2,
		SurvivalOnline = 3,
		BOSS = 4
	}

	public static bool willPlayAds;

	public static int survivalAdsTime;

	public static ArrayList list;

	public static int requiredTotalKills;

	public static int totalKillsIndex;

	public static int requiredKills;

	public static int killsIndex;

	public static int requiredScore;

	public static int scoreIndex;

	public static int requiredTime;

	public static int timeIndex;

	public static string modelName;

	public static bool gameCenterLoggedIn;

	public static string roomName;

	public static int bots;

	public static GameMode lobbyName;

	public static int ads1;

	public static int ads2;

	public static int ads3;

	public static string vungleVideoPlacement;

	public static string vungleRewardPlacement;

	public static int skill1Increase;

	public static int skill2Increase;

	public static int skill3Increase;

	public static int skill4Increase;

	public static int skill5Increase;

	public static int skill1Level;

	public static int skill2Level;

	public static int skill3Level;

	public static int skill4Level;

	public static int skill5Level;

	public static WeaponData[] axeData;

	public static WeaponData[] swordData;

	public static WeaponData[] shieldData;

	public static int axe;

	public static int sword;

	public static int shield;

	public static int axeLevel;

	public static int swordLevel;

	public static int shieldLevel;

	public static bool axeEvo;

	public static bool swordEvo;

	public static bool shieldEvo;

	public static int maxWeaponUpgradeLevel;

	public static int maxSkillUpgradeLevel;

	public static int skillUpgradePrice;

	public static int revivePrice;

	public static float baseMoveSpeed;

	public static float baseRollSpeed;

	public static float baseAxeSpeed;

	public static float baseAxeSize;

	public static float baseAxeRange;

	public static float baseSwordSpeed;

	public static float baseSwordSize;

	public static int baseSwordRequirdLevel;

	public static int baseShieldRequirdLevel;

	public static int baseBackRequirdLevel;

	public static int baseFireRequirdLevel;

	public static int swordRequirdLevel;

	public static int shieldRequirdLevel;

	public static int backRequirdLevel;

	public static int fireRequirdLevel;

	public static string[] cnNames;

	public static string[] enNames;

	public static T GetOrAddComponent<T>(this GameObject go) where T : Component
	{
		return null;
	}

	public static T FindInParents<T>(GameObject go) where T : Component
	{
		return null;
	}

	public static string GetTime(int matchTime)
	{
		return null;
	}

	public static int GetStringLength(string str)
	{
		return 0;
	}

	public static string GetArg(string name)
	{
		return null;
	}

	public static bool NetworkSuccess1()
	{
		return false;
	}

	public static string GetHtmlFromUri(string resource)
	{
		return null;
	}

	public static Material[] AddArray(Material[] array, Material m)
	{
		return null;
	}

	public static Material[] RemoveArray(Material[] array)
	{
		return null;
	}

	public static int ModelIndex(int index, bool evo)
	{
		return 0;
	}

	public static void SetRequirement()
	{
	}

	public static void SetupAI(int play, out int aiSkillLevel, out int axe, out int axeLevel, out bool axeEvo, out int sword, out int swordLevel, out bool swordEvo, out int shield, out int shieldLevel, out bool shieldEvo)
	{
		aiSkillLevel = default(int);
		axe = default(int);
		axeLevel = default(int);
		axeEvo = default(bool);
		sword = default(int);
		swordLevel = default(int);
		swordEvo = default(bool);
		shield = default(int);
		shieldLevel = default(int);
		shieldEvo = default(bool);
	}

	public static void PlayerParam(int axe, int sword, int shield, int axeLevel, int swordLevel, int shieldLevel, bool axeEvo, bool swordEvo, bool shieldEvo, int skill1Level, int skill4Level, out float moveSpeed, out float rollSpeed, out float axeSpeed, out float axeSize, out float axeRange, out float swordSpeed, out float swordSize, out bool swordImmunity, out bool fireImmunity, out int swordRequirdLevel, out int shieldRequirdLevel, out int backRequirdLevel, out int fireRequirdLevel)
	{
		moveSpeed = default(float);
		rollSpeed = default(float);
		axeSpeed = default(float);
		axeSize = default(float);
		axeRange = default(float);
		swordSpeed = default(float);
		swordSize = default(float);
		swordImmunity = default(bool);
		fireImmunity = default(bool);
		swordRequirdLevel = default(int);
		shieldRequirdLevel = default(int);
		backRequirdLevel = default(int);
		fireRequirdLevel = default(int);
	}
}
