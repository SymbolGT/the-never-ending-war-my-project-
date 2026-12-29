using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000146")]
public class NetSyncVoipAttenuationValue
{
	[JsonProperty("decibels")]
	[Preserve]
	[Token(Token = "0x17000103")]
	[field: Token(Token = "0x40003D2")]
	[field: FieldOffset(Offset = "0x10")]
	public float Decibels
	{
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x2F96CB0", Offset = "0x2F92CB0", Length = "0x8")]
		get;
		[Token(Token = "0x60005F2")]
		[Address(RVA = "0x2F96CB8", Offset = "0x2F92CB8", Length = "0x8")]
		set;
	}

	[JsonProperty("distance")]
	[Preserve]
	[Token(Token = "0x17000104")]
	[field: Token(Token = "0x40003D3")]
	[field: FieldOffset(Offset = "0x14")]
	public float Distance
	{
		[Token(Token = "0x60005F3")]
		[Address(RVA = "0x2F96CC0", Offset = "0x2F92CC0", Length = "0x8")]
		get;
		[Token(Token = "0x60005F4")]
		[Address(RVA = "0x2F96CC8", Offset = "0x2F92CC8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60005F5")]
	[Address(RVA = "0x2F96CD0", Offset = "0x2F92CD0", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x60005F6")]
	[Address(RVA = "0x2F96D2C", Offset = "0x2F92D2C", Length = "0x8")]
	public NetSyncVoipAttenuationValue()
	{
	}
}
