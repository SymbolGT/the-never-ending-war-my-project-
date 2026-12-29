using System;

namespace Obfuz;

[Token(Token = "0x200000B")]
public static class ExprUtility
{
	[Token(Token = "0x600003E")]
	[Address(RVA = "0x2F5E064", Offset = "0x2F5A064", Length = "0x8")]
	public static int Add(int a, int b)
	{
		return b + a;
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x2F5E06C", Offset = "0x2F5A06C", Length = "0x8")]
	public static long Add(long a, long b)
	{
		return b + a;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x2F5E074", Offset = "0x2F5A074", Length = "0x8")]
	public static float Add(float a, float b)
	{
		return a + b;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x2F5E07C", Offset = "0x2F5A07C", Length = "0x8")]
	public static double Add(double a, double b)
	{
		return a + b;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x2F5E084", Offset = "0x2F5A084", Length = "0x38")]
	public static IntPtr Add(IntPtr a, IntPtr b)
	{
		long num = (long)a;
		long num2 = (long)b;
		long num3 = num2 + num;
		return (IntPtr)num3;
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x2F5E0BC", Offset = "0x2F5A0BC", Length = "0x8")]
	public static IntPtr Add(IntPtr a, int b)
	{
		return a + b;
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x2F5E0C4", Offset = "0x2F5A0C4", Length = "0x8")]
	public static int Subtract(int a, int b)
	{
		return a - b;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x2F5E0CC", Offset = "0x2F5A0CC", Length = "0x8")]
	public static long Subtract(long a, long b)
	{
		return a - b;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x2F5E0D4", Offset = "0x2F5A0D4", Length = "0x8")]
	public static float Subtract(float a, float b)
	{
		return a - b;
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x2F5E0DC", Offset = "0x2F5A0DC", Length = "0x8")]
	public static double Subtract(double a, double b)
	{
		return a - b;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x2F5E0E4", Offset = "0x2F5A0E4", Length = "0x38")]
	public static IntPtr Subtract(IntPtr a, IntPtr b)
	{
		long num = (long)a;
		long num2 = (long)b;
		long num3 = num - num2;
		return (IntPtr)num3;
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x2F5E11C", Offset = "0x2F5A11C", Length = "0x8")]
	public static IntPtr Subtract(IntPtr a, int b)
	{
		return a - b;
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x2F5E124", Offset = "0x2F5A124", Length = "0x8")]
	public static int Multiply(int a, int b)
	{
		return b * a;
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x2F5E12C", Offset = "0x2F5A12C", Length = "0x8")]
	public static long Multiply(long a, long b)
	{
		return b * a;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x2F5E134", Offset = "0x2F5A134", Length = "0x8")]
	public static float Multiply(float a, float b)
	{
		return a * b;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x2F5E13C", Offset = "0x2F5A13C", Length = "0x8")]
	public static double Multiply(double a, double b)
	{
		return a * b;
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x2F5E144", Offset = "0x2F5A144", Length = "0x38")]
	public static IntPtr Multiply(IntPtr a, IntPtr b)
	{
		long num = (long)a;
		long num2 = (long)b;
		long num3 = num2 * num;
		return (IntPtr)num3;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x2F5E17C", Offset = "0x2F5A17C", Length = "0x24")]
	public static IntPtr Multiply(IntPtr a, int b)
	{
		long num = (long)a;
		long num2 = num * b;
		return (IntPtr)num2;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x2F5E1A0", Offset = "0x2F5A1A0", Length = "0x8")]
	public static int Divide(int a, int b)
	{
		return a / b;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x2F5E1A8", Offset = "0x2F5A1A8", Length = "0x8")]
	public static long Divide(long a, long b)
	{
		return a / b;
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x2F5E1B0", Offset = "0x2F5A1B0", Length = "0x8")]
	public static float Divide(float a, float b)
	{
		return a / b;
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x2F5E1B8", Offset = "0x2F5A1B8", Length = "0x8")]
	public static double Divide(double a, double b)
	{
		return a / b;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x2F5E1C0", Offset = "0x2F5A1C0", Length = "0x8")]
	public static int DivideUn(int a, int b)
	{
		return a / b;
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x2F5E1C8", Offset = "0x2F5A1C8", Length = "0x8")]
	public static long DivideUn(long a, long b)
	{
		return a / b;
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x2F5E1D0", Offset = "0x2F5A1D0", Length = "0xC")]
	public static int Rem(int a, int b)
	{
		int num = a / b;
		object obj = num * b;
		return a - obj;
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x2F5E1DC", Offset = "0x2F5A1DC", Length = "0xC")]
	public static long Rem(long a, long b)
	{
		long num = a / b;
		object obj = num * b;
		return a - obj;
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x2F5E1E8", Offset = "0x2F5A1E8", Length = "0x4")]
	public static float Rem(float a, float b)
	{
		// not recovered: Method not found @3AE3EA0
		return a;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x2F5E1EC", Offset = "0x2F5A1EC", Length = "0x4")]
	public static double Rem(double a, double b)
	{
		// not recovered: Method not found @3AE3EB0
		return a;
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x2F5E1F0", Offset = "0x2F5A1F0", Length = "0xC")]
	public static int RemUn(int a, int b)
	{
		int num = a / b;
		object obj = num * b;
		return a - obj;
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x2F5E1FC", Offset = "0x2F5A1FC", Length = "0xC")]
	public static long RemUn(long a, long b)
	{
		long num = a / b;
		object obj = num * b;
		return a - obj;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x2F5E208", Offset = "0x2F5A208", Length = "0x8")]
	public static int Negate(int a)
	{
		return -a;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x2F5E210", Offset = "0x2F5A210", Length = "0x8")]
	public static long Negate(long a)
	{
		return -a;
	}

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x2F5E218", Offset = "0x2F5A218", Length = "0x8")]
	public static float Negate(float a)
	{
		return 0f - a;
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x2F5E220", Offset = "0x2F5A220", Length = "0x8")]
	public static double Negate(double a)
	{
		return 0.0 - a;
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x2F5E228", Offset = "0x2F5A228", Length = "0x8")]
	public static int And(int a, int b)
	{
		return b & a;
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x2F5E230", Offset = "0x2F5A230", Length = "0x8")]
	public static long And(long a, long b)
	{
		return b & a;
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x2F5E238", Offset = "0x2F5A238", Length = "0x8")]
	public static int Or(int a, int b)
	{
		return b | a;
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x2F5E240", Offset = "0x2F5A240", Length = "0x8")]
	public static long Or(long a, long b)
	{
		return b | a;
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x2F5E248", Offset = "0x2F5A248", Length = "0x8")]
	public static int Xor(int a, int b)
	{
		return b ^ a;
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x2F5E250", Offset = "0x2F5A250", Length = "0x8")]
	public static long Xor(long a, long b)
	{
		return b ^ a;
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x2F5E258", Offset = "0x2F5A258", Length = "0x8")]
	public static int Not(int a)
	{
		return ~a;
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x2F5E260", Offset = "0x2F5A260", Length = "0x8")]
	public static long Not(long a)
	{
		return ~a;
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x2F5E268", Offset = "0x2F5A268", Length = "0x8")]
	public static int ShiftLeft(int a, int b)
	{
		return a << b;
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x2F5E270", Offset = "0x2F5A270", Length = "0x8")]
	public static long ShiftLeft(long a, int b)
	{
		return a << b;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x2F5E278", Offset = "0x2F5A278", Length = "0x8")]
	public static int ShiftRight(int a, int b)
	{
		return a >> b;
	}

	[Token(Token = "0x600006B")]
	[Address(RVA = "0x2F5E280", Offset = "0x2F5A280", Length = "0x8")]
	public static long ShiftRight(long a, int b)
	{
		return a >> b;
	}

	[Token(Token = "0x600006C")]
	[Address(RVA = "0x2F5E288", Offset = "0x2F5A288", Length = "0x8")]
	public static int ShiftRightUn(int a, int b)
	{
		return a >> b;
	}

	[Token(Token = "0x600006D")]
	[Address(RVA = "0x2F5E290", Offset = "0x2F5A290", Length = "0x8")]
	public static long ShiftRightUn(long a, int b)
	{
		return a >> b;
	}
}
