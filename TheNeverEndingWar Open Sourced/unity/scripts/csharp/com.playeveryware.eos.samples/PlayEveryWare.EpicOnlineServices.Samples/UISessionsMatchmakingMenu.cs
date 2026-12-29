using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Sessions;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B3")]
public class UISessionsMatchmakingMenu : SampleMenuWithFriends
{
	[Token(Token = "0x20000B4")]
	protected enum OwnSessionInvitationAbilityState
	{
		[Token(Token = "0x400038B")]
		NoSessionToInviteTo,
		[Token(Token = "0x400038C")]
		InvalidSessionToInviteTo,
		[Token(Token = "0x400038D")]
		ValidSessionToInviteTo
	}

	[Header("Sessions/Matchmaking UI - Create Options")]
	[Token(Token = "0x4000378")]
	[FieldOffset(Offset = "0x40")]
	public Text SessionNameVal;

	[Token(Token = "0x4000379")]
	[FieldOffset(Offset = "0x48")]
	public Dropdown MaxPlayersVal;

	[Token(Token = "0x400037A")]
	[FieldOffset(Offset = "0x50")]
	public Dropdown LevelVal;

	[Token(Token = "0x400037B")]
	[FieldOffset(Offset = "0x58")]
	public Dropdown PermissionVal;

	[Token(Token = "0x400037C")]
	[FieldOffset(Offset = "0x60")]
	public Toggle PresenceVal;

	[Token(Token = "0x400037D")]
	[FieldOffset(Offset = "0x68")]
	public Toggle JoinInProgressVal;

	[Token(Token = "0x400037E")]
	[FieldOffset(Offset = "0x70")]
	public Toggle InvitesAllowedVal;

	[Token(Token = "0x400037F")]
	[FieldOffset(Offset = "0x78")]
	public Toggle SanctionsVal;

	[Header("Sessions/Matchmaking UI - Session Members")]
	[Token(Token = "0x4000380")]
	[FieldOffset(Offset = "0x80")]
	public GameObject UISessionEntryPrefab;

	[Token(Token = "0x4000381")]
	[FieldOffset(Offset = "0x88")]
	public GameObject SessionContentParent;

	[Token(Token = "0x4000382")]
	[FieldOffset(Offset = "0x90")]
	public Text CurrentSessionsHeader;

	[Header("Sessions/Matchmaking UI - Search")]
	[Token(Token = "0x4000383")]
	[FieldOffset(Offset = "0x98")]
	public UIConsoleInputField SearchByLevelBox;

	[Token(Token = "0x4000384")]
	[FieldOffset(Offset = "0xA0")]
	private bool ShowSearchResults;

	[Header("Sessions/Matchmaking UI - Invite PopUp")]
	[Token(Token = "0x4000385")]
	[FieldOffset(Offset = "0xA8")]
	public GameObject UIInvitePanel;

	[Token(Token = "0x4000386")]
	[FieldOffset(Offset = "0xB0")]
	public Text InviteFromVal;

	[Token(Token = "0x4000387")]
	[FieldOffset(Offset = "0xB8")]
	public Toggle InvitePresence;

	[Token(Token = "0x4000388")]
	[FieldOffset(Offset = "0xC0")]
	private int previousFrameSessionCount;

	[Token(Token = "0x4000389")]
	[FieldOffset(Offset = "0xC4")]
	private int previousFrameResultCount;

	[Token(Token = "0x1700002F")]
	[field: Token(Token = "0x4000377")]
	[field: FieldOffset(Offset = "0x38")]
	protected OwnSessionInvitationAbilityState OwnInvitationState
	{
		[Token(Token = "0x60004A8")]
		[Address(RVA = "0x1C48AC8", Offset = "0x1C44AC8", Length = "0x8")]
		get;
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0x1C48AD0", Offset = "0x1C44AD0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000030")]
	private EOSSessionsManager GetEOSSessionsManager
	{
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x1C48AE4", Offset = "0x1C44AE4", Length = "0x74")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x1C48AD8", Offset = "0x1C44AD8", Length = "0xC")]
	public UISessionsMatchmakingMenu()
		: base(startsHidden: false)
	{
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x1C48B58", Offset = "0x1C44B58", Length = "0xE0")]
	protected override void OnEnable()
	{
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x1C48C38", Offset = "0x1C44C38", Length = "0x88")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x1C48CC0", Offset = "0x1C44CC0", Length = "0xE24")]
	protected override void Update()
	{
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x1C49AE4", Offset = "0x1C45AE4", Length = "0x298")]
	public void CreateNewSessionOnClick()
	{
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x1C49D7C", Offset = "0x1C45D7C", Length = "0x4")]
	private void UIOnSessionCreated(SessionsManagerCreateSessionCallbackInfo info)
	{
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x1C49D80", Offset = "0x1C45D80", Length = "0xA4")]
	public void JoinButtonOnClick(SessionDetails sessionHandle)
	{
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1C49E24", Offset = "0x1C45E24", Length = "0x10")]
	private void OnJoinSessionFinished(Result result)
	{
	}

	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x1C49E58", Offset = "0x1C45E58", Length = "0x24")]
	public void StartButtonOnClick(string sessionName)
	{
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x1C49E7C", Offset = "0x1C45E7C", Length = "0x24")]
	public void EndButtonOnClick(string sessionName)
	{
	}

	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x1C49EA0", Offset = "0x1C45EA0", Length = "0x26C")]
	public void ModifyButtonOnClick(string sessionName)
	{
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x1C4A10C", Offset = "0x1C4610C", Length = "0x8")]
	private void OnModifySessionCompleted()
	{
	}

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x1C4A114", Offset = "0x1C46114", Length = "0x28")]
	public void LeaveButtonOnClick(string sessionName)
	{
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x1C49E34", Offset = "0x1C45E34", Length = "0x24")]
	public void RefreshSearch()
	{
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x1C4A13C", Offset = "0x1C4613C", Length = "0x1D0")]
	public void SearchByLevelEndEdit(string searchPattern)
	{
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x1C4A30C", Offset = "0x1C4630C", Length = "0x44")]
	public void AcceptInviteButtonOnClick()
	{
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x1C4A350", Offset = "0x1C46350", Length = "0x1C")]
	public void DeclineInviteButtonOnClick()
	{
	}

	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1C4A36C", Offset = "0x1C4636C", Length = "0xFC")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x1C4A468", Offset = "0x1C46468", Length = "0xBC")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x1C4A524", Offset = "0x1C46524", Length = "0x3CC")]
	public bool TryGetExistingUISessionEntryById(string sessionId, out UISessionEntry entry)
	{
		entry = null;
		return false;
	}

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x1C4A8F0", Offset = "0x1C468F0", Length = "0x150")]
	public void OnSessionRefresh(Session session, SessionDetails details)
	{
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x1C4AA40", Offset = "0x1C46A40", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		return null;
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x1C4AA80", Offset = "0x1C46A80", Length = "0xD4")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x1C4AB54", Offset = "0x1C46B54", Length = "0x60")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x1C4ABB4", Offset = "0x1C46BB4", Length = "0x1D4")]
	public override void OnFriendStateChanged()
	{
	}

	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x1C4AD88", Offset = "0x1C46D88", Length = "0x20")]
	private void SetDirtyFlagAction()
	{
	}
}
