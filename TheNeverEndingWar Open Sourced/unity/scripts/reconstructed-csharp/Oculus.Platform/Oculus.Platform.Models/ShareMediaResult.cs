using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000140")]
public class ShareMediaResult
{
	[JsonProperty("status")]
	[JsonConverter(typeof(EnumDescriptionConverter<ShareMediaStatus>))]
	[Preserve]
	[Token(Token = "0x170000F5")]
	[field: Token(Token = "0x40003C4")]
	[field: FieldOffset(Offset = "0x10")]
	public ShareMediaStatus Status
	{
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x2F96994", Offset = "0x2F92994", Length = "0x8")]
		get;
		[Token(Token = "0x60005CB")]
		[Address(RVA = "0x2F9699C", Offset = "0x2F9299C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005CC")]
	[Address(RVA = "0x2F969A4", Offset = "0x2F929A4", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005CD")]
	[Address(RVA = "0x2F96A00", Offset = "0x2F92A00", Length = "0x8")]
	public ShareMediaResult()
	{
	}
}
