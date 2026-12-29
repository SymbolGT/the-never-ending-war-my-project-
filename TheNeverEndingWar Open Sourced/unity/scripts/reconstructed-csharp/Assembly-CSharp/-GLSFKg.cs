using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

[Token(Token = "0x20000F5")]
public static class _0024GLSFKg
{
	[Token(Token = "0x20000F6")]
	private class _0024BGOEoZ
	{
		[Token(Token = "0x4000850")]
		[FieldOffset(Offset = "0x10")]
		public long _0024GtnWat;

		[Token(Token = "0x4000851")]
		[FieldOffset(Offset = "0x18")]
		public Badge _0024fGgbaN;

		[Token(Token = "0x60006CA")]
		[Address(RVA = "0x1AE23B8", Offset = "0x1ADE3B8", Length = "0x8")]
		public _0024BGOEoZ()
		{
		}
	}

	[Token(Token = "0x4000844")]
	public const int _0024PUHDmB = 264;

	[Token(Token = "0x4000845")]
	private const int _0024SiVBHT = 256;

	[Token(Token = "0x4000846")]
	private const int _0024hHaKYK = 1000;

	[Token(Token = "0x4000847")]
	private const long _0024jXFMhT = 604800L;

	[Token(Token = "0x4000848")]
	private const string _0024DzitgT = "";

	[Token(Token = "0x4000849")]
	private const string _0024eGGBEG = "";

	[Token(Token = "0x400084A")]
	private static readonly byte[] _0024WGUZED;

	[Token(Token = "0x400084B")]
	private static BigInteger _0024JbnXTU;

	[Token(Token = "0x400084C")]
	private static Dictionary<string, _0024BGOEoZ> _0024YpgWlo;

	[Token(Token = "0x400084D")]
	private static readonly Dictionary<ulong, _0024BGOEoZ> _0024AmoYOu;

	[Token(Token = "0x400084E")]
	private static long _0024KjmesM;

	[Token(Token = "0x400084F")]
	private static long _0024QWfNAw;

	[Token(Token = "0x170000EC")]
	public static long _0024ZMneaX
	{
		[Token(Token = "0x60006B3")]
		[Address(RVA = "0x1AE1E58", Offset = "0x1ADDE58", Length = "0xA8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7CA8]
			object obj = 0;
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			DateTimeOffset dateTimeOffset = default;
			long num = dateTimeOffset.ToUnixTimeSeconds();
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v61 @ X8_v5+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v63 @ X8_v6+30]
			return 0 + num;
		}
	}

	[Token(Token = "0x60006B2")]
	[Address(RVA = "0x1AE1DC0", Offset = "0x1ADDDC0", Length = "0x98")]
	public static void _0024DciKCw()
	{
		// not recovered: Unmanaged memory load: [3CD7CA8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Method not found @26BF84C
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v8+98]
		object obj8 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v8+98]
		object obj9 = 0;
		_ = 0;
	}

	[Token(Token = "0x60006B4")]
	[Address(RVA = "0x1AE1F00", Offset = "0x1ADDF00", Length = "0x1A8")]
	private unsafe static Dictionary<string, _0024BGOEoZ> _0024mRvFVV()
	{
		// not recovered: Unmanaged memory load: [3CD7CA8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4+18]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			// not recovered: Unmanaged memory load: [3CDA720]
			object obj5 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v171 @ X8_v13+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v171 @ X8_v13+98]
			object obj8 = (nint)0 + (nint)24;
			// not recovered: Method not found @1833880
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v176 @ X8_v15+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v177 @ X8_v16+20]
			if ((nint)0 != 0)
			{
				// not recovered: Method not found @26BF84C
				string key = _0024heeIMv._0024GSIWlx(336);
				// not recovered: Unmanaged memory load: [3CD4A78]
				object defaultValue = 0;
				string text = PlayerPrefs.GetString(key, (string)defaultValue);
				if (text != null)
				{
					string[] array = text.Split(',');
					if (array != null)
					{
						if (array.Length != 0)
						{
							object obj11 = obj;
							// not recovered: Unmanaged memory load: [v219 @ X8_v25+98]
							bool flag2 = long.TryParse(array[0], out *(long*)((nint)0 + (nint)40));
							if (array.Length < 2)
							{
								goto IL_0235;
							}
							object obj12 = array.Length & 0xFFFFFFFFL;
							object obj13 = 5;
							while (true)
							{
								object obj14 = obj13 - 4;
								bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj12);
								object obj15 = !flag3;
								if (obj15 != null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v201 @ X0_v18 (System.String[])+v222 @ X21_v6*8]
								bool flag4 = _0024LbtzEX((string)0);
								obj12 = array.Length;
								object obj16 = obj13 - 3;
								obj13++;
								if ((nint)obj16 < array.Length)
								{
									continue;
								}
								goto IL_0235;
							}
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
					}
				}
			}
			return (Dictionary<string, _0024BGOEoZ>)(object)new NullReferenceException();
		}
		goto IL_0235;
		IL_0235:
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v117 @ X8_v7+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v120 @ X8_v8+18]
		return (Dictionary<string, _0024BGOEoZ>)0;
	}

	[Token(Token = "0x60006B5")]
	[Address(RVA = "0x1AE20A8", Offset = "0x1ADE0A8", Length = "0x114")]
	private static bool _0024LbtzEX(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		string text = default;
		if (text == null)
		{
		}
		if (obj != null)
		{
			string[] array = ((string)obj).Split('.', StringSplitOptions.None);
			if (array != null)
			{
				if (array.Length != 3 || !long.TryParse(array[1], out var result))
				{
					goto IL_0187;
				}
				bool flag = array.Length < 2;
				object obj2 = !flag;
				object obj3 = array.Length - 2;
				bool flag2 = obj3 == null;
				object obj4 = ~obj2;
				object obj5 = obj4 | flag2;
				if (obj5 == null)
				{
					if (!int.TryParse(array[2], out var result2))
					{
						goto IL_0187;
					}
					if (array.Length != 0)
					{
						return _0024dBFjSs(array[0], result, (Badge)result2);
					}
				}
				goto IL_01a3;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_01a3;
		IL_0187:
		return false;
		IL_01a3:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x60006B6")]
	[Address(RVA = "0x1AE21BC", Offset = "0x1ADE1BC", Length = "0x1FC")]
	private static bool _0024dBFjSs(string _1, long _2, Badge _3)
	{
		bool result;
		object obj3;
		if (!string.IsNullOrEmpty(_1))
		{
			if (_1 == null)
			{
				goto IL_0327;
			}
			bool flag = _3 > Badge.CoOwner;
			result = false;
			if (!flag)
			{
				bool flag2 = _3 == Badge.Owner;
				result = false;
				if (!flag2)
				{
					object obj = (long)_3 & 0x80000000L;
					bool flag3 = obj == null;
					object obj2 = !flag3;
					result = false;
					if (obj2 == null)
					{
						bool flag4 = _2 < 1;
						result = false;
						if (!flag4)
						{
							bool flag5 = _1._stringLength > 64;
							result = false;
							if (!flag5)
							{
								// not recovered: Unmanaged memory load: [3CD7CA8]
								obj3 = 0;
								Dictionary<string, _0024BGOEoZ> dictionary = _0024mRvFVV();
								if (dictionary != null)
								{
									if (((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
									{
										if (value != null)
										{
											// not recovered: Unmanaged memory load: [v65 @ stack_-48_v4 (System.__Canon)+10]
											if (0 >= _2)
											{
												goto IL_0005;
											}
											goto IL_022b;
										}
									}
									else
									{
										object obj4 = obj3;
										// not recovered: Unmanaged memory load: [v303 @ X8_v20+98]
										object obj5 = 0;
										// not recovered: Unmanaged memory load: [v116 @ X8_v21+18]
										if ((nint)0 != 0)
										{
											// not recovered: Method not found @26BEC84
											object obj6 = default;
											if ((nint)obj6 > 999)
											{
												goto IL_0005;
											}
											goto IL_022b;
										}
									}
								}
								goto IL_0327;
							}
						}
					}
				}
			}
			goto IL_035f;
		}
		goto IL_0005;
		IL_035f:
		return result;
		IL_0327:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_022b:
		object obj7 = obj3;
		// not recovered: Unmanaged memory load: [v313 @ X9_v3+98]
		object obj8 = 0;
		ulong key = _0024CCyOOM._0024qMpZIU(_1);
		// not recovered: Unmanaged memory load: [3CDA738]
		object obj9 = 0;
		object obj10 = new object();
		if (obj10 != null)
		{
			// not recovered: Unmanaged memory load: [v315 @ X8_v12+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v315 @ X8_v12+20]
				((Dictionary<ulong, System.__Canon>)0)[key] = (System.__Canon)obj10;
				// not recovered: Unmanaged memory load: [v315 @ X8_v12+18]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v315 @ X8_v12+18]
					((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1] = (System.__Canon)obj10;
					result = true;
					goto IL_035f;
				}
			}
		}
		goto IL_0327;
		IL_0005:
		result = false;
		goto IL_035f;
	}

	[Token(Token = "0x60006B7")]
	[Address(RVA = "0x1AE23C0", Offset = "0x1ADE3C0", Length = "0x2C8")]
	private unsafe static void _0024piUAzS()
	{
		// not recovered: Unmanaged memory load: [3CD7CA8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		long num = (nint)0 + (nint)40;
		string text = ((long*)num)->ToString();
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj3 = 0;
		StringBuilder stringBuilder = new StringBuilder(text);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v71 @ X8_v8+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v9+18]
		bool flag = (nint)0 == 0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		object obj6 = 0;
		string text2 = text;
		object obj8 = default;
		NullReferenceException ex6 = default;
		NullReferenceException ex9;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD5020]
			obj = 0;
			// not recovered: Unmanaged memory load: [v72 @ X8_v9+18]
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = ((Dictionary<System.__Canon, System.__Canon>)0).GetEnumerator();
			obj6 = 0;
			object obj7 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7;
			while (enumerator3.MoveNext())
			{
				bool flag2 = stringBuilder == null;
				char c = '\0';
				if (flag2)
				{
					goto IL_0380;
				}
				StringBuilder stringBuilder2 = stringBuilder.Append(',');
				bool flag3 = stringBuilder2 == null;
				obj6 = 0;
				c = ',';
				if (!flag3)
				{
					StringBuilder stringBuilder3 = stringBuilder2.Append((string)enumerator2);
					bool flag4 = stringBuilder3 == null;
					obj6 = 0;
					c = (char)(int)enumerator2;
					if (!flag4)
					{
						StringBuilder stringBuilder4 = stringBuilder3.Append('.');
						bool flag5 = obj7 == null;
						obj6 = 0;
						c = '.';
						if (flag5)
						{
							goto IL_0372;
						}
						if (stringBuilder4 != null)
						{
							// not recovered: Unmanaged memory load: [v243 @ stack_-48+10]
							StringBuilder stringBuilder5 = stringBuilder4.Append(0L);
							bool flag6 = stringBuilder5 == null;
							obj6 = 0;
							// not recovered: Unmanaged memory load: [v243 @ stack_-48+10]
							c = '\0';
							if (flag6)
							{
								goto IL_039c;
							}
							StringBuilder stringBuilder6 = stringBuilder5.Append('.');
							bool flag7 = stringBuilder6 == null;
							obj6 = 0;
							text2 = (string)46;
							if (!flag7)
							{
								// not recovered: Unmanaged memory load: [v243 @ stack_-48+18]
								StringBuilder stringBuilder7 = stringBuilder6.Append(0);
								obj6 = 0;
								continue;
							}
							goto IL_03b2;
						}
						NullReferenceException ex = new NullReferenceException();
						obj6 = 0;
						c = '.';
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_0372;
				}
				goto IL_038e;
				IL_0380:
				NullReferenceException ex3 = new NullReferenceException();
				goto IL_038e;
				IL_039c:
				NullReferenceException ex4 = new NullReferenceException();
				text2 = (string)c;
				goto IL_03b2;
				IL_03b2:
				NullReferenceException ex5 = new NullReferenceException();
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = enumerator6;
				obj8 = 0;
				enumerator7 = enumerator2;
				enumerator4 = enumerator6;
				ex6 = (NullReferenceException)(&enumerator3);
				goto IL_03f3;
				IL_038e:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_039c;
				IL_0372:
				NullReferenceException ex8 = new NullReferenceException();
				goto IL_0380;
			}
			// not recovered: Method not found @27AFA94
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator3 = enumerator6;
			obj8 = 0;
			enumerator7 = enumerator2;
			enumerator4 = enumerator6;
			ex6 = (NullReferenceException)(&enumerator3);
			text2 = null;
			ex9 = (NullReferenceException)(&enumerator3);
			goto IL_02bd;
		}
		goto IL_03f3;
		IL_053c:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_03f3:
		ex9 = new NullReferenceException();
		goto IL_0401;
		IL_02bd:
		bool flag8 = enumerator == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj9 = !flag8;
		if (obj9 == null)
		{
			string key = _0024heeIMv._0024GSIWlx(336);
			bool flag9 = stringBuilder == null;
			text2 = null;
			if (!flag9)
			{
				nint num2 = (nint)stringBuilder;
				// not recovered: Indirect call: [v354 @ X8_v18 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
				string value = default;
				PlayerPrefs.SetString(key, value);
				Saves._0024BwxHZw();
				return;
			}
			goto IL_03f3;
		}
		goto IL_0401;
		IL_0401:
		// not recovered: Method not found @186C100
		object obj10;
		OutOfMemoryException ex10;
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj10 = obj8;
		}
		else
		{
			bool flag10 = (nint)text2 != 1;
			OutOfMemoryException ex11 = default;
			ex10 = ex11;
			if (flag10)
			{
				goto IL_053c;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj10 = obj11;
			// not recovered: Method not found @3AE3D80
			obj8 = obj11;
		}
		// not recovered: Method not found @27AFA94
		bool flag11 = obj10 == null;
		text2 = null;
		ex9 = ex6;
		if (flag11)
		{
			goto IL_02bd;
		}
		OutOfMemoryException ex12 = new OutOfMemoryException();
		text2 = null;
		ex10 = ex12;
		goto IL_053c;
	}

	[Token(Token = "0x60006B8")]
	[Address(RVA = "0x1AE2688", Offset = "0x1ADE688", Length = "0xB4")]
	public static void _0024uHYyJm(long _1)
	{
		if (_1 >= 1)
		{
			// not recovered: Unmanaged memory load: [3CD7CA8]
			object obj = 0;
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			DateTimeOffset dateTimeOffset = default;
			long num = dateTimeOffset.ToUnixTimeSeconds();
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v93 @ X8_v8+98]
			object obj3 = 0;
			object obj4 = _1 - num;
		}
	}

	[Token(Token = "0x60006B9")]
	[Address(RVA = "0x1AE273C", Offset = "0x1ADE73C", Length = "0x114")]
	public static void _0024NXlGFu(string[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD7CA8]
		object obj = 0;
		Dictionary<string, _0024BGOEoZ> dictionary = _0024mRvFVV();
		bool flag = _1 == null;
		bool flag2 = (byte)(int)dictionary != 0;
		long num;
		if (!flag)
		{
			bool flag3 = _1.Length < 1;
			flag2 = (byte)(int)dictionary != 0;
			if (!flag3)
			{
				object obj2 = _1.Length & 0xFFFFFFFFL;
				object obj3 = _1 + 32;
				object obj4 = 0;
				object obj5 = 0;
				do
				{
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
					object obj6 = !flag4;
					if (obj6 == null)
					{
						// not recovered: Unmanaged memory load: [v66 @ X23_v5+v118 @ X22_v6*8]
						flag2 = _0024LbtzEX((string)0);
						obj2 = _1.Length;
						obj4++;
						obj5 |= flag2;
						continue;
					}
					throw new IndexOutOfRangeException();
				}
				while ((nint)obj4 < _1.Length);
				object obj7 = obj5 & 1;
				bool flag5 = obj7 == null;
				object obj8 = !flag5;
				num = (flag2 ? 1 : 0);
				if (obj8 != null)
				{
					goto IL_01a9;
				}
			}
		}
		num = _0024ZMneaX;
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v110 @ X9_v2+98]
		object obj10 = 0;
		long num2 = num;
		// not recovered: Unmanaged memory load: [v113 @ X9_v3+28]
		object obj11 = num2 - 0;
		long num3 = num;
		// not recovered: Unmanaged memory load: [v113 @ X9_v3+28]
		if (num3 < 0)
		{
			obj11 = 0 - obj11;
		}
		if ((nint)obj11 < 3600)
		{
			return;
		}
		goto IL_01a9;
		IL_01a9:
		long num4 = _0024ZMneaX;
		object obj12 = obj;
		// not recovered: Unmanaged memory load: [v231 @ X8_v5+98]
		object obj13 = 0;
		_0024piUAzS();
	}

	[Token(Token = "0x60006BA")]
	[Address(RVA = "0x1AE2850", Offset = "0x1ADE850", Length = "0x80")]
	public static void _0024TsLlxJ(string _1, long _2)
	{
		if (_0024dBFjSs(_1, _2, Badge.None))
		{
			_0024piUAzS();
		}
	}

	[Token(Token = "0x60006BB")]
	[Address(RVA = "0x1AE28D0", Offset = "0x1ADE8D0", Length = "0x8C")]
	private static bool _0024vTNgQT(_0024BGOEoZ _1)
	{
		if (_1 != null)
		{
			if (_1._0024fGgbaN != Badge.None)
			{
				// not recovered: Unmanaged memory load: [3CD7CA8]
				object obj = 0;
				long num = _0024ZMneaX;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v103 @ X8_v6+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v105 @ X8_v7+28]
				object obj4 = num - 0;
				object obj5 = obj4 - 604800;
				bool flag = (nint)obj5 < 0;
				object obj6 = obj4 ^ 0x93A80;
				object obj7 = obj4 ^ obj5;
				object obj8 = obj6 & obj7;
				bool flag2 = (nint)obj8 < 0;
				bool flag3 = flag == flag2;
				return !flag3;
			}
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60006BC")]
	[Address(RVA = "0x1AD8A80", Offset = "0x1AD4A80", Length = "0xCC")]
	public static bool _0024ywjVay(ulong _1, out Badge _2)
	{
		// not recovered: Unmanaged memory load: [3CD7CA8]
		object obj = 0;
		Dictionary<string, _0024BGOEoZ> dictionary = _0024mRvFVV();
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v5+20]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v53 @ X8_v5+20]
			int value__;
			bool result;
			if (((Dictionary<ulong, System.__Canon>)0).TryGetValue(_1, out var value) && _0024vTNgQT((_0024BGOEoZ)(object)value))
			{
				if (value == null)
				{
					goto IL_0112;
				}
				// not recovered: Unmanaged memory load: [v58 @ stack_-28_v3 (System.__Canon)+18]
				value__ = 0;
				result = true;
			}
			else
			{
				result = false;
				value__ = 0;
			}
			_2.value__ = value__;
			return result;
		}
		goto IL_0112;
		IL_0112:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60006BD")]
	[Address(RVA = "0x1ADAFF4", Offset = "0x1AD6FF4", Length = "0xA0")]
	public static bool _0024fPscMh(string _1)
	{
		if (_1 != null)
		{
			Dictionary<string, _0024BGOEoZ> dictionary = _0024mRvFVV();
			if (dictionary == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			if (((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
			{
				return _0024vTNgQT((_0024BGOEoZ)(object)value);
			}
		}
		return false;
	}

	[Token(Token = "0x60006BE")]
	[Address(RVA = "0x1ADB2B0", Offset = "0x1AD72B0", Length = "0xAC")]
	public static Badge _0024IUsfXr(string _1)
	{
		if (_1 != null)
		{
			Dictionary<string, _0024BGOEoZ> dictionary = _0024mRvFVV();
			if (dictionary != null)
			{
				if (!((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).TryGetValue((System.__Canon)(object)_1, out System.__Canon value) || !_0024vTNgQT((_0024BGOEoZ)(object)value))
				{
					goto IL_00c0;
				}
				if (value != null)
				{
					// not recovered: Unmanaged memory load: [v50 @ stack_-18_v5 (System.__Canon)+18]
					return Badge.None;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Badge)ex;
		}
		goto IL_00c0;
		IL_00c0:
		return Badge.None;
	}

	[Token(Token = "0x60006BF")]
	[Address(RVA = "0x1AE295C", Offset = "0x1ADE95C", Length = "0xA0")]
	public static long _0024FDRPQk(string _1)
	{
		if (_1 != null)
		{
			Dictionary<string, _0024BGOEoZ> dictionary = _0024mRvFVV();
			if (dictionary != null)
			{
				if (!((Dictionary<System.__Canon, System.__Canon>)(object)dictionary).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
				{
					goto IL_0096;
				}
				if (value != null)
				{
					// not recovered: Unmanaged memory load: [v50 @ stack_-18_v5 (System.__Canon)+10]
					return 0L;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (long)ex;
		}
		goto IL_0096;
		IL_0096:
		return 0L;
	}

	[Token(Token = "0x60006C0")]
	[Address(RVA = "0x1AE29FC", Offset = "0x1ADE9FC", Length = "0x84")]
	public static bool _0024OjDeVR(string _1, long _2, long _3)
	{
		long num = _0024ZMneaX;
		if (num > _3)
		{
			return true;
		}
		long num2 = _0024FDRPQk(_1);
		object obj = num2 - _2;
		bool flag = (nint)obj < 0;
		bool flag2 = obj == null;
		long num3 = num2 ^ _2;
		long num4 = num2 ^ obj;
		long num5 = num3 & num4;
		bool flag3 = num5 < 0;
		bool flag4 = flag == flag3;
		object obj2 = !flag2;
		return (byte)((flag4 & obj2) ? 1 : 0) != 0;
	}

	[Token(Token = "0x60006C1")]
	[Address(RVA = "0x1AE2A80", Offset = "0x1ADEA80", Length = "0x1A8")]
	public static byte[] _0024mPhzAJ(long _1, long _2, string _3)
	{
		string _4 = default;
		byte[] array = _0024nDJUjo(_4);
		byte[] result;
		long num = default;
		if (array != null)
		{
			object obj = num - 1;
			bool flag = (long)obj < 4294967294L;
			object obj2 = !flag;
			object obj3 = obj - 4294967294L;
			bool flag2 = obj3 == null;
			object obj4 = !flag2;
			object obj5 = obj2 & obj4;
			result = null;
			if (obj5 == null)
			{
				object obj6 = _1 - 1;
				bool flag3 = (long)obj6 < 4294967294L;
				object obj7 = !flag3;
				object obj8 = obj6 - 4294967294L;
				bool flag4 = obj8 == null;
				object obj9 = !flag4;
				object obj10 = obj7 & obj9;
				result = null;
				if (obj10 == null)
				{
					bool flag5 = array.Length != 256;
					result = null;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj11 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						byte[] bytes = BitConverter.GetBytes((uint)_1);
						Array array2 = default;
						Buffer.BlockCopy(bytes, 0, array2, 0, 4);
						byte[] bytes2 = BitConverter.GetBytes((uint)num);
						Buffer.BlockCopy(bytes2, 0, array2, 4, 4);
						Buffer.BlockCopy(array, 0, array2, 8, 256);
						result = (byte[])array2;
					}
				}
			}
			goto IL_01e5;
		}
		NullReferenceException ex = new NullReferenceException();
		bool flag6 = num != 1;
		NullReferenceException ex2 = ex;
		if (!flag6)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @18338E0
			object obj13 = default;
			object obj12 = obj13;
			// not recovered: Method not found @1834088
			object obj15 = default;
			object obj14 = obj15 & 1;
			if (obj14 != null)
			{
				// not recovered: Method not found @3AE3D80
				result = null;
				goto IL_01e5;
			}
			// not recovered: Method not found @3AE3E10
			object obj16 = obj13;
			num = 61776440L;
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex3 = default;
			ex2 = ex3;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		byte[] result2 = default;
		return result2;
		IL_01e5:
		return result;
	}

	[Token(Token = "0x60006C2")]
	[Address(RVA = "0x1AE2CFC", Offset = "0x1ADECFC", Length = "0x4C")]
	public static void _0024LZHXrJ(byte[] _1, out long _2, out long _3)
	{
		uint num = BitConverter.ToUInt32(_1, 0);
		_2.m_value = (int)num;
		uint num2 = BitConverter.ToUInt32(_1, 4);
		_3.m_value = (int)num2;
	}

	[Token(Token = "0x60006C3")]
	[Address(RVA = "0x1AE2D48", Offset = "0x1ADED48", Length = "0x84")]
	public static bool _0024UeHPAj(Badge _1, string _2, byte[] _3)
	{
		if (_1 != Badge.None)
		{
			return _0024KTvzXI(_1, _2, _3);
		}
		return false;
	}

	[Token(Token = "0x60006C4")]
	[Address(RVA = "0x1AE2DCC", Offset = "0x1ADEDCC", Length = "0x268")]
	public static bool _0024KTvzXI(Badge _1, string _2, byte[] _3)
	{
		if (_3 == null)
		{
			goto IL_02c0;
		}
		bool flag = _1 > Badge.CoOwner;
		bool result = false;
		if (!flag)
		{
			bool flag2 = _1 == Badge.Owner;
			result = false;
			if (!flag2)
			{
				object obj = (long)_1 & 0x80000000L;
				bool flag3 = obj == null;
				object obj2 = !flag3;
				result = false;
				if (obj2 == null)
				{
					bool flag4 = _3.Length != 264;
					result = false;
					if (!flag4)
					{
						uint num = BitConverter.ToUInt32(_3, 0);
						uint num2 = BitConverter.ToUInt32(_3, 4);
						// not recovered: Unmanaged memory load: [3CD48C8]
						object obj3 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						Array array = default;
						Buffer.BlockCopy(_3, 8, array, 0, 256);
						// not recovered: Unmanaged memory load: [3CD4B68]
						object obj4 = 0;
						// not recovered: Unknown call target operand: "SzArrayNew"
						string text = _0024heeIMv._0024GSIWlx(337);
						string[] array2 = default;
						if (array2 == null)
						{
							NullReferenceException ex = new NullReferenceException();
							return (byte)(int)ex != 0;
						}
						// not recovered: Method not found @15D4AC4
						// not recovered: Method not found @15D4AC4
						string text2 = _0024heeIMv._0024GSIWlx(270);
						// not recovered: Method not found @15D4AC4
						int num3 = default;
						string text3 = num3.ToString();
						// not recovered: Method not found @15D4AC4
						string text4 = _0024heeIMv._0024GSIWlx(270);
						// not recovered: Method not found @15D4AC4
						long _4 = default;
						string text5 = _4.ToString();
						// not recovered: Method not found @15D4AC4
						string text6 = _0024heeIMv._0024GSIWlx(270);
						// not recovered: Method not found @15D4AC4
						long num4 = default;
						string text7 = num4.ToString();
						// not recovered: Method not found @15D4AC4
						string _5 = string.Concat(array2);
						if (!_0024fVLvtf(_5, (byte[])array))
						{
							goto IL_02c0;
						}
						if (_0024dBFjSs(_2, _4, _1))
						{
							_0024piUAzS();
						}
						result = true;
					}
				}
			}
		}
		goto IL_02f9;
		IL_02c0:
		result = false;
		goto IL_02f9;
		IL_02f9:
		return result;
	}

	[Token(Token = "0x60006C5")]
	[Address(RVA = "0x1AE3034", Offset = "0x1ADF034", Length = "0x10C")]
	public static bool _0024fVLvtf(string _1, byte[] _2)
	{
		if (_2 != null)
		{
			if (_2.Length == 256)
			{
				BigInteger value = _0024qlVroL(_2);
				BigInteger modulus = 65537;
				BigInteger bigInteger = BigInteger.ModPow(value, (BigInteger)_2, modulus);
				BigInteger bigInteger2 = _0024dNidaV(_1);
				return bigInteger == (BigInteger)_2;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60006C6")]
	[Address(RVA = "0x1AE320C", Offset = "0x1ADF20C", Length = "0x28C")]
	private unsafe static BigInteger _0024dNidaV(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		SHA256 sHA = (SHA256)0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		bool flag = array == null;
		int num = 256;
		Array array2 = (Array)66646016;
		object obj = default;
		object obj2 = default;
		object obj3;
		object obj6;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4D08]
			obj = 0;
			// not recovered: Unmanaged memory load: [3CD7CA8]
			obj2 = 0;
			obj3 = 33;
			while (true)
			{
				object obj4 = obj3 - 32;
				// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Array)+18]
				bool flag2 = (nint)obj4 < 0;
				object obj5 = !flag2;
				num = 256;
				obj6 = 255;
				array2 = array;
				if (obj5 != null)
				{
					break;
				}
				_ = 255;
				obj3++;
				if ((nint)obj3 != 288)
				{
					continue;
				}
				goto IL_0077;
			}
			goto IL_046b;
		}
		goto IL_0479;
		IL_04a3:
		// not recovered: Method not found @186C100
		goto IL_04b2;
		IL_046b:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0479;
		IL_04b2:
		NullReferenceException ex2 = new NullReferenceException();
		object obj7 = default;
		NullReferenceException ex3 = default;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj7 = 1;
		}
		else
		{
			if (num != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				BigInteger result = default;
				return result;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj8 = default;
			ex3 = (NullReferenceException)obj8;
		}
		goto IL_0245;
		IL_0077:
		// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Array)+18]
		object obj9 = 0 & 0xFFFFFFFEL;
		bool flag3 = obj9 == null;
		num = 256;
		obj6 = 255;
		array2 = array;
		if (flag3)
		{
			goto IL_046b;
		}
		_ = 1;
		SHA256 sHA2 = SHA256.Create();
		Encoding uTF = Encoding.UTF8;
		bool flag4 = uTF == null;
		num = 256;
		obj7 = 0;
		ex3 = null;
		SHA256 sHA3 = default;
		object obj10 = (object)(&sHA3);
		sHA3 = sHA2;
		obj6 = 255;
		array2 = array;
		if (flag4)
		{
			goto IL_0495;
		}
		nint num2 = (nint)uTF;
		// not recovered: Unmanaged memory load: [v355 @ X8_v28 (Il2CppClass<System.Text.Encoding>)+240]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v355 @ X8_v28 (Il2CppClass<System.Text.Encoding>)+248]
		Array array3 = (Array)0;
		// not recovered: Indirect call: [v355 @ X8_v28 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
		bool flag5 = sHA2 == null;
		byte[] array4 = default;
		num = (int)array4;
		obj7 = 0;
		ex3 = null;
		obj10 = (object)(&sHA3);
		sHA3 = sHA2;
		obj6 = 255;
		array2 = array;
		if (!flag5)
		{
			byte[] src = sHA2.ComputeHash(array4);
			Buffer.BlockCopy(src, 0, array, 224, 32);
			object obj11 = 0;
			int num3 = 32;
			int num4 = 224;
			num = 0;
			array3 = array;
			obj7 = 0;
			ex3 = null;
			obj10 = (object)(&sHA3);
			obj6 = 255;
			array2 = array;
			goto IL_0245;
		}
		goto IL_04b2;
		IL_030e:
		// not recovered: Method not found @186D9C8
		array3 = null;
		goto IL_062e;
		IL_062e:
		// not recovered: Unmanaged memory load: [v546 @ X0_v37+8]
		num = 0;
		// not recovered: Indirect call: [v546 @ X0_v37] (should have been resolved before IL gen)
		goto IL_05e2;
		IL_05e2:
		bool flag6 = ex3 == null;
		object obj12 = !flag6;
		if (obj12 != null)
		{
			goto IL_0487;
		}
		bool flag7 = obj7 == null;
		object obj13 = !flag7;
		NullReferenceException ex4 = ex3;
		if (obj13 == null)
		{
			object obj14 = obj2;
			// not recovered: Unmanaged memory load: [v550 @ X0_v31+98]
			object obj15 = 0;
			Array array5 = (Array)obj15;
			if (obj15 != null)
			{
				// not recovered: Unmanaged memory load: [v147 @ X0_v32 (System.Array)+18]
				int num4 = (int)((nint)224 - (nint)0);
				Array dst = array2;
				int dstOffset = num4;
				// not recovered: Unmanaged memory load: [v147 @ X0_v32 (System.Array)+18]
				Buffer.BlockCopy((Array)obj15, 0, dst, dstOffset, 0);
				// not recovered: Unmanaged memory load: [v162 @ X19_v8 (System.Array)+18]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v147 @ X0_v32 (System.Array)+18]
				object obj16 = (nint)223 - (nint)0;
				// not recovered: Unmanaged memory load: [v162 @ X19_v8 (System.Array)+18]
				bool flag8 = (nint)obj16 < 0;
				object obj17 = !flag8;
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v147 @ X0_v32 (System.Array)+18]
				int num3 = 0;
				num = 0;
				array3 = array2;
				if (obj17 == null)
				{
					object obj18 = (object)array2 + obj16;
					_ = 0;
					return _0024qlVroL((byte[])array2);
				}
				goto IL_046b;
			}
			goto IL_0479;
		}
		goto IL_04a3;
		IL_0245:
		object obj19 = obj10;
		if (obj10 == null)
		{
			goto IL_05e2;
		}
		object obj20 = obj19;
		// not recovered: Unmanaged memory load: [v426 @ X8_v21+126]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v426 @ X8_v21+126]
		if ((nint)0 == 0)
		{
			goto IL_030e;
		}
		// not recovered: Unmanaged memory load: [v426 @ X8_v21+90]
		object obj21 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v527 @ X10_v13-8]
			if (0 == (nint)obj)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v426 @ X8_v21+126]
			obj3 = -1;
			obj6 = obj21 + 16;
			bool flag9 = (nint)obj3 != 1;
			obj21 = obj6;
			if (flag9)
			{
				continue;
			}
			goto IL_030e;
		}
		obj3 = obj21;
		object obj22 = obj20 + obj21;
		object obj23 = obj22 + 304;
		obj6 = obj21;
		goto IL_062e;
		IL_0479:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0487;
		IL_0487:
		OutOfMemoryException ex6 = new OutOfMemoryException();
		goto IL_0495;
		IL_0495:
		ex4 = new NullReferenceException();
		goto IL_04a3;
	}

	[Token(Token = "0x60006C7")]
	[Address(RVA = "0x1AE2C28", Offset = "0x1ADEC28", Length = "0xD4")]
	public static byte[] _0024nDJUjo(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		string text = default;
		if (text == null)
		{
		}
		if (obj != null)
		{
			string text2 = ((string)obj).Replace('-', '+');
			if (text2 != null)
			{
				string text3 = text2.Replace('_', '/');
				if (text3 != null)
				{
					object obj2 = text3._stringLength + 3;
					object obj3 = text3._stringLength + 6;
					bool flag = (nint)obj2 < 0;
					object obj4 = obj2 ^ obj2;
					object obj5 = obj2 & obj4;
					bool flag2 = (nint)obj5 < 0;
					bool flag3 = flag == flag2;
					object obj6 = !flag3;
					object obj7 = ~obj6;
					if (obj7 != null)
					{
						obj3 = obj2;
					}
					int totalWidth = (int)(obj3 & 0xFFFFFFFCL);
					string s = text3.PadRight(totalWidth, '=');
					return Convert.FromBase64String(s);
				}
			}
		}
		return (byte[])(object)new NullReferenceException();
	}

	[Token(Token = "0x60006C8")]
	[Address(RVA = "0x1AE3140", Offset = "0x1ADF140", Length = "0xCC")]
	private static BigInteger _0024qlVroL(byte[] _1)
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

	[Token(Token = "0x60006C9")]
	[Address(RVA = "0x1AE3498", Offset = "0x1ADF498", Length = "0x194")]
	static _0024GLSFKg()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		if (obj2 != null)
		{
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3+18]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v4+FC]
			object obj4 = num * 0;
			bool flag = (nint)obj4 < 20;
			object obj5 = !flag;
			if (obj5 == null)
			{
				// not recovered: Unmanaged memory load: [3CD86A0]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CD7CA8]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3CDA748]
				object obj8 = 0;
				object obj9 = obj2 + 32;
				// not recovered: Method not found @3AE3D60
				object obj10 = obj7;
				// not recovered: Unmanaged memory load: [v93 @ X8_v8+98]
				object obj11 = 0;
				obj11 = obj2;
				object obj12 = obj7;
				// not recovered: Method not found @1833880
				string _ = _0024heeIMv._0024GSIWlx(338);
				byte[] _2 = _0024nDJUjo(_);
				BigInteger bigInteger = _0024qlVroL(_2);
				object obj13 = obj7;
				// not recovered: Unmanaged memory load: [v167 @ X8_v12+98]
				object obj14 = 0;
				int num2 = 0;
				// not recovered: Unmanaged memory load: [v167 @ X8_v12+98]
				object obj15 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				Dictionary<ulong, System.__Canon> dictionary = new Dictionary<ulong, System.__Canon>();
				object obj16 = obj7;
				// not recovered: Unmanaged memory load: [v177 @ X8_v14+98]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v177 @ X8_v14+98]
				object obj18 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
				return;
			}
			object obj19 = 10653696 + 1401;
			object obj20 = 10645504 + 675;
			// not recovered: Method not found @1833D84
		}
		else
		{
			object obj21 = 10809344 + 1;
			// not recovered: Method not found @1833D88
		}
		throw new ArgumentNullException();
	}
}
