using System;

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
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6001005")]
	[Address(RVA = "0x1B7E5B0", Offset = "0x1B7A5B0", Length = "0x18")]
	public Result CancelRequest()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_PlayerDataStorageFileTransferRequest_CancelRequest(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001006")]
	[Address(RVA = "0x1B7E5C8", Offset = "0x1B7A5C8", Length = "0x18")]
	public Result GetFileRequestState()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_PlayerDataStorageFileTransferRequest_GetFileRequestState(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001007")]
	[Address(RVA = "0x1B7E5E0", Offset = "0x1B7A5E0", Length = "0xC4")]
	public Result GetFilename(out Utf8String outStringBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(64);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_PlayerDataStorageFileTransferRequest_GetFilename(base.InnerHandle__BackingField, 64u, intPtr, out var _);
			Helper.Get(intPtr, out outStringBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6001008")]
	[Address(RVA = "0x1B7E6A4", Offset = "0x1B7A6A4", Length = "0x18")]
	public void Release()
	{
		Bindings.EOS_PlayerDataStorageFileTransferRequest_Release(base.InnerHandle__BackingField);
	}
}
