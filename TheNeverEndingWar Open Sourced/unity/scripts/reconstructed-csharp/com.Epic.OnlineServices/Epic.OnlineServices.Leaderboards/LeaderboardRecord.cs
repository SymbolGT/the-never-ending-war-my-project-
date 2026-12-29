using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards;

[Token(Token = "0x20004FA")]
public struct LeaderboardRecord
{
	[Token(Token = "0x170004F1")]
	[field: Token(Token = "0x4000DAB")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId UserId
	{
		[Token(Token = "0x600156D")]
		[Address(RVA = "0x1B95B18", Offset = "0x1B91B18", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600156E")]
		[Address(RVA = "0x1B95B20", Offset = "0x1B91B20", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004F2")]
	[field: Token(Token = "0x4000DAC")]
	[field: FieldOffset(Offset = "0x8")]
	public uint Rank
	{
		[Token(Token = "0x600156F")]
		[Address(RVA = "0x1B95B28", Offset = "0x1B91B28", Length = "0x8")]
		get;
		[Token(Token = "0x6001570")]
		[Address(RVA = "0x1B95B30", Offset = "0x1B91B30", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004F3")]
	[field: Token(Token = "0x4000DAD")]
	[field: FieldOffset(Offset = "0xC")]
	public int Score
	{
		[Token(Token = "0x6001571")]
		[Address(RVA = "0x1B95B38", Offset = "0x1B91B38", Length = "0x8")]
		get;
		[Token(Token = "0x6001572")]
		[Address(RVA = "0x1B95B40", Offset = "0x1B91B40", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170004F4")]
	[field: Token(Token = "0x4000DAE")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String UserDisplayName
	{
		[Token(Token = "0x6001573")]
		[Address(RVA = "0x1B95B48", Offset = "0x1B91B48", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001574")]
		[Address(RVA = "0x1B95B50", Offset = "0x1B91B50", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
