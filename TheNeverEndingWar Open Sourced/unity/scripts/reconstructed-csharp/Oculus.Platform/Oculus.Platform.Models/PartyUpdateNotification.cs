using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200014A")]
public class PartyUpdateNotification
{
	[JsonProperty("action")]
	[JsonConverter(typeof(EnumDescriptionConverter<PartyUpdateAction>))]
	[Preserve]
	[Token(Token = "0x1700010A")]
	[field: Token(Token = "0x40003D9")]
	[field: FieldOffset(Offset = "0x10")]
	public PartyUpdateAction Action
	{
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x2F96E94", Offset = "0x2F92E94", Length = "0x8")]
		get;
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x2F96E9C", Offset = "0x2F92E9C", Length = "0x8")]
		set;
	}

	[JsonProperty("party_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700010B")]
	[field: Token(Token = "0x40003DA")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong PartyId
	{
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x2F96EA4", Offset = "0x2F92EA4", Length = "0x8")]
		get;
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x2F96EAC", Offset = "0x2F92EAC", Length = "0x8")]
		set;
	}

	[JsonProperty("sender_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700010C")]
	[field: Token(Token = "0x40003DB")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong SenderId
	{
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x2F96EB4", Offset = "0x2F92EB4", Length = "0x8")]
		get;
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x2F96EBC", Offset = "0x2F92EBC", Length = "0x8")]
		set;
	}

	[JsonProperty("update_timestamp")]
	[Preserve]
	[Token(Token = "0x1700010D")]
	[field: Token(Token = "0x40003DC")]
	[field: FieldOffset(Offset = "0x28")]
	public string UpdateTimestamp
	{
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x2F96EC4", Offset = "0x2F92EC4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x2F96ECC", Offset = "0x2F92ECC", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("user_alias")]
	[Preserve]
	[Token(Token = "0x1700010E")]
	[field: Token(Token = "0x40003DD")]
	[field: FieldOffset(Offset = "0x30")]
	public string UserAlias
	{
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x2F96ED4", Offset = "0x2F92ED4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x2F96EDC", Offset = "0x2F92EDC", Length = "0x8")]
		set
		{
			object obj = this + 48;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("user_id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x1700010F")]
	[field: Token(Token = "0x40003DE")]
	[field: FieldOffset(Offset = "0x38")]
	public ulong UserId
	{
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x2F96EE4", Offset = "0x2F92EE4", Length = "0x8")]
		get;
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x2F96EEC", Offset = "0x2F92EEC", Length = "0x8")]
		set;
	}

	[JsonProperty("user_name")]
	[Preserve]
	[Token(Token = "0x17000110")]
	[field: Token(Token = "0x40003DF")]
	[field: FieldOffset(Offset = "0x40")]
	public string UserName
	{
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x2F96EF4", Offset = "0x2F92EF4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x2F96EFC", Offset = "0x2F92EFC", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000614")]
	[Address(RVA = "0x2F96F04", Offset = "0x2F92F04", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000615")]
	[Address(RVA = "0x2F96F60", Offset = "0x2F92F60", Length = "0x8")]
	public PartyUpdateNotification()
	{
	}
}
