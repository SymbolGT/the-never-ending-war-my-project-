using System;
using Cpp2ILInjected;
using Epic.OnlineServices.Lobby;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000A9")]
public class UISearchEntry : MonoBehaviour
{
	[Token(Token = "0x4000314")]
	[FieldOffset(Offset = "0x20")]
	public Text OwnerNameTxt;

	[Token(Token = "0x4000315")]
	[FieldOffset(Offset = "0x28")]
	public Text MembersTxt;

	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x30")]
	public Text LevelTxt;

	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x38")]
	public Button JoinButton;

	[HideInInspector]
	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x40")]
	public Action<Lobby, LobbyDetails> JoinButtonOnClick;

	[HideInInspector]
	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x48")]
	public string OwnerName;

	[HideInInspector]
	[Token(Token = "0x400031A")]
	[FieldOffset(Offset = "0x50")]
	public int Members;

	[HideInInspector]
	[Token(Token = "0x400031B")]
	[FieldOffset(Offset = "0x54")]
	public int MaxMembers;

	[HideInInspector]
	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0x58")]
	public string Level;

	[HideInInspector]
	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0x60")]
	public Lobby LobbyRef;

	[HideInInspector]
	[Token(Token = "0x400031E")]
	[FieldOffset(Offset = "0x68")]
	public LobbyDetails LobbyDetailsRef;

	[Token(Token = "0x6000432")]
	[Address(RVA = "0x1C41084", Offset = "0x1C3D084", Length = "0x10C")]
	public void UpdateUI()
	{
	}

	[Token(Token = "0x6000433")]
	[Address(RVA = "0x1C41190", Offset = "0x1C3D190", Length = "0x90")]
	public void SearchEntryJoinButtonOnClick()
	{
	}

	[Token(Token = "0x6000434")]
	[Address(RVA = "0x1C41220", Offset = "0x1C3D220", Length = "0x54")]
	public UISearchEntry()
	{
	}
}
