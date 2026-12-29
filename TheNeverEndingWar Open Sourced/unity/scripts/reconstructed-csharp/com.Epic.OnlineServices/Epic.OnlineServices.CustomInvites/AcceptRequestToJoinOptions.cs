using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000622")]
public struct AcceptRequestToJoinOptions
{
	[Token(Token = "0x17000646")]
	[field: Token(Token = "0x40010F1")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A01")]
		[Address(RVA = "0x1BA89C0", Offset = "0x1BA49C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A02")]
		[Address(RVA = "0x1BA89C8", Offset = "0x1BA49C8", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000647")]
	[field: Token(Token = "0x40010F2")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A03")]
		[Address(RVA = "0x1BA89D0", Offset = "0x1BA49D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A04")]
		[Address(RVA = "0x1BA89D8", Offset = "0x1BA49D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
