using System;

namespace Epic.OnlineServices.Version;

[Token(Token = "0x2000028")]
public sealed class VersionInterface
{
	[Token(Token = "0x4000162")]
	public static readonly Utf8String COMPANY_NAME;

	[Token(Token = "0x4000163")]
	public static readonly Utf8String COPYRIGHT_STRING;

	[Token(Token = "0x4000164")]
	public const int HOTFIX = 2;

	[Token(Token = "0x4000165")]
	public const int MAJOR = 1;

	[Token(Token = "0x4000166")]
	public const int MINOR = 20;

	[Token(Token = "0x4000167")]
	public const int PATCH = 1;

	[Token(Token = "0x4000168")]
	public static readonly Utf8String PRODUCT_IDENTIFIER;

	[Token(Token = "0x4000169")]
	public static readonly Utf8String PRODUCT_NAME;

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x1B47A24", Offset = "0x1B43A24", Length = "0x6C")]
	public static Utf8String GetVersion()
	{
		IntPtr intPtr = Bindings.EOS_GetVersion();
		Helper.Get(intPtr, out Utf8String to);
		return to;
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x1B47A90", Offset = "0x1B43A90", Length = "0x8")]
	public VersionInterface()
	{
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x1B47A98", Offset = "0x1B43A98", Length = "0x130")]
	static VersionInterface()
	{
		// not recovered: Unmanaged memory load: [3CDBC50]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDBC38]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDBC40]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDBC48]
		object obj4 = 0;
		Utf8String utf8String = (string)obj;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v4+98]
		object obj6 = 0;
		obj6 = utf8String;
		object obj7 = obj2;
		// not recovered: Method not found @1833880
		Utf8String utf8String2 = (string)obj3;
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v75 @ X8_v7+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X8_v7+98]
		object obj10 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		Utf8String utf8String3 = (string)obj4;
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v83 @ X8_v9+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v83 @ X8_v9+98]
		object obj13 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		Utf8String utf8String4 = (string)obj4;
		object obj14 = obj2;
		// not recovered: Unmanaged memory load: [v91 @ X8_v11+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v91 @ X8_v11+98]
		object obj16 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
	}
}
