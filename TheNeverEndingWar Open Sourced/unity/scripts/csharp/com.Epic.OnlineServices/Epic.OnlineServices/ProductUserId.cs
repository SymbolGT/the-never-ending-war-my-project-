using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices;

[Token(Token = "0x2000026")]
public sealed class ProductUserId : Handle
{
	[Token(Token = "0x6000359")]
	[Address(RVA = "0x1B47748", Offset = "0x1B43748", Length = "0x8")]
	public ProductUserId()
	{
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x1B47750", Offset = "0x1B43750", Length = "0x28")]
	public ProductUserId(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x1B47778", Offset = "0x1B43778", Length = "0xA4")]
	public static ProductUserId FromString(Utf8String productUserIdString)
	{
		return null;
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x1B4781C", Offset = "0x1B4381C", Length = "0x4")]
	public static explicit operator ProductUserId(Utf8String productUserIdString)
	{
		return null;
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x1B47820", Offset = "0x1B43820", Length = "0x7C")]
	public bool IsValid()
	{
		return false;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x1B4789C", Offset = "0x1B4389C", Length = "0xB0")]
	public Result ToString(out Utf8String outBuffer)
	{
		outBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x1B4794C", Offset = "0x1B4394C", Length = "0x74")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x1B479C0", Offset = "0x1B439C0", Length = "0x48")]
	public override string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x1B47A08", Offset = "0x1B43A08", Length = "0x1C")]
	public static explicit operator Utf8String(ProductUserId accountId)
	{
		return null;
	}
}
