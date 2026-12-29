using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200010F")]
public class LanguagePackInfo
{
	[JsonProperty("english_name")]
	[Preserve]
	[Token(Token = "0x17000068")]
	[field: Token(Token = "0x4000333")]
	[field: FieldOffset(Offset = "0x10")]
	public string EnglishName
	{
		[Token(Token = "0x6000456")]
		[Address(RVA = "0x2F94CF8", Offset = "0x2F90CF8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000457")]
		[Address(RVA = "0x2F94D00", Offset = "0x2F90D00", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("native_name")]
	[Preserve]
	[Token(Token = "0x17000069")]
	[field: Token(Token = "0x4000334")]
	[field: FieldOffset(Offset = "0x18")]
	public string NativeName
	{
		[Token(Token = "0x6000458")]
		[Address(RVA = "0x2F94D08", Offset = "0x2F90D08", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000459")]
		[Address(RVA = "0x2F94D10", Offset = "0x2F90D10", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("tag")]
	[Preserve]
	[Token(Token = "0x1700006A")]
	[field: Token(Token = "0x4000335")]
	[field: FieldOffset(Offset = "0x20")]
	public string Tag
	{
		[Token(Token = "0x600045A")]
		[Address(RVA = "0x2F94D18", Offset = "0x2F90D18", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600045B")]
		[Address(RVA = "0x2F94D20", Offset = "0x2F90D20", Length = "0x8")]
		set
		{
			object obj = this + 32;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600045C")]
	[Address(RVA = "0x2F94D28", Offset = "0x2F90D28", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600045D")]
	[Address(RVA = "0x2F94D84", Offset = "0x2F90D84", Length = "0x8")]
	public LanguagePackInfo()
	{
	}
}
