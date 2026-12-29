using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000113")]
public class ChallengeEntry
{
	[JsonProperty("display_score")]
	[Preserve]
	[Token(Token = "0x17000076")]
	[field: Token(Token = "0x4000341")]
	[field: FieldOffset(Offset = "0x10")]
	public string DisplayScore
	{
		[Token(Token = "0x6000479")]
		[Address(RVA = "0x2F94F4C", Offset = "0x2F90F4C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600047A")]
		[Address(RVA = "0x2F94F54", Offset = "0x2F90F54", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("extra_data_base64")]
	[Preserve]
	[Token(Token = "0x17000077")]
	[field: Token(Token = "0x4000342")]
	[field: FieldOffset(Offset = "0x18")]
	public byte[] ExtraData
	{
		[Token(Token = "0x600047B")]
		[Address(RVA = "0x2F94F5C", Offset = "0x2F90F5C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600047C")]
		[Address(RVA = "0x2F94F64", Offset = "0x2F90F64", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x17000078")]
	[field: Token(Token = "0x4000343")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong ID
	{
		[Token(Token = "0x600047D")]
		[Address(RVA = "0x2F94F6C", Offset = "0x2F90F6C", Length = "0x8")]
		get;
		[Token(Token = "0x600047E")]
		[Address(RVA = "0x2F94F74", Offset = "0x2F90F74", Length = "0x8")]
		set;
	}

	[JsonProperty("rank")]
	[Preserve]
	[Token(Token = "0x17000079")]
	[field: Token(Token = "0x4000344")]
	[field: FieldOffset(Offset = "0x28")]
	public int Rank
	{
		[Token(Token = "0x600047F")]
		[Address(RVA = "0x2F94F7C", Offset = "0x2F90F7C", Length = "0x8")]
		get;
		[Token(Token = "0x6000480")]
		[Address(RVA = "0x2F94F84", Offset = "0x2F90F84", Length = "0x8")]
		set;
	}

	[JsonProperty("score")]
	[Preserve]
	[Token(Token = "0x1700007A")]
	[field: Token(Token = "0x4000345")]
	[field: FieldOffset(Offset = "0x30")]
	public long Score
	{
		[Token(Token = "0x6000481")]
		[Address(RVA = "0x2F94F8C", Offset = "0x2F90F8C", Length = "0x8")]
		get;
		[Token(Token = "0x6000482")]
		[Address(RVA = "0x2F94F94", Offset = "0x2F90F94", Length = "0x8")]
		set;
	}

	[JsonProperty("timestamp")]
	[JsonConverter(typeof(UnixDateTimeConverter))]
	[Preserve]
	[Token(Token = "0x1700007B")]
	[field: Token(Token = "0x4000346")]
	[field: FieldOffset(Offset = "0x38")]
	public DateTime Timestamp
	{
		[Token(Token = "0x6000483")]
		[Address(RVA = "0x2F94F9C", Offset = "0x2F90F9C", Length = "0x8")]
		get;
		[Token(Token = "0x6000484")]
		[Address(RVA = "0x2F94FA4", Offset = "0x2F90FA4", Length = "0x8")]
		set;
	}

	[JsonProperty("user")]
	[Preserve]
	[Token(Token = "0x1700007C")]
	[field: Token(Token = "0x4000347")]
	[field: FieldOffset(Offset = "0x40")]
	public User User
	{
		[Token(Token = "0x6000485")]
		[Address(RVA = "0x2F94FAC", Offset = "0x2F90FAC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000486")]
		[Address(RVA = "0x2F94FB4", Offset = "0x2F90FB4", Length = "0x8")]
		set
		{
			object obj = this + 64;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000487")]
	[Address(RVA = "0x2F94FBC", Offset = "0x2F90FBC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000488")]
	[Address(RVA = "0x2F95018", Offset = "0x2F91018", Length = "0x8")]
	public ChallengeEntry()
	{
	}
}
