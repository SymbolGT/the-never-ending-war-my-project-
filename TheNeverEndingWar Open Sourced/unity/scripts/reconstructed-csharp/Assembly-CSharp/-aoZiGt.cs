using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200018C")]
public class _0024aoZiGt
{
	[Token(Token = "0x4000F8C")]
	private const int _0024amebAK = 9;

	[Token(Token = "0x4000F8D")]
	private const float _0024gSzYPl = -0.35f;

	[Token(Token = "0x4000F8E")]
	[FieldOffset(Offset = "0x10")]
	private readonly Transform[] _0024ByinmL;

	[Token(Token = "0x4000F8F")]
	[FieldOffset(Offset = "0x18")]
	private readonly Quaternion[] _0024lYQydt;

	[Token(Token = "0x4000F90")]
	[FieldOffset(Offset = "0x20")]
	private readonly Quaternion[] _0024qWKVOj;

	[Token(Token = "0x4000F91")]
	[FieldOffset(Offset = "0x28")]
	private readonly int _0024UzKyrY;

	[Token(Token = "0x4000F92")]
	[FieldOffset(Offset = "0x30")]
	private readonly float[] _0024hZbCqH;

	[Token(Token = "0x4000F93")]
	[FieldOffset(Offset = "0x38")]
	private GunShape _0024yyIPxd;

	[Token(Token = "0x4000F94")]
	[FieldOffset(Offset = "0x40")]
	private Vector3 _0024GLanXt;

	[Token(Token = "0x4000F95")]
	[FieldOffset(Offset = "0x4C")]
	private Quaternion _0024zmsMdS;

	[Token(Token = "0x17000183")]
	public bool _0024ZMneaX
	{
		[Token(Token = "0x6000C53")]
		[Address(RVA = "0x19A30FC", Offset = "0x199F0FC", Length = "0xF0")]
		get
		{
			Transform[] array = _0024ByinmL;
			bool flag3;
			if (_0024ByinmL != null)
			{
				Quaternion[] array2 = _0024lYQydt;
				if (_0024lYQydt != null)
				{
					Quaternion[] array3 = _0024qWKVOj;
					if (_0024qWKVOj != null && array.Length >= 6 && array2.Length == array.Length && array3.Length == array.Length)
					{
						object obj = 0;
						object obj2 = 0;
						while (true)
						{
							Transform[] array4 = _0024ByinmL;
							if (_0024ByinmL != null)
							{
								bool flag = (nint)obj2 < array4.Length;
								object obj3 = !flag;
								if (obj3 == null)
								{
									object obj4 = (object)_0024ByinmL + obj2;
									bool flag2 = obj == null;
									object obj5 = !flag2;
									if (obj5 == null)
									{
										obj = 1;
									}
									// not recovered: Unmanaged memory load: [v211 @ X8_v9+20]
									flag3 = (UnityEngine.Object)0;
									if (!flag3)
									{
										break;
									}
									object obj6 = obj2 + 1;
									bool flag4 = (nint)obj2 != 5;
									obj2 = obj6;
									if (!flag4)
									{
										break;
									}
									continue;
								}
							}
							else
							{
								NullReferenceException ex = new NullReferenceException();
							}
							IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
							return (byte)(int)ex2 != 0;
						}
						goto IL_0206;
					}
				}
			}
			flag3 = false;
			goto IL_0206;
			IL_0206:
			return flag3;
		}
	}

	[Token(Token = "0x6000C52")]
	[Address(RVA = "0x19A3028", Offset = "0x199F028", Length = "0xD4")]
	public _0024aoZiGt(Transform[] _1, Quaternion[] _2, Quaternion[] _3, int _4)
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj2 = this + 48;
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4D50]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v61 @ X8_v5+98]
		_0024zmsMdS = (Quaternion)(object)0;
		base._002Ector();
		object obj5 = this + 16;
		obj5 = _1;
		// not recovered: Method not found @1833880
		object obj6 = this + 24;
		obj6 = _2;
		// not recovered: Method not found @1833880
		object obj7 = this + 32;
		obj7 = _3;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000C54")]
	[Address(RVA = "0x19A31EC", Offset = "0x199F1EC", Length = "0x430")]
	public void _0024HSTTyt(Transform _1, Transform _2, GunShape _3, float _4, float _5, float _6)
	{
		float num17;
		float num26;
		Quaternion rotation2 = default;
		if ((object)_1 != null)
		{
			Vector3 position = _1.position;
			if ((object)_2 != null)
			{
				Vector3 vector = _2.InverseTransformPoint((Vector3)_4);
				Quaternion rotation = _2.rotation;
				Quaternion quaternion = Quaternion.Internal_Inverse(in rotation2);
				Quaternion rotation3 = _1.rotation;
				float num2 = default;
				float num = num2 * _4;
				float num3 = _4 * num2;
				float num4 = num2 * _5;
				float num5 = _5 * num2;
				float num6 = num2 * _6;
				float num7 = _6 * num2;
				float num8 = num2 * num2;
				float num9 = _4 * _4;
				float num10 = num + num3;
				float num11 = _5 * _6;
				float num12 = num4 + num5;
				float num13 = _6 * _4;
				float num14 = num6 + num7;
				float num15 = _4 * _5;
				float num16 = _4 * _6;
				num17 = num8 - num9;
				float num18 = _5 * _5;
				float num19 = _6 * _5;
				float num20 = num11 + num10;
				float num21 = _5 * _4;
				float num22 = _6 * _6;
				float num23 = num13 + num12;
				object obj = this + 56;
				float num24 = num15 + num14;
				float num25 = num17 - num18;
				num26 = num20 - num19;
				float num27 = num23 - num16;
				float num28 = num24 - num21;
				float num29 = num25 - num22;
				bool flag = (UnityEngine.Object)obj != _3;
				bool flag2 = !flag;
				object obj2 = !flag2;
				float num30 = _6;
				float num31 = num26;
				if (obj2 == null)
				{
					float num32 = _4 - (float)_0024GLanXt;
					float num33 = _5;
					// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+44]
					float num34 = num33 - 0f;
					float num35 = _6;
					// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+48]
					num30 = num35 - 0f;
					float num36 = num32 * num32;
					float num37 = num34 * num34;
					float num38 = num36 + num37;
					float num39 = num30 * num30;
					num31 = num38 + num39;
					// not recovered: Unmanaged memory load: [A1DB88]
					num19 = 0f;
					float num40 = num31;
					// not recovered: Unmanaged memory load: [A1DB88]
					if (!(num40 > 0f))
					{
						// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+54]
						num30 = 0f;
						// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+58]
						num17 = 0f;
						float num41 = num26 * (float)_0024zmsMdS;
						float num42 = num27;
						// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+50]
						float num43 = num42 * 0f;
						float num44 = num41 + num43;
						float num45 = num28;
						// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+54]
						float num46 = num45 * 0f;
						float num47 = num46 + num44;
						float num48 = num29;
						// not recovered: Unmanaged memory load: [this @ X0 ($aoZiGt)+58]
						float num49 = num48 * 0f;
						float num50 = num49 + num47;
						// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
						// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
						// not recovered: Unmanaged memory load: [A1DE58]
						if (!(num50 > 0f))
						{
							// not recovered: Method not found @3AE3DB0
							float num51 = num50 + num50;
							float num52 = num51;
							// not recovered: Unmanaged memory load: [A1DB54]
							num31 = num52 * 0f;
							// not recovered: Unmanaged memory load: [A1D994]
							num19 = 0f;
							float num53 = num31;
							// not recovered: Unmanaged memory load: [A1D994]
							if (num53 > 0f)
							{
								goto IL_02aa;
							}
						}
						goto IL_031b;
					}
				}
				goto IL_02aa;
			}
		}
		goto IL_09e0;
		IL_09e0:
		NullReferenceException ex = new NullReferenceException();
		goto IL_09ee;
		IL_02aa:
		_0024yyIPxd = _3;
		// not recovered: Method not found @1833880
		_0024GLanXt = (Vector3)_4;
		_0024zmsMdS = (Quaternion)num26;
		_0024vYLvtw(0, _2, _4);
		_0024vYLvtw(3, _2, _4);
		goto IL_031b;
		IL_031b:
		object obj3 = 10604544 + 1048;
		float num54 = _5 - 1f;
		bool flag3 = num54 < 0f;
		bool flag4 = num54 == 0f;
		object obj4 = (double)_5 ^ 1.0;
		object obj5 = _5 ^ num54;
		object obj6 = obj4 & obj5;
		bool flag5 = (nint)obj6 < 0;
		bool flag6 = flag3 == flag5;
		object obj7 = !flag4;
		object obj8 = flag6 & obj7;
		object obj9 = ~obj8;
		float num55 = ((obj9 != null) ? _5 : 1f);
		float num56;
		object obj10;
		if (_5 < 0f)
		{
			num56 = 0f;
			rotation2 = (Quaternion)_4;
			obj10 = 0;
		}
		else
		{
			num56 = num55;
			rotation2 = (Quaternion)_4;
			obj10 = 0;
		}
		Quaternion b = default;
		while (true)
		{
			float[] array = _0024hZbCqH;
			float num61;
			if ((nint)obj10 >= _0024UzKyrY)
			{
				object obj11 = _0024UzKyrY + 3;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11))
				{
					if (_0024hZbCqH == null)
					{
						break;
					}
					bool flag7 = (nint)obj10 < array.Length;
					object obj12 = !flag7;
					if (obj12 != null)
					{
						goto IL_09ee;
					}
					object obj13 = (object)_0024hZbCqH + obj10;
					object obj14 = obj10 - _0024UzKyrY;
					bool flag8 = obj14 == null;
					// not recovered: Unmanaged memory load: [v709 @ X8_v16+20]
					object obj15 = 0;
					// not recovered: Unmanaged memory load: [v709 @ X8_v16+20]
					nint num57 = 0;
					// not recovered: Unmanaged memory load: [v262 @ X22_v7+v714 @ Z_v18 (System.Boolean)*4]
					object obj16 = num57 - 0;
					bool flag9 = (nint)obj16 < 0;
					bool flag10 = obj16 == null;
					// not recovered: Unmanaged memory load: [v709 @ X8_v16+20]
					nint num58 = 0;
					// not recovered: Unmanaged memory load: [v262 @ X22_v7+v714 @ Z_v18 (System.Boolean)*4]
					object obj17 = num58 ^ 0;
					// not recovered: Unmanaged memory load: [v709 @ X8_v16+20]
					object obj18 = 0 ^ obj16;
					object obj19 = obj17 & obj18;
					bool flag11 = (nint)obj19 < 0;
					// not recovered: Unmanaged memory load: [v709 @ X8_v16+20]
					nint num59 = 0;
					// not recovered: Unmanaged memory load: [A1D990]
					object obj20 = num59 * 0;
					bool flag12 = flag9 == flag11;
					obj7 = !flag10;
					object obj21 = flag12 & obj7;
					if ((int)(~obj21) != 0)
					{
						// not recovered: Unmanaged memory load: [v262 @ X22_v7+v714 @ Z_v18 (System.Boolean)*4]
						obj15 = 0;
					}
					object obj22 = obj15 - obj20;
					float num60 = (float)obj22 * num56;
					num61 = (float)obj20 + num60;
					goto IL_0b10;
				}
			}
			if (_0024hZbCqH == null)
			{
				break;
			}
			bool flag13 = (nint)obj10 < array.Length;
			object obj23 = !flag13;
			if (obj23 != null)
			{
				goto IL_09ee;
			}
			object obj24 = (object)_0024hZbCqH + obj10;
			// not recovered: Unmanaged memory load: [v707 @ X8_v15+20]
			num61 = 0f;
			goto IL_0b10;
			IL_0b10:
			Quaternion[] array2 = _0024lYQydt;
			if (_0024lYQydt == null)
			{
				break;
			}
			bool flag14 = (nint)obj10 < array2.Length;
			object obj25 = !flag14;
			if (obj25 == null)
			{
				Quaternion[] array3 = _0024qWKVOj;
				if (_0024qWKVOj == null)
				{
					break;
				}
				bool flag15 = (nint)obj10 < array3.Length;
				object obj26 = !flag15;
				if (obj26 == null)
				{
					object obj27 = (object)_0024lYQydt + obj10;
					object obj28 = (object)_0024qWKVOj + obj10;
					Quaternion quaternion2 = Quaternion.Internal_SlerpUnclamped(in rotation2, in b, num61);
					Transform[] array4 = _0024ByinmL;
					if (_0024ByinmL == null)
					{
						break;
					}
					bool flag16 = (nint)obj10 < array4.Length;
					object obj29 = !flag16;
					if (obj29 == null)
					{
						object obj30 = (object)_0024ByinmL + obj10;
						float num62;
						float num63;
						if ((double)_6 < 1.0)
						{
							// not recovered: Unmanaged memory load: [v272 @ X8_v14+20]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v272 @ X8_v14+20]
							Quaternion localRotation = ((Transform)0).localRotation;
							Quaternion quaternion3 = Quaternion.Internal_Slerp(in rotation2, in b, _6);
							b = (Quaternion)num61;
							num62 = num17;
							rotation2 = (Quaternion)num61;
							num63 = _6;
						}
						else
						{
							// not recovered: Unmanaged memory load: [v272 @ X8_v14+20]
							bool flag17 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [v86 @ X9_v8+20]
							b = (Quaternion)0;
							num62 = num17;
							// not recovered: Unmanaged memory load: [v746 @ X8_v12+20]
							rotation2 = (Quaternion)0;
							num63 = num61;
							if (flag17)
							{
								break;
							}
						}
						// not recovered: Unmanaged memory load: [v272 @ X8_v14+20]
						((Transform)0).localRotation = (Quaternion)num63;
						obj10++;
						bool flag18 = (nint)obj10 != 6;
						num17 = num62;
						if (!flag18)
						{
							return;
						}
						continue;
					}
				}
			}
			goto IL_09ee;
		}
		goto IL_09e0;
		IL_09ee:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C55")]
	[Address(RVA = "0x19A361C", Offset = "0x199F61C", Length = "0x2C8")]
	private void _0024vYLvtw(int _1, Transform _2, float _3)
	{
		int num = _1 << 32;
		object obj = 0;
		Quaternion a = default;
		Quaternion b = default;
		while (true)
		{
			Transform[] array = _0024ByinmL;
			if (_0024ByinmL != null)
			{
				object obj2 = _1 + obj;
				bool flag = (nint)obj2 < array.Length;
				object obj3 = !flag;
				if (obj3 != null)
				{
					break;
				}
				Quaternion[] array2 = _0024lYQydt;
				if (_0024lYQydt != null)
				{
					bool flag2 = (nint)obj2 < array2.Length;
					object obj4 = !flag2;
					if (obj4 != null)
					{
						break;
					}
					int num2 = num >> 32;
					object obj5 = _0024ByinmL + num2;
					// not recovered: Unmanaged memory load: [v173 @ X8_v5+20]
					if ((nint)0 != 0)
					{
						object obj6 = _0024lYQydt + num2;
						// not recovered: Unmanaged memory load: [v173 @ X8_v5+20]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v64 @ X8_v6+20]
						((Transform)num3).localRotation = (Quaternion)0;
						obj++;
						num = (int)(num + 4294967296L);
						if ((nint)obj != 3)
						{
							continue;
						}
						object obj7 = 4294967296L;
						object obj8 = 0;
						while (true)
						{
							int num4 = obj8 + _1;
							float num5 = _0024HwjBVt(num4, _1, 0f, _2);
							double num11;
							float num15;
							if (num5 < _3)
							{
								// not recovered: Unmanaged memory load: [A1DC3C]
								float num6 = 0f;
								float num7 = 0f;
								float num8 = num5;
								while (true)
								{
									float num9 = _0024HwjBVt(num4, _1, num6, _2);
									bool flag3 = num9 < num8;
									object obj9 = !flag3;
									float num10 = num9 - num8;
									bool flag4 = num10 == 0f;
									object obj10 = ~obj9;
									object obj11 = obj10 | flag4;
									if (obj11 == null)
									{
										bool flag5 = !(num9 < _3);
										num7 = num6;
										num8 = num9;
										if (flag5)
										{
											num11 = num6;
											break;
										}
									}
									float num12 = num6;
									// not recovered: Unmanaged memory load: [A1DC3C]
									num6 = num12 + 0f;
									float num13 = num6;
									// not recovered: Unmanaged memory load: [A1D740]
									if (num13 < 0f)
									{
										num11 = num7;
										break;
									}
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [A1DD9C]
								float num14 = _0024HwjBVt(num4, _1, 0f, _2);
								bool flag6 = num14 < _3;
								num11 = 0.0;
								// not recovered: Unmanaged memory load: [A1DD9C]
								num15 = 0f;
								if (flag6)
								{
									goto IL_02dd;
								}
								obj7 = 2;
								while ((nint)obj7 != 10)
								{
									num15 = (float)obj7 / 9f;
									float num16 = _0024HwjBVt(num4, _1, num15, _2);
									obj7++;
									bool flag7 = !(num16 < _3);
									// not recovered: Unmanaged memory load: [A1DD9C]
									num11 = 0.0;
									if (flag7)
									{
										continue;
									}
									goto IL_02dd;
								}
								num11 = 1.0;
							}
							goto IL_05e0;
							IL_05e0:
							float[] array3 = _0024hZbCqH;
							if (_0024hZbCqH == null)
							{
								break;
							}
							bool flag8 = num4 < array3.Length;
							object obj12 = !flag8;
							if (obj12 != null)
							{
								goto end_IL_0541;
							}
							object obj13 = _0024hZbCqH + num4;
							Transform[] array4 = _0024ByinmL;
							if (_0024ByinmL == null)
							{
								break;
							}
							bool flag9 = num4 < array4.Length;
							object obj14 = !flag9;
							if (obj14 != null)
							{
								goto end_IL_0541;
							}
							Quaternion[] array5 = _0024lYQydt;
							if (_0024lYQydt == null)
							{
								break;
							}
							bool flag10 = num4 < array5.Length;
							object obj15 = !flag10;
							if (obj15 != null)
							{
								goto end_IL_0541;
							}
							Quaternion[] array6 = _0024qWKVOj;
							if (_0024qWKVOj == null)
							{
								break;
							}
							bool flag11 = num4 < array6.Length;
							object obj16 = !flag11;
							if (obj16 != null)
							{
								goto end_IL_0541;
							}
							object obj17 = _0024lYQydt + num4;
							object obj18 = _0024qWKVOj + num4;
							object obj19 = _0024ByinmL + num4;
							Quaternion quaternion = Quaternion.Internal_SlerpUnclamped(in a, in b, (float)num11);
							// not recovered: Unmanaged memory load: [v175 @ X8_v11+20]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v175 @ X8_v11+20]
							((Transform)0).localRotation = (Quaternion)num11;
							obj8++;
							bool flag12 = (nint)obj8 != 3;
							// not recovered: Unmanaged memory load: [v247 @ X10_v10+20]
							a = (Quaternion)0;
							// not recovered: Unmanaged memory load: [v180 @ X11_v8+20]
							b = (Quaternion)0;
							if (!flag12)
							{
								return;
							}
							continue;
							IL_02dd:
							obj7 = 3;
							do
							{
								float num17 = num15 + (float)num11;
								float num18 = num17 * 0.5f;
								float num19 = _0024HwjBVt(num4, _1, num18, _2);
								float num20 = num19 - _3;
								bool flag13 = num20 < 0f;
								object obj20 = num19 ^ _3;
								object obj21 = num19 ^ num20;
								object obj22 = obj20 & obj21;
								bool flag14 = (nint)obj22 < 0;
								bool flag15 = flag13 == flag14;
								object obj23 = !flag15;
								object obj24 = ~obj23;
								if (obj24 == null)
								{
									num15 = num18;
								}
								bool flag16 = flag13 == flag14;
								object obj25 = !flag16;
								object obj26 = ~obj25;
								if (obj26 != null)
								{
									num11 = num18;
								}
								obj7--;
							}
							while ((nint)obj7 != 1);
							goto IL_05e0;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
			continue;
			end_IL_0541:
			break;
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000C56")]
	[Address(RVA = "0x19A38E4", Offset = "0x199F8E4", Length = "0x3F0")]
	private float _0024HwjBVt(int _1, int _2, float _3, Transform _4)
	{
		Transform[] array = _0024ByinmL;
		bool flag = _0024ByinmL == null;
		float num = _3;
		Transform transform;
		float num16;
		if (!flag)
		{
			bool flag2 = array.Length < _1;
			object obj = !flag2;
			object obj2 = array.Length - _1;
			bool flag3 = obj2 == null;
			object obj3 = ~obj;
			object obj4 = obj3 | flag3;
			num = _3;
			if (obj4 != null)
			{
				goto IL_0969;
			}
			Quaternion[] array2 = _0024lYQydt;
			bool flag4 = _0024lYQydt == null;
			num = _3;
			if (!flag4)
			{
				bool flag5 = array2.Length < _1;
				object obj5 = !flag5;
				object obj6 = array2.Length - _1;
				bool flag6 = obj6 == null;
				object obj7 = ~obj5;
				object obj8 = obj7 | flag6;
				num = _3;
				if (obj8 != null)
				{
					goto IL_0969;
				}
				Quaternion[] array3 = _0024qWKVOj;
				bool flag7 = _0024qWKVOj == null;
				num = _3;
				if (!flag7)
				{
					bool flag8 = array3.Length < _1;
					object obj9 = !flag8;
					object obj10 = array3.Length - _1;
					bool flag9 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag9;
					num = _3;
					if (obj12 != null)
					{
						goto IL_0969;
					}
					object obj13 = _0024lYQydt + _1;
					object obj14 = _0024qWKVOj + _1;
					object obj15 = _0024ByinmL + _1;
					Quaternion a = default;
					Quaternion b = default;
					Quaternion quaternion = Quaternion.Internal_SlerpUnclamped(in a, in b, _3);
					// not recovered: Unmanaged memory load: [v329 @ X8_v4+20]
					bool flag10 = (nint)0 == 0;
					num = _3;
					if (!flag10)
					{
						// not recovered: Unmanaged memory load: [v329 @ X8_v4+20]
						((Transform)0).localRotation = (Quaternion)_3;
						Transform[] array4 = _0024ByinmL;
						bool flag11 = _0024ByinmL == null;
						num = _3;
						if (!flag11)
						{
							bool flag12 = array4.Length < _1;
							object obj16 = !flag12;
							object obj17 = array4.Length - _1;
							bool flag13 = obj17 == null;
							object obj18 = ~obj16;
							object obj19 = obj18 | flag13;
							num = _3;
							if (obj19 != null)
							{
								goto IL_0969;
							}
							object obj20 = _0024ByinmL + _1;
							// not recovered: Unmanaged memory load: [v331 @ X8_v6+20]
							bool flag14 = (nint)0 == 0;
							num = _3;
							if (!flag14)
							{
								// not recovered: Unmanaged memory load: [v331 @ X8_v6+20]
								Vector3 position = ((Transform)0).position;
								object obj21 = _2 + 2;
								Transform[] array5 = _0024ByinmL;
								if ((nint)obj21 > _1)
								{
									bool flag15 = _0024ByinmL == null;
									num = _3;
									if (!flag15)
									{
										object obj22 = _1 + 1;
										bool flag16 = (nint)obj22 < array5.Length;
										object obj23 = !flag16;
										num = _3;
										if (obj23 != null)
										{
											goto IL_0969;
										}
										object obj24 = (object)_0024ByinmL + obj22;
										// not recovered: Unmanaged memory load: [v333 @ X8_v29+20]
										transform = (Transform)0;
										// not recovered: Unmanaged memory load: [v333 @ X8_v29+20]
										bool flag17 = (nint)0 == 0;
										object obj25 = !flag17;
										if (obj25 != null)
										{
											goto IL_0562;
										}
										num = _3;
									}
								}
								else
								{
									bool flag18 = _0024ByinmL == null;
									num = _3;
									if (!flag18)
									{
										bool flag19 = array5.Length < _1;
										object obj26 = !flag19;
										object obj27 = array5.Length - _1;
										bool flag20 = obj27 == null;
										object obj28 = ~obj26;
										object obj29 = obj28 | flag20;
										num = _3;
										if (obj29 != null)
										{
											goto IL_0969;
										}
										object obj30 = _0024ByinmL + _1;
										// not recovered: Unmanaged memory load: [v334 @ X8_v11+20]
										bool flag21 = (nint)0 == 0;
										num = _3;
										if (!flag21)
										{
											// not recovered: Unmanaged memory load: [v334 @ X8_v11+20]
											int childCount = ((Transform)0).childCount;
											if (childCount > 0)
											{
												// not recovered: Unmanaged memory load: [v334 @ X8_v11+20]
												transform = ((Transform)0).GetChild(0);
												bool flag22 = (object)transform == null;
												num = _3;
												if (!flag22)
												{
													goto IL_0562;
												}
											}
											else
											{
												// not recovered: Unmanaged memory load: [v334 @ X8_v11+20]
												Vector3 localPosition = ((Transform)0).localPosition;
												// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
												// not recovered: Unmanaged memory load: [v176 @ X10_v5+20]
												nint num2 = 0;
												// not recovered: Unmanaged memory load: [A1DF8C]
												object obj31;
												object obj32;
												Vector3 vector;
												if (num2 > 0)
												{
													float num3 = _3;
													// not recovered: Unmanaged memory load: [v176 @ X10_v5+20]
													float num4 = num3 / 0f;
													// not recovered: Unmanaged memory load: [v302 @ X9_v5+20]
													nint num5 = 0;
													// not recovered: Unmanaged memory load: [v176 @ X10_v5+20]
													obj31 = num5 / 0;
													// not recovered: Unmanaged memory load: [v176 @ X10_v5+20]
													nint num6 = 0;
													// not recovered: Unmanaged memory load: [v176 @ X10_v5+20]
													obj32 = num6 / 0;
													vector = (Vector3)num4;
												}
												else
												{
													// not recovered: Unmanaged memory load: [3CD4870]
													object obj33 = 0;
													object obj34 = obj33;
													// not recovered: Unmanaged memory load: [v539 @ X8_v26+98]
													object obj35 = 0;
													vector = (Vector3)obj35;
													// not recovered: Unmanaged memory load: [v540 @ X8_v27+4]
													obj31 = 0;
													// not recovered: Unmanaged memory load: [v540 @ X8_v27+8]
													obj32 = 0;
												}
												// not recovered: Unmanaged memory load: [v334 @ X8_v11+20]
												Vector3 vector2 = ((Transform)0).TransformDirection(vector);
												Transform[] array6 = _0024ByinmL;
												bool flag23 = _0024ByinmL == null;
												num = (float)vector;
												if (!flag23)
												{
													object obj36 = _1 - 1;
													bool flag24 = (nint)obj36 < array6.Length;
													object obj37 = !flag24;
													num = (float)vector;
													if (obj37 != null)
													{
														goto IL_0969;
													}
													object obj38 = (object)_0024ByinmL + obj36;
													// not recovered: Unmanaged memory load: [v339 @ X8_v18+20]
													bool flag25 = (nint)0 == 0;
													num = (float)vector;
													if (!flag25)
													{
														// not recovered: Unmanaged memory load: [v339 @ X8_v18+20]
														Vector3 position2 = ((Transform)0).position;
														float num7 = _3 - (float)vector;
														// not recovered: Unmanaged memory load: [v302 @ X9_v5+20]
														object obj39 = 0 - obj31;
														// not recovered: Unmanaged memory load: [v176 @ X10_v5+20]
														object obj40 = 0 - obj32;
														float num8 = num7 * num7;
														object obj41 = obj39 * obj39;
														object obj42 = obj40 * obj40;
														float num9 = num8 + (float)obj41;
														float num10 = (float)obj42 + num9;
														// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
														float num11 = (float)vector * num10;
														float num12 = (float)obj32 * num10;
														float num13 = num11;
														// not recovered: Unmanaged memory load: [A1D790]
														float num14 = num13 * 0f;
														float num15 = num12;
														// not recovered: Unmanaged memory load: [A1D790]
														num = num15 * 0f;
														num16 = _3 + num14;
														bool flag26 = (object)_4 == null;
														object obj43 = !flag26;
														if (obj43 != null)
														{
															goto IL_059c;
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
		goto IL_095b;
		IL_0969:
		throw new IndexOutOfRangeException();
		IL_0562:
		Vector3 position3 = transform.position;
		bool flag27 = (object)_4 == null;
		num16 = _3;
		num = _3;
		if (!flag27)
		{
			goto IL_059c;
		}
		goto IL_095b;
		IL_059c:
		Vector3 vector3 = _4.InverseTransformPoint((Vector3)_3);
		Vector3 vector4 = _4.InverseTransformPoint((Vector3)num16);
		bool flag28 = (object)_0024yyIPxd == null;
		num = num16;
		if (!flag28)
		{
			object obj44 = num16 - _3;
			// not recovered: Unmanaged memory load: [A1DF18]
			object obj45 = obj44 * 0;
			Vector3 _5 = (Vector3)(_3 + obj45);
			float num17 = _0024yyIPxd._0024zmsMdS(_5);
			bool flag29 = (object)_0024yyIPxd == null;
			num = num17;
			if (!flag29)
			{
				double num18 = (double)obj44 * 0.75;
				Vector3 _6 = (Vector3)((double)_3 + num18);
				num = _0024yyIPxd._0024zmsMdS(_6);
				if ((object)_0024yyIPxd != null)
				{
					float num19 = ((!(num17 < num)) ? num : num17);
					float num20 = _0024yyIPxd._0024zmsMdS((Vector3)num16);
					if (num19 < num20)
					{
						num20 = num19;
					}
					return num20;
				}
			}
		}
		goto IL_095b;
		IL_095b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0969;
	}
}
