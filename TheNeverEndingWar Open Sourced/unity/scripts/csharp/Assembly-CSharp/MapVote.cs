using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GorillaLocomotion;
using TMPro;
using UnityEngine;

[Token(Token = "0x20001C5")]
public class MapVote : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001C6")]
	public class Map
	{
		[Token(Token = "0x40013A4")]
		[FieldOffset(Offset = "0x10")]
		public string title;

		[Token(Token = "0x40013A5")]
		[FieldOffset(Offset = "0x18")]
		public Transform[] gorillaSpawns;

		[Token(Token = "0x40013A6")]
		[FieldOffset(Offset = "0x20")]
		public Transform[] capuchinSpawns;

		[Token(Token = "0x40013A7")]
		[FieldOffset(Offset = "0x28")]
		public BoxCollider gorillaSafe;

		[Token(Token = "0x40013A8")]
		[FieldOffset(Offset = "0x30")]
		public BoxCollider capuchinSafe;

		[Token(Token = "0x40013A9")]
		[FieldOffset(Offset = "0x38")]
		public float spawnSpread;

		[Token(Token = "0x40013AA")]
		[FieldOffset(Offset = "0x3C")]
		public bool closed;

		[Token(Token = "0x6000F63")]
		[Address(RVA = "0x19F7A84", Offset = "0x19F3A84", Length = "0x64")]
		public Map()
		{
		}
	}

	[Token(Token = "0x20001C7")]
	private class _0024NfgsOl
	{
		[Token(Token = "0x40013AB")]
		[FieldOffset(Offset = "0x10")]
		public byte[] _0024Zejkzw;

		[Token(Token = "0x40013AC")]
		[FieldOffset(Offset = "0x18")]
		public int _0024qRwTSV;

		[Token(Token = "0x40013AD")]
		[FieldOffset(Offset = "0x1C")]
		public int _0024CxyTrM;

		[Token(Token = "0x40013AE")]
		[FieldOffset(Offset = "0x20")]
		public float _0024VImxqn;

		[Token(Token = "0x40013AF")]
		[FieldOffset(Offset = "0x24")]
		public int _0024CYwoNA;

		[Token(Token = "0x40013B0")]
		[FieldOffset(Offset = "0x28")]
		public bool _0024OMLJpc;

		[Token(Token = "0x6000F64")]
		[Address(RVA = "0x19F2AE0", Offset = "0x19EEAE0", Length = "0x8")]
		public _0024NfgsOl()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400134E")]
	private static MapVote _0024taarnF;

	[Token(Token = "0x400134F")]
	public const byte _0024ovnvHZ = 20;

	[Token(Token = "0x4001350")]
	public const byte _0024geeIPA = 21;

	[Token(Token = "0x4001351")]
	[FieldOffset(Offset = "0x20")]
	public Map[] maps;

	[Token(Token = "0x4001352")]
	[FieldOffset(Offset = "0x28")]
	public Transform[] lobbySpawns;

	[Token(Token = "0x4001353")]
	[FieldOffset(Offset = "0x30")]
	public Transform lobbyArea;

	[Token(Token = "0x4001354")]
	[FieldOffset(Offset = "0x38")]
	public float lobbySpread;

	[Token(Token = "0x4001355")]
	[FieldOffset(Offset = "0x40")]
	public Transform[] pads;

	[Token(Token = "0x4001356")]
	[FieldOffset(Offset = "0x48")]
	public Vector3 padSize;

	[Token(Token = "0x4001357")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro board;

	[Token(Token = "0x4001358")]
	[FieldOffset(Offset = "0x60")]
	public TextMeshPro timerText;

	[Token(Token = "0x4001359")]
	[FieldOffset(Offset = "0x68")]
	public TextMeshPro infoText;

	[Token(Token = "0x400135A")]
	[FieldOffset(Offset = "0x70")]
	public TextMeshPro[] padLabels;

	[Token(Token = "0x400135B")]
	[FieldOffset(Offset = "0x78")]
	public TextMeshPro[] voteTexts;

	[Token(Token = "0x400135C")]
	[FieldOffset(Offset = "0x80")]
	public Renderer[] padLights;

	[Token(Token = "0x400135D")]
	[FieldOffset(Offset = "0x88")]
	public Color padIdle;

	[Token(Token = "0x400135E")]
	[FieldOffset(Offset = "0x98")]
	public Color padPicked;

	[Token(Token = "0x400135F")]
	[FieldOffset(Offset = "0xA8")]
	public Color padLocked;

	[Token(Token = "0x4001360")]
	[FieldOffset(Offset = "0xB8")]
	public Material fadeMaterial;

	[Token(Token = "0x4001361")]
	[FieldOffset(Offset = "0xC0")]
	public float voteTime;

	[Token(Token = "0x4001362")]
	[FieldOffset(Offset = "0xC4")]
	public float modeTime;

	[Token(Token = "0x4001363")]
	[FieldOffset(Offset = "0xC8")]
	public float allVotedTime;

	[Token(Token = "0x4001364")]
	[FieldOffset(Offset = "0xD0")]
	public Transform[] mapCards;

	[Token(Token = "0x4001365")]
	[FieldOffset(Offset = "0xD8")]
	public Transform[] modeCards;

	[Token(Token = "0x4001366")]
	[FieldOffset(Offset = "0xE0")]
	public float matchTime;

	[Token(Token = "0x4001367")]
	[FieldOffset(Offset = "0xE4")]
	public float padCooldown;

	[Token(Token = "0x4001368")]
	public const byte _0024RTgTEF = 45;

	[Token(Token = "0x4001369")]
	public const byte _0024oSfSmM = 46;

	[Token(Token = "0x400136A")]
	[FieldOffset(Offset = "0xE8")]
	public float askEvery;

	[Token(Token = "0x400136B")]
	[FieldOffset(Offset = "0xEC")]
	public float hostQuiet;

	[Token(Token = "0x400136C")]
	[FieldOffset(Offset = "0xF0")]
	private readonly Dictionary<string, _0024NfgsOl> _0024lgedBM;

	[Token(Token = "0x400136D")]
	[FieldOffset(Offset = "0xF8")]
	private readonly byte[] _0024ScvrHs;

	[Token(Token = "0x400136E")]
	[FieldOffset(Offset = "0x100")]
	private float _0024Ppxhyw;

	[Token(Token = "0x400136F")]
	[FieldOffset(Offset = "0x104")]
	private float _0024CJNlhI;

	[Token(Token = "0x4001370")]
	[FieldOffset(Offset = "0x108")]
	private float _0024QFEJjM;

	[Token(Token = "0x4001371")]
	[FieldOffset(Offset = "0x10C")]
	private float _0024swHltg;

	[Token(Token = "0x4001372")]
	[FieldOffset(Offset = "0x110")]
	private int _0024bqQNyy;

	[Token(Token = "0x4001373")]
	[FieldOffset(Offset = "0x114")]
	private int _0024tHepou;

	[Token(Token = "0x4001374")]
	[FieldOffset(Offset = "0x118")]
	private float _0024MCorJX;

	[Token(Token = "0x4001375")]
	[FieldOffset(Offset = "0x11C")]
	private int _0024CDRCzP;

	[Token(Token = "0x4001376")]
	[FieldOffset(Offset = "0x120")]
	private int[] _0024KlejpE;

	[Token(Token = "0x4001377")]
	[FieldOffset(Offset = "0x128")]
	private float _0024rpryjo;

	[Token(Token = "0x4001378")]
	[FieldOffset(Offset = "0x12C")]
	private float _0024RRAluS;

	[Token(Token = "0x4001379")]
	[FieldOffset(Offset = "0x130")]
	private bool _0024tLFzXc;

	[Token(Token = "0x400137A")]
	[FieldOffset(Offset = "0x134")]
	private float _0024SnRXZg;

	[Token(Token = "0x400137B")]
	[FieldOffset(Offset = "0x138")]
	private bool _0024FICTKE;

	[Token(Token = "0x400137C")]
	[FieldOffset(Offset = "0x13C")]
	private int _0024kVySEe;

	[Token(Token = "0x400137D")]
	[FieldOffset(Offset = "0x140")]
	private float _0024fHmMBs;

	[Token(Token = "0x400137E")]
	[FieldOffset(Offset = "0x148")]
	private string _0024VELNFm;

	[Token(Token = "0x400137F")]
	[FieldOffset(Offset = "0x150")]
	private string _0024aZOHwU;

	[Token(Token = "0x4001380")]
	[FieldOffset(Offset = "0x158")]
	private float _0024GUTsKi;

	[Token(Token = "0x4001381")]
	[FieldOffset(Offset = "0x15C")]
	private float _0024NkrkDA;

	[Token(Token = "0x4001382")]
	[FieldOffset(Offset = "0x160")]
	public float leaderPatience;

	[Token(Token = "0x4001383")]
	[FieldOffset(Offset = "0x168")]
	private readonly Dictionary<string, float> _0024nxLVGA;

	[Token(Token = "0x4001384")]
	[FieldOffset(Offset = "0x170")]
	private float _0024WAIhLi;

	[Token(Token = "0x4001385")]
	[FieldOffset(Offset = "0x174")]
	private float _0024nYAQTu;

	[Token(Token = "0x4001386")]
	[FieldOffset(Offset = "0x178")]
	private string _0024mzfyiQ;

	[Token(Token = "0x4001387")]
	[FieldOffset(Offset = "0x180")]
	private ushort _0024jWBtsT;

	[Token(Token = "0x4001388")]
	[FieldOffset(Offset = "0x182")]
	private ushort _0024eXJUYO;

	[Token(Token = "0x4001389")]
	[FieldOffset(Offset = "0x184")]
	private float _0024XyEUcF;

	[Token(Token = "0x400138A")]
	[FieldOffset(Offset = "0x188")]
	private float _0024qJnxvT;

	[Token(Token = "0x400138B")]
	[FieldOffset(Offset = "0x18C")]
	private bool _0024WqITfF;

	[Token(Token = "0x400138C")]
	[FieldOffset(Offset = "0x190")]
	private float _0024ubdjVh;

	[Token(Token = "0x400138D")]
	[FieldOffset(Offset = "0x194")]
	private float _0024lAuNDB;

	[Token(Token = "0x400138E")]
	[FieldOffset(Offset = "0x198")]
	private float _0024pTlmac;

	[Token(Token = "0x400138F")]
	[FieldOffset(Offset = "0x1A0")]
	private string _0024qkqfQB;

	[Token(Token = "0x4001390")]
	[FieldOffset(Offset = "0x1A8")]
	private readonly Dictionary<string, int> _0024kKOncL;

	[Token(Token = "0x4001391")]
	[FieldOffset(Offset = "0x1B0")]
	private readonly byte[] _0024EDhKVv;

	[Token(Token = "0x4001392")]
	[FieldOffset(Offset = "0x1B8")]
	private MaterialPropertyBlock _0024jcOuBs;

	[Token(Token = "0x4001393")]
	[FieldOffset(Offset = "0x1C0")]
	private AudioSource _0024BLanoJ;

	[Token(Token = "0x4001394")]
	[FieldOffset(Offset = "0x1C8")]
	private readonly Transform[] _0024xAnOKg;

	[Token(Token = "0x4001395")]
	[FieldOffset(Offset = "0x1D0")]
	private float _0024wdmfnY;

	[Token(Token = "0x4001396")]
	[FieldOffset(Offset = "0x1D4")]
	private bool _0024jgVvhp;

	[Token(Token = "0x4001397")]
	[FieldOffset(Offset = "0x1D5")]
	private bool _0024Shxmwv;

	[Token(Token = "0x4001398")]
	[FieldOffset(Offset = "0x1D8")]
	private int _0024DOWDCx;

	[Token(Token = "0x4001399")]
	[FieldOffset(Offset = "0x1DC")]
	private float _0024BFtLtT;

	[Token(Token = "0x400139A")]
	[FieldOffset(Offset = "0x1E0")]
	private Vector3[] _0024NRrXYv;

	[Token(Token = "0x400139B")]
	[FieldOffset(Offset = "0x1E8")]
	private Vector3[] _0024PqxNer;

	[Token(Token = "0x400139C")]
	[FieldOffset(Offset = "0x1F0")]
	private Vector3 _0024nQQeuE;

	[Token(Token = "0x400139D")]
	[FieldOffset(Offset = "0x1FC")]
	private Vector3 _0024bEpeKx;

	[Token(Token = "0x400139E")]
	[FieldOffset(Offset = "0x208")]
	private string _0024cvGoXg;

	[Token(Token = "0x400139F")]
	[FieldOffset(Offset = "0x210")]
	private string _0024LIIKuO;

	[Token(Token = "0x40013A0")]
	[FieldOffset(Offset = "0x218")]
	private float _0024AvJPvy;

	[Token(Token = "0x40013A1")]
	[FieldOffset(Offset = "0x21C")]
	private float _0024TVxOwl;

	[Token(Token = "0x40013A2")]
	[FieldOffset(Offset = "0x220")]
	private float _0024NaVwlW;

	[Token(Token = "0x40013A3")]
	[FieldOffset(Offset = "0x224")]
	public float longestFollow;

	[Token(Token = "0x170001FC")]
	public static MapVote _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000F18")]
		[Address(RVA = "0x19EF03C", Offset = "0x19EB03C", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x19EF084", Offset = "0x19EB084", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170001FD")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000F1A")]
		[Address(RVA = "0x19EF0DC", Offset = "0x19EB0DC", Length = "0xD4")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001FE")]
	public bool _0024RNniif
	{
		[Token(Token = "0x6000F1B")]
		[Address(RVA = "0x19EF1B0", Offset = "0x19EB1B0", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001FF")]
	public int _0024rBVOZE
	{
		[Token(Token = "0x6000F1E")]
		[Address(RVA = "0x19EF7F4", Offset = "0x19EB7F4", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000200")]
	public int _0024RDPaOs
	{
		[Token(Token = "0x6000F1F")]
		[Address(RVA = "0x19EF7FC", Offset = "0x19EB7FC", Length = "0x8")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000201")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x6000F20")]
		[Address(RVA = "0x19EF804", Offset = "0x19EB804", Length = "0x20")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000202")]
	public float _0024WGppCI
	{
		[Token(Token = "0x6000F21")]
		[Address(RVA = "0x19EF824", Offset = "0x19EB824", Length = "0x3C")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000203")]
	private bool _0024OrCBuW
	{
		[Token(Token = "0x6000F22")]
		[Address(RVA = "0x19EF860", Offset = "0x19EB860", Length = "0x3C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000204")]
	private bool _0024IVYkWz
	{
		[Token(Token = "0x6000F23")]
		[Address(RVA = "0x19EF89C", Offset = "0x19EB89C", Length = "0x40")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000205")]
	private bool _0024qpRVuG
	{
		[Token(Token = "0x6000F24")]
		[Address(RVA = "0x19EF9E4", Offset = "0x19EB9E4", Length = "0x2C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000206")]
	private bool _0024eBNpgR
	{
		[Token(Token = "0x6000F3B")]
		[Address(RVA = "0x19F1F9C", Offset = "0x19EDF9C", Length = "0x24")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000F1C")]
	[Address(RVA = "0x19EF1B8", Offset = "0x19EB1B8", Length = "0x48")]
	public void _0024zbKrHR()
	{
	}

	[Token(Token = "0x6000F1D")]
	[Address(RVA = "0x19EF3CC", Offset = "0x19EB3CC", Length = "0xEC")]
	public void _0024BPZROg(int _1)
	{
	}

	[Token(Token = "0x6000F25")]
	[Address(RVA = "0x19EFA10", Offset = "0x19EBA10", Length = "0xE4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000F26")]
	[Address(RVA = "0x19EFAF4", Offset = "0x19EBAF4", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000F27")]
	[Address(RVA = "0x19EFB74", Offset = "0x19EBB74", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000F28")]
	[Address(RVA = "0x19EFBF4", Offset = "0x19EBBF4", Length = "0x2B0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000F29")]
	[Address(RVA = "0x19F041C", Offset = "0x19EC41C", Length = "0x154")]
	private void _0024dhriqo()
	{
	}

	[Token(Token = "0x6000F2A")]
	[Address(RVA = "0x19F0854", Offset = "0x19EC854", Length = "0x6C")]
	private static long _0024upFznL()
	{
		return 0L;
	}

	[Token(Token = "0x6000F2B")]
	[Address(RVA = "0x19F08C0", Offset = "0x19EC8C0", Length = "0x3D8")]
	private void _0024idRlWa()
	{
	}

	[Token(Token = "0x6000F2C")]
	[Address(RVA = "0x19F0F04", Offset = "0x19ECF04", Length = "0x180")]
	private static bool _0024hAJoxj(string _1, out long _2, out byte[] _3)
	{
		_2 = default;
		_3 = null;
		return false;
	}

	[Token(Token = "0x6000F2D")]
	[Address(RVA = "0x19F1084", Offset = "0x19ED084", Length = "0x178")]
	private bool _0024HBqJFo(string _1, bool _2, out byte[] _3, out float _4)
	{
		_3 = null;
		_4 = default;
		return false;
	}

	[Token(Token = "0x6000F2E")]
	[Address(RVA = "0x19F0570", Offset = "0x19EC570", Length = "0x2E4")]
	private bool _0024bLxmmn()
	{
		return false;
	}

	[Token(Token = "0x6000F2F")]
	[Address(RVA = "0x19F1618", Offset = "0x19ED618", Length = "0x94")]
	private void _0024mMZunV()
	{
	}

	[Token(Token = "0x6000F30")]
	[Address(RVA = "0x19EF8DC", Offset = "0x19EB8DC", Length = "0x108")]
	private string _0024PxpxDo()
	{
		return null;
	}

	[Token(Token = "0x6000F31")]
	[Address(RVA = "0x19F11FC", Offset = "0x19ED1FC", Length = "0xB0")]
	private bool _0024KuFVaG()
	{
		return false;
	}

	[Token(Token = "0x6000F32")]
	[Address(RVA = "0x19F1A78", Offset = "0x19EDA78", Length = "0x188")]
	private void _0024RngQpQ()
	{
	}

	[Token(Token = "0x6000F33")]
	[Address(RVA = "0x19F1D24", Offset = "0x19EDD24", Length = "0x278")]
	private void _0024JTXddx()
	{
	}

	[Token(Token = "0x6000F34")]
	[Address(RVA = "0x19F25DC", Offset = "0x19EE5DC", Length = "0x78")]
	private static int _0024EsQYah(string _1)
	{
		return 0;
	}

	[Token(Token = "0x6000F35")]
	[Address(RVA = "0x19F2654", Offset = "0x19EE654", Length = "0x23C")]
	private void _0024jugtDy(string _1)
	{
	}

	[Token(Token = "0x6000F36")]
	[Address(RVA = "0x19F2890", Offset = "0x19EE890", Length = "0x250")]
	private void _0024ZDoQfO(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000F37")]
	[Address(RVA = "0x19F1FC0", Offset = "0x19EDFC0", Length = "0x61C")]
	private void _0024tnThJF()
	{
	}

	[Token(Token = "0x6000F38")]
	[Address(RVA = "0x19F138C", Offset = "0x19ED38C", Length = "0x28C")]
	private void _0024fDNVtJ(byte[] _1, int _2, int _3, float _4)
	{
	}

	[Token(Token = "0x6000F39")]
	[Address(RVA = "0x19F0C98", Offset = "0x19ECC98", Length = "0x26C")]
	private int _0024ZlFhWa(byte[] _1, int _2)
	{
		return 0;
	}

	[Token(Token = "0x6000F3A")]
	[Address(RVA = "0x19F1C00", Offset = "0x19EDC00", Length = "0x124")]
	private string _0024qJtnpq()
	{
		return null;
	}

	[Token(Token = "0x6000F3C")]
	[Address(RVA = "0x19F2AE8", Offset = "0x19EEAE8", Length = "0x118")]
	private bool _0024itAQbM(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000F3D")]
	[Address(RVA = "0x19F2C00", Offset = "0x19EEC00", Length = "0x44C")]
	private string _0024bDNVTf()
	{
		return null;
	}

	[Token(Token = "0x6000F3E")]
	[Address(RVA = "0x19F304C", Offset = "0x19EF04C", Length = "0x48")]
	private void _0024DIsCus()
	{
	}

	[Token(Token = "0x6000F3F")]
	[Address(RVA = "0x19F3094", Offset = "0x19EF094", Length = "0x54")]
	private void OnApplicationPause(bool _1)
	{
	}

	[Token(Token = "0x6000F40")]
	[Address(RVA = "0x19F16AC", Offset = "0x19ED6AC", Length = "0x3CC")]
	private int _0024TmjqgA()
	{
		return 0;
	}

	[Token(Token = "0x6000F41")]
	[Address(RVA = "0x19F30E8", Offset = "0x19EF0E8", Length = "0x3EC")]
	private bool _0024rktQeL(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000F42")]
	[Address(RVA = "0x19F34D4", Offset = "0x19EF4D4", Length = "0x218")]
	private void _0024YWzDMx()
	{
	}

	[Token(Token = "0x6000F43")]
	[Address(RVA = "0x19F36EC", Offset = "0x19EF6EC", Length = "0x1CC")]
	private int _0024yZMotH()
	{
		return 0;
	}

	[Token(Token = "0x6000F44")]
	[Address(RVA = "0x19F38B8", Offset = "0x19EF8B8", Length = "0x93C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F45")]
	[Address(RVA = "0x19EFEA4", Offset = "0x19EBEA4", Length = "0x14C")]
	private static Vector3[] _0024hvfkkL(Transform[] _1)
	{
		return null;
	}

	[Token(Token = "0x6000F46")]
	[Address(RVA = "0x19F48E8", Offset = "0x19F08E8", Length = "0x280")]
	private void _0024MhBRPw()
	{
	}

	[Token(Token = "0x6000F47")]
	[Address(RVA = "0x19EFFF0", Offset = "0x19EBFF0", Length = "0x1F8")]
	private void _0024nHgUnV(float _1)
	{
	}

	[Token(Token = "0x6000F48")]
	[Address(RVA = "0x19F5868", Offset = "0x19F1868", Length = "0x100")]
	private static void _0024ANKSqy(Transform _1, Vector3 _2, bool _3)
	{
	}

	[Token(Token = "0x6000F49")]
	[Address(RVA = "0x19F5968", Offset = "0x19F1968", Length = "0x3C")]
	public void _0024JCzyqZ()
	{
	}

	[Token(Token = "0x6000F4A")]
	[Address(RVA = "0x19F41F4", Offset = "0x19F01F4", Length = "0x8")]
	private bool _0024aCMcfs()
	{
		return false;
	}

	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0x19F44FC", Offset = "0x19F04FC", Length = "0x1A8")]
	private void _0024RzcIJQ()
	{
	}

	[Token(Token = "0x6000F4C")]
	[Address(RVA = "0x19F59A4", Offset = "0x19F19A4", Length = "0x78")]
	private bool _0024QpFSdb(Player _1)
	{
		return false;
	}

	[Token(Token = "0x6000F4D")]
	[Address(RVA = "0x19F46A4", Offset = "0x19F06A4", Length = "0x244")]
	private void _0024JexSWA()
	{
	}

	[Token(Token = "0x6000F4E")]
	[Address(RVA = "0x19F41FC", Offset = "0x19F01FC", Length = "0x300")]
	private void _0024wDcDzG()
	{
	}

	[Token(Token = "0x6000F4F")]
	[Address(RVA = "0x19F5E78", Offset = "0x19F1E78", Length = "0x58")]
	private void _0024RcOtJH(int _1)
	{
	}

	[Token(Token = "0x6000F50")]
	[Address(RVA = "0x19F5D00", Offset = "0x19F1D00", Length = "0x178")]
	private void _0024OCgxMQ(int _1)
	{
	}

	[Token(Token = "0x6000F51")]
	[Address(RVA = "0x19EF200", Offset = "0x19EB200", Length = "0x1CC")]
	private void _0024HSScGz(bool _1)
	{
	}

	[Token(Token = "0x6000F52")]
	[Address(RVA = "0x19F12AC", Offset = "0x19ED2AC", Length = "0xE0")]
	private static bool _0024avArnZ()
	{
		return false;
	}

	[Token(Token = "0x6000F53")]
	[Address(RVA = "0x19F5ED0", Offset = "0x19F1ED0", Length = "0xD9C")]
	public void _0024VDiVqQ(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000F54")]
	[Address(RVA = "0x19F6C6C", Offset = "0x19F2C6C", Length = "0xB4")]
	private bool _0024cIbxMy(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000F55")]
	[Address(RVA = "0x19F6D20", Offset = "0x19F2D20", Length = "0xFC")]
	private bool _0024cHUrPk(string _1, byte[] _2, int _3)
	{
		return false;
	}

	[Token(Token = "0x6000F56")]
	[Address(RVA = "0x19F6E1C", Offset = "0x19F2E1C", Length = "0x98")]
	private bool _0024hFPFbW(byte[] _1)
	{
		return false;
	}

	[Token(Token = "0x6000F57")]
	[Address(RVA = "0x19F6EB4", Offset = "0x19F2EB4", Length = "0x130")]
	public bool _0024NUSUFs(out Vector3 _1, out float _2)
	{
		_1 = default;
		_2 = default;
		return false;
	}

	[Token(Token = "0x6000F58")]
	[Address(RVA = "0x19EF4B8", Offset = "0x19EB4B8", Length = "0x33C")]
	private void _0024mtDWfz(int _1, int _2, float _3)
	{
	}

	[Token(Token = "0x6000F59")]
	[Address(RVA = "0x19F01E8", Offset = "0x19EC1E8", Length = "0x234")]
	private void _0024rdYIDz()
	{
	}

	[Token(Token = "0x6000F5A")]
	[Address(RVA = "0x19F5A1C", Offset = "0x19F1A1C", Length = "0x2E4")]
	public void _0024CyNfqD()
	{
	}

	[Token(Token = "0x6000F5B")]
	[Address(RVA = "0x19F705C", Offset = "0x19F305C", Length = "0xC")]
	public void _0024vAlZEt()
	{
	}

	[Token(Token = "0x6000F5C")]
	[Address(RVA = "0x19F6FEC", Offset = "0x19F2FEC", Length = "0x70")]
	private void _0024fpBKjZ()
	{
	}

	[Token(Token = "0x6000F5D")]
	[Address(RVA = "0x19F7068", Offset = "0x19F3068", Length = "0x2D8")]
	public string _0024IlSeGu(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000F5E")]
	[Address(RVA = "0x19F7340", Offset = "0x19F3340", Length = "0x2EC")]
	public string _0024DMCVaP()
	{
		return null;
	}

	[Token(Token = "0x6000F5F")]
	[Address(RVA = "0x19F762C", Offset = "0x19F362C", Length = "0x12C")]
	private static string _0024tGzwAa(float _1)
	{
		return null;
	}

	[Token(Token = "0x6000F60")]
	[Address(RVA = "0x19F7758", Offset = "0x19F3758", Length = "0xBC")]
	private void _0024ZMXQXR(TextMeshPro _1, string _2)
	{
	}

	[Token(Token = "0x6000F61")]
	[Address(RVA = "0x19F4B68", Offset = "0x19F0B68", Length = "0xD00")]
	private void _0024qsHfye()
	{
	}

	[Token(Token = "0x6000F62")]
	[Address(RVA = "0x19F7814", Offset = "0x19F3814", Length = "0x270")]
	public MapVote()
	{
	}
}
