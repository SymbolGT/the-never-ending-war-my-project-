using System;
using Cpp2ILInjected;

[Serializable]
[Token(Token = "0x2000143")]
public class Handling
{
	[Token(Token = "0x4000B08")]
	[FieldOffset(Offset = "0x10")]
	public float grip;

	[Token(Token = "0x4000B09")]
	[FieldOffset(Offset = "0x14")]
	public float brakingGrip;

	[Token(Token = "0x4000B0A")]
	[FieldOffset(Offset = "0x18")]
	public float turnResponse;

	[Token(Token = "0x4000B0B")]
	[FieldOffset(Offset = "0x1C")]
	public float overturn;

	[Token(Token = "0x4000B0C")]
	[FieldOffset(Offset = "0x20")]
	public float drag;

	[Token(Token = "0x4000B0D")]
	[FieldOffset(Offset = "0x24")]
	public float scrub;

	[Token(Token = "0x4000B0E")]
	[FieldOffset(Offset = "0x28")]
	public float bounce;

	[Token(Token = "0x4000B0F")]
	[FieldOffset(Offset = "0x2C")]
	public float scrape;

	[NonSerialized]
	[Token(Token = "0x4000B10")]
	[FieldOffset(Offset = "0x30")]
	public float forward;

	[NonSerialized]
	[Token(Token = "0x4000B11")]
	[FieldOffset(Offset = "0x34")]
	public float side;

	[NonSerialized]
	[Token(Token = "0x4000B12")]
	[FieldOffset(Offset = "0x38")]
	public float turn;

	[NonSerialized]
	[Token(Token = "0x4000B13")]
	[FieldOffset(Offset = "0x3C")]
	public float push;

	[NonSerialized]
	[Token(Token = "0x4000B14")]
	[FieldOffset(Offset = "0x40")]
	public float lean;

	[Token(Token = "0x60008DE")]
	[Address(RVA = "0x1B0EA1C", Offset = "0x1B0AA1C", Length = "0xC")]
	public void _0024jhSkYG()
	{
	}

	[Token(Token = "0x60008DF")]
	[Address(RVA = "0x1B0EA28", Offset = "0x1B0AA28", Length = "0x90")]
	public void _0024ppZwIv(float _1)
	{
	}

	[Token(Token = "0x60008E0")]
	[Address(RVA = "0x1B0EB0C", Offset = "0x1B0AB0C", Length = "0x4B8")]
	public void _0024SVwZFV(float _1, Jeep _2, float _3, float _4, float _5, float _6, bool _7, float _8, float _9)
	{
	}

	[Token(Token = "0x60008E1")]
	[Address(RVA = "0x1B0EAB8", Offset = "0x1B0AAB8", Length = "0x54")]
	private void _0024sTGYck(float _1)
	{
	}

	[Token(Token = "0x60008E2")]
	[Address(RVA = "0x1B0EFC4", Offset = "0x1B0AFC4", Length = "0x5C")]
	public float _0024TejLbp(float _1, float _2)
	{
		return 0f;
	}

	[Token(Token = "0x60008E3")]
	[Address(RVA = "0x1B0F020", Offset = "0x1B0B020", Length = "0x1C")]
	public Handling()
	{
	}
}
