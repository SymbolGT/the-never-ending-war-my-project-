using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000CA")]
public class NetSyncVector3
{
	[JsonProperty("x")]
	[Preserve]
	[Token(Token = "0x4000235")]
	[FieldOffset(Offset = "0x10")]
	public float X;

	[JsonProperty("y")]
	[Preserve]
	[Token(Token = "0x4000236")]
	[FieldOffset(Offset = "0x14")]
	public float Y;

	[JsonProperty("z")]
	[Preserve]
	[Token(Token = "0x4000237")]
	[FieldOffset(Offset = "0x18")]
	public float Z;

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x2F85234", Offset = "0x2F81234", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x2F85290", Offset = "0x2F81290", Length = "0x8")]
	public NetSyncVector3()
	{
	}

	[Preserve]
	[Token(Token = "0x60002D6")]
	[Address(RVA = "0x2F85298", Offset = "0x2F81298", Length = "0x8")]
	public void SetX(float value)
	{
		X = value;
	}

	[Preserve]
	[Token(Token = "0x60002D7")]
	[Address(RVA = "0x2F852A0", Offset = "0x2F812A0", Length = "0x8")]
	public void SetY(float value)
	{
		Y = value;
	}

	[Preserve]
	[Token(Token = "0x60002D8")]
	[Address(RVA = "0x2F852A8", Offset = "0x2F812A8", Length = "0x8")]
	public void SetZ(float value)
	{
		Z = value;
	}

	[Token(Token = "0x60002D9")]
	[Address(RVA = "0x2F852B0", Offset = "0x2F812B0", Length = "0x14")]
	~NetSyncVector3()
	{
		base.Finalize();
	}
}
