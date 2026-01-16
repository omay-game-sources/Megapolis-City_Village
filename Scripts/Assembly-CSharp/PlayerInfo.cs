using System;
using UnityEngine;

public class PlayerInfo : IComparable<PlayerInfo>
{
	public string uid;

	public int tid;

	public int pid;

	public CharacterAnimator character;

	public bool isPlayer;

	public bool isBot;

	public string name;

	public string model;

	public int rank;

	public int kills;

	public int axeKills;

	public int swordKills;

	public int blocks;

	public int level;

	public int score;

	public int startTime;

	public bool isDead;

	public Vector3 pos;

	public PlayerInfo(int i)
	{
	}

	public void Reset(bool online)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public int CompareTo(PlayerInfo other)
	{
		return 0;
	}
}
