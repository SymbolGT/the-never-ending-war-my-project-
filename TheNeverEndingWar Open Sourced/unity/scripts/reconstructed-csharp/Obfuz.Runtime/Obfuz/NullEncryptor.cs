using System;
using System.Text;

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
			return 256;
		}
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x2F5E2A0", Offset = "0x2F5A2A0", Length = "0x30")]
	public NullEncryptor(byte[] key)
	{
		object obj = this + 16;
		obj = key;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x2F5E2D0", Offset = "0x2F5A2D0", Length = "0x8")]
	public override int Encrypt(int value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x2F5E2D8", Offset = "0x2F5A2D8", Length = "0x8")]
	public override int Decrypt(int value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x2F5E2E0", Offset = "0x2F5A2E0", Length = "0x8")]
	public override long Encrypt(long value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000083")]
	[Address(RVA = "0x2F5E2E8", Offset = "0x2F5A2E8", Length = "0x8")]
	public override long Decrypt(long value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000084")]
	[Address(RVA = "0x2F5E2F0", Offset = "0x2F5A2F0", Length = "0x4")]
	public override float Encrypt(float value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000085")]
	[Address(RVA = "0x2F5E2F4", Offset = "0x2F5A2F4", Length = "0x4")]
	public override float Decrypt(float value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000086")]
	[Address(RVA = "0x2F5E2F8", Offset = "0x2F5A2F8", Length = "0x4")]
	public override double Encrypt(double value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000087")]
	[Address(RVA = "0x2F5E2FC", Offset = "0x2F5A2FC", Length = "0x4")]
	public override double Decrypt(double value, int opts, int salt)
	{
		return value;
	}

	[Token(Token = "0x6000088")]
	[Address(RVA = "0x2F5E300", Offset = "0x2F5A300", Length = "0xD4")]
	public override byte[] Encrypt(byte[] value, int offset, int length, int opts, int salt)
	{
		if (length != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array = default;
			Buffer.BlockCopy(value, offset, array, 0, length);
			return (byte[])array;
		}
		// not recovered: Unmanaged memory load: [3D03398]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v51 @ X19_v4+38]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X19_v4+38]
		bool flag = (nint)0 == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			throw new ArgumentNullException();
		}
		object obj6 = obj4;
		// not recovered: Unmanaged memory load: [v72 @ X0_v6+98]
		return (byte[])0;
	}

	[Token(Token = "0x6000089")]
	[Address(RVA = "0x2F5E3D4", Offset = "0x2F5A3D4", Length = "0xC8")]
	public override byte[] Decrypt(byte[] value, int offset, int length, int ops, int salt)
	{
		if (length != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array = default;
			Buffer.BlockCopy(value, 0, array, 0, length);
			return (byte[])array;
		}
		// not recovered: Unmanaged memory load: [3D03398]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v48 @ X19_v4+38]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X19_v4+38]
		bool flag = (nint)0 == 0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			throw new ArgumentNullException();
		}
		object obj6 = obj4;
		// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
		return (byte[])0;
	}

	[Token(Token = "0x600008A")]
	[Address(RVA = "0x2F5E49C", Offset = "0x2F5A49C", Length = "0x30")]
	public override byte[] Encrypt(string value, int ops, int salt)
	{
		Encoding uTF = Encoding.UTF8;
		if (uTF != null)
		{
			nint num = (nint)uTF;
			// not recovered: Unmanaged memory load: [v9 @ X8_v1 (Il2CppClass<System.Text.Encoding>)+248]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v9 @ X8_v1 (Il2CppClass<System.Text.Encoding>)+240]
			object obj2 = 0;
			// not recovered: Indirect jump: v12 @ X3_v1 (should have been resolved before IL gen)
		}
		return (byte[])(object)new NullReferenceException();
	}

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x2F5E4CC", Offset = "0x2F5A4CC", Length = "0x48")]
	public override string DecryptString(byte[] value, int offset, int length, int ops, int salt)
	{
		Encoding uTF = Encoding.UTF8;
		if (uTF != null)
		{
			nint num = (nint)uTF;
			// not recovered: Unmanaged memory load: [v17 @ X8_v1 (Il2CppClass<System.Text.Encoding>)+368]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v17 @ X8_v1 (Il2CppClass<System.Text.Encoding>)+360]
			object obj2 = 0;
			// not recovered: Indirect jump: v24 @ X5_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}
}
