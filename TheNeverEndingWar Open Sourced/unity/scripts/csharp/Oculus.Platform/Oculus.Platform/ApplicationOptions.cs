using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x2000090")]
public class ApplicationOptions
{
	[JsonProperty("deeplink_message")]
	[Preserve]
	[Token(Token = "0x4000145")]
	[FieldOffset(Offset = "0x10")]
	public string DeeplinkMessage;

	[JsonProperty("destination_api_name")]
	[Preserve]
	[Token(Token = "0x4000146")]
	[FieldOffset(Offset = "0x18")]
	public string DestinationApiName;

	[JsonProperty("lobby_session_id")]
	[Preserve]
	[Token(Token = "0x4000147")]
	[FieldOffset(Offset = "0x20")]
	public string LobbySessionId;

	[JsonProperty("match_session_id")]
	[Preserve]
	[Token(Token = "0x4000148")]
	[FieldOffset(Offset = "0x28")]
	public string MatchSessionId;

	[JsonProperty("room_id")]
	[Preserve]
	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x30")]
	public ulong RoomId;

	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x2F6CF00", Offset = "0x2F68F00", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x2F6CF5C", Offset = "0x2F68F5C", Length = "0x88")]
	public ApplicationOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x2F6CFE4", Offset = "0x2F68FE4", Length = "0x8")]
	public void SetDeeplinkMessage(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x2F6CFEC", Offset = "0x2F68FEC", Length = "0x8")]
	public void SetDestinationApiName(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x2F6CFF4", Offset = "0x2F68FF4", Length = "0x8")]
	public void SetLobbySessionId(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x2F6CFFC", Offset = "0x2F68FFC", Length = "0x8")]
	public void SetMatchSessionId(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x2F6D004", Offset = "0x2F69004", Length = "0x8")]
	public void SetRoomId(ulong value)
	{
	}

	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x2F6D00C", Offset = "0x2F6900C", Length = "0x14")]
	~ApplicationOptions()
	{
	}
}
