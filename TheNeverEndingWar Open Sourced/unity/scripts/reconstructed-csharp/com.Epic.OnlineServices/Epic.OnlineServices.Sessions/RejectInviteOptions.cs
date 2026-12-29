using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000172")]
public struct RejectInviteOptions
{
	[Token(Token = "0x17000143")]
	[field: Token(Token = "0x40004BA")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x1B5B0D8", Offset = "0x1B570D8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000800")]
		[Address(RVA = "0x1B5B0E0", Offset = "0x1B570E0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000144")]
	[field: Token(Token = "0x40004BB")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String InviteId
	{
		[Token(Token = "0x6000801")]
		[Address(RVA = "0x1B5B0E8", Offset = "0x1B570E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000802")]
		[Address(RVA = "0x1B5B0F0", Offset = "0x1B570F0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
