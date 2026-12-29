using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.TitleStorage;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000067")]
public class TitleStorageFileTransferRequestWrapper : FileRequestTransferWrapper<TitleStorageFileTransferRequest>
{
	[Token(Token = "0x6000202")]
	[Address(RVA = "0x1BE7644", Offset = "0x1BE3644", Length = "0x8")]
	public TitleStorageFileTransferRequestWrapper(TitleStorageFileTransferRequest instance)
		: base((TitleStorageFileTransferRequest)null)
	{
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x1BE764C", Offset = "0x1BE364C", Length = "0x5C")]
	public static implicit operator TitleStorageFileTransferRequestWrapper(TitleStorageFileTransferRequest instance)
	{
		return null;
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x1BE76A8", Offset = "0x1BE36A8", Length = "0x40")]
	public override Result CancelRequest()
	{
		return Result.Success;
	}

	[Token(Token = "0x6000205")]
	[Address(RVA = "0x1BE76E8", Offset = "0x1BE36E8", Length = "0x2C")]
	public override void Release()
	{
	}
}
