using System;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000097")]
public class UICustomInviteEntry : MonoBehaviour
{
	[Token(Token = "0x4000296")]
	[FieldOffset(Offset = "0x20")]
	public Text SenderText;

	[Token(Token = "0x4000297")]
	[FieldOffset(Offset = "0x28")]
	public Text PayloadText;

	[Token(Token = "0x4000298")]
	[FieldOffset(Offset = "0x30")]
	private Action<Utf8String> OnAccept;

	[Token(Token = "0x4000299")]
	[FieldOffset(Offset = "0x38")]
	private Action<Utf8String> OnReject;

	[NonSerialized]
	[Token(Token = "0x400029A")]
	[FieldOffset(Offset = "0x40")]
	public Utf8String InviteId;

	[Token(Token = "0x60003B1")]
	[Address(RVA = "0x1C364F8", Offset = "0x1C324F8", Length = "0xC4")]
	public void SetInviteData(CustomInviteData InviteData, string SenderName)
	{
	}

	[Token(Token = "0x60003B2")]
	[Address(RVA = "0x1C365BC", Offset = "0x1C325BC", Length = "0x30")]
	public void SetCallbacks(Action<Utf8String> AcceptCallback, Action<Utf8String> RejectCallback)
	{
	}

	[Token(Token = "0x60003B3")]
	[Address(RVA = "0x1C365EC", Offset = "0x1C325EC", Length = "0x20")]
	public void OnAcceptButtonClicked()
	{
	}

	[Token(Token = "0x60003B4")]
	[Address(RVA = "0x1C3660C", Offset = "0x1C3260C", Length = "0x20")]
	public void OnRejectButtonClicked()
	{
	}

	[Token(Token = "0x60003B5")]
	[Address(RVA = "0x1C3662C", Offset = "0x1C3262C", Length = "0x8")]
	public UICustomInviteEntry()
	{
	}
}
