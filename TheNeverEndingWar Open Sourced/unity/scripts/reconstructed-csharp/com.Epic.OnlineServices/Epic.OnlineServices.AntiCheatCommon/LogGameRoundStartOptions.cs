using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x200072B")]
public struct LogGameRoundStartOptions
{
	[Token(Token = "0x17000738")]
	[field: Token(Token = "0x400137F")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String SessionIdentifier
	{
		[Token(Token = "0x6001DC2")]
		[Address(RVA = "0x1BBAA5C", Offset = "0x1BB6A5C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001DC3")]
		[Address(RVA = "0x1BBAA64", Offset = "0x1BB6A64", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000739")]
	[field: Token(Token = "0x4001380")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LevelName
	{
		[Token(Token = "0x6001DC4")]
		[Address(RVA = "0x1BBAA6C", Offset = "0x1BB6A6C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001DC5")]
		[Address(RVA = "0x1BBAA74", Offset = "0x1BB6A74", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700073A")]
	[field: Token(Token = "0x4001381")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ModeName
	{
		[Token(Token = "0x6001DC6")]
		[Address(RVA = "0x1BBAA7C", Offset = "0x1BB6A7C", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001DC7")]
		[Address(RVA = "0x1BBAA84", Offset = "0x1BB6A84", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700073B")]
	[field: Token(Token = "0x4001382")]
	[field: FieldOffset(Offset = "0x18")]
	public uint RoundTimeSeconds
	{
		[Token(Token = "0x6001DC8")]
		[Address(RVA = "0x1BBAA8C", Offset = "0x1BB6A8C", Length = "0x8")]
		get;
		[Token(Token = "0x6001DC9")]
		[Address(RVA = "0x1BBAA94", Offset = "0x1BB6A94", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700073C")]
	[field: Token(Token = "0x4001383")]
	[field: FieldOffset(Offset = "0x1C")]
	public AntiCheatCommonGameRoundCompetitionType CompetitionType
	{
		[Token(Token = "0x6001DCA")]
		[Address(RVA = "0x1BBAA9C", Offset = "0x1BB6A9C", Length = "0x8")]
		get;
		[Token(Token = "0x6001DCB")]
		[Address(RVA = "0x1BBAAA4", Offset = "0x1BB6AA4", Length = "0x8")]
		set;
	}
}
