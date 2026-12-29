using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Auth;

[Token(Token = "0x20007B7")]
public struct AndroidLoginOptions
{
	[Token(Token = "0x170007F4")]
	[field: Token(Token = "0x4001581")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe AndroidCredentials? Credentials
	{
		[CompilerGenerated]
		[Token(Token = "0x6002031")]
		[Address(RVA = "0x1BC27B0", Offset = "0x1BBE7B0", Length = "0x1C")]
		readonly get
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.AndroidLoginOptions)+20]
			_ = 0;
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.AndroidLoginOptions)+10]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Auth.AndroidLoginOptions)+30]
			_ = 0;
			return (AndroidCredentials?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6002032")]
		[Address(RVA = "0x1BC27CC", Offset = "0x1BBE7CC", Length = "0x2C")]
		set
		{
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.AndroidCredentials>)+30]
			_ = 0;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.AndroidCredentials>)+20]
			_ = 0;
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			field = value;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Auth.AndroidCredentials>)+10]
			_ = 0;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170007F5")]
	[field: Token(Token = "0x4001582")]
	[field: FieldOffset(Offset = "0x38")]
	public AuthScopeFlags ScopeFlags
	{
		[Token(Token = "0x6002033")]
		[Address(RVA = "0x1BC27F8", Offset = "0x1BBE7F8", Length = "0x8")]
		get;
		[Token(Token = "0x6002034")]
		[Address(RVA = "0x1BC2800", Offset = "0x1BBE800", Length = "0x8")]
		set;
	}

	[Token(Token = "0x170007F6")]
	[field: Token(Token = "0x4001583")]
	[field: FieldOffset(Offset = "0x40")]
	public LoginFlags LoginFlags
	{
		[Token(Token = "0x6002035")]
		[Address(RVA = "0x1BC2808", Offset = "0x1BBE808", Length = "0x8")]
		get;
		[Token(Token = "0x6002036")]
		[Address(RVA = "0x1BC2810", Offset = "0x1BBE810", Length = "0x8")]
		set;
	}
}
