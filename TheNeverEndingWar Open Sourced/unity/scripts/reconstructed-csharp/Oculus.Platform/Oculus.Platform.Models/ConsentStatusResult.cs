using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform.Models;

[Preserve]
[Token(Token = "0x2000116")]
public class ConsentStatusResult
{
	[JsonProperty("status")]
	[JsonConverter(typeof(EnumDescriptionConverter<ConsentStatus>))]
	[Preserve]
	[Token(Token = "0x1700007E")]
	[field: Token(Token = "0x4000349")]
	[field: FieldOffset(Offset = "0x10")]
	public ConsentStatus Status
	{
		[Token(Token = "0x600048E")]
		[Address(RVA = "0x2F950DC", Offset = "0x2F910DC", Length = "0x8")]
		get;
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x2F950E4", Offset = "0x2F910E4", Length = "0x8")]
		set;
	}

	[JsonProperty("consent_type")]
	[Preserve]
	[Token(Token = "0x1700007F")]
	[field: Token(Token = "0x400034A")]
	[field: FieldOffset(Offset = "0x18")]
	public string ConsentType
	{
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x2F950EC", Offset = "0x2F910EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x2F950F4", Offset = "0x2F910F4", Length = "0x8")]
		set
		{
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[JsonProperty("decision_time")]
	[Preserve]
	[Token(Token = "0x17000080")]
	[field: Token(Token = "0x400034B")]
	[field: FieldOffset(Offset = "0x20")]
	public long DecisionTime
	{
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x2F950FC", Offset = "0x2F910FC", Length = "0x8")]
		get;
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x2F95104", Offset = "0x2F91104", Length = "0x8")]
		set;
	}

	[JsonProperty("version")]
	[Preserve]
	[Token(Token = "0x17000081")]
	[field: Token(Token = "0x400034C")]
	[field: FieldOffset(Offset = "0x28")]
	public string Version
	{
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x2F9510C", Offset = "0x2F9110C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000495")]
		[Address(RVA = "0x2F95114", Offset = "0x2F91114", Length = "0x8")]
		set
		{
			object obj = this + 40;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000496")]
	[Address(RVA = "0x2F9511C", Offset = "0x2F9111C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x2F95178", Offset = "0x2F91178", Length = "0x8")]
	public ConsentStatusResult()
	{
	}
}
