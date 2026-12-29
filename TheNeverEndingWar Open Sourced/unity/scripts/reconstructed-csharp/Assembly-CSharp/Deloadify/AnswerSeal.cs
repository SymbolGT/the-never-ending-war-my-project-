using System;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace Deloadify;

[Token(Token = "0x2000235")]
internal static class AnswerSeal
{
	[Token(Token = "0x40017A9")]
	private const int Size = 256;

	[Token(Token = "0x40017AA")]
	private static readonly byte[] start;

	[Token(Token = "0x60012A9")]
	[Address(RVA = "0x1A6CE38", Offset = "0x1A68E38", Length = "0xCC")]
	private static BigInteger Read(byte[] _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			object obj2 = _1.Length + 1;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj3 = _1.Length;
			byte[] array = default;
			if (_1.Length < 1)
			{
				BigInteger bigInteger = new BigInteger(array);
				return (BigInteger)0;
			}
			object obj4 = array + 32;
			object obj5 = 4294967295L;
			object obj6 = 0;
			object obj7 = obj3 + obj5;
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (BigInteger)ex2;
	}

	[Token(Token = "0x60012AA")]
	[Address(RVA = "0x1A6CF04", Offset = "0x1A68F04", Length = "0x28C")]
	private unsafe static BigInteger Expect(byte[] _1)
	{
		SHA256 sHA = SHA256.Create();
		bool flag = sHA == null;
		object obj = 0;
		OutOfMemoryException ex = null;
		if (flag)
		{
			goto IL_044f;
		}
		byte[] array = sHA.ComputeHash(_1);
		int num = 0;
		byte[] array2 = _1;
		obj = 0;
		ex = null;
		byte[] array3 = array;
		goto IL_065a;
		IL_00f6:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_0599;
		IL_065a:
		object obj3 = default;
		object obj2 = (object)(&obj3);
		object obj4 = obj2;
		bool flag2 = obj2 == null;
		nint num2 = (nint)array2;
		if (flag2)
		{
			goto IL_054d;
		}
		object obj5 = obj4;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v226 @ X8_v23+126]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v226 @ X8_v23+126]
		if ((nint)0 == 0)
		{
			goto IL_00f6;
		}
		// not recovered: Unmanaged memory load: [v226 @ X8_v23+90]
		object obj8 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v302 @ X10_v13-8]
			if (0 == (nint)obj6)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v226 @ X8_v23+126]
			obj7 = -1;
			obj6 = obj8 + 16;
			bool flag3 = (nint)obj7 != 1;
			obj8 = obj6;
			if (flag3)
			{
				continue;
			}
			goto IL_00f6;
		}
		obj7 = obj8;
		object obj9 = obj5 + obj8;
		object obj10 = obj9 + 304;
		obj6 = obj8;
		goto IL_0599;
		IL_0473:
		// not recovered: Method not found @186C100
		if ((nint)array2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj = 1;
		}
		else
		{
			if ((nint)array2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				BigInteger result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj11 = default;
			ex = (OutOfMemoryException)obj11;
		}
		array3 = null;
		goto IL_065a;
		IL_044f:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_045d;
		IL_0599:
		// not recovered: Unmanaged memory load: [v333 @ X0_v21+8]
		num2 = 0;
		// not recovered: Indirect call: [v333 @ X0_v21] (should have been resolved before IL gen)
		goto IL_054d;
		IL_054d:
		bool flag4 = ex == null;
		object obj12 = !flag4;
		if (obj12 != null)
		{
			goto IL_045d;
		}
		bool flag5 = obj == null;
		object obj13 = !flag5;
		array2 = (byte[])num2;
		OutOfMemoryException ex3 = ex;
		if (obj13 == null)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj14 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array4 = default;
			bool flag6 = array4 == null;
			num2 = 256;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [3CD8698]
				object obj15 = 0;
				obj7 = 0;
				while (true)
				{
					object obj16 = obj7;
					// not recovered: Unmanaged memory load: [v316 @ X0_v8 (System.Array)+18]
					bool flag7 = (nint)obj16 < 0;
					object obj17 = !flag7;
					obj6 = 255;
					if (obj17 == null)
					{
						object obj18 = (object)array4 + obj7;
						obj7++;
						_ = 255;
						if ((nint)obj7 != 256)
						{
							continue;
						}
						// not recovered: Unmanaged memory load: [v316 @ X0_v8 (System.Array)+18]
						bool flag8 = (nint)0 == 0;
						obj6 = 255;
						if (!flag8)
						{
							// not recovered: Unmanaged memory load: [v316 @ X0_v8 (System.Array)+18]
							bool flag9 = (nint)0 == 1;
							_ = 0;
							obj6 = 255;
							if (!flag9)
							{
								_ = 1;
								bool flag10 = array3 == null;
								obj6 = 255;
								num2 = 256;
								if (flag10)
								{
									break;
								}
								object obj19 = obj15;
								int num3 = array3.Length;
								// not recovered: Unmanaged memory load: [v393 @ X0_v14+98]
								object obj20 = 0;
								object obj21 = obj20;
								bool flag11 = obj20 == null;
								obj6 = 255;
								num2 = 256;
								if (flag11)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v316 @ X0_v8 (System.Array)+18]
								obj6 = 0;
								// not recovered: Unmanaged memory load: [v403 @ X8_v16+18]
								object obj22 = (nint)0 + (nint)array3.Length;
								obj7 = 255 - obj22;
								object obj23 = obj7;
								// not recovered: Unmanaged memory load: [v316 @ X0_v8 (System.Array)+18]
								bool flag12 = (nint)obj23 < 0;
								object obj24 = !flag12;
								if (obj24 == null)
								{
									object obj25 = (object)array4 + obj7;
									_ = 0;
									object obj26 = obj15;
									// not recovered: Unmanaged memory load: [v489 @ X9_v11+98]
									obj7 = 0;
									bool flag13 = obj7 == null;
									num2 = 256;
									if (flag13)
									{
										break;
									}
									num3 = 256 - obj22;
									((Array)obj7).CopyTo(array4, num3);
									object obj27 = obj15;
									// not recovered: Unmanaged memory load: [v490 @ X8_v19+98]
									object obj28 = 0;
									object obj29 = obj28;
									bool flag14 = obj28 == null;
									obj7 = 256;
									num = num3;
									num2 = (nint)array4;
									if (flag14)
									{
										break;
									}
									int num4 = num3;
									// not recovered: Unmanaged memory load: [v402 @ X8_v21+18]
									int index = (int)((nint)num4 + (nint)0);
									array3.CopyTo(array4, index);
									return Read((byte[])array4);
								}
							}
						}
					}
					IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
					num2 = 256;
					break;
				}
			}
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_044f;
		}
		goto IL_0473;
		IL_045d:
		ex3 = new OutOfMemoryException();
		array2 = (byte[])num2;
		goto IL_0473;
	}

	[Token(Token = "0x60012AB")]
	[Address(RVA = "0x1A6D190", Offset = "0x1A69190", Length = "0x400")]
	public static bool Check(string _1, string _2, string _3, long _4, byte[] _5, string _6)
	{
		bool flag = string.IsNullOrEmpty(_6);
		bool flag2 = !flag;
		object obj = !flag2;
		string text;
		if (obj == null)
		{
			byte[] array = Convert.FromBase64String(_6);
			if (array != null)
			{
				if (array.Length != 256)
				{
					goto IL_05d7;
				}
				Encoding uTF = Encoding.UTF8;
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj2 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string[] array2 = default;
				bool flag3 = array2 == null;
				text = (string)6;
				if (!flag3)
				{
					bool flag4 = array2.Length == 0;
					text = (string)6;
					if (flag4)
					{
						goto IL_04da;
					}
					object obj3 = array2 + 32;
					obj3 = _2;
					// not recovered: Method not found @1833880
					object obj4 = array2.Length & 0xFFFFFFFEL;
					bool flag5 = obj4 == null;
					text = _2;
					if (flag5)
					{
						goto IL_04e8;
					}
					// not recovered: Unmanaged memory load: [3CD4B90]
					object obj5 = 0;
					text = (string)obj5;
					object obj6 = array2 + 40;
					obj6 = obj5;
					// not recovered: Method not found @1833880
					bool flag6 = array2.Length < 2;
					object obj7 = !flag6;
					object obj8 = array2.Length - 2;
					bool flag7 = obj8 == null;
					object obj9 = ~obj7;
					object obj10 = obj9 | flag7;
					if (obj10 != null)
					{
						goto IL_04f6;
					}
					object obj11 = array2 + 48;
					string text2 = default;
					obj11 = text2;
					// not recovered: Method not found @1833880
					object obj12 = array2.Length & 0xFFFFFFFCL;
					bool flag8 = obj12 == null;
					text = text2;
					if (flag8)
					{
						goto IL_0504;
					}
					object obj13 = array2 + 56;
					obj13 = obj5;
					// not recovered: Method not found @1833880
					long num = default;
					string text3 = num.ToString();
					bool flag9 = array2.Length < 4;
					object obj14 = !flag9;
					object obj15 = array2.Length - 4;
					bool flag10 = obj15 == null;
					object obj16 = ~obj14;
					object obj17 = obj16 | flag10;
					text = text3;
					if (obj17 != null)
					{
						goto IL_0512;
					}
					object obj18 = array2 + 64;
					obj18 = text3;
					// not recovered: Method not found @1833880
					bool flag11 = array2.Length < 5;
					object obj19 = !flag11;
					object obj20 = array2.Length - 5;
					bool flag12 = obj20 == null;
					object obj21 = ~obj19;
					object obj22 = obj21 | flag12;
					text = text3;
					if (obj22 != null)
					{
						goto IL_0520;
					}
					object obj23 = array2 + 72;
					obj23 = obj5;
					// not recovered: Method not found @1833880
					string text4 = string.Concat(array2);
					bool flag13 = uTF == null;
					text = text4;
					if (flag13)
					{
						goto IL_052e;
					}
					nint num2 = (nint)uTF;
					// not recovered: Unmanaged memory load: [v459 @ X8_v29 (Il2CppClass<System.Text.Encoding>)+248]
					text2 = (string)0;
					// not recovered: Indirect call: [v459 @ X8_v29 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
					Array array3 = default;
					bool flag14 = array3 == null;
					text = text4;
					if (!flag14)
					{
						object obj24 = ((_5 == null) ? ((object)0) : ((object)_5.Length));
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj25 = 0;
						// not recovered: Unmanaged memory load: [v455 @ X0_v73 (System.Array)+18]
						object obj26 = obj24 + 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						Array array4 = default;
						array3.CopyTo(array4, 0);
						bool flag15 = _5 == null;
						Array array5 = array4;
						if (!flag15)
						{
							// not recovered: Unmanaged memory load: [v455 @ X0_v73 (System.Array)+18]
							_5.CopyTo(array4, 0);
							array5 = array4;
						}
						BigInteger value = Read(array);
						BigInteger modulus = 65537;
						byte[] _7 = Convert.FromBase64String(_1);
						BigInteger bigInteger = Read(_7);
						BigInteger bigInteger2 = BigInteger.ModPow(value, (BigInteger)array5, modulus);
						BigInteger bigInteger3 = Expect((byte[])array4);
						return bigInteger2 == (BigInteger)array5;
					}
					goto IL_053c;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
				text = null;
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_04da;
		}
		goto IL_05d7;
		IL_0520:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_052e;
		IL_0504:
		IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
		goto IL_0512;
		IL_053c:
		NullReferenceException ex5 = new NullReferenceException();
		bool flag16 = (nint)text != 1;
		NullReferenceException ex6 = ex5;
		if (!flag16)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @18338E0
			object obj28 = default;
			object obj27 = obj28;
			// not recovered: Method not found @1834088
			object obj30 = default;
			object obj29 = obj30 & 1;
			if (obj29 != null)
			{
				// not recovered: Method not found @3AE3D80
				goto IL_05d7;
			}
			// not recovered: Method not found @3AE3E10
			object obj31 = obj28;
			text = (string)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			string text2 = null;
			NullReferenceException ex7 = default;
			ex6 = ex7;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_052e:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_053c;
		IL_04f6:
		IndexOutOfRangeException ex9 = new IndexOutOfRangeException();
		goto IL_0504;
		IL_0512:
		IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
		goto IL_0520;
		IL_04da:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_04e8;
		IL_05d7:
		return false;
		IL_04e8:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		goto IL_04f6;
	}

	[Token(Token = "0x60012AC")]
	[Address(RVA = "0x1A6D590", Offset = "0x1A69590", Length = "0xE0")]
	static AnswerSeal()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		if (obj2 != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v38 @ X0_v3+18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+FC]
			object obj4 = num * 0;
			bool flag = (nint)obj4 < 20;
			object obj5 = !flag;
			if (obj5 == null)
			{
				object obj6 = obj2 + 32;
				// not recovered: Unmanaged memory load: [3CD86A0]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3CD8698]
				object obj8 = 0;
				// not recovered: Method not found @3AE3D60
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v74 @ X8_v8+98]
				object obj10 = 0;
				obj10 = obj2;
				object obj11 = obj8;
				// not recovered: Method not found @1833880
				return;
			}
			object obj12 = 10653696 + 1401;
			object obj13 = 10645504 + 675;
			// not recovered: Method not found @1833D84
		}
		else
		{
			object obj14 = 10809344 + 1;
			// not recovered: Method not found @1833D88
		}
		throw new ArgumentNullException();
	}
}
