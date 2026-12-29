using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000D8")]
public class TestUnreleasedOptions
{
	[JsonProperty("test_property")]
	[Preserve]
	[Token(Token = "0x400026F")]
	[FieldOffset(Offset = "0x10")]
	public uint TestProperty;

	[Token(Token = "0x6000314")]
	[Address(RVA = "0x2F89F08", Offset = "0x2F85F08", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000315")]
	[Address(RVA = "0x2F89F64", Offset = "0x2F85F64", Length = "0x8")]
	public TestUnreleasedOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x6000316")]
	[Address(RVA = "0x2F89F6C", Offset = "0x2F85F6C", Length = "0x8")]
	public void SetTestProperty(uint value)
	{
		TestProperty = value;
	}

	[Token(Token = "0x6000317")]
	[Address(RVA = "0x2F89F74", Offset = "0x2F85F74", Length = "0x14")]
	~TestUnreleasedOptions()
	{
		base.Finalize();
	}
}
