using Cpp2ILInjected;

namespace Epic.OnlineServices.KWS;

[Token(Token = "0x200051C")]
public struct CreateUserOptions
{
	[Token(Token = "0x17000518")]
	[field: Token(Token = "0x4000E09")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60015F7")]
		[Address(RVA = "0x1B98150", Offset = "0x1B94150", Length = "0x8")]
		get;
		[Token(Token = "0x60015F8")]
		[Address(RVA = "0x1B98158", Offset = "0x1B94158", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000519")]
	[field: Token(Token = "0x4000E0A")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String DateOfBirth
	{
		[Token(Token = "0x60015F9")]
		[Address(RVA = "0x1B98160", Offset = "0x1B94160", Length = "0x8")]
		get;
		[Token(Token = "0x60015FA")]
		[Address(RVA = "0x1B98168", Offset = "0x1B94168", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700051A")]
	[field: Token(Token = "0x4000E0B")]
	[field: FieldOffset(Offset = "0x10")]
	public Utf8String ParentEmail
	{
		[Token(Token = "0x60015FB")]
		[Address(RVA = "0x1B98170", Offset = "0x1B94170", Length = "0x8")]
		get;
		[Token(Token = "0x60015FC")]
		[Address(RVA = "0x1B98178", Offset = "0x1B94178", Length = "0x8")]
		set;
	}
}
