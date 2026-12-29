using System;
using System.Runtime.CompilerServices;
using System.Text;

[Token(Token = "0x20000AA")]
public static class _0024JiuSZU
{
	[Token(Token = "0x40005D5")]
	public const int _0024bBQSCp = 12;

	[Token(Token = "0x40005D6")]
	private static readonly string[] _0024LaiGmj;

	[Token(Token = "0x40005D7")]
	private static readonly string[] _0024lypmdo;

	[Token(Token = "0x40005D8")]
	private static string[] _0024oyTZaG;

	[Token(Token = "0x40005D9")]
	private static string[] _0024HcMpaV;

	[Token(Token = "0x600046F")]
	[Address(RVA = "0x1AAA270", Offset = "0x1AA6270", Length = "0x140")]
	private static string[] _0024wBmMtP(string[] _1)
	{
		string[] array = default;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj2 = _1.Length;
			if (_1.Length < 1)
			{
				goto IL_02ce;
			}
			object obj3 = array + 32;
			object obj4 = 0;
			object obj9 = default;
			object obj10 = default;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2);
				object obj5 = !flag;
				char[] array2;
				if (obj5 == null)
				{
					object obj6 = (object)_1 + obj4;
					// not recovered: Unmanaged memory load: [v143 @ X8_v10+20]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v143 @ X8_v10+20]
					array2 = ((string)0).ToCharArray();
					if (array2 == null)
					{
						break;
					}
					if (array2.Length < 1)
					{
						goto IL_021b;
					}
					object obj7 = array2.Length & 0xFFFFFFFFL;
					object obj8 = array2 + 32;
					obj9 = obj9;
					obj10 = obj10;
					object obj11 = 0;
					while (true)
					{
						bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7);
						object obj12 = !flag2;
						if (obj12 != null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v244 @ X9_v7+v263 @ X8_v16*2]
						object obj13 = -123;
						bool flag3 = 65510 < (nint)obj13;
						object obj14 = !flag3;
						object obj15 = 65510 - obj13;
						bool flag4 = obj15 == null;
						object obj16 = !flag4;
						object obj17 = obj14 & obj16;
						if (obj17 == null)
						{
							// not recovered: Unmanaged memory load: [v244 @ X9_v7+v263 @ X8_v16*2]
							obj13 = -84;
							// not recovered: Unmanaged memory load: [v244 @ X9_v7+v263 @ X8_v16*2]
							object obj18 = -110;
							obj10 = obj13 & 0xFFFF;
							bool flag5 = (nint)obj10 < 26;
							object obj19 = !flag5;
							object obj20 = ~obj19;
							obj9 = ~obj20;
							if (obj9 == null)
							{
								obj18 = obj13;
							}
							object obj21 = obj18 + 97;
						}
						obj11++;
						bool flag6 = (nint)obj11 < array2.Length;
						obj7 = array2.Length;
						if (flag6)
						{
							continue;
						}
						goto IL_021b;
					}
				}
				goto IL_02d3;
				IL_02d3:
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
				break;
				IL_021b:
				string text = ((string)null).CreateString(array2);
				if (array == null)
				{
					break;
				}
				bool flag7 = (nint)obj4 < array.Length;
				object obj22 = !flag7;
				if (obj22 == null)
				{
					object obj23 = (object)array + obj4;
					object obj24 = obj3 + obj4;
					// not recovered: Method not found @1833880
					obj2 = _1.Length;
					obj4++;
					if ((nint)obj4 < _1.Length)
					{
						continue;
					}
					goto IL_02ce;
				}
				goto IL_02d3;
			}
		}
		return (string[])(object)new NullReferenceException();
		IL_02ce:
		return array;
	}

	[Token(Token = "0x6000470")]
	[Address(RVA = "0x1AA9600", Offset = "0x1AA5600", Length = "0x198")]
	public static string _0024bENowp(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			return (string)0;
		}
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj = 0;
		StringBuilder stringBuilder = new StringBuilder(12);
		if (_1 != null)
		{
			string text = _1.ToUpperInvariant();
			if (text != null)
			{
				bool flag = text._stringLength < 1;
				object obj2 = 0;
				if (flag)
				{
					goto IL_02db;
				}
				int num = 0;
				while (true)
				{
					char c = text[num];
					object obj3 = c - 91;
					bool flag2 = 65509 < (nint)obj3;
					object obj4 = !flag2;
					object obj5 = ~obj4;
					char value;
					if (obj5 == null)
					{
						object obj6 = c - 58;
						bool flag3 = 65526 < (nint)obj6;
						object obj7 = !flag3;
						object obj8 = 65526 - obj6;
						bool flag4 = obj8 == null;
						object obj9 = ~obj7;
						object obj10 = obj9 | flag4;
						if (obj10 == null)
						{
							int num2 = c & 0xFFFF;
							if (num2 == 32)
							{
								if (stringBuilder == null)
								{
									break;
								}
								int length = stringBuilder.Length;
								bool flag5 = length < 1;
								obj2 = 0;
								if (!flag5)
								{
									int length2 = stringBuilder.Length;
									int index = length2 - 1;
									char c2 = stringBuilder[index];
									int num3 = c2 & 0xFFFF;
									bool flag6 = num3 == 32;
									obj2 = 0;
									if (!flag6)
									{
										value = ' ';
										goto IL_023d;
									}
								}
							}
							else
							{
								bool flag7 = stringBuilder == null;
								obj2 = 0;
								if (flag7)
								{
									break;
								}
							}
							goto IL_0282;
						}
					}
					bool flag8 = stringBuilder == null;
					value = c;
					if (flag8)
					{
						break;
					}
					goto IL_023d;
					IL_0282:
					int length3 = stringBuilder.Length;
					if (length3 <= 11)
					{
						num++;
						if (num < text._stringLength)
						{
							continue;
						}
						goto IL_02db;
					}
					goto IL_02f8;
					IL_023d:
					StringBuilder stringBuilder2 = stringBuilder.Append(value);
					obj2 = 0;
					goto IL_0282;
				}
			}
		}
		goto IL_0339;
		IL_02db:
		if (stringBuilder != null)
		{
			goto IL_02f8;
		}
		goto IL_0339;
		IL_0339:
		return (string)(object)new NullReferenceException();
		IL_02f8:
		nint num4 = (nint)stringBuilder;
		// not recovered: Indirect call: [v126 @ X8_v8 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
		string text2 = default;
		if (text2 != null)
		{
			return text2.Trim();
		}
		goto IL_0339;
	}

	[Token(Token = "0x6000471")]
	[Address(RVA = "0x1AAA3B0", Offset = "0x1AA63B0", Length = "0x9C")]
	private static char _0024RKdOvI(char _1)
	{
		int num = _1 & 0xFFFF;
		object obj = num - 33;
		bool flag = (nint)obj < 31;
		object obj2 = !flag;
		object obj3 = obj - 31;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 == null)
		{
			object obj6 = 10874880 + 1996;
			// not recovered: Unmanaged memory load: [v16 @ X10_v2+v3 @ X9_v1]
			object obj7 = (nint)27960284 + (nint)0;
			// not recovered: Indirect jump: v19 @ X11_v2 (should have been resolved before IL gen)
		}
		if (num == 124)
		{
			return 'i';
		}
		return '\0';
	}

	[Token(Token = "0x6000472")]
	[Address(RVA = "0x1AAA44C", Offset = "0x1AA644C", Length = "0x7C")]
	public static string _0024dmLyPq(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object _2 = 0;
		string text = default;
		if (text == null)
		{
		}
		return _0024VueDdB((string)_2, _2: false);
	}

	[Token(Token = "0x6000473")]
	[Address(RVA = "0x1AAA4C8", Offset = "0x1AA64C8", Length = "0x150")]
	private static string _0024VueDdB(string _1, bool _2)
	{
		StringBuilder stringBuilder;
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD6F20]
			object obj = 0;
			stringBuilder = new StringBuilder(_1._stringLength);
			if (_1._stringLength < 1)
			{
				goto IL_01a2;
			}
			object obj2 = 0;
			int num = 0;
			while (true)
			{
				char _3 = _1[num];
				bool flag = obj2 == null;
				object obj3 = !flag;
				if (obj3 == null)
				{
					obj2 = 1;
				}
				char c = _0024RKdOvI(_3);
				if ((c & 0xFFFF) != 0)
				{
					if (_2)
					{
						if (stringBuilder == null)
						{
							break;
						}
						int length = stringBuilder.Length;
						if (length >= 1)
						{
							int length2 = stringBuilder.Length;
							int index = length2 - 1;
							char c2 = stringBuilder[index];
							int num2 = c2 & 0xFFFF;
							if (num2 == c)
							{
								goto IL_0173;
							}
						}
					}
					else if (stringBuilder == null)
					{
						break;
					}
					StringBuilder stringBuilder2 = stringBuilder.Append(c);
				}
				goto IL_0173;
				IL_0173:
				num++;
				if (num < _1._stringLength)
				{
					continue;
				}
				goto IL_01a2;
			}
		}
		goto IL_01f1;
		IL_01a2:
		if (stringBuilder != null)
		{
			nint num3 = (nint)stringBuilder;
			// not recovered: Unmanaged memory load: [v159 @ X8_v8 (Il2CppClass<System.Text.StringBuilder>)+160]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v159 @ X8_v8 (Il2CppClass<System.Text.StringBuilder>)+168]
			object obj5 = 0;
			// not recovered: Indirect jump: v150 @ X2_v4 (should have been resolved before IL gen)
		}
		goto IL_01f1;
		IL_01f1:
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000474")]
	[Address(RVA = "0x1AA9798", Offset = "0x1AA5798", Length = "0x274")]
	public static bool _0024szMEvd(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		object obj2;
		string text;
		string text2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD7FF8]
			obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v166 @ X0_v8+98]
			object _2 = 0;
			// not recovered: Unmanaged memory load: [v168 @ X8_v6+10]
			bool flag3 = (nint)0 == 0;
			object obj4 = !flag3;
			if (obj4 == null)
			{
				string[] array = _0024wBmMtP((string[])_2);
				object obj5 = obj2;
				// not recovered: Unmanaged memory load: [v284 @ X8_v28+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v284 @ X8_v28+98]
				object obj7 = (nint)0 + (nint)16;
				// not recovered: Method not found @1833880
				object obj8 = obj2;
				// not recovered: Unmanaged memory load: [v330 @ X8_v30+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v331 @ X8_v31+8]
				string[] array2 = _0024wBmMtP((string[])0);
				object obj10 = obj2;
				// not recovered: Unmanaged memory load: [v347 @ X8_v32+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v347 @ X8_v32+98]
				object obj12 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
			}
			if (_1 == null)
			{
				goto IL_05c5;
			}
			// not recovered: Unmanaged memory load: [3CD9A00]
			object value = 0;
			bool flag4 = _1.Contains((string)value);
			bool flag5 = !flag4;
			object obj13 = !flag5;
			if (obj13 == null)
			{
				// not recovered: Unmanaged memory load: [3CD99F8]
				object value2 = 0;
				bool flag6 = _1.Contains((string)value2);
				bool flag7 = !flag6;
				object obj14 = !flag7;
				if (obj14 == null)
				{
					text = _0024VueDdB(_1, _2: false);
					text2 = _0024VueDdB(_1, _2: true);
					if (text != null)
					{
						if (text._stringLength == 0)
						{
							goto IL_05a9;
						}
						object obj15 = obj2;
						// not recovered: Unmanaged memory load: [v357 @ X8_v15+98]
						object obj16 = 0;
						// not recovered: Unmanaged memory load: [v325 @ X8_v16+10]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [v325 @ X8_v16+10]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v108 @ X23_v6+18]
							if ((nint)0 < (nint)1)
							{
								goto IL_0388;
							}
							// not recovered: Unmanaged memory load: [v108 @ X23_v6+18]
							object obj18 = 0 & 0xFFFFFFFFL;
							// not recovered: Unmanaged memory load: [v325 @ X8_v16+10]
							object obj19 = (nint)0 + (nint)32;
							object obj20 = 0;
							while (true)
							{
								bool flag8 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj20) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj18);
								object obj21 = !flag8;
								if (obj21 != null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v66 @ X25_v7+v69 @ X24_v9*8]
								bool flag9 = text.Contains((string)0);
								bool flag10 = !flag9;
								object obj22 = !flag10;
								if (obj22 == null)
								{
									if (text2 == null)
									{
										goto IL_05c5;
									}
									// not recovered: Unmanaged memory load: [v66 @ X25_v7+v69 @ X24_v9*8]
									bool flag11 = text2.Contains((string)0);
									bool flag12 = !flag11;
									object obj23 = !flag12;
									if (obj23 == null)
									{
										// not recovered: Unmanaged memory load: [v108 @ X23_v6+18]
										obj18 = 0;
										obj20++;
										object obj24 = obj20;
										// not recovered: Unmanaged memory load: [v108 @ X23_v6+18]
										if ((nint)obj24 < 0)
										{
											continue;
										}
										goto IL_0388;
									}
								}
								goto IL_05a9;
							}
							goto IL_05d3;
						}
					}
					goto IL_05c5;
				}
			}
		}
		goto IL_05a9;
		IL_05c5:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05d3;
		IL_0388:
		object obj25 = obj2;
		// not recovered: Unmanaged memory load: [v385 @ X8_v19+98]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [v326 @ X8_v20+18]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [v326 @ X8_v20+18]
		if ((nint)0 == 0)
		{
			goto IL_05c5;
		}
		// not recovered: Unmanaged memory load: [v133 @ X22_v8+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v133 @ X22_v8+18]
			object obj28 = 0 & 0xFFFFFFFFL;
			// not recovered: Unmanaged memory load: [v326 @ X8_v20+18]
			object obj29 = (nint)0 + (nint)32;
			object obj30 = 0;
			while (true)
			{
				bool flag13 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj30) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj28);
				object obj31 = !flag13;
				if (obj31 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v70 @ X24_v7+v109 @ X23_v8*8]
				bool flag14 = text == (string)0;
				bool flag15 = !flag14;
				object obj32 = !flag15;
				if (obj32 == null)
				{
					// not recovered: Unmanaged memory load: [v70 @ X24_v7+v109 @ X23_v8*8]
					bool flag16 = text2 == (string)0;
					bool flag17 = !flag16;
					object obj33 = !flag17;
					if (obj33 == null)
					{
						// not recovered: Unmanaged memory load: [v70 @ X24_v7+v109 @ X23_v8*8]
						bool flag18 = text.EndsWith((string)0);
						bool flag19 = !flag18;
						object obj34 = !flag19;
						if (obj34 == null)
						{
							if (text2 == null)
							{
								goto IL_05c5;
							}
							// not recovered: Unmanaged memory load: [v70 @ X24_v7+v109 @ X23_v8*8]
							bool flag20 = text2.EndsWith((string)0);
							bool flag21 = !flag20;
							object obj35 = !flag21;
							if (obj35 == null)
							{
								// not recovered: Unmanaged memory load: [v133 @ X22_v8+18]
								obj28 = 0;
								obj30++;
								object obj36 = obj30;
								// not recovered: Unmanaged memory load: [v133 @ X22_v8+18]
								if ((nint)obj36 >= 0)
								{
									return true;
								}
								continue;
							}
						}
					}
				}
				goto IL_05a9;
			}
			goto IL_05d3;
		}
		return true;
		IL_05d3:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_05a9:
		return false;
	}

	[Token(Token = "0x6000475")]
	[Address(RVA = "0x1AAA618", Offset = "0x1AA6618", Length = "0xEC")]
	public static string _0024VwiRLO(string _1)
	{
		bool flag = string.IsNullOrEmpty(_1);
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			if (_1 == null)
			{
				return (string)(object)new NullReferenceException();
			}
			if (_1._stringLength >= 1)
			{
				object obj2 = 17;
				int num = 0;
				do
				{
					char c = _1[num];
					object obj3 = obj2 << 5;
					num++;
					object obj4 = obj3 - obj2;
					obj2 = obj4 + c;
				}
				while (num < _1._stringLength);
			}
		}
		// not recovered: Unmanaged memory load: [3CD99D0]
		object obj5 = 0;
		int num2 = default;
		string text = num2.ToString();
		return (string)obj5 + text;
	}

	[Token(Token = "0x6000476")]
	[Address(RVA = "0x1AAA0DC", Offset = "0x1AA60DC", Length = "0x88")]
	public static string _0024uYBCaN(string _1, string _2)
	{
		string text = _0024bENowp(_1);
		if (_0024szMEvd(text))
		{
			return text;
		}
		return _0024VwiRLO(_2);
	}

	[Token(Token = "0x6000477")]
	[Address(RVA = "0x1AAA704", Offset = "0x1AA6704", Length = "0xC7C")]
	static _0024JiuSZU()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD9B58]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v117 @ X20_v4-8]
			object obj5 = 0 & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD9A38]
				object obj6 = 0;
				object obj7 = obj4 + 40;
				obj7 = obj6;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v655 @ X20_v6-10]
				bool flag = (nint)0 < (nint)2;
				object obj8 = !flag;
				// not recovered: Unmanaged memory load: [v655 @ X20_v6-10]
				object obj9 = -2;
				bool flag2 = obj9 == null;
				object obj10 = ~obj8;
				object obj11 = obj10 | flag2;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CD9AD8]
					object obj12 = 0;
					object obj13 = obj4 + 48;
					obj13 = obj12;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v656 @ X20_v8-18]
					object obj14 = 0 & 0xFFFFFFFCL;
					if (obj14 != null)
					{
						// not recovered: Unmanaged memory load: [3CD9AC8]
						object obj15 = 0;
						object obj16 = obj4 + 56;
						obj16 = obj15;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v657 @ X20_v10-20]
						bool flag3 = (nint)0 < (nint)4;
						object obj17 = !flag3;
						// not recovered: Unmanaged memory load: [v657 @ X20_v10-20]
						object obj18 = -4;
						bool flag4 = obj18 == null;
						object obj19 = ~obj17;
						object obj20 = obj19 | flag4;
						if (obj20 == null)
						{
							// not recovered: Unmanaged memory load: [3CD9B90]
							object obj21 = 0;
							object obj22 = obj4 + 64;
							obj22 = obj21;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v658 @ X20_v12-28]
							bool flag5 = (nint)0 < (nint)5;
							object obj23 = !flag5;
							// not recovered: Unmanaged memory load: [v658 @ X20_v12-28]
							object obj24 = -5;
							bool flag6 = obj24 == null;
							object obj25 = ~obj23;
							object obj26 = obj25 | flag6;
							if (obj26 == null)
							{
								// not recovered: Unmanaged memory load: [3CD9BC0]
								object obj27 = 0;
								object obj28 = obj4 + 72;
								obj28 = obj27;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v659 @ X20_v14-30]
								bool flag7 = (nint)0 < (nint)6;
								object obj29 = !flag7;
								// not recovered: Unmanaged memory load: [v659 @ X20_v14-30]
								object obj30 = -6;
								bool flag8 = obj30 == null;
								object obj31 = ~obj29;
								object obj32 = obj31 | flag8;
								if (obj32 == null)
								{
									// not recovered: Unmanaged memory load: [3CD9BA8]
									object obj33 = 0;
									object obj34 = obj4 + 80;
									obj34 = obj33;
									// not recovered: Method not found @1833880
									// not recovered: Unmanaged memory load: [v660 @ X20_v16-38]
									object obj35 = 0 & 0xFFFFFFF8L;
									if (obj35 != null)
									{
										// not recovered: Unmanaged memory load: [3CD9A88]
										object obj36 = 0;
										object obj37 = obj4 + 88;
										obj37 = obj36;
										// not recovered: Method not found @1833880
										// not recovered: Unmanaged memory load: [v661 @ X20_v18-40]
										bool flag9 = (nint)0 < (nint)8;
										object obj38 = !flag9;
										// not recovered: Unmanaged memory load: [v661 @ X20_v18-40]
										object obj39 = -8;
										bool flag10 = obj39 == null;
										object obj40 = ~obj38;
										object obj41 = obj40 | flag10;
										if (obj41 == null)
										{
											// not recovered: Unmanaged memory load: [3CD9B40]
											object obj42 = 0;
											object obj43 = obj4 + 96;
											obj43 = obj42;
											// not recovered: Method not found @1833880
											// not recovered: Unmanaged memory load: [v662 @ X20_v20-48]
											bool flag11 = (nint)0 < (nint)9;
											object obj44 = !flag11;
											// not recovered: Unmanaged memory load: [v662 @ X20_v20-48]
											object obj45 = -9;
											bool flag12 = obj45 == null;
											object obj46 = ~obj44;
											object obj47 = obj46 | flag12;
											if (obj47 == null)
											{
												// not recovered: Unmanaged memory load: [3CD9B38]
												object obj48 = 0;
												object obj49 = obj4 + 104;
												obj49 = obj48;
												// not recovered: Method not found @1833880
												// not recovered: Unmanaged memory load: [v663 @ X20_v22-50]
												bool flag13 = (nint)0 < (nint)10;
												object obj50 = !flag13;
												// not recovered: Unmanaged memory load: [v663 @ X20_v22-50]
												object obj51 = -10;
												bool flag14 = obj51 == null;
												object obj52 = ~obj50;
												object obj53 = obj52 | flag14;
												if (obj53 == null)
												{
													// not recovered: Unmanaged memory load: [3CD9B48]
													object obj54 = 0;
													object obj55 = obj4 + 112;
													obj55 = obj54;
													// not recovered: Method not found @1833880
													// not recovered: Unmanaged memory load: [v664 @ X20_v24-58]
													bool flag15 = (nint)0 < (nint)11;
													object obj56 = !flag15;
													// not recovered: Unmanaged memory load: [v664 @ X20_v24-58]
													object obj57 = -11;
													bool flag16 = obj57 == null;
													object obj58 = ~obj56;
													object obj59 = obj58 | flag16;
													if (obj59 == null)
													{
														// not recovered: Unmanaged memory load: [3CD9B28]
														object obj60 = 0;
														object obj61 = obj4 + 120;
														obj61 = obj60;
														// not recovered: Method not found @1833880
														// not recovered: Unmanaged memory load: [v665 @ X20_v26-60]
														bool flag17 = (nint)0 < (nint)12;
														object obj62 = !flag17;
														// not recovered: Unmanaged memory load: [v665 @ X20_v26-60]
														object obj63 = -12;
														bool flag18 = obj63 == null;
														object obj64 = ~obj62;
														object obj65 = obj64 | flag18;
														if (obj65 == null)
														{
															// not recovered: Unmanaged memory load: [3CD9B68]
															object obj66 = 0;
															object obj67 = obj4 + 128;
															obj67 = obj66;
															// not recovered: Method not found @1833880
															// not recovered: Unmanaged memory load: [v666 @ X20_v28-68]
															bool flag19 = (nint)0 < (nint)13;
															object obj68 = !flag19;
															// not recovered: Unmanaged memory load: [v666 @ X20_v28-68]
															object obj69 = -13;
															bool flag20 = obj69 == null;
															object obj70 = ~obj68;
															object obj71 = obj70 | flag20;
															if (obj71 == null)
															{
																// not recovered: Unmanaged memory load: [3CD9C08]
																object obj72 = 0;
																object obj73 = obj4 + 136;
																obj73 = obj72;
																// not recovered: Method not found @1833880
																// not recovered: Unmanaged memory load: [v667 @ X20_v30-70]
																bool flag21 = (nint)0 < (nint)14;
																object obj74 = !flag21;
																// not recovered: Unmanaged memory load: [v667 @ X20_v30-70]
																object obj75 = -14;
																bool flag22 = obj75 == null;
																object obj76 = ~obj74;
																object obj77 = obj76 | flag22;
																if (obj77 == null)
																{
																	// not recovered: Unmanaged memory load: [3CD9AA0]
																	object obj78 = 0;
																	object obj79 = obj4 + 144;
																	obj79 = obj78;
																	// not recovered: Method not found @1833880
																	// not recovered: Unmanaged memory load: [v668 @ X20_v32-78]
																	object obj80 = 0 & 0xFFFFFFF0L;
																	if (obj80 != null)
																	{
																		// not recovered: Unmanaged memory load: [3CD9A70]
																		object obj81 = 0;
																		object obj82 = obj4 + 152;
																		obj82 = obj81;
																		// not recovered: Method not found @1833880
																		// not recovered: Unmanaged memory load: [v669 @ X20_v34-80]
																		bool flag23 = (nint)0 < (nint)16;
																		object obj83 = !flag23;
																		// not recovered: Unmanaged memory load: [v669 @ X20_v34-80]
																		object obj84 = -16;
																		bool flag24 = obj84 == null;
																		object obj85 = ~obj83;
																		object obj86 = obj85 | flag24;
																		if (obj86 == null)
																		{
																			// not recovered: Unmanaged memory load: [3CD9B98]
																			object obj87 = 0;
																			object obj88 = obj4 + 160;
																			obj88 = obj87;
																			// not recovered: Method not found @1833880
																			// not recovered: Unmanaged memory load: [v670 @ X20_v36-88]
																			bool flag25 = (nint)0 < (nint)17;
																			object obj89 = !flag25;
																			// not recovered: Unmanaged memory load: [v670 @ X20_v36-88]
																			object obj90 = -17;
																			bool flag26 = obj90 == null;
																			object obj91 = ~obj89;
																			object obj92 = obj91 | flag26;
																			if (obj92 == null)
																			{
																				// not recovered: Unmanaged memory load: [3CD9AB8]
																				object obj93 = 0;
																				object obj94 = obj4 + 168;
																				obj94 = obj93;
																				// not recovered: Method not found @1833880
																				// not recovered: Unmanaged memory load: [v671 @ X20_v38-90]
																				bool flag27 = (nint)0 < (nint)18;
																				object obj95 = !flag27;
																				// not recovered: Unmanaged memory load: [v671 @ X20_v38-90]
																				object obj96 = -18;
																				bool flag28 = obj96 == null;
																				object obj97 = ~obj95;
																				object obj98 = obj97 | flag28;
																				if (obj98 == null)
																				{
																					// not recovered: Unmanaged memory load: [3CD9A90]
																					object obj99 = 0;
																					object obj100 = obj4 + 176;
																					obj100 = obj99;
																					// not recovered: Method not found @1833880
																					// not recovered: Unmanaged memory load: [v672 @ X20_v40-98]
																					bool flag29 = (nint)0 < (nint)19;
																					object obj101 = !flag29;
																					// not recovered: Unmanaged memory load: [v672 @ X20_v40-98]
																					object obj102 = -19;
																					bool flag30 = obj102 == null;
																					object obj103 = ~obj101;
																					object obj104 = obj103 | flag30;
																					if (obj104 == null)
																					{
																						// not recovered: Unmanaged memory load: [3CD9BE8]
																						object obj105 = 0;
																						object obj106 = obj4 + 184;
																						obj106 = obj105;
																						// not recovered: Method not found @1833880
																						// not recovered: Unmanaged memory load: [v673 @ X20_v42-A0]
																						bool flag31 = (nint)0 < (nint)20;
																						object obj107 = !flag31;
																						// not recovered: Unmanaged memory load: [v673 @ X20_v42-A0]
																						object obj108 = -20;
																						bool flag32 = obj108 == null;
																						object obj109 = ~obj107;
																						object obj110 = obj109 | flag32;
																						if (obj110 == null)
																						{
																							// not recovered: Unmanaged memory load: [3CD9AB0]
																							object obj111 = 0;
																							object obj112 = obj4 + 192;
																							obj112 = obj111;
																							// not recovered: Method not found @1833880
																							// not recovered: Unmanaged memory load: [v674 @ X20_v44-A8]
																							bool flag33 = (nint)0 < (nint)21;
																							object obj113 = !flag33;
																							// not recovered: Unmanaged memory load: [v674 @ X20_v44-A8]
																							object obj114 = -21;
																							bool flag34 = obj114 == null;
																							object obj115 = ~obj113;
																							object obj116 = obj115 | flag34;
																							if (obj116 == null)
																							{
																								// not recovered: Unmanaged memory load: [3CD9A80]
																								object obj117 = 0;
																								object obj118 = obj4 + 200;
																								obj118 = obj117;
																								// not recovered: Method not found @1833880
																								// not recovered: Unmanaged memory load: [v675 @ X20_v46-B0]
																								bool flag35 = (nint)0 < (nint)22;
																								object obj119 = !flag35;
																								// not recovered: Unmanaged memory load: [v675 @ X20_v46-B0]
																								object obj120 = -22;
																								bool flag36 = obj120 == null;
																								object obj121 = ~obj119;
																								object obj122 = obj121 | flag36;
																								if (obj122 == null)
																								{
																									// not recovered: Unmanaged memory load: [3CD9AF8]
																									object obj123 = 0;
																									object obj124 = obj4 + 208;
																									obj124 = obj123;
																									// not recovered: Method not found @1833880
																									// not recovered: Unmanaged memory load: [v676 @ X20_v48-B8]
																									bool flag37 = (nint)0 < (nint)23;
																									object obj125 = !flag37;
																									// not recovered: Unmanaged memory load: [v676 @ X20_v48-B8]
																									object obj126 = -23;
																									bool flag38 = obj126 == null;
																									object obj127 = ~obj125;
																									object obj128 = obj127 | flag38;
																									if (obj128 == null)
																									{
																										// not recovered: Unmanaged memory load: [3CD9AA8]
																										object obj129 = 0;
																										object obj130 = obj4 + 216;
																										obj130 = obj129;
																										// not recovered: Method not found @1833880
																										// not recovered: Unmanaged memory load: [v677 @ X20_v50-C0]
																										bool flag39 = (nint)0 < (nint)24;
																										object obj131 = !flag39;
																										// not recovered: Unmanaged memory load: [v677 @ X20_v50-C0]
																										object obj132 = -24;
																										bool flag40 = obj132 == null;
																										object obj133 = ~obj131;
																										object obj134 = obj133 | flag40;
																										if (obj134 == null)
																										{
																											// not recovered: Unmanaged memory load: [3CD9B30]
																											object obj135 = 0;
																											object obj136 = obj4 + 224;
																											obj136 = obj135;
																											// not recovered: Method not found @1833880
																											// not recovered: Unmanaged memory load: [v678 @ X20_v52-C8]
																											bool flag41 = (nint)0 < (nint)25;
																											object obj137 = !flag41;
																											// not recovered: Unmanaged memory load: [v678 @ X20_v52-C8]
																											object obj138 = -25;
																											bool flag42 = obj138 == null;
																											object obj139 = ~obj137;
																											object obj140 = obj139 | flag42;
																											if (obj140 == null)
																											{
																												// not recovered: Unmanaged memory load: [3CD9BD8]
																												object obj141 = 0;
																												object obj142 = obj4 + 232;
																												obj142 = obj141;
																												// not recovered: Method not found @1833880
																												// not recovered: Unmanaged memory load: [v679 @ X20_v54-D0]
																												bool flag43 = (nint)0 < (nint)26;
																												object obj143 = !flag43;
																												// not recovered: Unmanaged memory load: [v679 @ X20_v54-D0]
																												object obj144 = -26;
																												bool flag44 = obj144 == null;
																												object obj145 = ~obj143;
																												object obj146 = obj145 | flag44;
																												if (obj146 == null)
																												{
																													// not recovered: Unmanaged memory load: [3CD9A78]
																													object obj147 = 0;
																													object obj148 = obj4 + 240;
																													obj148 = obj147;
																													// not recovered: Method not found @1833880
																													// not recovered: Unmanaged memory load: [v680 @ X20_v56-D8]
																													bool flag45 = (nint)0 < (nint)27;
																													object obj149 = !flag45;
																													// not recovered: Unmanaged memory load: [v680 @ X20_v56-D8]
																													object obj150 = -27;
																													bool flag46 = obj150 == null;
																													object obj151 = ~obj149;
																													object obj152 = obj151 | flag46;
																													if (obj152 == null)
																													{
																														// not recovered: Unmanaged memory load: [3CD9AE8]
																														object obj153 = 0;
																														object obj154 = obj4 + 248;
																														obj154 = obj153;
																														// not recovered: Method not found @1833880
																														// not recovered: Unmanaged memory load: [v97 @ X20_v58-E0]
																														bool flag47 = (nint)0 < (nint)28;
																														object obj155 = !flag47;
																														// not recovered: Unmanaged memory load: [v97 @ X20_v58-E0]
																														object obj156 = -28;
																														bool flag48 = obj156 == null;
																														object obj157 = ~obj155;
																														object obj158 = obj157 | flag48;
																														if (obj158 == null)
																														{
																															object obj159 = obj4 + 256;
																															// not recovered: Unmanaged memory load: [3CD9B50]
																															object obj160 = 0;
																															// not recovered: Method not found @1833880
																															// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																															bool flag49 = (nint)0 < (nint)29;
																															object obj161 = !flag49;
																															// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																															object obj162 = -29;
																															bool flag50 = obj162 == null;
																															object obj163 = ~obj161;
																															object obj164 = obj163 | flag50;
																															if (obj164 == null)
																															{
																																object obj165 = obj4 + 264;
																																// not recovered: Unmanaged memory load: [3CD9BD0]
																																object obj166 = 0;
																																// not recovered: Method not found @1833880
																																// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																bool flag51 = (nint)0 < (nint)30;
																																object obj167 = !flag51;
																																// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																object obj168 = -30;
																																bool flag52 = obj168 == null;
																																object obj169 = ~obj167;
																																object obj170 = obj169 | flag52;
																																if (obj170 == null)
																																{
																																	object obj171 = obj4 + 272;
																																	// not recovered: Unmanaged memory load: [3CD9B80]
																																	object obj172 = 0;
																																	// not recovered: Method not found @1833880
																																	// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																	object obj173 = 0 & 0xFFFFFFE0L;
																																	if (obj173 != null)
																																	{
																																		object obj174 = obj4 + 280;
																																		// not recovered: Unmanaged memory load: [3CD9B60]
																																		object obj175 = 0;
																																		// not recovered: Method not found @1833880
																																		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																		bool flag53 = (nint)0 < (nint)32;
																																		object obj176 = !flag53;
																																		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																		object obj177 = -32;
																																		bool flag54 = obj177 == null;
																																		object obj178 = ~obj176;
																																		object obj179 = obj178 | flag54;
																																		if (obj179 == null)
																																		{
																																			object obj180 = obj4 + 288;
																																			// not recovered: Unmanaged memory load: [3CD9A60]
																																			object obj181 = 0;
																																			// not recovered: Method not found @1833880
																																			// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																			bool flag55 = (nint)0 < (nint)33;
																																			object obj182 = !flag55;
																																			// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																			object obj183 = -33;
																																			bool flag56 = obj183 == null;
																																			object obj184 = ~obj182;
																																			object obj185 = obj184 | flag56;
																																			if (obj185 == null)
																																			{
																																				object obj186 = obj4 + 296;
																																				// not recovered: Unmanaged memory load: [3CD9B20]
																																				object obj187 = 0;
																																				// not recovered: Method not found @1833880
																																				// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																				bool flag57 = (nint)0 < (nint)34;
																																				object obj188 = !flag57;
																																				// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																				object obj189 = -34;
																																				bool flag58 = obj189 == null;
																																				object obj190 = ~obj188;
																																				object obj191 = obj190 | flag58;
																																				if (obj191 == null)
																																				{
																																					object obj192 = obj4 + 304;
																																					// not recovered: Unmanaged memory load: [3CD9BB8]
																																					object obj193 = 0;
																																					// not recovered: Method not found @1833880
																																					// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																					bool flag59 = (nint)0 < (nint)35;
																																					object obj194 = !flag59;
																																					// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																					object obj195 = -35;
																																					bool flag60 = obj195 == null;
																																					object obj196 = ~obj194;
																																					object obj197 = obj196 | flag60;
																																					if (obj197 == null)
																																					{
																																						object obj198 = obj4 + 312;
																																						// not recovered: Unmanaged memory load: [3CD9BF8]
																																						object obj199 = 0;
																																						// not recovered: Method not found @1833880
																																						// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																						bool flag61 = (nint)0 < (nint)36;
																																						object obj200 = !flag61;
																																						// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																						object obj201 = -36;
																																						bool flag62 = obj201 == null;
																																						object obj202 = ~obj200;
																																						object obj203 = obj202 | flag62;
																																						if (obj203 == null)
																																						{
																																							object obj204 = obj4 + 320;
																																							// not recovered: Unmanaged memory load: [3CD9A98]
																																							object obj205 = 0;
																																							// not recovered: Method not found @1833880
																																							// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																							bool flag63 = (nint)0 < (nint)37;
																																							object obj206 = !flag63;
																																							// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																							object obj207 = -37;
																																							bool flag64 = obj207 == null;
																																							object obj208 = ~obj206;
																																							object obj209 = obj208 | flag64;
																																							if (obj209 == null)
																																							{
																																								object obj210 = obj4 + 328;
																																								// not recovered: Unmanaged memory load: [3CD9AD0]
																																								object obj211 = 0;
																																								// not recovered: Method not found @1833880
																																								// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																								bool flag65 = (nint)0 < (nint)38;
																																								object obj212 = !flag65;
																																								// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																								object obj213 = -38;
																																								bool flag66 = obj213 == null;
																																								object obj214 = ~obj212;
																																								object obj215 = obj214 | flag66;
																																								if (obj215 == null)
																																								{
																																									object obj216 = obj4 + 336;
																																									// not recovered: Unmanaged memory load: [3CD9A30]
																																									object obj217 = 0;
																																									// not recovered: Method not found @1833880
																																									// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																									bool flag67 = (nint)0 < (nint)39;
																																									object obj218 = !flag67;
																																									// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																									object obj219 = -39;
																																									bool flag68 = obj219 == null;
																																									object obj220 = ~obj218;
																																									object obj221 = obj220 | flag68;
																																									if (obj221 == null)
																																									{
																																										object obj222 = obj4 + 344;
																																										// not recovered: Unmanaged memory load: [3CD9B88]
																																										object obj223 = 0;
																																										// not recovered: Method not found @1833880
																																										// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																										bool flag69 = (nint)0 < (nint)40;
																																										object obj224 = !flag69;
																																										// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																										object obj225 = -40;
																																										bool flag70 = obj225 == null;
																																										object obj226 = ~obj224;
																																										object obj227 = obj226 | flag70;
																																										if (obj227 == null)
																																										{
																																											object obj228 = obj4 + 352;
																																											// not recovered: Unmanaged memory load: [3CD9B10]
																																											object obj229 = 0;
																																											// not recovered: Method not found @1833880
																																											// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																											bool flag71 = (nint)0 < (nint)41;
																																											object obj230 = !flag71;
																																											// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																											object obj231 = -41;
																																											bool flag72 = obj231 == null;
																																											object obj232 = ~obj230;
																																											object obj233 = obj232 | flag72;
																																											if (obj233 == null)
																																											{
																																												object obj234 = obj4 + 360;
																																												// not recovered: Unmanaged memory load: [3CD9C00]
																																												object obj235 = 0;
																																												// not recovered: Method not found @1833880
																																												// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																												bool flag73 = (nint)0 < (nint)42;
																																												object obj236 = !flag73;
																																												// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																												object obj237 = -42;
																																												bool flag74 = obj237 == null;
																																												object obj238 = ~obj236;
																																												object obj239 = obj238 | flag74;
																																												if (obj239 == null)
																																												{
																																													object obj240 = obj4 + 368;
																																													// not recovered: Unmanaged memory load: [3CD9B70]
																																													object obj241 = 0;
																																													// not recovered: Method not found @1833880
																																													// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																													bool flag75 = (nint)0 < (nint)43;
																																													object obj242 = !flag75;
																																													// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																													object obj243 = -43;
																																													bool flag76 = obj243 == null;
																																													object obj244 = ~obj242;
																																													object obj245 = obj244 | flag76;
																																													if (obj245 == null)
																																													{
																																														object obj246 = obj4 + 376;
																																														// not recovered: Unmanaged memory load: [3CD9BC8]
																																														object obj247 = 0;
																																														// not recovered: Method not found @1833880
																																														// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																														bool flag77 = (nint)0 < (nint)44;
																																														object obj248 = !flag77;
																																														// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																														object obj249 = -44;
																																														bool flag78 = obj249 == null;
																																														object obj250 = ~obj248;
																																														object obj251 = obj250 | flag78;
																																														if (obj251 == null)
																																														{
																																															object obj252 = obj4 + 384;
																																															// not recovered: Unmanaged memory load: [3CD9AE0]
																																															object obj253 = 0;
																																															// not recovered: Method not found @1833880
																																															// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																															bool flag79 = (nint)0 < (nint)45;
																																															object obj254 = !flag79;
																																															// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																															object obj255 = -45;
																																															bool flag80 = obj255 == null;
																																															object obj256 = ~obj254;
																																															object obj257 = obj256 | flag80;
																																															if (obj257 == null)
																																															{
																																																object obj258 = obj4 + 392;
																																																// not recovered: Unmanaged memory load: [3CD9BA0]
																																																object obj259 = 0;
																																																// not recovered: Method not found @1833880
																																																// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																bool flag81 = (nint)0 < (nint)46;
																																																object obj260 = !flag81;
																																																// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																object obj261 = -46;
																																																bool flag82 = obj261 == null;
																																																object obj262 = ~obj260;
																																																object obj263 = obj262 | flag82;
																																																if (obj263 == null)
																																																{
																																																	object obj264 = obj4 + 400;
																																																	// not recovered: Unmanaged memory load: [3CD9B78]
																																																	object obj265 = 0;
																																																	// not recovered: Method not found @1833880
																																																	// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																	bool flag83 = (nint)0 < (nint)47;
																																																	object obj266 = !flag83;
																																																	// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																	object obj267 = -47;
																																																	bool flag84 = obj267 == null;
																																																	object obj268 = ~obj266;
																																																	object obj269 = obj268 | flag84;
																																																	if (obj269 == null)
																																																	{
																																																		object obj270 = obj4 + 408;
																																																		// not recovered: Unmanaged memory load: [3CD9A50]
																																																		object obj271 = 0;
																																																		// not recovered: Method not found @1833880
																																																		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																		bool flag85 = (nint)0 < (nint)48;
																																																		object obj272 = !flag85;
																																																		// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																		object obj273 = -48;
																																																		bool flag86 = obj273 == null;
																																																		object obj274 = ~obj272;
																																																		object obj275 = obj274 | flag86;
																																																		if (obj275 == null)
																																																		{
																																																			object obj276 = obj4 + 416;
																																																			// not recovered: Unmanaged memory load: [3CD9B00]
																																																			object obj277 = 0;
																																																			// not recovered: Method not found @1833880
																																																			// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																			bool flag87 = (nint)0 < (nint)49;
																																																			object obj278 = !flag87;
																																																			// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																			object obj279 = -49;
																																																			bool flag88 = obj279 == null;
																																																			object obj280 = ~obj278;
																																																			object obj281 = obj280 | flag88;
																																																			if (obj281 == null)
																																																			{
																																																				object obj282 = obj4 + 424;
																																																				// not recovered: Unmanaged memory load: [3CD9BF0]
																																																				object obj283 = 0;
																																																				// not recovered: Method not found @1833880
																																																				// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																				bool flag89 = (nint)0 < (nint)50;
																																																				object obj284 = !flag89;
																																																				// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																				object obj285 = -50;
																																																				bool flag90 = obj285 == null;
																																																				object obj286 = ~obj284;
																																																				object obj287 = obj286 | flag90;
																																																				if (obj287 == null)
																																																				{
																																																					object obj288 = obj4 + 432;
																																																					// not recovered: Unmanaged memory load: [3CD9A40]
																																																					object obj289 = 0;
																																																					// not recovered: Method not found @1833880
																																																					// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																					bool flag91 = (nint)0 < (nint)51;
																																																					object obj290 = !flag91;
																																																					// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																					object obj291 = -51;
																																																					bool flag92 = obj291 == null;
																																																					object obj292 = ~obj290;
																																																					object obj293 = obj292 | flag92;
																																																					if (obj293 == null)
																																																					{
																																																						object obj294 = obj4 + 440;
																																																						// not recovered: Unmanaged memory load: [3CD9BE0]
																																																						object obj295 = 0;
																																																						// not recovered: Method not found @1833880
																																																						// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																						bool flag93 = (nint)0 < (nint)52;
																																																						object obj296 = !flag93;
																																																						// not recovered: Unmanaged memory load: [v42 @ X0_v3+18]
																																																						object obj297 = -52;
																																																						bool flag94 = obj297 == null;
																																																						object obj298 = ~obj296;
																																																						object obj299 = obj298 | flag94;
																																																						if (obj299 == null)
																																																						{
																																																							object obj300 = obj4 + 448;
																																																							// not recovered: Unmanaged memory load: [3CD9AF0]
																																																							object obj301 = 0;
																																																							// not recovered: Unmanaged memory load: [3CD7FF8]
																																																							object obj302 = 0;
																																																							// not recovered: Method not found @1833880
																																																							object obj303 = obj302;
																																																							// not recovered: Unmanaged memory load: [v1295 @ X8_v164+98]
																																																							object obj304 = 0;
																																																							obj304 = obj4;
																																																							object obj305 = obj302;
																																																							// not recovered: Method not found @1833880
																																																							// not recovered: Unknown call target operand: "SzArrayNew"
																																																							// not recovered: Unmanaged memory load: [v100 @ X0_v117+18]
																																																							if ((nint)0 != 0)
																																																							{
																																																								// not recovered: Unmanaged memory load: [3CD9BB0]
																																																								object obj306 = 0;
																																																								object obj308 = default;
																																																								object obj307 = obj308 + 32;
																																																								obj307 = obj306;
																																																								// not recovered: Method not found @1833880
																																																								// not recovered: Unmanaged memory load: [v681 @ X20_v60-8]
																																																								object obj309 = 0 & 0xFFFFFFFEL;
																																																								if (obj309 != null)
																																																								{
																																																									// not recovered: Unmanaged memory load: [3CD9A48]
																																																									object obj310 = 0;
																																																									object obj311 = obj308 + 40;
																																																									obj311 = obj310;
																																																									// not recovered: Method not found @1833880
																																																									// not recovered: Unmanaged memory load: [v682 @ X20_v62-10]
																																																									bool flag95 = (nint)0 < (nint)2;
																																																									object obj312 = !flag95;
																																																									// not recovered: Unmanaged memory load: [v682 @ X20_v62-10]
																																																									object obj313 = -2;
																																																									bool flag96 = obj313 == null;
																																																									object obj314 = ~obj312;
																																																									object obj315 = obj314 | flag96;
																																																									if (obj315 == null)
																																																									{
																																																										// not recovered: Unmanaged memory load: [3CD9A58]
																																																										object obj316 = 0;
																																																										object obj317 = obj308 + 48;
																																																										obj317 = obj316;
																																																										// not recovered: Method not found @1833880
																																																										// not recovered: Unmanaged memory load: [v683 @ X20_v64-18]
																																																										object obj318 = 0 & 0xFFFFFFFCL;
																																																										if (obj318 != null)
																																																										{
																																																											// not recovered: Unmanaged memory load: [3CD9A68]
																																																											object obj319 = 0;
																																																											object obj320 = obj308 + 56;
																																																											obj320 = obj319;
																																																											// not recovered: Method not found @1833880
																																																											// not recovered: Unmanaged memory load: [v684 @ X20_v66-20]
																																																											bool flag97 = (nint)0 < (nint)4;
																																																											object obj321 = !flag97;
																																																											// not recovered: Unmanaged memory load: [v684 @ X20_v66-20]
																																																											object obj322 = -4;
																																																											bool flag98 = obj322 == null;
																																																											object obj323 = ~obj321;
																																																											object obj324 = obj323 | flag98;
																																																											if (obj324 == null)
																																																											{
																																																												// not recovered: Unmanaged memory load: [3CD9AC0]
																																																												object obj325 = 0;
																																																												object obj326 = obj308 + 64;
																																																												obj326 = obj325;
																																																												// not recovered: Method not found @1833880
																																																												// not recovered: Unmanaged memory load: [v685 @ X20_v68-28]
																																																												bool flag99 = (nint)0 < (nint)5;
																																																												object obj327 = !flag99;
																																																												// not recovered: Unmanaged memory load: [v685 @ X20_v68-28]
																																																												object obj328 = -5;
																																																												bool flag100 = obj328 == null;
																																																												object obj329 = ~obj327;
																																																												object obj330 = obj329 | flag100;
																																																												if (obj330 == null)
																																																												{
																																																													// not recovered: Unmanaged memory load: [3CD9B18]
																																																													object obj331 = 0;
																																																													object obj332 = obj308 + 72;
																																																													obj332 = obj331;
																																																													// not recovered: Method not found @1833880
																																																													// not recovered: Unmanaged memory load: [v686 @ X20_v70-30]
																																																													bool flag101 = (nint)0 < (nint)6;
																																																													object obj333 = !flag101;
																																																													// not recovered: Unmanaged memory load: [v686 @ X20_v70-30]
																																																													object obj334 = -6;
																																																													bool flag102 = obj334 == null;
																																																													object obj335 = ~obj333;
																																																													object obj336 = obj335 | flag102;
																																																													if (obj336 == null)
																																																													{
																																																														// not recovered: Unmanaged memory load: [3CD9B08]
																																																														object obj337 = 0;
																																																														object obj338 = obj308 + 80;
																																																														obj338 = obj337;
																																																														// not recovered: Method not found @1833880
																																																														object obj339 = obj302;
																																																														// not recovered: Unmanaged memory load: [v1339 @ X8_v188+98]
																																																														object obj340 = 0;
																																																														// not recovered: Unmanaged memory load: [v1339 @ X8_v188+98]
																																																														object obj341 = (nint)0 + (nint)8;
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
