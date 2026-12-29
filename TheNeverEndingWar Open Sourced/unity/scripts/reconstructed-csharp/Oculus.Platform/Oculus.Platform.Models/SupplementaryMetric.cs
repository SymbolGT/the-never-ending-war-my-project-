using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x200013B")]
public class SupplementaryMetric
{
	[JsonProperty("id")]
	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[Preserve]
	[Token(Token = "0x170000E9")]
	[field: Token(Token = "0x40003B8")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong ID
	{
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x2F966E0", Offset = "0x2F926E0", Length = "0x8")]
		get;
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x2F966E8", Offset = "0x2F926E8", Length = "0x8")]
		set;
	}

	[JsonProperty("metric")]
	[Preserve]
	[Token(Token = "0x170000EA")]
	[field: Token(Token = "0x40003B9")]
	[field: FieldOffset(Offset = "0x18")]
	public long Metric
	{
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x2F966F0", Offset = "0x2F926F0", Length = "0x8")]
		get;
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x2F966F8", Offset = "0x2F926F8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005AC")]
	[Address(RVA = "0x2F96700", Offset = "0x2F92700", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005AD")]
	[Address(RVA = "0x2F9675C", Offset = "0x2F9275C", Length = "0x8")]
	public SupplementaryMetric()
	{
	}
}
