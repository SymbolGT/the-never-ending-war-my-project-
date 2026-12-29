using System;
using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x2000003")]
public static class ConstUtility
{
	[Token(Token = "0x6000002")]
	[Address(RVA = "0x2F5CCD0", Offset = "0x2F58CD0", Length = "0x8")]
	public static int GetInt(byte[] data, int offset)
	{
		return 0;
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x2F5CCD8", Offset = "0x2F58CD8", Length = "0x8")]
	public static long GetLong(byte[] data, int offset)
	{
		return 0L;
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x2F5CCE0", Offset = "0x2F58CE0", Length = "0x8")]
	public static float GetFloat(byte[] data, int offset)
	{
		return 0f;
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x2F5CCE8", Offset = "0x2F58CE8", Length = "0x8")]
	public static double GetDouble(byte[] data, int offset)
	{
		return 0.0;
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x2F5CCF0", Offset = "0x2F58CF0", Length = "0x48")]
	public static string GetString(byte[] data, int offset, int length)
	{
		return null;
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x2F5CD38", Offset = "0x2F58D38", Length = "0x80")]
	public static byte[] GetBytes(byte[] data, int offset, int length)
	{
		return null;
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x2F5CDB8", Offset = "0x2F58DB8", Length = "0x80")]
	public static int[] GetInts(byte[] data, int offset, int byteLength)
	{
		return null;
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x2F5CE38", Offset = "0x2F58E38", Length = "0xEC")]
	public static void InitializeArray(Array array, byte[] data, int offset, int length)
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x2F5CF24", Offset = "0x2F58F24", Length = "0x2FC")]
	private static void CopyEnumArrayData(Array array, Type elementType, byte[] data, int offset, int length)
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x2F5D220", Offset = "0x2F59220", Length = "0x8")]
	public static int CastFloatAsInt(float value)
	{
		return 0;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x2F5D228", Offset = "0x2F59228", Length = "0x8")]
	public static float CastIntAsFloat(int value)
	{
		return 0f;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x2F5D230", Offset = "0x2F59230", Length = "0x8")]
	public static long CastDoubleAsLong(double value)
	{
		return 0L;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x2F5D238", Offset = "0x2F59238", Length = "0x8")]
	public static double CastLongAsDouble(long value)
	{
		return 0.0;
	}
}
