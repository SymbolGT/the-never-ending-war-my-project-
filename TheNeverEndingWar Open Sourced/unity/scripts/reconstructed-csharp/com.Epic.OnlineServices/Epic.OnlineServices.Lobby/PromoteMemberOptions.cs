using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CD")]
public struct PromoteMemberOptions
{
	[Token(Token = "0x170004BA")]
	[field: Token(Token = "0x4000D34")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String LobbyId
	{
		[Token(Token = "0x60014D4")]
		[Address(RVA = "0x1B94984", Offset = "0x1B90984", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014D5")]
		[Address(RVA = "0x1B9498C", Offset = "0x1B9098C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004BB")]
	[field: Token(Token = "0x4000D35")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60014D6")]
		[Address(RVA = "0x1B94994", Offset = "0x1B90994", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014D7")]
		[Address(RVA = "0x1B9499C", Offset = "0x1B9099C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004BC")]
	[field: Token(Token = "0x4000D36")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x60014D8")]
		[Address(RVA = "0x1B949A4", Offset = "0x1B909A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014D9")]
		[Address(RVA = "0x1B949AC", Offset = "0x1B909AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
