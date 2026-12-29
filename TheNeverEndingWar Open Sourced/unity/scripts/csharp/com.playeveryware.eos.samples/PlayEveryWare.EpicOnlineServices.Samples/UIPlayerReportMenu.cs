using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BF")]
public class UIPlayerReportMenu : SampleMenuWithFriends
{
	[Header("Reports")]
	[Token(Token = "0x40003CE")]
	[FieldOffset(Offset = "0x38")]
	public Text PlayerName;

	[Token(Token = "0x40003CF")]
	[FieldOffset(Offset = "0x40")]
	public Dropdown CategoryList;

	[Token(Token = "0x40003D0")]
	[FieldOffset(Offset = "0x48")]
	public InputField Message;

	[Header("Sanctions")]
	[Token(Token = "0x40003D1")]
	[FieldOffset(Offset = "0x50")]
	public GameObject SanctionsListContentParent;

	[Token(Token = "0x40003D2")]
	[FieldOffset(Offset = "0x58")]
	public GameObject UISanctionsEntryPrefab;

	[SerializeField]
	[Token(Token = "0x40003D3")]
	[FieldOffset(Offset = "0x60")]
	private Button logoutButton;

	[Token(Token = "0x40003D4")]
	[FieldOffset(Offset = "0x68")]
	private ProductUserId currentProductUserId;

	[Token(Token = "0x40003D5")]
	[FieldOffset(Offset = "0x70")]
	private EOSReportsManager ReportsManager;

	[Token(Token = "0x40003D6")]
	[FieldOffset(Offset = "0x78")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40003D7")]
	private const string DateFormat = "dd/MM/yyyy HH:mm";

	[Token(Token = "0x6000512")]
	[Address(RVA = "0x1C4F128", Offset = "0x1C4B128", Length = "0x180")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000513")]
	[Address(RVA = "0x1C4F2A8", Offset = "0x1C4B2A8", Length = "0x14C")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000514")]
	[Address(RVA = "0x1C4F3F4", Offset = "0x1C4B3F4", Length = "0x1E8")]
	public void ReportButtonOnClick(ProductUserId userId, string playerName)
	{
	}

	[Token(Token = "0x6000515")]
	[Address(RVA = "0x1C4F5E4", Offset = "0x1C4B5E4", Length = "0xE8")]
	public void PlayerSanctionsRefreshOnClick()
	{
	}

	[Token(Token = "0x6000516")]
	[Address(RVA = "0x1C4F6D4", Offset = "0x1C4B6D4", Length = "0x5B4")]
	private void QueryActivePlayerSanctionsCompleted(Result result, ProductUserId userId)
	{
	}

	[Token(Token = "0x6000517")]
	[Address(RVA = "0x1C4FC88", Offset = "0x1C4BC88", Length = "0x130")]
	private void CreateSanctionEntry(string timeText, string actionText)
	{
	}

	[Token(Token = "0x6000518")]
	[Address(RVA = "0x1C4FDB8", Offset = "0x1C4BDB8", Length = "0x1A8")]
	public void SubmitReportButtonOnClick()
	{
	}

	[Token(Token = "0x6000519")]
	[Address(RVA = "0x1C4FFF8", Offset = "0x1C4BFF8", Length = "0x4")]
	public void CancelButtonOnClick()
	{
	}

	[Token(Token = "0x600051A")]
	[Address(RVA = "0x1C4FFFC", Offset = "0x1C4BFFC", Length = "0x34")]
	private void HandleLogoutClicked()
	{
	}

	[Token(Token = "0x600051B")]
	[Address(RVA = "0x1C4FF60", Offset = "0x1C4BF60", Length = "0x98")]
	private void ResetPopUp()
	{
	}

	[Token(Token = "0x600051C")]
	[Address(RVA = "0x1C50030", Offset = "0x1C4C030", Length = "0x8")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x600051D")]
	[Address(RVA = "0x1C50038", Offset = "0x1C4C038", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		return null;
	}

	[Token(Token = "0x600051E")]
	[Address(RVA = "0x1C50078", Offset = "0x1C4C078", Length = "0x18")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x600051F")]
	[Address(RVA = "0x1C50090", Offset = "0x1C4C090", Length = "0x28")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x6000520")]
	[Address(RVA = "0x1C500B8", Offset = "0x1C4C0B8", Length = "0x4")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x6000521")]
	[Address(RVA = "0x1C500BC", Offset = "0x1C4C0BC", Length = "0xC")]
	public UIPlayerReportMenu()
		: base(startsHidden: false)
	{
	}
}
