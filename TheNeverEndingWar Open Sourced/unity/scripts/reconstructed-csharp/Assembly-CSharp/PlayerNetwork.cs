using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

[Token(Token = "0x20000AF")]
public class PlayerNetwork : MonoBehaviour
{
	[Token(Token = "0x20000B0")]
	private class _0024Nedegj
	{
		[Token(Token = "0x4000633")]
		[FieldOffset(Offset = "0x10")]
		public ProductUserId _0024IEhMgB;

		[Token(Token = "0x4000634")]
		[FieldOffset(Offset = "0x18")]
		public float _0024wVSlVb;

		[Token(Token = "0x60004D7")]
		[Address(RVA = "0x1AB1410", Offset = "0x1AAD410", Length = "0x8")]
		public _0024Nedegj()
		{
		}
	}

	[Token(Token = "0x20000B1")]
	private class _0024TusOJa
	{
		[Token(Token = "0x4000635")]
		[FieldOffset(Offset = "0x10")]
		public float _0024BTGXMU;

		[Token(Token = "0x4000636")]
		[FieldOffset(Offset = "0x14")]
		public float _0024ufFFFF;

		[Token(Token = "0x4000637")]
		[FieldOffset(Offset = "0x18")]
		public int _0024zEJgQf;

		[Token(Token = "0x4000638")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024HYQgiq;

		[Token(Token = "0x4000639")]
		[FieldOffset(Offset = "0x20")]
		public int _0024ysGOCX;

		[Token(Token = "0x400063A")]
		[FieldOffset(Offset = "0x24")]
		public float _0024CvoZlE;

		[Token(Token = "0x400063B")]
		[FieldOffset(Offset = "0x28")]
		public float _0024tNYEOv;

		[Token(Token = "0x400063C")]
		[FieldOffset(Offset = "0x30")]
		public string _0024RsPdnp;

		[Token(Token = "0x400063D")]
		[FieldOffset(Offset = "0x38")]
		public float _0024QUecmH;

		[Token(Token = "0x400063E")]
		[FieldOffset(Offset = "0x3C")]
		public float _0024BBvXbe;

		[Token(Token = "0x400063F")]
		[FieldOffset(Offset = "0x40")]
		public int _0024xCooLe;

		[Token(Token = "0x170000AC")]
		public bool _0024ZMneaX
		{
			[Token(Token = "0x60004D8")]
			[Address(RVA = "0x1AB1B84", Offset = "0x1AADB84", Length = "0x14")]
			get
			{
				float num = _0024BTGXMU - _0024CvoZlE;
				bool flag = num < 0f;
				bool flag2 = num == 0f;
				object obj = _0024BTGXMU ^ _0024CvoZlE;
				object obj2 = _0024BTGXMU ^ num;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				return (byte)((flag4 & obj4) ? 1 : 0) != 0;
			}
		}

		[Token(Token = "0x170000AD")]
		public bool _0024TuhcKq
		{
			[Token(Token = "0x60004D9")]
			[Address(RVA = "0x1AB0A78", Offset = "0x1AACA78", Length = "0x1C")]
			get
			{
				float num = _0024BTGXMU;
				float num2 = _0024BTGXMU - _0024tNYEOv;
				bool flag = num2 < 0f;
				bool flag2 = num2 == 0f;
				object obj = _0024BTGXMU ^ _0024tNYEOv;
				object obj2 = _0024BTGXMU ^ num2;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				object obj5 = flag4 & obj4;
				object obj6 = ~obj5;
				if (obj6 != null)
				{
					num = _0024tNYEOv;
				}
				float num3 = num - _0024CvoZlE;
				bool flag5 = num3 < 0f;
				bool flag6 = num3 == 0f;
				object obj7 = num ^ _0024CvoZlE;
				object obj8 = num ^ num3;
				object obj9 = obj7 & obj8;
				bool flag7 = (nint)obj9 < 0;
				bool flag8 = flag5 == flag7;
				object obj10 = !flag6;
				return (byte)((flag8 & obj10) ? 1 : 0) != 0;
			}
		}

		[Token(Token = "0x170000AE")]
		public float _0024RNniif
		{
			[Token(Token = "0x60004DA")]
			[Address(RVA = "0x1AAD484", Offset = "0x1AA9484", Length = "0x14")]
			get
			{
				float result = _0024BTGXMU;
				float num = _0024BTGXMU - _0024tNYEOv;
				bool flag = num < 0f;
				bool flag2 = num == 0f;
				object obj = _0024BTGXMU ^ _0024tNYEOv;
				object obj2 = _0024BTGXMU ^ num;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				object obj5 = flag4 & obj4;
				object obj6 = ~obj5;
				if (obj6 != null)
				{
					result = _0024tNYEOv;
				}
				return result;
			}
		}

		[Token(Token = "0x60004DB")]
		[Address(RVA = "0x1AB1B48", Offset = "0x1AADB48", Length = "0x8")]
		public _0024TusOJa()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x40005F5")]
	private static PlayerNetwork _0024QMbupM;

	[Token(Token = "0x40005F6")]
	[FieldOffset(Offset = "0x20")]
	public RoomManager rooms;

	[Token(Token = "0x40005F7")]
	[FieldOffset(Offset = "0x28")]
	public GorillaBodyRig localRig;

	[Token(Token = "0x40005F8")]
	[FieldOffset(Offset = "0x30")]
	public VoiceCapture voice;

	[Token(Token = "0x40005F9")]
	[FieldOffset(Offset = "0x38")]
	public float sendRate;

	[Token(Token = "0x40005FA")]
	[FieldOffset(Offset = "0x40")]
	public string socketName;

	[Token(Token = "0x40005FB")]
	private const byte _0024WLLwtk = 1;

	[Token(Token = "0x40005FC")]
	private const byte _0024korcBl = 2;

	[Token(Token = "0x40005FD")]
	private const byte _0024jXDZjq = 3;

	[Token(Token = "0x40005FE")]
	[FieldOffset(Offset = "0x48")]
	private readonly Dictionary<string, RemotePlayer> _0024FElLne;

	[Token(Token = "0x40005FF")]
	[FieldOffset(Offset = "0x50")]
	private readonly List<RemotePlayer> _0024SPMkvf;

	[Token(Token = "0x4000600")]
	[FieldOffset(Offset = "0x58")]
	private readonly Dictionary<string, ProductUserId> _0024vWSZiV;

	[Token(Token = "0x4000601")]
	[FieldOffset(Offset = "0x60")]
	private readonly Dictionary<string, float> _0024QnOYrr;

	[Token(Token = "0x4000602")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<ProductUserId> _0024RInDgw;

	[Token(Token = "0x4000603")]
	[FieldOffset(Offset = "0x70")]
	private readonly HashSet<string> _0024soQECb;

	[Token(Token = "0x4000604")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<string> _0024FuLrog;

	[Token(Token = "0x4000605")]
	[FieldOffset(Offset = "0x80")]
	private readonly byte[] _0024QMccmT;

	[Token(Token = "0x4000606")]
	[FieldOffset(Offset = "0x88")]
	private readonly byte[] _0024yUiDOS;

	[Token(Token = "0x4000607")]
	[FieldOffset(Offset = "0x90")]
	private readonly Dictionary<IntPtr, string> _0024EQKfAZ;

	[Token(Token = "0x4000608")]
	[FieldOffset(Offset = "0x98")]
	private P2PInterface _0024DoUTDR;

	[Token(Token = "0x4000609")]
	[FieldOffset(Offset = "0xA0")]
	private SocketId _0024HDZHzv;

	[Token(Token = "0x400060A")]
	[FieldOffset(Offset = "0xC0")]
	private ulong _0024JStfVL;

	[Token(Token = "0x400060B")]
	[FieldOffset(Offset = "0xC8")]
	private ulong _0024WdBLpQ;

	[Token(Token = "0x400060C")]
	[FieldOffset(Offset = "0xD0")]
	private ProductUserId _0024dzUqyH;

	[Token(Token = "0x400060D")]
	[FieldOffset(Offset = "0xD8")]
	private GameObject _0024QQLAfb;

	[Token(Token = "0x400060E")]
	[FieldOffset(Offset = "0xE0")]
	private float _0024lrDfyk;

	[Token(Token = "0x400060F")]
	[FieldOffset(Offset = "0xE4")]
	private int _0024uMtqJG;

	[Token(Token = "0x4000610")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024pEzvlL;

	[Token(Token = "0x4000611")]
	[FieldOffset(Offset = "0xEC")]
	private ushort _0024tFyDxg;

	[CompilerGenerated]
	[Token(Token = "0x4000612")]
	[FieldOffset(Offset = "0xF0")]
	private float _0024HuZGnx;

	[CompilerGenerated]
	[Token(Token = "0x4000613")]
	[FieldOffset(Offset = "0xF4")]
	private bool _0024eJHNFm;

	[Token(Token = "0x4000614")]
	private const string _0024YMMuzt = "net_relay";

	[Token(Token = "0x4000615")]
	private const string _0024pNLqVo = "net_direct";

	[Token(Token = "0x4000616")]
	[FieldOffset(Offset = "0xF8")]
	public float relayAfter;

	[Token(Token = "0x4000617")]
	[FieldOffset(Offset = "0xFC")]
	public int linksAtOnce;

	[Token(Token = "0x4000618")]
	[FieldOffset(Offset = "0x100")]
	public float strangerTime;

	[Token(Token = "0x4000619")]
	[FieldOffset(Offset = "0x104")]
	public float slowLink;

	[Token(Token = "0x400061A")]
	[FieldOffset(Offset = "0x108")]
	private readonly Dictionary<string, _0024Nedegj> _0024czAVBi;

	[Token(Token = "0x400061B")]
	[FieldOffset(Offset = "0x110")]
	private float _0024poRTAn;

	[Token(Token = "0x400061C")]
	[FieldOffset(Offset = "0x114")]
	private float _0024ebuTcU;

	[Token(Token = "0x400061D")]
	[FieldOffset(Offset = "0x118")]
	private bool _0024TbmRRk;

	[Token(Token = "0x400061E")]
	[FieldOffset(Offset = "0x119")]
	private bool _0024ouJYqF;

	[Token(Token = "0x400061F")]
	[FieldOffset(Offset = "0x11A")]
	private bool _0024APVxhr;

	[Token(Token = "0x4000620")]
	[FieldOffset(Offset = "0x11C")]
	private float _0024pEqQhB;

	[Token(Token = "0x4000621")]
	[FieldOffset(Offset = "0x120")]
	private readonly Dictionary<string, _0024TusOJa> _0024XRUsLe;

	[Token(Token = "0x4000622")]
	[FieldOffset(Offset = "0x128")]
	private readonly Queue<string> _0024GYqiPF;

	[Token(Token = "0x4000623")]
	[FieldOffset(Offset = "0x130")]
	private readonly HashSet<string> _0024sBZtPP;

	[Token(Token = "0x4000624")]
	[FieldOffset(Offset = "0x138")]
	private readonly Dictionary<string, float> _0024vQqGAq;

	[Token(Token = "0x4000625")]
	[FieldOffset(Offset = "0x140")]
	private float _0024KlAWMF;

	[Token(Token = "0x4000626")]
	[FieldOffset(Offset = "0x148")]
	private readonly List<KeyValuePair<float, string>> _0024EvBMRP;

	[Token(Token = "0x4000627")]
	[FieldOffset(Offset = "0x150")]
	public int maxListeners;

	[Token(Token = "0x4000628")]
	[FieldOffset(Offset = "0x154")]
	public int maxCrew;

	[Token(Token = "0x4000629")]
	private const byte _0024qeMpxs = 50;

	[Token(Token = "0x400062A")]
	private const int _0024mFbxSW = 1170;

	[Token(Token = "0x400062B")]
	[FieldOffset(Offset = "0x158")]
	private readonly byte[] _0024LrUuEK;

	[Token(Token = "0x400062C")]
	[FieldOffset(Offset = "0x160")]
	private readonly byte[] _0024WdmTvR;

	[Token(Token = "0x400062D")]
	[FieldOffset(Offset = "0x168")]
	private readonly List<string> _0024uIDtxU;

	[Token(Token = "0x400062E")]
	[FieldOffset(Offset = "0x170")]
	private float _0024BJOAFD;

	[Token(Token = "0x400062F")]
	[FieldOffset(Offset = "0x174")]
	private int _0024zLHVeD;

	[Token(Token = "0x4000630")]
	[FieldOffset(Offset = "0x178")]
	private readonly List<KeyValuePair<float, _0024TusOJa>> _0024NUXnXq;

	[Token(Token = "0x4000631")]
	private static readonly Comparison<KeyValuePair<float, _0024TusOJa>> _0024zCGjMh;

	[Token(Token = "0x4000632")]
	[FieldOffset(Offset = "0x180")]
	private float _0024IQaYtA;

	[Token(Token = "0x170000A2")]
	public static PlayerNetwork _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600048A")]
		[Address(RVA = "0x1AAD04C", Offset = "0x1AA904C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			return (PlayerNetwork)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x1AAD0A4", Offset = "0x1AA90A4", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170000A3")]
	public IReadOnlyList<RemotePlayer> _0024TuhcKq
	{
		[Token(Token = "0x600048C")]
		[Address(RVA = "0x1AAD10C", Offset = "0x1AA910C", Length = "0x8")]
		get
		{
			return _0024SPMkvf;
		}
	}

	[Token(Token = "0x170000A4")]
	public string _0024RNniif
	{
		[Token(Token = "0x600048D")]
		[Address(RVA = "0x1AAD114", Offset = "0x1AA9114", Length = "0xAC")]
		get
		{
			if ((bool)rooms)
			{
				RoomManager roomManager = rooms;
				if ((object)rooms != null)
				{
					if (!(roomManager._0024RMAdzb != null))
					{
						goto IL_00f4;
					}
					RoomManager roomManager2 = rooms;
					if ((object)rooms != null)
					{
						ProductUserId productUserId = roomManager2._0024RMAdzb;
						if ((object)roomManager2._0024RMAdzb != null)
						{
							nint num = (nint)productUserId;
							// not recovered: Indirect jump: [v86 @ X8_v8 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
							goto IL_00f4;
						}
					}
				}
				return (string)(object)new NullReferenceException();
			}
			goto IL_00f4;
			IL_00f4:
			return null;
		}
	}

	[Token(Token = "0x170000A5")]
	public float _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x600048E")]
		[Address(RVA = "0x1AAD1C0", Offset = "0x1AA91C0", Length = "0x8")]
		get
		{
			return _0024HuZGnx;
		}
		[CompilerGenerated]
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x1AAD1C8", Offset = "0x1AA91C8", Length = "0x8")]
		private set
		{
			_0024HuZGnx = value;
		}
	}

	[Token(Token = "0x170000A6")]
	public IEnumerable<string> _0024RDPaOs
	{
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x1AAD1D0", Offset = "0x1AA91D0", Length = "0x50")]
		get
		{
			if (_0024vWSZiV != null)
			{
				return (IEnumerable<string>)(object)((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).Keys;
			}
			return (IEnumerable<string>)new NullReferenceException();
		}
	}

	[Token(Token = "0x170000A7")]
	public unsafe bool _0024yOjqiO
	{
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x1AAD220", Offset = "0x1AA9220", Length = "0x160")]
		get
		{
			string text = _0024RNniif;
			if (text == null)
			{
				goto IL_011f;
			}
			object obj3;
			object obj4 = default;
			nint num = default;
			if (_0024vWSZiV != null)
			{
				// not recovered: Unmanaged memory load: [3CD9C40]
				object obj = 0;
				num = (nint)obj;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).Keys;
				if (keys != null)
				{
					Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = keys.GetEnumerator();
					bool flag;
					Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator2 = default;
					bool flag3;
					do
					{
						flag = enumerator2.MoveNext();
						bool flag2 = !flag;
						object obj2 = 0;
						if (flag2)
						{
							break;
						}
						int num2 = string.CompareOrdinal(null, text);
						int num3 = (int)(num2 & 0x80000000L);
						flag3 = num3 == 0;
						obj2 = 0;
					}
					while (flag3);
					obj3 = (flag ? 1 : 0) ^ 1;
					// not recovered: Method not found @27B03C4
					obj4 = 0;
					nint num4 = unchecked((nint)null);
					object obj5 = (object)(&enumerator2);
					goto IL_00f3;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			object obj6;
			NullReferenceException ex2;
			if (num == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj4 = 1;
				object obj7 = default;
				obj6 = obj7;
			}
			else
			{
				bool flag4 = num != 1;
				ex2 = ex;
				if (flag4)
				{
					goto IL_02ba;
				}
				// not recovered: Method not found @3AE3D70
				object obj8 = default;
				obj6 = obj8;
				// not recovered: Method not found @3AE3D80
			}
			// not recovered: Method not found @27B03C4
			bool flag5 = obj6 == null;
			object obj9 = !flag5;
			if (obj9 == null)
			{
				object obj10 = default;
				object obj2 = obj10;
				nint num4 = unchecked((nint)null);
				object obj11 = default;
				object obj5 = obj11;
				obj3 = 1;
				goto IL_00f3;
			}
			OutOfMemoryException ex3 = new OutOfMemoryException();
			num = unchecked((nint)null);
			ex2 = (NullReferenceException)(object)ex3;
			goto IL_02ba;
			IL_00f3:
			if (obj4 != null)
			{
				// not recovered: Method not found @186C100
				goto IL_011f;
			}
			goto IL_02a7;
			IL_011f:
			obj3 = 1;
			goto IL_02a7;
			IL_02ba:
			// not recovered: Method not found @15D59B4
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			bool result = default;
			return result;
			IL_02a7:
			return (byte)(obj3 & 1) != 0;
		}
	}

	[Token(Token = "0x170000A8")]
	public bool _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x1AAD380", Offset = "0x1AA9380", Length = "0x8")]
		get
		{
			return _0024eJHNFm;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x1AAD388", Offset = "0x1AA9388", Length = "0x8")]
		private set
		{
			_0024eJHNFm = value;
		}
	}

	[Token(Token = "0x170000A9")]
	public float _0024OrCBuW
	{
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x1AAD390", Offset = "0x1AA9390", Length = "0x50")]
		get
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			if ((nint)obj >= 1)
			{
				float time = Time.time;
				float num = _0024poRTAn;
				float num2 = _0024poRTAn - _0024ebuTcU;
				bool flag = num2 < 0f;
				bool flag2 = num2 == 0f;
				object obj2 = _0024poRTAn ^ _0024ebuTcU;
				object obj3 = _0024poRTAn ^ num2;
				object obj4 = obj2 & obj3;
				bool flag3 = (nint)obj4 < 0;
				bool flag4 = flag == flag3;
				object obj5 = !flag2;
				object obj6 = flag4 & obj5;
				object obj7 = ~obj6;
				if (obj7 != null)
				{
					num = _0024ebuTcU;
				}
				return time - num;
			}
			return 0f;
		}
	}

	[Token(Token = "0x170000AA")]
	public IEnumerable<RemotePlayer> _0024IVYkWz
	{
		[Token(Token = "0x6000498")]
		[Address(RVA = "0x1AAD5EC", Offset = "0x1AA95EC", Length = "0x50")]
		get
		{
			if (_0024FElLne != null)
			{
				return (IEnumerable<RemotePlayer>)(object)((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).Values;
			}
			return (IEnumerable<RemotePlayer>)new NullReferenceException();
		}
	}

	[Token(Token = "0x170000AB")]
	public static bool _0024qpRVuG
	{
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x1AB0FD4", Offset = "0x1AACFD4", Length = "0x54")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD9D38]
			object key = 0;
			int num = PlayerPrefs.GetInt((string)key, 0);
			object obj = num - 1;
			return obj == null;
		}
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0x1AB14E4", Offset = "0x1AAD4E4", Length = "0x94")]
		set
		{
			bool flag = _0024qpRVuG;
			if (flag != value)
			{
				// not recovered: Unmanaged memory load: [3CD9D38]
				object key = 0;
				PlayerPrefs.SetInt((string)key, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}
	}

	[Token(Token = "0x6000495")]
	[Address(RVA = "0x1AAD3E0", Offset = "0x1AA93E0", Length = "0xA4")]
	public float _0024sSclBt(string _1)
	{
		// not recovered: Unmanaged memory load: [A1DD6C]
		float result = 0f;
		if (_1 != null)
		{
			if (_0024XRUsLe == null)
			{
				goto IL_016f;
			}
			if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
			{
				float time = Time.time;
				if (value == null)
				{
					goto IL_016f;
				}
				// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+10]
				object obj = 0;
				// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+10]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+28]
				object obj2 = num - 0;
				bool flag = (nint)obj2 < 0;
				bool flag2 = obj2 == null;
				// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+10]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+28]
				object obj3 = num2 ^ 0;
				// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+10]
				object obj4 = 0 ^ obj2;
				object obj5 = obj3 & obj4;
				bool flag3 = (nint)obj5 < 0;
				bool flag4 = flag == flag3;
				object obj6 = !flag2;
				object obj7 = flag4 & obj6;
				object obj8 = ~obj7;
				if (obj8 != null)
				{
					// not recovered: Unmanaged memory load: [v91 @ stack_-28_v4 (System.__Canon)+28]
					obj = 0;
				}
				result = time - (float)obj;
			}
		}
		return result;
		IL_016f:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000496")]
	[Address(RVA = "0x1AA4084", Offset = "0x1AA0084", Length = "0x70")]
	public RemotePlayer _0024AynqvE(string _1)
	{
		if (_0024FElLne != null)
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
			return (RemotePlayer)(object)value;
		}
		return (RemotePlayer)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x1AA4A84", Offset = "0x1AA0A84", Length = "0x1C0")]
	public unsafe void _0024QVlDOa(string _1, byte[] _2, int _3, bool _4)
	{
		bool flag = _0024DoUTDR == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		bool flag3 = _0024dzUqyH == null;
		bool flag4 = !flag3;
		object obj2 = !flag4;
		if (obj2 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD98B0]
		object obj3 = 0;
		if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).TryGetValue((System.__Canon)(object)_1, out System.__Canon _))
		{
			// not recovered: Method not found @1833880
			ProductUserId productUserId = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 8));
			// not recovered: Method not found @1833880
			object obj5 = default;
			SocketId? socketId = (SocketId)(&obj5);
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 32));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @2724860
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 64));
			// not recovered: Method not found @1833880
			bool flag5 = !_4;
			object obj8 = !flag5;
			object obj9 = ~obj8;
			if (obj9 == null)
			{
			}
			// not recovered: Method not found @3AE3D60
			SendPacketOptions options = default;
			Result result = _0024DoUTDR.SendPacket(ref options);
			_0024HWLGTM(_1, _2, _3, _4);
		}
	}

	[Token(Token = "0x6000499")]
	[Address(RVA = "0x1AAD63C", Offset = "0x1AA963C", Length = "0x154")]
	public unsafe void _0024JyIUcS(byte[] _1, int _2, bool _3)
	{
		bool flag = _0024vWSZiV == null;
		byte[] array = _1;
		bool flag2 = default;
		int num = default;
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD9C40]
			object obj = 0;
			array = (byte[])obj;
			Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).Keys;
			if (keys != null)
			{
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = keys.GetEnumerator();
				bool flag3 = default;
				flag2 = flag3;
				int num2 = default;
				num = num2;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator2 = default;
				while (enumerator2.MoveNext())
				{
					_0024QVlDOa(null, _1, num2, flag3);
					flag2 = (byte)num2 != 0;
					num = (int)_1;
				}
				// not recovered: Method not found @27B03C4
				obj2 = 0;
				obj3 = 0;
				ex = (NullReferenceException)(&enumerator2);
				array = null;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_00ca;
			}
		}
		ex2 = new NullReferenceException();
		goto IL_0102;
		IL_0267:
		// not recovered: Method not found @15D59B4
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0102:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex3;
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj4 = obj3;
		}
		else
		{
			bool flag4 = (nint)array != 1;
			OutOfMemoryException ex4 = default;
			ex3 = ex4;
			if (flag4)
			{
				goto IL_0267;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj3 = obj5;
		}
		// not recovered: Method not found @27B03C4
		bool flag5 = obj4 == null;
		flag2 = flag2;
		num = num;
		array = null;
		ex2 = ex;
		if (flag5)
		{
			goto IL_00ca;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		array = null;
		ex3 = ex5;
		goto IL_0267;
		IL_00ca:
		bool flag6 = obj2 == null;
		object obj6 = !flag6;
		if (obj6 == null)
		{
			return;
		}
		goto IL_0102;
	}

	[Token(Token = "0x600049A")]
	[Address(RVA = "0x1AAD790", Offset = "0x1AA9790", Length = "0x1EC")]
	public unsafe void _0024lwBgJM(byte[] _1, int _2, int _3)
	{
		bool flag = _0024vWSZiV == null;
		System.__Canon value = null;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		byte[] array = _1;
		int num;
		int num2 = default;
		int num3;
		int num4 = default;
		object obj9 = default;
		NullReferenceException ex4 = default;
		NullReferenceException ex5;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD9C40]
			object obj = 0;
			array = (byte[])obj;
			Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).Keys;
			bool flag2 = keys == null;
			value = null;
			_Canon = _Canon2;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD9C48]
				object obj2 = 0;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = keys.GetEnumerator();
				value = null;
				num = num2;
				num3 = num4;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator2 = default;
				NullReferenceException ex = (NullReferenceException)(&enumerator2);
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator3 = default;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator4;
				while (enumerator2.MoveNext())
				{
					if (_0024XRUsLe != null)
					{
						num3 = (int)obj2;
						object obj3;
						if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue(_Canon2, out value))
						{
							bool flag3 = value == null;
							num = (int)(&value);
							array = (byte[])(object)_Canon2;
							if (flag3)
							{
								goto IL_026f;
							}
							// not recovered: Unmanaged memory load: [v92 @ stack_-68_v3 (System.__Canon)+40]
							obj3 = 0;
							// not recovered: Unmanaged memory load: [v92 @ stack_-68_v3 (System.__Canon)+40]
							bool flag4 = (nint)0 < (nint)36;
							object obj4 = !flag4;
							object obj5 = ~obj4;
							ex = ((obj5 != null) ? ((NullReferenceException)2) : ((NullReferenceException)(2 + 1)));
							if ((nint)obj3 < 24)
							{
								ex = (NullReferenceException)1;
							}
						}
						else
						{
							ex = (NullReferenceException)1;
							obj3 = 0;
						}
						object obj6 = obj3 + num4;
						object obj7 = obj6 / (object)ex;
						object obj8 = obj7 * (object)ex;
						bool flag5 = obj6 != obj8;
						num = (int)(&value);
						if (!flag5)
						{
							_0024QVlDOa((string)(object)_Canon2, _1, num2, _4: false);
							num = (int)_1;
							num3 = num2;
						}
						continue;
					}
					NullReferenceException ex2 = new NullReferenceException();
					array = null;
					goto IL_026f;
					IL_026f:
					NullReferenceException ex3 = new NullReferenceException();
					num2 = num;
					num4 = num3;
					_Canon = null;
					enumerator2 = enumerator3;
					obj9 = 0;
					enumerator4 = enumerator3;
					ex4 = (NullReferenceException)(&enumerator2);
					goto IL_02b4;
				}
				// not recovered: Method not found @27B03C4
				_Canon = null;
				enumerator2 = enumerator3;
				obj9 = 0;
				enumerator4 = enumerator3;
				ex4 = (NullReferenceException)(&enumerator2);
				array = null;
				ex5 = (NullReferenceException)(&enumerator2);
				goto IL_0223;
			}
		}
		goto IL_02b4;
		IL_0461:
		// not recovered: Method not found @15D59B4
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_02c2:
		// not recovered: Method not found @186C100
		object obj10;
		OutOfMemoryException ex6;
		if ((nint)array == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon = (System.__Canon)1;
			obj10 = obj9;
		}
		else
		{
			bool flag6 = (nint)array != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag6)
			{
				goto IL_0461;
			}
			// not recovered: Method not found @3AE3D70
			object obj11 = default;
			obj10 = obj11;
			// not recovered: Method not found @3AE3D80
			obj9 = obj11;
		}
		// not recovered: Method not found @27B03C4
		bool flag7 = obj10 == null;
		num = num2;
		num3 = num4;
		array = null;
		ex5 = ex4;
		if (flag7)
		{
			goto IL_0223;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		array = null;
		ex6 = ex8;
		goto IL_0461;
		IL_0223:
		bool flag8 = _Canon == null;
		object obj12 = !flag8;
		num2 = num;
		num4 = num3;
		if (obj12 == null)
		{
			return;
		}
		goto IL_02c2;
		IL_02b4:
		ex5 = new NullReferenceException();
		goto IL_02c2;
	}

	[Token(Token = "0x600049B")]
	[Address(RVA = "0x1AAD97C", Offset = "0x1AA997C", Length = "0x328")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v75 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
		SocketId socketId = default;
		socketId.SocketName = socketName;
		object obj5 = this + 168;
		_0024HDZHzv = socketId;
		_ = 0;
		// not recovered: Method not found @1833880
		object obj6 = this + 40;
		bool flag = (UnityEngine.Object)obj6;
		bool flag2 = !flag;
		object obj7 = !flag2;
		if (obj7 == null)
		{
			// not recovered: Unmanaged memory load: [3CD5090]
			object obj8 = 0;
			// not recovered: Method not found @1F3AAEC
			object obj9 = default;
			if (obj9 == null)
			{
				goto IL_0516;
			}
			// not recovered: Unmanaged memory load: [v136 @ X0_v45+18]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v136 @ X0_v45+18]
			if ((nint)0 >= (nint)1)
			{
				object obj11 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10);
					object obj12 = !flag3;
					if (obj12 != null)
					{
						break;
					}
					object obj13 = obj9 + obj11;
					// not recovered: Unmanaged memory load: [v281 @ X8_v33+20]
					Behaviour behaviour = (Behaviour)0;
					// not recovered: Unmanaged memory load: [v281 @ X8_v33+20]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v281 @ X8_v33+20]
						if (((Behaviour)0).isActiveAndEnabled)
						{
							// not recovered: Unmanaged memory load: [v138 @ X22_v11 (UnityEngine.Behaviour)+180]
							bool flag4 = (nint)0 == 0;
							object obj14 = !flag4;
							if (obj14 != null)
							{
								// not recovered: Unmanaged memory load: [v281 @ X8_v33+20]
								obj6 = 0;
								// not recovered: Method not found @1833880
								goto IL_021c;
							}
						}
						// not recovered: Unmanaged memory load: [v136 @ X0_v45+18]
						obj10 = 0;
						obj11++;
						object obj15 = obj11;
						// not recovered: Unmanaged memory load: [v136 @ X0_v45+18]
						if ((nint)obj15 < 0)
						{
							continue;
						}
						goto IL_021c;
					}
					goto IL_0516;
				}
				goto IL_0524;
			}
		}
		goto IL_021c;
		IL_021c:
		if (!(UnityEngine.Object)obj6)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD9C58]
		object obj16 = 0;
		// not recovered: Method not found @1F3A69C
		UnityEngine.Object obj17 = default;
		bool flag5 = obj17;
		bool flag6 = !flag5;
		object obj18 = !flag6;
		if (obj18 != null)
		{
			return;
		}
		object obj20;
		if (obj6 != null)
		{
			GameObject gameObject = ((Component)obj6).gameObject;
			// not recovered: Unmanaged memory load: [3CD5098]
			object obj19 = 0;
			// not recovered: Method not found @1F3ACEC
			obj20 = this + 216;
			object obj21 = default;
			obj20 = obj21;
			// not recovered: Method not found @1833880
			if (obj20 != null)
			{
				// not recovered: Unmanaged memory load: [3CD9C68]
				object obj22 = 0;
				((UnityEngine.Object)obj20).name = (string)obj22;
				if (obj20 != null)
				{
					((GameObject)obj20).SetActive(false);
					if (obj20 != null)
					{
						// not recovered: Unmanaged memory load: [3CD5068]
						object obj23 = 0;
						// not recovered: Method not found @1E8B618
						object obj24 = default;
						if (obj24 != null)
						{
							// not recovered: Unmanaged memory load: [v264 @ X0_v37+18]
							object obj25 = 0;
							// not recovered: Unmanaged memory load: [v264 @ X0_v37+18]
							if ((nint)0 < (nint)1)
							{
								goto IL_04b1;
							}
							object obj26 = obj24 + 32;
							object obj27 = 0;
							while (true)
							{
								bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj27) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj25);
								object obj28 = !flag7;
								if (obj28 != null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v211 @ X22_v9+v294 @ X21_v13*8]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v211 @ X22_v9+v294 @ X21_v13*8]
									GameObject gameObject2 = ((Component)0).gameObject;
									if ((object)gameObject2 != null)
									{
										gameObject2.layer = 0;
										// not recovered: Unmanaged memory load: [v264 @ X0_v37+18]
										obj25 = 0;
										obj27++;
										object obj29 = obj27;
										// not recovered: Unmanaged memory load: [v264 @ X0_v37+18]
										if ((nint)obj29 < 0)
										{
											continue;
										}
										goto IL_04b1;
									}
								}
								goto IL_0516;
							}
							goto IL_0524;
						}
					}
				}
			}
		}
		goto IL_0516;
		IL_04b1:
		if (obj20 != null)
		{
			// not recovered: Unmanaged memory load: [3CD5060]
			object obj30 = 0;
			// not recovered: Method not found @1E8AD04
			object obj31 = default;
			if (obj31 != null)
			{
				_ = 0;
				_ = 0;
				return;
			}
		}
		goto IL_0516;
		IL_0516:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0524;
		IL_0524:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600049C")]
	[Address(RVA = "0x1AADCA4", Offset = "0x1AA9CA4", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9C70]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x600049D")]
	[Address(RVA = "0x1AADD24", Offset = "0x1AA9D24", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9C70]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
	}

	[Token(Token = "0x600049E")]
	[Address(RVA = "0x1AADDA4", Offset = "0x1AA9DA4", Length = "0x2C8")]
	private unsafe void _0024pleanG()
	{
		float time = Time.time;
		List<string> list = _0024FuLrog;
		_0024HuZGnx = time;
		bool flag = _0024FuLrog == null;
		CloseConnectionsOptions closeConnectionsOptions = (CloseConnectionsOptions)0;
		CloseConnectionsOptions closeConnectionsOptions2 = (CloseConnectionsOptions)0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		int num = default;
		SocketId? socketId = default;
		SocketId? socketId2;
		object obj4 = default;
		SocketId? socketId4;
		SocketId? socketId3 = default;
		nint num2 = default;
		NullReferenceException ex;
		if (!flag)
		{
			int size = list._size;
			num = list._version + 1;
			list._size = 0;
			list._version = num;
			if (list._size >= 1)
			{
				Array.Clear(list._items, 0, list._size);
				object obj = 0;
				num2 = unchecked((nint)null);
			}
			bool flag2 = _0024XRUsLe == null;
			closeConnectionsOptions = (CloseConnectionsOptions)0;
			closeConnectionsOptions2 = (CloseConnectionsOptions)0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD9C78]
				object obj2 = 0;
				num2 = (nint)obj2;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).Keys;
				bool flag3 = _0024FuLrog == null;
				closeConnectionsOptions = (CloseConnectionsOptions)0;
				closeConnectionsOptions2 = (CloseConnectionsOptions)0;
				enumerator = (List<System.__Canon>.Enumerator)0;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CD8B40]
					object obj3 = 0;
					size = (int)obj3;
					((List<System.__Canon>)(object)_0024FuLrog).AddRange((IEnumerable<System.__Canon>)keys);
					bool flag4 = _0024FuLrog == null;
					closeConnectionsOptions = (CloseConnectionsOptions)0;
					closeConnectionsOptions2 = (CloseConnectionsOptions)0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					num2 = (nint)keys;
					if (!flag4)
					{
						List<System.__Canon>.Enumerator enumerator2 = ((List<System.__Canon>)(object)_0024FuLrog).GetEnumerator();
						while (enumerator.MoveNext())
						{
							_0024GwEMRD((string)socketId);
						}
						// not recovered: Method not found @277284C
						closeConnectionsOptions = (CloseConnectionsOptions)0;
						closeConnectionsOptions2 = (CloseConnectionsOptions)0;
						socketId2 = (SocketId?)(object)0;
						List<System.__Canon>.Enumerator enumerator3 = default;
						enumerator = enumerator3;
						obj4 = 0;
						time = (float)enumerator3;
						socketId3 = (SocketId?)(object)(&enumerator);
						num2 = unchecked((nint)null);
						socketId4 = (SocketId?)(object)(&enumerator);
						ex = (NullReferenceException)(&enumerator);
						goto IL_0223;
					}
				}
			}
		}
		goto IL_04c6;
		IL_0223:
		bool flag5 = (SocketId)socketId2 == (SocketId)(object)0;
		object obj5 = !flag5;
		socketId = socketId2;
		if (obj5 == null)
		{
			List<string> list2 = _0024FuLrog;
			bool flag6 = _0024FuLrog == null;
			socketId = socketId2;
			num = (int)socketId4;
			if (!flag6)
			{
				int size = list2._size;
				num = list2._version + 1;
				list2._size = 0;
				list2._version = num;
				if (list2._size >= 1)
				{
					Array.Clear(list2._items, 0, list2._size);
					object obj = 0;
					num2 = unchecked((nint)null);
				}
				bool flag7 = _0024GYqiPF == null;
				socketId = socketId2;
				if (!flag7)
				{
					((Queue<System.__Canon>)(object)_0024GYqiPF).Clear();
					bool flag8 = _0024czAVBi == null;
					socketId = socketId2;
					num2 = unchecked((nint)null);
					if (!flag8)
					{
						// not recovered: Method not found @26BF84C
						_0024eJHNFm = false;
						_0024pEzvlL = 0f;
						bool flag9 = _0024DoUTDR == null;
						bool flag10 = !flag9;
						object obj6 = !flag10;
						if (obj6 != null)
						{
							return;
						}
						bool flag11 = _0024dzUqyH == null;
						bool flag12 = !flag11;
						object obj7 = !flag12;
						if (obj7 != null)
						{
							return;
						}
						// not recovered: Method not found @1833880
						SocketId socketId5 = default;
						socketId3 = (SocketId)(&socketId5);
						object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref closeConnectionsOptions2, 24));
						// not recovered: Method not found @1833880
						bool flag13 = (object)_0024DoUTDR == null;
						closeConnectionsOptions = (CloseConnectionsOptions)_0024dzUqyH;
						socketId5 = _0024HDZHzv;
						closeConnectionsOptions2 = (CloseConnectionsOptions)_0024dzUqyH;
						socketId = (SocketId?)(object)0;
						time = (float)_0024dzUqyH;
						socketId3 = (SocketId?)(object)0;
						num2 = unchecked((nint)null);
						size = 0;
						if (!flag13)
						{
							Result result = _0024DoUTDR.CloseConnections(ref closeConnectionsOptions);
							return;
						}
					}
				}
			}
			goto IL_04c6;
		}
		goto IL_04dc;
		IL_04dc:
		// not recovered: Method not found @186C100
		object obj9;
		OutOfMemoryException ex2;
		if (num2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			socketId = (SocketId?)(object)1;
			obj9 = obj4;
		}
		else
		{
			bool flag14 = num2 != 1;
			OutOfMemoryException ex3 = default;
			ex2 = ex3;
			if (flag14)
			{
				goto IL_066c;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj4 = obj10;
		}
		// not recovered: Method not found @277284C
		bool flag15 = obj9 == null;
		socketId2 = socketId;
		num2 = unchecked((nint)null);
		ex = (NullReferenceException)socketId3;
		if (flag15)
		{
			goto IL_0223;
		}
		OutOfMemoryException ex4 = new OutOfMemoryException();
		num2 = unchecked((nint)null);
		ex2 = ex4;
		goto IL_066c;
		IL_04c6:
		ex = new NullReferenceException();
		socketId4 = (SocketId?)(object)num;
		goto IL_04dc;
		IL_066c:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x1AAE144", Offset = "0x1AAA144", Length = "0x430")]
	private unsafe void Update()
	{
		if (!rooms)
		{
			return;
		}
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator;
		NullReferenceException ex;
		object obj3;
		float num6;
		bool flag5;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
		bool flag6;
		if ((object)rooms != null)
		{
			if (!rooms._0024yOjqiO || !_0024mcDszX())
			{
				return;
			}
			float time = Time.time;
			if (!(time < _0024pEzvlL))
			{
				float time2 = Time.time;
				float num = time2 + 1f;
				_0024pEzvlL = num;
				_0024VVziGy();
				_0024MpDbAY();
				bool flag = (byte)(~(_0024TbmRRk ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj == null)
				{
					float num2 = _0024OrCBuW;
					float num3 = relayAfter;
					double num4 = (double)relayAfter * 3.0;
					if (!_0024eJHNFm)
					{
						num4 = relayAfter;
					}
					bool flag2 = !((double)num2 > num4);
					bool flag3 = _0024eJHNFm;
					if (!flag2)
					{
						_0024SPCIrg();
						flag3 = _0024eJHNFm;
					}
				}
				_0024AIKwUL();
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				_0024vTxfQv._0024QJmsAg(this, realtimeSinceStartup);
			}
			_0024cFVApC();
			_0024mTuEtN();
			if ((object)rooms != null)
			{
				if (rooms._0024WGppCI)
				{
					if (_0024FElLne == null)
					{
						goto IL_0931;
					}
					// not recovered: Method not found @26BEC84
					object obj2 = default;
					if (obj2 != null)
					{
						_0024bRbysf();
						float time3 = Time.time;
						float num5 = _0024lrDfyk;
						bool flag4 = time3 < _0024lrDfyk;
						obj3 = !flag4;
						num6 = time3 - _0024lrDfyk;
						flag5 = num6 == 0f;
						flag6 = time3 < _0024lrDfyk;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						if (!flag6)
						{
							float time4 = Time.time;
							int num7 = _0024uMtqJG + 1;
							float num8 = time4 + 2f;
							_0024uMtqJG = num7;
							_0024lrDfyk = num8;
							int _ = _0024ubpXtf(_0024QMccmT);
							if (_0024XRUsLe == null)
							{
								goto IL_0931;
							}
							Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).GetEnumerator();
							string text = default;
							num5 = (float)text;
							time3 = (float)enumerator3;
							object obj4 = default;
							while (enumerator.MoveNext())
							{
								if (obj4 != null)
								{
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+24]
									float num3 = 0f;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+28]
									num5 = 0f;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+10]
									time3 = 0f;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+10]
									float num9 = 0f;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+28]
									float num10 = num9 - 0f;
									bool flag7 = num10 < 0f;
									bool flag8 = num10 == 0f;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+10]
									nint num11 = 0;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+28]
									object obj5 = num11 ^ 0;
									// not recovered: Unmanaged memory load: [v673 @ stack_-58+10]
									object obj6 = 0 ^ num10;
									object obj7 = obj5 & obj6;
									bool flag9 = (nint)obj7 < 0;
									bool flag10 = flag7 == flag9;
									object obj8 = !flag8;
									object obj9 = flag10 & obj8;
									if ((int)(~obj9) != 0)
									{
										// not recovered: Unmanaged memory load: [v673 @ stack_-58+28]
										time3 = 0f;
									}
									bool flag11 = time3 < num3;
									object obj10 = !flag11;
									float num12 = time3 - num3;
									bool flag12 = num12 == 0f;
									bool flag13 = time3 > num3;
									if (!flag13)
									{
										object obj11 = _0024uMtqJG * 2863311531L;
										object obj12 = 715827882 + obj11;
										bool flag14 = (nint)obj12 < 1431655764;
										obj10 = !flag14;
										num12 = (float)obj12 - 1.4316558E+09f;
										flag12 = num12 == 0f;
										object obj13 = !flag12;
										flag13 = (byte)(obj10 & obj13) != 0;
										flag6 = flag13;
										flag5 = flag12;
										num6 = num12;
										obj3 = obj10;
										if (flag13)
										{
											continue;
										}
									}
									_0024VGfhwH(text, _);
									flag6 = flag13;
									flag5 = flag12;
									num6 = num12;
									obj3 = obj10;
									continue;
								}
								goto IL_0607;
							}
							// not recovered: Method not found @15D4A28
							enumerator = enumerator3;
							enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator);
						}
						ex = null;
						goto IL_08aa;
					}
				}
				if (!voice)
				{
					return;
				}
				if ((object)voice != null)
				{
					voice._0024uiUpFs();
					return;
				}
			}
		}
		goto IL_0931;
		IL_071a:
		byte[] array = _0024QMccmT;
		byte[] _2;
		if (_0024QMccmT != null)
		{
			array[0] = 2;
			if (_2 != null)
			{
				Buffer.BlockCopy(_2, 0, _0024QMccmT, 1, _2.Length);
				bool flag15 = ex == null;
				object obj14 = !flag15;
				if (obj14 == null)
				{
					ex = (NullReferenceException)1;
				}
				bool flag16 = Radios._0024TuhcKq;
				if (flag16)
				{
					byte[] array2 = _0024QMccmT;
					if (_0024QMccmT == null)
					{
						goto IL_0931;
					}
					bool flag17 = array2.Length < 5;
					obj3 = !flag17;
					num6 = (float)array2.Length - 5f;
					flag5 = num6 == 0f;
					object obj15 = ~obj3;
					if (((obj15 | flag5) ? 1 : 0) != 0)
					{
						goto IL_093f;
					}
					int num13 = array2[5] | 0x80;
					array2[5] = (byte)num13;
				}
				if (_2 != null)
				{
					int _3 = _2.Length + 1;
					_0024VCNslO(_3, flag16);
					goto IL_08aa;
				}
			}
		}
		goto IL_0931;
		IL_0607:
		NullReferenceException ex2 = new NullReferenceException();
		bool flag18 = 0 < 2;
		obj3 = !flag18;
		num6 = 0f - 2f;
		flag5 = num6 == 0f;
		bool flag19 = 0 < 1;
		obj3 = !flag19;
		num6 = 0f - 1f;
		flag5 = num6 == 0f;
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		_2 = null;
		enumerator = enumerator3;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(&enumerator);
		flag6 = true;
		ex = ex2;
		goto IL_071a;
		IL_08aa:
		if (!voice)
		{
			return;
		}
		if ((object)voice != null)
		{
			bool flag20 = voice._0024zuEXlq(out _2);
			bool flag21 = !flag20;
			object obj16 = !flag21;
			if (obj16 == null)
			{
				return;
			}
			goto IL_071a;
		}
		goto IL_0931;
		IL_0931:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_093f;
		IL_093f:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x1AAE574", Offset = "0x1AAA574", Length = "0x384")]
	private unsafe bool _0024mcDszX()
	{
		RoomManager roomManager = rooms;
		if ((object)rooms != null)
		{
			bool flag = roomManager._0024RMAdzb == null;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj != null)
			{
				goto IL_0142;
			}
			object obj2 = this + 152;
			bool flag3 = (Handle)obj2 != null;
			bool flag4 = !flag3;
			object obj3 = 0;
			if (!flag4)
			{
				bool flag5 = _0024dzUqyH == roomManager._0024RMAdzb;
				bool flag6 = !flag5;
				object obj4 = !flag6;
				obj3 = 0;
				if (obj4 != null)
				{
					goto IL_047d;
				}
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				P2PInterface eOSP2PInterface = instance.GetEOSP2PInterface();
				obj2 = eOSP2PInterface;
				// not recovered: Method not found @1833880
				if ((Handle)obj2 == null)
				{
					goto IL_0142;
				}
				bool flag7 = _0024JStfVL == 0;
				object obj5 = 0;
				if (!flag7)
				{
					if (obj2 == null)
					{
						goto IL_048b;
					}
					((P2PInterface)obj2).RemoveNotifyPeerConnectionRequest(_0024JStfVL);
					obj5 = 0;
				}
				object obj7 = default;
				object obj6 = (object)(&obj7);
				_ = 0;
				_ = 0;
				// not recovered: Method not found @1833880
				object obj8 = default;
				SocketId? socketId = (SocketId)(&obj8);
				object obj10 = default;
				object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj10, 24));
				_ = 0;
				_ = 0;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8928]
				object obj11 = 0;
				object obj12 = default;
				OnIncomingConnectionRequestCallback connectionRequestHandler = new OnIncomingConnectionRequestCallback(this, (IntPtr)obj12);
				// not recovered: Unmanaged memory load: [3CD9C98]
				obj12 = 0;
				if ((object)_0024DoUTDR != null)
				{
					AddNotifyPeerConnectionRequestOptions options = default;
					ulong num = _0024DoUTDR.AddNotifyPeerConnectionRequest(ref options, null, connectionRequestHandler);
					_0024JStfVL = num;
					bool flag8 = _0024WdBLpQ == 0;
					object obj13 = null;
					if (!flag8)
					{
						if (obj2 == null)
						{
							goto IL_048b;
						}
						((P2PInterface)obj2).RemoveNotifyPeerConnectionClosed(_0024WdBLpQ);
						obj13 = null;
					}
					_ = 0;
					// not recovered: Method not found @1833880
					object obj14 = default;
					SocketId? socketId2 = (SocketId)(&obj14);
					object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 24));
					_ = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD9C90]
					object obj16 = 0;
					object obj17 = default;
					OnRemoteConnectionClosedCallback connectionClosedHandler = new OnRemoteConnectionClosedCallback(this, (IntPtr)obj17);
					// not recovered: Unmanaged memory load: [3CD9CA0]
					obj17 = 0;
					if ((object)_0024DoUTDR != null)
					{
						AddNotifyPeerConnectionClosedOptions options2 = default;
						ulong num2 = _0024DoUTDR.AddNotifyPeerConnectionClosed(ref options2, null, connectionClosedHandler);
						object obj18 = this + 208;
						obj18 = roomManager._0024RMAdzb;
						// not recovered: Method not found @1833880
						if (_0024qpRVuG)
						{
							// not recovered: Unmanaged memory load: [3CD9CA8]
							object key = 0;
							int num3 = PlayerPrefs.GetInt((string)key, 0);
							object obj19 = num3 - 1;
							bool flag9 = obj19 == null;
							_0024ouJYqF = flag9;
							bool flag10 = (byte)(~(_0024TbmRRk ? 1u : 0u)) != 0;
							object obj20 = !flag10;
							if (obj20 == null && num3 != 1)
							{
								goto IL_047d;
							}
						}
						else
						{
							_0024ouJYqF = true;
						}
						_0024emeWtb();
						goto IL_047d;
					}
				}
			}
		}
		goto IL_048b;
		IL_048b:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_047d:
		return true;
		IL_0142:
		return false;
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x1AB1060", Offset = "0x1AAD060", Length = "0xF8")]
	private void _0024KNkEKL(ref OnIncomingConnectionRequestInfo _1)
	{
		bool flag = _1.RemoteUserId__BackingField == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		ProductUserId productUserId = _1.RemoteUserId__BackingField;
		nint num = (nint)productUserId;
		// not recovered: Indirect call: [v101 @ X8_v5 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
		string text = default;
		if (rooms._0024WGppCI && ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).ContainsKey((System.__Canon)(object)text))
		{
			_0024wFmblS(_1.RemoteUserId__BackingField);
			return;
		}
		_0024RSryLO(text, _1.RemoteUserId__BackingField);
		float time = Time.time;
		float num2 = time;
		// not recovered: Unmanaged memory load: [A1DAC0]
		float num3 = num2 + 0f;
		if (_0024pEzvlL < num3)
		{
			num3 = _0024pEzvlL;
		}
		_0024pEzvlL = num3;
	}

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x1AB1318", Offset = "0x1AAD318", Length = "0xF8")]
	private void _0024ReQuFj(ref OnRemoteConnectionClosedInfo _1)
	{
		bool flag = _1.RemoteUserId__BackingField == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null || _1.Reason__BackingField == ConnectionClosedReason.ClosedByLocalUser)
		{
			return;
		}
		ProductUserId productUserId = _1.RemoteUserId__BackingField;
		nint num = (nint)productUserId;
		// not recovered: Indirect call: [v156 @ X8_v6 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
		System.__Canon key = default;
		if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue(key, out System.__Canon _))
		{
			return;
		}
		float time = Time.time;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1D994]
		float num3 = UnityEngine.Random.Range(num2, 0f);
		float num4 = time + num3;
		if (_1.Reason__BackingField != ConnectionClosedReason.ClosedByPeer)
		{
			bool flag3 = (byte)(~(_0024TbmRRk ? 1u : 0u)) != 0;
			object obj2 = !flag3;
			if (obj2 == null)
			{
				_0024emeWtb();
			}
		}
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x1AB1224", Offset = "0x1AAD224", Length = "0xF4")]
	private void _0024RSryLO(string _1, ProductUserId _2)
	{
		// not recovered: Unmanaged memory load: [3CD9D48]
		object obj = 0;
		if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024czAVBi).ContainsKey((System.__Canon)(object)_1))
		{
			// not recovered: Unmanaged memory load: [3CD9D58]
			object obj2 = 0;
			object obj3 = new object();
			object obj4 = obj3 + 16;
			obj4 = _2;
			// not recovered: Method not found @1833880
			float time = Time.time;
			((Dictionary<System.__Canon, System.__Canon>)(object)_0024czAVBi)[(System.__Canon)(object)_1] = (System.__Canon)obj3;
		}
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x1AAF4C8", Offset = "0x1AAB4C8", Length = "0x364")]
	private unsafe void _0024MpDbAY()
	{
		bool flag = _0024czAVBi == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon3;
		object obj6 = default;
		NullReferenceException ex = default;
		System.__Canon _Canon4;
		object obj13;
		nint num = default;
		NullReferenceException ex4;
		if (!flag)
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			if (obj == null)
			{
				return;
			}
			List<string> list = _0024FuLrog;
			bool flag2 = _0024FuLrog == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			num = unchecked((nint)null);
			if (!flag2)
			{
				int size = list._size;
				int version = list._version + 1;
				list._size = 0;
				list._version = version;
				bool flag3 = list._size < 1;
				num = unchecked((nint)null);
				if (!flag3)
				{
					Array.Clear(list._items, 0, list._size);
					num = unchecked((nint)null);
				}
				bool flag4 = _0024czAVBi == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD9CB8]
					object obj2 = 0;
					// not recovered: Unmanaged memory load: [3CD4DA8]
					object obj3 = 0;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024czAVBi).GetEnumerator();
					System.__Canon _Canon = _Canon2;
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
					enumerator2 = enumerator4;
					object obj5 = default;
					while (enumerator.MoveNext())
					{
						bool flag5 = _0024XRUsLe == null;
						ProductUserId productUserId = null;
						if (!flag5)
						{
							size = (int)obj2;
							bool flag6 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).ContainsKey(_Canon2);
							bool flag7 = !flag6;
							object obj4 = !flag7;
							productUserId = (ProductUserId)(object)_Canon2;
							if (obj4 == null)
							{
								float time = Time.time;
								bool flag8 = obj5 == null;
								enumerator = enumerator4;
								_Canon3 = null;
								obj6 = 0;
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)time;
								ex = (NullReferenceException)(&enumerator);
								_Canon4 = _Canon2;
								if (flag8)
								{
									goto IL_05e2;
								}
								// not recovered: Unmanaged memory load: [v473 @ stack_-48+18]
								enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)(time - 0);
								bool flag9 = enumerator2 < (object)strangerTime;
								_Canon = (System.__Canon)strangerTime;
								if (flag9)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [v473 @ stack_-48+10]
								productUserId = (ProductUserId)0;
								// not recovered: Unmanaged memory load: [v473 @ stack_-48+10]
								_0024ErhQqs((ProductUserId)0);
								_Canon = (System.__Canon)strangerTime;
							}
							List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024FuLrog;
							if (_0024FuLrog != null)
							{
								System.__Canon[] items = list2._items;
								object obj7 = obj3;
								int version2 = list2._version + 1;
								list2._version = version2;
								if (list2._items != null)
								{
									version2 = list2._size;
									bool flag10 = list2._size < items.Length;
									object obj8 = !flag10;
									if (obj8 == null)
									{
										int size2 = list2._size + 1;
										list2._size = size2;
										bool flag11 = list2._size < items.Length;
										object obj9 = !flag11;
										enumerator = enumerator4;
										_Canon3 = null;
										obj6 = 0;
										ex = (NullReferenceException)(&enumerator);
										num = (nint)productUserId;
										if (obj9 == null)
										{
											object obj10 = list2._items + list2._size;
											object obj11 = obj10 + 32;
											obj11 = _Canon2;
											// not recovered: Method not found @1833880
											continue;
										}
										goto IL_05f8;
									}
									// not recovered: Unmanaged memory load: [v439 @ X9_v15+38]
									object obj12 = 0;
									// not recovered: Unmanaged memory load: [v456 @ X8_v24+58]
									size = 0;
									((List<System.__Canon>)(object)_0024FuLrog).AddWithResize(_Canon2);
									continue;
								}
							}
							NullReferenceException ex2 = new NullReferenceException();
						}
						NullReferenceException ex3 = new NullReferenceException();
						enumerator = enumerator4;
						_Canon3 = null;
						obj6 = 0;
						ex = (NullReferenceException)(&enumerator);
						_Canon4 = (System.__Canon)(object)productUserId;
						goto IL_05d4;
					}
					// not recovered: Method not found @27AFA94
					enumerator = enumerator4;
					_Canon2 = null;
					obj6 = 0;
					ex = (NullReferenceException)(&enumerator);
					num = unchecked((nint)null);
					ex4 = (NullReferenceException)(&enumerator);
					obj13 = 7;
					goto IL_07ce;
				}
			}
		}
		goto IL_060e;
		IL_061c:
		// not recovered: Method not found @186C100
		object obj14;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon2 = (System.__Canon)1;
			obj14 = obj6;
		}
		else
		{
			if (num != 1)
			{
				goto IL_0723;
			}
			// not recovered: Method not found @3AE3D70
			object obj15 = default;
			obj14 = obj15;
			// not recovered: Method not found @3AE3D80
			obj6 = obj15;
		}
		// not recovered: Method not found @27AFA94
		bool flag12 = obj14 == null;
		object obj16 = !flag12;
		if (obj16 == null)
		{
			num = unchecked((nint)null);
			ex4 = ex;
			obj13 = 0;
			goto IL_07ce;
		}
		OutOfMemoryException ex5 = new OutOfMemoryException();
		num = unchecked((nint)null);
		goto IL_0723;
		IL_05e2:
		NullReferenceException ex6 = new NullReferenceException();
		num = (nint)_Canon4;
		goto IL_05f8;
		IL_05d4:
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_05e2;
		IL_0723:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_07ce:
		bool flag13 = _Canon2 == null;
		object obj17 = !flag13;
		if (obj17 == null)
		{
			if ((nint)obj13 != 7)
			{
				bool flag14 = obj13 == null;
				object obj18 = !flag14;
				if (obj18 != null)
				{
					return;
				}
			}
			if (_0024FuLrog == null)
			{
				goto IL_060e;
			}
			List<System.__Canon>.Enumerator enumerator5 = ((List<System.__Canon>)(object)_0024FuLrog).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD9D08]
			object obj19 = 0;
			List<System.__Canon>.Enumerator enumerator6 = default;
			while (enumerator6.MoveNext())
			{
				bool flag15 = _0024czAVBi == null;
				_Canon3 = null;
				obj6 = 0;
				ex = (NullReferenceException)(&enumerator6);
				_Canon4 = null;
				if (!flag15)
				{
					int size = (int)obj19;
					bool flag16 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024czAVBi).Remove((System.__Canon)null);
					continue;
				}
				goto IL_05d4;
			}
			// not recovered: Method not found @277284C
			_Canon2 = null;
			obj6 = 0;
			ex = (NullReferenceException)(&enumerator6);
			num = unchecked((nint)null);
			ex4 = (NullReferenceException)(&enumerator6);
		}
		goto IL_061c;
		IL_05f8:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		_Canon2 = _Canon3;
		goto IL_060e;
		IL_060e:
		ex4 = new NullReferenceException();
		goto IL_061c;
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x1AB1028", Offset = "0x1AAD028", Length = "0x38")]
	private void _0024emeWtb()
	{
		_0024TbmRRk = true;
		SetRelayControlOptions options = default;
		Result result = _0024DoUTDR.SetRelayControl(ref options);
	}

	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x1AAF82C", Offset = "0x1AAB82C", Length = "0x24")]
	private void _0024SPCIrg()
	{
		bool flag = (byte)((_0024eJHNFm ? 1u : 0u) ^ 1u) != 0;
		_0024APVxhr = flag;
		_0024emeWtb();
		_0024pCZOca();
	}

	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x1AB1578", Offset = "0x1AAD578", Length = "0x1A4")]
	private unsafe void _0024pCZOca()
	{
		bool flag = _0024XRUsLe == null;
		System.__Canon value = null;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		object obj4 = default;
		NullReferenceException ex3 = default;
		nint num = default;
		NullReferenceException ex4;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD98B0]
			object obj = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).GetEnumerator();
			value = null;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = enumerator3;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
			object obj3 = default;
			System.__Canon _Canon3;
			while (enumerator4.MoveNext())
			{
				if (_0024vWSZiV != null)
				{
					bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).TryGetValue(_Canon2, out value);
					bool flag3 = !flag2;
					object obj2 = (object)(&value);
					if (flag3)
					{
						continue;
					}
					_0024ErhQqs((ProductUserId)(object)value);
					_0024wFmblS((ProductUserId)(object)value);
					bool flag4 = obj3 == null;
					obj2 = (object)(&value);
					num = (nint)value;
					if (!flag4)
					{
						_ = 0;
						float time = Time.time;
						enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)((double)time + 18.0);
						obj2 = (object)(&value);
						continue;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					num = unchecked((nint)null);
				}
				NullReferenceException ex2 = new NullReferenceException();
				_Canon = null;
				enumerator4 = enumerator3;
				obj4 = 0;
				_Canon3 = _Canon2;
				ex3 = (NullReferenceException)(&enumerator4);
				goto IL_01cb;
			}
			// not recovered: Method not found @27AFA94
			_Canon = null;
			enumerator4 = enumerator3;
			obj4 = 0;
			_Canon3 = _Canon2;
			num = unchecked((nint)null);
			ex3 = (NullReferenceException)(&enumerator4);
			ex4 = (NullReferenceException)(&enumerator4);
			goto IL_014e;
		}
		goto IL_01cb;
		IL_014e:
		bool flag5 = _Canon == null;
		object obj5 = !flag5;
		if (obj5 == null)
		{
			_0024lrDfyk = 0f;
			return;
		}
		goto IL_01d9;
		IL_0333:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_01d9:
		// not recovered: Method not found @186C100
		object obj6;
		OutOfMemoryException ex5;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			_Canon = (System.__Canon)1;
			obj6 = obj4;
		}
		else
		{
			bool flag6 = num != 1;
			OutOfMemoryException ex6 = default;
			ex5 = ex6;
			if (flag6)
			{
				goto IL_0333;
			}
			// not recovered: Method not found @3AE3D70
			object obj7 = default;
			obj6 = obj7;
			// not recovered: Method not found @3AE3D80
			obj4 = obj7;
		}
		// not recovered: Method not found @27AFA94
		bool flag7 = obj6 == null;
		num = unchecked((nint)null);
		ex4 = ex3;
		if (flag7)
		{
			goto IL_014e;
		}
		OutOfMemoryException ex7 = new OutOfMemoryException();
		num = unchecked((nint)null);
		ex5 = ex7;
		goto IL_0333;
		IL_01cb:
		ex4 = new NullReferenceException();
		goto IL_01d9;
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x1AAF850", Offset = "0x1AAB850", Length = "0x210")]
	private unsafe void _0024AIKwUL()
	{
		float time = Time.time;
		int _;
		if (rooms._0024WGppCI)
		{
			// not recovered: Method not found @26BEC84
			int num = default;
			_ = num;
		}
		else
		{
			_ = 0;
		}
		// not recovered: Unmanaged memory load: [3CD92D8]
		object obj = 0;
		float _2 = time - _0024pEqQhB;
		bool flag = !_0024eJHNFm;
		bool _3 = !flag;
		int num2 = _0024oMNVzF._0024oxOfCn(_3, _, _2);
		_0024pEqQhB = time;
		if (num2 != 0)
		{
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v275 @ X0_v15+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v277 @ X8_v9+14]
			object obj4 = 0 & 0x80000000L;
			if (obj4 != null)
			{
				_0024TBLcya();
			}
			// not recovered: Method not found @1833880
			object obj5 = default;
			SocketId? socketId = (SocketId)(&obj5);
			object obj7 = default;
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj7, 24));
			// not recovered: Method not found @1833880
			object obj8 = this + 152;
			CloseConnectionsOptions options = default;
			Result result = ((P2PInterface)obj8).CloseConnections(ref options);
			_0024DoUTDR = null;
			// not recovered: Method not found @1833880
			if (_0024mcDszX())
			{
				_0024pCZOca();
			}
			else
			{
				obj8 = _0024DoUTDR;
				// not recovered: Method not found @1833880
			}
			if (num2 == 2)
			{
				rooms._0024BRUYBz();
			}
		}
	}

	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x1AB171C", Offset = "0x1AAD71C", Length = "0x154")]
	private void _0024TBLcya()
	{
		// not recovered: Unmanaged memory load: [3CD92D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD9D70]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v72 @ X0_v6+98]
		object obj4 = 0;
		object obj5 = obj3;
		_ = 0;
		// not recovered: Unmanaged memory load: [v82 @ X0_v8+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v9+8]
		OnQueryNATTypeCompleteCallback completionDelegate = (OnQueryNATTypeCompleteCallback)0;
		// not recovered: Unmanaged memory load: [v84 @ X8_v9+8]
		bool flag = (nint)0 == 0;
		object obj7 = !flag;
		if (obj7 == null)
		{
			// not recovered: Unmanaged memory load: [3CD9D60]
			object obj8 = 0;
			object obj9 = default;
			OnQueryNATTypeCompleteCallback onQueryNATTypeCompleteCallback = new OnQueryNATTypeCompleteCallback(obj6, (IntPtr)obj9);
			// not recovered: Unmanaged memory load: [3CD9D68]
			obj9 = 0;
			object obj10 = obj3;
			// not recovered: Unmanaged memory load: [v119 @ X8_v13+98]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v119 @ X8_v13+98]
			object obj12 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
			completionDelegate = onQueryNATTypeCompleteCallback;
		}
		QueryNATTypeOptions options = default;
		_0024DoUTDR.QueryNATType(ref options, null, completionDelegate);
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x1AAE06C", Offset = "0x1AAA06C", Length = "0xD8")]
	private void _0024GwEMRD(string _1)
	{
		bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).Remove((System.__Canon)(object)_1);
		if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
		{
			_0024ErhQqs((ProductUserId)(object)value);
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).Remove((System.__Canon)(object)_1);
		}
		_0024dRIixD(_1);
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x1AB1158", Offset = "0x1AAD158", Length = "0xCC")]
	private unsafe void _0024wFmblS(ProductUserId _1)
	{
		// not recovered: Method not found @1833880
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		object obj3 = default;
		SocketId? socketId = (SocketId)(&obj3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
		// not recovered: Method not found @1833880
		AcceptConnectionOptions options = default;
		Result result = _0024DoUTDR.AcceptConnection(ref options);
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x1AB1418", Offset = "0x1AAD418", Length = "0xCC")]
	private unsafe void _0024ErhQqs(ProductUserId _1)
	{
		// not recovered: Method not found @1833880
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8));
		// not recovered: Method not found @1833880
		object obj3 = default;
		SocketId? socketId = (SocketId)(&obj3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
		// not recovered: Method not found @1833880
		CloseConnectionOptions options = default;
		Result result = _0024DoUTDR.CloseConnection(ref options);
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x1AAE8F8", Offset = "0x1AAA8F8", Length = "0xBD0")]
	private unsafe void _0024VVziGy()
	{
		// not recovered: Unmanaged memory load: [3CD9CB0]
		object obj = 0;
		object obj2 = new object();
		bool flag = (object)rooms == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		System.__Canon value = null;
		float value2 = 0f;
		List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
		float num = 0f;
		List<ProductUserId> list = null;
		object obj3 = obj2;
		float time;
		int num3 = default;
		object obj4;
		object obj10 = default;
		float num5 = default;
		bool flag11 = default;
		bool flag12 = default;
		int num6 = default;
		int num7 = default;
		int num8 = default;
		bool flag13 = default;
		bool flag14 = default;
		if (!flag)
		{
			list = _0024RInDgw;
			if (!rooms._0024nCjiJC(_0024RInDgw))
			{
				return;
			}
			bool flag2 = _0024soQECb == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			value = null;
			value2 = 0f;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			num = 0f;
			nint num2 = 0;
			obj3 = obj2;
			if (!flag2)
			{
				// not recovered: Method not found @29106C8
				time = Time.time;
				bool flag3 = (object)rooms == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				value = null;
				value2 = 0f;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				num = time;
				num2 = 0;
				list = null;
				obj3 = obj2;
				if (!flag3)
				{
					num3 = linksAtOnce;
					string text = rooms._0024COwAOF;
					bool flag4 = obj2 == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					value = null;
					value2 = 0f;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					num = time;
					num2 = 0;
					list = null;
					obj3 = obj2;
					if (!flag4)
					{
						obj4 = obj2 + 16;
						obj4 = text;
						// not recovered: Method not found @1833880
						bool flag5 = obj4 == null;
						num2 = 0;
						list = (List<ProductUserId>)obj4;
						obj3 = obj2;
						if (flag5)
						{
							goto IL_05fd;
						}
						bool flag6 = _0024XRUsLe == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						value = null;
						value2 = 0f;
						enumerator2 = (List<System.__Canon>.Enumerator)0;
						num = time;
						num2 = 0;
						list = (List<ProductUserId>)obj4;
						obj3 = obj2;
						if (!flag6)
						{
							// not recovered: Unmanaged memory load: [3CD9CB8]
							object obj5 = 0;
							num2 = (nint)obj5;
							bool flag7 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).ContainsKey((System.__Canon)obj4);
							bool flag8 = !flag7;
							object obj6 = !flag8;
							list = (List<ProductUserId>)obj4;
							obj3 = obj2;
							if (obj6 != null)
							{
								goto IL_05fd;
							}
							// not recovered: Unmanaged memory load: [3CD9CE0]
							object obj7 = 0;
							object obj8 = default;
							Predicate<System.__Canon> predicate = new Predicate<System.__Canon>(obj2, (IntPtr)obj8);
							// not recovered: Unmanaged memory load: [3CD9D00]
							obj8 = 0;
							num2 = (nint)obj8;
							bool flag9 = _0024RInDgw == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							value = null;
							value2 = 0f;
							enumerator2 = (List<System.__Canon>.Enumerator)0;
							_0024TusOJa obj9 = null;
							string text2 = (string)(object)_0024RInDgw;
							num = time;
							list = (List<ProductUserId>)obj2;
							obj3 = obj2;
							if (!flag9)
							{
								int num4 = ((List<System.__Canon>)(object)_0024RInDgw).FindIndex(predicate);
								bool flag10 = num4 < 1;
								obj10 = !flag10;
								num5 = (float)num4 - 1f;
								flag11 = num5 < 0f;
								flag12 = num5 == 0f;
								num6 = num4 ^ 1;
								num7 = num4 ^ num5;
								num8 = num6 & num7;
								flag13 = num8 < 0;
								flag14 = num4 < 1;
								obj9 = null;
								text2 = (string)(object)_0024RInDgw;
								num2 = 0;
								list = (List<ProductUserId>)(object)predicate;
								obj3 = obj2;
								if (flag14)
								{
									goto IL_05fd;
								}
								bool flag15 = _0024RInDgw == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								value = null;
								value2 = 0f;
								enumerator2 = (List<System.__Canon>.Enumerator)0;
								obj9 = null;
								text2 = (string)(object)_0024RInDgw;
								num = time;
								num2 = 0;
								list = (List<ProductUserId>)(object)predicate;
								obj3 = num4;
								if (!flag15)
								{
									System.__Canon _Canon = ((List<System.__Canon>)(object)_0024RInDgw)[num4];
									bool flag16 = _0024RInDgw == null;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									value = null;
									value2 = 0f;
									enumerator2 = (List<System.__Canon>.Enumerator)0;
									obj9 = null;
									text2 = (string)(object)_0024RInDgw;
									num = time;
									num2 = 0;
									list = (List<ProductUserId>)num4;
									obj3 = num4;
									if (!flag16)
									{
										((List<System.__Canon>)(object)_0024RInDgw).RemoveAt(num4);
										bool flag17 = _0024RInDgw == null;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
										value = null;
										value2 = 0f;
										enumerator2 = (List<System.__Canon>.Enumerator)0;
										obj9 = null;
										text2 = (string)(object)_Canon;
										num = time;
										num2 = 0;
										list = (List<ProductUserId>)num4;
										obj3 = num4;
										if (!flag17)
										{
											// not recovered: Unmanaged memory load: [3CD9CD8]
											object obj11 = 0;
											obj9 = (_0024TusOJa)obj11;
											((List<System.__Canon>)(object)_0024RInDgw).Insert(0, _Canon);
											text2 = (string)(object)_Canon;
											num2 = (nint)_Canon;
											list = null;
											obj3 = num4;
											goto IL_05fd;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_23ce;
		IL_2446:
		// not recovered: Method not found @186C100
		goto IL_2455;
		IL_242a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_2438;
		IL_2438:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_2446;
		IL_241c:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_242a;
		IL_2400:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_240e;
		IL_240e:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_241c;
		IL_23f2:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_2400;
		IL_1c89:
		double num9;
		bool flag18 = num9 == 0.0;
		object obj12 = !flag18;
		double num10 = num9;
		object obj13;
		double num11 = default;
		double num14;
		object obj15 = default;
		NullReferenceException ex7 = default;
		if (obj12 == null)
		{
			if ((nint)obj13 != 18)
			{
				bool flag19 = obj13 == null;
				object obj14 = !flag19;
				if (obj14 != null)
				{
					return;
				}
			}
			List<string> list2 = _0024FuLrog;
			bool flag20 = _0024FuLrog == null;
			num11 = num9;
			if (!flag20)
			{
				nint num12 = list2._version + 1;
				list2._size = 0;
				list2._version = (int)num12;
				if (list2._size >= 1)
				{
					Array.Clear(list2._items, 0, list2._size);
					_0024TusOJa obj9 = null;
					list = null;
				}
				bool flag21 = _0024XRUsLe == null;
				num11 = num9;
				nint num2 = list2._size;
				if (!flag21)
				{
					Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).GetEnumerator();
					// not recovered: Unmanaged memory load: [3CD7D98]
					obj3 = 0;
					// not recovered: Unmanaged memory load: [3CD4DA8]
					string text2 = (string)0;
					num12 = (nint)(&enumerator);
					num2 = list2._size;
					float num13 = default;
					bool flag26 = default;
					double num15;
					while (enumerator.MoveNext())
					{
						bool flag22 = _0024soQECb == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
						num14 = 0.0;
						obj15 = 0;
						num15 = num9;
						ex7 = (NullReferenceException)(&enumerator);
						num = num13;
						list = null;
						if (flag22)
						{
							goto IL_238e;
						}
						num2 = (nint)obj3;
						bool flag23 = ((HashSet<System.__Canon>)(object)_0024soQECb).Contains((System.__Canon)num9);
						bool flag24 = !flag23;
						object obj16 = !flag24;
						if (obj16 != null)
						{
							continue;
						}
						bool flag25 = !flag26;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
						num14 = 0.0;
						obj15 = 0;
						num15 = num9;
						ex7 = (NullReferenceException)(&enumerator);
						num = num13;
						list = (List<ProductUserId>)num9;
						if (!flag25)
						{
							// not recovered: Unmanaged memory load: [v2381 @ stack_-D8 (System.Boolean)+20]
							object obj17 = (nint)0 + (nint)1;
							object obj18 = obj17 - 1;
							bool flag27 = obj18 == null;
							object obj19 = !flag27;
							bool flag28 = (nint)obj17 > 1;
							list = (List<ProductUserId>)num9;
							if (!flag28)
							{
								bool flag29 = (object)rooms == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
								num10 = 0.0;
								obj15 = 0;
								num15 = num9;
								ex7 = (NullReferenceException)(&enumerator);
								num = num13;
								list = (List<ProductUserId>)num9;
								if (flag29)
								{
									goto IL_240e;
								}
								bool flag30 = rooms._0024WGppCI;
								bool flag31 = !flag30;
								object obj20 = !flag31;
								list = null;
								if (obj20 != null)
								{
									continue;
								}
							}
							List<System.__Canon> list3 = (List<System.__Canon>)(object)_0024FuLrog;
							bool flag32 = _0024FuLrog == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
							num14 = 0.0;
							obj15 = 0;
							num15 = num9;
							ex7 = (NullReferenceException)(&enumerator);
							num = num13;
							if (!flag32)
							{
								System.__Canon[] items = list3._items;
								num12 = (nint)text2;
								int version = list3._version + 1;
								list3._version = version;
								bool flag33 = list3._items == null;
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
								num14 = 0.0;
								obj15 = 0;
								num15 = num9;
								ex7 = (NullReferenceException)(&enumerator);
								num = num13;
								if (!flag33)
								{
									version = list3._size;
									bool flag34 = list3._size < items.Length;
									object obj21 = !flag34;
									if (obj21 == null)
									{
										int size = list3._size + 1;
										list3._size = size;
										num12 = items.Length;
										bool flag35 = list3._size < items.Length;
										object obj22 = !flag35;
										enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
										num10 = 0.0;
										obj15 = 0;
										num15 = num9;
										ex7 = (NullReferenceException)(&enumerator);
										num = num13;
										if (obj22 == null)
										{
											object obj23 = list3._items + list3._size;
											object obj24 = obj23 + 32;
											obj24 = num9;
											// not recovered: Method not found @1833880
											continue;
										}
										goto IL_241c;
									}
									// not recovered: Unmanaged memory load: [v682 @ X9_v1 (Il2CppClass<System.String>)+38]
									object obj25 = 0;
									// not recovered: Unmanaged memory load: [v2314 @ X8_v45+58]
									num2 = 0;
									((List<System.__Canon>)(object)_0024FuLrog).AddWithResize((System.__Canon)num9);
									continue;
								}
							}
							goto IL_239c;
						}
						goto IL_23b8;
					}
					// not recovered: Method not found @27AFA94
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num13;
					num10 = 0.0;
					obj15 = 0;
					num15 = num9;
					num12 = unchecked((nint)null);
					ex7 = (NullReferenceException)(&enumerator);
					num = num13;
					list = null;
					ex2 = (NullReferenceException)(&enumerator);
					goto IL_2446;
				}
			}
			goto IL_23ce;
		}
		goto IL_2446;
		IL_24dd:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_24eb;
		IL_24cf:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_24dd;
		IL_2455:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_2463;
		IL_2463:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_2471;
		IL_2515:
		NullReferenceException ex12 = new NullReferenceException();
		NullReferenceException ex13;
		if ((nint)list == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			num10 = 1.0;
			obj13 = obj15;
		}
		else
		{
			bool flag36 = (nint)list != 1;
			ex13 = ex12;
			if (flag36)
			{
				goto IL_2a54;
			}
			// not recovered: Method not found @3AE3D70
			object obj26 = default;
			obj13 = obj26;
			// not recovered: Method not found @3AE3D80
			obj15 = obj26;
		}
		// not recovered: Method not found @277284C
		bool flag37 = obj13 == null;
		num9 = num10;
		int num17;
		int num16 = num17;
		int num19;
		int num18 = num19;
		int num20;
		num3 = num20;
		list = null;
		ex2 = ex7;
		if (flag37)
		{
			goto IL_1c89;
		}
		OutOfMemoryException ex14 = new OutOfMemoryException();
		list = null;
		ex13 = (NullReferenceException)(object)ex14;
		goto IL_2a54;
		IL_05fd:
		bool flag38 = _0024RInDgw == null;
		enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		value = null;
		value2 = 0f;
		enumerator2 = (List<System.__Canon>.Enumerator)0;
		num = time;
		if (!flag38)
		{
			List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)(object)_0024RInDgw).GetEnumerator();
			// not recovered: Unmanaged memory load: [3CD92E0]
			num18 = 0;
			// not recovered: Unmanaged memory load: [A1DC98]
			num = 0f;
			// not recovered: Unmanaged memory load: [3CD7478]
			num16 = 0;
			float num21 = time;
			// not recovered: Unmanaged memory load: [A1DC98]
			float num22 = num21 + 0f;
			float num23 = time + 18f;
			value = null;
			value2 = 0f;
			object obj27 = 0;
			object obj28 = 0;
			int num24 = 0;
			double num15 = 18.0;
			nint num12 = 10604544;
			object obj29 = 0;
			string text3 = default;
			List<System.__Canon>.Enumerator enumerator5 = default;
			object obj58 = default;
			while (true)
			{
				int num26;
				object obj38;
				bool flag57;
				bool flag58;
				int num27;
				int num28;
				int num29;
				bool flag59;
				bool flag60;
				float num30;
				object obj39;
				float num31;
				List<ProductUserId> list4;
				_0024TusOJa obj9;
				string text2;
				nint num2;
				if (enumerator2.MoveNext())
				{
					if (num11 == 0.0)
					{
						break;
					}
					nint num25 = (nint)num11;
					// not recovered: Unmanaged memory load: [v1692 @ X8_v53 (Il2CppClass<System.Object>)+160]
					num12 = 0;
					// not recovered: Indirect call: [v1692 @ X8_v53 (Il2CppClass<System.Object>)+160] (should have been resolved before IL gen)
					bool flag39 = obj27 == null;
					object obj30 = !flag39;
					if (obj30 == null)
					{
						obj27 = 1;
					}
					bool flag40 = _0024vTxfQv._0024bAtwjH(text3);
					if (flag40)
					{
						bool flag41 = text3 == (string)obj4;
						bool flag42 = !flag41;
						num2 = 0;
						if (!flag42)
						{
							RoomManager roomManager = rooms;
							bool flag43 = (object)rooms == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							num10 = 0.0;
							obj15 = 0;
							enumerator2 = enumerator5;
							ex7 = (NullReferenceException)(&enumerator2);
							text2 = text3;
							num2 = 0;
							list = (List<ProductUserId>)obj4;
							obj3 = num11;
							if (flag43)
							{
								goto IL_23f2;
							}
							bool flag44 = (byte)(~(roomManager._0024gFSvdO ? 1u : 0u)) != 0;
							object obj31 = !flag44;
							num2 = 0;
							if (obj31 != null)
							{
								rooms._0024lcGpPQ();
								text2 = text3;
								num2 = 0;
								obj13 = 9;
								obj3 = num11;
								goto IL_29c0;
							}
						}
					}
					bool flag45 = obj28 == null;
					object obj32 = !flag45;
					if (obj32 == null)
					{
						obj28 = 1;
					}
					bool flag46 = _0024mgHCdO._0024MAfaHi(text3);
					bool flag47 = !flag46;
					text2 = text3;
					obj3 = num11;
					if (flag47)
					{
						continue;
					}
					bool flag48 = !flag40;
					object obj33 = !flag48;
					list = null;
					if (obj33 == null)
					{
						bool flag49 = num24 == 0;
						object obj34 = !flag49;
						if (obj34 == null)
						{
							num24 = 1;
						}
						bool flag50 = _0024asCRaI._0024VcNCjz(text3);
						bool flag51 = !flag50;
						object obj35 = !flag51;
						list = null;
						if (obj35 == null)
						{
							bool flag52 = Shield._0024iIFfCF(text3);
							bool flag53 = !flag52;
							object obj36 = !flag53;
							list = null;
							if (obj36 == null)
							{
								bool flag54 = obj29 == null;
								object obj37 = !flag54;
								if (obj37 == null)
								{
									obj29 = 1;
								}
								bool flag55 = _0024SQNFQT._0024VZBShi(text3);
								bool flag56 = !flag55;
								list = null;
								num26 = num24;
								obj38 = obj29;
								flag57 = flag14;
								flag58 = flag13;
								num27 = num8;
								num28 = num7;
								num29 = num6;
								flag59 = flag12;
								flag60 = flag11;
								num30 = num5;
								obj39 = obj10;
								num31 = num;
								list4 = null;
								if (flag56)
								{
									goto IL_0ccf;
								}
							}
						}
					}
					bool flag61 = _0024vQqGAq == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num14 = 0.0;
					obj15 = 0;
					enumerator2 = enumerator5;
					ex7 = (NullReferenceException)(&enumerator2);
					text2 = text3;
					obj3 = num11;
					if (flag61)
					{
						goto IL_23aa;
					}
					// not recovered: Unmanaged memory load: [3CD5110]
					object obj40 = 0;
					obj9 = (_0024TusOJa)obj40;
					bool flag62 = ((Dictionary<System.__Canon, float>)(object)_0024vQqGAq).TryGetValue((System.__Canon)(object)text3, out value2);
					bool flag63 = !flag62;
					object obj41 = !flag63;
					num2 = (nint)(&value2);
					list4 = (List<ProductUserId>)(object)text3;
					if (obj41 == null)
					{
						bool flag64 = _0024vQqGAq == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						value2 = time;
						num10 = 0.0;
						obj15 = 0;
						enumerator2 = enumerator5;
						ex7 = (NullReferenceException)(&enumerator2);
						text2 = text3;
						num2 = (nint)(&value2);
						list = (List<ProductUserId>)(object)text3;
						obj3 = num11;
						if (flag64)
						{
							goto IL_2400;
						}
						// not recovered: Unmanaged memory load: [3CD5128]
						object obj42 = 0;
						num2 = (nint)obj42;
						((Dictionary<System.__Canon, float>)(object)_0024vQqGAq)[(System.__Canon)(object)text3] = time;
						value2 = time;
						num = time;
						list4 = (List<ProductUserId>)(object)text3;
					}
					bool flag65 = !flag40;
					object obj43 = !flag65;
					if (obj43 == null)
					{
						num = time - value2;
						bool flag66 = (double)num < 12.0;
						obj10 = !flag66;
						num5 = num - 12f;
						flag11 = num5 < 0f;
						flag12 = num5 == 0f;
						num6 = (double)num ^ 12.0;
						num7 = num ^ num5;
						num8 = num6 & num7;
						flag13 = num8 < 0;
						flag14 = !((double)num > 12.0);
						num26 = num24;
						obj38 = obj29;
						flag57 = flag14;
						flag58 = flag13;
						num27 = num8;
						num28 = num7;
						num29 = num6;
						flag59 = flag12;
						flag60 = flag11;
						num30 = num5;
						obj39 = obj10;
						num31 = num;
						if (flag14)
						{
							goto IL_0ccf;
						}
					}
					bool flag67 = (object)rooms == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					obj15 = 0;
					enumerator2 = enumerator5;
					ex7 = (NullReferenceException)(&enumerator2);
					text2 = text3;
					list = list4;
					obj3 = num11;
					if (!flag67)
					{
						rooms._0024MZudVf((ProductUserId)num11);
						text2 = text3;
						num2 = 0;
						obj3 = num11;
						continue;
					}
					goto IL_23e4;
				}
				obj13 = 18;
				goto IL_29c0;
				IL_29c0:
				// not recovered: Method not found @277284C
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num9 = 0.0;
				obj15 = 0;
				enumerator2 = enumerator5;
				ex7 = (NullReferenceException)(&enumerator2);
				list = null;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_1c89;
				IL_0ccf:
				bool flag68 = _0024soQECb == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num10 = 0.0;
				num24 = num26;
				obj15 = 0;
				enumerator2 = enumerator5;
				obj29 = obj38;
				ex7 = (NullReferenceException)(&enumerator2);
				text2 = text3;
				num = num31;
				list = list4;
				obj3 = num11;
				if (flag68)
				{
					goto IL_242a;
				}
				// not recovered: Unmanaged memory load: [3CD7D38]
				object obj44 = 0;
				num2 = (nint)obj44;
				bool flag69 = ((HashSet<System.__Canon>)(object)_0024soQECb).Add((System.__Canon)(object)text3);
				bool flag70 = _0024XRUsLe == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num10 = 0.0;
				num24 = num26;
				obj15 = 0;
				enumerator2 = enumerator5;
				obj29 = obj38;
				ex7 = (NullReferenceException)(&enumerator2);
				text2 = text3;
				num = num31;
				list = (List<ProductUserId>)(object)text3;
				obj3 = num11;
				if (flag70)
				{
					goto IL_2438;
				}
				// not recovered: Unmanaged memory load: [3CD9C48]
				object obj45 = 0;
				obj9 = (_0024TusOJa)obj45;
				if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue((System.__Canon)(object)text3, out value))
				{
					bool flag71 = value == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num26;
					obj15 = 0;
					enumerator2 = enumerator5;
					obj29 = obj38;
					ex7 = (NullReferenceException)(&enumerator2);
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num = num31;
					num2 = (nint)(&value);
					list = (List<ProductUserId>)(object)text3;
					obj3 = num11;
					if (flag71)
					{
						goto IL_2455;
					}
					((_0024TusOJa)(object)value)._0024ysGOCX = 0;
					_0024CPsshy(text3, (ProductUserId)num11, (_0024TusOJa)(object)value, time);
					bool flag72 = _0024FElLne == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num26;
					obj15 = 0;
					enumerator2 = enumerator5;
					obj29 = obj38;
					ex7 = (NullReferenceException)(&enumerator2);
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num = time;
					num2 = (nint)num11;
					list = (List<ProductUserId>)(object)text3;
					obj3 = num11;
					if (flag72)
					{
						goto IL_2463;
					}
					// not recovered: Unmanaged memory load: [3CD9CC0]
					object obj46 = 0;
					num2 = (nint)obj46;
					bool flag73 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).ContainsKey((System.__Canon)(object)text3);
					bool flag74 = !flag73;
					object obj47 = !flag74;
					list = (List<ProductUserId>)(object)text3;
					if (obj47 == null)
					{
						bool flag75 = _0024GYqiPF == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num10 = 0.0;
						num24 = num26;
						obj15 = 0;
						enumerator2 = enumerator5;
						num17 = num16;
						obj29 = obj38;
						num19 = num18;
						ex7 = (NullReferenceException)(&enumerator2);
						obj9 = (_0024TusOJa)(object)value;
						text2 = text3;
						num20 = num3;
						num = time;
						list = (List<ProductUserId>)(object)text3;
						obj3 = num11;
						if (flag75)
						{
							goto IL_24dd;
						}
						// not recovered: Unmanaged memory load: [3CD9CE8]
						object obj48 = 0;
						num2 = (nint)obj48;
						bool flag76 = ((Queue<System.__Canon>)(object)_0024GYqiPF).Contains((System.__Canon)(object)text3);
						bool flag77 = !flag76;
						object obj49 = !flag77;
						list = (List<ProductUserId>)(object)text3;
						if (obj49 == null)
						{
							bool flag78 = _0024GYqiPF == null;
							enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
							num10 = 0.0;
							num24 = num26;
							obj15 = 0;
							enumerator2 = enumerator5;
							num17 = num16;
							obj29 = obj38;
							num19 = num18;
							ex7 = (NullReferenceException)(&enumerator2);
							obj9 = (_0024TusOJa)(object)value;
							text2 = text3;
							num20 = num3;
							num = time;
							list = (List<ProductUserId>)(object)text3;
							obj3 = num11;
							if (flag78)
							{
								goto IL_24eb;
							}
							// not recovered: Unmanaged memory load: [3CD9CF0]
							object obj50 = 0;
							num2 = (nint)obj50;
							((Queue<System.__Canon>)(object)_0024GYqiPF).Enqueue((System.__Canon)(object)text3);
							list = (List<ProductUserId>)(object)text3;
						}
					}
					RoomManager roomManager2 = rooms;
					bool flag79 = (object)rooms == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num26;
					obj15 = 0;
					enumerator2 = enumerator5;
					obj29 = obj38;
					ex7 = (NullReferenceException)(&enumerator2);
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num = time;
					obj3 = num11;
					if (flag79)
					{
						goto IL_2471;
					}
					bool flag80 = (byte)(~(roomManager2._0024gFSvdO ? 1u : 0u)) != 0;
					num24 = num26;
					obj29 = obj38;
					flag14 = flag57;
					flag13 = flag58;
					num8 = num27;
					num7 = num28;
					num6 = num29;
					flag12 = flag59;
					flag11 = flag60;
					num5 = num30;
					obj10 = obj39;
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num = time;
					obj3 = num11;
					if (flag80)
					{
						continue;
					}
					bool flag81 = (byte)(~(_0024eJHNFm ? 1u : 0u)) != 0;
					num24 = num26;
					obj29 = obj38;
					flag14 = flag57;
					flag13 = flag58;
					num8 = num27;
					num7 = num28;
					num6 = num29;
					flag12 = flag59;
					flag11 = flag60;
					num5 = num30;
					obj10 = obj39;
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num = time;
					obj3 = num11;
					if (flag81)
					{
						continue;
					}
					num = _0024OrCBuW;
					bool flag82 = (double)num < 3.0;
					obj10 = !flag82;
					num5 = num - 3f;
					flag11 = num5 < 0f;
					flag12 = num5 == 0f;
					num6 = (double)num ^ 3.0;
					num7 = num ^ num5;
					num8 = num6 & num7;
					flag13 = num8 < 0;
					flag14 = !((double)num < 3.0);
					num24 = num26;
					obj29 = obj38;
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					obj3 = num11;
					if (flag14)
					{
						continue;
					}
					bool flag83 = value == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num26;
					obj15 = 0;
					enumerator2 = enumerator5;
					num17 = num16;
					obj29 = obj38;
					num19 = num18;
					ex7 = (NullReferenceException)(&enumerator2);
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num20 = num3;
					obj3 = num11;
					if (flag83)
					{
						goto IL_24f9;
					}
					// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+10]
					object obj51 = 0;
					// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+10]
					nint num32 = 0;
					// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+28]
					object obj52 = num32 - 0;
					bool flag84 = (nint)obj52 < 0;
					bool flag85 = obj52 == null;
					// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+10]
					nint num33 = 0;
					// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+28]
					object obj53 = num33 ^ 0;
					// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+10]
					object obj54 = 0 ^ obj52;
					object obj55 = obj53 & obj54;
					bool flag86 = (nint)obj55 < 0;
					bool flag87 = flag84 == flag86;
					object obj19 = !flag85;
					object obj56 = flag87 & obj19;
					object obj57 = ~obj56;
					if (obj57 != null)
					{
						// not recovered: Unmanaged memory load: [v128 @ stack_-B8_v23 (System.__Canon)+28]
						obj51 = 0;
					}
					num = time - (float)obj51;
					bool flag88 = num < 1.1274813E+09f;
					obj10 = !flag88;
					num5 = num - 1.1274813E+09f;
					flag11 = num5 < 0f;
					flag12 = num5 == 0f;
					num6 = num ^ 0x43340000;
					num7 = num ^ num5;
					num8 = num6 & num7;
					flag13 = num8 < 0;
					flag14 = !(num > 1.1274813E+09f);
					num24 = num26;
					num15 = 1127481344.0;
					obj29 = obj38;
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					obj3 = num11;
					if (flag14)
					{
						continue;
					}
					bool flag89 = (object)rooms == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num26;
					obj15 = 0;
					num15 = 1127481344.0;
					enumerator2 = enumerator5;
					num17 = num16;
					obj29 = obj38;
					num19 = num18;
					ex7 = (NullReferenceException)(&enumerator2);
					obj9 = (_0024TusOJa)(object)value;
					text2 = text3;
					num20 = num3;
					obj3 = num11;
					if (flag89)
					{
						goto IL_2507;
					}
					string text4 = rooms._0024kDMGGA();
					string text5 = _0024RNniif;
					bool flag90 = text4 == text5;
					bool flag91 = !flag90;
					num24 = num26;
					num15 = 1127481344.0;
					obj29 = obj38;
					obj9 = (_0024TusOJa)(object)value;
					text2 = text4;
					num2 = 0;
					obj3 = num11;
					if (flag91)
					{
						continue;
					}
					bool flag92 = (object)rooms == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num26;
					obj15 = 0;
					num15 = 1127481344.0;
					enumerator2 = enumerator5;
					num17 = num16;
					obj29 = obj38;
					num19 = num18;
					ex7 = (NullReferenceException)(&enumerator2);
					obj9 = (_0024TusOJa)(object)value;
					text2 = text4;
					num20 = num3;
					num2 = 0;
					list = (List<ProductUserId>)(object)text5;
					obj3 = num11;
					if (!flag92)
					{
						rooms._0024MZudVf((ProductUserId)num11);
						num24 = num26;
						num15 = 1127481344.0;
						obj29 = obj38;
						obj9 = (_0024TusOJa)(object)value;
						text2 = text4;
						num2 = 0;
						obj3 = num11;
						continue;
					}
					goto IL_2515;
				}
				bool flag93 = num3 < 0;
				obj10 = !flag93;
				flag11 = num3 < 0;
				flag12 = num3 == 0;
				num7 = num3 ^ num3;
				num8 = num3 & num7;
				flag13 = num8 < 0;
				num19 = num3 - 1;
				flag14 = num3 <= 0;
				if (!flag14)
				{
					bool flag94 = _0024XRUsLe == null;
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					num10 = 0.0;
					num24 = num16;
					obj15 = 0;
					enumerator2 = enumerator5;
					num17 = num18;
					obj29 = obj38;
					ex7 = (NullReferenceException)(&enumerator2);
					text2 = text3;
					num20 = num3;
					num = num31;
					num2 = (nint)(&value);
					list = (List<ProductUserId>)(object)text3;
					obj3 = num11;
					if (!flag94)
					{
						// not recovered: Method not found @26BEC84
						bool flag95 = obj58 == null;
						object obj59 = !flag95;
						if (obj59 == null)
						{
							_0024ebuTcU = time;
						}
						bool flag96 = _0024vWSZiV == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num10 = 0.0;
						num24 = num16;
						obj15 = 0;
						enumerator2 = enumerator5;
						num17 = num18;
						obj29 = obj38;
						ex7 = (NullReferenceException)(&enumerator2);
						text2 = text3;
						num20 = num3;
						num = num31;
						num2 = (nint)(&value);
						list = null;
						obj3 = num11;
						if (flag96)
						{
							goto IL_24b3;
						}
						// not recovered: Unmanaged memory load: [3CD9CC8]
						object obj60 = 0;
						obj9 = (_0024TusOJa)obj60;
						((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV)[(System.__Canon)(object)text3] = (System.__Canon)num11;
						// not recovered: Unmanaged memory load: [3CD9CF8]
						object obj61 = 0;
						object obj62 = new object();
						bool flag97 = obj62 == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num10 = 0.0;
						num24 = num16;
						obj15 = 0;
						enumerator2 = enumerator5;
						num17 = num18;
						obj29 = obj38;
						ex7 = (NullReferenceException)(&enumerator2);
						text2 = text3;
						num20 = (int)obj62;
						num = num31;
						num2 = (nint)num11;
						list = null;
						obj3 = num11;
						if (flag97)
						{
							goto IL_24a5;
						}
						// not recovered: Unmanaged memory load: [A1DCDC]
						float num34 = UnityEngine.Random.Range(0f, 0f);
						num = time + num34;
						bool flag98 = (byte)(int)(~_0024XRUsLe) != 0;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num10 = 0.0;
						num24 = num16;
						obj15 = 0;
						// not recovered: Unmanaged memory load: [A1DCDC]
						num15 = 0.0;
						enumerator2 = enumerator5;
						num17 = num18;
						obj29 = obj38;
						ex7 = (NullReferenceException)(&enumerator2);
						text2 = text3;
						num20 = (int)obj62;
						num2 = (nint)num11;
						list = null;
						obj3 = num11;
						if (flag98)
						{
							goto IL_2497;
						}
						// not recovered: Unmanaged memory load: [3CD9CD0]
						object obj63 = 0;
						obj9 = (_0024TusOJa)obj63;
						((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe)[(System.__Canon)(object)text3] = (System.__Canon)obj62;
						_0024wFmblS((ProductUserId)num11);
						bool flag99 = _0024GYqiPF == null;
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						num10 = 0.0;
						num24 = num16;
						obj15 = 0;
						// not recovered: Unmanaged memory load: [A1DCDC]
						num15 = 0.0;
						enumerator2 = enumerator5;
						num17 = num18;
						obj29 = obj38;
						ex7 = (NullReferenceException)(&enumerator2);
						text2 = text3;
						num20 = (int)obj62;
						num2 = (nint)obj62;
						list = (List<ProductUserId>)num11;
						obj3 = num11;
						if (!flag99)
						{
							// not recovered: Unmanaged memory load: [3CD9CF0]
							object obj64 = 0;
							num2 = (nint)obj64;
							((Queue<System.__Canon>)(object)_0024GYqiPF).Enqueue((System.__Canon)(object)text3);
							num24 = num26;
							// not recovered: Unmanaged memory load: [A1DCDC]
							num15 = 0.0;
							obj29 = obj38;
							num6 = num3;
							num5 = num3;
							text2 = text3;
							num3 = num19;
							obj3 = num11;
							continue;
						}
						goto IL_24c1;
					}
					goto IL_24cf;
				}
				_0024pEzvlL = num22;
				num24 = num26;
				obj29 = obj38;
				num6 = num3;
				num5 = num3;
				text2 = text3;
				num3 = num19;
				num = num31;
				num2 = (nint)(&value);
				obj3 = num11;
			}
			NullReferenceException ex15 = new NullReferenceException();
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			num14 = 0.0;
			obj15 = 0;
			enumerator2 = enumerator5;
			ex7 = (NullReferenceException)(&enumerator2);
			list = null;
			obj3 = num11;
			goto IL_238e;
		}
		goto IL_23ce;
		IL_2507:
		NullReferenceException ex16 = new NullReferenceException();
		goto IL_2515;
		IL_24f9:
		NullReferenceException ex17 = new NullReferenceException();
		goto IL_2507;
		IL_2497:
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_24a5;
		IL_23b8:
		NullReferenceException ex19 = new NullReferenceException();
		num11 = num14;
		goto IL_23ce;
		IL_24eb:
		NullReferenceException ex20 = new NullReferenceException();
		goto IL_24f9;
		IL_23ce:
		NullReferenceException ex21 = new NullReferenceException();
		num10 = num11;
		goto IL_23e4;
		IL_23aa:
		NullReferenceException ex22 = new NullReferenceException();
		goto IL_23b8;
		IL_239c:
		NullReferenceException ex23 = new NullReferenceException();
		goto IL_23aa;
		IL_23e4:
		NullReferenceException ex24 = new NullReferenceException();
		goto IL_23f2;
		IL_2a54:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_238e:
		NullReferenceException ex25 = new NullReferenceException();
		goto IL_239c;
		IL_2471:
		NullReferenceException ex26 = new NullReferenceException();
		num17 = num16;
		num19 = num18;
		num20 = num3;
		goto IL_2497;
		IL_24a5:
		NullReferenceException ex27 = new NullReferenceException();
		goto IL_24b3;
		IL_24b3:
		NullReferenceException ex28 = new NullReferenceException();
		goto IL_24c1;
		IL_24c1:
		NullReferenceException ex29 = new NullReferenceException();
		goto IL_24cf;
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x1AB19F8", Offset = "0x1AAD9F8", Length = "0x150")]
	private void _0024CPsshy(string _1, ProductUserId _2, _0024TusOJa _3, float _4)
	{
		if (_3._0024BBvXbe > 0f)
		{
			bool flag = _3._0024BBvXbe < _4;
			object obj = !flag;
			float num = _3._0024BBvXbe - _4;
			bool flag2 = num == 0f;
			object obj2 = !flag2;
			object obj3 = obj & obj2;
			if (obj3 == null)
			{
				_3._0024BBvXbe = 0f;
				float num2 = _4 + 18f;
				_3._0024ufFFFF = num2;
				goto IL_02e4;
			}
		}
		if (_3._0024BTGXMU > _3._0024CvoZlE)
		{
			float num3 = _4 - _3._0024BTGXMU;
			if ((double)num3 < 7.0)
			{
				_3._0024zEJgQf = 0;
				return;
			}
		}
		if (_3._0024ufFFFF > _4)
		{
			return;
		}
		double num4 = (double)(++_3._0024zEJgQf) * 6.0;
		double num5 = num4 + 16.0;
		// not recovered: Not implemented instruction: "Instruction FMINNM not yet implemented."
		double num6 = num5 + (double)_4;
		_3._0024ufFFFF = (float)num6;
		if (!(_3._0024BTGXMU > _3._0024CvoZlE))
		{
			bool flag3 = (byte)(~(_0024TbmRRk ? 1u : 0u)) != 0;
			object obj4 = !flag3;
			if (obj4 == null)
			{
				_0024emeWtb();
			}
		}
		string strA = _0024RNniif;
		int num7 = string.CompareOrdinal(strA, _1);
		int num8 = ~num7;
		int num9 = num7 >> 31;
		int num10 = num8 >> 31;
		int num11 = (int)(_3._0024zEJgQf & 0x80000003L);
		int num12 = ((num11 != 3) ? num9 : num10);
		if (num12 != 0)
		{
			_0024ErhQqs(_2);
		}
		goto IL_02e4;
		IL_02e4:
		_0024wFmblS(_2);
		int _5 = _0024ubpXtf(_0024QMccmT);
		_0024VGfhwH(_1, _5);
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x1AB1B50", Offset = "0x1AADB50", Length = "0x34")]
	private void _0024BQjlhF(string _1)
	{
		int _2 = _0024ubpXtf(_0024QMccmT);
		_0024VGfhwH(_1, _2);
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1AB0A94", Offset = "0x1AACA94", Length = "0xB8")]
	private void _0024VGfhwH(string _1, int _2)
	{
		bool flag = _0024DoUTDR == null;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null && ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
		{
			_0024UpnyZh((ProductUserId)(object)value, 2, _2, PacketReliability.ReliableUnordered);
			_0024HWLGTM(_1, _0024QMccmT, _2, _4: true);
		}
	}

	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x1AB1CC4", Offset = "0x1AADCC4", Length = "0x58")]
	private bool _0024mLXlny(_0024TusOJa _1)
	{
		float time = Time.time;
		if (_1 != null)
		{
			float num = time - _1._0024BTGXMU;
			if ((double)num > 6.0)
			{
				float time2 = Time.time;
				float num2 = time2 - _1._0024CvoZlE;
				float num3 = num2 - 8f;
				bool flag = num3 < 0f;
				bool flag2 = num3 == 0f;
				object obj = (double)num2 ^ 8.0;
				object obj2 = num2 ^ num3;
				object obj3 = obj & obj2;
				bool flag3 = (nint)obj3 < 0;
				bool flag4 = flag == flag3;
				object obj4 = !flag2;
				return (byte)((flag4 & obj4) ? 1 : 0) != 0;
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x1AB1D1C", Offset = "0x1AADD1C", Length = "0x54")]
	private static bool _0024mfxHuC(byte _1)
	{
		int num = _1 & 0xFF;
		bool flag = num < 40;
		object obj = !flag;
		object obj2 = ~obj;
		bool result = true;
		if (obj2 == null)
		{
			object obj3 = _1 - 45;
			object obj4 = obj3 & 0xFF;
			bool flag2 = (nint)obj4 < 5;
			object obj5 = !flag2;
			object obj6 = ~obj5;
			result = true;
			if (obj6 == null)
			{
				object obj7 = _1 - 51;
				object obj8 = obj7 >> 1;
				object obj9 = obj8 & 0x7F;
				object obj10 = obj9 | obj7;
				object obj11 = obj10 & 0xFF;
				bool flag3 = (nint)obj11 < 5;
				object obj12 = !flag3;
				object obj13 = obj11 - 5;
				bool flag4 = obj13 == null;
				object obj14 = !flag4;
				object obj15 = obj12 & obj14;
				if (obj15 != null)
				{
					return false;
				}
				object obj16 = 39 >> (int)obj10;
				result = (byte)(obj16 & 1) != 0;
			}
		}
		return result;
	}

	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x1AAD498", Offset = "0x1AA9498", Length = "0x154")]
	private void _0024HWLGTM(string _1, byte[] _2, int _3, bool _4)
	{
		if (_3 < 1)
		{
			return;
		}
		if (_2 != null)
		{
			bool flag = _2[0] < 40;
			object obj = !flag;
			object obj2 = ~obj;
			if (obj2 == null)
			{
				object obj3 = _2[0] - 45;
				object obj4 = obj3 & 0xFF;
				bool flag2 = (nint)obj4 < 5;
				object obj5 = !flag2;
				object obj6 = ~obj5;
				if (obj6 == null)
				{
					object obj7 = _2[0] - 51;
					object obj8 = obj7 >> 1;
					object obj9 = obj8 & 0x7F;
					object obj10 = obj9 | obj7;
					object obj11 = obj10 & 0xFF;
					bool flag3 = (nint)obj11 < 5;
					object obj12 = !flag3;
					object obj13 = obj11 - 5;
					bool flag4 = obj13 == null;
					object obj14 = !flag4;
					object obj15 = obj12 & obj14;
					if (obj15 != null)
					{
						return;
					}
					object obj16 = 1 << (int)obj11;
					object obj17 = obj16 & 0x27;
					if (obj17 == null)
					{
						return;
					}
				}
			}
			if (_0024XRUsLe != null)
			{
				bool flag5 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue((System.__Canon)(object)_1, out System.__Canon value);
				if (flag5 && ((PlayerNetwork)flag5)._0024mLXlny((_0024TusOJa)(object)value))
				{
					string text = _0024gjfdTG(_1, (_0024TusOJa)(object)value);
					if (text != null)
					{
						_0024spzBmv(text, _1, 0, _2, 0, _3, _4);
					}
				}
				return;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x1AB1D70", Offset = "0x1AADD70", Length = "0x428")]
	private unsafe string _0024gjfdTG(string _1, _0024TusOJa _2)
	{
		float time = Time.time;
		bool flag = _2 == null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		float num = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
		float num2 = time;
		System.__Canon value = null;
		_0024TusOJa obj = _2;
		string text = _1;
		object obj2 = 66646016;
		float num3 = default;
		string result;
		nint num4;
		if (!flag)
		{
			obj2 = _2 + 48;
			bool flag2 = obj2 == null;
			num2 = time;
			value = null;
			obj = _2;
			if (!flag2)
			{
				bool flag3 = _0024XRUsLe == null;
				enumerator = enumerator2;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
				num2 = time;
				value = null;
				obj = _2;
				text = (string)obj2;
				num3 = time;
				if (flag3)
				{
					goto IL_09aa;
				}
				// not recovered: Unmanaged memory load: [3CD9C48]
				object obj3 = 0;
				num4 = (nint)obj3;
				bool flag4 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue((System.__Canon)obj2, out value);
				bool flag5 = !flag4;
				num2 = time;
				obj = (_0024TusOJa)(&value);
				if (!flag5)
				{
					bool flag6 = value == null;
					enumerator = enumerator2;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
					num2 = time;
					obj = (_0024TusOJa)(&value);
					text = (string)obj2;
					num3 = time;
					if (flag6)
					{
						goto IL_09aa;
					}
					float num5 = time;
					// not recovered: Unmanaged memory load: [v204 @ stack_-58_v5 (System.__Canon)+10]
					num = num5 - 0f;
					bool flag7 = (double)num < 3.0;
					num2 = 3f;
					obj = (_0024TusOJa)(&value);
					if (flag7)
					{
						num = time - _2._0024tNYEOv;
						if (!((double)num < 3.0))
						{
							num2 = _2._0024QUecmH;
							bool flag8 = !(time < _2._0024QUecmH);
							obj = (_0024TusOJa)(&value);
							if (flag8)
							{
								goto IL_01a5;
							}
						}
						result = (string)obj2;
						goto IL_0bc0;
					}
				}
			}
			goto IL_01a5;
		}
		goto IL_09aa;
		IL_01a5:
		List<string> list = _0024uIDtxU;
		bool flag9 = _0024uIDtxU == null;
		enumerator = enumerator2;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
		text = (string)obj2;
		num3 = time;
		Comparison<System.__Canon> comparison = default;
		object obj6 = default;
		object obj10 = default;
		IndexOutOfRangeException ex2 = default;
		IndexOutOfRangeException ex5;
		if (!flag9)
		{
			int num6 = list._size;
			int num7 = list._version + 1;
			list._size = 0;
			list._version = num7;
			bool flag10 = list._size < 1;
			text = (string)obj2;
			if (!flag10)
			{
				Array.Clear(list._items, 0, list._size);
				num4 = unchecked((nint)null);
				text = null;
			}
			bool flag11 = _0024XRUsLe == null;
			enumerator = enumerator2;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			IndexOutOfRangeException ex = (IndexOutOfRangeException)num7;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num;
			obj = (_0024TusOJa)num6;
			num3 = time;
			if (!flag11)
			{
				// not recovered: Unmanaged memory load: [3CD4DA8]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD9D88]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD9D98]
				comparison = (Comparison<System.__Canon>)0;
				// not recovered: Unmanaged memory load: [3CD9D90]
				obj6 = 0;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).GetEnumerator();
				ex = (IndexOutOfRangeException)(&enumerator3);
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator7 = default;
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator6 = enumerator7;
				object obj7 = default;
				while (enumerator3.MoveNext())
				{
					bool flag12 = (string)enumerator2 != _1;
					bool flag13 = !flag12;
					num6 = 0;
					if (flag13)
					{
						continue;
					}
					if (obj7 != null)
					{
						float num8 = time;
						// not recovered: Unmanaged memory load: [v602 @ stack_-88+10]
						num2 = num8 - 0f;
						bool flag14 = !((double)num2 < 2.0);
						enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num2;
						num6 = 0;
						if (flag14)
						{
							continue;
						}
						List<System.__Canon> list2 = (List<System.__Canon>)(object)_0024uIDtxU;
						if (_0024uIDtxU != null)
						{
							System.__Canon[] items = list2._items;
							ex = (IndexOutOfRangeException)obj4;
							int version = list2._version + 1;
							list2._version = version;
							if (list2._items != null)
							{
								version = list2._size;
								bool flag15 = list2._size < items.Length;
								object obj8 = !flag15;
								if (obj8 == null)
								{
									int size = list2._size + 1;
									list2._size = size;
									ex = (IndexOutOfRangeException)items.Length;
									bool flag16 = list2._size < items.Length;
									object obj9 = !flag16;
									enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
									enumerator3 = enumerator7;
									obj10 = 0;
									ex2 = (IndexOutOfRangeException)(&enumerator3);
									enumerator4 = enumerator2;
									obj = null;
									text = _1;
									num3 = time;
									if (obj9 == null)
									{
										object obj11 = list2._items + list2._size;
										object obj12 = obj11 + 32;
										obj12 = enumerator2;
										// not recovered: Method not found @1833880
										enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num2;
										num6 = 0;
										continue;
									}
									goto IL_09b8;
								}
								object stackTrace = ((Exception)ex)._stackTrace;
								// not recovered: Unmanaged memory load: [v480 @ X8_v30 (System.Object)+58]
								num6 = 0;
								((List<System.__Canon>)(object)_0024uIDtxU).AddWithResize((System.__Canon)enumerator2);
								enumerator6 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num2;
								continue;
							}
						}
					}
					else
					{
						NullReferenceException ex3 = new NullReferenceException();
						num2 = (float)enumerator6;
					}
					NullReferenceException ex4 = new NullReferenceException();
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					enumerator3 = enumerator7;
					obj10 = 0;
					ex2 = (IndexOutOfRangeException)(&enumerator3);
					enumerator4 = enumerator2;
					obj = null;
					text = _1;
					num3 = time;
					goto IL_09aa;
				}
				// not recovered: Method not found @27AFA94
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				enumerator3 = enumerator7;
				obj10 = 0;
				ex2 = (IndexOutOfRangeException)(&enumerator3);
				enumerator4 = enumerator2;
				num2 = (float)enumerator6;
				obj = (_0024TusOJa)num6;
				text = null;
				num3 = time;
				ex5 = (IndexOutOfRangeException)(&enumerator3);
				goto IL_0617;
			}
		}
		goto IL_09aa;
		IL_0bc5:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
		IL_09c6:
		// not recovered: Method not found @186C100
		object obj13;
		OutOfMemoryException ex6;
		if ((nint)text == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj13 = obj10;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
		}
		else
		{
			bool flag17 = (nint)text != 1;
			OutOfMemoryException ex7 = default;
			ex6 = ex7;
			if (flag17)
			{
				goto IL_0bc5;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj13 = obj14;
			// not recovered: Method not found @3AE3D80
			obj10 = obj14;
		}
		// not recovered: Method not found @27AFA94
		bool flag18 = obj13 == null;
		text = null;
		ex5 = ex2;
		if (flag18)
		{
			goto IL_0617;
		}
		OutOfMemoryException ex8 = new OutOfMemoryException();
		ex6 = ex8;
		text = null;
		goto IL_0bc5;
		IL_0617:
		bool flag19 = enumerator == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj15 = !flag19;
		if (obj15 != null)
		{
			goto IL_09c6;
		}
		List<System.__Canon> list3 = (List<System.__Canon>)(object)_0024uIDtxU;
		if (_0024uIDtxU == null)
		{
			goto IL_09aa;
		}
		List<string> list5;
		int num11;
		List<System.__Canon> list6;
		string text2;
		if (list3._size != 0)
		{
			Comparison<System.__Canon> comparison2 = new Comparison<System.__Canon>(null, (IntPtr)comparison);
			obj = (_0024TusOJa)obj6;
			((List<System.__Canon>)(object)_0024uIDtxU).Sort(comparison2);
			List<System.__Canon> list4 = (List<System.__Canon>)(object)_0024uIDtxU;
			if (obj2 != null)
			{
				bool flag20 = _0024uIDtxU == null;
				comparison = comparison2;
				num4 = unchecked((nint)null);
				text = (string)obj2;
				if (flag20)
				{
					goto IL_09aa;
				}
				// not recovered: Unmanaged memory load: [3CD7F08]
				object obj16 = 0;
				obj = (_0024TusOJa)obj16;
				int num9 = ((List<System.__Canon>)(object)_0024uIDtxU).IndexOf((System.__Canon)obj2);
				list5 = _0024uIDtxU;
				int num10 = (int)(num9 & 0x80000000L);
				bool flag21 = num10 == 0;
				object obj17 = !flag21;
				if (obj17 == null)
				{
					num11 = num9 + 1;
					list6 = (List<System.__Canon>)(object)_0024uIDtxU;
					text2 = (string)(object)comparison2;
					text = (string)obj2;
					goto IL_0b96;
				}
				list4 = (List<System.__Canon>)(object)_0024uIDtxU;
			}
			string text3 = _0024RNniif;
			// not recovered: Unmanaged memory load: [3CD4C58]
			object obj18 = 0;
			object obj19 = obj18;
			// not recovered: Unmanaged memory load: [v693 @ X8_v18+DC]
			IndexOutOfRangeException ex = (IndexOutOfRangeException)0;
			num11 = Start(text3, _1);
			list5 = _0024uIDtxU;
			list6 = list4;
			text2 = text3;
			text = _1;
			goto IL_0b96;
		}
		obj2 = 0;
		// not recovered: Method not found @1833880
		result = null;
		goto IL_0bc0;
		IL_0bc0:
		return result;
		IL_09b8:
		ex5 = new IndexOutOfRangeException();
		goto IL_09c6;
		IL_0b96:
		bool flag22 = list5 == null;
		comparison = (Comparison<System.__Canon>)(object)text2;
		num4 = unchecked((nint)null);
		if (!flag22)
		{
			bool flag23 = list6 == null;
			comparison = (Comparison<System.__Canon>)(object)text2;
			num4 = unchecked((nint)null);
			if (!flag23)
			{
				int num12 = num11 / list5._size;
				object obj20 = num12 * list5._size;
				int index = num11 - obj20;
				System.__Canon _Canon = list6[index];
				_2._0024RsPdnp = (string)(object)_Canon;
				// not recovered: Method not found @1833880
				result = _2._0024RsPdnp;
				float num13 = num3 + 4f;
				_2._0024QUecmH = num13;
				goto IL_0bc0;
			}
		}
		goto IL_09aa;
		IL_09aa:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_09b8;
	}

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x1AB2414", Offset = "0x1AAE414", Length = "0x98")]
	private static int Start(string _1, string _2)
	{
		uint num = _0024MqCrme(_1);
		uint num2 = _0024MqCrme(_2);
		int num3 = (int)(num2 ^ num);
		object obj = num3 * 63849861;
		object obj2 = obj >> 32;
		object obj3 = num3 - obj2;
		object obj4 = obj2 + obj3;
		object obj5 = obj4 >> 9;
		object obj6 = obj5 * 1009;
		return num3 - obj6;
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x1AB24AC", Offset = "0x1AAE4AC", Length = "0xAC")]
	private static uint _0024MqCrme(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		string text = (string)((_1 != null) ? _1 : obj);
		if (text != null)
		{
			bool flag = text._stringLength < 1;
			object obj2 = 2166136261L;
			if (!flag)
			{
				int num = 0;
				do
				{
					char c = text[num];
					int num2 = c & 0xFFFF;
					num++;
					int num3 = (int)(0x811C9DC5L ^ num2);
					obj2 = num3 * 16777619;
				}
				while (num < text._stringLength);
			}
			return (uint)(obj2 ^ obj2);
		}
		NullReferenceException ex = new NullReferenceException();
		return (uint)(int)ex;
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x1AB2198", Offset = "0x1AAE198", Length = "0x27C")]
	private unsafe void _0024spzBmv(string _1, string _2, byte _3, byte[] _4, int _5, int _6, bool _7)
	{
		if (_0024vWSZiV != null)
		{
			// not recovered: Unmanaged memory load: [3CD98B0]
			object obj = 0;
			if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).TryGetValue((System.__Canon)(object)_1, out System.__Canon _))
			{
				return;
			}
			Encoding aSCII = Encoding.ASCII;
			if (aSCII != null)
			{
				nint num = (nint)aSCII;
				// not recovered: Indirect call: [v357 @ X8_v8 (Il2CppClass<System.Text.Encoding>)+1E0] (should have been resolved before IL gen)
				object obj2 = default;
				if ((nint)obj2 > 64)
				{
					return;
				}
				object obj3 = _6 + obj2;
				object obj4 = obj3 + 3;
				if ((nint)obj4 > 1170)
				{
					return;
				}
				if (_0024LrUuEK != null)
				{
					bool flag = !_7;
					byte[] array = default;
					array[0] = 50;
					object obj5 = !flag;
					object obj6 = ~obj5;
					object obj7 = ((obj6 != null) ? ((object)0) : ((object)2));
					if (_0024LrUuEK != null)
					{
						int num2 = obj7 | _3;
						byte[] array2 = default;
						array2[1] = (byte)num2;
						byte[] array3 = _0024LrUuEK;
						if (_0024LrUuEK != null)
						{
							bool flag2 = array3.Length < 2;
							object obj8 = !flag2;
							object obj9 = array3.Length - 2;
							bool flag3 = obj9 == null;
							object obj10 = ~obj8;
							object obj11 = obj10 | flag3;
							if (obj11 != null)
							{
								goto IL_036e;
							}
							array3[2] = (byte)(int)obj2;
							Encoding aSCII2 = Encoding.ASCII;
							if (_2 != null && aSCII2 != null)
							{
								nint num3 = (nint)aSCII2;
								// not recovered: Indirect call: [v439 @ X8_v14 (Il2CppClass<System.Text.Encoding>)+250] (should have been resolved before IL gen)
								int num4 = obj2 + 3;
								Buffer.BlockCopy(_4, _5, _0024LrUuEK, num4, _6);
								// not recovered: Method not found @1833880
								ProductUserId productUserId = default;
								object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 8));
								// not recovered: Method not found @1833880
								object obj13 = default;
								SocketId? socketId = (SocketId)(&obj13);
								object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 32));
								// not recovered: Method not found @1833880
								object obj15 = num4 + _6;
								// not recovered: Method not found @2724860
								object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 64));
								// not recovered: Method not found @1833880
								bool flag4 = !_7;
								object obj17 = !flag4;
								object obj18 = ~obj17;
								if (obj18 == null)
								{
								}
								// not recovered: Method not found @3AE3D60
								if ((object)_0024DoUTDR != null)
								{
									SendPacketOptions options = default;
									Result result = _0024DoUTDR.SendPacket(ref options);
									return;
								}
							}
						}
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_036e;
		IL_036e:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x1AB2558", Offset = "0x1AAE558", Length = "0x270")]
	private void _0024yQFPLk(string _1, byte[] _2, int _3)
	{
		if (_3 < 4)
		{
			return;
		}
		if (_2 == null)
		{
			goto IL_05ee;
		}
		bool flag = _2.Length < 2;
		object obj = !flag;
		object obj2 = _2.Length - 2;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null)
		{
			int num = _2[2] + 3;
			int num2 = _3 - num;
			bool flag3 = num2 < num;
			object obj5 = !flag3;
			object obj6 = num2 - num;
			bool flag4 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag4;
			if (obj8 != null)
			{
				return;
			}
			bool flag5 = num < _2.Length;
			object obj9 = !flag5;
			if (obj9 == null)
			{
				object obj10 = _2 + num;
				// not recovered: Unmanaged memory load: [v351 @ X8_v9+20]
				bool flag6 = (nint)0 < (nint)40;
				object obj11 = !flag6;
				object obj12 = ~obj11;
				if (obj12 == null)
				{
					// not recovered: Unmanaged memory load: [v351 @ X8_v9+20]
					object obj13 = -45;
					object obj14 = obj13 & 0xFF;
					bool flag7 = (nint)obj14 < 5;
					object obj15 = !flag7;
					object obj16 = ~obj15;
					if (obj16 == null)
					{
						// not recovered: Unmanaged memory load: [v351 @ X8_v9+20]
						object obj17 = -51;
						object obj18 = obj17 >> 1;
						object obj19 = obj18 & 0x7F;
						object obj20 = obj19 | obj17;
						object obj21 = obj20 & 0xFF;
						bool flag8 = (nint)obj21 < 5;
						object obj22 = !flag8;
						object obj23 = obj21 - 5;
						bool flag9 = obj23 == null;
						object obj24 = !flag9;
						object obj25 = obj22 & obj24;
						if (obj25 != null)
						{
							return;
						}
						object obj26 = 1 << (int)obj21;
						object obj27 = obj26 & 0x27;
						if (obj27 == null)
						{
							return;
						}
					}
				}
				Encoding aSCII = Encoding.ASCII;
				if (aSCII != null)
				{
					nint num3 = (nint)aSCII;
					// not recovered: Indirect call: [v207 @ X8_v11 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
					string text = default;
					bool flag10 = text == _1;
					bool flag11 = !flag10;
					object obj28 = !flag11;
					if (obj28 != null)
					{
						return;
					}
					if (_0024XRUsLe != null)
					{
						// not recovered: Unmanaged memory load: [3CD9C48]
						object obj29 = 0;
						bool flag12 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue((System.__Canon)(object)text, out System.__Canon value);
						if (!flag12)
						{
							return;
						}
						int num4 = _2[1] & 1;
						bool flag13 = num4 == 0;
						object obj30 = !flag13;
						if (obj30 == null)
						{
							float time = Time.time;
							float num5 = time - _0024BJOAFD;
							if ((double)num5 > 1.0)
							{
								float time2 = Time.time;
								_0024zLHVeD = 0;
								_0024BJOAFD = time2;
							}
							float time3 = Time.time;
							if (value != null)
							{
								float num6 = time3;
								// not recovered: Unmanaged memory load: [v81 @ stack_-48_v5 (System.__Canon)+10]
								float num7 = num6 - 0f;
								if (!((double)num7 > 3.0))
								{
									int num8 = ++_0024zLHVeD;
									int num9 = _2[1] & 2;
									bool flag14 = num9 == 0;
									object obj31 = !flag14;
									if (obj31 != null || num8 <= 400)
									{
										int num10 = _2[1] >> 1;
										bool _4 = (byte)(num10 & 1) != 0;
										_0024spzBmv(text, _1, 1, _2, num, num2, _4);
									}
								}
								return;
							}
						}
						else
						{
							if (!((PlayerNetwork)flag12)._0024mLXlny((_0024TusOJa)(object)value))
							{
								return;
							}
							float time4 = Time.time;
							if (value != null && value != null)
							{
								object obj32 = value + 48;
								obj32 = _1;
								// not recovered: Method not found @1833880
								Buffer.BlockCopy(_2, num, _0024WdmTvR, 0, num2);
								_0024VTiOnS(text, _0024WdmTvR, num2);
								return;
							}
						}
					}
				}
				goto IL_05ee;
			}
		}
		goto IL_05fc;
		IL_05fc:
		throw new IndexOutOfRangeException();
		IL_05ee:
		NullReferenceException ex = new NullReferenceException();
		goto IL_05fc;
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x1AAFFC8", Offset = "0x1AABFC8", Length = "0x154")]
	private void _0024mTuEtN()
	{
		Queue<string> queue = _0024GYqiPF;
		if (queue._size == 0)
		{
			return;
		}
		float time = Time.time;
		if (!(time < _0024KlAWMF))
		{
			float time2 = Time.time;
			float num = time2;
			// not recovered: Unmanaged memory load: [A1D9F8]
			float num2 = num + 0f;
			_0024KlAWMF = num2;
			System.__Canon _Canon = ((Queue<System.__Canon>)(object)_0024GYqiPF).Dequeue();
			if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).ContainsKey(_Canon))
			{
				RemotePlayer remotePlayer = _0024sGSQBM((string)(object)_Canon);
				_0024asCRaI._0024cbvjjv((string)(object)_Canon);
				_0024fEzwKg._0024wyQqwn((string)(object)_Canon);
				int _ = _0024ubpXtf(_0024QMccmT);
				_0024VGfhwH((string)(object)_Canon, _);
			}
		}
	}

	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1AB33B0", Offset = "0x1AAF3B0", Length = "0x198")]
	private unsafe void OnApplicationPause(bool _1)
	{
		bool flag2 = default;
		bool flag = !flag2;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		float time = Time.time;
		_0024poRTAn = time;
		object obj3 = default;
		object obj4 = default;
		NullReferenceException ex = default;
		object obj5;
		NullReferenceException ex2;
		if (_0024XRUsLe != null)
		{
			// not recovered: Unmanaged memory load: [3CD9DC8]
			object obj2 = 0;
			flag2 = (byte)(int)obj2 != 0;
			Dictionary<System.__Canon, System.__Canon>.ValueCollection values = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).Values;
			if (values != null)
			{
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator = values.GetEnumerator();
				Dictionary<System.__Canon, System.__Canon>.ValueCollection.Enumerator enumerator2 = default;
				if (!enumerator2.MoveNext())
				{
					// not recovered: Method not found @27B0764
					obj3 = 0;
					obj4 = 0;
					ex = (NullReferenceException)(&enumerator2);
					flag2 = false;
					ex2 = (NullReferenceException)(&enumerator2);
					obj5 = 5;
					goto IL_034f;
				}
				object obj6 = 0;
				time = Time.time;
				NullReferenceException ex3 = new NullReferenceException();
				obj3 = 0;
				obj4 = 0;
				ex = (NullReferenceException)(&enumerator2);
				flag2 = false;
			}
		}
		ex2 = new NullReferenceException();
		goto IL_01b4;
		IL_032c:
		// not recovered: Method not found @15D4D00
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_034f:
		bool flag3 = obj3 == null;
		object obj7 = !flag3;
		if (obj7 == null)
		{
			if ((nint)obj5 != 5)
			{
				bool flag4 = obj5 == null;
				object obj8 = !flag4;
				if (obj8 != null)
				{
					return;
				}
			}
			_0024lrDfyk = 0f;
			_0024pEzvlL = 0f;
			return;
		}
		goto IL_01b4;
		IL_01b4:
		// not recovered: Method not found @186C100
		object obj9;
		OutOfMemoryException ex4;
		if ((flag2 ? 1 : 0) == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = 1;
			obj9 = obj4;
		}
		else
		{
			bool flag5 = !flag2;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag5)
			{
				goto IL_032c;
			}
			// not recovered: Method not found @3AE3D70
			object obj10 = default;
			obj9 = obj10;
			// not recovered: Method not found @3AE3D80
			obj4 = obj10;
		}
		// not recovered: Method not found @27B0764
		bool flag6 = obj9 == null;
		object obj11 = !flag6;
		if (obj11 == null)
		{
			flag2 = false;
			ex2 = ex;
			obj5 = 0;
			goto IL_034f;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		flag2 = false;
		ex4 = ex6;
		goto IL_032c;
	}

	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x1AB011C", Offset = "0x1AAC11C", Length = "0x5B4")]
	private unsafe void _0024bRbysf()
	{
		float time = Time.time;
		bool flag = _0024FElLne == null;
		System.__Canon value = null;
		System.__Canon value2 = null;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = enumerator2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		double num2 = default;
		float num = (float)num2;
		float num3 = time;
		int num4 = 66646016;
		double num5 = default;
		double num7;
		double num9;
		Vector3 vector = default;
		nint num6 = default;
		double num8 = default;
		if (!flag)
		{
			// not recovered: Method not found @26BEC84
			object obj = default;
			bool flag2 = (nint)obj < 6;
			num3 = time;
			num5 = 1.0;
			if (!flag2)
			{
				bool flag3 = _0024FElLne == null;
				value = null;
				value2 = null;
				enumerator = enumerator2;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				num = (float)num2;
				num3 = time;
				num5 = 1.0;
				num6 = unchecked((nint)null);
				num4 = 66646016;
				if (flag3)
				{
					goto IL_0d98;
				}
				// not recovered: Method not found @26BEC84
				object obj3 = default;
				object obj2 = obj3 - 10;
				bool flag4 = (nint)obj2 < 0;
				object obj4 = obj3 ^ 0xA;
				object obj5 = obj3 ^ obj2;
				object obj6 = obj4 & obj5;
				bool flag5 = (nint)obj6 < 0;
				bool flag6 = flag4 == flag5;
				object obj7 = !flag6;
				if ((int)(~obj7) == 0)
				{
					num3 = 0.75f;
					// not recovered: Unmanaged memory load: [A1D990]
					num5 = 0.0;
				}
				else
				{
					num3 = 0.75f;
					num5 = 0.75;
				}
			}
			bool flag7 = localRig;
			bool flag8 = !flag7;
			num6 = unchecked((nint)null);
			if (flag8)
			{
				goto IL_0340;
			}
			GorillaBodyRig gorillaBodyRig = localRig;
			bool flag9 = (object)localRig == null;
			value = null;
			value2 = null;
			enumerator = enumerator2;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			// not recovered: Unmanaged memory load: [A1D990]
			num = 0f;
			num6 = unchecked((nint)null);
			num4 = (int)localRig;
			if (!flag9)
			{
				bool flag10 = gorillaBodyRig.head;
				bool flag11 = !flag10;
				num6 = unchecked((nint)null);
				if (flag11)
				{
					goto IL_0340;
				}
				GorillaBodyRig gorillaBodyRig2 = localRig;
				bool flag12 = (object)localRig == null;
				value = null;
				value2 = null;
				enumerator = enumerator2;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				// not recovered: Unmanaged memory load: [A1D990]
				num = 0f;
				num6 = unchecked((nint)null);
				num4 = (int)localRig;
				if (!flag12)
				{
					bool flag13 = (object)gorillaBodyRig2.head == null;
					value = null;
					value2 = null;
					enumerator = enumerator2;
					enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					// not recovered: Unmanaged memory load: [A1D990]
					num = 0f;
					num6 = unchecked((nint)null);
					num4 = (int)localRig;
					if (!flag13)
					{
						Vector3 position = gorillaBodyRig2.head.position;
						num7 = num8;
						// not recovered: Unmanaged memory load: [A1D990]
						num9 = 0.0;
						vector = (Vector3)num3;
						num6 = unchecked((nint)null);
						goto IL_0f87;
					}
				}
			}
		}
		goto IL_0d98;
		IL_0e03:
		NullReferenceException ex = new NullReferenceException();
		double num10;
		vector = (Vector3)num10;
		goto IL_0e19;
		IL_0dd1:
		NullReferenceException ex2 = new NullReferenceException();
		num10 = (double)vector;
		goto IL_0de7;
		IL_0d1a:
		bool flag14 = enumerator == (Dictionary<System.__Canon, System.__Canon>.Enumerator)(object)0;
		object obj8 = !flag14;
		double num11;
		num5 = num11;
		if (obj8 == null)
		{
			return;
		}
		goto IL_0da6;
		IL_0db5:
		NullReferenceException ex3 = new NullReferenceException();
		goto IL_0dc3;
		IL_12c8:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		return;
		IL_0de7:
		NullReferenceException ex4 = new NullReferenceException();
		goto IL_0df5;
		IL_0dc3:
		NullReferenceException ex5 = new NullReferenceException();
		goto IL_0dd1;
		IL_0da6:
		// not recovered: Method not found @186C100
		goto IL_0db5;
		IL_0340:
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj9 = 0;
		object obj10 = obj9;
		// not recovered: Unmanaged memory load: [v685 @ X8_v47+98]
		object obj11 = 0;
		vector = (Vector3)obj11;
		// not recovered: Unmanaged memory load: [v686 @ X8_v48+4]
		num9 = 0.0;
		// not recovered: Unmanaged memory load: [v686 @ X8_v48+8]
		num7 = 0.0;
		goto IL_0f87;
		IL_0d98:
		NullReferenceException ex6 = new NullReferenceException();
		goto IL_0da6;
		IL_0e19:
		NullReferenceException ex7 = new NullReferenceException();
		object obj12;
		object obj13 = default;
		NullReferenceException ex8;
		if (num6 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)1;
			obj12 = obj13;
		}
		else
		{
			bool flag15 = num6 != 1;
			ex8 = ex7;
			if (flag15)
			{
				goto IL_12c8;
			}
			// not recovered: Method not found @3AE3D70
			object obj14 = default;
			obj12 = obj14;
			// not recovered: Method not found @3AE3D80
			obj13 = obj14;
		}
		// not recovered: Method not found @27AFA94
		bool flag16 = obj12 == null;
		num11 = num5;
		num6 = unchecked((nint)null);
		NullReferenceException ex9 = default;
		ex6 = ex9;
		if (flag16)
		{
			goto IL_0d1a;
		}
		OutOfMemoryException ex10 = new OutOfMemoryException();
		num6 = unchecked((nint)null);
		ex8 = (NullReferenceException)(object)ex10;
		goto IL_12c8;
		IL_0df5:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0e03;
		IL_0f87:
		_0024yiSUtl(vector);
		bool flag17 = _0024vWSZiV == null;
		num8 = num7;
		value = null;
		value2 = null;
		enumerator = enumerator2;
		enumerator3 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		num = (float)num9;
		num3 = (float)vector;
		num4 = (int)localRig;
		if (!flag17)
		{
			// not recovered: Unmanaged memory load: [3CD9C48]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [3CD9898]
			object obj16 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).GetEnumerator();
			num8 = num7;
			value = null;
			value2 = null;
			object obj17 = 0;
			object obj18 = 10604544;
			num = (float)enumerator2;
			// not recovered: Unmanaged memory load: [A1D90C]
			num3 = 0f;
			num11 = num5;
			num4 = 0;
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator5 = default;
			ProductUserId _ = default;
			while (enumerator3.MoveNext())
			{
				PlayerNetwork playerNetwork;
				object obj19;
				byte[] array;
				if (_0024XRUsLe != null)
				{
					int num12 = (int)obj15;
					bool flag18 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue((System.__Canon)enumerator2, out value2);
					bool flag19 = !flag18;
					array = (byte[])(&value2);
					if (flag19)
					{
						continue;
					}
					bool flag20 = value2 == null;
					array = (byte[])(&value2);
					num6 = (nint)enumerator2;
					if (!flag20)
					{
						// not recovered: Unmanaged memory load: [v131 @ stack_-D8_v10 (System.__Canon)+1C]
						num3 = 0f;
						// not recovered: Unmanaged memory load: [v131 @ stack_-D8_v10 (System.__Canon)+1C]
						bool flag21 = time < 0f;
						array = (byte[])(&value2);
						if (flag21)
						{
							continue;
						}
						bool flag22 = _0024FElLne == null;
						array = (byte[])(&value2);
						enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
						obj13 = 0;
						enumerator3 = enumerator5;
						ex9 = (NullReferenceException)(&enumerator3);
						num5 = num11;
						num6 = (nint)enumerator2;
						if (flag22)
						{
							goto IL_0db5;
						}
						num12 = (int)obj16;
						bool flag23 = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).TryGetValue((System.__Canon)enumerator2, out value);
						if (flag23)
						{
							flag23 = (UnityEngine.Object)(object)value;
							if (flag23)
							{
								bool flag24 = value == null;
								array = (byte[])(&value);
								enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
								obj13 = 0;
								enumerator3 = enumerator5;
								ex9 = (NullReferenceException)(&enumerator3);
								num5 = num11;
								num6 = unchecked((nint)null);
								if (flag24)
								{
									goto IL_0e19;
								}
								// not recovered: Unmanaged memory load: [v129 @ stack_-E0_v10 (System.__Canon)+B8]
								obj19 = 0;
								playerNetwork = (PlayerNetwork)flag23;
								goto IL_1019;
							}
						}
						obj19 = 0;
						playerNetwork = (PlayerNetwork)flag23;
						goto IL_1019;
					}
				}
				else
				{
					NullReferenceException ex12 = new NullReferenceException();
					num6 = unchecked((nint)null);
				}
				NullReferenceException ex13 = new NullReferenceException();
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj13 = 0;
				enumerator3 = enumerator5;
				ex9 = (NullReferenceException)(&enumerator3);
				num5 = num11;
				goto IL_0d98;
				IL_1019:
				bool flag25 = value2 == null;
				array = (byte[])(&value);
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj13 = 0;
				enumerator3 = enumerator5;
				ex9 = (NullReferenceException)(&enumerator3);
				num5 = num11;
				num6 = (nint)value2;
				if (flag25)
				{
					goto IL_0dd1;
				}
				num = ((_0024TusOJa)(object)value2)._0024tNYEOv;
				num3 = ((_0024TusOJa)(object)value2)._0024BTGXMU;
				float num13 = ((_0024TusOJa)(object)value2)._0024BTGXMU - ((_0024TusOJa)(object)value2)._0024tNYEOv;
				bool flag26 = num13 < 0f;
				bool flag27 = num13 == 0f;
				object obj20 = ((_0024TusOJa)(object)value2)._0024BTGXMU ^ ((_0024TusOJa)(object)value2)._0024tNYEOv;
				object obj21 = ((_0024TusOJa)(object)value2)._0024BTGXMU ^ num13;
				object obj22 = obj20 & obj21;
				bool flag28 = (nint)obj22 < 0;
				bool flag29 = flag26 == flag28;
				object obj23 = !flag27;
				object obj24 = flag29 & obj23;
				num5 = (((int)(~obj24) != 0) ? ((double)((_0024TusOJa)(object)value2)._0024tNYEOv) : ((double)((_0024TusOJa)(object)value2)._0024BTGXMU));
				bool flag30 = playerNetwork._0024mLXlny((_0024TusOJa)(object)value2);
				bool flag31 = value2 == null;
				array = (byte[])(&value);
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj13 = 0;
				enumerator3 = enumerator5;
				ex9 = (NullReferenceException)(&enumerator3);
				num6 = (nint)value2;
				if (flag31)
				{
					goto IL_0dc3;
				}
				// not recovered: Unmanaged memory load: [v131 @ stack_-D8_v10 (System.__Canon)+40]
				double num14 = 0.0;
				bool flag32 = obj17 == null;
				object obj25 = !flag32;
				if (obj25 == null)
				{
					obj17 = 1;
				}
				bool flag33 = num14 < 34.0;
				object obj26 = !flag33;
				object obj27 = ~obj26;
				obj18 = 10600448 + 1960;
				// not recovered: Unmanaged memory load: [v982 @ X9_v1+v1279 @ TEMPCOND_v21*4]
				float num15 = 0f;
				double num16 = num14 - 24.0;
				bool flag34 = num16 < 0.0;
				object obj28 = num14 ^ 0x18;
				object obj29 = num14 ^ num16;
				object obj30 = obj28 & obj29;
				bool flag35 = (nint)obj30 < 0;
				bool flag36 = flag34 == flag35;
				object obj31 = !flag36;
				if ((int)(~obj31) == 0)
				{
					num15 = 1f;
				}
				bool flag37 = obj19 == null;
				num10 = 1.0;
				double num17 = num;
				num6 = (nint)value2;
				if (!flag37)
				{
					bool flag38 = value == null;
					num14 = 1114636288.0;
					array = (byte[])(&value);
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					obj13 = 0;
					enumerator3 = enumerator5;
					ex9 = (NullReferenceException)(&enumerator3);
					num10 = 1.0;
					num3 = num15;
					num6 = (nint)value2;
					if (flag38)
					{
						goto IL_0e03;
					}
					// not recovered: Unmanaged memory load: [v129 @ stack_-E0_v10 (System.__Canon)+38]
					bool flag39 = (nint)0 == 0;
					num14 = 1114636288.0;
					obj19 = 1;
					array = (byte[])(&value);
					enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					obj13 = 0;
					enumerator3 = enumerator5;
					ex9 = (NullReferenceException)(&enumerator3);
					num10 = 1.0;
					num3 = num15;
					num6 = (nint)value2;
					if (flag39)
					{
						goto IL_0df5;
					}
					// not recovered: Unmanaged memory load: [v129 @ stack_-E0_v10 (System.__Canon)+38]
					Vector3 position2 = ((Transform)0).position;
					double num18 = num8 - num7;
					float num19 = num15 - (float)vector;
					float num20 = num - (float)num9;
					float num21 = num19 * num19;
					float num22 = num20 * num20;
					float num23 = num21 + num22;
					double num24 = num18 * num18;
					double num25 = num24 + (double)num23;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					bool flag40 = num25 < 25.0;
					num14 = 1114636288.0;
					obj19 = 1;
					num10 = 1.0;
					num17 = 25.0;
					num6 = unchecked((nint)null);
					if (!flag40)
					{
						bool flag41 = num25 < 1114636288.0;
						num14 = 1114636288.0;
						obj19 = 1;
						// not recovered: Unmanaged memory load: [A1D960]
						num10 = 0.0;
						num17 = 1114636288.0;
						num6 = unchecked((nint)null);
						if (!flag41)
						{
							bool flag42 = !(num25 < 1124204544.0);
							num14 = 1114636288.0;
							obj19 = 1;
							// not recovered: Unmanaged memory load: [A1DF3C]
							num10 = 0.0;
							num17 = 1124204544.0;
							num6 = unchecked((nint)null);
							if (!flag42)
							{
								num14 = 1114636288.0;
								obj19 = 1;
								// not recovered: Unmanaged memory load: [A1D90C]
								num10 = 0.0;
								num17 = 1124204544.0;
								num6 = unchecked((nint)null);
							}
						}
					}
				}
				bool flag43 = !(num5 > (double)((_0024TusOJa)(object)value2)._0024CvoZlE);
				num3 = 4f;
				if (!flag43)
				{
					double num26 = num11 * (double)sendRate;
					double num27 = num26 * (double)num15;
					num17 = num27 * num10;
					if (!flag30)
					{
						num3 = ((!(num17 < 5.0)) ? ((float)num17) : 5f);
					}
					else
					{
						bool flag44 = num17 < 5.0;
						num3 = 5f;
						if (!flag44)
						{
							bool flag45 = !(num17 > 8.0);
							num3 = (float)num17;
							if (!flag45)
							{
								num3 = 8f;
							}
						}
					}
				}
				bool flag46 = value2 == null;
				double num28 = 0.5;
				double num29 = 1.0;
				double num30 = 5.0;
				num8 = 8.0;
				array = (byte[])(&value);
				enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				obj13 = 0;
				enumerator3 = enumerator5;
				ex9 = (NullReferenceException)(&enumerator3);
				num = (float)num17;
				num5 = num11;
				if (!flag46)
				{
					double num31 = 1.0 / (double)num3;
					// not recovered: Unmanaged memory load: [v131 @ stack_-D8_v10 (System.__Canon)+1C]
					num8 = 0.0;
					double num32 = num31 * 0.5;
					double num33 = num31;
					// not recovered: Unmanaged memory load: [v131 @ stack_-D8_v10 (System.__Canon)+1C]
					double num34 = num33 + 0.0;
					num = time + (float)num32;
					double num35 = num34 - (double)num;
					bool flag47 = num35 < 0.0;
					bool flag48 = num35 == 0.0;
					object obj32 = num34 ^ (double)num;
					object obj33 = num34 ^ num35;
					object obj34 = obj32 & obj33;
					bool flag49 = (nint)obj34 < 0;
					bool flag50 = flag47 == flag49;
					obj23 = !flag48;
					object obj35 = flag50 & obj23;
					if ((int)(~obj35) == 0)
					{
						num3 = (float)num34;
					}
					else
					{
						num3 = num;
					}
					bool flag51 = num4 == 0;
					object obj36 = !flag51;
					if (obj36 == null)
					{
						int num36 = _0024Xghety(_0024QMccmT);
						num4 = num36;
					}
					bool flag52 = num4 < 1;
					num28 = 0.5;
					num29 = 1.0;
					num30 = 5.0;
					array = (byte[])(&value);
					if (!flag52)
					{
						_0024UpnyZh(_, 0, num4, PacketReliability.UnreliableUnordered);
						array = _0024QMccmT;
						_0024HWLGTM((string)enumerator2, _0024QMccmT, num4, _4: false);
						num28 = 0.5;
						num29 = 1.0;
						num30 = 5.0;
						int num12 = num4;
					}
					continue;
				}
				goto IL_0de7;
			}
			// not recovered: Method not found @27AFA94
			enumerator = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			obj13 = 0;
			enumerator3 = enumerator5;
			ex9 = (NullReferenceException)(&enumerator3);
			num6 = unchecked((nint)null);
			ex6 = (NullReferenceException)(&enumerator3);
			goto IL_0d1a;
		}
		goto IL_0d98;
	}

	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x1AB3548", Offset = "0x1AAF548", Length = "0x3D8")]
	private unsafe void _0024yiSUtl(Vector3 _1)
	{
		float time = Time.time;
		if (time < _0024IQaYtA)
		{
			return;
		}
		float time2 = Time.time;
		List<KeyValuePair<float, _0024TusOJa>> list = _0024NUXnXq;
		float num = time2 + 0.5f;
		_0024IQaYtA = num;
		// not recovered: Unmanaged memory load: [v228 @ X8_v4 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, PlayerNetwork+$TusOJa>>)+18]
		int num2 = 0;
		// not recovered: Unmanaged memory load: [v228 @ X8_v4 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, PlayerNetwork+$TusOJa>>)+1C]
		object obj = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v228 @ X8_v4 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, PlayerNetwork+$TusOJa>>)+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v228 @ X8_v4 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, PlayerNetwork+$TusOJa>>)+10]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [v228 @ X8_v4 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, PlayerNetwork+$TusOJa>>)+18]
			Array.Clear((Array)num3, 0, 0);
			object obj2 = 0;
		}
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).GetEnumerator();
		// not recovered: Unmanaged memory load: [3CD9898]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD9DD0]
		object obj4 = 0;
		object obj6 = default;
		object obj5 = obj6;
		System.__Canon value = null;
		object obj7 = 0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator3 = default;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = enumerator3;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator4 = default;
		object obj11 = default;
		System.__Canon _Canon3 = default;
		OutOfMemoryException ex6 = default;
		object obj28 = default;
		while (true)
		{
			float num4;
			List<KeyValuePair<float, _0024TusOJa>> list2;
			List<KeyValuePair<float, System.__Canon>> list3;
			KeyValuePair<float, System.__Canon> keyValuePair;
			if (enumerator4.MoveNext())
			{
				bool flag = _0024FElLne == null;
				keyValuePair = (KeyValuePair<float, System.__Canon>)0;
				num4 = (float)enumerator2;
				if (flag)
				{
					goto IL_060e;
				}
				object obj2 = obj3;
				if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).TryGetValue(_Canon2, out value))
				{
					bool flag2 = obj7 == null;
					object obj8 = !flag2;
					if (obj8 == null)
					{
						obj7 = 1;
					}
					if ((bool)(UnityEngine.Object)(object)value)
					{
						bool flag3 = value == null;
						keyValuePair = (KeyValuePair<float, System.__Canon>)0;
						num2 = (int)(&value);
						num4 = (float)enumerator2;
						if (flag3)
						{
							goto IL_062a;
						}
						// not recovered: Unmanaged memory load: [v369 @ stack_-58_v4 (System.__Canon)+B8]
						bool flag4 = (nint)0 == 0;
						list2 = _0024NUXnXq;
						if (flag4)
						{
							goto IL_07d6;
						}
						// not recovered: Unmanaged memory load: [v369 @ stack_-58_v4 (System.__Canon)+38]
						bool flag5 = (nint)0 == 0;
						keyValuePair = (KeyValuePair<float, System.__Canon>)0;
						num2 = (int)(&value);
						if (flag5)
						{
							goto IL_0640;
						}
						// not recovered: Unmanaged memory load: [v369 @ stack_-58_v4 (System.__Canon)+38]
						Vector3 position = ((Transform)0).position;
						object obj9 = enumerator2 - _1;
						object obj10 = (object)_Canon - obj11;
						obj5 -= obj6;
						object obj12 = obj9 * obj9;
						object obj13 = obj10 * obj10;
						object obj14 = obj12 + obj13;
						_Canon = (System.__Canon)(obj5 * obj5);
						num4 = (float)_Canon + (float)obj14;
						list3 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024NUXnXq;
						goto IL_07ec;
					}
				}
				list2 = _0024NUXnXq;
				goto IL_07d6;
			}
			// not recovered: Method not found @27AFA94
			object obj15 = 0;
			object obj16 = 0;
			keyValuePair = (KeyValuePair<float, System.__Canon>)0;
			NullReferenceException ex = (NullReferenceException)(&enumerator4);
			object obj17 = 9;
			goto IL_089f;
			IL_060e:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_061c;
			IL_07d6:
			list3 = (List<KeyValuePair<float, System.__Canon>>)(object)list2;
			num4 = 0f;
			goto IL_07ec;
			IL_062a:
			NullReferenceException ex3 = new NullReferenceException();
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num4;
			goto IL_0640;
			IL_07ec:
			KeyValuePair<float, System.__Canon> keyValuePair2 = new KeyValuePair<float, System.__Canon>(num4, _Canon3);
			bool flag6 = list3 == null;
			System.__Canon _Canon4 = _Canon3;
			num2 = 0;
			if (!flag6)
			{
				// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+10]
				object obj18 = 0;
				object obj19 = obj4;
				// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+1C]
				object obj20 = (nint)0 + (nint)1;
				// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+10]
				bool flag7 = (nint)0 == 0;
				_Canon4 = (System.__Canon)keyValuePair2;
				num2 = 0;
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
					obj20 = 0;
					// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
					nint num5 = 0;
					// not recovered: Unmanaged memory load: [v418 @ X8_v27+18]
					bool flag8 = num5 < 0;
					object obj21 = !flag8;
					if (obj21 == null)
					{
						// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
						object obj22 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
						nint num6 = 0;
						// not recovered: Unmanaged memory load: [v418 @ X8_v27+18]
						bool flag9 = num6 < 0;
						object obj23 = !flag9;
						keyValuePair = keyValuePair2;
						num2 = 0;
						if (obj23 == null)
						{
							// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+10]
							nint num7 = 0;
							// not recovered: Unmanaged memory load: [v243 @ X21_v8 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
							object obj24 = num7 + 0;
							object obj25 = obj24 + 40;
							obj25 = 0;
							// not recovered: Method not found @1833880
							num2 = 0;
							enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num4;
							continue;
						}
						goto IL_061c;
					}
					// not recovered: Unmanaged memory load: [v381 @ X9_v18+38]
					object obj26 = 0;
					// not recovered: Unmanaged memory load: [v419 @ X8_v28+58]
					object obj2 = 0;
					list3.AddWithResize(keyValuePair2);
					num2 = 0;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)num4;
					continue;
				}
			}
			NullReferenceException ex4 = new NullReferenceException();
			keyValuePair = (KeyValuePair<float, System.__Canon>)_Canon4;
			goto IL_060e;
			IL_0640:
			ex = new NullReferenceException();
			obj15 = 0;
			obj16 = 0;
			goto IL_0660;
			IL_0660:
			// not recovered: Method not found @186C100
			object obj27;
			OutOfMemoryException ex5;
			if (keyValuePair == (KeyValuePair<float, System.__Canon>)(object)2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj15 = 1;
				obj27 = obj16;
			}
			else
			{
				bool flag10 = keyValuePair != (KeyValuePair<float, System.__Canon>)(object)1;
				ex5 = ex6;
				if (flag10)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				obj27 = obj28;
				// not recovered: Method not found @3AE3D80
				obj16 = obj28;
			}
			// not recovered: Method not found @27AFA94
			bool flag11 = obj27 == null;
			object obj29 = !flag11;
			if (obj29 == null)
			{
				keyValuePair = (KeyValuePair<float, System.__Canon>)0;
				ex = (NullReferenceException)(&enumerator4);
				obj17 = 0;
				goto IL_089f;
			}
			OutOfMemoryException ex7 = new OutOfMemoryException();
			keyValuePair = (KeyValuePair<float, System.__Canon>)0;
			ex5 = ex7;
			break;
			IL_089f:
			bool flag12 = obj15 == null;
			object obj30 = !flag12;
			if (obj30 == null)
			{
				if ((nint)obj17 != 9)
				{
					bool flag13 = obj17 == null;
					object obj31 = !flag13;
					if (obj31 != null)
					{
						return;
					}
				}
				// not recovered: Unmanaged memory load: [3CD4C58]
				object obj32 = 0;
				object obj33 = obj32;
				// not recovered: Unmanaged memory load: [v664 @ X8_v11+98]
				object obj34 = 0;
				List<KeyValuePair<float, _0024TusOJa>> list4 = _0024NUXnXq;
				// not recovered: Unmanaged memory load: [v335 @ X8_v12+8]
				((List<KeyValuePair<float, System.__Canon>>)(object)list4).Sort((Comparison<KeyValuePair<float, System.__Canon>>)0);
				List<KeyValuePair<float, System.__Canon>> list5 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024NUXnXq;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					// not recovered: Unmanaged memory load: [v200 @ X0_v18 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
					if ((nint)num9 < (nint)0)
					{
						KeyValuePair<float, System.__Canon> keyValuePair3 = list5[num8];
						num8++;
						list5 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024NUXnXq;
						bool flag14 = _0024NUXnXq == null;
						object obj35 = !flag14;
						if (obj35 == null)
						{
							throw new NullReferenceException();
						}
						continue;
					}
					break;
				}
				return;
			}
			goto IL_0660;
			IL_061c:
			IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
			goto IL_062a;
		}
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x1AB399C", Offset = "0x1AAF99C", Length = "0x3C")]
	public static float _0024mBAzFt(bool _1, bool _2, float _3)
	{
		bool flag = !_1;
		double num = 4.0;
		if (!flag)
		{
			bool flag2 = (double)_3 < 5.0;
			if (_2)
			{
				num = 5.0;
				if (!flag2)
				{
					bool flag3 = !((double)_3 > 8.0);
					num = _3;
					if (!flag3)
					{
						num = 8.0;
					}
				}
			}
			else
			{
				object obj = !flag2;
				num = ((obj != null) ? ((double)_3) : 5.0);
			}
		}
		return (float)num;
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x1AB3920", Offset = "0x1AAF920", Length = "0x24")]
	public static float _0024GHchyp(int _1)
	{
		bool flag = _1 < 34;
		object obj = !flag;
		object obj2 = 10600448 + 1960;
		object obj3 = ~obj;
		object obj4 = _1 - 24;
		bool flag2 = (nint)obj4 < 0;
		int num = _1 ^ 0x18;
		int num2 = _1 ^ obj4;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag2 == flag3;
		object obj5 = !flag4;
		object obj6 = ~obj5;
		if (obj6 == null)
		{
			return 1f;
		}
		// not recovered: Unmanaged memory load: [v12 @ X9_v2+v13 @ TEMPCOND_v1*4]
		return 0f;
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x1AB3944", Offset = "0x1AAF944", Length = "0x58")]
	public static float _0024yBlkWZ(float _1)
	{
		bool flag = (double)_1 < 25.0;
		double num = 1.0;
		if (!flag)
		{
			if (_1 < 1.1146363E+09f)
			{
				// not recovered: Unmanaged memory load: [A1D960]
				num = 0.0;
			}
			else if (_1 < 1.1242045E+09f)
			{
				// not recovered: Unmanaged memory load: [A1D90C]
				num = 0.0;
			}
			else
			{
				// not recovered: Unmanaged memory load: [A1DF3C]
				num = 0.0;
			}
		}
		return (float)num;
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x1AB0B4C", Offset = "0x1AACB4C", Length = "0x488")]
	private unsafe void _0024VCNslO(int _1, bool _2)
	{
		object obj;
		object obj2 = default;
		object obj3;
		object obj4 = default;
		object obj5;
		if ((bool)localRig)
		{
			GorillaBodyRig gorillaBodyRig = localRig;
			if ((bool)gorillaBodyRig.head)
			{
				GorillaBodyRig gorillaBodyRig2 = localRig;
				Vector3 position = gorillaBodyRig2.head.position;
				obj = obj2;
				obj3 = obj4;
				object obj6 = default;
				obj5 = obj6;
				goto IL_0a18;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v108 @ X8_v39+98]
		object obj9 = 0;
		obj5 = obj9;
		// not recovered: Unmanaged memory load: [v109 @ X8_v40+4]
		obj3 = 0;
		// not recovered: Unmanaged memory load: [v109 @ X8_v40+8]
		obj = 0;
		goto IL_0a18;
		IL_0a18:
		List<KeyValuePair<float, string>> list = _0024EvBMRP;
		// not recovered: Unmanaged memory load: [v271 @ X8_v5 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.String>>)+18]
		int num = 0;
		// not recovered: Unmanaged memory load: [v271 @ X8_v5 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.String>>)+1C]
		object obj10 = (nint)0 + (nint)1;
		_ = 0;
		// not recovered: Unmanaged memory load: [v271 @ X8_v5 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.String>>)+18]
		if ((nint)0 >= (nint)1)
		{
			// not recovered: Unmanaged memory load: [v271 @ X8_v5 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.String>>)+10]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [v271 @ X8_v5 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.String>>)+18]
			Array.Clear((Array)num2, 0, 0);
			nint num3 = unchecked((nint)null);
		}
		// not recovered: Unmanaged memory load: [3CD9D30]
		object obj11 = 0;
		List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)_0024SPMkvf).GetEnumerator();
		object obj12 = 0;
		List<System.__Canon>.Enumerator enumerator3 = default;
		List<System.__Canon>.Enumerator enumerator2 = enumerator3;
		List<KeyValuePair<float, System.__Canon>> list2 = (List<KeyValuePair<float, System.__Canon>>)66646016;
		List<System.__Canon>.Enumerator enumerator4 = default;
		UnityEngine.Object obj13 = default;
		object obj30 = default;
		object obj19 = default;
		double num6 = default;
		while (true)
		{
			object obj14;
			object obj15;
			object obj18;
			double num5;
			object obj20;
			object obj21;
			float num7;
			object obj22;
			List<System.__Canon>.Enumerator enumerator5;
			int num8;
			System.__Canon _Canon;
			if (enumerator4.MoveNext())
			{
				if (!obj13)
				{
					continue;
				}
				if ((object)obj13 != null)
				{
					// not recovered: Unmanaged memory load: [v156 @ stack_-D0 (UnityEngine.Object)+B8]
					if ((nint)0 == 0)
					{
						continue;
					}
					// not recovered: Unmanaged memory load: [v156 @ stack_-D0 (UnityEngine.Object)+38]
					bool flag = (nint)0 == 0;
					obj14 = 0;
					obj15 = 0;
					_Canon = null;
					if (!flag)
					{
						// not recovered: Unmanaged memory load: [v156 @ stack_-D0 (UnityEngine.Object)+38]
						Vector3 position2 = ((Transform)0).position;
						bool flag2 = !_2;
						int num4 = 0;
						if (!flag2)
						{
							bool flag3 = obj12 == null;
							object obj16 = !flag3;
							if (obj16 == null)
							{
								obj12 = 1;
							}
							bool flag4 = Radios._0024tGCUEs((RemotePlayer)obj13);
							bool flag5 = !flag4;
							object obj17 = !flag5;
							num4 = 0;
							obj18 = obj19;
							num5 = num6;
							obj20 = obj2;
							obj21 = obj4;
							num7 = 0f;
							obj22 = obj12;
							enumerator5 = enumerator2;
							num8 = 0;
							if (obj17 != null)
							{
								goto IL_03f2;
							}
						}
						object obj23 = enumerator2 - obj5;
						object obj24 = obj4 - obj3;
						obj20 = obj2 - obj;
						object obj25 = obj23 * obj23;
						object obj26 = obj24 * obj24;
						// not recovered: Unmanaged memory load: [v156 @ stack_-D0 (UnityEngine.Object)+6C]
						num5 = 0.0 + 4.0;
						object obj27 = obj25 + obj26;
						obj21 = obj20 * obj20;
						num7 = (float)obj21 + (float)obj27;
						enumerator5 = (List<System.__Canon>.Enumerator)(num5 * num5);
						float num9 = num7 - (float)enumerator5;
						bool flag6 = num9 == 0f;
						obj18 = !flag6;
						bool flag7 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7) > System.Runtime.CompilerServices.Unsafe.As<List<System.__Canon>.Enumerator, UIntPtr>(ref enumerator5);
						obj22 = obj12;
						num8 = num4;
						obj19 = obj18;
						num6 = num5;
						obj2 = obj20;
						obj4 = obj21;
						enumerator2 = enumerator5;
						if (flag7)
						{
							continue;
						}
						goto IL_03f2;
					}
					goto IL_08ab;
				}
				NullReferenceException ex = new NullReferenceException();
				obj20 = obj2;
				obj21 = obj4;
				enumerator5 = enumerator2;
				_Canon = null;
				goto IL_0864;
			}
			// not recovered: Method not found @277284C
			obj14 = 0;
			obj15 = 0;
			_Canon = null;
			NullReferenceException ex2 = (NullReferenceException)(&enumerator4);
			object obj28 = 12;
			goto IL_0bad;
			IL_08df:
			NullReferenceException ex3 = new NullReferenceException();
			object obj29;
			NullReferenceException ex4;
			if ((nint)_Canon == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj14 = 1;
				obj29 = obj15;
			}
			else
			{
				bool flag8 = (nint)_Canon != 1;
				ex4 = ex3;
				if (flag8)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				obj29 = obj30;
				// not recovered: Method not found @3AE3D80
				obj15 = obj30;
			}
			// not recovered: Method not found @277284C
			bool flag9 = obj29 == null;
			object obj31 = !flag9;
			if (obj31 == null)
			{
				obj2 = obj20;
				obj4 = obj21;
				enumerator2 = enumerator5;
				_Canon = null;
				ex2 = (NullReferenceException)(&enumerator4);
				obj28 = 0;
				goto IL_0bad;
			}
			OutOfMemoryException ex5 = new OutOfMemoryException();
			_Canon = null;
			ex4 = (NullReferenceException)(object)ex5;
			break;
			IL_0598:
			int num11;
			int num10 = num11;
			int num12 = num11;
			list2 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
			goto IL_0ad1;
			IL_05b7:
			int num13;
			num10 = num13;
			num12 = num13;
			list2 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
			goto IL_0ad1;
			IL_08ab:
			NullReferenceException ex6 = new NullReferenceException();
			obj20 = obj2;
			obj21 = obj4;
			enumerator5 = enumerator2;
			goto IL_08d1;
			IL_0ad1:
			// not recovered: Unmanaged memory load: [v156 @ stack_-D0 (UnityEngine.Object)+20]
			_Canon = (System.__Canon)0;
			float key = num7;
			// not recovered: Unmanaged memory load: [v156 @ stack_-D0 (UnityEngine.Object)+20]
			KeyValuePair<float, System.__Canon> keyValuePair = new KeyValuePair<float, System.__Canon>(key, (System.__Canon)0);
			bool flag10 = list2 == null;
			num11 = num10;
			num13 = num12;
			obj19 = obj18;
			num6 = num5;
			obj14 = 0;
			obj15 = 0;
			obj12 = obj22;
			enumerator5 = (List<System.__Canon>.Enumerator)num7;
			num = 0;
			if (!flag10)
			{
				bool flag11 = (byte)(int)obj11 != 0;
				list2.Insert(num10, keyValuePair);
				num11 = num10;
				num13 = num12;
				obj19 = obj18;
				num6 = num5;
				obj2 = obj20;
				obj4 = obj21;
				obj12 = obj22;
				enumerator2 = (List<System.__Canon>.Enumerator)num7;
				nint num3 = unchecked((nint)null);
				num = (int)keyValuePair;
				continue;
			}
			goto IL_08df;
			IL_089c:
			// not recovered: Method not found @186C100
			goto IL_08ab;
			IL_08d1:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_08df;
			IL_0bad:
			bool flag12 = obj14 == null;
			object obj32 = !flag12;
			if (obj32 == null)
			{
				if ((nint)obj28 != 12)
				{
					bool flag13 = obj28 == null;
					object obj33 = !flag13;
					if (obj33 != null)
					{
						return;
					}
				}
				List<KeyValuePair<float, System.__Canon>> list3 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
				bool flag14 = !_2;
				object obj34 = !flag14;
				object obj35 = ~obj34;
				if (obj35 == null)
				{
					object obj36 = 340;
				}
				else
				{
					object obj36 = 336;
				}
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					// not recovered: Unmanaged memory load: [v352 @ X0_v15 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
					if ((nint)num15 < (nint)0)
					{
						int num16 = num14;
						// not recovered: Unmanaged memory load: [this @ X0 (PlayerNetwork)+v272 @ X8_v11]
						if ((nint)num16 < (nint)0)
						{
							KeyValuePair<float, System.__Canon> keyValuePair2 = list3[num14];
							if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024vWSZiV).TryGetValue((System.__Canon)num14, out System.__Canon value))
							{
								_0024UpnyZh((ProductUserId)(object)value, 1, _1, PacketReliability.UnreliableUnordered);
								KeyValuePair<float, System.__Canon> keyValuePair3 = ((List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP)[num14];
								_0024HWLGTM((string)num14, _0024QMccmT, _1, _4: false);
								bool flag11 = false;
							}
							list3 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
							num14++;
							bool flag15 = _0024EvBMRP == null;
							object obj37 = !flag15;
							if (obj37 == null)
							{
								throw new NullReferenceException();
							}
							continue;
						}
						break;
					}
					break;
				}
				return;
			}
			goto IL_089c;
			IL_0864:
			ex2 = new NullReferenceException();
			obj2 = obj20;
			obj4 = obj21;
			obj14 = 0;
			obj15 = 0;
			enumerator2 = enumerator5;
			goto IL_089c;
			IL_03f2:
			list2 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
			bool flag16 = _0024EvBMRP == null;
			obj19 = obj18;
			num6 = num5;
			obj14 = 0;
			obj15 = 0;
			obj12 = obj22;
			_Canon = (System.__Canon)num8;
			if (flag16)
			{
				goto IL_08d1;
			}
			// not recovered: Unmanaged memory load: [v575 @ X23_v11 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
			num13 = 0;
			// not recovered: Unmanaged memory load: [v575 @ X23_v11 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
			bool flag17 = (nint)0 < (nint)1;
			// not recovered: Unmanaged memory load: [v575 @ X23_v11 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
			num11 = 0;
			List<KeyValuePair<float, System.__Canon>> list4 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
			// not recovered: Unmanaged memory load: [v575 @ X23_v11 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
			num10 = 0;
			// not recovered: Unmanaged memory load: [v575 @ X23_v11 (System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.Single, System.__Canon>>)+18]
			num12 = 0;
			if (!flag17)
			{
				while (true)
				{
					bool flag18 = list4 == null;
					obj19 = obj18;
					num6 = num5;
					obj12 = obj22;
					_Canon = (System.__Canon)num8;
					list2 = list4;
					if (flag18)
					{
						break;
					}
					num11 = num13 - 1;
					KeyValuePair<float, System.__Canon> keyValuePair4 = list4[num11];
					list4 = (List<KeyValuePair<float, System.__Canon>>)(object)_0024EvBMRP;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7) < System.Runtime.CompilerServices.Unsafe.As<KeyValuePair<float, System.__Canon>, UIntPtr>(ref keyValuePair4))
					{
						object obj38 = num11 + 1;
						bool flag19 = (nint)obj38 >= 2;
						num13 = num11;
						enumerator5 = (List<System.__Canon>.Enumerator)keyValuePair4;
						num = 0;
						num8 = num11;
						if (flag19)
						{
							continue;
						}
						goto IL_0598;
					}
					goto IL_05b7;
				}
				goto IL_0864;
			}
			goto IL_0ad1;
		}
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x1AB1B98", Offset = "0x1AADB98", Length = "0x12C")]
	private unsafe void _0024UpnyZh(ProductUserId _1, byte _2, int _3, PacketReliability _4)
	{
		ProductUserId productUserId = default;
		object obj = (object)(&productUserId);
		_ = 0;
		_ = 0;
		_ = 0;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 8));
		// not recovered: Method not found @1833880
		object obj3 = default;
		SocketId? socketId = (SocketId)(&obj3);
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 32));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @2724860
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref productUserId, 64));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		SendPacketOptions options = default;
		Result result = _0024DoUTDR.SendPacket(ref options);
	}

	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x1AB2FC8", Offset = "0x1AAEFC8", Length = "0x3E8")]
	public RemotePlayer _0024sGSQBM(string _1)
	{
		System.__Canon result;
		UnityEngine.Object obj8;
		if (_0024FElLne != null)
		{
			if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
			{
				result = value;
				goto IL_0496;
			}
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v316 @ X0_v14+98]
			object obj3 = 0;
			if (!(UnityEngine.Object)obj3)
			{
				goto IL_00f5;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v374 @ X0_v44+98]
			object obj5 = 0;
			if (obj5 != null)
			{
				GameObject gameObject = ((Teams)obj5)._0024pGJhbq(0);
				if (!gameObject)
				{
					goto IL_00f5;
				}
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v410 @ X0_v50+98]
				object obj7 = 0;
				if (obj7 != null)
				{
					GameObject gameObject2 = ((Teams)obj7)._0024pGJhbq(0);
					obj8 = gameObject2;
					goto IL_04fd;
				}
			}
		}
		goto IL_049b;
		IL_049b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04a9;
		IL_04fd:
		bool flag = obj8;
		bool flag2 = !flag;
		result = null;
		if (flag2)
		{
			goto IL_0496;
		}
		if (_1 != null)
		{
			object obj9 = _1._stringLength - 6;
			bool flag3 = (nint)obj9 < 0;
			int num = _1._stringLength ^ 6;
			int num2 = _1._stringLength ^ obj9;
			int num3 = num & num2;
			bool flag4 = num3 < 0;
			bool flag5 = flag3 == flag4;
			object obj10 = !flag5;
			object obj11 = ~obj10;
			int length = ((obj11 != null) ? 6 : _1._stringLength);
			string text = _1.Substring(0, length);
			// not recovered: Unmanaged memory load: [3CD9DC0]
			object obj12 = 0;
			string text2 = (string)obj12 + text;
			// not recovered: Unmanaged memory load: [3CD4940]
			object obj13 = 0;
			GameObject gameObject3 = new GameObject(text2);
			gameObject3._002Ector(text2);
			// not recovered: Unmanaged memory load: [3CD5098]
			object obj14 = 0;
			// not recovered: Method not found @1F3ACEC
			UnityEngine.Object obj15 = default;
			if ((object)obj15 != null)
			{
				// not recovered: Unmanaged memory load: [3CD9DB8]
				object obj16 = 0;
				obj15.name = (string)obj16;
				if ((object)gameObject3 != null)
				{
					// not recovered: Unmanaged memory load: [3CD9DB0]
					object obj17 = 0;
					// not recovered: Method not found @1E8AC94
					// not recovered: Unmanaged memory load: [3CD5060]
					object obj18 = 0;
					// not recovered: Method not found @1E8AD04
					System.__Canon _Canon = default;
					if (_Canon != null)
					{
						GorillaBodyRig _2 = default;
						((RemotePlayer)(object)_Canon)._0024HcMpaV(_1, _2);
						if (_0024QnOYrr != null)
						{
							if (((Dictionary<System.__Canon, float>)(object)_0024QnOYrr).TryGetValue((System.__Canon)(object)_1, out float _))
							{
							}
							if (_0024FElLne != null)
							{
								// not recovered: Unmanaged memory load: [3CD9DA8]
								object obj19 = 0;
								((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne)[(System.__Canon)(object)_1] = _Canon;
								List<System.__Canon> list = (List<System.__Canon>)(object)_0024SPMkvf;
								if (_0024SPMkvf != null)
								{
									System.__Canon[] items = list._items;
									int version = list._version + 1;
									list._version = version;
									if (list._items != null)
									{
										bool flag6 = list._size < items.Length;
										object obj20 = !flag6;
										if (obj20 == null)
										{
											int size = list._size + 1;
											list._size = size;
											bool flag7 = list._size < items.Length;
											object obj21 = !flag7;
											if (obj21 != null)
											{
												goto IL_04a9;
											}
											object obj22 = list._items + list._size;
											object obj23 = obj22 + 32;
											obj23 = _Canon;
											// not recovered: Method not found @1833880
											result = _Canon;
										}
										else
										{
											((List<System.__Canon>)(object)_0024SPMkvf).AddWithResize(_Canon);
											result = _Canon;
										}
										goto IL_0496;
									}
								}
							}
						}
					}
				}
			}
		}
		goto IL_049b;
		IL_0496:
		return (RemotePlayer)(object)result;
		IL_04a9:
		return (RemotePlayer)(object)new IndexOutOfRangeException();
		IL_00f5:
		obj8 = _0024QQLAfb;
		goto IL_04fd;
	}

	[Token(Token = "0x60004C5")]
	[Address(RVA = "0x1AB1870", Offset = "0x1AAD870", Length = "0x180")]
	public void _0024dRIixD(string _1)
	{
		if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
		{
			bool flag = ((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).Remove((System.__Canon)(object)_1);
			bool flag2 = ((List<System.__Canon>)(object)_0024SPMkvf).Remove(value);
			if ((bool)(UnityEngine.Object)(object)value)
			{
				float time = Time.time;
				float num = time;
				// not recovered: Unmanaged memory load: [v50 @ stack_-38_v3 (System.__Canon)+C8]
				float _2 = num - 0f;
				// not recovered: Unmanaged memory load: [v50 @ stack_-38_v3 (System.__Canon)+CC]
				bool flag3 = (nint)0 == 0;
				bool _3 = !flag3;
				// not recovered: Unmanaged memory load: [v50 @ stack_-38_v3 (System.__Canon)+28]
				_0024lPEDlQ._0024uMtqJG(_1, (string)0, _2, _3);
				GameObject obj = ((Component)(object)value).gameObject;
				UnityEngine.Object.Destroy(obj);
			}
		}
	}

	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x1AB4290", Offset = "0x1AB0290", Length = "0x8")]
	public void _0024fquoLd()
	{
		_0024lrDfyk = 0f;
	}

	[Token(Token = "0x60004C7")]
	[Address(RVA = "0x1AAC39C", Offset = "0x1AA839C", Length = "0xAC")]
	public void _0024PBYOBn(RemotePlayer _1)
	{
		if ((bool)_1)
		{
			((Dictionary<System.__Canon, float>)(object)_0024QnOYrr)[(System.__Canon)(object)_1.Id] = _1.Volume;
		}
	}

	[Token(Token = "0x60004C8")]
	[Address(RVA = "0x1AAFA60", Offset = "0x1AABA60", Length = "0x568")]
	private unsafe void _0024cFVApC()
	{
		// not recovered: Unmanaged memory load: [3CD9D20]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9D10]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD9C48]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD9CA8]
		object key = 0;
		// not recovered: Unmanaged memory load: [3CD9D18]
		object obj4 = 0;
		object obj5 = 256;
		System.__Canon value = null;
		System.__Canon value2 = null;
		GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
		GetNextReceivedPacketSizeOptions getNextReceivedPacketSizeOptions2 = default;
		GetNextReceivedPacketSizeOptions options = default;
		ReceivePacketOptions receivePacketOptions = default;
		ReceivePacketOptions options2 = default;
		ProductUserId outPeerId = default;
		SocketId outSocketId = default;
		int num2 = default;
		object obj14 = default;
		System.__Canon _Canon2 = default;
		while (true)
		{
			object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref getNextReceivedPacketSizeOptions2, 8));
			// not recovered: Method not found @1833880
			getNextReceivedPacketSizeOptions2.RequestedChannel = (byte?)(object)0;
			bool flag = (object)_0024DoUTDR == null;
			getNextReceivedPacketSizeOptions = getNextReceivedPacketSizeOptions2;
			byte[] array = null;
			byte? b = (byte?)(object)0;
			if (flag)
			{
				break;
			}
			Result nextReceivedPacketSize = _0024DoUTDR.GetNextReceivedPacketSize(ref options, out var outPacketSizeBytes);
			bool flag2 = nextReceivedPacketSize == Result.Success;
			object obj7 = !flag2;
			if (obj7 != null)
			{
				return;
			}
			b = (byte?)(object)_0024dzUqyH;
			object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref receivePacketOptions, 8));
			// not recovered: Method not found @1833880
			bool flag3 = _0024yUiDOS == null;
			int num = 0;
			getNextReceivedPacketSizeOptions = getNextReceivedPacketSizeOptions2;
			array = (byte[])(&outPacketSizeBytes);
			if (flag3)
			{
				break;
			}
			receivePacketOptions.RequestedChannel = (byte?)(object)0;
			ProductUserId productUserId = new ProductUserId();
			b = (byte?)(object)_0024yUiDOS;
			P2PInterface p2PInterface = _0024DoUTDR;
			// not recovered: Method not found @2724808
			bool flag4 = (object)_0024DoUTDR == null;
			num = 0;
			getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
			array = null;
			if (flag4)
			{
				break;
			}
			Result result = _0024DoUTDR.ReceivePacket(ref options2, ref outPeerId, ref outSocketId, out var outChannel, (ArraySegment<byte>)0, out *(uint*)null);
			bool flag5 = result == Result.Success;
			object obj9 = !flag5;
			if (obj9 != null)
			{
				return;
			}
			bool flag6 = outPeerId == null;
			bool flag7 = !flag6;
			object obj10 = !flag7;
			num = (int)(&outSocketId);
			getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
			array = null;
			object obj11;
			object obj12;
			ref uint reference;
			ArraySegment<byte> arraySegment;
			if (obj10 == null)
			{
				bool flag8 = (object)outPeerId == null;
				obj11 = (object)(&num2);
				obj12 = (object)(&outChannel);
				reference = ref *(uint*)null;
				arraySegment = (ArraySegment<byte>)0;
				num = (int)(&outSocketId);
				getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
				array = null;
				b = (byte?)(object)0;
				if (flag8)
				{
					break;
				}
				bool flag9 = _0024EQKfAZ == null;
				obj11 = (object)(&num2);
				obj12 = (object)(&outChannel);
				reference = ref *(uint*)null;
				arraySegment = (ArraySegment<byte>)0;
				num = (int)(&outSocketId);
				getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
				array = null;
				b = (byte?)(object)0;
				if (flag9)
				{
					break;
				}
				num = (int)obj2;
				bool flag10 = ((Dictionary<IntPtr, System.__Canon>)(object)_0024EQKfAZ).TryGetValue(((Handle)outPeerId).InnerHandle__BackingField, out value2);
				bool flag11 = !flag10;
				object obj13 = !flag11;
				System.__Canon _Canon = (System.__Canon)(&value2);
				b = (byte?)(object)(nint)((Handle)outPeerId).InnerHandle__BackingField;
				if (obj13 == null)
				{
					bool flag12 = (object)outPeerId == null;
					obj11 = (object)(&num2);
					obj12 = (object)(&outChannel);
					reference = ref *(uint*)null;
					arraySegment = (ArraySegment<byte>)0;
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
					array = (byte[])(&value2);
					b = (byte?)(object)(nint)((Handle)outPeerId).InnerHandle__BackingField;
					if (flag12)
					{
						break;
					}
					nint num3 = (nint)outPeerId;
					// not recovered: Unmanaged memory load: [v578 @ X8_v23 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+168]
					b = (byte?)(object)0;
					// not recovered: Indirect call: [v578 @ X8_v23 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
					bool flag13 = _0024EQKfAZ == null;
					obj11 = (object)(&num2);
					obj12 = (object)(&outChannel);
					reference = ref *(uint*)null;
					arraySegment = (ArraySegment<byte>)0;
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
					array = (byte[])(&value2);
					if (flag13)
					{
						break;
					}
					// not recovered: Method not found @26BEC84
					bool flag14 = (nint)obj14 < 257;
					b = (byte?)(object)0;
					if (!flag14)
					{
						bool flag15 = _0024EQKfAZ == null;
						obj11 = (object)(&num2);
						obj12 = (object)(&outChannel);
						reference = ref *(uint*)null;
						arraySegment = (ArraySegment<byte>)0;
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
						array = (byte[])(&value2);
						b = (byte?)(object)0;
						if (flag15)
						{
							break;
						}
						// not recovered: Method not found @26BF84C
						b = (byte?)(object)0;
					}
					bool flag16 = (object)outPeerId == null;
					obj11 = (object)(&num2);
					obj12 = (object)(&outChannel);
					reference = ref *(uint*)null;
					arraySegment = (ArraySegment<byte>)0;
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
					array = (byte[])(&value2);
					if (flag16)
					{
						break;
					}
					bool flag17 = _0024EQKfAZ == null;
					obj11 = (object)(&num2);
					obj12 = (object)(&outChannel);
					reference = ref *(uint*)null;
					arraySegment = (ArraySegment<byte>)0;
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
					array = (byte[])(&value2);
					if (flag17)
					{
						break;
					}
					num = (int)obj4;
					((Dictionary<IntPtr, System.__Canon>)(object)_0024EQKfAZ)[((Handle)outPeerId).InnerHandle__BackingField] = _Canon2;
					value2 = _Canon2;
					_Canon = _Canon2;
					b = (byte?)(object)(nint)((Handle)outPeerId).InnerHandle__BackingField;
				}
				bool flag18 = _0024XRUsLe == null;
				obj11 = (object)(&num2);
				obj12 = (object)(&outChannel);
				reference = ref *(uint*)null;
				arraySegment = (ArraySegment<byte>)0;
				getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
				array = (byte[])(object)_Canon;
				if (flag18)
				{
					break;
				}
				num = (int)obj3;
				if (((Dictionary<System.__Canon, System.__Canon>)(object)_0024XRUsLe).TryGetValue(value2, out value))
				{
					float time = Time.time;
					bool flag19 = value == null;
					obj11 = (object)(&num2);
					obj12 = (object)(&outChannel);
					reference = ref *(uint*)null;
					arraySegment = (ArraySegment<byte>)0;
					p2PInterface = (P2PInterface)(object)value;
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)time;
					array = (byte[])(&value);
					b = (byte?)(object)value2;
					if (flag19)
					{
						break;
					}
					((Handle)(object)value).InnerHandle__BackingField = (IntPtr)time;
					float num4 = (_0024poRTAn = Time.time);
					bool flag20 = (byte)(~(_0024eJHNFm ? 1u : 0u)) != 0;
					object obj15 = !flag20;
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)num4;
					int num5 = (int)value2;
					if (obj15 == null)
					{
						float time2 = Time.time;
						float num6 = time2 - _0024ebuTcU;
						bool flag21 = !(num6 > slowLink);
						getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)num6;
						num5 = (int)value2;
						if (!flag21)
						{
							bool flag22 = (byte)(~(_0024ouJYqF ? 1u : 0u)) != 0;
							object obj16 = !flag22;
							getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)num6;
							num5 = (int)value2;
							if (obj16 == null)
							{
								_0024ouJYqF = true;
								PlayerPrefs.SetInt((string)key, 1);
								getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)num6;
								num5 = 1;
							}
						}
					}
					_0024eJHNFm = true;
					bool flag23 = (byte)(~(_0024APVxhr ? 1u : 0u)) != 0;
					b = (byte?)(object)num5;
					if (!flag23)
					{
						bool flag24 = (byte)(~(_0024ouJYqF ? 1u : 0u)) != 0;
						object obj17 = !flag24;
						b = (byte?)(object)num5;
						if (obj17 == null)
						{
							_0024ouJYqF = true;
							PlayerPrefs.SetInt((string)key, 1);
							b = (byte?)(object)1;
						}
					}
					array = _0024yUiDOS;
					if (num2 != 0)
					{
						if (_0024yUiDOS == null)
						{
							throw new NullReferenceException();
						}
						if (array.Length == 0)
						{
							throw new IndexOutOfRangeException();
						}
						if (array[0] == 50)
						{
							_0024yQFPLk((string)(object)value2, _0024yUiDOS, num2);
							p2PInterface = (P2PInterface)(object)value;
							num = num2;
							goto IL_087a;
						}
					}
					_0024VTiOnS((string)(object)value2, array, num2);
					p2PInterface = (P2PInterface)(object)value;
					num = num2;
				}
				else
				{
					_0024RSryLO((string)(object)value2, outPeerId);
					getNextReceivedPacketSizeOptions = (GetNextReceivedPacketSizeOptions)0;
					array = (byte[])(object)outPeerId;
				}
			}
			goto IL_087a;
			IL_087a:
			obj5--;
			bool flag25 = (nint)obj5 != 1;
			obj11 = (object)(&num2);
			obj12 = (object)(&outChannel);
			reference = ref *(uint*)null;
			arraySegment = (ArraySegment<byte>)0;
			ArraySegment<byte> arraySegment2 = (ArraySegment<byte>)0;
			if (!flag25)
			{
				return;
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x60004C9")]
	[Address(RVA = "0x1AB27C8", Offset = "0x1AAE7C8", Length = "0x800")]
	public void _0024VTiOnS(string _1, byte[] _2, int _3)
	{
		bool flag = _0024uJNaVh._0024pzvkLN(_1, _2, _3);
		int _4 = _3 - 1;
		if (_3 < 1 || !flag)
		{
			return;
		}
		if (_0024FElLne != null)
		{
			// not recovered: Unmanaged memory load: [3CD9898]
			object obj = 0;
			if (!((Dictionary<System.__Canon, System.__Canon>)(object)_0024FElLne).TryGetValue((System.__Canon)(object)_1, out System.__Canon value))
			{
				return;
			}
			bool flag2 = (UnityEngine.Object)(object)value;
			if (!flag2)
			{
				return;
			}
			if (_2 != null)
			{
				if (_2[0] > 39)
				{
					object obj2 = _2[0] - 40;
					bool flag3 = (nint)obj2 < 21;
					object obj3 = !flag3;
					object obj4 = obj2 - 21;
					bool flag4 = obj4 == null;
					object obj5 = !flag4;
					object obj6 = obj3 & obj5;
					if (obj6 != null)
					{
						goto IL_071e;
					}
					object obj7 = 10874880 + 2028;
					// not recovered: Unmanaged memory load: [v294 @ X10_v11+v297 @ X9_v18*2]
					object obj8 = (nint)27994500 + (nint)0;
					// not recovered: Indirect jump: v291 @ X11_v10 (should have been resolved before IL gen)
				}
				if (_2[0] == 1)
				{
					((PlayerNetwork)flag2)._0024pdNxAl((RemotePlayer)(object)value, _2, _3);
					return;
				}
				if (_2[0] != 2)
				{
					if (_2[0] != 3)
					{
						goto IL_071e;
					}
					bool flag5 = _3 < 3;
					object obj9 = !flag5;
					object obj10 = ~obj9;
					if (obj10 != null)
					{
						return;
					}
					byte b = (byte)(_3 - 2);
					object obj11 = _2[1] - b;
					bool flag6 = (nint)obj11 < 0;
					int num = _2[1] ^ b;
					int num2 = _2[1] ^ obj11;
					int num3 = num & num2;
					bool flag7 = num3 < 0;
					bool flag8 = flag6 == flag7;
					object obj12 = !flag8;
					object obj13 = ~obj12;
					byte b2 = ((obj13 != null) ? b : _2[1]);
					Encoding uTF = Encoding.UTF8;
					if (uTF != null)
					{
						nint num4 = (nint)uTF;
						// not recovered: Indirect call: [v636 @ X8_v47 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
						string _5 = default;
						string text = _0024JiuSZU._0024uYBCaN(_5, _1);
						if (value != null)
						{
							object obj14 = value + 40;
							obj14 = text;
							// not recovered: Method not found @1833880
							if (value != null)
							{
								// not recovered: Unmanaged memory load: [v106 @ stack_-38_v5 (System.__Canon)+28]
								_0024yUiyoP._0024aNkGNy(_1, (string)0);
								object obj15 = b2 + 2;
								bool flag9 = (nint)obj15 < _3;
								object obj16 = !flag9;
								if (obj16 == null)
								{
									bool flag10 = (nint)obj15 < _2.Length;
									object obj17 = !flag10;
									if (obj17 != null)
									{
										goto IL_08ad;
									}
									if (value == null)
									{
										goto IL_089f;
									}
									object obj18 = (object)_2 + obj15;
									System.__Canon _Canon = value;
									// not recovered: Unmanaged memory load: [v678 @ X8_v60+20]
									((RemotePlayer)(object)_Canon)._0024oyTZaG(0);
								}
								object obj19 = b2 + 3;
								bool flag11 = (nint)obj19 < _3;
								object obj20 = !flag11;
								if (obj20 == null)
								{
									bool flag12 = (nint)obj19 < _2.Length;
									object obj21 = !flag12;
									if (obj21 != null)
									{
										goto IL_08ad;
									}
									if (value == null)
									{
										goto IL_089f;
									}
									object obj22 = (object)_2 + obj19;
									System.__Canon _Canon2 = value;
									// not recovered: Unmanaged memory load: [v700 @ X8_v59+20]
									((RemotePlayer)(object)_Canon2)._0024jQurLz((byte)0);
								}
								object obj23 = b2 + 7;
								bool flag13 = (nint)obj23 < _3;
								object obj24 = !flag13;
								if (obj24 != null)
								{
									return;
								}
								object obj25 = b2 + 4;
								bool flag14 = (nint)obj25 < _2.Length;
								object obj26 = !flag14;
								if (obj26 == null)
								{
									object obj27 = b2 + 5;
									bool flag15 = (nint)obj27 < _2.Length;
									object obj28 = !flag15;
									if (obj28 == null)
									{
										if (value == null)
										{
											goto IL_089f;
										}
										object obj29 = (object)_2 + obj25;
										object obj30 = (object)_2 + obj27;
										// not recovered: Unmanaged memory load: [v704 @ X10_v5+20]
										nint num5 = 0;
										// not recovered: Unmanaged memory load: [v705 @ X11_v5+20]
										object obj31 = num5 | 0;
										object obj32 = b2 + 6;
										bool flag16 = (nint)obj32 < _2.Length;
										object obj33 = !flag16;
										if (obj33 == null)
										{
											bool flag17 = (nint)obj23 < _2.Length;
											object obj34 = !flag17;
											if (obj34 == null)
											{
												object obj35 = _2 + 32;
												// not recovered: Unmanaged memory load: [v95 @ X11_v8+v445 @ X10_v8]
												nint num6 = 0;
												// not recovered: Unmanaged memory load: [v95 @ X11_v8+v253 @ X8_v56]
												object obj36 = num6 | 0;
												return;
											}
										}
									}
								}
								goto IL_08ad;
							}
						}
					}
				}
				else if (value != null)
				{
					((RemotePlayer)(object)value)._0024JbJehw(_2, 1, _4);
					return;
				}
			}
		}
		goto IL_089f;
		IL_08ad:
		throw new IndexOutOfRangeException();
		IL_089f:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08ad;
		IL_071e:
		bool flag18 = _2[0] < 20;
		object obj37 = !flag18;
		if (obj37 == null)
		{
			bool flag19 = _2[0] < 8;
			object obj38 = !flag19;
			if (obj38 == null)
			{
				bool flag20 = _2[0] < 6;
				object obj39 = !flag20;
				if (obj39 == null)
				{
					// not recovered: Unmanaged memory load: [3CD9DA0]
					object obj40 = 0;
					object obj41 = obj40;
					// not recovered: Unmanaged memory load: [v586 @ X8_v38+98]
					object obj42 = 0;
					if (!(UnityEngine.Object)obj42)
					{
						return;
					}
					object obj43 = obj40;
					// not recovered: Unmanaged memory load: [v628 @ X8_v42+98]
					object obj44 = 0;
					if (obj44 != null)
					{
						((TagGame)obj44)._0024xeISdj(_1, _2, _3);
						return;
					}
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD5050]
					object obj45 = 0;
					object obj46 = obj45;
					// not recovered: Unmanaged memory load: [v595 @ X8_v28+98]
					object obj47 = 0;
					if (!(UnityEngine.Object)obj47)
					{
						return;
					}
					object obj48 = obj45;
					// not recovered: Unmanaged memory load: [v635 @ X8_v32+98]
					object obj49 = 0;
					if (obj49 != null)
					{
						((MimicBot)obj49)._0024lYtFlL(_1, _2, _3);
						return;
					}
				}
			}
			else
			{
				// not recovered: Method not found @1939EC8
				UnityEngine.Object obj50 = default;
				if (!obj50)
				{
					return;
				}
				// not recovered: Method not found @1939EC8
				WarNet warNet = default;
				if ((object)warNet != null)
				{
					warNet._0024yuPama(_1, _2, _3);
					return;
				}
			}
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4900]
			object obj51 = 0;
			object obj52 = obj51;
			// not recovered: Unmanaged memory load: [v564 @ X8_v15+98]
			object obj53 = 0;
			if (!(UnityEngine.Object)obj53)
			{
				return;
			}
			object obj54 = obj51;
			// not recovered: Unmanaged memory load: [v612 @ X8_v19+98]
			object obj55 = 0;
			if (obj55 != null)
			{
				((MapVote)obj55)._0024VDiVqQ(_1, _2, _3);
				return;
			}
		}
		goto IL_089f;
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x1AB39D8", Offset = "0x1AAF9D8", Length = "0x8B8")]
	public unsafe int _0024Xghety(byte[] _1)
	{
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+98]
		object obj3 = 0;
		UnityEngine.Object obj4 = (UnityEngine.Object)obj3;
		Transform transform;
		string text2;
		string text;
		byte[] array;
		if ((bool)(UnityEngine.Object)obj3 && (bool)localRig)
		{
			bool flag = _1 == null;
			text = null;
			array = _1;
			if (!flag)
			{
				bool flag2 = _1.Length == 0;
				text2 = null;
				if (!flag2)
				{
					_1[0] = 1;
					ushort num = (ushort)(_0024tFyDxg + 1);
					_0024tFyDxg = num;
					bool flag3 = _1.Length < 1;
					object obj5 = !flag3;
					object obj6 = _1.Length - 1;
					bool flag4 = obj6 == null;
					object obj7 = ~obj5;
					object obj8 = obj7 | flag4;
					text2 = null;
					if (obj8 == null)
					{
						bool flag5 = _1.Length == 2;
						_1[1] = (byte)num;
						text2 = null;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [this @ X0 (PlayerNetwork)+ED]
							_1[2] = 0;
							GorillaBodyRig gorillaBodyRig = localRig;
							bool flag6 = (object)localRig == null;
							text = null;
							array = _1;
							if (!flag6)
							{
								if ((bool)gorillaBodyRig.head)
								{
									GorillaBodyRig gorillaBodyRig2 = localRig;
									bool flag7 = (object)localRig == null;
									text = null;
									array = _1;
									if (!flag7)
									{
										transform = gorillaBodyRig2.head;
										goto IL_1112;
									}
								}
								else
								{
									bool flag8 = obj3 == null;
									text = null;
									array = _1;
									if (!flag8)
									{
										// not recovered: Unmanaged memory load: [v634 @ X21_v10 (UnityEngine.Object)+20]
										bool flag9 = (nint)0 == 0;
										text = null;
										array = _1;
										if (!flag9)
										{
											// not recovered: Unmanaged memory load: [v634 @ X21_v10 (UnityEngine.Object)+20]
											Transform transform2 = ((Component)0).transform;
											transform = transform2;
											goto IL_1112;
										}
									}
								}
							}
							goto IL_1098;
						}
					}
				}
				goto IL_0e81;
			}
			goto IL_1098;
		}
		return 0;
		IL_139a:
		float num3;
		Quaternion quaternion = default;
		float num2 = num3 * (float)quaternion;
		Quaternion quaternion2;
		float num5 = default;
		float num4 = (float)quaternion2 * num5;
		float num7 = default;
		float num6 = num3 * num7;
		float num9;
		float num8 = num9 * num5;
		float num11 = default;
		float num10 = num3 * num11;
		float num13;
		float num12 = num13 * num5;
		float num14 = num3 * num5;
		object obj9 = quaternion2 * quaternion;
		float num15 = num2 + num4;
		float num16 = num9 * num11;
		float num17 = num9 * (float)quaternion;
		float num18 = num6 + num8;
		float num19 = num13 * (float)quaternion;
		float num20 = num13 * num7;
		float num21 = num10 + num12;
		float num22 = (float)quaternion2 * num7;
		float num23 = num13 * num11;
		float num24 = num14 - (float)obj9;
		float num25 = num9 * num7;
		float num26 = (float)quaternion2 * num11;
		float num27 = num16 + num15;
		Vector3 vector = (Vector3)(num19 + num18);
		float num28 = num22 + num21;
		float num29 = num24 - num25;
		quaternion = (Quaternion)(num27 - num20);
		num7 = (float)vector - num26;
		num11 = num28 - num17;
		num5 = num29 - num23;
		int _2 = default;
		_0024OXjgpt(_1, ref _2, quaternion);
		GorillaBodyRig gorillaBodyRig3 = localRig;
		bool flag10 = (object)localRig == null;
		text = (string)(&_2);
		array = _1;
		object obj14;
		double num32;
		Quaternion rotation = default;
		if (!flag10)
		{
			num7 = gorillaBodyRig3._0024pCheiJ;
			byte b = _0024SrBUzD(gorillaBodyRig3._0024IhoVJJ, gorillaBodyRig3._0024pCheiJ);
			bool flag11 = _2 < _1.Length;
			object obj10 = !flag11;
			quaternion = (Quaternion)gorillaBodyRig3._0024IhoVJJ;
			text2 = (string)(&_2);
			if (obj10 != null)
			{
				goto IL_0e81;
			}
			object obj11 = _1 + _2;
			GorillaBodyRig gorillaBodyRig4 = localRig;
			bool flag12 = (object)localRig == null;
			quaternion = (Quaternion)gorillaBodyRig3._0024IhoVJJ;
			text = (string)(&_2);
			array = _1;
			if (!flag12)
			{
				num7 = gorillaBodyRig4._0024GinKPI;
				obj4 = (UnityEngine.Object)(_2 + 1);
				byte b2 = _0024SrBUzD(gorillaBodyRig4._0024sZxrVT, gorillaBodyRig4._0024GinKPI);
				bool flag13 = (nint)obj4 < _1.Length;
				object obj12 = !flag13;
				quaternion = (Quaternion)gorillaBodyRig4._0024sZxrVT;
				text2 = (string)(&_2);
				if (obj12 != null)
				{
					goto IL_0e81;
				}
				object obj13 = (object)_1 + (object)obj4;
				obj4 = (UnityEngine.Object)(_2 + 3);
				GorillaBodyRig gorillaBodyRig5 = localRig;
				bool flag14 = (object)localRig == null;
				quaternion = (Quaternion)gorillaBodyRig4._0024sZxrVT;
				text = (string)(&_2);
				array = _1;
				if (!flag14)
				{
					bool flag15 = gorillaBodyRig5.voiceLevel < 0f;
					double num30 = 0.0;
					if (!flag15)
					{
						bool flag16 = !((double)gorillaBodyRig5.voiceLevel > 1.0);
						num30 = gorillaBodyRig5.voiceLevel;
						if (!flag16)
						{
							num30 = 1.0;
						}
					}
					double num31 = num30 * 1132396544.0;
					obj14 = _2 + 2;
					// not recovered: Method not found @3AE3D50
					if (num31 < 0.0)
					{
						if (num31 == -0.5)
						{
							num32 = -1.0;
							quaternion = rotation;
							goto IL_1597;
						}
						double num33 = num31 + -0.5;
						// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
						num7 = -0.5f;
						quaternion = (Quaternion)num33;
					}
					else
					{
						if (num31 == 0.5)
						{
							num32 = 1.0;
							quaternion = rotation;
							goto IL_1597;
						}
						double num34 = num31 + 0.5;
						// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
						num7 = 0.5f;
						quaternion = (Quaternion)num34;
					}
					goto IL_15e9;
				}
			}
		}
		goto IL_1098;
		IL_15e9:
		bool flag17 = (nint)obj14 < _1.Length;
		object obj15 = !flag17;
		text2 = (string)(&_2);
		if (obj15 == null)
		{
			object obj16 = (object)_1 + obj14;
			// not recovered: Unmanaged memory load: [3CD48B0]
			object obj17 = 0;
			object obj18 = obj17;
			// not recovered: Unmanaged memory load: [v1200 @ X0_v102+98]
			object obj19 = 0;
			bool flag18 = (UnityEngine.Object)obj19;
			bool flag19 = !flag18;
			_2 = (int)obj4;
			if (!flag19)
			{
				object obj20 = obj17;
				// not recovered: Unmanaged memory load: [v1218 @ X0_v107+98]
				object obj21 = 0;
				bool flag20 = obj21 == null;
				text2 = null;
				if (flag20)
				{
					goto IL_0e8f;
				}
				((WarNet)obj21)._0024geeIPA(_1, ref _2);
			}
			goto IL_0e74;
		}
		goto IL_0e81;
		IL_0e74:
		return _2;
		IL_0e81:
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		goto IL_0e8f;
		IL_1112:
		byte b3 = Vehicles._0024IVYkWz;
		Transform transform3 = Vehicles._0024HPmrJd(b3);
		object obj22 = _1.Length & 0xFFFFFFFCL;
		bool flag21 = obj22 == null;
		text2 = null;
		if (flag21)
		{
			goto IL_0e81;
		}
		_1[3] = b3;
		if ((bool)transform3)
		{
			bool flag22 = (object)transform3 == null;
			text = null;
			array = _1;
			if (flag22)
			{
				goto IL_1098;
			}
			Quaternion rotation2 = transform3.rotation;
			Quaternion quaternion3 = Quaternion.Internal_Inverse(in rotation);
			num3 = num5;
			num13 = num11;
			num9 = num7;
			quaternion2 = quaternion;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4D50]
			object obj23 = 0;
			object obj24 = obj23;
			// not recovered: Unmanaged memory load: [v851 @ X8_v85+98]
			object obj25 = 0;
			quaternion2 = (Quaternion)obj25;
			// not recovered: Unmanaged memory load: [v852 @ X8_v86+4]
			num9 = 0f;
			// not recovered: Unmanaged memory load: [v852 @ X8_v86+8]
			num13 = 0f;
			// not recovered: Unmanaged memory load: [v852 @ X8_v86+C]
			num3 = 0f;
		}
		float num35;
		float num36;
		Quaternion quaternion4;
		if ((bool)transform3)
		{
			bool flag23 = (object)transform3 == null;
			text = null;
			array = _1;
			if (flag23)
			{
				goto IL_1098;
			}
			Vector3 position = transform3.position;
			num35 = num11;
			num36 = num7;
			quaternion4 = quaternion;
			text = null;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj26 = 0;
			object obj27 = obj26;
			// not recovered: Unmanaged memory load: [v883 @ X8_v81+98]
			object obj28 = 0;
			quaternion4 = (Quaternion)obj28;
			// not recovered: Unmanaged memory load: [v884 @ X8_v82+4]
			num36 = 0f;
			// not recovered: Unmanaged memory load: [v884 @ X8_v82+8]
			num35 = 0f;
			text = null;
		}
		bool flag24 = (object)transform == null;
		array = _1;
		Quaternion quaternion5;
		float num56;
		float num57;
		float num58;
		if (!flag24)
		{
			Vector3 position2 = transform.position;
			Vector3 vector2 = (Vector3)(quaternion - quaternion4);
			Vector3 vector3 = quaternion2 * vector2;
			_0024ZFzrum(_1, ref _2, (Vector3)quaternion2);
			Quaternion rotation3 = transform.rotation;
			float num37 = num3 * (float)quaternion2;
			float num38 = (float)quaternion2 * num3;
			float num39 = num3 * num9;
			float num40 = num9 * num3;
			float num41 = num3 * num13;
			float num42 = num13 * num3;
			float num43 = num3 * num3;
			object obj29 = quaternion2 * quaternion2;
			float num44 = num37 + num38;
			float num45 = num9 * num13;
			float num46 = num39 + num40;
			float num47 = num13 * (float)quaternion2;
			float num48 = num41 + num42;
			float num49 = (float)quaternion2 * num9;
			float num50 = num43 - (float)obj29;
			float num51 = num9 * num9;
			float num52 = num13 * num9;
			vector = (Vector3)(num45 + num44);
			num28 = num47 + num46;
			num19 = (float)quaternion2 * num13;
			num18 = num49 + num48;
			float num53 = num9 * (float)quaternion2;
			float num54 = num13 * num13;
			float num55 = num50 - num51;
			quaternion = (Quaternion)(vector - num52);
			num7 = num28 - num19;
			num11 = num18 - num53;
			num5 = num55 - num54;
			_0024OXjgpt(_1, ref _2, quaternion);
			bool flag25 = (object)obj4 == null;
			text = (string)(&_2);
			array = _1;
			if (!flag25)
			{
				// not recovered: Unmanaged memory load: [v634 @ X21_v10 (UnityEngine.Object)+30]
				bool flag26 = (nint)0 == 0;
				text = (string)(&_2);
				array = _1;
				if (!flag26)
				{
					// not recovered: Unmanaged memory load: [v634 @ X21_v10 (UnityEngine.Object)+30]
					Vector3 position3 = ((Transform)0).position;
					vector = (Vector3)(quaternion - quaternion4);
					num28 = num7 - num36;
					num18 = num11 - num35;
					Vector3 vector4 = quaternion2 * vector;
					_0024ZFzrum(_1, ref _2, (Vector3)quaternion2);
					// not recovered: Unmanaged memory load: [v634 @ X21_v10 (UnityEngine.Object)+38]
					bool flag27 = (nint)0 == 0;
					num5 = num3;
					num11 = num13;
					num7 = num9;
					quaternion = quaternion2;
					text = (string)(&_2);
					array = _1;
					if (!flag27)
					{
						// not recovered: Unmanaged memory load: [v634 @ X21_v10 (UnityEngine.Object)+38]
						Vector3 position4 = ((Transform)0).position;
						vector = (Vector3)(quaternion2 - quaternion4);
						num28 = num9 - num36;
						num18 = num13 - num35;
						Vector3 vector5 = quaternion2 * vector;
						_0024ZFzrum(_1, ref _2, (Vector3)quaternion2);
						GorillaBodyRig gorillaBodyRig6 = localRig;
						bool flag28 = (object)localRig == null;
						num5 = num3;
						num11 = num13;
						num7 = num9;
						quaternion = quaternion2;
						text = (string)(&_2);
						array = _1;
						if (!flag28)
						{
							if (!gorillaBodyRig6.leftController)
							{
								// not recovered: Unmanaged memory load: [3CD4D50]
								object obj30 = 0;
								object obj31 = obj30;
								// not recovered: Unmanaged memory load: [v978 @ X8_v76+98]
								object obj32 = 0;
								quaternion5 = (Quaternion)obj32;
								// not recovered: Unmanaged memory load: [v979 @ X8_v77+4]
								num56 = 0f;
								// not recovered: Unmanaged memory load: [v979 @ X8_v77+8]
								num57 = 0f;
								// not recovered: Unmanaged memory load: [v979 @ X8_v77+C]
								num58 = 0f;
								goto IL_11b2;
							}
							GorillaBodyRig gorillaBodyRig7 = localRig;
							bool flag29 = (object)localRig == null;
							num5 = num3;
							num11 = num13;
							num7 = num9;
							quaternion = quaternion2;
							text = null;
							array = _1;
							if (!flag29)
							{
								bool flag30 = (object)gorillaBodyRig7.leftController == null;
								num5 = num3;
								num11 = num13;
								num7 = num9;
								quaternion = quaternion2;
								text = null;
								array = _1;
								if (!flag30)
								{
									Quaternion rotation4 = gorillaBodyRig7.leftController.rotation;
									num58 = num3;
									num57 = num13;
									num56 = num9;
									quaternion5 = quaternion2;
									goto IL_11b2;
								}
							}
						}
					}
				}
			}
		}
		goto IL_1098;
		IL_0e8f:
		NullReferenceException ex2 = new NullReferenceException();
		bool flag31 = (nint)text2 != 1;
		NullReferenceException ex3 = ex2;
		if (!flag31)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj33 = 0;
			byte[] array2 = default;
			nint num59 = (nint)array2;
			text = (string)num59;
			// not recovered: Method not found @1834088
			object obj35 = default;
			object obj34 = obj35 & 1;
			bool flag32 = obj34 == null;
			array = array2;
			nint num61;
			if (!flag32)
			{
				object obj36 = 0;
				object obj38 = default;
				object obj37 = (object)(&obj38);
				object obj39 = 0;
				// not recovered: Method not found @3AE3D80
				// not recovered: Unmanaged memory load: [v839 @ X20_v10+v500 @ X22_v8*8]
				array = (byte[])0;
				// not recovered: Unmanaged memory load: [v839 @ X20_v10+v500 @ X22_v8*8]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v839 @ X20_v10+v500 @ X22_v8*8]
					Type type = ((Exception)0).GetType();
					bool flag33 = (object)type == null;
					text = null;
					if (!flag33)
					{
						nint num60 = (nint)type;
						// not recovered: Indirect call: [v626 @ X8_v20 (Il2CppClass<System.Type>)+1B0] (should have been resolved before IL gen)
						// not recovered: Method not found @18338E0
						string text3 = default;
						string text4 = default;
						string item = text3 + text4;
						bool flag34 = _0024sBZtPP == null;
						num61 = unchecked((nint)null);
						text = text4;
						if (!flag34)
						{
							// not recovered: Method not found @18338E0
							bool flag35 = ((HashSet<System.__Canon>)(object)_0024sBZtPP).Add((System.__Canon)(object)item);
							bool flag36 = !flag35;
							_2 = (int)obj4;
							if (!flag36)
							{
								// not recovered: Method not found @18338E0
								// not recovered: Unmanaged memory load: [v839 @ X20_v10+v500 @ X22_v8*8]
								Debug.LogException((Exception)0);
								_2 = (int)obj4;
							}
							goto IL_0e74;
						}
					}
				}
				goto IL_1098;
			}
			// not recovered: Method not found @3AE3E10
			object obj40 = array;
			text2 = (string)(61775872 + 568);
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			num61 = unchecked((nint)null);
			NullReferenceException ex4 = default;
			ex3 = ex4;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
		IL_1597:
		double num62 = (double)quaternion + num32;
		object obj41 = quaternion & 1;
		bool flag37 = obj41 == null;
		object obj42 = !flag37;
		if (obj42 != null)
		{
			quaternion = (Quaternion)num62;
		}
		num7 = (float)num62;
		goto IL_15e9;
		IL_11b2:
		float num63 = num3 * (float)quaternion5;
		float num64 = (float)quaternion2 * num58;
		float num65 = num3 * num56;
		float num66 = num9 * num58;
		float num67 = num3 * num57;
		float num68 = num13 * num58;
		float num69 = num3 * num58;
		object obj43 = quaternion2 * quaternion5;
		float num70 = num63 + num64;
		float num71 = num9 * num57;
		float num72 = num65 + num66;
		float num73 = num13 * (float)quaternion5;
		float num74 = num67 + num68;
		float num75 = (float)quaternion2 * num56;
		float num76 = num69 - (float)obj43;
		float num77 = num9 * num56;
		float num78 = num13 * num56;
		vector = (Vector3)(num71 + num70);
		num28 = num73 + num72;
		num19 = (float)quaternion2 * num57;
		num18 = num75 + num74;
		float num79 = num9 * (float)quaternion5;
		float num80 = num13 * num57;
		float num81 = num76 - num77;
		quaternion = (Quaternion)(vector - num78);
		num7 = num28 - num19;
		num11 = num18 - num79;
		num5 = num81 - num80;
		_0024OXjgpt(_1, ref _2, quaternion);
		GorillaBodyRig gorillaBodyRig8 = localRig;
		bool flag38 = (object)localRig == null;
		text = (string)(&_2);
		array = _1;
		if (!flag38)
		{
			if (!gorillaBodyRig8.rightController)
			{
				// not recovered: Unmanaged memory load: [3CD4D50]
				object obj44 = 0;
				object obj45 = obj44;
				// not recovered: Unmanaged memory load: [v1016 @ X8_v71+98]
				object obj46 = 0;
				quaternion = (Quaternion)obj46;
				// not recovered: Unmanaged memory load: [v1017 @ X8_v72+4]
				num7 = 0f;
				// not recovered: Unmanaged memory load: [v1017 @ X8_v72+8]
				num11 = 0f;
				// not recovered: Unmanaged memory load: [v1017 @ X8_v72+C]
				num5 = 0f;
				goto IL_139a;
			}
			GorillaBodyRig gorillaBodyRig9 = localRig;
			bool flag39 = (object)localRig == null;
			text = null;
			array = _1;
			if (!flag39)
			{
				bool flag40 = (object)gorillaBodyRig9.rightController == null;
				text = null;
				array = _1;
				if (!flag40)
				{
					Quaternion rotation5 = gorillaBodyRig9.rightController.rotation;
					goto IL_139a;
				}
			}
		}
		goto IL_1098;
		IL_1098:
		throw new NullReferenceException();
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x1AB4754", Offset = "0x1AB0754", Length = "0x1C8")]
	private static byte _0024SrBUzD(float _1, float _2)
	{
		bool flag = _1 < 0f;
		double num = _2;
		double num2 = 0.0;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = 1.0;
			num2 = _1;
			if (!flag2)
			{
				num = 1.0;
				num2 = 1.0;
			}
		}
		double num3 = num2 * 15.0;
		// not recovered: Method not found @3AE3D50
		double num4;
		double num5 = default;
		double num6;
		double num7;
		if (num3 < 0.0)
		{
			if (num3 == -0.5)
			{
				num4 = num5;
				num6 = -1.0;
				goto IL_02cc;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num7 = num3;
		}
		else
		{
			if (num3 == 0.5)
			{
				num4 = num5;
				num6 = 1.0;
				goto IL_02cc;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num7 = num3;
		}
		goto IL_0316;
		IL_0356:
		double num9;
		double num10;
		double num8 = num9 + num10;
		object obj = num9 & 1;
		bool flag3 = obj == null;
		object obj2 = !flag3;
		if (obj2 != null)
		{
			num9 = num8;
		}
		goto IL_03a0;
		IL_03a0:
		return (byte)(num9 | num7);
		IL_0316:
		bool flag4 = _2 < 0f;
		double num11 = 0.0;
		if (!flag4)
		{
			bool flag5 = !((double)_2 > 1.0);
			num11 = _2;
			if (!flag5)
			{
				num11 = 1.0;
			}
		}
		double num12 = num11 * 15.0;
		// not recovered: Method not found @3AE3D50
		if (num12 < 0.0)
		{
			if (num12 == -0.5)
			{
				num9 = num5;
				num10 = -1.0;
				goto IL_0356;
			}
			num9 = num12 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
		}
		else
		{
			if (num12 == 0.5)
			{
				num9 = num5;
				num10 = 1.0;
				goto IL_0356;
			}
			num9 = num12 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
		}
		goto IL_03a0;
		IL_02cc:
		double num13 = num4 + num6;
		object obj3 = num4 & 1;
		bool flag6 = obj3 == null;
		object obj4 = !flag6;
		num7 = ((obj4 != null) ? num13 : num4);
		goto IL_0316;
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x1AB06D0", Offset = "0x1AAC6D0", Length = "0x3A8")]
	private int _0024ubpXtf(byte[] _1)
	{
		Encoding uTF = Encoding.UTF8;
		RoomManager roomManager = rooms;
		if ((object)rooms != null)
		{
			// not recovered: Unmanaged memory load: [3CD99D0]
			object obj = 0;
			string _2 = (string)((roomManager._0024LvZsCC != null) ? roomManager._0024LvZsCC : obj);
			string text = _0024JiuSZU._0024bENowp(_2);
			if (uTF != null)
			{
				nint num = (nint)uTF;
				// not recovered: Indirect call: [v193 @ X8_v6 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				Array array = default;
				if (array != null)
				{
					// not recovered: Unmanaged memory load: [v181 @ X0_v11 (System.Array)+18]
					object obj2 = -32;
					bool flag = (nint)obj2 < 0;
					// not recovered: Unmanaged memory load: [v181 @ X0_v11 (System.Array)+18]
					int num2 = (int)((nint)0 ^ (nint)0x20);
					// not recovered: Unmanaged memory load: [v181 @ X0_v11 (System.Array)+18]
					int num3 = 0 ^ obj2;
					int num4 = num2 & num3;
					bool flag2 = num4 < 0;
					bool flag3 = flag == flag2;
					object obj3 = !flag3;
					object obj4 = ~obj3;
					int num5;
					if (obj4 == null)
					{
						// not recovered: Unmanaged memory load: [v181 @ X0_v11 (System.Array)+18]
						num5 = 0;
					}
					else
					{
						num5 = 32;
					}
					if (_1 != null)
					{
						if (_1.Length != 0)
						{
							bool flag4 = _1.Length == 1;
							_1[0] = 3;
							if (!flag4)
							{
								// not recovered: Unmanaged memory load: [3CD5158]
								object obj5 = 0;
								_1[1] = (byte)num5;
								Buffer.BlockCopy(array, 0, _1, 2, num5);
								object obj6 = obj5;
								// not recovered: Unmanaged memory load: [v362 @ X0_v18+98]
								object obj7 = 0;
								if (!(UnityEngine.Object)obj7)
								{
									object obj8 = 8;
								}
								else
								{
									object obj9 = obj5;
									// not recovered: Unmanaged memory load: [v182 @ X0_v54+98]
									object obj10 = 0;
									object obj11 = obj10;
									if (obj10 == null)
									{
										goto IL_0470;
									}
									// not recovered: Unmanaged memory load: [v194 @ X8_v42+40]
									object obj8 = 0;
								}
								object obj12 = num5 + 2;
								bool flag5 = (nint)obj12 < _1.Length;
								object obj13 = !flag5;
								if (obj13 == null)
								{
									object obj14 = (object)_1 + obj12;
									object obj15 = num5 + 3;
									byte b = TeamBalance._0024Sksjvb();
									bool flag6 = (nint)obj15 < _1.Length;
									object obj16 = !flag6;
									if (obj16 == null)
									{
										object obj17 = (object)_1 + obj15;
										// not recovered: Unmanaged memory load: [3CD48B0]
										object obj18 = 0;
										object obj19 = obj18;
										// not recovered: Unmanaged memory load: [v423 @ X0_v31+98]
										object obj20 = 0;
										int num6;
										int num7;
										if (!(UnityEngine.Object)obj20)
										{
											num6 = 0;
											num7 = 0;
										}
										else
										{
											object obj21 = obj18;
											// not recovered: Unmanaged memory load: [v469 @ X0_v38+98]
											object obj22 = 0;
											if (obj22 == null)
											{
												goto IL_0470;
											}
											((WarNet)obj22)._0024RVmtil(out int _3, out int _4);
											num6 = _3;
											num7 = _4;
										}
										object obj23 = num5 + 4;
										object obj24 = num6 - 65535;
										bool flag7 = (nint)obj24 < 0;
										int num8 = num6 ^ 0xFFFF;
										int num9 = num6 ^ obj24;
										int num10 = num8 & num9;
										bool flag8 = num10 < 0;
										bool flag9 = flag7 == flag8;
										object obj25 = !flag9;
										object obj26 = ~obj25;
										if (obj26 != null)
										{
											num6 = 65535;
										}
										object obj27 = num7 - 65535;
										bool flag10 = (nint)obj27 < 0;
										int num11 = num7 ^ 0xFFFF;
										int num12 = num7 ^ obj27;
										int num13 = num11 & num12;
										bool flag11 = num13 < 0;
										bool flag12 = flag10 == flag11;
										object obj28 = !flag12;
										object obj29 = ~obj28;
										if (obj29 != null)
										{
											num7 = 65535;
										}
										bool flag13 = (nint)obj23 < _1.Length;
										object obj30 = !flag13;
										if (obj30 == null)
										{
											object obj31 = (object)_1 + obj23;
											object obj32 = num5 + 5;
											bool flag14 = (nint)obj32 < _1.Length;
											object obj33 = !flag14;
											if (obj33 == null)
											{
												int num14 = num6 >> 8;
												object obj34 = (object)_1 + obj32;
												object obj35 = num5 + 6;
												bool flag15 = (nint)obj35 < _1.Length;
												object obj36 = !flag15;
												if (obj36 == null)
												{
													object obj37 = (object)_1 + obj35;
													object obj38 = num5 + 7;
													bool flag16 = (nint)obj38 < _1.Length;
													object obj39 = !flag16;
													if (obj39 == null)
													{
														int num15 = num7 >> 8;
														object obj40 = (object)_1 + obj38;
														return num5 + 8;
													}
												}
											}
										}
									}
								}
							}
						}
						IndexOutOfRangeException ex = new IndexOutOfRangeException();
					}
				}
			}
		}
		goto IL_0470;
		IL_0470:
		NullReferenceException ex2 = new NullReferenceException();
		return (int)ex2;
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x1AB4298", Offset = "0x1AB0298", Length = "0x360")]
	private void _0024pdNxAl(RemotePlayer _1, byte[] _2, int _3)
	{
		if (_3 < 91)
		{
			return;
		}
		bool flag = _2.Length < 1;
		object obj = !flag;
		object obj2 = _2.Length - 1;
		bool flag2 = obj2 == null;
		object obj3 = ~obj;
		object obj4 = obj3 | flag2;
		if (obj4 == null && _2.Length != 2)
		{
			bool flag3 = _2.Length < 3;
			object obj5 = !flag3;
			object obj6 = _2.Length - 3;
			bool flag4 = obj6 == null;
			object obj7 = ~obj5;
			object obj8 = obj7 | flag4;
			if (obj8 == null)
			{
				int _4 = default;
				Vector3 vector = _0024HVQfVv(_2, ref _4);
				Quaternion quaternion = _0024jursOQ(_2, ref _4);
				Vector3 vector2 = _0024HVQfVv(_2, ref _4);
				Vector3 vector3 = _0024HVQfVv(_2, ref _4);
				float num2 = default;
				float num = num2 * num2;
				object obj10 = default;
				object obj9 = obj10 * obj10;
				object obj11 = num2 * num2;
				object obj12 = obj10 * obj10;
				Vector3 vector4 = default;
				object obj13 = vector4 * vector4;
				object obj14 = vector4 * vector4;
				float num3 = num + (float)obj9;
				float num4 = num2 * num2;
				object obj15 = obj11 + obj12;
				object obj16 = obj10 * obj10;
				float num5 = (float)obj13 + num3;
				object obj17 = obj14 + obj15;
				float num6 = num4 + (float)obj16;
				object obj18 = vector4 * vector4;
				float num7 = (float)obj18 + num6;
				float num8 = num5 + (float)obj17;
				float num9 = num8 + num7;
				object obj19 = num9 >> 23;
				object obj20 = obj19 & 0xFF;
				bool flag5 = (nint)obj20 < 254;
				object obj21 = !flag5;
				object obj22 = obj20 - 254;
				bool flag6 = obj22 == null;
				object obj23 = !flag6;
				object obj24 = obj21 & obj23;
				if (obj24 != null)
				{
					return;
				}
				// not recovered: Unmanaged memory load: [A1DEE8]
				if (num9 > 0f)
				{
					return;
				}
				Quaternion quaternion2 = _0024jursOQ(_2, ref _4);
				Quaternion quaternion3 = _0024jursOQ(_2, ref _4);
				bool flag7 = _4 < _2.Length;
				object obj25 = !flag7;
				if (obj25 == null)
				{
					object obj26 = _4 + 1;
					bool flag8 = (nint)obj26 < _2.Length;
					object obj27 = !flag8;
					if (obj27 == null)
					{
						object obj28 = _4 + 2;
						bool flag9 = (nint)obj28 < _2.Length;
						object obj29 = !flag9;
						if (obj29 == null)
						{
							object obj30 = (object)_2 + obj28;
							object obj31 = _2 + _4;
							int num10 = _4 + 3;
							// not recovered: Unmanaged memory load: [v635 @ X10_v7+20]
							object obj32 = (nint)0 >> 4;
							// not recovered: Unmanaged memory load: [v629 @ X10_v5+20]
							object obj33 = (nint)0 / (nint)1132396544;
							double num11 = (double)obj32 / 15.0;
							_1._0024ZCgvYP(_2[1], _2[3], (Vector3)num2, (Quaternion)num2, (Vector3)num2, vector4, (Quaternion)num2, (Quaternion)vector4, num2, num9, num2, num9, (float)num11);
							if (num10 < _3)
							{
								// not recovered: Method not found @1939EC8
								UnityEngine.Object obj34 = default;
								if ((bool)obj34)
								{
									// not recovered: Method not found @1939EC8
									WarNet warNet = default;
									warNet._0024swHltg(_1, _2, num10, _3);
								}
							}
							return;
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x1AB4AC0", Offset = "0x1AB0AC0", Length = "0xA8")]
	private static void _0024OUpqwt(byte[] _1, ref int _2, float _3)
	{
		int value = _2.m_value + 1;
		_2.m_value = value;
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _1 + _2.m_value;
			int value2 = _2.m_value + 1;
			_2.m_value = value2;
			bool flag2 = _2.m_value < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _3 >> 8;
				object obj5 = _1 + _2.m_value;
				int value3 = _2.m_value + 1;
				_2.m_value = value3;
				bool flag3 = _2.m_value < _1.Length;
				object obj6 = !flag3;
				if (obj6 == null)
				{
					object obj7 = _3 >> 16;
					object obj8 = _1 + _2.m_value;
					int value4 = _2.m_value + 1;
					_2.m_value = value4;
					bool flag4 = _2.m_value < _1.Length;
					object obj9 = !flag4;
					if (obj9 == null)
					{
						object obj10 = _3 >> 24;
						object obj11 = _1 + _2.m_value;
						return;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1AB4B68", Offset = "0x1AB0B68", Length = "0x80")]
	private static float _0024OLtEzF(byte[] _1, ref int _2)
	{
		bool flag = _2.m_value < _1.Length;
		object obj = !flag;
		if (obj == null)
		{
			object obj2 = _2.m_value + 1;
			bool flag2 = (nint)obj2 < _1.Length;
			object obj3 = !flag2;
			if (obj3 == null)
			{
				object obj4 = _2.m_value + 2;
				bool flag3 = (nint)obj4 < _1.Length;
				object obj5 = !flag3;
				if (obj5 == null)
				{
					object obj6 = _2.m_value + 3;
					bool flag4 = (nint)obj6 < _1.Length;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						object obj8 = (object)_1 + obj2;
						object obj9 = _1 + _2.m_value;
						object obj10 = _1 + 32;
						int value = _2.m_value + 4;
						_2.m_value = value;
						// not recovered: Unmanaged memory load: [v127 @ X12_v4+20]
						nint num = 0;
						// not recovered: Unmanaged memory load: [v126 @ X11_v3+20]
						object obj11 = num | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v81 @ X9_v3]
						object obj12 = obj11 | 0;
						// not recovered: Unmanaged memory load: [v105 @ X13_v1+v80 @ X10_v3]
						return obj12 | 0;
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1AB45F8", Offset = "0x1AB05F8", Length = "0xA4")]
	private static void _0024ZFzrum(byte[] _1, ref int _2, Vector3 _3)
	{
		_0024OUpqwt(_1, ref _2, (float)_3);
		float _4 = default;
		_0024OUpqwt(_1, ref _2, _4);
		float _5 = default;
		_0024OUpqwt(_1, ref _2, _5);
	}

	[Token(Token = "0x60004D1")]
	[Address(RVA = "0x1AB491C", Offset = "0x1AB091C", Length = "0x9C")]
	private static Vector3 _0024HVQfVv(byte[] _1, ref int _2)
	{
		float num = _0024OLtEzF(_1, ref _2);
		float num2 = _0024OLtEzF(_1, ref _2);
		float num3 = _0024OLtEzF(_1, ref _2);
		return (Vector3)_1;
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x1AB469C", Offset = "0x1AB069C", Length = "0xB8")]
	private static void _0024OXjgpt(byte[] _1, ref int _2, Quaternion _3)
	{
		_0024OUpqwt(_1, ref _2, (float)_3);
		float _4 = default;
		_0024OUpqwt(_1, ref _2, _4);
		float _5 = default;
		_0024OUpqwt(_1, ref _2, _5);
		float _6 = default;
		_0024OUpqwt(_1, ref _2, _6);
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x1AB49B8", Offset = "0x1AB09B8", Length = "0x108")]
	private static Quaternion _0024jursOQ(byte[] _1, ref int _2)
	{
		float num = _0024OLtEzF(_1, ref _2);
		float num2 = _0024OLtEzF(_1, ref _2);
		float num3 = _0024OLtEzF(_1, ref _2);
		float num4 = _0024OLtEzF(_1, ref _2);
		// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
		// not recovered: Unmanaged memory load: [A1DF14]
		object obj = default;
		if ((nint)obj < 0)
		{
		}
		return (Quaternion)_1;
	}

	[Token(Token = "0x60004D4")]
	[Address(RVA = "0x1AB4BE8", Offset = "0x1AB0BE8", Length = "0x11C")]
	private void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v64 @ X0_v6+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 == this)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v115 @ X0_v12+98]
			object obj5 = 0;
			obj5 = 0;
			object obj6 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x1AB4D04", Offset = "0x1AB0D04", Length = "0x574")]
	public PlayerNetwork()
	{
		// not recovered: Unmanaged memory load: [3CD9DE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD9DF0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4EE8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD9E00]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD51A0]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj6 = 0;
		sendRate = 20f;
		object obj7 = this + 64;
		obj7 = obj;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj8 = this + 72;
		obj8 = dictionary;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj9 = this + 80;
		obj9 = list;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary2 = new Dictionary<System.__Canon, System.__Canon>();
		object obj10 = this + 88;
		obj10 = dictionary2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary3 = new Dictionary<System.__Canon, float>();
		object obj11 = this + 96;
		obj11 = dictionary3;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD8930]
		object obj12 = 0;
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj13 = this + 104;
		obj13 = list2;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD7DD0]
		object obj14 = 0;
		HashSet<System.__Canon> hashSet = new HashSet<System.__Canon>();
		object obj15 = this + 112;
		obj15 = hashSet;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD4DC0]
		object obj16 = 0;
		List<System.__Canon> list3 = new List<System.__Canon>();
		object obj17 = this + 120;
		obj17 = list3;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj18 = this + 128;
		object obj19 = default;
		obj18 = obj19;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj20 = this + 136;
		object obj21 = default;
		obj20 = obj21;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9E28]
		object obj22 = 0;
		Dictionary<IntPtr, System.__Canon> dictionary4 = new Dictionary<IntPtr, System.__Canon>();
		object obj23 = this + 144;
		obj23 = dictionary4;
		// not recovered: Method not found @1833880
		relayAfter = 12f;
		// not recovered: Unmanaged memory load: [3CD9E30]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [A1D580]
		strangerTime = 0f;
		Dictionary<System.__Canon, System.__Canon> dictionary5 = new Dictionary<System.__Canon, System.__Canon>();
		object obj25 = this + 264;
		_0024czAVBi = (Dictionary<string, _0024Nedegj>)(object)dictionary5;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9E38]
		object obj26 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary6 = new Dictionary<System.__Canon, System.__Canon>();
		object obj27 = this + 288;
		_0024XRUsLe = (Dictionary<string, _0024TusOJa>)(object)dictionary6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9E68]
		object obj28 = 0;
		Queue<System.__Canon> queue = new Queue<System.__Canon>();
		object obj29 = this + 296;
		_0024GYqiPF = (Queue<string>)(object)queue;
		// not recovered: Method not found @1833880
		HashSet<System.__Canon> hashSet2 = new HashSet<System.__Canon>();
		object obj30 = this + 304;
		_0024sBZtPP = (HashSet<string>)(object)hashSet2;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, float> dictionary7 = new Dictionary<System.__Canon, float>();
		object obj31 = this + 312;
		_0024vQqGAq = (Dictionary<string, float>)(object)dictionary7;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9E58]
		object obj32 = 0;
		List<KeyValuePair<float, System.__Canon>> list4 = new List<KeyValuePair<float, System.__Canon>>();
		object obj33 = this + 328;
		_0024EvBMRP = (List<KeyValuePair<float, string>>)(object)list4;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [A1CF90]
		maxListeners = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array = default;
		_0024LrUuEK = array;
		object obj34 = this + 344;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		byte[] array2 = default;
		_0024WdmTvR = array2;
		object obj35 = this + 352;
		// not recovered: Method not found @1833880
		List<System.__Canon> list5 = new List<System.__Canon>();
		object obj36 = this + 360;
		_0024uIDtxU = (List<string>)(object)list5;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [3CD9E50]
		object obj37 = 0;
		List<KeyValuePair<float, System.__Canon>> list6 = new List<KeyValuePair<float, System.__Canon>>();
		object obj38 = this + 376;
		_0024NUXnXq = (List<KeyValuePair<float, _0024TusOJa>>)(object)list6;
		// not recovered: Method not found @1833880
		base._002Ector();
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x1AB5278", Offset = "0x1AB1278", Length = "0xD0")]
	static PlayerNetwork()
	{
		// not recovered: Unmanaged memory load: [3CD9D70]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [3CD9E70]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD9E78]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CD4C58]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
		object obj6 = 0;
		Comparison<KeyValuePair<float, System.__Canon>> comparison = new Comparison<KeyValuePair<float, System.__Canon>>(obj6, (IntPtr)obj4);
		object obj7 = obj5;
		// not recovered: Unmanaged memory load: [v69 @ X8_v5+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v69 @ X8_v5+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
	}
}
