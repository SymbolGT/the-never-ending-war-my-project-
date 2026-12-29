using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004C")]
public struct QueryUserInfoByExternalAccountOptions
{
	[Token(Token = "0x1700003B")]
	[field: Token(Token = "0x40001C8")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x1B49794", Offset = "0x1B45794", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x1B4979C", Offset = "0x1B4579C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700003C")]
	[field: Token(Token = "0x40001C9")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String ExternalAccountId
	{
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x1B497A4", Offset = "0x1B457A4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x1B497AC", Offset = "0x1B457AC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700003D")]
	[field: Token(Token = "0x40001CA")]
	[field: FieldOffset(Offset = "0x10")]
	public ExternalAccountType AccountType
	{
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x1B497B4", Offset = "0x1B457B4", Length = "0x8")]
		get;
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x1B497BC", Offset = "0x1B457BC", Length = "0x8")]
		set;
	}
}
