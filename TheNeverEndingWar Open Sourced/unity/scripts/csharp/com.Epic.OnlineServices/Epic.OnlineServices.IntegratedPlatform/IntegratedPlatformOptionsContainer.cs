using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000554")]
public sealed class IntegratedPlatformOptionsContainer : Handle
{
	[Token(Token = "0x60016C1")]
	[Address(RVA = "0x1B9C014", Offset = "0x1B98014", Length = "0x8")]
	public IntegratedPlatformOptionsContainer()
	{
	}

	[Token(Token = "0x60016C2")]
	[Address(RVA = "0x1B9C01C", Offset = "0x1B9801C", Length = "0x8")]
	public IntegratedPlatformOptionsContainer(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x60016C3")]
	[Address(RVA = "0x1B9C024", Offset = "0x1B98024", Length = "0x9C")]
	public Result Add(ref IntegratedPlatformOptionsContainerAddOptions inOptions)
	{
		return Result.Success;
	}

	[Token(Token = "0x60016C4")]
	[Address(RVA = "0x1B9C168", Offset = "0x1B98168", Length = "0x18")]
	public void Release()
	{
	}
}
