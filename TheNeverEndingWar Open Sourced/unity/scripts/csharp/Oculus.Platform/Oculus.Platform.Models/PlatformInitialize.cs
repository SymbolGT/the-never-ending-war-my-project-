using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x20000FB")]
public class PlatformInitialize
{
	[JsonProperty("Result")]
	[Preserve]
	[Token(Token = "0x17000028")]
	[field: Token(Token = "0x40002E8")]
	[field: FieldOffset(Offset = "0x10")]
	public PlatformInitializeResult Result
	{
		[Token(Token = "0x60003B5")]
		[Address(RVA = "0x2F94258", Offset = "0x2F90258", Length = "0x8")]
		get;
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x2F94260", Offset = "0x2F90260", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60003B7")]
	[Address(RVA = "0x2F94268", Offset = "0x2F90268", Length = "0x8")]
	public PlatformInitialize()
	{
	}
}
