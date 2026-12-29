using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x200007F")]
public static class _0024wpUROy
{
	[Serializable]
	[Token(Token = "0x2000080")]
	public class Kill
	{
		[Token(Token = "0x40004F9")]
		[FieldOffset(Offset = "0x10")]
		public string n;

		[Token(Token = "0x40004FA")]
		[FieldOffset(Offset = "0x18")]
		public string killer;

		[Token(Token = "0x40004FB")]
		[FieldOffset(Offset = "0x20")]
		public string victim;

		[Token(Token = "0x40004FC")]
		[FieldOffset(Offset = "0x28")]
		public string gun;

		[Token(Token = "0x40004FD")]
		[FieldOffset(Offset = "0x30")]
		public string mode;

		[Token(Token = "0x40004FE")]
		[FieldOffset(Offset = "0x38")]
		public int killer_team;

		[Token(Token = "0x40004FF")]
		[FieldOffset(Offset = "0x3C")]
		public int victim_team;

		[Token(Token = "0x4000500")]
		[FieldOffset(Offset = "0x40")]
		public int ago;

		[Token(Token = "0x6000395")]
		[Address(RVA = "0x1A9A758", Offset = "0x1A96758", Length = "0x74")]
		public Kill()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			object obj2 = this + 40;
			obj2 = obj;
			// not recovered: Method not found @1833880
			object obj3 = this + 48;
			obj3 = obj;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [A1D088]
			killer_team = 0;
			base._002Ector();
		}
	}

	[Serializable]
	[Token(Token = "0x2000081")]
	public class Sight
	{
		[Token(Token = "0x4000501")]
		[FieldOffset(Offset = "0x10")]
		public string id;

		[Token(Token = "0x4000502")]
		[FieldOffset(Offset = "0x18")]
		public string what;

		[Token(Token = "0x4000503")]
		[FieldOffset(Offset = "0x20")]
		public int times;

		[Token(Token = "0x6000396")]
		[Address(RVA = "0x1A9AED0", Offset = "0x1A96ED0", Length = "0x8")]
		public Sight()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000082")]
	private class Page
	{
		[Token(Token = "0x4000504")]
		[FieldOffset(Offset = "0x10")]
		public string room;

		[Token(Token = "0x4000505")]
		[FieldOffset(Offset = "0x18")]
		public long listed;

		[Token(Token = "0x4000506")]
		[FieldOffset(Offset = "0x20")]
		public int cut;

		[Token(Token = "0x4000507")]
		[FieldOffset(Offset = "0x24")]
		public int tries;

		[Token(Token = "0x4000508")]
		[FieldOffset(Offset = "0x28")]
		public int nat;

		[Token(Token = "0x4000509")]
		[FieldOffset(Offset = "0x2C")]
		public bool back;

		[Token(Token = "0x400050A")]
		[FieldOffset(Offset = "0x30")]
		public List<Kill> list;

		[Token(Token = "0x400050B")]
		[FieldOffset(Offset = "0x38")]
		public List<Kill> saw;

		[Token(Token = "0x400050C")]
		[FieldOffset(Offset = "0x40")]
		public List<string> here;

		[Token(Token = "0x400050D")]
		[FieldOffset(Offset = "0x48")]
		public List<string> none;

		[Token(Token = "0x400050E")]
		[FieldOffset(Offset = "0x50")]
		public List<Sight> seen;

		[Token(Token = "0x6000397")]
		[Address(RVA = "0x1A9B0E8", Offset = "0x1A970E8", Length = "0x178")]
		public Page()
		{
			// not recovered: Unmanaged memory load: [3CD96D0]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4DC0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD96E0]
			object obj3 = 0;
			List<System.__Canon> list = new List<System.__Canon>();
			object obj4 = this + 48;
			obj4 = list;
			// not recovered: Method not found @1833880
			List<System.__Canon> list2 = new List<System.__Canon>();
			object obj5 = this + 56;
			obj5 = list2;
			// not recovered: Method not found @1833880
			List<System.__Canon> list3 = new List<System.__Canon>();
			object obj6 = this + 64;
			obj6 = list3;
			// not recovered: Method not found @1833880
			List<System.__Canon> list4 = new List<System.__Canon>();
			object obj7 = this + 72;
			obj7 = list4;
			// not recovered: Method not found @1833880
			List<System.__Canon> list5 = new List<System.__Canon>();
			object obj8 = this + 80;
			obj8 = list5;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x2000083")]
	private class _0024JoBSwh
	{
		[Token(Token = "0x400050F")]
		[FieldOffset(Offset = "0x10")]
		public Kill _0024sSclBt;

		[Token(Token = "0x4000510")]
		[FieldOffset(Offset = "0x18")]
		public string _0024AynqvE;

		[Token(Token = "0x4000511")]
		[FieldOffset(Offset = "0x20")]
		public float _0024QVlDOa;

		[Token(Token = "0x6000398")]
		[Address(RVA = "0x1A9A544", Offset = "0x1A96544", Length = "0x8")]
		public _0024JoBSwh()
		{
		}
	}

	[Token(Token = "0x2000084")]
	private class _0024oMigOg
	{
		[Token(Token = "0x4000512")]
		[FieldOffset(Offset = "0x10")]
		public Sight _0024RHjpdD;

		[Token(Token = "0x4000513")]
		[FieldOffset(Offset = "0x18")]
		public string _0024JyIUcS;

		[Token(Token = "0x4000514")]
		[FieldOffset(Offset = "0x20")]
		public float _0024lwBgJM;

		[Token(Token = "0x6000399")]
		[Address(RVA = "0x1A9AEC8", Offset = "0x1A96EC8", Length = "0x8")]
		public _0024oMigOg()
		{
		}
	}

	[Token(Token = "0x40004E7")]
	public const int _0024qMpZIU = 16;

	[Token(Token = "0x40004E8")]
	private const int _0024OlOFte = 30;

	[Token(Token = "0x40004E9")]
	private const int _0024nqJbxC = 120;

	[Token(Token = "0x40004EA")]
	private const float _0024qoUIpY = 590f;

	[Token(Token = "0x40004EB")]
	private const float _0024qIggyw = 60f;

	[Token(Token = "0x40004EC")]
	private static readonly List<_0024JoBSwh> _0024NTIZfM;

	[Token(Token = "0x40004ED")]
	private static readonly List<_0024JoBSwh> _0024wnDeBf;

	[Token(Token = "0x40004EE")]
	private static readonly List<_0024JoBSwh> _0024EcOQgA;

	[Token(Token = "0x40004EF")]
	private static readonly List<_0024oMigOg> _0024GnkWLT;

	[Token(Token = "0x40004F0")]
	private static readonly Dictionary<string, float> _0024mPcxzZ;

	[Token(Token = "0x40004F1")]
	private static readonly List<_0024JoBSwh> _0024gvTRqa;

	[Token(Token = "0x40004F2")]
	private static readonly List<_0024JoBSwh> _0024QPXlyn;

	[Token(Token = "0x40004F3")]
	private static readonly List<_0024oMigOg> _0024bqkAEZ;

	[Token(Token = "0x40004F4")]
	private static float _0024VvUjPW;

	[Token(Token = "0x40004F5")]
	private static float _0024OltaMN;

	[Token(Token = "0x40004F6")]
	private static float _0024YdZOal;

	[Token(Token = "0x40004F7")]
	private static int _0024ZsTCYE;

	[Token(Token = "0x40004F8")]
	private static int _0024lJxjfi;

	[Token(Token = "0x17000082")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x1A8AF44", Offset = "0x1A86F44", Length = "0x6C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6E50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			object obj4 = obj3;
			if (obj3 != null)
			{
				// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
				bool flag = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
				bool flag2 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
				object obj5 = num ^ 0;
				// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
				object obj6 = 0 & obj5;
				bool flag3 = (nint)obj6 < 0;
				bool flag4 = flag == flag3;
				object obj7 = !flag2;
				return (byte)((flag4 & obj7) ? 1 : 0) != 0;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x17000083")]
	private static float _0024TuhcKq
	{
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1A99D10", Offset = "0x1A95D10", Length = "0x8")]
		get
		{
			return Time.realtimeSinceStartup;
		}
	}

	[Token(Token = "0x17000084")]
	private static string _0024RNniif
	{
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x1A99D18", Offset = "0x1A95D18", Length = "0xBC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v48 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			string result = null;
			if (!flag2)
			{
				if (obj3 == null)
				{
					return (string)(object)new NullReferenceException();
				}
				bool flag3 = ((RoomManager)obj3)._0024WGppCI;
				bool flag4 = !flag3;
				result = null;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v51 @ X19_v4 (UnityEngine.Object)+A0]
					result = (string)0;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x17000085")]
	private static string _0024rBVOZE
	{
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x1A99DD4", Offset = "0x1A95DD4", Length = "0x154")]
		get
		{
			int _;
			if (Traitors._0024RNniif)
			{
				_ = 262;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4C08]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v123 @ X8_v9+98]
				object obj3 = 0;
				UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
				if ((bool)(UnityEngine.Object)obj3)
				{
					if (obj3 == null)
					{
						goto IL_010a;
					}
					// not recovered: Unmanaged memory load: [v125 @ X19_v6 (UnityEngine.Object)+69]
					if ((nint)0 != 0)
					{
						_ = 263;
						goto IL_00f8;
					}
				}
				// not recovered: Unmanaged memory load: [3CD6200]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v185 @ X8_v17+98]
				object obj7 = 0;
				UnityEngine.Object obj8 = (UnityEngine.Object)obj7;
				if ((bool)(UnityEngine.Object)obj7)
				{
					if (obj7 == null)
					{
						goto IL_010a;
					}
					// not recovered: Unmanaged memory load: [v176 @ X19_v9 (UnityEngine.Object)+84]
					if ((nint)0 == 1)
					{
						_ = 265;
						goto IL_00f8;
					}
				}
				_ = 264;
			}
			goto IL_00f8;
			IL_00f8:
			return _0024heeIMv._0024GSIWlx(_);
			IL_010a:
			return (string)(object)new NullReferenceException();
		}
	}

	[Token(Token = "0x17000086")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x1A9AED8", Offset = "0x1A96ED8", Length = "0x178")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v67 @ X0_v6+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			bool result;
			if ((bool)(UnityEngine.Object)obj3)
			{
				string text = _0024RNniif;
				bool flag = text == null;
				result = (byte)(int)text != 0;
				if (!flag)
				{
					if (obj3 != null)
					{
						// not recovered: Unmanaged memory load: [v72 @ X19_v3 (UnityEngine.Object)+50]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v72 @ X19_v3 (UnityEngine.Object)+50]
						if ((nint)0 != 0)
						{
							object obj6 = obj5;
							// not recovered: Unmanaged memory load: [3CD4E90]
							object obj7 = 0;
							// not recovered: Unmanaged memory load: [v173 @ X8_v12+126]
							object obj8 = 0;
							// not recovered: Unmanaged memory load: [v173 @ X8_v12+126]
							if ((nint)0 == 0)
							{
								goto IL_016e;
							}
							// not recovered: Unmanaged memory load: [v173 @ X8_v12+90]
							object obj9 = (nint)0 + (nint)8;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v217 @ X10_v9-8]
								if (0 == (nint)obj7)
								{
									break;
								}
								obj8--;
								obj9 += 16;
								if ((nint)obj8 != 1)
								{
									continue;
								}
								goto IL_016e;
							}
							object obj10 = obj6 + obj9;
							object obj11 = obj10 + 304;
							goto IL_01f4;
						}
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
			}
			else
			{
				result = false;
			}
			goto IL_01cb;
			IL_01cb:
			return result;
			IL_016e:
			// not recovered: Method not found @186D9C8
			goto IL_01f4;
			IL_01f4:
			// not recovered: Indirect call: [v240 @ X0_v16] (should have been resolved before IL gen)
			object obj12 = default;
			bool flag2 = (nint)obj12 < 0;
			bool flag3 = obj12 == null;
			object obj13 = obj12 ^ obj12;
			object obj14 = obj12 & obj13;
			bool flag4 = (nint)obj14 < 0;
			bool flag5 = flag2 == flag4;
			object obj15 = !flag3;
			bool flag6 = (byte)((flag5 & obj15) ? 1 : 0) != 0;
			result = flag6;
			goto IL_01cb;
		}
	}

	[Token(Token = "0x17000087")]
	public static bool _0024yOjqiO
	{
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x1A8AAC4", Offset = "0x1A86AC4", Length = "0x1D8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD6E50]
			object obj = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v53 @ X8_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v5+48]
			if (realtimeSinceStartup < 0f)
			{
				goto IL_005d;
			}
			bool flag = _0024oMNVzF._0024OrCBuW;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 == null)
			{
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v230 @ X9_v12+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v232 @ X8_v22+40]
				if (!_0024vTxfQv._0024jdxzXv(realtimeSinceStartup, 0f))
				{
					goto IL_0179;
				}
			}
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v248 @ X8_v18+98]
			object obj8 = 0;
			float num = realtimeSinceStartup;
			// not recovered: Unmanaged memory load: [v250 @ X8_v19+44]
			float num2 = num - 0f;
			if ((double)num2 > 10.0)
			{
				string text = _0024RNniif;
				bool flag3 = text == null;
				object obj9 = !flag3;
				if (obj9 != null)
				{
					goto IL_02f8;
				}
			}
			goto IL_0179;
			IL_0179:
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v285 @ X8_v12+98]
			object obj11 = 0;
			List<System.__Canon> list = (List<System.__Canon>)obj11;
			if (obj11 != null)
			{
				bool flag4 = list._size < 1;
				bool flag5 = (byte)(int)obj11 != 0;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [v111 @ X8_v14+40]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [A1DF3C]
					object obj12 = num3 * 0;
					bool flag6 = (nint)obj12 < 1114636288;
					object obj13 = 1114636288;
					if (!flag6)
					{
						bool flag7 = (nint)obj12 <= 1133903872;
						obj13 = obj12;
						if (!flag7)
						{
							obj13 = 1133903872;
						}
					}
					float num4 = realtimeSinceStartup;
					// not recovered: Unmanaged memory load: [v111 @ X8_v14+44]
					float num5 = num4 - 0f;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num5) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13))
					{
						goto IL_02f8;
					}
					bool flag8 = !((double)num5 > 10.0);
					flag5 = (byte)(int)obj11 != 0;
					if (!flag8)
					{
						System.__Canon _Canon = ((List<System.__Canon>)obj11)[0];
						if (_Canon == null)
						{
							goto IL_0331;
						}
						string text2 = _0024RNniif;
						// not recovered: Unmanaged memory load: [v320 @ X0_v17 (System.__Canon)+18]
						if ((string)0 != text2)
						{
							goto IL_02f8;
						}
						object obj14 = obj;
						// not recovered: Unmanaged memory load: [v401 @ X8_v15+98]
						obj11 = 0;
					}
				}
				float num6 = realtimeSinceStartup;
				// not recovered: Unmanaged memory load: [v111 @ X8_v14+44]
				float num7 = num6 - 0f;
				// not recovered: Unmanaged memory load: [v111 @ X8_v14+40]
				if (num7 > 0f)
				{
					return _0024RDPaOs;
				}
				goto IL_005d;
			}
			goto IL_0331;
			IL_02f8:
			return true;
			IL_005d:
			return false;
			IL_0331:
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x1A99AFC", Offset = "0x1A95AFC", Length = "0x214")]
	public static void _0024VwfQJM()
	{
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v249 @ X0_v9+98]
		object obj3 = 0;
		object obj4 = obj3;
		// not recovered: Unmanaged memory load: [v43 @ X8_v5+1C]
		object obj5 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v43 @ X8_v5+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v43 @ X8_v5+18]
			Array.Clear((Array)num, 0, 0);
			obj2 = obj;
		}
		// not recovered: Unmanaged memory load: [v249 @ X0_v9+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v183 @ X8_v7+8]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v172 @ X8_v8+1C]
		object obj8 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v172 @ X8_v8+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v172 @ X8_v8+10]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v172 @ X8_v8+18]
			Array.Clear((Array)num2, 0, 0);
			obj2 = obj;
		}
		// not recovered: Unmanaged memory load: [v249 @ X0_v9+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v234 @ X8_v9+10]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v173 @ X8_v10+1C]
		object obj11 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v173 @ X8_v10+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v173 @ X8_v10+10]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v173 @ X8_v10+18]
			Array.Clear((Array)num3, 0, 0);
			obj2 = obj;
		}
		// not recovered: Unmanaged memory load: [v249 @ X0_v9+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v242 @ X8_v11+18]
		object obj13 = 0;
		// not recovered: Unmanaged memory load: [v174 @ X8_v12+1C]
		object obj14 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v174 @ X8_v12+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v174 @ X8_v12+10]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v174 @ X8_v12+18]
			Array.Clear((Array)num4, 0, 0);
			obj2 = obj;
		}
		// not recovered: Unmanaged memory load: [v249 @ X0_v9+98]
		object obj15 = 0;
		// not recovered: Method not found @26BF84C
		object obj16 = obj;
		// not recovered: Unmanaged memory load: [v276 @ X8_v17+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v251 @ X9_v10+28]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v143 @ X9_v11+1C]
		object obj19 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v143 @ X9_v11+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v143 @ X9_v11+10]
			nint num5 = 0;
			// not recovered: Unmanaged memory load: [v143 @ X9_v11+18]
			Array.Clear((Array)num5, 0, 0);
			obj16 = obj;
		}
		// not recovered: Unmanaged memory load: [v276 @ X8_v17+98]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v259 @ X9_v12+30]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v147 @ X9_v13+1C]
		object obj22 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v147 @ X9_v13+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v147 @ X9_v13+10]
			nint num6 = 0;
			// not recovered: Unmanaged memory load: [v147 @ X9_v13+18]
			Array.Clear((Array)num6, 0, 0);
			obj16 = obj;
		}
		// not recovered: Unmanaged memory load: [v276 @ X8_v17+98]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v267 @ X9_v14+38]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v148 @ X9_v15+1C]
		object obj25 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v148 @ X9_v15+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v148 @ X9_v15+10]
			nint num7 = 0;
			// not recovered: Unmanaged memory load: [v148 @ X9_v15+18]
			Array.Clear((Array)num7, 0, 0);
			obj16 = obj;
		}
		// not recovered: Unmanaged memory load: [v276 @ X8_v17+98]
		object obj26 = 0;
		_ = 1133903872;
		// not recovered: Unmanaged memory load: [v276 @ X8_v17+98]
		object obj27 = 0;
		_ = 0;
		float num8 = UnityEngine.Random.Range(20f, 60f);
		object obj28 = obj;
		// not recovered: Unmanaged memory load: [v282 @ X8_v20+98]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [v282 @ X8_v20+98]
		object obj30 = 0;
		_ = 0;
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x1A99F28", Offset = "0x1A95F28", Length = "0x1C")]
	private static bool _0024YpFesa(char _1)
	{
		int num = _1 & 0xFFFF;
		object obj = num - 48;
		object obj2 = num - 97;
		bool flag = (nint)obj < 10;
		object obj3 = !flag;
		object obj4 = ~obj3;
		object obj5;
		if (obj4 == null)
		{
			bool flag2 = (nint)obj2 < 6;
			obj5 = !flag2;
		}
		else
		{
			obj5 = 0;
		}
		return (byte)(int)(~obj5) != 0;
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x1A99F44", Offset = "0x1A95F44", Length = "0xC8")]
	private static bool _0024xmGlge(string _1)
	{
		bool result;
		if (_1 != null && _1._stringLength == 32)
		{
			object obj = 0;
			int num = 0;
			while (true)
			{
				char c = _1[num];
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 == null)
				{
					obj = 1;
				}
				object obj3 = c - 48;
				object obj4 = c - 97;
				object obj5 = obj3 & 0xFFFF;
				bool flag2 = (nint)obj5 < 10;
				object obj6 = !flag2;
				object obj7 = obj4 & 0xFFFF;
				object obj8 = ~obj6;
				object obj9;
				if (obj8 == null)
				{
					bool flag3 = (nint)obj7 < 6;
					obj9 = !flag3;
				}
				else
				{
					obj9 = 0;
				}
				bool flag4 = (byte)(int)(~obj9) != 0;
				bool flag5 = !flag4;
				result = flag4;
				if (flag5)
				{
					break;
				}
				num++;
				if (num >= _1._stringLength)
				{
					result = flag4;
					break;
				}
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x1A9A00C", Offset = "0x1A9600C", Length = "0x188")]
	private static string _0024gUOXSi(byte[] _1, int _2)
	{
		// not recovered: Unmanaged memory load: [3CD5F70]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		if (_1 == null)
		{
			goto IL_026f;
		}
		int num = _2 << 32;
		char[] array = default;
		object obj2 = array + 34;
		object obj3 = 0;
		object obj4 = 0;
		int num2 = _2;
		object obj5 = 0;
		while (true)
		{
			bool flag = num2 < _1.Length;
			object obj6 = !flag;
			if (obj6 != null)
			{
				break;
			}
			object obj7 = _1 + num;
			// not recovered: Unmanaged memory load: [v224 @ X8_v7+20]
			bool flag2 = (nint)0 == 0;
			object obj8 = !flag2;
			bool flag3 = obj3 == null;
			object obj9 = !flag3;
			if (obj9 == null)
			{
				obj3 = 1;
			}
			string text = _0024heeIMv._0024GSIWlx(266);
			if (text != null)
			{
				// not recovered: Unmanaged memory load: [v224 @ X8_v7+20]
				int index = (int)((nint)0 >> 4);
				char c = text[index];
				if (array != null)
				{
					bool flag4 = (nint)obj4 < array.Length;
					object obj10 = !flag4;
					if (obj10 != null)
					{
						break;
					}
					string text2 = _0024heeIMv._0024GSIWlx(266);
					if (text2 != null)
					{
						// not recovered: Unmanaged memory load: [v224 @ X8_v7+20]
						int index2 = (int)((nint)0 & (nint)0xF);
						char c2 = text2[index2];
						object obj11 = obj4 + 1;
						bool flag5 = (nint)obj11 < array.Length;
						object obj12 = !flag5;
						if (obj12 != null)
						{
							break;
						}
						obj4 += 2;
						obj5 |= obj8;
						num = (int)(num + 4294967296L);
						num2++;
						obj2 = c2;
						obj2 += 4;
						if ((nint)obj4 != 32)
						{
							continue;
						}
						goto IL_022f;
					}
				}
			}
			goto IL_026f;
		}
		goto IL_027d;
		IL_027d:
		return (string)(object)new IndexOutOfRangeException();
		IL_022f:
		object obj13 = obj5 & 1;
		if (obj13 != null)
		{
			return ((string)null).CreateString(array);
		}
		return null;
		IL_026f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_027d;
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x1A9A194", Offset = "0x1A96194", Length = "0xF0")]
	private static void _0024rCQbQW(string _1, byte[] _2, ref int _3)
	{
		object obj = 0;
		int num = 0;
		while (true)
		{
			int value = _3.m_value + 1;
			_3.m_value = value;
			if (_1 != null)
			{
				string value2 = _1.Substring(num, 2);
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 == null)
				{
					obj = 1;
				}
				byte b = Convert.ToByte(value2, 16);
				bool flag2 = _2 == null;
				object obj3 = !flag2;
				if (obj3 != null)
				{
					goto IL_0081;
				}
			}
			else
			{
				bool flag3 = _2 == null;
				byte b = 0;
				if (!flag3)
				{
					goto IL_0081;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			break;
			IL_0081:
			bool flag4 = _3.m_value < _2.Length;
			object obj4 = !flag4;
			if (obj4 != null)
			{
				break;
			}
			num += 2;
			object obj5 = _2 + _3.m_value;
			if (num == 32)
			{
				return;
			}
		}
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x1A9A284", Offset = "0x1A96284", Length = "0x2B8")]
	private static void _0024rnFdOm(List<_0024JoBSwh> _1, Kill _2, string _3)
	{
		// not recovered: Unmanaged memory load: [3CD9680]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD96A0]
			object obj3 = 0;
			object obj4 = obj2 + 16;
			obj4 = _2;
			// not recovered: Method not found @1833880
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v192 @ X0_v11+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v194 @ X8_v6+8]
			Predicate<System.__Canon> match = (Predicate<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [3CD9488]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v194 @ X8_v6+8]
			bool flag = (nint)0 == 0;
			object obj8 = !flag;
			if (obj8 == null)
			{
				object obj9 = default;
				Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj6, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CD9698]
				obj9 = 0;
				object obj10 = obj3;
				// not recovered: Unmanaged memory load: [v295 @ X8_v18+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v295 @ X8_v18+98]
				object obj12 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				match = predicate;
			}
			if (_1 != null)
			{
				// not recovered: Unmanaged memory load: [3CD9690]
				object obj13 = 0;
				int num = ((List<System.__Canon>)(object)_1).RemoveAll(match);
				Predicate<System.__Canon> match2 = new Predicate<System.__Canon>(obj2, (IntPtr)obj13);
				if (((List<System.__Canon>)(object)_1).Exists(match2))
				{
					return;
				}
				bool flag2 = _1._size < 120;
				object obj14 = 0;
				if (!flag2)
				{
					((List<System.__Canon>)(object)_1).RemoveAt(0);
					obj14 = 0;
				}
				// not recovered: Unmanaged memory load: [3CD9688]
				object obj15 = 0;
				object obj16 = new object();
				if (obj16 != null)
				{
					object obj17 = obj16 + 16;
					obj17 = obj4;
					// not recovered: Method not found @1833880
					object obj18 = obj16 + 24;
					obj18 = _3;
					// not recovered: Method not found @1833880
					float realtimeSinceStartup = Time.realtimeSinceStartup;
					_0024JoBSwh[] items = _1._items;
					int version = _1._version + 1;
					_1._version = version;
					if (_1._items != null)
					{
						bool flag3 = _1._size < items.Length;
						object obj19 = !flag3;
						if (obj19 == null)
						{
							int size = _1._size + 1;
							_1._size = size;
							bool flag4 = _1._size < items.Length;
							object obj20 = !flag4;
							if (obj20 == null)
							{
								object obj21 = _1._items + _1._size;
								object obj22 = obj21 + 32;
								obj22 = obj16;
								// not recovered: Method not found @1833880
								return;
							}
							goto IL_0349;
						}
						((List<System.__Canon>)(object)_1).AddWithResize((System.__Canon)obj16);
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0349;
		IL_0349:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x1A9A54C", Offset = "0x1A9654C", Length = "0x20C")]
	public static string _0024wxHTdq(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		string text = _0024RNniif;
		bool flag = text == null;
		string result = text;
		if (!flag)
		{
			if (!_0024xmGlge(_1) || !_0024xmGlge(_2))
			{
				goto IL_0104;
			}
			bool flag2 = _1 == _2;
			bool flag3 = !flag2;
			object obj2 = !flag3;
			result = null;
			if (obj2 == null)
			{
				if (_0024RcjOSv._0024csWoWS(_1))
				{
					goto IL_0104;
				}
				// not recovered: Unmanaged memory load: [3CD96A8]
				object obj3 = 0;
				Kill kill = new Kill();
				Guid guid = Guid.NewGuid();
				string text2 = _0024heeIMv._0024GSIWlx(148);
				Guid guid2 = default;
				string text3 = guid2.ToString(text2);
				if (kill == null)
				{
					return (string)(object)new NullReferenceException();
				}
				object obj4 = kill + 16;
				obj4 = text3;
				// not recovered: Method not found @1833880
				object obj5 = kill + 24;
				obj5 = _1;
				// not recovered: Method not found @1833880
				object obj6 = kill + 32;
				obj6 = _2;
				// not recovered: Method not found @1833880
				string text4 = _0024rBVOZE;
				object obj7 = kill + 48;
				obj7 = text4;
				// not recovered: Method not found @1833880
				int num = Teams._0024ZLvRZY(_1);
				int num2 = (int)(num & 0x80000000L);
				bool flag4 = num2 == 0;
				object obj8 = !flag4;
				if (obj8 == null)
				{
					// not recovered: Method not found @19B713C
					object obj10 = default;
					object obj9 = obj10 & 0x80000000L;
					bool flag5 = obj9 == null;
					object obj11 = !flag5;
					if (obj11 == null)
					{
						kill.killer_team = num;
						// not recovered: Method not found @19B713C
						int victim_team = default;
						kill.victim_team = victim_team;
					}
				}
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v203 @ X8_v16+98]
				object _3 = 0;
				_0024rnFdOm((List<_0024JoBSwh>)_3, kill, text);
				result = kill.n;
			}
		}
		goto IL_02db;
		IL_0104:
		result = null;
		goto IL_02db;
		IL_02db:
		return result;
	}

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x1A9A7CC", Offset = "0x1A967CC", Length = "0xA0")]
	public static void _0024zZoWhm(string _1, string _2, byte[] _3, ref int _4)
	{
		if (_1 != null)
		{
			_0024rCQbQW(_1, _3, ref _4);
			bool flag = Traitors._0024RNniif;
			bool flag2 = !flag;
			object obj = !flag2;
			object obj2 = ~obj;
			string _5 = ((obj2 != null) ? _2 : null);
			_0024rCQbQW(_5, _3, ref _4);
		}
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x1A9A86C", Offset = "0x1A9686C", Length = "0x80")]
	public static void _0024rnXzel(string _1, byte[] _2, ref int _3)
	{
		if (_1 != null)
		{
			_0024rCQbQW(_1, _2, ref _3);
		}
	}

	[Token(Token = "0x600038B")]
	[Address(RVA = "0x1A9A8EC", Offset = "0x1A968EC", Length = "0x154")]
	public static void _0024zPwvMd(string _1, byte[] _2, int _3, int _4)
	{
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		string text = _0024RNniif;
		object obj2 = _3 + 32;
		if ((nint)obj2 <= _4 && text != null && _0024xmGlge(_1))
		{
			string text2 = _0024gUOXSi(_2, _3);
			int _5 = _3 + 16;
			string text3 = _0024gUOXSi(_2, _5);
			if (text2 != null && text3 != null && !(text3 == _1))
			{
				object obj3 = obj;
				// not recovered: Unmanaged memory load: [v136 @ X8_v5+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD96A8]
				object obj5 = 0;
				Kill kill = new Kill();
				object obj6 = kill + 16;
				obj6 = text2;
				// not recovered: Method not found @1833880
				object obj7 = kill + 24;
				obj7 = text3;
				// not recovered: Method not found @1833880
				object obj8 = kill + 32;
				obj8 = _1;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v121 @ X8_v6+8]
				_0024rnFdOm((List<_0024JoBSwh>)0, kill, text);
			}
		}
	}

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x1A9AA40", Offset = "0x1A96A40", Length = "0x1B0")]
	public static void _0024hWCTsa(string _1, string _2, byte[] _3, int _4, int _5)
	{
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		string text = _0024RNniif;
		object obj2 = _4 + 16;
		if ((nint)obj2 > _5 || text == null || !_0024xmGlge(_1) || !_0024xmGlge(_2))
		{
			return;
		}
		bool flag = _1 == _2;
		bool flag2 = !flag;
		object obj3 = !flag2;
		if (obj3 != null)
		{
			return;
		}
		string text2 = _0024gUOXSi(_3, _4);
		if (text2 == null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD96A8]
		object obj4 = 0;
		Kill kill = new Kill();
		object obj5 = kill + 16;
		obj5 = text2;
		// not recovered: Method not found @1833880
		object obj6 = kill + 24;
		obj6 = _2;
		// not recovered: Method not found @1833880
		object obj7 = kill + 32;
		obj7 = _1;
		// not recovered: Method not found @1833880
		string text3 = _0024rBVOZE;
		object obj8 = kill + 48;
		obj8 = text3;
		// not recovered: Method not found @1833880
		int num = Teams._0024ZLvRZY(_1);
		int num2 = (int)(num & 0x80000000L);
		bool flag3 = num2 == 0;
		object obj9 = !flag3;
		if (obj9 == null)
		{
			// not recovered: Method not found @19B713C
			object obj11 = default;
			object obj10 = obj11 & 0x80000000L;
			bool flag4 = obj10 == null;
			object obj12 = !flag4;
			if (obj12 == null)
			{
				// not recovered: Method not found @19B713C
				int killer_team = default;
				kill.killer_team = killer_team;
				kill.victim_team = num;
			}
		}
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v10+98]
		object _6 = 0;
		_0024rnFdOm((List<_0024JoBSwh>)_6, kill, text);
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x1A9ABF0", Offset = "0x1A96BF0", Length = "0x2D0")]
	public static void _0024NkypUc(string _1, string _2, int _3 = 1)
	{
		// not recovered: Unmanaged memory load: [3CD96B0]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD6E50]
			object obj3 = 0;
			object obj4 = obj2 + 16;
			obj4 = _1;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 24;
			obj5 = _2;
			// not recovered: Method not found @1833880
			string text = _0024RNniif;
			object obj6 = obj2 + 32;
			obj6 = text;
			// not recovered: Method not found @1833880
			if (obj6 == null || !_0024xmGlge((string)obj4))
			{
				return;
			}
			object obj7 = obj3;
			// not recovered: Unmanaged memory load: [v304 @ X8_v8+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD9490]
			object obj9 = 0;
			object obj10 = default;
			Predicate<System.__Canon> match = new Predicate<System.__Canon>(obj2, (IntPtr)obj10);
			// not recovered: Unmanaged memory load: [3CD96C0]
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v306 @ X8_v9+18]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v306 @ X8_v9+18]
				System.__Canon _Canon = ((List<System.__Canon>)0).Find(match);
				bool flag = _Canon == null;
				object obj11 = !flag;
				System.__Canon _Canon2 = _Canon;
				if (obj11 != null)
				{
					goto IL_047b;
				}
				object obj12 = obj3;
				// not recovered: Unmanaged memory load: [v312 @ X8_v14+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v167 @ X8_v15+18]
				List<System.__Canon> list = (List<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [v167 @ X8_v15+18]
				if ((nint)0 != 0)
				{
					bool flag2 = list._size < 120;
					object obj14 = 0;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [v167 @ X8_v15+18]
						((List<System.__Canon>)0).RemoveAt(0);
						object obj15 = obj3;
						// not recovered: Unmanaged memory load: [v346 @ X8_v24+98]
						object obj16 = 0;
						// not recovered: Unmanaged memory load: [v340 @ X8_v25+18]
						list = (List<System.__Canon>)0;
						obj14 = 0;
					}
					// not recovered: Unmanaged memory load: [3CD96C8]
					object obj17 = 0;
					object obj18 = new object();
					// not recovered: Unmanaged memory load: [3CD96B8]
					object obj19 = 0;
					object obj20 = new object();
					obj20._002Ector();
					if (obj20 != null)
					{
						object obj21 = obj20 + 16;
						obj21 = obj4;
						// not recovered: Method not found @1833880
						object obj22 = obj20 + 24;
						obj22 = obj5;
						// not recovered: Method not found @1833880
						if (obj18 != null)
						{
							object obj23 = obj18 + 16;
							obj23 = obj20;
							// not recovered: Method not found @1833880
							object obj24 = obj18 + 24;
							obj24 = obj6;
							// not recovered: Method not found @1833880
							if (list != null)
							{
								System.__Canon[] items = list._items;
								int version = list._version + 1;
								list._version = version;
								if (list._items != null)
								{
									bool flag3 = list._size < items.Length;
									object obj25 = !flag3;
									if (obj25 == null)
									{
										int size = list._size + 1;
										list._size = size;
										bool flag4 = list._size < items.Length;
										object obj26 = !flag4;
										if (obj26 != null)
										{
											goto IL_04eb;
										}
										object obj27 = list._items + list._size;
										object obj28 = obj27 + 32;
										obj28 = obj18;
										// not recovered: Method not found @1833880
										_Canon2 = (System.__Canon)obj18;
									}
									else
									{
										list.AddWithResize((System.__Canon)obj18);
										_Canon2 = (System.__Canon)obj18;
									}
									goto IL_047b;
								}
							}
						}
					}
				}
			}
		}
		goto IL_04dd;
		IL_047b:
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		// not recovered: Unmanaged memory load: [v174 @ X23_v9 (System.__Canon)+10]
		object obj29 = 0;
		// not recovered: Unmanaged memory load: [v174 @ X23_v9 (System.__Canon)+10]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v170 @ X8_v13+20]
			object obj30 = (nint)0 + (nint)_3;
			return;
		}
		goto IL_04dd;
		IL_04dd:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04eb;
		IL_04eb:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600038E")]
	[Address(RVA = "0x1A91FFC", Offset = "0x1A8DFFC", Length = "0x168")]
	public static void _0024VBvPCo(string _1)
	{
		if (_1 == null)
		{
			return;
		}
		Badge badge = _0024bBlagq._0024YSajSS(_1);
		bool flag = badge == Badge.None;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD6E50]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v153 @ X0_v8+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v155 @ X8_v8+20]
			bool flag2 = ((Dictionary<System.__Canon, float>)0).TryGetValue((System.__Canon)(object)_1, out var _);
			bool flag3 = !flag2;
			object obj5 = !flag3;
			float realtimeSinceStartup = default;
			if (obj5 == null)
			{
				object obj6 = obj2;
				// not recovered: Unmanaged memory load: [v174 @ X8_v17+98]
				object obj7 = 0;
				realtimeSinceStartup = Time.realtimeSinceStartup;
				// not recovered: Unmanaged memory load: [v169 @ X8_v18+20]
				((Dictionary<System.__Canon, float>)0)[(System.__Canon)(object)_1] = realtimeSinceStartup;
			}
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup2 - realtimeSinceStartup;
			if (num > 1.1146363E+09f)
			{
				string _2 = _0024heeIMv._0024GSIWlx(267);
				_0024NkypUc(_1, _2);
			}
		}
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x1A8F7C0", Offset = "0x1A8B7C0", Length = "0x1158")]
	public unsafe static string _0024mIMdbD()
	{
		// not recovered: Unmanaged memory load: [3CD9458]
		Page page = (Page)0;
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		object obj2 = new object();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		bool flag = obj2 == null;
		object obj3 = 0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		string text2 = default;
		string text = text2;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		object obj4 = null;
		object obj5 = obj2;
		string text3;
		Page page2;
		string result;
		string text5 = default;
		IndexOutOfRangeException ex3 = default;
		IndexOutOfRangeException ex4 = default;
		object obj48;
		IndexOutOfRangeException ex5;
		if (!flag)
		{
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [3CD9488]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v103 @ X8_v61+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CD9498]
			object obj9 = 0;
			Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj2, (IntPtr)obj9);
			nint num = (nint)obj9;
			bool flag2 = obj8 == null;
			obj3 = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			text = text2;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			object obj10 = 0;
			Predicate<System.__Canon> predicate2 = predicate;
			obj4 = obj2;
			page = (Page)obj8;
			obj5 = obj2;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD94B0]
				object obj11 = 0;
				int num2 = ((List<System.__Canon>)obj8).RemoveAll(predicate);
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v658 @ X8_v63+98]
				object obj13 = 0;
				Predicate<System.__Canon> predicate3 = new Predicate<System.__Canon>(obj2, (IntPtr)obj11);
				num = (nint)obj11;
				// not recovered: Unmanaged memory load: [v420 @ X8_v64+8]
				bool flag3 = (nint)0 == 0;
				obj3 = 0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				text = text2;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				obj10 = 0;
				predicate2 = predicate3;
				obj4 = obj2;
				// not recovered: Unmanaged memory load: [v420 @ X8_v64+8]
				page = (Page)0;
				obj5 = obj2;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD94A0]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v420 @ X8_v64+8]
					int num3 = ((List<System.__Canon>)0).RemoveAll(predicate3);
					object obj15 = obj;
					// not recovered: Unmanaged memory load: [v951 @ X8_v65+98]
					object obj16 = 0;
					Predicate<System.__Canon> predicate4 = new Predicate<System.__Canon>(obj2, (IntPtr)obj14);
					num = (nint)obj14;
					// not recovered: Unmanaged memory load: [v421 @ X8_v66+10]
					bool flag4 = (nint)0 == 0;
					obj3 = 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					text = text2;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					obj10 = 0;
					predicate2 = predicate4;
					obj4 = obj2;
					// not recovered: Unmanaged memory load: [v421 @ X8_v66+10]
					page = (Page)0;
					obj5 = obj2;
					if (!flag4)
					{
						// not recovered: Unmanaged memory load: [3CD9490]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [3CD94A8]
						object obj18 = 0;
						// not recovered: Unmanaged memory load: [v421 @ X8_v66+10]
						int num4 = ((List<System.__Canon>)0).RemoveAll(predicate4);
						object obj19 = obj;
						// not recovered: Unmanaged memory load: [v1251 @ X8_v67+98]
						object obj20 = 0;
						Predicate<System.__Canon> predicate5 = new Predicate<System.__Canon>(obj2, (IntPtr)obj18);
						num = (nint)obj18;
						// not recovered: Unmanaged memory load: [v422 @ X8_v68+18]
						bool flag5 = (nint)0 == 0;
						obj3 = 0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						text = text2;
						enumerator2 = (List<System.__Canon>.Enumerator)0;
						obj10 = 0;
						predicate2 = predicate5;
						obj4 = obj2;
						// not recovered: Unmanaged memory load: [v422 @ X8_v68+18]
						page = (Page)0;
						obj5 = obj2;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [v422 @ X8_v68+18]
							int num5 = ((List<System.__Canon>)0).RemoveAll(predicate5);
							object obj21 = obj;
							// not recovered: Unmanaged memory load: [v1810 @ X8_v71+98]
							object obj22 = 0;
							// not recovered: Unmanaged memory load: [v1496 @ X9_v49+28]
							IndexOutOfRangeException ex = (IndexOutOfRangeException)0;
							// not recovered: Unmanaged memory load: [v1496 @ X9_v49+28]
							bool flag6 = (nint)0 == 0;
							obj3 = 0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							text = text2;
							enumerator2 = (List<System.__Canon>.Enumerator)0;
							obj10 = 0;
							num = 0;
							predicate2 = predicate5;
							obj4 = predicate5;
							// not recovered: Unmanaged memory load: [v422 @ X8_v68+18]
							page = (Page)0;
							obj5 = obj2;
							if (!flag6)
							{
								// not recovered: Unmanaged memory load: [v1074 @ X9_v73 (System.IndexOutOfRangeException)+1C]
								int num6 = (int)((nint)0 + (nint)1);
								((Exception)ex)._message = null;
								bool flag7 = (nint)((Exception)ex)._message < 1;
								obj10 = 0;
								obj4 = predicate5;
								if (!flag7)
								{
									Array.Clear((Array)(object)((Exception)ex)._className, 0, (int)((Exception)ex)._message);
									obj21 = obj;
									obj10 = 0;
									obj4 = null;
								}
								// not recovered: Unmanaged memory load: [v1810 @ X8_v71+98]
								object obj23 = 0;
								// not recovered: Unmanaged memory load: [v1682 @ X9_v51+30]
								ex = (IndexOutOfRangeException)0;
								// not recovered: Unmanaged memory load: [v1682 @ X9_v51+30]
								bool flag8 = (nint)0 == 0;
								obj3 = 0;
								enumerator = (List<System.__Canon>.Enumerator)0;
								text = text2;
								enumerator2 = (List<System.__Canon>.Enumerator)0;
								num = (nint)((Exception)ex)._message;
								predicate2 = predicate5;
								// not recovered: Unmanaged memory load: [v422 @ X8_v68+18]
								page = (Page)0;
								obj5 = obj2;
								if (!flag8)
								{
									// not recovered: Unmanaged memory load: [v1074 @ X9_v73 (System.IndexOutOfRangeException)+1C]
									num6 = (int)((nint)0 + (nint)1);
									((Exception)ex)._message = null;
									if ((nint)((Exception)ex)._message >= 1)
									{
										Array.Clear((Array)(object)((Exception)ex)._className, 0, (int)((Exception)ex)._message);
										obj21 = obj;
										obj10 = 0;
										obj4 = null;
									}
									// not recovered: Unmanaged memory load: [v1810 @ X8_v71+98]
									object obj24 = 0;
									// not recovered: Unmanaged memory load: [v1812 @ X8_v72+38]
									object obj25 = 0;
									// not recovered: Unmanaged memory load: [v1812 @ X8_v72+38]
									bool flag9 = (nint)0 == 0;
									obj3 = 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									text = text2;
									enumerator2 = (List<System.__Canon>.Enumerator)0;
									num = (nint)((Exception)ex)._message;
									predicate2 = predicate5;
									// not recovered: Unmanaged memory load: [v422 @ X8_v68+18]
									page = (Page)0;
									obj5 = obj2;
									if (!flag9)
									{
										// not recovered: Unmanaged memory load: [3CD9480]
										object obj26 = 0;
										// not recovered: Unmanaged memory load: [v430 @ X8_v73+1C]
										ex = (IndexOutOfRangeException)((nint)0 + (nint)1);
										_ = 0;
										// not recovered: Unmanaged memory load: [v430 @ X8_v73+18]
										if ((nint)0 >= (nint)1)
										{
											// not recovered: Unmanaged memory load: [v430 @ X8_v73+10]
											nint num7 = 0;
											// not recovered: Unmanaged memory load: [v430 @ X8_v73+18]
											Array.Clear((Array)num7, 0, 0);
											obj10 = 0;
											obj4 = null;
										}
										text3 = _0024RNniif;
										page2 = new Page();
										object obj27 = obj;
										// not recovered: Unmanaged memory load: [v2129 @ X8_v75+98]
										object obj28 = 0;
										List<System.__Canon> list = (List<System.__Canon>)obj28;
										bool flag10 = obj28 == null;
										obj3 = 0;
										enumerator = (List<System.__Canon>.Enumerator)0;
										text = text2;
										enumerator2 = (List<System.__Canon>.Enumerator)0;
										string text4 = text3;
										// not recovered: Unmanaged memory load: [v430 @ X8_v73+18]
										num = 0;
										predicate2 = predicate5;
										page = page2;
										obj5 = obj2;
										if (!flag10)
										{
											bool flag11 = list._size < 1;
											// not recovered: Unmanaged memory load: [v430 @ X8_v73+18]
											num = 0;
											obj4 = text3;
											if (!flag11)
											{
												System.__Canon _Canon = ((List<System.__Canon>)obj28)[0];
												bool flag12 = _Canon == null;
												obj3 = 0;
												enumerator = (List<System.__Canon>.Enumerator)0;
												text = text2;
												enumerator2 = (List<System.__Canon>.Enumerator)0;
												text4 = text3;
												num = 0;
												predicate2 = predicate5;
												obj4 = null;
												page = page2;
												obj5 = obj2;
												if (flag12)
												{
													goto IL_2cba;
												}
												// not recovered: Unmanaged memory load: [v392 @ X0_v278 (System.__Canon)+18]
												obj4 = 0;
												num = 0;
											}
											bool flag13 = page2 == null;
											obj3 = 0;
											enumerator = (List<System.__Canon>.Enumerator)0;
											text = text2;
											enumerator2 = (List<System.__Canon>.Enumerator)0;
											text4 = text3;
											predicate2 = predicate5;
											page = page2;
											obj5 = obj2;
											if (!flag13)
											{
												object obj29 = page2 + 16;
												obj29 = obj4;
												// not recovered: Method not found @1833880
												uint num8 = _0024asCRaI._0024yOjqiO;
												page2.listed = (int)num8;
												if (page2.room == null)
												{
													result = null;
													goto IL_2c39;
												}
												// not recovered: Unmanaged memory load: [3CD92D8]
												object obj30 = 0;
												object obj31 = obj30;
												// not recovered: Unmanaged memory load: [v2546 @ X0_v143+98]
												object obj32 = 0;
												object obj33 = obj;
												// not recovered: Unmanaged memory load: [v2549 @ X9_v56+98]
												ex = (IndexOutOfRangeException)0;
												IndexOutOfRangeException ex2 = ex;
												// not recovered: Unmanaged memory load: [v2548 @ X8_v84+24]
												((Exception)ex2)._remoteStackIndex = 0;
												bool flag14 = _0024oMNVzF._0024OrCBuW;
												bool flag15 = !flag14;
												predicate2 = (Predicate<System.__Canon>)66646016;
												if (!flag15)
												{
													object obj34 = obj30;
													// not recovered: Unmanaged memory load: [v2606 @ X0_v250+98]
													object obj35 = 0;
													// not recovered: Unmanaged memory load: [v2635 @ X8_v161+18]
													page2.cut = 0;
													// not recovered: Unmanaged memory load: [v2606 @ X0_v250+98]
													object obj36 = 0;
													// not recovered: Unmanaged memory load: [v2697 @ X8_v165+1C]
													page2.tries = 0;
													// not recovered: Unmanaged memory load: [v2606 @ X0_v250+98]
													object obj37 = 0;
													// not recovered: Unmanaged memory load: [3F8FC52]
													ex = (IndexOutOfRangeException)0;
													// not recovered: Unmanaged memory load: [v2740 @ X8_v169+14]
													object obj38 = ~(nint)0;
													// not recovered: Unmanaged memory load: [v2740 @ X8_v169+14]
													int nat = 0 & obj38;
													page2.nat = nat;
													// not recovered: Unmanaged memory load: [v2606 @ X0_v250+98]
													object obj39 = 0;
													// not recovered: Unmanaged memory load: [v2767 @ X8_v174+20]
													page2.back = false;
													predicate2 = (Predicate<System.__Canon>)66646016;
												}
												object obj40 = obj;
												// not recovered: Unmanaged memory load: [v2611 @ X8_v87+98]
												object obj41 = 0;
												bool flag16 = obj41 == null;
												text5 = text3;
												obj3 = 0;
												enumerator = (List<System.__Canon>.Enumerator)0;
												text = text2;
												enumerator2 = (List<System.__Canon>.Enumerator)0;
												text4 = text3;
												page = page2;
												obj5 = obj2;
												if (!flag16)
												{
													// not recovered: Unmanaged memory load: [3CD9468]
													object obj42 = 0;
													// not recovered: Unmanaged memory load: [3CD9478]
													object obj43 = 0;
													List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)obj41).GetEnumerator();
													text4 = text3;
													ex = (IndexOutOfRangeException)(&enumerator2);
													List<System.__Canon>.Enumerator enumerator4 = default;
													realtimeSinceStartup = (float)enumerator4;
													float num12 = default;
													while (enumerator2.MoveNext())
													{
														bool flag17 = text2 == null;
														text = null;
														enumerator2 = enumerator4;
														ex3 = null;
														ex4 = (IndexOutOfRangeException)(&enumerator2);
														text4 = text2;
														obj4 = null;
														if (flag17)
														{
															goto IL_2c74;
														}
														// not recovered: Unmanaged memory load: [v157 @ stack_-D8 (System.String)+18]
														bool flag18 = (string)0 != (string)obj29;
														bool flag19 = !flag18;
														object obj44 = !flag19;
														text4 = text2;
														num = 0;
														if (obj44 != null)
														{
															continue;
														}
														object obj45 = obj;
														// not recovered: Unmanaged memory load: [v2768 @ X8_v140+98]
														object obj46 = 0;
														// not recovered: Unmanaged memory load: [v2769 @ X8_v141+28]
														object obj47 = 0;
														// not recovered: Unmanaged memory load: [v2769 @ X8_v141+28]
														bool flag20 = (nint)0 == 0;
														text5 = text3;
														obj3 = 0;
														enumerator = (List<System.__Canon>.Enumerator)0;
														text = null;
														obj48 = 66646016;
														enumerator2 = enumerator4;
														ex3 = null;
														ex4 = (IndexOutOfRangeException)(&enumerator2);
														text4 = text2;
														num = 0;
														obj4 = obj29;
														page = page2;
														obj5 = obj2;
														if (flag20)
														{
															goto IL_2cf2;
														}
														// not recovered: Unmanaged memory load: [v712 @ X8_v142+18]
														bool flag21 = (nint)0 > (nint)29;
														text4 = text2;
														num = 0;
														if (flag21)
														{
															continue;
														}
														predicate2 = (Predicate<System.__Canon>)text2._stringLength;
														// not recovered: Unmanaged memory load: [v76 @ X0_v3 (System.Object)+10]
														float num9 = 0f;
														// not recovered: Unmanaged memory load: [v157 @ stack_-D8 (System.String)+20]
														float num10 = num9 - 0f;
														// not recovered: Method not found @3AE3D50
														double num11;
														float num13;
														if (num10 < 0f)
														{
															if ((double)num10 == -0.5)
															{
																num11 = (double)num12 + -1.0;
																realtimeSinceStartup = num12;
																num13 = num12;
																goto IL_315c;
															}
															double num14 = (double)num10 + -0.5;
															// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
															realtimeSinceStartup = (float)num14;
														}
														else
														{
															if ((double)num10 == 0.5)
															{
																num11 = (double)num12 + 1.0;
																realtimeSinceStartup = num12;
																num13 = num12;
																goto IL_315c;
															}
															double num15 = (double)num10 + 0.5;
															// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
															realtimeSinceStartup = (float)num15;
														}
														goto IL_3197;
														IL_3197:
														bool flag22 = predicate2 == null;
														text5 = text3;
														obj3 = 0;
														enumerator = (List<System.__Canon>.Enumerator)0;
														text = null;
														obj48 = 66646016;
														enumerator2 = enumerator4;
														ex3 = null;
														ex4 = (IndexOutOfRangeException)(&enumerator2);
														text4 = text2;
														num = 0;
														obj4 = obj29;
														page = page2;
														obj5 = obj2;
														if (!flag22)
														{
															((Delegate)predicate2).method_code = (IntPtr)realtimeSinceStartup;
															List<System.__Canon> list2 = (List<System.__Canon>)(object)page2.list;
															bool flag23 = page2.list == null;
															text5 = text3;
															obj3 = 0;
															enumerator = (List<System.__Canon>.Enumerator)0;
															text = null;
															obj48 = 66646016;
															enumerator2 = enumerator4;
															ex3 = null;
															ex4 = (IndexOutOfRangeException)(&enumerator2);
															text4 = text2;
															num = 0;
															obj4 = obj29;
															page = page2;
															obj5 = obj2;
															if (!flag23)
															{
																System.__Canon[] items = list2._items;
																ex = (IndexOutOfRangeException)obj42;
																num6 = list2._version + 1;
																list2._version = num6;
																bool flag24 = list2._items == null;
																text5 = text3;
																obj3 = 0;
																enumerator = (List<System.__Canon>.Enumerator)0;
																text = null;
																obj48 = 66646016;
																enumerator2 = enumerator4;
																ex3 = null;
																ex4 = (IndexOutOfRangeException)(&enumerator2);
																text4 = text2;
																num = 0;
																obj4 = text2._stringLength;
																page = page2;
																obj5 = obj2;
																if (!flag24)
																{
																	num6 = list2._size;
																	bool flag25 = list2._size < items.Length;
																	object obj49 = !flag25;
																	if (obj49 == null)
																	{
																		int size = list2._size + 1;
																		list2._size = size;
																		ex = (IndexOutOfRangeException)items.Length;
																		bool flag26 = list2._size < items.Length;
																		object obj50 = !flag26;
																		text5 = text3;
																		obj3 = 0;
																		enumerator = (List<System.__Canon>.Enumerator)0;
																		text = null;
																		obj48 = 66646016;
																		enumerator2 = enumerator4;
																		ex3 = null;
																		ex4 = (IndexOutOfRangeException)(&enumerator2);
																		text4 = text2;
																		num = 0;
																		obj4 = text2._stringLength;
																		page = page2;
																		obj5 = obj2;
																		if (obj50 != null)
																		{
																			goto IL_2d8c;
																		}
																		object obj51 = list2._items + list2._size;
																		object obj52 = obj51 + 32;
																		obj52 = text2._stringLength;
																		// not recovered: Method not found @1833880
																		num = 0;
																	}
																	else
																	{
																		object stackTrace = ((Exception)ex)._stackTrace;
																		// not recovered: Unmanaged memory load: [v2956 @ X8_v154 (System.Object)+58]
																		num = 0;
																		((List<System.__Canon>)(object)page2.list).AddWithResize((System.__Canon)text2._stringLength);
																	}
																	object obj53 = obj;
																	// not recovered: Unmanaged memory load: [v2978 @ X8_v150+98]
																	object obj54 = 0;
																	// not recovered: Unmanaged memory load: [v859 @ X8_v151+28]
																	List<System.__Canon> list3 = (List<System.__Canon>)0;
																	// not recovered: Unmanaged memory load: [v859 @ X8_v151+28]
																	bool flag27 = (nint)0 == 0;
																	text5 = text3;
																	obj3 = 0;
																	enumerator = (List<System.__Canon>.Enumerator)0;
																	text = null;
																	obj48 = 66646016;
																	enumerator2 = enumerator4;
																	ex3 = null;
																	ex4 = (IndexOutOfRangeException)(&enumerator2);
																	text4 = text2;
																	obj4 = text2._stringLength;
																	page = page2;
																	obj5 = obj2;
																	if (!flag27)
																	{
																		System.__Canon[] items2 = list3._items;
																		ex = (IndexOutOfRangeException)obj43;
																		num6 = list3._version + 1;
																		list3._version = num6;
																		bool flag28 = list3._items == null;
																		text5 = text3;
																		obj3 = 0;
																		enumerator = (List<System.__Canon>.Enumerator)0;
																		text = null;
																		obj48 = 66646016;
																		enumerator2 = enumerator4;
																		ex3 = null;
																		ex4 = (IndexOutOfRangeException)(&enumerator2);
																		text4 = text2;
																		obj4 = text2._stringLength;
																		page = page2;
																		obj5 = obj2;
																		if (!flag28)
																		{
																			num6 = list3._size;
																			bool flag29 = list3._size < items2.Length;
																			object obj55 = !flag29;
																			if (obj55 == null)
																			{
																				int size2 = list3._size + 1;
																				list3._size = size2;
																				ex = (IndexOutOfRangeException)items2.Length;
																				bool flag30 = list3._size < items2.Length;
																				object obj56 = !flag30;
																				text5 = text3;
																				obj3 = 0;
																				enumerator = (List<System.__Canon>.Enumerator)0;
																				text = null;
																				obj48 = 66646016;
																				enumerator2 = enumerator4;
																				ex3 = null;
																				ex4 = (IndexOutOfRangeException)(&enumerator2);
																				text4 = text2;
																				obj4 = text2._stringLength;
																				page = page2;
																				obj5 = obj2;
																				if (obj56 == null)
																				{
																					object obj57 = list3._items + list3._size;
																					object obj58 = obj57 + 32;
																					obj58 = text2;
																					// not recovered: Method not found @1833880
																					text4 = text2;
																					continue;
																				}
																				goto IL_2d9a;
																			}
																			object stackTrace2 = ((Exception)ex)._stackTrace;
																			// not recovered: Unmanaged memory load: [v2685 @ X8_v153 (System.Object)+58]
																			num = 0;
																			// not recovered: Unmanaged memory load: [v859 @ X8_v151+28]
																			((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)text2);
																			text4 = text2;
																			continue;
																		}
																	}
																	goto IL_2d0e;
																}
															}
															goto IL_2d00;
														}
														goto IL_2d2a;
														IL_315c:
														object obj59 = num13 & 1;
														bool flag31 = obj59 == null;
														object obj60 = !flag31;
														if (obj60 != null)
														{
															realtimeSinceStartup = (float)num11;
														}
														goto IL_3197;
													}
													// not recovered: Method not found @277284C
													text5 = text3;
													obj3 = 0;
													enumerator = (List<System.__Canon>.Enumerator)0;
													text = null;
													obj48 = 66646016;
													enumerator2 = enumerator4;
													ex3 = null;
													ex4 = (IndexOutOfRangeException)(&enumerator2);
													obj4 = null;
													ex5 = (IndexOutOfRangeException)(&enumerator2);
													page = page2;
													obj5 = obj2;
													goto IL_2da8;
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
		goto IL_2cba;
		IL_2cf2:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_2d00;
		IL_2d00:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_2d0e;
		IL_2d8c:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_2d9a;
		IL_2d1c:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_2d2a;
		IL_2cba:
		NullReferenceException ex10 = new NullReferenceException();
		NullReferenceException ex11 = new NullReferenceException();
		NullReferenceException ex12 = new NullReferenceException();
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_2cf2;
		IL_2c74:
		NullReferenceException ex14 = new NullReferenceException();
		text5 = text3;
		obj3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		obj48 = 66646016;
		page = page2;
		obj5 = obj2;
		goto IL_2cba;
		IL_2d62:
		NullReferenceException ex15 = new NullReferenceException();
		IndexOutOfRangeException ex16 = new IndexOutOfRangeException();
		IndexOutOfRangeException ex17 = new IndexOutOfRangeException();
		goto IL_2d8c;
		IL_2d2a:
		NullReferenceException ex18 = new NullReferenceException();
		NullReferenceException ex19 = new NullReferenceException();
		NullReferenceException ex20 = new NullReferenceException();
		NullReferenceException ex21 = new NullReferenceException();
		goto IL_2d62;
		IL_2c39:
		return result;
		IL_2da8:
		string result2 = default;
		object obj61 = default;
		float num18 = default;
		while (true)
		{
			// not recovered: Method not found @186C100
			while (true)
			{
				IL_2db7:
				NullReferenceException ex22 = new NullReferenceException();
				while (true)
				{
					IL_2dc5:
					NullReferenceException ex23 = new NullReferenceException();
					while (true)
					{
						IL_2dd3:
						NullReferenceException ex24 = new NullReferenceException();
						while (true)
						{
							IL_2de1:
							IndexOutOfRangeException ex25 = new IndexOutOfRangeException();
							while (true)
							{
								IL_2def:
								IndexOutOfRangeException ex26 = new IndexOutOfRangeException();
								string text6;
								IndexOutOfRangeException ex30;
								object obj62;
								object obj66;
								do
								{
									OutOfMemoryException ex27 = new OutOfMemoryException();
									NullReferenceException ex28 = new NullReferenceException();
									IndexOutOfRangeException ex29 = new IndexOutOfRangeException();
									if ((nint)obj4 == 2)
									{
										// not recovered: Method not found @3AE3D70
										// not recovered: Method not found @3AE3D80
										text = (string)1;
									}
									else
									{
										if ((nint)obj4 != 1)
										{
											// not recovered: Method not found @15D4AE8
											// not recovered: Method not found @1924FDC
											// not recovered: Method not found @15D4904
											return result2;
										}
										// not recovered: Method not found @3AE3D70
										// not recovered: Method not found @3AE3D80
										ex3 = (IndexOutOfRangeException)obj61;
									}
									text6 = text5;
									ex30 = (IndexOutOfRangeException)(object)text;
									obj62 = 0;
									nint num16 = (nint)ex4;
									if (ex4 == null)
									{
										goto IL_349c;
									}
									object obj63 = num16;
									// not recovered: Unmanaged memory load: [3CD4D08]
									int num6 = 0;
									// not recovered: Unmanaged memory load: [v2431 @ X8_v8+126]
									IndexOutOfRangeException ex = (IndexOutOfRangeException)0;
									// not recovered: Unmanaged memory load: [v2431 @ X8_v8+126]
									if ((nint)0 == 0)
									{
										goto IL_23b7;
									}
									// not recovered: Unmanaged memory load: [v2431 @ X8_v8+90]
									int num17 = (int)((nint)0 + (nint)8);
									while (true)
									{
										// not recovered: Unmanaged memory load: [v2563 @ X10_v9 (System.Int32)-8]
										if ((nint)0 == ((int*)num6)->m_value)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v2431 @ X8_v8+126]
										ex = (IndexOutOfRangeException)(-1);
										num6 = num17 + 16;
										bool flag32 = (nint)ex != 1;
										num17 = num6;
										if (flag32)
										{
											continue;
										}
										goto IL_23b7;
									}
									ex = (IndexOutOfRangeException)((int*)num17)->m_value;
									object obj64 = obj63 + ((int*)num17)->m_value;
									object obj65 = obj64 + 304;
									num6 = num17;
									goto IL_34f6;
									IL_23b7:
									// not recovered: Method not found @186D9C8
									nint num = 0;
									goto IL_34f6;
									IL_34f6:
									// not recovered: Unmanaged memory load: [v2581 @ X0_v10+8]
									obj4 = 0;
									// not recovered: Indirect call: [v2581 @ X0_v10] (should have been resolved before IL gen)
									goto IL_349c;
									IL_349c:
									bool flag33 = ex3 == null;
									obj66 = !flag33;
									text = (string)(object)ex30;
								}
								while (obj66 != null);
								bool flag34 = ex30 == null;
								object obj67 = !flag34;
								text = (string)(object)ex30;
								ex5 = ex3;
								if (obj67 != null)
								{
									break;
								}
								if ((nint)obj62 != 13)
								{
									bool flag35 = obj62 == null;
									object obj68 = !flag35;
									result = (string)(object)ex3;
									if (obj68 != null)
									{
										goto end_IL_2da8;
									}
								}
								List<string> none = page.none;
								// not recovered: Unmanaged memory load: [v1673 @ X20_v34 (System.Object)+10]
								_0024vTxfQv._0024CdcuLA(none, 0f);
								object obj69 = obj;
								// not recovered: Unmanaged memory load: [v2631 @ X8_v47+98]
								object obj70 = 0;
								// not recovered: Unmanaged memory load: [v428 @ X8_v48+18]
								bool flag36 = (nint)0 == 0;
								text = (string)(object)ex30;
								// not recovered: Unmanaged memory load: [v1673 @ X20_v34 (System.Object)+10]
								realtimeSinceStartup = 0f;
								obj4 = null;
								if (!flag36)
								{
									// not recovered: Unmanaged memory load: [v428 @ X8_v48+18]
									List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)0).GetEnumerator();
									// not recovered: Unmanaged memory load: [3CD4DB0]
									object obj71 = 0;
									// not recovered: Unmanaged memory load: [3CD9470]
									object obj72 = 0;
									// not recovered: Unmanaged memory load: [3CD9460]
									string text4 = (string)0;
									IndexOutOfRangeException ex = (IndexOutOfRangeException)(&enumerator);
									while (enumerator.MoveNext())
									{
										bool flag37 = ex30 == null;
										enumerator = (List<System.__Canon>.Enumerator)num18;
										text = null;
										ex3 = null;
										ex4 = (IndexOutOfRangeException)(&enumerator);
										realtimeSinceStartup = num18;
										obj4 = null;
										obj5 = ex30;
										if (flag37)
										{
											goto IL_2d1c;
										}
										// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+18]
										bool flag38 = (string)0 != text6;
										bool flag39 = !flag38;
										object obj73 = !flag39;
										nint num = 0;
										obj5 = ex30;
										if (obj73 != null)
										{
											continue;
										}
										// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
										object obj74 = 0;
										// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
										bool flag40 = (nint)0 == 0;
										enumerator = (List<System.__Canon>.Enumerator)num18;
										text = null;
										ex3 = null;
										ex4 = (IndexOutOfRangeException)(&enumerator);
										num = 0;
										realtimeSinceStartup = num18;
										obj4 = text6;
										obj5 = ex30;
										if (!flag40)
										{
											// not recovered: Unmanaged memory load: [v1303 @ X8_v53+20]
											ex = (IndexOutOfRangeException)0;
											// not recovered: Unmanaged memory load: [v1303 @ X8_v53+20]
											bool flag41 = (nint)0 < (nint)2;
											num = 0;
											obj5 = ex30;
											if (flag41)
											{
												continue;
											}
											bool flag42 = page.here == null;
											enumerator = (List<System.__Canon>.Enumerator)num18;
											text = null;
											ex3 = null;
											ex4 = (IndexOutOfRangeException)(&enumerator);
											num = 0;
											realtimeSinceStartup = num18;
											obj4 = text6;
											obj5 = ex30;
											if (flag42)
											{
												goto IL_2dc5;
											}
											num = (nint)obj71;
											List<string> here = page.here;
											// not recovered: Unmanaged memory load: [v1303 @ X8_v53+10]
											bool flag43 = ((List<System.__Canon>)(object)here).Contains((System.__Canon)0);
											bool flag44 = !flag43;
											obj5 = ex30;
											if (flag44)
											{
												continue;
											}
											List<System.__Canon> seen = (List<System.__Canon>)(object)page.seen;
											bool flag45 = page.seen == null;
											enumerator = (List<System.__Canon>.Enumerator)num18;
											text = null;
											ex3 = null;
											ex4 = (IndexOutOfRangeException)(&enumerator);
											realtimeSinceStartup = num18;
											// not recovered: Unmanaged memory load: [v1303 @ X8_v53+10]
											obj4 = 0;
											obj5 = ex30;
											if (!flag45)
											{
												System.__Canon[] items3 = seen._items;
												ex = (IndexOutOfRangeException)obj72;
												int num6 = seen._version + 1;
												seen._version = num6;
												bool flag46 = seen._items == null;
												enumerator = (List<System.__Canon>.Enumerator)num18;
												text = null;
												ex3 = null;
												ex4 = (IndexOutOfRangeException)(&enumerator);
												realtimeSinceStartup = num18;
												// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
												obj4 = 0;
												obj5 = ex30;
												if (!flag46)
												{
													num6 = seen._size;
													bool flag47 = seen._size < items3.Length;
													object obj75 = !flag47;
													if (obj75 == null)
													{
														int size3 = seen._size + 1;
														seen._size = size3;
														ex = (IndexOutOfRangeException)items3.Length;
														bool flag48 = seen._size < items3.Length;
														object obj76 = !flag48;
														enumerator = (List<System.__Canon>.Enumerator)num18;
														text = null;
														ex3 = null;
														ex4 = (IndexOutOfRangeException)(&enumerator);
														realtimeSinceStartup = num18;
														// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
														obj4 = 0;
														obj5 = ex30;
														if (obj76 != null)
														{
															goto IL_2de1;
														}
														object obj77 = seen._items + seen._size;
														object obj78 = obj77 + 32;
														// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
														obj78 = 0;
														// not recovered: Method not found @1833880
													}
													else
													{
														object stackTrace3 = ((Exception)ex)._stackTrace;
														// not recovered: Unmanaged memory load: [v2914 @ X8_v60 (System.Object)+58]
														num = 0;
														List<Sight> seen2 = page.seen;
														// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
														((List<System.__Canon>)(object)seen2).AddWithResize((System.__Canon)0);
													}
													object obj79 = obj;
													// not recovered: Unmanaged memory load: [v2928 @ X8_v56+98]
													object obj80 = 0;
													// not recovered: Unmanaged memory load: [v1876 @ X8_v57+38]
													List<System.__Canon> list4 = (List<System.__Canon>)0;
													// not recovered: Unmanaged memory load: [v1876 @ X8_v57+38]
													bool flag49 = (nint)0 == 0;
													enumerator = (List<System.__Canon>.Enumerator)num18;
													text = null;
													ex3 = null;
													ex4 = (IndexOutOfRangeException)(&enumerator);
													realtimeSinceStartup = num18;
													// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
													obj4 = 0;
													obj5 = ex30;
													if (!flag49)
													{
														System.__Canon[] items4 = list4._items;
														ex = (IndexOutOfRangeException)(object)text4;
														num6 = list4._version + 1;
														list4._version = num6;
														bool flag50 = list4._items == null;
														enumerator = (List<System.__Canon>.Enumerator)num18;
														text = null;
														ex3 = null;
														ex4 = (IndexOutOfRangeException)(&enumerator);
														realtimeSinceStartup = num18;
														// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
														obj4 = 0;
														obj5 = ex30;
														if (!flag50)
														{
															num6 = list4._size;
															bool flag51 = list4._size < items4.Length;
															object obj81 = !flag51;
															if (obj81 == null)
															{
																int size4 = list4._size + 1;
																list4._size = size4;
																ex = (IndexOutOfRangeException)items4.Length;
																bool flag52 = list4._size < items4.Length;
																object obj82 = !flag52;
																enumerator = (List<System.__Canon>.Enumerator)num18;
																text = null;
																ex3 = null;
																ex4 = (IndexOutOfRangeException)(&enumerator);
																realtimeSinceStartup = num18;
																// not recovered: Unmanaged memory load: [v160 @ stack_-D8_v32 (System.IndexOutOfRangeException)+10]
																obj4 = 0;
																obj5 = ex30;
																if (obj82 != null)
																{
																	goto IL_2def;
																}
																object obj83 = list4._items + list4._size;
																object obj84 = obj83 + 32;
																obj84 = ex30;
																// not recovered: Method not found @1833880
																obj5 = ex30;
															}
															else
															{
																object stackTrace4 = ((Exception)ex)._stackTrace;
																// not recovered: Unmanaged memory load: [v2723 @ X8_v59 (System.Object)+58]
																num = 0;
																// not recovered: Unmanaged memory load: [v1876 @ X8_v57+38]
																((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)ex30);
																obj5 = ex30;
															}
															continue;
														}
													}
													goto IL_2dd3;
												}
											}
											goto IL_2db7;
										}
										goto IL_2d62;
									}
									// not recovered: Method not found @277284C
									enumerator = (List<System.__Canon>.Enumerator)num18;
									text = null;
									ex3 = null;
									ex4 = (IndexOutOfRangeException)(&enumerator);
									ex = null;
									realtimeSinceStartup = num18;
									obj4 = null;
									ex5 = (IndexOutOfRangeException)(&enumerator);
									break;
								}
								goto IL_2cba;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
			continue;
			end_IL_2da8:
			break;
		}
		goto IL_2c39;
		IL_2d9a:
		ex5 = new IndexOutOfRangeException();
		goto IL_2da8;
		IL_2d0e:
		NullReferenceException ex31 = new NullReferenceException();
		goto IL_2d1c;
	}

	[Token(Token = "0x6000392")]
	[Address(RVA = "0x1A90918", Offset = "0x1A8C918", Length = "0x60C")]
	public unsafe static void _0024YCtVcC(int _1, string[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v70 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v4+28]
		bool flag = (nint)0 == 0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		string[] array = _2;
		int num = _1;
		object obj4 = 66646016;
		if (flag)
		{
			goto IL_0a19;
		}
		// not recovered: Unmanaged memory load: [3CD94C8]
		Predicate<System.__Canon> predicate = (Predicate<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [3CD94C0]
		List<System.__Canon> list = (List<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v72 @ X8_v4+28]
		List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)0).GetEnumerator();
		while (enumerator2.MoveNext())
		{
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v415 @ X8_v57+98]
			object obj6 = 0;
			if (obj6 != null)
			{
				nint num2 = (nint)predicate;
				bool flag2 = ((List<System.__Canon>)obj6).Remove(_Canon2);
				continue;
			}
			goto IL_09a9;
		}
		// not recovered: Method not found @277284C
		enumerator = (List<System.__Canon>.Enumerator)0;
		_Canon = null;
		List<System.__Canon>.Enumerator enumerator4 = default;
		enumerator2 = enumerator4;
		object obj7 = 0;
		List<System.__Canon>.Enumerator enumerator5 = enumerator4;
		array = null;
		IndexOutOfRangeException ex = (IndexOutOfRangeException)(&enumerator2);
		IndexOutOfRangeException ex2 = (IndexOutOfRangeException)(&enumerator2);
		num = _1;
		obj4 = 66646016;
		goto IL_0a35;
		IL_0a19:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0a27;
		IL_0a27:
		ex2 = new IndexOutOfRangeException();
		goto IL_0a35;
		IL_0a35:
		OutOfMemoryException ex5 = default;
		object obj9 = default;
		int num3;
		object obj11;
		while (true)
		{
			// not recovered: Method not found @186C100
			object obj8;
			OutOfMemoryException ex4;
			if ((nint)array == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj8 = obj7;
				_Canon = (System.__Canon)1;
			}
			else
			{
				if ((nint)array != 1)
				{
					// not recovered: Method not found @15D4A5C
					ex4 = ex5;
					goto IL_0b3f;
				}
				// not recovered: Method not found @3AE3D70
				obj8 = obj9;
				// not recovered: Method not found @3AE3D80
				obj7 = obj9;
			}
			// not recovered: Method not found @277284C
			bool flag3 = obj8 == null;
			object obj10 = !flag3;
			if (obj10 == null)
			{
				array = null;
				ex2 = ex;
				num3 = num;
				obj11 = 0;
				bool flag4 = _Canon == null;
				object obj12 = !flag4;
				num = num3;
				if (obj12 == null)
				{
					break;
				}
				continue;
			}
			OutOfMemoryException ex6 = new OutOfMemoryException();
			// not recovered: Method not found @15D4A5C
			ex4 = ex6;
			array = null;
			goto IL_0b3f;
			IL_0b3f:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		if ((nint)obj11 != 10)
		{
			bool flag5 = obj11 == null;
			object obj13 = !flag5;
			if (obj13 != null)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CD92D8]
		object obj14 = 0;
		object obj15 = obj;
		object obj16 = obj14;
		// not recovered: Unmanaged memory load: [v656 @ X9_v3+98]
		object obj17 = 0;
		// not recovered: Unmanaged memory load: [v657 @ X0_v6+DC]
		System.__Canon[] array2 = (System.__Canon[])0;
		// not recovered: Unmanaged memory load: [v658 @ X8_v8+50]
		_0024oMNVzF._0024ZAPZVm(0);
		if (_2 == null || _2.Length < 1)
		{
			goto IL_08d2;
		}
		// not recovered: Unmanaged memory load: [3CD94D8]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [3CD9488]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [3CD94D0]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [3CD94B8]
		object obj21 = 0;
		obj4 = _2 + 32;
		num = 0;
		while (true)
		{
			object obj22 = new object();
			bool flag6 = num < _2.Length;
			object obj23 = !flag6;
			array = null;
			if (obj23 != null)
			{
				break;
			}
			bool flag7 = obj22 == null;
			array = null;
			if (!flag7)
			{
				object obj24 = obj22 + 16;
				// not recovered: Unmanaged memory load: [v405 @ X19_v2+v398 @ X25_v9 (System.Int32)*8]
				obj24 = 0;
				// not recovered: Method not found @1833880
				object obj25 = obj;
				// not recovered: Unmanaged memory load: [v852 @ X8_v17+98]
				object obj26 = 0;
				Predicate<System.__Canon> predicate2 = new Predicate<System.__Canon>(obj22, (IntPtr)obj20);
				// not recovered: Unmanaged memory load: [v259 @ X8_v18+8]
				bool flag8 = (nint)0 == 0;
				object obj27 = 0;
				nint num2 = (nint)obj20;
				array = (string[])obj22;
				if (!flag8)
				{
					// not recovered: Unmanaged memory load: [v259 @ X8_v18+8]
					System.__Canon _Canon3 = ((List<System.__Canon>)0).Find(predicate2);
					bool flag9 = _Canon3 == null;
					num2 = unchecked((nint)null);
					if (!flag9)
					{
						object obj28 = obj;
						// not recovered: Unmanaged memory load: [v857 @ X8_v21+98]
						object obj29 = 0;
						// not recovered: Unmanaged memory load: [v260 @ X8_v22+10]
						bool flag10 = (nint)0 == 0;
						obj27 = 0;
						num2 = unchecked((nint)null);
						array = (string[])(object)predicate2;
						if (flag10)
						{
							goto IL_0a19;
						}
						num2 = (nint)obj21;
						// not recovered: Unmanaged memory load: [v260 @ X8_v22+10]
						bool flag11 = ((List<System.__Canon>)0).Contains(_Canon3);
						bool flag12 = !flag11;
						object obj30 = !flag12;
						if (obj30 == null)
						{
							object obj31 = obj;
							// not recovered: Unmanaged memory load: [v887 @ X8_v23+98]
							object obj32 = 0;
							// not recovered: Unmanaged memory load: [v261 @ X8_v24+10]
							List<System.__Canon> list2 = (List<System.__Canon>)0;
							// not recovered: Unmanaged memory load: [v261 @ X8_v24+10]
							bool flag13 = (nint)0 == 0;
							obj27 = 0;
							array = (string[])(object)_Canon3;
							if (flag13)
							{
								goto IL_0a19;
							}
							if (list2._size <= 119)
							{
								array2 = list2._items;
								// not recovered: Unmanaged memory load: [3CD9478]
								object obj33 = 0;
								int version = list2._version + 1;
								object obj34 = obj33;
								list2._version = version;
								bool flag14 = list2._items == null;
								obj27 = 0;
								array = (string[])(object)_Canon3;
								if (flag14)
								{
									goto IL_0a19;
								}
								version = array2.Length;
								bool flag15 = list2._size < array2.Length;
								object obj35 = !flag15;
								if (obj35 == null)
								{
									int size = list2._size + 1;
									list2._size = size;
									obj34 = array2.Length;
									bool flag16 = list2._size < array2.Length;
									object obj36 = !flag16;
									obj27 = 0;
									array = (string[])(object)_Canon3;
									if (obj36 != null)
									{
										break;
									}
									object obj37 = list2._items + list2._size;
									object obj38 = obj37 + 32;
									obj38 = _Canon3;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v731 @ X10_v7+38]
									object obj39 = 0;
									// not recovered: Unmanaged memory load: [v882 @ X8_v26+58]
									num2 = 0;
									// not recovered: Unmanaged memory load: [v261 @ X8_v24+10]
									((List<System.__Canon>)0).AddWithResize(_Canon3);
								}
							}
						}
					}
					num++;
					bool flag17 = num < _2.Length;
					obj27 = 0;
					if (flag17)
					{
						continue;
					}
					goto IL_08d2;
				}
			}
			goto IL_0a19;
		}
		goto IL_0a27;
		IL_08d2:
		object obj40 = obj;
		if (num3 >= 1)
		{
			object obj41 = num3 - 3600;
			bool flag18 = (nint)obj41 < 0;
			int num4 = num3 ^ 0xE10;
			int num5 = num3 ^ obj41;
			int num6 = num4 & num5;
			bool flag19 = num6 < 0;
			bool flag20 = flag18 == flag19;
			object obj42 = !flag20;
			object obj43 = ~obj42;
			int num7 = ((obj43 != null) ? 3600 : num3);
			object obj44 = num7 - 60;
			bool flag21 = (nint)obj44 < 0;
			bool flag22 = obj44 == null;
			int num8 = num7 ^ 0x3C;
			int num9 = num7 ^ obj44;
			int num10 = num8 & num9;
			bool flag23 = num10 < 0;
			bool flag24 = flag21 == flag23;
			object obj45 = !flag22;
			object obj46 = flag24 & obj45;
			object obj47 = ~obj46;
			if (obj47 != null)
			{
				num7 = 60;
			}
			// not recovered: Unmanaged memory load: [v764 @ X8_v10+98]
			object obj48 = 0;
		}
		// not recovered: Unmanaged memory load: [v764 @ X8_v10+98]
		object obj49 = 0;
		_ = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		object obj50 = obj;
		// not recovered: Unmanaged memory load: [v837 @ X8_v12+98]
		object obj51 = 0;
		// not recovered: Unmanaged memory load: [v837 @ X8_v12+98]
		object obj52 = 0;
		// not recovered: Unmanaged memory load: [v703 @ X8_v13+44]
		double num11 = 0.0 + 5.0;
		return;
		IL_09a9:
		NullReferenceException ex7 = new NullReferenceException();
		_Canon = null;
		enumerator2 = enumerator4;
		obj7 = 0;
		enumerator5 = enumerator4;
		array = null;
		ex = (IndexOutOfRangeException)(&enumerator2);
		NullReferenceException ex8 = new NullReferenceException();
		enumerator = (List<System.__Canon>.Enumerator)0;
		NullReferenceException ex9 = new NullReferenceException();
		num = _1;
		obj4 = 66646016;
		goto IL_0a19;
	}

	[Token(Token = "0x6000393")]
	[Address(RVA = "0x1A90F24", Offset = "0x1A8CF24", Length = "0xB0")]
	public static void _0024UtfJDD()
	{
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj = 0;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v43 @ X8_v4+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X9_v2+4C]
		object obj5 = -5;
		bool flag = (nint)obj5 < 0;
		// not recovered: Unmanaged memory load: [v50 @ X9_v2+4C]
		object obj6 = (nint)0 ^ (nint)5;
		// not recovered: Unmanaged memory load: [v50 @ X9_v2+4C]
		object obj7 = 0 ^ obj5;
		object obj8 = obj6 & obj7;
		bool flag2 = (nint)obj8 < 0;
		bool flag3 = flag == flag2;
		object obj9 = !flag3;
		object obj10 = ~obj9;
		object obj11;
		if (obj10 == null)
		{
			// not recovered: Unmanaged memory load: [v50 @ X9_v2+4C]
			obj11 = 0;
		}
		else
		{
			obj11 = 5;
		}
		// not recovered: Unmanaged memory load: [v50 @ X9_v2+4C]
		object obj12 = (nint)0 + (nint)1;
		object obj13 = 1 << (int)obj11;
		// not recovered: Unmanaged memory load: [v43 @ X8_v4+98]
		object obj14 = 0;
		double num = (double)obj13 * 30.0;
		double num2 = num - 1142292480.0;
		bool flag4 = num2 < 0.0;
		bool flag5 = num2 == 0.0;
		object obj15 = num ^ 0x44160000;
		object obj16 = num ^ num2;
		object obj17 = obj15 & obj16;
		bool flag6 = (nint)obj17 < 0;
		bool flag7 = flag4 == flag6;
		object obj18 = !flag5;
		object obj19 = flag7 & obj18;
		object obj20 = ~obj19;
		if (obj20 == null)
		{
			num = 1142292480.0;
		}
		// not recovered: Unmanaged memory load: [v50 @ X9_v2+44]
		double num3 = 0.0 + num;
	}

	[Token(Token = "0x6000394")]
	[Address(RVA = "0x1A9B334", Offset = "0x1A97334", Length = "0x25C")]
	static _0024wpUROy()
	{
		// not recovered: Unmanaged memory load: [3CD96F0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6E50]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9700]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj4 = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v70 @ X8_v3+98]
		object obj6 = 0;
		obj6 = list;
		object obj7 = obj2;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj8 = obj2;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v89 @ X8_v6+98]
		object obj10 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj11 = obj2;
		// not recovered: Unmanaged memory load: [v101 @ X8_v8+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v101 @ X8_v8+98]
		object obj13 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		List<System.__Canon> list4 = new List<System.__Canon>();
		object obj14 = obj2;
		// not recovered: Unmanaged memory load: [v111 @ X8_v10+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v111 @ X8_v10+98]
		object obj16 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj17 = obj2;
		// not recovered: Unmanaged memory load: [v121 @ X8_v12+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v121 @ X8_v12+98]
		object obj19 = (nint)0 + (nint)32;
		// not recovered: Method not found @1833880
		List<System.__Canon> list5 = new List<System.__Canon>();
		object obj20 = obj2;
		// not recovered: Unmanaged memory load: [v131 @ X8_v14+98]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v131 @ X8_v14+98]
		object obj22 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		List<System.__Canon> list6 = new List<System.__Canon>();
		object obj23 = obj2;
		// not recovered: Unmanaged memory load: [v141 @ X8_v16+98]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v141 @ X8_v16+98]
		object obj25 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		List<System.__Canon> list7 = new List<System.__Canon>();
		object obj26 = obj2;
		// not recovered: Unmanaged memory load: [v151 @ X8_v18+98]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [v151 @ X8_v18+98]
		object obj28 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		object obj29 = obj2;
		// not recovered: Unmanaged memory load: [v157 @ X8_v20+98]
		object obj30 = 0;
		_ = 1133903872;
	}
}
