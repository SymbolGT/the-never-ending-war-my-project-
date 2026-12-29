using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A2")]
public struct DesktopCrossplayStatusInfo
{
	[Token(Token = "0x170007C8")]
	[field: Token(Token = "0x4001510")]
	[field: FieldOffset(Offset = "0x0")]
	public DesktopCrossplayStatus Status
	{
		[Token(Token = "0x6001FC2")]
		[Address(RVA = "0x1BC1D54", Offset = "0x1BBDD54", Length = "0x8")]
		get;
		[Token(Token = "0x6001FC3")]
		[Address(RVA = "0x1BC1D5C", Offset = "0x1BBDD5C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007C9")]
	[field: Token(Token = "0x4001511")]
	[field: FieldOffset(Offset = "0x4")]
	public int ServiceInitResult
	{
		[Token(Token = "0x6001FC4")]
		[Address(RVA = "0x1BC1D64", Offset = "0x1BBDD64", Length = "0x8")]
		get;
		[Token(Token = "0x6001FC5")]
		[Address(RVA = "0x1BC1D6C", Offset = "0x1BBDD6C", Length = "0x8")]
		set;
	}
}
