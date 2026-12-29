using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007D9")]
public struct LoginOptions
{
	[Token(Token = "0x17000818")]
	[field: Token(Token = "0x40015F7")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe Credentials? Credentials
	{
		[CompilerGenerated]
		[Token(Token = "0x60020AA")]
		[Address(RVA = "0x1BC4D38", Offset = "0x1BC0D38", Length = "0x14")]
		readonly get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.LoginOptions)+20]
			_ = 0;
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.LoginOptions)+10]
			_ = 0;
			return (Credentials?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x60020AB")]
		[Address(RVA = "0x1BC4D4C", Offset = "0x1BC0D4C", Length = "0x24")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.Credentials>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.Credentials>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000819")]
	[field: Token(Token = "0x40015F8")]
	[field: FieldOffset(Offset = "0x30")]
	public AuthScopeFlags ScopeFlags
	{
		[Token(Token = "0x60020AC")]
		[Address(RVA = "0x1BC4D70", Offset = "0x1BC0D70", Length = "0x8")]
		get;
		[Token(Token = "0x60020AD")]
		[Address(RVA = "0x1BC4D78", Offset = "0x1BC0D78", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700081A")]
	[field: Token(Token = "0x40015F9")]
	[field: FieldOffset(Offset = "0x38")]
	public LoginFlags LoginFlags
	{
		[Token(Token = "0x60020AE")]
		[Address(RVA = "0x1BC4D80", Offset = "0x1BC0D80", Length = "0x8")]
		get;
		[Token(Token = "0x60020AF")]
		[Address(RVA = "0x1BC4D88", Offset = "0x1BC0D88", Length = "0x8")]
		set;
	}
}
