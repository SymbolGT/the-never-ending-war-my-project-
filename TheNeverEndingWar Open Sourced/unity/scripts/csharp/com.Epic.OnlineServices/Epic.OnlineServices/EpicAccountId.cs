using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000022")]
public sealed class EpicAccountId : Handle
{
	[Token(Token = "0x6000350")]
	[Address(RVA = "0x1B4746C", Offset = "0x1B4346C", Length = "0x8")]
	public EpicAccountId()
	{
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x1B47474", Offset = "0x1B43474", Length = "0x28")]
	public EpicAccountId(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x1B4749C", Offset = "0x1B4349C", Length = "0xA4")]
	public static EpicAccountId FromString(Utf8String accountIdString)
	{
		return null;
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x1B47540", Offset = "0x1B43540", Length = "0x4")]
	public static explicit operator EpicAccountId(Utf8String accountIdString)
	{
		return null;
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1B47544", Offset = "0x1B43544", Length = "0x7C")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x1B475C0", Offset = "0x1B435C0", Length = "0xB0")]
	public Result ToString(out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x1B47670", Offset = "0x1B43670", Length = "0x74")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x1B476E4", Offset = "0x1B436E4", Length = "0x48")]
	public override string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x1B4772C", Offset = "0x1B4372C", Length = "0x1C")]
	public static explicit operator Utf8String(EpicAccountId accountId)
	{
		return null;
	}
}
