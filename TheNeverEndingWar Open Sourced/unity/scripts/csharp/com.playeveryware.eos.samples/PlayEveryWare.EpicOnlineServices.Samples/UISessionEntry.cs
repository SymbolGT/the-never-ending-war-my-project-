using System;
using Cpp2ILInjected;
using Epic.OnlineServices.Sessions;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B2")]
public class UISessionEntry : MonoBehaviour
{
	[Token(Token = "0x4000364")]
	[FieldOffset(Offset = "0x20")]
	public Text NameTxt;

	[Token(Token = "0x4000365")]
	[FieldOffset(Offset = "0x28")]
	public Text StatusTxt;

	[Token(Token = "0x4000366")]
	[FieldOffset(Offset = "0x30")]
	public Text PlayersTxt;

	[Token(Token = "0x4000367")]
	[FieldOffset(Offset = "0x38")]
	public Text LevelTxt;

	[Token(Token = "0x4000368")]
	[FieldOffset(Offset = "0x40")]
	public Text JIPTxt;

	[Token(Token = "0x4000369")]
	[FieldOffset(Offset = "0x48")]
	public Text PermissionTxt;

	[Token(Token = "0x400036A")]
	[FieldOffset(Offset = "0x50")]
	public Text InvitesTxt;

	[Token(Token = "0x400036B")]
	[FieldOffset(Offset = "0x58")]
	public Button JoinButton;

	[HideInInspector]
	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x60")]
	public SessionDetails JoinSessionDetails;

	[Token(Token = "0x400036E")]
	[FieldOffset(Offset = "0x70")]
	public Button StartButton;

	[Token(Token = "0x400036F")]
	[FieldOffset(Offset = "0x78")]
	public Button EndButton;

	[Token(Token = "0x4000370")]
	[FieldOffset(Offset = "0x80")]
	public Button ModifyButton;

	[Token(Token = "0x4000371")]
	[FieldOffset(Offset = "0x88")]
	public Button LeaveButton;

	[Token(Token = "0x4000372")]
	[FieldOffset(Offset = "0x90")]
	public Action<string> StartOnClick;

	[Token(Token = "0x4000373")]
	[FieldOffset(Offset = "0x98")]
	public Action<string> EndOnClick;

	[Token(Token = "0x4000374")]
	[FieldOffset(Offset = "0xA0")]
	public Action<string> ModifyOnClick;

	[Token(Token = "0x4000375")]
	[FieldOffset(Offset = "0xA8")]
	public Action<string> LeaveOnClick;

	[Token(Token = "0x4000376")]
	[FieldOffset(Offset = "0xB0")]
	public Action<SessionDetails> JoinOnClick;

	[Token(Token = "0x1700002E")]
	[field: Token(Token = "0x400036D")]
	[field: FieldOffset(Offset = "0x68")]
	public Session RepresentedSession
	{
		[Token(Token = "0x600049C")]
		[Address(RVA = "0x1C47EB0", Offset = "0x1C43EB0", Length = "0x8")]
		get;
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x1C47EB8", Offset = "0x1C43EB8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600049E")]
	[Address(RVA = "0x1C47EC0", Offset = "0x1C43EC0", Length = "0xCC")]
	public void OnlyEnableSearchResultButtons()
	{
	}

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x1C47F8C", Offset = "0x1C43F8C", Length = "0x13C")]
	public void EnableButtonsBySessionState(bool updating, OnlineSessionState state, bool isOwner)
	{
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x1C480C8", Offset = "0x1C440C8", Length = "0x90")]
	public void JoinOnClickHandler()
	{
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x1C48158", Offset = "0x1C44158", Length = "0xAC")]
	public void StartOnClickHandler()
	{
	}

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x1C48204", Offset = "0x1C44204", Length = "0xAC")]
	public void EndOnClickHandler()
	{
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x1C482B0", Offset = "0x1C442B0", Length = "0xAC")]
	public void ModOnClickHandler()
	{
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x1C4835C", Offset = "0x1C4435C", Length = "0xAC")]
	public void LeaveOnClickHandler()
	{
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x1C48408", Offset = "0x1C44408", Length = "0x600")]
	public void SetUIElementsFromSession(Session session, UISessionsMatchmakingMenu ui)
	{
	}

	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x1C48A08", Offset = "0x1C44A08", Length = "0xB8")]
	public void SetUIElementsFromSessionAndDetails(Session session, SessionDetails details, UISessionsMatchmakingMenu ui)
	{
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x1C48AC0", Offset = "0x1C44AC0", Length = "0x8")]
	public UISessionEntry()
	{
	}
}
