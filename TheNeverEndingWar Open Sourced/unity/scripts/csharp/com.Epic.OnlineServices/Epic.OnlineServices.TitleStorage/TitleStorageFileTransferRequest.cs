using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.TitleStorage;

[Token(Token = "0x20000DE")]
public sealed class TitleStorageFileTransferRequest : Handle
{
	[Token(Token = "0x600060F")]
	[Address(RVA = "0x1B5226C", Offset = "0x1B4E26C", Length = "0x8")]
	public TitleStorageFileTransferRequest()
	{
	}

	[Token(Token = "0x6000610")]
	[Address(RVA = "0x1B52274", Offset = "0x1B4E274", Length = "0x28")]
	public TitleStorageFileTransferRequest(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6000611")]
	[Address(RVA = "0x1B5229C", Offset = "0x1B4E29C", Length = "0x14")]
	public Result CancelRequest()
	{
		return Result.Success;
	}

	[Token(Token = "0x6000612")]
	[Address(RVA = "0x1B522B0", Offset = "0x1B4E2B0", Length = "0x14")]
	public Result GetFileRequestState()
	{
		return Result.Success;
	}

	[Token(Token = "0x6000613")]
	[Address(RVA = "0x1B522C4", Offset = "0x1B4E2C4", Length = "0xB4")]
	public Result GetFilename(out Utf8String outStringBuffer)
	{
		outStringBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6000614")]
	[Address(RVA = "0x1B52378", Offset = "0x1B4E378", Length = "0x14")]
	public void Release()
	{
	}
}
