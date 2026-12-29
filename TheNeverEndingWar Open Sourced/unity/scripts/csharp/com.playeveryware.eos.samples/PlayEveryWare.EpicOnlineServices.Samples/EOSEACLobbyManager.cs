using System.Collections.Generic;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.AntiCheatClient;
using Epic.OnlineServices.AntiCheatCommon;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000016")]
public class EOSEACLobbyManager : IEOSSubManager
{
	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x10")]
	private EOSLobbyManager LobbyManager;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x18")]
	private EOSAntiCheatClientManager AntiCheatManager;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x20")]
	private string CurrentLobbyId;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x28")]
	private HashSet<ProductUserId> CurrentLobbyPeers;

	[Token(Token = "0x400004E")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<ProductUserId, int> OutgoingMessageCounters;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x38")]
	private Dictionary<ProductUserId, int> IncomingMessageCounters;

	[Token(Token = "0x600007C")]
	[Address(RVA = "0x1BF44F8", Offset = "0x1BF04F8", Length = "0x418")]
	public EOSEACLobbyManager()
	{
	}

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x1BF4B28", Offset = "0x1BF0B28", Length = "0x68")]
	private void OnClientIntegrityViolated(ref OnClientIntegrityViolatedCallbackInfo data)
	{
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x1BF4B90", Offset = "0x1BF0B90", Length = "0x20")]
	public bool IsAntiCheatAvailable()
	{
		return false;
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x1BF4BB0", Offset = "0x1BF0BB0", Length = "0x3D4")]
	private void OnMessageToPeer(ref OnMessageToClientCallbackInfo data)
	{
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x1BF5484", Offset = "0x1BF1484", Length = "0x4FC")]
	private void OnMemberUpdated(string LobbyId, ProductUserId MemberId)
	{
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x1BF5988", Offset = "0x1BF1988", Length = "0x330")]
	private void OnPeerActionRequired(ref OnClientActionRequiredCallbackInfo data)
	{
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x1BF62C4", Offset = "0x1BF22C4", Length = "0x5D0")]
	private void OnLobbyUpdated()
	{
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x1BF68B4", Offset = "0x1BF28B4", Length = "0x2E8")]
	private void OnLobbyChanged(object sender, EOSLobbyManager.LobbyChangeEventArgs args)
	{
	}
}
