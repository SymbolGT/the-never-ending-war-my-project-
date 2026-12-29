using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x2000685")]
public struct CopyProductUserExternalAccountByAccountIdOptions
{
	[Token(Token = "0x1700069D")]
	[field: Token(Token = "0x40011C1")]
	[field: FieldOffset(Offset = "0x0")]
	public ProductUserId TargetUserId
	{
		[Token(Token = "0x6001B80")]
		[Address(RVA = "0x1BB0D84", Offset = "0x1BACD84", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B81")]
		[Address(RVA = "0x1BB0D8C", Offset = "0x1BACD8C", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700069E")]
	[field: Token(Token = "0x40011C2")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String AccountId
	{
		[Token(Token = "0x6001B82")]
		[Address(RVA = "0x1BB0D94", Offset = "0x1BACD94", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001B83")]
		[Address(RVA = "0x1BB0D9C", Offset = "0x1BACD9C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}
}
