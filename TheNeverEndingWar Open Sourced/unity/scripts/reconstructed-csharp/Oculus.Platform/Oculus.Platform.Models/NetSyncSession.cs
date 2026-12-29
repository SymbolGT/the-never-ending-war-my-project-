using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000142")]
public class NetSyncSession
{
	[JsonProperty("connection_id")]
	[Preserve]
	[Token(Token = "0x170000FB")]
	[field: Token(Token = "0x40003CA")]
	[field: FieldOffset(Offset = "0x10")]
	public long ConnectionId
	{
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x2F96ABC", Offset = "0x2F92ABC", Length = "0x8")]
		get;
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x2F96AC4", Offset = "0x2F92AC4", Length = "0x8")]
		set;
	}

	[JsonProperty("muted")]
	[Preserve]
	[Token(Token = "0x170000FC")]
	[field: Token(Token = "0x40003CB")]
	[field: FieldOffset(Offset = "0x18")]
	public bool Muted
	{
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0x2F96ACC", Offset = "0x2F92ACC", Length = "0x8")]
		get;
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x2F96AD4", Offset = "0x2F92AD4", Length = "0x8")]
		set;
	}

	[JsonProperty("session_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x170000FD")]
	[field: Token(Token = "0x40003CC")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong SessionId
	{
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x2F96ADC", Offset = "0x2F92ADC", Length = "0x8")]
		get;
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0x2F96AE4", Offset = "0x2F92AE4", Length = "0x8")]
		set;
	}

	[JsonProperty("user_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x170000FE")]
	[field: Token(Token = "0x40003CD")]
	[field: FieldOffset(Offset = "0x28")]
	public ulong UserId
	{
		[Token(Token = "0x60005E0")]
		[Address(RVA = "0x2F96AEC", Offset = "0x2F92AEC", Length = "0x8")]
		get;
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x2F96AF4", Offset = "0x2F92AF4", Length = "0x8")]
		set;
	}

	[JsonProperty("voip_group")]
	[Preserve]
	[Token(Token = "0x170000FF")]
	[field: Token(Token = "0x40003CE")]
	[field: FieldOffset(Offset = "0x30")]
	public string VoipGroup
	{
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x2F96AFC", Offset = "0x2F92AFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x2F96B04", Offset = "0x2F92B04", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60005E4")]
	[Address(RVA = "0x2F96B0C", Offset = "0x2F92B0C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x2F96B68", Offset = "0x2F92B68", Length = "0x8")]
	public NetSyncSession()
	{
	}
}
