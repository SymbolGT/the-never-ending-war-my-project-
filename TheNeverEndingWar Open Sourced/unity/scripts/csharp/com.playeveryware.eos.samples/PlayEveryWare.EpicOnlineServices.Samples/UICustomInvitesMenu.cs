using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000098")]
public class UICustomInvitesMenu : SampleMenuWithFriends
{
	[Header("Custom Invites UI")]
	[Token(Token = "0x400029B")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField PayloadInputField;

	[Token(Token = "0x400029C")]
	[FieldOffset(Offset = "0x40")]
	public Transform PendingInvitesParent;

	[Token(Token = "0x400029D")]
	[FieldOffset(Offset = "0x48")]
	public UICustomInviteEntry PendingInviteEntryPrefab;

	[Token(Token = "0x400029E")]
	[FieldOffset(Offset = "0x50")]
	public Text InviteLogText;

	[Tooltip("If true, EOS_CustomInvites_DisableRequestToJoin is called whenever this sample menu is shown.")]
	[Token(Token = "0x400029F")]
	[FieldOffset(Offset = "0x58")]
	public bool DisableRequestToJoinOnShow;

	[Token(Token = "0x40002A0")]
	[FieldOffset(Offset = "0x60")]
	private EOSCustomInvitesManager CustomInvitesManager;

	[Token(Token = "0x40002A1")]
	[FieldOffset(Offset = "0x68")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40002A2")]
	[FieldOffset(Offset = "0x70")]
	private List<UICustomInviteEntry> PendingInviteEntries;

	[Token(Token = "0x40002A3")]
	[FieldOffset(Offset = "0x78")]
	private bool PayloadSet;

	[Token(Token = "0x60003B6")]
	[Address(RVA = "0x1C36634", Offset = "0x1C32634", Length = "0x1C4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60003B7")]
	[Address(RVA = "0x1C367F8", Offset = "0x1C327F8", Length = "0x1A0")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60003B8")]
	[Address(RVA = "0x1C36998", Offset = "0x1C32998", Length = "0xCC")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x60003B9")]
	[Address(RVA = "0x1C36A64", Offset = "0x1C32A64", Length = "0x3A4")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x60003BA")]
	[Address(RVA = "0x1C36E08", Offset = "0x1C32E08", Length = "0x80")]
	private string GetSenderName(CustomInviteData InviteData)
	{
		return null;
	}

	[Token(Token = "0x60003BB")]
	[Address(RVA = "0x1C36E88", Offset = "0x1C32E88", Length = "0x1D8")]
	private void OnInviteReceived(CustomInviteData InviteData)
	{
	}

	[Token(Token = "0x60003BC")]
	[Address(RVA = "0x1C37060", Offset = "0x1C33060", Length = "0x160")]
	private void RemoveInviteEntry(CustomInviteData InviteData)
	{
	}

	[Token(Token = "0x60003BD")]
	[Address(RVA = "0x1C371C8", Offset = "0x1C331C8", Length = "0xC4")]
	private void OnInviteAccepted(CustomInviteData InviteData)
	{
	}

	[Token(Token = "0x60003BE")]
	[Address(RVA = "0x1C3728C", Offset = "0x1C3328C", Length = "0xC4")]
	private void OnInviteRejected(CustomInviteData InviteData)
	{
	}

	[Token(Token = "0x60003BF")]
	[Address(RVA = "0x1C37350", Offset = "0x1C33350", Length = "0xDC")]
	public void SetPayloadOnClick()
	{
	}

	[Token(Token = "0x60003C0")]
	[Address(RVA = "0x1C3742C", Offset = "0x1C3342C", Length = "0x100")]
	public void DisableRequestToJoinOnClick()
	{
	}

	[Token(Token = "0x60003C1")]
	[Address(RVA = "0x1C3752C", Offset = "0x1C3352C", Length = "0x5C")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x60003C2")]
	[Address(RVA = "0x1C37588", Offset = "0x1C33588", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		return null;
	}

	[Token(Token = "0x60003C3")]
	[Address(RVA = "0x1C375C8", Offset = "0x1C335C8", Length = "0x158")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x60003C4")]
	[Address(RVA = "0x1C37720", Offset = "0x1C33720", Length = "0xA0")]
	public UICustomInvitesMenu()
		: base(startsHidden: false)
	{
	}
}
