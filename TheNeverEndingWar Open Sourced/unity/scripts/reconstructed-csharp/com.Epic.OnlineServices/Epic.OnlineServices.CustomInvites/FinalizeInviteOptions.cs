using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.CustomInvites;

[Token(Token = "0x2000639")]
public struct FinalizeInviteOptions
{
	[Token(Token = "0x1700064E")]
	[field: Token(Token = "0x4001119")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001A40")]
		[Address(RVA = "0x1BAB028", Offset = "0x1BA7028", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A41")]
		[Address(RVA = "0x1BAB030", Offset = "0x1BA7030", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700064F")]
	[field: Token(Token = "0x400111A")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001A42")]
		[Address(RVA = "0x1BAB038", Offset = "0x1BA7038", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A43")]
		[Address(RVA = "0x1BAB040", Offset = "0x1BA7040", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000650")]
	[field: Token(Token = "0x400111B")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String CustomInviteId
	{
		[Token(Token = "0x6001A44")]
		[Address(RVA = "0x1BAB048", Offset = "0x1BA7048", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001A45")]
		[Address(RVA = "0x1BAB050", Offset = "0x1BA7050", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000651")]
	[field: Token(Token = "0x400111C")]
	[field: FieldOffset(Offset = "0x18")]
	public Result ProcessingResult
	{
		[Token(Token = "0x6001A46")]
		[Address(RVA = "0x1BAB058", Offset = "0x1BA7058", Length = "0x8")]
		get;
		[Token(Token = "0x6001A47")]
		[Address(RVA = "0x1BAB060", Offset = "0x1BA7060", Length = "0x8")]
		set;
	}
}
