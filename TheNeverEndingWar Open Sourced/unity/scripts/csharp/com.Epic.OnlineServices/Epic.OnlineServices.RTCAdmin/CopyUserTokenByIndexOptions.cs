using Cpp2ILInjected;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002A6")]
public struct CopyUserTokenByIndexOptions
{
	[Token(Token = "0x1700028E")]
	[field: Token(Token = "0x40007E4")]
	[field: FieldOffset(Offset = "0x0")]
	public uint UserTokenIndex
	{
		[Token(Token = "0x6000CAA")]
		[Address(RVA = "0x1B6F720", Offset = "0x1B6B720", Length = "0x8")]
		get;
		[Token(Token = "0x6000CAB")]
		[Address(RVA = "0x1B6F728", Offset = "0x1B6B728", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700028F")]
	[field: Token(Token = "0x40007E5")]
	[field: FieldOffset(Offset = "0x4")]
	public uint QueryId
	{
		[Token(Token = "0x6000CAC")]
		[Address(RVA = "0x1B6F730", Offset = "0x1B6B730", Length = "0x8")]
		get;
		[Token(Token = "0x6000CAD")]
		[Address(RVA = "0x1B6F738", Offset = "0x1B6B738", Length = "0x8")]
		set;
	}
}
