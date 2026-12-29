using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D7")]
public struct RejectInviteOptions
{
	[Token(Token = "0x170004CC")]
	[field: Token(Token = "0x4000D54")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String InviteId
	{
		[Token(Token = "0x6001502")]
		[Address(RVA = "0x1B94E58", Offset = "0x1B90E58", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001503")]
		[Address(RVA = "0x1B94E60", Offset = "0x1B90E60", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004CD")]
	[field: Token(Token = "0x4000D55")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001504")]
		[Address(RVA = "0x1B94E68", Offset = "0x1B90E68", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001505")]
		[Address(RVA = "0x1B94E70", Offset = "0x1B90E70", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
