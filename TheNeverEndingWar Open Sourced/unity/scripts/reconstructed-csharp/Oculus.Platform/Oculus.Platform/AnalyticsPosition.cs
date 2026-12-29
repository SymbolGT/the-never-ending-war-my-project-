using System;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace Oculus.Platform;

[Serializable]
[Preserve]
[Token(Token = "0x200008A")]
public class AnalyticsPosition
{
	[JsonProperty("x")]
	[Preserve]
	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x10")]
	public float X;

	[JsonProperty("y")]
	[Preserve]
	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x14")]
	public float Y;

	[JsonProperty("z")]
	[Preserve]
	[Token(Token = "0x4000124")]
	[FieldOffset(Offset = "0x18")]
	public float Z;

	[Token(Token = "0x60001B0")]
	[Address(RVA = "0x2F6B944", Offset = "0x2F67944", Length = "0x5C")]
	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	[Preserve]
	[Token(Token = "0x60001B1")]
	[Address(RVA = "0x2F6B9A0", Offset = "0x2F679A0", Length = "0x8")]
	public AnalyticsPosition()
	{
	}

	[Preserve]
	[Token(Token = "0x60001B2")]
	[Address(RVA = "0x2F6B9A8", Offset = "0x2F679A8", Length = "0x8")]
	public void SetX(float value)
	{
		X = value;
	}

	[Preserve]
	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x2F6B9B0", Offset = "0x2F679B0", Length = "0x8")]
	public void SetY(float value)
	{
		Y = value;
	}

	[Preserve]
	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x2F6B9B8", Offset = "0x2F679B8", Length = "0x8")]
	public void SetZ(float value)
	{
		Z = value;
	}

	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x2F6B9C0", Offset = "0x2F679C0", Length = "0x14")]
	~AnalyticsPosition()
	{
		base.Finalize();
	}
}
