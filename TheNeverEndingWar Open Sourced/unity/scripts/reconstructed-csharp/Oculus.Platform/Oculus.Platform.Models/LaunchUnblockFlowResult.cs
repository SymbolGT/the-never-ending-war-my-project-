using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000153")]
public class LaunchUnblockFlowResult
{
	[JsonProperty("did_cancel")]
	[Preserve]
	[Token(Token = "0x1700011B")]
	[field: Token(Token = "0x40003EA")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DidCancel
	{
		[Token(Token = "0x6000639")]
		[Address(RVA = "0x2F9730C", Offset = "0x2F9330C", Length = "0x8")]
		get;
		[Token(Token = "0x600063A")]
		[Address(RVA = "0x2F97314", Offset = "0x2F93314", Length = "0x8")]
		set;
	}

	[JsonProperty("did_unblock")]
	[Preserve]
	[Token(Token = "0x1700011C")]
	[field: Token(Token = "0x40003EB")]
	[field: FieldOffset(Offset = "0x11")]
	public bool DidUnblock
	{
		[Token(Token = "0x600063B")]
		[Address(RVA = "0x2F9731C", Offset = "0x2F9331C", Length = "0x8")]
		get;
		[Token(Token = "0x600063C")]
		[Address(RVA = "0x2F97324", Offset = "0x2F93324", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600063D")]
	[Address(RVA = "0x2F9732C", Offset = "0x2F9332C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600063E")]
	[Address(RVA = "0x2F97388", Offset = "0x2F93388", Length = "0x8")]
	public LaunchUnblockFlowResult()
	{
	}
}
