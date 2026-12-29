using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000033")]
public struct CopyExternalUserInfoByIndexOptions
{
	[Token(Token = "0x1700001E")]
	[field: Token(Token = "0x400018F")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x1B48184", Offset = "0x1B44184", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x1B4818C", Offset = "0x1B4418C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700001F")]
	[field: Token(Token = "0x4000190")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x1B48194", Offset = "0x1B44194", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000391")]
		[Address(RVA = "0x1B4819C", Offset = "0x1B4419C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000020")]
	[field: Token(Token = "0x4000191")]
	[field: FieldOffset(Offset = "0x10")]
	public uint Index
	{
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x1B481A4", Offset = "0x1B441A4", Length = "0x8")]
		get;
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x1B481AC", Offset = "0x1B441AC", Length = "0x8")]
		set;
	}
}
