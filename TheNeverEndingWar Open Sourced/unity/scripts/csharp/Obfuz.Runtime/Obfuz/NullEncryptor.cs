using Cpp2ILInjected;

namespace Obfuz;

[Token(Token = "0x200000D")]
public class NullEncryptor : EncryptorBase
{
	[Token(Token = "0x4000002")]
	[FieldOffset(Offset = "0x10")]
	private readonly byte[] _key;

	[Token(Token = "0x17000004")]
	public override int OpCodeCount
	{
		[Token(Token = "0x600007E")]
		[Address(RVA = "0x2F5E298", Offset = "0x2F5A298", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x2F5E2A0", Offset = "0x2F5A2A0", Length = "0x30")]
	public NullEncryptor(byte[] key)
	{
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x2F5E2D0", Offset = "0x2F5A2D0", Length = "0x8")]
	public override int Encrypt(int value, int opts, int salt)
	{
		return 0;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x2F5E2D8", Offset = "0x2F5A2D8", Length = "0x8")]
	public override int Decrypt(int value, int opts, int salt)
	{
		return 0;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x2F5E2E0", Offset = "0x2F5A2E0", Length = "0x8")]
	public override long Encrypt(long value, int opts, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x2F5E2E8", Offset = "0x2F5A2E8", Length = "0x8")]
	public override long Decrypt(long value, int opts, int salt)
	{
		return 0L;
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x2F5E2F0", Offset = "0x2F5A2F0", Length = "0x4")]
	public override float Encrypt(float value, int opts, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x2F5E2F4", Offset = "0x2F5A2F4", Length = "0x4")]
	public override float Decrypt(float value, int opts, int salt)
	{
		return 0f;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x2F5E2F8", Offset = "0x2F5A2F8", Length = "0x4")]
	public override double Encrypt(double value, int opts, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x2F5E2FC", Offset = "0x2F5A2FC", Length = "0x4")]
	public override double Decrypt(double value, int opts, int salt)
	{
		return 0.0;
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x2F5E300", Offset = "0x2F5A300", Length = "0xD4")]
	public override byte[] Encrypt(byte[] value, int offset, int length, int opts, int salt)
	{
		return null;
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x2F5E3D4", Offset = "0x2F5A3D4", Length = "0xC8")]
	public override byte[] Decrypt(byte[] value, int offset, int length, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x2F5E49C", Offset = "0x2F5A49C", Length = "0x30")]
	public override byte[] Encrypt(string value, int ops, int salt)
	{
		return null;
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x2F5E4CC", Offset = "0x2F5A4CC", Length = "0x48")]
	public override string DecryptString(byte[] value, int offset, int length, int ops, int salt)
	{
		return null;
	}
}
