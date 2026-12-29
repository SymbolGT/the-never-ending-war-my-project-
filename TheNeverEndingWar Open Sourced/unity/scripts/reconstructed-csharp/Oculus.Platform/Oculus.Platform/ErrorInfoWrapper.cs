using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Preserve]
[Token(Token = "0x2000022")]
internal class ErrorInfoWrapper
{
	[JsonProperty("error")]
	[Preserve]
	[Token(Token = "0x1700000E")]
	[field: Token(Token = "0x400003A")]
	[field: FieldOffset(Offset = "0x10")]
	public ErrorInfo Error
	{
		[Token(Token = "0x6000085")]
		[Address(RVA = "0x2F655DC", Offset = "0x2F615DC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000086")]
		[Address(RVA = "0x2F655E4", Offset = "0x2F615E4", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x2F655EC", Offset = "0x2F615EC", Length = "0x8")]
	public ErrorInfoWrapper()
	{
	}
}
