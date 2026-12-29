using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000A3")]
public class UILobbiesMenu : SampleMenuWithFriends
{
	[Header("Lobbies UI - Create Options")]
	[Token(Token = "0x40002D9")]
	[FieldOffset(Offset = "0x38")]
	public UIConsoleInputField BucketIdVal;

	[Token(Token = "0x40002DA")]
	[FieldOffset(Offset = "0x40")]
	public Dropdown MaxPlayersVal;

	[Token(Token = "0x40002DB")]
	[FieldOffset(Offset = "0x48")]
	public Dropdown LevelVal;

	[Token(Token = "0x40002DC")]
	[FieldOffset(Offset = "0x50")]
	public Dropdown PermissionVal;

	[Token(Token = "0x40002DD")]
	[FieldOffset(Offset = "0x58")]
	public Toggle AllowInvitesVal;

	[Token(Token = "0x40002DE")]
	[FieldOffset(Offset = "0x60")]
	public Toggle PresenceEnabledVal;

	[Token(Token = "0x40002DF")]
	[FieldOffset(Offset = "0x68")]
	public Toggle RTCVoiceRoomEnabledVal;

	[Token(Token = "0x40002E0")]
	[FieldOffset(Offset = "0x70")]
	public Toggle AntiCheatEnabledVal;

	[Token(Token = "0x40002E1")]
	[FieldOffset(Offset = "0x78")]
	public Button CreateLobbyButton;

	[Token(Token = "0x40002E2")]
	[FieldOffset(Offset = "0x80")]
	public Button LeaveLobbyButton;

	[Token(Token = "0x40002E3")]
	[FieldOffset(Offset = "0x88")]
	public Button ModifyLobbyButton;

	[Token(Token = "0x40002E4")]
	[FieldOffset(Offset = "0x90")]
	public Button AddMemberAttributeButton;

	[Token(Token = "0x40002E5")]
	[FieldOffset(Offset = "0x98")]
	public Button SearchLobbiesButton;

	[Header("Lobbies UI - Current Lobby")]
	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0xA0")]
	public GameObject CurrentLobbyPanel;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0xA8")]
	public Text LobbyIdVal;

	[Token(Token = "0x40002E8")]
	[FieldOffset(Offset = "0xB0")]
	public Text OwnerIdVal;

	[Header("Lobbies UI - Lobby Members")]
	[Token(Token = "0x40002E9")]
	[FieldOffset(Offset = "0xB8")]
	public GameObject UIMemberEntryPrefab;

	[Token(Token = "0x40002EA")]
	[FieldOffset(Offset = "0xC0")]
	public GameObject MemberContentParent;

	[Header("Lobbies UI - Search")]
	[Token(Token = "0x40002EB")]
	[FieldOffset(Offset = "0xC8")]
	public GameObject UILobbyEntryPrefab;

	[Token(Token = "0x40002EC")]
	[FieldOffset(Offset = "0xD0")]
	public GameObject SearchContentParent;

	[Token(Token = "0x40002ED")]
	[FieldOffset(Offset = "0xD8")]
	public GameObject LobbySearchUI;

	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0xE0")]
	public UIConsoleInputField SearchByBucketIdBox;

	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0xE8")]
	public UIConsoleInputField SearchByLevelBox;

	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0xF0")]
	public UIConsoleInputField SearchByLobbyIdBox;

	[Header("Lobbies UI - Invite PopUp")]
	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0xF8")]
	public GameObject UIInvitePanel;

	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x100")]
	public Text InviteFromVal;

	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x108")]
	public Text InviteLevelVal;

	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x110")]
	public Toggle InvitePresence;

	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x118")]
	private int lastMemberCount;

	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x120")]
	private ProductUserId currentLobbyOwnerCache;

	[Token(Token = "0x40002F7")]
	[FieldOffset(Offset = "0x128")]
	private bool lastCurrentLobbyIsValid;

	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x130")]
	private List<UIMemberEntry> UIMemberEntries;

	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0x138")]
	private EOSLobbyManager LobbyManager;

	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x140")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40002FB")]
	[FieldOffset(Offset = "0x148")]
	private EOSEACLobbyManager AntiCheatLobbyManager;

	[Token(Token = "0x40002FC")]
	private const bool ONANDROIDPLATFORM = true;

	[Token(Token = "0x60003FC")]
	[Address(RVA = "0x1C3BB0C", Offset = "0x1C37B0C", Length = "0x1E0")]
	protected override void OnEnable()
	{
	}

	[Token(Token = "0x60003FD")]
	[Address(RVA = "0x1C3BCEC", Offset = "0x1C37CEC", Length = "0x198")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60003FE")]
	[Address(RVA = "0x1C3BE84", Offset = "0x1C37E84", Length = "0x284")]
	private void Start()
	{
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x1C3C43C", Offset = "0x1C3843C", Length = "0x1C")]
	private void DisableInterferingUIForFriendsTab()
	{
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x1C3C458", Offset = "0x1C38458", Length = "0x1C")]
	private void EnableInterferingUIForFriendsTab()
	{
	}

	[Token(Token = "0x6000401")]
	[Address(RVA = "0x1C3C474", Offset = "0x1C38474", Length = "0x160")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0x1C3C5D4", Offset = "0x1C385D4", Length = "0x1C8")]
	private void OnMemberUpdate(string LobbyId, ProductUserId MemberId)
	{
	}

	[Token(Token = "0x6000403")]
	[Address(RVA = "0x1C3C79C", Offset = "0x1C3879C", Length = "0xBB8")]
	protected override void Update()
	{
	}

	[Token(Token = "0x6000404")]
	[Address(RVA = "0x1C3DC10", Offset = "0x1C39C10", Length = "0x4B0")]
	public void CreateNewLobbyButtonOnClick()
	{
	}

	[Token(Token = "0x6000405")]
	[Address(RVA = "0x1C3E0C0", Offset = "0x1C3A0C0", Length = "0x3E0")]
	public void ModifyLobbyButtonOnClick()
	{
	}

	[Token(Token = "0x6000406")]
	[Address(RVA = "0x1C3E4A0", Offset = "0x1C3A4A0", Length = "0x90")]
	public void LeaveLobbyButtonOnClick()
	{
	}

	[Token(Token = "0x6000407")]
	[Address(RVA = "0x1C3E530", Offset = "0x1C3A530", Length = "0xC0")]
	public void AddMemberAttributeOnClick()
	{
	}

	[Token(Token = "0x6000408")]
	[Address(RVA = "0x1C3E5F0", Offset = "0x1C3A5F0", Length = "0xAC")]
	public void JoinButtonOnClick(Lobby lobbyRef, LobbyDetails lobbyDetailsRef)
	{
	}

	[Token(Token = "0x6000409")]
	[Address(RVA = "0x1C3E69C", Offset = "0x1C3A69C", Length = "0xE4")]
	public void MuteButtonOnClick(ProductUserId productUserId)
	{
	}

	[Token(Token = "0x600040A")]
	[Address(RVA = "0x1C3E780", Offset = "0x1C3A780", Length = "0x1C")]
	public void KickButtonOnClick(ProductUserId productUserId)
	{
	}

	[Token(Token = "0x600040B")]
	[Address(RVA = "0x1C3E79C", Offset = "0x1C3A79C", Length = "0x1C")]
	public void PromoteButtonOnClick(ProductUserId productUserId)
	{
	}

	[Token(Token = "0x600040C")]
	[Address(RVA = "0x1C3E7B8", Offset = "0x1C3A7B8", Length = "0x1C")]
	public void EnablePressToTalkToggleOnClick(ProductUserId productUserId)
	{
	}

	[Token(Token = "0x600040D")]
	[Address(RVA = "0x1C3E7D4", Offset = "0x1C3A7D4", Length = "0xA4")]
	public void AcceptInviteButtonOnClick()
	{
	}

	[Token(Token = "0x600040E")]
	[Address(RVA = "0x1C3E878", Offset = "0x1C3A878", Length = "0x18")]
	public void DeclineInviteButtonOnClick()
	{
	}

	[Token(Token = "0x600040F")]
	[Address(RVA = "0x1C3E890", Offset = "0x1C3A890", Length = "0x14")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x6000410")]
	[Address(RVA = "0x1C3E9F4", Offset = "0x1C3A9F4", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		return null;
	}

	[Token(Token = "0x6000411")]
	[Address(RVA = "0x1C3EA34", Offset = "0x1C3AA34", Length = "0x130")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x6000412")]
	[Address(RVA = "0x1C3E8A4", Offset = "0x1C3A8A4", Length = "0x150")]
	public void LobbyInviteButtonOnClick(EpicAccountId userId)
	{
	}

	[Token(Token = "0x6000413")]
	[Address(RVA = "0x1C3EB64", Offset = "0x1C3AB64", Length = "0x24")]
	public bool IsCurrentLobbyValid()
	{
		return false;
	}

	[Token(Token = "0x6000414")]
	[Address(RVA = "0x1C3D354", Offset = "0x1C39354", Length = "0x39C")]
	private void UIOnLobbyUpdated(Result result)
	{
	}

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x1C3D6F0", Offset = "0x1C396F0", Length = "0x520")]
	private void UIOnLeaveLobby(Result result)
	{
	}

	[Token(Token = "0x6000416")]
	[Address(RVA = "0x1C3EB88", Offset = "0x1C3AB88", Length = "0xC8")]
	public void SearchByLevelAttributeEndEdit(string searchAttributeValue)
	{
	}

	[Token(Token = "0x6000417")]
	[Address(RVA = "0x1C3EC50", Offset = "0x1C3AC50", Length = "0xB0")]
	public void SearchByBucketAttributeEndEdit(string searchAttributeValue)
	{
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0x1C3ED00", Offset = "0x1C3AD00", Length = "0x98")]
	public void SearchByLobbyIdEndEdit(string searchString)
	{
	}

	[Token(Token = "0x6000419")]
	[Address(RVA = "0x1C3ED98", Offset = "0x1C3AD98", Length = "0xA80")]
	public void UIUpateSearchResults(Result result)
	{
	}

	[Token(Token = "0x600041A")]
	[Address(RVA = "0x1C3F818", Offset = "0x1C3B818", Length = "0x80")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x600041B")]
	[Address(RVA = "0x1C3F898", Offset = "0x1C3B898", Length = "0x14")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x600041C")]
	[Address(RVA = "0x1C3C108", Offset = "0x1C38108", Length = "0x334")]
	private void ClearSearchResults()
	{
	}

	[Token(Token = "0x600041D")]
	[Address(RVA = "0x1C3F8AC", Offset = "0x1C3B8AC", Length = "0x38")]
	public void ToggleDeafenSelf()
	{
	}

	[Token(Token = "0x600041E")]
	[Address(RVA = "0x1C3F8E4", Offset = "0x1C3B8E4", Length = "0x228")]
	public void OnSearchLobbiesButtonClick()
	{
	}

	[Token(Token = "0x600041F")]
	[Address(RVA = "0x1C3FB0C", Offset = "0x1C3BB0C", Length = "0x9C")]
	public UILobbiesMenu()
		: base(startsHidden: false)
	{
	}
}
