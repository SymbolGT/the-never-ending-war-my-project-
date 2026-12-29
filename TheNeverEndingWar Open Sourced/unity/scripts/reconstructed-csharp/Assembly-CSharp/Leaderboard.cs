using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.Stats;
using PlayEveryWare.EpicOnlineServices;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000079")]
public class Leaderboard : MonoBehaviour
{
	[Token(Token = "0x200007A")]
	public struct _0024YDBuXa
	{
		[Token(Token = "0x40004D9")]
		[FieldOffset(Offset = "0x0")]
		public string _0024wBmMtP;

		[Token(Token = "0x40004DA")]
		[FieldOffset(Offset = "0x8")]
		public ulong _0024bENowp;

		[Token(Token = "0x40004DB")]
		[FieldOffset(Offset = "0x10")]
		public string _0024RKdOvI;

		[Token(Token = "0x40004DC")]
		[FieldOffset(Offset = "0x18")]
		public int _0024dmLyPq;

		[Token(Token = "0x40004DD")]
		[FieldOffset(Offset = "0x1C")]
		public uint _0024VueDdB;
	}

	[Token(Token = "0x40004B6")]
	[FieldOffset(Offset = "0x20")]
	public string statName;

	[Token(Token = "0x40004B7")]
	[FieldOffset(Offset = "0x28")]
	public string boardName;

	[Token(Token = "0x40004B8")]
	[FieldOffset(Offset = "0x30")]
	public int rows;

	[Token(Token = "0x40004B9")]
	[FieldOffset(Offset = "0x34")]
	public float refreshEvery;

	[Token(Token = "0x40004BA")]
	[FieldOffset(Offset = "0x38")]
	public float uploadEvery;

	[Token(Token = "0x40004BB")]
	[FieldOffset(Offset = "0x3C")]
	public float seeRange;

	[Token(Token = "0x40004BC")]
	[FieldOffset(Offset = "0x40")]
	public TextMeshPro title;

	[Token(Token = "0x40004BD")]
	[FieldOffset(Offset = "0x48")]
	public TextMeshPro names;

	[Token(Token = "0x40004BE")]
	[FieldOffset(Offset = "0x50")]
	public TextMeshPro scores;

	[Token(Token = "0x40004BF")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro mine;

	[Token(Token = "0x40004C0")]
	[FieldOffset(Offset = "0x60")]
	public string highlight;

	[Token(Token = "0x40004C1")]
	private static readonly string[] _0024cRfowH;

	[Token(Token = "0x40004C2")]
	private const string _0024OkCbnb = "#7f857f";

	[Token(Token = "0x40004C3")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<_0024YDBuXa> _0024MDJazM;

	[Token(Token = "0x40004C4")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<_0024YDBuXa> _0024wNrfDk;

	[Token(Token = "0x40004C5")]
	[FieldOffset(Offset = "0x78")]
	private readonly StringBuilder _0024ShBhFx;

	[Token(Token = "0x40004C6")]
	[FieldOffset(Offset = "0x80")]
	private readonly StringBuilder _0024xGStaJ;

	[Token(Token = "0x40004C7")]
	[FieldOffset(Offset = "0x88")]
	private uint _0024UUEaux;

	[Token(Token = "0x40004C8")]
	[FieldOffset(Offset = "0x8C")]
	private uint _0024pRzoJU;

	[Token(Token = "0x40004C9")]
	[FieldOffset(Offset = "0x90")]
	private bool _0024aqaPFw;

	[Token(Token = "0x40004CA")]
	[FieldOffset(Offset = "0x91")]
	private bool _0024jsyoPU;

	[Token(Token = "0x40004CB")]
	[FieldOffset(Offset = "0x92")]
	private bool _0024mMddQf;

	[Token(Token = "0x40004CC")]
	[FieldOffset(Offset = "0x94")]
	private int _0024VnTLwJ;

	[Token(Token = "0x40004CD")]
	[FieldOffset(Offset = "0x98")]
	private float _0024NgdwDt;

	[Token(Token = "0x40004CE")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024fxzHjg;

	[Token(Token = "0x40004CF")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024syKsMe;

	[Token(Token = "0x40004D0")]
	[FieldOffset(Offset = "0xA8")]
	private string _0024aNkGNy;

	[Token(Token = "0x40004D1")]
	[FieldOffset(Offset = "0xB0")]
	private readonly List<string> _0024soyYMY;

	[Token(Token = "0x40004D2")]
	[FieldOffset(Offset = "0xB8")]
	private readonly HashSet<string> _0024DWqCwa;

	[Token(Token = "0x40004D3")]
	public static readonly List<_0024YDBuXa> _0024EfDuBD;

	[CompilerGenerated]
	[Token(Token = "0x40004D4")]
	private static int _0024YGPGkk;

	[Token(Token = "0x40004D5")]
	private static float _0024KCzIhQ;

	[Token(Token = "0x40004D6")]
	private static float _0024jwOZWO;

	[Token(Token = "0x40004D7")]
	private static int _0024ysIizl;

	[Token(Token = "0x40004D8")]
	private static readonly Dictionary<ulong, int> _0024DSkUwf;

	[Token(Token = "0x1700007F")]
	public static int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x1A96940", Offset = "0x1A92940", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD9550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x1A96998", Offset = "0x1A92998", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD9550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000080")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x1A969F4", Offset = "0x1A929F4", Length = "0x8C")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD9550]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+14]
			if ((nint)0 > (nint)0)
			{
				float unscaledTime = Time.unscaledTime;
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v59 @ X8_v6+98]
				object obj5 = 0;
				float num = unscaledTime;
				// not recovered: Unmanaged memory load: [v60 @ X8_v7+14]
				float num2 = num - 0f;
				float num3 = num2 - 8f;
				return num3 < 0f;
			}
			return false;
		}
	}

	[Token(Token = "0x17000081")]
	private static ProductUserId _0024RNniif
	{
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x1A96F20", Offset = "0x1A92F20", Length = "0xCC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C08]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj3 = 0;
			bool flag = (UnityEngine.Object)obj3;
			bool flag2 = !flag;
			ProductUserId result = null;
			if (!flag2)
			{
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v84 @ X8_v11+98]
				object obj5 = 0;
				object obj6 = obj5;
				if (obj5 == null)
				{
					return (ProductUserId)(object)new NullReferenceException();
				}
				// not recovered: Unmanaged memory load: [v73 @ X8_v13+90]
				result = (ProductUserId)0;
			}
			return result;
		}
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x1A96A80", Offset = "0x1A92A80", Length = "0x94")]
	public static void _0024EOmVto()
	{
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj = 0;
		float unscaledTime = Time.unscaledTime;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v45 @ X0_v4+98]
		object obj3 = 0;
		float num = unscaledTime;
		// not recovered: Unmanaged memory load: [v47 @ X8_v4+18]
		float num2 = num - 0f;
		if (num2 > 1.1146363E+09f)
		{
			float unscaledTime2 = Time.unscaledTime;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v74 @ X8_v7+98]
			object obj5 = 0;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000366")]
	[Address(RVA = "0x1A96B14", Offset = "0x1A92B14", Length = "0xC0")]
	private static void Clear()
	{
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v94 @ X0_v6+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
		object obj4 = 0;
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
		// not recovered: Unmanaged memory load: [v94 @ X0_v6+98]
		object obj6 = 0;
		// not recovered: Method not found @26BF84C
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v121 @ X8_v8+98]
		object obj8 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v121 @ X8_v8+98]
		object obj9 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v121 @ X8_v8+98]
		object obj10 = 0;
		_ = 3296313344L;
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x1A96BD4", Offset = "0x1A92BD4", Length = "0xA0")]
	public static int _0024jHRuhy(ulong _1)
	{
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+20]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v49 @ X8_v4+20]
			bool flag = ((Dictionary<ulong, int>)0).TryGetValue(_1, out var value);
			bool flag2 = !flag;
			object obj4 = !flag2;
			object obj5 = ~obj4;
			if (obj5 == null)
			{
				return value;
			}
			return -1;
		}
		NullReferenceException ex = new NullReferenceException();
		return (int)ex;
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x1A96C74", Offset = "0x1A92C74", Length = "0x2AC")]
	private unsafe static void _0024lmzpvA()
	{
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v219 @ X8_v18+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v219 @ X8_v18+1C]
		int num = 0;
		// not recovered: Unmanaged memory load: [v219 @ X8_v18+1C]
		object obj5 = (nint)0 + (nint)100;
		// not recovered: Unmanaged memory load: [v327 @ X9_v3+18]
		object obj6 = obj5 - 0;
		bool flag = (nint)obj6 < 0;
		// not recovered: Unmanaged memory load: [v327 @ X9_v3+18]
		object obj7 = obj5 ^ 0;
		object obj8 = obj5 ^ obj6;
		object obj9 = obj7 & obj8;
		bool flag2 = (nint)obj9 < 0;
		bool flag3 = flag == flag2;
		object obj10 = !flag3;
		object obj11;
		if ((int)(~obj10) == 0)
		{
			obj11 = obj5;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v327 @ X9_v3+18]
			obj11 = 0;
		}
		if (num < (nint)obj11)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [3CD9560]
			object obj13 = 0;
			object obj14 = 0;
			object obj15 = 0;
			string text = default;
			object obj21 = default;
			string text4 = default;
			bool flag7;
			do
			{
				// not recovered: Unmanaged memory load: [v219 @ X8_v18+8]
				_0024YDBuXa obj16 = ((List<_0024YDBuXa>)0)[num];
				bool flag4 = obj14 == null;
				object obj17 = !flag4;
				if (obj17 == null)
				{
					obj14 = 1;
				}
				ulong key = _0024CCyOOM._0024qMpZIU(text);
				// not recovered: Unmanaged memory load: [v373 @ stack_-90+10]
				bool flag5 = (nint)0 == 0;
				object obj18 = !flag5;
				if (obj18 == null)
				{
					bool flag6 = obj15 == null;
					object obj19 = !flag6;
					if (obj19 == null)
					{
						obj15 = 1;
					}
					string text2 = _0024yUiyoP._0024YGPGkk(text);
					if (text2 == null)
					{
						string text3 = (string)obj12;
					}
					else
					{
						string text3 = text2;
					}
					object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj21, 16));
					// not recovered: Method not found @1833880
				}
				object obj22 = obj;
				// not recovered: Unmanaged memory load: [v437 @ X8_v24+98]
				object obj23 = 0;
				// not recovered: Unmanaged memory load: [v221 @ X8_v25+8]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v221 @ X8_v25+1C]
				((List<_0024YDBuXa>)num2)[0] = (_0024YDBuXa)(&text4);
				object obj24 = obj;
				// not recovered: Unmanaged memory load: [v451 @ X8_v26+98]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v222 @ X8_v27+20]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [v222 @ X8_v27+1C]
				((Dictionary<ulong, int>)num3)[key] = 0;
				object obj26 = obj;
				// not recovered: Unmanaged memory load: [v456 @ X8_v28+98]
				object obj27 = 0;
				// not recovered: Unmanaged memory load: [v352 @ X9_v9+1C]
				object obj28 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v456 @ X8_v28+98]
				obj3 = 0;
				// not recovered: Unmanaged memory load: [v219 @ X8_v18+1C]
				num = 0;
				// not recovered: Unmanaged memory load: [v219 @ X8_v18+1C]
				flag7 = 0 < (nint)obj11;
				text4 = text;
			}
			while (flag7);
			// not recovered: Unmanaged memory load: [v219 @ X8_v18+8]
			obj4 = 0;
		}
		int num4 = num;
		// not recovered: Unmanaged memory load: [v327 @ X9_v3+18]
		if ((nint)num4 >= (nint)0)
		{
			_ = 0;
			float unscaledTime = Time.unscaledTime;
			object obj29 = obj;
			// not recovered: Unmanaged memory load: [v360 @ X0_v13+98]
			object obj30 = 0;
			// not recovered: Unmanaged memory load: [v360 @ X0_v13+98]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v398 @ X8_v11+10]
			object obj32 = (nint)0 + (nint)1;
			// not recovered: Unmanaged memory load: [v360 @ X0_v13+98]
			object obj33 = 0;
		}
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x1A96FEC", Offset = "0x1A92FEC", Length = "0x224")]
	private void Update()
	{
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj = 0;
		float unscaledTime = Time.unscaledTime;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4+8]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v50 @ X8_v4+1C]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+18]
		if (num < 0)
		{
			_0024lmzpvA();
		}
		ProductUserId productUserId = _0024RNniif;
		bool flag = productUserId != null;
		bool flag2 = !flag;
		Handle handle = null;
		if (!flag2)
		{
			bool flag3 = PlayerStats._0024rBVOZE;
			bool flag4 = !flag3;
			handle = null;
			if (!flag4)
			{
				bool flag5 = (byte)(~(_0024mMddQf ? 1u : 0u)) != 0;
				object obj5 = !flag5;
				handle = null;
				if (obj5 == null)
				{
					bool flag6 = unscaledTime < _0024fxzHjg;
					handle = null;
					if (!flag6)
					{
						PlayerStats.Record record = PlayerStats._0024TuhcKq;
						bool flag7 = PlayerStats._0024CITTpo(record.kills);
						bool flag8 = !flag7;
						handle = null;
						if (!flag8)
						{
							PlayerStats.Record record2 = PlayerStats._0024TuhcKq;
							if (record2.kills == _0024VnTLwJ)
							{
								string text = PlayerStats._0024JjvyOM();
								bool flag9 = _0024aNkGNy != text;
								bool flag10 = !flag9;
								handle = (Handle)(object)text;
								if (flag10)
								{
									goto IL_01f5;
								}
							}
							PlayerStats.Record record3 = PlayerStats._0024TuhcKq;
							_0024siKVqQ(record3.kills);
							handle = (Handle)record3.kills;
						}
					}
				}
				goto IL_01f5;
			}
		}
		goto IL_0380;
		IL_02fe:
		_0024mwaKOV();
		Handle handle2;
		handle = handle2;
		goto IL_0380;
		IL_01f5:
		bool flag11 = (byte)(~(_0024jsyoPU ? 1u : 0u)) != 0;
		object obj6 = !flag11;
		if (obj6 == null)
		{
			if (_0024TuhcKq)
			{
				float num2 = _0024NgdwDt - refreshEvery;
				double num3 = (double)num2 + 5.0;
				if (!((double)unscaledTime < num3))
				{
					_0024mwaKOV();
				}
			}
			bool flag12 = (byte)(~(_0024jsyoPU ? 1u : 0u)) != 0;
			object obj7 = !flag12;
			if (obj7 == null && !(unscaledTime < _0024NgdwDt))
			{
				bool flag13 = _0024yZAruT();
				bool flag14 = !flag13;
				handle2 = handle;
				if (!flag14)
				{
					goto IL_02fe;
				}
				// not recovered: Unmanaged memory load: [3CD4C08]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v346 @ X8_v16+98]
				object obj10 = 0;
				bool flag15 = ((RoomManager)obj10)._0024jOehAC;
				bool flag16 = !flag15;
				handle = null;
				if (!flag16)
				{
					float num4 = _0024NgdwDt + 1.1255153E+09f;
					bool flag17 = !(unscaledTime < num4);
					handle2 = null;
					handle = null;
					if (flag17)
					{
						goto IL_02fe;
					}
				}
			}
		}
		goto IL_0380;
		IL_0380:
		if (!(unscaledTime < _0024syKsMe))
		{
			float num5 = unscaledTime + 1f;
			_0024syKsMe = num5;
			if (_0024yZAruT())
			{
				_0024czrLOB();
			}
		}
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x1A97798", Offset = "0x1A93798", Length = "0x100")]
	private bool _0024yZAruT()
	{
		Camera main = Camera.main;
		if ((bool)main)
		{
			if ((object)main != null)
			{
				Transform transform = main.transform;
				if ((object)transform != null)
				{
					Vector3 position = transform.position;
					if ((object)this != null)
					{
						Transform transform2 = base.transform;
						if ((object)transform2 != null)
						{
							Vector3 position2 = transform2.position;
							object obj2 = default;
							object obj = obj2 - obj2;
							object obj4 = default;
							object obj3 = obj4 - obj4;
							object obj6 = default;
							object obj5 = obj6 - obj6;
							object obj7 = obj * obj;
							object obj8 = obj3 * obj3;
							object obj9 = obj7 + obj8;
							object obj10 = obj5 * obj5;
							object obj11 = obj10 + obj9;
							float num = seeRange * seeRange;
							float num2 = (float)obj11 - num;
							return num2 < 0f;
						}
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
		return false;
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x1A97210", Offset = "0x1A93210", Length = "0x318")]
	private unsafe void _0024siKVqQ(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD9570]
		object obj = 0;
		object obj2 = new object();
		Handle handle;
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			float unscaledTime = Time.unscaledTime;
			float num = unscaledTime + uploadEvery;
			_0024fxzHjg = num;
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				EOSManager.EOSSingleton instance2 = EOSManager.Instance;
				if (instance2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD8890]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v260 @ X0_v55+98]
					object obj6 = 0;
					// not recovered: Unmanaged memory load: [v127 @ X8_v27+38]
					bool flag = (Handle)0 != null;
					bool flag2 = !flag;
					handle = null;
					if (!flag2)
					{
						// not recovered: Unmanaged memory load: [v127 @ X8_v27+38]
						if ((nint)0 == 0)
						{
							goto IL_02ee;
						}
						// not recovered: Unmanaged memory load: [v127 @ X8_v27+38]
						StatsInterface statsInterface = ((PlatformInterface)0).GetStatsInterface();
						handle = statsInterface;
					}
					goto IL_0138;
				}
			}
			else
			{
				bool flag3 = (Handle)(object)instance != null;
				bool flag4 = !flag3;
				object obj7 = !flag4;
				handle = null;
				if (obj7 == null)
				{
					goto IL_0138;
				}
			}
		}
		goto IL_02ee;
		IL_02ee:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
		IL_0138:
		bool flag5 = handle == null;
		bool flag6 = !flag5;
		object obj8 = !flag6;
		if (obj8 != null)
		{
			return;
		}
		_0024mMddQf = true;
		string text = PlayerStats._0024JjvyOM();
		object obj9 = obj2 + 32;
		obj9 = text;
		// not recovered: Method not found @1833880
		ProductUserId productUserId = _0024RNniif;
		// not recovered: Method not found @1833880
		ProductUserId productUserId2 = _0024RNniif;
		IngestStatOptions ingestStatOptions = default;
		object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref ingestStatOptions, 16));
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9578]
		object obj11 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Utf8String utf8String = statName;
		// not recovered: Method not found @1833880
		object obj12 = default;
		if (obj12 != null)
		{
			object obj13 = obj12 + 32;
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @1833880
			object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref ingestStatOptions, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9580]
			object obj16 = 0;
			object obj17 = default;
			OnIngestStatCompleteCallback completionDelegate = new OnIngestStatCompleteCallback(obj2, (IntPtr)obj17);
			// not recovered: Unmanaged memory load: [3CD9588]
			obj17 = 0;
			if ((object)handle != null)
			{
				IngestStatOptions options = default;
				((StatsInterface)handle).IngestStat(ref options, (object)null, completionDelegate);
				return;
			}
		}
		goto IL_02ee;
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x1A97528", Offset = "0x1A93528", Length = "0x270")]
	private unsafe void _0024mwaKOV()
	{
		// not recovered: Unmanaged memory load: [3CD9590]
		object obj = 0;
		object obj2 = new object();
		object obj3 = obj2 + 16;
		obj3 = this;
		// not recovered: Method not found @1833880
		float unscaledTime = Time.unscaledTime;
		float num = unscaledTime + refreshEvery;
		_0024NgdwDt = num;
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		LeaderboardsInterface leaderboardsInterface;
		if (instance != null)
		{
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v193 @ X0_v41+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v99 @ X8_v20+38]
			bool flag = (Handle)0 != null;
			bool flag2 = !flag;
			object obj7 = 0;
			leaderboardsInterface = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v99 @ X8_v20+38]
				LeaderboardsInterface leaderboardsInterface2 = ((PlatformInterface)0).GetLeaderboardsInterface();
				obj7 = 0;
				leaderboardsInterface = leaderboardsInterface2;
			}
		}
		else
		{
			bool flag3 = (Handle)(object)instance != null;
			bool flag4 = !flag3;
			object obj8 = !flag4;
			object obj7 = 0;
			leaderboardsInterface = null;
			if (obj8 != null)
			{
				throw new NullReferenceException();
			}
		}
		object obj9 = obj2 + 24;
		obj9 = leaderboardsInterface;
		// not recovered: Method not found @1833880
		bool flag5 = (Handle)obj9 == null;
		bool flag6 = !flag5;
		object obj10 = !flag6;
		if (obj10 == null)
		{
			_0024jsyoPU = true;
			Utf8String utf8String = boardName;
			// not recovered: Method not found @1833880
			ProductUserId productUserId = _0024RNniif;
			QueryLeaderboardRanksOptions queryLeaderboardRanksOptions = default;
			object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryLeaderboardRanksOptions, 8));
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9598]
			object obj12 = 0;
			object obj13 = default;
			OnQueryLeaderboardRanksCompleteCallback completionDelegate = new OnQueryLeaderboardRanksCompleteCallback(obj2, (IntPtr)obj13);
			// not recovered: Unmanaged memory load: [3CD95A0]
			obj13 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3 (System.Object)+18]
			QueryLeaderboardRanksOptions options = default;
			((LeaderboardsInterface)0).QueryLeaderboardRanks(ref options, null, completionDelegate);
		}
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x1A97E98", Offset = "0x1A93E98", Length = "0x54C")]
	private unsafe void _0024XVeSJA(LeaderboardsInterface _1)
	{
		List<_0024YDBuXa> list = _0024MDJazM;
		_0024pRzoJU = 0u;
		bool flag = _0024MDJazM == null;
		CopyLeaderboardRecordByIndexOptions options = (CopyLeaderboardRecordByIndexOptions)0;
		GetLeaderboardRecordCountOptions options2 = (GetLeaderboardRecordCountOptions)0;
		List<_0024YDBuXa>.Enumerator enumerator = (List<_0024YDBuXa>.Enumerator)0;
		Utf8String utf8String2 = default;
		Utf8String utf8String = utf8String2;
		List<_0024YDBuXa>.Enumerator enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
		LeaderboardRecord? leaderboardRecord = (LeaderboardRecord?)(object)0;
		Handle handle = _1;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		UnityEngine.Object obj = (UnityEngine.Object)66646016;
		bool flag3;
		bool flag2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v55 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			num = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+1C]
			object obj2 = (nint)0 + (nint)1;
			_ = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			if ((nint)0 >= (nint)1)
			{
				// not recovered: Unmanaged memory load: [v55 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v55 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
				Array.Clear((Array)num2, 0, 0);
				int num3 = 0;
			}
			// not recovered: Unmanaged memory load: [3CD47C0]
			object obj3 = 0;
			_0024UUEaux = 0u;
			// not recovered: Unmanaged memory load: [3CD94E8]
			uint num4 = 0u;
			object obj4 = obj3;
			uint value = ((uint*)(int)num4)->m_value;
			// not recovered: Unmanaged memory load: [v404 @ X0_v35+DC]
			flag2 = false;
			// not recovered: Unmanaged memory load: [v405 @ X8_v15 (System.UInt32)+98]
			object obj5 = 0;
			obj = (UnityEngine.Object)obj5;
			// not recovered: Unmanaged memory load: [3CD9550]
			flag3 = false;
			if (!(UnityEngine.Object)obj5)
			{
				goto IL_0204;
			}
			uint value2 = ((uint*)(int)num4)->m_value;
			// not recovered: Unmanaged memory load: [v554 @ X8_v47 (System.UInt32)+98]
			object obj6 = 0;
			bool flag4 = obj6 == null;
			options = (CopyLeaderboardRecordByIndexOptions)0;
			options2 = (GetLeaderboardRecordCountOptions)0;
			enumerator = (List<_0024YDBuXa>.Enumerator)0;
			utf8String = utf8String2;
			enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
			leaderboardRecord = (LeaderboardRecord?)(object)0;
			handle = null;
			if (!flag4)
			{
				if (!((SessionRules)obj6)._0024yOjqiO)
				{
					goto IL_0204;
				}
				bool value3 = ((bool*)(flag3 ? 1 : 0))->m_value;
				// not recovered: Unmanaged memory load: [v718 @ X0_v91 (System.Boolean)+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v626 @ X8_v50+8]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v626 @ X8_v50+8]
				bool flag5 = (nint)0 == 0;
				options = (CopyLeaderboardRecordByIndexOptions)0;
				options2 = (GetLeaderboardRecordCountOptions)0;
				enumerator = (List<_0024YDBuXa>.Enumerator)0;
				utf8String = utf8String2;
				enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
				leaderboardRecord = (LeaderboardRecord?)(object)0;
				handle = null;
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v311 @ X8_v51+18]
					num = 0;
					// not recovered: Unmanaged memory load: [v311 @ X8_v51+1C]
					flag2 = (byte)((nuint)0u + (nuint)1u) != 0;
					_ = 0;
					// not recovered: Unmanaged memory load: [v311 @ X8_v51+18]
					bool flag6 = (nint)0 < (nint)1;
					handle = null;
					if (!flag6)
					{
						// not recovered: Unmanaged memory load: [v311 @ X8_v51+10]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v311 @ X8_v51+18]
						Array.Clear((Array)num5, 0, 0);
						value3 = ((bool*)(flag3 ? 1 : 0))->m_value;
						int num3 = 0;
						handle = null;
					}
					// not recovered: Unmanaged memory load: [v718 @ X0_v91 (System.Boolean)+98]
					object obj9 = 0;
					// not recovered: Unmanaged memory load: [v312 @ X8_v52+20]
					bool flag7 = (byte)(~(nuint)0u) != 0;
					options = (CopyLeaderboardRecordByIndexOptions)0;
					options2 = (GetLeaderboardRecordCountOptions)0;
					enumerator = (List<_0024YDBuXa>.Enumerator)0;
					utf8String = utf8String2;
					enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
					leaderboardRecord = (LeaderboardRecord?)(object)0;
					if (!flag7)
					{
						// not recovered: Method not found @26BF84C
						bool value4 = ((bool*)(flag3 ? 1 : 0))->m_value;
						// not recovered: Unmanaged memory load: [v731 @ X8_v53 (System.Boolean)+98]
						object obj10 = 0;
						_ = 0;
						flag3 = true;
						goto IL_0f10;
					}
				}
			}
		}
		goto IL_0bb9;
		IL_0bd5:
		// not recovered: Method not found @186C100
		uint num6;
		uint num7 = default;
		OutOfMemoryException ex;
		if ((nint)handle == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			utf8String = (Utf8String)1;
			num6 = num7;
		}
		else
		{
			bool flag8 = (nint)handle != 1;
			OutOfMemoryException ex2 = default;
			ex = ex2;
			if (flag8)
			{
				goto IL_10c0;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			num6 = (uint)(int)obj11;
			// not recovered: Method not found @3AE3D80
			num7 = (uint)(int)obj11;
		}
		// not recovered: Method not found @277284C
		bool flag9 = num6 == 0;
		handle = null;
		IndexOutOfRangeException ex4 = default;
		IndexOutOfRangeException ex3 = ex4;
		if (flag9)
		{
			goto IL_0b0d;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		handle = null;
		ex = ex5;
		goto IL_10c0;
		IL_0f10:
		// not recovered: Unmanaged memory load: [3CD4A78]
		obj = (UnityEngine.Object)0;
		ProductUserId productUserId = _0024RNniif;
		string text = default;
		if (productUserId != null)
		{
			ProductUserId productUserId2 = _0024RNniif;
			bool flag10 = (object)productUserId2 == null;
			options = (CopyLeaderboardRecordByIndexOptions)0;
			options2 = (GetLeaderboardRecordCountOptions)0;
			enumerator = (List<_0024YDBuXa>.Enumerator)0;
			utf8String = utf8String2;
			enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
			leaderboardRecord = (LeaderboardRecord?)(object)0;
			handle = null;
			num = 0;
			if (flag10)
			{
				goto IL_0bb9;
			}
			nint num8 = (nint)productUserId2;
			// not recovered: Unmanaged memory load: [v762 @ X8_v30 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160]
			flag2 = false;
			// not recovered: Unmanaged memory load: [v762 @ X8_v30 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+168]
			handle = (Handle)0;
			// not recovered: Indirect call: [v762 @ X8_v30 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			string text2 = default;
			text = text2;
		}
		else
		{
			text = (string)(object)obj;
			handle = null;
		}
		bool flag11 = (object)_1 == null;
		options = (CopyLeaderboardRecordByIndexOptions)0;
		options2 = (GetLeaderboardRecordCountOptions)0;
		enumerator = (List<_0024YDBuXa>.Enumerator)0;
		utf8String = utf8String2;
		enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
		leaderboardRecord = (LeaderboardRecord?)(object)0;
		num = 0;
		if (!flag11)
		{
			uint leaderboardRecordCount = _1.GetLeaderboardRecordCount(ref options2);
			bool flag12 = leaderboardRecordCount == 0;
			options = (CopyLeaderboardRecordByIndexOptions)0;
			leaderboardRecord = (LeaderboardRecord?)(object)0;
			handle = (Handle)(&options2);
			num = 0;
			if (flag12)
			{
				goto IL_0689;
			}
			bool flag14 = default;
			bool flag13 = flag14;
			uint num10 = default;
			uint num9 = num10;
			string text4 = default;
			string text3 = text4;
			options = (CopyLeaderboardRecordByIndexOptions)0;
			object obj12 = 0;
			CopyLeaderboardRecordByIndexOptions copyLeaderboardRecordByIndexOptions = (CopyLeaderboardRecordByIndexOptions)0;
			bool flag15 = flag2;
			IntPtr intPtr2 = default;
			string text7 = default;
			int num14 = default;
			while (true)
			{
				Result result = _1.CopyLeaderboardRecordByIndex(ref options, out var outLeaderboardRecord);
				bool flag16 = result == Result.Success;
				object obj13 = !flag16;
				leaderboardRecord = outLeaderboardRecord;
				int num3 = 0;
				handle = (Handle)(&options);
				num = (int)(&outLeaderboardRecord);
				string text5;
				nint num12;
				CopyLeaderboardRecordByIndexOptions copyLeaderboardRecordByIndexOptions2;
				nint num11;
				if (obj13 == null)
				{
					bool flag17 = (LeaderboardRecord)outLeaderboardRecord == (LeaderboardRecord)(object)0;
					leaderboardRecord = outLeaderboardRecord;
					num3 = 0;
					handle = (Handle)(&options);
					num = (int)(&outLeaderboardRecord);
					if (!flag17)
					{
						LeaderboardRecord value5 = leaderboardRecord.Value;
						if ((Handle)(object)ex4 != null)
						{
							bool flag18 = ex4 == null;
							flag14 = flag13;
							num10 = num9;
							text4 = text3;
							options = copyLeaderboardRecordByIndexOptions;
							options2 = (GetLeaderboardRecordCountOptions)0;
							enumerator = (List<_0024YDBuXa>.Enumerator)0;
							utf8String = utf8String2;
							enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
							copyLeaderboardRecordByIndexOptions2 = copyLeaderboardRecordByIndexOptions;
							num3 = 0;
							handle = null;
							flag2 = flag15;
							num = 0;
							if (flag18)
							{
								break;
							}
							num11 = (nint)ex4;
							// not recovered: Unmanaged memory load: [v307 @ X8_v33 (Il2CppClass<Epic.OnlineServices.Handle>)+160]
							flag2 = false;
							// not recovered: Indirect call: [v307 @ X8_v33 (Il2CppClass<Epic.OnlineServices.Handle>)+160] (should have been resolved before IL gen)
							bool flag19 = obj12 == null;
							object obj14 = !flag19;
							text5 = (string)(nint)intPtr2;
							if (obj14 == null)
							{
								num12 = intPtr2;
								// not recovered: Unmanaged memory load: [v307 @ X8_v33 (Il2CppClass<Epic.OnlineServices.Handle>)+160]
								flag15 = false;
								goto IL_051c;
							}
						}
						else
						{
							num12 = (nint)obj;
							bool flag20 = obj12 == null;
							object obj15 = !flag20;
							text5 = (string)(object)obj;
							flag2 = flag15;
							num11 = (nint)(&ex4);
							if (obj15 == null)
							{
								goto IL_051c;
							}
						}
						goto IL_0fb2;
					}
				}
				goto IL_0624;
				IL_0fb2:
				string text6;
				if (utf8String2 != null)
				{
					bool flag21 = (object)utf8String2 == null;
					flag14 = flag13;
					num10 = num9;
					text4 = text3;
					options = copyLeaderboardRecordByIndexOptions;
					options2 = (GetLeaderboardRecordCountOptions)0;
					enumerator = (List<_0024YDBuXa>.Enumerator)0;
					utf8String = utf8String2;
					enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
					copyLeaderboardRecordByIndexOptions2 = copyLeaderboardRecordByIndexOptions;
					num3 = 0;
					handle = null;
					num = 0;
					if (flag21)
					{
						break;
					}
					nint num13 = (nint)utf8String2;
					// not recovered: Unmanaged memory load: [v878 @ X8_v35 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160]
					flag2 = false;
					// not recovered: Indirect call: [v878 @ X8_v35 (Il2CppClass<Epic.OnlineServices.Utf8String>)+160] (should have been resolved before IL gen)
					text6 = text7;
				}
				else
				{
					text6 = (string)(object)obj;
				}
				_0024Hzlctm(text5, text6, num14, num7, text, flag3);
				flag13 = flag3;
				num9 = num7;
				text3 = text;
				num3 = num14;
				handle = (Handle)(object)text5;
				flag15 = flag2;
				num = (int)text6;
				goto IL_0624;
				IL_0624:
				copyLeaderboardRecordByIndexOptions2 = (CopyLeaderboardRecordByIndexOptions)(copyLeaderboardRecordByIndexOptions + 1);
				bool flag22 = (object)leaderboardRecordCount != (object)copyLeaderboardRecordByIndexOptions2;
				flag14 = flag13;
				num10 = num9;
				text4 = text3;
				options = copyLeaderboardRecordByIndexOptions;
				flag2 = flag15;
				options = copyLeaderboardRecordByIndexOptions;
				copyLeaderboardRecordByIndexOptions = copyLeaderboardRecordByIndexOptions2;
				if (flag22)
				{
					continue;
				}
				goto IL_0689;
				IL_051c:
				// not recovered: Unmanaged memory load: [3CD87A0]
				object obj16 = 0;
				object obj17 = obj16;
				// not recovered: Unmanaged memory load: [v860 @ X0_v75+DC]
				num11 = 0;
				text5 = (string)num12;
				obj12 = 1;
				flag2 = flag15;
				goto IL_0fb2;
			}
		}
		goto IL_0bb9;
		IL_0b0d:
		bool flag23 = (object)utf8String == null;
		object obj18 = !flag23;
		if (obj18 == null)
		{
			_0024yUiyoP._0024EfDuBD(_0024soyYMY);
			string _2 = PlayerStats._0024JjvyOM();
			_0024yUiyoP._0024aNkGNy(text, _2);
			_0024URpIDE();
			return;
		}
		goto IL_0bd5;
		IL_0689:
		List<_0024YDBuXa> list2 = _0024MDJazM;
		bool flag24 = _0024MDJazM == null;
		options2 = (GetLeaderboardRecordCountOptions)0;
		enumerator = (List<_0024YDBuXa>.Enumerator)0;
		utf8String = utf8String2;
		enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
		List<_0024YDBuXa>.Enumerator enumerator4 = default;
		LeaderboardRecord? leaderboardRecord3 = default;
		LeaderboardRecord? leaderboardRecord2;
		Utf8String utf8String3;
		if (!flag24)
		{
			_0024syKsMe = 0f;
			// not recovered: Unmanaged memory load: [v308 @ X8_v20 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			bool flag25 = (nint)0 < (nint)0;
			// not recovered: Unmanaged memory load: [v308 @ X8_v20 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			bool flag26 = (nint)0 == 0;
			// not recovered: Unmanaged memory load: [v308 @ X8_v20 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			nint num15 = 0;
			// not recovered: Unmanaged memory load: [v308 @ X8_v20 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			object obj19 = num15 ^ 0;
			// not recovered: Unmanaged memory load: [v308 @ X8_v20 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			object obj20 = 0 & obj19;
			bool flag27 = (nint)obj20 < 0;
			List<string> list3 = _0024soyYMY;
			bool flag28 = flag25 == flag27;
			object obj21 = !flag26;
			bool flag29 = (byte)((flag28 & obj21) ? 1 : 0) != 0;
			_0024aqaPFw = flag29;
			bool flag30 = _0024soyYMY == null;
			options2 = (GetLeaderboardRecordCountOptions)0;
			enumerator = (List<_0024YDBuXa>.Enumerator)0;
			utf8String = utf8String2;
			enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
			flag2 = flag29;
			if (!flag30)
			{
				num = list3._size;
				flag2 = (byte)(list3._version + 1) != 0;
				list3._size = 0;
				list3._version = (flag2 ? 1 : 0);
				if (list3._size >= 1)
				{
					Array.Clear(list3._items, 0, list3._size);
					int num3 = 0;
					handle = null;
				}
				bool flag31 = _0024MDJazM == null;
				options2 = (GetLeaderboardRecordCountOptions)0;
				enumerator = (List<_0024YDBuXa>.Enumerator)0;
				utf8String = utf8String2;
				enumerator2 = (List<_0024YDBuXa>.Enumerator)0;
				if (!flag31)
				{
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj22 = 0;
					// not recovered: Unmanaged memory load: [3CD9568]
					flag3 = false;
					List<_0024YDBuXa>.Enumerator enumerator3 = _0024MDJazM.GetEnumerator();
					while (enumerator.MoveNext())
					{
						List<System.__Canon> list4 = (List<System.__Canon>)(object)_0024soyYMY;
						bool flag32 = _0024soyYMY == null;
						handle = null;
						if (!flag32)
						{
							System.__Canon[] items = list4._items;
							flag2 = (byte)(int)obj22 != 0;
							int version = list4._version + 1;
							list4._version = version;
							bool flag33 = list4._items == null;
							handle = (Handle)(object)utf8String2;
							if (!flag33)
							{
								version = list4._size;
								bool flag34 = list4._size < items.Length;
								object obj23 = !flag34;
								if (obj23 == null)
								{
									int size = list4._size + 1;
									list4._size = size;
									flag2 = (byte)items.Length != 0;
									bool flag35 = list4._size < items.Length;
									object obj24 = !flag35;
									options2 = (GetLeaderboardRecordCountOptions)0;
									enumerator = enumerator4;
									utf8String = null;
									num7 = 0u;
									leaderboardRecord2 = leaderboardRecord3;
									utf8String3 = utf8String2;
									enumerator2 = enumerator4;
									ex4 = (IndexOutOfRangeException)(&enumerator);
									handle = (Handle)(object)utf8String2;
									if (obj24 == null)
									{
										object obj25 = list4._items + list4._size;
										object obj26 = obj25 + 32;
										obj26 = utf8String2;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_0bc7;
								}
								// not recovered: Unmanaged memory load: [v797 @ X9_v22 (System.Boolean)+38]
								object obj27 = 0;
								// not recovered: Unmanaged memory load: [v836 @ X8_v28+58]
								num = 0;
								((List<System.__Canon>)(object)_0024soyYMY).AddWithResize((System.__Canon)(object)utf8String2);
								continue;
							}
						}
						goto IL_0b6c;
					}
					// not recovered: Method not found @277284C
					options2 = (GetLeaderboardRecordCountOptions)0;
					enumerator = enumerator4;
					utf8String = null;
					num7 = 0u;
					leaderboardRecord2 = leaderboardRecord3;
					utf8String3 = utf8String2;
					enumerator2 = enumerator4;
					ex4 = (IndexOutOfRangeException)(&enumerator);
					handle = null;
					ex3 = (IndexOutOfRangeException)(&enumerator);
					goto IL_0b0d;
				}
			}
		}
		goto IL_0bb9;
		IL_0bb9:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0bc7;
		IL_0204:
		flag3 = false;
		goto IL_0f10;
		IL_0b6c:
		NullReferenceException ex7 = new NullReferenceException();
		options2 = (GetLeaderboardRecordCountOptions)0;
		enumerator = enumerator4;
		utf8String = null;
		num7 = 0u;
		leaderboardRecord2 = leaderboardRecord3;
		utf8String3 = utf8String2;
		enumerator2 = enumerator4;
		ex4 = (IndexOutOfRangeException)(&enumerator);
		goto IL_0bb9;
		IL_10c0:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0bc7:
		ex3 = new IndexOutOfRangeException();
		goto IL_0bd5;
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x1A983E4", Offset = "0x1A943E4", Length = "0x354")]
	private unsafe void _0024Hzlctm(string _1, string _2, int _3, uint _4, string _5, bool _6)
	{
		string text = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref text, 16));
		bool flag = !_6;
		text = null;
		string text2 = null;
		if (flag)
		{
			goto IL_01eb;
		}
		string text4 = default;
		if (_1 != null)
		{
			bool flag2 = _1._stringLength < 1;
			text = null;
			text2 = null;
			if (flag2)
			{
				goto IL_01eb;
			}
			// not recovered: Unmanaged memory load: [3CD9550]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v333 @ X0_v37+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v260 @ X8_v33+8]
			List<_0024YDBuXa> list = (List<_0024YDBuXa>)0;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v260 @ X8_v33+8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+1C]
				object obj6 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
					nint num = 0;
					// not recovered: Unmanaged memory load: [v261 @ X8_v34+18]
					bool flag3 = num < 0;
					object obj7 = !flag3;
					if (obj7 == null)
					{
						// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						object obj8 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						nint num2 = 0;
						// not recovered: Unmanaged memory load: [v261 @ X8_v34+18]
						bool flag4 = num2 < 0;
						object obj9 = !flag4;
						if (obj9 != null)
						{
							goto IL_05b9;
						}
						// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v162 @ X26_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						object obj10 = num3 + 0;
						object obj11 = obj10 + 32;
						// not recovered: Method not found @1833880
						text = _1;
						string text3 = _2;
						text2 = _1;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v260 @ X8_v33+8]
						((List<_0024YDBuXa>)0).AddWithResize((_0024YDBuXa)(&text4));
						text = _1;
						text4 = _1;
						string text3 = _2;
						text2 = _1;
					}
					goto IL_01eb;
				}
			}
		}
		goto IL_05ab;
		IL_01eb:
		if (PlayerStats._0024CITTpo(_3))
		{
			if (_1 == _5)
			{
				uint num4 = _4 - _0024pRzoJU;
				bool flag5 = (int)_4 < (int)num4;
				object obj12 = !flag5;
				object obj13 = _4 - num4;
				bool flag6 = obj13 == null;
				object obj14 = !flag6;
				object obj15 = obj12 & obj14;
				object obj16 = ~obj15;
				if (obj16 != null)
				{
					num4 = 1u;
				}
				_0024UUEaux = num4;
			}
			List<_0024YDBuXa> list2 = _0024MDJazM;
			if (_0024MDJazM != null)
			{
				// not recovered: Unmanaged memory load: [v265 @ X8_v10 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
				if ((nint)0 >= (nint)rows)
				{
					return;
				}
				bool flag7 = _0024asCRaI._0024VcNCjz(_1);
				bool flag8 = !flag7;
				object obj17 = !flag8;
				if (obj17 != null)
				{
					return;
				}
				bool flag9 = Shield._0024iIFfCF(_1);
				bool flag10 = !flag9;
				object obj18 = !flag10;
				if (obj18 != null)
				{
					return;
				}
				List<_0024YDBuXa> list3 = _0024MDJazM;
				// not recovered: Method not found @1833880
				bool flag11 = _1 == _5;
				object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref text, 16));
				bool flag12 = !flag11;
				object obj20 = !flag12;
				object obj21 = ~obj20;
				object obj22 = ((obj21 != null) ? obj19 : ((object)16));
				string text6;
				if (flag11)
				{
					string text5 = PlayerStats._0024JjvyOM();
					object obj23 = 0;
					text6 = text5;
				}
				else
				{
					string text7 = _0024yUiyoP._0024DSkUwf(_1, _2);
					object obj23 = 0;
					text6 = text7;
					obj = obj22;
				}
				obj = text6;
				// not recovered: Method not found @1833880
				if (_0024MDJazM != null && _0024MDJazM != null)
				{
					// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
					object obj24 = 0;
					// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+1C]
					object obj25 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						nint num5 = 0;
						// not recovered: Unmanaged memory load: [v264 @ X8_v20+18]
						bool flag13 = num5 < 0;
						object obj26 = !flag13;
						if (obj26 == null)
						{
							// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
							object obj27 = (nint)0 + (nint)1;
							// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
							nint num6 = 0;
							// not recovered: Unmanaged memory load: [v264 @ X8_v20+18]
							bool flag14 = num6 < 0;
							object obj28 = !flag14;
							if (obj28 == null)
							{
								// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
								nint num7 = 0;
								// not recovered: Unmanaged memory load: [v256 @ X25_v6 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
								object obj29 = num7 + 0;
								object obj30 = obj29 + 32;
								_ = 0;
								// not recovered: Method not found @1833880
								return;
							}
							goto IL_05b9;
						}
						_0024MDJazM.AddWithResize((_0024YDBuXa)(&text4));
						return;
					}
				}
			}
			goto IL_05ab;
		}
		uint num8 = _0024pRzoJU + 1;
		_0024pRzoJU = num8;
		return;
		IL_05ab:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05b9;
		IL_05b9:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x1A98738", Offset = "0x1A94738", Length = "0x468")]
	private unsafe void _0024URpIDE()
	{
		// not recovered: Unmanaged memory load: [3CD95F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD8778]
		ConnectInterface connectInterface = (ConnectInterface)0;
		object obj2 = new object();
		EOSManager.EOSSingleton instance = EOSManager.Instance;
		QueryProductUserIdMappingsOptions queryProductUserIdMappingsOptions2;
		System.__Canon _Canon;
		System.__Canon _Canon2 = default;
		List<System.__Canon>.Enumerator enumerator;
		ConnectInterface connectInterface3;
		ConnectInterface connectInterface2;
		List<System.__Canon> list;
		QueryProductUserIdMappingsOptions queryProductUserIdMappingsOptions;
		if (instance != null)
		{
			EOSManager.EOSSingleton instance2 = EOSManager.Instance;
			bool flag = instance2 == null;
			queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
			queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
			_Canon = _Canon2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			connectInterface2 = null;
			list = (List<System.__Canon>)66646016;
			if (!flag)
			{
				ConnectInterface eOSConnectInterface = instance2.GetEOSConnectInterface();
				bool flag2 = obj2 == null;
				object obj3 = !flag2;
				connectInterface3 = eOSConnectInterface;
				if (obj3 != null)
				{
					goto IL_0177;
				}
				queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
				queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
				_Canon = _Canon2;
				enumerator = (List<System.__Canon>.Enumerator)0;
				connectInterface2 = eOSConnectInterface;
				list = (List<System.__Canon>)66646016;
			}
		}
		else
		{
			bool flag3 = obj2 == null;
			connectInterface3 = null;
			queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
			queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
			_Canon = _Canon2;
			enumerator = (List<System.__Canon>.Enumerator)0;
			connectInterface2 = null;
			list = (List<System.__Canon>)66646016;
			if (!flag3)
			{
				goto IL_0177;
			}
		}
		goto IL_080a;
		IL_0835:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		object obj4;
		object obj5 = default;
		IndexOutOfRangeException ex2;
		if ((nint)connectInterface2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon = (System.__Canon)1;
			obj4 = obj5;
		}
		else
		{
			bool flag4 = (nint)connectInterface2 != 1;
			ex2 = ex;
			if (flag4)
			{
				goto IL_09eb;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj4 = obj6;
			// not recovered: Method not found @3AE3D80
			obj5 = obj6;
		}
		// not recovered: Method not found @277284C
		bool flag5 = obj4 == null;
		connectInterface2 = null;
		NullReferenceException ex4 = default;
		NullReferenceException ex3 = ex4;
		if (flag5)
		{
			goto IL_0625;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		connectInterface2 = null;
		ex2 = (IndexOutOfRangeException)(object)ex5;
		goto IL_09eb;
		IL_080a:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0818;
		IL_09eb:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0177:
		object obj7 = obj2 + 24;
		obj7 = connectInterface3;
		// not recovered: Method not found @1833880
		bool flag6 = (Handle)obj7 == null;
		bool flag7 = !flag6;
		object obj8 = !flag7;
		if (obj8 != null)
		{
			return;
		}
		ProductUserId productUserId = _0024RNniif;
		bool flag8 = productUserId == null;
		bool flag9 = !flag8;
		object obj9 = !flag9;
		if (obj9 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD8930]
		object obj10 = 0;
		List<System.__Canon> list2 = new List<System.__Canon>();
		connectInterface = (ConnectInterface)(obj2 + 16);
		connectInterface = (ConnectInterface)(object)list2;
		// not recovered: Method not found @1833880
		bool flag10 = _0024soyYMY == null;
		queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
		queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
		_Canon = _Canon2;
		enumerator = (List<System.__Canon>.Enumerator)0;
		nint num = 0;
		connectInterface2 = (ConnectInterface)(object)list2;
		list = list2;
		if (!flag10)
		{
			List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024soyYMY).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD7D38]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [3CD8940]
			object obj12 = 0;
			object obj13 = 0;
			System.__Canon[] array = (System.__Canon[])(&enumerator);
			num = 0;
			list = list2;
			List<System.__Canon>.Enumerator enumerator3 = default;
			List<System.__Canon>.Enumerator enumerator4;
			while (enumerator.MoveNext())
			{
				if (_Canon2 != null)
				{
					// not recovered: Unmanaged memory load: [v176 @ stack_-B0 (System.__Canon)+10]
					if ((nint)0 < (nint)1)
					{
						continue;
					}
					if (_0024DWqCwa != null)
					{
						num = (nint)obj11;
						if (!((HashSet<System.__Canon>)(object)_0024DWqCwa).Add(_Canon2))
						{
							continue;
						}
						list = (List<System.__Canon>)(object)connectInterface;
						bool flag11 = obj13 == null;
						object obj14 = !flag11;
						if (obj14 == null)
						{
							obj13 = 1;
						}
						Utf8String productUserIdString = (string)(object)_Canon2;
						ProductUserId productUserId2 = ProductUserId.FromString(productUserIdString);
						bool flag12 = list == null;
						queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
						queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
						_Canon = null;
						obj5 = 0;
						enumerator = enumerator3;
						enumerator4 = enumerator3;
						ex4 = (NullReferenceException)(&enumerator);
						connectInterface2 = (ConnectInterface)(object)productUserId2;
						if (!flag12)
						{
							System.__Canon[] items = list._items;
							array = (System.__Canon[])obj12;
							int version = list._version + 1;
							list._version = version;
							bool flag13 = list._items == null;
							queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
							queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
							_Canon = null;
							obj5 = 0;
							enumerator = enumerator3;
							enumerator4 = enumerator3;
							ex4 = (NullReferenceException)(&enumerator);
							connectInterface2 = (ConnectInterface)(object)productUserId2;
							if (!flag13)
							{
								version = list._size;
								bool flag14 = list._size < items.Length;
								object obj15 = !flag14;
								if (obj15 == null)
								{
									int size = list._size + 1;
									list._size = size;
									array = (System.__Canon[])items.Length;
									bool flag15 = list._size < items.Length;
									object obj16 = !flag15;
									queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
									queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
									_Canon = null;
									obj5 = 0;
									enumerator = enumerator3;
									enumerator4 = enumerator3;
									ex4 = (NullReferenceException)(&enumerator);
									connectInterface2 = (ConnectInterface)(object)productUserId2;
									if (obj16 == null)
									{
										object obj17 = list._items + list._size;
										object obj18 = obj17 + 32;
										obj18 = productUserId2;
										// not recovered: Method not found @1833880
										continue;
									}
									goto IL_0835;
								}
								System.__Canon _Canon3 = array[3];
								// not recovered: Unmanaged memory load: [v659 @ X8_v36 (System.__Canon)+58]
								num = 0;
								list.AddWithResize((System.__Canon)(object)productUserId2);
								continue;
							}
						}
						goto IL_0818;
					}
				}
				else
				{
					NullReferenceException ex7 = new NullReferenceException();
				}
				NullReferenceException ex8 = new NullReferenceException();
				queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
				queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
				_Canon = null;
				obj5 = 0;
				enumerator = enumerator3;
				enumerator4 = enumerator3;
				ex4 = (NullReferenceException)(&enumerator);
				connectInterface2 = null;
				goto IL_080a;
			}
			// not recovered: Method not found @277284C
			queryProductUserIdMappingsOptions = (QueryProductUserIdMappingsOptions)0;
			queryProductUserIdMappingsOptions2 = (QueryProductUserIdMappingsOptions)0;
			_Canon = null;
			obj5 = 0;
			enumerator = enumerator3;
			enumerator4 = enumerator3;
			ex4 = (NullReferenceException)(&enumerator);
			connectInterface2 = null;
			ex3 = (NullReferenceException)(&enumerator);
			goto IL_0625;
		}
		goto IL_080a;
		IL_0625:
		bool flag16 = _Canon == null;
		object obj19 = !flag16;
		if (obj19 == null)
		{
			nint num2 = (nint)connectInterface;
			if ((object)connectInterface != null)
			{
				// not recovered: Unmanaged memory load: [v243 @ X8_v14 (Il2CppClass<Epic.OnlineServices.Connect.ConnectInterface>)+18]
				if ((nint)0 == 0)
				{
					return;
				}
				ProductUserId productUserId3 = _0024RNniif;
				// not recovered: Method not found @1833880
				bool flag17 = (object)connectInterface == null;
				connectInterface2 = (ConnectInterface)(object)productUserId3;
				if (!flag17)
				{
					System.__Canon[] array2 = ((List<System.__Canon>)(object)connectInterface).ToArray();
					object obj20 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref queryProductUserIdMappingsOptions2, 16));
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD9608]
					object obj21 = 0;
					// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Object)+18]
					connectInterface = (ConnectInterface)0;
					object obj22 = default;
					OnQueryProductUserIdMappingsCallback completionDelegate = new OnQueryProductUserIdMappingsCallback(obj2, (IntPtr)obj22);
					// not recovered: Unmanaged memory load: [3CD9610]
					obj22 = 0;
					num = (nint)obj22;
					// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Object)+18]
					bool flag18 = (nint)0 == 0;
					queryProductUserIdMappingsOptions = queryProductUserIdMappingsOptions2;
					List<System.__Canon>.Enumerator enumerator4 = (List<System.__Canon>.Enumerator)queryProductUserIdMappingsOptions2;
					connectInterface2 = (ConnectInterface)obj2;
					if (!flag18)
					{
						// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Object)+18]
						((ConnectInterface)0).QueryProductUserIdMappings(ref queryProductUserIdMappingsOptions, null, completionDelegate);
						return;
					}
				}
			}
			goto IL_080a;
		}
		goto IL_0826;
		IL_0818:
		ex3 = new NullReferenceException();
		goto IL_0826;
		IL_0826:
		// not recovered: Method not found @186C100
		goto IL_0835;
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x1A98BA8", Offset = "0x1A94BA8", Length = "0x6F8")]
	private unsafe void _0024ycTrhY()
	{
		List<_0024YDBuXa> list = _0024wNrfDk;
		bool flag = _0024wNrfDk == null;
		object obj = 0;
		object obj2;
		bool flag2;
		object obj7 = default;
		object obj12;
		string text3;
		object obj21;
		object obj23 = default;
		nint num9;
		int num10;
		string text2;
		nint num3;
		int num;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v48 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			num = 0;
			// not recovered: Unmanaged memory load: [3CD4A78]
			obj2 = 0;
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v48 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+1C]
			object obj4 = (nint)0 + (nint)1;
			_ = 0;
			// not recovered: Unmanaged memory load: [v48 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
			flag2 = (nint)0 < (nint)1;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [v48 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v48 @ X8_v3 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
				Array.Clear((Array)num2, 0, 0);
				object obj5 = 0;
			}
			List<_0024YDBuXa> list2 = _0024wNrfDk;
			// not recovered: Method not found @1833880
			string text = PlayerStats._0024JjvyOM();
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 16));
			// not recovered: Method not found @1833880
			object obj8 = obj3;
			// not recovered: Unmanaged memory load: [v492 @ X0_v25+98]
			object obj9 = 0;
			if ((bool)(UnityEngine.Object)obj9)
			{
				object obj10 = obj3;
				// not recovered: Unmanaged memory load: [v205 @ X0_v115+98]
				object obj11 = 0;
				bool flag3 = obj11 == null;
				obj = 0;
				num3 = unchecked((nint)null);
				if (flag3)
				{
					goto IL_0eb8;
				}
			}
			bool flag4 = _0024wNrfDk == null;
			obj = 0;
			num3 = unchecked((nint)null);
			if (!flag4)
			{
				// not recovered: Unmanaged memory load: [3CD95F0]
				obj12 = 0;
				// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+1C]
				object obj14 = (nint)0 + (nint)1;
				object obj15 = obj12;
				// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
				bool flag5 = (nint)0 == 0;
				text2 = text;
				obj = obj2;
				num3 = unchecked((nint)null);
				if (!flag5)
				{
					// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
					nint num4 = 0;
					// not recovered: Unmanaged memory load: [v218 @ X8_v14+18]
					bool flag6 = num4 < 0;
					object obj16 = !flag6;
					// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v218 @ X8_v14+18]
					object obj17 = num5 - 0;
					bool flag7 = obj17 == null;
					if (obj16 == null)
					{
						// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						object obj18 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						nint num6 = 0;
						// not recovered: Unmanaged memory load: [v218 @ X8_v14+18]
						bool flag8 = num6 < 0;
						obj16 = !flag8;
						// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						nint num7 = 0;
						// not recovered: Unmanaged memory load: [v218 @ X8_v14+18]
						obj17 = num7 - 0;
						flag7 = obj17 == null;
						text2 = text;
						obj = obj2;
						num3 = unchecked((nint)null);
						if (obj16 != null)
						{
							goto IL_0bc2;
						}
						// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
						nint num8 = 0;
						// not recovered: Unmanaged memory load: [v225 @ X20_v9 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						object obj19 = num8 + 0;
						object obj20 = obj19 + 32;
						// not recovered: Method not found @1833880
						text3 = text;
						obj21 = obj2;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v197 @ X9_v9+38]
						object obj22 = 0;
						// not recovered: Unmanaged memory load: [v616 @ X8_v69+58]
						num = 0;
						_0024wNrfDk.AddWithResize((_0024YDBuXa)(&obj23));
						obj23 = obj2;
						text3 = text;
						obj21 = obj2;
					}
					// not recovered: Unmanaged memory load: [3CD4C58]
					object obj24 = 0;
					object obj25 = obj24;
					// not recovered: Unmanaged memory load: [v711 @ X0_v63+98]
					object obj26 = 0;
					UnityEngine.Object obj27 = (UnityEngine.Object)obj26;
					bool flag9 = (UnityEngine.Object)obj26;
					bool flag10 = !flag9;
					num9 = unchecked((nint)null);
					num10 = num;
					if (flag10)
					{
						goto IL_0db1;
					}
					bool flag11 = obj26 == null;
					text2 = text3;
					obj = obj21;
					num3 = unchecked((nint)null);
					if (!flag11)
					{
						// not recovered: Unmanaged memory load: [v226 @ X20_v21 (UnityEngine.Object)+50]
						object obj28 = 0;
						// not recovered: Unmanaged memory load: [v226 @ X20_v21 (UnityEngine.Object)+50]
						bool flag12 = (nint)0 == 0;
						text2 = text3;
						obj = obj21;
						num3 = unchecked((nint)null);
						if (!flag12)
						{
							object obj29 = obj28;
							// not recovered: Unmanaged memory load: [3CD5130]
							object obj30 = 0;
							// not recovered: Unmanaged memory load: [v821 @ X8_v42+126]
							object obj31 = 0;
							// not recovered: Unmanaged memory load: [v821 @ X8_v42+126]
							if ((nint)0 == 0)
							{
								goto IL_04d6;
							}
							// not recovered: Unmanaged memory load: [v821 @ X8_v42+90]
							object obj32 = (nint)0 + (nint)8;
							bool flag13 = flag2;
							while (true)
							{
								// not recovered: Unmanaged memory load: [v923 @ X10_v47-8]
								bool flag14 = 0 < (nint)obj30;
								obj16 = !flag14;
								// not recovered: Unmanaged memory load: [v923 @ X10_v47-8]
								obj17 = 0 - obj30;
								// not recovered: Unmanaged memory load: [v923 @ X10_v47-8]
								if (0 == (nint)obj30)
								{
									break;
								}
								obj31--;
								bool flag15 = (nint)obj31 < 1;
								obj16 = !flag15;
								obj17 = obj31 - 1;
								flag7 = obj17 == null;
								obj30 = obj32 + 16;
								flag2 = (nint)obj31 != 1;
								obj32 = obj30;
								flag13 = flag2;
								if (flag2)
								{
									continue;
								}
								goto IL_04d6;
							}
							object obj33 = obj29 + obj32;
							object obj34 = obj33 + 304;
							obj30 = obj32;
							flag2 = flag13;
							goto IL_0fd7;
						}
					}
				}
			}
		}
		goto IL_0eb8;
		IL_0b72:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0b80;
		IL_0fd7:
		// not recovered: Unmanaged memory load: [v969 @ X0_v66+8]
		num3 = 0;
		// not recovered: Indirect call: [v969 @ X0_v66] (should have been resolved before IL gen)
		object obj35 = default;
		if (obj35 == null)
		{
			goto IL_0b56;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		object obj36 = 0;
		// not recovered: Unmanaged memory load: [3CD5138]
		object obj37 = 0;
		object obj38 = (nint)(&obj7) | (nint)8;
		text2 = text3;
		obj = obj21;
		obj7 = obj2;
		int num11 = num;
		object obj39 = obj35;
		UnityEngine.Object obj45 = default;
		object obj57 = default;
		object obj58 = default;
		object obj59 = default;
		OutOfMemoryException ex2 = default;
		object obj60 = default;
		while (true)
		{
			object obj40 = obj39;
			// not recovered: Unmanaged memory load: [v1058 @ X8_v53+126]
			object obj41 = 0;
			// not recovered: Unmanaged memory load: [v1058 @ X8_v53+126]
			if ((nint)0 == 0)
			{
				goto IL_0624;
			}
			// not recovered: Unmanaged memory load: [v1058 @ X8_v53+90]
			object obj42 = (nint)0 + (nint)8;
			bool flag16 = flag2;
			object obj30;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1186 @ X10_v42-8]
				bool flag17 = 0 < (nint)obj36;
				object obj16 = !flag17;
				// not recovered: Unmanaged memory load: [v1186 @ X10_v42-8]
				object obj17 = 0 - obj36;
				// not recovered: Unmanaged memory load: [v1186 @ X10_v42-8]
				if (0 == (nint)obj36)
				{
					break;
				}
				obj41--;
				bool flag18 = (nint)obj41 < 1;
				obj16 = !flag18;
				obj17 = obj41 - 1;
				bool flag7 = obj17 == null;
				obj30 = obj42 + 16;
				flag2 = (nint)obj41 != 1;
				obj42 = obj30;
				flag16 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_0624;
			}
			object obj43 = obj40 + obj42;
			object obj44 = obj43 + 304;
			obj30 = obj42;
			flag2 = flag16;
			num = num11;
			goto IL_106e;
			IL_1129:
			// not recovered: Indirect call: [v1320 @ X0_v83] (should have been resolved before IL gen)
			bool flag19 = obj45;
			bool flag20 = !flag19;
			_0024YDBuXa obj46 = (_0024YDBuXa)0;
			if (!flag20)
			{
				bool flag21 = (object)obj45 == null;
				text3 = text2;
				obj21 = obj;
				num3 = unchecked((nint)null);
				if (flag21)
				{
					goto IL_0b80;
				}
				// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+B8]
				bool flag22 = (nint)0 == 0;
				obj46 = (_0024YDBuXa)0;
				if (!flag22)
				{
					List<_0024YDBuXa> list3 = _0024wNrfDk;
					_ = 0;
					_ = 0;
					obj38 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+28]
					num3 = 0;
					object obj47 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 16));
					// not recovered: Method not found @1833880
					bool flag23 = _0024wNrfDk == null;
					text3 = text2;
					obj21 = obj;
					if (!flag23)
					{
						// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
						object obj48 = 0;
						// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+1C]
						object obj49 = (nint)0 + (nint)1;
						object obj50 = obj12;
						// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
						bool flag24 = (nint)0 == 0;
						// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+28]
						text3 = (string)0;
						obj21 = obj2;
						if (!flag24)
						{
							// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
							obj30 = 0;
							// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
							nint num12 = 0;
							// not recovered: Unmanaged memory load: [v1181 @ X8_v62+18]
							bool flag25 = num12 < 0;
							object obj16 = !flag25;
							// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
							nint num13 = 0;
							// not recovered: Unmanaged memory load: [v1181 @ X8_v62+18]
							object obj17 = num13 - 0;
							bool flag7 = obj17 == null;
							if (obj16 == null)
							{
								// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
								object obj51 = (nint)0 + (nint)1;
								// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
								nint num14 = 0;
								// not recovered: Unmanaged memory load: [v1181 @ X8_v62+18]
								bool flag26 = num14 < 0;
								obj16 = !flag26;
								// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
								nint num15 = 0;
								// not recovered: Unmanaged memory load: [v1181 @ X8_v62+18]
								obj17 = num15 - 0;
								flag7 = obj17 == null;
								// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+28]
								text3 = (string)0;
								obj21 = obj2;
								if (obj16 != null)
								{
									goto IL_0b8e;
								}
								// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+10]
								nint num16 = 0;
								// not recovered: Unmanaged memory load: [v1183 @ X20_v33 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
								object obj52 = num16 + 0;
								// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+28]
								_ = 0;
								object obj53 = obj52 + 32;
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+28]
								text2 = (string)0;
								obj = obj2;
								obj46 = (_0024YDBuXa)0;
							}
							else
							{
								// not recovered: Unmanaged memory load: [v1171 @ X9_v39+38]
								object obj54 = 0;
								// not recovered: Unmanaged memory load: [v1348 @ X8_v63+58]
								num = 0;
								_0024wNrfDk.AddWithResize((_0024YDBuXa)(&obj23));
								obj23 = obj2;
								// not recovered: Unmanaged memory load: [v1324 @ X0_v85 (UnityEngine.Object)+28]
								text2 = (string)0;
								obj = obj2;
								obj46 = (_0024YDBuXa)(&obj23);
							}
							goto IL_0b06;
						}
					}
					goto IL_0b72;
				}
			}
			goto IL_0b06;
			IL_0b06:
			bool flag27 = obj35 == null;
			object obj55 = !flag27;
			text3 = text2;
			obj21 = obj;
			num3 = (nint)obj46;
			num11 = num;
			obj39 = obj35;
			if (obj55 != null)
			{
				continue;
			}
			goto IL_0b56;
			IL_0789:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_1129;
			IL_0624:
			// not recovered: Method not found @186D9C8
			num = 0;
			goto IL_106e;
			IL_106e:
			// not recovered: Unmanaged memory load: [v1246 @ X0_v80+8]
			num3 = 0;
			// not recovered: Indirect call: [v1246 @ X0_v80] (should have been resolved before IL gen)
			object obj56 = obj57 & 1;
			bool flag28 = obj56 == null;
			obj58 = (object)(&obj59);
			ex2 = null;
			obj60 = 0;
			if (flag28)
			{
				break;
			}
			bool flag29 = obj35 == null;
			text3 = text2;
			obj21 = obj;
			if (flag29)
			{
				goto IL_0b64;
			}
			object obj61 = obj35;
			// not recovered: Unmanaged memory load: [v1262 @ X8_v56+126]
			object obj62 = 0;
			// not recovered: Unmanaged memory load: [v1262 @ X8_v56+126]
			if ((nint)0 == 0)
			{
				goto IL_0789;
			}
			// not recovered: Unmanaged memory load: [v1262 @ X8_v56+90]
			object obj63 = (nint)0 + (nint)8;
			bool flag30 = flag2;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1296 @ X10_v37-8]
				bool flag31 = 0 < (nint)obj37;
				object obj16 = !flag31;
				// not recovered: Unmanaged memory load: [v1296 @ X10_v37-8]
				object obj17 = 0 - obj37;
				// not recovered: Unmanaged memory load: [v1296 @ X10_v37-8]
				if (0 == (nint)obj37)
				{
					break;
				}
				obj62--;
				bool flag32 = (nint)obj62 < 1;
				obj16 = !flag32;
				obj17 = obj62 - 1;
				bool flag7 = obj17 == null;
				obj30 = obj63 + 16;
				flag2 = (nint)obj62 != 1;
				obj63 = obj30;
				flag30 = flag2;
				if (flag2)
				{
					continue;
				}
				goto IL_0789;
			}
			object obj64 = obj61 + obj63;
			object obj65 = obj64 + 304;
			obj30 = obj63;
			flag2 = flag30;
			goto IL_1129;
		}
		goto IL_0c60;
		IL_04d6:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_0fd7;
		IL_0b8e:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		obj58 = (object)(&obj59);
		ex2 = null;
		obj60 = 0;
		text2 = text3;
		obj = obj21;
		goto IL_0bc2;
		IL_0c60:
		object obj66 = obj58;
		if (obj58 == null)
		{
			goto IL_11c6;
		}
		object obj67 = obj66;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj68 = 0;
		// not recovered: Unmanaged memory load: [v796 @ X8_v29+126]
		object obj69 = 0;
		// not recovered: Unmanaged memory load: [v796 @ X8_v29+126]
		if ((nint)0 == 0)
		{
			goto IL_0d29;
		}
		// not recovered: Unmanaged memory load: [v796 @ X8_v29+90]
		object obj70 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v902 @ X10_v17-8]
			if (0 == (nint)obj68)
			{
				break;
			}
			obj69--;
			obj70 += 16;
			if ((nint)obj69 != 1)
			{
				continue;
			}
			goto IL_0d29;
		}
		object obj71 = obj67 + obj70;
		object obj72 = obj71 + 304;
		goto IL_1212;
		IL_0ec6:
		OutOfMemoryException ex4 = new OutOfMemoryException();
		goto IL_0ed4;
		IL_0eb8:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0ec6;
		IL_0b56:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0b64;
		IL_0ed4:
		// not recovered: Method not found @186C100
		IndexOutOfRangeException ex8 = default;
		IndexOutOfRangeException ex7 = ex8;
		goto IL_11a3;
		IL_0db1:
		// not recovered: Unmanaged memory load: [3CD9630]
		object obj73 = 0;
		object obj74 = obj73;
		// not recovered: Unmanaged memory load: [v789 @ X0_v32+98]
		object obj75 = 0;
		// not recovered: Unmanaged memory load: [v791 @ X8_v17+8]
		Comparison<_0024YDBuXa> comparison = (Comparison<_0024YDBuXa>)0;
		// not recovered: Unmanaged memory load: [v791 @ X8_v17+8]
		bool flag33 = (nint)0 == 0;
		object obj76 = !flag33;
		if (obj76 == null)
		{
			// not recovered: Unmanaged memory load: [3CD9618]
			object obj77 = 0;
			object obj78 = default;
			Comparison<_0024YDBuXa> comparison2 = new Comparison<_0024YDBuXa>(obj75, (IntPtr)obj78);
			// not recovered: Unmanaged memory load: [3CD9628]
			obj78 = 0;
			object obj79 = obj73;
			// not recovered: Unmanaged memory load: [v943 @ X8_v23+98]
			object obj80 = 0;
			// not recovered: Unmanaged memory load: [v943 @ X8_v23+98]
			object obj81 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			object obj5 = 0;
			num9 = (nint)comparison2;
			num10 = (int)obj78;
			comparison = comparison2;
		}
		bool flag34 = _0024wNrfDk == null;
		text2 = text3;
		obj = obj21;
		num3 = num9;
		num = num10;
		if (!flag34)
		{
			_0024wNrfDk.Sort(comparison);
			return;
		}
		goto IL_0eb8;
		IL_0b80:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0b8e;
		IL_0bc2:
		IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
		if (num3 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj60 = 1;
		}
		else
		{
			bool flag35 = num3 != 1;
			ex7 = ex10;
			if (flag35)
			{
				goto IL_11a3;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj82 = default;
			ex2 = (OutOfMemoryException)obj82;
		}
		goto IL_0c60;
		IL_11c6:
		bool flag36 = ex2 == null;
		object obj83 = !flag36;
		if (obj83 != null)
		{
			goto IL_0ec6;
		}
		bool flag37 = obj60 == null;
		object obj84 = !flag37;
		text3 = text2;
		obj21 = obj;
		num9 = num3;
		num10 = num;
		ex4 = ex2;
		if (obj84 == null)
		{
			goto IL_0db1;
		}
		goto IL_0ed4;
		IL_1212:
		// not recovered: Unmanaged memory load: [v949 @ X0_v44+8]
		num3 = 0;
		// not recovered: Indirect call: [v949 @ X0_v44] (should have been resolved before IL gen)
		goto IL_11c6;
		IL_0d29:
		// not recovered: Method not found @186D9C8
		num = 0;
		goto IL_1212;
		IL_0b64:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0b72;
		IL_11a3:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x1A97898", Offset = "0x1A93898", Length = "0x5F0")]
	private unsafe void _0024czrLOB()
	{
		// not recovered: Unmanaged memory load: [3CD9550]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj2 = 0;
		ProductUserId productUserId = _0024RNniif;
		string text;
		if (productUserId != null)
		{
			ProductUserId productUserId2 = _0024RNniif;
			if ((object)productUserId2 == null)
			{
				goto IL_0a55;
			}
			nint num = (nint)productUserId2;
			// not recovered: Indirect call: [v102 @ X8_v81 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			string text2 = default;
			text = text2;
		}
		else
		{
			text = (string)obj2;
		}
		bool flag;
		if (~(_0024aqaPFw ? 1u : 0u) == 0)
		{
			flag = true;
		}
		else
		{
			_0024ycTrhY();
			flag = _0024aqaPFw;
		}
		if (!flag)
		{
			object obj3 = 112;
		}
		else
		{
			object obj3 = 104;
		}
		Leaderboard leaderboard;
		if (_0024ShBhFx != null)
		{
			// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
			List<_0024YDBuXa> list = (List<_0024YDBuXa>)0;
			_0024ShBhFx.Length = 0;
			if (_0024xGStaJ != null)
			{
				_0024xGStaJ.Length = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
				if ((nint)0 != 0)
				{
					int num2 = rows;
					int num3 = rows;
					// not recovered: Unmanaged memory load: [v251 @ X21_v7 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
					object obj4 = (nint)num3 - (nint)0;
					bool flag2 = (nint)obj4 < 0;
					int num4 = rows;
					// not recovered: Unmanaged memory load: [v251 @ X21_v7 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
					int num5 = (int)((nint)num4 ^ (nint)0);
					int num6 = rows ^ obj4;
					int num7 = num5 & num6;
					bool flag3 = num7 < 0;
					bool flag4 = flag2 == flag3;
					object obj5 = !flag4;
					object obj6 = ~obj5;
					if (obj6 != null)
					{
						// not recovered: Unmanaged memory load: [v251 @ X21_v7 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						num2 = 0;
					}
					bool flag5 = num2 < 1;
					object obj7 = 0;
					leaderboard = this;
					if (flag5)
					{
						goto IL_07af;
					}
					object obj8 = 0;
					object obj10 = default;
					object obj9 = obj10;
					object obj11 = 0;
					object obj12 = 32;
					int num8 = 0;
					Leaderboard leaderboard2 = this;
					string text3 = default;
					string text4 = default;
					string _ = default;
					string text7 = default;
					object obj32 = default;
					while (true)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
						_0024YDBuXa obj13 = ((List<_0024YDBuXa>)0)[num8];
						bool flag6 = text3 == text;
						bool flag7 = !flag6;
						object obj14 = !flag7;
						string value;
						object value2;
						object obj16;
						if (obj14 == null)
						{
							// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
							_0024YDBuXa obj15 = ((List<_0024YDBuXa>)0)[num8];
							if (!(text4 == (string)obj2))
							{
								value = (string)obj2;
								// not recovered: Unmanaged memory load: [3CD4B90]
								value2 = 0;
								obj16 = 1;
								goto IL_0ae0;
							}
						}
						// not recovered: Unmanaged memory load: [3CD95E8]
						object obj17 = 0;
						// not recovered: Unmanaged memory load: [3CD62F0]
						object obj18 = 0;
						string text5 = (string)obj17 + leaderboard2.highlight + (string)obj18;
						// not recovered: Unmanaged memory load: [3CD95D0]
						value2 = 0;
						obj16 = 0;
						value = text5;
						obj9 = 0;
						goto IL_0ae0;
						IL_0ae0:
						if (leaderboard2._0024ShBhFx == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD95E8]
						object value3 = 0;
						StringBuilder stringBuilder = leaderboard2._0024ShBhFx.Append((string)value3);
						object obj19 = obj;
						// not recovered: Unmanaged memory load: [v641 @ X8_v36+98]
						object obj20 = 0;
						object obj21 = obj20;
						if (obj20 == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD95E0]
						object value4 = 0;
						int num9 = num8;
						// not recovered: Unmanaged memory load: [v351 @ X8_v38+18]
						if ((nint)num9 < (nint)0)
						{
							int num10 = num8;
							// not recovered: Unmanaged memory load: [v351 @ X8_v38+18]
							bool flag8 = (nint)num10 < (nint)0;
							object obj22 = !flag8;
							if (obj22 != null)
							{
								goto IL_0a63;
							}
							value4 = obj20 + obj12;
						}
						if (stringBuilder == null)
						{
							break;
						}
						StringBuilder stringBuilder2 = stringBuilder.Append((string)value4);
						if (stringBuilder2 == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD62F0]
						object value5 = 0;
						StringBuilder stringBuilder3 = stringBuilder2.Append((string)value5);
						if (stringBuilder3 == null)
						{
							break;
						}
						int num11 = num8 + 1;
						StringBuilder stringBuilder4 = stringBuilder3.Append(num11);
						if (stringBuilder4 == null)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [3CD95A8]
						object value6 = 0;
						StringBuilder stringBuilder5 = stringBuilder4.Append((string)value6);
						if (stringBuilder5 == null)
						{
							break;
						}
						StringBuilder stringBuilder6 = stringBuilder5.Append(value);
						string value7;
						if (obj16 != null)
						{
							// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
							_0024YDBuXa obj23 = ((List<_0024YDBuXa>)0)[num8];
							// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
							_0024YDBuXa obj24 = ((List<_0024YDBuXa>)0)[num8];
							bool flag9 = obj11 == null;
							object obj25 = !flag9;
							if (obj25 == null)
							{
								obj11 = 1;
							}
							string text6 = _0024yUiyoP._0024DSkUwf(_, text7);
							value7 = text6;
							leaderboard2 = this;
						}
						else
						{
							// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
							_0024YDBuXa obj26 = ((List<_0024YDBuXa>)0)[num8];
							value7 = text7;
						}
						if (stringBuilder6 == null)
						{
							break;
						}
						StringBuilder stringBuilder7 = stringBuilder6.Append(value7);
						if (stringBuilder7 == null)
						{
							break;
						}
						StringBuilder stringBuilder8 = stringBuilder7.Append((string)value2);
						if (leaderboard2._0024xGStaJ == null)
						{
							break;
						}
						StringBuilder stringBuilder9 = leaderboard2._0024xGStaJ.Append(value);
						// not recovered: Unmanaged memory load: [this @ X0 (Leaderboard)+v350 @ X8_v8]
						_0024YDBuXa obj27 = ((List<_0024YDBuXa>)0)[num8];
						// not recovered: Unmanaged memory load: [3CD95C0]
						object obj28 = 0;
						int num12 = (int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 24));
						string value8 = ((int*)num12)->ToString((string)obj28);
						if (stringBuilder9 == null)
						{
							break;
						}
						StringBuilder stringBuilder10 = stringBuilder9.Append(value8);
						if (stringBuilder10 == null)
						{
							break;
						}
						StringBuilder stringBuilder11 = stringBuilder10.Append((string)value2);
						int num13 = leaderboard2.rows;
						obj12 += 8;
						int num14 = leaderboard2.rows;
						// not recovered: Unmanaged memory load: [v251 @ X21_v7 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						object obj29 = (nint)num14 - (nint)0;
						bool flag10 = (nint)obj29 < 0;
						int num15 = leaderboard2.rows;
						// not recovered: Unmanaged memory load: [v251 @ X21_v7 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
						int num16 = (int)((nint)num15 ^ (nint)0);
						int num17 = leaderboard2.rows ^ obj29;
						int num18 = num16 & num17;
						bool flag11 = num18 < 0;
						bool flag12 = flag10 == flag11;
						object obj30 = !flag12;
						object obj31 = ~obj30;
						if (obj31 != null)
						{
							// not recovered: Unmanaged memory load: [v251 @ X21_v7 (System.Collections.Generic.List`1<Leaderboard+$YDBuXa>)+18]
							num13 = 0;
						}
						bool flag13 = num11 < num13;
						obj7 = obj32;
						leaderboard = leaderboard2;
						obj8 = obj32;
						num8 = num11;
						if (flag13)
						{
							continue;
						}
						goto IL_07af;
					}
				}
			}
		}
		goto IL_0a55;
		IL_0a55:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0a63;
		IL_07af:
		TextMeshPro textMeshPro = leaderboard.title;
		if ((object)leaderboard.title != null)
		{
			// not recovered: Unmanaged memory load: [3CD95B8]
			object obj33 = 0;
			nint num19 = (nint)textMeshPro;
			if (leaderboard._0024aqaPFw)
			{
				// not recovered: Unmanaged memory load: [3CD95C8]
				obj33 = 0;
			}
			// not recovered: Indirect call: [v265 @ X9_v6 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			StringBuilder stringBuilder12 = leaderboard._0024ShBhFx;
			if (leaderboard._0024ShBhFx != null)
			{
				nint num20 = (nint)stringBuilder12;
				TextMeshPro textMeshPro2 = leaderboard.names;
				// not recovered: Indirect call: [v357 @ X8_v16 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
				if ((object)leaderboard.names != null)
				{
					nint num21 = (nint)textMeshPro2;
					// not recovered: Indirect call: [v358 @ X8_v17 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
					StringBuilder stringBuilder13 = leaderboard._0024xGStaJ;
					if (leaderboard._0024xGStaJ != null)
					{
						nint num22 = (nint)stringBuilder13;
						TextMeshPro textMeshPro3 = leaderboard.scores;
						// not recovered: Indirect call: [v359 @ X8_v18 (Il2CppClass<System.Text.StringBuilder>)+160] (should have been resolved before IL gen)
						if ((object)leaderboard.scores != null)
						{
							nint num23 = (nint)textMeshPro3;
							// not recovered: Indirect call: [v360 @ X8_v19 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
							PlayerStats.Record record = PlayerStats._0024TuhcKq;
							if (record != null)
							{
								// not recovered: Unmanaged memory load: [3CD95D8]
								object obj34 = 0;
								// not recovered: Unmanaged memory load: [3CD6EF0]
								object obj35 = 0;
								// not recovered: Unmanaged memory load: [3CD95C0]
								object obj36 = 0;
								int num24 = record + 24;
								string text8 = ((int*)num24)->ToString((string)obj36);
								string text9 = (string)obj34 + text8 + (string)obj35;
								bool flag14 = (byte)(~(leaderboard._0024aqaPFw ? 1u : 0u)) != 0;
								object obj37 = 0;
								string text10 = text9;
								if (!flag14)
								{
									uint num25 = (uint)(leaderboard + 136);
									bool flag15 = ((uint*)(int)num25)->m_value == 0;
									obj37 = 0;
									text10 = text9;
									if (!flag15)
									{
										string text11 = ((uint*)num25)->ToString();
										// not recovered: Unmanaged memory load: [3CD95B0]
										object obj38 = 0;
										string text12 = text9 + (string)obj38 + text11;
										obj37 = 0;
										text10 = text12;
									}
								}
								TextMeshPro textMeshPro4 = leaderboard.mine;
								if ((object)leaderboard.mine != null)
								{
									nint num26 = (nint)textMeshPro4;
									// not recovered: Indirect call: [v495 @ X8_v25 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
									return;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0a55;
		IL_0a63:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x1A992A0", Offset = "0x1A952A0", Length = "0x22C")]
	public Leaderboard()
	{
		// not recovered: Unmanaged memory load: [3CD9638]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9640]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9648]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj5 = 0;
		object obj6 = this + 32;
		obj6 = obj;
		// not recovered: Method not found @1833880
		object obj7 = this + 40;
		obj7 = obj;
		// not recovered: Method not found @1833880
		rows = 10;
		seeRange = 30f;
		// not recovered: Unmanaged memory load: [A1C810]
		refreshEvery = 0f;
		object obj8 = this + 96;
		obj8 = obj2;
		// not recovered: Method not found @1833880
		List<_0024YDBuXa> list = new List<_0024YDBuXa>();
		object obj9 = this + 104;
		obj9 = list;
		// not recovered: Method not found @1833880
		List<_0024YDBuXa> list2 = new List<_0024YDBuXa>();
		object obj10 = this + 112;
		obj10 = list2;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj11 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		object obj12 = this + 120;
		obj12 = stringBuilder;
		// not recovered: Method not found @1833880
		StringBuilder stringBuilder2 = new StringBuilder();
		object obj13 = this + 128;
		obj13 = stringBuilder2;
		// not recovered: Method not found @1833880
		_0024VnTLwJ = -1;
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj14 = this + 176;
		obj14 = list3;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj15 = this + 184;
		obj15 = hashSet;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x6000374")]
	[Address(RVA = "0x1A994CC", Offset = "0x1A954CC", Length = "0x1EC")]
	static Leaderboard()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unmanaged memory load: [v46 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD9678]
			object obj2 = 0;
			object obj4 = default;
			object obj3 = obj4 + 32;
			obj3 = obj2;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [v103 @ X20_v6-8]
			object obj5 = 0 & 0xFFFFFFFEL;
			if (obj5 != null)
			{
				// not recovered: Unmanaged memory load: [3CD9668]
				object obj6 = 0;
				object obj7 = obj4 + 40;
				obj7 = obj6;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v125 @ X20_v8-10]
				bool flag = (nint)0 < (nint)2;
				object obj8 = !flag;
				// not recovered: Unmanaged memory load: [v125 @ X20_v8-10]
				object obj9 = -2;
				bool flag2 = obj9 == null;
				object obj10 = ~obj8;
				object obj11 = obj10 | flag2;
				if (obj11 == null)
				{
					// not recovered: Unmanaged memory load: [3CD9670]
					object obj12 = 0;
					// not recovered: Unmanaged memory load: [3CD9550]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [3CD9648]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [3CD9660]
					object obj15 = 0;
					object obj16 = obj4 + 48;
					obj16 = obj12;
					// not recovered: Method not found @1833880
					object obj17 = obj13;
					// not recovered: Unmanaged memory load: [v195 @ X8_v14+98]
					object obj18 = 0;
					obj18 = obj4;
					object obj19 = obj13;
					// not recovered: Method not found @1833880
					List<_0024YDBuXa> list = new List<_0024YDBuXa>();
					object obj20 = obj13;
					// not recovered: Unmanaged memory load: [v205 @ X8_v17+98]
					object obj21 = 0;
					// not recovered: Unmanaged memory load: [v205 @ X8_v17+98]
					object obj22 = (nint)0 + (nint)8;
					// not recovered: Method not found @1833880
					object obj23 = obj13;
					// not recovered: Unmanaged memory load: [v211 @ X8_v19+98]
					object obj24 = 0;
					_ = 3296313344L;
					Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
					object obj25 = obj13;
					// not recovered: Unmanaged memory load: [v219 @ X8_v21+98]
					object obj26 = 0;
					// not recovered: Unmanaged memory load: [v219 @ X8_v21+98]
					object obj27 = (nint)0 + (nint)32;
					// not recovered: Method not found @1833880
					return;
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
