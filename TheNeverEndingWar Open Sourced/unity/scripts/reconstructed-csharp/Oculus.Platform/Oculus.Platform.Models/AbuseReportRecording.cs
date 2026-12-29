using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200014E")]
public class AbuseReportRecording
{
	[JsonProperty("recording_uuid")]
	[Preserve]
	[Token(Token = "0x17000115")]
	[field: Token(Token = "0x40003E4")]
	[field: FieldOffset(Offset = "0x10")]
	public string RecordingUuid
	{
		[Token(Token = "0x6000624")]
		[Address(RVA = "0x2F970D4", Offset = "0x2F930D4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000625")]
		[Address(RVA = "0x2F970DC", Offset = "0x2F930DC", Length = "0x8")]
		set
		{
			object obj = this + 16;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000626")]
	[Address(RVA = "0x2F970E4", Offset = "0x2F930E4", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000627")]
	[Address(RVA = "0x2F97140", Offset = "0x2F93140", Length = "0x8")]
	public AbuseReportRecording()
	{
	}
}
