using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Deloadify;

[Token(Token = "0x200028E")]
public static class Scanner
{
	[PreserveSig]
	[Token(Token = "0x60013CD")]
	[Address(RVA = "0x1A81458", Offset = "0x1A7D458", Length = "0x78")]
	private static extern int dl_scan(string _1, string _2, int _3, byte[] _4, int _5);

	[PreserveSig]
	[Token(Token = "0x60013CE")]
	[Address(RVA = "0x1A814D0", Offset = "0x1A7D4D0", Length = "0x10")]
	private static extern int dl_peek(byte[] _1, int _2);

	[Token(Token = "0x60013CF")]
	[Address(RVA = "0x1A76914", Offset = "0x1A72914", Length = "0x288")]
	public unsafe static Report Scan(string _1, string _2, bool _3)
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8B28]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Report report = new Report();
		bool flag = report == null;
		string text = (string)4096;
		string value = _1;
		object obj3 = 66646016;
		byte[] array = default;
		object obj6 = default;
		object obj7 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			object obj4 = report + 24;
			obj4 = _1;
			// not recovered: Method not found @1833880
			bool flag2 = array == null;
			text = _1;
			value = _1;
			obj3 = 66646016;
			if (!flag2)
			{
				int num = array.Length;
				bool _4 = default;
				int num2 = dl_scan(_1, _2, _4 ? 1 : 0, array, array.Length);
				object obj5 = num2 - 1;
				bool scanned = obj5 == null;
				report.scanned = scanned;
				List<string> list = Read(array);
				bool flag3 = list == null;
				nint num3 = (nint)array;
				text = _2;
				value = _1;
				obj3 = 66646016;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8B30]
					obj3 = 0;
					// not recovered: Unmanaged memory load: [3CD8B38]
					value = (string)0;
					List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)list).GetEnumerator();
					List<System.__Canon>.Enumerator enumerator2 = default;
					while (enumerator2.MoveNext())
					{
						Add(report, null);
					}
					// not recovered: Method not found @277284C
					obj6 = 0;
					obj7 = 0;
					ex = (NullReferenceException)(&enumerator2);
					num3 = (nint)array;
					text = null;
					ex2 = (NullReferenceException)(&enumerator2);
					goto IL_01d8;
				}
			}
		}
		goto IL_030e;
		IL_030e:
		ex2 = new NullReferenceException();
		goto IL_031c;
		IL_01d8:
		bool flag4 = obj6 == null;
		object obj8 = !flag4;
		if (obj8 == null)
		{
			Encoding uTF = Encoding.UTF8;
			// not recovered: Method not found @2021024
			bool val = default;
			int num4 = Math.Max(val ? 1 : 0, 0);
			bool flag5 = uTF == null;
			bool _4 = false;
			text = null;
			if (!flag5)
			{
				nint num5 = (nint)uTF;
				// not recovered: Unmanaged memory load: [v158 @ X8_v12 (Il2CppClass<System.Text.Encoding>)+368]
				int num = 0;
				// not recovered: Indirect call: [v158 @ X8_v12 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
				string text2 = default;
				bool flag6 = text2 == null;
				nint num3 = num4;
				_4 = false;
				text = (string)(object)array;
				if (!flag6)
				{
					if (text2.Contains(value))
					{
						object obj9 = report + 120;
						obj9 = text2;
						// not recovered: Method not found @1833880
					}
					return report;
				}
			}
			goto IL_030e;
		}
		goto IL_031c;
		IL_031c:
		// not recovered: Method not found @186C100
		object obj10;
		OutOfMemoryException ex3;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj6 = 1;
			obj10 = obj7;
		}
		else
		{
			bool flag7 = (nint)text != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag7)
			{
				goto IL_0467;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj10 = obj11;
			// not recovered: Method not found @3AE3D80
			obj7 = obj11;
		}
		// not recovered: Method not found @277284C
		bool flag8 = obj10 == null;
		text = null;
		ex2 = ex;
		if (flag8)
		{
			goto IL_01d8;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		text = null;
		ex3 = ex5;
		goto IL_0467;
		IL_0467:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		Report result = default;
		return result;
	}

	[Token(Token = "0x60013D0")]
	[Address(RVA = "0x1A7683C", Offset = "0x1A7283C", Length = "0x64")]
	public static List<string> Peek()
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array = default;
		if (array != null)
		{
			object obj2 = array + 32;
			// not recovered: Method not found @1832994
			return Read(array);
		}
		return (List<string>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60013D1")]
	[Address(RVA = "0x1A814E0", Offset = "0x1A7D4E0", Length = "0x1F4")]
	private static List<string> Read(byte[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD8B30]
		object obj = 0;
		// not recovered: Method not found @2021024
		Encoding uTF = Encoding.UTF8;
		int val = default;
		int num = Math.Max(val, 0);
		if (uTF != null)
		{
			nint num2 = (nint)uTF;
			// not recovered: Indirect call: [v84 @ X8_v5 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
			string text = default;
			if (text != null)
			{
				// not recovered: Unmanaged memory load: [3CD9050]
				object obj2 = 0;
				string[] array = text.Split('\n');
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v152 @ X8_v7+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD9038]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD4DC0]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v154 @ X8_v8+8]
				Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v154 @ X8_v8+8]
				bool flag = (nint)0 == 0;
				object obj7 = !flag;
				if (obj7 == null)
				{
					// not recovered: Unmanaged memory load: [3CD9040]
					object obj8 = 0;
					object obj9 = default;
					Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj4, (IntPtr)obj9);
					// not recovered: Unmanaged memory load: [3CD9048]
					obj9 = 0;
					object obj10 = obj2;
					// not recovered: Unmanaged memory load: [v191 @ X8_v13+98]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [v191 @ X8_v13+98]
					object obj12 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					predicate = predicate2;
				}
				// not recovered: Method not found @201FB48
				IEnumerable<System.__Canon> collection = default;
				return (List<string>)(object)new List<System.__Canon>(collection);
			}
		}
		return (List<string>)(object)new NullReferenceException();
	}

	[Token(Token = "0x60013D2")]
	[Address(RVA = "0x1A816D4", Offset = "0x1A7D6D4", Length = "0xE8")]
	private static void Put(List<string> _1, string _2)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4DB0]
			object obj = 0;
			if (((List<System.__Canon>)(object)_1).Contains((System.__Canon)(object)_2))
			{
				return;
			}
			string[] items = _1._items;
			int version = _1._version + 1;
			_1._version = version;
			if (_1._items != null)
			{
				bool flag = _1._size < items.Length;
				object obj2 = !flag;
				if (obj2 == null)
				{
					int size = _1._size + 1;
					_1._size = size;
					bool flag2 = _1._size < items.Length;
					object obj3 = !flag2;
					if (obj3 == null)
					{
						object obj4 = _1._items + _1._size;
						object obj5 = obj4 + 32;
						obj5 = _2;
						// not recovered: Method not found @1833880
						return;
					}
					goto IL_0166;
				}
				((List<System.__Canon>)(object)_1).AddWithResize((System.__Canon)(object)_2);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0166;
		IL_0166:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60013D3")]
	[Address(RVA = "0x1A77638", Offset = "0x1A73638", Length = "0x2F0")]
	internal static void Add(Report _1, string _2)
	{
		int num = _2.IndexOf('|');
		int startIndex = num + 1;
		string _3 = _2.Substring(startIndex);
		string text = _2.Substring(0, num);
		if (text == null)
		{
			return;
		}
		List<string> _4;
		if (text._stringLength <= 5)
		{
			if (text._stringLength != 4)
			{
				if (text._stringLength != 5)
				{
					return;
				}
				char c = text[0];
				switch (c & 0xFFFF)
				{
				case 104:
					break;
				case 100:
				{
					// not recovered: Unmanaged memory load: [3CD8B98]
					object obj = 0;
					if (text == (string)obj)
					{
						// not recovered: Unmanaged memory load: [3CD4DA8]
						object obj2 = 0;
						// not recovered: Method not found @15D4C9C
					}
					return;
				}
				default:
					return;
				}
				// not recovered: Unmanaged memory load: [3CD8B70]
				object obj3 = 0;
				if (!(text == (string)obj3))
				{
					return;
				}
				_4 = _1.hooks;
			}
			else
			{
				char c2 = text[1];
				int num2 = c2 & 0xFFFF;
				bool flag = num2 < 111;
				object obj4 = !flag;
				object obj5 = num2 - 111;
				bool flag2 = obj5 == null;
				object obj6 = !flag2;
				object obj7 = obj4 & obj6;
				if (obj7 == null)
				{
					switch (num2)
					{
					case 111:
					{
						// not recovered: Unmanaged memory load: [3CD8B58]
						object obj9 = 0;
						if (text == (string)obj9)
						{
							_4 = _1.root;
							break;
						}
						return;
					}
					case 105:
					{
						// not recovered: Unmanaged memory load: [3CD8B88]
						object obj8 = 0;
						if (text == (string)obj8)
						{
							_4 = _1.libs;
							break;
						}
						return;
					}
					default:
						return;
					}
				}
				else
				{
					switch (num2)
					{
					case 120:
					{
						// not recovered: Unmanaged memory load: [3CD8B78]
						object obj11 = 0;
						if (text == (string)obj11)
						{
							_4 = _1.exec;
							break;
						}
						return;
					}
					case 117:
					{
						// not recovered: Unmanaged memory load: [3CD8B60]
						object obj10 = 0;
						if (text == (string)obj10)
						{
							_4 = _1.rules;
							break;
						}
						return;
					}
					default:
						return;
					}
				}
			}
		}
		else
		{
			if (text._stringLength == 6)
			{
				// not recovered: Unmanaged memory load: [3CD8BA0]
				object obj12 = 0;
				if (text == (string)obj12)
				{
					_1.traced = true;
				}
				return;
			}
			if (text._stringLength != 7)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD8B68]
			object obj13 = 0;
			if (!(text == (string)obj13))
			{
				return;
			}
			_4 = _1.patched;
		}
		Put(_4, _3);
	}
}
