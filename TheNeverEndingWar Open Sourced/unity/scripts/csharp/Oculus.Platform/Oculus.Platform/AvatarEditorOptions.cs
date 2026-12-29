using System;
using Cpp2ILInjected;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x2000097")]
public class AvatarEditorOptions
{
	[JsonProperty("source_override")]
	[Preserve]
	[Token(Token = "0x400015A")]
	[FieldOffset(Offset = "0x10")]
	public string SourceOverride;

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x2F70840", Offset = "0x2F6C840", Length = "0x5C")]
	public string ToJson()
	{
		return null;
	}

	[Preserve]
	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x2F7089C", Offset = "0x2F6C89C", Length = "0x58")]
	public AvatarEditorOptions()
	{
	}

	[Preserve]
	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x2F708F4", Offset = "0x2F6C8F4", Length = "0x8")]
	public void SetSourceOverride(string value)
	{
	}

	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x2F708FC", Offset = "0x2F6C8FC", Length = "0x14")]
	~AvatarEditorOptions()
	{
	}
}
