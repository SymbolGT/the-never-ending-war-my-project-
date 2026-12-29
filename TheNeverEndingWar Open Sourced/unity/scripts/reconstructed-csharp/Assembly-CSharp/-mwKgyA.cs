using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200016A")]
public static class _0024mwKgyA
{
	[Token(Token = "0x4000DC3")]
	private const float _0024JyNecR = 0.16f;

	[Token(Token = "0x4000DC4")]
	private const float _0024oFisty = 0.185f;

	[Token(Token = "0x4000DC5")]
	private const float _0024ykbwwM = 0.09f;

	[Token(Token = "0x4000DC6")]
	private const float _0024jCfzaz = 0.11f;

	[Token(Token = "0x4000DC7")]
	private const float _0024gNQxwG = 0.08f;

	[Token(Token = "0x4000DC8")]
	private const float _0024BwgEKz = 0.21f;

	[Token(Token = "0x6000B11")]
	[Address(RVA = "0x198DEA0", Offset = "0x1989EA0", Length = "0x3E4")]
	public static bool _0024NVqBtl(GorillaBodyRig _1, Vector3 _2, Vector3 _3, out float _4, out bool _5, float _6 = 0f)
	{
		_4.m_value = 3.4028235E+38f;
		_5.m_value = false;
		if (!_1)
		{
			goto IL_020e;
		}
		bool result;
		if ((object)_1 != null)
		{
			if (!_1.headBone)
			{
				goto IL_020e;
			}
			if ((object)_1.headBone != null)
			{
				Transform parent = _1.headBone.parent;
				if (!parent)
				{
					goto IL_020e;
				}
				if ((object)_1.headBone != null)
				{
					Vector3 position = _1.headBone.position;
					if ((object)_1.headBone != null)
					{
						Transform parent2 = _1.headBone.parent;
						if ((object)parent2 != null)
						{
							Vector3 position2 = parent2.position;
							object obj2 = default;
							object obj = obj2 - obj2;
							object obj3 = _2 - _2;
							object obj5 = default;
							object obj4 = obj5 - obj5;
							object obj6 = obj3 * obj3;
							object obj7 = obj * obj;
							object obj8 = obj6 + obj7;
							object obj9 = obj4 * obj4;
							object obj10 = obj9 + obj8;
							// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
							object obj11 = obj10;
							// not recovered: Unmanaged memory load: [A1DF8C]
							object obj13;
							object obj14;
							if ((nint)obj11 > 0)
							{
								object obj12 = obj3 / obj10;
								obj13 = obj4 / obj10;
								obj14 = obj12;
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD4870]
								object obj15 = 0;
								object obj16 = obj15;
								// not recovered: Unmanaged memory load: [v423 @ X8_v25+98]
								object obj17 = 0;
								obj10 = obj17;
								// not recovered: Unmanaged memory load: [v424 @ X8_v26+8]
								obj13 = 0;
								obj14 = obj17;
							}
							object obj18;
							object obj19;
							if ((bool)_1.head)
							{
								if ((object)_1.head == null)
								{
									goto IL_04e8;
								}
								Vector3 position3 = _1.head.position;
								obj18 = obj5;
								obj19 = obj14;
							}
							else
							{
								object obj20 = obj14;
								// not recovered: Unmanaged memory load: [A1D9F8]
								object obj21 = obj20 * 0;
								object obj22 = obj13;
								// not recovered: Unmanaged memory load: [A1D9F8]
								object obj23 = obj22 * 0;
								obj10 = _2 + obj21;
								obj18 = obj5 + obj23;
								obj19 = obj14;
							}
							float num = (float)obj19 * _1.headLift;
							float num2 = (float)obj13 * _1.headLift;
							float num3 = (float)obj10 + num;
							Vector3 _7 = (Vector3)(obj18 + num2);
							if (_0024UUIwbK(_2, _3, (Vector3)num3, _7, num3, out var _8))
							{
								_4.m_value = _8;
								_5.m_value = true;
								bool flag = _6 > 0f;
								result = true;
								if (flag)
								{
									goto IL_05f4;
								}
							}
							object obj24 = obj14;
							// not recovered: Unmanaged memory load: [A1DCDC]
							object obj25 = obj24 * 0;
							object obj26 = obj13;
							// not recovered: Unmanaged memory load: [A1DCDC]
							object obj27 = obj26 * 0;
							object obj28 = obj14;
							// not recovered: Unmanaged memory load: [A1D830]
							object obj29 = obj28 * 0;
							Vector3 _9 = _2 - obj25;
							float _10 = (float)_2 - (float)obj29;
							Vector3 _11 = (Vector3)(obj5 - obj27);
							bool flag2 = _0024UUIwbK(_2, _3, _9, _11, _10, out _8);
							float value = _4.m_value;
							if (flag2 && _8 < _4.m_value)
							{
								_4.m_value = _8;
								_5.m_value = false;
								value = _4.m_value;
							}
							if (value < 2.139095E+09f)
							{
								result = true;
							}
							else
							{
								_0024QcpTRr(_2, _3, _1.leftUpper, _1.leftLower, _1.leftHand, ref _4);
								_0024QcpTRr(_2, _3, _1.rightUpper, _1.rightLower, _1.rightHand, ref _4);
								float num4 = _4.m_value - 2.139095E+09f;
								bool flag3 = num4 < 0f;
								result = flag3;
							}
							goto IL_05f4;
						}
					}
				}
			}
		}
		goto IL_04e8;
		IL_04e8:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_020e:
		result = false;
		goto IL_05f4;
		IL_05f4:
		return result;
	}

	[Token(Token = "0x6000B12")]
	[Address(RVA = "0x198E538", Offset = "0x198A538", Length = "0x264")]
	private static void _0024QcpTRr(Vector3 _1, Vector3 _2, Transform _3, Transform _4, Transform _5, ref float _6)
	{
		if (!_3 || !_4 || !_5)
		{
			return;
		}
		Vector3 position = _3.position;
		Vector3 position2 = _4.position;
		Vector3 _7 = default;
		bool flag = _0024UUIwbK(_1, _2, _1, _7, (float)_1, out var _8);
		bool flag2 = !flag;
		Vector3 vector = _1;
		if (!flag2)
		{
			vector = ((!(_6.m_value < _8)) ? ((Vector3)_8) : ((Vector3)_6.m_value));
			_6.m_value = (float)vector;
		}
		Vector3 position3 = _4.position;
		Vector3 position4 = _5.position;
		bool flag3 = _0024UUIwbK(_1, _2, vector, _7, (float)vector, out _8);
		bool flag4 = !flag3;
		Vector3 vector2 = _1;
		if (!flag4)
		{
			vector2 = ((!(_6.m_value < _8)) ? ((Vector3)_8) : ((Vector3)_6.m_value));
			_6.m_value = (float)vector2;
		}
		Vector3 position5 = _5.position;
		Vector3 position6 = _5.position;
		if (_0024UUIwbK(_1, _2, vector2, _7, (float)vector2, out _8))
		{
			float value = _6.m_value;
			if (!(_6.m_value < _8))
			{
				value = _8;
			}
			_6.m_value = value;
		}
	}

	[Token(Token = "0x6000B13")]
	[Address(RVA = "0x198E79C", Offset = "0x198A79C", Length = "0x84")]
	private static bool _0024peCufV(Vector3 _1, Vector3 _2, Vector3 _3, float _4, out float _5)
	{
		object obj = _1 - _3;
		object obj3 = default;
		object obj4 = default;
		object obj2 = obj3 - obj4;
		object obj5 = default;
		float num = (float)obj5 - _4;
		object obj6 = _2 * obj;
		object obj8 = default;
		object obj7 = obj8 * obj2;
		object obj9 = obj * obj;
		object obj10 = obj2 * obj2;
		object obj11 = default;
		float num2 = (float)obj11 * num;
		object obj12 = obj6 + obj7;
		object obj13 = obj9 + obj10;
		float num3 = num * num;
		float num4 = num2 + (float)obj12;
		float num5 = num3 + (float)obj13;
		float num6 = num4 * num4;
		float num7 = num6 - num5;
		object obj15 = default;
		object obj14 = obj15 * obj15;
		object obj16 = 0f - num4;
		float num8 = (float)obj14 + num7;
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		float num9 = (float)obj16 - (float)obj14;
		if (num8 < 0f)
		{
			num9 = 0f;
		}
		_5.m_value = num9;
		bool flag;
		bool flag2;
		if (!(num9 < 0f))
		{
			flag = num8 < 0f;
			object obj17 = num8 ^ num8;
			object obj18 = num8 & obj17;
			flag2 = (nint)obj18 < 0;
		}
		else
		{
			flag2 = false;
			flag = true;
		}
		return flag == flag2;
	}

	[Token(Token = "0x6000B14")]
	[Address(RVA = "0x198E284", Offset = "0x198A284", Length = "0x2B4")]
	private static bool _0024UUIwbK(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, float _5, out float _6)
	{
		float num = _5 - (float)_3;
		object obj2 = default;
		object obj3 = default;
		object obj = obj2 - obj3;
		object obj5 = default;
		object obj4 = obj5 - _4;
		object obj6 = _1 - _3;
		object obj8 = default;
		object obj7 = obj8 - _4;
		float num2 = num * num;
		object obj9 = obj * obj;
		float num3 = num2 + (float)obj9;
		object obj10 = obj4 * obj4;
		float num4 = (float)obj10 + num3;
		object obj12 = default;
		object obj11 = obj12 - obj3;
		// not recovered: Unmanaged memory load: [A1DE9C]
		bool flag = !(num4 > 0f);
		double num5 = 0.0;
		if (!flag)
		{
			float num6 = (float)obj6 * num;
			object obj13 = obj11 * obj;
			float num7 = num6 + (float)obj13;
			object obj14 = obj7 * obj4;
			float num8 = (float)obj14 + num7;
			float num9 = num8 / num4;
			bool flag2 = num9 < 0f;
			num5 = 0.0;
			if (!flag2)
			{
				bool flag3 = !((double)num9 > 1.0);
				num5 = num9;
				if (!flag3)
				{
					num5 = 1.0;
				}
			}
		}
		float num10 = num * (float)num5;
		double num11 = (double)obj * num5;
		double num12 = (double)obj4 * num5;
		object obj16 = default;
		object obj15 = obj16 * obj16;
		float num13 = (float)obj6 - num10;
		double num14 = (double)obj11 - num11;
		double num15 = (double)obj7 - num12;
		float num16 = num13 * num13;
		double num17 = num14 * num14;
		double num18 = num15 * num15;
		float num19 = num16 + (float)num17;
		double num20 = num18 + (double)num19;
		bool result;
		bool flag4;
		bool flag5;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num20) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj15))
		{
			_6.m_value = 0f;
			result = true;
		}
		else
		{
			// not recovered: Unmanaged memory load: [A1DE9C]
			object obj19 = default;
			object obj21 = default;
			if (num4 < 0f)
			{
				object obj17 = _2 * obj6;
				object obj18 = obj19 * obj11;
				object obj20 = obj21 * obj7;
				object obj22 = obj11 * obj11;
				object obj23 = obj17 + obj18;
				object obj24 = obj6 * obj6;
				object obj25 = obj20 + obj23;
				object obj26 = obj24 + obj22;
				object obj27 = obj7 * obj7;
				object obj28 = obj27 + obj26;
				object obj29 = obj25 * obj25;
				object obj30 = 0 - obj25;
				object obj31 = obj29 - obj28;
				object obj32 = obj15 + obj31;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				float num21 = (float)obj30 - (float)obj29;
				if ((nint)obj32 < 0)
				{
					num21 = 0f;
				}
				_6.m_value = num21;
				if (!(num21 < 0f))
				{
					flag4 = (nint)obj32 < 0;
					object obj33 = obj32 ^ obj32;
					object obj34 = obj32 & obj33;
					flag5 = (nint)obj34 < 0;
				}
				else
				{
					flag5 = false;
					flag4 = true;
				}
				goto IL_0a17;
			}
			float num22 = (float)_2 * num;
			object obj35 = obj19 * obj;
			object obj36 = obj21 * obj4;
			object obj37 = obj6 * obj6;
			object obj38 = obj11 * obj11;
			float num23 = num22 + (float)obj35;
			object obj39 = obj19 * obj11;
			object obj40 = obj37 + obj38;
			object obj41 = obj7 * obj7;
			float num24 = (float)obj36 + num23;
			object obj42 = _2 * obj6;
			float num25 = num24 * num24;
			object obj43 = obj42 + obj39;
			object obj44 = obj21 * obj7;
			float num26 = num4 - num25;
			object obj45 = obj44 + obj43;
			object obj46 = obj41 + obj40;
			// not recovered: Unmanaged memory load: [A1DE9C]
			if (num26 > 0f)
			{
				float num27 = (float)obj6 * num;
				object obj47 = obj11 * obj;
				float num28 = (float)obj15 * num4;
				_6.m_value = 0f;
				float num29 = num27 + (float)obj47;
				object obj48 = obj7 * obj4;
				float num30 = (float)obj45 * num4;
				float num31 = (float)obj48 + num29;
				float num32 = (float)obj46 * num4;
				float num33 = num31 * num31;
				float num34 = num31 * num24;
				float num35 = num32 - num33;
				float num36 = num30 - num34;
				float num37 = num35 - num28;
				float num38 = num36 * num36;
				float num39 = num26 * num37;
				float num40 = num38 - num39;
				bool flag6 = num40 < 0f;
				result = false;
				if (flag6)
				{
					goto IL_0924;
				}
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				object obj49 = 0f - num36;
				float num41 = (float)obj49 - num40;
				float num42 = num41 / num26;
				float num43 = num24 * num42;
				_6.m_value = num42;
				float num44 = num31 + num43;
				bool flag7 = num44 < 0f;
				bool flag8 = num44 == 0f;
				object obj50 = num44 ^ num44;
				object obj51 = num44 & obj50;
				bool flag9 = (nint)obj51 < 0;
				bool flag10 = flag7 == flag9;
				object obj52 = !flag8;
				object obj53 = flag10 & obj52;
				object obj54 = ~obj53;
				bool flag11;
				if (obj54 == null)
				{
					float num45 = num44 - num4;
					flag11 = num45 < 0f;
				}
				else
				{
					flag11 = false;
				}
				if (flag11)
				{
					flag4 = num42 < 0f;
					object obj55 = num42 ^ num42;
					object obj56 = num42 & obj55;
					flag5 = (nint)obj56 < 0;
					goto IL_0a17;
				}
			}
			float num46 = (float)_1 - _5;
			object obj57 = obj12 - obj2;
			object obj58 = obj8 - obj5;
			float num47 = (float)_2 * num46;
			object obj59 = obj19 * obj57;
			object obj60 = obj21 * obj58;
			float num48 = num46 * num46;
			object obj61 = obj57 * obj57;
			float num49 = num47 + (float)obj59;
			float num50 = num48 + (float)obj61;
			object obj62 = obj58 * obj58;
			float num51 = (float)obj60 + num49;
			float num52 = (float)obj62 + num50;
			float num53 = num51 * num51;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			float num54 = num53 - num52;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num55 = num53 + num54;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			float num56 = (float)obj58 - num53;
			object obj63 = ~num51;
			float num57 = num56 & obj63;
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			object obj64 = num55 & obj58;
			object obj65 = obj64 & 1;
			float num59 = default;
			float num58 = ((!(num59 < num57)) ? num57 : num59);
			object obj67 = default;
			object obj66 = obj67 & 1;
			bool flag12 = obj66 == null;
			object obj68 = !flag12;
			object obj69 = ~obj68;
			if (obj69 == null)
			{
				num57 = num59;
			}
			object obj70 = obj65 & obj67;
			bool flag13 = obj70 == null;
			object obj71 = obj65 | obj67;
			object obj72 = !flag13;
			float value = ((obj72 != null) ? num58 : num57);
			bool flag14 = obj71 == null;
			bool flag15 = !flag14;
			_6.m_value = value;
			result = flag15;
		}
		goto IL_0924;
		IL_0924:
		return result;
		IL_0a17:
		bool flag16 = flag4 == flag5;
		result = flag16;
		goto IL_0924;
	}
}
