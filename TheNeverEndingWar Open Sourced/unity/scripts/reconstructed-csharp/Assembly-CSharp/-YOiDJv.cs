using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20000D6")]
public static class _0024YOiDJv
{
	[Serializable]
	[Token(Token = "0x20000D7")]
	public class Seat
	{
		[Token(Token = "0x400076E")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x400076F")]
		[FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4000770")]
		[FieldOffset(Offset = "0x20")]
		public bool online;

		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x1ACA480", Offset = "0x1AC6480", Length = "0x8")]
		public Seat()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D8")]
	private class Pages
	{
		[Token(Token = "0x4000771")]
		[FieldOffset(Offset = "0x10")]
		public List<string> seen;

		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x1ACA088", Offset = "0x1AC6088", Length = "0x88")]
		public Pages()
		{
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj2 = this + 16;
			obj2 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x4000765")]
	private const string _0024SxtuHV = "";

	[Token(Token = "0x4000766")]
	private const int _0024BJYQfc = 3000;

	[Token(Token = "0x4000767")]
	public static readonly Dictionary<ulong, Seat> _0024ryfAbV;

	[CompilerGenerated]
	[Token(Token = "0x4000768")]
	private static int _0024CwqkcE;

	[CompilerGenerated]
	[Token(Token = "0x4000769")]
	private static bool _0024qMnYTI;

	[Token(Token = "0x400076A")]
	private static readonly Dictionary<ulong, string> _0024hDXxkG;

	[Token(Token = "0x400076B")]
	private static readonly List<ulong> _0024qUKRrN;

	[Token(Token = "0x400076C")]
	private static bool _0024qczshi;

	[Token(Token = "0x400076D")]
	private static float _0024MMUEnd;

	[Token(Token = "0x170000CF")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60005CC")]
		[Address(RVA = "0x1AC8D28", Offset = "0x1AC4D28", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0x1AC8D80", Offset = "0x1AC4D80", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x170000D0")]
	public static bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0x1AC8DDC", Offset = "0x1AC4DDC", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+C]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x1AC8E34", Offset = "0x1AC4E34", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x170000D1")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x1AC8E94", Offset = "0x1AC4E94", Length = "0x8C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD92F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+24]
			if ((nint)0 > (nint)0)
			{
				float unscaledTime = Time.unscaledTime;
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v59 @ X8_v6+98]
				object obj5 = 0;
				float num = unscaledTime;
				// not recovered: Unmanaged memory load: [v60 @ X8_v7+24]
				float num2 = num - 0f;
				float num3 = num2 - 16f;
				return num3 < 0f;
			}
			return false;
		}
	}

	[Token(Token = "0x60005D1")]
	[Address(RVA = "0x1AC8F20", Offset = "0x1AC4F20", Length = "0xE4")]
	public static void _0024IFjELh()
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X0_v10+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v75 @ X8_v8+18]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X8_v9+1C]
		object obj9 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v66 @ X0_v10+98]
		object obj10 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v66 @ X0_v10+98]
		object obj11 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v66 @ X0_v10+98]
		object obj12 = 0;
		_ = 0;
	}

	[Token(Token = "0x60005D2")]
	[Address(RVA = "0x1AC9004", Offset = "0x1AC5004", Length = "0xDC")]
	public static void _0024noLiGP(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8258]
		object obj2 = 0;
		float unscaledTime = Time.unscaledTime;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X0_v4+98]
		object obj4 = 0;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v77 @ X0_v9+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X0_v9+98]
		object obj7 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60005D3")]
	[Address(RVA = "0x1AC90E0", Offset = "0x1AC50E0", Length = "0x120")]
	public static void _0024eDuvLK()
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v5+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v59 @ X0_v5+98]
		object obj4 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v59 @ X0_v5+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v89 @ X0_v12+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X0_v12+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v12+8]
		object obj9 = (nint)0 + (nint)1;
	}

	[Token(Token = "0x60005D4")]
	[Address(RVA = "0x1AC9200", Offset = "0x1AC5200", Length = "0x4D8")]
	public static void _0024CHGyUz(Seat[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v87 @ X0_v5+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v87 @ X0_v5+98]
		object obj4 = 0;
		_ = 1;
		// not recovered: Unmanaged memory load: [v87 @ X0_v5+98]
		object obj5 = 0;
		if (obj5 == null)
		{
			goto IL_06d2;
		}
		// not recovered: Method not found @26BF84C
		_0024gHStWU();
		object obj10;
		if (_1 != null)
		{
			object obj6 = _1.Length;
			if (_1.Length >= 1)
			{
				object obj7 = _1 + 32;
				System.__Canon value = null;
				object obj8 = 0;
				object obj9 = 0;
				obj10 = 0;
				object obj11 = 0;
				while (true)
				{
					bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj12 = !flag;
					if (obj12 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v138 @ X27_v5+v148 @ X25_v6*8]
					System.__Canon _Canon = (System.__Canon)0;
					// not recovered: Unmanaged memory load: [v138 @ X27_v5+v148 @ X25_v6*8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v138 @ X27_v5+v148 @ X25_v6*8]
						object _2 = (nint)0 + (nint)24;
						bool flag2 = obj8 == null;
						object obj13 = !flag2;
						if (obj13 == null)
						{
							obj8 = 1;
						}
						string text = _0024JiuSZU._0024bENowp((string)_2);
						// not recovered: Unmanaged memory load: [v136 @ X23_v6 (System.__Canon)+10]
						bool flag3 = string.IsNullOrEmpty((string)0);
						bool flag4 = !flag3;
						object obj14 = !flag4;
						if (obj14 != null || !_0024JiuSZU._0024szMEvd(text))
						{
							goto IL_0743;
						}
						bool flag5 = obj9 == null;
						object obj15 = !flag5;
						if (obj15 == null)
						{
							obj9 = 1;
						}
						// not recovered: Unmanaged memory load: [v136 @ X23_v6 (System.__Canon)+10]
						ulong num = _0024CCyOOM._0024qMpZIU((string)0);
						_2 = text;
						// not recovered: Method not found @1833880
						object obj16 = obj;
						// not recovered: Unmanaged memory load: [v570 @ X8_v39+98]
						object obj17 = 0;
						if (obj17 != null)
						{
							// not recovered: Unmanaged memory load: [v138 @ X27_v5+v148 @ X25_v6*8]
							((Dictionary<ulong, System.__Canon>)obj17)[num] = (System.__Canon)0;
							object obj18 = obj;
							// not recovered: Unmanaged memory load: [v580 @ X8_v43+98]
							object obj19 = 0;
							// not recovered: Unmanaged memory load: [v227 @ X8_v44+10]
							if ((nint)0 != 0)
							{
								// not recovered: Unmanaged memory load: [3CDA2B0]
								object obj20 = 0;
								object obj21 = obj20;
								// not recovered: Unmanaged memory load: [v227 @ X8_v44+10]
								if (((Dictionary<ulong, System.__Canon>)0).TryGetValue(num, out value))
								{
									bool flag6 = (string)(object)value == text;
									bool flag7 = !flag6;
									object obj22 = !flag7;
									System.__Canon _Canon2 = null;
									if (obj22 != null)
									{
										goto IL_0743;
									}
									object obj23 = obj;
									// not recovered: Unmanaged memory load: [v593 @ X8_v64+98]
									object obj24 = 0;
									// not recovered: Unmanaged memory load: [v228 @ X8_v65+10]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [3CDA2B8]
										object obj25 = 0;
										obj21 = obj25;
										// not recovered: Unmanaged memory load: [v228 @ X8_v65+10]
										((Dictionary<ulong, System.__Canon>)0)[num] = (System.__Canon)(object)text;
										_Canon2 = (System.__Canon)(object)text;
										goto IL_0636;
									}
								}
								else
								{
									object obj26 = obj;
									// not recovered: Unmanaged memory load: [v588 @ X8_v48+98]
									object obj27 = 0;
									// not recovered: Unmanaged memory load: [v229 @ X8_v49+10]
									if ((nint)0 != 0)
									{
										// not recovered: Unmanaged memory load: [3CDA2B8]
										object obj28 = 0;
										obj21 = obj28;
										// not recovered: Unmanaged memory load: [v229 @ X8_v49+10]
										((Dictionary<ulong, System.__Canon>)0)[num] = (System.__Canon)(object)text;
										object obj29 = obj;
										// not recovered: Unmanaged memory load: [v594 @ X8_v52+98]
										object obj30 = 0;
										// not recovered: Unmanaged memory load: [v230 @ X8_v53+18]
										List<ulong> list = (List<ulong>)0;
										// not recovered: Unmanaged memory load: [v230 @ X8_v53+18]
										if ((nint)0 != 0)
										{
											// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+10]
											object obj31 = 0;
											// not recovered: Unmanaged memory load: [3CDA2C8]
											object obj32 = 0;
											// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+1C]
											object obj33 = (nint)0 + (nint)1;
											object obj34 = obj32;
											// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+10]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
												nint num2 = 0;
												// not recovered: Unmanaged memory load: [v231 @ X8_v54+18]
												bool flag8 = num2 < 0;
												object obj35 = !flag8;
												if (obj35 == null)
												{
													// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
													object obj36 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
													nint num3 = 0;
													// not recovered: Unmanaged memory load: [v231 @ X8_v54+18]
													bool flag9 = num3 < 0;
													object obj37 = !flag9;
													if (obj37 != null)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+10]
													nint num4 = 0;
													// not recovered: Unmanaged memory load: [v209 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
													object obj38 = num4 + 0;
													System.__Canon _Canon2 = (System.__Canon)(object)text;
												}
												else
												{
													// not recovered: Unmanaged memory load: [v109 @ X9_v13+38]
													object obj39 = 0;
													// not recovered: Unmanaged memory load: [v616 @ X8_v62+58]
													System.__Canon _Canon2 = (System.__Canon)0;
													// not recovered: Unmanaged memory load: [v230 @ X8_v53+18]
													((List<ulong>)0).AddWithResize(num);
												}
												object obj40 = obj;
												// not recovered: Unmanaged memory load: [v621 @ X8_v56+98]
												object obj41 = 0;
												// not recovered: Unmanaged memory load: [v232 @ X8_v57+18]
												List<ulong> list2 = (List<ulong>)0;
												// not recovered: Unmanaged memory load: [v232 @ X8_v57+18]
												if ((nint)0 != 0)
												{
													// not recovered: Unmanaged memory load: [v210 @ X0_v58 (System.Collections.Generic.List`1<System.UInt64>)+18]
													if ((nint)0 < (nint)3001)
													{
														goto IL_0636;
													}
													// not recovered: Unmanaged memory load: [v232 @ X8_v57+18]
													ulong key = ((List<ulong>)0)[0];
													// not recovered: Unmanaged memory load: [v232 @ X8_v57+10]
													if ((nint)0 != 0)
													{
														// not recovered: Unmanaged memory load: [v232 @ X8_v57+10]
														bool flag10 = ((Dictionary<ulong, System.__Canon>)0).Remove(key);
														object obj42 = obj;
														// not recovered: Unmanaged memory load: [v628 @ X8_v60+98]
														object obj43 = 0;
														// not recovered: Unmanaged memory load: [v233 @ X8_v61+18]
														if ((nint)0 != 0)
														{
															// not recovered: Unmanaged memory load: [v233 @ X8_v61+18]
															((List<ulong>)0).RemoveAt(0);
															System.__Canon _Canon2 = null;
															goto IL_0636;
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
					goto IL_06d2;
					IL_0636:
					obj10 = 1;
					goto IL_0743;
					IL_0743:
					obj6 = _1.Length;
					obj11++;
					if ((nint)obj11 < _1.Length)
					{
						continue;
					}
					goto IL_0644;
				}
				goto IL_06e0;
			}
		}
		goto IL_07d5;
		IL_07d5:
		object obj44 = obj;
		// not recovered: Unmanaged memory load: [v402 @ X0_v16+98]
		object obj45 = 0;
		// not recovered: Unmanaged memory load: [v402 @ X0_v16+98]
		object obj46 = 0;
		// not recovered: Unmanaged memory load: [v446 @ X8_v15+8]
		object obj47 = (nint)0 + (nint)1;
		return;
		IL_06e0:
		throw new IndexOutOfRangeException();
		IL_0644:
		object obj48 = obj10 & 1;
		if (obj48 != null)
		{
			string _3 = _0024heeIMv._0024GSIWlx(335);
			// not recovered: Unmanaged memory load: [3CD7FB0]
			object obj49 = 0;
			object obj50 = default;
			Func<System.__Canon> _4 = new Func<System.__Canon>(null, (IntPtr)obj50);
			// not recovered: Unmanaged memory load: [3CDA2D0]
			obj50 = 0;
			Saves._0024LdrHIc(_3, (Func<string>)(object)_4);
		}
		goto IL_07d5;
		IL_06d2:
		NullReferenceException ex = new NullReferenceException();
		goto IL_06e0;
	}

	[Token(Token = "0x60005D5")]
	[Address(RVA = "0x1AC96D8", Offset = "0x1AC56D8", Length = "0x410")]
	private unsafe static void _0024gHStWU()
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v64 @ X8_v4+20]
		if ((nint)0 != 0)
		{
			return;
		}
		int num5 = 1;
		string _ = _0024heeIMv._0024GSIWlx(335);
		string json = Saves._0024DQyVbm(_);
		System.__Canon _Canon = JsonUtility.FromJson<System.__Canon>(json);
		if (_Canon == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v146 @ X0_v12 (System.__Canon)+10]
		if ((nint)0 == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v146 @ X0_v12 (System.__Canon)+10]
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
		// not recovered: Unmanaged memory load: [3CDA2D8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDA2B8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDA2C8]
		object obj6 = 0;
		ulong _2 = 0uL;
		object obj7 = 1;
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj8 = (object)(&enumerator2);
		object obj9 = 0;
		string text = default;
		object obj29 = default;
		while (true)
		{
			object obj10;
			object obj11;
			ulong num;
			if (enumerator2.MoveNext())
			{
				bool flag = text == null;
				obj10 = 0;
				obj11 = 0;
				num = 0uL;
				if (flag)
				{
					goto IL_057a;
				}
				if (text._stringLength < 9)
				{
					continue;
				}
				string _3 = text.Substring(0, 8);
				bool flag2 = obj9 == null;
				object obj12 = !flag2;
				if (obj12 == null)
				{
					obj9 = 1;
				}
				bool flag3 = _0024CCyOOM._0024nqJbxC(_3, out _2);
				bool flag4 = !flag3;
				object obj13 = 0;
				System.__Canon _Canon2 = null;
				if (flag4)
				{
					continue;
				}
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v534 @ X8_v26+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v353 @ X8_v27+10]
				bool flag5 = (nint)0 == 0;
				obj13 = 0;
				_Canon2 = null;
				obj10 = 0;
				obj11 = 0;
				num = (ulong)(nint)(&_2);
				if (flag5)
				{
					goto IL_0588;
				}
				_Canon2 = (System.__Canon)obj4;
				// not recovered: Unmanaged memory load: [v353 @ X8_v27+10]
				bool flag6 = ((Dictionary<ulong, System.__Canon>)0).ContainsKey(_2);
				bool flag7 = !flag6;
				object obj16 = !flag7;
				obj13 = 0;
				if (obj16 != null)
				{
					continue;
				}
				object obj17 = obj;
				// not recovered: Unmanaged memory load: [v560 @ X8_v28+98]
				object obj18 = 0;
				string text2 = text.Substring(8);
				// not recovered: Unmanaged memory load: [v512 @ X8_v29+10]
				bool flag8 = (nint)0 == 0;
				obj13 = 0;
				_Canon2 = null;
				obj10 = 0;
				obj11 = 0;
				num = 8uL;
				if (!flag8)
				{
					obj13 = obj5;
					// not recovered: Unmanaged memory load: [v512 @ X8_v29+10]
					((Dictionary<ulong, System.__Canon>)0)[_2] = (System.__Canon)(object)text2;
					object obj19 = obj;
					// not recovered: Unmanaged memory load: [v580 @ X8_v30+98]
					object obj20 = 0;
					// not recovered: Unmanaged memory load: [v471 @ X8_v31+18]
					List<ulong> list = (List<ulong>)0;
					// not recovered: Unmanaged memory load: [v471 @ X8_v31+18]
					bool flag9 = (nint)0 == 0;
					_Canon2 = (System.__Canon)(object)text2;
					obj10 = 0;
					obj11 = 0;
					num = _2;
					if (!flag9)
					{
						// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+10]
						object obj21 = 0;
						obj8 = obj6;
						// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+1C]
						obj7 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+10]
						bool flag10 = (nint)0 == 0;
						_Canon2 = (System.__Canon)(object)text2;
						obj10 = 0;
						obj11 = 0;
						num = _2;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
							obj7 = 0;
							// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
							nint num2 = 0;
							// not recovered: Unmanaged memory load: [v472 @ X8_v32+18]
							bool flag11 = num2 < 0;
							object obj22 = !flag11;
							if (obj22 == null)
							{
								// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
								object obj23 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v472 @ X8_v32+18]
								obj8 = 0;
								// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v472 @ X8_v32+18]
								bool flag12 = num3 < 0;
								object obj24 = !flag12;
								_Canon2 = (System.__Canon)(object)text2;
								obj10 = 0;
								obj11 = 0;
								num = _2;
								if (obj24 == null)
								{
									// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+10]
									nint num4 = 0;
									// not recovered: Unmanaged memory load: [v344 @ X0_v57 (System.Collections.Generic.List`1<System.UInt64>)+18]
									object obj25 = num4 + 0;
									_Canon2 = (System.__Canon)(object)text2;
									continue;
								}
								goto IL_05b2;
							}
							// not recovered: Unmanaged memory load: [v216 @ X9_v6+38]
							object obj26 = 0;
							// not recovered: Unmanaged memory load: [v355 @ X8_v33+58]
							_Canon2 = (System.__Canon)0;
							// not recovered: Unmanaged memory load: [v471 @ X8_v31+18]
							((List<ulong>)0).AddWithResize(_2);
							continue;
						}
					}
					goto IL_0596;
				}
				goto IL_05a4;
			}
			// not recovered: Method not found @277284C
			obj10 = 0;
			obj11 = 0;
			num = 0uL;
			object obj27 = (object)(&enumerator2);
			goto IL_054e;
			IL_0596:
			NullReferenceException ex = new NullReferenceException();
			goto IL_05a4;
			IL_054e:
			if (obj10 == null)
			{
				return;
			}
			// not recovered: Method not found @186C100
			goto IL_057a;
			IL_05b2:
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			object obj28;
			if (num == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj10 = 1;
				obj28 = obj11;
			}
			else
			{
				bool flag13 = num != 1;
				IndexOutOfRangeException ex3 = ex2;
				if (flag13)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				obj28 = obj29;
				// not recovered: Method not found @3AE3D80
				obj11 = obj29;
			}
			// not recovered: Method not found @277284C
			bool flag14 = obj28 == null;
			num = 0uL;
			obj27 = (object)(&enumerator2);
			if (!flag14)
			{
				OutOfMemoryException ex4 = new OutOfMemoryException();
				num = 0uL;
				IndexOutOfRangeException ex3 = (IndexOutOfRangeException)(object)ex4;
				break;
			}
			goto IL_054e;
			IL_0588:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0596;
			IL_057a:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0588;
			IL_05a4:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_05b2;
		}
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60005D6")]
	[Address(RVA = "0x1AC9D50", Offset = "0x1AC5D50", Length = "0x338")]
	private unsafe static string _0024HsFkHv()
	{
		// not recovered: Unmanaged memory load: [3CDA300]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj2 = 0;
		Pages pages = new Pages();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v76 @ X0_v5+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v78 @ X8_v4+18]
		bool flag = (nint)0 == 0;
		ulong num2 = default;
		ulong num = num2;
		List<ulong>.Enumerator enumerator = (List<ulong>.Enumerator)0;
		object obj18 = default;
		NullReferenceException ex6 = default;
		NullReferenceException ex8;
		string text = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CD4DA8]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v78 @ X8_v4+18]
			List<ulong>.Enumerator enumerator2 = ((List<ulong>)0).GetEnumerator();
			object obj7 = 0;
			object obj8 = 0;
			NullReferenceException ex = (NullReferenceException)(&enumerator);
			List<ulong>.Enumerator enumerator3 = default;
			List<ulong>.Enumerator enumerator4;
			while (enumerator.MoveNext())
			{
				bool flag2 = pages == null;
				text = null;
				if (!flag2)
				{
					List<System.__Canon> seen = (List<System.__Canon>)(object)pages.seen;
					bool flag3 = obj8 == null;
					object obj9 = !flag3;
					if (obj9 == null)
					{
						obj8 = 1;
					}
					string text2 = _0024CCyOOM._0024OlOFte(num2);
					bool flag4 = obj7 == null;
					object obj10 = !flag4;
					if (obj10 == null)
					{
						obj7 = 1;
					}
					string text3 = _0024heeIMv._0024GSIWlx(146);
					bool flag5 = text2 == null;
					text = text3;
					if (flag5)
					{
						goto IL_03fa;
					}
					string text4 = (string)obj5;
					string text5 = text2.Replace(text3, (string)obj5);
					object obj11 = obj2;
					// not recovered: Unmanaged memory load: [v514 @ X8_v20+98]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [v515 @ X8_v21+10]
					bool flag6 = (nint)0 == 0;
					System.__Canon _Canon = (System.__Canon)(object)text3;
					object obj15;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v515 @ X8_v21+10]
						System.__Canon _Canon2 = ((Dictionary<ulong, System.__Canon>)0)[num2];
						string text6 = text5 + (string)(object)_Canon2;
						if (pages.seen != null)
						{
							System.__Canon[] items = seen._items;
							ex = (NullReferenceException)obj6;
							int version = seen._version + 1;
							seen._version = version;
							if (seen._items != null)
							{
								version = seen._size;
								bool flag7 = seen._size < items.Length;
								object obj13 = !flag7;
								if (obj13 == null)
								{
									int size = seen._size + 1;
									seen._size = size;
									ex = (NullReferenceException)items.Length;
									bool flag8 = seen._size < items.Length;
									object obj14 = !flag8;
									obj15 = 0;
									text4 = null;
									text = text6;
									if (obj14 == null)
									{
										object obj16 = seen._items + seen._size;
										object obj17 = obj16 + 32;
										obj17 = text6;
										// not recovered: Method not found @1833880
										obj15 = 0;
										text4 = null;
										continue;
									}
									goto IL_0408;
								}
								object stackTrace = ((Exception)ex)._stackTrace;
								// not recovered: Unmanaged memory load: [v301 @ X8_v25 (System.Object)+58]
								text4 = (string)0;
								((List<System.__Canon>)(object)pages.seen).AddWithResize((System.__Canon)(object)text6);
								obj15 = 0;
								continue;
							}
						}
						NullReferenceException ex2 = new NullReferenceException();
						text4 = null;
						_Canon = (System.__Canon)(object)text6;
					}
					NullReferenceException ex3 = new NullReferenceException();
					obj15 = 0;
					text = (string)(object)_Canon;
				}
				NullReferenceException ex4 = new NullReferenceException();
				goto IL_03fa;
				IL_0408:
				IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
				num = 0uL;
				enumerator = enumerator3;
				obj18 = 0;
				enumerator4 = enumerator3;
				ex6 = (NullReferenceException)(&enumerator);
				goto IL_0440;
				IL_03fa:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_0408;
			}
			// not recovered: Method not found @277284C
			num = 0uL;
			enumerator = enumerator3;
			obj18 = 0;
			enumerator4 = enumerator3;
			text = null;
			ex6 = (NullReferenceException)(&enumerator);
			ex8 = (NullReferenceException)(&enumerator);
			goto IL_0378;
		}
		goto IL_0440;
		IL_0646:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result = default;
		return result;
		IL_0378:
		bool flag9 = num == 0;
		object obj19 = !flag9;
		if (obj19 == null)
		{
			return JsonUtility.ToJson(pages);
		}
		goto IL_044e;
		IL_0440:
		ex8 = new NullReferenceException();
		goto IL_044e;
		IL_044e:
		// not recovered: Method not found @186C100
		object obj20;
		OutOfMemoryException ex9;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num = 1uL;
			obj20 = obj18;
		}
		else
		{
			bool flag10 = (nint)text != 1;
			OutOfMemoryException ex10 = default;
			ex9 = ex10;
			if (flag10)
			{
				goto IL_0646;
			}
			// not recovered: Method not found @3AE3D70
			object obj21 = default;
			obj20 = obj21;
			// not recovered: Method not found @3AE3D80
			obj18 = obj21;
		}
		// not recovered: Method not found @277284C
		bool flag11 = obj20 == null;
		text = null;
		ex8 = ex6;
		if (flag11)
		{
			goto IL_0378;
		}
		OutOfMemoryException ex11 = new OutOfMemoryException();
		text = null;
		ex9 = ex11;
		goto IL_0646;
	}

	[Token(Token = "0x60005D7")]
	[Address(RVA = "0x1ACA110", Offset = "0x1AC6110", Length = "0xBC")]
	public unsafe static string _0024cFMYMw(ulong _1)
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj = 0;
		_0024gHStWU();
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v5+10]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v52 @ X8_v5+10]
			bool flag = ((Dictionary<ulong, System.__Canon>)0).TryGetValue(_1, out var value);
			bool flag2 = !flag;
			object obj4 = !flag2;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				return (string)(&value);
			}
			// not recovered: Unmanaged memory load: [3CD4A78]
			return (string)0;
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x60005D8")]
	[Address(RVA = "0x1ACA1CC", Offset = "0x1AC61CC", Length = "0x15C")]
	public unsafe static void _0024qMkYzo(Action<ulong, string> _1)
	{
		// not recovered: Unmanaged memory load: [3CD92F8]
		NullReferenceException ex = (NullReferenceException)0;
		_0024gHStWU();
		nint num = (nint)ex;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4 (Il2CppClass<System.NullReferenceException>)+98]
		object obj = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+10]
		Dictionary<ulong, System.__Canon>.Enumerator enumerator2 = default;
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex2 = default;
		NullReferenceException ex3;
		nint num2 = default;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v49 @ X8_v5+10]
			Dictionary<ulong, System.__Canon>.Enumerator enumerator = ((Dictionary<ulong, System.__Canon>)0).GetEnumerator();
			while (enumerator2.MoveNext())
			{
				if (_1 != null)
				{
					// not recovered: Indirect call: [_1 @ X0 (System.Action`2<System.UInt64, System.String>)+18] (should have been resolved before IL gen)
					continue;
				}
				goto IL_0104;
			}
			// not recovered: Method not found @27AFA94
			obj2 = 0;
			obj3 = 0;
			ex2 = (NullReferenceException)(&enumerator2);
			num2 = unchecked((nint)null);
			ex3 = (NullReferenceException)(&enumerator2);
			ex = (NullReferenceException)(&enumerator2);
			goto IL_00db;
		}
		goto IL_0139;
		IL_0139:
		ex3 = new NullReferenceException();
		goto IL_0147;
		IL_0147:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex4;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj4 = obj3;
		}
		else
		{
			bool flag = num2 != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag)
			{
				goto IL_027a;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj3 = obj5;
		}
		// not recovered: Method not found @27AFA94
		bool flag2 = obj4 == null;
		num2 = unchecked((nint)null);
		ex3 = ex2;
		if (flag2)
		{
			goto IL_00db;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex4 = ex6;
		goto IL_027a;
		IL_00db:
		bool flag3 = obj2 == null;
		object obj6 = !flag3;
		if (obj6 == null)
		{
			return;
		}
		goto IL_0147;
		IL_027a:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0104:
		NullReferenceException ex7 = new NullReferenceException();
		obj2 = 0;
		obj3 = 0;
		ex2 = (NullReferenceException)(&enumerator2);
		num2 = unchecked((nint)null);
		ex = (NullReferenceException)(&enumerator2);
		goto IL_0139;
	}

	[Token(Token = "0x60005D9")]
	[Address(RVA = "0x1ACA328", Offset = "0x1AC6328", Length = "0x158")]
	static _0024YOiDJv()
	{
		// not recovered: Unmanaged memory load: [3CDA310]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD92F8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDA320]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA330]
		object obj4 = 0;
		Dictionary<ulong, System.__Canon> dictionary = new Dictionary<ulong, System.__Canon>();
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v70 @ X8_v3+98]
		object obj6 = 0;
		obj6 = dictionary;
		object obj7 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<ulong, System.__Canon> dictionary2 = new Dictionary<ulong, System.__Canon>();
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj10 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		List<ulong> list = new List<ulong>();
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v101 @ X8_v8+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v8+98]
		object obj13 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
	}
}
