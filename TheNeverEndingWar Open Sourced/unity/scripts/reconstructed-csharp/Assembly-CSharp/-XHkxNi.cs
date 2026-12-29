using System;

[Token(Token = "0x2000101")]
public static class _0024XHkxNi
{
	[Token(Token = "0x40008C7")]
	private static readonly int[] _0024dcsKEQ;

	[Token(Token = "0x40008C8")]
	private static readonly int[] _0024jtxvuA;

	[Token(Token = "0x6000721")]
	[Address(RVA = "0x1AEBE18", Offset = "0x1AE7E18", Length = "0x14C")]
	public static int _0024rrDXSc(float[] _1, int _2, byte[] _3, int _4, ref int _5, ref int _6)
	{
		int num;
		if (_2 >= 1)
		{
			if (_1 != null)
			{
				object obj = 0;
				object obj2 = 0;
				num = 0;
				while (true)
				{
					bool flag = (nint)obj2 < _1.Length;
					object obj3 = !flag;
					if (obj3 == null)
					{
						object obj4 = (object)_1 + obj2;
						bool flag2 = obj == null;
						object obj5 = !flag2;
						if (obj5 == null)
						{
							obj = 1;
						}
						// not recovered: Unmanaged memory load: [v242 @ X8_v8+20]
						int num2 = _0024rUmryt(0f, ref _5, ref _6);
						object obj6 = obj2 + 1;
						int num3;
						if ((nint)obj6 < _2)
						{
							bool flag3 = (nint)obj6 < _1.Length;
							object obj7 = !flag3;
							if (obj7 != null)
							{
								goto IL_0190;
							}
							object obj8 = (object)_1 + obj6;
							// not recovered: Unmanaged memory load: [v291 @ X8_v14+20]
							num3 = _0024rUmryt(0f, ref _5, ref _6);
						}
						else
						{
							num3 = 0;
						}
						if (_3 == null)
						{
							break;
						}
						object obj9 = _4 + num;
						bool flag4 = (nint)obj9 < _3.Length;
						object obj10 = !flag4;
						if (obj10 == null)
						{
							int num4 = num2 | num3;
							object obj11 = (object)_3 + obj9;
							obj2 += 2;
							num++;
							if ((nint)obj2 < _2)
							{
								continue;
							}
							goto IL_0259;
						}
					}
					goto IL_0190;
					IL_0190:
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					break;
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			return (int)ex2;
		}
		num = 0;
		goto IL_0259;
		IL_0259:
		return num;
	}

	[Token(Token = "0x6000722")]
	[Address(RVA = "0x1AEC290", Offset = "0x1AE8290", Length = "0x10C")]
	public static int _0024iKffBU(byte[] _1, int _2, int _3, float[] _4, int _5, int _6)
	{
		if (_3 >= 1)
		{
			if (_1 != null)
			{
				object obj = _4 + 32;
				object obj2 = 0;
				object obj3 = 0;
				int _8 = default;
				int _9 = default;
				while (true)
				{
					object obj4 = _2 + obj3;
					bool flag = (nint)obj4 < _1.Length;
					object obj5 = !flag;
					if (obj5 == null)
					{
						object obj6 = (object)_1 + obj4;
						object obj7 = obj3 & 1;
						bool flag2 = obj7 == null;
						// not recovered: Unmanaged memory load: [v235 @ X8_v8+20]
						int num = (int)((nint)0 >> 4);
						// not recovered: Unmanaged memory load: [v235 @ X8_v8+20]
						int num2 = (int)((nint)0 & (nint)0xF);
						object obj8 = !flag2;
						int _7 = ((obj8 != null) ? num : num2);
						bool flag3 = obj2 == null;
						object obj9 = !flag3;
						if (obj9 == null)
						{
							obj2 = 1;
						}
						int num3 = _0024tPPVDI(_7, ref _8, ref _9);
						if (_4 == null)
						{
							break;
						}
						bool flag4 = (nint)obj3 < _4.Length;
						object obj10 = !flag4;
						if (obj10 == null)
						{
							obj3++;
							if (_3 != (nint)obj3)
							{
								continue;
							}
							goto IL_013e;
						}
					}
					IndexOutOfRangeException ex = new IndexOutOfRangeException();
					break;
				}
			}
			NullReferenceException ex2 = new NullReferenceException();
			return (int)ex2;
		}
		goto IL_013e;
		IL_013e:
		return _3;
	}

	[Token(Token = "0x6000723")]
	[Address(RVA = "0x1AEC058", Offset = "0x1AE8058", Length = "0x238")]
	private static int _0024rUmryt(float _1, ref int _2, ref int _3)
	{
		float num = _1;
		// not recovered: Unmanaged memory load: [A1D8E4]
		float num2 = num * 0f;
		// not recovered: Unmanaged memory load: [3CDA000]
		object obj = 0;
		// not recovered: Method not found @3AE3D50
		double num3;
		float num4;
		float num5 = default;
		if (num2 < 0f)
		{
			if ((double)num2 == -0.5)
			{
				num3 = -1.0;
				num4 = num5;
				goto IL_045d;
			}
			num4 = num2 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if ((double)num2 == 0.5)
			{
				num3 = 1.0;
				num4 = num5;
				goto IL_045d;
			}
			num4 = num2 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_04a7;
		IL_045d:
		double num6 = (double)num4 + num3;
		object obj2 = num4 & 1;
		bool flag = obj2 == null;
		object obj3 = !flag;
		if (obj3 != null)
		{
			num4 = (float)num6;
		}
		goto IL_04a7;
		IL_0433:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
		IL_04a7:
		object obj4 = obj;
		float num7 = num4 - 32767f;
		bool flag2 = num7 < 0f;
		object obj5 = num4 ^ 0x7FFF;
		object obj6 = num4 ^ num7;
		object obj7 = obj5 & obj6;
		bool flag3 = (nint)obj7 < 0;
		bool flag4 = flag2 == flag3;
		object obj8 = !flag4;
		object obj9 = ~obj8;
		float num8 = ((obj9 != null) ? 32767f : num4);
		float num9 = num8 + 32768f;
		bool flag5 = num9 < 0f;
		bool flag6 = num9 == 0f;
		bool flag7 = !flag5;
		object obj10 = !flag6;
		object obj11 = flag7 & obj10;
		object obj12 = ~obj11;
		if (obj12 != null)
		{
			num8 = 4.2949345E+09f;
		}
		float num10 = num8 - (float)_2.m_value;
		float num11 = ((!(num8 < (float)_2.m_value)) ? num10 : (0f - num10));
		// not recovered: Unmanaged memory load: [v199 @ X0_v8+98]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v201 @ X8_v13+8]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v201 @ X8_v13+8]
		if ((nint)0 == 0)
		{
			goto IL_0425;
		}
		int value = _3.m_value;
		// not recovered: Unmanaged memory load: [v202 @ X8_v14+18]
		bool flag8 = (nint)value < (nint)0;
		object obj15 = !flag8;
		if (obj15 == null)
		{
			// not recovered: Unmanaged memory load: [v201 @ X8_v13+8]
			object obj16 = (nint)0 + (nint)_3.m_value;
			object obj17 = num10 >> 28;
			float num12 = num11;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			float num13 = num12 - 0f;
			bool flag9 = num13 < 0f;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj18 = num11 ^ 0;
			object obj19 = num11 ^ num13;
			object obj20 = obj18 & obj19;
			bool flag10 = (nint)obj20 < 0;
			object obj21 = obj17 & 8;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj22 = (nint)0 >> 1;
			bool flag11 = flag9 == flag10;
			object obj23 = !flag11;
			object obj24 = ~obj23;
			object obj25;
			if (obj24 == null)
			{
				obj25 = 0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
				obj25 = 0;
			}
			object obj26 = obj21 | 4;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj27 = (nint)0 >> 2;
			float num14 = num11 - (float)obj25;
			bool flag12 = flag9 == flag10;
			object obj28 = !flag12;
			object obj29 = ~obj28;
			if (obj29 != null)
			{
				obj21 = obj26;
			}
			object obj30 = obj25;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj31 = obj30 + 0;
			float num15 = num14;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			float num16 = num15 - 0f;
			bool flag13 = num16 < 0f;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj32 = num14 ^ 0;
			object obj33 = num14 ^ num16;
			object obj34 = obj32 & obj33;
			bool flag14 = (nint)obj34 < 0;
			bool flag15 = flag13 == flag14;
			object obj35 = !flag15;
			object obj36 = ~obj35;
			object obj37 = ((obj36 != null) ? obj22 : ((object)0));
			object obj38 = obj21 | 2;
			float num17 = num14 - (float)obj37;
			bool flag16 = flag13 == flag14;
			object obj39 = !flag16;
			object obj40 = ~obj39;
			if (obj40 != null)
			{
				obj21 = obj38;
			}
			object obj41 = obj31 + obj37;
			float num18 = num17;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			float num19 = num18 - 0f;
			bool flag17 = num19 < 0f;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj42 = num17 ^ 0;
			object obj43 = num17 ^ num19;
			object obj44 = obj42 & obj43;
			bool flag18 = (nint)obj44 < 0;
			// not recovered: Unmanaged memory load: [v258 @ X8_v17+20]
			object obj45 = ((num17 < 0f) ? ((object)0) : obj27);
			bool flag19 = flag17 == flag18;
			bool flag20 = (nint)obj21 < 8;
			object obj46 = !flag20;
			object obj47 = obj41 + obj45;
			object obj48 = ~obj46;
			if (obj48 == null)
			{
				obj47 = 0 - obj47;
			}
			int num20 = obj47 + _2.m_value;
			object obj49 = num20 - 32767;
			bool flag21 = (nint)obj49 < 0;
			int num21 = num20 ^ 0x7FFF;
			int num22 = num20 ^ obj49;
			int num23 = num21 & num22;
			bool flag22 = num23 < 0;
			bool flag23 = flag21 == flag22;
			object obj50 = !flag23;
			object obj51 = ~obj50;
			if (obj51 != null)
			{
				num20 = 32767;
			}
			object obj52 = num20 + 32768;
			bool flag24 = (nint)obj52 < 0;
			bool flag25 = obj52 == null;
			bool flag26 = !flag24;
			object obj53 = !flag25;
			object obj54 = flag26 & obj53;
			object obj55 = ~obj54;
			if (obj55 != null)
			{
				num20 = -32768;
			}
			_2.m_value = num20;
			object obj56 = obj;
			// not recovered: Unmanaged memory load: [v436 @ X10_v13+98]
			object obj57 = 0;
			object obj58 = obj57;
			if (obj57 == null)
			{
				goto IL_0425;
			}
			int num24 = ((obj21 | flag19) ? 1 : 0);
			// not recovered: Unmanaged memory load: [v232 @ X10_v15+18]
			bool flag27 = (nint)num24 < (nint)0;
			object obj59 = !flag27;
			if (obj59 == null)
			{
				object obj60 = obj57 + num24;
				// not recovered: Unmanaged memory load: [v439 @ X8_v22+20]
				object obj61 = (nint)0 + (nint)_3.m_value;
				object obj62 = obj61 - 88;
				bool flag28 = (nint)obj62 < 0;
				object obj63 = obj61 ^ 0x58;
				object obj64 = obj61 ^ obj62;
				object obj65 = obj63 & obj64;
				bool flag29 = (nint)obj65 < 0;
				bool flag30 = flag28 == flag29;
				object obj66 = !flag30;
				object obj67 = ~obj66;
				if (obj67 != null)
				{
					obj61 = 88;
				}
				object obj68 = ~obj61;
				int value2 = obj61 & obj68;
				_3.m_value = value2;
				return num24;
			}
		}
		goto IL_0433;
		IL_0425:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0433;
	}

	[Token(Token = "0x6000724")]
	[Address(RVA = "0x1AEC39C", Offset = "0x1AE839C", Length = "0x124")]
	private static int _0024tPPVDI(int _1, ref int _2, ref int _3)
	{
		// not recovered: Unmanaged memory load: [3CDA000]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v49 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X8_v4+8]
		if ((nint)0 == 0)
		{
			goto IL_02a7;
		}
		int value = _3.m_value;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5+18]
		bool flag = (nint)value < (nint)0;
		object obj5 = !flag;
		if (obj5 == null)
		{
			// not recovered: Unmanaged memory load: [v51 @ X8_v4+8]
			object obj6 = (nint)0 + (nint)_3.m_value;
			int num = _1 << 29;
			int num2 = _1 >> 1;
			int num3 = num2 & 1;
			int num4 = _1 & 1;
			int num5 = _1 & 8;
			bool flag2 = num5 == 0;
			// not recovered: Unmanaged memory load: [v112 @ X8_v8+20]
			int num6 = (int)((nint)0 & (nint)num);
			// not recovered: Unmanaged memory load: [v112 @ X8_v8+20]
			int num7 = (int)((nint)num3 & (nint)0);
			// not recovered: Unmanaged memory load: [v112 @ X8_v8+20]
			int num8 = (int)((nint)num4 & (nint)0);
			// not recovered: Unmanaged memory load: [v112 @ X8_v8+20]
			object obj7 = (nint)num6 + (nint)0;
			object obj8 = num7 + num8;
			object obj9 = obj7 + obj8;
			object obj10 = !flag2;
			object obj11 = ~obj10;
			if (obj11 == null)
			{
				obj9 = 0 - obj9;
			}
			int num9 = obj9 + _2.m_value;
			object obj12 = num9 - 32767;
			bool flag3 = (nint)obj12 < 0;
			int num10 = num9 ^ 0x7FFF;
			int num11 = num9 ^ obj12;
			int num12 = num10 & num11;
			bool flag4 = num12 < 0;
			bool flag5 = flag3 == flag4;
			object obj13 = !flag5;
			object obj14 = ~obj13;
			if (obj14 != null)
			{
				num9 = 32767;
			}
			object obj15 = num9 + 32768;
			bool flag6 = (nint)obj15 < 0;
			bool flag7 = obj15 == null;
			bool flag8 = !flag6;
			object obj16 = !flag7;
			object obj17 = flag8 & obj16;
			object obj18 = ~obj17;
			if (obj18 != null)
			{
				num9 = -32768;
			}
			_2.m_value = num9;
			object obj19 = obj;
			// not recovered: Unmanaged memory load: [v223 @ X8_v16+98]
			object obj20 = 0;
			object obj21 = obj20;
			if (obj20 == null)
			{
				goto IL_02a7;
			}
			// not recovered: Unmanaged memory load: [v110 @ X8_v18+18]
			bool flag9 = (nint)0 < (nint)_1;
			object obj22 = !flag9;
			// not recovered: Unmanaged memory load: [v110 @ X8_v18+18]
			object obj23 = -_1;
			bool flag10 = obj23 == null;
			object obj24 = ~obj22;
			object obj25 = obj24 | flag10;
			if (obj25 == null)
			{
				object obj26 = obj20 + _1;
				// not recovered: Unmanaged memory load: [v227 @ X8_v19+20]
				object obj27 = (nint)0 + (nint)_3.m_value;
				object obj28 = obj27 - 88;
				bool flag11 = (nint)obj28 < 0;
				object obj29 = obj27 ^ 0x58;
				object obj30 = obj27 ^ obj28;
				object obj31 = obj29 & obj30;
				bool flag12 = (nint)obj31 < 0;
				bool flag13 = flag11 == flag12;
				object obj32 = !flag13;
				object obj33 = ~obj32;
				if (obj33 != null)
				{
					obj27 = 88;
				}
				object obj34 = ~obj27;
				int value2 = obj27 & obj34;
				_3.m_value = value2;
				return _2.m_value;
			}
		}
		goto IL_02b5;
		IL_02b5:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		return (int)ex;
		IL_02a7:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_02b5;
	}

	[Token(Token = "0x6000725")]
	[Address(RVA = "0x1AEC4C0", Offset = "0x1AE84C0", Length = "0x148")]
	static _0024XHkxNi()
	{
		// not recovered: Unmanaged memory load: [3CD4B30]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = default;
		bool flag = obj2 == null;
		object obj3 = 16;
		if (flag)
		{
			goto IL_01b9;
		}
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+FC]
		object obj5 = num * 0;
		bool flag2 = (nint)obj5 < 65;
		object obj6 = !flag2;
		if (obj6 == null)
		{
			object obj7 = obj2 + 32;
			// not recovered: Unmanaged memory load: [3CDA888]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CDA000]
			object obj9 = 0;
			// not recovered: Method not found @3AE3D60
			object obj10 = obj9;
			// not recovered: Unmanaged memory load: [v136 @ X8_v10+98]
			object obj11 = 0;
			obj11 = obj2;
			object obj12 = obj9;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj13 = default;
			bool flag3 = obj13 == null;
			obj3 = 89;
			if (flag3)
			{
				goto IL_01b9;
			}
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v86 @ X0_v19+18]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v186 @ X8_v13+FC]
			obj5 = num2 * 0;
			bool flag4 = (nint)obj5 < 357;
			object obj15 = !flag4;
			if (obj15 == null)
			{
				object obj16 = obj13 + 32;
				// not recovered: Unmanaged memory load: [3CDA880]
				object obj17 = 0;
				// not recovered: Method not found @3AE3D60
				object obj18 = obj9;
				// not recovered: Unmanaged memory load: [v193 @ X8_v17+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v193 @ X8_v17+98]
				object obj20 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				return;
			}
		}
		object obj21 = 10653696 + 1401;
		object obj22 = 10645504 + 675;
		// not recovered: Method not found @1833D84
		goto IL_0204;
		IL_01b9:
		object obj23 = 10809344 + 1;
		// not recovered: Method not found @1833D88
		goto IL_0204;
		IL_0204:
		throw new ArgumentNullException();
	}
}
