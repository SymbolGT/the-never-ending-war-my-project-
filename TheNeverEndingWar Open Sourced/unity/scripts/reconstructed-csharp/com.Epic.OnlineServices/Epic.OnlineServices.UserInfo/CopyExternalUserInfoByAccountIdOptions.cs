using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200002F")]
public struct CopyExternalUserInfoByAccountIdOptions
{
	[Token(Token = "0x17000018")]
	[field: Token(Token = "0x4000181")]
	[field: FieldOffset(Offset = "0x0")]
	public EpicAccountId LocalUserId
	{
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x1B47F44", Offset = "0x1B43F44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x1B47F4C", Offset = "0x1B43F4C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000019")]
	[field: Token(Token = "0x4000182")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1B47F54", Offset = "0x1B43F54", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x1B47F5C", Offset = "0x1B43F5C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700001A")]
	[field: Token(Token = "0x4000183")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String AccountId
	{
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x1B47F64", Offset = "0x1B43F64", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x1B47F6C", Offset = "0x1B43F6C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
