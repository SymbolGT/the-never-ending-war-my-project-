using System;
using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x200000A")]
public abstract class EncryptorBase : IEncryptor
{
	[Token(Token = "0x17000002")]
	public abstract int OpCodeCount
	{
		[Token(Token = "0x600002B")]
		get;
	}

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x2F5D334", Offset = "0x2F59334", Length = "0x88")]
	public static int[] ConvertToIntKey(byte[] key)
	{
		return null;
	}

	[Token(Token = "0x600002D")]
	public abstract int Encrypt(int value, int opts, int salt);

	[Token(Token = "0x600002E")]
	public abstract int Decrypt(int value, int opts, int salt);

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x2F5D3BC", Offset = "0x2F593BC", Length = "0x68")]
	public virtual long Encrypt(long value, int opts, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x2F5D424", Offset = "0x2F59424", Length = "0x68")]
	public virtual long Decrypt(long value, int opts, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x2F5D48C", Offset = "0x2F5948C", Length = "0x58")]
	public virtual float Encrypt(float value, int opts, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x2F5D4E4", Offset = "0x2F594E4", Length = "0x58")]
	public virtual float Decrypt(float value, int opts, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x2F5D53C", Offset = "0x2F5953C", Length = "0x5C")]
	public virtual double Encrypt(double value, int opts, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x2F5D598", Offset = "0x2F59598", Length = "0x5C")]
	public virtual double Decrypt(double value, int opts, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x2F5D5F4", Offset = "0x2F595F4", Length = "0x24C")]
	public virtual byte[] Encrypt(byte[] value, int offset, int length, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x2F5D840", Offset = "0x2F59840", Length = "0x254")]
	public virtual byte[] Decrypt(byte[] value, int offset, int length, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x2F5DA94", Offset = "0x2F59A94", Length = "0xF4")]
	public virtual byte[] Encrypt(string value, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x2F5DB88", Offset = "0x2F59B88", Length = "0x60")]
	public virtual string DecryptString(byte[] value, int offset, int length, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x2F5DBE8", Offset = "0x2F59BE8", Length = "0xD4")]
	public virtual void EncryptBlock(byte[] data, int ops, int salt)
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x2F5DCBC", Offset = "0x2F59CBC", Length = "0x2C")]
	public virtual void DecryptBlock(byte[] data, int ops, int salt)
	{
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x2F5DCE8", Offset = "0x2F59CE8", Length = "0xB4")]
	private unsafe void DecryptBlock(byte* data, int length, int ops, int salt)
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x2F5DD9C", Offset = "0x2F59D9C", Length = "0x2C0")]
	public virtual void DecryptInitializeArray(Array arr, byte[] data, int offset, int length, int ops, int salt)
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x2F5E05C", Offset = "0x2F5A05C", Length = "0x8")]
	protected EncryptorBase()
	{
	}
}
