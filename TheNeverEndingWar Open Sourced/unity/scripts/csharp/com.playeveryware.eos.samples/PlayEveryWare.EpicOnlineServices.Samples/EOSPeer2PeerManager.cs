using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000035")]
public class EOSPeer2PeerManager : IEOSSubManager
{
	[Token(Token = "0x2000036")]
	private enum PeerConnectionAppState
	{
		[Token(Token = "0x40000FE")]
		NotConnected,
		[Token(Token = "0x40000FF")]
		IceConnected,
		[Token(Token = "0x4000100")]
		HandshakePending,
		[Token(Token = "0x4000101")]
		FullyConnected
	}

	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x10")]
	private P2PInterface P2PHandle;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x18")]
	private ulong ConnectionNotificationId;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x20")]
	private ulong ConnectionEstablishedNotificationId;

	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x28")]
	private ulong ConnectionInterruptedNotificationId;

	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache;

	[Token(Token = "0x40000F6")]
	[FieldOffset(Offset = "0x38")]
	private bool ChatDataCacheDirty;

	[Token(Token = "0x40000F7")]
	[FieldOffset(Offset = "0x40")]
	public UIPeer2PeerParticleController ParticleController;

	[Token(Token = "0x40000F8")]
	[FieldOffset(Offset = "0x48")]
	public Transform parent;

	[Token(Token = "0x40000F9")]
	[FieldOffset(Offset = "0x50")]
	private Dictionary<ProductUserId, PeerConnectionAppState> connectionStates;

	[Token(Token = "0x40000FA")]
	[FieldOffset(Offset = "0x58")]
	private string Request;

	[Token(Token = "0x40000FB")]
	[FieldOffset(Offset = "0x60")]
	private string Acknowledgement;

	[Token(Token = "0x40000FC")]
	[FieldOffset(Offset = "0x68")]
	private string Ping;

	[Token(Token = "0x600016E")]
	[Address(RVA = "0x1C0CEFC", Offset = "0x1C08EFC", Length = "0x1F0")]
	public EOSPeer2PeerManager()
	{
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x1C0D0EC", Offset = "0x1C090EC", Length = "0x28")]
	public bool GetChatDataCache(out Dictionary<ProductUserId, ChatWithFriendData> ChatDataCache)
	{
		ChatDataCache = null;
		return false;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x1C0D114", Offset = "0x1C09114", Length = "0x274")]
	public void Initialize()
	{
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x1C0D5C0", Offset = "0x1C095C0", Length = "0xA0")]
	private void RefreshNATType()
	{
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0x1C0D660", Offset = "0x1C09660", Length = "0x14C")]
	public NATType GetNATType()
	{
		return NATType.Unknown;
	}

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x1C0D7AC", Offset = "0x1C097AC", Length = "0x18")]
	public void OnLoggedIn()
	{
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x1C0D7C4", Offset = "0x1C097C4", Length = "0x50")]
	public void OnLoggedOut()
	{
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x1C0D844", Offset = "0x1C09844", Length = "0x164")]
	private void OnRefreshNATTypeFinished(ref OnQueryNATTypeCompleteInfo data)
	{
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x1C0D9A8", Offset = "0x1C099A8", Length = "0x860")]
	public void SendMessage(ProductUserId friendId, messageData message)
	{
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x1C0E208", Offset = "0x1C0A208", Length = "0x8F4")]
	public ProductUserId HandleReceivedMessages()
	{
		return null;
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x1C0D388", Offset = "0x1C09388", Length = "0x238")]
	private void SubscribeToConnectionRequest()
	{
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x1C0D814", Offset = "0x1C09814", Length = "0x30")]
	private void UnsubscribeFromConnectionRequests()
	{
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x1C0EB54", Offset = "0x1C0AB54", Length = "0x3F4")]
	private void OnIncomingConnectionRequest(ref OnIncomingConnectionRequestInfo data)
	{
	}

	[Token(Token = "0x600017B")]
	[Address(RVA = "0x1C0EF48", Offset = "0x1C0AF48", Length = "0x88")]
	private void SendHandshakeRequest(ProductUserId remoteUserId)
	{
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x1C0EAFC", Offset = "0x1C0AAFC", Length = "0x58")]
	private void SendHandshakeAck(ProductUserId remoteUserId)
	{
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x1C0EFD0", Offset = "0x1C0AFD0", Length = "0x2B4")]
	private void SendRaw(ProductUserId remoteUserId, string rawMessage)
	{
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x1C0F284", Offset = "0x1C0B284", Length = "0x1AC")]
	private void OnPeerConnectionEstablished(ref OnPeerConnectionEstablishedInfo info)
	{
	}

	[Token(Token = "0x600017F")]
	[Address(RVA = "0x1C0F430", Offset = "0x1C0B430", Length = "0x24C")]
	private void OnPeerConnectionInterrupted(ref OnPeerConnectionInterruptedInfo info)
	{
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x1C0F67C", Offset = "0x1C0B67C", Length = "0x74")]
	public void SendTrigger(ProductUserId peerId)
	{
	}
}
