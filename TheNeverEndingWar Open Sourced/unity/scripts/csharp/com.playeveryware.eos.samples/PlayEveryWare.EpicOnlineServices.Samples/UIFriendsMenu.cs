using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200009C")]
public class UIFriendsMenu : SampleMenu
{
	[Header("Friends UI")]
	[Token(Token = "0x40002AE")]
	[FieldOffset(Offset = "0x38")]
	public GameObject FriendsPanel;

	[Token(Token = "0x40002AF")]
	[FieldOffset(Offset = "0x40")]
	private bool collapsed;

	[Token(Token = "0x40002B0")]
	[FieldOffset(Offset = "0x48")]
	public GameObject FriendOverlayContent;

	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x50")]
	public UIConsoleInputField SearchFriendsInput;

	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x58")]
	public GameObject FriendsListContentParent;

	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x60")]
	public UIFriendEntry UIFriendEntryPrefab;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x68")]
	public bool CollapseOnStart;

	[Token(Token = "0x40002B5")]
	[FieldOffset(Offset = "0x70")]
	public GameObject[] ControllerUIObjects;

	[Token(Token = "0x40002B6")]
	[FieldOffset(Offset = "0x78")]
	public GameObject SelectedButtonOnClose;

	[Token(Token = "0x40002B7")]
	[FieldOffset(Offset = "0x80")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40002B8")]
	[FieldOffset(Offset = "0x88")]
	private bool isSearching;

	[Header("Friend Interaction Source (Optional)")]
	[Tooltip("UI for Lobbies, P2P Chat, Reports, etc.")]
	[Token(Token = "0x40002B9")]
	[FieldOffset(Offset = "0x90")]
	public SampleMenuWithFriends UIFriendInteractionSource;

	[Token(Token = "0x40002BA")]
	[FieldOffset(Offset = "0x98")]
	private float initialPanelAnchoredPosX;

	[Token(Token = "0x60003D0")]
	[Address(RVA = "0x1C37A2C", Offset = "0x1C33A2C", Length = "0xE8")]
	public void Start()
	{
	}

	[Token(Token = "0x60003D1")]
	[Address(RVA = "0x1C37C28", Offset = "0x1C33C28", Length = "0x84")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60003D2")]
	[Address(RVA = "0x1C37CAC", Offset = "0x1C33CAC", Length = "0x70")]
	public void SearchFriendsEndEdit(string searchString)
	{
	}

	[Token(Token = "0x60003D3")]
	[Address(RVA = "0x1C37DA8", Offset = "0x1C33DA8", Length = "0x8")]
	public void RefreshFriendUI()
	{
	}

	[Token(Token = "0x60003D4")]
	[Address(RVA = "0x1C37DB0", Offset = "0x1C33DB0", Length = "0x130")]
	protected override void Update()
	{
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x1C37D1C", Offset = "0x1C33D1C", Length = "0x8C")]
	private void RenderFriendsList(bool forceUpdate)
	{
	}

	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x1C37EF0", Offset = "0x1C33EF0", Length = "0x7C")]
	private void RenderSearchResults()
	{
	}

	[Token(Token = "0x60003D7")]
	[Address(RVA = "0x1C37F6C", Offset = "0x1C33F6C", Length = "0x858")]
	private void RefreshUIList(Dictionary<EpicAccountId, FriendData>.ValueCollection friendDataList)
	{
	}

	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x1C387C4", Offset = "0x1C347C4", Length = "0x18")]
	private void AddFriendButtonOnClick(EpicAccountId searchResultEntry)
	{
	}

	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x1C37EE0", Offset = "0x1C33EE0", Length = "0x10")]
	public void ToggleFriendsTab()
	{
	}

	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x1C37B14", Offset = "0x1C33B14", Length = "0x114")]
	public void CollapseFriendsTab()
	{
	}

	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x1C387DC", Offset = "0x1C347DC", Length = "0xD4")]
	public void ExpandFriendsTab()
	{
	}

	[Token(Token = "0x60003DC")]
	[Address(RVA = "0x1C388B0", Offset = "0x1C348B0", Length = "0x1F0")]
	public void FriendsOverlayOnClick()
	{
	}

	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x1C38AA0", Offset = "0x1C34AA0", Length = "0x1C")]
	public void RefreshFriendsOnClick()
	{
	}

	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x1C38ABC", Offset = "0x1C34ABC", Length = "0x80")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x1C38B3C", Offset = "0x1C34B3C", Length = "0x14")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x60003E0")]
	[Address(RVA = "0x1C38B50", Offset = "0x1C34B50", Length = "0x20")]
	public UIFriendsMenu()
		: base(startsHidden: false, requiresAuthentication: false)
	{
	}
}
