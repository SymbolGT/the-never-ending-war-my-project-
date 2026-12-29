using System;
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
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x2F6CF5C", Offset = "0x2F68F5C", Length = "0x88")]
	public ApplicationOptions()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 24;
		obj3 = obj;
		// not recovered: Method not found @1833880
		object obj4 = this + 32;
		obj4 = obj;
		// not recovered: Method not found @1833880
		object obj5 = this + 40;
		obj5 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x2F6CFE4", Offset = "0x2F68FE4", Length = "0x8")]
	public void SetDeeplinkMessage(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x2F6CFEC", Offset = "0x2F68FEC", Length = "0x8")]
	public void SetDestinationApiName(string value)
	{
		object obj = this + 24;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x2F6CFF4", Offset = "0x2F68FF4", Length = "0x8")]
	public void SetLobbySessionId(string value)
	{
		object obj = this + 32;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x2F6CFFC", Offset = "0x2F68FFC", Length = "0x8")]
	public void SetMatchSessionId(string value)
	{
		object obj = this + 40;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Preserve]
	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x2F6D004", Offset = "0x2F69004", Length = "0x8")]
	public void SetRoomId(ulong value)
	{
		RoomId = value;
	}

	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x2F6D00C", Offset = "0x2F6900C", Length = "0x14")]
	~ApplicationOptions()
	{
		base.Finalize();
	}
}
