using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000550")]
public struct FinalizeDeferredUserLogoutOptions
{
	[Token(Token = "0x17000547")]
	[field: Token(Token = "0x4000E73")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String PlatformType
	{
		[Token(Token = "0x60016B0")]
		[Address(RVA = "0x1B9B6EC", Offset = "0x1B976EC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016B1")]
		[Address(RVA = "0x1B9B6F4", Offset = "0x1B976F4", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000548")]
	[field: Token(Token = "0x4000E74")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String LocalPlatformUserId
	{
		[Token(Token = "0x60016B2")]
		[Address(RVA = "0x1B9B6FC", Offset = "0x1B976FC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016B3")]
		[Address(RVA = "0x1B9B704", Offset = "0x1B97704", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000549")]
	[field: Token(Token = "0x4000E75")]
	[field: FieldOffset(Offset = "0x10")]
	public LoginStatus ExpectedLoginStatus
	{
		[Token(Token = "0x60016B4")]
		[Address(RVA = "0x1B9B70C", Offset = "0x1B9770C", Length = "0x8")]
		get;
		[Token(Token = "0x60016B5")]
		[Address(RVA = "0x1B9B714", Offset = "0x1B97714", Length = "0x8")]
		set;
	}
}
