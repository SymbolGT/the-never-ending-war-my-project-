using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000A9")]
public class MultiplayerErrorOptions
{
	[JsonProperty("error_key")]
	[JsonConverter(typeof(EnumDescriptionConverter<MultiplayerErrorErrorKey>))]
	[Preserve]
	[Token(Token = "0x4000197")]
	[FieldOffset(Offset = "0x10")]
	public MultiplayerErrorErrorKey ErrorKey;

	[Token(Token = "0x600024A")]
	[Address(RVA = "0x2F77B4C", Offset = "0x2F73B4C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x600024B")]
	[Address(RVA = "0x2F77BA8", Offset = "0x2F73BA8", Length = "0x8")]
	public MultiplayerErrorOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x600024C")]
	[Address(RVA = "0x2F77BB0", Offset = "0x2F73BB0", Length = "0x8")]
	public void SetErrorKey(MultiplayerErrorErrorKey value)
	{
		ErrorKey = value;
	}

	[Token(Token = "0x600024D")]
	[Address(RVA = "0x2F77BB8", Offset = "0x2F73BB8", Length = "0x14")]
	~MultiplayerErrorOptions()
	{
		base.Finalize();
	}
}
