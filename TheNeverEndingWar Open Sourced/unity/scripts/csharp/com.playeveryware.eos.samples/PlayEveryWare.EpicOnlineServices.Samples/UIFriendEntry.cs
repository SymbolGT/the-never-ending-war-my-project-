using System;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009B")]
public class UIFriendEntry : MonoBehaviour
{
	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x20")]
	public Text Status;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x28")]
	public Text DisplayName;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x30")]
	public Button FriendInteractButton;

	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x38")]
	public Text FriendInteractButtonText;

	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x40")]
	private FriendData friendData;

	[Token(Token = "0x40002AC")]
	[FieldOffset(Offset = "0x48")]
	public Action<FriendData> FriendInteractOnClick;

	[Token(Token = "0x40002AD")]
	[FieldOffset(Offset = "0x50")]
	public Action<ProductUserId, string> ReportOnClick;

	[Token(Token = "0x60003CA")]
	[Address(RVA = "0x1C378AC", Offset = "0x1C338AC", Length = "0x48")]
	public void SetFriendData(FriendData data)
	{
	}

	[Token(Token = "0x60003CB")]
	[Address(RVA = "0x1C378F4", Offset = "0x1C338F4", Length = "0x30")]
	public void EnableFriendButton(bool enable = true)
	{
	}

	[Token(Token = "0x60003CC")]
	[Address(RVA = "0x1C37924", Offset = "0x1C33924", Length = "0x1C")]
	public void EnableFriendButtonInteraction(bool enable = true)
	{
	}

	[Token(Token = "0x60003CD")]
	[Address(RVA = "0x1C37940", Offset = "0x1C33940", Length = "0x20")]
	public void SetFriendbuttonText(string text)
	{
	}

	[Token(Token = "0x60003CE")]
	[Address(RVA = "0x1C37960", Offset = "0x1C33960", Length = "0xC4")]
	public void FriendInteractOnClickHandler()
	{
	}

	[Token(Token = "0x60003CF")]
	[Address(RVA = "0x1C37A24", Offset = "0x1C33A24", Length = "0x8")]
	public UIFriendEntry()
	{
	}
}
