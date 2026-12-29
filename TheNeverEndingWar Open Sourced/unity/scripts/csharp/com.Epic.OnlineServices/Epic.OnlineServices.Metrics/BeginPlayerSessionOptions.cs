using Cpp2ILInjected;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C3")]
public struct BeginPlayerSessionOptions
{
	[Token(Token = "0x170003C9")]
	[field: Token(Token = "0x4000AB8")]
	[field: FieldOffset(Offset = "0x0")]
	public BeginPlayerSessionOptionsAccountId AccountId
	{
		[Token(Token = "0x6001112")]
		[Address(RVA = "0x1B82DD0", Offset = "0x1B7EDD0", Length = "0x14")]
		get;
		[Token(Token = "0x6001113")]
		[Address(RVA = "0x1B82DE4", Offset = "0x1B7EDE4", Length = "0x1C")]
		set;
	}

	[Token(Token = "0x170003CA")]
	[field: Token(Token = "0x4000AB9")]
	[field: FieldOffset(Offset = "0x18")]
	public Utf8String DisplayName
	{
		[Token(Token = "0x6001114")]
		[Address(RVA = "0x1B82E00", Offset = "0x1B7EE00", Length = "0x8")]
		get;
		[Token(Token = "0x6001115")]
		[Address(RVA = "0x1B82E08", Offset = "0x1B7EE08", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003CB")]
	[field: Token(Token = "0x4000ABA")]
	[field: FieldOffset(Offset = "0x20")]
	public UserControllerType ControllerType
	{
		[Token(Token = "0x6001116")]
		[Address(RVA = "0x1B82E10", Offset = "0x1B7EE10", Length = "0x8")]
		get;
		[Token(Token = "0x6001117")]
		[Address(RVA = "0x1B82E18", Offset = "0x1B7EE18", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003CC")]
	[field: Token(Token = "0x4000ABB")]
	[field: FieldOffset(Offset = "0x28")]
	public Utf8String ServerIp
	{
		[Token(Token = "0x6001118")]
		[Address(RVA = "0x1B82E20", Offset = "0x1B7EE20", Length = "0x8")]
		get;
		[Token(Token = "0x6001119")]
		[Address(RVA = "0x1B82E28", Offset = "0x1B7EE28", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170003CD")]
	[field: Token(Token = "0x4000ABC")]
	[field: FieldOffset(Offset = "0x30")]
	public Utf8String GameSessionId
	{
		[Token(Token = "0x600111A")]
		[Address(RVA = "0x1B82E30", Offset = "0x1B7EE30", Length = "0x8")]
		get;
		[Token(Token = "0x600111B")]
		[Address(RVA = "0x1B82E38", Offset = "0x1B7EE38", Length = "0x8")]
		set;
	}
}
