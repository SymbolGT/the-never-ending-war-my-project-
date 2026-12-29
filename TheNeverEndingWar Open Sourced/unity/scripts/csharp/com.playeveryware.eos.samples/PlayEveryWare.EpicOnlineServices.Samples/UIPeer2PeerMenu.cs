using Cpp2ILInjected;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000BB")]
public class UIPeer2PeerMenu : SampleMenuWithFriends
{
	[Header("Peer 2 Peer UI")]
	[Token(Token = "0x40003BA")]
	[FieldOffset(Offset = "0x38")]
	public GameObject ChatWindow;

	[Token(Token = "0x40003BB")]
	[FieldOffset(Offset = "0x40")]
	public Button CloseChatButton;

	[Token(Token = "0x40003BC")]
	[FieldOffset(Offset = "0x48")]
	public Text NATTypeText;

	[Token(Token = "0x40003BD")]
	[FieldOffset(Offset = "0x50")]
	public Text CurrentChatUserText;

	[Token(Token = "0x40003BE")]
	[FieldOffset(Offset = "0x58")]
	public GameObject ChatEntriesContentParent;

	[Token(Token = "0x40003BF")]
	[FieldOffset(Offset = "0x60")]
	public GameObject ChatEntryPrefab;

	[Token(Token = "0x40003C0")]
	[FieldOffset(Offset = "0x68")]
	public UIConsoleInputField ChatMessageInput;

	[Token(Token = "0x40003C1")]
	[FieldOffset(Offset = "0x70")]
	public UIConsoleInputField ProductUserIdInput;

	[Token(Token = "0x40003C2")]
	[FieldOffset(Offset = "0x78")]
	public UIPeer2PeerParticleController ParticleManager;

	[Token(Token = "0x40003C3")]
	[FieldOffset(Offset = "0x80")]
	private EOSPeer2PeerManager Peer2PeerManager;

	[Token(Token = "0x40003C4")]
	[FieldOffset(Offset = "0x88")]
	private EOSFriendsManager FriendsManager;

	[Token(Token = "0x40003C5")]
	[FieldOffset(Offset = "0x90")]
	private string currentChatDisplayName;

	[Token(Token = "0x40003C6")]
	[FieldOffset(Offset = "0x98")]
	private ProductUserId currentChatProductUserId;

	[Token(Token = "0x60004FA")]
	[Address(RVA = "0x1C4D5C8", Offset = "0x1C495C8", Length = "0x104")]
	private void Start()
	{
	}

	[Token(Token = "0x60004FB")]
	[Address(RVA = "0x1C4DA6C", Offset = "0x1C49A6C", Length = "0xB0")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x60004FC")]
	[Address(RVA = "0x1C4DB1C", Offset = "0x1C49B1C", Length = "0x4")]
	public void ChatMessageEndEdit(string arg0)
	{
	}

	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x1C4DD08", Offset = "0x1C49D08", Length = "0x67C")]
	protected override void Update()
	{
	}

	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x1C4E620", Offset = "0x1C4A620", Length = "0x48")]
	public override FriendInteractionState GetFriendInteractionState(FriendData friendData)
	{
		return FriendInteractionState.Hidden;
	}

	[Token(Token = "0x60004FF")]
	[Address(RVA = "0x1C4E668", Offset = "0x1C4A668", Length = "0x14")]
	public override void OnFriendInteractButtonClicked(FriendData friendData)
	{
	}

	[Token(Token = "0x6000500")]
	[Address(RVA = "0x1C4E838", Offset = "0x1C4A838", Length = "0x40")]
	public override string GetFriendInteractButtonText()
	{
		return null;
	}

	[Token(Token = "0x6000501")]
	[Address(RVA = "0x1C4E67C", Offset = "0x1C4A67C", Length = "0x1BC")]
	public void ChatButtonOnClick(EpicAccountId userId)
	{
	}

	[Token(Token = "0x6000502")]
	[Address(RVA = "0x1C4E384", Offset = "0x1C4A384", Length = "0x29C")]
	public void IncomingChat(ProductUserId productUserId)
	{
	}

	[Token(Token = "0x6000503")]
	[Address(RVA = "0x1C4D6CC", Offset = "0x1C496CC", Length = "0x3A0")]
	public void CloseChatOnClick()
	{
	}

	[Token(Token = "0x6000504")]
	[Address(RVA = "0x1C4E878", Offset = "0x1C4A878", Length = "0x138")]
	public void SetIdOnClick()
	{
	}

	[Token(Token = "0x6000505")]
	[Address(RVA = "0x1C4DB20", Offset = "0x1C49B20", Length = "0x1E8")]
	public void SendOnClick()
	{
	}

	[Token(Token = "0x6000506")]
	[Address(RVA = "0x1C4E9B0", Offset = "0x1C4A9B0", Length = "0x2E4")]
	protected override void ShowInternal()
	{
	}

	[Token(Token = "0x6000507")]
	[Address(RVA = "0x1C4EC94", Offset = "0x1C4AC94", Length = "0x24")]
	protected override void HideInternal()
	{
	}

	[Token(Token = "0x6000508")]
	[Address(RVA = "0x1C4ECB8", Offset = "0x1C4ACB8", Length = "0x140")]
	public void ParticlesOnClick()
	{
	}

	[Token(Token = "0x6000509")]
	[Address(RVA = "0x1C4EDF8", Offset = "0x1C4ADF8", Length = "0xC")]
	public UIPeer2PeerMenu()
		: base(startsHidden: false)
	{
	}
}
