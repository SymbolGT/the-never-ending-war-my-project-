using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000074")]
public static class _0024RcjOSv
{
	[Token(Token = "0x4000487")]
	public const byte _0024Vunfrt = 53;

	[Token(Token = "0x4000488")]
	private const float _0024kjAnrL = 3f;

	[Token(Token = "0x4000489")]
	private const float _0024FmtuKS = 8f;

	[Token(Token = "0x400048A")]
	private static readonly Dictionary<string, float> _0024kYCBuz;

	[Token(Token = "0x400048B")]
	private static readonly byte[] _0024CjxPJq;

	[Token(Token = "0x400048C")]
	private static float _0024nFQuFc;

	[CompilerGenerated]
	[Token(Token = "0x400048D")]
	private static bool _0024KXxtFK;

	[Token(Token = "0x1700006E")]
	public static bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600031F")]
		[Address(RVA = "0x1A9101C", Offset = "0x1A8D01C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD5540]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+14]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000320")]
		[Address(RVA = "0x1A91074", Offset = "0x1A8D074", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD5540]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700006F")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000324")]
		[Address(RVA = "0x1A91254", Offset = "0x1A8D254", Length = "0x114")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			if ((bool)(UnityEngine.Object)obj3)
			{
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v55 @ X19_v4 (UnityEngine.Object)+50]
					if ((nint)0 != 0)
					{
						return true;
					}
					Badge _ = _0024bBlagq._0024ZMneaX;
					return _0024Fbhvuo(_);
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x17000070")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x6000325")]
		[Address(RVA = "0x1A91368", Offset = "0x1A8D368", Length = "0x114")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD94E8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X8_v7+98]
			object obj3 = 0;
			UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
			if ((bool)(UnityEngine.Object)obj3)
			{
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [v55 @ X19_v4 (UnityEngine.Object)+50]
					if ((nint)0 != 0)
					{
						return true;
					}
					Badge _ = _0024bBlagq._0024ZMneaX;
					return _0024ZQSKBR(_);
				}
				NullReferenceException ex = new NullReferenceException();
				return (byte)(int)ex != 0;
			}
			return false;
		}
	}

	[Token(Token = "0x6000321")]
	[Address(RVA = "0x1A910D4", Offset = "0x1A8D0D4", Length = "0xAC")]
	public static void _0024dIAnCT()
	{
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @26BF84C
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X0_v8+98]
		object obj5 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v68 @ X0_v8+98]
		object obj6 = 0;
		_ = 0;
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x1A91180", Offset = "0x1A8D180", Length = "0x70")]
	public static bool _0024Fbhvuo(Badge _1)
	{
		if (_1 == Badge.Owner)
		{
			return true;
		}
		return _0024bBlagq._0024pBMqOa(_1);
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0x1A911F0", Offset = "0x1A8D1F0", Length = "0x64")]
	public static bool _0024ZQSKBR(Badge _1)
	{
		int num = _0024bBlagq._0024QIYDhP(_1);
		object obj = num - 1;
		bool flag = (nint)obj < 0;
		bool flag2 = obj == null;
		int num2 = num ^ 1;
		int num3 = num ^ obj;
		int num4 = num2 & num3;
		bool flag3 = num4 < 0;
		bool flag4 = flag == flag3;
		object obj2 = !flag2;
		return (byte)((flag4 & obj2) ? 1 : 0) != 0;
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x1A9147C", Offset = "0x1A8D47C", Length = "0x9C")]
	public static bool _0024RKJSJK(string _1)
	{
		if (_0024csWoWS(_1))
		{
			Badge _2 = _0024bBlagq._0024YSajSS(_1);
			return _0024ZQSKBR(_2);
		}
		return false;
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x1A91518", Offset = "0x1A8D518", Length = "0xE8")]
	public static bool _0024csWoWS(string _1)
	{
		if (_1 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5540]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v97 @ X0_v7+98]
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
					return _0024Fbhvuo(_2);
				}
			}
		}
		return false;
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x1A91600", Offset = "0x1A8D600", Length = "0x300")]
	public static string _0024IsABqP()
	{
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v68 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD7C90]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v70 @ X8_v7+14]
		int _;
		if ((nint)0 != 0)
		{
			bool flag = _0024lHOhuS();
			object obj5 = obj4;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [v84 @ X0_v77+DC]
				bool flag2 = (nint)0 == 0;
				object obj6 = !flag2;
				if (obj6 != null)
				{
				}
				goto IL_00d9;
			}
			_ = 200;
		}
		else
		{
			if (!_0024TuhcKq)
			{
				// not recovered: Unmanaged memory load: [3CD4A78]
				return (string)0;
			}
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj7 = 0;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v193 @ X0_v19+98]
			object obj9 = 0;
			UnityEngine.Object obj10 = (UnityEngine.Object)obj9;
			if (!Traitors._0024RNniif)
			{
				if ((bool)(UnityEngine.Object)obj9)
				{
					if (obj9 == null)
					{
						goto IL_031b;
					}
					// not recovered: Unmanaged memory load: [v125 @ X19_v10 (UnityEngine.Object)+E0]
					bool flag3 = (nint)0 == 0;
					object obj11 = !flag3;
					if (obj11 == null && !TeleportFade._0024ZMneaX)
					{
						bool flag4 = Vehicles._0024RDPaOs;
						bool flag5 = !flag4;
						bool flag6 = false;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [3CD55F8]
							object obj12 = 0;
							object obj13 = obj12;
							// not recovered: Unmanaged memory load: [v263 @ X8_v38+98]
							object obj14 = 0;
							if (obj14 == null)
							{
								goto IL_031b;
							}
							((Vehicles)obj14)._0024YoYunR(true);
							flag6 = true;
						}
						// not recovered: Method not found @1963E98
						UnityEngine.Object obj15 = default;
						if ((bool)obj15)
						{
							// not recovered: Method not found @1963E98
							GunHands gunHands = default;
							if ((object)gunHands == null)
							{
								goto IL_031b;
							}
							gunHands._0024xhpKpn();
						}
						// not recovered: Method not found @1AA22F4
						((WarNet)obj9)._0024RqfoBB();
						_0024bBlagq._0024gDOeEh();
						_0024iTMjVi(1);
						_ = ((!_0024RNniif) ? 202 : 203);
						goto IL_033b;
					}
				}
				object obj16 = obj4;
				// not recovered: Unmanaged memory load: [v119 @ X0_v27+DC]
				bool flag7 = (nint)0 == 0;
				object obj17 = !flag7;
				if (obj17 != null)
				{
				}
				goto IL_00d9;
			}
			_ = 201;
		}
		goto IL_033b;
		IL_031b:
		return (string)(object)new NullReferenceException();
		IL_00d9:
		_ = 199;
		goto IL_033b;
		IL_033b:
		return _0024heeIMv._0024GSIWlx(_);
	}

	[Token(Token = "0x6000329")]
	[Address(RVA = "0x1A91900", Offset = "0x1A8D900", Length = "0x1F8")]
	private static bool _0024lHOhuS()
	{
		bool flag = MapVote._0024TuhcKq;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v67 @ X0_v13+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v115 @ X8_v11+10]
			object obj5 = 0 & 0x80000000L;
			bool flag3 = obj5 == null;
			object obj6 = !flag3;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [3CD48F8]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v167 @ X0_v18+98]
				object obj9 = 0;
				if ((bool)(UnityEngine.Object)obj9)
				{
					object obj10 = obj7;
					// not recovered: Unmanaged memory load: [v192 @ X0_v24+98]
					object obj11 = 0;
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj12 = 0;
					object obj13 = default;
					Action _ = new Action(null, (IntPtr)obj13);
					// not recovered: Unmanaged memory load: [3CD94F0]
					obj13 = 0;
					if (obj11 != null)
					{
						return ((GameMenu)obj11)._0024wgvPVN(_);
					}
					NullReferenceException ex = new NullReferenceException();
					return (byte)(int)ex != 0;
				}
			}
		}
		_0024hnCNAB();
		return true;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x1A91C8C", Offset = "0x1A8DC8C", Length = "0x174")]
	private static void _0024hnCNAB()
	{
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X0_v6+98]
		object obj4 = 0;
		_ = 0;
		ModTools._0024tFTxJd();
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v93 @ X0_v12+98]
		object obj6 = 0;
		if ((bool)(UnityEngine.Object)obj6)
		{
			object obj7 = obj3;
			// not recovered: Unmanaged memory load: [v136 @ X0_v20+98]
			object obj8 = 0;
			((WarNet)obj8)._0024RqfoBB();
		}
		_0024iTMjVi(0);
	}

	[Token(Token = "0x600032B")]
	[Address(RVA = "0x1A91AF8", Offset = "0x1A8DAF8", Length = "0x194")]
	private static void _0024iTMjVi(byte _1)
	{
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj2 = 0;
		float time = Time.time;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v58 @ X0_v4+98]
		object obj4 = 0;
		float num = time + 3f;
		object obj5 = obj2;
		// not recovered: Unmanaged memory load: [v86 @ X0_v9+98]
		object obj6 = 0;
		if (!(UnityEngine.Object)obj6)
		{
			return;
		}
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v102 @ X8_v10+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v103 @ X8_v11+8]
		if ((nint)0 != 0)
		{
			_ = 53;
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v173 @ X8_v15+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v174 @ X8_v16+8]
			if ((nint)0 != 0 && obj6 != null)
			{
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v177 @ X8_v18+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v165 @ X8_v19+8]
				((PlayerNetwork)obj6)._0024JyIUcS((byte[])0, 2, true);
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600032C")]
	[Address(RVA = "0x1A91E00", Offset = "0x1A8DE00", Length = "0xD8")]
	public static void _0024czhMSA()
	{
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v7+14]
		if ((nint)0 == 0)
		{
			return;
		}
		if (!_0024TuhcKq || Traitors._0024RNniif)
		{
			bool flag = _0024lHOhuS();
			return;
		}
		float time = Time.time;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v134 @ X8_v10+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v98 @ X8_v11+10]
		if (!(time < 0f))
		{
			_0024iTMjVi(1);
		}
	}

	[Token(Token = "0x600032D")]
	[Address(RVA = "0x1A91ED8", Offset = "0x1A8DED8", Length = "0x124")]
	public static void _0024fsTMOS(string _1, byte[] _2, int _3)
	{
		if (_3 < 2)
		{
			return;
		}
		object obj = _2.Length & 0xFFFFFFFEL;
		if (obj != null)
		{
			if (_2[1] == 1)
			{
				_0024wpUROy._0024VBvPCo(_1);
			}
			// not recovered: Unmanaged memory load: [3CD5540]
			object obj2 = 0;
			object obj3 = obj2;
			object obj4 = _2.Length & 0xFFFFFFFEL;
			if (obj4 != null)
			{
				// not recovered: Unmanaged memory load: [v165 @ X0_v8+98]
				object obj5 = 0;
				bool flag = _2[1] != 1;
				float value = 0f;
				if (!flag)
				{
					float time = Time.time;
					value = time + 8f;
				}
				((Dictionary<System.__Canon, float>)obj5)[(System.__Canon)(object)_1] = value;
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x600032E")]
	[Address(RVA = "0x1A92164", Offset = "0x1A8E164", Length = "0xD4")]
	static _0024RcjOSv()
	{
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5540]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj3 = 0;
		Dictionary<System.__Canon, float> dictionary = new Dictionary<System.__Canon, float>();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v58 @ X8_v3+98]
		object obj5 = 0;
		obj5 = dictionary;
		object obj6 = obj2;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj7 = obj2;
		// not recovered: Unmanaged memory load: [v69 @ X8_v6+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v6+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
