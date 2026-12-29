using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000151")]
public class LaunchBlockFlowResult
{
	[JsonProperty("did_block")]
	[Preserve]
	[Token(Token = "0x17000117")]
	[field: Token(Token = "0x40003E6")]
	[field: FieldOffset(Offset = "0x10")]
	public bool DidBlock
	{
		[Token(Token = "0x600062D")]
		[Address(RVA = "0x2F97204", Offset = "0x2F93204", Length = "0x8")]
		get;
		[Token(Token = "0x600062E")]
		[Address(RVA = "0x2F9720C", Offset = "0x2F9320C", Length = "0x8")]
		set;
	}

	[JsonProperty("did_cancel")]
	[Preserve]
	[Token(Token = "0x17000118")]
	[field: Token(Token = "0x40003E7")]
	[field: FieldOffset(Offset = "0x11")]
	public bool DidCancel
	{
		[Token(Token = "0x600062F")]
		[Address(RVA = "0x2F97214", Offset = "0x2F93214", Length = "0x8")]
		get;
		[Token(Token = "0x6000630")]
		[Address(RVA = "0x2F9721C", Offset = "0x2F9321C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000631")]
	[Address(RVA = "0x2F97224", Offset = "0x2F93224", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000632")]
	[Address(RVA = "0x2F97280", Offset = "0x2F93280", Length = "0x8")]
	public LaunchBlockFlowResult()
	{
	}
}
