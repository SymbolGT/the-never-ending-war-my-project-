using System;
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
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x2F7089C", Offset = "0x2F6C89C", Length = "0x58")]
	public AvatarEditorOptions()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Preserve]
	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x2F708F4", Offset = "0x2F6C8F4", Length = "0x8")]
	public void SetSourceOverride(string value)
	{
		object obj = this + 16;
		obj = value;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x2F708FC", Offset = "0x2F6C8FC", Length = "0x14")]
	~AvatarEditorOptions()
	{
		base.Finalize();
	}
}
