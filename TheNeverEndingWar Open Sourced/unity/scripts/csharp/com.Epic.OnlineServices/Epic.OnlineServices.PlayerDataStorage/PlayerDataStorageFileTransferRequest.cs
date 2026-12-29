using System;
using Cpp2ILInjected;

namespace Epic.OnlineServices.PlayerDataStorage;

[Token(Token = "0x2000387")]
public sealed class PlayerDataStorageFileTransferRequest : Handle
{
	[Token(Token = "0x6001003")]
	[Address(RVA = "0x1B7E5A0", Offset = "0x1B7A5A0", Length = "0x8")]
	public PlayerDataStorageFileTransferRequest()
	{
	}

	[Token(Token = "0x6001004")]
	[Address(RVA = "0x1B7E5A8", Offset = "0x1B7A5A8", Length = "0x8")]
	public PlayerDataStorageFileTransferRequest(IntPtr innerHandle)
	{
	}

	[Token(Token = "0x6001005")]
	[Address(RVA = "0x1B7E5B0", Offset = "0x1B7A5B0", Length = "0x18")]
	public Result CancelRequest()
	{
		return Result.Success;
	}

	[Token(Token = "0x6001006")]
	[Address(RVA = "0x1B7E5C8", Offset = "0x1B7A5C8", Length = "0x18")]
	public Result GetFileRequestState()
	{
		return Result.Success;
	}

	[Token(Token = "0x6001007")]
	[Address(RVA = "0x1B7E5E0", Offset = "0x1B7A5E0", Length = "0xC4")]
	public Result GetFilename(out Utf8String outStringBuffer)
	{
		outStringBuffer = null;
		return Result.Success;
	}

	[Token(Token = "0x6001008")]
	[Address(RVA = "0x1B7E6A4", Offset = "0x1B7A6A4", Length = "0x18")]
	public void Release()
	{
	}
}
