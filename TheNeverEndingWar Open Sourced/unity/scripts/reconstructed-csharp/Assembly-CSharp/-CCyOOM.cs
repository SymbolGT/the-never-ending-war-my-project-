using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Token(Token = "0x20000AE")]
public static class _0024CCyOOM
{
	[Token(Token = "0x40005F1")]
	private const string _0024KWpNKf = "";

	[Token(Token = "0x40005F2")]
	private static readonly Dictionary<string, ulong> _0024IJKDQn;

	[Token(Token = "0x40005F3")]
	public const int _0024pJoZaU = 8;

	[Token(Token = "0x40005F4")]
	private const string _0024MnbJbv = "";

	[Token(Token = "0x170000A1")]
	public static string _0024ZMneaX
	{
		[Token(Token = "0x6000488")]
		[Address(RVA = "0x1AACEE8", Offset = "0x1AA8EE8", Length = "0xCC")]
		get
		{
			Badge badge = _0024bBlagq._0024ZMneaX;
			if (badge == Badge.Owner)
			{
				return _0024heeIMv._0024GSIWlx(290);
			}
			string _ = SessionRules._0024ticQTo();
			return _0024qoUIpY(_);
		}
	}

	[Token(Token = "0x6000482")]
	[Address(RVA = "0x1AAC478", Offset = "0x1AA8478", Length = "0x320")]
	public unsafe static ulong _0024qMpZIU(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		ulong result = 0uL;
		object obj2;
		SHA256 sHA;
		byte[] array;
		ulong value;
		object obj7 = default;
		ulong num = default;
		object obj8 = default;
		byte[] array2 = default;
		object obj9;
		ulong num3;
		object obj10;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD4B78]
			obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v165 @ X0_v7+98]
			object obj4 = 0;
			bool flag3 = obj4 == null;
			sHA = null;
			array = null;
			value = 0uL;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD7E80]
				object obj5 = 0;
				bool flag4 = ((Dictionary<System.__Canon, ulong>)obj4).TryGetValue((System.__Canon)(object)_1, out value);
				bool flag5 = !flag4;
				object obj6 = !flag5;
				if (obj6 != null)
				{
					goto IL_0508;
				}
				SHA256 sHA2 = SHA256.Create();
				Encoding uTF = Encoding.UTF8;
				string text = _0024heeIMv._0024GSIWlx(287);
				string text2 = text + _1;
				bool flag6 = uTF == null;
				obj7 = 0;
				num = 0uL;
				obj8 = (object)(&sHA);
				sHA = sHA2;
				array = (byte[])(object)text2;
				obj9 = 0;
				if (flag6)
				{
					goto IL_0579;
				}
				nint num2 = (nint)uTF;
				// not recovered: Unmanaged memory load: [v450 @ X8_v40 (Il2CppClass<System.Text.Encoding>)+240]
				num3 = 0uL;
				// not recovered: Unmanaged memory load: [v450 @ X8_v40 (Il2CppClass<System.Text.Encoding>)+248]
				obj9 = 0;
				// not recovered: Indirect call: [v450 @ X8_v40 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				bool flag7 = sHA2 == null;
				obj7 = 0;
				num = 0uL;
				obj8 = (object)(&sHA);
				sHA = sHA2;
				array = array2;
				if (flag7)
				{
					goto IL_0587;
				}
				byte[] array3 = sHA2.ComputeHash(array2);
				bool flag8 = array3 == null;
				obj7 = 0;
				num = 0uL;
				obj8 = (object)(&sHA);
				sHA = sHA2;
				array = array2;
				obj9 = 0;
				if (flag8)
				{
					goto IL_0595;
				}
				obj10 = array3.Length;
				object obj11 = array3 + 32;
				num3 = 0uL;
				object obj12 = 0;
				while (true)
				{
					bool flag9 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
					object obj13 = !flag9;
					if (obj13 != null)
					{
						break;
					}
					obj12++;
					// not recovered: Unmanaged memory load: [v574 @ X11_v4+v299 @ X8_v42]
					num3 = 0 | num3;
					bool flag10 = (nint)obj12 != 5;
					value = num3;
					if (flag10)
					{
						continue;
					}
					goto IL_0253;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				obj7 = 0;
				num = 0uL;
				obj8 = (object)(&sHA);
				array = array2;
				obj9 = 0;
			}
			goto IL_054e;
		}
		goto IL_067c;
		IL_055c:
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_056a;
		IL_056a:
		// not recovered: Method not found @186C100
		goto IL_0579;
		IL_067c:
		return result;
		IL_0348:
		// not recovered: Method not found @186D9C8
		obj9 = 0;
		goto IL_0734;
		IL_0734:
		// not recovered: Unmanaged memory load: [v640 @ X0_v17+8]
		array = (byte[])0;
		// not recovered: Indirect call: [v640 @ X0_v17] (should have been resolved before IL gen)
		goto IL_06e8;
		IL_06e8:
		bool flag11 = num == 0;
		object obj14 = !flag11;
		if (obj14 != null)
		{
			goto IL_055c;
		}
		bool flag12 = obj7 == null;
		object obj15 = !flag12;
		ex2 = (OutOfMemoryException)num;
		object obj16;
		if (obj15 == null)
		{
			if ((nint)obj16 != 6)
			{
				bool flag13 = obj16 == null;
				object obj17 = !flag13;
				result = num;
				if (obj17 != null)
				{
					goto IL_067c;
				}
			}
			object obj18 = obj2;
			// not recovered: Unmanaged memory load: [v645 @ X8_v11+98]
			object obj19 = 0;
			if (obj19 != null)
			{
				// not recovered: Method not found @26BEC84
				object obj20 = default;
				bool flag14 = (nint)obj20 < 1025;
				array = null;
				if (!flag14)
				{
					object obj21 = obj2;
					// not recovered: Unmanaged memory load: [v649 @ X8_v18+98]
					object obj22 = 0;
					bool flag15 = obj22 == null;
					array = null;
					if (flag15)
					{
						goto IL_054e;
					}
					// not recovered: Method not found @26BF84C
					array = null;
				}
				object obj23 = obj2;
				// not recovered: Unmanaged memory load: [v654 @ X8_v14+98]
				object obj24 = 0;
				if (obj24 != null)
				{
					((Dictionary<System.__Canon, ulong>)obj24)[(System.__Canon)(object)_1] = value;
					goto IL_0508;
				}
			}
			goto IL_054e;
		}
		goto IL_056a;
		IL_0579:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0587;
		IL_0587:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0595;
		IL_0508:
		result = value;
		goto IL_067c;
		IL_0253:
		obj16 = 6;
		obj7 = 0;
		num = 0uL;
		obj8 = (object)(&sHA);
		array = array2;
		value = num3;
		obj9 = 0;
		goto IL_0776;
		IL_0776:
		object obj25 = obj8;
		if (obj8 == null)
		{
			goto IL_06e8;
		}
		object obj26 = obj25;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj10 = 0;
		// not recovered: Unmanaged memory load: [v560 @ X8_v20+126]
		num3 = 0uL;
		// not recovered: Unmanaged memory load: [v560 @ X8_v20+126]
		if ((nint)0 == 0)
		{
			goto IL_0348;
		}
		// not recovered: Unmanaged memory load: [v560 @ X8_v20+90]
		object obj27 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v624 @ X10_v10-8]
			if (0 == (nint)obj10)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v560 @ X8_v20+126]
			num3 = (ulong)(-1);
			obj10 = obj27 + 16;
			bool flag16 = num3 != 1;
			obj27 = obj10;
			if (flag16)
			{
				continue;
			}
			goto IL_0348;
		}
		num3 = (ulong)(long)obj27;
		object obj28 = obj26 + obj27;
		object obj29 = obj28 + 304;
		obj10 = obj27;
		goto IL_0734;
		IL_0595:
		NullReferenceException ex5 = new NullReferenceException();
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
		}
		else
		{
			if ((nint)array != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				ulong result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj30 = default;
			num = (ulong)(long)obj30;
		}
		obj16 = 0;
		goto IL_0776;
		IL_054e:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_055c;
	}

	[Token(Token = "0x6000483")]
	[Address(RVA = "0x1AAC798", Offset = "0x1AA8798", Length = "0x110")]
	public static string _0024OlOFte(ulong _1)
	{
		// not recovered: Unmanaged memory load: [3CD5F70]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		int num = 9;
		object obj2 = 24;
		object obj3 = 0;
		char[] array = default;
		char c = (char)(int)array;
		ulong num2 = _1;
		while (true)
		{
			if ((nint)obj2 == 20)
			{
				if (array != null)
				{
					bool flag = array.Length < 4;
					object obj4 = !flag;
					object obj5 = array.Length - 4;
					bool flag2 = obj5 == null;
					object obj6 = ~obj4;
					object obj7 = obj6 | flag2;
					if (obj7 != null)
					{
						break;
					}
					array[4] = '-';
					goto IL_01e1;
				}
			}
			else
			{
				bool flag3 = obj3 == null;
				object obj8 = !flag3;
				if (obj8 == null)
				{
					obj3 = 1;
				}
				string text = _0024heeIMv._0024GSIWlx(288);
				if (text != null)
				{
					num = (int)(num2 & 0x1F);
					c = text[num];
					if (array != null)
					{
						object obj9 = obj2 - 16;
						bool flag4 = (nint)obj9 < array.Length;
						object obj10 = !flag4;
						if (obj10 != null)
						{
							break;
						}
						num2 = (ulong)((long)num2 >> 5);
						object obj11 = 0;
						goto IL_01e1;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
			IL_01e1:
			obj2--;
			if ((nint)obj2 == 15)
			{
				return ((string)null).CreateString(array);
			}
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000484")]
	[Address(RVA = "0x1AAC8A8", Offset = "0x1AA88A8", Length = "0xF0")]
	public static bool _0024nqJbxC(string _1, out ulong _2)
	{
		_2.m_value = 0uL;
		if (_1 != null)
		{
			if (_1._stringLength != 8)
			{
				goto IL_0114;
			}
			object obj = 0;
			int num = 0;
			while (true)
			{
				char value = _1[num];
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 == null)
				{
					obj = 1;
				}
				string text = _0024heeIMv._0024GSIWlx(288);
				if (text == null)
				{
					break;
				}
				int num2 = text.IndexOf(value);
				int num3 = (int)(num2 & 0x80000000L);
				bool flag2 = num3 == 0;
				object obj3 = !flag2;
				if (obj3 == null)
				{
					num++;
					int num4 = (int)((long)num2 | (long)_2.m_value);
					_2.m_value = (ulong)num4;
					if (num >= _1._stringLength)
					{
						bool flag3 = num4 == 0;
						return !flag3;
					}
					continue;
				}
				goto IL_0114;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_0114:
		return false;
	}

	[Token(Token = "0x6000485")]
	[Address(RVA = "0x1AAC998", Offset = "0x1AA8998", Length = "0x8C")]
	public static string _0024qoUIpY(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			return (string)0;
		}
		ulong _2 = _0024qMpZIU(_1);
		return _0024OlOFte(_2);
	}

	[Token(Token = "0x6000486")]
	[Address(RVA = "0x1AACA24", Offset = "0x1AA8A24", Length = "0x400")]
	public unsafe static bool _0024qIggyw(string _1, string _2)
	{
		bool flag = _0024yUiyoP._0024syKsMe(_2);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj22 = default;
		string text5;
		object obj30;
		object obj21;
		if (obj == null)
		{
			string text = _0024heeIMv._0024GSIWlx(289);
			bool flag3 = _2 == text;
			bool flag4 = !flag3;
			object obj2 = !flag4;
			if (obj2 == null && _0024bBlagq._0024DxAjez(_1) == Badge.None)
			{
				string text2 = _0024JiuSZU._0024dmLyPq(_2);
				string _3 = _0024heeIMv._0024GSIWlx(290);
				string text3 = _0024JiuSZU._0024dmLyPq(_3);
				bool flag5 = text2 == text3;
				bool flag6 = !flag5;
				object obj3 = !flag6;
				if (obj3 == null)
				{
					string _4 = PlayerStats._0024JjvyOM();
					string text4 = _0024JiuSZU._0024dmLyPq(_4);
					if (!(text2 == text4))
					{
						// not recovered: Method not found @1A18DE4
						UnityEngine.Object obj4 = default;
						if (!obj4)
						{
							goto IL_00ba;
						}
						bool flag7 = (object)obj4 == null;
						object obj5 = 0;
						text5 = null;
						if (!flag7)
						{
							// not recovered: Unmanaged memory load: [v303 @ X0_v36 (UnityEngine.Object)+50]
							obj5 = 0;
							// not recovered: Unmanaged memory load: [v303 @ X0_v36 (UnityEngine.Object)+50]
							bool flag8 = (nint)0 == 0;
							text5 = null;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [3CD5130]
								object obj6 = 0;
								text5 = (string)obj6;
								// not recovered: Method not found @15D4F50
								object obj7 = default;
								if (obj7 == null)
								{
									goto IL_063a;
								}
								// not recovered: Unmanaged memory load: [3CD4D10]
								object obj8 = 0;
								// not recovered: Unmanaged memory load: [3CD5138]
								object obj9 = 0;
								// not recovered: Unmanaged memory load: [v303 @ X0_v36 (UnityEngine.Object)+50]
								object obj10 = 0;
								object obj11 = obj7;
								bool flag10 = default;
								object obj20 = default;
								UnityEngine.Object obj28 = default;
								while (true)
								{
									object obj12 = obj11;
									// not recovered: Unmanaged memory load: [v437 @ X8_v33+126]
									object obj13 = 0;
									// not recovered: Unmanaged memory load: [v437 @ X8_v33+126]
									if ((nint)0 == 0)
									{
										goto IL_0341;
									}
									// not recovered: Unmanaged memory load: [v437 @ X8_v33+90]
									object obj14 = (nint)0 + (nint)8;
									bool flag9 = flag10;
									object obj16;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v539 @ X10_v19-8]
										object obj15 = 0 - obj8;
										// not recovered: Unmanaged memory load: [v539 @ X10_v19-8]
										if (0 == (nint)obj8)
										{
											break;
										}
										obj13--;
										obj15 = obj13 - 1;
										bool flag11 = obj15 == null;
										obj16 = obj14 + 16;
										flag10 = (nint)obj13 != 1;
										flag9 = flag10;
										obj14 = obj16;
										if (flag10)
										{
											continue;
										}
										goto IL_0341;
									}
									object obj17 = obj12 + obj14;
									object obj18 = obj17 + 304;
									flag10 = flag9;
									obj16 = obj14;
									obj5 = obj10;
									goto IL_075d;
									IL_075d:
									// not recovered: Unmanaged memory load: [v582 @ X0_v66+8]
									text5 = (string)0;
									// not recovered: Indirect call: [v582 @ X0_v66] (should have been resolved before IL gen)
									object obj19 = obj20 & 1;
									bool flag12 = obj19 == null;
									obj21 = (object)(&obj22);
									if (flag12)
									{
										break;
									}
									if (obj7 == null)
									{
										goto IL_0648;
									}
									object obj23 = obj7;
									// not recovered: Unmanaged memory load: [v593 @ X8_v36+126]
									object obj24 = 0;
									// not recovered: Unmanaged memory load: [v593 @ X8_v36+126]
									if ((nint)0 == 0)
									{
										goto IL_047e;
									}
									// not recovered: Unmanaged memory load: [v593 @ X8_v36+90]
									object obj25 = (nint)0 + (nint)8;
									bool flag13 = flag10;
									while (true)
									{
										// not recovered: Unmanaged memory load: [v636 @ X10_v14-8]
										object obj15 = 0 - obj9;
										// not recovered: Unmanaged memory load: [v636 @ X10_v14-8]
										if (0 == (nint)obj9)
										{
											break;
										}
										obj24--;
										obj15 = obj24 - 1;
										bool flag11 = obj15 == null;
										obj16 = obj25 + 16;
										flag10 = (nint)obj24 != 1;
										flag13 = flag10;
										obj25 = obj16;
										if (flag10)
										{
											continue;
										}
										goto IL_047e;
									}
									object obj26 = obj23 + obj25;
									object obj27 = obj26 + 304;
									flag10 = flag13;
									obj16 = obj25;
									obj10 = obj5;
									goto IL_07ea;
									IL_07ea:
									// not recovered: Indirect call: [v651 @ X0_v69] (should have been resolved before IL gen)
									bool flag14 = obj28;
									bool flag15 = !flag14;
									string text6 = null;
									if (!flag15)
									{
										bool flag16 = (object)obj28 == null;
										obj5 = obj10;
										text5 = null;
										if (flag16)
										{
											goto IL_0656;
										}
										// not recovered: Unmanaged memory load: [v655 @ X0_v71 (UnityEngine.Object)+20]
										bool flag17 = (string)0 != _1;
										bool flag18 = !flag17;
										obj10 = 0;
										text6 = _1;
										if (!flag18)
										{
											// not recovered: Unmanaged memory load: [v655 @ X0_v71 (UnityEngine.Object)+B8]
											bool flag19 = (nint)0 == 0;
											obj10 = 0;
											text6 = _1;
											if (!flag19)
											{
												// not recovered: Unmanaged memory load: [v655 @ X0_v71 (UnityEngine.Object)+28]
												string text7 = _0024JiuSZU._0024dmLyPq((string)0);
												bool flag20 = text7 == text2;
												bool flag21 = !flag20;
												object obj29 = !flag21;
												obj10 = 0;
												text6 = text2;
												obj21 = (object)(&obj22);
												obj5 = 0;
												text5 = text2;
												obj30 = obj20;
												if (obj29 != null)
												{
													goto IL_0823;
												}
											}
										}
									}
									bool flag22 = obj7 == null;
									object obj31 = !flag22;
									obj5 = obj10;
									text5 = text6;
									obj11 = obj7;
									if (obj31 != null)
									{
										continue;
									}
									goto IL_063a;
									IL_047e:
									// not recovered: Method not found @186D9C8
									obj10 = 0;
									goto IL_07ea;
									IL_0341:
									// not recovered: Method not found @186D9C8
									obj5 = 0;
									goto IL_075d;
								}
								goto IL_06f1;
							}
						}
						goto IL_066c;
					}
				}
				obj30 = 1;
				goto IL_0709;
			}
		}
		goto IL_00ba;
		IL_0648:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0656;
		IL_066c:
		NullReferenceException ex2 = new NullReferenceException();
		if ((nint)text5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		else
		{
			if ((nint)text5 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				bool result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
		}
		goto IL_06f1;
		IL_0823:
		// not recovered: Method not found @15D4AE8
		goto IL_0709;
		IL_06f1:
		obj30 = 0;
		goto IL_0823;
		IL_00ba:
		obj30 = 0;
		goto IL_0709;
		IL_0656:
		NullReferenceException ex3 = new NullReferenceException();
		obj21 = (object)(&obj22);
		goto IL_066c;
		IL_0709:
		return (byte)(obj30 & 1) != 0;
		IL_063a:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0648;
	}

	[Token(Token = "0x6000487")]
	[Address(RVA = "0x1AACE24", Offset = "0x1AA8E24", Length = "0xC4")]
	public static string _0024NTIZfM(string _1)
	{
		Badge badge = _0024bBlagq._0024DxAjez(_1);
		if (badge == Badge.Owner)
		{
			return _0024heeIMv._0024GSIWlx(290);
		}
		return _0024qoUIpY(_1);
	}

	[Token(Token = "0x6000489")]
	[Address(RVA = "0x1AACFB4", Offset = "0x1AA8FB4", Length = "0x98")]
	static _0024CCyOOM()
	{
		// not recovered: Unmanaged memory load: [3CD8398]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4B78]
		object obj2 = 0;
		Dictionary<System.__Canon, ulong> dictionary = new Dictionary<System.__Canon, ulong>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		obj4 = dictionary;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
