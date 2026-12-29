using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000021")]
public sealed class ContinuanceToken : Handle
{
	[Token(Token = "0x600034A")]
	[Address(RVA = "0x1B472B4", Offset = "0x1B432B4", Length = "0x8")]
	public ContinuanceToken()
	{
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x1B472BC", Offset = "0x1B432BC", Length = "0x28")]
	public ContinuanceToken(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x1B472E4", Offset = "0x1B432E4", Length = "0xB0")]
	public Result ToString(out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x1B47394", Offset = "0x1B43394", Length = "0x74")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x1B47408", Offset = "0x1B43408", Length = "0x48")]
	public override string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x1B47450", Offset = "0x1B43450", Length = "0x1C")]
	public static explicit operator Utf8String(ContinuanceToken continuanceToken)
	{
		return null;
	}
}
