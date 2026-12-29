using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000037")]
public struct ExternalUserInfo
{
	[Token(Token = "0x17000023")]
	[field: Token(Token = "0x400019B")]
	[field: FieldOffset(Offset = "0x0")]
	public ExternalAccountType AccountType
	{
		[Token(Token = "0x600039C")]
		[Address(RVA = "0x1B483A0", Offset = "0x1B443A0", Length = "0x8")]
		get;
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x1B483A8", Offset = "0x1B443A8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000024")]
	[field: Token(Token = "0x400019C")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String AccountId
	{
		[Token(Token = "0x600039E")]
		[Address(RVA = "0x1B483B0", Offset = "0x1B443B0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600039F")]
		[Address(RVA = "0x1B483B8", Offset = "0x1B443B8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000025")]
	[field: Token(Token = "0x400019D")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x60003A0")]
		[Address(RVA = "0x1B483C0", Offset = "0x1B443C0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003A1")]
		[Address(RVA = "0x1B483C8", Offset = "0x1B443C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000026")]
	[field: Token(Token = "0x400019E")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe Utf8String DisplayNameSanitized
	{
		[Token(Token = "0x60003A2")]
		[Address(RVA = "0x1B483D0", Offset = "0x1B443D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003A3")]
		[Address(RVA = "0x1B483D8", Offset = "0x1B443D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
