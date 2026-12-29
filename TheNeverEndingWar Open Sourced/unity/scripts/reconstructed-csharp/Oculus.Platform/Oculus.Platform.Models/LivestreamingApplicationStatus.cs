using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200013C")]
public class LivestreamingApplicationStatus
{
	[JsonProperty("streaming_enabled")]
	[Preserve]
	[Token(Token = "0x170000EB")]
	[field: Token(Token = "0x40003BA")]
	[field: FieldOffset(Offset = "0x10")]
	public bool StreamingEnabled
	{
		[Token(Token = "0x60005AE")]
		[Address(RVA = "0x2F96764", Offset = "0x2F92764", Length = "0x8")]
		get;
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x2F9676C", Offset = "0x2F9276C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005B0")]
	[Address(RVA = "0x2F96774", Offset = "0x2F92774", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005B1")]
	[Address(RVA = "0x2F967D0", Offset = "0x2F927D0", Length = "0x8")]
	public LivestreamingApplicationStatus()
	{
	}
}
