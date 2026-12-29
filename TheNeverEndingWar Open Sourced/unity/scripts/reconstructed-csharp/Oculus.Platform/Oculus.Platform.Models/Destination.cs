using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000119")]
public class Destination
{
	[JsonProperty("api_name")]
	[Preserve]
	[Token(Token = "0x17000088")]
	[field: Token(Token = "0x4000353")]
	[field: FieldOffset(Offset = "0x10")]
	public string ApiName
	{
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0x2F9528C", Offset = "0x2F9128C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004A8")]
		[Address(RVA = "0x2F95294", Offset = "0x2F91294", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("deeplink_message")]
	[Preserve]
	[Token(Token = "0x17000089")]
	[field: Token(Token = "0x4000354")]
	[field: FieldOffset(Offset = "0x18")]
	public string DeeplinkMessage
	{
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0x2F9529C", Offset = "0x2F9129C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004AA")]
		[Address(RVA = "0x2F952A4", Offset = "0x2F912A4", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("display_name")]
	[Preserve]
	[Token(Token = "0x1700008A")]
	[field: Token(Token = "0x4000355")]
	[field: FieldOffset(Offset = "0x20")]
	public string DisplayName
	{
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x2F952AC", Offset = "0x2F912AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0x2F952B4", Offset = "0x2F912B4", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("shareable_uri")]
	[Preserve]
	[Token(Token = "0x1700008B")]
	[field: Token(Token = "0x4000356")]
	[field: FieldOffset(Offset = "0x28")]
	public string ShareableUri
	{
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0x2F952BC", Offset = "0x2F912BC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0x2F952C4", Offset = "0x2F912C4", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x2F952CC", Offset = "0x2F912CC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x2F95328", Offset = "0x2F91328", Length = "0x8")]
	public Destination()
	{
	}
}
