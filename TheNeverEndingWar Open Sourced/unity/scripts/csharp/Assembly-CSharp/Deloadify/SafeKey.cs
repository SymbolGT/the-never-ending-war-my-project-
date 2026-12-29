using System.Runtime.InteropServices;
using Cpp2ILInjected;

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
		return 0;
	}

	[Token(Token = "0x60013B6")]
	[Address(RVA = "0x1A80CA8", Offset = "0x1A7CCA8", Length = "0x1C")]
	public static int Sum(int _1, int _2)
	{
		return 0;
	}

	[Token(Token = "0x60013B7")]
	[Address(RVA = "0x1A80CC4", Offset = "0x1A7CCC4", Length = "0x8")]
	public static int Pack(float _1)
	{
		return 0;
	}

	[Token(Token = "0x60013B8")]
	[Address(RVA = "0x1A80CCC", Offset = "0x1A7CCCC", Length = "0x8")]
	public static float Unpack(int _1)
	{
		return 0f;
	}
}
