using System;
using System.Runtime.CompilerServices;

[Token(Token = "0x200002F")]
public static class FairPlay
{
	[Token(Token = "0x2000030")]
	private class Watch
	{
		[Token(Token = "0x4000296")]
		[FieldOffset(Offset = "0x10")]
		public int _0024mFbHOC;

		[Token(Token = "0x4000297")]
		[FieldOffset(Offset = "0x14")]
		public int _0024pUnGaN;

		[Token(Token = "0x600014F")]
		[Address(RVA = "0x1A3E0F4", Offset = "0x1A3A0F4", Length = "0x8")]
		public Watch()
		{
		}
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x600014B")]
	[Address(RVA = "0x1A3DE3C", Offset = "0x1A39E3C", Length = "0x34")]
	private static int CheckPhone(string _1)
	{
		if (_1 != null)
		{
			char c = _1[0];
			int _2 = _1._stringLength + c;
			int num = _0024SABtZc._0024gzpgAH(_2);
			return num | 1;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x600014C")]
	[Address(RVA = "0x1A3DE70", Offset = "0x1A39E70", Length = "0x44")]
	private static void Convict(string _1, Watch _2)
	{
		char c = _1[0];
		int _3 = _1._stringLength + c;
		int num = _0024SABtZc._0024gzpgAH(_3);
		_2._0024mFbHOC = num;
	}

	[MethodImpl((MethodImplOptions)8)]
	[Token(Token = "0x600014D")]
	[Address(RVA = "0x1A3DEB4", Offset = "0x1A39EB4", Length = "0x44")]
	private static void Strike(string _1, Watch _2, int _3)
	{
		char c = _1[0];
		int _4 = _3 + c;
		int num = _0024SABtZc._0024gzpgAH(_4);
		_2._0024pUnGaN = num;
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0x1A3DEF8", Offset = "0x1A39EF8", Length = "0x1FC")]
	public static bool _0024wgupDE(int _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD7C80]
		object obj = 0;
		int num = _1 & 1;
		bool flag = num == 0;
		object obj2 = !flag;
		string text;
		if (obj2 == null)
		{
			// not recovered: Unmanaged memory load: [3CD6E20]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v106 @ X0_v35+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v66 @ X8_v14+80]
			if (!string.IsNullOrEmpty((string)0))
			{
				object obj6 = obj3;
				// not recovered: Unmanaged memory load: [v96 @ X0_v40+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v100 @ X8_v18+80]
				text = (string)0;
				goto IL_0244;
			}
		}
		// not recovered: Unmanaged memory load: [3CD7C88]
		object obj8 = 0;
		int num2 = default;
		string text2 = num2.ToString((string)obj8);
		text = text2;
		goto IL_0244;
		IL_0244:
		object obj9 = new object();
		Convict(text, (Watch)obj9);
		Strike(text, (Watch)obj9, _2);
		int num3 = CheckPhone(text);
		if (text != null)
		{
			char c = text[0];
			int _3 = text._stringLength + c;
			int num4 = _0024SABtZc._0024gzpgAH(_3);
			int num5 = num4 | 1;
			bool flag2 = num3 != num5;
			bool result = false;
			if (!flag2)
			{
				if (obj9 == null)
				{
					goto IL_01e3;
				}
				char c2 = text[0];
				int _4 = text._stringLength + c2;
				int num6 = _0024SABtZc._0024gzpgAH(_4);
				// not recovered: Unmanaged memory load: [v104 @ X0_v4 (System.Object)+10]
				bool flag3 = (nint)0 != num6;
				result = false;
				if (!flag3)
				{
					char c3 = text[0];
					int _5 = _2 + c3;
					int num7 = _0024SABtZc._0024gzpgAH(_5);
					// not recovered: Unmanaged memory load: [v104 @ X0_v4 (System.Object)+14]
					object obj10 = -num7;
					bool flag4 = obj10 == null;
					result = flag4;
				}
			}
			return result;
		}
		goto IL_01e3;
		IL_01e3:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
