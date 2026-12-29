using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000B7")]
public class UIHighFrequencyPeer2PeerMenu : SampleMenuWithFriends
{
	[Header("Peer 2 Peer UI")]
	[Token(Token = "0x400039C")]
	[FieldOffset(Offset = "0x38")]
	public GameObject ChatWindow;

	[Token(Token = "0x400039D")]
	[FieldOffset(Offset = "0x40")]
	public Button CloseChatButton;

	[Token(Token = "0x400039E")]
	[FieldOffset(Offset = "0x48")]
	public Text NATTypeText;

	[Token(Token = "0x400039F")]
	[FieldOffset(Offset = "0x50")]
	public Text CurrentChatUserText;

	[Token(Token = "0x40003A0")]
	[FieldOffset(Offset = "0x58")]
	public GameObject ChatEntriesContentParent;

	[Token(Token = "0x40003A1")]
	[FieldOffset(Offset = "0x60")]
	public GameObject ChatEntryPrefab;

	[Token(Token = "0x40003A2")]
	[FieldOffset(Offset = "0x68")]
	public UIConsoleInputField ChatMessageInput;

	[Token(Token = "0x40003A3")]
	[FieldOffset(Offset = "0x70")]
	public UIConsoleInputField ProductUserIdInput;

	[Token(Token = "0x40003A4")]
	[FieldOffset(Offset = "0x78")]
	public UIPeer2PeerParticleController ParticleManager;

	[Token(Token = "0x40003A5")]
	[FieldOffset(Offset = "0x80")]
	private EOSHighFrequencyPeer2PeerManager Peer2PeerManager;

	[Token(Token = "0x40003A6")]
	[FieldOffset(Offset = "0x88")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40003A7")]
	[FieldOffset(Offset = "0x90")]
	private string currentChatDisplayName;

	[Token(Token = "0x40003A8")]
	[FieldOffset(Offset = "0x98")]
	private ProductUserId currentChatProductUserId;

	[Token(Token = "0x40003A9")]
	[FieldOffset(Offset = "0xA0")]
	private Camera uiCamera;

	[Token(Token = "0x60004D7")]
	[Address(RVA = "0x1C4BA40", Offset = "0x1C47A40", Length = "0x128")]
	private void Start()
	{
	}

	[Token(Token = "0x60004D8")]
	[Address(RVA = "0x1C4BB68", Offset = "0x1C47B68", Length = "0xB0")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60004D9")]
	[Address(RVA = "0x1C4BC18", Offset = "0x1C47C18", Length = "0x4")]
	public void ChatMessageEndEdit(string arg0)
	{
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x1C4BDE0", Offset = "0x1C47DE0", Length = "0xC8")]
	public void ToggleHighFrequencySending()
	{
	}

	[Token(Token = "0x60004DB")]
	[Address(RVA = "0x1C4BEA8", Offset = "0x1C47EA8", Length = "0xCC")]
	protected override void Update()
	{
	}

	[Token(Token = "0x60004DC")]
	[Address(RVA = "0x1C4C2C4", Offset = "0x1C482C4", Length = "0x48")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x60004DD")]
	[Address(RVA = "0x1C4C30C", Offset = "0x1C4830C", Length = "0x14")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x60004DE")]
	[Address(RVA = "0x1C4C4AC", Offset = "0x1C484AC", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		return null;
	}

	[Token(Token = "0x60004DF")]
	[Address(RVA = "0x1C4C4EC", Offset = "0x1C484EC", Length = "0x8")]
	public ProductUserId GetCurrentFriendId()
	{
		return null;
	}

	[Token(Token = "0x60004E0")]
	[Address(RVA = "0x1C4C320", Offset = "0x1C48320", Length = "0x18C")]
	public void ChatButtonOnClick(EpicAccountId userId)
	{
	}

	[Token(Token = "0x60004E1")]
	[Address(RVA = "0x1C4BF74", Offset = "0x1C47F74", Length = "0x268")]
	public void IncomingChat(ProductUserId productUserId)
	{
	}

	[Token(Token = "0x60004E2")]
	[Address(RVA = "0x1C4C5A4", Offset = "0x1C485A4", Length = "0x114")]
	public void SetIdOnClick()
	{
	}

	[Token(Token = "0x60004E3")]
	[Address(RVA = "0x1C4BC1C", Offset = "0x1C47C1C", Length = "0x1C4")]
	public void SendOnClick()
	{
	}

	[Token(Token = "0x60004E4")]
	[Address(RVA = "0x1C4C7AC", Offset = "0x1C487AC", Length = "0x2E4")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x60004E5")]
	[Address(RVA = "0x1C4CA90", Offset = "0x1C48A90", Length = "0x178")]
	public void SetRefreshRate(string hz)
	{
	}

	[Token(Token = "0x60004E6")]
	[Address(RVA = "0x1C4CC08", Offset = "0x1C48C08", Length = "0x194")]
	public void SetPacketSize(string mb)
	{
	}

	[Token(Token = "0x60004E7")]
	[Address(RVA = "0x1C4CD9C", Offset = "0x1C48D9C", Length = "0x14")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x60004E8")]
	[Address(RVA = "0x1C4C1DC", Offset = "0x1C481DC", Length = "0xE8")]
	public void ParticlesOnClick()
	{
	}

	[Token(Token = "0x60004E9")]
	[Address(RVA = "0x1C4C6B8", Offset = "0x1C486B8", Length = "0xF4")]
	private bool HasValidCurrentProductId()
	{
		return false;
	}

	[Token(Token = "0x60004EA")]
	[Address(RVA = "0x1C4C4F4", Offset = "0x1C484F4", Length = "0xB0")]
	private void ForceInitialHFPacket()
	{
	}

	[Token(Token = "0x60004EB")]
	[Address(RVA = "0x1C4CDB0", Offset = "0x1C48DB0", Length = "0xC")]
	public UIHighFrequencyPeer2PeerMenu()
		: base(startsHidden: false)
	{
	}
}
