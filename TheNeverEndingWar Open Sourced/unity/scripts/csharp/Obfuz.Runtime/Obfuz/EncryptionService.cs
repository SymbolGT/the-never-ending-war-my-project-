using System;
using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x2000009")]
public static class EncryptionService<T>
{
	[Token(Token = "0x4000001")]
	public static IEncryptor _encryptor;

	[Token(Token = "0x17000001")]
	public static IEncryptor Encryptor
	{
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x2710880", Offset = "0x270C880", Length = "0x2C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x27108AC", Offset = "0x270C8AC", Length = "0x4C")]
		set
		{
		}
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x27108F8", Offset = "0x270C8F8", Length = "0xDC")]
	public static void EncryptBlock(byte[] data, int ops, int salt)
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x27109D4", Offset = "0x270C9D4", Length = "0xDC")]
	public static void DecryptBlock(byte[] data, int ops, int salt)
	{
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x2710AB0", Offset = "0x270CAB0", Length = "0xDC")]
	public static int Encrypt(int value, int opts, int salt)
	{
		return 0;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x2710B8C", Offset = "0x270CB8C", Length = "0xDC")]
	public static int Decrypt(int value, int opts, int salt)
	{
		return 0;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x2710C68", Offset = "0x270CC68", Length = "0xDC")]
	public static long Encrypt(long value, int opts, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x2710D44", Offset = "0x270CD44", Length = "0xDC")]
	public static long Decrypt(long value, int opts, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x2710E20", Offset = "0x270CE20", Length = "0xE4")]
	public static float Encrypt(float value, int opts, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x2710F04", Offset = "0x270CF04", Length = "0xE4")]
	public static float Decrypt(float value, int opts, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x2710FE8", Offset = "0x270CFE8", Length = "0xE4")]
	public static double Encrypt(double value, int opts, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x27110CC", Offset = "0x270D0CC", Length = "0xE4")]
	public static double Decrypt(double value, int opts, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x27111B0", Offset = "0x270D1B0", Length = "0xF4")]
	public static byte[] Encrypt(byte[] value, int offset, int length, int opts, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x27112A4", Offset = "0x270D2A4", Length = "0xF4")]
	public static byte[] Decrypt(byte[] value, int offset, int byteLength, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x2711398", Offset = "0x270D398", Length = "0xDC")]
	public static byte[] Encrypt(string value, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x2711474", Offset = "0x270D474", Length = "0xF4")]
	public static string DecryptString(byte[] value, int offset, int stringBytesLength, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x2711568", Offset = "0x270D568", Length = "0x58")]
	public static int DecryptFromRvaInt(byte[] data, int offset, int ops, int salt)
	{
		return 0;
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x27115C0", Offset = "0x270D5C0", Length = "0x58")]
	public static long DecryptFromRvaLong(byte[] data, int offset, int ops, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x2711618", Offset = "0x270D618", Length = "0x54")]
	public static float DecryptFromRvaFloat(byte[] data, int offset, int ops, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x271166C", Offset = "0x270D66C", Length = "0x54")]
	public static double DecryptFromRvaDouble(byte[] data, int offset, int ops, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x27116C0", Offset = "0x270D6C0", Length = "0x5C")]
	public static string DecryptFromRvaString(byte[] data, int offset, int length, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x271171C", Offset = "0x270D71C", Length = "0x5C")]
	public static byte[] DecryptFromRvaBytes(byte[] data, int offset, int bytesLength, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x2711778", Offset = "0x270D778", Length = "0x104")]
	public static void DecryptInitializeArray(Array arr, byte[] data, int offset, int length, int ops, int salt)
	{
	}
}
