using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000078")]
public static class _0024qUcwsR
{
	[Token(Token = "0x40004AF")]
	public const byte _0024bfoQrI = 52;

	[Token(Token = "0x40004B0")]
	public const int _0024LNqZGD = 99999;

	[Token(Token = "0x40004B1")]
	private const byte _0024NsXMHZ = 1;

	[Token(Token = "0x40004B2")]
	private const byte _0024KiXkhb = 2;

	[Token(Token = "0x40004B3")]
	private static readonly HashSet<int> _0024axKvGT;

	[Token(Token = "0x40004B4")]
	private static readonly Dictionary<int, string> _0024mttdYr;

	[CompilerGenerated]
	[Token(Token = "0x40004B5")]
	private static int _0024DEUleE;

	[Token(Token = "0x1700007E")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600035B")]
		[Address(RVA = "0x1A960C4", Offset = "0x1A920C4", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD9520]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600035C")]
		[Address(RVA = "0x1A9611C", Offset = "0x1A9211C", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD9520]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x1A96178", Offset = "0x1A92178", Length = "0xBC")]
	public static void _0024WQHbqZ()
	{
		// not recovered: Unmanaged memory load: [3CD9520]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @29106C8
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X0_v10+98]
		object obj7 = 0;
		_ = 0;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x1A96234", Offset = "0x1A92234", Length = "0x1F4")]
	public static bool _0024UPgDUx(string _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v78 @ X0_v6+98]
		object obj3 = 0;
		bool result;
		if ((bool)(UnityEngine.Object)obj3)
		{
			Badge badge = _0024bBlagq._0024ZMneaX;
			object obj4 = _2 - 1;
			bool flag = (nint)obj4 < 99998;
			object obj5 = !flag;
			object obj6 = obj4 - 99998;
			bool flag2 = obj6 == null;
			object obj7 = !flag2;
			object obj8 = obj5 & obj7;
			result = false;
			if (obj8 == null)
			{
				bool flag3 = badge != Badge.Owner;
				result = false;
				if (!flag3)
				{
					Guid guid = Guid.NewGuid();
					Guid guid2 = default;
					int hashCode = guid2.GetHashCode();
					// not recovered: Unmanaged memory load: [3CD9520]
					object obj9 = 0;
					object obj10 = obj9;
					// not recovered: Unmanaged memory load: [v228 @ X8_v14+98]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v230 @ X8_v15+8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v230 @ X8_v15+8]
						((Dictionary<int, System.__Canon>)0)[hashCode] = (System.__Canon)(object)_1;
						_0024bBlagq._0024lUeiTJ(_1);
						byte[] array = _0024btutHQ(1, _2, hashCode);
						if (array != null && obj3 != null)
						{
							((PlayerNetwork)obj3)._0024QVlDOa(_1, array, array.Length, true);
							result = true;
							goto IL_01f7;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
			}
		}
		else
		{
			result = false;
		}
		goto IL_01f7;
		IL_01f7:
		return result;
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x1A964F4", Offset = "0x1A924F4", Length = "0x354")]
	public static void _0024sZqmEc(string _1, byte[] _2, int _3)
	{
		if (_3 < 10)
		{
			return;
		}
		int num = BitConverter.ToInt32(_2, 2);
		int num2 = BitConverter.ToInt32(_2, 6);
		if (_2 != null)
		{
			if (_2[1] != 1)
			{
				if (_2[1] != 2)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD9520]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v328 @ X0_v42+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v293 @ X8_v24+8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v293 @ X8_v24+8]
					if (!((Dictionary<int, System.__Canon>)0).TryGetValue(num2, out var value))
					{
						return;
					}
					bool flag = (string)(object)value != _1;
					bool flag2 = !flag;
					object obj4 = !flag2;
					if (obj4 != null)
					{
						return;
					}
					object obj5 = obj;
					// not recovered: Unmanaged memory load: [v349 @ X8_v27+98]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v291 @ X8_v28+8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v291 @ X8_v28+8]
						bool flag3 = ((Dictionary<int, System.__Canon>)0).Remove(num2);
						// not recovered: Unmanaged memory load: [3CD94E8]
						object obj7 = 0;
						object obj8 = obj7;
						// not recovered: Unmanaged memory load: [v369 @ X9_v5+98]
						object obj9 = 0;
						if (!(UnityEngine.Object)obj9)
						{
							return;
						}
						object obj10 = obj7;
						// not recovered: Unmanaged memory load: [v398 @ X8_v38+98]
						object obj11 = 0;
						if (obj11 != null)
						{
							((SessionRules)obj11)._0024LAGNLi(_1, num);
							return;
						}
					}
				}
			}
			else
			{
				Badge badge = _0024bBlagq._0024YSajSS(_1);
				if (badge != Badge.Owner || num < 1 || num > 99999)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [3CD9520]
				object obj12 = 0;
				object obj13 = obj12;
				// not recovered: Unmanaged memory load: [v347 @ X0_v16+98]
				object obj14 = 0;
				if (obj14 != null)
				{
					// not recovered: Unmanaged memory load: [3CD8360]
					object obj15 = 0;
					if (!((HashSet<int>)obj14).Add(num2) || !PlayerStats._0024lcKOpn(num))
					{
						return;
					}
					// not recovered: Method not found @1AA248C
					// not recovered: Method not found @1A18DE4
					PlayerStats.Record record = PlayerStats._0024TuhcKq;
					if (record != null)
					{
						byte[] array = _0024btutHQ(2, record.kills, num2);
						UnityEngine.Object obj16 = default;
						if (!obj16)
						{
							return;
						}
						if (array != null && (object)obj16 != null)
						{
							((PlayerNetwork)obj16)._0024QVlDOa(_1, array, array.Length, true);
							return;
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x1A96428", Offset = "0x1A92428", Length = "0xCC")]
	private static byte[] _0024btutHQ(byte _1, int _2, int _3)
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Array array = default;
		if (array == null)
		{
			goto IL_00ec;
		}
		// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Array)+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v46 @ X0_v3 (System.Array)+18]
			bool flag = (nint)0 == 1;
			_ = 52;
			if (!flag)
			{
				byte[] bytes = BitConverter.GetBytes(_2);
				if (bytes != null)
				{
					bytes.CopyTo(array, 2);
					byte[] bytes2 = BitConverter.GetBytes(_3);
					if (bytes2 != null)
					{
						bytes2.CopyTo(array, 6);
						return (byte[])array;
					}
				}
				goto IL_00ec;
			}
		}
		goto IL_00fa;
		IL_00ec:
		NullReferenceException ex = new NullReferenceException();
		goto IL_00fa;
		IL_00fa:
		return (byte[])(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x1A96848", Offset = "0x1A92848", Length = "0xF8")]
	static _0024qUcwsR()
	{
		// not recovered: Unmanaged memory load: [3CD9138]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9520]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9540]
		object obj3 = 0;
		HashSet<int> hashSet = new HashSet<int>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj5 = 0;
		obj5 = hashSet;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<int, System.__Canon> dictionary = new Dictionary<int, System.__Canon>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
