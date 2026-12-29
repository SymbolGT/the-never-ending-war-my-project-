using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.PlayerDataStorage;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000066")]
public class PlayerDataStorageFileTransferRequestWrapper : FileRequestTransferWrapper<PlayerDataStorageFileTransferRequest>
{
	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x1BE7574", Offset = "0x1BE3574", Length = "0x8")]
	public PlayerDataStorageFileTransferRequestWrapper(PlayerDataStorageFileTransferRequest instance)
		: base((PlayerDataStorageFileTransferRequest)null)
	{
	}

	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x1BE757C", Offset = "0x1BE357C", Length = "0x5C")]
	public static implicit operator PlayerDataStorageFileTransferRequestWrapper(PlayerDataStorageFileTransferRequest instance)
	{
		return null;
	}

	[Token(Token = "0x6000200")]
	[Address(RVA = "0x1BE75D8", Offset = "0x1BE35D8", Length = "0x40")]
	public override Result CancelRequest()
	{
		return Result.Success;
	}

	[Token(Token = "0x6000201")]
	[Address(RVA = "0x1BE7618", Offset = "0x1BE3618", Length = "0x2C")]
	public override void Release()
	{
	}
}
