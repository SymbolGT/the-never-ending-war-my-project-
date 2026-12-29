using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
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
				return false;
			}
		}

		[Token(Token = "0x170000AD")]
		public bool _0024TuhcKq
		{
			[Token(Token = "0x60004D9")]
			[Address(RVA = "0x1AB0A78", Offset = "0x1AACA78", Length = "0x1C")]
			get
			{
				return false;
			}
		}

		[Token(Token = "0x170000AE")]
		public float _0024RNniif
		{
			[Token(Token = "0x60004DA")]
			[Address(RVA = "0x1AAD484", Offset = "0x1AA9484", Length = "0x14")]
			get
			{
				return 0f;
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x600048B")]
		[Address(RVA = "0x1AAD0A4", Offset = "0x1AA90A4", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x170000A3")]
	public IReadOnlyList<RemotePlayer> _0024TuhcKq
	{
		[Token(Token = "0x600048C")]
		[Address(RVA = "0x1AAD10C", Offset = "0x1AA910C", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A4")]
	public string _0024RNniif
	{
		[Token(Token = "0x600048D")]
		[Address(RVA = "0x1AAD114", Offset = "0x1AA9114", Length = "0xAC")]
		get
		{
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x1AAD1C8", Offset = "0x1AA91C8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000A6")]
	public IEnumerable<string> _0024RDPaOs
	{
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x1AAD1D0", Offset = "0x1AA91D0", Length = "0x50")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170000A7")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x1AAD220", Offset = "0x1AA9220", Length = "0x160")]
		get
		{
			return false;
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x1AAD388", Offset = "0x1AA9388", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000A9")]
	public float _0024OrCBuW
	{
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x1AAD390", Offset = "0x1AA9390", Length = "0x50")]
		get
		{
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
			return null;
		}
	}

	[Token(Token = "0x170000AB")]
	public static bool _0024qpRVuG
	{
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x1AB0FD4", Offset = "0x1AACFD4", Length = "0x54")]
		get
		{
			return false;
		}
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0x1AB14E4", Offset = "0x1AAD4E4", Length = "0x94")]
		set
		{
		}
	}

	[Token(Token = "0x6000495")]
	[Address(RVA = "0x1AAD3E0", Offset = "0x1AA93E0", Length = "0xA4")]
	public float _0024sSclBt(string _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000496")]
	[Address(RVA = "0x1AA4084", Offset = "0x1AA0084", Length = "0x70")]
	public RemotePlayer _0024AynqvE(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x1AA4A84", Offset = "0x1AA0A84", Length = "0x1C0")]
	public void _0024QVlDOa(string _1, byte[] _2, int _3, bool _4)
	{
	}

	[Token(Token = "0x6000499")]
	[Address(RVA = "0x1AAD63C", Offset = "0x1AA963C", Length = "0x154")]
	public void _0024JyIUcS(byte[] _1, int _2, bool _3)
	{
	}

	[Token(Token = "0x600049A")]
	[Address(RVA = "0x1AAD790", Offset = "0x1AA9790", Length = "0x1EC")]
	public void _0024lwBgJM(byte[] _1, int _2, int _3)
	{
	}

	[Token(Token = "0x600049B")]
	[Address(RVA = "0x1AAD97C", Offset = "0x1AA997C", Length = "0x328")]
	private void Awake()
	{
	}

	[Token(Token = "0x600049C")]
	[Address(RVA = "0x1AADCA4", Offset = "0x1AA9CA4", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600049D")]
	[Address(RVA = "0x1AADD24", Offset = "0x1AA9D24", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600049E")]
	[Address(RVA = "0x1AADDA4", Offset = "0x1AA9DA4", Length = "0x2C8")]
	private void _0024pleanG()
	{
	}

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x1AAE144", Offset = "0x1AAA144", Length = "0x430")]
	private void Update()
	{
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x1AAE574", Offset = "0x1AAA574", Length = "0x384")]
	private bool _0024mcDszX()
	{
		return false;
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x1AB1060", Offset = "0x1AAD060", Length = "0xF8")]
	private void _0024KNkEKL(ref OnIncomingConnectionRequestInfo _1)
	{
	}

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x1AB1318", Offset = "0x1AAD318", Length = "0xF8")]
	private void _0024ReQuFj(ref OnRemoteConnectionClosedInfo _1)
	{
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x1AB1224", Offset = "0x1AAD224", Length = "0xF4")]
	private void _0024RSryLO(string _1, ProductUserId _2)
	{
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x1AAF4C8", Offset = "0x1AAB4C8", Length = "0x364")]
	private void _0024MpDbAY()
	{
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x1AB1028", Offset = "0x1AAD028", Length = "0x38")]
	private void _0024emeWtb()
	{
	}

	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x1AAF82C", Offset = "0x1AAB82C", Length = "0x24")]
	private void _0024SPCIrg()
	{
	}

	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x1AB1578", Offset = "0x1AAD578", Length = "0x1A4")]
	private void _0024pCZOca()
	{
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x1AAF850", Offset = "0x1AAB850", Length = "0x210")]
	private void _0024AIKwUL()
	{
	}

	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x1AB171C", Offset = "0x1AAD71C", Length = "0x154")]
	private void _0024TBLcya()
	{
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x1AAE06C", Offset = "0x1AAA06C", Length = "0xD8")]
	private void _0024GwEMRD(string _1)
	{
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x1AB1158", Offset = "0x1AAD158", Length = "0xCC")]
	private void _0024wFmblS(ProductUserId _1)
	{
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x1AB1418", Offset = "0x1AAD418", Length = "0xCC")]
	private void _0024ErhQqs(ProductUserId _1)
	{
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x1AAE8F8", Offset = "0x1AAA8F8", Length = "0xBD0")]
	private void _0024VVziGy()
	{
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x1AB19F8", Offset = "0x1AAD9F8", Length = "0x150")]
	private void _0024CPsshy(string _1, ProductUserId _2, _0024TusOJa _3, float _4)
	{
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x1AB1B50", Offset = "0x1AADB50", Length = "0x34")]
	private void _0024BQjlhF(string _1)
	{
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x1AB0A94", Offset = "0x1AACA94", Length = "0xB8")]
	private void _0024VGfhwH(string _1, int _2)
	{
	}

	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x1AB1CC4", Offset = "0x1AADCC4", Length = "0x58")]
	private bool _0024mLXlny(_0024TusOJa _1)
	{
		return false;
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x1AB1D1C", Offset = "0x1AADD1C", Length = "0x54")]
	private static bool _0024mfxHuC(byte _1)
	{
		return false;
	}

	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x1AAD498", Offset = "0x1AA9498", Length = "0x154")]
	private void _0024HWLGTM(string _1, byte[] _2, int _3, bool _4)
	{
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x1AB1D70", Offset = "0x1AADD70", Length = "0x428")]
	private string _0024gjfdTG(string _1, _0024TusOJa _2)
	{
		return null;
	}

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x1AB2414", Offset = "0x1AAE414", Length = "0x98")]
	private static int Start(string _1, string _2)
	{
		return 0;
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x1AB24AC", Offset = "0x1AAE4AC", Length = "0xAC")]
	private static uint _0024MqCrme(string _1)
	{
		return 0u;
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x1AB2198", Offset = "0x1AAE198", Length = "0x27C")]
	private void _0024spzBmv(string _1, string _2, byte _3, byte[] _4, int _5, int _6, bool _7)
	{
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x1AB2558", Offset = "0x1AAE558", Length = "0x270")]
	private void _0024yQFPLk(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x1AAFFC8", Offset = "0x1AABFC8", Length = "0x154")]
	private void _0024mTuEtN()
	{
	}

	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x1AB33B0", Offset = "0x1AAF3B0", Length = "0x198")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x1AB011C", Offset = "0x1AAC11C", Length = "0x5B4")]
	private void _0024bRbysf()
	{
	}

	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x1AB3548", Offset = "0x1AAF548", Length = "0x3D8")]
	private void _0024yiSUtl(Vector3 _1)
	{
	}

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x1AB399C", Offset = "0x1AAF99C", Length = "0x3C")]
	public static float _0024mBAzFt(bool _1, bool _2, float _3)
	{
		return 0f;
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x1AB3920", Offset = "0x1AAF920", Length = "0x24")]
	public static float _0024GHchyp(int _1)
	{
		return 0f;
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x1AB3944", Offset = "0x1AAF944", Length = "0x58")]
	public static float _0024yBlkWZ(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x1AB0B4C", Offset = "0x1AACB4C", Length = "0x488")]
	private void _0024VCNslO(int _1, bool _2)
	{
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x1AB1B98", Offset = "0x1AADB98", Length = "0x12C")]
	private void _0024UpnyZh(ProductUserId _1, byte _2, int _3, PacketReliability _4)
	{
	}

	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x1AB2FC8", Offset = "0x1AAEFC8", Length = "0x3E8")]
	public RemotePlayer _0024sGSQBM(string _1)
	{
		return null;
	}

	[Token(Token = "0x60004C5")]
	[Address(RVA = "0x1AB1870", Offset = "0x1AAD870", Length = "0x180")]
	public void _0024dRIixD(string _1)
	{
	}

	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x1AB4290", Offset = "0x1AB0290", Length = "0x8")]
	public void _0024fquoLd()
	{
	}

	[Token(Token = "0x60004C7")]
	[Address(RVA = "0x1AAC39C", Offset = "0x1AA839C", Length = "0xAC")]
	public void _0024PBYOBn(RemotePlayer _1)
	{
	}

	[Token(Token = "0x60004C8")]
	[Address(RVA = "0x1AAFA60", Offset = "0x1AABA60", Length = "0x568")]
	private void _0024cFVApC()
	{
	}

	[Token(Token = "0x60004C9")]
	[Address(RVA = "0x1AB27C8", Offset = "0x1AAE7C8", Length = "0x800")]
	public void _0024VTiOnS(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x1AB39D8", Offset = "0x1AAF9D8", Length = "0x8B8")]
	public int _0024Xghety(byte[] _1)
	{
		return 0;
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x1AB4754", Offset = "0x1AB0754", Length = "0x1C8")]
	private static byte _0024SrBUzD(float _1, float _2)
	{
		return 0;
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x1AB06D0", Offset = "0x1AAC6D0", Length = "0x3A8")]
	private int _0024ubpXtf(byte[] _1)
	{
		return 0;
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x1AB4298", Offset = "0x1AB0298", Length = "0x360")]
	private void _0024pdNxAl(RemotePlayer _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x1AB4AC0", Offset = "0x1AB0AC0", Length = "0xA8")]
	private static void _0024OUpqwt(byte[] _1, ref int _2, float _3)
	{
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x1AB4B68", Offset = "0x1AB0B68", Length = "0x80")]
	private static float _0024OLtEzF(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x1AB45F8", Offset = "0x1AB05F8", Length = "0xA4")]
	private static void _0024ZFzrum(byte[] _1, ref int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x60004D1")]
	[Address(RVA = "0x1AB491C", Offset = "0x1AB091C", Length = "0x9C")]
	private static Vector3 _0024HVQfVv(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x1AB469C", Offset = "0x1AB069C", Length = "0xB8")]
	private static void _0024OXjgpt(byte[] _1, ref int _2, Quaternion _3)
	{
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x1AB49B8", Offset = "0x1AB09B8", Length = "0x108")]
	private static Quaternion _0024jursOQ(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x60004D4")]
	[Address(RVA = "0x1AB4BE8", Offset = "0x1AB0BE8", Length = "0x11C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x1AB4D04", Offset = "0x1AB0D04", Length = "0x574")]
	public PlayerNetwork()
	{
	}
}
