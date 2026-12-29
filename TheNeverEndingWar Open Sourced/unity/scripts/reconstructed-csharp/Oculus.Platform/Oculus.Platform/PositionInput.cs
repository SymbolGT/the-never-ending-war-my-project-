using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x20000B5")]
public class PositionInput
{
	[JsonProperty("x")]
	[Preserve]
	[Token(Token = "0x40001EC")]
	[FieldOffset(Offset = "0x10")]
	public float X;

	[JsonProperty("y")]
	[Preserve]
	[Token(Token = "0x40001ED")]
	[FieldOffset(Offset = "0x14")]
	public float Y;

	[JsonProperty("z")]
	[Preserve]
	[Token(Token = "0x40001EE")]
	[FieldOffset(Offset = "0x18")]
	public float Z;

	[Token(Token = "0x600027F")]
	[Address(RVA = "0x2F7CB4C", Offset = "0x2F78B4C", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x6000280")]
	[Address(RVA = "0x2F7CBA8", Offset = "0x2F78BA8", Length = "0x8")]
	public PositionInput()
	{
	}

	[Preserve]
	[Token(Token = "0x6000281")]
	[Address(RVA = "0x2F7CBB0", Offset = "0x2F78BB0", Length = "0x8")]
	public void SetX(float value)
	{
		X = value;
	}

	[Preserve]
	[Token(Token = "0x6000282")]
	[Address(RVA = "0x2F7CBB8", Offset = "0x2F78BB8", Length = "0x8")]
	public void SetY(float value)
	{
		Y = value;
	}

	[Preserve]
	[Token(Token = "0x6000283")]
	[Address(RVA = "0x2F7CBC0", Offset = "0x2F78BC0", Length = "0x8")]
	public void SetZ(float value)
	{
		Z = value;
	}

	[Token(Token = "0x6000284")]
	[Address(RVA = "0x2F7CBC8", Offset = "0x2F78BC8", Length = "0x14")]
	~PositionInput()
	{
		base.Finalize();
	}
}
