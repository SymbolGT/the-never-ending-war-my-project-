using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200019A")]
public static class _0024JmxsHp
{
	[Token(Token = "0x200019B")]
	private struct _0024FqNzix
	{
		[Token(Token = "0x40010DE")]
		[FieldOffset(Offset = "0x0")]
		public float _0024OVCubu;

		[Token(Token = "0x40010DF")]
		[FieldOffset(Offset = "0x4")]
		public float _0024prQSzu;

		[Token(Token = "0x40010E0")]
		[FieldOffset(Offset = "0x8")]
		public float _0024ncmqlu;

		[Token(Token = "0x40010E1")]
		[FieldOffset(Offset = "0xC")]
		public float _0024LCJBwz;

		[Token(Token = "0x40010E2")]
		[FieldOffset(Offset = "0x10")]
		public float _0024FpwTeG;

		[Token(Token = "0x40010E3")]
		[FieldOffset(Offset = "0x14")]
		public float _0024tRPYlc;

		[Token(Token = "0x40010E4")]
		[FieldOffset(Offset = "0x18")]
		public float _0024BkGhMQ;

		[Token(Token = "0x40010E5")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024jDGlar;

		[Token(Token = "0x40010E6")]
		[FieldOffset(Offset = "0x20")]
		public float _0024qmIsJu;

		[Token(Token = "0x40010E7")]
		[FieldOffset(Offset = "0x24")]
		public float _0024xvkztg;

		[Token(Token = "0x40010E8")]
		[FieldOffset(Offset = "0x28")]
		public float _0024rABUmC;

		[Token(Token = "0x40010E9")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024ICrXBV;

		[Token(Token = "0x40010EA")]
		[FieldOffset(Offset = "0x30")]
		public float _0024boLtui;
	}

	[Token(Token = "0x40010D9")]
	private const int _0024gLLaQY = 44100;

	[Token(Token = "0x40010DA")]
	private static readonly Dictionary<string, AudioClip> _0024yAPEjB;

	[Token(Token = "0x40010DB")]
	private static readonly Dictionary<string, AudioClip> _0024Ylxemz;

	[Token(Token = "0x40010DC")]
	private static System.Random _0024aToWMR;

	[Token(Token = "0x40010DD")]
	private static readonly _0024FqNzix[] _0024rJZYcz;

	[Token(Token = "0x6000D75")]
	[Address(RVA = "0x19CA870", Offset = "0x19C6870", Length = "0x10C")]
	public static void _0024lcOKnh(string _1, AudioClip _2)
	{
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		bool flag = _2;
		object obj2 = obj;
		if (flag)
		{
			// not recovered: Unmanaged memory load: [v77 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v73 @ X8_v9+8]
			((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1] = (System.__Canon)(object)_2;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v77 @ X0_v9+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v6+8]
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
		}
	}

	[Token(Token = "0x6000D76")]
	[Address(RVA = "0x19CA97C", Offset = "0x19C697C", Length = "0x48C")]
	public static AudioClip _0024XtHoSF(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v74 @ X8_v4+18]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v74 @ X8_v4+18]
		string text2;
		float[] array = default;
		float[] array2 = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v75 @ X8_v5+18]
			int num = (int)(-1);
			object obj5 = _1 - num;
			bool flag = (nint)obj5 < 0;
			int num2 = _1 ^ num;
			int num3 = _1 ^ obj5;
			int num4 = num2 & num3;
			bool flag2 = num4 < 0;
			bool flag3 = flag == flag2;
			object obj6 = !flag3;
			object obj7 = ~obj6;
			if (obj7 == null)
			{
				num = _1;
			}
			bool flag4 = _1 < 0;
			int num5 = _1 ^ _1;
			int num6 = _1 & num5;
			bool flag5 = num6 < 0;
			// not recovered: Unmanaged memory load: [3CD6630]
			object obj8 = 0;
			bool flag6 = flag4 == flag5;
			object obj9 = !flag6;
			object obj10 = ~obj9;
			if (obj10 == null)
			{
				num = 0;
			}
			int num7 = default;
			string text = num7.ToString();
			text2 = (string)obj8 + text;
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v491 @ X8_v12+98]
			object obj12 = 0;
			if (obj12 != null)
			{
				// not recovered: Unmanaged memory load: [3CD6628]
				object obj13 = 0;
				if (((Dictionary<System.__Canon, System.__Canon>)obj12).TryGetValue((System.__Canon)(object)text2, out System.__Canon value))
				{
					return (AudioClip)(object)value;
				}
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v498 @ X8_v16+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v499 @ X8_v17+18]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v499 @ X8_v17+18]
				if ((nint)0 != 0)
				{
					int num8 = num;
					// not recovered: Unmanaged memory load: [v343 @ X8_v18+18]
					bool flag7 = (nint)num8 < (nint)0;
					object obj17 = !flag7;
					if (obj17 != null)
					{
						goto IL_0783;
					}
					object obj18 = num * 52;
					// not recovered: Unmanaged memory load: [v499 @ X8_v17+18]
					object obj19 = 0 + obj18;
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+50]
					nint num9 = 0;
					// not recovered: Unmanaged memory load: [A1DAA8]
					object obj20 = num9 * 0;
					// not recovered: Unmanaged memory load: [3CD47E0]
					object obj21 = 0;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+30]
					nint num10 = 0;
					// not recovered: Unmanaged memory load: [A1DDA0]
					object obj22 = num10 * 0;
					// not recovered: Unmanaged memory load: [A1DAA8]
					object obj23 = obj22 / 0;
					// not recovered: Method not found @3AE3DA0
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+4C]
					nint num11 = 0;
					// not recovered: Unmanaged memory load: [A1DDA0]
					object obj24 = num11 * 0;
					// not recovered: Unmanaged memory load: [A1DAA8]
					object obj25 = obj24 / 0;
					// not recovered: Method not found @3AE3DA0
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+4C]
					double num12 = 0.0 * 0.5;
					double num13 = num12;
					// not recovered: Unmanaged memory load: [A1DDA0]
					double num14 = num13 * 0.0;
					double num15 = num14;
					// not recovered: Unmanaged memory load: [A1DAA8]
					double num16 = num15 / 0.0;
					// not recovered: Method not found @3AE3DA0
					// not recovered: Unknown call target operand: "SzArrayNew"
					if ((nint)obj20 < 1)
					{
						goto IL_0704;
					}
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+3C]
					nint num17 = 0;
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+38]
					object obj26 = num17 - 0;
					object obj27 = array + 32;
					object obj28 = array2 + 32;
					double num18 = 1.0 - (double)obj23;
					double num19 = 1.0 - (double)obj25;
					double num20 = 1.0 - num16;
					object obj29 = 0;
					double num21 = 0.0;
					double num22 = 0.0;
					double num23 = 0.0;
					double num24 = 0.0;
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+28]
					double num25 = 0.0;
					// not recovered: Unmanaged memory load: [v571 @ X8_v20+24]
					double num26 = 0.0;
					// not recovered: Unmanaged memory load: [A1DF48]
					double num27 = 0.0;
					float[] array3 = array;
					while (true)
					{
						object obj30 = obj29;
						// not recovered: Unmanaged memory load: [A1DAA8]
						object obj31 = obj30 / 0;
						float num28 = _0024QfHLTK();
						object obj32 = 0 - obj31;
						double num29 = (double)obj32;
						// not recovered: Unmanaged memory load: [v571 @ X8_v20+24]
						double num30 = num29 / 0.0;
						// not recovered: Method not found @3AE3DA0
						if (array == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v571 @ X8_v20+2C]
						object obj33 = obj32 / 0;
						// not recovered: Method not found @3AE3DA0
						bool flag8 = (nint)obj29 < array.Length;
						object obj34 = !flag8;
						if (obj34 == null)
						{
							float num31 = num28 - (float)num23;
							double num32 = (double)obj31;
							// not recovered: Unmanaged memory load: [A1D9F8]
							double num33 = num32 / 0.0;
							double num34 = num18 * (double)num31;
							num23 += num34;
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+28]
							double num35 = 0.0 * num23;
							double num36 = (double)obj33 * num35;
							bool flag9 = num33 < 0.0;
							double num37 = 0.0;
							if (!flag9)
							{
								bool flag10 = num33 > 1.0;
								num37 = 1.0;
								if (!flag10)
								{
									num37 = num33;
								}
							}
							double num38 = (double)obj26 * num37;
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+38]
							double num39 = 0.0 + num38;
							double num40 = num39;
							// not recovered: Unmanaged memory load: [A1D708]
							double num41 = num40 * 0.0;
							double num42 = num41;
							// not recovered: Unmanaged memory load: [A1DAA8]
							double num43 = num42 / 0.0;
							num24 += num43;
							// not recovered: Method not found @3AE3DE0
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+40]
							object obj35 = obj32 / 0;
							// not recovered: Method not found @3AE3DA0
							// not recovered: Unmanaged memory load: [v571 @ X8_v20+48]
							object obj36 = obj32 / 0;
							// not recovered: Method not found @3AE3DA0
							// not recovered: Unmanaged memory load: [A1E01C]
							object obj37 = obj31 / 0;
							// not recovered: Method not found @3AE3DA0
							bool flag11 = (nint)obj29 < array.Length;
							object obj38 = !flag11;
							if (obj38 == null)
							{
								if (array2 == null)
								{
									break;
								}
								bool flag12 = (nint)obj29 < array2.Length;
								object obj39 = !flag12;
								if (obj39 == null)
								{
									float num44 = num28 - (float)num22;
									double num45 = num19 * (double)num44;
									float num46 = num28 - 0f;
									num22 += num45;
									double num47 = num22 - num21;
									double num48 = num20 * num47;
									float num49 = num46;
									// not recovered: Unmanaged memory load: [A1DF48]
									float num50 = num49 * 0f;
									num21 += num48;
									// not recovered: Unmanaged memory load: [v571 @ X8_v20+20]
									float num51 = 0f * num50;
									// not recovered: Unmanaged memory load: [v571 @ X8_v20+34]
									double num52 = 0.0 * num24;
									double num53 = num21 * 3.0;
									float num54 = (float)num30 * num51;
									num26 = (double)obj35 * num52;
									// not recovered: Unmanaged memory load: [v571 @ X8_v20+44]
									double num55 = 0.0 * num53;
									double num56 = 1.0 - (double)obj37;
									num27 = (double)obj36 * num55;
									float num57 = num54 + (float)num36;
									double num58 = num56 * num27;
									float num59 = num57 + (float)num26;
									double num60 = num58 + (double)num59;
									obj29++;
									bool flag13 = obj20 != obj29;
									num25 = num36;
									if (flag13)
									{
										continue;
									}
									goto IL_0704;
								}
							}
						}
						goto IL_0783;
					}
				}
			}
		}
		goto IL_0791;
		IL_0783:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0791;
		IL_0704:
		// not recovered: Unmanaged memory load: [A1DECC]
		nint num61 = 0;
		// not recovered: Unmanaged memory load: [A1DE08]
		_0024fkOvvi(array2, array, num61, 0f);
		// not recovered: Unmanaged memory load: [A1D944]
		nint num62 = 0;
		// not recovered: Unmanaged memory load: [A1DEB0]
		_0024fkOvvi(array2, array, num62, 0f);
		// not recovered: Unmanaged memory load: [A1DB74]
		_0024vfwRdo(array2, 0f);
		return _0024fwBrCc(text2, array2);
		IL_0791:
		return (AudioClip)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000D77")]
	[Address(RVA = "0x19CB164", Offset = "0x19C7164", Length = "0x1C34")]
	public static AudioClip _0024syCyPo(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v4+8]
		System.__Canon value;
		float _3;
		double num2;
		float _4;
		float _5;
		float num3;
		float[] array2;
		float num4;
		float _7;
		float _8;
		float num8;
		float[] array4;
		float _9;
		float _10;
		double num15;
		float _11;
		float[] array8;
		float[] array10;
		float num29;
		float num30;
		float[] array22;
		float[] _15;
		float[] array29;
		float _16;
		float _17;
		float[] _18;
		float _24;
		float _25;
		float num87;
		double num89;
		float[] array58;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD6628]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v56 @ X8_v4+8]
			if (((Dictionary<System.__Canon, System.__Canon>)0).TryGetValue((System.__Canon)(object)_1, out value))
			{
				bool flag = (UnityEngine.Object)(object)value;
				bool flag2 = !flag;
				object obj5 = !flag2;
				if (obj5 != null)
				{
					goto IL_0100;
				}
			}
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v664 @ X8_v10+98]
			object obj7 = 0;
			if (obj7 != null)
			{
				if (((Dictionary<System.__Canon, System.__Canon>)obj7).TryGetValue((System.__Canon)(object)_1, out value))
				{
					goto IL_0100;
				}
				if (_1 != null)
				{
					if (_1._stringLength > 7)
					{
						if (_1._stringLength <= 10)
						{
							if (_1._stringLength != 8)
							{
								if (_1._stringLength != 9)
								{
									if (_1._stringLength == 10)
									{
										char c = _1[6];
										int num = c & 0xFFFF;
										if (num != 100)
										{
											if (num != 104)
											{
												bool flag3 = num != 119;
												bool flag4 = (byte)c != 0;
												if (!flag3)
												{
													// not recovered: Unmanaged memory load: [3CD66E8]
													object obj8 = 0;
													if (_1 == (string)obj8)
													{
														// not recovered: Unmanaged memory load: [A1DB10]
														float[] array = _0024Hnqvgp(0f);
														// not recovered: Unmanaged memory load: [3CD47E0]
														object obj9 = 0;
														// not recovered: Unknown call target operand: "SzArrayNew"
														// not recovered: Method not found @15D4EBC
														// not recovered: Unmanaged memory load: [A1D7F0]
														float[] _2 = default;
														_0024UaSbmV(array, 0f, 1f, 0f, _2);
														// not recovered: Unmanaged memory load: [A1E014]
														_3 = 0f;
														// not recovered: Unmanaged memory load: [A1DF3C]
														num2 = 0.0;
														// not recovered: Unmanaged memory load: [A1DD84]
														_4 = 0f;
														_5 = 0f;
														num3 = 1.1488461E+09f;
														array2 = array;
														goto IL_30ed;
													}
												}
											}
											else
											{
												// not recovered: Unmanaged memory load: [3CD6738]
												object obj10 = 0;
												if (_1 == (string)obj10)
												{
													// not recovered: Unmanaged memory load: [A1DB10]
													float[] array3 = _0024Hnqvgp(0f);
													// not recovered: Unmanaged memory load: [3CD47E0]
													object obj11 = 0;
													// not recovered: Unknown call target operand: "SzArrayNew"
													// not recovered: Method not found @15D4EBC
													// not recovered: Unmanaged memory load: [A1DE4C]
													num4 = 0f;
													// not recovered: Unmanaged memory load: [A1D790]
													nint num5 = 0;
													// not recovered: Unmanaged memory load: [A1DE4C]
													float[] _6 = default;
													_0024UaSbmV(array3, 0f, num5, 0f, _6);
													// not recovered: Unmanaged memory load: [A1D99C]
													nint num6 = 0;
													// not recovered: Unmanaged memory load: [A1DEB8]
													nint num7 = 0;
													// not recovered: Unmanaged memory load: [A1DAE0]
													_0024JFbnSK(array3, 0f, num6, num7, 0f, 8000f);
													_7 = 0.25f;
													_8 = 0f;
													num8 = 1.1248599E+09f;
													array4 = array3;
													goto IL_3330;
												}
											}
										}
										else
										{
											// not recovered: Unmanaged memory load: [3CD66E0]
											object obj12 = 0;
											if (_1 == (string)obj12)
											{
												// not recovered: Unmanaged memory load: [A1DEB0]
												float[] array5 = _0024Hnqvgp(0f);
												// not recovered: Unmanaged memory load: [A1DF48]
												nint num9 = 0;
												// not recovered: Unmanaged memory load: [A1E014]
												_0024CRHTYU(array5, 0f, num9, 75f, 0f);
												// not recovered: Unmanaged memory load: [A1DD50]
												nint num10 = 0;
												// not recovered: Unmanaged memory load: [A1DF48]
												_0024JFbnSK(array5, 0f, num10, 0f, 150f, 900f);
												// not recovered: Unmanaged memory load: [A1DE4C]
												_5 = 0f;
												// not recovered: Unmanaged memory load: [A1D9F8]
												_3 = 0f;
												// not recovered: Unmanaged memory load: [A1E024]
												_4 = 0f;
												_9 = 1.1422925E+09f;
												num2 = 0.25;
												array2 = array5;
												goto IL_32d6;
											}
										}
									}
								}
								else
								{
									char c2 = _1[8];
									int num11 = c2 & 0xFFFF;
									object obj15;
									if (num11 != 48)
									{
										if (num11 != 49)
										{
											bool flag5 = num11 != 107;
											bool flag4 = (byte)c2 != 0;
											if (!flag5)
											{
												// not recovered: Unmanaged memory load: [3CD64F0]
												object obj13 = 0;
												if (_1 == (string)obj13)
												{
													// not recovered: Unmanaged memory load: [A1DEB0]
													float[] array6 = _0024Hnqvgp(0f);
													// not recovered: Unmanaged memory load: [3CD47E0]
													object obj14 = 0;
													// not recovered: Unknown call target operand: "SzArrayNew"
													float[] array7 = default;
													if (array7 == null)
													{
														goto IL_30c4;
													}
													if (array7.Length != 0)
													{
														bool flag6 = array7.Length == 1;
														array7[0] = 1.1578409E+09f;
														if (!flag6)
														{
															array7[1] = 1.1635753E+09f;
															// not recovered: Unmanaged memory load: [A1DBB4]
															_0024UaSbmV(array6, 0f, 0.5f, 0f, array7);
															// not recovered: Unmanaged memory load: [A1E020]
															nint num12 = 0;
															// not recovered: Unmanaged memory load: [A1DBD8]
															nint num13 = 0;
															// not recovered: Unmanaged memory load: [A1DC98]
															nint num14 = 0;
															// not recovered: Unmanaged memory load: [A1DD84]
															_0024JFbnSK(array6, num12, num13, num14, 2000f, 0f);
															// not recovered: Unknown call target operand: "SzArrayNew"
															// not recovered: Method not found @15D4EBC
															// not recovered: Unmanaged memory load: [A1DCD8]
															_10 = 0f;
															// not recovered: Unmanaged memory load: [A1DF3C]
															num15 = 0.0;
															// not recovered: Unmanaged memory load: [A1DC64]
															_11 = 0f;
															float[] array9 = default;
															array8 = array9;
															array10 = array6;
															goto IL_311c;
														}
													}
													goto IL_30d2;
												}
											}
											goto IL_309d;
										}
										// not recovered: Unmanaged memory load: [3CD6720]
										obj15 = 0;
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CD66F0]
										obj15 = 0;
									}
									if (_1 == (string)obj15)
									{
										// not recovered: Unmanaged memory load: [A1D90C]
										float[] array11 = _0024Hnqvgp(0f);
										// not recovered: Unmanaged memory load: [3CD47E0]
										object obj16 = 0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										float[] array12 = default;
										if (array12 == null)
										{
											goto IL_30c4;
										}
										if (array12.Length != 0)
										{
											bool flag7 = array12.Length == 1;
											array12[0] = 1.1572347E+09f;
											if (!flag7)
											{
												array12[1] = 1.1660247E+09f;
												// not recovered: Unmanaged memory load: [A1DF48]
												nint num16 = 0;
												// not recovered: Unmanaged memory load: [A1DC64]
												_0024UaSbmV(array11, 0f, num16, 0f, array12);
												char c3 = _1[8];
												int num17 = c3 & 0xFFFF;
												float num18;
												if (num17 == 48)
												{
													num18 = 1.1639849E+09f;
												}
												else
												{
													// not recovered: Unmanaged memory load: [A1DA50]
													num18 = 0f;
												}
												char c4 = _1[8];
												int num19 = c4 & 0xFFFF;
												object obj17 = 10600448 + 1368;
												object obj18 = num19 - 48;
												bool flag8 = obj18 == null;
												// not recovered: Unmanaged memory load: [A1DBB4]
												nint num20 = 0;
												float _12 = num18;
												// not recovered: Unmanaged memory load: [v1285 @ X9_v104+v1320 @ Z_v82 (System.Boolean)*4]
												_0024fVDAVY(array11, num20, _12, 0f);
												array4 = array11;
												goto IL_31dd;
											}
										}
										goto IL_30d2;
									}
								}
							}
							else
							{
								char c5 = _1[0];
								int num21 = c5 & 0xFFFF;
								if (num21 != 98)
								{
									if (num21 != 99)
									{
										bool flag9 = num21 != 112;
										bool flag4 = (byte)c5 != 0;
										if (!flag9)
										{
											// not recovered: Unmanaged memory load: [3CD6510]
											object obj19 = 0;
											if (_1 == (string)obj19)
											{
												// not recovered: Unmanaged memory load: [A1E028]
												float[] array13 = _0024Hnqvgp(0f);
												// not recovered: Unmanaged memory load: [A1DD50]
												nint num22 = 0;
												// not recovered: Unmanaged memory load: [A1DF3C]
												nint num23 = 0;
												// not recovered: Unmanaged memory load: [A1DD04]
												_0024JFbnSK(array13, 0f, num22, num23, 800f, 0f);
												// not recovered: Unmanaged memory load: [3CD47E0]
												object obj20 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												// not recovered: Method not found @15D4EBC
												// not recovered: Unmanaged memory load: [A1DCF4]
												_10 = 0f;
												// not recovered: Unmanaged memory load: [A1D790]
												num15 = 0.0;
												// not recovered: Unmanaged memory load: [A1E014]
												_11 = 0f;
												float[] array14 = default;
												array8 = array14;
												array10 = array13;
												goto IL_311c;
											}
										}
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CD6508]
										object obj21 = 0;
										if (_1 == (string)obj21)
										{
											// not recovered: Unmanaged memory load: [A1D9F4]
											float[] array15 = _0024Hnqvgp(0f);
											// not recovered: Unmanaged memory load: [3CD47E0]
											object obj22 = 0;
											// not recovered: Unknown call target operand: "SzArrayNew"
											// not recovered: Method not found @15D4EBC
											// not recovered: Unmanaged memory load: [A1D790]
											num15 = 0.0;
											// not recovered: Unmanaged memory load: [A1DE44]
											_11 = 0f;
											_10 = 0f;
											float[] array16 = default;
											array8 = array16;
											array10 = array15;
											goto IL_311c;
										}
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD64E0]
									object obj23 = 0;
									if (_1 == (string)obj23)
									{
										float[] array17 = _0024Hnqvgp(0.25f);
										// not recovered: Unmanaged memory load: [3CD47E0]
										object obj24 = 0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										float[] array18 = default;
										if (array18 == null)
										{
											goto IL_30c4;
										}
										if (array18.Length != 0)
										{
											bool flag10 = array18.Length == 1;
											array18[0] = 1.1572347E+09f;
											if (!flag10)
											{
												array18[1] = 1.1623465E+09f;
												// not recovered: Unmanaged memory load: [A1DC64]
												_0024UaSbmV(array17, 0f, 0.5f, 0f, array18);
												// not recovered: Unmanaged memory load: [A1E014]
												nint num24 = 0;
												// not recovered: Unmanaged memory load: [A1DDC8]
												nint num25 = 0;
												// not recovered: Unmanaged memory load: [A1DC98]
												nint num26 = 0;
												// not recovered: Unmanaged memory load: [A1DAE0]
												nint num27 = 0;
												// not recovered: Unmanaged memory load: [A1DDD4]
												_0024JFbnSK(array17, num24, num25, num26, num27, 0f);
												// not recovered: Unknown call target operand: "SzArrayNew"
												// not recovered: Method not found @15D4EBC
												// not recovered: Unmanaged memory load: [A1DAC0]
												_10 = 0f;
												// not recovered: Unmanaged memory load: [A1DE4C]
												_11 = 0f;
												float[] array19 = default;
												array8 = array19;
												array10 = array17;
												goto IL_317e;
											}
										}
										goto IL_30d2;
									}
								}
							}
						}
						else if (_1._stringLength != 11)
						{
							if (_1._stringLength != 12)
							{
								if (_1._stringLength == 13)
								{
									// not recovered: Unmanaged memory load: [3CD66D0]
									object obj25 = 0;
									if (_1 == (string)obj25)
									{
										// not recovered: Unmanaged memory load: [A1DAC0]
										float[] array20 = _0024Hnqvgp(0f);
										// not recovered: Unmanaged memory load: [3CD47E0]
										object obj26 = 0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										// not recovered: Method not found @15D4EBC
										// not recovered: Unmanaged memory load: [A1D960]
										nint num28 = 0;
										// not recovered: Unmanaged memory load: [A1DC30]
										float[] _13 = default;
										_0024UaSbmV(array20, 0f, num28, 0f, _13);
										// not recovered: Unmanaged memory load: [A1DE44]
										_3 = 0f;
										// not recovered: Unmanaged memory load: [A1DE08]
										num2 = 0.0;
										num29 = 1.1455693E+09f;
										_5 = 0f;
										num30 = 1.1656233E+09f;
										array2 = array20;
										goto IL_3107;
									}
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD64E8]
								object obj27 = 0;
								if (_1 == (string)obj27)
								{
									// not recovered: Unmanaged memory load: [A1DB10]
									float[] array21 = _0024Hnqvgp(0f);
									// not recovered: Unmanaged memory load: [A1DE44]
									nint num31 = 0;
									// not recovered: Unmanaged memory load: [A1DB10]
									nint num32 = 0;
									// not recovered: Unmanaged memory load: [A1DD84]
									_0024JFbnSK(array21, 0f, num31, num32, 2000f, 0f);
									// not recovered: Unmanaged memory load: [3CD47E0]
									object obj28 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Method not found @15D4EBC
									// not recovered: Unmanaged memory load: [A1D7F0]
									_10 = 0f;
									// not recovered: Unmanaged memory load: [A1D7F0]
									_11 = 0f;
									num15 = 1.0;
									array22 = array21;
									float[] array23 = default;
									array8 = array23;
									array10 = array21;
									goto IL_3129;
								}
							}
						}
						else
						{
							char c6 = _1[0];
							int num33 = c6 & 0xFFFF;
							if (num33 != 98)
							{
								if (num33 != 105)
								{
									bool flag11 = num33 != 112;
									bool flag4 = (byte)c6 != 0;
									if (!flag11)
									{
										// not recovered: Unmanaged memory load: [3CD6518]
										object obj29 = 0;
										if (_1 == (string)obj29)
										{
											// not recovered: Unmanaged memory load: [A1DB10]
											float[] array24 = _0024Hnqvgp(0f);
											// not recovered: Unmanaged memory load: [A1DFE0]
											nint num34 = 0;
											// not recovered: Unmanaged memory load: [A1DC98]
											nint num35 = 0;
											// not recovered: Unmanaged memory load: [A1DD04]
											_0024JFbnSK(array24, 0f, num34, num35, 800f, 0f);
											// not recovered: Unmanaged memory load: [3CD47E0]
											object obj30 = 0;
											// not recovered: Unknown call target operand: "SzArrayNew"
											// not recovered: Method not found @15D4EBC
											// not recovered: Unmanaged memory load: [A1DBD8]
											_10 = 0f;
											// not recovered: Unmanaged memory load: [A1E014]
											_11 = 0f;
											num15 = 1.0;
											float[] array25 = default;
											array8 = array25;
											array10 = array24;
											goto IL_311c;
										}
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD6728]
									object obj31 = 0;
									if (_1 == (string)obj31)
									{
										// not recovered: Unmanaged memory load: [A1DEB0]
										float[] array26 = _0024Hnqvgp(0f);
										// not recovered: Unmanaged memory load: [A1D960]
										nint num36 = 0;
										// not recovered: Unmanaged memory load: [A1D7F0]
										_0024CRHTYU(array26, 0f, num36, 95f, 0f);
										// not recovered: Unmanaged memory load: [A1DBBC]
										_3 = 0f;
										// not recovered: Unmanaged memory load: [A1D90C]
										num2 = 0.0;
										num29 = 1.1320689E+09f;
										_5 = 0f;
										num30 = 1.1523195E+09f;
										array2 = array26;
										goto IL_3107;
									}
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD64F8]
								object obj32 = 0;
								if (_1 == (string)obj32)
								{
									float[] array27 = _0024Hnqvgp(0.25f);
									// not recovered: Unmanaged memory load: [A1DCDC]
									nint num37 = 0;
									// not recovered: Unmanaged memory load: [A1DE08]
									nint num38 = 0;
									// not recovered: Unmanaged memory load: [A1DAE0]
									nint num39 = 0;
									// not recovered: Unmanaged memory load: [A1DDD4]
									_0024JFbnSK(array27, 0f, num37, num38, num39, 0f);
									// not recovered: Unmanaged memory load: [3CD47E0]
									object obj33 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Method not found @15D4EBC
									// not recovered: Unmanaged memory load: [A1DD50]
									nint num40 = 0;
									// not recovered: Unmanaged memory load: [A1D960]
									nint num41 = 0;
									// not recovered: Unmanaged memory load: [A1DE44]
									float[] _14 = default;
									_0024UaSbmV(array27, num40, num41, 0f, _14);
									// not recovered: Unknown call target operand: "SzArrayNew"
									float[] array28 = default;
									if (array28 == null)
									{
										goto IL_30c4;
									}
									if (array28.Length != 0)
									{
										bool flag12 = array28.Length == 1;
										array28[0] = 1.1572347E+09f;
										if (!flag12)
										{
											array28[1] = 1.1623465E+09f;
											// not recovered: Unmanaged memory load: [A1DC64]
											_11 = 0f;
											// not recovered: Unmanaged memory load: [A1D9F4]
											_10 = 0f;
											_15 = array28;
											array29 = array27;
											goto IL_32f4;
										}
									}
									goto IL_30d2;
								}
							}
						}
					}
					else if (_1._stringLength > 4)
					{
						if (_1._stringLength != 5)
						{
							if (_1._stringLength != 6)
							{
								if (_1._stringLength != 7)
								{
									goto IL_309d;
								}
								char c7 = _1[0];
								int num42 = c7 & 0xFFFF;
								if (num42 != 99)
								{
									if (num42 != 105)
									{
										bool flag13 = num42 != 115;
										bool flag4 = (byte)c7 != 0;
										if (!flag13)
										{
											// not recovered: Unmanaged memory load: [3CD6528]
											object obj34 = 0;
											if (_1 == (string)obj34)
											{
												// not recovered: Unmanaged memory load: [A1D9F8]
												float[] array30 = _0024Hnqvgp(0f);
												// not recovered: Unmanaged memory load: [A1E014]
												nint num43 = 0;
												// not recovered: Unmanaged memory load: [A1DD04]
												_0024JFbnSK(array30, 0f, num43, 0.25f, 1000f, 0f);
												// not recovered: Unmanaged memory load: [3CD47E0]
												object obj35 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												float[] array31 = default;
												if (array31 == null)
												{
													goto IL_30c4;
												}
												if (array31.Length != 0)
												{
													bool flag14 = array31.Length == 1;
													array31[0] = 1.1531387E+09f;
													if (!flag14)
													{
														// not recovered: Unmanaged memory load: [A1D90C]
														_16 = 0f;
														// not recovered: Unmanaged memory load: [A1DC64]
														_11 = 0f;
														array31[1] = 1.1598889E+09f;
														// not recovered: Unmanaged memory load: [A1DFE8]
														_10 = 0f;
														_15 = array31;
														array4 = array30;
														goto IL_30fa;
													}
												}
												goto IL_30d2;
											}
										}
										goto IL_309d;
									}
									// not recovered: Unmanaged memory load: [3CD66B8]
									object obj36 = 0;
									bool flag15 = _1 == (string)obj36;
									bool flag16 = !flag15;
									object obj37 = !flag16;
									object obj38 = 0;
									if (obj37 == null)
									{
										// not recovered: Unmanaged memory load: [3CD66C8]
										object obj39 = 0;
										flag15 = _1 == (string)obj39;
										bool flag17 = !flag15;
										obj38 = 0;
										bool flag4 = flag15;
										if (flag17)
										{
											goto IL_309d;
										}
									}
									float[] array32 = _0024Hnqvgp(0.25f);
									// not recovered: Unmanaged memory load: [A1DBBC]
									nint num44 = 0;
									// not recovered: Unmanaged memory load: [A1DD04]
									_0024JFbnSK(array32, 0f, num44, 0.5f, 300f, 0f);
									// not recovered: Unmanaged memory load: [3CD47E0]
									object obj40 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									char c8 = _1[6];
									float[] array33 = default;
									if (array33 == null)
									{
										goto IL_30c4;
									}
									if (array33.Length != 0)
									{
										int num45 = c8 & 0xFFFF;
										bool flag18 = array33.Length == 1;
										object obj41 = num45 - 48;
										object obj42 = obj41 * 1133903872;
										object obj43 = obj42 + 1143930880;
										array33[0] = (float)obj43;
										if (!flag18)
										{
											// not recovered: Unmanaged memory load: [A1DE4C]
											_11 = 0f;
											array33[1] = 1.1531387E+09f;
											// not recovered: Unmanaged memory load: [A1DF3C]
											num15 = 0.0;
											_10 = 0f;
											array8 = array33;
											array10 = array32;
											goto IL_311c;
										}
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD6520]
									object obj44 = 0;
									if (!(_1 == (string)obj44))
									{
										goto IL_309d;
									}
									// not recovered: Unmanaged memory load: [A1DD3C]
									float[] array34 = _0024Hnqvgp(0f);
									// not recovered: Unmanaged memory load: [3CD47E0]
									object obj45 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									float[] array35 = default;
									if (array35 == null)
									{
										goto IL_30c4;
									}
									if (array35.Length != 0)
									{
										bool flag19 = array35.Length == 1;
										array35[0] = 1.1539579E+09f;
										if (!flag19)
										{
											array35[1] = 1.1602985E+09f;
											// not recovered: Unmanaged memory load: [A1DBD0]
											_0024UaSbmV(array34, 0f, 0.5f, 0f, array35);
											// not recovered: Unmanaged memory load: [A1DD50]
											_3 = 0f;
											// not recovered: Unmanaged memory load: [A1DBB4]
											_5 = 0f;
											// not recovered: Unmanaged memory load: [A1DB10]
											num2 = 0.0;
											// not recovered: Unmanaged memory load: [A1DD84]
											_4 = 0f;
											num3 = 1.1572347E+09f;
											array2 = array34;
											goto IL_30ed;
										}
									}
								}
							}
							else
							{
								char c9 = _1[5];
								int num46 = c9 & 0xFFFF;
								object obj50;
								if (num46 > 49)
								{
									if (num46 != 50)
									{
										if (num46 != 114)
										{
											bool flag20 = num46 != 116;
											bool flag4 = (byte)c9 != 0;
											if (!flag20)
											{
												// not recovered: Unmanaged memory load: [3CD63E8]
												object obj46 = 0;
												if (_1 == (string)obj46)
												{
													float[] array36 = _0024Hnqvgp(0.25f);
													// not recovered: Unmanaged memory load: [3CD47E0]
													object obj47 = 0;
													// not recovered: Unknown call target operand: "SzArrayNew"
													float[] array37 = default;
													if (array37 == null)
													{
														goto IL_30c4;
													}
													if (array37.Length != 0)
													{
														bool flag21 = array37.Length == 1;
														array37[0] = 1.1555963E+09f;
														if (!flag21)
														{
															array37[1] = 1.1611177E+09f;
															// not recovered: Unmanaged memory load: [A1DF18]
															nint num47 = 0;
															// not recovered: Unmanaged memory load: [A1DBB4]
															_0024UaSbmV(array36, 0f, num47, 0f, array37);
															// not recovered: Unmanaged memory load: [A1DBB4]
															nint num48 = 0;
															// not recovered: Unmanaged memory load: [A1DCDC]
															nint num49 = 0;
															// not recovered: Unmanaged memory load: [A1DAE0]
															nint num50 = 0;
															// not recovered: Unmanaged memory load: [A1DDD4]
															_0024JFbnSK(array36, num48, num49, 0.25f, num50, 0f);
															// not recovered: Unknown call target operand: "SzArrayNew"
															// not recovered: Method not found @15D4EBC
															// not recovered: Unmanaged memory load: [A1DDC8]
															_10 = 0f;
															// not recovered: Unmanaged memory load: [A1DF3C]
															num15 = 0.0;
															// not recovered: Unmanaged memory load: [A1DE4C]
															_11 = 0f;
															float[] array38 = default;
															array8 = array38;
															array10 = array36;
															goto IL_311c;
														}
													}
													goto IL_30d2;
												}
											}
										}
										else
										{
											// not recovered: Unmanaged memory load: [3CD6708]
											object obj48 = 0;
											if (_1 == (string)obj48)
											{
												// not recovered: Unmanaged memory load: [A1DCDC]
												float[] array39 = _0024Hnqvgp(0f);
												// not recovered: Unmanaged memory load: [3CD47E0]
												object obj49 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												float[] array40 = default;
												if (array40 == null)
												{
													goto IL_30c4;
												}
												if (array40.Length != 0)
												{
													bool flag22 = array40.Length == 1;
													array40[0] = 1.1615273E+09f;
													if (!flag22)
													{
														array40[1] = 1.1668439E+09f;
														// not recovered: Unmanaged memory load: [A1DE4C]
														_11 = 0f;
														_10 = 0f;
														_15 = array40;
														array29 = array39;
														goto IL_32f4;
													}
												}
												goto IL_30d2;
											}
										}
										goto IL_309d;
									}
									// not recovered: Unmanaged memory load: [3CD6710]
									obj50 = 0;
								}
								else if (num46 != 48)
								{
									bool flag23 = num46 != 49;
									bool flag4 = (byte)c9 != 0;
									if (flag23)
									{
										goto IL_309d;
									}
									// not recovered: Unmanaged memory load: [3CD6758]
									obj50 = 0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD66C0]
									obj50 = 0;
								}
								if (!(_1 == (string)obj50))
								{
									goto IL_309d;
								}
								// not recovered: Unmanaged memory load: [A1E028]
								float[] array41 = _0024Hnqvgp(0f);
								char c10 = _1[5];
								// not recovered: Unmanaged memory load: [3CD47E0]
								object obj51 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								float[] array42 = default;
								if (array42 == null)
								{
									goto IL_30c4;
								}
								if (array42.Length != 0)
								{
									int num51 = c10 & 0xFFFF;
									bool flag24 = array42.Length == 1;
									object obj52 = num51 - 48;
									// not recovered: Unmanaged memory load: [A1DFE0]
									object obj53 = obj52 * 0;
									double num52 = (double)obj53 + 1.0;
									double num53 = num52;
									// not recovered: Unmanaged memory load: [A1DFF0]
									double num54 = num53 * 0.0;
									array42[0] = (float)num54;
									if (!flag24)
									{
										bool flag25 = array42.Length < 2;
										object obj54 = !flag25;
										object obj55 = array42.Length - 2;
										bool flag26 = obj55 == null;
										double num55 = num52;
										// not recovered: Unmanaged memory load: [A1D8CC]
										double num56 = num55 * 0.0;
										array42[1] = (float)num56;
										object obj56 = ~obj54;
										object obj57 = obj56 | flag26;
										if (obj57 == null)
										{
											bool flag27 = array42.Length == 3;
											double num57 = num52;
											// not recovered: Unmanaged memory load: [A1DB24]
											double num58 = num57 * 0.0;
											array42[2] = (float)num58;
											if (!flag27)
											{
												double num59 = num52;
												// not recovered: Unmanaged memory load: [A1E03C]
												double num60 = num59 * 0.0;
												array42[3] = (float)num60;
												// not recovered: Unmanaged memory load: [A1DF18]
												nint num61 = 0;
												// not recovered: Unmanaged memory load: [A1D99C]
												_0024UaSbmV(array41, 0f, num61, 0f, array42);
												// not recovered: Unknown call target operand: "SzArrayNew"
												float[] array43 = default;
												if (array43 == null)
												{
													goto IL_30c4;
												}
												if (array43.Length != 0)
												{
													bool flag28 = array43.Length == 1;
													double num62 = num52;
													// not recovered: Unmanaged memory load: [A1DD08]
													double num63 = num62 * 0.0;
													array43[0] = (float)num63;
													if (!flag28)
													{
														// not recovered: Unmanaged memory load: [A1DAC0]
														_16 = 0f;
														// not recovered: Unmanaged memory load: [A1E014]
														_11 = 0f;
														double num64 = num52;
														// not recovered: Unmanaged memory load: [A1DAE4]
														double num65 = num64 * 0.0;
														array43[1] = (float)num65;
														// not recovered: Unmanaged memory load: [A1D7F0]
														_10 = 0f;
														_15 = array43;
														array4 = array41;
														goto IL_30fa;
													}
												}
											}
										}
									}
								}
							}
							goto IL_30d2;
						}
						char c11 = _1[4];
						int num66 = c11 & 0xFFFF;
						bool flag29 = num66 < 104;
						object obj58 = !flag29;
						object obj59 = num66 - 104;
						bool flag30 = obj59 == null;
						object obj60 = !flag30;
						object obj61 = obj58 & obj60;
						if (obj61 == null)
						{
							object obj65;
							if (num66 != 48)
							{
								if (num66 != 49)
								{
									if (num66 != 50)
									{
										int num67 = c11 & 0xFFFF;
										if (num67 != 101)
										{
											bool flag31 = num67 != 104;
											bool flag4 = (byte)c11 != 0;
											if (!flag31)
											{
												// not recovered: Unmanaged memory load: [3CD63E0]
												object obj62 = 0;
												if (_1 == (string)obj62)
												{
													// not recovered: Unmanaged memory load: [A1DD3C]
													float[] array44 = _0024Hnqvgp(0f);
													// not recovered: Unmanaged memory load: [A1D9F8]
													_3 = 0f;
													// not recovered: Unmanaged memory load: [A1DE08]
													_17 = 0f;
													// not recovered: Unmanaged memory load: [A1DAE0]
													_4 = 0f;
													_9 = 1.1339039E+09f;
													_5 = 0f;
													_18 = array44;
													array4 = array44;
													goto IL_330e;
												}
											}
										}
										else
										{
											// not recovered: Unmanaged memory load: [3CD66F8]
											object obj63 = 0;
											if (_1 == (string)obj63)
											{
												// not recovered: Unmanaged memory load: [A1DE08]
												float[] array45 = _0024Hnqvgp(0f);
												// not recovered: Unmanaged memory load: [3CD47E0]
												object obj64 = 0;
												// not recovered: Unknown call target operand: "SzArrayNew"
												// not recovered: Method not found @15D4EBC
												// not recovered: Unmanaged memory load: [A1DBBC]
												num4 = 0f;
												// not recovered: Unmanaged memory load: [A1D790]
												nint num68 = 0;
												// not recovered: Unmanaged memory load: [A1DBBC]
												float[] _19 = default;
												_0024UaSbmV(array45, 0f, num68, 0f, _19);
												// not recovered: Unmanaged memory load: [A1D90C]
												_7 = 0f;
												_8 = 0f;
												num8 = 1.1217142E+09f;
												array4 = array45;
												goto IL_3330;
											}
										}
										goto IL_309d;
									}
									// not recovered: Unmanaged memory load: [3CD66D8]
									obj65 = 0;
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD6750]
									obj65 = 0;
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD6718]
								obj65 = 0;
							}
							if (_1 == (string)obj65)
							{
								// not recovered: Unmanaged memory load: [A1DD88]
								float[] array46 = _0024Hnqvgp(0f);
								char c12 = _1[4];
								int num69 = c12 & 0xFFFF;
								object obj66 = num69 - 48;
								char c13 = _1[4];
								int num70 = c13 & 0xFFFF;
								object obj67 = num70 - 48;
								object obj68 = obj66 * 1135542272;
								object obj69 = obj67 * 1123024896;
								float num71 = (float)obj68;
								// not recovered: Unmanaged memory load: [A1D848]
								float _20 = num71 + 0f;
								float num72 = (float)obj69;
								// not recovered: Unmanaged memory load: [A1DB28]
								float _21 = num72 + 0f;
								_0024wZWgVk(array46, _20, _21);
								array4 = array46;
								goto IL_31dd;
							}
						}
						else if (num66 != 107)
						{
							if (num66 != 110)
							{
								bool flag32 = num66 != 112;
								bool flag4 = (byte)c11 != 0;
								if (!flag32)
								{
									// not recovered: Unmanaged memory load: [3CD63F8]
									object obj70 = 0;
									if (_1 == (string)obj70)
									{
										// not recovered: Unmanaged memory load: [A1DF18]
										float[] array47 = _0024Hnqvgp(0f);
										// not recovered: Unmanaged memory load: [A1D9F8]
										nint num73 = 0;
										// not recovered: Unmanaged memory load: [A1DEB8]
										nint num74 = 0;
										// not recovered: Unmanaged memory load: [A1DDD4]
										_0024JFbnSK(array47, 0f, num73, num74, 400f, 0f);
										// not recovered: Unmanaged memory load: [A1D9F4]
										nint num75 = 0;
										// not recovered: Unmanaged memory load: [A1DDC8]
										nint num76 = 0;
										// not recovered: Unmanaged memory load: [A1DDD4]
										_0024JFbnSK(array47, num75, num76, 0.5f, 400f, 0f);
										// not recovered: Unmanaged memory load: [3CD47E0]
										object obj71 = 0;
										// not recovered: Unknown call target operand: "SzArrayNew"
										// not recovered: Method not found @15D4EBC
										// not recovered: Unmanaged memory load: [A1D83C]
										_10 = 0f;
										// not recovered: Unmanaged memory load: [A1DE44]
										_11 = 0f;
										float[] array48 = default;
										array8 = array48;
										array10 = array47;
										goto IL_317e;
									}
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD6500]
								object obj72 = 0;
								if (_1 == (string)obj72)
								{
									float[] array49 = _0024Hnqvgp(0.25f);
									// not recovered: Unmanaged memory load: [A1D99C]
									nint num77 = 0;
									// not recovered: Unmanaged memory load: [A1DB10]
									nint num78 = 0;
									// not recovered: Unmanaged memory load: [A1D718]
									_0024JFbnSK(array49, 0f, num77, num78, 1200f, 0f);
									// not recovered: Unmanaged memory load: [3CD47E0]
									object obj73 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									// not recovered: Method not found @15D4EBC
									// not recovered: Unmanaged memory load: [A1D92C]
									nint num79 = 0;
									// not recovered: Unmanaged memory load: [A1DE44]
									float[] _22 = default;
									_0024UaSbmV(array49, num79, 1f, 0f, _22);
									// not recovered: Unknown call target operand: "SzArrayNew"
									float[] array50 = default;
									if (array50 == null)
									{
										goto IL_30c4;
									}
									if (array50.Length != 0)
									{
										bool flag33 = array50.Length == 1;
										array50[0] = 1.1590697E+09f;
										if (!flag33)
										{
											// not recovered: Unmanaged memory load: [A1DE08]
											_16 = 0f;
											// not recovered: Unmanaged memory load: [A1DBD0]
											_11 = 0f;
											array50[1] = 1.1652137E+09f;
											// not recovered: Unmanaged memory load: [A1DCD8]
											_10 = 0f;
											_15 = array50;
											array4 = array49;
											goto IL_30fa;
										}
									}
									goto IL_30d2;
								}
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD6748]
							object obj74 = 0;
							if (_1 == (string)obj74)
							{
								float[] array51 = _0024Hnqvgp(0.5f);
								// not recovered: Unmanaged memory load: [A1DEB0]
								nint num80 = 0;
								// not recovered: Unmanaged memory load: [A1D790]
								nint num81 = 0;
								// not recovered: Unmanaged memory load: [A1DD84]
								_0024JFbnSK(array51, 0f, num80, num81, 200f, 0f);
								// not recovered: Unmanaged memory load: [3CD47E0]
								object obj75 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Method not found @15D4EBC
								// not recovered: Unmanaged memory load: [A1D960]
								nint num82 = 0;
								// not recovered: Unmanaged memory load: [A1D99C]
								float[] _23 = default;
								_0024UaSbmV(array51, 0f, num82, 0f, _23);
								// not recovered: Unmanaged memory load: [A1DE4C]
								_8 = 0f;
								// not recovered: Unmanaged memory load: [A1DF48]
								_7 = 0f;
								// not recovered: Unmanaged memory load: [A1DCDC]
								_24 = 0f;
								_25 = 1.1164713E+09f;
								array4 = array51;
								goto IL_32b8;
							}
							// not recovered: Unmanaged memory load: [3CD6700]
							object obj76 = 0;
							if (_1 == (string)obj76)
							{
								// not recovered: Unmanaged memory load: [A1D9F8]
								float[] array52 = _0024Hnqvgp(0f);
								_0024ByAVpz(array52);
								array4 = array52;
								goto IL_31dd;
							}
						}
					}
					else if (_1._stringLength != 3)
					{
						if (_1._stringLength == 4)
						{
							char c14 = _1[0];
							int num83 = c14 & 0xFFFF;
							if (num83 != 103)
							{
								if (num83 != 107)
								{
									bool flag34 = num83 != 116;
									bool flag4 = (byte)c14 != 0;
									if (!flag34)
									{
										// not recovered: Unmanaged memory load: [3CD6760]
										object obj77 = 0;
										if (_1 == (string)obj77)
										{
											// not recovered: Unmanaged memory load: [A1D9F8]
											float[] array53 = _0024Hnqvgp(0f);
											// not recovered: Unmanaged memory load: [3CD47E0]
											object obj78 = 0;
											// not recovered: Unknown call target operand: "SzArrayNew"
											float[] array54 = default;
											if (array54 == null)
											{
												goto IL_30c4;
											}
											if (array54.Length != 0)
											{
												bool flag35 = array54.Length == 1;
												array54[0] = 1.1422925E+09f;
												if (!flag35)
												{
													// not recovered: Unmanaged memory load: [A1DE4C]
													_11 = 0f;
													array54[1] = 1.1498619E+09f;
													// not recovered: Unmanaged memory load: [A1D90C]
													_16 = 0f;
													_10 = 0f;
													_15 = array54;
													array4 = array53;
													goto IL_30fa;
												}
											}
											goto IL_30d2;
										}
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD6740]
									object obj79 = 0;
									if (_1 == (string)obj79)
									{
										// not recovered: Unmanaged memory load: [A1DC98]
										float[] array55 = _0024Hnqvgp(0f);
										// not recovered: Unmanaged memory load: [A1D9F4]
										nint num84 = 0;
										// not recovered: Unmanaged memory load: [A1DC98]
										_0024oDGlJf(array55, 0f, num84, 1320f, 0f);
										// not recovered: Unmanaged memory load: [A1D9F4]
										nint num85 = 0;
										// not recovered: Unmanaged memory load: [A1DB10]
										nint num86 = 0;
										// not recovered: Unmanaged memory load: [A1DC98]
										_0024oDGlJf(array55, num85, num86, 1760f, 0f);
										array4 = array55;
										goto IL_31dd;
									}
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CD54F8]
								object obj80 = 0;
								if (_1 == (string)obj80)
								{
									// not recovered: Unmanaged memory load: [A1D9F8]
									float[] array56 = _0024Hnqvgp(0f);
									// not recovered: Unmanaged memory load: [A1DBBC]
									num87 = 0f;
									// not recovered: Unmanaged memory load: [A1DBBC]
									nint num88 = 0;
									// not recovered: Unmanaged memory load: [A1DB10]
									_0024JFbnSK(array56, 0f, num88, 0f, 500f, 2000f);
									// not recovered: Unmanaged memory load: [3CD47E0]
									object obj81 = 0;
									// not recovered: Unknown call target operand: "SzArrayNew"
									float[] array57 = default;
									if (array57 == null)
									{
										goto IL_30c4;
									}
									if (array57.Length != 0)
									{
										bool flag36 = array57.Length == 1;
										array57[0] = 1.1472077E+09f;
										if (!flag36)
										{
											array57[1] = 1.1539579E+09f;
											// not recovered: Unmanaged memory load: [A1DC64]
											_11 = 0f;
											num89 = 0.25;
											_15 = array57;
											array58 = array56;
											goto IL_31c0;
										}
									}
									goto IL_30d2;
								}
							}
						}
					}
					else
					{
						char c15 = _1[0];
						int num90 = c15 & 0xFFFF;
						if (num90 != 100)
						{
							bool flag37 = num90 != 104;
							bool flag4 = (byte)c15 != 0;
							if (!flag37)
							{
								// not recovered: Unmanaged memory load: [3CD6730]
								object obj82 = 0;
								if (_1 == (string)obj82)
								{
									// not recovered: Unmanaged memory load: [A1DB10]
									float[] array59 = _0024Hnqvgp(0f);
									// not recovered: Unmanaged memory load: [A1D790]
									nint num91 = 0;
									// not recovered: Unmanaged memory load: [A1D99C]
									_0024CRHTYU(array59, 0f, num91, 90f, 0f);
									// not recovered: Unmanaged memory load: [A1DBBC]
									_3 = 0f;
									// not recovered: Unmanaged memory load: [A1DF3C]
									num2 = 0.0;
									num29 = 1.128792E+09f;
									_5 = 0f;
									num30 = 1.1506811E+09f;
									array2 = array59;
									goto IL_3107;
								}
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD64C8]
							object obj83 = 0;
							if (_1 == (string)obj83)
							{
								// not recovered: Unmanaged memory load: [A1D9F8]
								float[] array60 = _0024Hnqvgp(0f);
								// not recovered: Unmanaged memory load: [3CD47E0]
								object obj84 = 0;
								// not recovered: Unknown call target operand: "SzArrayNew"
								// not recovered: Method not found @15D4EBC
								// not recovered: Unmanaged memory load: [A1DBD0]
								num87 = 0f;
								// not recovered: Unmanaged memory load: [A1DBD0]
								float[] _26 = default;
								_0024UaSbmV(array60, 0f, 0.5f, 0f, _26);
								// not recovered: Unknown call target operand: "SzArrayNew"
								float[] array61 = default;
								if (array61 == null)
								{
									goto IL_30c4;
								}
								if (array61.Length != 0)
								{
									bool flag38 = array61.Length == 1;
									array61[0] = 1.1598889E+09f;
									if (!flag38)
									{
										// not recovered: Unmanaged memory load: [A1DBB4]
										_11 = 0f;
										array61[1] = 1.1664343E+09f;
										// not recovered: Unmanaged memory load: [A1DB10]
										num89 = 0.0;
										_15 = array61;
										array58 = array60;
										goto IL_31c0;
									}
								}
								goto IL_30d2;
							}
						}
					}
				}
				goto IL_309d;
			}
		}
		goto IL_30c4;
		IL_30d2:
		return (AudioClip)(object)new IndexOutOfRangeException();
		IL_30c4:
		NullReferenceException ex = new NullReferenceException();
		goto IL_30d2;
		IL_311c:
		array22 = array10;
		goto IL_3129;
		IL_3330:
		_24 = num4;
		_25 = num8;
		goto IL_32b8;
		IL_32b8:
		_0024CRHTYU(array4, _8, _7, _25, _24);
		goto IL_31dd;
		IL_337a:
		float[] _27;
		_0024UaSbmV(_27, _10, _16, _11, _15);
		goto IL_31dd;
		IL_32f4:
		_16 = 0.5f;
		array4 = array29;
		goto IL_30fa;
		IL_30fa:
		_27 = array4;
		goto IL_337a;
		IL_3129:
		_16 = (float)num15;
		_15 = array8;
		_27 = array22;
		array4 = array10;
		goto IL_337a;
		IL_309d:
		// not recovered: Unmanaged memory load: [A1DBBC]
		float[] array62 = _0024Hnqvgp(0f);
		array4 = array62;
		goto IL_31dd;
		IL_32d6:
		_17 = (float)num2;
		_18 = array2;
		array4 = array2;
		goto IL_330e;
		IL_330e:
		_0024JFbnSK(_18, _5, _3, _17, _9, _4);
		goto IL_31dd;
		IL_31dd:
		float[] _28 = array4;
		// not recovered: Unmanaged memory load: [A1D994]
		_0024vfwRdo(_28, 0f);
		return _0024fwBrCc(_1, array4);
		IL_0100:
		return (AudioClip)(object)value;
		IL_3107:
		_9 = num29;
		_4 = num30;
		goto IL_32d6;
		IL_317e:
		num15 = 0.5;
		goto IL_311c;
		IL_30ed:
		_9 = num3;
		goto IL_32d6;
		IL_31c0:
		_16 = (float)num89;
		_10 = num87;
		array4 = array58;
		goto IL_30fa;
	}

	[Token(Token = "0x6000D78")]
	[Address(RVA = "0x19CD9DC", Offset = "0x19C99DC", Length = "0x120")]
	public static AudioClip _0024UbNNcE()
	{
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6770]
		object obj2 = 0;
		object obj3 = 0;
		int maxExclusive = default;
		int num2 = default;
		while (true)
		{
			object obj4 = obj;
			bool flag = obj3 == null;
			object obj5 = !flag;
			if (obj5 == null)
			{
				obj3 = 1;
			}
			// not recovered: Unmanaged memory load: [v79 @ X0_v20+98]
			object obj6 = 0;
			string text = maxExclusive.ToString();
			string key = (string)obj2 + text;
			// not recovered: Unmanaged memory load: [v82 @ X8_v6+8]
			if ((nint)0 == 0)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v82 @ X8_v6+8]
			if (((Dictionary<System.__Canon, System.__Canon>)0).ContainsKey((System.__Canon)(object)key))
			{
				continue;
			}
			int num = UnityEngine.Random.Range(0, maxExclusive);
			string text2 = num2.ToString();
			string _ = (string)obj2 + text2;
			return _0024syCyPo(_);
		}
		return (AudioClip)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000D79")]
	[Address(RVA = "0x19CAE08", Offset = "0x19C6E08", Length = "0x30")]
	private static float _0024ShUQfe(float _1)
	{
		float num = _1;
		// not recovered: Unmanaged memory load: [A1DDA0]
		float num2 = num * 0f;
		float num3 = num2;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num4 = num3 / 0f;
		// not recovered: Method not found @3AE3DA0
		return 1f - num4;
	}

	[Token(Token = "0x6000D7A")]
	[Address(RVA = "0x19CAE38", Offset = "0x19C6E38", Length = "0x7C")]
	private static float _0024QfHLTK()
	{
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
		object obj4 = 0;
		object obj5 = obj4;
		// not recovered: Indirect call: [v45 @ X8_v5+1B0] (should have been resolved before IL gen)
		object obj7 = default;
		object obj6 = obj7 + obj7;
		double num = (double)obj6 + -1.0;
		return (float)num;
	}

	[Token(Token = "0x6000D7B")]
	[Address(RVA = "0x19CCD98", Offset = "0x19C8D98", Length = "0x64")]
	private static float[] _0024Hnqvgp(float _1)
	{
		// not recovered: Unmanaged memory load: [3CD47E0]
		object obj = 0;
		float num = _1;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num2 = num * 0f;
		float num3 = num2 - 1f;
		bool flag = num3 < 0f;
		bool flag2 = num3 == 0f;
		object obj2 = num2 ^ 1;
		object obj3 = num2 ^ num3;
		object obj4 = obj2 & obj3;
		bool flag3 = (nint)obj4 < 0;
		bool flag4 = flag == flag3;
		object obj5 = !flag2;
		object obj6 = flag4 & obj5;
		object obj7 = ~obj6;
		if (obj7 == null)
		{
			float num4 = num2;
		}
		else
		{
			float num4 = 1f;
		}
		// not recovered: Unknown call target operand: "SzArrayNew"
		float[] result = default;
		return result;
	}

	[Token(Token = "0x6000D7C")]
	[Address(RVA = "0x19CCDFC", Offset = "0x19C8DFC", Length = "0x244")]
	private static void _0024UaSbmV(float[] _1, float _2, float _3, float _4, params float[] _5)
	{
		float num = _4 * 8f;
		float num2 = _2;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num3 = num2 * 0f;
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		object obj2 = obj;
		float num4 = num;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num5 = num4 * 0f;
		float num6 = (float)_1.Length - num3;
		float num7 = num6 - num5;
		bool flag = num7 < 0f;
		object obj3 = num6 ^ num5;
		object obj4 = num6 ^ num7;
		object obj5 = obj3 & obj4;
		bool flag2 = (nint)obj5 < 0;
		bool flag3 = flag == flag2;
		object obj6 = !flag3;
		object obj7 = ~obj6;
		float num8 = ((obj7 != null) ? num5 : num6);
		if (num8 < 1f)
		{
			return;
		}
		bool flag4 = _5 == null;
		object obj8 = _1 + 32;
		object obj9 = _5 + 32;
		object obj10 = 0;
		float num9 = 0f;
		// not recovered: Unmanaged memory load: [A1DAA8]
		double num10 = 0.0;
		object obj16 = default;
		while (true)
		{
			double num11 = (double)obj10;
			// not recovered: Unmanaged memory load: [A1DAA8]
			double num12 = num11 / 0.0;
			object obj11 = 0.0 - num12;
			float num13 = (float)obj11 / _4;
			// not recovered: Method not found @3AE3DA0
			bool flag5 = _5.Length < 1;
			double num14 = 0.0;
			if (!flag5)
			{
				flag4 = (byte)(~_5.Length) != 0;
				object obj12 = _5.Length & (flag4 ? 1 : 0);
				object obj13 = _5.Length & 0xFFFFFFFFL;
				object obj14 = 0;
				object obj15 = obj16;
				while (obj13 != obj14)
				{
					// not recovered: Unmanaged memory load: [v121 @ X25_v4+v418 @ X26_v9*4]
					nint num15 = 0;
					// not recovered: Unmanaged memory load: [A1D708]
					object obj17 = num15 * 0;
					object obj18 = obj14;
					// not recovered: Unmanaged memory load: [A1DE3C]
					object obj19 = obj18 * 0;
					double num16 = num12 * (double)obj17;
					double num17 = (double)obj19 + num16;
					// not recovered: Method not found @3AE3DE0
					object obj20 = obj14;
					// not recovered: Unmanaged memory load: [A1D87C]
					object obj21 = obj20 * 0;
					double num18 = (double)obj21 + 1.0;
					double num19 = num18 * (double)_4;
					double num20 = (double)obj11 / num19;
					// not recovered: Method not found @3AE3DA0
					double num21 = num20 * num17;
					obj14++;
					num14 = 0.0 + num21;
					bool flag6 = obj12 != obj14;
					num10 = 1.0;
					obj15 = obj16;
					if (flag6)
					{
						continue;
					}
					goto IL_02d9;
				}
				break;
			}
			goto IL_02d9;
			IL_02d9:
			float num22 = _0024QfHLTK();
			float num23 = (float)obj10 + num3;
			bool flag7 = num23 < (float)_1.Length;
			object obj22 = !flag7;
			if (obj22 != null)
			{
				break;
			}
			float num24 = num22 - num9;
			double num25 = num12;
			// not recovered: Unmanaged memory load: [A1DBB0]
			double num26 = num25 / 0.0;
			float num27 = num24;
			// not recovered: Unmanaged memory load: [A1DDD8]
			float num28 = num27 * 0f;
			num9 += num28;
			// not recovered: Method not found @3AE3DA0
			object obj23 = _5.Length;
			float num29 = (float)num26 * num9;
			obj10++;
			object obj24 = _5.Length - 1;
			bool flag8 = (nint)obj24 < 0;
			bool flag9 = obj24 == null;
			object obj25 = _5.Length ^ 1;
			object obj26 = _5.Length ^ obj24;
			object obj27 = obj25 & obj26;
			bool flag10 = (nint)obj27 < 0;
			bool flag11 = flag8 == flag10;
			object obj28 = !flag9;
			object obj29 = flag11 & obj28;
			object obj30 = ~obj29;
			if (obj30 != null)
			{
				obj23 = 1;
			}
			float num30 = num29 + num29;
			double num31 = num14 / (double)obj23;
			float num32 = num13 * (float)num31;
			float num33 = num30 + num32;
			float num34 = num33 * _3;
			// not recovered: Unmanaged memory load: [v123 @ X24_v4+v303 @ X26_v7 (System.Single)*4]
			float num35 = 0f + num34;
			bool flag12 = obj10 != (object)num8;
			num10 = num13;
			if (!flag12)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D7D")]
	[Address(RVA = "0x19CD040", Offset = "0x19C9040", Length = "0x1DC")]
	private static void _0024JFbnSK(float[] _1, float _2, float _3, float _4, float _5, float _6)
	{
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj = 0;
		float num = _2;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num2 = num * 0f;
		float num3 = _3;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num4 = num3 * 0f;
		float num5 = (float)_1.Length - num2;
		float num6 = num5 - num4;
		bool flag = num6 < 0f;
		object obj2 = num5 ^ num4;
		object obj3 = num5 ^ num6;
		object obj4 = obj2 & obj3;
		bool flag2 = (nint)obj4 < 0;
		bool flag3 = flag == flag2;
		object obj5 = !flag3;
		object obj6 = ~obj5;
		float num7 = ((obj6 != null) ? num4 : num5);
		float num8 = _6;
		// not recovered: Unmanaged memory load: [A1DDA0]
		float num9 = num8 * 0f;
		float num10 = num9;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num11 = num10 / 0f;
		// not recovered: Method not found @3AE3DA0
		float num12 = _5;
		// not recovered: Unmanaged memory load: [A1DDA0]
		float num13 = num12 * 0f;
		float num14 = num13;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num15 = num14 / 0f;
		// not recovered: Method not found @3AE3DA0
		if (num7 < 1f)
		{
			return;
		}
		object obj7 = num2 << 32;
		double num16 = 1.0 - (double)num11;
		double num17 = 1.0 - (double)num15;
		object obj8 = _1 + 32;
		object obj9 = 0;
		double num18 = 0.0;
		double num19 = 0.0;
		while (true)
		{
			float num20 = _0024QfHLTK();
			float num21 = num2 + (float)obj9;
			bool flag4 = num21 < (float)_1.Length;
			object obj10 = !flag4;
			if (obj10 != null)
			{
				break;
			}
			float num22 = (float)obj9 / num7;
			float num23 = num20 - (float)num18;
			float num24 = num20 - (float)num19;
			double num25 = num16 * (double)num24;
			double num26 = num17 * (double)num23;
			num19 += num25;
			num18 += num26;
			float num27 = num22;
			// not recovered: Unmanaged memory load: [A1DE50]
			float num28 = num27 * 0f;
			// not recovered: Method not found @3AE3DE0
			float num29 = num22 * 1.108607E+09f;
			// not recovered: Method not found @3AE3DE0
			double num30 = num19 - num18;
			float num31 = num29;
			// not recovered: Unmanaged memory load: [A1DE08]
			float num32 = num31 * 0f;
			object obj11 = obj7 >> 30;
			obj9++;
			obj7 += 4294967296L;
			double num33 = num30 * (double)_4;
			float num34 = num32;
			// not recovered: Unmanaged memory load: [A1DF48]
			float num35 = num34 + 0f;
			double num36 = num33 + num33;
			float num37 = num28 * num35;
			float num38 = num37 * (float)num36;
			float num39 = num38;
			// not recovered: Unmanaged memory load: [v100 @ X24_v4+v302 @ X8_v13]
			float num40 = num39 + 0f;
			if ((object)num7 == obj9)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D7E")]
	[Address(RVA = "0x19CD21C", Offset = "0x19C921C", Length = "0xDC")]
	private static void _0024CRHTYU(float[] _1, float _2, float _3, float _4, float _5)
	{
		object obj = _1.Length;
		float num = _2;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num2 = num * 0f;
		if (!(num2 < (float)_1.Length))
		{
			return;
		}
		float num3 = (float)_1 + num2;
		float num4 = _4;
		// not recovered: Unmanaged memory load: [A1D708]
		float num5 = num4 * 0f;
		float num6 = num3 + 32f;
		float num7 = _3;
		object obj2 = 0;
		while (true)
		{
			float num8 = num2 + (float)obj2;
			bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj3 = !flag;
			if (obj3 != null)
			{
				break;
			}
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [A1DAA8]
			object obj5 = obj4 / 0;
			float num9 = num5 * (float)obj5;
			// not recovered: Method not found @3AE3DE0
			object obj6 = 0 - obj5;
			float num10 = (float)obj6 / _5;
			// not recovered: Method not found @3AE3DA0
			num7 = num9 * _3;
			float num11 = num10 * num7;
			float num12 = num11;
			// not recovered: Unmanaged memory load: [v54 @ X23_v4 (System.Single)+v58 @ X22_v5*4]
			float num13 = num12 + 0f;
			obj2++;
			obj = _1.Length;
			float num14 = num2 + (float)obj2;
			if (!(num14 < (float)_1.Length))
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D7F")]
	[Address(RVA = "0x19CD8B8", Offset = "0x19C98B8", Length = "0x124")]
	private static void _0024oDGlJf(float[] _1, float _2, float _3, float _4, float _5)
	{
		float num = _2;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num2 = num * 0f;
		float num3 = _3;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num4 = num3 * 0f;
		float num5 = (float)_1.Length - num2;
		float num6 = num5 - num4;
		bool flag = num6 < 0f;
		object obj = num5 ^ num4;
		object obj2 = num5 ^ num6;
		object obj3 = obj & obj2;
		bool flag2 = (nint)obj3 < 0;
		bool flag3 = flag == flag2;
		object obj4 = !flag3;
		object obj5 = ~obj4;
		float num7 = ((obj5 != null) ? num4 : num5);
		if (num7 < 1f)
		{
			return;
		}
		object obj6 = num2 << 32;
		object obj7 = _1 + 32;
		float num8 = _3 * 0.5f;
		float num9 = _4;
		// not recovered: Unmanaged memory load: [A1D708]
		float num10 = num9 * 0f;
		object obj8 = 0;
		while (true)
		{
			float num11 = num2 + (float)obj8;
			bool flag4 = num11 < (float)_1.Length;
			object obj9 = !flag4;
			if (obj9 != null)
			{
				break;
			}
			object obj10 = obj8;
			// not recovered: Unmanaged memory load: [A1DAA8]
			object obj11 = obj10 / 0;
			object obj12 = 0 - obj11;
			double num12 = (double)obj11;
			// not recovered: Unmanaged memory load: [A1E020]
			double num13 = num12 / 0.0;
			float num14 = (float)obj12 / num8;
			double num15 = num13 - 1.0;
			bool flag5 = num15 < 0.0;
			bool flag6 = num15 == 0.0;
			object obj13 = num13 ^ 1.0;
			object obj14 = num13 ^ num15;
			object obj15 = obj13 & obj14;
			bool flag7 = (nint)obj15 < 0;
			bool flag8 = flag5 == flag7;
			object obj16 = !flag6;
			object obj17 = flag8 & obj16;
			object obj18 = ~obj17;
			double num16 = ((obj18 != null) ? num13 : 1.0);
			// not recovered: Method not found @3AE3DA0
			float num17 = num14 * (float)num16;
			float num18 = num10 * (float)obj11;
			object obj19 = obj6 >> 30;
			// not recovered: Method not found @3AE3DE0
			float num19 = num18 * _5;
			obj8++;
			obj6 += 4294967296L;
			float num20 = num19 * num17;
			float num21 = num20;
			// not recovered: Unmanaged memory load: [v81 @ X24_v4+v237 @ X26_v5]
			float num22 = num21 + 0f;
			if ((object)num7 == obj8)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D80")]
	[Address(RVA = "0x19CD2F8", Offset = "0x19C92F8", Length = "0x234")]
	private static void _0024wZWgVk(float[] _1, float _2, float _3)
	{
		float[] array = default;
		object obj = array.Length;
		if (array.Length < 1)
		{
			return;
		}
		float num = _3 - _2;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj2 = 0;
		object obj3 = array + 32;
		object obj4 = 0;
		double num2 = 1.0;
		float num3 = 0f;
		float[] array2 = array;
		object obj5 = 0;
		object obj10 = default;
		object obj12 = default;
		object obj14 = default;
		while (true)
		{
			double num4 = (double)obj5 / (double)obj;
			bool flag = num4 < 0.0;
			double num5 = 0.0;
			if (!flag)
			{
				bool flag2 = !(num4 > num2);
				num5 = num4;
				if (!flag2)
				{
					num5 = 1.0;
				}
			}
			double num6 = num5 + num5;
			double num7 = num5 * 3.0;
			double num8 = num5 * num6;
			double num9 = num5 * num8;
			double num10 = num5 * num7;
			double num11 = num10 - num9;
			double num12 = num2 - num11;
			double num13 = num12 * 0.0;
			double num14 = num11 + num13;
			bool flag3 = num14 < 0.0;
			double num15 = 0.0;
			if (!flag3)
			{
				bool flag4 = !(num14 > num2);
				num15 = num14;
				if (!flag4)
				{
					num15 = 1.0;
				}
			}
			bool flag5 = obj4 == null;
			object obj6 = !flag5;
			if (obj6 == null)
			{
				array2 = (float[])obj2;
				obj4 = 1;
			}
			float num16 = _0024QfHLTK();
			bool flag6 = (nint)obj5 < array.Length;
			object obj7 = !flag6;
			if (obj7 != null)
			{
				break;
			}
			double num17 = num4;
			// not recovered: Unmanaged memory load: [A1DF68]
			double num18 = num17 + 0.0;
			float num19 = num * (float)num15;
			double num20 = num18;
			// not recovered: Unmanaged memory load: [A1DD3C]
			double num21 = num20 / 0.0;
			float num22 = num19 + _2;
			double num23 = num21 * num21;
			object obj8 = 0.0 - num23;
			// not recovered: Method not found @3AE3DA0
			// not recovered: Unmanaged memory load: [A1D2E0]
			object obj9 = 0 * obj10;
			object obj11 = obj9 * obj12;
			object obj13 = obj11 / obj14;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num24 = num16 - num3;
			// not recovered: Method not found @3AE3DA0
			// not recovered: Method not found @3AE3DA0
			obj = array.Length;
			object obj15 = 0 - obj13;
			float num25 = (float)obj15 * num24;
			float num26 = num3 + num25;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			float num27 = num26 - num25;
			// not recovered: Unmanaged memory load: [A1D920]
			float num28 = 0f * num27;
			float num29 = (float)obj8 * num28;
			float num30 = num29;
			// not recovered: Unmanaged memory load: [v88 @ X23_v4+v153 @ X20_v6*4]
			float num31 = num30 + 0f;
			obj5++;
			bool flag7 = (nint)obj5 < array.Length;
			num2 = 1.0;
			num3 = num26;
			if (!flag7)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D81")]
	[Address(RVA = "0x19CD52C", Offset = "0x19C952C", Length = "0x168")]
	private static void _0024ByAVpz(float[] _1)
	{
		float[] array = default;
		object obj = array + 32;
		object obj2 = ~array.Length;
		object obj3 = array.Length & obj2;
		object obj4 = 0;
		object obj5 = default;
		double num = default;
		do
		{
			bool flag = obj3 == obj4;
			obj5 = obj5;
			num = num;
			if (flag)
			{
				break;
			}
			object obj6 = obj4 + obj4;
			object obj7 = obj6 / 3263954944L;
			// not recovered: Unmanaged memory load: [v58 @ X10_v2+v154 @ X8_v5*4]
			obj5 = 0;
			double num2 = (double)obj7 + 1.0;
			double num3 = num2;
			// not recovered: Unmanaged memory load: [v58 @ X10_v2+v154 @ X8_v5*4]
			num = num3 + 0.0;
			obj4++;
		}
		while ((nint)obj4 != 70);
		if (array.Length < 71)
		{
			return;
		}
		object obj8 = array + 312;
		object obj9 = 0;
		object obj10 = 0;
		while (true)
		{
			bool flag2 = obj9 == null;
			object obj11 = !flag2;
			if (obj11 == null)
			{
				obj9 = 1;
			}
			object obj12 = obj10 + 70;
			float num4 = _0024QfHLTK();
			bool flag3 = (nint)obj12 < array.Length;
			object obj13 = !flag3;
			if (obj13 != null)
			{
				break;
			}
			object obj14 = obj10;
			// not recovered: Unmanaged memory load: [A1DA54]
			object obj15 = obj14 / 0;
			// not recovered: Unmanaged memory load: [A1DA40]
			object obj16 = obj15 / 0;
			// not recovered: Method not found @3AE3DA0
			float num5 = num4 - 0f;
			object obj17 = obj10 + 71;
			object obj18 = obj10 + 1;
			double num6 = num5;
			// not recovered: Unmanaged memory load: [A1D90C]
			num = num6 * 0.0;
			double num7 = (double)obj16 * num;
			double num8 = num7;
			// not recovered: Unmanaged memory load: [v69 @ X23_v4+v130 @ X20_v6*4]
			double num9 = num8 + 0.0;
			bool flag4 = (nint)obj17 < array.Length;
			obj10 = obj18;
			if (!flag4)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D82")]
	[Address(RVA = "0x19CD694", Offset = "0x19C9694", Length = "0x224")]
	private static void _0024fVDAVY(float[] _1, float _2, float _3, float _4)
	{
		float[] array = default;
		object obj = array.Length;
		float num = _2;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num2 = num * 0f;
		if (!(num2 < (float)array.Length))
		{
			return;
		}
		float num3 = (float)array + num2;
		float num5 = default;
		float num4 = num5 - _3;
		float num6 = num3 + 32f;
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj2 = 0;
		float num7 = _3;
		object obj3 = 0;
		object obj4 = 0;
		float[] array2 = array;
		double num8 = 0.0;
		while (true)
		{
			float num9 = (float)obj - num2;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [A1DAA8]
			object obj6 = obj5 / 0;
			float num10 = num9;
			// not recovered: Unmanaged memory load: [A1DAA8]
			float num11 = num10 / 0f;
			float num12 = (float)obj6 / num11;
			bool flag = num12 < 0f;
			double num13 = 0.0;
			if (!flag)
			{
				bool flag2 = !((double)num12 > 1.0);
				num13 = num12;
				if (!flag2)
				{
					num13 = 1.0;
				}
			}
			object obj7 = obj6 * 1116471296;
			float num14 = num2 + (float)obj4;
			// not recovered: Method not found @3AE3DE0
			// not recovered: Unmanaged memory load: [A1DE24]
			object obj8 = obj6 / 0;
			double num15 = (double)obj6;
			// not recovered: Unmanaged memory load: [A1DBB4]
			double num16 = num15 / 0.0;
			double num17 = num16 - 1.0;
			bool flag3 = num17 < 0.0;
			bool flag4 = num17 == 0.0;
			object obj9 = num16 ^ 1.0;
			object obj10 = num16 ^ num17;
			object obj11 = obj9 & obj10;
			bool flag5 = (nint)obj11 < 0;
			bool flag6 = flag3 == flag5;
			object obj12 = !flag4;
			object obj13 = flag6 & obj12;
			object obj14 = ~obj13;
			double num18 = ((obj14 != null) ? num16 : 1.0);
			// not recovered: Method not found @3AE3DA0
			bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num14) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj15 = !flag7;
			if (obj15 != null)
			{
				break;
			}
			float num19 = num4 * (float)num13;
			// not recovered: Unmanaged memory load: [A1DE4C]
			object obj16 = obj7 * 0;
			float num20 = num19 + _3;
			double num21 = (double)obj16 + 1.0;
			double num22 = num21 * (double)num20;
			double num23 = num22;
			// not recovered: Unmanaged memory load: [A1D708]
			double num24 = num23 * 0.0;
			double num25 = num24;
			// not recovered: Unmanaged memory load: [A1DAA8]
			double num26 = num25 / 0.0;
			num8 += num26;
			// not recovered: Method not found @3AE3DE0
			bool flag8 = obj3 == null;
			object obj17 = !flag8;
			if (obj17 == null)
			{
				array2 = (float[])obj2;
				obj3 = 1;
			}
			double num27 = (double)obj8 * num18;
			float num28 = _0024QfHLTK();
			float num29 = num28;
			// not recovered: Unmanaged memory load: [A1DAC0]
			float num30 = num29 * 0f;
			double num31 = num8 + (double)num30;
			double num32 = num31;
			// not recovered: Unmanaged memory load: [A1DF18]
			double num33 = num32 * 0.0;
			double num34 = num27 * num33;
			// not recovered: Unmanaged memory load: [v128 @ X25_v4 (System.Single)+v132 @ X22_v5*4]
			double num35 = 0.0 + num34;
			obj4++;
			obj = array.Length;
			float num36 = num2 + (float)obj4;
			bool flag9 = num36 < (float)array.Length;
			// not recovered: Unmanaged memory load: [A1DF18]
			num7 = 0f;
			if (!flag9)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D83")]
	[Address(RVA = "0x19CAEB4", Offset = "0x19C6EB4", Length = "0x88")]
	private static void _0024fkOvvi(float[] _1, float[] _2, float _3, float _4)
	{
		object obj = _1.Length - 1;
		float num = _3;
		// not recovered: Unmanaged memory load: [A1DAA8]
		float num2 = num * 0f;
		if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2))
		{
			return;
		}
		object obj2 = _1 + 32;
		float num3 = 0f - num2;
		while (true)
		{
			bool flag = (nint)obj < _1.Length;
			object obj3 = !flag;
			if (obj3 != null)
			{
				break;
			}
			float num4 = num3 + (float)obj;
			bool flag2 = num4 < (float)_2.Length;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				break;
			}
			float num5 = (float)_2 + num4;
			object obj5 = obj - 1;
			// not recovered: Unmanaged memory load: [v173 @ X12_v7 (System.Single)+20]
			float num6 = 0f * _4;
			// not recovered: Unmanaged memory load: [v36 @ X10_v3+v79 @ X9_v5*4]
			float num7 = 0f + num6;
			bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num2);
			obj = obj5;
			if (!flag3)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D84")]
	[Address(RVA = "0x19CAF3C", Offset = "0x19C6F3C", Length = "0x158")]
	private static void _0024vfwRdo(float[] _1, float _2)
	{
		// not recovered: Unmanaged memory load: [3CD47E8]
		object obj = 0;
		// not recovered: Method not found @3AE3E80
		object obj2 = _1.Length - 1764;
		bool flag = (nint)obj2 < 0;
		object obj3 = _1.Length ^ 0x6E4;
		object obj4 = _1.Length ^ obj2;
		object obj5 = obj3 & obj4;
		bool flag2 = (nint)obj5 < 0;
		bool flag3 = flag == flag2;
		object obj6 = !flag3;
		object obj7 = ~obj6;
		object obj8 = ((obj7 != null) ? ((object)1764) : ((object)_1.Length));
		if (_1.Length < 1)
		{
			return;
		}
		object obj9 = _1.Length & 0xFFFFFFFFL;
		object obj10 = _1 + 32;
		object obj11 = 0;
		object obj12 = 0;
		while (true)
		{
			bool flag4 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
			object obj13 = !flag4;
			if (obj13 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v84 @ X23_v4+v88 @ X22_v5*4]
			float num = 0f * _2;
			// not recovered: Method not found @3AE3E80
			float num2 = num / _2;
			float num3 = num2;
			// not recovered: Unmanaged memory load: [A1DB18]
			float num4 = num3 * 0f;
			float num5 = num4;
			// not recovered: Unmanaged memory load: [A1DF20]
			bool flag5 = num5 < 0f;
			// not recovered: Unmanaged memory load: [A1DF20]
			float num6 = 0f;
			if (!flag5)
			{
				float num7 = num4;
				// not recovered: Unmanaged memory load: [A1DC24]
				bool flag6 = !(num7 > 0f);
				num6 = num4;
				if (!flag6)
				{
					// not recovered: Unmanaged memory load: [A1DC24]
					num6 = 0f;
				}
			}
			object obj14 = obj9 - obj8;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14))
			{
				object obj15 = obj12 + obj9;
				num4 = (float)obj15 / (float)obj8;
				num6 *= num4;
			}
			bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj9);
			object obj16 = !flag7;
			if (obj16 != null)
			{
				break;
			}
			obj11++;
			obj12--;
			obj9 = _1.Length;
			if ((nint)obj11 >= _1.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D85")]
	[Address(RVA = "0x19CB094", Offset = "0x19C7094", Length = "0xD0")]
	private static AudioClip _0024fwBrCc(string _1, float[] _2)
	{
		if (_2 != null)
		{
			AudioClip audioClip = AudioClip.Create(_1, _2.Length, 1, 44100, stream: false);
			if ((object)audioClip != null)
			{
				// not recovered: Unmanaged memory load: [3CD54F0]
				object obj = 0;
				bool flag = audioClip.SetData(_2, 0);
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v100 @ X0_v8+98]
				object obj3 = 0;
				if (obj3 != null)
				{
					((Dictionary<System.__Canon, System.__Canon>)obj3)[(System.__Canon)(object)_1] = (System.__Canon)(object)audioClip;
					return audioClip;
				}
			}
		}
		return (AudioClip)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000D86")]
	[Address(RVA = "0x19CDAFC", Offset = "0x19C9AFC", Length = "0x2D8")]
	static _0024JmxsHp()
	{
		// not recovered: Unmanaged memory load: [3CD6778]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD54F0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4E00]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD6788]
		object obj4 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X8_v3+98]
		object obj6 = 0;
		obj6 = dictionary;
		object obj7 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v6+98]
		object obj10 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		System.Random random = new System.Random(1337);
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v88 @ X8_v8+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v88 @ X8_v8+98]
		object obj13 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
			bool flag = (nint)0 == 1;
			// not recovered: Unmanaged memory load: [A20DD0]
			_ = 0;
			// not recovered: Unmanaged memory load: [A1E570]
			_ = 0;
			// not recovered: Unmanaged memory load: [A20C40]
			_ = 0;
			_ = 1063675494;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
				bool flag2 = (nint)0 < (nint)2;
				object obj14 = !flag2;
				// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
				object obj15 = -2;
				bool flag3 = obj15 == null;
				// not recovered: Unmanaged memory load: [A21010]
				_ = 0;
				// not recovered: Unmanaged memory load: [A20020]
				_ = 0;
				// not recovered: Unmanaged memory load: [A1E780]
				_ = 0;
				_ = 1068708659;
				object obj16 = ~obj14;
				object obj17 = obj16 | flag3;
				if (obj17 == null)
				{
					// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
					bool flag4 = (nint)0 == 3;
					// not recovered: Unmanaged memory load: [A20A80]
					_ = 0;
					// not recovered: Unmanaged memory load: [A1FD70]
					_ = 0;
					// not recovered: Unmanaged memory load: [A20500]
					_ = 0;
					_ = 1063675494;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
						bool flag5 = (nint)0 < (nint)4;
						object obj18 = !flag5;
						// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
						object obj19 = -4;
						bool flag6 = obj19 == null;
						// not recovered: Unmanaged memory load: [A20DE0]
						_ = 0;
						// not recovered: Unmanaged memory load: [A20670]
						_ = 0;
						// not recovered: Unmanaged memory load: [A21680]
						_ = 0;
						_ = 1072064102;
						object obj20 = ~obj18;
						object obj21 = obj20 | flag6;
						if (obj21 == null)
						{
							// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
							bool flag7 = (nint)0 == 5;
							// not recovered: Unmanaged memory load: [A21020]
							_ = 0;
							// not recovered: Unmanaged memory load: [A20800]
							_ = 0;
							// not recovered: Unmanaged memory load: [A1E580]
							_ = 0;
							_ = 1076258406;
							if (!flag7)
							{
								object obj23 = default;
								object obj22 = obj23 + 292;
								// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
								bool flag8 = (nint)0 < (nint)6;
								object obj24 = !flag8;
								// not recovered: Unmanaged memory load: [v96 @ X0_v15+18]
								object obj25 = -6;
								bool flag9 = obj25 == null;
								// not recovered: Unmanaged memory load: [A20030]
								obj22 = 0;
								// not recovered: Unmanaged memory load: [A20C50]
								_ = 0;
								// not recovered: Unmanaged memory load: [A1EC00]
								_ = 0;
								_ = 1056964608;
								object obj26 = ~obj24;
								object obj27 = obj26 | flag9;
								if (obj27 == null)
								{
									// not recovered: Unmanaged memory load: [A1E3E0]
									_ = 0;
									// not recovered: Unmanaged memory load: [A1EAE0]
									_ = 0;
									// not recovered: Unmanaged memory load: [A20810]
									_ = 0;
									_ = 1069547520;
									object obj28 = obj2;
									// not recovered: Unmanaged memory load: [v299 @ X8_v16+98]
									object obj29 = 0;
									// not recovered: Unmanaged memory load: [v299 @ X8_v16+98]
									object obj30 = (nint)0 + (nint)24;
									// not recovered: Method not found @1833880
									return;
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
