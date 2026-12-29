using System;
using Epic.OnlineServices;
using Epic.OnlineServices.TitleStorage;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000067")]
public class TitleStorageFileTransferRequestWrapper : FileRequestTransferWrapper<TitleStorageFileTransferRequest>
{
	[Token(Token = "0x6000202")]
	[Address(RVA = "0x1BE7644", Offset = "0x1BE3644", Length = "0x8")]
	public TitleStorageFileTransferRequestWrapper(TitleStorageFileTransferRequest instance)
	{
		// not recovered: Method not found @288B3E0
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x1BE764C", Offset = "0x1BE364C", Length = "0x5C")]
	public static implicit operator TitleStorageFileTransferRequestWrapper(TitleStorageFileTransferRequest instance)
	{
		// not recovered: Unmanaged memory load: [3CE1980]
		object obj = 0;
		TitleStorageFileTransferRequestWrapper result = null;
		// not recovered: Method not found @288B3E0
		return result;
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x1BE76A8", Offset = "0x1BE36A8", Length = "0x40")]
	public override Result CancelRequest()
	{
		if (null == _instance)
		{
			return Result.Success;
		}
		if ((object)_instance != null)
		{
			return _instance.CancelRequest();
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000205")]
	[Address(RVA = "0x1BE76E8", Offset = "0x1BE36E8", Length = "0x2C")]
	public override void Release()
	{
		((TitleStorageFileTransferRequest)(object)(this + 16))?.Release();
		object obj = 0;
		// not recovered: Method not found @1833880
	}
}
