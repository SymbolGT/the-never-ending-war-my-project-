using System;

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
			ArgumentNullException ex = (ArgumentNullException)0;
			nint num = (nint)ex;
			// not recovered: Unmanaged memory load: [v25 @ X8_v2 (Il2CppClass<System.ArgumentNullException>)+98]
			return (IEncryptor)0;
		}
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x27108AC", Offset = "0x270C8AC", Length = "0x4C")]
		set
		{
			ArgumentNullException ex = (ArgumentNullException)0;
			nint num = (nint)ex;
			// not recovered: Unmanaged memory load: [v32 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
			object obj = 0;
			obj = value;
			nint num2 = 0;
			IntPtr intPtr = num2;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x27108F8", Offset = "0x270C8F8", Length = "0xDC")]
	public static void EncryptBlock(byte[] data, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 1;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v179 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v127 @ X5_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x27109D4", Offset = "0x270C9D4", Length = "0xDC")]
	public static void DecryptBlock(byte[] data, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 2;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v179 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v127 @ X5_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x2710AB0", Offset = "0x270CAB0", Length = "0xDC")]
	public static int Encrypt(int value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 3;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (int)ex2;
		IL_016e:
		// not recovered: Indirect jump: [v179 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x2710B8C", Offset = "0x270CB8C", Length = "0xDC")]
	public static int Decrypt(int value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 4;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (int)ex2;
		IL_016e:
		// not recovered: Indirect jump: [v179 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x2710C68", Offset = "0x270CC68", Length = "0xDC")]
	public static long Encrypt(long value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 5;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (long)ex2;
		IL_016e:
		// not recovered: Indirect jump: [v179 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x2710D44", Offset = "0x270CD44", Length = "0xDC")]
	public static long Decrypt(long value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 6;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (long)ex2;
		IL_016e:
		// not recovered: Indirect jump: [v179 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x2710E20", Offset = "0x270CE20", Length = "0xE4")]
	public static float Encrypt(float value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 7;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v179 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v127 @ X4_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x2710F04", Offset = "0x270CF04", Length = "0xE4")]
	public static float Decrypt(float value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 8;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v179 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v127 @ X4_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x2710FE8", Offset = "0x270CFE8", Length = "0xE4")]
	public static double Encrypt(double value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 9;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v179 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v127 @ X4_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x27110CC", Offset = "0x270D0CC", Length = "0xE4")]
	public static double Decrypt(double value, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 10;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v179 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v127 @ X4_v1 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x27111B0", Offset = "0x270D1B0", Length = "0xF4")]
	public static byte[] Encrypt(byte[] value, int offset, int length, int opts, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v55 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v116 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 11;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		return (byte[])(object)new NullReferenceException();
		IL_016e:
		// not recovered: Indirect jump: [v193 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x27112A4", Offset = "0x270D2A4", Length = "0xF4")]
	public static byte[] Decrypt(byte[] value, int offset, int byteLength, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v55 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v116 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 12;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		return (byte[])(object)new NullReferenceException();
		IL_016e:
		// not recovered: Indirect jump: [v193 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x2711398", Offset = "0x270D398", Length = "0xDC")]
	public static byte[] Encrypt(string value, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v110 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 13;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		return (byte[])(object)new NullReferenceException();
		IL_016e:
		// not recovered: Indirect jump: [v179 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x2711474", Offset = "0x270D474", Length = "0xF4")]
	public static string DecryptString(byte[] value, int offset, int stringBytesLength, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v55 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		if (obj != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [3CE7F48]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+126]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+126]
			if ((nint)0 == 0)
			{
				goto IL_00f4;
			}
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+90]
			object obj6 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v116 @ X10_v7-8]
				if (0 == (nint)obj4)
				{
					break;
				}
				obj5--;
				obj6 += 16;
				if ((nint)obj5 != 1)
				{
					continue;
				}
				goto IL_00f4;
			}
			object obj7 = obj6 + 14;
			object obj8 = obj3 + obj7;
			object obj9 = obj8 + 304;
			goto IL_016e;
		}
		return (string)(object)new NullReferenceException();
		IL_016e:
		// not recovered: Indirect jump: [v193 @ X0_v5] (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
		IL_00f4:
		// not recovered: Method not found @186D9C8
		goto IL_016e;
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x2711568", Offset = "0x270D568", Length = "0x58")]
	public static int DecryptFromRvaInt(byte[] data, int offset, int ops, int salt)
	{
		int num = BitConverter.ToInt32(data, offset);
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Method not found @2710B8C
		int result = default;
		return result;
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x27115C0", Offset = "0x270D5C0", Length = "0x58")]
	public static long DecryptFromRvaLong(byte[] data, int offset, int ops, int salt)
	{
		long num = BitConverter.ToInt64(data, offset);
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Method not found @2710D44
		long result = default;
		return result;
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x2711618", Offset = "0x270D618", Length = "0x54")]
	public static float DecryptFromRvaFloat(byte[] data, int offset, int ops, int salt)
	{
		float num = BitConverter.ToSingle(data, offset);
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Method not found @2710F04
		float result = default;
		return result;
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x271166C", Offset = "0x270D66C", Length = "0x54")]
	public static double DecryptFromRvaDouble(byte[] data, int offset, int ops, int salt)
	{
		double num = BitConverter.ToDouble(data, offset);
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Method not found @27110CC
		double result = default;
		return result;
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x27116C0", Offset = "0x270D6C0", Length = "0x5C")]
	public static string DecryptFromRvaString(byte[] data, int offset, int length, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Method not found @2711474
		string result = default;
		return result;
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x271171C", Offset = "0x270D71C", Length = "0x5C")]
	public static byte[] DecryptFromRvaBytes(byte[] data, int offset, int bytesLength, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		// not recovered: Method not found @27112A4
		byte[] result = default;
		return result;
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x2711778", Offset = "0x270D778", Length = "0x104")]
	public static void DecryptInitializeArray(Array arr, byte[] data, int offset, int length, int ops, int salt)
	{
		ArgumentNullException ex = (ArgumentNullException)0;
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v58 @ X8_v3 (Il2CppClass<System.ArgumentNullException>)+98]
		object obj = 0;
		object obj2 = obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [3CE7F48]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v5+126]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v5+126]
		if ((nint)0 == 0)
		{
			goto IL_00dc;
		}
		// not recovered: Unmanaged memory load: [v63 @ X8_v5+90]
		object obj6 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v119 @ X10_v7-8]
			if (0 == (nint)obj4)
			{
				break;
			}
			obj5--;
			obj6 += 16;
			if ((nint)obj5 != 1)
			{
				continue;
			}
			goto IL_00dc;
		}
		object obj7 = obj6 + 15;
		object obj8 = obj3 + obj7;
		object obj9 = obj8 + 304;
		goto IL_0148;
		IL_00dc:
		// not recovered: Method not found @186D9C8
		goto IL_0148;
		IL_0148:
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v198 @ X0_v5+8]
		object obj11 = 0;
		// not recovered: Indirect jump: v185 @ X8_v7 (should have been resolved before IL gen)
		/*Error: End of method reached without returning.*/;
	}
}
