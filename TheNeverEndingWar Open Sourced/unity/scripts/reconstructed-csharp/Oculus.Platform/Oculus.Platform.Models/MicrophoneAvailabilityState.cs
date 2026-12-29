using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000160")]
public class MicrophoneAvailabilityState
{
	[JsonProperty("microphone_available")]
	[Preserve]
	[Token(Token = "0x17000140")]
	[field: Token(Token = "0x400040F")]
	[field: FieldOffset(Offset = "0x10")]
	public bool MicrophoneAvailable
	{
		[Token(Token = "0x6000699")]
		[Address(RVA = "0x2F97A00", Offset = "0x2F93A00", Length = "0x8")]
		get;
		[Token(Token = "0x600069A")]
		[Address(RVA = "0x2F97A08", Offset = "0x2F93A08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x600069B")]
	[Address(RVA = "0x2F97A10", Offset = "0x2F93A10", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x600069C")]
	[Address(RVA = "0x2F97A6C", Offset = "0x2F93A6C", Length = "0x8")]
	public MicrophoneAvailabilityState()
	{
	}
}
