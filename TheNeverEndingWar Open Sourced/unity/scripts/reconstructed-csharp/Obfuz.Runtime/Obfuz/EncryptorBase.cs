using System;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;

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
		if (key != null)
		{
			object obj = key.Length;
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj2 = 0;
			object obj3 = key.Length + 3;
			bool flag = key.Length < 0;
			object obj4 = key.Length ^ key.Length;
			object obj5 = key.Length & obj4;
			bool flag2 = (nint)obj5 < 0;
			bool flag3 = flag == flag2;
			object obj6 = !flag3;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				obj = obj3;
			}
			object obj8 = obj >> 2;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array = default;
			Buffer.BlockCopy(key, 0, array, 0, key.Length);
			return (int[])array;
		}
		return (int[])(object)new NullReferenceException();
	}

	[Token(Token = "0x600002D")]
	public abstract int Encrypt(int value, int opts, int salt);

	[Token(Token = "0x600002E")]
	public abstract int Decrypt(int value, int opts, int salt);

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x2F5D3BC", Offset = "0x2F593BC", Length = "0x68")]
	public virtual long Encrypt(long value, int opts, int salt)
	{
		nint num = (nint)this;
		long num2 = value >> 32;
		// not recovered: Indirect call: [v12 @ X8_v1 (Il2CppClass<Obfuz.EncryptorBase>)+280] (should have been resolved before IL gen)
		nint num3 = (nint)this;
		// not recovered: Indirect call: [v35 @ X8_v2 (Il2CppClass<Obfuz.EncryptorBase>)+280] (should have been resolved before IL gen)
		object obj = default;
		object obj2 = default;
		return obj | obj2;
	}

	[Token(Token = "0x6000030")]
	[Address(RVA = "0x2F5D424", Offset = "0x2F59424", Length = "0x68")]
	public virtual long Decrypt(long value, int opts, int salt)
	{
		nint num = (nint)this;
		long num2 = value >> 32;
		// not recovered: Indirect call: [v12 @ X8_v1 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
		nint num3 = (nint)this;
		// not recovered: Indirect call: [v35 @ X8_v2 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
		object obj = default;
		object obj2 = default;
		return obj | obj2;
	}

	[Token(Token = "0x6000031")]
	[Address(RVA = "0x2F5D48C", Offset = "0x2F5948C", Length = "0x58")]
	public virtual float Encrypt(float value, int opts, int salt)
	{
		object obj = value >> 23;
		object obj2 = obj & 0xFF;
		bool flag = (nint)obj2 < 254;
		object obj3 = !flag;
		object obj4 = obj2 - 254;
		bool flag2 = obj4 == null;
		object obj5 = !flag2;
		object obj6 = obj3 & obj5;
		float result = value;
		if (obj6 == null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v20 @ X8_v5 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
			object obj8 = default;
			object obj7 = obj8 & 0x7FFFFF;
			float num2 = obj7 ^ value;
			result = num2;
		}
		return result;
	}

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x2F5D4E4", Offset = "0x2F594E4", Length = "0x58")]
	public virtual float Decrypt(float value, int opts, int salt)
	{
		object obj = value >> 23;
		object obj2 = obj & 0xFF;
		bool flag = (nint)obj2 < 254;
		object obj3 = !flag;
		object obj4 = obj2 - 254;
		bool flag2 = obj4 == null;
		object obj5 = !flag2;
		object obj6 = obj3 & obj5;
		float result = value;
		if (obj6 == null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v20 @ X8_v5 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
			object obj8 = default;
			object obj7 = obj8 & 0x7FFFFF;
			float num2 = obj7 ^ value;
			result = num2;
		}
		return result;
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x2F5D53C", Offset = "0x2F5953C", Length = "0x5C")]
	public virtual double Encrypt(double value, int opts, int salt)
	{
		object obj = value >> 52;
		object obj2 = obj & 0x7FF;
		bool flag = (nint)obj2 < 2046;
		object obj3 = !flag;
		object obj4 = obj2 - 2046;
		bool flag2 = obj4 == null;
		object obj5 = !flag2;
		object obj6 = obj3 & obj5;
		double result = value;
		if (obj6 == null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v20 @ X8_v5 (Il2CppClass<Obfuz.EncryptorBase>)+2B0] (should have been resolved before IL gen)
			object obj8 = default;
			object obj7 = obj8 & 0xFFFFFFFFFFFFFL;
			double num2 = obj7 ^ value;
			result = num2;
		}
		return result;
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x2F5D598", Offset = "0x2F59598", Length = "0x5C")]
	public virtual double Decrypt(double value, int opts, int salt)
	{
		object obj = value >> 52;
		object obj2 = obj & 0x7FF;
		bool flag = (nint)obj2 < 2046;
		object obj3 = !flag;
		object obj4 = obj2 - 2046;
		bool flag2 = obj4 == null;
		object obj5 = !flag2;
		object obj6 = obj3 & obj5;
		double result = value;
		if (obj6 == null)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v20 @ X8_v5 (Il2CppClass<Obfuz.EncryptorBase>)+2B0] (should have been resolved before IL gen)
			object obj8 = default;
			object obj7 = obj8 & 0xFFFFFFFFFFFFFL;
			double num2 = obj7 ^ value;
			result = num2;
		}
		return result;
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x2F5D5F4", Offset = "0x2F595F4", Length = "0x24C")]
	public virtual byte[] Encrypt(byte[] value, int offset, int length, int ops, int salt)
	{
		Array array = default;
		Array result;
		if (length != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			int num = length >> 2;
			int num2 = default;
			if ((offset & 3) != 0)
			{
				Buffer.BlockCopy(value, offset, array, 0, length);
				if (array != null)
				{
					// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
					if ((nint)0 != 0)
					{
						if (num >= 1)
						{
							object obj2 = array + 32;
							object obj3 = 0;
							num = num2;
							object obj4 = default;
							obj2 = obj4;
							object obj5 = default;
							obj3 = obj5;
							object obj6 = default;
							do
							{
								nint num3 = (nint)this;
								// not recovered: Indirect call: [v398 @ X8_v34 (Il2CppClass<Obfuz.EncryptorBase>)+280] (should have been resolved before IL gen)
								num--;
								obj3 = obj6 ^ obj3;
								obj2 = obj3;
								obj2 += 4;
							}
							while (num != 1);
						}
						int num4 = (int)(length & 0xFFFFFFFCL);
						bool flag = num4 >= length;
						result = array;
						if (flag)
						{
							goto IL_0413;
						}
						while (true)
						{
							int num5 = num4;
							// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
							bool flag2 = (nint)num5 < (nint)0;
							object obj7 = !flag2;
							if (obj7 != null)
							{
								break;
							}
							object obj8 = array + num4;
							num4++;
							// not recovered: Unmanaged memory load: [v188 @ X10_v11+20]
							int num6 = (int)((nint)0 ^ (nint)salt);
							if (length != num4)
							{
								continue;
							}
							goto IL_0192;
						}
					}
					goto IL_0418;
				}
			}
			else if (value != null)
			{
				bool flag3 = value.Length < offset;
				object obj9 = !flag3;
				object obj10 = value.Length - offset;
				bool flag4 = obj10 == null;
				object obj11 = ~obj9;
				object obj12 = obj11 | flag4;
				if (obj12 == null)
				{
					if (array == null)
					{
						goto IL_0426;
					}
					// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
					if ((nint)0 != 0)
					{
						if (num >= 1)
						{
							object obj13 = value + offset;
							object obj14 = array + 32;
							object obj15 = obj13 + 32;
							object obj16 = 0;
							object obj17 = default;
							obj15 = obj17;
							object obj18 = default;
							obj14 = obj18;
							object obj19 = default;
							obj16 = obj19;
							num = num2;
							object obj20 = default;
							do
							{
								nint num7 = (nint)this;
								obj15 += 4;
								// not recovered: Indirect call: [v467 @ X8_v26 (Il2CppClass<Obfuz.EncryptorBase>)+280] (should have been resolved before IL gen)
								num--;
								obj16 = obj20 ^ obj16;
								obj14 = obj16;
								obj14 += 4;
							}
							while (num != 1);
						}
						int num8 = (int)(length & 0xFFFFFFFCL);
						bool flag5 = num8 >= length;
						result = array;
						if (flag5)
						{
							goto IL_0413;
						}
						while (true)
						{
							object obj21 = offset + num8;
							bool flag6 = (nint)obj21 < value.Length;
							object obj22 = !flag6;
							if (obj22 != null)
							{
								break;
							}
							int num9 = num8;
							// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
							bool flag7 = (nint)num9 < (nint)0;
							object obj23 = !flag7;
							if (obj23 != null)
							{
								break;
							}
							object obj24 = (object)value + obj21;
							object obj25 = array + num8;
							num8++;
							// not recovered: Unmanaged memory load: [v516 @ X10_v6+20]
							int num10 = (int)((nint)0 ^ (nint)salt);
							bool flag8 = length != num8;
							result = array;
							if (flag8)
							{
								continue;
							}
							goto IL_0413;
						}
					}
				}
				goto IL_0418;
			}
			goto IL_0426;
		}
		// not recovered: Unmanaged memory load: [3D03398]
		object obj26 = 0;
		object obj27 = obj26;
		// not recovered: Unmanaged memory load: [v68 @ X19_v4+38]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [v68 @ X19_v4+38]
		bool flag9 = (nint)0 == 0;
		object obj29 = !flag9;
		if (obj29 == null)
		{
			throw new ArgumentNullException();
		}
		object obj30 = obj28;
		// not recovered: Unmanaged memory load: [v96 @ X0_v6+98]
		object obj31 = 0;
		result = (Array)obj31;
		goto IL_0413;
		IL_0192:
		result = array;
		goto IL_0413;
		IL_0426:
		return (byte[])(object)new NullReferenceException();
		IL_0418:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0426;
		IL_0413:
		return (byte[])result;
	}

	[Token(Token = "0x6000036")]
	[Address(RVA = "0x2F5D840", Offset = "0x2F59840", Length = "0x254")]
	public virtual byte[] Decrypt(byte[] value, int offset, int length, int ops, int salt)
	{
		Array array = default;
		Array result;
		if (length != 0)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			int num = length >> 2;
			int num2 = default;
			object obj5 = default;
			if ((offset & 3) != 0)
			{
				Buffer.BlockCopy(value, offset, array, 0, length);
				if (array != null)
				{
					// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
					if ((nint)0 != 0)
					{
						if (num >= 1)
						{
							object obj2 = array + 32;
							object obj3 = 0;
							num = num2;
							object obj4 = default;
							obj2 = obj4;
							obj3 = obj5;
							object obj7 = default;
							do
							{
								nint num3 = (nint)this;
								object obj6 = obj2 ^ obj3;
								// not recovered: Indirect call: [v373 @ X9_v12 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
								num--;
								obj2 = obj7;
								obj2 += 4;
							}
							while (num != 1);
						}
						int num4 = (int)(length & 0xFFFFFFFCL);
						bool flag = num4 >= length;
						result = array;
						if (flag)
						{
							goto IL_0413;
						}
						while (true)
						{
							int num5 = num4;
							// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
							bool flag2 = (nint)num5 < (nint)0;
							object obj8 = !flag2;
							if (obj8 != null)
							{
								break;
							}
							object obj9 = array + num4;
							num4++;
							// not recovered: Unmanaged memory load: [v189 @ X10_v15+20]
							int num6 = (int)((nint)0 ^ (nint)salt);
							if (length != num4)
							{
								continue;
							}
							goto IL_0192;
						}
					}
					goto IL_0418;
				}
			}
			else if (value != null)
			{
				bool flag3 = value.Length < offset;
				object obj10 = !flag3;
				object obj11 = value.Length - offset;
				bool flag4 = obj11 == null;
				object obj12 = ~obj10;
				object obj13 = obj12 | flag4;
				if (obj13 == null)
				{
					if (array == null)
					{
						goto IL_0426;
					}
					// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
					if ((nint)0 != 0)
					{
						if (num >= 1)
						{
							object obj14 = value + offset;
							object obj15 = array + 32;
							object obj16 = obj14 + 32;
							object obj17 = 0;
							object obj18 = default;
							obj16 = obj18;
							object obj19 = default;
							obj15 = obj19;
							num = num2;
							obj17 = obj5;
							object obj21 = default;
							do
							{
								nint num7 = (nint)this;
								obj16 += 4;
								object obj20 = obj16 ^ obj17;
								// not recovered: Indirect call: [v446 @ X9_v8 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
								num--;
								obj15 = obj21;
								obj15 += 4;
							}
							while (num != 1);
						}
						int num8 = (int)(length & 0xFFFFFFFCL);
						bool flag5 = num8 >= length;
						result = array;
						if (flag5)
						{
							goto IL_0413;
						}
						while (true)
						{
							object obj22 = offset + num8;
							bool flag6 = (nint)obj22 < value.Length;
							object obj23 = !flag6;
							if (obj23 != null)
							{
								break;
							}
							int num9 = num8;
							// not recovered: Unmanaged memory load: [v65 @ X0_v12 (System.Array)+18]
							bool flag7 = (nint)num9 < (nint)0;
							object obj24 = !flag7;
							if (obj24 != null)
							{
								break;
							}
							object obj25 = (object)value + obj22;
							object obj26 = array + num8;
							num8++;
							// not recovered: Unmanaged memory load: [v522 @ X10_v7+20]
							int num10 = (int)((nint)0 ^ (nint)salt);
							bool flag8 = length != num8;
							result = array;
							if (flag8)
							{
								continue;
							}
							goto IL_0413;
						}
					}
				}
				goto IL_0418;
			}
			goto IL_0426;
		}
		// not recovered: Unmanaged memory load: [3D03398]
		object obj27 = 0;
		object obj28 = obj27;
		// not recovered: Unmanaged memory load: [v68 @ X19_v4+38]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [v68 @ X19_v4+38]
		bool flag9 = (nint)0 == 0;
		object obj30 = !flag9;
		if (obj30 == null)
		{
			throw new ArgumentNullException();
		}
		object obj31 = obj29;
		// not recovered: Unmanaged memory load: [v96 @ X0_v6+98]
		object obj32 = 0;
		result = (Array)obj32;
		goto IL_0413;
		IL_0192:
		result = array;
		goto IL_0413;
		IL_0426:
		return (byte[])(object)new NullReferenceException();
		IL_0418:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0426;
		IL_0413:
		return (byte[])result;
	}

	[Token(Token = "0x6000037")]
	[Address(RVA = "0x2F5DA94", Offset = "0x2F59A94", Length = "0xF4")]
	public virtual byte[] Encrypt(string value, int ops, int salt)
	{
		if (value != null)
		{
			if (value._stringLength == 0)
			{
				goto IL_00bb;
			}
			Encoding uTF = Encoding.UTF8;
			if (uTF != null)
			{
				nint num = (nint)uTF;
				// not recovered: Indirect call: [v60 @ X8_v14 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				object obj = default;
				if (obj != null)
				{
					nint num2 = (nint)this;
					// not recovered: Unmanaged memory load: [v55 @ X0_v14+18]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [v107 @ X8_v15 (Il2CppClass<Obfuz.EncryptorBase>)+300]
					object obj3 = 0;
					// not recovered: Unmanaged memory load: [v107 @ X8_v15 (Il2CppClass<Obfuz.EncryptorBase>)+308]
					object obj4 = 0;
					// not recovered: Indirect jump: v84 @ X7_v1 (should have been resolved before IL gen)
					goto IL_00bb;
				}
			}
		}
		return (byte[])(object)new NullReferenceException();
		IL_00bb:
		// not recovered: Unmanaged memory load: [3D03398]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v65 @ X19_v2+38]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X19_v2+38]
		bool flag = (nint)0 == 0;
		object obj8 = !flag;
		if (obj8 == null)
		{
			throw new ArgumentNullException();
		}
		object obj9 = obj7;
		// not recovered: Unmanaged memory load: [v119 @ X0_v6+98]
		return (byte[])0;
	}

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x2F5DB88", Offset = "0x2F59B88", Length = "0x60")]
	public virtual string DecryptString(byte[] value, int offset, int length, int ops, int salt)
	{
		if (length != 0)
		{
			nint num = (nint)this;
			// not recovered: Indirect call: [v6 @ X8_v5 (Il2CppClass<Obfuz.EncryptorBase>)+310] (should have been resolved before IL gen)
			Encoding uTF = Encoding.UTF8;
			if (uTF == null)
			{
				return (string)(object)new NullReferenceException();
			}
			nint num2 = (nint)uTF;
			// not recovered: Indirect jump: [v52 @ X8_v6 (Il2CppClass<System.Text.Encoding>)+350] (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v29 @ X8_v3+98]
		return (string)0;
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x2F5DBE8", Offset = "0x2F59BE8", Length = "0xD4")]
	public virtual void EncryptBlock(byte[] data, int ops, int salt)
	{
		if (data.Length != 0)
		{
			object obj = data.Length >> 2;
			if ((nint)obj >= 1)
			{
				object obj2 = data + 32;
				object obj3 = 0;
				object obj4 = default;
				obj2 = obj4;
				object obj5 = default;
				obj3 = obj5;
				object obj6 = default;
				obj = obj6;
				object obj7 = default;
				do
				{
					nint num = (nint)this;
					// not recovered: Indirect call: [v152 @ X8_v9 (Il2CppClass<Obfuz.EncryptorBase>)+280] (should have been resolved before IL gen)
					obj--;
					obj3 = obj7 ^ obj3;
					obj2 = obj3;
					obj2 += 4;
				}
				while ((nint)obj != 1);
			}
			object obj8 = data.Length & 0xFFFFFFFCL;
			if ((nint)obj8 >= data.Length)
			{
				return;
			}
			object obj9 = (object)data + obj8;
			object obj10 = data.Length - obj8;
			object obj11 = obj9 + 32;
			while (true)
			{
				bool flag = (nint)obj8 < data.Length;
				object obj12 = !flag;
				if (obj12 != null)
				{
					break;
				}
				obj10--;
				obj8++;
				int num2 = obj11 ^ salt;
				obj11 = num2;
				obj11++;
				if ((nint)obj10 == 1)
				{
					return;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x2F5DCBC", Offset = "0x2F59CBC", Length = "0x2C")]
	public unsafe virtual void DecryptBlock(byte[] data, int ops, int salt)
	{
		if (data != null)
		{
			byte* data2 = (byte*)(nint)(data + 32);
			DecryptBlock(data2, data.Length, ops, salt);
			return;
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x2F5DCE8", Offset = "0x2F59CE8", Length = "0xB4")]
	private unsafe void DecryptBlock(byte* data, int length, int ops, int salt)
	{
		int num = length >> 2;
		IntPtr intPtr = default;
		if (num >= 1)
		{
			byte* ptr = data;
			nint num2 = unchecked((nint)null);
			byte* ptr2 = default;
			ptr = ptr2;
			num2 = intPtr;
			int num3 = default;
			num = num3;
			object obj2 = default;
			do
			{
				nint num4 = (nint)this;
				object obj = (nint)ptr ^ num2;
				// not recovered: Indirect call: [v58 @ X9_v8 (Il2CppClass<Obfuz.EncryptorBase>)+290] (should have been resolved before IL gen)
				num--;
				ptr = (byte*)(nint)obj2;
				ptr += 4;
			}
			while (num != 1);
		}
		int num5 = (int)(length & 0xFFFFFFFCL);
		if (num5 < length)
		{
			nint num6 = (nint)(data + num5);
			object obj3 = length - num5;
			object obj4 = default;
			obj3 = obj4;
			num6 = intPtr;
			do
			{
				obj3--;
				int num7 = (int)(num6 ^ salt);
				num6 = num7;
				num6++;
			}
			while ((nint)obj3 != 1);
		}
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x2F5DD9C", Offset = "0x2F59D9C", Length = "0x2C0")]
	public unsafe virtual void DecryptInitializeArray(Array arr, byte[] data, int offset, int length, int ops, int salt)
	{
		ConstUtility.InitializeArray(arr, data, offset, length);
		if (length == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		byte* ptr = (byte*)(nint)obj;
		// not recovered: Method not found @1833984
		object obj2 = default;
		bool flag = obj2 == null;
		object obj3 = !flag;
		if (obj3 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4B30]
			object obj4 = 0;
			ptr = (byte*)(nint)obj4;
			// not recovered: Method not found @1833984
			bool flag2 = obj2 == null;
			object obj5 = !flag2;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [3CE3BB0]
				object obj6 = 0;
				ptr = (byte*)(nint)obj6;
				// not recovered: Method not found @1833984
				bool flag3 = obj2 == null;
				object obj7 = !flag3;
				if (obj7 == null)
				{
					// not recovered: Unmanaged memory load: [3CEFD60]
					object obj8 = 0;
					ptr = (byte*)(nint)obj8;
					// not recovered: Method not found @1833984
					bool flag4 = obj2 == null;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						// not recovered: Unmanaged memory load: [3CEFBA8]
						object obj10 = 0;
						ptr = (byte*)(nint)obj10;
						// not recovered: Method not found @1833984
						bool flag5 = obj2 == null;
						object obj11 = !flag5;
						if (obj11 == null)
						{
							// not recovered: Unmanaged memory load: [3CEFF00]
							object obj12 = 0;
							ptr = (byte*)(nint)obj12;
							// not recovered: Method not found @1833984
							bool flag6 = obj2 == null;
							object obj13 = !flag6;
							if (obj13 == null)
							{
								// not recovered: Unmanaged memory load: [3CEFF08]
								object obj14 = 0;
								ptr = (byte*)(nint)obj14;
								// not recovered: Method not found @1833984
								bool flag7 = obj2 == null;
								object obj15 = !flag7;
								if (obj15 == null)
								{
									// not recovered: Unmanaged memory load: [3CD7EB0]
									object obj16 = 0;
									ptr = (byte*)(nint)obj16;
									// not recovered: Method not found @1833984
									bool flag8 = obj2 == null;
									object obj17 = !flag8;
									if (obj17 == null)
									{
										// not recovered: Unmanaged memory load: [3CD47E0]
										object obj18 = 0;
										ptr = (byte*)(nint)obj18;
										// not recovered: Method not found @1833984
										bool flag9 = obj2 == null;
										object obj19 = !flag9;
										if (obj19 == null)
										{
											// not recovered: Unmanaged memory load: [3CEF9B8]
											object obj20 = 0;
											ptr = (byte*)(nint)obj20;
											// not recovered: Method not found @1833984
											if (obj2 == null)
											{
												void* ptr2 = UnsafeUtility.PinGCArrayAndGetDataAddress(arr, out var gcHandle);
												DecryptBlock((byte*)ptr2, length, ops, salt);
												object obj21 = (object)(&gcHandle);
												int num = salt;
												int num2 = ops;
												int num3 = length;
												ptr = (byte*)ptr2;
												goto IL_037c;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		// not recovered: Unmanaged memory load: [v210 @ X0_v9+18]
		if ((nint)0 != 0)
		{
			byte* data2 = (byte*)(nint)(obj2 + 32);
			DecryptBlock(data2, length, ops, salt);
			return;
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		if (ptr == (byte*)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			int num = length;
			int num2 = length;
			int num3 = offset;
		}
		else
		{
			if (ptr != (byte*)1)
			{
				// not recovered: Method not found @17E4118
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			int num = length;
			int num2 = length;
			int num3 = offset;
		}
		goto IL_037c;
		IL_037c:
		// not recovered: Method not found @17E4118
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x2F5E05C", Offset = "0x2F5A05C", Length = "0x8")]
	protected EncryptorBase()
	{
	}
}
