using System;
using System.Runtime.CompilerServices;

[Token(Token = "0x2000106")]
public static class _0024heeIMv
{
	[Token(Token = "0x40008FA")]
	private static readonly string _0024rynaGn;

	[Token(Token = "0x40008FB")]
	private static readonly int _0024zNHEwg;

	[Token(Token = "0x40008FC")]
	private static readonly byte[] _0024YJKXiw;

	[Token(Token = "0x40008FD")]
	private static readonly int[] _0024YVYOrH;

	[Token(Token = "0x40008FE")]
	private static readonly string[] _0024ILJCtQ;

	[Token(Token = "0x6000743")]
	[Address(RVA = "0x1AEDF98", Offset = "0x1AE9F98", Length = "0xBC")]
	public static string _0024GSIWlx(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+20]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+20]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v50 @ X21_v2+18]
			bool flag = (nint)0 < (nint)_1;
			object obj5 = !flag;
			// not recovered: Unmanaged memory load: [v50 @ X21_v2+18]
			object obj6 = -_1;
			bool flag2 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag2;
			if (obj8 == null)
			{
				// not recovered: Unmanaged memory load: [v49 @ X8_v4+20]
				object obj9 = (nint)0 + (nint)_1;
				object obj10 = obj9 + 32;
				string result = (string)obj10;
				bool flag3 = obj10 == null;
				object obj11 = !flag3;
				if (obj11 == null)
				{
					string text = _0024QXIfoi(_1);
					// not recovered: Unmanaged memory load: [v50 @ X21_v2+18]
					bool flag4 = (nint)0 < (nint)_1;
					object obj12 = !flag4;
					// not recovered: Unmanaged memory load: [v50 @ X21_v2+18]
					object obj13 = -_1;
					bool flag5 = obj13 == null;
					object obj14 = ~obj12;
					object obj15 = obj14 | flag5;
					if (obj15 != null)
					{
						goto IL_0179;
					}
					obj10 = text;
					object obj16 = obj9 + 32;
					// not recovered: Method not found @1833880
					result = text;
				}
				return result;
			}
			goto IL_0179;
		}
		goto IL_0187;
		IL_0187:
		return (string)(object)new NullReferenceException();
		IL_0179:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0187;
	}

	[Token(Token = "0x6000744")]
	[Address(RVA = "0x1AEE1BC", Offset = "0x1AEA1BC", Length = "0xFC")]
	private static int[] _0024yYdhGb()
	{
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X0_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+10]
		int num = BitConverter.ToInt32((byte[])0, 0);
		// not recovered: Unknown call target operand: "SzArrayNew"
		int[] array = default;
		if (array != null)
		{
			if (array.Length < 1)
			{
				goto IL_00f4;
			}
			object obj5 = array.Length & 0xFFFFFFFFL;
			object obj6 = array + 32;
			int num2 = 4;
			object obj7 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5);
				object obj8 = !flag;
				if (obj8 != null)
				{
					break;
				}
				object obj9 = obj;
				// not recovered: Unmanaged memory load: [v195 @ X8_v11+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v196 @ X8_v12+10]
				int num3 = BitConverter.ToInt32((byte[])0, num2);
				obj5 = array.Length;
				object obj11 = num2 + num3;
				obj7++;
				num2 = obj11 + 4;
				if ((nint)obj7 < array.Length)
				{
					continue;
				}
				goto IL_00f4;
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		return (int[])(object)new NullReferenceException();
		IL_00f4:
		return array;
	}

	[Token(Token = "0x6000745")]
	[Address(RVA = "0x1AEE054", Offset = "0x1AEA054", Length = "0x168")]
	private static string _0024QXIfoi(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v4+18]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v4+18]
		char[] array = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v59 @ X9_v1+18]
			bool flag = (nint)0 < (nint)_1;
			object obj5 = !flag;
			// not recovered: Unmanaged memory load: [v59 @ X9_v1+18]
			object obj6 = -_1;
			bool flag2 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag2;
			if (obj8 == null)
			{
				// not recovered: Unmanaged memory load: [v58 @ X8_v4+18]
				object obj9 = (nint)0 + (nint)_1;
				// not recovered: Unmanaged memory load: [3CD5F70]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v58 @ X8_v4+10]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v92 @ X9_v4+20]
				int num2 = BitConverter.ToInt32((byte[])num, 0);
				// not recovered: Unknown call target operand: "SzArrayNew"
				if (array == null)
				{
					goto IL_0216;
				}
				if (array.Length < 1)
				{
					goto IL_01f5;
				}
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v226 @ X8_v10+98]
				object obj12 = 0;
				object obj13 = _1 * 2654435761L;
				// not recovered: Unmanaged memory load: [v92 @ X9_v4+20]
				int num3 = (int)((nint)0 + (nint)4);
				object obj14 = array + 32;
				// not recovered: Unmanaged memory load: [v232 @ X8_v11+8]
				object obj15 = 0 ^ obj13;
				object obj16 = 0;
				while (true)
				{
					object obj17 = obj;
					// not recovered: Unmanaged memory load: [v274 @ X8_v14+98]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v275 @ X8_v15+10]
					ushort num4 = BitConverter.ToUInt16((byte[])0, num3);
					bool flag3 = (nint)obj16 < array.Length;
					object obj19 = !flag3;
					if (obj19 != null)
					{
						break;
					}
					object obj20 = obj15 ^ obj15;
					num3 += 2;
					object obj21 = obj20 * 1664525;
					obj15 = 1013904223 + obj21;
					int num5 = num4 ^ obj15;
					obj16++;
					if ((nint)obj16 < array.Length)
					{
						continue;
					}
					goto IL_01f5;
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		goto IL_0216;
		IL_0216:
		return (string)(object)new NullReferenceException();
		IL_01f5:
		return ((string)null).CreateString(array);
	}

	[Token(Token = "0x6000746")]
	[Address(RVA = "0x1AEE2B8", Offset = "0x1AEA2B8", Length = "0x14")]
	public static uint _0024KhRlVv(int _1, int _2)
	{
		object obj = _2 * 2654435761L;
		return (uint)(obj ^ _1);
	}

	[Token(Token = "0x6000747")]
	[Address(RVA = "0x1AEE2CC", Offset = "0x1AEA2CC", Length = "0x1C")]
	public static uint _0024EpUuhw(uint _1)
	{
		int num = (int)(_1 ^ _1);
		object obj = num * 1664525;
		return (uint)(1013904223 + obj);
	}

	[Token(Token = "0x6000748")]
	[Address(RVA = "0x1AEE2E8", Offset = "0x1AEA2E8", Length = "0x174")]
	static _0024heeIMv()
	{
		// not recovered: Unmanaged memory load: [3CDA8D8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj4 = 0;
		obj4 = obj;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v49 @ X8_v6+98]
		object obj7 = 0;
		_ = 4209788795L;
		// not recovered: Unmanaged memory load: [v49 @ X8_v6+98]
		object obj8 = 0;
		string text = (string)obj8;
		if (text._stringLength < 4)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj9 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
		}
		else
		{
			byte[] array = Convert.FromBase64String(text);
		}
		object obj10 = obj2;
		// not recovered: Unmanaged memory load: [v150 @ X8_v11+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v150 @ X8_v11+98]
		object obj12 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		int[] array2 = _0024yYdhGb();
		object obj13 = obj2;
		// not recovered: Unmanaged memory load: [v157 @ X8_v13+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v157 @ X8_v13+98]
		object obj15 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		object obj16 = obj2;
		// not recovered: Unmanaged memory load: [v160 @ X8_v15+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v161 @ X8_v16+18]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj19 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj20 = obj2;
		// not recovered: Unmanaged memory load: [v167 @ X8_v18+98]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v167 @ X8_v18+98]
		object obj22 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
	}
}
