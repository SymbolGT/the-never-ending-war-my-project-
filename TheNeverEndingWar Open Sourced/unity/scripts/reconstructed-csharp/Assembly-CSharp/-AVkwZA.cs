using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

[Token(Token = "0x2000076")]
public static class _0024AVkwZA
{
	[Token(Token = "0x400049D")]
	public const int _0024BPmLtH = 1;

	[Token(Token = "0x400049E")]
	public const int _0024lGrpsN = 2;

	[Token(Token = "0x400049F")]
	public const int _0024xGqtiy = 4;

	[Token(Token = "0x40004A0")]
	public const int _0024UmpXvX = 8;

	[Token(Token = "0x40004A1")]
	public const int _0024XxzOTm = 16;

	[Token(Token = "0x40004A2")]
	private static readonly string[] _0024lKEgox;

	[Token(Token = "0x40004A3")]
	private static readonly string[] _0024laihAs;

	[Token(Token = "0x40004A4")]
	private static readonly string[] _0024biJDnC;

	[Token(Token = "0x40004A5")]
	private static readonly string[] _0024JMWqWX;

	[Token(Token = "0x40004A6")]
	private static readonly string[] _0024QavJtI;

	[Token(Token = "0x40004A7")]
	private static readonly string _0024NIVXTg;

	[Token(Token = "0x40004A8")]
	public static readonly string[] _0024zJeTTl;

	[Token(Token = "0x40004A9")]
	private const float _0024yPuRVR = 60f;

	[Token(Token = "0x40004AA")]
	private static Task<int> _0024AzILIY;

	[Token(Token = "0x40004AB")]
	private static bool _0024EmwJNH;

	[Token(Token = "0x40004AC")]
	private static float _0024iHBBJs;

	[CompilerGenerated]
	[Token(Token = "0x40004AD")]
	private static int _0024VshKXk;

	[Token(Token = "0x1700007C")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x1A941BC", Offset = "0x1A901BC", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD92D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+48]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x1A94214", Offset = "0x1A90214", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD92D0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700007D")]
	public static string _0024TuhcKq
	{
		[Token(Token = "0x600034D")]
		[Address(RVA = "0x1A8CC6C", Offset = "0x1A88C6C", Length = "0x198")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD92D0]
			object obj2 = 0;
			string text = (string)obj;
			object obj3 = obj2;
			object obj4 = 0;
			object obj5 = 0;
			object obj6 = 0;
			object obj7 = 0;
			string text3 = default;
			string text2 = text3;
			object obj8 = 0;
			object obj9 = obj2;
			string text4 = (string)obj;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v116 @ X8_v9+98]
				object obj10 = 0;
				object obj11 = obj10;
				if (obj10 != null)
				{
					object obj12 = obj7;
					// not recovered: Unmanaged memory load: [v146 @ X9_v3+18]
					if ((nint)obj12 >= 0)
					{
						return text4;
					}
					// not recovered: Unmanaged memory load: [v116 @ X8_v9+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v189 @ X9_v11+48]
					object obj14 = (nint)0 >> (int)obj7;
					object obj15 = obj14 & 1;
					if (obj15 == null)
					{
						goto IL_022f;
					}
					if (text4 != null)
					{
						if (text4._stringLength > 0)
						{
							bool flag = obj8 == null;
							object obj16 = !flag;
							if (obj16 == null)
							{
								obj8 = 1;
							}
							string text5 = _0024heeIMv._0024GSIWlx(136);
							object obj17 = obj2;
							// not recovered: Unmanaged memory load: [v310 @ X8_v16+98]
							obj13 = 0;
							text2 = text5;
						}
						else
						{
							text2 = (string)obj;
						}
						object obj18 = obj13;
						if (obj13 != null)
						{
							object obj19 = obj7;
							// not recovered: Unmanaged memory load: [v198 @ X8_v12+18]
							bool flag2 = (nint)obj19 < 0;
							object obj20 = !flag2;
							if (obj20 != null)
							{
								break;
							}
							object obj21 = obj13 + obj7;
							string text6 = text4;
							string text7 = text2;
							// not recovered: Unmanaged memory load: [v313 @ X8_v13+20]
							string text8 = text6 + text7 + (string)0;
							obj9 = obj2;
							text4 = text8;
							goto IL_022f;
						}
					}
				}
				NullReferenceException ex = new NullReferenceException();
				break;
				IL_022f:
				obj7++;
				bool flag3 = obj6 == null;
				object obj22 = !flag3;
				if (obj22 == null)
				{
					obj4 = obj7;
					obj5 = obj8;
					obj3 = obj9;
					text = text4;
					obj6 = 1;
					obj7 = obj4;
					text2 = text2;
					obj8 = obj5;
					obj9 = obj3;
					text4 = text;
				}
			}
			return (string)(object)new IndexOutOfRangeException();
		}
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x1A89A14", Offset = "0x1A85A14", Length = "0xB4")]
	public static void _0024YcqAwe()
	{
		// not recovered: Unmanaged memory load: [3CD92D0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v8+98]
		object obj6 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v8+98]
		object obj7 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v64 @ X0_v8+98]
		object obj8 = 0;
		_ = 0;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x1A8A4D4", Offset = "0x1A864D4", Length = "0x244")]
	public static bool _0024PFnPyi(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD9310]
		object obj = 0;
		object obj2 = new object();
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.Android)
		{
			// not recovered: Unmanaged memory load: [3CD92D0]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v123 @ X0_v11+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v93 @ X9_v2+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v93 @ X9_v2+38]
				if (((Task)0).IsCompleted)
				{
					object obj6 = obj3;
					// not recovered: Unmanaged memory load: [v207 @ X8_v23+98]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v208 @ X8_v24+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v208 @ X8_v24+38]
						TaskStatus status = ((Task)0).Status;
						int _2;
						if (status == TaskStatus.RanToCompletion)
						{
							object obj8 = obj3;
							// not recovered: Unmanaged memory load: [v234 @ X8_v31+98]
							object obj9 = 0;
							// not recovered: Unmanaged memory load: [v221 @ X8_v32+38]
							if ((nint)0 == 0)
							{
								goto IL_02b0;
							}
							// not recovered: Unmanaged memory load: [v221 @ X8_v32+38]
							int result = ((Task<int>)0).Result;
							_2 = result;
						}
						else
						{
							_2 = 0;
						}
						object obj10 = obj3;
						// not recovered: Unmanaged memory load: [v248 @ X8_v26+98]
						object obj11 = 0;
						_ = 0;
						// not recovered: Unmanaged memory load: [v248 @ X8_v26+98]
						object obj12 = (nint)0 + (nint)56;
						// not recovered: Method not found @1833880
						object obj13 = obj3;
						// not recovered: Unmanaged memory load: [v262 @ X8_v29+98]
						object obj14 = 0;
						float num = _1 + 1.1146363E+09f;
						return _0024nUjIOe(_2);
					}
					goto IL_02b0;
				}
			}
			else
			{
				// not recovered: Unmanaged memory load: [v93 @ X9_v2+44]
				if (!(0f > _1))
				{
					if (obj2 == null)
					{
						goto IL_02b0;
					}
					// not recovered: Unmanaged memory load: [v93 @ X9_v2+40]
					object obj15 = (nint)0 ^ (nint)1;
					// not recovered: Unmanaged memory load: [v123 @ X0_v11+98]
					object obj16 = 0;
					_ = 1;
					// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Object)+10]
					if ((nint)0 != 0)
					{
						int _3 = _0024WQeBcw();
						bool flag = _0024nUjIOe(_3);
					}
					// not recovered: Unmanaged memory load: [3CD8270]
					object obj17 = 0;
					object obj18 = default;
					Func<int> function = new Func<int>(obj2, (IntPtr)obj18);
					// not recovered: Unmanaged memory load: [3CD9318]
					obj18 = 0;
					Task<int> task = Task.Run(function);
					object obj19 = obj3;
					// not recovered: Unmanaged memory load: [v263 @ X8_v21+98]
					object obj20 = 0;
					// not recovered: Unmanaged memory load: [v263 @ X8_v21+98]
					object obj21 = (nint)0 + (nint)56;
					// not recovered: Method not found @1833880
				}
			}
		}
		return false;
		IL_02b0:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x1A94278", Offset = "0x1A90278", Length = "0x118")]
	private static bool _0024nUjIOe(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD92D0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v102 @ X0_v9+DC]
		object obj4;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v102 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v16+48]
			obj4 = 0;
		}
		else
		{
			obj2 = obj;
			// not recovered: Unmanaged memory load: [v102 @ X0_v9+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v74 @ X8_v14+48]
			obj4 = 0;
		}
		// not recovered: Unmanaged memory load: [v102 @ X0_v9+98]
		object obj6 = 0;
		object obj7 = ~obj4;
		int num = _1 & obj7;
		bool flag = num == 0;
		// not recovered: Unmanaged memory load: [v102 @ X0_v9+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v9+48]
		int num2 = (int)((nint)0 | (nint)_1);
		return !flag;
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0x1A94BF0", Offset = "0x1A90BF0", Length = "0x254")]
	private static int _0024FIccXD(bool _1)
	{
		// not recovered: Unmanaged memory load: [3CD92D0]
		object obj = 0;
		int num3;
		if (_1)
		{
			// not recovered: Unmanaged memory load: [3CD71F0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD9510]
			object obj3 = 0;
			Func<System.__Canon, bool> _2 = new Func<System.__Canon, bool>(null, (IntPtr)obj3);
			int num = _0024FLKLdI((Func<string, bool>)_2);
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v100 @ X8_v15+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v102 @ X8_v16+28]
			IEnumerable<string> _3 = File.ReadLines((string)0);
			int num2 = _0024FOjMfN(_3);
			num3 = num2 | num;
		}
		else
		{
			num3 = 0;
		}
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v86 @ X0_v4+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v88 @ X8_v5+28]
		IEnumerable<string> _4 = File.ReadLines((string)0);
		bool flag = !_1;
		object obj9 = !flag;
		if (obj9 == null)
		{
		}
		if (_0024UjZiQz(_4))
		{
			Thread.Sleep(2000);
			object obj10 = obj6;
			// not recovered: Unmanaged memory load: [v155 @ X8_v8+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v156 @ X8_v9+28]
			IEnumerable<string> _5 = File.ReadLines((string)0);
			bool flag2 = _0024UjZiQz(_5);
			int num4 = num3 | 0x10;
			bool flag3 = !flag2;
			object obj12 = !flag3;
			object obj13 = ~obj12;
			if (obj13 == null)
			{
				num3 = num4;
			}
		}
		return num3;
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x1A94E44", Offset = "0x1A90E44", Length = "0xB4")]
	public static int _0024FLKLdI(Func<string, bool> _1)
	{
		// not recovered: Unmanaged memory load: [3CD92D0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v4+8]
		bool flag = _0024AOQyTb((string[])0, _1);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v6+10]
		bool flag2 = _0024AOQyTb((string[])0, _1);
		object obj6 = obj;
		bool flag3 = !flag2;
		object obj7 = !flag3;
		object obj8 = ~obj7;
		object obj9 = ((obj8 != null) ? ((object)0) : ((object)2));
		// not recovered: Unmanaged memory load: [v56 @ X8_v8+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v9+18]
		bool flag4 = _0024AOQyTb((string[])0, _1);
		// not recovered: Not implemented instruction: "Instruction BFXIL not yet implemented."
		bool flag5 = !flag4;
		object obj11 = !flag5;
		object obj12 = ~obj11;
		object obj13 = ((obj12 != null) ? ((object)0) : ((object)4));
		return obj9 | obj13;
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x1A957B4", Offset = "0x1A917B4", Length = "0x8C")]
	private static bool _0024AOQyTb(string[] _1, Func<string, bool> _2)
	{
		if (_1 == null)
		{
			goto IL_0220;
		}
		bool flag = _1.Length < 0;
		bool flag2 = _1.Length == 0;
		object obj = _1.Length ^ _1.Length;
		object obj2 = _1.Length & obj;
		bool flag3 = (nint)obj2 < 0;
		bool flag4 = flag == flag3;
		object obj3 = !flag2;
		object obj4 = flag4 & obj3;
		bool flag5 = _1.Length < 1;
		object obj5 = obj4;
		if (flag5)
		{
			goto IL_020d;
		}
		object obj6 = _1.Length & 0xFFFFFFFFL;
		object obj7 = _1 + 32;
		object obj8 = 0;
		object obj9 = obj4;
		object obj12 = default;
		while (true)
		{
			bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
			object obj10 = !flag6;
			if (obj10 != null)
			{
				break;
			}
			if (_2 != null)
			{
				// not recovered: Indirect call: [_2 @ X1 (System.Func`2<System.String, System.Boolean>)+18] (should have been resolved before IL gen)
				object obj11 = obj12 & 1;
				bool flag7 = obj11 == null;
				object obj13 = !flag7;
				obj5 = obj9;
				if (obj13 == null)
				{
					obj6 = _1.Length;
					obj8++;
					object obj14 = obj8 - _1.Length;
					bool flag8 = (nint)obj14 < 0;
					object obj15 = obj8 ^ _1.Length;
					object obj16 = obj8 ^ obj14;
					object obj17 = obj15 & obj16;
					bool flag9 = (nint)obj17 < 0;
					bool flag10 = flag8 == flag9;
					object obj18 = !flag10;
					bool flag11 = (nint)obj8 < _1.Length;
					obj5 = obj18;
					obj9 = obj18;
					if (flag11)
					{
						continue;
					}
				}
				goto IL_020d;
			}
			goto IL_0220;
		}
		goto IL_022e;
		IL_020d:
		return (byte)(obj5 & 1) != 0;
		IL_0220:
		NullReferenceException ex = new NullReferenceException();
		goto IL_022e;
		IL_022e:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x1A94EF8", Offset = "0x1A90EF8", Length = "0x460")]
	public unsafe static int _0024FOjMfN(IEnumerable<string> _1)
	{
		// not recovered: Unmanaged memory load: [3F8FB98]
		object obj = 0;
		bool flag = _1 == null;
		string text = null;
		if (flag)
		{
			goto IL_0d36;
		}
		nint num = (nint)_1;
		// not recovered: Unmanaged memory load: [3CD82A0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v15 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		int num2 = 0;
		// not recovered: Unmanaged memory load: [v55 @ X8_v15 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_0156;
		}
		// not recovered: Unmanaged memory load: [v55 @ X8_v15 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
		object obj3 = (nint)0 + (nint)8;
		bool flag3 = default;
		bool flag2 = flag3;
		object obj4 = default;
		object obj5 = default;
		int num3 = default;
		int num4 = default;
		int num5 = default;
		bool flag7 = default;
		bool flag6 = default;
		bool flag5 = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v241 @ X10_v41-8]
			bool flag4 = 0 < (nint)obj2;
			obj4 = !flag4;
			// not recovered: Unmanaged memory load: [v241 @ X10_v41-8]
			obj5 = 0 - obj2;
			flag5 = (nint)obj5 < 0;
			// not recovered: Unmanaged memory load: [v241 @ X10_v41-8]
			flag6 = 0 == (nint)obj2;
			// not recovered: Unmanaged memory load: [v241 @ X10_v41-8]
			num3 = 0 ^ obj2;
			// not recovered: Unmanaged memory load: [v241 @ X10_v41-8]
			num4 = 0 ^ obj5;
			num5 = num3 & num4;
			flag7 = num5 < 0;
			if (flag6)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v55 @ X8_v15 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
			num2 = (int)(-1);
			bool flag8 = num2 < 1;
			obj4 = !flag8;
			obj5 = num2 - 1;
			flag5 = (nint)obj5 < 0;
			flag6 = obj5 == null;
			num3 = num2 ^ 1;
			num4 = num2 ^ obj5;
			num5 = num3 & num4;
			flag7 = num5 < 0;
			obj2 = obj3 + 16;
			flag3 = num2 != 1;
			flag2 = flag3;
			obj3 = obj2;
			if (flag3)
			{
				continue;
			}
			goto IL_0156;
		}
		num2 = (int)obj3;
		object obj6 = num + obj3;
		object obj7 = obj6 + 304;
		flag3 = flag2;
		obj2 = obj3;
		goto IL_0f51;
		IL_0ce2:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0cf0;
		IL_0cd4:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0ce2;
		IL_0d28:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0d36;
		IL_0caa:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0cb8;
		IL_0d36:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0caa;
		IL_0156:
		// not recovered: Method not found @186D9C8
		string text2 = null;
		goto IL_0f51;
		IL_0f51:
		// not recovered: Unmanaged memory load: [v319 @ X0_v25+8]
		nint num6 = 0;
		// not recovered: Indirect call: [v319 @ X0_v25] (should have been resolved before IL gen)
		string text3 = default;
		flag = text3 == null;
		object obj8 = (object)(&text);
		text = text3;
		obj = (object)(&text);
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [3CD82A8]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [3CD92D0]
			object obj11 = 0;
			object obj13 = default;
			object obj12 = obj13;
			string text5 = default;
			string text4 = text5;
			object obj15 = default;
			object obj14 = obj15;
			object obj16 = 0;
			object obj17 = 0;
			string text6 = text2;
			bool flag9 = flag3;
			bool flag10 = flag7;
			int num7 = num5;
			int num8 = num4;
			int num9 = num3;
			bool flag11 = flag6;
			bool flag12 = flag5;
			object obj18 = obj5;
			object obj19 = obj4;
			object obj20 = obj2;
			int num10 = 0;
			string text7 = text3;
			object obj23 = default;
			object obj25 = default;
			string text8 = default;
			int result = default;
			while (true)
			{
				nint num11 = (nint)text7;
				// not recovered: Unmanaged memory load: [v440 @ X8_v20 (Il2CppClass<System.String>)+126]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v440 @ X8_v20 (Il2CppClass<System.String>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0360;
				}
				// not recovered: Unmanaged memory load: [v440 @ X8_v20 (Il2CppClass<System.String>)+90]
				object obj21 = (nint)0 + (nint)8;
				bool flag13 = flag9;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v568 @ X10_v36-8]
					bool flag14 = 0 < (nint)obj9;
					obj19 = !flag14;
					// not recovered: Unmanaged memory load: [v568 @ X10_v36-8]
					obj18 = 0 - obj9;
					flag12 = (nint)obj18 < 0;
					// not recovered: Unmanaged memory load: [v568 @ X10_v36-8]
					flag11 = 0 == (nint)obj9;
					// not recovered: Unmanaged memory load: [v568 @ X10_v36-8]
					num9 = 0 ^ obj9;
					// not recovered: Unmanaged memory load: [v568 @ X10_v36-8]
					num8 = 0 ^ obj18;
					num7 = num9 & num8;
					flag10 = num7 < 0;
					if (flag11)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v440 @ X8_v20 (Il2CppClass<System.String>)+126]
					num2 = (int)(-1);
					bool flag15 = num2 < 1;
					obj19 = !flag15;
					obj18 = num2 - 1;
					flag12 = (nint)obj18 < 0;
					flag11 = obj18 == null;
					num9 = num2 ^ 1;
					num8 = num2 ^ obj18;
					num7 = num9 & num8;
					flag10 = num7 < 0;
					obj20 = obj21 + 16;
					flag9 = num2 != 1;
					flag13 = flag9;
					obj21 = obj20;
					if (flag9)
					{
						continue;
					}
					goto IL_0360;
				}
				num2 = (int)obj21;
				object obj22 = num11 + obj21;
				obj23 = obj22 + 304;
				flag9 = flag13;
				obj20 = obj21;
				goto IL_1053;
				IL_0e1a:
				// not recovered: Method not found @186D9C8
				text6 = null;
				goto IL_13a1;
				IL_13a1:
				// not recovered: Unmanaged memory load: [v943 @ X0_v44+8]
				num6 = 0;
				// not recovered: Indirect call: [v943 @ X0_v44] (should have been resolved before IL gen)
				goto IL_0e5d;
				IL_057c:
				// not recovered: Method not found @186D9C8
				text6 = null;
				goto IL_114f;
				IL_0360:
				// not recovered: Method not found @186D9C8
				text6 = null;
				goto IL_1053;
				IL_1053:
				obj = obj23;
				// not recovered: Unmanaged memory load: [v633 @ X0_v29+8]
				num6 = 0;
				// not recovered: Indirect call: [v633 @ X0_v29] (should have been resolved before IL gen)
				object obj24 = obj25 & 1;
				object obj26;
				if (obj24 != null)
				{
					flag = text3 == null;
					obj8 = (object)(&text);
					text = text3;
					obj13 = obj12;
					text5 = text4;
					obj15 = obj14;
					obj26 = obj16;
					text2 = text6;
					flag3 = flag9;
					flag7 = flag10;
					num5 = num7;
					num4 = num8;
					num3 = num9;
					flag6 = flag11;
					flag5 = flag12;
					obj5 = obj18;
					obj4 = obj19;
					if (flag)
					{
						break;
					}
					nint num12 = (nint)text3;
					// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.String>)+126]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.String>)+126]
					if ((nint)0 == 0)
					{
						goto IL_057c;
					}
					// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.String>)+90]
					object obj27 = (nint)0 + (nint)8;
					bool flag16 = flag9;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v881 @ X10_v31-8]
						bool flag17 = 0 < (nint)obj10;
						obj19 = !flag17;
						// not recovered: Unmanaged memory load: [v881 @ X10_v31-8]
						obj18 = 0 - obj10;
						flag12 = (nint)obj18 < 0;
						// not recovered: Unmanaged memory load: [v881 @ X10_v31-8]
						flag11 = 0 == (nint)obj10;
						// not recovered: Unmanaged memory load: [v881 @ X10_v31-8]
						num9 = 0 ^ obj10;
						// not recovered: Unmanaged memory load: [v881 @ X10_v31-8]
						num8 = 0 ^ obj18;
						num7 = num9 & num8;
						flag10 = num7 < 0;
						if (flag11)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v727 @ X8_v32 (Il2CppClass<System.String>)+126]
						num2 = (int)(-1);
						bool flag18 = num2 < 1;
						obj19 = !flag18;
						obj18 = num2 - 1;
						flag12 = (nint)obj18 < 0;
						flag11 = obj18 == null;
						num9 = num2 ^ 1;
						num8 = num2 ^ obj18;
						num7 = num9 & num8;
						flag10 = num7 < 0;
						obj20 = obj27 + 16;
						flag9 = num2 != 1;
						flag16 = flag9;
						obj27 = obj20;
						if (flag9)
						{
							continue;
						}
						goto IL_057c;
					}
					num2 = (int)obj27;
					object obj28 = num12 + obj27;
					object obj29 = obj28 + 304;
					flag9 = flag16;
					obj20 = obj27;
					goto IL_114f;
				}
				object obj30 = (object)(&text);
				object obj31 = obj30;
				if (obj30 != null)
				{
					object obj32 = obj31;
					// not recovered: Unmanaged memory load: [3CD4D08]
					object obj33 = 0;
					// not recovered: Unmanaged memory load: [v732 @ X8_v28+126]
					object obj34 = 0;
					// not recovered: Unmanaged memory load: [v732 @ X8_v28+126]
					if ((nint)0 == 0)
					{
						goto IL_0e1a;
					}
					// not recovered: Unmanaged memory load: [v732 @ X8_v28+90]
					object obj35 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v902 @ X10_v25-8]
						if (0 == (nint)obj33)
						{
							break;
						}
						obj34--;
						obj35 += 16;
						if ((nint)obj34 != 1)
						{
							continue;
						}
						goto IL_0e1a;
					}
					object obj36 = obj32 + obj35;
					object obj37 = obj36 + 304;
					goto IL_13a1;
				}
				goto IL_0e5d;
				IL_114f:
				// not recovered: Unmanaged memory load: [v931 @ X0_v50+8]
				num6 = 0;
				// not recovered: Indirect call: [v931 @ X0_v50] (should have been resolved before IL gen)
				object obj38 = obj11;
				bool flag19 = obj17 == null;
				object obj39 = !flag19;
				if (obj39 == null)
				{
					obj17 = 1;
				}
				// not recovered: Unmanaged memory load: [v965 @ X0_v72+98]
				object obj40 = 0;
				// not recovered: Unmanaged memory load: [v968 @ X8_v36+20]
				obj = 0;
				// not recovered: Unmanaged memory load: [v968 @ X8_v36+20]
				flag = (nint)0 == 0;
				obj8 = (object)(&text);
				text = text3;
				obj13 = obj12;
				text5 = text4;
				obj15 = obj14;
				obj26 = obj16;
				text2 = text6;
				flag3 = flag9;
				flag7 = flag10;
				num5 = num7;
				num4 = num8;
				num3 = num9;
				flag6 = flag11;
				flag5 = flag12;
				obj5 = obj18;
				obj4 = obj19;
				if (flag)
				{
					goto IL_0cfe;
				}
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
				flag = (nint)0 == 0;
				obj8 = (object)(&text);
				text = text3;
				obj13 = obj12;
				text5 = text4;
				obj15 = obj14;
				obj26 = obj16;
				text2 = text6;
				flag3 = flag9;
				flag7 = flag10;
				num5 = num7;
				num4 = num8;
				num3 = num9;
				flag6 = flag11;
				flag5 = flag12;
				obj5 = obj18;
				obj4 = obj19;
				if (flag)
				{
					goto IL_0cb8;
				}
				flag = text8 == null;
				obj8 = (object)(&text);
				text = text3;
				obj13 = obj12;
				text5 = text4;
				obj15 = obj14;
				obj26 = obj16;
				text2 = text6;
				flag3 = flag9;
				flag7 = flag10;
				num5 = num7;
				num4 = num8;
				num3 = num9;
				flag6 = flag11;
				flag5 = flag12;
				obj5 = obj18;
				obj4 = obj19;
				if (flag)
				{
					goto IL_0cc6;
				}
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+20]
				bool flag20 = text8.Contains((string)0);
				object obj41 = obj11;
				num2 = num10 | 2;
				flag5 = (flag20 ? 1 : 0) < (false ? 1 : 0);
				flag6 = !flag20;
				flag3 = !flag6;
				obj15 = !flag3;
				if (obj15 == null)
				{
					num10 = num2;
				}
				// not recovered: Unmanaged memory load: [v976 @ X8_v38+98]
				object obj42 = 0;
				// not recovered: Unmanaged memory load: [v980 @ X8_v39+20]
				obj = 0;
				// not recovered: Unmanaged memory load: [v980 @ X8_v39+20]
				flag = (nint)0 == 0;
				obj8 = (object)(&text);
				text = text3;
				obj13 = obj12;
				text5 = text4;
				obj26 = obj16;
				text2 = null;
				flag7 = false;
				num5 = num7;
				num4 = num8;
				num3 = num9;
				obj5 = obj18;
				obj4 = 0;
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+20]
				num6 = 0;
				if (flag)
				{
					goto IL_0cd4;
				}
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
				num2 = 0;
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
				flag = false;
				flag5 = (flag ? 1 : 0) < (false ? 1 : 0);
				flag6 = !flag;
				obj8 = (object)(&text);
				text = text3;
				obj13 = obj12;
				text5 = text4;
				obj26 = obj16;
				text2 = null;
				flag7 = false;
				num5 = num7;
				num4 = num8;
				num3 = num9;
				obj5 = obj18;
				obj4 = 0;
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+20]
				num6 = 0;
				if (flag6)
				{
					goto IL_0ce2;
				}
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+28]
				string text9 = (string)0;
				// not recovered: Unmanaged memory load: [v1011 @ X8_v42+28]
				bool flag21 = text8.Contains((string)0);
				bool flag22 = !flag21;
				object obj43 = !flag22;
				string text10 = null;
				bool flag23 = false;
				object obj44 = 0;
				int num13;
				object obj49;
				if (obj43 == null)
				{
					bool flag24 = obj16 == null;
					object obj45 = !flag24;
					if (obj45 == null)
					{
						obj16 = 1;
					}
					string text11 = _0024heeIMv._0024GSIWlx(136);
					string text12 = _0024heeIMv._0024GSIWlx(136);
					string text13 = text11 + text8 + text12;
					object obj46 = obj11;
					// not recovered: Unmanaged memory load: [v1032 @ X8_v44+98]
					object obj47 = 0;
					// not recovered: Unmanaged memory load: [v1033 @ X8_v45+20]
					obj = 0;
					// not recovered: Unmanaged memory load: [v1033 @ X8_v45+20]
					flag = (nint)0 == 0;
					obj8 = (object)(&text);
					text = text3;
					obj13 = 0;
					text5 = text11;
					obj26 = obj16;
					text2 = text12;
					flag7 = false;
					num5 = num7;
					num4 = num8;
					num3 = num9;
					obj5 = obj18;
					obj4 = 0;
					num6 = (nint)text8;
					if (flag)
					{
						goto IL_0d28;
					}
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
					bool flag25 = (nint)0 < (nint)2;
					obj4 = !flag25;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
					obj5 = -2;
					flag5 = (nint)obj5 < 0;
					flag6 = obj5 == null;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
					num3 = (int)((nint)0 ^ (nint)2);
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
					num4 = 0 ^ obj5;
					num5 = num3 & num4;
					flag7 = num5 < 0;
					object obj48 = ~obj4;
					flag3 = (byte)((obj48 | flag6) ? 1 : 0) != 0;
					obj8 = (object)(&text);
					text = text3;
					obj13 = 0;
					text5 = text11;
					obj26 = obj16;
					text2 = text12;
					num6 = (nint)text8;
					if (flag3)
					{
						goto IL_0d1a;
					}
					flag = text13 == null;
					obj8 = (object)(&text);
					text = text3;
					obj13 = 0;
					text5 = text11;
					obj26 = obj16;
					text2 = text12;
					num6 = (nint)text8;
					if (flag)
					{
						goto IL_0d0c;
					}
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+30]
					text9 = (string)0;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+30]
					bool flag26 = text13.Contains((string)0);
					bool flag27 = !flag26;
					obj12 = 0;
					text4 = text11;
					text10 = null;
					flag23 = flag7;
					num7 = num5;
					num8 = num4;
					num9 = num3;
					obj18 = obj5;
					obj44 = obj4;
					obj13 = 0;
					text5 = text11;
					obj26 = obj16;
					text2 = null;
					flag9 = flag3;
					flag11 = flag6;
					flag12 = flag5;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+30]
					num6 = 0;
					// not recovered: Unmanaged memory load: [v1011 @ X8_v42+18]
					num13 = 0;
					// not recovered: Unmanaged memory load: [v1033 @ X8_v45+20]
					obj49 = 0;
					if (flag27)
					{
						goto IL_1293;
					}
				}
				num10 |= 4;
				obj13 = obj12;
				text5 = text4;
				obj26 = obj16;
				text2 = text10;
				flag9 = flag3;
				flag7 = flag23;
				num5 = num7;
				num4 = num8;
				num3 = num9;
				flag11 = flag6;
				flag12 = flag5;
				obj5 = obj18;
				obj4 = obj44;
				num6 = (nint)text9;
				num13 = num2;
				obj49 = obj;
				goto IL_1293;
				IL_1293:
				bool flag28 = text3 == null;
				flag = !flag28;
				obj8 = (object)(&text);
				text = text3;
				flag3 = flag9;
				flag6 = flag11;
				flag5 = flag12;
				num2 = num13;
				obj = obj49;
				obj12 = obj13;
				text4 = text5;
				obj14 = obj15;
				obj16 = obj26;
				text6 = text2;
				flag10 = flag7;
				num7 = num5;
				num8 = num4;
				num9 = num3;
				obj18 = obj5;
				obj19 = obj4;
				text7 = text3;
				if (flag)
				{
					continue;
				}
				goto IL_0caa;
				IL_0e5d:
				OutOfMemoryException ex6 = new OutOfMemoryException();
				// not recovered: Method not found @186C100
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return result;
			}
			goto IL_0cf0;
		}
		goto IL_0caa;
		IL_0cb8:
		IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
		goto IL_0cc6;
		IL_0cc6:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0cd4;
		IL_0d0c:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0d1a;
		IL_0cfe:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0d0c;
		IL_0cf0:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0cfe;
		IL_0d1a:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		goto IL_0d28;
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1A95358", Offset = "0x1A91358", Length = "0x45C")]
	public unsafe static bool _0024UjZiQz(IEnumerable<string> _1)
	{
		if (_1 == null)
		{
			goto IL_067f;
		}
		nint num = (nint)_1;
		// not recovered: Unmanaged memory load: [3CD82A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v21 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v21 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00e5;
		}
		// not recovered: Unmanaged memory load: [v49 @ X8_v21 (Il2CppClass<System.Collections.Generic.IEnumerable`1<System.String>>)+90]
		object obj3 = (nint)0 + (nint)8;
		bool flag2 = default;
		bool flag = flag2;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v221 @ X10_v37-8]
			object obj4 = 0 - obj;
			// not recovered: Unmanaged memory load: [v221 @ X10_v37-8]
			if (0 == (nint)obj)
			{
				break;
			}
			obj2--;
			obj4 = obj2 - 1;
			bool flag3 = obj4 == null;
			obj = obj3 + 16;
			flag2 = (nint)obj2 != 1;
			flag = flag2;
			obj3 = obj;
			if (flag2)
			{
				continue;
			}
			goto IL_00e5;
		}
		object obj5 = num + obj3;
		object obj6 = obj5 + 304;
		flag2 = flag;
		obj = obj3;
		goto IL_094f;
		IL_0b5e:
		// not recovered: Unmanaged memory load: [v857 @ X0_v15+8]
		string text = (string)0;
		// not recovered: Indirect call: [v857 @ X0_v15] (should have been resolved before IL gen)
		goto IL_0b9a;
		IL_068d:
		throw new NullReferenceException();
		IL_0855:
		// not recovered: Method not found @186D9C8
		StringComparison stringComparison = StringComparison.CurrentCulture;
		goto IL_0b5e;
		IL_067f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_068d;
		IL_0b17:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_00e5:
		// not recovered: Method not found @186D9C8
		stringComparison = StringComparison.CurrentCulture;
		goto IL_094f;
		IL_094f:
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CD82A8]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v289 @ X0_v40+8]
		text = (string)0;
		// not recovered: Indirect call: [v289 @ X0_v40] (should have been resolved before IL gen)
		object obj11 = 0;
		object obj12 = default;
		string text2 = default;
		object obj23 = default;
		object obj26 = default;
		object obj22;
		OutOfMemoryException ex5;
		object obj24;
		nint num2;
		object obj21;
		while (true)
		{
			if (obj12 != null)
			{
				object obj13 = obj12;
				// not recovered: Unmanaged memory load: [v373 @ X8_v28+126]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v373 @ X8_v28+126]
				if ((nint)0 == 0)
				{
					goto IL_01fd;
				}
				// not recovered: Unmanaged memory load: [v373 @ X8_v28+90]
				object obj15 = (nint)0 + (nint)8;
				bool flag4 = flag2;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v490 @ X10_v32-8]
					object obj4 = 0 - obj7;
					// not recovered: Unmanaged memory load: [v490 @ X10_v32-8]
					if (0 == (nint)obj7)
					{
						break;
					}
					obj14--;
					obj4 = obj14 - 1;
					bool flag3 = obj4 == null;
					obj = obj15 + 16;
					flag2 = (nint)obj14 != 1;
					flag4 = flag2;
					obj15 = obj;
					if (flag2)
					{
						continue;
					}
					goto IL_01fd;
				}
				object obj16 = obj13 + obj15;
				object obj17 = obj16 + 304;
				flag2 = flag4;
				obj = obj15;
				goto IL_09f8;
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0645;
			IL_0332:
			// not recovered: Method not found @186D9C8
			stringComparison = StringComparison.CurrentCulture;
			goto IL_0a93;
			IL_0645:
			NullReferenceException ex3 = new NullReferenceException();
			num2 = (nint)text;
			goto IL_065b;
			IL_0a93:
			// not recovered: Unmanaged memory load: [v780 @ X0_v52+8]
			num2 = 0;
			// not recovered: Indirect call: [v780 @ X0_v52] (should have been resolved before IL gen)
			bool flag5 = obj11 == null;
			object obj18 = !flag5;
			if (obj18 == null)
			{
				obj11 = 1;
			}
			if (text2 != null)
			{
				object obj19 = obj9;
				// not recovered: Unmanaged memory load: [v861 @ X8_v35+98]
				object obj20 = 0;
				// not recovered: Unmanaged memory load: [v323 @ X8_v36+30]
				text = (string)0;
				// not recovered: Unmanaged memory load: [v323 @ X8_v36+30]
				bool flag6 = text2.StartsWith((string)0, StringComparison.Ordinal);
				bool flag7 = !flag6;
				obj21 = 0;
				stringComparison = StringComparison.Ordinal;
				if (flag7)
				{
					continue;
				}
				goto IL_0402;
			}
			goto IL_065b;
			IL_065b:
			NullReferenceException ex4 = new NullReferenceException();
			obj22 = (object)(&obj23);
			ex5 = null;
			obj24 = 0;
			goto IL_067f;
			IL_01fd:
			// not recovered: Method not found @186D9C8
			stringComparison = StringComparison.CurrentCulture;
			goto IL_09f8;
			IL_09f8:
			// not recovered: Unmanaged memory load: [v521 @ X0_v49+8]
			text = (string)0;
			// not recovered: Indirect call: [v521 @ X0_v49] (should have been resolved before IL gen)
			object obj25 = obj26 & 1;
			bool flag8 = obj25 == null;
			obj22 = (object)(&obj23);
			ex5 = null;
			obj24 = 0;
			if (flag8)
			{
				break;
			}
			if (obj12 == null)
			{
				goto IL_0645;
			}
			object obj27 = obj12;
			// not recovered: Unmanaged memory load: [v633 @ X8_v31+126]
			object obj28 = 0;
			// not recovered: Unmanaged memory load: [v633 @ X8_v31+126]
			if ((nint)0 == 0)
			{
				goto IL_0332;
			}
			// not recovered: Unmanaged memory load: [v633 @ X8_v31+90]
			object obj29 = (nint)0 + (nint)8;
			bool flag9 = flag2;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v733 @ X10_v27-8]
				object obj4 = 0 - obj8;
				// not recovered: Unmanaged memory load: [v733 @ X10_v27-8]
				if (0 == (nint)obj8)
				{
					break;
				}
				obj28--;
				obj4 = obj28 - 1;
				bool flag3 = obj4 == null;
				obj = obj29 + 16;
				flag2 = (nint)obj28 != 1;
				flag9 = flag2;
				obj29 = obj;
				if (flag2)
				{
					continue;
				}
				goto IL_0332;
			}
			object obj30 = obj27 + obj29;
			object obj31 = obj30 + 304;
			flag2 = flag9;
			obj = obj29;
			goto IL_0a93;
		}
		goto IL_07b3;
		IL_0402:
		object obj32 = obj9;
		// not recovered: Unmanaged memory load: [v864 @ X8_v37+98]
		object obj33 = 0;
		// not recovered: Unmanaged memory load: [v865 @ X8_v38+30]
		object obj34 = 0;
		// not recovered: Unmanaged memory load: [v865 @ X8_v38+30]
		bool flag10 = (nint)0 == 0;
		obj22 = (object)(&obj23);
		ex5 = null;
		obj24 = 0;
		obj21 = 0;
		stringComparison = StringComparison.Ordinal;
		// not recovered: Unmanaged memory load: [v323 @ X8_v36+30]
		num2 = 0;
		if (flag10)
		{
			goto IL_068d;
		}
		// not recovered: Unmanaged memory load: [v202 @ X8_v39+10]
		string text3 = text2.Substring(0);
		// not recovered: Unmanaged memory load: [3CD5F70]
		object obj35 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		char[] array = default;
		bool flag11 = array == null;
		obj22 = (object)(&obj23);
		ex5 = null;
		obj24 = 0;
		obj21 = 0;
		stringComparison = StringComparison.CurrentCulture;
		num2 = 3;
		bool result2;
		if (!flag11)
		{
			nint num3 = (nint)array;
			int num4 = array.Length;
			// not recovered: Unmanaged memory load: [v871 @ X8_v42 (Il2CppClass<System.Char[]>)+FC]
			stringComparison = (StringComparison)((nint)num4 * (nint)0);
			bool flag12 = stringComparison < (StringComparison)7;
			object obj36 = !flag12;
			if (obj36 == null)
			{
				object obj37 = array + 32;
				// not recovered: Unmanaged memory load: [3CD9518]
				object obj38 = 0;
				text = (string)obj38;
				// not recovered: Method not found @3AE3D60
				bool flag13 = text3 == null;
				obj22 = (object)(&obj23);
				ex5 = null;
				obj24 = 0;
				obj21 = 0;
				if (flag13)
				{
					goto IL_0715;
				}
				string text4 = text3.Trim(array);
				string text5 = _0024heeIMv._0024GSIWlx(70);
				bool flag14 = text4 != text5;
				obj22 = (object)(&obj23);
				ex5 = null;
				obj24 = 0;
				obj21 = 0;
				stringComparison = StringComparison.CurrentCulture;
				text = text5;
				result2 = flag14;
				goto IL_0af2;
			}
			object obj39 = 10653696 + 1401;
			object obj40 = 10645504 + 675;
			// not recovered: Method not found @1833D84
			obj22 = (object)(&obj23);
			ex5 = null;
			obj24 = 0;
			obj21 = 0;
		}
		else
		{
			object obj41 = 10809344 + 1;
			// not recovered: Method not found @1833D88
		}
		ArgumentNullException ex6 = new ArgumentNullException();
		text = null;
		goto IL_0715;
		IL_0715:
		NullReferenceException ex7 = new NullReferenceException();
		NullReferenceException ex8;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj24 = 1;
		}
		else
		{
			bool flag15 = (nint)text != 1;
			ex8 = ex7;
			if (flag15)
			{
				goto IL_0b17;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj42 = default;
			ex5 = (OutOfMemoryException)obj42;
		}
		goto IL_07b3;
		IL_0af2:
		object obj43 = obj22;
		if (obj22 != null)
		{
			object obj44 = obj43;
			// not recovered: Unmanaged memory load: [v695 @ X8_v9+126]
			object obj45 = 0;
			// not recovered: Unmanaged memory load: [v695 @ X8_v9+126]
			if ((nint)0 == 0)
			{
				goto IL_0855;
			}
			// not recovered: Unmanaged memory load: [v695 @ X8_v9+90]
			object obj46 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v798 @ X10_v8-8]
				if (0 == (nint)obj10)
				{
					break;
				}
				obj45--;
				obj46 += 16;
				if ((nint)obj45 != 1)
				{
					continue;
				}
				goto IL_0855;
			}
			object obj47 = obj44 + obj46;
			object obj48 = obj47 + 304;
			goto IL_0b5e;
		}
		goto IL_0b9a;
		IL_07b3:
		result2 = false;
		goto IL_0af2;
		IL_0b9a:
		bool flag16 = ex5 == null;
		object obj49 = !flag16;
		if (obj49 == null)
		{
			bool flag17 = obj24 == null;
			object obj50 = !flag17;
			OutOfMemoryException ex9 = ex5;
			if (obj50 == null)
			{
				return result2;
			}
		}
		else
		{
			OutOfMemoryException ex9 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		NullReferenceException ex10 = default;
		ex8 = ex10;
		goto IL_0b17;
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x1A94390", Offset = "0x1A90390", Length = "0x860")]
	private unsafe static int _0024WQeBcw()
	{
		string className = _0024heeIMv._0024GSIWlx(227);
		// not recovered: Unmanaged memory load: [3CD4F18]
		object obj = 0;
		AndroidJavaClass androidJavaClass = new AndroidJavaClass(className);
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj2 = 0;
		string text = _0024heeIMv._0024GSIWlx(228);
		string text4;
		object[] array2 = default;
		AndroidJavaClass androidJavaClass3 = default;
		System.__Canon _Canon3;
		string text3;
		int num4;
		object obj27;
		object[] array;
		AndroidJavaClass androidJavaClass2;
		if (androidJavaClass != null)
		{
			// not recovered: Unmanaged memory load: [3CD4F40]
			object obj3 = 0;
			array = (object[])obj3;
			System.__Canon _Canon = androidJavaClass.GetStatic<System.__Canon>(text);
			string text2 = _0024heeIMv._0024GSIWlx(229);
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v220 @ X21_v11+38]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v220 @ X21_v11+38]
			bool flag = (nint)0 == 0;
			object obj7 = !flag;
			if (obj7 == null)
			{
				throw new ArgumentNullException();
			}
			object obj8 = obj6;
			bool flag2 = _Canon == null;
			text3 = null;
			androidJavaClass2 = (AndroidJavaClass)(object)_Canon;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD4F20]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v310 @ X0_v43+98]
				object obj10 = 0;
				array = (object[])obj10;
				object obj11 = obj9;
				System.__Canon _Canon2 = ((AndroidJavaObject)(object)_Canon).Call<System.__Canon>(text2, (object[])obj10);
				// not recovered: Unmanaged memory load: [3CD92D0]
				androidJavaClass2 = (AndroidJavaClass)0;
				nint num = (nint)androidJavaClass2;
				// not recovered: Unmanaged memory load: [v473 @ X0_v47 (Il2CppClass<UnityEngine.AndroidJavaClass>)+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v477 @ X8_v30+30]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v477 @ X8_v30+30]
				bool flag3 = (nint)0 == 0;
				text3 = text2;
				if (flag3)
				{
					goto IL_09bc;
				}
				// not recovered: Unmanaged memory load: [v126 @ X26_v11+18]
				if ((nint)0 >= (nint)1)
				{
					// not recovered: Unmanaged memory load: [3CD4F58]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v126 @ X26_v11+18]
					object obj15 = 0 & 0xFFFFFFFFL;
					object obj16 = 0;
					text3 = text2;
					object obj19 = default;
					string text5 = default;
					object obj22 = default;
					object obj23 = default;
					while (true)
					{
						bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj16) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15);
						object obj17 = !flag4;
						if (obj17 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v477 @ X8_v30+30]
						object obj18 = 0 + obj16;
						text4 = _0024heeIMv._0024GSIWlx(230);
						// not recovered: Unknown call target operand: "SzArrayNew"
						if (array2 != null)
						{
							// not recovered: Unmanaged memory load: [v804 @ X8_v56+20]
							bool flag5 = (nint)0 == 0;
							text3 = (string)2;
							if (!flag5)
							{
								nint num2 = (nint)array2;
								// not recovered: Unmanaged memory load: [v807 @ X8_v69 (Il2CppClass<System.Object[]>)+40]
								text3 = (string)0;
								// not recovered: Method not found @1833984
								if (obj19 == null)
								{
									// not recovered: Method not found @1833D8C
									throw new ArgumentNullException();
								}
							}
							if (array2.Length != 0)
							{
								object obj20 = array2 + 32;
								// not recovered: Unmanaged memory load: [v804 @ X8_v56+20]
								obj20 = 0;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD4FE0]
								object obj21 = 0;
								// not recovered: Method not found @1833988
								bool flag6 = text5 == null;
								text3 = (string)(&obj22);
								if (!flag6)
								{
									nint num3 = (nint)array2;
									// not recovered: Unmanaged memory load: [v808 @ X8_v68 (Il2CppClass<System.Object[]>)+40]
									text3 = (string)0;
									// not recovered: Method not found @1833984
									if (obj23 == null)
									{
										// not recovered: Method not found @1833D8C
										throw new ArgumentNullException();
									}
								}
								object obj24 = array2.Length & 0xFFFFFFFEL;
								if (obj24 != null)
								{
									object obj25 = array2 + 40;
									obj25 = text5;
									// not recovered: Method not found @1833880
									if (androidJavaClass3 != null)
									{
										obj11 = obj9;
										_Canon3 = androidJavaClass3.Call<System.__Canon>(text4, array2);
										if (_Canon3 == null)
										{
										}
										if (_Canon3 != null)
										{
											goto IL_0422;
										}
										// not recovered: Unmanaged memory load: [v126 @ X26_v11+18]
										obj15 = 0;
										obj16++;
										object obj26 = obj16;
										// not recovered: Unmanaged memory load: [v126 @ X26_v11+18]
										bool flag7 = (nint)obj26 < 0;
										array = array2;
										text3 = text4;
										androidJavaClass2 = (AndroidJavaClass)(object)_Canon3;
										if (flag7)
										{
											continue;
										}
										goto IL_059d;
									}
									throw new NullReferenceException();
								}
								throw new IndexOutOfRangeException();
							}
							throw new IndexOutOfRangeException();
						}
						throw new NullReferenceException();
					}
					goto IL_09e7;
				}
				num4 = 0;
				text3 = text2;
				obj27 = 9;
				goto IL_0b35;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
			array = null;
			text3 = text;
			androidJavaClass2 = androidJavaClass;
			OutOfMemoryException ex2 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
		}
		NullReferenceException ex3 = new NullReferenceException();
		OutOfMemoryException ex4 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		goto IL_09bc;
		IL_0b86:
		// not recovered: Unmanaged memory load: [v915 @ X0_v70+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v915 @ X0_v70] (should have been resolved before IL gen)
		goto IL_09ca;
		IL_059d:
		num4 = 0;
		array = array2;
		text3 = text4;
		obj27 = 9;
		goto IL_0b35;
		IL_068e:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_0b86;
		IL_09ca:
		OutOfMemoryException ex5 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		goto IL_09e7;
		IL_0aef:
		// not recovered: Unmanaged memory load: [v1269 @ X0_v97+8]
		text3 = (string)0;
		// not recovered: Indirect call: [v1269 @ X0_v97] (should have been resolved before IL gen)
		num4 = 8;
		obj27 = 5;
		goto IL_0b35;
		IL_09bc:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_09ca;
		IL_0422:
		nint num5 = (nint)_Canon3;
		// not recovered: Unmanaged memory load: [v1210 @ X8_v64 (Il2CppClass<UnityEngine.AndroidJavaClass>)+126]
		object obj28 = 0;
		// not recovered: Unmanaged memory load: [v1210 @ X8_v64 (Il2CppClass<UnityEngine.AndroidJavaClass>)+126]
		if ((nint)0 == 0)
		{
			goto IL_04b6;
		}
		// not recovered: Unmanaged memory load: [v1210 @ X8_v64 (Il2CppClass<UnityEngine.AndroidJavaClass>)+90]
		object obj29 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1245 @ X10_v37-8]
			if (0 == (nint)obj2)
			{
				break;
			}
			obj28--;
			obj29 += 16;
			if ((nint)obj28 != 1)
			{
				continue;
			}
			goto IL_04b6;
		}
		object obj30 = num5 + obj29;
		object obj31 = obj30 + 304;
		array = array2;
		goto IL_0aef;
		IL_04b6:
		// not recovered: Method not found @186D9C8
		array = null;
		goto IL_0aef;
		IL_09e7:
		throw new IndexOutOfRangeException();
		IL_0b35:
		object obj32 = (object)(&androidJavaClass3);
		androidJavaClass2 = (AndroidJavaClass)obj32;
		if (obj32 != null)
		{
			nint num6 = (nint)androidJavaClass2;
			// not recovered: Unmanaged memory load: [v818 @ X8_v50 (Il2CppClass<UnityEngine.AndroidJavaClass>)+126]
			object obj33 = 0;
			// not recovered: Unmanaged memory load: [v818 @ X8_v50 (Il2CppClass<UnityEngine.AndroidJavaClass>)+126]
			if ((nint)0 == 0)
			{
				goto IL_068e;
			}
			// not recovered: Unmanaged memory load: [v818 @ X8_v50 (Il2CppClass<UnityEngine.AndroidJavaClass>)+90]
			object obj34 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v879 @ X10_v31-8]
				if (0 == (nint)obj2)
				{
					break;
				}
				obj33--;
				obj34 += 16;
				if ((nint)obj33 != 1)
				{
					continue;
				}
				goto IL_068e;
			}
			object obj35 = num6 + obj34;
			object obj36 = obj35 + 304;
			goto IL_0b86;
		}
		goto IL_09ca;
	}

	[PreserveSig]
	[Token(Token = "0x6000356")]
	[Address(RVA = "0x1A95840", Offset = "0x1A91840", Length = "0x98")]
	private static extern int _0024KocBSN(string _1, int _2);

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x1A958D8", Offset = "0x1A918D8", Length = "0x64")]
	private static bool _0024QBgJeZ(string _1)
	{
		int num = _0024KocBSN(_1, 0);
		return num == 0;
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x1A9593C", Offset = "0x1A9193C", Length = "0x72C")]
	static _0024AVkwZA()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string text = _0024heeIMv._0024GSIWlx(231);
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			object obj3 = default;
			object obj2 = obj3 + 32;
			obj2 = text;
			// not recovered: Method not found @1833880
			string text2 = _0024heeIMv._0024GSIWlx(232);
			// not recovered: Unmanaged memory load: [v193 @ X20_v5-8]
			object obj4 = 0 & 0xFFFFFFFEL;
			if (obj4 != null)
			{
				object obj5 = obj3 + 40;
				obj5 = text2;
				// not recovered: Method not found @1833880
				string text3 = _0024heeIMv._0024GSIWlx(233);
				// not recovered: Unmanaged memory load: [v406 @ X20_v7-10]
				bool flag = (nint)0 < (nint)2;
				object obj6 = !flag;
				// not recovered: Unmanaged memory load: [v406 @ X20_v7-10]
				object obj7 = -2;
				bool flag2 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag2;
				if (obj9 == null)
				{
					object obj10 = obj3 + 48;
					obj10 = text3;
					// not recovered: Method not found @1833880
					string text4 = _0024heeIMv._0024GSIWlx(234);
					// not recovered: Unmanaged memory load: [v407 @ X20_v9-18]
					object obj11 = 0 & 0xFFFFFFFCL;
					if (obj11 != null)
					{
						object obj12 = obj3 + 56;
						obj12 = text4;
						// not recovered: Method not found @1833880
						string text5 = _0024heeIMv._0024GSIWlx(235);
						// not recovered: Unmanaged memory load: [v185 @ X20_v11-20]
						bool flag3 = (nint)0 < (nint)4;
						object obj13 = !flag3;
						// not recovered: Unmanaged memory load: [v185 @ X20_v11-20]
						object obj14 = -4;
						bool flag4 = obj14 == null;
						object obj15 = ~obj13;
						object obj16 = obj15 | flag4;
						if (obj16 == null)
						{
							// not recovered: Unmanaged memory load: [3CD92D0]
							object obj17 = 0;
							object obj18 = obj3 + 64;
							obj18 = text5;
							// not recovered: Method not found @1833880
							object obj19 = obj17;
							// not recovered: Unmanaged memory load: [v478 @ X8_v11+98]
							object obj20 = 0;
							obj20 = obj3;
							object obj21 = obj17;
							// not recovered: Method not found @1833880
							// not recovered: Unknown call target operand: "SzArrayNew"
							string text6 = _0024heeIMv._0024GSIWlx(236);
							string[] array = default;
							if (array.Length != 0)
							{
								object obj22 = array + 32;
								obj22 = text6;
								// not recovered: Method not found @1833880
								string text7 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
								// not recovered: Unmanaged memory load: [v408 @ X20_v13-8]
								object obj23 = 0 & 0xFFFFFFFEL;
								if (obj23 != null)
								{
									object obj24 = array + 40;
									obj24 = text7;
									// not recovered: Method not found @1833880
									string text8 = _0024heeIMv._0024GSIWlx(238);
									// not recovered: Unmanaged memory load: [v409 @ X20_v15-10]
									bool flag5 = (nint)0 < (nint)2;
									object obj25 = !flag5;
									// not recovered: Unmanaged memory load: [v409 @ X20_v15-10]
									object obj26 = -2;
									bool flag6 = obj26 == null;
									object obj27 = ~obj25;
									object obj28 = obj27 | flag6;
									if (obj28 == null)
									{
										object obj29 = array + 48;
										obj29 = text8;
										// not recovered: Method not found @1833880
										string text9 = _0024heeIMv._0024GSIWlx(239);
										// not recovered: Unmanaged memory load: [v410 @ X20_v17-18]
										object obj30 = 0 & 0xFFFFFFFCL;
										if (obj30 != null)
										{
											object obj31 = array + 56;
											obj31 = text9;
											// not recovered: Method not found @1833880
											string text10 = _0024heeIMv._0024GSIWlx(240);
											// not recovered: Unmanaged memory load: [v411 @ X20_v19-20]
											bool flag7 = (nint)0 < (nint)4;
											object obj32 = !flag7;
											// not recovered: Unmanaged memory load: [v411 @ X20_v19-20]
											object obj33 = -4;
											bool flag8 = obj33 == null;
											object obj34 = ~obj32;
											object obj35 = obj34 | flag8;
											if (obj35 == null)
											{
												object obj36 = array + 64;
												obj36 = text10;
												// not recovered: Method not found @1833880
												string text11 = _0024heeIMv._0024GSIWlx(241);
												// not recovered: Unmanaged memory load: [v412 @ X20_v21-28]
												bool flag9 = (nint)0 < (nint)5;
												object obj37 = !flag9;
												// not recovered: Unmanaged memory load: [v412 @ X20_v21-28]
												object obj38 = -5;
												bool flag10 = obj38 == null;
												object obj39 = ~obj37;
												object obj40 = obj39 | flag10;
												if (obj40 == null)
												{
													object obj41 = array + 72;
													obj41 = text11;
													// not recovered: Method not found @1833880
													string text12 = _0024heeIMv._0024GSIWlx(242);
													// not recovered: Unmanaged memory load: [v413 @ X20_v23-30]
													bool flag11 = (nint)0 < (nint)6;
													object obj42 = !flag11;
													// not recovered: Unmanaged memory load: [v413 @ X20_v23-30]
													object obj43 = -6;
													bool flag12 = obj43 == null;
													object obj44 = ~obj42;
													object obj45 = obj44 | flag12;
													if (obj45 == null)
													{
														object obj46 = array + 80;
														obj46 = text12;
														// not recovered: Method not found @1833880
														string text13 = _0024heeIMv._0024GSIWlx(243);
														// not recovered: Unmanaged memory load: [v414 @ X20_v25-38]
														object obj47 = 0 & 0xFFFFFFF8L;
														if (obj47 != null)
														{
															object obj48 = array + 88;
															obj48 = text13;
															// not recovered: Method not found @1833880
															string text14 = _0024heeIMv._0024GSIWlx(244);
															// not recovered: Unmanaged memory load: [v415 @ X20_v27-40]
															bool flag13 = (nint)0 < (nint)8;
															object obj49 = !flag13;
															// not recovered: Unmanaged memory load: [v415 @ X20_v27-40]
															object obj50 = -8;
															bool flag14 = obj50 == null;
															object obj51 = ~obj49;
															object obj52 = obj51 | flag14;
															if (obj52 == null)
															{
																object obj53 = array + 96;
																obj53 = text14;
																// not recovered: Method not found @1833880
																string[] array2 = _0024uJNaVh._0024UiEzog(array);
																object obj54 = obj17;
																// not recovered: Unmanaged memory load: [v551 @ X8_v24+98]
																object obj55 = 0;
																// not recovered: Unmanaged memory load: [v551 @ X8_v24+98]
																object obj56 = (nint)0 + (nint)8;
																// not recovered: Method not found @1833880
																// not recovered: Unknown call target operand: "SzArrayNew"
																string text15 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
																string[] array3 = default;
																if (array3.Length != 0)
																{
																	object obj57 = array3 + 32;
																	obj57 = text15;
																	// not recovered: Method not found @1833880
																	string text16 = _0024heeIMv._0024GSIWlx(246);
																	// not recovered: Unmanaged memory load: [v416 @ X20_v31-8]
																	object obj58 = 0 & 0xFFFFFFFEL;
																	if (obj58 != null)
																	{
																		object obj59 = array3 + 40;
																		obj59 = text16;
																		// not recovered: Method not found @1833880
																		string text17 = _0024heeIMv._0024GSIWlx(247);
																		// not recovered: Unmanaged memory load: [v417 @ X20_v33-10]
																		bool flag15 = (nint)0 < (nint)2;
																		object obj60 = !flag15;
																		// not recovered: Unmanaged memory load: [v417 @ X20_v33-10]
																		object obj61 = -2;
																		bool flag16 = obj61 == null;
																		object obj62 = ~obj60;
																		object obj63 = obj62 | flag16;
																		if (obj63 == null)
																		{
																			object obj64 = array3 + 48;
																			obj64 = text17;
																			// not recovered: Method not found @1833880
																			string text18 = _0024heeIMv._0024GSIWlx(248);
																			// not recovered: Unmanaged memory load: [v187 @ X20_v35-18]
																			object obj65 = 0 & 0xFFFFFFFCL;
																			if (obj65 != null)
																			{
																				object obj66 = array3 + 56;
																				obj66 = text18;
																				// not recovered: Method not found @1833880
																				string[] array4 = _0024uJNaVh._0024UiEzog(array3);
																				object obj67 = obj17;
																				// not recovered: Unmanaged memory load: [v583 @ X8_v30+98]
																				object obj68 = 0;
																				// not recovered: Unmanaged memory load: [v583 @ X8_v30+98]
																				object obj69 = (nint)0 + (nint)16;
																				// not recovered: Method not found @1833880
																				// not recovered: Unknown call target operand: "SzArrayNew"
																				string text19 = _0024heeIMv._0024GSIWlx(249);
																				string[] array5 = default;
																				if (array5.Length != 0)
																				{
																					object obj70 = array5 + 32;
																					obj70 = text19;
																					// not recovered: Method not found @1833880
																					string text20 = _0024heeIMv._0024GSIWlx(250);
																					// not recovered: Unmanaged memory load: [v418 @ X20_v37-8]
																					object obj71 = 0 & 0xFFFFFFFEL;
																					if (obj71 != null)
																					{
																						object obj72 = array5 + 40;
																						obj72 = text20;
																						// not recovered: Method not found @1833880
																						string text21 = _0024heeIMv._0024GSIWlx(251);
																						// not recovered: Unmanaged memory load: [v188 @ X20_v39-10]
																						bool flag17 = (nint)0 < (nint)2;
																						object obj73 = !flag17;
																						// not recovered: Unmanaged memory load: [v188 @ X20_v39-10]
																						object obj74 = -2;
																						bool flag18 = obj74 == null;
																						object obj75 = ~obj73;
																						object obj76 = obj75 | flag18;
																						if (obj76 == null)
																						{
																							object obj77 = array5 + 48;
																							obj77 = text21;
																							// not recovered: Method not found @1833880
																							string[] array6 = _0024uJNaVh._0024UiEzog(array5);
																							object obj78 = obj17;
																							// not recovered: Unmanaged memory load: [v610 @ X8_v35+98]
																							object obj79 = 0;
																							// not recovered: Unmanaged memory load: [v610 @ X8_v35+98]
																							object obj80 = (nint)0 + (nint)24;
																							// not recovered: Method not found @1833880
																							// not recovered: Unknown call target operand: "SzArrayNew"
																							string text22 = _0024heeIMv._0024GSIWlx(252);
																							string[] array7 = default;
																							if (array7.Length != 0)
																							{
																								object obj81 = array7 + 32;
																								obj81 = text22;
																								// not recovered: Method not found @1833880
																								string text23 = _0024heeIMv._0024GSIWlx((int)typeof(_0021_00210));
																								// not recovered: Unmanaged memory load: [v419 @ X20_v41-8]
																								object obj82 = 0 & 0xFFFFFFFEL;
																								if (obj82 != null)
																								{
																									object obj83 = array7 + 40;
																									obj83 = text23;
																									// not recovered: Method not found @1833880
																									string text24 = _0024heeIMv._0024GSIWlx(254);
																									// not recovered: Unmanaged memory load: [v189 @ X20_v43-10]
																									bool flag19 = (nint)0 < (nint)2;
																									object obj84 = !flag19;
																									// not recovered: Unmanaged memory load: [v189 @ X20_v43-10]
																									object obj85 = -2;
																									bool flag20 = obj85 == null;
																									object obj86 = ~obj84;
																									object obj87 = obj86 | flag20;
																									if (obj87 == null)
																									{
																										object obj88 = array7 + 48;
																										obj88 = text24;
																										// not recovered: Method not found @1833880
																										string[] array8 = _0024uJNaVh._0024UiEzog(array7);
																										object obj89 = obj17;
																										// not recovered: Unmanaged memory load: [v637 @ X8_v40+98]
																										object obj90 = 0;
																										// not recovered: Unmanaged memory load: [v637 @ X8_v40+98]
																										object obj91 = (nint)0 + (nint)32;
																										// not recovered: Method not found @1833880
																										string _ = _0024heeIMv._0024GSIWlx(255);
																										string text25 = _0024uJNaVh._0024LysFVa(_);
																										object obj92 = obj17;
																										// not recovered: Unmanaged memory load: [v648 @ X8_v42+98]
																										object obj93 = 0;
																										// not recovered: Unmanaged memory load: [v648 @ X8_v42+98]
																										object obj94 = (nint)0 + (nint)40;
																										// not recovered: Method not found @1833880
																										// not recovered: Unknown call target operand: "SzArrayNew"
																										string text26 = _0024heeIMv._0024GSIWlx(256);
																										string[] array9 = default;
																										if (array9.Length != 0)
																										{
																											object obj95 = array9 + 32;
																											obj95 = text26;
																											// not recovered: Method not found @1833880
																											string text27 = _0024heeIMv._0024GSIWlx(257);
																											// not recovered: Unmanaged memory load: [v420 @ X20_v45-8]
																											object obj96 = 0 & 0xFFFFFFFEL;
																											if (obj96 != null)
																											{
																												object obj97 = array9 + 40;
																												obj97 = text27;
																												// not recovered: Method not found @1833880
																												string text28 = _0024heeIMv._0024GSIWlx(258);
																												// not recovered: Unmanaged memory load: [v421 @ X20_v47-10]
																												bool flag21 = (nint)0 < (nint)2;
																												object obj98 = !flag21;
																												// not recovered: Unmanaged memory load: [v421 @ X20_v47-10]
																												object obj99 = -2;
																												bool flag22 = obj99 == null;
																												object obj100 = ~obj98;
																												object obj101 = obj100 | flag22;
																												if (obj101 == null)
																												{
																													object obj102 = array9 + 48;
																													obj102 = text28;
																													// not recovered: Method not found @1833880
																													string text29 = _0024heeIMv._0024GSIWlx(259);
																													// not recovered: Unmanaged memory load: [v422 @ X20_v49-18]
																													object obj103 = 0 & 0xFFFFFFFCL;
																													if (obj103 != null)
																													{
																														object obj104 = array9 + 56;
																														obj104 = text29;
																														// not recovered: Method not found @1833880
																														string text30 = _0024heeIMv._0024GSIWlx(260);
																														// not recovered: Unmanaged memory load: [v423 @ X20_v51-20]
																														bool flag23 = (nint)0 < (nint)4;
																														object obj105 = !flag23;
																														// not recovered: Unmanaged memory load: [v423 @ X20_v51-20]
																														object obj106 = -4;
																														bool flag24 = obj106 == null;
																														object obj107 = ~obj105;
																														object obj108 = obj107 | flag24;
																														if (obj108 == null)
																														{
																															object obj109 = array9 + 64;
																															obj109 = text30;
																															// not recovered: Method not found @1833880
																															string text31 = _0024heeIMv._0024GSIWlx(261);
																															// not recovered: Unmanaged memory load: [v424 @ X20_v53-28]
																															bool flag25 = (nint)0 < (nint)5;
																															object obj110 = !flag25;
																															// not recovered: Unmanaged memory load: [v424 @ X20_v53-28]
																															object obj111 = -5;
																															bool flag26 = obj111 == null;
																															object obj112 = ~obj110;
																															object obj113 = obj112 | flag26;
																															if (obj113 == null)
																															{
																																object obj114 = array9 + 72;
																																obj114 = text31;
																																// not recovered: Method not found @1833880
																																string[] array10 = _0024uJNaVh._0024UiEzog(array9);
																																object obj115 = obj17;
																																// not recovered: Unmanaged memory load: [v694 @ X8_v50+98]
																																object obj116 = 0;
																																// not recovered: Unmanaged memory load: [v694 @ X8_v50+98]
																																object obj117 = (nint)0 + (nint)48;
																																// not recovered: Method not found @1833880
																																return;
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
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
