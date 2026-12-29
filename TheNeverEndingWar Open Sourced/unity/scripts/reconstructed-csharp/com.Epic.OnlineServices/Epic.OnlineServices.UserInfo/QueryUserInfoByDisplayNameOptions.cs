using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000048")]
public struct QueryUserInfoByDisplayNameOptions
{
	[Token(Token = "0x17000032")]
	[field: Token(Token = "0x40001B7")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003D9")]
		[Address(RVA = "0x1B494E8", Offset = "0x1B454E8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0x1B494F0", Offset = "0x1B454F0", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000033")]
	[field: Token(Token = "0x40001B8")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x60003DB")]
		[Address(RVA = "0x1B494F8", Offset = "0x1B454F8", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003DC")]
		[Address(RVA = "0x1B49500", Offset = "0x1B45500", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
