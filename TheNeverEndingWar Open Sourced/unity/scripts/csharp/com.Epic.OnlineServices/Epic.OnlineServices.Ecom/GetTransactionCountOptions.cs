using Cpp2ILInjected;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x20005DD")]
public struct GetTransactionCountOptions
{
	[Token(Token = "0x170005FA")]
	[field: Token(Token = "0x4001055")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60018FC")]
		[Address(RVA = "0x1BA5698", Offset = "0x1BA1698", Length = "0x8")]
		get;
		[Token(Token = "0x60018FD")]
		[Address(RVA = "0x1BA56A0", Offset = "0x1BA16A0", Length = "0x8")]
		set;
	}
}
