using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000689")]
public struct CopyProductUserExternalAccountByIndexOptions
{
	[Token(Token = "0x170006A1")]
	[field: Token(Token = "0x40011CB")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B8C")]
		[Address(RVA = "0x1BB0F94", Offset = "0x1BACF94", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B8D")]
		[Address(RVA = "0x1BB0F9C", Offset = "0x1BACF9C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006A2")]
	[field: Token(Token = "0x40011CC")]
	[field: FieldOffset(Offset = "0x8")]
	public uint ExternalAccountInfoIndex
	{
		[Token(Token = "0x6001B8E")]
		[Address(RVA = "0x1BB0FA4", Offset = "0x1BACFA4", Length = "0x8")]
		get;
		[Token(Token = "0x6001B8F")]
		[Address(RVA = "0x1BB0FAC", Offset = "0x1BACFAC", Length = "0x8")]
		set;
	}
}
