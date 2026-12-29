using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Deloadify;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x2000075")]
public static class _0024mgHCdO
{
	[Token(Token = "0x400048E")]
	private const float _0024VyHSOI = 10f;

	[Token(Token = "0x400048F")]
	private const float _0024DsPYEk = 15f;

	[Token(Token = "0x4000490")]
	private const float _0024PxOXsa = 60f;

	[Token(Token = "0x4000491")]
	private const float _0024uarLdp = 30f;

	[Token(Token = "0x4000492")]
	private static Task<string> _0024KgOMjw;

	[Token(Token = "0x4000493")]
	private static Task _0024mRKUyF;

	[Token(Token = "0x4000494")]
	private static Action<bool> _0024yqJbRs;

	[Token(Token = "0x4000495")]
	private static EpicRoom _0024pYAWav;

	[Token(Token = "0x4000496")]
	private static float _0024fWCEtd;

	[Token(Token = "0x4000497")]
	private static float _0024gYijfd;

	[Token(Token = "0x4000498")]
	private static bool _0024UhIBCd;

	[Token(Token = "0x4000499")]
	private static bool _0024FfdkAl;

	[CompilerGenerated]
	[Token(Token = "0x400049A")]
	private static bool _0024aawZRS;

	[CompilerGenerated]
	[Token(Token = "0x400049B")]
	private static string _0024tFTxJd;

	[CompilerGenerated]
	[Token(Token = "0x400049C")]
	private static string _0024JnbtnY;

	[Token(Token = "0x17000071")]
	private static bool _0024ZMneaX
	{
		[Token(Token = "0x600032F")]
		[Address(RVA = "0x1A92238", Offset = "0x1A8E238", Length = "0x98")]
		get
		{
			RuntimePlatform platform = Application.platform;
			object obj;
			if (platform == RuntimePlatform.Android)
			{
				bool isDebugBuild = Debug.isDebugBuild;
				obj = (isDebugBuild ? 1 : 0) ^ 1;
			}
			else
			{
				obj = 0;
			}
			return (byte)(obj & 1) != 0;
		}
	}

	[Token(Token = "0x17000072")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000330")]
		[Address(RVA = "0x1A922D0", Offset = "0x1A8E2D0", Length = "0x70")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			if (_0024ZMneaX)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v44 @ X8_v5+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v45 @ X8_v6+28]
				return (nint)0 == 0;
			}
			return false;
		}
	}

	[Token(Token = "0x17000073")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x6000331")]
		[Address(RVA = "0x1A92340", Offset = "0x1A8E340", Length = "0x74")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v45 @ X0_v4+98]
			object obj3 = 0;
			float num = realtimeSinceStartup;
			// not recovered: Unmanaged memory load: [v47 @ X8_v4+24]
			float num2 = num - 0f;
			return num2 < 0f;
		}
	}

	[Token(Token = "0x17000074")]
	public static bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000332")]
		[Address(RVA = "0x1A923B4", Offset = "0x1A8E3B4", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+2A]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000333")]
		[Address(RVA = "0x1A9240C", Offset = "0x1A8E40C", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000075")]
	public static bool _0024RDPaOs
	{
		[Token(Token = "0x6000334")]
		[Address(RVA = "0x1A8A718", Offset = "0x1A86718", Length = "0xA8")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj4;
			if (_0024TuhcKq)
			{
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v49 @ X0_v10+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v78 @ X8_v10+2A]
				if ((nint)0 == 0)
				{
					bool flag = _0024yOjqiO;
					obj4 = (flag ? 1 : 0) ^ 1;
					goto IL_007c;
				}
			}
			obj4 = 0;
			goto IL_007c;
			IL_007c:
			return (byte)(obj4 & 1) != 0;
		}
	}

	[Token(Token = "0x17000076")]
	public static bool _0024yOjqiO
	{
		[Token(Token = "0x6000335")]
		[Address(RVA = "0x1A9246C", Offset = "0x1A8E46C", Length = "0x9C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+30]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+30]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v59 @ X8_v8+10]
				bool flag = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v59 @ X8_v8+10]
				bool flag2 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v59 @ X8_v8+10]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v59 @ X8_v8+10]
				object obj5 = num ^ 0;
				// not recovered: Unmanaged memory load: [v59 @ X8_v8+10]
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

	[Token(Token = "0x17000077")]
	public static string _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000336")]
		[Address(RVA = "0x1A92508", Offset = "0x1A8E508", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+30]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x1A92560", Offset = "0x1A8E560", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)48;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000078")]
	public static string _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x1A925C8", Offset = "0x1A8E5C8", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+38]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x1A92620", Offset = "0x1A8E620", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000079")]
	public static float _0024IVYkWz
	{
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x1A92688", Offset = "0x1A8E688", Length = "0x100")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v7+2A]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			float result = 1f;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v61 @ X8_v7+8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [3CD88F0]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v72 @ X0_v12+98]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v76 @ X8_v14+18]
					result = 0f;
				}
				else
				{
					result = 0f;
				}
			}
			return result;
		}
	}

	[Token(Token = "0x1700007A")]
	public static string _0024qpRVuG
	{
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x1A92788", Offset = "0x1A8E788", Length = "0x1A4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7478]
			object obj = 0;
			bool flag = _0024yOjqiO;
			bool flag2 = !flag;
			object obj2 = !flag2;
			if (obj2 == null)
			{
				object obj3 = obj;
				// not recovered: Unmanaged memory load: [v89 @ X0_v18+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v118 @ X8_v13+38]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v118 @ X8_v13+38]
				if ((nint)0 == 0)
				{
					return (string)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v119 @ X9_v3+10]
				if ((nint)0 < (nint)1)
				{
					if (obj4 != null)
					{
						return _0024heeIMv._0024GSIWlx(204);
					}
					// not recovered: Unmanaged memory load: [v118 @ X8_v13+8]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CD88F0]
						object obj6 = 0;
						object obj7 = obj6;
						// not recovered: Unmanaged memory load: [v209 @ X0_v25+98]
						object obj8 = 0;
						// not recovered: Unmanaged memory load: [v146 @ X8_v21+10]
						return (string)0;
					}
					// not recovered: Unmanaged memory load: [3CD4A78]
					return (string)0;
				}
			}
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v121 @ X0_v9+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v123 @ X8_v9+38]
			return (string)0;
		}
	}

	[Token(Token = "0x1700007B")]
	public static ProductUserId _0024eBNpgR
	{
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x1A9292C", Offset = "0x1A8E92C", Length = "0x40")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v33 @ X8_v6+8]
			return (ProductUserId)0;
		}
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x1A9296C", Offset = "0x1A8E96C", Length = "0x240")]
	public static void _0024ViynPM()
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v6+98]
		object obj6 = 0;
		int num = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v6+98]
		object obj7 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v69 @ X8_v8+98]
		object obj9 = 0;
		int num2 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v8+98]
		object obj10 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v77 @ X8_v10+98]
		object obj12 = 0;
		int num3 = 0;
		// not recovered: Unmanaged memory load: [v77 @ X8_v10+98]
		object obj13 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		object obj14 = obj;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj15 = 0;
		int num4 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj16 = 0;
		int num5 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj17 = 0;
		int num6 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj18 = 0;
		int num7 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj19 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj20 = 0;
		int num8 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X0_v16+98]
		object obj22 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		object obj23 = obj;
		// not recovered: Unmanaged memory load: [3CD7318]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [3CD94F8]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v151 @ X0_v21+98]
		object obj26 = 0;
		// not recovered: Unmanaged memory load: [v151 @ X0_v21+98]
		object obj27 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		Action<System.__Canon> _ = new Action<System.__Canon>(null, (IntPtr)obj25);
		Guard.Kicked -= (Action<string>)_;
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x1A92BAC", Offset = "0x1A8EBAC", Length = "0x428")]
	public static void _0024CRrKtC()
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		if (!_0024ZMneaX)
		{
			return;
		}
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v5+98]
		object obj3 = 0;
		if (obj3 != null)
		{
			if (((Task)obj3).IsCompleted)
			{
				_0024VxtMcU();
			}
			return;
		}
		// not recovered: Unmanaged memory load: [v61 @ X8_v6+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v61 @ X8_v6+8]
			if (((Task)0).IsCompleted)
			{
				_0024jTZxIO();
			}
			return;
		}
		// not recovered: Unmanaged memory load: [v61 @ X8_v6+28]
		if ((nint)0 != 0)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v247 @ X8_v54+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v152 @ X8_v55+20]
			object obj6 = 0;
			float num = realtimeSinceStartup;
			// not recovered: Unmanaged memory load: [v152 @ X8_v55+20]
			if (num < 0f)
			{
				return;
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [v61 @ X8_v6+29]
			if ((nint)0 != 0)
			{
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v280 @ X8_v48+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v269 @ X8_v49+20]
				if (!(realtimeSinceStartup2 < 0f))
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj9 = 0;
					int num4 = 0;
					// not recovered: Method not found @1AA2354
				}
			}
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj10 = 0;
			object obj11 = obj10;
			// not recovered: Unmanaged memory load: [v292 @ X8_v13+98]
			object obj12 = 0;
			UnityEngine.Object obj13 = (UnityEngine.Object)obj12;
			object obj14 = obj;
			// not recovered: Unmanaged memory load: [v331 @ X0_v12+98]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v335 @ X9_v5+2A]
			object obj16;
			if ((nint)0 != 0 && (bool)(UnityEngine.Object)obj12)
			{
				// not recovered: Method not found @1AA2424
				obj16 = 0;
			}
			else
			{
				obj16 = 1;
			}
			nint num2;
			if ((bool)(UnityEngine.Object)obj12)
			{
				bool flag = ((RoomManager)obj12)._0024yOjqiO;
				bool flag2 = !flag;
				object obj17 = !flag2;
				if (obj17 == null)
				{
					bool flag3 = _0024yOjqiO;
					bool flag4 = !flag3;
					object obj18 = !flag4;
					if (obj18 == null)
					{
						string text = _0024heeIMv._0024GSIWlx(205);
						// not recovered: Unmanaged memory load: [v157 @ X19_v5 (UnityEngine.Object)+48]
						string text2 = text + (string)0;
						// not recovered: Method not found @1AA23BC
						num2 = 0;
					}
				}
			}
			object obj19 = obj;
			// not recovered: Unmanaged memory load: [v136 @ X0_v20+98]
			object obj20 = 0;
			// not recovered: Unmanaged memory load: [v412 @ X8_v25+2A]
			bool flag5 = (nint)0 == 0;
			object obj21 = !flag5;
			if (obj21 != null)
			{
				return;
			}
			bool flag6 = _0024yOjqiO;
			bool flag7 = !flag6;
			object obj22 = !flag7;
			if (obj22 != null || !(UnityEngine.Object)obj12 || !((RoomManager)obj12)._0024yOjqiO)
			{
				return;
			}
			// not recovered: Method not found @1A580DC
			object obj24 = default;
			object obj23 = obj24 & 1;
			if (obj23 == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			object obj25 = obj;
			// not recovered: Unmanaged memory load: [v442 @ X8_v30+98]
			object obj26 = 0;
			// not recovered: Unmanaged memory load: [v155 @ X8_v31+20]
			object obj6 = 0;
			float num3 = realtimeSinceStartup;
			// not recovered: Unmanaged memory load: [v155 @ X8_v31+20]
			if (num3 < 0f)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD7318]
			object obj27 = 0;
			object obj28 = default;
			Action<System.__Canon> _ = new Action<System.__Canon>(null, (IntPtr)obj28);
			// not recovered: Unmanaged memory load: [3CD94F8]
			obj28 = 0;
			if (obj16 != null)
			{
			}
			Guard.Kicked -= (Action<string>)_;
			Action<System.__Canon> _2 = new Action<System.__Canon>(null, (IntPtr)obj28);
			num2 = (nint)obj28;
			Guard.Kicked += (Action<string>)_2;
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj29 = 0;
			// not recovered: Method not found @1AA23BC
		}
		Task<string> mode = Guard.GetMode();
		object obj30 = obj;
		// not recovered: Unmanaged memory load: [v327 @ X8_v51+98]
		object obj31 = 0;
		obj31 = mode;
		object obj32 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x1A92FD4", Offset = "0x1A8EFD4", Length = "0x2E4")]
	private static void _0024VxtMcU()
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		TaskStatus status = ((Task)obj3).Status;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v125 @ X8_v6+98]
		object obj5 = 0;
		AggregateException exception = ((Task)obj5).Exception;
		object obj14;
		if (exception != null)
		{
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v202 @ X8_v45+98]
			object obj7 = 0;
			AggregateException exception2 = ((Task)obj7).Exception;
			nint num = (nint)exception2;
			// not recovered: Indirect call: [v234 @ X8_v47 (Il2CppClass<System.AggregateException>)+1A0] (should have been resolved before IL gen)
			object obj8 = default;
			if (obj8 != null)
			{
				// not recovered: Unmanaged memory load: [3CD8718]
				object obj9 = 0;
				object obj10 = obj8;
				object obj11 = obj9;
				// not recovered: Unmanaged memory load: [v224 @ X9_v18+128]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v233 @ X8_v50+128]
				bool flag = num2 < 0;
				object obj12 = !flag;
				if (obj12 != null)
				{
					// not recovered: Unmanaged memory load: [v224 @ X9_v18+A8]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v233 @ X8_v50+128]
					object obj13 = num3 + 0;
					// not recovered: Unmanaged memory load: [v301 @ X9_v20-8]
					obj14 = ((0 != (nint)obj11) ? ((object)0) : obj8);
					goto IL_046f;
				}
			}
		}
		obj14 = 0;
		goto IL_046f;
		IL_046f:
		object obj15 = obj;
		// not recovered: Unmanaged memory load: [v258 @ X8_v10+98]
		object obj16 = 0;
		if (status == TaskStatus.RanToCompletion)
		{
			System.__Canon result = ((Task<System.__Canon>)obj16).Result;
			string text = _0024heeIMv._0024GSIWlx(206);
			bool flag2 = (string)(object)result == text;
			object obj17 = obj;
			// not recovered: Unmanaged memory load: [v325 @ X8_v42+98]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [v325 @ X8_v42+98]
			obj16 = 0;
		}
		obj16 = 0;
		object obj19 = obj;
		// not recovered: Method not found @1833880
		object obj20 = obj;
		// not recovered: Unmanaged memory load: [v297 @ X8_v15+98]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v280 @ X9_v4+28]
		if ((nint)0 != 0)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			obj20 = obj;
			// not recovered: Unmanaged memory load: [v297 @ X8_v15+98]
			object obj22 = 0;
			float num4 = realtimeSinceStartup + 1.1146363E+09f;
			double num5 = 1114636288.0;
		}
		// not recovered: Unmanaged memory load: [v272 @ X8_v12+28]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v297 @ X8_v15+98]
			object obj23 = 0;
			// not recovered: Unmanaged memory load: [v310 @ X9_v11+28]
			bool flag3 = (nint)0 == 0;
			object obj24 = !flag3;
			if (obj24 != null)
			{
				return;
			}
		}
		if (status == TaskStatus.RanToCompletion)
		{
			// not recovered: Unmanaged memory load: [v297 @ X8_v15+98]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v322 @ X8_v30+28]
			if ((nint)0 != 0)
			{
				return;
			}
			Task task = Guard.Login();
			object obj26 = obj;
			// not recovered: Unmanaged memory load: [v348 @ X8_v35+98]
			object obj27 = 0;
			// not recovered: Unmanaged memory load: [v348 @ X8_v35+98]
			object obj28 = (nint)0 + (nint)8;
			Task task2 = task;
		}
		else
		{
			float realtimeSinceStartup2 = Time.realtimeSinceStartup;
			object obj29 = obj;
			// not recovered: Unmanaged memory load: [v333 @ X8_v18+98]
			object obj30 = 0;
			float num4 = realtimeSinceStartup2 + 10f;
			string _;
			if (obj14 != null)
			{
				// not recovered: Unmanaged memory load: [v69 @ X22_v2+98]
				_ = (string)0;
			}
			else
			{
				_ = _0024heeIMv._0024GSIWlx(207);
			}
			string text2 = _0024uIEqQZ(_);
			object obj31 = obj;
			// not recovered: Unmanaged memory load: [v385 @ X0_v22+98]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v385 @ X0_v22+98]
			object obj28 = (nint)0 + (nint)56;
			double num5 = 10.0;
			Task task2 = (Task)(object)text2;
		}
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000340")]
	[Address(RVA = "0x1A93A80", Offset = "0x1A8FA80", Length = "0x114")]
	public static void _0024WPzEMS()
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		if (!_0024TuhcKq)
		{
			return;
		}
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X0_v8+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v88 @ X8_v8+2A]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v62 @ X0_v13+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v111 @ X8_v14+28]
			if ((nint)0 != 0)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v113 @ X8_v16+98]
				object obj8 = 0;
				float num = realtimeSinceStartup + 15f;
			}
		}
	}

	[Token(Token = "0x6000341")]
	[Address(RVA = "0x1A932B8", Offset = "0x1A8F2B8", Length = "0x4C8")]
	private static void _0024jTZxIO()
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v56 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v58 @ X8_v4+8]
		AggregateException exception = ((Task)0).Exception;
		Exception ex;
		if (exception != null)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v157 @ X8_v74+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v142 @ X8_v75+8]
			AggregateException exception2 = ((Task)0).Exception;
			nint num = (nint)exception2;
			// not recovered: Indirect call: [v235 @ X8_v76 (Il2CppClass<System.AggregateException>)+1A0] (should have been resolved before IL gen)
			Exception ex2 = default;
			ex = ex2;
		}
		else
		{
			ex = null;
		}
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v236 @ X8_v7+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v144 @ X8_v8+8]
		TaskStatus status = ((Task)0).Status;
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v239 @ X8_v9+98]
		object obj9 = 0;
		int num6 = 0;
		// not recovered: Unmanaged memory load: [v239 @ X8_v9+98]
		object obj10 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v332 @ X0_v62+98]
		object obj12 = 0;
		float num2 = realtimeSinceStartup + 10f;
		ApiException ex3;
		if (ex != null)
		{
			// not recovered: Unmanaged memory load: [3CD8718]
			object obj13 = 0;
			nint num3 = (nint)ex;
			object obj14 = obj13;
			// not recovered: Unmanaged memory load: [v252 @ X9_v14 (Il2CppClass<System.Exception>)+128]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v253 @ X8_v73+128]
			bool flag = num4 < 0;
			object obj15 = !flag;
			if (obj15 != null)
			{
				// not recovered: Unmanaged memory load: [v252 @ X9_v14 (Il2CppClass<System.Exception>)+A8]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v253 @ X8_v73+128]
				object obj16 = num5 + 0;
				// not recovered: Unmanaged memory load: [v279 @ X9_v16-8]
				ex3 = (ApiException)((0 != (nint)obj14) ? null : ex);
				goto IL_04d7;
			}
		}
		ex3 = null;
		goto IL_04d7;
		IL_03e2:
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v409 @ X8_v14+98]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v209 @ X9_v6+10]
		object obj19 = 0;
		int num7 = 0;
		// not recovered: Unmanaged memory load: [v409 @ X8_v14+98]
		object obj20 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v209 @ X9_v6+10]
		if ((nint)0 != 0)
		{
			object obj21 = status - 5;
			bool flag2 = obj21 == null;
			// not recovered: Unmanaged memory load: [v410 @ X19_v3+40]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v410 @ X19_v3+28]
			object obj23 = 0;
			// not recovered: Unmanaged memory load: [v410 @ X19_v3+18]
			object obj24 = 0;
			// not recovered: Indirect jump: v164 @ X3_v2 (should have been resolved before IL gen)
		}
		return;
		IL_04d7:
		if (status == TaskStatus.RanToCompletion)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj25 = 0;
			// not recovered: Unmanaged memory load: [v332 @ X0_v62+98]
			object obj26 = 0;
			// not recovered: Unmanaged memory load: [v332 @ X0_v62+98]
			object obj27 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
			object obj28 = obj;
			// not recovered: Unmanaged memory load: [v372 @ X0_v67+98]
			object obj29 = 0;
			int num8 = 1;
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj30 = 0;
			object obj31 = obj30;
			// not recovered: Unmanaged memory load: [v428 @ X8_v49+98]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [3CD8748]
			object obj33 = 0;
			object obj34 = obj33;
			// not recovered: Unmanaged memory load: [v451 @ X8_v54+98]
			object obj35 = 0;
			// not recovered: Unmanaged memory load: [v452 @ X8_v55+8]
			((RoomManager)obj32)._0024dTyohg((ProductUserId)0);
			_0024OUHOBr();
			object obj36 = obj30;
			// not recovered: Unmanaged memory load: [v482 @ X8_v58+98]
			object obj37 = 0;
			bool flag3 = ((RoomManager)obj37)._0024WGppCI;
			bool flag4 = !flag3;
			string text = null;
			if (!flag4)
			{
				object obj38 = obj30;
				// not recovered: Unmanaged memory load: [v508 @ X8_v62+98]
				object obj39 = 0;
				object obj40 = obj39;
				// not recovered: Unmanaged memory load: [v146 @ X8_v64+A0]
				_0024BqaEbo((string)0);
				text = null;
			}
		}
		else
		{
			string text3;
			if (ex3 != null)
			{
				if (ex3.Blocked)
				{
					_0024GZxftN(ex3.Code);
					goto IL_03e2;
				}
				string text2 = _0024uIEqQZ(ex3.Code);
				text3 = text2;
			}
			else
			{
				string _ = _0024heeIMv._0024GSIWlx(207);
				string text4 = _0024uIEqQZ(_);
				text3 = text4;
			}
			string text5 = _0024heeIMv._0024GSIWlx(208);
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj41 = 0;
			object obj42 = obj41;
			// not recovered: Unmanaged memory load: [v464 @ X0_v25+98]
			object obj43 = 0;
			// not recovered: Unmanaged memory load: [v466 @ X8_v21+10]
			string text = (string)0;
			string text6 = text3;
			// not recovered: Unmanaged memory load: [v466 @ X8_v21+10]
			string text7 = text6 + text5 + (string)0;
			object obj44 = obj;
			// not recovered: Unmanaged memory load: [v494 @ X0_v30+98]
			object obj45 = 0;
			// not recovered: Unmanaged memory load: [v494 @ X0_v30+98]
			object obj46 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
			bool flag5 = ex == null;
			object obj47 = 0;
			if (!flag5)
			{
				bool flag6 = ex3 == null;
				object obj48 = !flag6;
				obj47 = 0;
				if (obj48 == null)
				{
					Debug.LogException(ex);
					obj47 = 0;
				}
			}
		}
		goto IL_03e2;
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0x1A93B94", Offset = "0x1A8FB94", Length = "0x1C8")]
	private static void _0024OUHOBr()
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X9_v1+18]
		if (!(UnityEngine.Object)0)
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v125 @ X8_v7+98]
			object obj6 = 0;
			GameObject gameObject = ((Component)obj6).gameObject;
			// not recovered: Unmanaged memory load: [3CD9500]
			object obj7 = 0;
			// not recovered: Method not found @1E8AC94
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v150 @ X8_v12+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v150 @ X8_v12+98]
			object obj10 = (nint)0 + (nint)24;
			// not recovered: Method not found @1833880
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v142 @ X8_v14+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v154 @ X9_v4+18]
			object obj13 = 0;
			_ = 0;
			// not recovered: Unmanaged memory load: [v142 @ X8_v14+98]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v155 @ X8_v15+18]
			object obj15 = 0;
			object obj16 = obj4;
			// not recovered: Unmanaged memory load: [v165 @ X8_v18+98]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [3CD6048]
			object obj18 = 0;
			object obj19 = default;
			UnityAction call = new UnityAction(obj17, (IntPtr)obj19);
			// not recovered: Unmanaged memory load: [3CD9508]
			obj19 = 0;
			// not recovered: Unmanaged memory load: [v143 @ X8_v16+30]
			((UnityEvent)0).AddListener(call);
		}
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0x1A93DEC", Offset = "0x1A8FDEC", Length = "0x164")]
	private static void _0024GZxftN(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		_ = 0;
		string text = _0024uIEqQZ(_1);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v87 @ X0_v11+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v87 @ X0_v11+98]
		object obj6 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		string text2 = _0024heeIMv._0024GSIWlx(209);
		bool flag = _1 == text2;
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v107 @ X8_v14+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v107 @ X8_v14+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v110 @ X8_v15+29]
		if ((nint)0 != 0)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v127 @ X8_v18+98]
			object obj11 = 0;
			float num = realtimeSinceStartup + 30f;
		}
	}

	[Token(Token = "0x6000344")]
	[Address(RVA = "0x1A93F50", Offset = "0x1A8FF50", Length = "0xCC")]
	public static void _0024ovhaTF(Action<bool> _1)
	{
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X8_v6+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v7+8]
		if ((nint)0 == 0)
		{
			Task task = Guard.Login();
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v89 @ X8_v12+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v89 @ X8_v12+98]
			object obj9 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x1A93D5C", Offset = "0x1A8FD5C", Length = "0x90")]
	public static void _0024BqaEbo(string _1)
	{
		if (_0024TuhcKq)
		{
			EpicRoom.Enter(_1);
		}
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x1A9401C", Offset = "0x1A9001C", Length = "0x88")]
	public static void _0024DgfXEd()
	{
		if (_0024TuhcKq)
		{
			EpicRoom.Leave();
		}
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x1A940A4", Offset = "0x1A900A4", Length = "0x94")]
	public static bool _0024MAfaHi(string _1)
	{
		if (_0024TuhcKq)
		{
			return RpcGuard.Trusted(_1);
		}
		return true;
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x1A93780", Offset = "0x1A8F780", Length = "0x300")]
	private static string _0024uIEqQZ(string _1)
	{
		int _2;
		int _3;
		if (_1 != null)
		{
			if (_1._stringLength <= 7)
			{
				if (_1._stringLength == 3)
				{
					_2 = 216;
					goto IL_0500;
				}
				if (_1._stringLength != 4)
				{
					if (_1._stringLength == 6)
					{
						char c = _1[1];
						int num = c & 0xFFFF;
						if (num != 97)
						{
							if (num != 108)
							{
								if (num == 114)
								{
									string text = _0024heeIMv._0024GSIWlx(207);
									if (_1 == text)
									{
										_3 = 224;
										goto IL_04ee;
									}
								}
							}
							else
							{
								string text2 = _0024heeIMv._0024GSIWlx(210);
								if (_1 == text2)
								{
									_3 = 219;
									goto IL_04ee;
								}
							}
						}
						else
						{
							string text3 = _0024heeIMv._0024GSIWlx(175);
							if (_1 == text3)
							{
								_3 = 217;
								goto IL_04ee;
							}
						}
					}
				}
				else
				{
					string text4 = _0024heeIMv._0024GSIWlx(215);
					if (_1 == text4)
					{
						_3 = 223;
						goto IL_04ee;
					}
				}
			}
			else if (_1._stringLength != 8)
			{
				if (_1._stringLength != 9)
				{
					if (_1._stringLength == 11)
					{
						string text5 = _0024heeIMv._0024GSIWlx(212);
						if (_1 == text5)
						{
							_3 = 220;
							goto IL_04ee;
						}
					}
				}
				else
				{
					string text6 = _0024heeIMv._0024GSIWlx(211);
					if (_1 == text6)
					{
						_3 = 218;
						goto IL_04ee;
					}
				}
			}
			else
			{
				char c2 = _1[0];
				int num2 = c2 & 0xFFFF;
				if (num2 != 111)
				{
					if (num2 == 112)
					{
						_2 = 214;
						goto IL_0500;
					}
					if (num2 == 114)
					{
						string text7 = _0024heeIMv._0024GSIWlx(209);
						if (_1 == text7)
						{
							_3 = 0;
							goto IL_04ee;
						}
					}
				}
				else
				{
					string text8 = _0024heeIMv._0024GSIWlx(213);
					if (_1 == text8)
					{
						_3 = 221;
						goto IL_04ee;
					}
				}
			}
		}
		goto IL_030c;
		IL_04ee:
		return _0024heeIMv._0024GSIWlx(_3);
		IL_0500:
		string text9 = _0024heeIMv._0024GSIWlx(_2);
		if (!(_1 == text9))
		{
			goto IL_030c;
		}
		_3 = 225;
		goto IL_04ee;
		IL_030c:
		_3 = 226;
		goto IL_04ee;
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x1A94138", Offset = "0x1A90138", Length = "0x84")]
	static _0024mgHCdO()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7478]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
		object obj5 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		object obj6 = obj2;
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v5+98]
		object obj8 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
	}
}
