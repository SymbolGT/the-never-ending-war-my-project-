using Cpp2ILInjected;
using Oculus.Platform.Models;

namespace Oculus.Platform;

[Token(Token = "0x20000D2")]
public static class Parties
{
	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x2F85A3C", Offset = "0x2F81A3C", Length = "0x21C")]
	public static Request<PartyID> Create()
	{
		return null;
	}

	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x2F85C58", Offset = "0x2F81C58", Length = "0x2AC")]
	public static Request<PartyID> GatherInApplication(ulong partyId, ulong appId)
	{
		return null;
	}

	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x2F85F04", Offset = "0x2F81F04", Length = "0x274")]
	public static Request<Party> Get(ulong partyId)
	{
		return null;
	}

	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x2F86178", Offset = "0x2F82178", Length = "0x274")]
	public static Request<Party> GetCurrentForUser(ulong userId)
	{
		return null;
	}

	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x2F863EC", Offset = "0x2F823EC", Length = "0x2AC")]
	public static Request<PartyID> Invite(ulong partyId, ulong userId)
	{
		return null;
	}

	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x2F86698", Offset = "0x2F82698", Length = "0x274")]
	public static Request<PartyID> Join(ulong partyId)
	{
		return null;
	}

	[Token(Token = "0x60002F7")]
	[Address(RVA = "0x2F8690C", Offset = "0x2F8290C", Length = "0x258")]
	public static Request Leave(ulong partyId)
	{
		return null;
	}

	[Token(Token = "0x60002F8")]
	[Address(RVA = "0x2F86B64", Offset = "0x2F82B64", Length = "0x1D0")]
	public static void SetPartyUpdateNotificationCallback(Message<PartyUpdateNotification>.Callback callback)
	{
	}

	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x2F86D34", Offset = "0x2F82D34", Length = "0x21C")]
	public static Request<int> PluginGetSharedMemHandle()
	{
		return null;
	}

	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x2F86F50", Offset = "0x2F82F50", Length = "0x21C")]
	public static Request<VoipMuteState> PluginGetVoipMicrophoneMuted()
	{
		return null;
	}

	[Token(Token = "0x60002FB")]
	[Address(RVA = "0x2F8716C", Offset = "0x2F8316C", Length = "0x21C")]
	public static Request<bool> PluginGetVoipPassthrough()
	{
		return null;
	}

	[Token(Token = "0x60002FC")]
	[Address(RVA = "0x2F87388", Offset = "0x2F83388", Length = "0x21C")]
	public static Request<SystemVoipStatus> PluginGetVoipStatus()
	{
		return null;
	}
}
