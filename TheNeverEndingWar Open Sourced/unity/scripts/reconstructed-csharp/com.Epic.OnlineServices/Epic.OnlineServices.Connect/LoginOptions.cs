using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AB")]
public struct LoginOptions
{
	[Token(Token = "0x170006CB")]
	[field: Token(Token = "0x4001221")]
	[field: FieldOffset(Offset = "0x0")]
	public unsafe Credentials? Credentials
	{
		[CompilerGenerated]
		[Token(Token = "0x6001C02")]
		[Address(RVA = "0x1BB2198", Offset = "0x1BAE198", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Connect.LoginOptions)+10]
			_ = 0;
			return (Credentials?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001C03")]
		[Address(RVA = "0x1BB21AC", Offset = "0x1BAE1AC", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Connect.Credentials>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006CC")]
	[field: Token(Token = "0x4001222")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe UserLoginInfo? UserLoginInfo
	{
		[CompilerGenerated]
		[Token(Token = "0x6001C04")]
		[Address(RVA = "0x1BB21D0", Offset = "0x1BAE1D0", Length = "0x14")]
		readonly get
		{
			object obj = field;
			// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.Connect.LoginOptions)+28]
			_ = 0;
			return (UserLoginInfo?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[CompilerGenerated]
		[Token(Token = "0x6001C05")]
		[Address(RVA = "0x1BB21E4", Offset = "0x1BAE1E4", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.Connect.UserLoginInfo>)+10]
			_ = 0;
			field = value;
			// not recovered: Method not found @1833880
		}
	}
}
