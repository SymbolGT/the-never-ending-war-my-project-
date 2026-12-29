using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000141")]
public class NetSyncConnection
{
	[JsonProperty("connection_id")]
	[Preserve]
	[Token(Token = "0x170000F6")]
	[field: Token(Token = "0x40003C5")]
	[field: FieldOffset(Offset = "0x10")]
	public long ConnectionId
	{
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0x2F96A08", Offset = "0x2F92A08", Length = "0x8")]
		get;
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x2F96A10", Offset = "0x2F92A10", Length = "0x8")]
		set;
	}

	[JsonProperty("disconnect_reason")]
	[Preserve]
	[Token(Token = "0x170000F7")]
	[field: Token(Token = "0x40003C6")]
	[field: FieldOffset(Offset = "0x18")]
	public NetSyncDisconnectReason DisconnectReason
	{
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x2F96A18", Offset = "0x2F92A18", Length = "0x8")]
		get;
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x2F96A20", Offset = "0x2F92A20", Length = "0x8")]
		set;
	}

	[JsonProperty("session_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x170000F8")]
	[field: Token(Token = "0x40003C7")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong SessionId
	{
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x2F96A28", Offset = "0x2F92A28", Length = "0x8")]
		get;
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0x2F96A30", Offset = "0x2F92A30", Length = "0x8")]
		set;
	}

	[JsonProperty("status")]
	[JsonConverter(typeof(EnumDescriptionConverter<NetSyncConnectionStatus>))]
	[Preserve]
	[Token(Token = "0x170000F9")]
	[field: Token(Token = "0x40003C8")]
	[field: FieldOffset(Offset = "0x28")]
	public NetSyncConnectionStatus Status
	{
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0x2F96A38", Offset = "0x2F92A38", Length = "0x8")]
		get;
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0x2F96A40", Offset = "0x2F92A40", Length = "0x8")]
		set;
	}

	[JsonProperty("zone_id")]
	[Preserve]
	[Token(Token = "0x170000FA")]
	[field: Token(Token = "0x40003C9")]
	[field: FieldOffset(Offset = "0x30")]
	public string ZoneId
	{
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0x2F96A48", Offset = "0x2F92A48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005D7")]
		[Address(RVA = "0x2F96A50", Offset = "0x2F92A50", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005D8")]
	[Address(RVA = "0x2F96A58", Offset = "0x2F92A58", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005D9")]
	[Address(RVA = "0x2F96AB4", Offset = "0x2F92AB4", Length = "0x8")]
	public NetSyncConnection()
	{
	}
}
