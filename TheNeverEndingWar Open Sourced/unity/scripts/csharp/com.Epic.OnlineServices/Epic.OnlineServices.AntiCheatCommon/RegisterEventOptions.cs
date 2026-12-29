using Cpp2ILInjected;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000745")]
public struct RegisterEventOptions
{
	[Token(Token = "0x1700077A")]
	[field: Token(Token = "0x4001406")]
	[field: FieldOffset(Offset = "0x0")]
	public uint EventId
	{
		[Token(Token = "0x6001E60")]
		[Address(RVA = "0x1BBB548", Offset = "0x1BB7548", Length = "0x8")]
		get;
		[Token(Token = "0x6001E61")]
		[Address(RVA = "0x1BBB550", Offset = "0x1BB7550", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700077B")]
	[field: Token(Token = "0x4001407")]
	[field: FieldOffset(Offset = "0x8")]
	public Utf8String EventName
	{
		[Token(Token = "0x6001E62")]
		[Address(RVA = "0x1BBB558", Offset = "0x1BB7558", Length = "0x8")]
		get;
		[Token(Token = "0x6001E63")]
		[Address(RVA = "0x1BBB560", Offset = "0x1BB7560", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700077C")]
	[field: Token(Token = "0x4001408")]
	[field: FieldOffset(Offset = "0x10")]
	public AntiCheatCommonEventType EventType
	{
		[Token(Token = "0x6001E64")]
		[Address(RVA = "0x1BBB568", Offset = "0x1BB7568", Length = "0x8")]
		get;
		[Token(Token = "0x6001E65")]
		[Address(RVA = "0x1BBB570", Offset = "0x1BB7570", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700077D")]
	[field: Token(Token = "0x4001409")]
	[field: FieldOffset(Offset = "0x18")]
	public RegisterEventParamDef[] ParamDefs
	{
		[Token(Token = "0x6001E66")]
		[Address(RVA = "0x1BBB578", Offset = "0x1BB7578", Length = "0x8")]
		get;
		[Token(Token = "0x6001E67")]
		[Address(RVA = "0x1BBB580", Offset = "0x1BB7580", Length = "0x8")]
		set;
	}
}
