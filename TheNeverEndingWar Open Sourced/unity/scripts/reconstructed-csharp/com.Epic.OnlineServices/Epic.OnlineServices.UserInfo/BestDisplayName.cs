using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000029")]
public struct BestDisplayName
{
	[Token(Token = "0x1700000E")]
	[field: Token(Token = "0x400016A")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId UserId
	{
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x1B47BC8", Offset = "0x1B43BC8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x1B47BD0", Offset = "0x1B43BD0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700000F")]
	[field: Token(Token = "0x400016B")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x1B47BD8", Offset = "0x1B43BD8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x1B47BE0", Offset = "0x1B43BE0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000010")]
	[field: Token(Token = "0x400016C")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DisplayNameSanitized
	{
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x1B47BE8", Offset = "0x1B43BE8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x1B47BF0", Offset = "0x1B43BF0", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000011")]
	[field: Token(Token = "0x400016D")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String Nickname
	{
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x1B47BF8", Offset = "0x1B43BF8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x1B47C00", Offset = "0x1B43C00", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000012")]
	[field: Token(Token = "0x400016E")]
	[field: FieldOffset(Offset = "0x20")]
	public uint PlatformType
	{
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x1B47C08", Offset = "0x1B43C08", Length = "0x8")]
		get;
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x1B47C10", Offset = "0x1B43C10", Length = "0x8")]
		set;
	}
}
