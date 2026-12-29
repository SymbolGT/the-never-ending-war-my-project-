using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200014C")]
public class ApplicationCanViewerRateAndReview
{
	[JsonProperty("can_viewer_rate_and_review")]
	[Preserve]
	[Token(Token = "0x17000112")]
	[field: Token(Token = "0x40003E1")]
	[field: FieldOffset(Offset = "0x10")]
	public bool CanViewerRateAndReview
	{
		[Token(Token = "0x600061A")]
		[Address(RVA = "0x2F96FDC", Offset = "0x2F92FDC", Length = "0x8")]
		get;
		[Token(Token = "0x600061B")]
		[Address(RVA = "0x2F96FE4", Offset = "0x2F92FE4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600061C")]
	[Address(RVA = "0x2F96FEC", Offset = "0x2F92FEC", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600061D")]
	[Address(RVA = "0x2F97048", Offset = "0x2F93048", Length = "0x8")]
	public ApplicationCanViewerRateAndReview()
	{
	}
}
