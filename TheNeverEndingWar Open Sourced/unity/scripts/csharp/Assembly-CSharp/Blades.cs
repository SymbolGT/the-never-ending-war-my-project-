using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(650)]
[Token(Token = "0x200015F")]
public class Blades : MonoBehaviour
{
	[Token(Token = "0x2000160")]
	private enum Mode
	{
		[Token(Token = "0x4000D7D")]
		None,
		[Token(Token = "0x4000D7E")]
		Hip,
		[Token(Token = "0x4000D7F")]
		Held,
		[Token(Token = "0x4000D80")]
		Stuck,
		[Token(Token = "0x4000D81")]
		Loose
	}

	[Token(Token = "0x2000161")]
	private enum Say
	{
		[Token(Token = "0x4000D83")]
		Slash,
		[Token(Token = "0x4000D84")]
		Stab,
		[Token(Token = "0x4000D85")]
		Body,
		[Token(Token = "0x4000D86")]
		Status,
		[Token(Token = "0x4000D87")]
		Take,
		[Token(Token = "0x4000D88")]
		Rip,
		[Token(Token = "0x4000D89")]
		Back,
		[Token(Token = "0x4000D8A")]
		Drop
	}

	[Token(Token = "0x2000162")]
	private class _0024NUARFb
	{
		[Token(Token = "0x4000D8B")]
		[FieldOffset(Offset = "0x10")]
		public string _0024FhUNUQ;

		[Token(Token = "0x4000D8C")]
		[FieldOffset(Offset = "0x18")]
		public Mode _0024RgafhA;

		[Token(Token = "0x4000D8D")]
		[FieldOffset(Offset = "0x20")]
		public string _0024XKlEqu;

		[Token(Token = "0x4000D8E")]
		[FieldOffset(Offset = "0x28")]
		public int _0024bqKxRD;

		[Token(Token = "0x4000D8F")]
		[FieldOffset(Offset = "0x30")]
		public GorillaBodyRig _0024GjEKxJ;

		[Token(Token = "0x4000D90")]
		[FieldOffset(Offset = "0x38")]
		public string _0024KwZDrl;

		[Token(Token = "0x4000D91")]
		[FieldOffset(Offset = "0x40")]
		public int _0024YYSJTw;

		[Token(Token = "0x4000D92")]
		[FieldOffset(Offset = "0x48")]
		public Transform _0024lQxBLT;

		[Token(Token = "0x4000D93")]
		[FieldOffset(Offset = "0x50")]
		public Vector3 _0024OOKYvw;

		[Token(Token = "0x4000D94")]
		[FieldOffset(Offset = "0x5C")]
		public Quaternion _0024pmVsbq;

		[Token(Token = "0x4000D95")]
		[FieldOffset(Offset = "0x70")]
		public GameObject _0024CnccRu;

		[Token(Token = "0x4000D96")]
		[FieldOffset(Offset = "0x78")]
		public Renderer _0024cVJMhK;

		[Token(Token = "0x4000D97")]
		[FieldOffset(Offset = "0x80")]
		public float _0024lnwWgp;

		[Token(Token = "0x4000D98")]
		[FieldOffset(Offset = "0x84")]
		public float _0024pOzHNt;

		[Token(Token = "0x4000D99")]
		[FieldOffset(Offset = "0x88")]
		public Vector3 _0024VKxBZd;

		[Token(Token = "0x4000D9A")]
		[FieldOffset(Offset = "0x94")]
		public Vector3 _0024WXMFSz;

		[Token(Token = "0x4000D9B")]
		[FieldOffset(Offset = "0xA0")]
		public bool _0024AkayYn;

		[Token(Token = "0x4000D9C")]
		[FieldOffset(Offset = "0xA4")]
		public float _0024lZzdRm;

		[Token(Token = "0x4000D9D")]
		[FieldOffset(Offset = "0xA8")]
		public float _0024XZEard;

		[Token(Token = "0x4000D9E")]
		[FieldOffset(Offset = "0xAC")]
		public float _0024wQudbj;

		[Token(Token = "0x4000D9F")]
		[FieldOffset(Offset = "0xB0")]
		public float _0024zcJxEh;

		[Token(Token = "0x4000DA0")]
		[FieldOffset(Offset = "0xB8")]
		public string _0024JupPAd;

		[Token(Token = "0x4000DA1")]
		[FieldOffset(Offset = "0xC0")]
		public bool _0024dxNxKD;

		[Token(Token = "0x4000DA2")]
		[FieldOffset(Offset = "0xC8")]
		public Rigidbody _0024YipiAY;

		[Token(Token = "0x4000DA3")]
		[FieldOffset(Offset = "0xD0")]
		public BoxCollider _0024IjONfG;

		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x198CB50", Offset = "0x1988B50", Length = "0x8")]
		public _0024NUARFb()
		{
		}
	}

	[Token(Token = "0x2000163")]
	private class _0024brVulo
	{
		[Token(Token = "0x4000DA4")]
		[FieldOffset(Offset = "0x10")]
		public GorillaBodyRig _0024lvJxQF;

		[Token(Token = "0x4000DA5")]
		[FieldOffset(Offset = "0x18")]
		public int _0024ImAkVG;

		[Token(Token = "0x4000DA6")]
		[FieldOffset(Offset = "0x1C")]
		public Vector3 _0024nHOhZE;

		[Token(Token = "0x4000DA7")]
		[FieldOffset(Offset = "0x28")]
		public Vector3 _0024sRzGFs;

		[Token(Token = "0x4000DA8")]
		[FieldOffset(Offset = "0x34")]
		public Vector3 _0024rgbDsG;

		[Token(Token = "0x4000DA9")]
		[FieldOffset(Offset = "0x40")]
		public float _0024SsrgZs;

		[Token(Token = "0x4000DAA")]
		[FieldOffset(Offset = "0x48")]
		public WarCorpse _0024gENWee;

		[Token(Token = "0x6000AF7")]
		[Address(RVA = "0x198CB58", Offset = "0x1988B58", Length = "0x8")]
		public _0024brVulo()
		{
		}
	}

	[Token(Token = "0x2000164")]
	private class _0024GLSEum
	{
		[Token(Token = "0x4000DAB")]
		[FieldOffset(Offset = "0x10")]
		public readonly int[] _0024YwbQAO;

		[Token(Token = "0x4000DAC")]
		[FieldOffset(Offset = "0x18")]
		public readonly Vector3[] _0024MQXyVF;

		[Token(Token = "0x4000DAD")]
		[FieldOffset(Offset = "0x20")]
		public readonly Vector3[] _0024eukTki;

		[Token(Token = "0x4000DAE")]
		[FieldOffset(Offset = "0x28")]
		public float _0024eaBKOx;

		[Token(Token = "0x4000DAF")]
		[FieldOffset(Offset = "0x30")]
		public string _0024FvuQGC;

		[Token(Token = "0x4000DB0")]
		[FieldOffset(Offset = "0x38")]
		public bool _0024VnEnFb;

		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x198CB60", Offset = "0x1988B60", Length = "0xB8")]
		public _0024GLSEum()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000D42")]
	private static Blades _0024rLRQRV;

	[Token(Token = "0x4000D43")]
	public const byte _0024HUJJix = 47;

	[Token(Token = "0x4000D44")]
	public const int _0024QEnoBN = 250;

	[Token(Token = "0x4000D45")]
	[FieldOffset(Offset = "0x20")]
	public GameObject model;

	[Token(Token = "0x4000D46")]
	[FieldOffset(Offset = "0x28")]
	public GunShape shape;

	[Token(Token = "0x4000D47")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip[] swingSounds;

	[Token(Token = "0x4000D48")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip[] hitSounds;

	[Token(Token = "0x4000D49")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip[] sliceSounds;

	[Token(Token = "0x4000D4A")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip[] stabSounds;

	[Token(Token = "0x4000D4B")]
	[FieldOffset(Offset = "0x50")]
	public AudioClip[] ripSounds;

	[Token(Token = "0x4000D4C")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 hip;

	[Token(Token = "0x4000D4D")]
	[FieldOffset(Offset = "0x64")]
	public Vector3 hipTurn;

	[Token(Token = "0x4000D4E")]
	[FieldOffset(Offset = "0x70")]
	public Vector3 holdTurn;

	[Token(Token = "0x4000D4F")]
	[FieldOffset(Offset = "0x7C")]
	public float hipReach;

	[Token(Token = "0x4000D50")]
	[FieldOffset(Offset = "0x80")]
	public float gripReach;

	[Token(Token = "0x4000D51")]
	[FieldOffset(Offset = "0x84")]
	public float bladeStart;

	[Token(Token = "0x4000D52")]
	[FieldOffset(Offset = "0x88")]
	public float bladeEnd;

	[Token(Token = "0x4000D53")]
	[FieldOffset(Offset = "0x8C")]
	public float slashSpeed;

	[Token(Token = "0x4000D54")]
	[FieldOffset(Offset = "0x90")]
	public float cutSpeed;

	[Token(Token = "0x4000D55")]
	[FieldOffset(Offset = "0x94")]
	public float fullSpeed;

	[Token(Token = "0x4000D56")]
	[FieldOffset(Offset = "0x98")]
	public float stabSpeed;

	[Token(Token = "0x4000D57")]
	[FieldOffset(Offset = "0x9C")]
	public float slashLow;

	[Token(Token = "0x4000D58")]
	[FieldOffset(Offset = "0xA0")]
	public float slashHigh;

	[Token(Token = "0x4000D59")]
	[FieldOffset(Offset = "0xA4")]
	public float stabDamage;

	[Token(Token = "0x4000D5A")]
	[FieldOffset(Offset = "0xA8")]
	public float ripDamage;

	[Token(Token = "0x4000D5B")]
	[FieldOffset(Offset = "0xAC")]
	public float selfRipDamage;

	[Token(Token = "0x4000D5C")]
	[FieldOffset(Offset = "0xB0")]
	public float stuckBleed;

	[Token(Token = "0x4000D5D")]
	[FieldOffset(Offset = "0xB4")]
	public float armBleed;

	[Token(Token = "0x4000D5E")]
	[FieldOffset(Offset = "0xB8")]
	public float armBleedTime;

	[Token(Token = "0x4000D5F")]
	[FieldOffset(Offset = "0xBC")]
	public float bothArmsBleed;

	[Token(Token = "0x4000D60")]
	[FieldOffset(Offset = "0xC0")]
	public float swingSpeed;

	[Token(Token = "0x4000D61")]
	[FieldOffset(Offset = "0xC4")]
	public float severDamage;

	[Token(Token = "0x4000D62")]
	[FieldOffset(Offset = "0xC8")]
	public float stabDepth;

	[Token(Token = "0x4000D63")]
	[FieldOffset(Offset = "0xCC")]
	public float reach;

	[Token(Token = "0x4000D64")]
	[FieldOffset(Offset = "0xD0")]
	public float floorReach;

	[Token(Token = "0x4000D65")]
	[FieldOffset(Offset = "0xD4")]
	public float pullReach;

	[Token(Token = "0x4000D66")]
	[FieldOffset(Offset = "0xD8")]
	public float comeBack;

	[Token(Token = "0x4000D67")]
	[FieldOffset(Offset = "0xE0")]
	private readonly Dictionary<string, _0024NUARFb> _0024LzQUwC;

	[Token(Token = "0x4000D68")]
	[FieldOffset(Offset = "0xE8")]
	private readonly Dictionary<string, _0024GLSEum> _0024LYkqkj;

	[Token(Token = "0x4000D69")]
	[FieldOffset(Offset = "0xF0")]
	private readonly List<_0024brVulo> _0024WJOzDE;

	[Token(Token = "0x4000D6A")]
	[FieldOffset(Offset = "0xF8")]
	private readonly List<_0024brVulo> _0024tBdmgA;

	[Token(Token = "0x4000D6B")]
	[FieldOffset(Offset = "0x100")]
	private readonly Dictionary<Object, float> _0024TyWGSE;

	[Token(Token = "0x4000D6C")]
	[FieldOffset(Offset = "0x108")]
	private readonly List<string> _0024bIcsRO;

	[Token(Token = "0x4000D6D")]
	[FieldOffset(Offset = "0x110")]
	private readonly byte[] _0024rmuYvm;

	[Token(Token = "0x4000D6E")]
	private static readonly RaycastHit[] _0024hPjZeE;

	[Token(Token = "0x4000D6F")]
	[FieldOffset(Offset = "0x118")]
	private MaterialPropertyBlock _0024YeKBhk;

	[Token(Token = "0x4000D70")]
	[FieldOffset(Offset = "0x120")]
	private float _0024ByBBgR;

	[Token(Token = "0x4000D71")]
	[FieldOffset(Offset = "0x124")]
	private float _0024fVCjSD;

	[Token(Token = "0x4000D72")]
	[FieldOffset(Offset = "0x128")]
	private float _0024iesTdb;

	[Token(Token = "0x4000D73")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024zRzbjN;

	[Token(Token = "0x4000D74")]
	[FieldOffset(Offset = "0x130")]
	private int _0024ybevpS;

	[Token(Token = "0x4000D75")]
	[FieldOffset(Offset = "0x134")]
	private bool _0024hxiOuc;

	[Token(Token = "0x4000D76")]
	[FieldOffset(Offset = "0x135")]
	private bool _0024ihPMkp;

	[Token(Token = "0x4000D77")]
	[FieldOffset(Offset = "0x138")]
	private GorillaBodyRig _0024TdJmZy;

	[CompilerGenerated]
	[Token(Token = "0x4000D78")]
	private static bool _0024AhDRrh;

	[Token(Token = "0x4000D79")]
	private static int _0024lnRWvQ;

	[Token(Token = "0x4000D7A")]
	[FieldOffset(Offset = "0x140")]
	private bool _0024VeyRBt;

	[Token(Token = "0x4000D7B")]
	[FieldOffset(Offset = "0x144")]
	private int _0024jSfytL;

	[Token(Token = "0x1700015C")]
	public static Blades _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A9B")]
		[Address(RVA = "0x1953B84", Offset = "0x194FB84", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x1953BDC", Offset = "0x194FBDC", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x1700015D")]
	private static string _0024TuhcKq
	{
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x1953C44", Offset = "0x194FC44", Length = "0xFC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700015E")]
	private static GorillaBodyRig _0024RNniif
	{
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x1953D40", Offset = "0x194FD40", Length = "0x10C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700015F")]
	public static bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x1954680", Offset = "0x1950680", Length = "0x58")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x19546D8", Offset = "0x19506D8", Length = "0x60")]
		set
		{
		}
	}

	[Token(Token = "0x17000160")]
	private static bool _0024RDPaOs
	{
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x1954738", Offset = "0x1950738", Length = "0x1D8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000161")]
	private bool _0024yOjqiO
	{
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x1954910", Offset = "0x1950910", Length = "0xB8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000162")]
	private static bool _0024WGppCI
	{
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x19563F0", Offset = "0x19523F0", Length = "0x9C")]
		get
		{
			return false;
		}
		[Token(Token = "0x6000AB0")]
		[Address(RVA = "0x19560C4", Offset = "0x19520C4", Length = "0xCC")]
		set
		{
		}
	}

	[Token(Token = "0x6000A9F")]
	[Address(RVA = "0x1953E4C", Offset = "0x194FE4C", Length = "0xD0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000AA0")]
	[Address(RVA = "0x1953F1C", Offset = "0x194FF1C", Length = "0xA0")]
	private static GorillaBodyRig _0024BdHIiW(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000AA1")]
	[Address(RVA = "0x1953FBC", Offset = "0x194FFBC", Length = "0x3F0")]
	private static string _0024YlChJQ(uint _1)
	{
		return null;
	}

	[Token(Token = "0x6000AA2")]
	[Address(RVA = "0x19543AC", Offset = "0x19503AC", Length = "0xE0")]
	private _0024NUARFb _0024MUlESL(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000AA3")]
	[Address(RVA = "0x195448C", Offset = "0x195048C", Length = "0xCC")]
	private _0024GLSEum _0024trfycI(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000AA4")]
	[Address(RVA = "0x1954558", Offset = "0x1950558", Length = "0x128")]
	public GameObject _0024gBGSlK()
	{
		return null;
	}

	[Token(Token = "0x6000AA9")]
	[Address(RVA = "0x19549C8", Offset = "0x19509C8", Length = "0x14C")]
	public static void _0024eRvvQr(int _1)
	{
	}

	[Token(Token = "0x6000AAA")]
	[Address(RVA = "0x1954B14", Offset = "0x1950B14", Length = "0x64")]
	private void _0024iNCiJz(_0024NUARFb _1)
	{
	}

	[Token(Token = "0x6000AAB")]
	[Address(RVA = "0x1954FC0", Offset = "0x1950FC0", Length = "0x150")]
	public static bool _0024kZiQZQ(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000AAC")]
	[Address(RVA = "0x1955110", Offset = "0x1951110", Length = "0xE4")]
	private static Vector3 _0024wygwer(Transform _1, float _2, Vector3 _3)
	{
		return default;
	}

	[Token(Token = "0x6000AAD")]
	[Address(RVA = "0x19551F4", Offset = "0x19511F4", Length = "0x750")]
	public static bool _0024yqzeca(GunHands._0024ZSYPRu _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x6000AAE")]
	[Address(RVA = "0x1955944", Offset = "0x1951944", Length = "0x160")]
	private static float _0024kMJhRQ(_0024NUARFb _1, Vector3 _2, float _3, float _4)
	{
		return 0f;
	}

	[Token(Token = "0x6000AB1")]
	[Address(RVA = "0x195648C", Offset = "0x195248C", Length = "0x2F8")]
	public static bool _0024TJWXmT(out Vector3 _1)
	{
		_1 = default;
		return false;
	}

	[Token(Token = "0x6000AB2")]
	[Address(RVA = "0x1955AA4", Offset = "0x1951AA4", Length = "0x158")]
	private void _0024zHJyyW(_0024NUARFb _1, GunHands._0024ZSYPRu _2)
	{
	}

	[Token(Token = "0x6000AB3")]
	[Address(RVA = "0x1956784", Offset = "0x1952784", Length = "0x638")]
	public static void _0024Zbilyy(GunHands._0024ZSYPRu _1)
	{
	}

	[Token(Token = "0x6000AB4")]
	[Address(RVA = "0x1956DBC", Offset = "0x1952DBC", Length = "0x400")]
	private void _0024UtvyeN(_0024NUARFb _1, Vector3 _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000AB5")]
	[Address(RVA = "0x19571BC", Offset = "0x19531BC", Length = "0x178")]
	private void _0024thYexg(_0024NUARFb _1, Vector3 _2, Quaternion _3, Vector3 _4, Vector3 _5)
	{
	}

	[Token(Token = "0x6000AB6")]
	[Address(RVA = "0x19577B4", Offset = "0x19537B4", Length = "0x2C8")]
	private void _0024PklyRD(_0024NUARFb _1, bool _2)
	{
	}

	[Token(Token = "0x6000AB7")]
	[Address(RVA = "0x1957A7C", Offset = "0x1953A7C", Length = "0x2A4")]
	private void _0024OANsOn(_0024NUARFb _1, float _2)
	{
	}

	[Token(Token = "0x6000AB8")]
	[Address(RVA = "0x1957D20", Offset = "0x1953D20", Length = "0x1E0")]
	private void _0024qeCgDI(_0024NUARFb _1)
	{
	}

	[Token(Token = "0x6000AB9")]
	[Address(RVA = "0x1956190", Offset = "0x1952190", Length = "0x260")]
	private void _0024blHoAi(_0024NUARFb _1)
	{
	}

	[Token(Token = "0x6000ABA")]
	[Address(RVA = "0x1955E84", Offset = "0x1951E84", Length = "0x240")]
	private void _0024Zybrvz(_0024NUARFb _1, float _2)
	{
	}

	[Token(Token = "0x6000ABB")]
	[Address(RVA = "0x195810C", Offset = "0x195410C", Length = "0x46C")]
	public static float _0024UxWygq(GorillaBodyRig _1, float _2, float _3)
	{
		return 0f;
	}

	[Token(Token = "0x6000ABC")]
	[Address(RVA = "0x1957F00", Offset = "0x1953F00", Length = "0x1C4")]
	private static TestDummy _0024zbRmXe(GorillaBodyRig _1)
	{
		return null;
	}

	[Token(Token = "0x6000ABD")]
	[Address(RVA = "0x1958578", Offset = "0x1954578", Length = "0x84")]
	private AudioClip _0024RuBzdh()
	{
		return null;
	}

	[Token(Token = "0x6000ABE")]
	[Address(RVA = "0x19580C4", Offset = "0x19540C4", Length = "0x48")]
	private static AudioClip _0024dAPdDV(AudioClip[] _1)
	{
		return null;
	}

	[Token(Token = "0x6000ABF")]
	[Address(RVA = "0x1955BFC", Offset = "0x1951BFC", Length = "0x108")]
	private void _0024uAINSi(AudioClip _1, Vector3 _2, float _3)
	{
	}

	[Token(Token = "0x6000AC0")]
	[Address(RVA = "0x19585FC", Offset = "0x19545FC", Length = "0x2A4")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000AC1")]
	[Address(RVA = "0x19588A0", Offset = "0x19548A0", Length = "0x28C")]
	private void _0024fCOrDN()
	{
	}

	[Token(Token = "0x6000AC2")]
	[Address(RVA = "0x195AE6C", Offset = "0x1956E6C", Length = "0x110")]
	private void _0024PqXfBD()
	{
	}

	[Token(Token = "0x6000AC3")]
	[Address(RVA = "0x1958B2C", Offset = "0x1954B2C", Length = "0x858")]
	private void _0024wnHGgE(float _1)
	{
	}

	[Token(Token = "0x6000AC4")]
	[Address(RVA = "0x195AF7C", Offset = "0x1956F7C", Length = "0x8C")]
	private void _0024LVRkuk()
	{
	}

	[Token(Token = "0x6000AC5")]
	[Address(RVA = "0x195B21C", Offset = "0x195721C", Length = "0x2C")]
	private Transform _0024WWPMoD(GorillaBodyRig _1, int _2)
	{
		return null;
	}

	[Token(Token = "0x6000AC6")]
	[Address(RVA = "0x1957568", Offset = "0x1953568", Length = "0x24C")]
	private GameObject _0024bCgbwM(_0024NUARFb _1, bool _2)
	{
		return null;
	}

	[Token(Token = "0x6000AC7")]
	[Address(RVA = "0x195B248", Offset = "0x1957248", Length = "0x254")]
	private void _0024MQsgpe(_0024NUARFb _1, Transform _2, float _3, bool _4)
	{
	}

	[Token(Token = "0x6000AC8")]
	[Address(RVA = "0x195B49C", Offset = "0x195749C", Length = "0x1D0")]
	private bool _0024iXTgrA(_0024NUARFb _1)
	{
		return false;
	}

	[Token(Token = "0x6000AC9")]
	[Address(RVA = "0x195B66C", Offset = "0x195766C", Length = "0x4C0")]
	private void _0024AFHhvX(_0024NUARFb _1, GorillaBodyRig _2, Transform _3, int _4, bool _5)
	{
	}

	[Token(Token = "0x6000ACA")]
	[Address(RVA = "0x1959384", Offset = "0x1955384", Length = "0x5D4")]
	private void _0024YFuqXG(float _1, float _2)
	{
	}

	[Token(Token = "0x6000ACB")]
	[Address(RVA = "0x195C140", Offset = "0x1958140", Length = "0x3EC")]
	private void _0024RACJsp(_0024NUARFb _1, GunHands._0024ZSYPRu _2, GorillaBodyRig _3)
	{
	}

	[Token(Token = "0x6000ACC")]
	[Address(RVA = "0x1959958", Offset = "0x1955958", Length = "0xCA0")]
	private void _0024EhZFTf(float _1, float _2)
	{
	}

	[Token(Token = "0x6000ACD")]
	[Address(RVA = "0x195C52C", Offset = "0x195852C", Length = "0x1C8")]
	private void _0024vyBVrE(_0024NUARFb _1, float _2, float _3)
	{
	}

	[Token(Token = "0x6000ACE")]
	[Address(RVA = "0x195C6F4", Offset = "0x19586F4", Length = "0x27C")]
	private static float _0024PRQVSc(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, out float _5, out Vector3 _6)
	{
		_5 = default;
		_6 = default;
		return 0f;
	}

	[Token(Token = "0x6000ACF")]
	[Address(RVA = "0x195C970", Offset = "0x1958970", Length = "0x490")]
	private static bool _0024oSFSZA(GorillaBodyRig _1, Vector3 _2, Vector3 _3, out int _4, out Vector3 _5, out float _6, out Vector3 _7)
	{
		_4 = default;
		_5 = default;
		_6 = default;
		_7 = default;
		return false;
	}

	[Token(Token = "0x6000AD0")]
	[Address(RVA = "0x195CFE4", Offset = "0x1958FE4", Length = "0x2A4")]
	private static void _0024PPFnpZ(Vector3 _1, Vector3 _2, Transform _3, Transform _4, Transform _5, int _6, ref float _7, ref int _8, ref Vector3 _9, ref float _10, ref Vector3 _11)
	{
	}

	[Token(Token = "0x6000AD1")]
	[Address(RVA = "0x195CE00", Offset = "0x1958E00", Length = "0x1E4")]
	private static void _0024fddsvE(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, float _5, int _6, ref float _7, ref int _8, ref Vector3 _9, ref float _10, ref Vector3 _11)
	{
	}

	[Token(Token = "0x6000AD2")]
	[Address(RVA = "0x195BB2C", Offset = "0x1957B2C", Length = "0x614")]
	private void _0024MQvUQP(_0024NUARFb _1, GunHands._0024ZSYPRu _2, float _3, float _4)
	{
	}

	[Token(Token = "0x6000AD3")]
	[Address(RVA = "0x195E488", Offset = "0x195A488", Length = "0x1B4")]
	private static bool _0024LMBgMN(byte _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		return false;
	}

	[Token(Token = "0x6000AD4")]
	[Address(RVA = "0x195E63C", Offset = "0x195A63C", Length = "0x220")]
	private static bool _0024ntroUS(byte _1, Vector3 _2, Vector3 _3, float _4)
	{
		return false;
	}

	[Token(Token = "0x6000AD5")]
	[Address(RVA = "0x195D288", Offset = "0x1959288", Length = "0x1200")]
	private bool _0024UprrbH(_0024NUARFb _1, GunHands._0024ZSYPRu _2, Transform _3, Vector3 _4, Vector3 _5, Vector3 _6, Vector3 _7, float _8)
	{
		return false;
	}

	[Token(Token = "0x6000AD6")]
	[Address(RVA = "0x195E85C", Offset = "0x195A85C", Length = "0xC8")]
	private bool _0024BvXaNb(Object _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x6000AD7")]
	[Address(RVA = "0x195F434", Offset = "0x195B434", Length = "0x164")]
	private void _0024LlKCGB(_0024NUARFb _1, GunHands._0024ZSYPRu _2, Vector3 _3, Vector3 _4)
	{
	}

	[Token(Token = "0x6000AD8")]
	[Address(RVA = "0x195E924", Offset = "0x195A924", Length = "0xB10")]
	private bool _0024mYpkig(_0024NUARFb _1, GunHands._0024ZSYPRu _2, Transform _3, GorillaBodyRig _4, string _5, TestDummy _6, int _7, Vector3 _8, float _9, Vector3 _10, Vector3 _11)
	{
		return false;
	}

	[Token(Token = "0x6000AD9")]
	[Address(RVA = "0x195F7D8", Offset = "0x195B7D8", Length = "0x1B0")]
	private bool _0024jxXsCa(string _1, GorillaBodyRig _2)
	{
		return false;
	}

	[Token(Token = "0x6000ADA")]
	[Address(RVA = "0x195F988", Offset = "0x195B988", Length = "0x11C")]
	private void _0024DDRkMy(_0024NUARFb _1, GorillaBodyRig _2, string _3, int _4, Vector3 _5, Quaternion _6)
	{
	}

	[Token(Token = "0x6000ADB")]
	[Address(RVA = "0x195FAA4", Offset = "0x195BAA4", Length = "0x11C")]
	private void _0024UmnGns(GorillaBodyRig _1, Transform _2, Vector3 _3, Vector3 _4)
	{
	}

	[Token(Token = "0x6000ADC")]
	[Address(RVA = "0x195FFF4", Offset = "0x195BFF4", Length = "0xB00")]
	private void _0024oHddeu(GorillaBodyRig _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5, float _6, Vector3 _7)
	{
	}

	[Token(Token = "0x6000ADD")]
	[Address(RVA = "0x1960AF4", Offset = "0x195CAF4", Length = "0x4F8")]
	public static void _0024ZaTMzr(GorillaBodyRig _1, WarCorpse _2)
	{
	}

	[Token(Token = "0x6000ADE")]
	[Address(RVA = "0x195AB5C", Offset = "0x1956B5C", Length = "0x310")]
	private void _0024RDPpyf(float _1)
	{
	}

	[Token(Token = "0x6000ADF")]
	[Address(RVA = "0x195A5F8", Offset = "0x19565F8", Length = "0x564")]
	private void _0024YMOqgv(float _1)
	{
	}

	[Token(Token = "0x6000AE0")]
	[Address(RVA = "0x195B008", Offset = "0x1957008", Length = "0x214")]
	private static void _0024bUHiBi(GorillaBodyRig _1, _0024GLSEum _2, int _3, Vector3 _4, bool _5)
	{
	}

	[Token(Token = "0x6000AE1")]
	[Address(RVA = "0x1960FEC", Offset = "0x195CFEC", Length = "0x2C0")]
	private void _0024JdBILv(string _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
	}

	[Token(Token = "0x6000AE2")]
	[Address(RVA = "0x19612AC", Offset = "0x195D2AC", Length = "0x100")]
	private void _0024ZBndzp(Say _1, string _2, ref int _3)
	{
	}

	[Token(Token = "0x6000AE3")]
	[Address(RVA = "0x1955D04", Offset = "0x1951D04", Length = "0x180")]
	private void _0024iyqmxv(Say _1, string _2, byte _3)
	{
	}

	[Token(Token = "0x6000AE4")]
	[Address(RVA = "0x1957334", Offset = "0x1953334", Length = "0x234")]
	private void _0024FdBiBh(_0024NUARFb _1, bool _2)
	{
	}

	[Token(Token = "0x6000AE5")]
	[Address(RVA = "0x19613AC", Offset = "0x195D3AC", Length = "0xCC")]
	private void _0024JWTwIA(ref int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000AE6")]
	[Address(RVA = "0x196185C", Offset = "0x195D85C", Length = "0x1A4")]
	private static Vector3 _0024HDbIhl(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000AE7")]
	[Address(RVA = "0x195FBC0", Offset = "0x195BBC0", Length = "0x434")]
	private void _0024MftCyl(Say _1, string _2, string _3, int _4, float _5, Vector3 _6, Vector3 _7, Vector3 _8, float _9)
	{
	}

	[Token(Token = "0x6000AE8")]
	[Address(RVA = "0x1961A00", Offset = "0x195DA00", Length = "0x2DC")]
	public static bool _0024lBYxAw(WarCorpse _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
		return false;
	}

	[Token(Token = "0x6000AE9")]
	[Address(RVA = "0x195F598", Offset = "0x195B598", Length = "0x240")]
	private void _0024DUGIEp(WarCorpse _1, int _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
	}

	[Token(Token = "0x6000AEA")]
	[Address(RVA = "0x1954B78", Offset = "0x1950B78", Length = "0x448")]
	private void _0024psTQqb(bool _1, int _2 = 0)
	{
	}

	[Token(Token = "0x6000AEB")]
	[Address(RVA = "0x1961660", Offset = "0x195D660", Length = "0x1FC")]
	private void _0024HIkhOs(ref int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0x1961478", Offset = "0x195D478", Length = "0x1E8")]
	private void _0024rIASwa(ref int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000AED")]
	[Address(RVA = "0x1961CDC", Offset = "0x195DCDC", Length = "0x10C")]
	private static Vector3 _0024Qtxvzo(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000AEE")]
	[Address(RVA = "0x1961DE8", Offset = "0x195DDE8", Length = "0xF4")]
	private static Vector3 _0024ihvvkz(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000AEF")]
	[Address(RVA = "0x1961EDC", Offset = "0x195DEDC", Length = "0x74")]
	private static Quaternion _0024vvcmcT(Vector3 _1, Vector3 _2)
	{
		return default;
	}

	[Token(Token = "0x6000AF0")]
	[Address(RVA = "0x1961F50", Offset = "0x195DF50", Length = "0x174")]
	private static bool _0024vmZfIK(string _1, Vector3 _2, float _3)
	{
		return false;
	}

	[Token(Token = "0x6000AF1")]
	[Address(RVA = "0x19620C4", Offset = "0x195E0C4", Length = "0xB10")]
	public void _0024PjPqfv(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000AF2")]
	[Address(RVA = "0x1962BD4", Offset = "0x195EBD4", Length = "0x700")]
	private void _0024KBkuDd(string _1, string _2, bool _3, byte[] _4, int _5)
	{
	}

	[Token(Token = "0x6000AF3")]
	[Address(RVA = "0x19632D4", Offset = "0x195F2D4", Length = "0x750")]
	private void _0024DauPIA(string _1, string _2, byte[] _3, int _4, int _5)
	{
	}

	[Token(Token = "0x6000AF4")]
	[Address(RVA = "0x1963A24", Offset = "0x195FA24", Length = "0x2A0")]
	public Blades()
	{
	}
}
