using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000434")]
public struct LobbyDetailsCopyMemberAttributeByKeyOptions
{
	[Token(Token = "0x1700044E")]
	[field: Token(Token = "0x4000C08")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x60012A7")]
		[Address(RVA = "0x1B877E8", Offset = "0x1B837E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012A8")]
		[Address(RVA = "0x1B877F0", Offset = "0x1B837F0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700044F")]
	[field: Token(Token = "0x4000C09")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String AttrKey
	{
		[Token(Token = "0x60012A9")]
		[Address(RVA = "0x1B877F8", Offset = "0x1B837F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60012AA")]
		[Address(RVA = "0x1B87800", Offset = "0x1B83800", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
