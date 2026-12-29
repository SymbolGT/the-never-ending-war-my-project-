using System;
using System.Runtime.InteropServices;

namespace Deloadify;

[Token(Token = "0x2000289")]
internal static class SafeKey
{
	[StructLayout((LayoutKind)2)]
	[Token(Token = "0x200028A")]
	private struct Bits
	{
		[System.Runtime.InteropServices.FieldOffset(0)]
		[Token(Token = "0x4001903")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public float number;

		[System.Runtime.InteropServices.FieldOffset(0)]
		[Token(Token = "0x4001904")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int bits;
	}

	[Token(Token = "0x4001902")]
	private static int state;

	[Token(Token = "0x60013B5")]
	[Address(RVA = "0x1A80C14", Offset = "0x1A7CC14", Length = "0x94")]
	public static int Next()
	{
		// not recovered: Unmanaged memory load: [3CD9018]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		object obj4 = obj3 ^ obj3;
		obj3 = obj4;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X8_v5+98]
		object obj6 = 0;
		object obj7 = obj6 ^ obj6;
		obj6 = obj7;
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X8_v7+98]
		object obj9 = 0;
		object obj10 = obj9 ^ obj9;
		obj9 = obj10;
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v9+98]
		object obj12 = 0;
		return (int)obj12;
	}

	[Token(Token = "0x60013B6")]
	[Address(RVA = "0x1A80CA8", Offset = "0x1A7CCA8", Length = "0x1C")]
	public static int Sum(int _1, int _2)
	{
		object obj = _1 * 486187739;
		object obj2 = _2 * 16777619;
		return (int)(obj + obj2);
	}

	[Token(Token = "0x60013B7")]
	[Address(RVA = "0x1A80CC4", Offset = "0x1A7CCC4", Length = "0x8")]
	public static int Pack(float _1)
	{
		return (int)_1;
	}

	[Token(Token = "0x60013B8")]
	[Address(RVA = "0x1A80CCC", Offset = "0x1A7CCCC", Length = "0x8")]
	public static float Unpack(int _1)
	{
		return _1;
	}

	[Token(Token = "0x60013B9")]
	[Address(RVA = "0x1A80CD4", Offset = "0x1A7CCD4", Length = "0x6C")]
	static SafeKey()
	{
		// not recovered: Unmanaged memory load: [3CD9018]
		object obj = 0;
		Guid guid = Guid.NewGuid();
		Guid guid2 = default;
		int hashCode = guid2.GetHashCode();
		object obj2 = obj;
		int num = hashCode | 1;
		// not recovered: Unmanaged memory load: [v42 @ X8_v3+98]
		object obj3 = 0;
		obj3 = num;
	}
}
