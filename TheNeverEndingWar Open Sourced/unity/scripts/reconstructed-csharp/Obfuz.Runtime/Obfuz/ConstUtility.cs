using System;
using System.Text;
using Unity.Collections.LowLevel.Unsafe;

namespace Obfuz;

[Token(Token = "0x2000003")]
public static class ConstUtility
{
	[Token(Token = "0x6000002")]
	[Address(RVA = "0x2F5CCD0", Offset = "0x2F58CD0", Length = "0x8")]
	public static int GetInt(byte[] data, int offset)
	{
		return BitConverter.ToInt32(data, offset);
	}

	[Token(Token = "0x6000003")]
	[Address(RVA = "0x2F5CCD8", Offset = "0x2F58CD8", Length = "0x8")]
	public static long GetLong(byte[] data, int offset)
	{
		return BitConverter.ToInt64(data, offset);
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x2F5CCE0", Offset = "0x2F58CE0", Length = "0x8")]
	public static float GetFloat(byte[] data, int offset)
	{
		return BitConverter.ToSingle(data, offset);
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x2F5CCE8", Offset = "0x2F58CE8", Length = "0x8")]
	public static double GetDouble(byte[] data, int offset)
	{
		return BitConverter.ToDouble(data, offset);
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x2F5CCF0", Offset = "0x2F58CF0", Length = "0x48")]
	public static string GetString(byte[] data, int offset, int length)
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

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x2F5CD38", Offset = "0x2F58D38", Length = "0x80")]
	public static byte[] GetBytes(byte[] data, int offset, int length)
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		Array.Copy(data, offset, array, 0, length);
		return (byte[])array;
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x2F5CDB8", Offset = "0x2F58DB8", Length = "0x80")]
	public static int[] GetInts(byte[] data, int offset, int byteLength)
	{
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj = 0;
		int num = byteLength >> 2;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		Buffer.BlockCopy(data, offset, array, 0, byteLength);
		return (int[])array;
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x2F5CE38", Offset = "0x2F58E38", Length = "0xEC")]
	public static void InitializeArray(Array array, byte[] data, int offset, int length)
	{
		if (array != null)
		{
			// not recovered: Method not found @1833738
			object obj = default;
			bool flag = obj == null;
			byte[] array3 = default;
			byte[] array2 = array3;
			if (!flag)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v55 @ X8_v3+428]
				array2 = (byte[])0;
				// not recovered: Indirect call: [v55 @ X8_v3+420] (should have been resolved before IL gen)
				Type type = default;
				if ((object)type != null)
				{
					nint num = (nint)type;
					// not recovered: Indirect call: [v65 @ X8_v4 (Il2CppClass<System.Type>)+590] (should have been resolved before IL gen)
					object obj4 = default;
					object obj3 = obj4 & 1;
					if (obj3 != null)
					{
						CopyEnumArrayData(array, type, array3, offset, length);
					}
					else
					{
						Buffer.BlockCopy(array3, offset, array, 0, length);
					}
					return;
				}
			}
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x2F5CF24", Offset = "0x2F58F24", Length = "0x2FC")]
	private unsafe static void CopyEnumArrayData(Array array, Type elementType, byte[] data, int offset, int length)
	{
		void* ptr2 = default;
		byte[] array10;
		string text2;
		int num4;
		byte[] array2 = default;
		Type type = default;
		if (array2 != null)
		{
			int num2 = default;
			int num = length | num2;
			int num3 = (int)(num & 0x80000000L);
			bool flag = num3 == 0;
			object obj = !flag;
			num4 = num2;
			byte[] array5;
			Type type2;
			if (obj == null)
			{
				bool flag2 = array == null;
				Array array3 = array;
				if (!flag2)
				{
					long longLength = array.LongLength;
					Type underlyingType = Enum.GetUnderlyingType(type);
					int num5 = UnsafeUtility.SizeOf(underlyingType);
					object obj2 = array2.Length - length;
					long num6;
					byte[] array6;
					Type type3;
					if ((nint)obj2 >= num2)
					{
						object obj3 = longLength * num5;
						if ((nint)obj3 >= length)
						{
							if (length == 0)
							{
								return;
							}
							void* ptr = UnsafeUtility.PinGCArrayAndGetDataAddress(array, out var gcHandle);
							object obj4 = array2.Length;
							bool flag3 = array2.Length < num2;
							object obj5 = !flag3;
							object obj6 = array2.Length - num2;
							bool flag4 = obj6 == null;
							object obj7 = ~obj5;
							object obj8 = obj7 | flag4;
							object obj9 = 0;
							object obj10 = 0;
							object obj11 = (object)(&ptr2);
							object obj12 = 0;
							object obj13 = 0;
							Array array4 = (Array)(&gcHandle);
							array5 = null;
							num6 = longLength;
							array6 = array2;
							type2 = (Type)(&gcHandle);
							type3 = type;
							array3 = (Array)(&gcHandle);
							if (obj8 == null)
							{
								object obj14 = array2 + num2;
								void* ptr3 = (void*)(nint)(obj14 + 32);
								UnsafeUtility.MemCpy(ptr, ptr3, length);
								object obj15 = (object)(&ptr2);
								obj15 = 0;
								int num7 = 0;
								object obj16 = 0;
								object obj17 = 0;
								obj11 = (object)(&ptr2);
								object obj18 = 0;
								object obj19 = 0;
								array4 = (Array)(&gcHandle);
								byte[] array7 = (byte[])length;
								long num8 = longLength;
								byte[] array8 = array2;
								type2 = (Type)ptr3;
								OutOfMemoryException ex = (OutOfMemoryException)ptr;
								Type type4 = type;
								Array array9 = (Array)(&gcHandle);
								bool flag7 = default;
								OutOfMemoryException ex3 = default;
								object obj23 = default;
								object obj25 = default;
								while (true)
								{
									bool flag5 = obj16 == null;
									object obj20 = !flag5;
									bool flag6 = flag7;
									object obj21 = obj4;
									num2 = num7;
									obj9 = obj16;
									obj10 = obj17;
									obj12 = obj18;
									obj13 = obj19;
									array5 = array7;
									num6 = num8;
									array6 = array8;
									type3 = type4;
									array3 = array9;
									if (obj20 == null)
									{
										goto IL_02c3;
									}
									goto IL_04f4;
									IL_04f4:
									// not recovered: Method not found @186C100
									goto IL_0503;
									IL_0503:
									// not recovered: Method not found @186C100
									object obj22;
									Type type5;
									OutOfMemoryException ex2;
									if ((nint)type2 == 2)
									{
										// not recovered: Method not found @3AE3D70
										// not recovered: Method not found @3AE3D80
										obj9 = 1;
										obj22 = obj10;
									}
									else
									{
										bool flag8 = (nint)type2 != 1;
										ex2 = ex3;
										type5 = type2;
										if (flag8)
										{
											goto IL_079f;
										}
										// not recovered: Method not found @3AE3D70
										obj22 = obj23;
										// not recovered: Method not found @3AE3D80
										obj10 = obj23;
									}
									obj11 = 0;
									bool flag9 = obj22 == null;
									num7 = num2;
									obj16 = obj9;
									obj17 = obj10;
									obj18 = obj12;
									obj19 = obj13;
									array7 = array5;
									num8 = num6;
									array8 = array6;
									type4 = type3;
									array9 = array3;
									if (flag9)
									{
										continue;
									}
									OutOfMemoryException ex4 = new OutOfMemoryException();
									ex2 = ex4;
									type5 = type2;
									goto IL_079f;
									IL_02c3:
									object obj24 = obj19;
									goto IL_0879;
									IL_079f:
									// not recovered: Method not found @17DB3CC
									if ((nint)type5 == 2)
									{
										// not recovered: Method not found @3AE3D70
										// not recovered: Method not found @3AE3D80
										flag6 = flag7;
										num7 = num2;
										obj16 = obj9;
										obj17 = obj10;
										obj18 = 1;
										obj19 = obj13;
										array7 = array5;
										obj21 = obj4;
										num8 = num6;
										array8 = array6;
										type4 = type3;
										array9 = array3;
										goto IL_02c3;
									}
									if ((nint)type5 != 1)
									{
										break;
									}
									// not recovered: Method not found @3AE3D70
									obj24 = obj25;
									// not recovered: Method not found @3AE3D80
									flag6 = flag7;
									num7 = num2;
									obj16 = obj9;
									obj17 = obj10;
									obj18 = obj12;
									obj19 = obj25;
									array7 = array5;
									obj21 = obj4;
									num8 = num6;
									array8 = array6;
									type4 = type3;
									array9 = array3;
									goto IL_0879;
									IL_0879:
									ulong num9 = (ulong)(long)array4;
									UnsafeUtility.ReleaseGCObject((ulong)(long)array4);
									bool flag10 = obj24 == null;
									object obj26 = !flag10;
									flag7 = flag6;
									num2 = num7;
									obj9 = obj16;
									obj10 = obj17;
									obj12 = obj18;
									obj13 = obj19;
									array5 = array7;
									obj4 = obj21;
									num6 = num8;
									array6 = array8;
									type2 = null;
									type3 = type4;
									array3 = array9;
									if (obj26 == null)
									{
										bool flag11 = obj18 == null;
										object obj27 = !flag11;
										flag7 = flag6;
										num2 = num7;
										obj9 = obj16;
										obj10 = obj17;
										obj12 = obj18;
										obj13 = obj19;
										array5 = array7;
										obj4 = obj21;
										num6 = num8;
										array6 = array8;
										type2 = null;
										type3 = type4;
										array3 = array9;
										if (obj27 == null)
										{
											return;
										}
										goto IL_0503;
									}
									ex = new OutOfMemoryException();
									goto IL_04f4;
								}
								// not recovered: Method not found @17E4118
								// not recovered: Method not found @1924FDC
								// not recovered: Method not found @15D4904
								return;
							}
							goto IL_04d6;
						}
					}
					// not recovered: Method not found @18338E0
					string text = default;
					int num10 = (int)new ArgumentException(text);
					// not recovered: Method not found @18338E0
					array10 = null;
					num6 = longLength;
					array6 = array2;
					text2 = text;
					type3 = type;
					array3 = array;
					num4 = num10;
					goto IL_0405;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CE5840]
				object obj4 = 0;
				if (num4 >= 0)
				{
					// not recovered: Unmanaged memory load: [3CE5840]
					object obj28 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3D2F570]
					object obj28 = 0;
				}
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				string paramName = default;
				ArgumentOutOfRangeException ex5 = new ArgumentOutOfRangeException(paramName);
				ex5._002Ector(paramName);
				// not recovered: Method not found @18338E0
				ArgumentNullException ex6 = new ArgumentNullException();
				array2 = null;
				Type type6 = default;
				type = type6;
			}
			NullReferenceException ex7 = new NullReferenceException();
			array5 = array2;
			type2 = type;
			goto IL_04d6;
		}
		// not recovered: Method not found @18338E0
		string text3 = default;
		ArgumentNullException ex8 = new ArgumentNullException(text3);
		// not recovered: Method not found @18338E0
		array10 = null;
		text2 = text3;
		num4 = (int)ex8;
		goto IL_0405;
		IL_04d6:
		ptr2 = (void*)unchecked((nint)null);
		throw new IndexOutOfRangeException();
		IL_0405:
		// not recovered: Method not found @18338E0
		array2 = array10;
		Type type7 = default;
		type = type7;
		throw new ArgumentNullException();
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x2F5D220", Offset = "0x2F59220", Length = "0x8")]
	public static int CastFloatAsInt(float value)
	{
		return (int)value;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x2F5D228", Offset = "0x2F59228", Length = "0x8")]
	public static float CastIntAsFloat(int value)
	{
		return value;
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x2F5D230", Offset = "0x2F59230", Length = "0x8")]
	public static long CastDoubleAsLong(double value)
	{
		return (long)value;
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x2F5D238", Offset = "0x2F59238", Length = "0x8")]
	public static double CastLongAsDouble(long value)
	{
		return value;
	}
}
