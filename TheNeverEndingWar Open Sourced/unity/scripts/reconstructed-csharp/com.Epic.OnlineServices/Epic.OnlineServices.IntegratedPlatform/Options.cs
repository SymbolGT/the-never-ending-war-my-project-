using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x200055E")]
public struct Options
{
	[Token(Token = "0x1700054D")]
	[field: Token(Token = "0x4000E93")]
	[field: FieldOffset(Offset = "0x0")]
	public Utf8String Type
	{
		[Token(Token = "0x60016DD")]
		[Address(RVA = "0x1B9C9C4", Offset = "0x1B989C4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016DE")]
		[Address(RVA = "0x1B9C9CC", Offset = "0x1B989CC", Length = "0x8")]
		set
		{
			field = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700054E")]
	[field: Token(Token = "0x4000E94")]
	[field: FieldOffset(Offset = "0x8")]
	public IntegratedPlatformManagementFlags Flags
	{
		[Token(Token = "0x60016DF")]
		[Address(RVA = "0x1B9C9D4", Offset = "0x1B989D4", Length = "0x8")]
		get;
		[Token(Token = "0x60016E0")]
		[Address(RVA = "0x1B9C9DC", Offset = "0x1B989DC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700054F")]
	[field: Token(Token = "0x4000E95")]
	[field: FieldOffset(Offset = "0x10")]
	public IntPtr InitOptions
	{
		[Token(Token = "0x60016E1")]
		[Address(RVA = "0x1B9C9E4", Offset = "0x1B989E4", Length = "0x8")]
		get;
		[Token(Token = "0x60016E2")]
		[Address(RVA = "0x1B9C9EC", Offset = "0x1B989EC", Length = "0x8")]
		set;
	}
}
