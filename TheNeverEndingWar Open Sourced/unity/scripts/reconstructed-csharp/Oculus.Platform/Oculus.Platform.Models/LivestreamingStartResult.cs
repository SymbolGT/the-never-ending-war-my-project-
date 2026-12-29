using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200013D")]
public class LivestreamingStartResult
{
	[JsonProperty("streaming_result_string")]
	[JsonConverter(typeof(EnumDescriptionConverter<LivestreamingStartStatus>))]
	[Preserve]
	[Token(Token = "0x170000EC")]
	[field: Token(Token = "0x40003BB")]
	[field: FieldOffset(Offset = "0x10")]
	public LivestreamingStartStatus StreamingResult
	{
		[Token(Token = "0x60005B2")]
		[Address(RVA = "0x2F967D8", Offset = "0x2F927D8", Length = "0x8")]
		get;
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0x2F967E0", Offset = "0x2F927E0", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005B4")]
	[Address(RVA = "0x2F967E8", Offset = "0x2F927E8", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005B5")]
	[Address(RVA = "0x2F96844", Offset = "0x2F92844", Length = "0x8")]
	public LivestreamingStartResult()
	{
	}
}
