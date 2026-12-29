using System;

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
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000611")]
	[Address(RVA = "0x1B5229C", Offset = "0x1B4E29C", Length = "0x14")]
	public Result CancelRequest()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_TitleStorageFileTransferRequest_CancelRequest(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000612")]
	[Address(RVA = "0x1B522B0", Offset = "0x1B4E2B0", Length = "0x14")]
	public Result GetFileRequestState()
	{
		if ((object)this != null)
		{
			return Bindings.EOS_TitleStorageFileTransferRequest_GetFileRequestState(base.InnerHandle__BackingField);
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000613")]
	[Address(RVA = "0x1B522C4", Offset = "0x1B4E2C4", Length = "0xB4")]
	public Result GetFilename(out Utf8String outStringBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(64);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_TitleStorageFileTransferRequest_GetFilename(base.InnerHandle__BackingField, 64u, intPtr, out var _);
			Helper.Get(intPtr, out outStringBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000614")]
	[Address(RVA = "0x1B52378", Offset = "0x1B4E378", Length = "0x14")]
	public void Release()
	{
		Bindings.EOS_TitleStorageFileTransferRequest_Release(base.InnerHandle__BackingField);
	}
}
