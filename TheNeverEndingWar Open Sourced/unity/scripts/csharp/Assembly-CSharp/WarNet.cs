using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GorillaLocomotion;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(600)]
[Token(Token = "0x2000216")]
public class WarNet : MonoBehaviour
{
	[Token(Token = "0x2000217")]
	public struct _0024MNrMsc
	{
		[Token(Token = "0x4001683")]
		[FieldOffset(Offset = "0x0")]
		public Vector3 _0024qKSOgT;

		[Token(Token = "0x4001684")]
		[FieldOffset(Offset = "0xC")]
		public Vector3 _0024NlrmtE;

		[Token(Token = "0x4001685")]
		[FieldOffset(Offset = "0x18")]
		public float _0024KhKDDc;

		[Token(Token = "0x4001686")]
		[FieldOffset(Offset = "0x20")]
		public Collider _0024XflZMH;

		[Token(Token = "0x4001687")]
		[FieldOffset(Offset = "0x28")]
		public string _0024FFngvm;

		[Token(Token = "0x4001688")]
		[FieldOffset(Offset = "0x30")]
		public bool _0024vSfRji;

		[Token(Token = "0x4001689")]
		[FieldOffset(Offset = "0x31")]
		public bool _0024bNwRhc;

		[Token(Token = "0x400168A")]
		[FieldOffset(Offset = "0x38")]
		public TestDummy _0024lmLocV;
	}

	[Token(Token = "0x2000218")]
	private class _0024VHFNzj
	{
		[Token(Token = "0x400168B")]
		[FieldOffset(Offset = "0x10")]
		public RemotePlayer _0024lOwLGO;

		[Token(Token = "0x400168C")]
		[FieldOffset(Offset = "0x18")]
		public readonly int[] _0024JYprTs;

		[Token(Token = "0x400168D")]
		[FieldOffset(Offset = "0x20")]
		public readonly Vector3[] _0024YwWuQZ;

		[Token(Token = "0x400168E")]
		[FieldOffset(Offset = "0x28")]
		public readonly Quaternion[] _0024nUejkg;

		[Token(Token = "0x400168F")]
		[FieldOffset(Offset = "0x30")]
		public readonly Vector3[] _0024hvSVIR;

		[Token(Token = "0x4001690")]
		[FieldOffset(Offset = "0x38")]
		public readonly Quaternion[] _0024MbtWQh;

		[Token(Token = "0x4001691")]
		[FieldOffset(Offset = "0x40")]
		public readonly Vector3[] _0024HsyfQr;

		[Token(Token = "0x4001692")]
		[FieldOffset(Offset = "0x48")]
		public readonly float[] _0024faTWOc;

		[Token(Token = "0x4001693")]
		[FieldOffset(Offset = "0x50")]
		public readonly float[] _0024IxlCfN;

		[Token(Token = "0x4001694")]
		[FieldOffset(Offset = "0x58")]
		public readonly float[] _0024lPYSGQ;

		[Token(Token = "0x4001695")]
		[FieldOffset(Offset = "0x60")]
		public readonly int[] _0024BQyNnk;

		[Token(Token = "0x4001696")]
		[FieldOffset(Offset = "0x68")]
		public readonly bool[] _0024yQOvLi;

		[Token(Token = "0x4001697")]
		[FieldOffset(Offset = "0x70")]
		public int _0024oBTMrg;

		[Token(Token = "0x4001698")]
		[FieldOffset(Offset = "0x74")]
		public bool _0024TbdjzT;

		[Token(Token = "0x4001699")]
		[FieldOffset(Offset = "0x78")]
		public int _0024dJskIH;

		[Token(Token = "0x400169A")]
		[FieldOffset(Offset = "0x7C")]
		public float _0024RwdoeJ;

		[Token(Token = "0x400169B")]
		[FieldOffset(Offset = "0x80")]
		public byte _0024SIuFVw;

		[Token(Token = "0x400169C")]
		[FieldOffset(Offset = "0x88")]
		public Transform _0024aDmoSp;

		[Token(Token = "0x400169D")]
		[FieldOffset(Offset = "0x90")]
		public bool _0024OFaUdM;

		[Token(Token = "0x400169E")]
		[FieldOffset(Offset = "0x98")]
		public TextMeshPro _0024qfmDQa;

		[Token(Token = "0x400169F")]
		[FieldOffset(Offset = "0xA0")]
		public bool _0024VfAjcl;

		[Token(Token = "0x40016A0")]
		[FieldOffset(Offset = "0xA4")]
		public int _0024wJvCii;

		[Token(Token = "0x40016A1")]
		[FieldOffset(Offset = "0xA8")]
		public Transform _0024KazAbq;

		[Token(Token = "0x40016A2")]
		[FieldOffset(Offset = "0xB0")]
		public float _0024BpEtlC;

		[Token(Token = "0x40016A3")]
		[FieldOffset(Offset = "0xB4")]
		public bool _0024lpNhNL;

		[Token(Token = "0x40016A4")]
		[FieldOffset(Offset = "0xB8")]
		public int _0024VUKUxk;

		[Token(Token = "0x40016A5")]
		[FieldOffset(Offset = "0xC0")]
		public readonly AudioSource[] _0024fjkdlK;

		[Token(Token = "0x40016A6")]
		[FieldOffset(Offset = "0xC8")]
		public int _0024TEpmFe;

		[Token(Token = "0x40016A7")]
		[FieldOffset(Offset = "0xD0")]
		public readonly _0024zZFFGA[] _0024qRAlAd;

		[Token(Token = "0x40016A8")]
		[FieldOffset(Offset = "0xD8")]
		public float _0024WoTBTp;

		[Token(Token = "0x40016A9")]
		[FieldOffset(Offset = "0xE0")]
		public Renderer[] _0024mobQHt;

		[Token(Token = "0x40016AA")]
		[FieldOffset(Offset = "0xE8")]
		public readonly int[] _0024HgnpmJ;

		[Token(Token = "0x40016AB")]
		[FieldOffset(Offset = "0xF0")]
		public bool _0024WIktdh;

		[Token(Token = "0x40016AC")]
		[FieldOffset(Offset = "0xF4")]
		public float _0024vzDnvD;

		[Token(Token = "0x40016AD")]
		[FieldOffset(Offset = "0xF8")]
		public bool _0024NgWvPu;

		[Token(Token = "0x40016AE")]
		[FieldOffset(Offset = "0x100")]
		public GorillaBodyRig _0024IByJIv;

		[Token(Token = "0x40016AF")]
		[FieldOffset(Offset = "0x108")]
		public Vector3 _0024QLTWBL;

		[Token(Token = "0x40016B0")]
		[FieldOffset(Offset = "0x114")]
		public Vector3 _0024SwGvJN;

		[Token(Token = "0x6001229")]
		[Address(RVA = "0x1A5829C", Offset = "0x1A5429C", Length = "0x3D0")]
		public _0024VHFNzj()
		{
		}
	}

	[Token(Token = "0x2000219")]
	private class _0024jxlqBk
	{
		[Token(Token = "0x40016B1")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024TplrpQ;

		[Token(Token = "0x40016B2")]
		[FieldOffset(Offset = "0x1C")]
		public Quaternion _0024JKUYrM;

		[Token(Token = "0x40016B3")]
		[FieldOffset(Offset = "0x2C")]
		public float _0024VxivHZ;

		[Token(Token = "0x40016B4")]
		[FieldOffset(Offset = "0x30")]
		public bool _0024ObCnjD;

		[Token(Token = "0x40016B5")]
		[FieldOffset(Offset = "0x34")]
		public float _0024nEkcwE;

		[Token(Token = "0x600122A")]
		[Address(RVA = "0x1A5866C", Offset = "0x1A5466C", Length = "0x8")]
		public _0024jxlqBk()
		{
		}
	}

	[Token(Token = "0x200021A")]
	private class _0024grjrgW
	{
		[Token(Token = "0x40016B6")]
		[FieldOffset(Offset = "0x10")]
		public Gun _0024DYFEvE;

		[Token(Token = "0x40016B7")]
		[FieldOffset(Offset = "0x18")]
		public string _0024ypZWZr;

		[Token(Token = "0x40016B8")]
		[FieldOffset(Offset = "0x20")]
		public float _0024WgDkcN;

		[Token(Token = "0x40016B9")]
		[FieldOffset(Offset = "0x24")]
		public bool _0024bbdjnF;

		[Token(Token = "0x600122B")]
		[Address(RVA = "0x1A58674", Offset = "0x1A54674", Length = "0x8")]
		public _0024grjrgW()
		{
		}
	}

	[Token(Token = "0x200021E")]
	public class _0024OC
	{
	}

	[Token(Token = "0x200021F")]
	public class _0024oC
	{
	}

	[CompilerGenerated]
	[Token(Token = "0x4001633")]
	private static WarNet _0024qIMvOJ;

	[Token(Token = "0x4001634")]
	[FieldOffset(Offset = "0x20")]
	public Transform spawnPoint;

	[Token(Token = "0x4001635")]
	[FieldOffset(Offset = "0x28")]
	public float spawnSpread;

	[Token(Token = "0x4001636")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x4001637")]
	[FieldOffset(Offset = "0x38")]
	public float maxHealth;

	[Token(Token = "0x4001638")]
	[FieldOffset(Offset = "0x3C")]
	public float regenDelay;

	[Token(Token = "0x4001639")]
	[FieldOffset(Offset = "0x40")]
	public float regenRate;

	[Token(Token = "0x400163A")]
	[FieldOffset(Offset = "0x44")]
	public float equipInterval;

	[Token(Token = "0x400163B")]
	[FieldOffset(Offset = "0x48")]
	public float headshotDamage;

	[Token(Token = "0x400163C")]
	[FieldOffset(Offset = "0x4C")]
	public float deathDarken;

	[Token(Token = "0x400163D")]
	[FieldOffset(Offset = "0x50")]
	public float deathHold;

	[Token(Token = "0x400163E")]
	public const byte _0024HPnaXZ = 8;

	[Token(Token = "0x400163F")]
	public const byte _0024YUotos = 9;

	[Token(Token = "0x4001640")]
	public const byte _0024liMhKv = 10;

	[Token(Token = "0x4001641")]
	public const byte _0024riWYrp = 11;

	[Token(Token = "0x4001642")]
	public const byte _0024FWiTTN = 12;

	[Token(Token = "0x4001643")]
	public const byte _0024rdyxxQ = 13;

	[Token(Token = "0x4001644")]
	public const byte _0024pHlXRq = 14;

	[Token(Token = "0x4001645")]
	public const byte _0024qYKORg = 15;

	[Token(Token = "0x4001646")]
	public const byte _0024LMHmzM = 16;

	[Token(Token = "0x4001647")]
	public const byte _0024LmBXmL = 24;

	[Token(Token = "0x4001648")]
	public const byte _0024TtMeAZ = 25;

	[Token(Token = "0x4001649")]
	public const byte _0024qZovtE = 30;

	[Token(Token = "0x400164A")]
	public const byte _0024wrRFUn = 31;

	[Token(Token = "0x400164B")]
	public const byte _0024QPBWSF = 32;

	[Token(Token = "0x400164C")]
	private const byte _0024kbeSUd = 71;

	[Token(Token = "0x400164D")]
	private const byte _0024dzVegD = 72;

	[CompilerGenerated]
	[Token(Token = "0x400164E")]
	private static Action<int, int> _0024sameKB;

	[Token(Token = "0x400164F")]
	public const string _0024YfxEid = "war_deathfx";

	[Token(Token = "0x4001650")]
	[FieldOffset(Offset = "0x58")]
	private readonly Dictionary<Gun, _0024jxlqBk> _0024zIalfZ;

	[Token(Token = "0x4001651")]
	[FieldOffset(Offset = "0x60")]
	private readonly Dictionary<Gun, _0024jxlqBk> _0024QSBBUj;

	[Token(Token = "0x4001652")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<_0024grjrgW> _0024rRqqcO;

	[Token(Token = "0x4001653")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<Gun> _0024HthLYR;

	[Token(Token = "0x4001654")]
	[FieldOffset(Offset = "0x78")]
	private float _0024ukkElC;

	[Token(Token = "0x4001655")]
	private static readonly int _0024IXAvPf;

	[Token(Token = "0x4001656")]
	[FieldOffset(Offset = "0x80")]
	private readonly Dictionary<string, _0024VHFNzj> _0024npslQN;

	[Token(Token = "0x4001657")]
	[FieldOffset(Offset = "0x88")]
	private readonly List<string> _0024aZTgri;

	[Token(Token = "0x4001658")]
	[FieldOffset(Offset = "0x90")]
	private readonly byte[] _0024rGxcKj;

	[Token(Token = "0x4001659")]
	[FieldOffset(Offset = "0x98")]
	private PlayerNetwork _0024VJkRuc;

	[Token(Token = "0x400165A")]
	[FieldOffset(Offset = "0xA0")]
	private Player _0024IQFxle;

	[Token(Token = "0x400165B")]
	[FieldOffset(Offset = "0xA8")]
	private Rigidbody _0024cKmsVe;

	[Token(Token = "0x400165C")]
	[FieldOffset(Offset = "0xB0")]
	private Transform _0024TpkMFJ;

	[Token(Token = "0x400165D")]
	[FieldOffset(Offset = "0xB8")]
	private Renderer _0024ZHJmmw;

	[Token(Token = "0x400165E")]
	[FieldOffset(Offset = "0xC0")]
	private MaterialPropertyBlock _0024KibDdN;

	[Token(Token = "0x400165F")]
	[FieldOffset(Offset = "0xC8")]
	private AudioSource _0024qHdMpi;

	[Token(Token = "0x4001660")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024HTcIGn;

	[Token(Token = "0x4001661")]
	[FieldOffset(Offset = "0xD4")]
	private float _0024IozNYJ;

	[Token(Token = "0x4001662")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024BJNGwJ;

	[Token(Token = "0x4001663")]
	[FieldOffset(Offset = "0xDC")]
	private float _0024OYGmoU;

	[Token(Token = "0x4001664")]
	[FieldOffset(Offset = "0xE0")]
	private bool _0024nperMt;

	[Token(Token = "0x4001665")]
	[FieldOffset(Offset = "0xE4")]
	private int _0024rPxTDP;

	[Token(Token = "0x4001666")]
	[FieldOffset(Offset = "0xE8")]
	private int _0024hCpyhR;

	[Token(Token = "0x4001667")]
	[FieldOffset(Offset = "0xEC")]
	private int _0024diIsLs;

	[Token(Token = "0x4001668")]
	[FieldOffset(Offset = "0xF0")]
	private byte _0024pqTXab;

	[Token(Token = "0x4001669")]
	[FieldOffset(Offset = "0xF4")]
	private int _0024rxdHQb;

	[Token(Token = "0x400166A")]
	[FieldOffset(Offset = "0xF8")]
	private float _0024tpnLkg;

	[Token(Token = "0x400166B")]
	[FieldOffset(Offset = "0x100")]
	private TextMeshPro _0024fLurNc;

	[Token(Token = "0x400166C")]
	[FieldOffset(Offset = "0x108")]
	private string _0024XftpXA;

	[Token(Token = "0x400166D")]
	[FieldOffset(Offset = "0x110")]
	private string _0024SsxvDn;

	[Token(Token = "0x400166E")]
	[FieldOffset(Offset = "0x118")]
	private int _0024UNDjbC;

	[Token(Token = "0x400166F")]
	[FieldOffset(Offset = "0x11C")]
	private int _0024XevATT;

	[Token(Token = "0x4001670")]
	[FieldOffset(Offset = "0x120")]
	private readonly List<Gun> _0024mTITOV;

	[CompilerGenerated]
	[Token(Token = "0x4001671")]
	[FieldOffset(Offset = "0x128")]
	private int _0024dqzlqp;

	[CompilerGenerated]
	[Token(Token = "0x4001672")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024DwUErl;

	[CompilerGenerated]
	[Token(Token = "0x4001673")]
	[FieldOffset(Offset = "0x130")]
	private int _0024iFQJAe;

	[Token(Token = "0x4001674")]
	[FieldOffset(Offset = "0x134")]
	private bool _0024ekNoVT;

	[Token(Token = "0x4001675")]
	[FieldOffset(Offset = "0x138")]
	private WarCorpse _0024VuirXL;

	[Token(Token = "0x4001676")]
	[FieldOffset(Offset = "0x140")]
	private bool _0024OjXbMw;

	[Token(Token = "0x4001677")]
	[FieldOffset(Offset = "0x148")]
	private Renderer[] _0024gCapeh;

	[Token(Token = "0x4001678")]
	[FieldOffset(Offset = "0x150")]
	private int _0024FAsvMK;

	[Token(Token = "0x4001679")]
	public const byte _0024ZHsceW = 63;

	[Token(Token = "0x400167A")]
	[FieldOffset(Offset = "0x158")]
	private readonly _0024IHMgkT _0024CKpbDt;

	[Token(Token = "0x400167B")]
	[FieldOffset(Offset = "0x160")]
	private readonly byte[] _0024yNawQr;

	[Token(Token = "0x400167C")]
	[FieldOffset(Offset = "0x168")]
	private int _0024AVKatk;

	[Token(Token = "0x400167D")]
	[FieldOffset(Offset = "0x16C")]
	private int _0024bzaxQN;

	[Token(Token = "0x400167E")]
	[FieldOffset(Offset = "0x170")]
	private string _0024gurKRa;

	[Token(Token = "0x400167F")]
	[FieldOffset(Offset = "0x178")]
	private Vector3 _0024VQOsxI;

	[Token(Token = "0x4001680")]
	[FieldOffset(Offset = "0x184")]
	private float _0024zwWvxz;

	[Token(Token = "0x4001681")]
	[FieldOffset(Offset = "0x188")]
	private int _0024UazMVg;

	[Token(Token = "0x4001682")]
	[FieldOffset(Offset = "0x18C")]
	private byte _0024SKIxRc;

	[Token(Token = "0x17000258")]
	public static WarNet _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60011A3")]
		[Address(RVA = "0x1A2A570", Offset = "0x1A26570", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011A4")]
		[Address(RVA = "0x1A2A5C8", Offset = "0x1A265C8", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x17000259")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x60011A7")]
		[Address(RVA = "0x1A2A818", Offset = "0x1A26818", Length = "0x54")]
		get
		{
			return false;
		}
		[Token(Token = "0x60011A8")]
		[Address(RVA = "0x1A2A86C", Offset = "0x1A2686C", Length = "0x54")]
		set
		{
		}
	}

	[Token(Token = "0x1700025A")]
	public float _0024RNniif
	{
		[Token(Token = "0x60011A9")]
		[Address(RVA = "0x1A2A8C0", Offset = "0x1A268C0", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700025B")]
	public float _0024rBVOZE
	{
		[Token(Token = "0x60011AA")]
		[Address(RVA = "0x1A2A8C8", Offset = "0x1A268C8", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700025C")]
	public int _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x60011AB")]
		[Address(RVA = "0x1A2A8D0", Offset = "0x1A268D0", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011AC")]
		[Address(RVA = "0x1A2A8D8", Offset = "0x1A268D8", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700025D")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x60011AD")]
		[Address(RVA = "0x1A2A8E0", Offset = "0x1A268E0", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700025E")]
	public int _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x60011AE")]
		[Address(RVA = "0x1A2A8E8", Offset = "0x1A268E8", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011AF")]
		[Address(RVA = "0x1A2A8F0", Offset = "0x1A268F0", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x1700025F")]
	public int _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x60011B0")]
		[Address(RVA = "0x1A2A8F8", Offset = "0x1A268F8", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60011B1")]
		[Address(RVA = "0x1A2A900", Offset = "0x1A26900", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000260")]
	public string _0024IVYkWz
	{
		[Token(Token = "0x60011B7")]
		[Address(RVA = "0x1A2B144", Offset = "0x1A27144", Length = "0x84")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000261")]
	public bool _0024qpRVuG
	{
		[Token(Token = "0x6001219")]
		[Address(RVA = "0x1A3616C", Offset = "0x1A3216C", Length = "0x18")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000262")]
	public int _0024eBNpgR
	{
		[Token(Token = "0x600121A")]
		[Address(RVA = "0x1A3CA8C", Offset = "0x1A38A8C", Length = "0x7C")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000263")]
	public bool _0024vnTxuA
	{
		[Token(Token = "0x600121B")]
		[Address(RVA = "0x1A3CB08", Offset = "0x1A38B08", Length = "0x10")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x14000004")]
	public static event Action<int, int> _0024lcpame
	{
		[CompilerGenerated]
		[Token(Token = "0x60011A5")]
		[Address(RVA = "0x1A2A630", Offset = "0x1A26630", Length = "0xF4")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x60011A6")]
		[Address(RVA = "0x1A2A724", Offset = "0x1A26724", Length = "0xF4")]
		remove
		{
		}
	}

	[Token(Token = "0x60011B2")]
	[Address(RVA = "0x1A2A908", Offset = "0x1A26908", Length = "0x4C")]
	public void _0024RVmtil(out int _1, out int _2)
	{
		_1 = default;
		_2 = default;
	}

	[Token(Token = "0x60011B3")]
	[Address(RVA = "0x1A2A954", Offset = "0x1A26954", Length = "0xA4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60011B4")]
	[Address(RVA = "0x1A2A9F8", Offset = "0x1A269F8", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60011B5")]
	[Address(RVA = "0x1A2AA78", Offset = "0x1A26A78", Length = "0x88")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60011B6")]
	[Address(RVA = "0x1A2ABC0", Offset = "0x1A26BC0", Length = "0x584")]
	private void Start()
	{
	}

	[Token(Token = "0x60011B8")]
	[Address(RVA = "0x1A2B1C8", Offset = "0x1A271C8", Length = "0x2C")]
	public void _0024jhWPQB(float _1)
	{
	}

	[Token(Token = "0x60011B9")]
	[Address(RVA = "0x1A2B1F4", Offset = "0x1A271F4", Length = "0x40")]
	private void _0024kKPOdi()
	{
	}

	[Token(Token = "0x60011BA")]
	[Address(RVA = "0x1A2B234", Offset = "0x1A27234", Length = "0xE8")]
	private static float _0024caFmCh(Vector3 _1, Vector3 _2, float _3)
	{
		return 0f;
	}

	[Token(Token = "0x60011BB")]
	[Address(RVA = "0x1A2B31C", Offset = "0x1A2731C", Length = "0xBE8")]
	public static _0024MNrMsc _0024eLFBOr(Vector3 _1, Vector3 _2, float _3, float _4 = 0f)
	{
		return default;
	}

	[Token(Token = "0x60011BC")]
	[Address(RVA = "0x1A2BFA4", Offset = "0x1A27FA4", Length = "0xF0")]
	private static bool _0024OEUcyu(RemotePlayer _1)
	{
		return false;
	}

	[Token(Token = "0x60011BD")]
	[Address(RVA = "0x1A2C240", Offset = "0x1A28240", Length = "0x118")]
	public static GorillaBodyRig _0024DgHuOq(string _1)
	{
		return null;
	}

	[Token(Token = "0x60011BE")]
	[Address(RVA = "0x1A2C358", Offset = "0x1A28358", Length = "0x760")]
	private void _0024JYJgRj(string _1, Vector3 _2, Vector3 _3, float _4)
	{
	}

	[Token(Token = "0x60011BF")]
	[Address(RVA = "0x1A2BF04", Offset = "0x1A27F04", Length = "0xA0")]
	private static bool _0024UPWSQA(Vector3 _1, Vector3 _2, Vector3 _3, float _4, out float _5)
	{
		_5 = default;
		return false;
	}

	[Token(Token = "0x60011C0")]
	[Address(RVA = "0x1A2CAB8", Offset = "0x1A28AB8", Length = "0x310")]
	public static void _0024QUmAQT(string _1, float _2, Vector3 _3, bool _4, bool _5)
	{
	}

	[Token(Token = "0x60011C1")]
	[Address(RVA = "0x1A2C094", Offset = "0x1A28094", Length = "0x1AC")]
	public static bool _0024GBSkKC(string _1)
	{
		return false;
	}

	[Token(Token = "0x60011C2")]
	[Address(RVA = "0x1A2CFD4", Offset = "0x1A28FD4", Length = "0x560")]
	public static void _0024DmMfRY(string _1, Vector3 _2, float _3, float _4)
	{
	}

	[Token(Token = "0x60011C3")]
	[Address(RVA = "0x1A2D804", Offset = "0x1A29804", Length = "0x204")]
	public static bool _0024Xscigk(string _1, bool _2 = false)
	{
		return false;
	}

	[Token(Token = "0x60011C4")]
	[Address(RVA = "0x1A2DA08", Offset = "0x1A29A08", Length = "0x1A8")]
	public static void _0024jJQWEZ(float _1, Vector3 _2, bool _3, bool _4)
	{
	}

	[Token(Token = "0x60011C5")]
	[Address(RVA = "0x1A2DBB0", Offset = "0x1A29BB0", Length = "0x25C")]
	public static void _0024NnModg(string _1, Vector3 _2)
	{
	}

	[Token(Token = "0x60011C6")]
	[Address(RVA = "0x1A2E6F0", Offset = "0x1A2A6F0", Length = "0x164")]
	public void _0024epbLHW(RemotePlayer _1)
	{
	}

	[Token(Token = "0x60011C7")]
	[Address(RVA = "0x1A2CE6C", Offset = "0x1A28E6C", Length = "0x168")]
	public static bool _0024DRLGrD(string _1)
	{
		return false;
	}

	[Token(Token = "0x60011C8")]
	[Address(RVA = "0x1A2EAEC", Offset = "0x1A2AAEC", Length = "0x244")]
	public static void _0024FrzDog(Gun _1, Vector3 _2, Vector3 _3, float _4, int _5)
	{
	}

	[Token(Token = "0x60011C9")]
	[Address(RVA = "0x1A2EDD8", Offset = "0x1A2ADD8", Length = "0x13AC")]
	public void _0024yuPama(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60011CA")]
	[Address(RVA = "0x1A30184", Offset = "0x1A2C184", Length = "0x344")]
	private _0024VHFNzj _0024OCqdvU(string _1)
	{
		return null;
	}

	[Token(Token = "0x60011CB")]
	[Address(RVA = "0x1A304C8", Offset = "0x1A2C4C8", Length = "0x130")]
	private static void _0024WpMUyM(_0024VHFNzj _1, Vector3 _2, AudioClip _3, float _4, float _5)
	{
	}

	[Token(Token = "0x60011CC")]
	[Address(RVA = "0x1A32700", Offset = "0x1A2E700", Length = "0x140")]
	private void _0024TdDkxH(_0024VHFNzj _1, float _2)
	{
	}

	[Token(Token = "0x60011CD")]
	[Address(RVA = "0x1A32840", Offset = "0x1A2E840", Length = "0x3A0")]
	public void _0024UdBgjv(string _1, Vector3 _2)
	{
	}

	[IteratorStateMachine(typeof(_0024OC))]
	[Token(Token = "0x60011CE")]
	[Address(RVA = "0x1A32BE0", Offset = "0x1A2EBE0", Length = "0x74")]
	private IEnumerator _0024oFMGRj(GorillaBodyRig _1)
	{
		return null;
	}

	[Token(Token = "0x60011CF")]
	[Address(RVA = "0x1A2E854", Offset = "0x1A2A854", Length = "0x148")]
	private void _0024JyajST(_0024VHFNzj _1, int _2, bool _3)
	{
	}

	[Token(Token = "0x60011D0")]
	[Address(RVA = "0x1A2E99C", Offset = "0x1A2A99C", Length = "0x150")]
	private void _0024szBRKX(_0024VHFNzj _1, int _2, bool _3 = false)
	{
	}

	[Token(Token = "0x60011D1")]
	[Address(RVA = "0x1A312B8", Offset = "0x1A2D2B8", Length = "0xC80")]
	private void _0024ELExUG(string _1, int _2, int _3, Vector3 _4, Vector3 _5, float _6, int _7)
	{
	}

	[Token(Token = "0x60011D2")]
	[Address(RVA = "0x1A31F38", Offset = "0x1A2DF38", Length = "0x354")]
	private void _0024jGVyTQ(string _1, float _2, Vector3 _3, bool _4, bool _5)
	{
	}

	[Token(Token = "0x60011D3")]
	[Address(RVA = "0x1A32C54", Offset = "0x1A2EC54", Length = "0x290")]
	private bool _0024GQNllK(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x60011D4")]
	[Address(RVA = "0x1A32EE4", Offset = "0x1A2EEE4", Length = "0x21C")]
	public bool _0024kLueap(string _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x60011D5")]
	[Address(RVA = "0x1A33100", Offset = "0x1A2F100", Length = "0xE0")]
	public void _0024iFPbzA(string _1, float _2, Vector3 _3, bool _4)
	{
	}

	[Token(Token = "0x60011D6")]
	[Address(RVA = "0x1A331E0", Offset = "0x1A2F1E0", Length = "0x1E4")]
	public void _0024OFuLbj(string _1, float _2)
	{
	}

	[Token(Token = "0x60011D7")]
	[Address(RVA = "0x1A333C4", Offset = "0x1A2F3C4", Length = "0x268")]
	public static float _0024CfxVuj(string _1)
	{
		return 0f;
	}

	[Token(Token = "0x60011D8")]
	[Address(RVA = "0x1A3362C", Offset = "0x1A2F62C", Length = "0x15C")]
	public static bool _0024NVRHPy(string _1)
	{
		return false;
	}

	[Token(Token = "0x60011D9")]
	[Address(RVA = "0x1A2D534", Offset = "0x1A29534", Length = "0x2D0")]
	private void _0024DkqZNJ(string _1, float _2, Vector3 _3, bool _4, bool _5, bool _6 = false)
	{
	}

	[Token(Token = "0x60011DA")]
	[Address(RVA = "0x1A33D34", Offset = "0x1A2FD34", Length = "0x168")]
	public static void _0024eQZcph(string _1)
	{
	}

	[Token(Token = "0x60011DB")]
	[Address(RVA = "0x1A240E8", Offset = "0x1A200E8", Length = "0xF0")]
	public void _0024OfZlHv(string _1)
	{
	}

	[Token(Token = "0x60011DC")]
	[Address(RVA = "0x1A2DE0C", Offset = "0x1A29E0C", Length = "0x8E4")]
	private void _0024rrWeyf(string _1, Vector3 _2, bool _3, bool _4)
	{
	}

	[Token(Token = "0x60011DD")]
	[Address(RVA = "0x1A34364", Offset = "0x1A30364", Length = "0x94")]
	private void _0024iEzrLF()
	{
	}

	[Token(Token = "0x60011DE")]
	[Address(RVA = "0x1A3408C", Offset = "0x1A3008C", Length = "0xE4")]
	private int _0024mwTBbv(string _1)
	{
		return 0;
	}

	[Token(Token = "0x60011DF")]
	[Address(RVA = "0x1A206D8", Offset = "0x1A1C6D8", Length = "0x2F4")]
	public void _0024myXIPy(out Vector3 _1, out float _2)
	{
		_1 = default;
		_2 = default;
	}

	[IteratorStateMachine(typeof(_0024oC))]
	[Token(Token = "0x60011E0")]
	[Address(RVA = "0x1A34170", Offset = "0x1A30170", Length = "0x90")]
	private IEnumerator _0024nVssCc(string _1)
	{
		return null;
	}

	[Token(Token = "0x60011E1")]
	[Address(RVA = "0x1A344D8", Offset = "0x1A304D8", Length = "0xF8")]
	private void _0024arWBFM(float _1)
	{
	}

	[Token(Token = "0x60011E2")]
	[Address(RVA = "0x1A345D0", Offset = "0x1A305D0", Length = "0xB8")]
	private static bool _0024ILejyJ(byte[] _1, ref int _2, string _3)
	{
		return false;
	}

	[Token(Token = "0x60011E3")]
	[Address(RVA = "0x1A326B8", Offset = "0x1A2E6B8", Length = "0x48")]
	private static string _0024DwEYLk(byte[] _1, int _2, int _3)
	{
		return null;
	}

	[Token(Token = "0x60011E4")]
	[Address(RVA = "0x1A34688", Offset = "0x1A30688", Length = "0x23C")]
	public static void _0024aWnQiF(int _1, WarCorpse _2, Rigidbody _3, Vector3 _4)
	{
	}

	[Token(Token = "0x60011E5")]
	[Address(RVA = "0x1A348C4", Offset = "0x1A308C4", Length = "0x1B4")]
	public static void _0024lToQXB(int _1, Vector3 _2, Vector3 _3)
	{
	}

	[Token(Token = "0x60011E6")]
	[Address(RVA = "0x1A34A78", Offset = "0x1A30A78", Length = "0x1B4")]
	public static void _0024BShGbd(WarCorpse _1, Vector3 _2)
	{
	}

	[Token(Token = "0x60011E7")]
	[Address(RVA = "0x1A3228C", Offset = "0x1A2E28C", Length = "0x42C")]
	private void _0024VymXRe(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x60011E8")]
	[Address(RVA = "0x1A34C2C", Offset = "0x1A30C2C", Length = "0x3A0")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60011E9")]
	[Address(RVA = "0x1A33E9C", Offset = "0x1A2FE9C", Length = "0x1F0")]
	private void _0024zKkfYy(WarCorpse _1)
	{
	}

	[Token(Token = "0x60011EA")]
	[Address(RVA = "0x1A34200", Offset = "0x1A30200", Length = "0x164")]
	private void _0024OQQuwY()
	{
	}

	[Token(Token = "0x60011EB")]
	[Address(RVA = "0x1A34FCC", Offset = "0x1A30FCC", Length = "0x1D8")]
	private void _0024iSOPAd()
	{
	}

	[Token(Token = "0x60011EC")]
	[Address(RVA = "0x1A351A4", Offset = "0x1A311A4", Length = "0x28")]
	public void _0024RqfoBB()
	{
	}

	[Token(Token = "0x60011ED")]
	[Address(RVA = "0x1A343F8", Offset = "0x1A303F8", Length = "0xE0")]
	private void _0024YyMhdq()
	{
	}

	[Token(Token = "0x60011EE")]
	[Address(RVA = "0x1A351CC", Offset = "0x1A311CC", Length = "0x4C4")]
	private void Update()
	{
	}

	[Token(Token = "0x60011EF")]
	[Address(RVA = "0x1A35C44", Offset = "0x1A31C44", Length = "0x528")]
	private void _0024TnTGjf()
	{
	}

	[Token(Token = "0x60011F0")]
	[Address(RVA = "0x1A36184", Offset = "0x1A32184", Length = "0x1AF0")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60011F1")]
	[Address(RVA = "0x1A35690", Offset = "0x1A31690", Length = "0x2B4")]
	private void _0024TOaQoa()
	{
	}

	[Token(Token = "0x60011F2")]
	[Address(RVA = "0x1A38CD0", Offset = "0x1A34CD0", Length = "0x2AC")]
	private static void _0024eiBDmM(GorillaBodyRig _1, bool _2, Quaternion _3, Vector3 _4)
	{
	}

	[Token(Token = "0x60011F3")]
	[Address(RVA = "0x1A38F7C", Offset = "0x1A34F7C", Length = "0x1A4")]
	private static void _0024OETNvE(GorillaBodyRig _1, bool _2, Vector3 _3)
	{
	}

	[Token(Token = "0x60011F4")]
	[Address(RVA = "0x1A37C74", Offset = "0x1A33C74", Length = "0x33C")]
	private void _0024CZyywp(string _1, _0024VHFNzj _2, int _3, bool _4)
	{
	}

	[Token(Token = "0x60011F5")]
	[Address(RVA = "0x1A258B4", Offset = "0x1A218B4", Length = "0x434")]
	public void _0024fnaqhd()
	{
	}

	[Token(Token = "0x60011F6")]
	[Address(RVA = "0x1A39FB4", Offset = "0x1A35FB4", Length = "0x224")]
	public static void _0024phFFAo(Gun _1)
	{
	}

	[Token(Token = "0x60011F7")]
	[Address(RVA = "0x1A309A4", Offset = "0x1A2C9A4", Length = "0x2A0")]
	private void _0024pLEzxC(string _1, int _2)
	{
	}

	[Token(Token = "0x60011F8")]
	[Address(RVA = "0x1A39DA8", Offset = "0x1A35DA8", Length = "0x160")]
	private void _0024zVErJi(Gun _1)
	{
	}

	[Token(Token = "0x60011F9")]
	[Address(RVA = "0x1A39120", Offset = "0x1A35120", Length = "0x214")]
	private void _0024VaKCaA()
	{
	}

	[Token(Token = "0x60011FA")]
	[Address(RVA = "0x1A39334", Offset = "0x1A35334", Length = "0x4F4")]
	private void _0024CjEVEH(float _1)
	{
	}

	[Token(Token = "0x60011FB")]
	[Address(RVA = "0x1A39828", Offset = "0x1A35828", Length = "0x580")]
	private void _0024zJgTYI()
	{
	}

	[Token(Token = "0x60011FC")]
	[Address(RVA = "0x1A3A1D8", Offset = "0x1A361D8", Length = "0x210")]
	private void _0024zQbMqt(Gun _1, byte _2, bool _3)
	{
	}

	[Token(Token = "0x60011FD")]
	[Address(RVA = "0x1A3A4A0", Offset = "0x1A364A0", Length = "0x1D8")]
	public static void _0024QvmyUG(Gun _1)
	{
	}

	[Token(Token = "0x60011FE")]
	[Address(RVA = "0x1A3A678", Offset = "0x1A36678", Length = "0x1FC")]
	public static void _0024PIVREI(Gun _1)
	{
	}

	[Token(Token = "0x60011FF")]
	[Address(RVA = "0x1A3A874", Offset = "0x1A36874", Length = "0x18C")]
	private Gun _0024dYuzVA(string _1, int _2, Vector3 _3, Quaternion _4)
	{
		return null;
	}

	[Token(Token = "0x6001200")]
	[Address(RVA = "0x1A305F8", Offset = "0x1A2C5F8", Length = "0x310")]
	private void _0024MYUIWc(string _1, int _2)
	{
	}

	[Token(Token = "0x6001201")]
	[Address(RVA = "0x1A3AA00", Offset = "0x1A36A00", Length = "0x1B8")]
	private void _0024taarnF(string _1, Gun _2)
	{
	}

	[Token(Token = "0x6001202")]
	[Address(RVA = "0x1A30D4C", Offset = "0x1A2CD4C", Length = "0x4EC")]
	private void _0024ovnvHZ(string _1, int _2, Vector3 _3, Quaternion _4, bool _5, int _6, int _7, int _8)
	{
	}

	[Token(Token = "0x6001203")]
	[Address(RVA = "0x1A3ABB8", Offset = "0x1A36BB8", Length = "0x9A4")]
	public void _0024geeIPA(byte[] _1, ref int _2)
	{
	}

	[Token(Token = "0x6001204")]
	[Address(RVA = "0x1A3B764", Offset = "0x1A37764", Length = "0x4B8")]
	private void _0024RTgTEF(RemotePlayer _1, _0024VHFNzj _2, byte[] _3, int _4, int _5)
	{
	}

	[Token(Token = "0x6001205")]
	[Address(RVA = "0x1A3B6DC", Offset = "0x1A376DC", Length = "0x88")]
	private static int _0024oSfSmM(Gun _1)
	{
		return 0;
	}

	[Token(Token = "0x6001206")]
	[Address(RVA = "0x1A3BE44", Offset = "0x1A37E44", Length = "0x1A4")]
	private static void _0024lgedBM(string _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6001207")]
	[Address(RVA = "0x1A3BC1C", Offset = "0x1A37C1C", Length = "0x228")]
	private void _0024ScvrHs(string _1, _0024VHFNzj _2, int _3)
	{
	}

	[Token(Token = "0x6001208")]
	[Address(RVA = "0x1A37FB0", Offset = "0x1A33FB0", Length = "0x208")]
	private void _0024Ppxhyw(string _1, _0024VHFNzj _2, int _3)
	{
	}

	[Token(Token = "0x6001209")]
	[Address(RVA = "0x1A39F08", Offset = "0x1A35F08", Length = "0xAC")]
	private static bool _0024CJNlhI(_0024VHFNzj _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x600120A")]
	[Address(RVA = "0x1A38994", Offset = "0x1A34994", Length = "0x33C")]
	private void _0024QFEJjM(_0024VHFNzj _1, bool _2, float _3)
	{
	}

	[Token(Token = "0x600120B")]
	[Address(RVA = "0x1A3BFE8", Offset = "0x1A37FE8", Length = "0xD4")]
	public void _0024swHltg(RemotePlayer _1, byte[] _2, int _3, int _4)
	{
	}

	[Token(Token = "0x600120C")]
	[Address(RVA = "0x1A3C0BC", Offset = "0x1A380BC", Length = "0x688")]
	private void _0024bqQNyy(RemotePlayer _1, _0024VHFNzj _2, byte[] _3, int _4, int _5)
	{
	}

	[Token(Token = "0x600120D")]
	[Address(RVA = "0x1A3B55C", Offset = "0x1A3755C", Length = "0xA8")]
	private static void _0024tHepou(byte[] _1, ref int _2, Vector3 _3, float _4)
	{
	}

	[Token(Token = "0x600120E")]
	[Address(RVA = "0x1A3C744", Offset = "0x1A38744", Length = "0xAC")]
	private static Vector3 _0024MCorJX(byte[] _1, ref int _2, float _3)
	{
		return default;
	}

	[Token(Token = "0x600120F")]
	[Address(RVA = "0x1A3B604", Offset = "0x1A37604", Length = "0xD8")]
	private static void _0024CDRCzP(byte[] _1, ref int _2, Quaternion _3)
	{
	}

	[Token(Token = "0x6001210")]
	[Address(RVA = "0x1A3C7F0", Offset = "0x1A387F0", Length = "0x108")]
	private static Quaternion _0024KlejpE(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6001211")]
	[Address(RVA = "0x1A3C8F8", Offset = "0x1A388F8", Length = "0x140")]
	private static void _0024rpryjo(byte[] _1, ref int _2, float _3)
	{
	}

	[Token(Token = "0x6001212")]
	[Address(RVA = "0x1A3CA38", Offset = "0x1A38A38", Length = "0x54")]
	private static float _0024RRAluS(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6001213")]
	[Address(RVA = "0x1A3A3E8", Offset = "0x1A363E8", Length = "0xB8")]
	private static void _0024tLFzXc(byte[] _1, ref int _2, Quaternion _3)
	{
	}

	[Token(Token = "0x6001214")]
	[Address(RVA = "0x1A30C44", Offset = "0x1A2CC44", Length = "0x108")]
	private static Quaternion _0024SnRXZg(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6001215")]
	[Address(RVA = "0x1A2ED30", Offset = "0x1A2AD30", Length = "0xA8")]
	private static void _0024FICTKE(byte[] _1, ref int _2, float _3)
	{
	}

	[Token(Token = "0x6001216")]
	[Address(RVA = "0x1A2CDC8", Offset = "0x1A28DC8", Length = "0xA4")]
	private static void _0024kVySEe(byte[] _1, ref int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6001217")]
	[Address(RVA = "0x1A31238", Offset = "0x1A2D238", Length = "0x80")]
	private static float _0024fHmMBs(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6001218")]
	[Address(RVA = "0x1A30908", Offset = "0x1A2C908", Length = "0x9C")]
	private static Vector3 _0024VELNFm(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x600121C")]
	[Address(RVA = "0x1A3CB18", Offset = "0x1A38B18", Length = "0x1A0")]
	private static bool _0024nxLVGA(_0024VHFNzj _1)
	{
		return false;
	}

	[Token(Token = "0x600121D")]
	[Address(RVA = "0x1A33788", Offset = "0x1A2F788", Length = "0x5AC")]
	private bool _0024WAIhLi(string _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x600121E")]
	[Address(RVA = "0x1A2AB00", Offset = "0x1A26B00", Length = "0xC0")]
	private void _0024nYAQTu()
	{
	}

	[Token(Token = "0x600121F")]
	[Address(RVA = "0x1A35944", Offset = "0x1A31944", Length = "0x300")]
	private void _0024mzfyiQ()
	{
	}

	[Token(Token = "0x6001220")]
	[Address(RVA = "0x1A3CCB8", Offset = "0x1A38CB8", Length = "0x54")]
	private static Vector3 _0024jWBtsT(Transform _1)
	{
		return default;
	}

	[Token(Token = "0x6001221")]
	[Address(RVA = "0x1A3CD0C", Offset = "0x1A38D0C", Length = "0xE0")]
	private static bool _0024eXJUYO(Vector3 _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6001222")]
	[Address(RVA = "0x1A3CDEC", Offset = "0x1A38DEC", Length = "0x45C")]
	public string _0024XyEUcF(Vector3 _1, out int _2)
	{
		_2 = default;
		return null;
	}

	[Token(Token = "0x6001223")]
	[Address(RVA = "0x1A3D248", Offset = "0x1A39248", Length = "0x138")]
	public void _0024qJnxvT(string _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6001224")]
	[Address(RVA = "0x1A3D380", Offset = "0x1A39380", Length = "0x4EC")]
	public void _0024WqITfF(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6001225")]
	[Address(RVA = "0x1A381B8", Offset = "0x1A341B8", Length = "0x7DC")]
	private void _0024ubdjVh(_0024VHFNzj _1, bool _2)
	{
	}

	[Token(Token = "0x6001226")]
	[Address(RVA = "0x1A3D86C", Offset = "0x1A3986C", Length = "0x2E4")]
	public WarNet()
	{
	}
}
