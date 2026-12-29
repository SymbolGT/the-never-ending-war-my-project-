using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000131")]
public class Position
{
	[JsonProperty("x")]
	[Preserve]
	[Token(Token = "0x170000CA")]
	[field: Token(Token = "0x4000397")]
	[field: FieldOffset(Offset = "0x10")]
	public float X
	{
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x2F95F88", Offset = "0x2F91F88", Length = "0x8")]
		get;
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x2F95F90", Offset = "0x2F91F90", Length = "0x8")]
		set;
	}

	[JsonProperty("y")]
	[Preserve]
	[Token(Token = "0x170000CB")]
	[field: Token(Token = "0x4000398")]
	[field: FieldOffset(Offset = "0x14")]
	public float Y
	{
		[Token(Token = "0x6000558")]
		[Address(RVA = "0x2F95F98", Offset = "0x2F91F98", Length = "0x8")]
		get;
		[Token(Token = "0x6000559")]
		[Address(RVA = "0x2F95FA0", Offset = "0x2F91FA0", Length = "0x8")]
		set;
	}

	[JsonProperty("z")]
	[Preserve]
	[Token(Token = "0x170000CC")]
	[field: Token(Token = "0x4000399")]
	[field: FieldOffset(Offset = "0x18")]
	public float Z
	{
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x2F95FA8", Offset = "0x2F91FA8", Length = "0x8")]
		get;
		[Token(Token = "0x600055B")]
		[Address(RVA = "0x2F95FB0", Offset = "0x2F91FB0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600055C")]
	[Address(RVA = "0x2F95FB8", Offset = "0x2F91FB8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600055D")]
	[Address(RVA = "0x2F96014", Offset = "0x2F92014", Length = "0x8")]
	public Position()
	{
	}
}
