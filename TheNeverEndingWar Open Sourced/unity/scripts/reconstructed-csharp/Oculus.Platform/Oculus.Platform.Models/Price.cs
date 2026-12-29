using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000126")]
public class Price
{
	[JsonProperty("amount_in_hundredths")]
	[Preserve]
	[Token(Token = "0x170000A1")]
	[field: Token(Token = "0x400036E")]
	[field: FieldOffset(Offset = "0x10")]
	public uint AmountInHundredths
	{
		[Token(Token = "0x60004F1")]
		[Address(RVA = "0x2F958F8", Offset = "0x2F918F8", Length = "0x8")]
		get;
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x2F95900", Offset = "0x2F91900", Length = "0x8")]
		set;
	}

	[JsonProperty("currency")]
	[Preserve]
	[Token(Token = "0x170000A2")]
	[field: Token(Token = "0x400036F")]
	[field: FieldOffset(Offset = "0x18")]
	public string Currency
	{
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x2F95908", Offset = "0x2F91908", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x2F95910", Offset = "0x2F91910", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("formatted")]
	[Preserve]
	[Token(Token = "0x170000A3")]
	[field: Token(Token = "0x4000370")]
	[field: FieldOffset(Offset = "0x20")]
	public string Formatted
	{
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x2F95918", Offset = "0x2F91918", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x2F95920", Offset = "0x2F91920", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004F7")]
	[Address(RVA = "0x2F95928", Offset = "0x2F91928", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004F8")]
	[Address(RVA = "0x2F95984", Offset = "0x2F91984", Length = "0x8")]
	public Price()
	{
	}
}
