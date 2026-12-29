using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000A7")]
public class GroupPresenceOptions
{
	[JsonProperty("deeplink_message_override")]
	[Preserve]
	[Token(Token = "0x4000191")]
	[FieldOffset(Offset = "0x10")]
	public string DeeplinkMessageOverride;

	[JsonProperty("destination_api_name")]
	[Preserve]
	[Token(Token = "0x4000192")]
	[FieldOffset(Offset = "0x18")]
	public string DestinationApiName;

	[JsonProperty("is_joinable")]
	[Preserve]
	[Token(Token = "0x4000193")]
	[FieldOffset(Offset = "0x20")]
	public bool IsJoinable;

	[JsonProperty("lobby_session_id")]
	[Preserve]
	[Token(Token = "0x4000194")]
	[FieldOffset(Offset = "0x28")]
	public string LobbySessionId;

	[JsonProperty("match_session_id")]
	[Preserve]
	[Token(Token = "0x4000195")]
	[FieldOffset(Offset = "0x30")]
	public string MatchSessionId;

	[Token(Token = "0x600023C")]
	[Address(RVA = "0x2F7784C", Offset = "0x2F7384C", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x600023D")]
	[Address(RVA = "0x2F778A8", Offset = "0x2F738A8", Length = "0x88")]
	public GroupPresenceOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x600023E")]
	[Address(RVA = "0x2F77930", Offset = "0x2F73930", Length = "0x8")]
	public void SetDeeplinkMessageOverride(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x600023F")]
	[Address(RVA = "0x2F77938", Offset = "0x2F73938", Length = "0x8")]
	public void SetDestinationApiName(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000240")]
	[Address(RVA = "0x2F77940", Offset = "0x2F73940", Length = "0x8")]
	public void SetIsJoinable(bool value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000241")]
	[Address(RVA = "0x2F77948", Offset = "0x2F73948", Length = "0x8")]
	public void SetLobbySessionId(string value)
	{
	}

	[Preserve]
	[Token(Token = "0x6000242")]
	[Address(RVA = "0x2F77950", Offset = "0x2F73950", Length = "0x8")]
	public void SetMatchSessionId(string value)
	{
	}

	[Token(Token = "0x6000243")]
	[Address(RVA = "0x2F77958", Offset = "0x2F73958", Length = "0x14")]
	~GroupPresenceOptions()
	{
	}
}
