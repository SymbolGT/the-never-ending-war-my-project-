using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000134")]
public class Leaderboard
{
	[JsonProperty("api_name")]
	[Preserve]
	[Token(Token = "0x170000DA")]
	[field: Token(Token = "0x40003A7")]
	[field: FieldOffset(Offset = "0x10")]
	public string ApiName
	{
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x2F961B4", Offset = "0x2F921B4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x2F961BC", Offset = "0x2F921BC", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("destination")]
	[Preserve]
	[Token(Token = "0x170000DB")]
	[field: Token(Token = "0x40003A8")]
	[field: FieldOffset(Offset = "0x18")]
	public Destination DestinationOptional
	{
		[Token(Token = "0x600057E")]
		[Address(RVA = "0x2F961C4", Offset = "0x2F921C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x2F961CC", Offset = "0x2F921CC", Length = "0x8")]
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
	[Token(Token = "0x170000DC")]
	[field: Token(Token = "0x40003A9")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong ID
	{
		[Token(Token = "0x6000580")]
		[Address(RVA = "0x2F961D4", Offset = "0x2F921D4", Length = "0x8")]
		get;
		[Token(Token = "0x6000581")]
		[Address(RVA = "0x2F961DC", Offset = "0x2F921DC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0x2F961E4", Offset = "0x2F921E4", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000583")]
	[Address(RVA = "0x2F96240", Offset = "0x2F92240", Length = "0x8")]
	public Leaderboard()
	{
	}
}
