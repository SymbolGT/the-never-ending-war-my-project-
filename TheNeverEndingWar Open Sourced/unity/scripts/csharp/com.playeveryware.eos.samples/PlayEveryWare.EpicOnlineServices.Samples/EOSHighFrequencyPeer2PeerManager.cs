using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200001D")]
public class EOSHighFrequencyPeer2PeerManager : IEOSSubManager
{
	[Token(Token = "0x400006F")]
	[FieldOffset(Offset = "0x10")]
	private P2PInterface P2PHandle;

	[Token(Token = "0x4000070")]
	[FieldOffset(Offset = "0x18")]
	private ulong ConnectionNotificationId;

	[Token(Token = "0x4000071")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache;

	[Token(Token = "0x4000072")]
	[FieldOffset(Offset = "0x28")]
	private bool ChatDataCacheDirty;

	[Token(Token = "0x4000073")]
	[FieldOffset(Offset = "0x30")]
	public UIPeer2PeerParticleController ParticleController;

	[Token(Token = "0x4000074")]
	[FieldOffset(Offset = "0x38")]
	public Transform parent;

	[Token(Token = "0x4000075")]
	[FieldOffset(Offset = "0x40")]
	public UIHighFrequencyPeer2PeerMenu owner;

	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0x48")]
	public float packetSizeMB;

	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0x4C")]
	public int refreshRate;

	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0x50")]
	private float timer;

	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0x54")]
	public bool sendActive;

	[Token(Token = "0x400007A")]
	[FieldOffset(Offset = "0x58")]
	private List<float> dataDump;

	[Token(Token = "0x400007B")]
	private const string CoordinateMessagePrefix = "m";

	[Token(Token = "0x60000B8")]
	[Address(RVA = "0x1BFBC3C", Offset = "0x1BF7C3C", Length = "0x130")]
	public EOSHighFrequencyPeer2PeerManager()
	{
	}

	[Token(Token = "0x60000B9")]
	[Address(RVA = "0x1BFBD6C", Offset = "0x1BF7D6C", Length = "0x13C")]
	public void updatePacketSize()
	{
	}

	[Token(Token = "0x60000BA")]
	[Address(RVA = "0x1BFBEA8", Offset = "0x1BF7EA8", Length = "0x5C")]
	public void P2PUpdate()
	{
	}

	[Token(Token = "0x60000BB")]
	[Address(RVA = "0x1BFBF04", Offset = "0x1BF7F04", Length = "0x48")]
	private void SendMessageHF()
	{
	}

	[Token(Token = "0x60000BC")]
	[Address(RVA = "0x1BFC424", Offset = "0x1BF8424", Length = "0x28")]
	public bool GetChatDataCache(out Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache)
	{
		ChatDataCache = null;
		return false;
	}

	[Token(Token = "0x60000BD")]
	[Address(RVA = "0x1BFC44C", Offset = "0x1BF844C", Length = "0xA0")]
	private void RefreshNATType()
	{
	}

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x1BFC4EC", Offset = "0x1BF84EC", Length = "0x14C")]
	public NATType GetNATType()
	{
		return NATType.Unknown;
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x1BFC638", Offset = "0x1BF8638", Length = "0x18")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x1BFC888", Offset = "0x1BF8888", Length = "0x4")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x1BFC8BC", Offset = "0x1BF88BC", Length = "0x164")]
	private void OnRefreshNATTypeFinished(ref OnQueryNATTypeCompleteInfo data)
	{
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x1BFBF4C", Offset = "0x1BF7F4C", Length = "0x4D8")]
	public void SendMessage(ProductUserId friendId, string message)
	{
	}

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x1BFCA20", Offset = "0x1BF8A20", Length = "0x6F4")]
	public ProductUserId HandleReceivedMessages()
	{
		return null;
	}

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x1BFC650", Offset = "0x1BF8650", Length = "0x238")]
	private void SubscribeToConnectionRequest()
	{
	}

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x1BFC88C", Offset = "0x1BF888C", Length = "0x30")]
	private void UnsubscribeFromConnectionRequests()
	{
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x1BFD258", Offset = "0x1BF9258", Length = "0x3E8")]
	private void OnIncomingConnectionRequest(ref OnIncomingConnectionRequestInfo data)
	{
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x1BFD640", Offset = "0x1BF9640", Length = "0xDC")]
	public static string SerializeCoordinatePacket(float x, float y)
	{
		return null;
	}

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x1BFD114", Offset = "0x1BF9114", Length = "0x144")]
	public static bool TryDeserializeCoordinatePacket(string packet, out float x, out float y)
	{
		x = default;
		y = default;
		return false;
	}
}
