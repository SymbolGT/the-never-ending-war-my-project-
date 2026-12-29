using Cpp2ILInjected;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000186")]
public struct SessionDetailsInfo
{
	[Token(Token = "0x17000156")]
	[field: Token(Token = "0x40004E6")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionId
	{
		[Token(Token = "0x600083D")]
		[Address(RVA = "0x1B5BB40", Offset = "0x1B57B40", Length = "0x8")]
		get;
		[Token(Token = "0x600083E")]
		[Address(RVA = "0x1B5BB48", Offset = "0x1B57B48", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000157")]
	[field: Token(Token = "0x40004E7")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String HostAddress
	{
		[Token(Token = "0x600083F")]
		[Address(RVA = "0x1B5BB50", Offset = "0x1B57B50", Length = "0x8")]
		get;
		[Token(Token = "0x6000840")]
		[Address(RVA = "0x1B5BB58", Offset = "0x1B57B58", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000158")]
	[field: Token(Token = "0x40004E8")]
	[field: FieldOffset(Offset = "0x10")]
	public uint NumOpenPublicConnections
	{
		[Token(Token = "0x6000841")]
		[Address(RVA = "0x1B5BB60", Offset = "0x1B57B60", Length = "0x8")]
		get;
		[Token(Token = "0x6000842")]
		[Address(RVA = "0x1B5BB68", Offset = "0x1B57B68", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000159")]
	[field: Token(Token = "0x40004E9")]
	[field: FieldOffset(Offset = "0x18")]
	public SessionDetailsSettings? Settings
	{
		[Token(Token = "0x6000843")]
		[Address(RVA = "0x1B5BB70", Offset = "0x1B57B70", Length = "0x18")]
		get;
		[Token(Token = "0x6000844")]
		[Address(RVA = "0x1B5BB88", Offset = "0x1B57B88", Length = "0x28")]
		set;
	}

	[Token(Token = "0x1700015A")]
	[field: Token(Token = "0x40004EA")]
	[field: FieldOffset(Offset = "0x40")]
	public ProductUserId OwnerUserId
	{
		[Token(Token = "0x6000845")]
		[Address(RVA = "0x1B5BBB0", Offset = "0x1B57BB0", Length = "0x8")]
		get;
		[Token(Token = "0x6000846")]
		[Address(RVA = "0x1B5BBB8", Offset = "0x1B57BB8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700015B")]
	[field: Token(Token = "0x40004EB")]
	[field: FieldOffset(Offset = "0x48")]
	public Utf8String OwnerServerClientId
	{
		[Token(Token = "0x6000847")]
		[Address(RVA = "0x1B5BBC0", Offset = "0x1B57BC0", Length = "0x8")]
		get;
		[Token(Token = "0x6000848")]
		[Address(RVA = "0x1B5BBC8", Offset = "0x1B57BC8", Length = "0x8")]
		set;
	}
}
