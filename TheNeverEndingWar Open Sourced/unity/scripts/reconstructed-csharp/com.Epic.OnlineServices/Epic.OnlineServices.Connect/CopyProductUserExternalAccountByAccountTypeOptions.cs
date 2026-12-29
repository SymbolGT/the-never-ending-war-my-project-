using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000687")]
public struct CopyProductUserExternalAccountByAccountTypeOptions
{
	[Token(Token = "0x1700069F")]
	[field: Token(Token = "0x40011C6")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B86")]
		[Address(RVA = "0x1BB0E94", Offset = "0x1BACE94", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B87")]
		[Address(RVA = "0x1BB0E9C", Offset = "0x1BACE9C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006A0")]
	[field: Token(Token = "0x40011C7")]
	[field: FieldOffset(Offset = "0x8")]
	public ExternalAccountType AccountIdType
	{
		[Token(Token = "0x6001B88")]
		[Address(RVA = "0x1BB0EA4", Offset = "0x1BACEA4", Length = "0x8")]
		get;
		[Token(Token = "0x6001B89")]
		[Address(RVA = "0x1BB0EAC", Offset = "0x1BACEAC", Length = "0x8")]
		set;
	}
}
