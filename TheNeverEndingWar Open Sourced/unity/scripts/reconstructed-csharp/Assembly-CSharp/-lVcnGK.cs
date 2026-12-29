using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x20000F7")]
public static class _0024lVcnGK
{
	[Token(Token = "0x20000F8")]
	private class _0024HrzyYS
	{
		[Token(Token = "0x400085E")]
		[FieldOffset(Offset = "0x10")]
		public readonly SkinnedMeshRenderer[] _0024EUsahb;

		[Token(Token = "0x400085F")]
		[FieldOffset(Offset = "0x18")]
		public readonly Mesh[] _0024fUtJRu;

		[Token(Token = "0x4000860")]
		[FieldOffset(Offset = "0x20")]
		public readonly Material[][] _0024RcWYHz;

		[Token(Token = "0x4000861")]
		[FieldOffset(Offset = "0x28")]
		public readonly List<Renderer> _0024wbznoE;

		[Token(Token = "0x60006DB")]
		[Address(RVA = "0x1AE49D4", Offset = "0x1AE09D4", Length = "0x120")]
		public _0024HrzyYS()
		{
			// not recovered: Unmanaged memory load: [3CDA770]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD61D8]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CDA778]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD7188]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj5 = this + 16;
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj7 = this + 24;
			object obj8 = default;
			obj7 = obj8;
			// not recovered: Method not found @1833880
			// not recovered: Unknown call target operand: "SzArrayNew"
			object obj9 = this + 32;
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @1833880
			List<System.__Canon> list = new List<System.__Canon>();
			object obj11 = this + 40;
			obj11 = list;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x4000852")]
	public const byte _0024LrlLmm = 60;

	[Token(Token = "0x4000853")]
	private const string _0024lcGpPQ = "";

	[Token(Token = "0x4000854")]
	private const float _0024VfoFzz = 4f;

	[Token(Token = "0x4000855")]
	private const float _0024CLgepg = 14f;

	[Token(Token = "0x4000856")]
	private static readonly Dictionary<string, float> _0024hoHdxz;

	[Token(Token = "0x4000857")]
	private static readonly Dictionary<GorillaBodyRig, _0024HrzyYS> _0024EbBQxN;

	[Token(Token = "0x4000858")]
	private static readonly List<GorillaBodyRig> _0024CyxDCr;

	[Token(Token = "0x4000859")]
	private static readonly byte[] _0024GepSKO;

	[Token(Token = "0x400085A")]
	private static readonly Mesh[] _0024GOQKby;

	[Token(Token = "0x400085B")]
	private static Material _0024sMweSG;

	[Token(Token = "0x400085C")]
	private static float _0024hAJfTE;

	[Token(Token = "0x400085D")]
	private static float _0024ZToxZd;

	[Token(Token = "0x170000ED")]
	private static bool _0024ZMneaX
	{
		[Token(Token = "0x60006CC")]
		[Address(RVA = "0x1AE36DC", Offset = "0x1ADF6DC", Length = "0x6C")]
		get
		{
			string key = _0024heeIMv._0024GSIWlx(339);
			int num = PlayerPrefs.GetInt(key, 0);
			object obj = num - 1;
			return obj == null;
		}
		[Token(Token = "0x60006CD")]
		[Address(RVA = "0x1AE3748", Offset = "0x1ADF748", Length = "0x90")]
		set
		{
			string key = _0024heeIMv._0024GSIWlx(339);
			PlayerPrefs.SetInt(key, value ? 1 : 0);
			Saves._0024BwxHZw();
		}
	}

	[Token(Token = "0x170000EE")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0x1AE37D8", Offset = "0x1ADF7D8", Length = "0x8C")]
		get
		{
			if (_0024ZMneaX)
			{
				return _0024RcjOSv._0024TuhcKq;
			}
			return false;
		}
	}

	[Token(Token = "0x60006CB")]
	[Address(RVA = "0x1AE362C", Offset = "0x1ADF62C", Length = "0xB0")]
	public static void _0024iZkOKG()
	{
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Method not found @26BF84C
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v72 @ X8_v8+98]
		object obj7 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v8+98]
		object obj8 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v76 @ X8_v10+98]
		object obj10 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v76 @ X8_v10+98]
		object obj11 = 0;
		_ = 0;
	}

	[Token(Token = "0x60006CF")]
	[Address(RVA = "0x1AE3864", Offset = "0x1ADF864", Length = "0x11C")]
	public static bool _0024cionXM(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD7CC0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v98 @ X0_v7+98]
			object obj3 = 0;
			if (obj3 == null)
			{
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			if (((Dictionary<System.__Canon, float>)obj3).TryGetValue((System.__Canon)(object)_1, out float value))
			{
				float time = Time.time;
				if (time < value)
				{
					Badge _2 = _0024bBlagq._0024YSajSS(_1);
					return _0024RcjOSv._0024Fbhvuo(_2);
				}
			}
		}
		return false;
	}

	[Token(Token = "0x60006D0")]
	[Address(RVA = "0x1ADE490", Offset = "0x1ADA490", Length = "0x124")]
	public static string _0024VUhRpj()
	{
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj = 0;
		int num;
		int num2;
		if (_0024RcjOSv._0024TuhcKq)
		{
			// not recovered: Unmanaged memory load: [3CD7CC0]
			object obj2 = 0;
			bool flag = _0024TuhcKq;
			object obj3 = !flag;
			bool _ = (byte)(1 & obj3) != 0;
			_0024ZMneaX = _;
			if (_0024TuhcKq)
			{
				_0024bBlagq._0024gDOeEh();
				bool flag2 = false;
			}
			_0024PuejkI();
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v137 @ X8_v10+98]
			object obj5 = 0;
			int num3 = 0;
			bool flag3 = _0024TuhcKq;
			object obj6 = obj;
			bool flag4 = !flag3;
			object obj7 = !flag4;
			object obj8 = ~obj7;
			num = ((obj8 != null) ? 341 : (341 + 1));
			// not recovered: Unmanaged memory load: [v92 @ X0_v19+DC]
			bool flag5 = (nint)0 == 0;
			object obj9 = !flag5;
			if (obj9 == null)
			{
				num2 = num;
				goto IL_01a1;
			}
		}
		else
		{
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v62 @ X0_v11+DC]
			bool flag6 = (nint)0 == 0;
			object obj11 = !flag6;
			num2 = 340;
			num = 340;
			if (obj11 == null)
			{
				goto IL_01a1;
			}
		}
		goto IL_01ae;
		IL_01a1:
		num = num2;
		goto IL_01ae;
		IL_01ae:
		return _0024heeIMv._0024GSIWlx(num);
	}

	[Token(Token = "0x60006D1")]
	[Address(RVA = "0x1AE3980", Offset = "0x1ADF980", Length = "0x18C")]
	private static void _0024PuejkI()
	{
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		float time = Time.time;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v55 @ X0_v4+98]
		object obj4 = 0;
		float num = time + 4f;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v83 @ X0_v9+98]
		object obj6 = 0;
		if (!(UnityEngine.Object)obj6)
		{
			return;
		}
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v99 @ X8_v10+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v100 @ X8_v11+18]
		if ((nint)0 != 0)
		{
			_ = 60;
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v172 @ X8_v15+98]
			object obj10 = 0;
			bool flag = _0024TuhcKq;
			// not recovered: Unmanaged memory load: [v132 @ X8_v16+18]
			if ((nint)0 != 0 && obj6 != null)
			{
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v176 @ X8_v19+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v166 @ X8_v20+18]
				((PlayerNetwork)obj6)._0024JyIUcS((byte[])0, 2, true);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60006D2")]
	[Address(RVA = "0x1AE3B0C", Offset = "0x1ADFB0C", Length = "0xE0")]
	public static void _0024wFLDrL(string _1, byte[] _2, int _3)
	{
		if (_3 < 2)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj = 0;
		object obj2 = obj;
		if (_2 != null)
		{
			// not recovered: Unmanaged memory load: [v66 @ X0_v3+98]
			object obj3 = 0;
			bool flag = _2[1] != 1;
			float value = 0f;
			if (!flag)
			{
				float time = Time.time;
				value = time + 14f;
			}
			if (obj3 != null)
			{
				((Dictionary<System.__Canon, float>)obj3)[(System.__Canon)(object)_1] = value;
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60006D3")]
	[Address(RVA = "0x1AD1B78", Offset = "0x1ACDB78", Length = "0x944")]
	public unsafe static void _0024SxtuHV()
	{
		// not recovered: Unmanaged memory load: [3CDA428]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj2 = 0;
		object obj3 = new object();
		float time = Time.time;
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v85 @ X0_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X8_v4+30]
		bool flag = time < 0f;
		if (!flag && _0024TuhcKq)
		{
			_0024PuejkI();
		}
		float time2 = Time.time;
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v113 @ X8_v5+98]
		object obj7 = 0;
		float num = time2;
		// not recovered: Unmanaged memory load: [v114 @ X8_v6+34]
		float num2 = num - 0f;
		// not recovered: Unmanaged memory load: [v114 @ X8_v6+34]
		bool flag2 = time2 < 0f;
		bool flag3 = num2 == 0f;
		if (flag2)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj8 = 0;
		float time3 = Time.time;
		object obj9 = obj2;
		float num3 = time3;
		// not recovered: Unmanaged memory load: [A1DB10]
		float num4 = num3 + 0f;
		// not recovered: Unmanaged memory load: [v270 @ X8_v9+98]
		object obj10 = 0;
		object obj11 = obj8;
		bool flag4 = obj3 == null;
		object obj12 = 0;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		bool flag5 = false;
		bool flag6 = false;
		UnityEngine.Object obj17;
		int num7 = default;
		int num5;
		int num6 = default;
		IndexOutOfRangeException ex;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [v371 @ X0_v15+98]
			object obj13 = 0;
			flag5 = (byte)(obj3 + 16) != 0;
			((bool*)(flag5 ? 1 : 0))->m_value = (byte)(int)obj13 != 0;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj14 = 0;
			object obj15 = obj14;
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v655 @ X0_v80+98]
			ex = (IndexOutOfRangeException)0;
			obj17 = (UnityEngine.Object)((bool*)(flag5 ? 1 : 0))->m_value;
			object obj18 = obj16;
			UnityEngine.Object obj19 = (UnityEngine.Object)(object)ex;
			// not recovered: Unmanaged memory load: [v243 @ X8_v61+DC]
			num5 = 0;
			if (!(UnityEngine.Object)((bool*)(flag5 ? 1 : 0))->m_value || !(UnityEngine.Object)(object)ex)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD5158]
			object obj20 = 0;
			object obj21 = obj20;
			// not recovered: Unmanaged memory load: [v799 @ X0_v90+98]
			object obj22 = 0;
			bool flag7 = (UnityEngine.Object)obj22;
			bool flag8 = !flag7;
			flag6 = false;
			if (flag8)
			{
				goto IL_0342;
			}
			bool value = ((bool*)(flag5 ? 1 : 0))->m_value;
			bool flag9 = (byte)(~(((bool*)(flag5 ? 1 : 0))->m_value ? 1u : 0u)) != 0;
			obj12 = 0;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			flag6 = false;
			if (!flag9)
			{
				// not recovered: Unmanaged memory load: [v492 @ X8_v86 (System.Boolean)+40]
				obj17 = (UnityEngine.Object)0;
				bool flag10 = _0024TuhcKq;
				bool value2 = ((bool*)(flag5 ? 1 : 0))->m_value;
				bool flag11 = (byte)(~(((bool*)(flag5 ? 1 : 0))->m_value ? 1u : 0u)) != 0;
				obj12 = 0;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				flag6 = false;
				if (!flag11)
				{
					// not recovered: Unmanaged memory load: [3CDA450]
					ex = (IndexOutOfRangeException)0;
					object obj23 = default;
					Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj3, (IntPtr)obj23);
					// not recovered: Unmanaged memory load: [3CDA458]
					obj23 = 0;
					// not recovered: Unmanaged memory load: [3CDA430]
					object obj24 = 0;
					num6 = (int)obj24;
					// not recovered: Method not found @2020314
					object obj25 = obj20;
					// not recovered: Unmanaged memory load: [v474 @ X0_v129+98]
					object obj26 = 0;
					object obj27 = obj26;
					bool flag12 = obj26 == null;
					obj12 = 0;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
					num7 = 0;
					flag5 = flag10;
					flag6 = (byte)(int)predicate != 0;
					if (!flag12)
					{
						// not recovered: Unmanaged memory load: [v494 @ X8_v96+40]
						num7 = 0;
						// not recovered: Unmanaged memory load: [v492 @ X8_v86 (System.Boolean)+40]
						nint num8 = 0;
						bool _ = flag10;
						// not recovered: Unmanaged memory load: [v494 @ X8_v96+40]
						int num9 = default;
						_0024ryfAbV((GorillaBodyRig)num8, _, num9, 0);
						num6 = num9;
						flag5 = flag10;
						flag6 = flag10;
						goto IL_0342;
					}
				}
			}
		}
		goto IL_10a9;
		IL_103c:
		NullReferenceException ex2 = new NullReferenceException();
		object obj28 = default;
		obj12 = obj28;
		IndexOutOfRangeException ex3 = null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		IndexOutOfRangeException ex4 = null;
		IndexOutOfRangeException ex5 = (IndexOutOfRangeException)(&obj12);
		int num10;
		num5 = num10;
		int num11;
		num7 = num11;
		goto IL_107f;
		IL_1411:
		bool flag13 = ex4 == null;
		object obj29 = !flag13;
		IndexOutOfRangeException ex6;
		ex3 = ex6;
		int num12;
		flag6 = (byte)num12 != 0;
		object obj31;
		IndexOutOfRangeException ex7;
		if (obj29 == null)
		{
			bool flag14 = ex6 == null;
			object obj30 = !flag14;
			ex3 = ex6;
			flag6 = (byte)num12 != 0;
			ex7 = ex4;
			if (obj30 == null)
			{
				if ((nint)obj31 != 9)
				{
					bool flag15 = obj31 == null;
					object obj32 = !flag15;
					if (obj32 != null)
					{
						return;
					}
				}
				object obj33 = obj2;
				// not recovered: Unmanaged memory load: [v885 @ X8_v20+98]
				object obj34 = 0;
				// not recovered: Unmanaged memory load: [v871 @ X9_v4+10]
				ex = (IndexOutOfRangeException)0;
				// not recovered: Unmanaged memory load: [v871 @ X9_v4+10]
				bool flag16 = (nint)0 == 0;
				ex3 = ex6;
				flag6 = (byte)num12 != 0;
				if (!flag16)
				{
					num6 = (int)((Exception)ex)._message;
					// not recovered: Unmanaged memory load: [v419 @ X9_v22 (System.IndexOutOfRangeException)+1C]
					num5 = (int)((nint)0 + (nint)1);
					((Exception)ex)._message = null;
					if ((nint)((Exception)ex)._message >= 1)
					{
						Array.Clear((Array)(object)((Exception)ex)._className, 0, (int)((Exception)ex)._message);
						obj33 = obj2;
						num7 = 0;
						num12 = 0;
					}
					// not recovered: Unmanaged memory load: [v885 @ X8_v20+98]
					object obj35 = 0;
					// not recovered: Unmanaged memory load: [v499 @ X8_v21+8]
					bool flag17 = (nint)0 == 0;
					ex3 = ex6;
					flag6 = (byte)num12 != 0;
					if (!flag17)
					{
						// not recovered: Unmanaged memory load: [3CDA440]
						object obj36 = 0;
						flag6 = (byte)(int)obj36 != 0;
						// not recovered: Unmanaged memory load: [v499 @ X8_v21+8]
						Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)0).Keys;
						bool flag18 = keys == null;
						ex3 = ex6;
						if (!flag18)
						{
							Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator2 = keys.GetEnumerator();
							// not recovered: Unmanaged memory load: [3CDA448]
							object obj37 = 0;
							ex = (IndexOutOfRangeException)(&enumerator);
							float num13 = default;
							while (enumerator.MoveNext())
							{
								bool flag19 = (UnityEngine.Object)(object)ex6;
								bool flag20 = !flag19;
								object obj38 = !flag20;
								if (obj38 != null)
								{
									continue;
								}
								object obj39 = obj2;
								// not recovered: Unmanaged memory load: [v1176 @ X8_v35+98]
								object obj40 = 0;
								// not recovered: Unmanaged memory load: [v1177 @ X8_v36+10]
								List<System.__Canon> list = (List<System.__Canon>)0;
								// not recovered: Unmanaged memory load: [v1177 @ X8_v36+10]
								bool flag21 = (nint)0 == 0;
								ex3 = null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)num13;
								ex4 = null;
								ex5 = (IndexOutOfRangeException)(&enumerator);
								num4 = num13;
								flag6 = false;
								if (!flag21)
								{
									System.__Canon[] items = list._items;
									ex = (IndexOutOfRangeException)obj37;
									num5 = list._version + 1;
									list._version = num5;
									bool flag22 = list._items == null;
									ex3 = null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)num13;
									ex4 = null;
									ex5 = (IndexOutOfRangeException)(&enumerator);
									num4 = num13;
									flag6 = false;
									if (!flag22)
									{
										num5 = list._size;
										bool flag23 = list._size < items.Length;
										object obj41 = !flag23;
										if (obj41 == null)
										{
											int size = list._size + 1;
											list._size = size;
											ex = (IndexOutOfRangeException)items.Length;
											bool flag24 = list._size < items.Length;
											object obj42 = !flag24;
											ex3 = null;
											enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)num13;
											ex4 = null;
											ex5 = (IndexOutOfRangeException)(&enumerator);
											num4 = num13;
											flag6 = false;
											if (obj42 == null)
											{
												object obj43 = list._items + list._size;
												object obj44 = obj43 + 32;
												obj44 = ex6;
												// not recovered: Method not found @1833880
												continue;
											}
											goto IL_10b7;
										}
										object stackTrace = ((Exception)ex)._stackTrace;
										// not recovered: Unmanaged memory load: [v1104 @ X8_v38 (System.Object)+58]
										num6 = 0;
										// not recovered: Unmanaged memory load: [v1177 @ X8_v36+10]
										((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)ex6);
										continue;
									}
								}
								goto IL_107f;
							}
							// not recovered: Method not found @27B03C4
							ex3 = null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)num13;
							ex4 = null;
							ex5 = (IndexOutOfRangeException)(&enumerator);
							ex = null;
							num4 = num13;
							flag6 = false;
							ex7 = (IndexOutOfRangeException)(&enumerator);
							goto IL_10c5;
						}
					}
				}
				goto IL_10a9;
			}
			goto IL_10c5;
		}
		goto IL_10d4;
		IL_108d:
		NullReferenceException ex8 = new NullReferenceException();
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_10a9;
		IL_04b6:
		// not recovered: Method not found @186D9C8
		num6 = 0;
		goto IL_125d;
		IL_125d:
		// not recovered: Unmanaged memory load: [v966 @ X0_v94+8]
		flag6 = false;
		// not recovered: Indirect call: [v966 @ X0_v94] (should have been resolved before IL gen)
		if (obj28 == null)
		{
			goto IL_0923;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		flag5 = false;
		// not recovered: Unmanaged memory load: [3CD5138]
		obj17 = (UnityEngine.Object)0;
		num10 = num5;
		int num14 = num6;
		num11 = num7;
		object obj45 = obj28;
		object obj50 = default;
		UnityEngine.Object obj54 = default;
		while (true)
		{
			object obj46 = obj45;
			// not recovered: Unmanaged memory load: [v1062 @ X8_v75+126]
			ex = (IndexOutOfRangeException)0;
			// not recovered: Unmanaged memory load: [v1062 @ X8_v75+126]
			if ((nint)0 == 0)
			{
				goto IL_0603;
			}
			// not recovered: Unmanaged memory load: [v1062 @ X8_v75+90]
			int num15 = (int)((nint)0 + (nint)8);
			bool flag25 = flag;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1144 @ X10_v42 (System.Int32)-8]
				num2 = 0f - (float)(((bool*)(flag5 ? 1 : 0))->m_value ? 1 : 0);
				flag2 = num2 < 0f;
				// not recovered: Unmanaged memory load: [v1144 @ X10_v42 (System.Int32)-8]
				if ((nint)0 == (((bool*)(flag5 ? 1 : 0))->m_value ? 1 : 0))
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1062 @ X8_v75+126]
				ex = (IndexOutOfRangeException)(-1);
				num2 = (float)ex - 1f;
				flag2 = num2 < 0f;
				flag3 = num2 == 0f;
				num10 = num15 + 16;
				flag = (nint)ex != 1;
				flag25 = flag;
				num15 = num10;
				if (flag)
				{
					continue;
				}
				goto IL_0603;
			}
			ex = (IndexOutOfRangeException)((int*)num15)->m_value;
			object obj47 = obj46 + ((int*)num15)->m_value;
			object obj48 = obj47 + 304;
			flag = flag25;
			num10 = num15;
			num6 = num14;
			goto IL_12f0;
			IL_12f0:
			// not recovered: Unmanaged memory load: [v1168 @ X0_v101+8]
			flag6 = false;
			// not recovered: Indirect call: [v1168 @ X0_v101] (should have been resolved before IL gen)
			object obj49 = obj50 & 1;
			bool flag26 = obj49 == null;
			num5 = num10;
			num7 = num11;
			if (flag26)
			{
				break;
			}
			if (obj28 == null)
			{
				goto IL_103c;
			}
			object obj51 = obj28;
			// not recovered: Unmanaged memory load: [v1180 @ X8_v78+126]
			ex = (IndexOutOfRangeException)0;
			// not recovered: Unmanaged memory load: [v1180 @ X8_v78+126]
			if ((nint)0 == 0)
			{
				goto IL_076c;
			}
			// not recovered: Unmanaged memory load: [v1180 @ X8_v78+90]
			int num16 = (int)((nint)0 + (nint)8);
			bool flag27 = flag;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1297 @ X10_v37 (System.Int32)-8]
				num2 = 0f - (float)obj17;
				flag2 = num2 < 0f;
				// not recovered: Unmanaged memory load: [v1297 @ X10_v37 (System.Int32)-8]
				if (0 == (nint)obj17)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1180 @ X8_v78+126]
				ex = (IndexOutOfRangeException)(-1);
				num2 = (float)ex - 1f;
				flag2 = num2 < 0f;
				flag3 = num2 == 0f;
				num10 = num16 + 16;
				flag = (nint)ex != 1;
				flag27 = flag;
				num16 = num10;
				if (flag)
				{
					continue;
				}
				goto IL_076c;
			}
			ex = (IndexOutOfRangeException)((int*)num16)->m_value;
			object obj52 = obj51 + ((int*)num16)->m_value;
			object obj53 = obj52 + 304;
			flag = flag27;
			num10 = num16;
			goto IL_1397;
			IL_1397:
			// not recovered: Indirect call: [v1331 @ X0_v105] (should have been resolved before IL gen)
			bool flag28 = obj54;
			bool flag29 = !flag28;
			flag6 = false;
			if (!flag29)
			{
				bool flag30 = (object)obj54 == null;
				obj12 = obj28;
				ex3 = null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				ex4 = null;
				ex5 = (IndexOutOfRangeException)(&obj12);
				num5 = num10;
				num7 = num11;
				flag6 = false;
				if (flag30)
				{
					goto IL_108d;
				}
				// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+100]
				object obj55 = 0 & 0x80000000L;
				bool flag31 = obj55 == null;
				object obj56 = !flag31;
				flag6 = false;
				if (obj56 == null)
				{
					// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+20]
					bool flag32 = _0024cionXM((string)0);
					// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+FC]
					num11 = 0;
					// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+100]
					num6 = 0;
					// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+60]
					nint num17 = 0;
					bool _2 = flag32;
					// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+100]
					nint num18 = 0;
					// not recovered: Unmanaged memory load: [v1335 @ X0_v107 (UnityEngine.Object)+FC]
					_0024ryfAbV((GorillaBodyRig)num17, _2, (int)num18, 0);
					flag6 = flag32;
				}
			}
			bool flag33 = obj28 == null;
			object obj57 = !flag33;
			num5 = num10;
			num7 = num11;
			num14 = num6;
			obj45 = obj28;
			if (obj57 != null)
			{
				continue;
			}
			goto IL_0923;
			IL_076c:
			// not recovered: Method not found @186D9C8
			num6 = 0;
			goto IL_1397;
			IL_0603:
			// not recovered: Method not found @186D9C8
			num6 = 0;
			goto IL_12f0;
		}
		obj12 = obj28;
		ex6 = null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		ex4 = null;
		ex5 = (IndexOutOfRangeException)(&obj12);
		obj31 = 9;
		goto IL_158b;
		IL_10d4:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		if ((flag6 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			ex3 = (IndexOutOfRangeException)1;
		}
		else
		{
			if (!flag6)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj58 = default;
			ex4 = (IndexOutOfRangeException)obj58;
		}
		ex6 = ex3;
		obj31 = 0;
		goto IL_158b;
		IL_158b:
		nint num19 = (nint)ex5;
		bool flag34 = ex5 == null;
		num12 = (flag6 ? 1 : 0);
		if (flag34)
		{
			goto IL_1411;
		}
		object obj59 = num19;
		// not recovered: Unmanaged memory load: [3CD4D08]
		num5 = 0;
		// not recovered: Unmanaged memory load: [v774 @ X8_v40+126]
		ex = (IndexOutOfRangeException)0;
		// not recovered: Unmanaged memory load: [v774 @ X8_v40+126]
		if ((nint)0 == 0)
		{
			goto IL_0a15;
		}
		// not recovered: Unmanaged memory load: [v774 @ X8_v40+90]
		int num20 = (int)((nint)0 + (nint)8);
		while (true)
		{
			// not recovered: Unmanaged memory load: [v837 @ X10_v16 (System.Int32)-8]
			if ((nint)0 == ((int*)num5)->m_value)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v774 @ X8_v40+126]
			ex = (IndexOutOfRangeException)(-1);
			num5 = num20 + 16;
			bool flag35 = (nint)ex != 1;
			num20 = num5;
			if (flag35)
			{
				continue;
			}
			goto IL_0a15;
		}
		ex = (IndexOutOfRangeException)((int*)num20)->m_value;
		object obj60 = obj59 + ((int*)num20)->m_value;
		object obj61 = obj60 + 304;
		num5 = num20;
		goto IL_1473;
		IL_0a15:
		// not recovered: Method not found @186D9C8
		num6 = 0;
		goto IL_1473;
		IL_0923:
		throw new NullReferenceException();
		IL_10c5:
		// not recovered: Method not found @186C100
		goto IL_10d4;
		IL_1473:
		// not recovered: Unmanaged memory load: [v866 @ X0_v42+8]
		num12 = 0;
		// not recovered: Indirect call: [v866 @ X0_v42] (should have been resolved before IL gen)
		goto IL_1411;
		IL_0342:
		bool flag36 = ex == null;
		obj12 = 0;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		if (!flag36)
		{
			// not recovered: Unmanaged memory load: [v1027 @ X20_v24 (UnityEngine.Object)+50]
			object obj62 = 0;
			// not recovered: Unmanaged memory load: [v1027 @ X20_v24 (UnityEngine.Object)+50]
			bool flag37 = (nint)0 == 0;
			obj12 = 0;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			if (!flag37)
			{
				object obj63 = obj62;
				// not recovered: Unmanaged memory load: [3CD5130]
				num5 = 0;
				// not recovered: Unmanaged memory load: [v876 @ X8_v68+126]
				ex = (IndexOutOfRangeException)0;
				// not recovered: Unmanaged memory load: [v876 @ X8_v68+126]
				if ((nint)0 == 0)
				{
					goto IL_04b6;
				}
				// not recovered: Unmanaged memory load: [v876 @ X8_v68+90]
				int num21 = (int)((nint)0 + (nint)8);
				bool flag38 = flag;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v926 @ X10_v47 (System.Int32)-8]
					num2 = 0f - (float)((int*)num5)->m_value;
					flag2 = num2 < 0f;
					// not recovered: Unmanaged memory load: [v926 @ X10_v47 (System.Int32)-8]
					if ((nint)0 == ((int*)num5)->m_value)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v876 @ X8_v68+126]
					ex = (IndexOutOfRangeException)(-1);
					num2 = (float)ex - 1f;
					flag2 = num2 < 0f;
					flag3 = num2 == 0f;
					num5 = num21 + 16;
					flag = (nint)ex != 1;
					flag38 = flag;
					num21 = num5;
					if (flag)
					{
						continue;
					}
					goto IL_04b6;
				}
				ex = (IndexOutOfRangeException)((int*)num21)->m_value;
				object obj64 = obj63 + ((int*)num21)->m_value;
				object obj65 = obj64 + 304;
				flag = flag38;
				num5 = num21;
				goto IL_125d;
			}
		}
		goto IL_10a9;
		IL_10b7:
		ex7 = new IndexOutOfRangeException();
		goto IL_10c5;
		IL_10a9:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_10b7;
		IL_107f:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_108d;
	}

	[Token(Token = "0x60006D4")]
	[Address(RVA = "0x1AE3D7C", Offset = "0x1ADFD7C", Length = "0x19C")]
	private static Mesh _0024BJYQfc(int _1, int _2)
	{
		object obj = _2 + _1;
		if ((nint)obj >= 0)
		{
			// not recovered: Unmanaged memory load: [3CD7CC0]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v83 @ X0_v6+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
			if ((nint)0 == 0)
			{
				goto IL_02c6;
			}
			// not recovered: Unmanaged memory load: [v87 @ X8_v7+18]
			bool flag = (nint)obj < 0;
			object obj6 = !flag;
			// not recovered: Unmanaged memory load: [v87 @ X8_v7+18]
			if ((nint)obj < 0)
			{
				if (obj6 == null)
				{
					// not recovered: Unmanaged memory load: [v94 @ X8_v6+20]
					object obj7 = 0 + obj;
					// not recovered: Unmanaged memory load: [v237 @ X8_v10+20]
					bool flag2 = (UnityEngine.Object)0;
					bool flag3 = !flag2;
					object obj8 = !flag3;
					if (obj8 == null)
					{
						object obj9 = obj2;
						// not recovered: Unmanaged memory load: [v255 @ X9_v11+98]
						object obj10 = 0;
						// not recovered: Unmanaged memory load: [v257 @ X8_v18+20]
						object obj11 = 0;
						int _3 = ((_2 != 0) ? 343 : (343 + 1));
						string text = _0024heeIMv._0024GSIWlx(_3);
						int num = default;
						string text2 = num.ToString();
						string text3 = text + text2;
						// not recovered: Unmanaged memory load: [3CD67A8]
						object obj12 = 0;
						// not recovered: Method not found @1FC30BC
						// not recovered: Unmanaged memory load: [v257 @ X8_v18+20]
						if ((nint)0 == 0)
						{
							goto IL_02c6;
						}
						// not recovered: Unmanaged memory load: [v183 @ X20_v8+18]
						bool flag4 = (nint)obj < 0;
						object obj13 = !flag4;
						if (obj13 != null)
						{
							goto IL_02d4;
						}
						// not recovered: Unmanaged memory load: [v257 @ X8_v18+20]
						object obj14 = 0 + obj;
						object obj15 = obj14 + 32;
						object obj16 = default;
						obj15 = obj16;
						// not recovered: Method not found @1833880
					}
					object obj17 = obj2;
					// not recovered: Unmanaged memory load: [v263 @ X8_v12+98]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [v264 @ X8_v13+20]
					object obj19 = 0;
					// not recovered: Unmanaged memory load: [v264 @ X8_v13+20]
					if ((nint)0 == 0)
					{
						goto IL_02c6;
					}
					// not recovered: Unmanaged memory load: [v181 @ X8_v14+18]
					bool flag5 = (nint)obj < 0;
					object obj20 = !flag5;
					if (obj20 == null)
					{
						// not recovered: Unmanaged memory load: [v264 @ X8_v13+20]
						object obj21 = 0 + obj;
						// not recovered: Unmanaged memory load: [v127 @ X8_v15+20]
						return (Mesh)0;
					}
				}
				goto IL_02d4;
			}
		}
		return null;
		IL_02c6:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02d4;
		IL_02d4:
		return (Mesh)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x60006D5")]
	[Address(RVA = "0x1AE3BF4", Offset = "0x1ADFBF4", Length = "0x188")]
	private static void _0024ryfAbV(GorillaBodyRig _1, bool _2, int _3, int _4)
	{
		if (!_1)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v148 @ X0_v8+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v150 @ X8_v6+8]
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).ContainsKey((System.__Canon)(object)_1);
		if (flag == _2)
		{
			return;
		}
		int num = Stump._0024REtIPr(_1, 0);
		if (num > 0)
		{
			return;
		}
		int num2 = Stump._0024REtIPr(_1, 1);
		if (num2 <= 0)
		{
			if (_2)
			{
				_0024CwqkcE(_1, _3);
			}
			else
			{
				_0024qMnYTI(_1, _4);
			}
			Wounds._0024xbGSMv(_1);
			Wounds._0024CxyTrM(_1);
			SpawnShield._0024EiptgU(_1);
		}
	}

	[Token(Token = "0x60006D6")]
	[Address(RVA = "0x1AE3F18", Offset = "0x1ADFF18", Length = "0x79C")]
	private unsafe static void _0024CwqkcE(GorillaBodyRig _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj = 0;
		Mesh mesh = _0024BJYQfc(_2, 0);
		Mesh mesh2 = _0024BJYQfc(_2, 1);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X9_v1+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v741 @ X9_v28+28]
		object obj4;
		if ((bool)(UnityEngine.Object)0)
		{
			obj4 = 0;
		}
		else
		{
			string text = _0024heeIMv._0024GSIWlx(345);
			// not recovered: Unmanaged memory load: [3CD63B8]
			object obj5 = 0;
			// not recovered: Method not found @1FC30BC
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v272 @ X8_v78+98]
			obj3 = 0;
			// not recovered: Unmanaged memory load: [v272 @ X8_v78+98]
			object obj7 = (nint)0 + (nint)40;
			// not recovered: Method not found @1833880
			obj4 = 1;
		}
		if (!mesh || !mesh2)
		{
			return;
		}
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v359 @ X8_v7+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v251 @ X8_v8+28]
		if (!(UnityEngine.Object)0)
		{
			return;
		}
		TownPing._0024tzKinL(_1);
		// not recovered: Unmanaged memory load: [3CDA760]
		object obj10 = 0;
		_0024HrzyYS obj11 = new _0024HrzyYS();
		bool flag = (object)_1 == null;
		GorillaBodyRig gorillaBodyRig = null;
		object obj13 = default;
		uint num2 = default;
		IndexOutOfRangeException ex = default;
		nint num;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD5618]
			object obj12 = 0;
			num = (nint)obj12;
			// not recovered: Method not found @1E46280
			bool flag2 = obj13 == null;
			gorillaBodyRig = (GorillaBodyRig)1;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
				bool flag3 = (nint)0 < (nint)1;
				gorillaBodyRig = (GorillaBodyRig)1;
				if (flag3)
				{
					goto IL_0709;
				}
				// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
				object obj14 = 0 & 0xFFFFFFFFL;
				object obj15 = obj13 + 32;
				uint num3 = default;
				num2 = num3;
				string text2 = null;
				nint num4 = (nint)obj12;
				GorillaBodyRig gorillaBodyRig2 = (GorillaBodyRig)1;
				while (true)
				{
					bool flag4 = System.Runtime.CompilerServices.Unsafe.As<string, UIntPtr>(ref text2) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj14);
					object obj16 = !flag4;
					num = num4;
					gorillaBodyRig = gorillaBodyRig2;
					if (obj16 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v397 @ X29_v13+v401 @ X26_v17 (System.String)*8]
					bool flag5 = _0024hDXxkG((SkinnedMeshRenderer)0, _1);
					bool flag6 = !flag5;
					gorillaBodyRig = _1;
					if (flag6)
					{
						goto IL_06af;
					}
					bool flag7 = obj11 == null;
					num = num4;
					gorillaBodyRig = _1;
					GorillaBodyRig gorillaBodyRig3;
					if (!flag7)
					{
						SkinnedMeshRenderer[] array = obj11._0024EUsahb;
						bool flag8 = obj11._0024EUsahb == null;
						num = num4;
						gorillaBodyRig = _1;
						if (!flag8)
						{
							bool flag9 = array.Length == 0;
							num = num4;
							gorillaBodyRig = _1;
							if (flag9)
							{
								break;
							}
							bool flag10 = array[0];
							bool flag11 = !flag10;
							num = num4;
							gorillaBodyRig3 = null;
							if (flag11)
							{
								goto IL_058e;
							}
							// not recovered: Unmanaged memory load: [v397 @ X29_v13+v401 @ X26_v17 (System.String)*8]
							bool flag12 = (nint)0 == 0;
							num = num4;
							gorillaBodyRig = null;
							if (!flag12)
							{
								// not recovered: Unmanaged memory load: [v397 @ X29_v13+v401 @ X26_v17 (System.String)*8]
								Mesh sharedMesh = ((SkinnedMeshRenderer)0).sharedMesh;
								bool flag13 = (object)sharedMesh == null;
								num = num4;
								gorillaBodyRig = null;
								if (!flag13)
								{
									uint indexCount = sharedMesh.GetIndexCount(0);
									SkinnedMeshRenderer[] array2 = obj11._0024EUsahb;
									bool flag14 = obj11._0024EUsahb == null;
									num = unchecked((nint)null);
									gorillaBodyRig = null;
									if (!flag14)
									{
										bool flag15 = array2.Length == 0;
										num = unchecked((nint)null);
										gorillaBodyRig = null;
										if (flag15)
										{
											break;
										}
										bool flag16 = (object)array2[0] == null;
										num = unchecked((nint)null);
										gorillaBodyRig = null;
										if (!flag16)
										{
											Mesh sharedMesh2 = array2[0].sharedMesh;
											bool flag17 = (object)sharedMesh2 == null;
											num = unchecked((nint)null);
											gorillaBodyRig = null;
											if (!flag17)
											{
												uint indexCount2 = sharedMesh2.GetIndexCount(0);
												bool flag18 = (int)indexCount < (int)indexCount2;
												object obj17 = !flag18;
												object obj18 = indexCount - indexCount2;
												bool flag19 = obj18 == null;
												object obj19 = ~obj17;
												object obj20 = obj19 | flag19;
												num = unchecked((nint)null);
												gorillaBodyRig3 = null;
												num2 = indexCount;
												num4 = unchecked((nint)null);
												gorillaBodyRig = null;
												if (obj20 == null)
												{
													goto IL_058e;
												}
												goto IL_06af;
											}
										}
									}
								}
							}
						}
					}
					goto IL_163d;
					IL_058e:
					SkinnedMeshRenderer[] array3 = obj11._0024EUsahb;
					bool flag20 = obj11._0024EUsahb == null;
					gorillaBodyRig = gorillaBodyRig3;
					if (!flag20)
					{
						// not recovered: Unmanaged memory load: [v397 @ X29_v13+v401 @ X26_v17 (System.String)*8]
						if ((nint)0 != 0)
						{
							nint num5 = (nint)array3;
							// not recovered: Unmanaged memory load: [v722 @ X8_v70 (Il2CppClass<UnityEngine.SkinnedMeshRenderer[]>)+40]
							gorillaBodyRig3 = (GorillaBodyRig)0;
							// not recovered: Method not found @1833984
							bool flag21 = ex == null;
							// not recovered: Unmanaged memory load: [v722 @ X8_v70 (Il2CppClass<UnityEngine.SkinnedMeshRenderer[]>)+40]
							gorillaBodyRig = (GorillaBodyRig)0;
							if (flag21)
							{
								goto IL_1659;
							}
						}
						bool flag22 = array3.Length == 0;
						gorillaBodyRig = gorillaBodyRig3;
						if (flag22)
						{
							break;
						}
						num2 = (uint)(obj11._0024EUsahb + 32);
						uint num6 = num2;
						// not recovered: Unmanaged memory load: [v397 @ X29_v13+v401 @ X26_v17 (System.String)*8]
						((uint*)(int)num6)->m_value = 0u;
						// not recovered: Method not found @1833880
						num4 = num;
						// not recovered: Unmanaged memory load: [v397 @ X29_v13+v401 @ X26_v17 (System.String)*8]
						gorillaBodyRig = (GorillaBodyRig)0;
						goto IL_06af;
					}
					goto IL_163d;
					IL_06af:
					// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
					obj14 = 0;
					string text3 = text2 + 1;
					// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
					bool flag23 = (nint)text3 < 0;
					num = num4;
					text2 = text3;
					gorillaBodyRig2 = gorillaBodyRig;
					if (flag23)
					{
						continue;
					}
					goto IL_0709;
				}
				goto IL_164b;
			}
		}
		goto IL_163d;
		IL_164b:
		ex = new IndexOutOfRangeException();
		goto IL_1659;
		IL_0c22:
		SkinnedMeshRenderer[] array4 = obj11._0024EUsahb;
		GorillaBodyRig gorillaBodyRig4;
		if (obj11._0024EUsahb != null)
		{
			object obj21 = array4.Length & 0xFFFFFFFEL;
			if (obj21 == null)
			{
				goto IL_164b;
			}
			if (!array4[1])
			{
				return;
			}
			SkinnedMeshRenderer[] array5 = obj11._0024EUsahb;
			bool flag24 = obj11._0024EUsahb == null;
			gorillaBodyRig = null;
			if (!flag24)
			{
				object obj22 = array5.Length & 0xFFFFFFFEL;
				bool flag25 = obj22 == null;
				gorillaBodyRig = null;
				if (flag25)
				{
					goto IL_164b;
				}
				bool flag26 = (object)array5[1] == null;
				gorillaBodyRig = null;
				if (!flag26)
				{
					Transform[] bones = array5[1].bones;
					bool flag27 = bones == null;
					gorillaBodyRig = null;
					if (!flag27)
					{
						bool flag28 = (object)mesh2 == null;
						gorillaBodyRig = null;
						if (!flag28)
						{
							int bindposeCount = mesh2.bindposeCount;
							if (bindposeCount != bones.Length)
							{
								return;
							}
							// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
							bool flag29 = (nint)0 < (nint)1;
							gorillaBodyRig4 = null;
							if (flag29)
							{
								goto IL_116e;
							}
							// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
							object obj23 = 0 & 0xFFFFFFFFL;
							// not recovered: Unmanaged memory load: [3CD7180]
							object obj24 = 0;
							object obj25 = obj13 + 32;
							nint num7 = num;
							gorillaBodyRig = null;
							object obj26 = 0;
							while (true)
							{
								bool flag30 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj26) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23);
								object obj27 = !flag30;
								num = num7;
								if (obj27 != null)
								{
									break;
								}
								SkinnedMeshRenderer[] array6 = obj11._0024EUsahb;
								bool flag31 = obj11._0024EUsahb == null;
								num = num7;
								if (!flag31)
								{
									bool flag32 = array6.Length == 0;
									num = num7;
									if (flag32)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
									bool flag33 = (UnityEngine.Object)0 == array6[0];
									bool flag34 = !flag33;
									object obj28 = !flag34;
									num = unchecked((nint)null);
									gorillaBodyRig4 = (GorillaBodyRig)(object)array6[0];
									if (obj28 == null)
									{
										SkinnedMeshRenderer[] array7 = obj11._0024EUsahb;
										bool flag35 = obj11._0024EUsahb == null;
										num = unchecked((nint)null);
										gorillaBodyRig = (GorillaBodyRig)(object)array6[0];
										if (flag35)
										{
											goto IL_163d;
										}
										object obj29 = array7.Length & 0xFFFFFFFEL;
										bool flag36 = obj29 == null;
										num = unchecked((nint)null);
										gorillaBodyRig = (GorillaBodyRig)(object)array6[0];
										if (flag36)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
										bool flag37 = (UnityEngine.Object)0 == array7[1];
										bool flag38 = !flag37;
										object obj30 = !flag38;
										num = unchecked((nint)null);
										gorillaBodyRig4 = (GorillaBodyRig)(object)array7[1];
										if (obj30 == null)
										{
											// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
											bool flag39 = _0024hDXxkG((SkinnedMeshRenderer)0, _1);
											bool flag40 = !flag39;
											num = unchecked((nint)null);
											gorillaBodyRig4 = _1;
											if (!flag40)
											{
												// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
												bool flag41 = (nint)0 == 0;
												num = unchecked((nint)null);
												gorillaBodyRig = _1;
												if (flag41)
												{
													goto IL_163d;
												}
												// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
												bool enabled = ((Renderer)0).enabled;
												bool flag42 = !enabled;
												num = unchecked((nint)null);
												gorillaBodyRig4 = null;
												if (!flag42)
												{
													// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
													((Renderer)0).enabled = false;
													bool flag43 = obj11._0024wbznoE == null;
													num = unchecked((nint)null);
													gorillaBodyRig = null;
													if (flag43)
													{
														goto IL_163d;
													}
													num = (nint)obj24;
													// not recovered: Method not found @15D4C9C
													// not recovered: Unmanaged memory load: [v404 @ X26_v12+v626 @ X21_v16*8]
													gorillaBodyRig4 = (GorillaBodyRig)0;
												}
											}
										}
									}
									// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
									obj23 = 0;
									obj26++;
									object obj31 = obj26;
									// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
									bool flag44 = (nint)obj31 < 0;
									num7 = num;
									gorillaBodyRig = gorillaBodyRig4;
									if (flag44)
									{
										continue;
									}
									goto IL_116e;
								}
								goto IL_163d;
							}
							goto IL_164b;
						}
					}
				}
			}
		}
		goto IL_163d;
		IL_0709:
		if (obj11 != null)
		{
			SkinnedMeshRenderer[] array8 = obj11._0024EUsahb;
			if (obj11._0024EUsahb != null)
			{
				if (array8.Length == 0)
				{
					goto IL_164b;
				}
				if (!array8[0])
				{
					return;
				}
				SkinnedMeshRenderer[] array9 = obj11._0024EUsahb;
				bool flag45 = obj11._0024EUsahb == null;
				gorillaBodyRig = null;
				if (!flag45)
				{
					bool flag46 = array9.Length == 0;
					gorillaBodyRig = null;
					if (flag46)
					{
						goto IL_164b;
					}
					bool flag47 = (object)array9[0] == null;
					gorillaBodyRig = null;
					if (!flag47)
					{
						Transform[] bones2 = array9[0].bones;
						bool flag48 = bones2 == null;
						gorillaBodyRig = null;
						if (!flag48)
						{
							bool flag49 = (object)mesh == null;
							gorillaBodyRig = null;
							if (!flag49)
							{
								int bindposeCount2 = mesh.bindposeCount;
								if (bindposeCount2 != bones2.Length)
								{
									return;
								}
								// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
								bool flag50 = (nint)0 < (nint)1;
								gorillaBodyRig = null;
								if (flag50)
								{
									goto IL_0c22;
								}
								// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
								object obj32 = 0 & 0xFFFFFFFFL;
								object obj33 = obj13 + 32;
								string text4 = (string)num2;
								object obj34 = 0;
								nint num8 = num;
								GorillaBodyRig gorillaBodyRig5 = null;
								while (true)
								{
									bool flag51 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj34) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj32);
									object obj35 = !flag51;
									num = num8;
									gorillaBodyRig = gorillaBodyRig5;
									if (obj35 != null)
									{
										break;
									}
									// not recovered: Unmanaged memory load: [v625 @ X21_v18+v398 @ X29_v11*8]
									bool flag52 = _0024hDXxkG((SkinnedMeshRenderer)0, _1);
									bool flag53 = !flag52;
									gorillaBodyRig = _1;
									if (flag53)
									{
										goto IL_0bd0;
									}
									// not recovered: Unmanaged memory load: [v625 @ X21_v18+v398 @ X29_v11*8]
									bool flag54 = (nint)0 == 0;
									num = num8;
									gorillaBodyRig = _1;
									if (!flag54)
									{
										// not recovered: Unmanaged memory load: [v625 @ X21_v18+v398 @ X29_v11*8]
										string name = ((UnityEngine.Object)0).name;
										SkinnedMeshRenderer[] array10 = obj11._0024EUsahb;
										bool flag55 = obj11._0024EUsahb == null;
										num = num8;
										gorillaBodyRig = null;
										if (!flag55)
										{
											bool flag56 = array10.Length == 0;
											num = num8;
											gorillaBodyRig = null;
											if (flag56)
											{
												break;
											}
											bool flag57 = (object)array10[0] == null;
											num = num8;
											gorillaBodyRig = null;
											if (!flag57)
											{
												string name2 = array10[0].name;
												bool flag58 = obj4 == null;
												object obj36 = !flag58;
												if (obj36 == null)
												{
													obj4 = 1;
												}
												string text5 = _0024heeIMv._0024GSIWlx(346);
												string text6 = name2 + text5;
												bool flag59 = name == text6;
												bool flag60 = !flag59;
												text4 = name;
												num8 = unchecked((nint)null);
												gorillaBodyRig = (GorillaBodyRig)(object)text6;
												if (!flag60)
												{
													SkinnedMeshRenderer[] array11 = obj11._0024EUsahb;
													bool flag61 = obj11._0024EUsahb == null;
													num = unchecked((nint)null);
													gorillaBodyRig = (GorillaBodyRig)(object)text6;
													if (flag61)
													{
														goto IL_163d;
													}
													nint num9 = (nint)array11;
													// not recovered: Unmanaged memory load: [v723 @ X8_v57 (Il2CppClass<UnityEngine.SkinnedMeshRenderer[]>)+40]
													gorillaBodyRig = (GorillaBodyRig)0;
													// not recovered: Method not found @1833984
													bool flag62 = ex == null;
													num = unchecked((nint)null);
													if (flag62)
													{
														goto IL_1659;
													}
													object obj37 = array11.Length & 0xFFFFFFFEL;
													bool flag63 = obj37 == null;
													num = unchecked((nint)null);
													if (flag63)
													{
														break;
													}
													text4 = (string)(obj11._0024EUsahb + 40);
													// not recovered: Unmanaged memory load: [v625 @ X21_v18+v398 @ X29_v11*8]
													text4 = (string)0;
													// not recovered: Method not found @1833880
													num8 = unchecked((nint)null);
													// not recovered: Unmanaged memory load: [v625 @ X21_v18+v398 @ X29_v11*8]
													gorillaBodyRig = (GorillaBodyRig)0;
												}
												goto IL_0bd0;
											}
										}
									}
									goto IL_163d;
									IL_0bd0:
									// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
									obj32 = 0;
									obj34++;
									object obj38 = obj34;
									// not recovered: Unmanaged memory load: [v374 @ X0_v30+18]
									bool flag64 = (nint)obj38 < 0;
									num = num8;
									gorillaBodyRig5 = gorillaBodyRig;
									if (flag64)
									{
										continue;
									}
									goto IL_0c22;
								}
								goto IL_164b;
							}
						}
					}
				}
			}
		}
		goto IL_163d;
		IL_1659:
		// not recovered: Method not found @1833D8C
		throw new ArgumentNullException();
		IL_116e:
		// not recovered: Unmanaged memory load: [3CD68A8]
		object obj39 = 0;
		object obj40 = 0;
		object obj41 = 1;
		Material[] array15 = default;
		while (true)
		{
			SkinnedMeshRenderer[] array12 = obj11._0024EUsahb;
			bool flag65 = obj11._0024EUsahb == null;
			gorillaBodyRig = gorillaBodyRig4;
			if (flag65)
			{
				break;
			}
			bool flag66 = (nint)obj40 < array12.Length;
			object obj42 = !flag66;
			gorillaBodyRig = gorillaBodyRig4;
			if (obj42 == null)
			{
				object obj43 = (object)obj11._0024EUsahb + obj40;
				// not recovered: Unmanaged memory load: [v620 @ X8_v28+20]
				bool flag67 = (nint)0 == 0;
				gorillaBodyRig = gorillaBodyRig4;
				if (flag67)
				{
					break;
				}
				Mesh[] array13 = obj11._0024fUtJRu;
				// not recovered: Unmanaged memory load: [v620 @ X8_v28+20]
				Mesh sharedMesh3 = ((SkinnedMeshRenderer)0).sharedMesh;
				bool flag68 = obj11._0024fUtJRu == null;
				gorillaBodyRig = null;
				if (flag68)
				{
					break;
				}
				bool flag69 = (nint)obj40 < array13.Length;
				object obj44 = !flag69;
				gorillaBodyRig = null;
				if (obj44 == null)
				{
					object obj45 = (object)obj11._0024fUtJRu + obj40;
					object obj46 = obj45 + 32;
					obj46 = sharedMesh3;
					// not recovered: Method not found @1833880
					Material[][] array14 = obj11._0024RcWYHz;
					// not recovered: Unmanaged memory load: [v620 @ X8_v28+20]
					Material[] sharedMaterials = ((Renderer)0).sharedMaterials;
					bool flag70 = obj11._0024RcWYHz == null;
					gorillaBodyRig = null;
					if (flag70)
					{
						break;
					}
					bool flag71 = sharedMaterials == null;
					GorillaBodyRig gorillaBodyRig6 = null;
					if (!flag71)
					{
						nint num10 = (nint)array14;
						// not recovered: Unmanaged memory load: [v724 @ X8_v44 (Il2CppClass<UnityEngine.Material[][]>)+40]
						gorillaBodyRig6 = (GorillaBodyRig)0;
						// not recovered: Method not found @1833984
						bool flag72 = ex == null;
						// not recovered: Unmanaged memory load: [v724 @ X8_v44 (Il2CppClass<UnityEngine.Material[][]>)+40]
						gorillaBodyRig = (GorillaBodyRig)0;
						if (flag72)
						{
							goto IL_1659;
						}
					}
					bool flag73 = (nint)obj40 < array14.Length;
					object obj47 = !flag73;
					gorillaBodyRig = gorillaBodyRig6;
					if (obj47 == null)
					{
						object obj48 = (object)obj11._0024RcWYHz + obj40;
						object obj49 = obj48 + 32;
						obj49 = sharedMaterials;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v620 @ X8_v28+20]
						_0024qUKRrN((Renderer)0);
						object obj50 = obj41 & 1;
						bool flag74 = obj50 == null;
						object obj51 = !flag74;
						object obj52 = ~obj51;
						Mesh sharedMesh4 = ((obj52 != null) ? mesh2 : mesh);
						// not recovered: Unmanaged memory load: [v620 @ X8_v28+20]
						((SkinnedMeshRenderer)0).sharedMesh = sharedMesh4;
						// not recovered: Unknown call target operand: "SzArrayNew"
						bool flag75 = array15 == null;
						num = unchecked((nint)null);
						gorillaBodyRig = (GorillaBodyRig)1;
						if (flag75)
						{
							break;
						}
						object obj53 = obj;
						// not recovered: Unmanaged memory load: [v1010 @ X8_v32+98]
						object obj54 = 0;
						// not recovered: Unmanaged memory load: [v1011 @ X8_v33+28]
						bool flag76 = (nint)0 == 0;
						GorillaBodyRig gorillaBodyRig7 = (GorillaBodyRig)1;
						if (!flag76)
						{
							nint num11 = (nint)array15;
							// not recovered: Unmanaged memory load: [v725 @ X8_v43 (Il2CppClass<UnityEngine.Material[]>)+40]
							gorillaBodyRig7 = (GorillaBodyRig)0;
							// not recovered: Method not found @1833984
							bool flag77 = ex == null;
							num = unchecked((nint)null);
							// not recovered: Unmanaged memory load: [v725 @ X8_v43 (Il2CppClass<UnityEngine.Material[]>)+40]
							gorillaBodyRig = (GorillaBodyRig)0;
							if (flag77)
							{
								goto IL_1659;
							}
						}
						bool flag78 = array15.Length == 0;
						num = unchecked((nint)null);
						gorillaBodyRig = gorillaBodyRig7;
						if (!flag78)
						{
							object obj55 = array15 + 32;
							// not recovered: Unmanaged memory load: [v1011 @ X8_v33+28]
							obj55 = 0;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v620 @ X8_v28+20]
							((Renderer)0).sharedMaterials = array15;
							object obj56 = obj41 & 1;
							bool flag79 = obj56 == null;
							object obj57 = !flag79;
							obj40 = 1;
							num = unchecked((nint)null);
							obj41 = 0;
							gorillaBodyRig4 = (GorillaBodyRig)(object)array15;
							if (obj57 == null)
							{
								object obj58 = obj;
								// not recovered: Unmanaged memory load: [v1022 @ X8_v36+98]
								object obj59 = 0;
								// not recovered: Unmanaged memory load: [v623 @ X8_v37+8]
								bool flag80 = (nint)0 == 0;
								num = unchecked((nint)null);
								gorillaBodyRig = (GorillaBodyRig)(object)array15;
								if (flag80)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v623 @ X8_v37+8]
								((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1] = (System.__Canon)(object)obj11;
								GameObject gameObject = _1.gameObject;
								WarCorpse._0024ybOVDY(gameObject);
								GameObject gameObject2 = _1.gameObject;
								Wounds._0024Zejkzw(gameObject2);
								return;
							}
							continue;
						}
					}
				}
			}
			goto IL_164b;
		}
		goto IL_163d;
		IL_163d:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_164b;
	}

	[Token(Token = "0x60006D7")]
	[Address(RVA = "0x1AE46B4", Offset = "0x1AE06B4", Length = "0x320")]
	private unsafe static void _0024qMnYTI(GorillaBodyRig _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4+8]
		bool flag = (nint)0 == 0;
		int num = _2;
		UnityEngine.Object obj4 = (UnityEngine.Object)66646016;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CDA768]
			object obj5 = 0;
			nint num2 = (nint)obj5;
			// not recovered: Unmanaged memory load: [v60 @ X8_v4+8]
			System.__Canon _Canon = ((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)_1];
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v219 @ X8_v20+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v220 @ X8_v21+8]
			bool flag2 = (nint)0 == 0;
			num = (int)_1;
			obj4 = (UnityEngine.Object)66646016;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CDA438]
				object obj8 = 0;
				num2 = (nint)obj8;
				// not recovered: Unmanaged memory load: [v220 @ X8_v21+8]
				bool flag3 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)_1);
				bool flag4 = _Canon == null;
				num = (int)_1;
				obj4 = (UnityEngine.Object)66646016;
				if (!flag4)
				{
					object obj9 = 4;
					object obj10 = 0;
					num = (int)_1;
					obj4 = (UnityEngine.Object)66646016;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+10]
						object obj11 = 0;
						// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+10]
						if ((nint)0 == 0)
						{
							break;
						}
						object obj12 = obj9 - 4;
						// not recovered: Unmanaged memory load: [v203 @ X8_v24+18]
						bool flag5 = (nint)obj12 < 0;
						object obj13 = !flag5;
						if (obj13 == null)
						{
							// not recovered: Unmanaged memory load: [v203 @ X8_v24+v156 @ X24_v1*8]
							obj4 = (UnityEngine.Object)0;
							bool flag6 = obj10 == null;
							object obj14 = !flag6;
							if (obj14 == null)
							{
								obj10 = 1;
							}
							bool flag7 = obj4;
							bool flag8 = !flag7;
							num = 0;
							if (flag8)
							{
								goto IL_031b;
							}
							_0024qUKRrN((Renderer)obj4);
							// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+18]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+18]
							bool flag9 = (nint)0 == 0;
							num = 0;
							if (flag9)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v204 @ X8_v30+18]
							bool flag10 = (nint)obj12 < 0;
							object obj16 = !flag10;
							num = 0;
							if (obj16 == null)
							{
								bool flag11 = (object)obj4 == null;
								num = 0;
								if (flag11)
								{
									break;
								}
								UnityEngine.Object obj17 = obj4;
								// not recovered: Unmanaged memory load: [v204 @ X8_v30+v156 @ X24_v1*8]
								((SkinnedMeshRenderer)obj17).sharedMesh = (Mesh)0;
								// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+20]
								object obj18 = 0;
								// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+20]
								bool flag12 = (nint)0 == 0;
								num2 = unchecked((nint)null);
								// not recovered: Unmanaged memory load: [v204 @ X8_v30+v156 @ X24_v1*8]
								num = 0;
								if (flag12)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v205 @ X8_v31+18]
								bool flag13 = (nint)obj12 < 0;
								object obj19 = !flag13;
								num2 = unchecked((nint)null);
								// not recovered: Unmanaged memory load: [v204 @ X8_v30+v156 @ X24_v1*8]
								num = 0;
								if (obj19 == null)
								{
									UnityEngine.Object obj20 = obj4;
									// not recovered: Unmanaged memory load: [v205 @ X8_v31+v156 @ X24_v1*8]
									((Renderer)obj20).sharedMaterials = (Material[])0;
									num2 = unchecked((nint)null);
									// not recovered: Unmanaged memory load: [v205 @ X8_v31+v156 @ X24_v1*8]
									num = 0;
									goto IL_031b;
								}
							}
						}
						goto IL_0539;
						IL_031b:
						obj9++;
						if ((nint)obj9 != 6)
						{
							continue;
						}
						goto IL_0349;
					}
				}
			}
		}
		goto IL_052b;
		IL_055d:
		// not recovered: Method not found @186C100
		UnityEngine.Object obj21 = default;
		object obj22;
		object obj23 = default;
		OutOfMemoryException ex;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj21 = (UnityEngine.Object)1;
			obj22 = obj23;
		}
		else
		{
			bool flag14 = num != 1;
			OutOfMemoryException ex2 = default;
			ex = ex2;
			if (flag14)
			{
				goto IL_0721;
			}
			// not recovered: Method not found @3AE3D70
			object obj24 = default;
			obj22 = obj24;
			// not recovered: Method not found @3AE3D80
			obj23 = obj24;
		}
		// not recovered: Method not found @277284C
		bool flag15 = obj22 == null;
		object obj25 = !flag15;
		NullReferenceException ex4 = default;
		object obj26;
		NullReferenceException ex3;
		if (obj25 == null)
		{
			num = 0;
			ex3 = ex4;
			obj26 = 0;
			goto IL_0744;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = 0;
		ex = ex5;
		goto IL_0721;
		IL_0539:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		obj21 = obj21;
		goto IL_054f;
		IL_0744:
		bool flag16 = (object)obj21 == null;
		object obj27 = !flag16;
		if (obj27 == null)
		{
			if ((nint)obj26 != 7)
			{
				bool flag17 = obj26 == null;
				object obj28 = !flag17;
				if (obj28 != null)
				{
					return;
				}
			}
			int num3 = (int)(_2 & 0x80000000L);
			bool flag18 = num3 == 0;
			object obj29 = !flag18;
			if (obj29 == null)
			{
				if ((object)_1 != null)
				{
					GameObject gameObject = _1.gameObject;
					PlayerColor._0024mNhEMZ(gameObject, _2, 0);
					return;
				}
				goto IL_052b;
			}
			return;
		}
		goto IL_055d;
		IL_0349:
		// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+28]
		if ((nint)0 == 0)
		{
			goto IL_052b;
		}
		// not recovered: Unmanaged memory load: [v70 @ X0_v37 (System.__Canon)+28]
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)0).GetEnumerator();
		List<System.__Canon>.Enumerator enumerator2 = default;
		UnityEngine.Object obj30 = default;
		List<System.__Canon>.Enumerator enumerator3 = default;
		List<System.__Canon>.Enumerator enumerator4;
		while (enumerator2.MoveNext())
		{
			if (!obj30)
			{
				continue;
			}
			bool flag19 = (object)obj30 == null;
			obj21 = null;
			enumerator2 = enumerator3;
			obj23 = 0;
			enumerator4 = enumerator3;
			ex4 = (NullReferenceException)(&enumerator2);
			num = 0;
			if (!flag19)
			{
				((Renderer)obj30).enabled = true;
				nint num2 = unchecked((nint)null);
				continue;
			}
			goto IL_054f;
		}
		// not recovered: Method not found @277284C
		obj21 = null;
		enumerator2 = enumerator3;
		obj23 = 0;
		enumerator4 = enumerator3;
		ex4 = (NullReferenceException)(&enumerator2);
		num = 0;
		ex3 = (NullReferenceException)(&enumerator2);
		obj26 = 7;
		goto IL_0744;
		IL_052b:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_0539;
		IL_0721:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_054f:
		ex3 = new NullReferenceException();
		goto IL_055d;
	}

	[Token(Token = "0x60006D8")]
	[Address(RVA = "0x1AE4AF4", Offset = "0x1AE0AF4", Length = "0x144")]
	private static bool _0024hDXxkG(SkinnedMeshRenderer _1, GorillaBodyRig _2)
	{
		if ((object)_1 != null)
		{
			Mesh sharedMesh = _1.sharedMesh;
			if ((bool)sharedMesh)
			{
				string name = _1.name;
				string text = _0024heeIMv._0024GSIWlx(347);
				if (name != text)
				{
					// not recovered: Unmanaged memory load: [3CD5610]
					object obj = 0;
					// not recovered: Method not found @1E45870
					UnityEngine.Object obj2 = default;
					if (!obj2)
					{
						Transform[] bones = _1.bones;
						if ((object)_2 != null)
						{
							int num = Array.IndexOf((System.__Canon[])(object)bones, (System.__Canon)(object)_2.headBone);
							int num2 = ~num;
							return (byte)(num2 >> 31) != 0;
						}
						goto IL_0148;
					}
				}
			}
			return false;
		}
		goto IL_0148;
		IL_0148:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60006D9")]
	[Address(RVA = "0x1AE4C38", Offset = "0x1AE0C38", Length = "0x74")]
	private static void _0024qUKRrN(Renderer _1)
	{
		_1.SetPropertyBlock(null);
		Material[] array = _1.sharedMaterials;
		int num = 0;
		while (num < array.Length)
		{
			_1.SetPropertyBlock(null, num);
			num++;
			Material[] sharedMaterials = _1.sharedMaterials;
			bool flag = sharedMaterials == null;
			object obj = !flag;
			array = sharedMaterials;
			if (obj == null)
			{
				throw new NullReferenceException();
			}
		}
	}

	[Token(Token = "0x60006DA")]
	[Address(RVA = "0x1AE4CAC", Offset = "0x1AE0CAC", Length = "0x1D8")]
	static _0024lVcnGK()
	{
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7CC0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDA780]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDA790]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD61D8]
		object obj6 = 0;
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v78 @ X8_v3+98]
		object obj8 = 0;
		obj8 = dictionary;
		object obj9 = obj2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj10 = obj2;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v6+98]
		object obj12 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj13 = obj2;
		// not recovered: Unmanaged memory load: [v115 @ X8_v8+98]
		object obj14 = 0;
		// not recovered: Unmanaged memory load: [v115 @ X8_v8+98]
		object obj15 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj16 = obj2;
		// not recovered: Unmanaged memory load: [v124 @ X8_v10+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v124 @ X8_v10+98]
		object obj18 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj19 = obj2;
		// not recovered: Unmanaged memory load: [v133 @ X8_v12+98]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v133 @ X8_v12+98]
		object obj21 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
	}
}
