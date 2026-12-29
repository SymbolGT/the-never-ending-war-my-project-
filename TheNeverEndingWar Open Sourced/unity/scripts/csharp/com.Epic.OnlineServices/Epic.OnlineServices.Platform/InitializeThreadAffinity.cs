using Cpp2ILInjected;

namespace Epic.OnlineServices.Platform;

[Token(Token = "0x20007A8")]
public struct InitializeThreadAffinity
{
	[Token(Token = "0x170007D2")]
	[field: Token(Token = "0x4001526")]
	[field: FieldOffset(Offset = "0x0")]
	public ulong NetworkWork
	{
		[Token(Token = "0x6001FDB")]
		[Address(RVA = "0x1BC1EA4", Offset = "0x1BBDEA4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FDC")]
		[Address(RVA = "0x1BC1EAC", Offset = "0x1BBDEAC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D3")]
	[field: Token(Token = "0x4001527")]
	[field: FieldOffset(Offset = "0x8")]
	public ulong StorageIo
	{
		[Token(Token = "0x6001FDD")]
		[Address(RVA = "0x1BC1EB4", Offset = "0x1BBDEB4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FDE")]
		[Address(RVA = "0x1BC1EBC", Offset = "0x1BBDEBC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D4")]
	[field: Token(Token = "0x4001528")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong WebSocketIo
	{
		[Token(Token = "0x6001FDF")]
		[Address(RVA = "0x1BC1EC4", Offset = "0x1BBDEC4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FE0")]
		[Address(RVA = "0x1BC1ECC", Offset = "0x1BBDECC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D5")]
	[field: Token(Token = "0x4001529")]
	[field: FieldOffset(Offset = "0x18")]
	public ulong P2PIo
	{
		[Token(Token = "0x6001FE1")]
		[Address(RVA = "0x1BC1ED4", Offset = "0x1BBDED4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FE2")]
		[Address(RVA = "0x1BC1EDC", Offset = "0x1BBDEDC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D6")]
	[field: Token(Token = "0x400152A")]
	[field: FieldOffset(Offset = "0x20")]
	public ulong HttpRequestIo
	{
		[Token(Token = "0x6001FE3")]
		[Address(RVA = "0x1BC1EE4", Offset = "0x1BBDEE4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FE4")]
		[Address(RVA = "0x1BC1EEC", Offset = "0x1BBDEEC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D7")]
	[field: Token(Token = "0x400152B")]
	[field: FieldOffset(Offset = "0x28")]
	public ulong RTCIo
	{
		[Token(Token = "0x6001FE5")]
		[Address(RVA = "0x1BC1EF4", Offset = "0x1BBDEF4", Length = "0x8")]
		get;
		[Token(Token = "0x6001FE6")]
		[Address(RVA = "0x1BC1EFC", Offset = "0x1BBDEFC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D8")]
	[field: Token(Token = "0x400152C")]
	[field: FieldOffset(Offset = "0x30")]
	public ulong EmbeddedOverlayMainThread
	{
		[Token(Token = "0x6001FE7")]
		[Address(RVA = "0x1BC1F04", Offset = "0x1BBDF04", Length = "0x8")]
		get;
		[Token(Token = "0x6001FE8")]
		[Address(RVA = "0x1BC1F0C", Offset = "0x1BBDF0C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007D9")]
	[field: Token(Token = "0x400152D")]
	[field: FieldOffset(Offset = "0x38")]
	public ulong EmbeddedOverlayWorkerThreads
	{
		[Token(Token = "0x6001FE9")]
		[Address(RVA = "0x1BC1F14", Offset = "0x1BBDF14", Length = "0x8")]
		get;
		[Token(Token = "0x6001FEA")]
		[Address(RVA = "0x1BC1F1C", Offset = "0x1BBDF1C", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007DA")]
	[field: Token(Token = "0x400152E")]
	[field: FieldOffset(Offset = "0x40")]
	public ulong CryptographyWork
	{
		[Token(Token = "0x6001FEB")]
		[Address(RVA = "0x1BC1F24", Offset = "0x1BBDF24", Length = "0x8")]
		get;
		[Token(Token = "0x6001FEC")]
		[Address(RVA = "0x1BC1F2C", Offset = "0x1BBDF2C", Length = "0x8")]
		set;
	}
}
