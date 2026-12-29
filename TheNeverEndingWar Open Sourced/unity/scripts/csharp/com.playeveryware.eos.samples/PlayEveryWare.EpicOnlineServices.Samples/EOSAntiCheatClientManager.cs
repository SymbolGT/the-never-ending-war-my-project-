using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatCommon;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000012")]
public class EOSAntiCheatClientManager : IEOSSubManager, IConnectInterfaceEventListener, IEOSOnConnectLogin, IEOSOnConnectLogout, IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout
{
	[Token(Token = "0x2000013")]
	public delegate void OnAntiCheatClientCallback(Result result);

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatClientInterface AntiCheatHandle;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x18")]
	private ConnectInterface ConnectHandle;

	[Token(Token = "0x4000038")]
	public const bool PeerToPeerMode = true;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x20")]
	private Epic.OnlineServices.Connect.IdToken? LocalUserIdToken;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x38")]
	private bool SessionActive;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x40")]
	private List<ProductUserId> RegisteredPeerList;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x48")]
	private Dictionary<ProductUserId, int> RegisteredPeerMapping;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x50")]
	private List<OnClientIntegrityViolatedCallback> ClientIntegrityViolatedCallbacks;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x58")]
	private List<OnMessageToPeerCallback> MessageToPeerCallbacks;

	[Token(Token = "0x400003F")]
	[FieldOffset(Offset = "0x60")]
	private List<OnPeerAuthStatusChangedCallback> PeerAuthStatusChangedCallbacks;

	[Token(Token = "0x4000040")]
	[FieldOffset(Offset = "0x68")]
	private List<OnPeerActionRequiredCallback> PeerActionRequiredCallbacks;

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x1BF0488", Offset = "0x1BEC488", Length = "0x5E4")]
	public EOSAntiCheatClientManager()
	{
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x1BF0CC0", Offset = "0x1BECCC0", Length = "0x10")]
	public bool IsAntiCheatAvailable()
	{
		return false;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x1BF0CD0", Offset = "0x1BECCD0", Length = "0x38")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x1BF0D08", Offset = "0x1BECD08", Length = "0x38")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x1BF0D40", Offset = "0x1BECD40", Length = "0xC")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x1BF0D4C", Offset = "0x1BECD4C", Length = "0xC")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x1BF0D58", Offset = "0x1BECD58", Length = "0x24C")]
	private void OnClientIntegrityViolated(ref OnClientIntegrityViolatedCallbackInfo data)
	{
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x1BF0FA4", Offset = "0x1BECFA4", Length = "0xB4")]
	public void AddNotifyClientIntegrityViolated(OnClientIntegrityViolatedCallback Callback)
	{
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x1BF1058", Offset = "0x1BED058", Length = "0x58")]
	public void RemoveNotifyClientIntegrityViolated(OnClientIntegrityViolatedCallback Callback)
	{
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x1BF10B0", Offset = "0x1BED0B0", Length = "0x178")]
	private void OnMessageToPeer(ref OnMessageToClientCallbackInfo data)
	{
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x1BF1228", Offset = "0x1BED228", Length = "0xB4")]
	public void AddNotifyToMessageToPeer(OnMessageToPeerCallback Callback)
	{
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x1BF12DC", Offset = "0x1BED2DC", Length = "0x58")]
	public void RemoveNotifyMessageToPeer(OnMessageToPeerCallback Callback)
	{
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1BF1334", Offset = "0x1BED334", Length = "0x168")]
	public void ReceiveMessageFromPeer(IntPtr PeerHandle, ArraySegment<byte> Data)
	{
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1BF149C", Offset = "0x1BED49C", Length = "0x27C")]
	private void OnPeerAuthStatusChanged(ref OnClientAuthStatusChangedCallbackInfo data)
	{
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1BF1718", Offset = "0x1BED718", Length = "0xB4")]
	public void AddNotifyPeerAuthStatusChanged(OnPeerAuthStatusChangedCallback Callback)
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1BF17CC", Offset = "0x1BED7CC", Length = "0x58")]
	public void RemoveNotifyPeerAuthStatusChanged(OnPeerAuthStatusChangedCallback Callback)
	{
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x1BF1824", Offset = "0x1BED824", Length = "0x178")]
	private void OnPeerActionRequired(ref OnClientActionRequiredCallbackInfo data)
	{
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x1BF199C", Offset = "0x1BED99C", Length = "0xB4")]
	public void AddNotifyPeerActionRequired(OnPeerActionRequiredCallback Callback)
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x1BF1A50", Offset = "0x1BEDA50", Length = "0x58")]
	public void RemoveNotifyPeerActionRequired(OnPeerActionRequiredCallback Callback)
	{
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1BF1AA8", Offset = "0x1BEDAA8", Length = "0x58")]
	public ProductUserId GetPeerId(IntPtr PeerHandle)
	{
		return null;
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1BF1B00", Offset = "0x1BEDB00", Length = "0x84")]
	public IntPtr GetPeerHandle(ProductUserId UserId)
	{
		return (IntPtr)0;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1BF1B84", Offset = "0x1BEDB84", Length = "0x24C")]
	public bool RegisterPeer(ProductUserId UserId)
	{
		return false;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1BF1DD0", Offset = "0x1BEDDD0", Length = "0x58")]
	public bool IsRegisteredPeer(ProductUserId UserId)
	{
		return false;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1BF1E28", Offset = "0x1BEDE28", Length = "0x240")]
	public bool UnregisterPeer(ProductUserId UserId)
	{
		return false;
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x1BF2068", Offset = "0x1BEE068", Length = "0x258")]
	public void BeginSession()
	{
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x1BF22C0", Offset = "0x1BEE2C0", Length = "0x1C4")]
	public void EndSession()
	{
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x1BF2484", Offset = "0x1BEE484", Length = "0x8")]
	public bool IsSessionActive()
	{
		return false;
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1BF0A6C", Offset = "0x1BECA6C", Length = "0x120")]
	private void GetLocalIdToken()
	{
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x1BF0B8C", Offset = "0x1BECB8C", Length = "0x134")]
	private void VerifyIdToken(Epic.OnlineServices.Connect.IdToken? Token)
	{
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x1BF248C", Offset = "0x1BEE48C", Length = "0x184")]
	private void OnVerifyIdTokenComplete(ref Epic.OnlineServices.Connect.VerifyIdTokenCallbackInfo data)
	{
	}
}
