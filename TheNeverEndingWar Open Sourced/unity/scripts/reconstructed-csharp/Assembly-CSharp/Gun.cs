using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Token(Token = "0x2000199")]
public class Gun : MonoBehaviour
{
	[Token(Token = "0x4001026")]
	[FieldOffset(Offset = "0x20")]
	public int typeIndex;

	[Token(Token = "0x4001027")]
	[FieldOffset(Offset = "0x28")]
	public string title;

	[Token(Token = "0x4001028")]
	[FieldOffset(Offset = "0x30")]
	public GunAction action;

	[Token(Token = "0x4001029")]
	[FieldOffset(Offset = "0x34")]
	public GunFeed feed;

	[Token(Token = "0x400102A")]
	[FieldOffset(Offset = "0x38")]
	public int capacity;

	[Token(Token = "0x400102B")]
	[FieldOffset(Offset = "0x3C")]
	public float fireRate;

	[Token(Token = "0x400102C")]
	[FieldOffset(Offset = "0x40")]
	public float rideAssist;

	[Token(Token = "0x400102D")]
	[FieldOffset(Offset = "0x44")]
	public float damage;

	[Token(Token = "0x400102E")]
	[FieldOffset(Offset = "0x48")]
	public int pellets;

	[Token(Token = "0x400102F")]
	[FieldOffset(Offset = "0x4C")]
	public float spread;

	[Token(Token = "0x4001030")]
	[FieldOffset(Offset = "0x50")]
	public float range;

	[Token(Token = "0x4001031")]
	[FieldOffset(Offset = "0x54")]
	public float kickBack;

	[Token(Token = "0x4001032")]
	[FieldOffset(Offset = "0x58")]
	public float kickUp;

	[Token(Token = "0x4001033")]
	[FieldOffset(Offset = "0x5C")]
	public float push;

	[Token(Token = "0x4001034")]
	[FieldOffset(Offset = "0x60")]
	public int soundKind;

	[Range(0f, 2f)]
	[Token(Token = "0x4001035")]
	[FieldOffset(Offset = "0x64")]
	public float volume;

	[Token(Token = "0x4001036")]
	[FieldOffset(Offset = "0x68")]
	public float flashSize;

	[Token(Token = "0x4001037")]
	[FieldOffset(Offset = "0x6C")]
	public float casingSize;

	[Token(Token = "0x4001038")]
	[FieldOffset(Offset = "0x70")]
	public float rackTravel;

	[Token(Token = "0x4001039")]
	[FieldOffset(Offset = "0x74")]
	public bool rackSprings;

	[Token(Token = "0x400103A")]
	[FieldOffset(Offset = "0x75")]
	public bool slideLocks;

	[Token(Token = "0x400103B")]
	[FieldOffset(Offset = "0x76")]
	public bool blowback;

	[Token(Token = "0x400103C")]
	[FieldOffset(Offset = "0x77")]
	public bool slideMag;

	[Token(Token = "0x400103D")]
	[FieldOffset(Offset = "0x78")]
	public bool rocket;

	[Token(Token = "0x400103E")]
	[FieldOffset(Offset = "0x79")]
	public bool drone;

	[Token(Token = "0x400103F")]
	[FieldOffset(Offset = "0x7A")]
	public bool twoHanded;

	[Token(Token = "0x4001040")]
	[FieldOffset(Offset = "0x7C")]
	public Vector3 handTurn;

	[Token(Token = "0x4001041")]
	[FieldOffset(Offset = "0x88")]
	public Vector3 handSpot;

	[Token(Token = "0x4001042")]
	[FieldOffset(Offset = "0x94")]
	public bool quiet;

	[Token(Token = "0x4001043")]
	[FieldOffset(Offset = "0x98")]
	public float quietRange;

	[Token(Token = "0x4001044")]
	[FieldOffset(Offset = "0x9C")]
	public Vector3 magDirection;

	[Token(Token = "0x4001045")]
	[FieldOffset(Offset = "0xA8")]
	public float magTravelOverride;

	[Token(Token = "0x4001046")]
	[FieldOffset(Offset = "0xAC")]
	public float magEase;

	[Token(Token = "0x4001047")]
	[FieldOffset(Offset = "0xB0")]
	public float magRock;

	[Token(Token = "0x4001048")]
	[FieldOffset(Offset = "0xB4")]
	public Vector3 magHinge;

	[Token(Token = "0x4001049")]
	[FieldOffset(Offset = "0xC0")]
	public AudioClip slideLoop;

	[Token(Token = "0x400104A")]
	[FieldOffset(Offset = "0xC8")]
	public float mechPitch;

	[Token(Token = "0x400104B")]
	public const int _0024bAuTMd = 2;

	[Token(Token = "0x400104C")]
	public static int _0024ndaRfH;

	[Token(Token = "0x400104D")]
	[FieldOffset(Offset = "0xCC")]
	public float slideVolume;

	[Token(Token = "0x400104E")]
	[FieldOffset(Offset = "0xD0")]
	public AudioClip shotClip;

	[Token(Token = "0x400104F")]
	[FieldOffset(Offset = "0xD8")]
	public float shotPitch;

	[Token(Token = "0x4001050")]
	[FieldOffset(Offset = "0xDC")]
	public float pressMemory;

	[Token(Token = "0x4001051")]
	[FieldOffset(Offset = "0xE0")]
	public Transform model;

	[Token(Token = "0x4001052")]
	[FieldOffset(Offset = "0xE8")]
	public Transform magazine;

	[Token(Token = "0x4001053")]
	[FieldOffset(Offset = "0xF0")]
	public Transform movingPart;

	[Token(Token = "0x4001054")]
	[FieldOffset(Offset = "0xF8")]
	public Transform muzzle;

	[Token(Token = "0x4001055")]
	[FieldOffset(Offset = "0x100")]
	public Transform magwell;

	[Token(Token = "0x4001056")]
	[FieldOffset(Offset = "0x108")]
	public Transform foregrip;

	[Token(Token = "0x4001057")]
	[FieldOffset(Offset = "0x110")]
	public Transform can;

	[Token(Token = "0x4001058")]
	[FieldOffset(Offset = "0x118")]
	public AudioClip canClip;

	[Token(Token = "0x4001059")]
	[FieldOffset(Offset = "0x120")]
	public float canVolume;

	[Token(Token = "0x400105A")]
	[FieldOffset(Offset = "0x124")]
	public float canLength;

	[Token(Token = "0x400105B")]
	[FieldOffset(Offset = "0x128")]
	public float canRange;

	[Token(Token = "0x400105C")]
	[FieldOffset(Offset = "0x130")]
	public GameObject topRounds;

	[Token(Token = "0x400105D")]
	[FieldOffset(Offset = "0x138")]
	public Transform sight;

	[Token(Token = "0x400105E")]
	[FieldOffset(Offset = "0x140")]
	public Transform[] irons;

	[Token(Token = "0x400105F")]
	[FieldOffset(Offset = "0x148")]
	public Transform rack;

	[Token(Token = "0x4001060")]
	[FieldOffset(Offset = "0x150")]
	public Transform eject;

	[Token(Token = "0x4001061")]
	[FieldOffset(Offset = "0x158")]
	public Transform trigger;

	[Token(Token = "0x4001062")]
	[FieldOffset(Offset = "0x160")]
	public Transform hammer;

	[Token(Token = "0x4001063")]
	[FieldOffset(Offset = "0x168")]
	public Transform handle;

	[Token(Token = "0x4001064")]
	[FieldOffset(Offset = "0x170")]
	public float handleTurn;

	[Token(Token = "0x4001065")]
	[FieldOffset(Offset = "0x174")]
	public bool uprightGrip;

	[Token(Token = "0x4001066")]
	[FieldOffset(Offset = "0x178")]
	public float triggerAngle;

	[Token(Token = "0x4001067")]
	[FieldOffset(Offset = "0x17C")]
	public float hammerAngle;

	[Token(Token = "0x4001068")]
	[FieldOffset(Offset = "0x180")]
	public Mesh fullMagMesh;

	[Token(Token = "0x4001069")]
	[FieldOffset(Offset = "0x188")]
	public Transform breakPart;

	[Token(Token = "0x400106A")]
	[FieldOffset(Offset = "0x190")]
	public float breakAngle;

	[Token(Token = "0x400106B")]
	[FieldOffset(Offset = "0x198")]
	public Transform[] breechShells;

	[Token(Token = "0x400106C")]
	[FieldOffset(Offset = "0x1A0")]
	public GunShape shape;

	[Token(Token = "0x400106D")]
	[FieldOffset(Offset = "0x1A8")]
	public Mesh emptyMagMesh;

	[Token(Token = "0x400106E")]
	[FieldOffset(Offset = "0x1B0")]
	public float boltTurn;

	[Token(Token = "0x400106F")]
	[FieldOffset(Offset = "0x1B4")]
	public bool belted;

	[Token(Token = "0x4001070")]
	[FieldOffset(Offset = "0x1B8")]
	public Transform cover;

	[Token(Token = "0x4001071")]
	[FieldOffset(Offset = "0x1C0")]
	public Transform coverGrip;

	[Token(Token = "0x4001072")]
	[FieldOffset(Offset = "0x1C8")]
	public Transform beltPart;

	[Token(Token = "0x4001073")]
	[FieldOffset(Offset = "0x1D0")]
	public Transform tray;

	[Token(Token = "0x4001074")]
	[FieldOffset(Offset = "0x1D8")]
	public float coverAngle;

	[Token(Token = "0x4001075")]
	[FieldOffset(Offset = "0x1DC")]
	public Vector3 beltHang;

	[Token(Token = "0x4001076")]
	[FieldOffset(Offset = "0x1E8")]
	public float beltHangTurn;

	[Token(Token = "0x4001077")]
	[FieldOffset(Offset = "0x1F0")]
	public BeltChain chain;

	[Token(Token = "0x4001078")]
	[FieldOffset(Offset = "0x1F8")]
	public int rounds;

	[Token(Token = "0x4001079")]
	[FieldOffset(Offset = "0x1FC")]
	public int chamber;

	[Token(Token = "0x400107A")]
	[FieldOffset(Offset = "0x200")]
	public bool hasMag;

	[Token(Token = "0x400107B")]
	[FieldOffset(Offset = "0x201")]
	public bool cylinderOpen;

	[CompilerGenerated]
	[Token(Token = "0x400107C")]
	[FieldOffset(Offset = "0x204")]
	private int _0024QSylLy;

	[CompilerGenerated]
	[Token(Token = "0x400107D")]
	[FieldOffset(Offset = "0x208")]
	private string _0024CsvEfN;

	[CompilerGenerated]
	[Token(Token = "0x400107E")]
	[FieldOffset(Offset = "0x210")]
	private string _0024UfrxeY;

	[CompilerGenerated]
	[Token(Token = "0x400107F")]
	[FieldOffset(Offset = "0x218")]
	private bool _0024CDvhrV;

	[CompilerGenerated]
	[Token(Token = "0x4001080")]
	[FieldOffset(Offset = "0x219")]
	private bool _0024PjesxR;

	[CompilerGenerated]
	[Token(Token = "0x4001081")]
	[FieldOffset(Offset = "0x21C")]
	private float _0024IiLNMd;

	[CompilerGenerated]
	[Token(Token = "0x4001082")]
	[FieldOffset(Offset = "0x220")]
	private bool _0024LvIKCD;

	[CompilerGenerated]
	[Token(Token = "0x4001083")]
	[FieldOffset(Offset = "0x221")]
	private bool _0024VCytiI;

	[CompilerGenerated]
	[Token(Token = "0x4001084")]
	[FieldOffset(Offset = "0x224")]
	private float _0024NbyHUU;

	[CompilerGenerated]
	[Token(Token = "0x4001085")]
	[FieldOffset(Offset = "0x228")]
	private float _0024Ywsolz;

	[CompilerGenerated]
	[Token(Token = "0x4001086")]
	[FieldOffset(Offset = "0x22C")]
	private bool _0024plpFXp;

	[CompilerGenerated]
	[Token(Token = "0x4001087")]
	[FieldOffset(Offset = "0x22D")]
	private bool _0024VRPWtZ;

	[CompilerGenerated]
	[Token(Token = "0x4001088")]
	[FieldOffset(Offset = "0x230")]
	private int _0024YigsTH;

	[CompilerGenerated]
	[Token(Token = "0x4001089")]
	[FieldOffset(Offset = "0x234")]
	private int _0024geXtMp;

	[CompilerGenerated]
	[Token(Token = "0x400108A")]
	[FieldOffset(Offset = "0x238")]
	private float _0024HVLGBM;

	[CompilerGenerated]
	[Token(Token = "0x400108B")]
	[FieldOffset(Offset = "0x23C")]
	private int _0024mdCtwW;

	[CompilerGenerated]
	[Token(Token = "0x400108C")]
	[FieldOffset(Offset = "0x240")]
	private float _0024slufuB;

	[CompilerGenerated]
	[Token(Token = "0x400108D")]
	[FieldOffset(Offset = "0x244")]
	private Vector3 _0024QkbFhm;

	[CompilerGenerated]
	[Token(Token = "0x400108E")]
	[FieldOffset(Offset = "0x250")]
	private Vector3 _0024QnZcjf;

	[CompilerGenerated]
	[Token(Token = "0x400108F")]
	[FieldOffset(Offset = "0x25C")]
	private Vector3 _0024RXbkyK;

	[CompilerGenerated]
	[Token(Token = "0x4001090")]
	[FieldOffset(Offset = "0x268")]
	private Vector3 _0024YvURdQ;

	[CompilerGenerated]
	[Token(Token = "0x4001091")]
	[FieldOffset(Offset = "0x274")]
	private Vector3 _0024zbKrHR;

	[CompilerGenerated]
	[Token(Token = "0x4001092")]
	[FieldOffset(Offset = "0x280")]
	private Vector3 _0024BPZROg;

	[CompilerGenerated]
	[Token(Token = "0x4001093")]
	[FieldOffset(Offset = "0x28C")]
	private Vector2 _0024bmAOxA;

	[CompilerGenerated]
	[Token(Token = "0x4001094")]
	[FieldOffset(Offset = "0x294")]
	private Vector2 _0024tpHAoV;

	[CompilerGenerated]
	[Token(Token = "0x4001095")]
	[FieldOffset(Offset = "0x29C")]
	private Vector2 _0024bdAeNs;

	[CompilerGenerated]
	[Token(Token = "0x4001096")]
	[FieldOffset(Offset = "0x2A4")]
	private Vector3 _0024dajmbN;

	[CompilerGenerated]
	[Token(Token = "0x4001097")]
	[FieldOffset(Offset = "0x2B0")]
	private Rigidbody _0024iVIMjA;

	[CompilerGenerated]
	[Token(Token = "0x4001098")]
	[FieldOffset(Offset = "0x2B8")]
	private bool _0024CqJcLL;

	[Token(Token = "0x4001099")]
	[FieldOffset(Offset = "0x2B9")]
	private bool _0024fUyTjw;

	[CompilerGenerated]
	[Token(Token = "0x400109A")]
	[FieldOffset(Offset = "0x2BA")]
	private bool _0024dhriqo;

	[CompilerGenerated]
	[Token(Token = "0x400109B")]
	[FieldOffset(Offset = "0x2BB")]
	private bool _0024upFznL;

	[CompilerGenerated]
	[Token(Token = "0x400109C")]
	[FieldOffset(Offset = "0x2BC")]
	private float _0024idRlWa;

	[Token(Token = "0x400109D")]
	[FieldOffset(Offset = "0x2C0")]
	private Vector3 _0024hAJoxj;

	[Token(Token = "0x400109E")]
	[FieldOffset(Offset = "0x2CC")]
	private Vector3 _0024HBqJFo;

	[Token(Token = "0x400109F")]
	[FieldOffset(Offset = "0x2D8")]
	private float _0024bLxmmn;

	[Token(Token = "0x40010A0")]
	[FieldOffset(Offset = "0x2DC")]
	private Vector3 _0024mMZunV;

	[Token(Token = "0x40010A1")]
	[FieldOffset(Offset = "0x2E8")]
	private Vector3 _0024PxpxDo;

	[Token(Token = "0x40010A2")]
	[FieldOffset(Offset = "0x2F4")]
	private Quaternion _0024KuFVaG;

	[Token(Token = "0x40010A3")]
	[FieldOffset(Offset = "0x304")]
	private float _0024RngQpQ;

	[Token(Token = "0x40010A4")]
	[FieldOffset(Offset = "0x308")]
	private float _0024JTXddx;

	[Token(Token = "0x40010A5")]
	[FieldOffset(Offset = "0x30C")]
	private float _0024EsQYah;

	[Token(Token = "0x40010A6")]
	public static AudioClip _0024jugtDy;

	[Token(Token = "0x40010A7")]
	[FieldOffset(Offset = "0x310")]
	private bool _0024ZDoQfO;

	[Token(Token = "0x40010A8")]
	[FieldOffset(Offset = "0x314")]
	private float _0024tnThJF;

	[Token(Token = "0x40010A9")]
	[FieldOffset(Offset = "0x318")]
	private int _0024fDNVtJ;

	[Token(Token = "0x40010AA")]
	[FieldOffset(Offset = "0x31C")]
	private float _0024ZlFhWa;

	[Token(Token = "0x40010AB")]
	[FieldOffset(Offset = "0x320")]
	private float _0024qJtnpq;

	[Token(Token = "0x40010AC")]
	[FieldOffset(Offset = "0x324")]
	private float _0024iPWTLf;

	[Token(Token = "0x40010AD")]
	[FieldOffset(Offset = "0x328")]
	private AudioSource _0024itAQbM;

	[Token(Token = "0x40010AE")]
	[FieldOffset(Offset = "0x330")]
	private AudioSource[] _0024bDNVTf;

	[Token(Token = "0x40010AF")]
	[FieldOffset(Offset = "0x338")]
	private int _0024DIsCus;

	[Token(Token = "0x40010B0")]
	[FieldOffset(Offset = "0x33C")]
	private float _0024TmjqgA;

	[Token(Token = "0x40010B1")]
	[FieldOffset(Offset = "0x340")]
	private float _0024rktQeL;

	[Token(Token = "0x40010B2")]
	[FieldOffset(Offset = "0x348")]
	private Collider[] _0024YWzDMx;

	[Token(Token = "0x40010B3")]
	[FieldOffset(Offset = "0x350")]
	private AudioSource _0024yZMotH;

	[Token(Token = "0x40010B4")]
	[FieldOffset(Offset = "0x358")]
	private AudioSource _0024hvfkkL;

	[Token(Token = "0x40010B5")]
	[FieldOffset(Offset = "0x360")]
	private float _0024MhBRPw;

	[Token(Token = "0x40010B6")]
	[FieldOffset(Offset = "0x364")]
	private Quaternion _0024nHgUnV;

	[Token(Token = "0x40010B7")]
	[FieldOffset(Offset = "0x374")]
	private Quaternion _0024ANKSqy;

	[Token(Token = "0x40010B8")]
	[FieldOffset(Offset = "0x384")]
	private Vector3 _0024JCzyqZ;

	[Token(Token = "0x40010B9")]
	[FieldOffset(Offset = "0x390")]
	private Quaternion _0024aCMcfs;

	[Token(Token = "0x40010BA")]
	[FieldOffset(Offset = "0x3A0")]
	private float _0024RzcIJQ;

	[Token(Token = "0x40010BB")]
	[FieldOffset(Offset = "0x3A4")]
	private float _0024QpFSdb;

	[Token(Token = "0x40010BC")]
	[FieldOffset(Offset = "0x3A8")]
	private bool _0024JexSWA;

	[Token(Token = "0x40010BD")]
	[FieldOffset(Offset = "0x3B0")]
	private MeshFilter _0024wDcDzG;

	[Token(Token = "0x40010BE")]
	[FieldOffset(Offset = "0x3B8")]
	private Quaternion _0024RcOtJH;

	[Token(Token = "0x40010BF")]
	[FieldOffset(Offset = "0x3C8")]
	private Quaternion _0024OCgxMQ;

	[Token(Token = "0x40010C0")]
	[FieldOffset(Offset = "0x3D8")]
	private Quaternion _0024HSScGz;

	[Token(Token = "0x40010C1")]
	[FieldOffset(Offset = "0x3E8")]
	private Vector3 _0024avArnZ;

	[Token(Token = "0x40010C2")]
	[FieldOffset(Offset = "0x3F4")]
	private Quaternion _0024VDiVqQ;

	[Token(Token = "0x40010C3")]
	[FieldOffset(Offset = "0x404")]
	private float _0024cIbxMy;

	[Token(Token = "0x40010C4")]
	[FieldOffset(Offset = "0x408")]
	private Vector3 _0024cHUrPk;

	[Token(Token = "0x40010C5")]
	[FieldOffset(Offset = "0x414")]
	private Vector3 _0024hFPFbW;

	[Token(Token = "0x40010C6")]
	[FieldOffset(Offset = "0x420")]
	private int _0024NUSUFs;

	[Token(Token = "0x40010C7")]
	[FieldOffset(Offset = "0x424")]
	private Vector3 _0024mtDWfz;

	[Token(Token = "0x40010C8")]
	[FieldOffset(Offset = "0x430")]
	private float _0024rdYIDz;

	[Token(Token = "0x40010C9")]
	[FieldOffset(Offset = "0x434")]
	private bool _0024CyNfqD;

	[Token(Token = "0x40010CA")]
	[FieldOffset(Offset = "0x438")]
	private float _0024vAlZEt;

	[Token(Token = "0x40010CB")]
	[FieldOffset(Offset = "0x43C")]
	private float _0024fpBKjZ;

	[Token(Token = "0x40010CC")]
	[FieldOffset(Offset = "0x440")]
	private Vector3 _0024IlSeGu;

	[Token(Token = "0x40010CD")]
	[FieldOffset(Offset = "0x44C")]
	private Quaternion _0024DMCVaP;

	[Token(Token = "0x40010CE")]
	[FieldOffset(Offset = "0x45C")]
	private int _0024tGzwAa;

	[Token(Token = "0x40010CF")]
	[FieldOffset(Offset = "0x460")]
	private bool _0024ZMXQXR;

	[Token(Token = "0x40010D0")]
	[FieldOffset(Offset = "0x464")]
	private float _0024qsHfye;

	[Token(Token = "0x40010D1")]
	[FieldOffset(Offset = "0x468")]
	private Vector3 _0024xmoQpS;

	[Token(Token = "0x40010D2")]
	[FieldOffset(Offset = "0x474")]
	private bool _0024TMCnlJ;

	[Token(Token = "0x40010D3")]
	[FieldOffset(Offset = "0x478")]
	private float _0024TDDdev;

	[Token(Token = "0x40010D4")]
	[FieldOffset(Offset = "0x47C")]
	private bool _0024lavlVX;

	[Token(Token = "0x40010D5")]
	[FieldOffset(Offset = "0x480")]
	private Renderer[] _0024SaqyTx;

	[Token(Token = "0x40010D6")]
	[FieldOffset(Offset = "0x488")]
	private bool _0024POjTQl;

	[Token(Token = "0x40010D7")]
	private static readonly List<Vector3> _0024PpfJHn;

	[Token(Token = "0x40010D8")]
	private static readonly List<WarNet._0024MNrMsc> _0024EIDxff;

	[Token(Token = "0x170001A2")]
	public int _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CEF")]
		[Address(RVA = "0x19AFB8C", Offset = "0x19ABB8C", Length = "0x8")]
		get
		{
			return _0024QSylLy;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF0")]
		[Address(RVA = "0x19AFB94", Offset = "0x19ABB94", Length = "0x8")]
		set
		{
			_0024QSylLy = value;
		}
	}

	[Token(Token = "0x170001A3")]
	public string _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CF1")]
		[Address(RVA = "0x19AFB9C", Offset = "0x19ABB9C", Length = "0x8")]
		get
		{
			return _0024CsvEfN;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF2")]
		[Address(RVA = "0x19AFBA4", Offset = "0x19ABBA4", Length = "0x10")]
		set
		{
			object obj = this + 520;
			_0024CsvEfN = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001A4")]
	public string _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CF3")]
		[Address(RVA = "0x19AFBB4", Offset = "0x19ABBB4", Length = "0x8")]
		get
		{
			return _0024UfrxeY;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF4")]
		[Address(RVA = "0x19AFBBC", Offset = "0x19ABBBC", Length = "0x10")]
		set
		{
			object obj = this + 528;
			_0024UfrxeY = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001A5")]
	public bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CF5")]
		[Address(RVA = "0x19AFBCC", Offset = "0x19ABBCC", Length = "0x8")]
		get
		{
			return _0024CDvhrV;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF6")]
		[Address(RVA = "0x19AFBD4", Offset = "0x19ABBD4", Length = "0x8")]
		set
		{
			_0024CDvhrV = value;
		}
	}

	[Token(Token = "0x170001A6")]
	public bool _0024RDPaOs
	{
		[Token(Token = "0x6000CF7")]
		[Address(RVA = "0x19AFBDC", Offset = "0x19ABBDC", Length = "0x28")]
		get
		{
			if ((int)(_0024YigsTH & 0x80000000L) == 0 || _0024CsvEfN != null)
			{
				return true;
			}
			bool flag = !_0024PjesxR;
			return !flag;
		}
	}

	[Token(Token = "0x170001A7")]
	public bool _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CF8")]
		[Address(RVA = "0x19AFC14", Offset = "0x19ABC14", Length = "0x8")]
		get
		{
			return _0024PjesxR;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF9")]
		[Address(RVA = "0x19AFC1C", Offset = "0x19ABC1C", Length = "0x8")]
		set
		{
			_0024PjesxR = value;
		}
	}

	[Token(Token = "0x170001A8")]
	public float _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CFA")]
		[Address(RVA = "0x19AFC24", Offset = "0x19ABC24", Length = "0x8")]
		get
		{
			return _0024IiLNMd;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CFB")]
		[Address(RVA = "0x19AFC2C", Offset = "0x19ABC2C", Length = "0x8")]
		private set
		{
			_0024IiLNMd = value;
		}
	}

	[Token(Token = "0x170001A9")]
	public bool _0024OrCBuW
	{
		[Token(Token = "0x6000CFC")]
		[Address(RVA = "0x19AFC34", Offset = "0x19ABC34", Length = "0x20")]
		get
		{
			if (~(_0024CyNfqD ? 1u : 0u) == 0)
			{
				return true;
			}
			bool flag = !_0024ZMXQXR;
			return !flag;
		}
	}

	[Token(Token = "0x170001AA")]
	public bool _0024IVYkWz
	{
		[Token(Token = "0x6000CFD")]
		[Address(RVA = "0x19AFC54", Offset = "0x19ABC54", Length = "0x8")]
		get
		{
			return _0024CyNfqD;
		}
	}

	[Token(Token = "0x170001AB")]
	public float _0024qpRVuG
	{
		[Token(Token = "0x6000CFE")]
		[Address(RVA = "0x19AFC5C", Offset = "0x19ABC5C", Length = "0x8")]
		get
		{
			return _0024rdYIDz;
		}
	}

	[Token(Token = "0x170001AC")]
	public int _0024eBNpgR
	{
		[Token(Token = "0x6000CFF")]
		[Address(RVA = "0x19AFC64", Offset = "0x19ABC64", Length = "0x50")]
		get
		{
			bool flag = _0024VCytiI;
			if (~(_0024VCytiI ? 1u : 0u) == 0)
			{
				flag = ((!((double)_0024NbyHUU < 1.0)) ? true : false);
			}
			bool flag2 = !_0024CqJcLL;
			object obj = !flag2;
			bool flag3 = !cylinderOpen;
			object obj2 = !flag3;
			object obj3 = hasMag | obj2;
			object obj4 = obj3 | obj;
			object obj5 = obj4 | flag;
			return (obj5 | _0024LvIKCD) ? 1 : 0;
		}
	}

	[Token(Token = "0x170001AD")]
	public bool _0024vnTxuA
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D00")]
		[Address(RVA = "0x19AFCD8", Offset = "0x19ABCD8", Length = "0x8")]
		get
		{
			return _0024LvIKCD;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D01")]
		[Address(RVA = "0x19AFCE0", Offset = "0x19ABCE0", Length = "0x8")]
		private set
		{
			_0024LvIKCD = value;
		}
	}

	[Token(Token = "0x170001AE")]
	public bool _0024lcpame
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D02")]
		[Address(RVA = "0x19AFCE8", Offset = "0x19ABCE8", Length = "0x8")]
		get
		{
			return _0024VCytiI;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x19AFCF0", Offset = "0x19ABCF0", Length = "0x8")]
		private set
		{
			_0024VCytiI = value;
		}
	}

	[Token(Token = "0x170001AF")]
	public float _0024FWzkhM
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D04")]
		[Address(RVA = "0x19AFCF8", Offset = "0x19ABCF8", Length = "0x8")]
		get
		{
			return _0024NbyHUU;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x19AFD00", Offset = "0x19ABD00", Length = "0x8")]
		private set
		{
			_0024NbyHUU = value;
		}
	}

	[Token(Token = "0x170001B0")]
	public bool _0024rmOuMZ
	{
		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x19AFCB4", Offset = "0x19ABCB4", Length = "0x24")]
		get
		{
			if (~(_0024VCytiI ? 1u : 0u) == 0)
			{
				float num = _0024NbyHUU - 1f;
				bool flag = num < 0f;
				object obj = (double)_0024NbyHUU ^ 1.0;
				object obj2 = _0024NbyHUU ^ num;
				object obj3 = obj & obj2;
				bool flag2 = (nint)obj3 < 0;
				return flag == flag2;
			}
			return false;
		}
	}

	[Token(Token = "0x170001B1")]
	public float _0024nlBMfZ
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D07")]
		[Address(RVA = "0x19AFD08", Offset = "0x19ABD08", Length = "0x8")]
		get
		{
			return _0024Ywsolz;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D08")]
		[Address(RVA = "0x19AFD10", Offset = "0x19ABD10", Length = "0x8")]
		private set
		{
			_0024Ywsolz = value;
		}
	}

	[Token(Token = "0x170001B2")]
	public bool _0024dYERMN
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D09")]
		[Address(RVA = "0x19AFD18", Offset = "0x19ABD18", Length = "0x8")]
		get
		{
			return _0024plpFXp;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D0A")]
		[Address(RVA = "0x19AFD20", Offset = "0x19ABD20", Length = "0x8")]
		private set
		{
			_0024plpFXp = value;
		}
	}

	[Token(Token = "0x170001B3")]
	public bool _0024nYEpEC
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D0B")]
		[Address(RVA = "0x19AFD28", Offset = "0x19ABD28", Length = "0x8")]
		get
		{
			return _0024VRPWtZ;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D0C")]
		[Address(RVA = "0x19AFD30", Offset = "0x19ABD30", Length = "0x8")]
		set
		{
			_0024VRPWtZ = value;
		}
	}

	[Token(Token = "0x170001B4")]
	public int _0024COwAOF
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D0D")]
		[Address(RVA = "0x19AFD38", Offset = "0x19ABD38", Length = "0x8")]
		get
		{
			return _0024YigsTH;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0x19AFD40", Offset = "0x19ABD40", Length = "0x8")]
		set
		{
			_0024YigsTH = value;
		}
	}

	[Token(Token = "0x170001B5")]
	public int _0024JUAOow
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D0F")]
		[Address(RVA = "0x19AFD48", Offset = "0x19ABD48", Length = "0x8")]
		get
		{
			return _0024geXtMp;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0x19AFD50", Offset = "0x19ABD50", Length = "0x8")]
		set
		{
			_0024geXtMp = value;
		}
	}

	[Token(Token = "0x170001B6")]
	public bool _0024BJlIFZ
	{
		[Token(Token = "0x6000D11")]
		[Address(RVA = "0x19AFC04", Offset = "0x19ABC04", Length = "0x10")]
		get
		{
			int num = ~_0024YigsTH;
			return (byte)(num >> 31) != 0;
		}
	}

	[Token(Token = "0x170001B7")]
	public float _0024jOehAC
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D12")]
		[Address(RVA = "0x19AFD58", Offset = "0x19ABD58", Length = "0x8")]
		get
		{
			return _0024HVLGBM;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D13")]
		[Address(RVA = "0x19AFD60", Offset = "0x19ABD60", Length = "0x8")]
		set
		{
			_0024HVLGBM = value;
		}
	}

	[Token(Token = "0x170001B8")]
	public int _0024PrXNTc
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D14")]
		[Address(RVA = "0x19AFD68", Offset = "0x19ABD68", Length = "0x8")]
		get
		{
			return _0024mdCtwW;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D15")]
		[Address(RVA = "0x19AFD70", Offset = "0x19ABD70", Length = "0x8")]
		private set
		{
			_0024mdCtwW = value;
		}
	}

	[Token(Token = "0x170001B9")]
	public float _0024GIXhmU
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D16")]
		[Address(RVA = "0x19AFD78", Offset = "0x19ABD78", Length = "0x8")]
		get
		{
			return _0024slufuB;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D17")]
		[Address(RVA = "0x19AFD80", Offset = "0x19ABD80", Length = "0x8")]
		set
		{
			_0024slufuB = value;
		}
	}

	[Token(Token = "0x170001BA")]
	public Vector3 _0024HjHnKL
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D18")]
		[Address(RVA = "0x19AFD88", Offset = "0x19ABD88", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D19")]
		[Address(RVA = "0x19AFD98", Offset = "0x19ABD98", Length = "0x10")]
		private set
		{
			_0024QkbFhm = value;
		}
	}

	[Token(Token = "0x170001BB")]
	public Vector3 _0024OzKTqy
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D1A")]
		[Address(RVA = "0x19AFDA8", Offset = "0x19ABDA8", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D1B")]
		[Address(RVA = "0x19AFDB8", Offset = "0x19ABDB8", Length = "0x10")]
		set
		{
			_0024QnZcjf = value;
		}
	}

	[Token(Token = "0x170001BC")]
	public Vector3 _0024gDDQaJ
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D1C")]
		[Address(RVA = "0x19AFDC8", Offset = "0x19ABDC8", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D1D")]
		[Address(RVA = "0x19AFDD8", Offset = "0x19ABDD8", Length = "0x10")]
		set
		{
			_0024RXbkyK = value;
		}
	}

	[Token(Token = "0x170001BD")]
	public Vector3 _0024wEwgeZ
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D1E")]
		[Address(RVA = "0x19AFDE8", Offset = "0x19ABDE8", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0x19AFDF8", Offset = "0x19ABDF8", Length = "0x10")]
		set
		{
			_0024YvURdQ = value;
		}
	}

	[Token(Token = "0x170001BE")]
	public Vector3 _0024iIQJUn
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D20")]
		[Address(RVA = "0x19AFE08", Offset = "0x19ABE08", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D21")]
		[Address(RVA = "0x19AFE18", Offset = "0x19ABE18", Length = "0x10")]
		set
		{
			_0024zbKrHR = value;
		}
	}

	[Token(Token = "0x170001BF")]
	public Vector3 _0024TqTipR
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D22")]
		[Address(RVA = "0x19AFE28", Offset = "0x19ABE28", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D23")]
		[Address(RVA = "0x19AFE38", Offset = "0x19ABE38", Length = "0x10")]
		set
		{
			_0024BPZROg = value;
		}
	}

	[Token(Token = "0x170001C0")]
	public Vector2 _0024otMORp
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D24")]
		[Address(RVA = "0x19AFE48", Offset = "0x19ABE48", Length = "0xC")]
		get
		{
			return (Vector2)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D25")]
		[Address(RVA = "0x19AFE54", Offset = "0x19ABE54", Length = "0xC")]
		set
		{
			_0024bmAOxA = value;
		}
	}

	[Token(Token = "0x170001C1")]
	public Vector2 _0024SGoONz
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D26")]
		[Address(RVA = "0x19AFE60", Offset = "0x19ABE60", Length = "0xC")]
		get
		{
			return (Vector2)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D27")]
		[Address(RVA = "0x19AFE6C", Offset = "0x19ABE6C", Length = "0xC")]
		set
		{
			_0024tpHAoV = value;
		}
	}

	[Token(Token = "0x170001C2")]
	public Vector2 _0024rIxLIx
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D28")]
		[Address(RVA = "0x19AFE78", Offset = "0x19ABE78", Length = "0xC")]
		get
		{
			return (Vector2)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D29")]
		[Address(RVA = "0x19AFE84", Offset = "0x19ABE84", Length = "0xC")]
		set
		{
			_0024bdAeNs = value;
		}
	}

	[Token(Token = "0x170001C3")]
	public Vector3 _0024eIKtbl
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0x19AFE90", Offset = "0x19ABE90", Length = "0x10")]
		get
		{
			return (Vector3)this;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0x19AFEA0", Offset = "0x19ABEA0", Length = "0x10")]
		set
		{
			_0024dajmbN = value;
		}
	}

	[Token(Token = "0x170001C4")]
	public Rigidbody _0024vKixrN
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D2C")]
		[Address(RVA = "0x19AFEB0", Offset = "0x19ABEB0", Length = "0x8")]
		get
		{
			return _0024iVIMjA;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0x19AFEB8", Offset = "0x19ABEB8", Length = "0x10")]
		private set
		{
			object obj = this + 688;
			_0024iVIMjA = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170001C5")]
	public Collider[] _0024QjUwZA
	{
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0x19AFEC8", Offset = "0x19ABEC8", Length = "0x6C")]
		get
		{
			Collider[] result = _0024YWzDMx;
			bool flag = _0024YWzDMx == null;
			object obj = !flag;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD5398]
				object obj2 = 0;
				// not recovered: Method not found @1E46280
				Collider[] array = default;
				_0024YWzDMx = array;
				object obj3 = this + 840;
				// not recovered: Method not found @1833880
				result = _0024YWzDMx;
			}
			return result;
		}
	}

	[Token(Token = "0x170001C6")]
	public bool _0024dupaYR
	{
		[Token(Token = "0x6000D2F")]
		[Address(RVA = "0x19AFF34", Offset = "0x19ABF34", Length = "0x14")]
		get
		{
			object obj = feed - 2;
			bool flag = obj == null;
			object obj2 = !flag;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				object obj4 = feed - 4;
				return obj4 == null;
			}
			return true;
		}
	}

	[Token(Token = "0x170001C7")]
	public bool _0024wMcxoM
	{
		[Token(Token = "0x6000D30")]
		[Address(RVA = "0x19AFF48", Offset = "0x19ABF48", Length = "0x6C")]
		get
		{
			if (feed == GunFeed.Cylinder || feed == GunFeed.Break)
			{
				bool flag = (byte)(~(cylinderOpen ? 1u : 0u)) != 0;
				object obj = !flag;
				if (obj == null)
				{
					bool flag2 = rounds < 0;
					bool flag3 = rounds == 0;
					int num = rounds ^ rounds;
					int num2 = rounds & num;
					bool flag4 = num2 < 0;
					bool flag5 = flag2 == flag4;
					object obj2 = !flag3;
					return (byte)((flag5 & obj2) ? 1 : 0) != 0;
				}
			}
			else if (chamber == 1)
			{
				float num3 = _0024Ywsolz;
				// not recovered: Unmanaged memory load: [A1DAC0]
				if (num3 < 0f)
				{
					float num4 = _0024idRlWa;
					// not recovered: Unmanaged memory load: [A1DDC8]
					float num5 = num4 - 0f;
					return num5 < 0f;
				}
			}
			return false;
		}
	}

	[Token(Token = "0x170001C8")]
	public bool _0024lyNrIz
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D31")]
		[Address(RVA = "0x19AFFB4", Offset = "0x19ABFB4", Length = "0x8")]
		get
		{
			return _0024CqJcLL;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0x19AFFBC", Offset = "0x19ABFBC", Length = "0x8")]
		private set
		{
			_0024CqJcLL = value;
		}
	}

	[Token(Token = "0x170001C9")]
	public bool _0024UxJvNS
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D33")]
		[Address(RVA = "0x19AFFC4", Offset = "0x19ABFC4", Length = "0x8")]
		get
		{
			return _0024dhriqo;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D34")]
		[Address(RVA = "0x19AFFCC", Offset = "0x19ABFCC", Length = "0x8")]
		set
		{
			_0024dhriqo = value;
		}
	}

	[Token(Token = "0x170001CA")]
	public bool _0024BpZxtD
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D35")]
		[Address(RVA = "0x19AFFD4", Offset = "0x19ABFD4", Length = "0x8")]
		get
		{
			return _0024upFznL;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D36")]
		[Address(RVA = "0x19AFFDC", Offset = "0x19ABFDC", Length = "0x8")]
		set
		{
			_0024upFznL = value;
		}
	}

	[Token(Token = "0x170001CB")]
	public float _0024LPcCzo
	{
		[CompilerGenerated]
		[Token(Token = "0x6000D37")]
		[Address(RVA = "0x19AFFE4", Offset = "0x19ABFE4", Length = "0x8")]
		get
		{
			return _0024idRlWa;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0x19AFFEC", Offset = "0x19ABFEC", Length = "0x8")]
		private set
		{
			_0024idRlWa = value;
		}
	}

	[Token(Token = "0x170001CC")]
	public bool _0024TSMwcu
	{
		[Token(Token = "0x6000D39")]
		[Address(RVA = "0x19AFFF4", Offset = "0x19ABFF4", Length = "0x18")]
		get
		{
			float num = _0024idRlWa;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num2 = num - 0f;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			float num3 = _0024idRlWa;
			// not recovered: Unmanaged memory load: [A1D90C]
			object obj = num3 ^ 0;
			object obj2 = _0024idRlWa ^ num2;
			object obj3 = obj & obj2;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = flag == flag3;
			object obj4 = !flag2;
			return (byte)((flag4 & obj4) ? 1 : 0) != 0;
		}
	}

	[Token(Token = "0x170001CD")]
	public bool _0024FaSGVK
	{
		[Token(Token = "0x6000D3A")]
		[Address(RVA = "0x19B000C", Offset = "0x19AC00C", Length = "0x34")]
		get
		{
			if (~(belted ? 1u : 0u) == 0 && ~(hasMag ? 1u : 0u) == 0 && rounds >= 1)
			{
				return !_0024CqJcLL;
			}
			return false;
		}
	}

	[Token(Token = "0x170001CE")]
	public bool _0024YmEzob
	{
		[Token(Token = "0x6000D47")]
		[Address(RVA = "0x19B34D8", Offset = "0x19AF4D8", Length = "0x2C")]
		get
		{
			if (pellets > 1)
			{
				return true;
			}
			float num = damage - 1.1204035E+09f;
			bool flag = num < 0f;
			object obj = damage ^ 0x42C80000;
			object obj2 = damage ^ num;
			object obj3 = obj & obj2;
			bool flag2 = (nint)obj3 < 0;
			return flag == flag2;
		}
	}

	[Token(Token = "0x170001CF")]
	public Vector3 _0024uFuNyi
	{
		[Token(Token = "0x6000D53")]
		[Address(RVA = "0x19B3FC8", Offset = "0x19AFFC8", Length = "0xEC")]
		get
		{
			if ((bool)rack)
			{
				if ((object)rack != null)
				{
					Vector3 position = rack.position;
					Transform transform = base.transform;
					if ((object)transform != null)
					{
						return transform.forward;
					}
				}
			}
			else
			{
				Transform transform2 = base.transform;
				if ((object)transform2 != null)
				{
					return transform2.position;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Vector3)ex;
		}
	}

	[Token(Token = "0x170001D0")]
	public unsafe Vector3 _0024SYzvHB
	{
		[Token(Token = "0x6000D54")]
		[Address(RVA = "0x19B40B4", Offset = "0x19B00B4", Length = "0x110")]
		get
		{
			bool flag = beltPart;
			Transform transform = base.transform;
			Vector3[] rest = default;
			if (flag)
			{
				if ((bool)chain)
				{
					BeltChain beltChain = chain;
					if ((object)chain != null)
					{
						rest = beltChain.rest;
						if (beltChain.rest != null)
						{
							object obj = rest.Length & 0xFFFFFFFEL;
							if (obj != null)
							{
								goto IL_0194;
							}
							goto IL_01df;
						}
					}
				}
				else
				{
					Transform transform2 = base.transform;
					if ((object)beltPart != null)
					{
						Vector3 position = beltPart.position;
						if ((object)transform2 != null)
						{
							Vector3 position2 = default;
							Vector3 vector = transform2.InverseTransformPoint(position2);
							goto IL_0194;
						}
					}
				}
			}
			else if ((object)transform != null)
			{
				return transform.position;
			}
			goto IL_01d1;
			IL_0194:
			if ((object)transform != null)
			{
				return transform.TransformPoint((Vector3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref rest[1]));
			}
			goto IL_01d1;
			IL_01df:
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
			return (Vector3)ex;
			IL_01d1:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_01df;
		}
	}

	[Token(Token = "0x170001D1")]
	public bool _0024UWwSdp
	{
		[Token(Token = "0x6000D6C")]
		[Address(RVA = "0x19B6128", Offset = "0x19B2128", Length = "0x8")]
		get
		{
			return _0024POjTQl;
		}
	}

	[Token(Token = "0x6000D3B")]
	[Address(RVA = "0x19B0040", Offset = "0x19AC040", Length = "0x8B8")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD5390]
		object obj = 0;
		// not recovered: Method not found @1E45870
		Rigidbody rigidbody = default;
		_0024iVIMjA = rigidbody;
		object obj2 = this + 688;
		// not recovered: Method not found @1833880
		Vector3 vector = default;
		if ((bool)movingPart)
		{
			Vector3 localPosition = movingPart.localPosition;
			_0024hAJoxj = vector;
			Quaternion localRotation = movingPart.localRotation;
			_0024OCgxMQ = (Quaternion)vector;
		}
		if ((bool)cover)
		{
			Quaternion localRotation2 = cover.localRotation;
			_0024HSScGz = (Quaternion)vector;
		}
		if ((bool)can)
		{
			Vector3 localPosition2 = can.localPosition;
			_0024HBqJFo = vector;
		}
		if ((bool)muzzle)
		{
			Vector3 localPosition3 = muzzle.localPosition;
			_0024mMZunV = vector;
		}
		if ((bool)beltPart)
		{
			Vector3 localPosition4 = beltPart.localPosition;
			_0024avArnZ = vector;
			Quaternion localRotation3 = beltPart.localRotation;
			_0024VDiVqQ = (Quaternion)vector;
		}
		if ((bool)magazine)
		{
			Vector3 localPosition5 = magazine.localPosition;
			_0024PxpxDo = vector;
			Quaternion localRotation4 = magazine.localRotation;
			_0024KuFVaG = (Quaternion)vector;
		}
		if ((bool)model)
		{
			Vector3 localScale = model.localScale;
			// not recovered: Unmanaged memory load: [A1DF14]
			vector = (Vector3)0;
			Vector3 vector3 = default;
			Vector3 vector2 = vector3;
			// not recovered: Unmanaged memory load: [A1DF14]
			if (vector2 >= (object)0)
			{
				vector = vector3;
			}
			_0024RngQpQ = (float)vector;
		}
		if ((bool)trigger)
		{
			Quaternion localRotation5 = trigger.localRotation;
			_0024nHgUnV = (Quaternion)vector;
		}
		if ((bool)hammer)
		{
			Quaternion localRotation6 = hammer.localRotation;
			_0024ANKSqy = (Quaternion)vector;
		}
		if ((bool)handle)
		{
			Vector3 localPosition6 = handle.localPosition;
			_0024JCzyqZ = vector;
			Quaternion localRotation7 = handle.localRotation;
			_0024aCMcfs = (Quaternion)vector;
		}
		if ((bool)breakPart)
		{
			Quaternion localRotation8 = breakPart.localRotation;
			_0024RcOtJH = (Quaternion)vector;
		}
		if ((bool)magazine)
		{
			// not recovered: Unmanaged memory load: [3CD5D98]
			object obj3 = 0;
			// not recovered: Method not found @1E45870
			object obj4 = this + 944;
			MeshFilter meshFilter = default;
			_0024wDcDzG = meshFilter;
			// not recovered: Method not found @1833880
			object obj5 = magDirection * magDirection;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A0]
			nint num = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A0]
			object obj6 = num * 0;
			object obj7 = obj5 + obj6;
			object obj9 = default;
			object obj8 = obj7 + obj9;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			Vector3 vector4;
			if ((nint)obj8 > 0)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				vector4 = magDirection / obj9;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A4]
				object obj10 = 0 / obj8;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj11 = 0;
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v639 @ X8_v41+98]
				object obj13 = 0;
				vector4 = (Vector3)obj13;
				// not recovered: Unmanaged memory load: [v640 @ X8_v42+8]
				object obj10 = 0;
			}
			Vector3 vector5 = _0024KuFVaG * vector4;
			_0024mtDWfz = (Vector3)_0024KuFVaG;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2F8]
			_ = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2FC]
			_ = 0;
			bool flag = _0024wDcDzG;
			bool flag2 = !flag;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+300]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2FC]
			Vector3 vector3 = (Vector3)0;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2F8]
			float num2 = 0f;
			if (!flag2)
			{
				Mesh sharedMesh = ((MeshFilter)obj4).sharedMesh;
				bool flag3 = sharedMesh;
				bool flag4 = !flag3;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+300]
				obj14 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2FC]
				vector3 = (Vector3)0;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2F8]
				num2 = 0f;
				if (!flag4)
				{
					Mesh sharedMesh2 = ((MeshFilter)obj4).sharedMesh;
					Bounds bounds = sharedMesh2.bounds;
					Vector3 localScale2 = magazine.localScale;
					object obj16 = default;
					object obj15 = obj16 + obj16;
					object obj18 = default;
					object obj17 = obj18 + obj18;
					object obj19 = magDirection * magDirection;
					// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A0]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A0]
					object obj20 = num3 * 0;
					object obj21 = obj19 + obj20;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					object obj22 = obj17 * _0024KuFVaG;
					// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2FC]
					object obj23 = obj15 * 0;
					// not recovered: Unmanaged memory load: [A1DF8C]
					if ((nint)obj21 > 0)
					{
						// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
						Vector3 vector6 = magDirection;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+300]
						obj14 = vector6 / 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A4]
						vector4 = (Vector3)0;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+A4]
						vector3 = (Vector3)(0 / obj21);
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD4870]
						object obj24 = 0;
						object obj25 = obj24;
						// not recovered: Unmanaged memory load: [v757 @ X8_v36+98]
						object obj26 = 0;
						obj14 = obj26;
						// not recovered: Unmanaged memory load: [v758 @ X8_v37+8]
						vector3 = (Vector3)0;
					}
					object obj27 = obj22 * obj14;
					object obj28 = obj23 * vector3;
					// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
					object obj29 = obj28 + obj27;
					// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
					float num4 = (float)obj29;
					// not recovered: Unmanaged memory load: [A1D990]
					float num5 = num4 * 0f;
					// not recovered: Unmanaged memory load: [A1DE4C]
					num2 = 0f;
					float num6 = num5;
					// not recovered: Unmanaged memory load: [A1DE4C]
					if (num6 < 0f)
					{
						// not recovered: Unmanaged memory load: [A1DE4C]
						num5 = 0f;
					}
					_0024rdYIDz = num5;
				}
			}
			vector = (Vector3)magTravelOverride;
			bool flag5 = !(magTravelOverride > 0f);
			object obj31 = default;
			object obj30 = obj31;
			if (!flag5)
			{
				_0024rdYIDz = magTravelOverride;
				obj30 = obj31;
			}
		}
		// not recovered: Unmanaged memory load: [3CD64C0]
		object obj32 = 0;
		// not recovered: Method not found @1E45870
		UnityEngine.Object obj33 = default;
		if ((bool)obj33)
		{
			Vector3 center = ((BoxCollider)obj33).center;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj34 = 0;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj35 = obj34;
			// not recovered: Unmanaged memory load: [v594 @ X8_v17+98]
			object obj36 = 0;
			// not recovered: Unmanaged memory load: [v596 @ X8_v18+48]
			vector = 0 * vector;
			// not recovered: Unmanaged memory load: [v596 @ X8_v18+50]
			nint num7 = 0;
			// not recovered: Unmanaged memory load: [A1DDC8]
			Vector3 vector3 = (Vector3)(num7 * 0);
			float num8 = default;
			float num2 = num8;
		}
		_0024QkbFhm = vector;
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj37 = 0;
		// not recovered: Method not found @1E8AC94
		object obj38 = this + 808;
		AudioSource audioSource = default;
		_0024itAQbM = audioSource;
		// not recovered: Method not found @1833880
		_0024itAQbM.spatialBlend = 1f;
		((AudioSource)obj38).rolloffMode = AudioRolloffMode.Logarithmic;
		((AudioSource)obj38).minDistance = 3f;
		((AudioSource)obj38).maxDistance = 220f;
		((AudioSource)obj38).dopplerLevel = 0f;
		((AudioSource)obj38).playOnAwake = false;
		GameObject gameObject2 = base.gameObject;
		// not recovered: Method not found @1E8AC94
		object obj39 = this + 848;
		AudioSource audioSource2 = default;
		_0024yZMotH = audioSource2;
		// not recovered: Method not found @1833880
		_0024yZMotH.spatialBlend = 1f;
		((AudioSource)obj39).rolloffMode = AudioRolloffMode.Linear;
		// not recovered: Unmanaged memory load: [A1D90C]
		((AudioSource)obj39).minDistance = 0f;
		((AudioSource)obj39).maxDistance = 14f;
		((AudioSource)obj39).dopplerLevel = 0f;
		((AudioSource)obj39).playOnAwake = false;
		Acoustics._0024ZYTqWZ((AudioSource)obj38);
		if ((bool)slideLoop)
		{
			GameObject gameObject3 = base.gameObject;
			// not recovered: Method not found @1E8AC94
			object obj40 = this + 856;
			AudioSource audioSource3 = default;
			_0024hvfkkL = audioSource3;
			// not recovered: Method not found @1833880
			_0024hvfkkL.clip = slideLoop;
			_0024hvfkkL.loop = true;
			((AudioSource)obj40).spatialBlend = 1f;
			((AudioSource)obj40).rolloffMode = AudioRolloffMode.Linear;
			// not recovered: Unmanaged memory load: [A1D90C]
			((AudioSource)obj40).minDistance = 0f;
			((AudioSource)obj40).maxDistance = 12f;
			((AudioSource)obj40).dopplerLevel = 0f;
			((AudioSource)obj40).playOnAwake = false;
			((AudioSource)obj40).volume = 0f;
		}
		_0024xMeABE();
	}

	[Token(Token = "0x6000D3C")]
	[Address(RVA = "0x19B08F8", Offset = "0x19AC8F8", Length = "0xBC")]
	public void _0024xMeABE()
	{
		_0024fUyTjw = false;
		hasMag = true;
		object obj = feed - 2;
		bool flag = obj == null;
		rounds = capacity;
		object obj2 = !flag;
		object obj3 = ~obj2;
		bool flag2;
		if (obj3 == null)
		{
			object obj4 = feed - 4;
			flag2 = obj4 == null;
		}
		else
		{
			flag2 = true;
		}
		int num = ((!flag2) ? 1 : 0);
		chamber = num;
		if (~(rocket ? 1u : 0u) == 0)
		{
			rounds = 0;
		}
		object obj5 = this + 788;
		_0024JexSWA = true;
		_0024CqJcLL = true;
		cylinderOpen = false;
		_0024plpFXp = false;
		_0024ZDoQfO = false;
		_0024Ywsolz = 0f;
		obj5 = 0;
		_0024CyNfqD = false;
		_0024ZMXQXR = false;
		_0024dhriqo = false;
		_0024idRlWa = 0f;
		_0024cIbxMy = 1f;
		_0024IiLNMd = 0f;
		_0024ULcJPC(_1: false, 0f);
		_0024AByZjD(_1: false);
		_0024oIdKWi();
		float time = Time.time;
		float num2 = time + 1.5f;
		_0024rktQeL = num2;
		_0024dPmasV(1f);
	}

	[Token(Token = "0x6000D3D")]
	[Address(RVA = "0x19B0BC8", Offset = "0x19ACBC8", Length = "0xF0")]
	public void _0024AByZjD(bool _1)
	{
		if ((bool)sight)
		{
			_0024LvIKCD = _1;
			GameObject gameObject = sight.gameObject;
			bool activeSelf = gameObject.activeSelf;
			if (activeSelf != _1)
			{
				GameObject gameObject2 = sight.gameObject;
				gameObject2.SetActive(_1);
			}
			float time = Time.time;
			float num = time + 1f;
			float num2 = _0024rktQeL - num;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			object obj = _0024rktQeL ^ num;
			object obj2 = _0024rktQeL ^ num2;
			object obj3 = obj & obj2;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = flag == flag3;
			object obj4 = !flag2;
			object obj5 = flag4 & obj4;
			object obj6 = ~obj5;
			if (obj6 == null)
			{
				num = _0024rktQeL;
			}
			_0024rktQeL = num;
		}
	}

	[Token(Token = "0x6000D3E")]
	[Address(RVA = "0x19B09B4", Offset = "0x19AC9B4", Length = "0x214")]
	public void _0024ULcJPC(bool _1, float _2)
	{
		if (!can)
		{
			return;
		}
		bool flag = _2 < 0f;
		_0024VCytiI = _1;
		double num = 0.0;
		if (!flag)
		{
			bool flag2 = !_1;
			num = 0.0;
			if (!flag2)
			{
				bool flag3 = !((double)_2 > 1.0);
				num = _2;
				if (!flag3)
				{
					num = 1.0;
				}
			}
		}
		_0024NbyHUU = (float)num;
		GameObject gameObject = can.gameObject;
		bool activeSelf = gameObject.activeSelf;
		if (activeSelf != _1)
		{
			GameObject gameObject2 = can.gameObject;
			gameObject2.SetActive(_1);
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj = 0;
		object obj2 = this + 716;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v85 @ X9_v4+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v265 @ X8_v9+48]
		object obj6 = default;
		object obj5 = 0 * obj6;
		Vector3 localPosition = (Vector3)(obj2 + obj5);
		can.localPosition = localPosition;
		float num2 = _0024NbyHUU * 1.1413094E+09f;
		// not recovered: Unmanaged memory load: [A1DFD0]
		Quaternion localRotation = (Quaternion)(num2 * 0);
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		can.localRotation = localRotation;
		if ((bool)muzzle)
		{
			if (~(_0024VCytiI ? 1u : 0u) != 0 || !((double)_0024NbyHUU < 1.0))
			{
			}
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v301 @ X8_v13+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v138 @ X8_v14+48]
			object obj9 = 0 * obj6;
			// not recovered: Unmanaged memory load: [v143 @ X22_v5+10]
			Vector3 localPosition2 = (Vector3)(0 + obj9);
			muzzle.localPosition = localPosition2;
		}
	}

	[Token(Token = "0x6000D3F")]
	[Address(RVA = "0x19B18F0", Offset = "0x19AD8F0", Length = "0x1D0")]
	private AudioSource _0024yxTnVC()
	{
		AudioSource[] array = _0024bDNVTf;
		object obj;
		if (_0024bDNVTf != null)
		{
			obj = array.Length;
			goto IL_0366;
		}
		object obj2 = this + 816;
		// not recovered: Unmanaged memory load: [3CD4EF8]
		object obj3 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		AudioSource[] array2 = default;
		_0024bDNVTf = array2;
		// not recovered: Method not found @1833880
		AudioSource[] array3 = _0024bDNVTf;
		if (_0024bDNVTf != null)
		{
			if (array3.Length == 0)
			{
				goto IL_032f;
			}
			object obj4 = _0024bDNVTf + 32;
			obj4 = _0024itAQbM;
			// not recovered: Method not found @1833880
			array = (AudioSource[])obj2;
			if (obj2 != null)
			{
				// not recovered: Unmanaged memory load: [3CD4888]
				object obj5 = 0;
				object obj6 = 1;
				object obj7 = 40;
				AudioSource audioSource = default;
				while (true)
				{
					obj = array.Length;
					if ((nint)obj6 >= array.Length)
					{
						break;
					}
					GameObject gameObject = base.gameObject;
					if ((object)gameObject != null)
					{
						// not recovered: Method not found @1E8AC94
						if ((object)audioSource != null)
						{
							audioSource.spatialBlend = 1f;
							if ((object)_0024itAQbM != null)
							{
								AudioRolloffMode rolloffMode = _0024itAQbM.rolloffMode;
								audioSource.rolloffMode = rolloffMode;
								if ((object)_0024itAQbM != null)
								{
									float minDistance = _0024itAQbM.minDistance;
									audioSource.minDistance = minDistance;
									if ((object)_0024itAQbM != null)
									{
										float maxDistance = _0024itAQbM.maxDistance;
										audioSource.maxDistance = maxDistance;
										audioSource.dopplerLevel = 0f;
										audioSource.playOnAwake = false;
										object obj8 = obj2;
										if (obj2 != null)
										{
											object obj9 = obj6;
											// not recovered: Unmanaged memory load: [v194 @ X8_v13+18]
											bool flag = (nint)obj9 < 0;
											object obj10 = !flag;
											if (obj10 != null)
											{
												goto IL_032f;
											}
											object obj11 = obj2 + obj7;
											// not recovered: Method not found @1833880
											array = (AudioSource[])obj2;
											obj6++;
											obj7 += 8;
											bool flag2 = obj2 == null;
											object obj12 = !flag2;
											if (obj12 != null)
											{
												continue;
											}
										}
									}
								}
							}
						}
					}
					goto IL_0321;
				}
				goto IL_0366;
			}
		}
		goto IL_0321;
		IL_0366:
		object obj13 = _0024DIsCus + 1;
		object obj14 = obj13 / obj;
		object obj15 = obj14 * obj;
		int num = (_0024DIsCus = obj13 - obj15);
		bool flag3 = num < array.Length;
		object obj16 = !flag3;
		if (obj16 == null)
		{
			object obj17 = array + num;
			// not recovered: Unmanaged memory load: [v122 @ X8_v5+20]
			return (AudioSource)0;
		}
		goto IL_032f;
		IL_0321:
		NullReferenceException ex = new NullReferenceException();
		goto IL_032f;
		IL_032f:
		return (AudioSource)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000D40")]
	[Address(RVA = "0x19B1AC0", Offset = "0x19ADAC0", Length = "0x158")]
	private void _0024FtuhFa(float _1)
	{
		AudioSource audioSource = _0024yxTnVC();
		// not recovered: Unmanaged memory load: [A1DB18]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1E02C]
		float num2 = UnityEngine.Random.Range(num, 0f);
		float pitch = num2 * _1;
		audioSource.pitch = pitch;
		object obj;
		UnityEngine.Object obj2;
		AudioClip clip;
		float volumeScale;
		if (~(_0024VCytiI ? 1u : 0u) != 0 || (double)_0024NbyHUU < 1.0)
		{
			obj = this + 208;
			obj2 = (UnityEngine.Object)obj;
		}
		else
		{
			if ((bool)canClip)
			{
				clip = canClip;
				volumeScale = canVolume;
				goto IL_0162;
			}
			obj = this + 208;
			obj2 = (UnityEngine.Object)obj;
		}
		if ((bool)obj2)
		{
			clip = (AudioClip)obj;
		}
		else
		{
			AudioClip audioClip = _0024JmxsHp._0024XtHoSF(soundKind);
			clip = audioClip;
		}
		volumeScale = volume;
		goto IL_0162;
		IL_0162:
		audioSource.PlayOneShot(clip, volumeScale);
	}

	[Token(Token = "0x6000D41")]
	[Address(RVA = "0x19B1C18", Offset = "0x19ADC18", Length = "0x1B0")]
	private void OnCollisionEnter(Collision _1)
	{
		// not recovered: Unmanaged memory load: [3CD52E8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v56 @ X9_v1+8]
		if (!(UnityEngine.Object)0 || !_0024itAQbM || (int)(_0024YigsTH & 0x80000000L) == 0)
		{
			return;
		}
		bool flag = (byte)(~(_0024PjesxR ? 1u : 0u)) != 0;
		object obj4 = !flag;
		if (obj4 != null)
		{
			return;
		}
		bool flag2 = _0024CsvEfN == null;
		object obj5 = !flag2;
		if (obj5 != null)
		{
			return;
		}
		float time = Time.time;
		if (time < _0024EsQYah)
		{
			return;
		}
		Vector3 relativeVelocity = _1.relativeVelocity;
		// not recovered: Method not found @194AC94
		// not recovered: Unmanaged memory load: [A1D994]
		if (time < 0f)
		{
			return;
		}
		float time2 = Time.time;
		float num = time2;
		// not recovered: Unmanaged memory load: [A1DE08]
		float num2 = num + 0f;
		_0024EsQYah = num2;
		// not recovered: Unmanaged memory load: [A1D790]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1D998]
		float pitch = UnityEngine.Random.Range(num3, 0f);
		_0024itAQbM.pitch = pitch;
		float num4 = time / 6f;
		bool flag3 = (double)num4 < 0.25;
		float volumeScale = 0.25f;
		if (!flag3)
		{
			bool flag4 = !((double)num4 > 1.0);
			volumeScale = num4;
			if (!flag4)
			{
				volumeScale = 1f;
			}
		}
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v262 @ X8_v13+98]
		object obj7 = 0;
		AudioSource audioSource = _0024itAQbM;
		// not recovered: Unmanaged memory load: [v152 @ X8_v14+8]
		audioSource.PlayOneShot((AudioClip)0, volumeScale);
	}

	[Token(Token = "0x6000D42")]
	[Address(RVA = "0x19B0CB8", Offset = "0x19ACCB8", Length = "0xA8")]
	public void _0024oIdKWi()
	{
		object obj = this + 604;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v4 @ X8_v3+98]
		object obj4 = 0;
		_0024QnZcjf = (Vector3)obj4;
		// not recovered: Unmanaged memory load: [v5 @ X10_v1+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v4 @ X8_v3+98]
		object obj5 = 0;
		obj = obj5;
		// not recovered: Unmanaged memory load: [v8 @ X10_v2+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v4 @ X8_v3+98]
		object obj6 = 0;
		_0024YvURdQ = (Vector3)obj6;
		// not recovered: Unmanaged memory load: [v11 @ X10_v3+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v4 @ X8_v3+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v14 @ X10_v4+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v4 @ X8_v3+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CD5B30]
		object obj9 = 0;
		object obj10 = obj9;
		_0024BPZROg = (Vector3)obj8;
		// not recovered: Unmanaged memory load: [v18 @ X8_v4+8]
		_ = 0;
		// not recovered: Unmanaged memory load: [v22 @ X8_v5+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X8_v5+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v22 @ X8_v5+98]
		object obj13 = 0;
	}

	[Token(Token = "0x6000D43")]
	[Address(RVA = "0x19B1DC8", Offset = "0x19ADDC8", Length = "0x300")]
	public bool _0024edTsee(bool _1, bool _2)
	{
		bool flag4;
		if (~(drone ? 1u : 0u) != 0)
		{
			bool flag = SpawnShield._0024TuhcKq;
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj != null || Vehicles._0024WGppCI)
			{
				_0024TmjqgA = -1f;
				return false;
			}
			object obj2 = action | GunAction.Revolver;
			bool flag3 = (nint)obj2 != 4;
			flag4 = _1;
			if (!flag3)
			{
				if (_1)
				{
					float time = Time.time;
					if (time < _0024JTXddx)
					{
						float time2 = Time.time;
						_0024TmjqgA = time2;
						flag4 = true;
						goto IL_0652;
					}
				}
				bool flag5 = _0024TmjqgA < 0f;
				flag4 = _1;
				if (!flag5)
				{
					float time3 = Time.time;
					bool flag6 = time3 < _0024JTXddx;
					flag4 = _1;
					if (!flag6)
					{
						float time4 = Time.time;
						_0024TmjqgA = -1f;
						float num = time4 - _0024TmjqgA;
						float num2 = num - pressMemory;
						bool flag7 = num2 < 0f;
						flag4 = flag7 | _1;
					}
				}
			}
			goto IL_0652;
		}
		goto IL_0005;
		IL_0652:
		if ((action != GunAction.Auto) ? flag4 : _2)
		{
			float time5 = Time.time;
			if (!(time5 < _0024JTXddx))
			{
				bool flag8 = (byte)(~(_0024CDvhrV ? 1u : 0u)) != 0;
				object obj3 = !flag8;
				if (obj3 == null)
				{
					bool flag9 = (byte)(~(_0024TMCnlJ ? 1u : 0u)) != 0;
					object obj4 = !flag9;
					if (obj4 == null)
					{
						bool flag10 = (byte)(~(_0024PjesxR ? 1u : 0u)) != 0;
						object obj5 = !flag10;
						if (obj5 == null)
						{
							if (~(twoHanded ? 1u : 0u) == 0)
							{
								int num3 = (int)(_0024geXtMp & 0x80000000L);
								bool flag11 = num3 == 0;
								object obj6 = !flag11;
								if (obj6 != null)
								{
									goto IL_0005;
								}
							}
							if (feed == GunFeed.Break || feed == GunFeed.Cylinder)
							{
								bool flag12 = (byte)(~(cylinderOpen ? 1u : 0u)) != 0;
								object obj7 = !flag12;
								if (obj7 == null)
								{
									float time6 = Time.time;
									float num4 = 1.1146363E+09f / fireRate;
									float num5 = time6 + num4;
									_0024JTXddx = num5;
									if (rounds > 0)
									{
										int num6 = rounds - 1;
										rounds = num6;
										int num7 = _0024fDNVtJ + 1;
										float num8 = _0024ZlFhWa + 1.1146363E+09f;
										_0024fDNVtJ = num7;
										_0024ZlFhWa = num8;
										_0024LUrDMP();
										goto IL_03ef;
									}
									_0024gjJIJA();
								}
							}
							else
							{
								float num9 = _0024Ywsolz;
								// not recovered: Unmanaged memory load: [A1DAC0]
								if (!(num9 > 0f) || ~(_0024plpFXp ? 1u : 0u) == 0)
								{
									if (~(belted ? 1u : 0u) == 0)
									{
										float num10 = _0024idRlWa;
										// not recovered: Unmanaged memory load: [A1DDC8]
										if (num10 > 0f)
										{
											goto IL_0005;
										}
									}
									if (chamber == 1)
									{
										if (~(rocket ? 1u : 0u) == 0)
										{
											// not recovered: Unmanaged memory load: [3CD52E8]
											object obj8 = 0;
											object obj9 = obj8;
											// not recovered: Unmanaged memory load: [v456 @ X0_v29+98]
											object obj10 = 0;
											if ((nint)obj10 <= 0)
											{
												goto IL_055d;
											}
										}
										chamber = 2;
										float time7 = Time.time;
										float num11 = 1.1146363E+09f / fireRate;
										float num12 = time7 + num11;
										_0024JTXddx = num12;
										_0024LUrDMP();
										if (~(rocket ? 1u : 0u) == 0)
										{
											hasMag = false;
											rounds = 0;
											return true;
										}
										bool flag13 = action < GunAction.Auto;
										object obj11 = !flag13;
										object obj12 = action - 1;
										bool flag14 = obj12 == null;
										object obj13 = !flag14;
										object obj14 = obj11 & obj13;
										if (obj14 == null)
										{
											_0024AUFHsA();
										}
										goto IL_03ef;
									}
									goto IL_055d;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0005;
		IL_03ef:
		return true;
		IL_0005:
		return false;
		IL_055d:
		if (flag4)
		{
			_0024gjJIJA();
		}
		float time8 = Time.time;
		float num13 = time8;
		// not recovered: Unmanaged memory load: [A1DAC0]
		float num14 = num13 + 0f;
		_0024JTXddx = num14;
		return false;
	}

	[Token(Token = "0x6000D44")]
	[Address(RVA = "0x19B3168", Offset = "0x19AF168", Length = "0x70")]
	private void _0024AUFHsA()
	{
		if (~(blowback ? 1u : 0u) == 0)
		{
			_0024tnThJF = 1f;
		}
		_0024JexSWA = true;
		_0024GaneBk(_1: false);
		chamber = 0;
		if (_0024lLAqZq())
		{
			chamber = 1;
		}
		else if (~(slideLocks ? 1u : 0u) == 0)
		{
			_0024plpFXp = true;
			_0024Ywsolz = 1f;
			_0024ZDoQfO = true;
		}
	}

	[Token(Token = "0x6000D45")]
	[Address(RVA = "0x19B34C0", Offset = "0x19AF4C0", Length = "0x18")]
	private void _0024bAelTf()
	{
		_0024plpFXp = true;
		_0024Ywsolz = 1f;
		_0024ZDoQfO = true;
	}

	[Token(Token = "0x6000D46")]
	[Address(RVA = "0x19B3440", Offset = "0x19AF440", Length = "0x80")]
	private bool _0024lLAqZq()
	{
		int num;
		object obj2;
		if (feed != GunFeed.Internal && feed != GunFeed.Tube)
		{
			bool flag = feed == GunFeed.Magazine;
			object obj = !flag;
			if (obj == null && ~(hasMag ? 1u : 0u) == 0)
			{
				num = rounds;
				if (rounds >= 1)
				{
					obj2 = this + 504;
					if (~(belted ? 1u : 0u) != 0)
					{
						goto IL_0151;
					}
					if (~(_0024CqJcLL ? 1u : 0u) == 0)
					{
						float num2 = _0024idRlWa;
						// not recovered: Unmanaged memory load: [A1DDC8]
						if (num2 < 0f)
						{
							goto IL_0151;
						}
					}
				}
			}
		}
		else
		{
			num = rounds;
			if (rounds >= 1)
			{
				obj2 = this + 504;
				goto IL_0151;
			}
		}
		return false;
		IL_0151:
		object obj3 = num - 1;
		obj2 = obj3;
		return true;
	}

	[Token(Token = "0x6000D48")]
	[Address(RVA = "0x19B3504", Offset = "0x19AF504", Length = "0x208")]
	public Vector3 _0024tTYowG()
	{
		if ((object)muzzle != null)
		{
			Vector3 position = muzzle.position;
			Transform transform = base.transform;
			if ((object)transform != null)
			{
				Vector3 position2 = transform.position;
				bool queriesHitBackfaces = Physics.queriesHitBackfaces;
				Physics.queriesHitBackfaces = true;
				bool flag = Physics.Linecast((Vector3)0, (Vector3)0, out var _, 1, QueryTriggerInteraction.Ignore);
				Physics.queriesHitBackfaces = queriesHitBackfaces;
				bool flag2 = !flag;
				Vector3 result = (Vector3)queriesHitBackfaces;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj = 0;
					result = (Vector3)obj;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [A1DF8C]
					object obj2 = default;
					if ((nint)obj2 <= 0)
					{
					}
				}
				return result;
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000D49")]
	[Address(RVA = "0x19B21A0", Offset = "0x19AE1A0", Length = "0xFC8")]
	private unsafe void _0024LUrDMP()
	{
		Vector3 vector = _0024tTYowG();
		if ((object)muzzle != null)
		{
			// not recovered: Unmanaged memory load: [3CD52E8]
			object obj = 0;
			Vector3 forward = muzzle.forward;
			Vector3 vector2 = default;
			if (~(rocket ? 1u : 0u) == 0)
			{
				_0024FtuhFa(shotPitch);
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v924 @ X0_v196+98]
				object obj3 = 0;
				object obj4 = obj3 - 1;
				object obj5 = ~obj4;
				object obj6 = obj4 & obj5;
				obj3 = obj6;
				// not recovered: Unmanaged memory load: [3CD64D8]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v956 @ X8_v168+98]
				object obj9 = 0;
				if ((bool)(UnityEngine.Object)obj9)
				{
					object obj10 = obj7;
					// not recovered: Unmanaged memory load: [v1055 @ X8_v179+98]
					object obj11 = 0;
					if (obj11 == null)
					{
						goto IL_16fa;
					}
					((Rockets)obj11)._0024cLBNqJ(this);
				}
				WarNet._0024FrzDog(this, vector2, vector2, 0f, 0);
				int num = _0024mdCtwW + 1;
				_0024mdCtwW = num;
				int _ = _0024YigsTH;
				// not recovered: Unmanaged memory load: [A1D790]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [A1DEB0]
				GunHands._0024HuNPDX(_, num2, 0f);
				int _2 = _0024geXtMp;
				// not recovered: Unmanaged memory load: [A1DF48]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [A1DAC0]
				GunHands._0024HuNPDX(_2, num3, 0f);
				return;
			}
			Transform _3;
			if (~(_0024VCytiI ? 1u : 0u) != 0 || (double)_0024NbyHUU < 1.0)
			{
				GunFX._0024qxmdLu(muzzle, flashSize);
				_3 = muzzle;
			}
			else
			{
				_3 = muzzle;
			}
			GunFX._0024SDvoWb(_3);
			int _4;
			if (pellets > 1)
			{
				_4 = 4;
			}
			else
			{
				_4 = ((soundKind != 4) ? 2 : soundKind);
			}
			float num4 = flashSize;
			// not recovered: Unmanaged memory load: [A1DF18]
			float _5 = num4 * 0f;
			GunFX._0024WUTaxL(vector2, vector2, _4, _5);
			bool flag = shotClip;
			bool flag2 = !flag;
			float _6 = 1f;
			if (!flag2)
			{
				_6 = shotPitch;
			}
			_0024FtuhFa(_6);
			object obj12 = pellets - 1;
			bool flag3 = (nint)obj12 < 0;
			bool flag4 = obj12 == null;
			int num5 = pellets ^ 1;
			int num6 = pellets ^ obj12;
			int num7 = num5 & num6;
			bool flag5 = num7 < 0;
			bool flag6 = flag3 == flag5;
			object obj13 = !flag4;
			object obj14 = flag6 & obj13;
			object obj15 = ~obj14;
			int num8 = ((obj15 != null) ? 1 : pellets);
			// not recovered: Unmanaged memory load: [3CD64D0]
			object obj16 = 0;
			object obj17 = 0;
			object obj19 = default;
			object obj18 = obj19;
			object obj21 = default;
			object obj20 = obj21;
			Vector3 vector3 = default;
			object obj54 = default;
			float _9 = default;
			string text = default;
			object obj84 = default;
			UnityEngine.Object obj86 = default;
			float num32 = default;
			Vector3 vector11 = default;
			float num35 = default;
			Vector3 vector12 = default;
			UnityEngine.Object obj141 = default;
			while (true)
			{
				object obj22 = obj;
				bool flag7 = obj17 == null;
				object obj23 = !flag7;
				if (obj23 == null)
				{
					obj17 = 1;
				}
				// not recovered: Unmanaged memory load: [v1140 @ X0_v181+98]
				object obj24 = 0;
				// not recovered: Unmanaged memory load: [v620 @ X8_v14+10]
				List<Vector3> list = (List<Vector3>)0;
				// not recovered: Unmanaged memory load: [v620 @ X8_v14+10]
				if ((nint)0 == 0)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
				if ((nint)0 < (nint)num8)
				{
					// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					object obj25 = 0;
					// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+1C]
					object obj26 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
					nint num9 = 0;
					// not recovered: Unmanaged memory load: [v427 @ X9_v34+18]
					bool flag8 = num9 < 0;
					object obj27 = !flag8;
					if (obj27 == null)
					{
						// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj28 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						nint num10 = 0;
						// not recovered: Unmanaged memory load: [v427 @ X9_v34+18]
						bool flag9 = num10 < 0;
						object obj29 = !flag9;
						if (obj29 != null)
						{
							goto IL_1708;
						}
						// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+18]
						object obj30 = (nint)0 * (nint)12;
						// not recovered: Unmanaged memory load: [v1196 @ X0_v22 (System.Collections.Generic.List`1<UnityEngine.Vector3>)+10]
						object obj31 = 0 + obj30;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v620 @ X8_v14+10]
						((List<Vector3>)0).AddWithResize(vector2);
						obj18 = obj19;
						obj20 = obj21;
					}
					object obj32 = obj;
					// not recovered: Unmanaged memory load: [v1237 @ X8_v151+98]
					object obj33 = 0;
					// not recovered: Unmanaged memory load: [v605 @ X8_v152+18]
					List<WarNet._0024MNrMsc> list2 = (List<WarNet._0024MNrMsc>)0;
					// not recovered: Unmanaged memory load: [v605 @ X8_v152+18]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+10]
					object obj34 = 0;
					object obj35 = obj16;
					// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+1C]
					object obj36 = (nint)0 + (nint)1;
					// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+18]
					nint num11 = 0;
					// not recovered: Unmanaged memory load: [v606 @ X8_v153+18]
					bool flag10 = num11 < 0;
					object obj37 = !flag10;
					if (obj37 == null)
					{
						// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+18]
						object obj38 = (nint)0 + (nint)1;
						// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+18]
						nint num12 = 0;
						// not recovered: Unmanaged memory load: [v606 @ X8_v153+18]
						bool flag11 = num12 < 0;
						object obj39 = !flag11;
						if (obj39 == null)
						{
							// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+10]
							nint num13 = 0;
							// not recovered: Unmanaged memory load: [v565 @ X0_v177 (System.Collections.Generic.List`1<WarNet+$MNrMsc>)+18]
							object obj40 = num13 + 0;
							object obj41 = obj40 + 64;
							obj41 = 0;
							int num57 = 0;
							int num58 = 0;
							int num59 = 0;
							// not recovered: Method not found @1833880
							continue;
						}
						goto IL_1708;
					}
					// not recovered: Unmanaged memory load: [v428 @ X9_v35+38]
					object obj42 = 0;
					// not recovered: Unmanaged memory load: [v605 @ X8_v152+18]
					((List<WarNet._0024MNrMsc>)0).AddWithResize((WarNet._0024MNrMsc)(&vector3));
					continue;
				}
				// not recovered: Unmanaged memory load: [3CD48B0]
				object obj43 = 0;
				int num14 = 0;
				object obj44 = 0;
				while (true)
				{
					object obj45 = obj;
					bool flag12;
					bool flag13;
					if (num14 == 0)
					{
						object obj46 = pellets - 2;
						flag12 = (nint)obj46 < 0;
						int num15 = pellets ^ 2;
						int num16 = pellets ^ obj46;
						int num17 = num15 & num16;
						flag13 = num17 < 0;
					}
					else
					{
						flag13 = false;
						flag12 = false;
					}
					float num18 = spread;
					// not recovered: Unmanaged memory load: [A1DEC0]
					float num19 = num18 * 0f;
					// not recovered: Unmanaged memory load: [v1211 @ X8_v18+98]
					object obj47 = 0;
					bool flag14 = flag12 == flag13;
					object obj48 = !flag14;
					object obj49 = ~obj48;
					float _7 = ((obj49 != null) ? num19 : spread);
					Vector3 vector4 = _0024kTVAxs(vector2, _7);
					// not recovered: Unmanaged memory load: [v607 @ X8_v19+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v607 @ X8_v19+10]
					((List<Vector3>)0)[num14] = vector2;
					object obj50 = obj;
					// not recovered: Unmanaged memory load: [v1249 @ X8_v20+98]
					object obj51 = 0;
					// not recovered: Unmanaged memory load: [v608 @ X8_v21+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v608 @ X8_v21+10]
					Vector3 vector5 = ((List<Vector3>)0)[num14];
					bool flag15 = Vehicles._0024RDPaOs;
					bool flag16 = !flag15;
					float _8 = 0f;
					if (!flag16)
					{
						_8 = rideAssist;
					}
					bool flag17 = obj44 == null;
					object obj52 = !flag17;
					if (obj52 == null)
					{
						obj44 = 1;
					}
					WarNet._0024MNrMsc obj53 = WarNet._0024eLFBOr(vector2, vector2, range, _8);
					// not recovered: Unmanaged memory load: [v608 @ X8_v21+18]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v608 @ X8_v21+18]
					((List<WarNet._0024MNrMsc>)0)[num14] = (WarNet._0024MNrMsc)(&obj54);
					object obj55 = obj;
					// not recovered: Unmanaged memory load: [v1272 @ X8_v24+98]
					object obj56 = 0;
					// not recovered: Unmanaged memory load: [v610 @ X8_v25+10]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v610 @ X8_v25+10]
					Vector3 vector6 = ((List<Vector3>)0)[num14];
					object obj57 = obj;
					// not recovered: Unmanaged memory load: [v1274 @ X8_v26+98]
					object obj58 = 0;
					// not recovered: Unmanaged memory load: [v611 @ X8_v27+18]
					if ((nint)0 == 0)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v611 @ X8_v27+18]
					WarNet._0024MNrMsc obj59 = ((List<WarNet._0024MNrMsc>)0)[num14];
					Minefield._0024FeUxZd(vector2, (Vector3)0, _9);
					num14++;
					bool flag18 = num8 != num14;
					obj54 = 0;
					list = null;
					if (flag18)
					{
						continue;
					}
					int num20 = num8 << 1;
					int num21;
					float _10;
					Vector3 vector8;
					if (num20 >= 1)
					{
						object obj60 = 0;
						num21 = 0;
						_10 = range;
						float num22 = 0f;
						int num23 = num20;
						object obj61 = obj21;
						// not recovered: Unmanaged memory load: [A1D99C]
						Vector3 vector7 = (Vector3)0;
						vector8 = vector2;
						object obj62 = 0;
						while (true)
						{
							object obj63 = obj;
							// not recovered: Unmanaged memory load: [v1364 @ X8_v53+98]
							object obj64 = 0;
							// not recovered: Unmanaged memory load: [v612 @ X8_v54+10]
							if ((nint)0 == 0)
							{
								break;
							}
							int num24 = obj62 / num8;
							object obj65 = num24 * num8;
							int index = obj62 - obj65;
							// not recovered: Unmanaged memory load: [v612 @ X8_v54+10]
							Vector3 vector9 = ((List<Vector3>)0)[index];
							object obj66 = obj;
							// not recovered: Unmanaged memory load: [v1407 @ X8_v56+98]
							object obj67 = 0;
							// not recovered: Unmanaged memory load: [v613 @ X8_v57+18]
							if ((nint)0 == 0)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v613 @ X8_v57+18]
							WarNet._0024MNrMsc obj68 = ((List<WarNet._0024MNrMsc>)0)[index];
							bool flag19 = (nint)obj62 < num8;
							object obj69 = !flag19;
							object obj70 = ~obj69;
							object obj71 = 0 & 1;
							bool flag20 = obj71 == null;
							float num26;
							bool flag26;
							bool flag30;
							double num30;
							object obj91;
							bool flag37;
							bool flag38;
							if ((nint)obj70 != (flag20 ? 1 : 0))
							{
								object obj72 = 0 & 1;
								if (obj72 != null)
								{
									bool flag21;
									if (pellets > 1)
									{
										flag21 = true;
									}
									else
									{
										float num25 = damage - 1.1204035E+09f;
										bool flag22 = num25 < 0f;
										object obj73 = damage ^ 0x42C80000;
										object obj74 = damage ^ num25;
										object obj75 = obj73 & obj74;
										bool flag23 = (nint)obj75 < 0;
										bool flag24 = flag22 == flag23;
										flag21 = flag24;
									}
									bool flag25 = obj44 == null;
									object obj76 = !flag25;
									if (obj76 == null)
									{
										obj44 = 1;
									}
									object obj77 = obj43;
									// not recovered: Unmanaged memory load: [v1742 @ X0_v157+98]
									object obj78 = 0;
									if ((bool)(UnityEngine.Object)obj78)
									{
										object obj79 = obj43;
										// not recovered: Unmanaged memory load: [v573 @ X0_v162+98]
										object obj80 = 0;
										object obj81 = obj80;
										if (obj80 == null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v614 @ X8_v142+48]
										num26 = 0f;
										flag26 = flag21;
									}
									else
									{
										flag26 = flag21;
										// not recovered: Unmanaged memory load: [A1D754]
										num26 = 0f;
									}
								}
								else
								{
									num26 = damage;
									flag26 = false;
								}
								float num27 = damage;
								// not recovered: Unmanaged memory load: [A1E014]
								float num28 = num27 * 0f;
								// not recovered: Unmanaged memory load: [A1DE08]
								bool flag27 = num28 < 0f;
								// not recovered: Unmanaged memory load: [A1DE08]
								double num29 = 0.0;
								if (!flag27)
								{
									bool flag28 = !((double)num28 > 4.0);
									num29 = num28;
									if (!flag28)
									{
										num29 = 4.0;
									}
								}
								bool flag29 = text == null;
								object obj82 = !flag29;
								flag30 = true;
								if (obj82 == null)
								{
									object obj83 = obj84 & 1;
									bool flag31 = obj83 == null;
									object obj85 = !flag31;
									flag30 = true;
									if (obj85 == null)
									{
										bool flag32 = obj86;
										flag30 = flag32;
									}
								}
								num30 = (double)vector7 * num29;
								object obj87 = 0 & 1;
								if (obj87 != null)
								{
									object obj88 = obj84 & 1;
									bool flag33 = obj88 == null;
									object obj89 = !flag33;
									if (obj89 == null)
									{
										bool flag34 = obj44 == null;
										object obj90 = !flag34;
										obj91 = obj44;
										if (obj90 == null)
										{
											obj91 = 1;
										}
										bool flag35 = WarNet._0024DRLGrD(text);
										bool flag36 = text == null;
										object obj92 = !flag36;
										flag37 = flag35;
										if (obj92 == null)
										{
											flag38 = flag35;
											goto IL_0ca0;
										}
										goto IL_1b43;
									}
									// not recovered: Unmanaged memory load: [3CD4C18]
									object obj93 = 0;
									object obj94 = obj93;
									// not recovered: Unmanaged memory load: [v1799 @ X8_v113+98]
									object obj95 = 0;
									if ((bool)(UnityEngine.Object)obj95)
									{
										object obj96 = obj93;
										// not recovered: Unmanaged memory load: [v1928 @ X8_v118+98]
										object obj97 = 0;
										object obj98 = obj97;
										if (obj97 == null)
										{
											break;
										}
										// not recovered: Unmanaged memory load: [v621 @ X8_v120+70]
										object obj99 = ~(nint)0;
										flag38 = (byte)(obj99 >> 31) != 0;
										bool flag39 = text == null;
										object obj100 = !flag39;
										flag37 = flag38;
										if (obj100 == null)
										{
											goto IL_0c62;
										}
										goto IL_0d73;
									}
								}
								bool flag40 = text == null;
								flag38 = false;
								flag37 = false;
								if (flag40)
								{
									goto IL_0c62;
								}
								goto IL_0d73;
							}
							goto IL_1a05;
							IL_1bf1:
							float num31 = 0 - obj61;
							bool flag41 = !flag30;
							Vector3 vector10 = 0 - vector7;
							object obj101 = !flag41;
							object obj102 = ~obj101;
							num22 = ((obj102 != null) ? num32 : num31);
							object obj103 = !flag41;
							object obj104 = ~obj103;
							if (obj104 == null)
							{
							}
							object obj105 = !flag41;
							obj49 = ~obj105;
							Vector3 _11 = ((obj49 != null) ? vector11 : vector10);
							bool _12;
							if (obj62 != obj65)
							{
								float value = UnityEngine.Random.value;
								float num33 = value;
								// not recovered: Unmanaged memory load: [A1DE08]
								float num34 = num33 - 0f;
								bool flag42 = num34 < 0f;
								_12 = flag42;
							}
							else
							{
								_12 = true;
							}
							object obj106 = soundKind - 1;
							bool flag43 = (nint)obj106 < 3;
							object obj107 = !flag43;
							object obj108 = obj106 - 3;
							bool flag44 = obj108 == null;
							object obj109 = !flag44;
							object obj110 = obj107 & obj109;
							if (obj110 == null)
							{
							}
							Surface _13;
							GunFX._0024hXsFGV(vector2, (Vector3)num35, _11, _13, _12, _6: false, _7: false, num22);
							bool flag45 = obj62 != obj65;
							vector7 = vector2;
							UnityEngine.Object obj111;
							if (!flag45)
							{
								if (flag37)
								{
									num21 = 3;
									_10 = (float)vector12;
									vector7 = vector12;
								}
								else
								{
									int num36;
									if (flag30)
									{
										num36 = 2;
									}
									else
									{
										bool flag46 = obj111;
										num36 = (flag46 ? 1 : 0);
									}
									num21 = num36;
									_10 = (float)vector12;
									vector7 = vector2;
								}
							}
							// not recovered: Unmanaged memory load: [3CD48B0]
							obj43 = 0;
							object obj112 = 0;
							obj61 = obj21;
							obj44 = obj91;
							goto IL_1a05;
							IL_1c35:
							object obj113 = flag37 | flag30;
							int num37;
							object obj116;
							object obj117;
							object obj118;
							UnityEngine.Object obj119;
							if (flag37)
							{
								object obj114 = obj113 & 1;
								bool flag47 = obj114 == null;
								num37 = num20;
								if (!flag47)
								{
									_13 = Surface.Helmet;
									num23 = num20;
									goto IL_1bf1;
								}
							}
							else
							{
								object obj115 = obj113 & 1;
								bool flag48 = obj115 == null;
								obj116 = obj91;
								obj117 = obj60;
								obj118 = obj13;
								obj119 = obj111;
								num23 = num20;
								num37 = num20;
								if (!flag48)
								{
									goto IL_130e;
								}
							}
							goto IL_133c;
							IL_0ca0:
							if ((bool)obj86)
							{
								if ((object)obj86 == null)
								{
									break;
								}
								GorillaBodyRig _14 = ((TestDummy)obj86)._0024TuhcKq;
								Wounds._0024qRwTSV(_14, (Vector3)num35, vector7);
								bool _15 = false;
								((TestDummy)obj86)._0024szNFds(num26, (Vector3)num30, _15, flag26, false);
								flag37 = flag38;
								goto IL_0e1f;
							}
							if ((bool)(UnityEngine.Object)null)
							{
								bool flag49 = Drones._0024JKlNCh(null);
								bool flag50 = !flag49;
								object obj120 = !flag50;
								obj111 = null;
								flag37 = flag38;
								if (obj120 == null)
								{
									float num38 = damage;
									// not recovered: Unmanaged memory load: [A1DE08]
									float _16 = num38 * 0f;
									bool flag51 = Vehicles._0024NgUpLa(null, _16);
									bool flag52 = !flag51;
									object obj121 = !flag52;
									obj111 = null;
									flag37 = flag38;
									if (obj121 == null)
									{
										if (0 == 0)
										{
											break;
										}
										Rigidbody attachedRigidbody = ((Collider)null).attachedRigidbody;
										if ((bool)attachedRigidbody)
										{
											if ((object)attachedRigidbody == null)
											{
												break;
											}
											bool isKinematic = attachedRigidbody.isKinematic;
											bool flag53 = !isKinematic;
											object obj122 = !flag53;
											if (obj122 == null)
											{
												float num39 = (float)vector7 * damage;
												// not recovered: Unmanaged memory load: [A1D99C]
												Vector3 force = (Vector3)(num39 * 0);
												attachedRigidbody.AddForceAtPosition(force, (Vector3)num35, ForceMode.Impulse);
											}
										}
										bool flag54 = obj60 == null;
										object obj123 = !flag54;
										if (obj123 == null)
										{
											obj60 = 1;
										}
										WarCorpse warCorpse = WarCorpse._0024OfgqXx(null);
										bool flag55 = warCorpse;
										bool flag56 = !flag55;
										obj111 = null;
										flag37 = flag38;
										if (!flag56)
										{
											if ((object)warCorpse == null)
											{
												break;
											}
											warCorpse._0024MjhmoZ((Vector3)num35, vector7, null);
											float num40 = damage - 1.1204035E+09f;
											bool flag57 = num40 < 0f;
											object obj124 = damage ^ 0x42C80000;
											object obj125 = damage ^ num40;
											object obj126 = obj124 & obj125;
											bool flag58 = (nint)obj126 < 0;
											bool flag59 = flag57 == flag58;
											object obj127 = !flag59;
											object obj128 = ~obj127;
											bool flag60;
											bool flag61;
											bool flag62;
											if (obj128 == null)
											{
												object obj129 = pellets - 1;
												flag60 = (nint)obj129 < 0;
												flag61 = obj129 == null;
												int num41 = pellets ^ 1;
												int num42 = pellets ^ obj129;
												int num43 = num41 & num42;
												flag62 = num43 < 0;
											}
											else
											{
												flag62 = false;
												flag61 = false;
												flag60 = false;
											}
											bool flag63 = flag60 == flag62;
											obj13 = !flag61;
											bool _17 = (byte)((flag63 & obj13) ? 1 : 0) != 0;
											bool flag64 = warCorpse._0024nqDnka(null, vector7, damage, _17);
											bool flag65 = !flag64;
											obj111 = null;
											flag37 = flag38;
											if (!flag65)
											{
												bool flag66 = obj91 == null;
												object obj130 = !flag66;
												if (obj130 == null)
												{
													obj91 = 1;
												}
												WarNet._0024BShGbd(warCorpse, vector7);
												obj111 = null;
												flag37 = flag38;
											}
										}
									}
								}
							}
							else
							{
								obj111 = null;
								flag37 = flag38;
							}
							goto IL_1c35;
							IL_130e:
							obj91 = obj116;
							obj60 = obj117;
							obj13 = obj118;
							obj111 = obj119;
							_13 = Surface.Flesh;
							goto IL_1bf1;
							IL_133c:
							if ((bool)obj111)
							{
								Surface surface = GunFX._0024OAQeyG((Collider)obj111);
								_13 = surface;
								flag37 = false;
								num23 = num37;
							}
							else
							{
								_13 = Surface.None;
								flag37 = false;
								num23 = num37;
							}
							goto IL_1bf1;
							IL_0d73:
							bool flag67 = obj44 == null;
							object obj131 = !flag67;
							obj91 = obj44;
							if (obj131 == null)
							{
								obj91 = 1;
							}
							goto IL_1b43;
							IL_0c62:
							object obj132 = obj84 & 1;
							bool flag68 = obj132 == null;
							object obj133 = !flag68;
							obj91 = obj44;
							if (obj133 == null)
							{
								goto IL_0ca0;
							}
							bool flag69 = obj44 == null;
							object obj134 = !flag69;
							obj91 = obj44;
							if (obj134 == null)
							{
								obj91 = 1;
							}
							bool _18 = false;
							WarNet._0024jJQWEZ(num26, (Vector3)num30, _18, flag26);
							obj111 = null;
							flag37 = flag38;
							goto IL_1c35;
							IL_1b43:
							if (!WarNet._0024Xscigk(text))
							{
								goto IL_0e1f;
							}
							bool _19 = false;
							WarNet._0024QUmAQT(text, num26, (Vector3)num30, _19, flag26);
							if (flag37)
							{
								obj111 = null;
								_13 = Surface.Helmet;
								flag37 = true;
								num23 = num20;
								goto IL_1bf1;
							}
							GorillaBodyRig _20 = WarNet._0024DgHuOq(text);
							Wounds._0024qRwTSV(_20, (Vector3)num35, vector7);
							bool flag70 = !flag30;
							obj111 = null;
							num37 = num20;
							if (!flag70)
							{
								obj116 = obj91;
								obj117 = obj60;
								obj118 = obj13;
								obj119 = null;
								flag37 = false;
								num23 = num20;
								goto IL_130e;
							}
							goto IL_133c;
							IL_1a05:
							obj62++;
							if (num23 != (nint)obj62)
							{
								continue;
							}
							goto IL_14c8;
							IL_0e1f:
							obj111 = null;
							goto IL_1c35;
						}
						break;
					}
					_10 = range;
					vector8 = vector2;
					int _21 = 0;
					goto IL_1ec9;
					IL_14c8:
					if (obj44 != null)
					{
					}
					_21 = num21;
					goto IL_1ec9;
					IL_1ec9:
					WarNet._0024FrzDog(this, vector2, vector8, _10, _21);
					int num44 = _0024mdCtwW + 1;
					_0024mdCtwW = num44;
					bool flag71 = (byte)(~(blowback ? 1u : 0u)) != 0;
					object obj135 = !flag71;
					if (obj135 == null)
					{
						_0024JexSWA = true;
					}
					double num45 = (double)kickBack * 12.0;
					double num46 = num45 + 0.5;
					bool flag72 = num46 < 0.0;
					double num47 = 0.0;
					if (!flag72)
					{
						bool flag73 = !(num46 > 1.0);
						num47 = num46;
						if (!flag73)
						{
							num47 = 1.0;
						}
					}
					float num48 = kickBack;
					// not recovered: Unmanaged memory load: [A1DE3C]
					float num49 = num48 * 0f;
					float num50 = num49;
					// not recovered: Unmanaged memory load: [A1D93C]
					float num51 = num50 + 0f;
					GunHands._0024HuNPDX(_0024YigsTH, (float)num47, num51);
					float num52 = (float)num47;
					// not recovered: Unmanaged memory load: [A1DF48]
					float num53 = num52 * 0f;
					float num54 = num51;
					// not recovered: Unmanaged memory load: [A1D960]
					float _22 = num54 * 0f;
					GunHands._0024HuNPDX(_0024geXtMp, num53, _22);
					// not recovered: Unmanaged memory load: [3CD48B8]
					object obj136 = 0;
					object obj137 = obj136;
					// not recovered: Unmanaged memory load: [v1639 @ X8_v41+98]
					object obj138 = 0;
					if (!(UnityEngine.Object)obj138)
					{
						return;
					}
					int num55 = (int)(_0024YigsTH & 0x80000000L);
					bool flag74 = num55 == 0;
					object obj139 = !flag74;
					if (obj139 != null)
					{
						return;
					}
					if (obj138 == null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [3CD5390]
					object obj140 = 0;
					// not recovered: Method not found @1E45870
					if ((bool)obj141)
					{
						if ((object)obj141 == null)
						{
							break;
						}
						bool isKinematic2 = ((Rigidbody)obj141).isKinematic;
						bool flag75 = !isKinematic2;
						object obj142 = !flag75;
						if (obj142 == null)
						{
							Vector3 linearVelocity = ((Rigidbody)obj141).linearVelocity;
							float num56 = (float)vector8 * push;
							Vector3 linearVelocity2 = (Vector3)(num53 - num56);
							((Rigidbody)obj141).linearVelocity = linearVelocity2;
						}
					}
					return;
				}
				break;
			}
		}
		goto IL_16fa;
		IL_1708:
		throw new IndexOutOfRangeException();
		IL_16fa:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1708;
	}

	[Token(Token = "0x6000D4A")]
	[Address(RVA = "0x19B393C", Offset = "0x19AF93C", Length = "0x28")]
	public static float _0024FTieQh(int _1)
	{
		object obj = _1 - 1;
		bool flag = (nint)obj < 3;
		object obj2 = !flag;
		object obj3 = obj - 3;
		bool flag2 = obj3 == null;
		object obj4 = !flag2;
		object obj5 = obj2 & obj4;
		if (obj5 == null)
		{
			object obj6 = 10612736 + 4048;
			// not recovered: Unmanaged memory load: [v14 @ X9_v2+v0 @ X8_v1*4]
			return 0f;
		}
		return 1.1314135E+09f;
	}

	[Token(Token = "0x6000D4B")]
	[Address(RVA = "0x19B3964", Offset = "0x19AF964", Length = "0x10")]
	public static bool _0024Ytlqtn(int _1)
	{
		object obj = _1 - 1;
		bool flag = obj == null;
		object obj2 = !flag;
		object obj3 = ~obj2;
		if (obj3 == null)
		{
			object obj4 = _1 - 4;
			return obj4 == null;
		}
		return true;
	}

	[Token(Token = "0x6000D4C")]
	[Address(RVA = "0x19B370C", Offset = "0x19AF70C", Length = "0x230")]
	public static Vector3 _0024kTVAxs(Vector3 _1, float _2)
	{
		bool flag = _2 < 0f;
		object obj = !flag;
		bool flag2 = _2 == 0f;
		object obj2 = ~obj;
		object obj3 = obj2 | flag2;
		IntPtr intPtr = default;
		Vector3 result = (Vector3)(nint)intPtr;
		if (obj3 == null)
		{
			Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
			float num = _2;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num2 = num * 0f;
			// not recovered: Method not found @3AE3E60
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v164 @ X8_v3+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v4+18]
			object obj8 = default;
			object obj7 = obj8 * 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v4+1C]
			object obj9 = obj8 * 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v4+20]
			object obj11 = default;
			object obj10 = obj11 * 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v4+20]
			object obj12 = _1 * 0;
			// not recovered: Unmanaged memory load: [v165 @ X8_v4+1C]
			object obj13 = _1 * 0;
			object obj14 = obj9 - obj10;
			object obj15 = obj12 - obj7;
			// not recovered: Unmanaged memory load: [v165 @ X8_v4+18]
			object obj16 = obj11 * 0;
			object obj17 = obj16 - obj13;
			object obj18 = obj14 * obj14;
			object obj19 = obj15 * obj15;
			object obj20 = obj18 + obj19;
			object obj21 = obj17 * obj17;
			object obj22 = obj21 + obj20;
			// not recovered: Unmanaged memory load: [A1DFD4]
			if ((nint)obj22 < 0)
			{
				// not recovered: Unmanaged memory load: [v165 @ X8_v4+3C]
				obj14 = 0;
				// not recovered: Unmanaged memory load: [v165 @ X8_v4+40]
				obj15 = 0;
				// not recovered: Unmanaged memory load: [v165 @ X8_v4+44]
				obj17 = 0;
			}
			// not recovered: Unmanaged memory load: [3CD47E8]
			object obj23 = 0;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			float num3 = (float)_1 * num2;
			float num4 = (float)obj11 * num2;
			// not recovered: Unmanaged memory load: [A1DF8C]
			bool flag3 = (nint)obj10 <= 0;
			object obj24 = 0;
			object obj25 = 0;
			object obj26 = 0;
			if (!flag3)
			{
				obj26 = obj14 / obj10;
				obj25 = obj15 / obj10;
				obj24 = obj17 / obj10;
			}
			object obj27 = obj11 * obj24;
			object obj28 = obj8 * obj25;
			object obj29 = obj8 * obj26;
			object obj30 = _1 * obj24;
			object obj31 = _1 * obj25;
			object obj32 = obj11 * obj26;
			float num5 = num3 * (float)obj26;
			float num6 = num3 * (float)obj25;
			object obj33 = obj27 - obj28;
			float num7 = num3 * (float)obj24;
			object obj34 = obj29 - obj30;
			object obj35 = obj31 - obj32;
			float num8 = (float)_1 + num5;
			float num9 = (float)obj11 + num6;
			float num10 = num4 * (float)obj33;
			float num11 = (float)obj8 + num7;
			float num12 = num4 * (float)obj34;
			float num13 = num4 * (float)obj35;
			result = (Vector3)obj23;
			float num14 = num8 + num10;
			float num15 = num9 + num12;
			float num16 = num11 + num13;
			float num17 = num14 * num14;
			float num18 = num15 * num15;
			float num19 = num17 + num18;
			float num20 = num16 * num16;
			float num21 = num20 + num19;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			if (!(num21 > 0f))
			{
			}
		}
		return result;
	}

	[Token(Token = "0x6000D4D")]
	[Address(RVA = "0x19B31D8", Offset = "0x19AF1D8", Length = "0x268")]
	private void _0024GaneBk(bool _1)
	{
		if ((bool)eject)
		{
			Transform transform = base.transform;
			Vector3 right = transform.right;
			// not recovered: Unmanaged memory load: [A1DE3C]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1DEC8]
			float num2 = UnityEngine.Random.Range(num, 0f);
			Transform transform2 = base.transform;
			Vector3 up = transform2.up;
			// not recovered: Unmanaged memory load: [A1DF48]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [A1DE3C]
			float num4 = UnityEngine.Random.Range(num3, 0f);
			Transform transform3 = base.transform;
			Vector3 forward = transform3.forward;
			// not recovered: Unmanaged memory load: [A1DDC8]
			float num5 = UnityEngine.Random.Range(0f, 0.5f);
			Vector3 position = eject.position;
			Transform transform4 = base.transform;
			object obj = default;
			float num6 = (float)obj * num4;
			float num7 = num4 * num5;
			float num8 = (float)obj * num2;
			float num9 = num2 * num4;
			object obj2 = default;
			float num10 = (float)obj2 * num2;
			float num11 = num8 + num6;
			float num12 = num10 + num9;
			float num13 = (float)obj * num5;
			float num14 = num12 - num7;
			float num15 = num11 - num13;
			Quaternion rotation = transform4.rotation;
			float num16 = num14 + (float)_0024dajmbN;
			float num17 = num15;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2AC]
			float _2 = num17 + 0f;
			int _3 = ((feed != GunFeed.Tube) ? (_1 ? 1 : 0) : 2);
			GunFX._0024avmMYy((Vector3)num5, (Quaternion)num11, (Vector3)num16, _2, _3);
		}
	}

	[Token(Token = "0x6000D4E")]
	[Address(RVA = "0x19B20C8", Offset = "0x19AE0C8", Length = "0xD8")]
	private void _0024gjJIJA()
	{
		// not recovered: Unmanaged memory load: [3CD64C8]
		object _ = 0;
		AudioClip clip = _0024JmxsHp._0024syCyPo((string)_);
		AudioSource audioSource = _0024yZMotH;
		// not recovered: Unmanaged memory load: [A1D960]
		audioSource.PlayOneShot(clip, 0f);
		_0024JexSWA = false;
		int _2 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DAC0]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DE44]
		GunHands._0024HuNPDX(_2, num, 0f);
	}

	[Token(Token = "0x6000D4F")]
	[Address(RVA = "0x19B3974", Offset = "0x19AF974", Length = "0x14C")]
	private void _0024tIFmql(string _1, float _2 = 1f)
	{
		// not recovered: Unmanaged memory load: [3CD64E0]
		object obj = 0;
		string _3;
		if (_1 == (string)obj)
		{
			// not recovered: Unmanaged memory load: [3CD64F0]
			object obj2 = 0;
			_3 = (string)obj2;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD64F8]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD64E8]
			object obj4 = 0;
			bool flag = _1 == (string)obj3;
			bool flag2 = !flag;
			object obj5 = !flag2;
			object obj6 = ~obj5;
			_3 = (string)((obj6 != null) ? _1 : obj4);
		}
		// not recovered: Unmanaged memory load: [A1DEBC]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1DF60]
		float num2 = UnityEngine.Random.Range(num, 0f);
		float pitch = mechPitch * num2;
		_0024yZMotH.pitch = pitch;
		AudioClip clip = _0024JmxsHp._0024syCyPo(_3);
		_0024yZMotH.PlayOneShot(clip, _2);
	}

	[Token(Token = "0x6000D50")]
	[Address(RVA = "0x19B3AC0", Offset = "0x19AFAC0", Length = "0x2C8")]
	public void _0024FVCXtz(Vector3 _1)
	{
		if (feed != GunFeed.Magazine || ~(hasMag ? 1u : 0u) != 0 || !magazine)
		{
			return;
		}
		bool flag = (byte)(~(_0024ZMXQXR ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		string _2;
		if (~(slideMag ? 1u : 0u) == 0)
		{
			_0024qsHfye = 0f;
			_0024ZMXQXR = true;
			_0024vAlZEt = 0f;
			_0024xmoQpS = _1;
			// not recovered: Unmanaged memory load: [3CD63E8]
			object obj2 = 0;
			_0024tGzwAa = rounds;
			hasMag = false;
			_2 = (string)obj2;
			rounds = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD52E0]
			object obj3 = 0;
			object obj4 = obj3;
			// not recovered: Unmanaged memory load: [v258 @ X8_v19+98]
			object obj5 = 0;
			if ((bool)(UnityEngine.Object)obj5)
			{
				Vector3 position = magazine.position;
				Quaternion rotation = magazine.rotation;
				bool flag2 = belted;
				if (~(belted ? 1u : 0u) == 0)
				{
					object obj6 = chamber - 1;
					bool flag3 = obj6 == null;
					flag2 = flag3;
				}
				int num = (flag2 ? 1 : 0) + rounds;
				object obj7 = capacity - num;
				bool flag4 = (nint)obj7 < 0;
				int num2 = capacity ^ num;
				int num3 = capacity ^ obj7;
				int num4 = num2 & num3;
				bool flag5 = num4 < 0;
				bool flag6 = flag4 == flag5;
				object obj8 = !flag6;
				object obj9 = ~obj8;
				GunMag gunMag = ((Armory)obj5)._0024MekUZw(_4: (obj9 != null) ? num : capacity, _1: typeIndex, _2: _1, _3: (Quaternion)_1);
				if ((bool)gunMag)
				{
					Transform transform = base.transform;
					Vector3 up = transform.up;
					// not recovered: Unmanaged memory load: [A1D994]
					object obj10 = _1 * 0;
					Vector3 _3 = _0024dajmbN - obj10;
					gunMag._0024hZESaB(_3);
				}
			}
			hasMag = false;
			rounds = 0;
			if (~(belted ? 1u : 0u) == 0)
			{
				_0024CqJcLL = false;
				_0024dhriqo = false;
				_0024cIbxMy = 0f;
				if (chamber == 1)
				{
					chamber = 0;
					_0024fUyTjw = (byte)chamber != 0;
				}
			}
			// not recovered: Unmanaged memory load: [3CD63E8]
			object obj11 = 0;
			_2 = (string)obj11;
		}
		_0024tIFmql(_2);
		int _4 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [A1E014]
		GunHands._0024HuNPDX(_4, num5, 0f);
	}

	[Token(Token = "0x6000D51")]
	[Address(RVA = "0x19B3D88", Offset = "0x19AFD88", Length = "0x1A0")]
	private void _0024IlCeuL()
	{
		_0024ZMXQXR = false;
		_0024IiLNMd = 0f;
		bool flag = (byte)(~(_0024TMCnlJ ? 1u : 0u)) != 0;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD52E0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v111 @ X8_v9+98]
		object obj4 = 0;
		if ((bool)(UnityEngine.Object)obj4)
		{
			Vector3 position = magazine.position;
			Quaternion rotation = magazine.rotation;
			Vector3 vector = default;
			GunMag gunMag = ((Armory)obj4)._0024MekUZw(typeIndex, vector, (Quaternion)vector, _0024tGzwAa);
			if ((bool)gunMag)
			{
				Transform transform = base.transform;
				Vector3 up = transform.up;
				// not recovered: Unmanaged memory load: [A1D994]
				object obj5 = vector * 0;
				Vector3 _ = _0024dajmbN - obj5;
				gunMag._0024hZESaB(_);
			}
		}
	}

	[Token(Token = "0x6000D52")]
	[Address(RVA = "0x19B3F28", Offset = "0x19AFF28", Length = "0xA0")]
	public void _0024dAnqVD(bool _1, out Quaternion _2, out Vector3 _3)
	{
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj = default;
		float x = (float)handTurn * (float)obj;
		// not recovered: Unmanaged memory load: [this @ X0 (Gun)+84]
		float num = 0f;
		// not recovered: Unmanaged memory load: [A1DFD0]
		float y = num * 0f;
		Vector3 euler = default;
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
		_2.x = x;
		_2.y = y;
		// not recovered: Unmanaged memory load: [this @ X0 (Gun)+84]
		_2.z = 0f;
		// not recovered: Unmanaged memory load: [A1DFD0]
		_2.w = 0f;
		// not recovered: Unmanaged memory load: [this @ X0 (Gun)+90]
		_3.z = 0f;
		_3.x = (float)handSpot;
		if (_1)
		{
			// not recovered: Not implemented instruction: "Instruction UNIMPLEMENTED not yet implemented."
			_2.y = _2.y;
			float x2 = 0f - _3.x;
			_3.x = x2;
		}
	}

	[Token(Token = "0x6000D55")]
	[Address(RVA = "0x19B41C4", Offset = "0x19B01C4", Length = "0xC8")]
	public Vector3 _0024GuEOsZ()
	{
		if (!magazine)
		{
			goto IL_00f1;
		}
		if ((object)magazine != null)
		{
			Transform parent = magazine.parent;
			if (!parent)
			{
				goto IL_00f1;
			}
			if ((object)magazine != null)
			{
				Transform parent2 = magazine.parent;
				if ((object)parent2 != null)
				{
					return parent2.TransformPoint(_0024PxpxDo);
				}
			}
		}
		goto IL_012a;
		IL_00f1:
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			return transform.position;
		}
		goto IL_012a;
		IL_012a:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
	}

	[Token(Token = "0x6000D56")]
	[Address(RVA = "0x19B428C", Offset = "0x19B028C", Length = "0x13C")]
	public Quaternion _0024iXWdmz()
	{
		if (!magazine)
		{
			goto IL_00eb;
		}
		if ((object)magazine != null)
		{
			Transform parent = magazine.parent;
			if (!parent)
			{
				goto IL_00eb;
			}
			if ((object)magazine != null)
			{
				Transform parent2 = magazine.parent;
				if ((object)parent2 != null)
				{
					return parent2.rotation;
				}
			}
		}
		goto IL_0129;
		IL_00eb:
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			return transform.rotation;
		}
		goto IL_0129;
		IL_0129:
		NullReferenceException ex = new NullReferenceException();
		return (Quaternion)ex;
	}

	[Token(Token = "0x6000D57")]
	[Address(RVA = "0x19B43C8", Offset = "0x19B03C8", Length = "0x16C")]
	public Vector3 _0024ticUHQ()
	{
		if (!magazine)
		{
			goto IL_012f;
		}
		Vector3 result;
		if ((object)magazine != null)
		{
			Transform parent = magazine.parent;
			if (!parent)
			{
				goto IL_012f;
			}
			if ((object)magazine != null)
			{
				Transform parent2 = magazine.parent;
				if ((object)parent2 != null)
				{
					Vector3 vector = parent2.TransformDirection(_0024mtDWfz);
					// not recovered: Unmanaged memory load: [3CD47E8]
					object obj = 0;
					result = (Vector3)obj;
					// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
					// not recovered: Unmanaged memory load: [this @ X0 (Gun)+42C]
					nint num = 0;
					// not recovered: Unmanaged memory load: [A1DF8C]
					if (num <= 0)
					{
					}
					goto IL_0168;
				}
			}
		}
		goto IL_0172;
		IL_0168:
		return result;
		IL_0172:
		NullReferenceException ex = new NullReferenceException();
		return (Vector3)ex;
		IL_012f:
		Transform transform = base.transform;
		if ((object)transform != null)
		{
			result = transform.up;
			goto IL_0168;
		}
		goto IL_0172;
	}

	[Token(Token = "0x6000D58")]
	[Address(RVA = "0x19B4534", Offset = "0x19B0534", Length = "0xB8")]
	public float _0024cyqnfa()
	{
		if ((bool)magazine)
		{
			Transform parent = magazine.parent;
			if ((bool)parent)
			{
				Transform parent2 = magazine.parent;
				Vector3 lossyScale = parent2.lossyScale;
				object obj = default;
				return _0024rdYIDz * (float)obj;
			}
		}
		return _0024rdYIDz;
	}

	[Token(Token = "0x6000D59")]
	[Address(RVA = "0x19B45EC", Offset = "0x19B05EC", Length = "0x1C8")]
	public void _0024NvoSIT(GunMag _1, float _2)
	{
		bool flag = feed == GunFeed.Magazine;
		object obj = !flag;
		if (obj != null)
		{
			return;
		}
		bool flag2 = (byte)(~(hasMag ? 1u : 0u)) != 0;
		object obj2 = !flag2;
		if (obj2 != null || !magazine)
		{
			return;
		}
		bool flag3 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
		object obj3 = !flag3;
		if (obj3 == null)
		{
			bool flag4 = slideLoop;
			bool flag5 = !flag4;
			object obj4 = !flag5;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CD6500]
				object _3 = 0;
				// not recovered: Unmanaged memory load: [A1DC98]
				_0024tIFmql((string)_3, 0f);
			}
		}
		_0024CyNfqD = true;
		object obj5 = ((!_1) ? ((object)(this + 1116)) : ((object)(_1 + 40)));
		bool flag6 = _2 < 0f;
		_0024tGzwAa = (int)obj5;
		double num = 0.0;
		if (!flag6)
		{
			bool flag7 = !((double)_2 > 1.0);
			num = _2;
			if (!flag7)
			{
				num = 1.0;
			}
		}
		_0024IiLNMd = (float)num;
		bool flag8 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
		object obj6 = !flag8;
		if (obj6 == null && (bool)_1)
		{
			Transform transform = _1.transform;
			Vector3 position = transform.position;
			Transform transform2 = _1.transform;
			Quaternion rotation = transform2.rotation;
			float _4 = magEase * 0.75f;
			_0024hIdcIK((Vector3)num, (Quaternion)num, _4);
		}
	}

	[Token(Token = "0x6000D5A")]
	[Address(RVA = "0x19B4A48", Offset = "0x19B0A48", Length = "0x1C8")]
	private void _0024OlwDeP(out Vector3 _1, out Quaternion _2)
	{
		object obj = this + 1060;
		float num = _0024IiLNMd * magRock;
		object obj2 = this + 756;
		// not recovered: Unmanaged memory load: [A1DCA0]
		Quaternion quaternion = (Quaternion)(num * 0);
		Vector3 euler = default;
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction UZP1 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		object obj4 = default;
		object obj3 = obj2 * obj4;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		object obj5 = quaternion * obj2;
		object obj6 = quaternion * obj2;
		// not recovered: Not implemented instruction: "Instruction ZIP1 not yet implemented."
		object obj7 = obj3 + obj5;
		// not recovered: Not implemented instruction: "Instruction ZIP2 not yet implemented."
		// not recovered: Not implemented instruction: "Instruction EXT not yet implemented."
		object obj8 = obj7 + obj3;
		// not recovered: Not implemented instruction: "Instruction UZP2 not yet implemented."
		float x = (float)obj8 - (float)obj6;
		_2.x = x;
		Vector3 vector = quaternion * magHinge;
		float num2 = _0024rdYIDz * _0024IiLNMd;
		object obj9 = magHinge - quaternion;
		// not recovered: Unmanaged memory load: [this @ X0 (Gun)+42C]
		float num3 = 0f * num2;
		// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2F0]
		float num4 = 0f - num3;
		Vector3 localScale = magazine.localScale;
		Vector3 vector2 = (Vector3)(obj9 * quaternion);
		Vector3 vector3 = _0024KuFVaG * vector2;
		object obj11 = default;
		object obj10 = obj * obj11;
		object obj12 = _0024PxpxDo - obj10;
		float x2 = (float)obj12 + (float)_0024KuFVaG;
		float num5 = num4;
		// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2FC]
		float z = num5 + 0f;
		_1.x = x2;
		_1.z = z;
	}

	[Token(Token = "0x6000D5B")]
	[Address(RVA = "0x19B4C10", Offset = "0x19B0C10", Length = "0x1AC")]
	public void _0024MaepVi()
	{
		if ((bool)magazine)
		{
			_0024OlwDeP(out var _, out var _2);
			float num = _0024vAlZEt + _0024vAlZEt;
			float num2 = _0024vAlZEt * _0024vAlZEt;
			double num3 = 3.0 - (double)num;
			double num4 = (double)num2 * num3;
			object obj2 = default;
			object obj = _0024IlSeGu * obj2;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+448]
			double num5 = 0.0 * num4;
			Vector3 localPosition = _ + obj;
			magazine.localPosition = localPosition;
			object obj3 = this + 1100;
			Quaternion a = default;
			Quaternion b = default;
			Quaternion quaternion = Quaternion.Internal_Slerp(in a, in b, (float)num4);
			object obj4 = default;
			float num6 = (float)obj4 * (float)num4;
			double num7 = (double)_2 * num4;
			object obj5 = 0 * obj3;
			float num8 = num6 + (float)num7;
			object obj6 = default;
			double num9 = (double)obj6 * num5;
			double num10 = num9 + (double)num8;
			Quaternion localRotation = (Quaternion)(num10 - obj5);
			magazine.localRotation = localRotation;
		}
	}

	[Token(Token = "0x6000D5C")]
	[Address(RVA = "0x19B47B4", Offset = "0x19B07B4", Length = "0x294")]
	private void _0024hIdcIK(Vector3 _1, Quaternion _2, float _3)
	{
		if (!magazine)
		{
			return;
		}
		Transform parent = magazine.parent;
		if ((bool)parent)
		{
			_0024OlwDeP(out var _4, out var _5);
			Transform parent2 = magazine.parent;
			Vector3 vector = parent2.InverseTransformPoint(_1);
			Vector3 vector2 = (_0024IlSeGu = _1 - _4);
			Quaternion rotation = default;
			Quaternion quaternion = Quaternion.Internal_Inverse(in rotation);
			Transform parent3 = magazine.parent;
			Quaternion rotation2 = parent3.rotation;
			Quaternion quaternion2 = Quaternion.Internal_Inverse(in rotation);
			object obj = _4 * vector2;
			object obj2 = vector2 * _4;
			object obj3 = _4 * _4;
			object obj4 = vector2 * vector2;
			object obj6 = default;
			object obj5 = _4 * obj6;
			object obj7 = obj6 * _4;
			object obj8 = _4 * _5;
			object obj9 = _5 * _4;
			object obj10 = obj + obj2;
			object obj11 = obj6 * _5;
			object obj12 = obj3 - obj4;
			object obj13 = obj6 * obj6;
			object obj14 = obj5 + obj7;
			object obj15 = _5 * vector2;
			object obj16 = obj6 * vector2;
			object obj17 = obj8 + obj9;
			object obj18 = vector2 * obj6;
			object obj19 = _5 * obj6;
			object obj20 = obj11 + obj10;
			object obj21 = obj12 - obj13;
			object obj22 = _5 * _5;
			object obj23 = vector2 * _5;
			object obj24 = obj15 + obj14;
			object obj25 = obj18 + obj17;
			object obj26 = obj20 - obj19;
			object obj27 = obj21 - obj22;
			object obj28 = obj24 - obj23;
			object obj29 = obj25 - obj16;
			object obj31 = default;
			object obj30 = obj31 * obj26;
			object obj32 = _2 * obj26;
			object obj33 = _2 * obj27;
			object obj35 = default;
			object obj34 = obj35 * obj27;
			object obj36 = obj31 * obj28;
			object obj38 = default;
			object obj37 = obj38 * obj27;
			object obj39 = obj31 * obj29;
			object obj40 = obj31 * obj27;
			object obj41 = obj38 * obj28;
			object obj42 = obj35 * obj26;
			object obj43 = obj33 + obj30;
			object obj44 = _2 * obj29;
			object obj45 = obj38 * obj26;
			object obj46 = obj34 + obj36;
			// not recovered: Unmanaged memory load: [A1DBB4]
			float num = 0f;
			object obj47 = obj37 + obj39;
			object obj48 = obj35 * obj28;
			object obj49 = obj40 - obj32;
			object obj50 = obj35 * obj29;
			object obj51 = _2 * obj28;
			object obj52 = obj41 + obj43;
			object obj53 = obj38 * obj29;
			_0024vAlZEt = 1f;
			object obj54 = obj44 + obj46;
			object obj55 = obj42 + obj47;
			object obj56 = obj49 - obj48;
			// not recovered: Unmanaged memory load: [A1DBB4]
			if (!(_3 < 0f))
			{
				num = _3;
			}
			Quaternion quaternion3 = (Quaternion)(obj52 - obj50);
			object obj57 = obj54 - obj45;
			object obj58 = obj55 - obj51;
			object obj59 = obj56 - obj53;
			_0024fpBKjZ = num;
			_0024DMCVaP = quaternion3;
		}
	}

	[Token(Token = "0x6000D5D")]
	[Address(RVA = "0x19B4DBC", Offset = "0x19B0DBC", Length = "0xC")]
	public void _0024ZLzpCp()
	{
		_0024CyNfqD = false;
		_0024IiLNMd = 0f;
	}

	[Token(Token = "0x6000D5E")]
	[Address(RVA = "0x19B4DC8", Offset = "0x19B0DC8", Length = "0x450")]
	public void _0024VzTZzx()
	{
		if (feed != GunFeed.Break && feed != GunFeed.Cylinder)
		{
			return;
		}
		if (~(cylinderOpen ? 1u : 0u) == 0)
		{
			// not recovered: Unmanaged memory load: [3CD6518]
			object _ = 0;
			cylinderOpen = false;
			if (feed != GunFeed.Break)
			{
				// not recovered: Unmanaged memory load: [3CD6508]
				_ = 0;
			}
			_0024tIFmql((string)_);
			goto IL_04cc;
		}
		// not recovered: Unmanaged memory load: [3CD6510]
		object _2 = 0;
		cylinderOpen = true;
		if (feed != GunFeed.Break)
		{
			// not recovered: Unmanaged memory load: [3CD6520]
			_2 = 0;
		}
		_0024tIFmql((string)_2);
		object obj;
		object obj2 = default;
		double num;
		object obj3;
		UnityEngine.Object obj4;
		if (feed == GunFeed.Break)
		{
			if ((bool)eject)
			{
				Vector3 position = eject.position;
				obj = obj2;
				num = 1.0;
				goto IL_0201;
			}
			obj3 = this + 232;
			obj4 = (UnityEngine.Object)obj3;
		}
		else
		{
			obj3 = this + 232;
			obj4 = (UnityEngine.Object)obj3;
		}
		Transform transform;
		if ((bool)obj4)
		{
			transform = (Transform)obj3;
			bool flag = obj3 == null;
			object obj5 = !flag;
			if (obj5 == null)
			{
				throw new NullReferenceException();
			}
		}
		else
		{
			transform = base.transform;
		}
		Vector3 position2 = transform.position;
		bool flag2 = feed != GunFeed.Break;
		obj = obj2;
		num = 1.0;
		if (!flag2)
		{
			goto IL_0201;
		}
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj6 = 0;
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [v577 @ X8_v31+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v578 @ X8_v32+24]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v578 @ X8_v32+24]
		double num2 = 0.0 * 63.0;
		// not recovered: Unmanaged memory load: [v578 @ X8_v32+2C]
		double num3 = 0.0 * 0.5;
		double num4 = num2;
		obj = obj2;
		num = 1.0;
		goto IL_058f;
		IL_058f:
		object obj10 = rounds + _0024fDNVtJ;
		if ((nint)obj10 >= 1)
		{
			object obj11 = this + 676;
			// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
			object obj12 = 0;
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [A1DF3C]
			Vector3 vector = (Vector3)0;
			bool flag9;
			do
			{
				Transform transform2 = base.transform;
				Quaternion rotation = transform2.rotation;
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				bool _3;
				if (feed == GunFeed.Break)
				{
					_3 = true;
				}
				else
				{
					object obj14 = obj13 - _0024fDNVtJ;
					bool flag3 = (nint)obj14 < 0;
					int num5 = obj13 ^ _0024fDNVtJ;
					object obj15 = obj13 ^ obj14;
					int num6 = num5 & obj15;
					bool flag4 = num6 < 0;
					bool flag5 = flag3 == flag4;
					_3 = flag5;
				}
				bool flag6 = obj12 == null;
				object obj16 = !flag6;
				Vector3 vector2 = vector;
				if (obj16 == null)
				{
					vector2 = vector;
					obj12 = 1;
				}
				double num7 = num3;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2AC]
				double num8 = num7 + 0.0;
				double num9 = num4 + (double)obj11;
				double num10 = (double)vector2 * num3;
				object obj17 = obj9;
				// not recovered: Unmanaged memory load: [A1DF3C]
				object obj18 = obj17 * 0;
				double num11 = num9 + num10;
				double num12 = num8 + (double)obj18;
				GunFX._0024avmMYy((Vector3)num, (Quaternion)vector, (Vector3)num11, (float)num12, _3 ? 1 : 0);
				bool flag7 = (nint)obj13 < 4;
				object obj19 = !flag7;
				object obj20 = obj13 - 4;
				bool flag8 = obj20 == null;
				object obj21 = !flag8;
				object obj22 = obj19 & obj21;
				if (obj22 != null)
				{
					break;
				}
				obj13++;
				object obj23 = rounds + _0024fDNVtJ;
				flag9 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj23);
				obj9 = obj;
				vector = (Vector3)num;
			}
			while (flag9);
		}
		_0024fDNVtJ = 0;
		rounds = 0;
		goto IL_04cc;
		IL_0201:
		Transform transform3 = base.transform;
		Vector3 forward = transform3.forward;
		Transform transform4 = base.transform;
		// not recovered: Unmanaged memory load: [A1DCE0]
		object obj24 = obj2 * 0;
		Vector3 up = transform4.up;
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
		object obj25 = default;
		double num13 = 1.0 * (double)obj25;
		// not recovered: Unmanaged memory load: [A1DCE0]
		object obj27 = default;
		object obj26 = 0 * obj27;
		// not recovered: Unmanaged memory load: [A1D994]
		object obj28 = obj2 * 0;
		double num14 = (double)obj26 + num13;
		num3 = (double)obj28 - (double)obj24;
		obj9 = obj2;
		num4 = num14;
		goto IL_058f;
		IL_04cc:
		int _4 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1E014]
		GunHands._0024HuNPDX(_4, 0.25f, 0f);
	}

	[Token(Token = "0x6000D5F")]
	[Address(RVA = "0x19B5218", Offset = "0x19B1218", Length = "0x16C")]
	public bool _0024hcPpOT(GunMag _1)
	{
		if (!_1)
		{
			goto IL_043f;
		}
		bool result;
		if (feed > GunFeed.Tube)
		{
			if (feed != GunFeed.Cylinder)
			{
				if (feed != GunFeed.Internal)
				{
					bool flag = feed != GunFeed.Break;
					result = false;
					if (!flag)
					{
						if ((object)_1 != null)
						{
							if (_1.kind == AmmoKind.Shell)
							{
								bool flag2 = (byte)(~(cylinderOpen ? 1u : 0u)) != 0;
								object obj = !flag2;
								if (obj != null)
								{
									goto IL_01b1;
								}
							}
							goto IL_043f;
						}
						goto IL_044d;
					}
				}
				else
				{
					if ((object)_1 == null)
					{
						goto IL_044d;
					}
					if (_1.kind != AmmoKind.Clip || rounds >= capacity)
					{
						goto IL_043f;
					}
					float num = _0024Ywsolz;
					// not recovered: Unmanaged memory load: [A1D960]
					float num2 = num - 0f;
					bool flag3 = num2 < 0f;
					bool flag4 = num2 == 0f;
					float num3 = _0024Ywsolz;
					// not recovered: Unmanaged memory load: [A1D960]
					object obj2 = num3 ^ 0;
					object obj3 = _0024Ywsolz ^ num2;
					object obj4 = obj2 & obj3;
					bool flag5 = (nint)obj4 < 0;
					bool flag6 = flag3 == flag5;
					object obj5 = !flag4;
					bool flag7 = (byte)((flag6 & obj5) ? 1 : 0) != 0;
					result = flag7;
				}
			}
			else
			{
				if ((object)_1 == null)
				{
					goto IL_044d;
				}
				if (_1.kind != AmmoKind.Speedloader)
				{
					goto IL_043f;
				}
				bool flag8 = !cylinderOpen;
				bool flag9 = !flag8;
				result = flag9;
			}
		}
		else if (feed != GunFeed.Magazine)
		{
			bool flag10 = feed != GunFeed.Tube;
			result = false;
			if (!flag10)
			{
				if ((object)_1 != null)
				{
					if (_1.kind == AmmoKind.Shell)
					{
						goto IL_01b1;
					}
					goto IL_043f;
				}
				goto IL_044d;
			}
		}
		else
		{
			if ((object)_1 == null)
			{
				goto IL_044d;
			}
			bool flag11 = _1.kind == AmmoKind.Magazine;
			object obj6 = !flag11;
			if (obj6 != null || _1.typeIndex != typeIndex)
			{
				goto IL_043f;
			}
			bool flag12 = !hasMag;
			result = flag12;
		}
		goto IL_0460;
		IL_043f:
		result = false;
		goto IL_0460;
		IL_0460:
		return result;
		IL_044d:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
		IL_01b1:
		object obj7 = rounds - capacity;
		bool flag13 = (nint)obj7 < 0;
		int num4 = rounds ^ capacity;
		int num5 = rounds ^ obj7;
		int num6 = num4 & num5;
		bool flag14 = num6 < 0;
		bool flag15 = flag13 == flag14;
		bool flag16 = !flag15;
		result = flag16;
		goto IL_0460;
	}

	[Token(Token = "0x6000D60")]
	[Address(RVA = "0x19B5384", Offset = "0x19B1384", Length = "0x2E0")]
	public void _0024eikdzo(GunMag _1)
	{
		object obj = 10604544;
		float _2;
		object _3;
		if (feed > GunFeed.Tube)
		{
			if (feed != GunFeed.Cylinder)
			{
				if (feed != GunFeed.Internal)
				{
					if (feed == GunFeed.Break)
					{
						goto IL_00a8;
					}
					goto IL_02be;
				}
				int num = _1.rounds;
				int num2 = capacity;
				object obj2 = _1.rounds - 1;
				bool flag = (nint)obj2 < 0;
				bool flag2 = obj2 == null;
				int num3 = _1.rounds ^ 1;
				int num4 = _1.rounds ^ obj2;
				int num5 = num3 & num4;
				bool flag3 = num5 < 0;
				bool flag4 = flag == flag3;
				object obj3 = !flag2;
				object obj4 = flag4 & obj3;
				object obj5 = ~obj4;
				if (obj5 != null)
				{
					num = 1;
				}
				int num6 = num + rounds;
				object obj6 = num2 - num6;
				bool flag5 = (nint)obj6 < 0;
				int num7 = num2 ^ num6;
				int num8 = num2 ^ obj6;
				int num9 = num7 & num8;
				bool flag6 = num9 < 0;
				// not recovered: Unmanaged memory load: [A1D960]
				_2 = 0f;
				bool flag7 = flag5 == flag6;
				object obj7 = !flag7;
				object obj8 = ~obj7;
				if (obj8 != null)
				{
					num2 = num6;
				}
				// not recovered: Unmanaged memory load: [3CD6500]
				_3 = 0;
				rounds = num2;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD6500]
				object _4 = 0;
				_0024fDNVtJ = 0;
				rounds = capacity;
				cylinderOpen = false;
				// not recovered: Unmanaged memory load: [A1DF48]
				_0024tIFmql((string)_4, 0f);
				// not recovered: Unmanaged memory load: [3CD6508]
				_3 = 0;
				_2 = 1f;
			}
		}
		else
		{
			if (feed != GunFeed.Magazine)
			{
				if (feed == GunFeed.Tube)
				{
					goto IL_00a8;
				}
				goto IL_02be;
			}
			UnityEngine.Object obj9;
			if (~(_0024CyNfqD ? 1u : 0u) == 0)
			{
				obj9 = magazine;
			}
			else
			{
				Transform transform = _1.transform;
				obj9 = transform;
			}
			hasMag = true;
			_0024CyNfqD = false;
			_0024IiLNMd = 0f;
			if ((bool)obj9)
			{
				Vector3 position = ((Transform)obj9).position;
				Quaternion rotation = ((Transform)obj9).rotation;
				float _5;
				if (~(slideMag ? 1u : 0u) == 0)
				{
					// not recovered: Unmanaged memory load: [v47 @ X22_v1+BBC]
					_5 = 0f;
				}
				else
				{
					_5 = magEase;
				}
				Vector3 vector = default;
				_0024hIdcIK(vector, (Quaternion)vector, _5);
			}
			int num10 = capacity;
			object obj10 = _1.rounds - capacity;
			bool flag8 = (nint)obj10 < 0;
			int num11 = _1.rounds ^ capacity;
			int num12 = _1.rounds ^ obj10;
			int num13 = num11 & num12;
			bool flag9 = num13 < 0;
			bool flag10 = flag8 == flag9;
			object obj11 = !flag10;
			object obj12 = ~obj11;
			if (obj12 == null)
			{
				num10 = _1.rounds;
			}
			bool flag11 = _1.rounds < 0;
			int num14 = _1.rounds ^ _1.rounds;
			int num15 = _1.rounds & num14;
			bool flag12 = num15 < 0;
			bool flag13 = flag11 == flag12;
			object obj13 = !flag13;
			object obj14 = ~obj13;
			if (obj14 == null)
			{
				num10 = 0;
			}
			rounds = num10;
			if (~(belted ? 1u : 0u) == 0)
			{
				_0024CqJcLL = false;
				_0024cIbxMy = 0f;
			}
			// not recovered: Unmanaged memory load: [3CD6500]
			_3 = 0;
			bool flag14 = (byte)(~(rocket ? 1u : 0u)) != 0;
			_2 = 1f;
			if (!flag14)
			{
				bool flag15 = num10 < 1;
				_2 = 1f;
				if (!flag15)
				{
					if (chamber == 1)
					{
						// not recovered: Unmanaged memory load: [3CD6500]
						_3 = 0;
						_2 = 1f;
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD6500]
						_3 = 0;
						// not recovered: Unmanaged memory load: [A1CF70]
						rounds = 0;
						_2 = 1f;
					}
				}
			}
		}
		goto IL_057d;
		IL_057d:
		_0024tIFmql((string)_3, _2);
		goto IL_02be;
		IL_02be:
		int _6 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DF18]
		nint num16 = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		GunHands._0024HuNPDX(_6, num16, 0f);
		return;
		IL_00a8:
		int num17 = capacity;
		object obj15 = rounds + 1;
		object obj16 = capacity - obj15;
		bool flag16 = (nint)obj16 < 0;
		int num18 = capacity ^ obj15;
		int num19 = capacity ^ obj16;
		int num20 = num18 & num19;
		bool flag17 = num20 < 0;
		bool flag18 = flag16 == flag17;
		object obj17 = !flag18;
		object obj18 = ~obj17;
		if (obj18 != null)
		{
			num17 = rounds + 1;
		}
		// not recovered: Unmanaged memory load: [3CD6528]
		_3 = 0;
		rounds = num17;
		_2 = 1f;
		goto IL_057d;
	}

	[Token(Token = "0x6000D61")]
	[Address(RVA = "0x19B5664", Offset = "0x19B1664", Length = "0x198")]
	public void _0024xDYHdb(float _1)
	{
		float num;
		if (_1 < 0f)
		{
			_0024idRlWa = 0f;
			cylinderOpen = false;
			num = 0f;
		}
		else
		{
			float num2 = _1 - 1f;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			object obj = (double)_1 ^ 1.0;
			object obj2 = _1 ^ num2;
			object obj3 = obj & obj2;
			bool flag3 = (nint)obj3 < 0;
			bool flag4 = flag == flag3;
			object obj4 = !flag2;
			object obj5 = flag4 & obj4;
			object obj6 = ~obj5;
			num = ((obj6 != null) ? _1 : 1f);
			float num3 = num;
			// not recovered: Unmanaged memory load: [A1D90C]
			float num4 = num3 - 0f;
			bool flag5 = num4 < 0f;
			bool flag6 = num4 == 0f;
			float num5 = num;
			// not recovered: Unmanaged memory load: [A1D90C]
			object obj7 = num5 ^ 0;
			object obj8 = num ^ num4;
			object obj9 = obj7 & obj8;
			bool flag7 = (nint)obj9 < 0;
			_0024idRlWa = num;
			bool flag8 = flag5 == flag7;
			object obj10 = !flag6;
			bool flag9 = (byte)((flag8 & obj10) ? 1 : 0) != 0;
			cylinderOpen = flag9;
			float num6 = num;
			// not recovered: Unmanaged memory load: [A1DCDC]
			if (num6 > 0f)
			{
				float num7 = _0024idRlWa;
				// not recovered: Unmanaged memory load: [A1DCDC]
				bool flag10 = num7 < 0f;
				object obj11 = !flag10;
				float num8 = _0024idRlWa;
				// not recovered: Unmanaged memory load: [A1DCDC]
				float num9 = num8 - 0f;
				bool flag11 = num9 == 0f;
				object obj12 = !flag11;
				object obj13 = obj11 & obj12;
				if (obj13 == null)
				{
					// not recovered: Unmanaged memory load: [3CD6520]
					object _2 = 0;
					_0024tIFmql((string)_2);
					int _3 = _0024YigsTH;
					// not recovered: Unmanaged memory load: [A1E014]
					GunHands._0024HuNPDX(_3, 0.25f, 0f);
					return;
				}
			}
		}
		float num10 = _0024idRlWa;
		// not recovered: Unmanaged memory load: [A1DE4C]
		if (!(num10 > 0f))
		{
			return;
		}
		float num11 = num;
		// not recovered: Unmanaged memory load: [A1DE4C]
		bool flag12 = num11 < 0f;
		object obj14 = !flag12;
		float num12 = num;
		// not recovered: Unmanaged memory load: [A1DE4C]
		float num13 = num12 - 0f;
		bool flag13 = num13 == 0f;
		object obj15 = !flag13;
		object obj16 = obj14 & obj15;
		if (obj16 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD6508]
		object _4 = 0;
		_0024tIFmql((string)_4);
		int _5 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DF18]
		nint num14 = 0;
		// not recovered: Unmanaged memory load: [A1DBBC]
		GunHands._0024HuNPDX(_5, num14, 0f);
		if (~(_0024fUyTjw ? 1u : 0u) == 0)
		{
			bool flag14 = chamber == 0;
			object obj17 = !flag14;
			if (obj17 == null && _0024lLAqZq())
			{
				_0024fUyTjw = false;
				chamber = 1;
			}
		}
	}

	[Token(Token = "0x6000D62")]
	[Address(RVA = "0x19B57FC", Offset = "0x19B17FC", Length = "0x104")]
	public void _0024nelvsS(Vector3 _1)
	{
		_0024hFPFbW = _1;
		_0024dhriqo = true;
		if ((bool)tray)
		{
			Transform parent = tray.parent;
			if ((bool)parent)
			{
				Transform parent2 = beltPart.parent;
				Vector3 position = tray.position;
				object obj2 = default;
				object obj = obj2 - obj2;
				object obj4 = default;
				object obj3 = obj4 - obj4;
				Vector3 vector = _1 - _1;
				Vector3 vector2 = parent2.InverseTransformVector(vector);
				_0024cHUrPk = vector;
			}
		}
	}

	[Token(Token = "0x6000D63")]
	[Address(RVA = "0x19B5900", Offset = "0x19B1900", Length = "0xE4")]
	public bool _0024hdEHNP()
	{
		if (~(belted ? 1u : 0u) == 0 && ~(hasMag ? 1u : 0u) == 0 && rounds >= 1)
		{
			bool flag = (byte)(~(_0024CqJcLL ? 1u : 0u)) != 0;
			object obj = !flag;
			if (obj == null)
			{
				float num = _0024idRlWa;
				// not recovered: Unmanaged memory load: [A1D90C]
				if (num > 0f)
				{
					// not recovered: Unmanaged memory load: [3CD6528]
					object _ = 0;
					_0024CqJcLL = true;
					_0024dhriqo = false;
					_0024tIFmql((string)_);
					int _2 = _0024YigsTH;
					// not recovered: Unmanaged memory load: [A1DC98]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [A1E014]
					GunHands._0024HuNPDX(_2, num2, 0f);
					return true;
				}
			}
		}
		return false;
	}

	[Token(Token = "0x6000D64")]
	[Address(RVA = "0x19B59E4", Offset = "0x19B19E4", Length = "0x90")]
	public void _0024zPhPyB(float _1)
	{
		bool flag = _1 < 0f;
		float num = 0f;
		if (!flag)
		{
			bool flag2 = !((double)_1 > 1.0);
			num = _1;
			if (!flag2)
			{
				_0024Ywsolz = 1f;
				bool flag3 = (byte)(~(_0024ZDoQfO ? 1u : 0u)) != 0;
				object obj = !flag3;
				if (obj == null)
				{
					goto IL_014c;
				}
				return;
			}
		}
		_0024Ywsolz = num;
		float num2 = num;
		// not recovered: Unmanaged memory load: [A1DC24]
		if (num2 < 0f && _0024plpFXp)
		{
			_0024plpFXp = false;
		}
		if (~(_0024ZDoQfO ? 1u : 0u) == 0)
		{
			float num3 = num;
			// not recovered: Unmanaged memory load: [A1DDC8]
			if (num3 < 0f)
			{
				_0024ZDoQfO = false;
				_0024hbbHOW();
			}
			return;
		}
		float num4 = num;
		// not recovered: Unmanaged memory load: [A1D790]
		if (num4 > 0f)
		{
			goto IL_014c;
		}
		return;
		IL_014c:
		_0024ZDoQfO = true;
		_0024CXHeCc();
	}

	[Token(Token = "0x6000D65")]
	[Address(RVA = "0x19B5C68", Offset = "0x19B1C68", Length = "0x14")]
	public void _0024SNxNgT()
	{
		_0024VRPWtZ = false;
		if (~(_0024plpFXp ? 1u : 0u) == 0)
		{
			_0024plpFXp = false;
		}
	}

	[Token(Token = "0x6000D66")]
	[Address(RVA = "0x19B5C7C", Offset = "0x19B1C7C", Length = "0x10")]
	public void _0024ZCdTio()
	{
		if (~(_0024plpFXp ? 1u : 0u) == 0)
		{
			_0024plpFXp = false;
		}
	}

	[Token(Token = "0x6000D67")]
	[Address(RVA = "0x19B5A74", Offset = "0x19B1A74", Length = "0x104")]
	private void _0024CXHeCc()
	{
		// not recovered: Unmanaged memory load: [3CD64E0]
		object _ = 0;
		if (action != GunAction.Bolt)
		{
			// not recovered: Unmanaged memory load: [3CD64F0]
			_ = 0;
		}
		if (action == GunAction.Pump)
		{
			// not recovered: Unmanaged memory load: [3CD6510]
			_ = 0;
		}
		_0024tIFmql((string)_);
		_0024JexSWA = true;
		bool flag = chamber == 1;
		bool _2 = true;
		if (!flag)
		{
			if (chamber != 2)
			{
				goto IL_0096;
			}
			_2 = false;
		}
		_0024GaneBk(_2);
		goto IL_0096;
		IL_0096:
		chamber = 0;
		_0024fUyTjw = false;
		int _3 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DE08]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1E014]
		GunHands._0024HuNPDX(_3, num, 0f);
	}

	[Token(Token = "0x6000D68")]
	[Address(RVA = "0x19B5B78", Offset = "0x19B1B78", Length = "0xF0")]
	private void _0024hbbHOW()
	{
		// not recovered: Unmanaged memory load: [3CD64F8]
		object _ = 0;
		if (action != GunAction.Bolt)
		{
			// not recovered: Unmanaged memory load: [3CD64E8]
			_ = 0;
		}
		if (action == GunAction.Pump)
		{
			// not recovered: Unmanaged memory load: [3CD6518]
			_ = 0;
		}
		_0024tIFmql((string)_);
		bool flag = chamber == 0;
		object obj = !flag;
		if (obj == null && _0024lLAqZq())
		{
			chamber = 1;
		}
		int _2 = _0024YigsTH;
		// not recovered: Unmanaged memory load: [A1DC98]
		nint num = 0;
		// not recovered: Unmanaged memory load: [A1E014]
		GunHands._0024HuNPDX(_2, num, 0f);
	}

	[Token(Token = "0x6000D69")]
	[Address(RVA = "0x19B5C8C", Offset = "0x19B1C8C", Length = "0xBC")]
	public void _0024rGxZCQ(int _1, int _2, int _3)
	{
		int num = _3 >> 1;
		int num2 = num & 1;
		int num3 = _3 & 1;
		int num4 = _3 >> 3;
		bool _4 = (byte)(num4 & 1) != 0;
		hasMag = (byte)num3 != 0;
		int num5 = _3 >> 2;
		int num6 = num5 & 1;
		cylinderOpen = (byte)num2 != 0;
		_0024CqJcLL = (byte)num6 != 0;
		// not recovered: Not implemented instruction: "Instruction SMIN not yet implemented."
		// not recovered: Not implemented instruction: "Instruction SMAX not yet implemented."
		rounds = _1;
		_0024ULcJPC(_4, 1f);
		int num7 = _3 >> 4;
		bool _5 = (byte)(num7 & 1) != 0;
		_0024AByZjD(_5);
		double num8;
		if (~(belted ? 1u : 0u) != 0)
		{
			num8 = 0.0;
		}
		else
		{
			num8 = (cylinderOpen ? 1.0 : 0.0);
		}
		_0024idRlWa = (float)num8;
		float time = Time.time;
		_0024CyNfqD = false;
		_0024ZMXQXR = false;
		_0024IiLNMd = 0f;
		float num9 = time + 1.5f;
		_0024rktQeL = num9;
	}

	[Token(Token = "0x6000D6A")]
	[Address(RVA = "0x19B5D48", Offset = "0x19B1D48", Length = "0x3B0")]
	public void _0024rqbabE(float _1, float _2, bool _3, bool _4, bool _5, bool _6, float _7, bool _8, bool _9)
	{
		bool flag = (byte)(~(_0024TMCnlJ ? 1u : 0u)) != 0;
		Quaternion quaternion2 = default;
		Quaternion quaternion = quaternion2;
		bool flag2 = _5;
		float num = _7;
		int num2 = (_4 ? 1 : 0);
		bool flag3 = _3;
		GunMag gunMag = (GunMag)(object)this;
		if (!flag)
		{
			bool flag4 = !_8;
			quaternion = quaternion2;
			flag2 = _5;
			num = _7;
			num2 = (_4 ? 1 : 0);
			flag3 = _3;
			gunMag = (GunMag)(object)this;
			if (!flag4)
			{
				bool flag5 = !_3;
				object obj = !flag5;
				quaternion = quaternion2;
				flag2 = _5;
				num = _7;
				num2 = (_4 ? 1 : 0);
				flag3 = _3;
				gunMag = (GunMag)(object)this;
				if (obj == null)
				{
					bool flag6 = !_4;
					object obj2 = !flag6;
					quaternion = quaternion2;
					flag2 = _5;
					num = _7;
					num2 = (_4 ? 1 : 0);
					flag3 = _3;
					gunMag = (GunMag)(object)this;
					if (obj2 == null)
					{
						bool flag7 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
						quaternion = quaternion2;
						flag2 = _5;
						num = _7;
						num2 = (_4 ? 1 : 0);
						flag3 = _3;
						gunMag = (GunMag)(object)this;
						if (!flag7)
						{
							float num3 = _0024IiLNMd;
							// not recovered: Unmanaged memory load: [A1DF48]
							bool flag8 = !(num3 > 0f);
							quaternion = quaternion2;
							flag2 = _5;
							num = _7;
							num2 = (_4 ? 1 : 0);
							flag3 = _3;
							gunMag = (GunMag)(object)this;
							if (!flag8)
							{
								// not recovered: Unmanaged memory load: [3CD52E0]
								object obj3 = 0;
								object obj4 = obj3;
								// not recovered: Unmanaged memory load: [v479 @ X9_v11+98]
								object obj5 = 0;
								bool flag9 = (UnityEngine.Object)obj5;
								bool flag10 = !flag9;
								quaternion = quaternion2;
								flag2 = _5;
								num = _7;
								num2 = (_4 ? 1 : 0);
								flag3 = false;
								gunMag = (GunMag)flag9;
								if (!flag10)
								{
									object obj6 = obj3;
									// not recovered: Unmanaged memory load: [v512 @ X8_v46+98]
									object obj7 = 0;
									Vector3 position = magazine.position;
									Quaternion rotation = magazine.rotation;
									GunMag gunMag2 = ((Armory)obj7)._0024MekUZw(typeIndex, (Vector3)_0024IiLNMd, (Quaternion)_0024IiLNMd, 0);
									bool flag11 = gunMag2;
									bool flag12 = !flag11;
									quaternion = (Quaternion)_0024IiLNMd;
									flag2 = false;
									num = _7;
									num2 = 0;
									Quaternion quaternion3 = quaternion2;
									Quaternion quaternion4 = quaternion2;
									float num4 = _7;
									// not recovered: Unmanaged memory load: [A1DF48]
									object obj8 = 0;
									flag3 = false;
									gunMag = (GunMag)flag11;
									if (!flag12)
									{
										gunMag2.despawnAfter = 6f;
										Transform transform = base.transform;
										Vector3 up = transform.up;
										// not recovered: Unmanaged memory load: [A1DCA4]
										quaternion = (Quaternion)0;
										float num5 = _0024IiLNMd;
										// not recovered: Unmanaged memory load: [A1DCA4]
										Vector3 _10 = (Vector3)(num5 * 0);
										float num6 = _7;
										// not recovered: Unmanaged memory load: [A1DCA4]
										num = num6 * 0f;
										gunMag2._0024hZESaB(_10);
										flag2 = false;
										num2 = 0;
										quaternion3 = quaternion2;
										quaternion4 = quaternion2;
										num4 = _7;
										// not recovered: Unmanaged memory load: [A1DF48]
										obj8 = 0;
										flag3 = false;
										gunMag = gunMag2;
									}
								}
							}
						}
					}
				}
			}
		}
		_0024TMCnlJ = true;
		object obj15;
		if (_8)
		{
			// not recovered: Unmanaged memory load: [A1D790]
			if (_1 > 0f)
			{
				float num7 = _0024TDDdev;
				// not recovered: Unmanaged memory load: [A1D790]
				bool flag13 = num7 < 0f;
				object obj9 = !flag13;
				float num8 = _0024TDDdev;
				// not recovered: Unmanaged memory load: [A1D790]
				float num9 = num8 - 0f;
				bool flag14 = num9 == 0f;
				object obj10 = ~obj9;
				object obj11 = obj10 | flag14;
				if (obj11 != null)
				{
					// not recovered: Method not found @3AE3BE0
					return;
				}
			}
			// not recovered: Unmanaged memory load: [A1DDC8]
			if (_1 < 0f)
			{
				float num10 = _0024TDDdev;
				// not recovered: Unmanaged memory load: [A1DDC8]
				if (!(num10 < 0f))
				{
					// not recovered: Unmanaged memory load: [3CD64E8]
					object obj12 = 0;
					if (action == GunAction.Bolt)
					{
						// not recovered: Unmanaged memory load: [3CD64F8]
						obj12 = 0;
					}
					if (action == GunAction.Pump)
					{
						// not recovered: Unmanaged memory load: [3CD6518]
						obj12 = 0;
					}
					object _11 = obj12;
					// not recovered: Unmanaged memory load: [A1D960]
					_0024tIFmql((string)_11, 0f);
				}
			}
			if (_3)
			{
				bool flag15 = (byte)(~(hasMag ? 1u : 0u)) != 0;
				object obj13 = !flag15;
				if (obj13 == null)
				{
					bool flag16 = feed == GunFeed.Magazine;
					object obj14 = !flag16;
					if (obj14 == null)
					{
						// not recovered: Unmanaged memory load: [3CD6500]
						obj15 = 0;
						goto IL_0787;
					}
				}
			}
			else if (~(hasMag ? 1u : 0u) == 0)
			{
				bool flag17 = feed == GunFeed.Magazine;
				object obj16 = !flag17;
				if (obj16 == null)
				{
					// not recovered: Unmanaged memory load: [3CD63E8]
					obj15 = 0;
					goto IL_0787;
				}
			}
		}
		goto IL_05ff;
		IL_0787:
		object _12 = obj15;
		// not recovered: Unmanaged memory load: [A1D960]
		_0024tIFmql((string)_12, 0f);
		goto IL_05ff;
		IL_05ff:
		_0024TDDdev = _1;
		_0024Ywsolz = _1;
		hasMag = _3;
		bool flag22;
		if (_4)
		{
			bool flag18 = _2 < 0f;
			bool flag19 = _2 == 0f;
			object obj17 = _2 ^ _2;
			object obj18 = _2 & obj17;
			bool flag20 = (nint)obj18 < 0;
			object obj19 = (_3 ? 1 : 0) ^ 1;
			bool flag21 = flag18 == flag20;
			object obj20 = !flag19;
			object obj21 = flag21 & obj20;
			flag22 = (byte)(obj21 & obj19) != 0;
		}
		else
		{
			flag22 = false;
		}
		_0024CyNfqD = flag22;
		cylinderOpen = _5;
		_0024ZMXQXR = false;
		_0024IiLNMd = _2;
		_0024lavlVX = _6;
		_0024CqJcLL = _9;
		_0024slufuB = _7;
	}

	[Token(Token = "0x6000D6B")]
	[Address(RVA = "0x19B60F8", Offset = "0x19B20F8", Length = "0x30")]
	public void _0024hoTFwO()
	{
		_0024TMCnlJ = false;
		float time = Time.time;
		_0024CyNfqD = false;
		_0024IiLNMd = 0f;
		float num = time + 1.5f;
		_0024rktQeL = num;
	}

	[Token(Token = "0x6000D6D")]
	[Address(RVA = "0x19B6130", Offset = "0x19B2130", Length = "0x128")]
	public void _0024lMBnxl(bool _1)
	{
		if (_0024POjTQl == _1)
		{
			return;
		}
		Renderer[] array = _0024SaqyTx;
		_0024POjTQl = _1;
		bool flag = _0024SaqyTx == null;
		object obj = !flag;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD5350]
			object obj2 = 0;
			// not recovered: Method not found @1E46280
			Renderer[] array2 = default;
			_0024SaqyTx = array2;
			object obj3 = this + 1152;
			// not recovered: Method not found @1833880
			array = _0024SaqyTx;
		}
		if (array.Length < 1)
		{
			return;
		}
		object obj4 = array.Length & 0xFFFFFFFFL;
		object obj5 = array + 32;
		object obj6 = 0;
		object obj7 = 0;
		while (true)
		{
			bool flag2 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4);
			object obj8 = !flag2;
			if (obj8 != null)
			{
				break;
			}
			bool flag3 = obj6 == null;
			object obj9 = !flag3;
			if (obj9 == null)
			{
				obj6 = 1;
			}
			// not recovered: Unmanaged memory load: [v63 @ X25_v4+v199 @ X22_v6*8]
			if ((bool)(UnityEngine.Object)0)
			{
				// not recovered: Unmanaged memory load: [v63 @ X25_v4+v199 @ X22_v6*8]
				((Renderer)0).forceRenderingOff = _1;
			}
			obj4 = array.Length;
			obj7++;
			if ((nint)obj7 >= array.Length)
			{
				return;
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000D6E")]
	[Address(RVA = "0x19B6258", Offset = "0x19B2258", Length = "0x2C0")]
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		bool flag = (byte)(~(_0024ZMXQXR ? 1u : 0u)) != 0;
		float num = deltaTime;
		double num4 = default;
		if (!flag)
		{
			float num2 = deltaTime + _0024qsHfye;
			float num3 = num2;
			// not recovered: Unmanaged memory load: [A1DD50]
			num = num3 / 0f;
			_0024qsHfye = num2;
			if (num < 0f)
			{
				_0024IiLNMd = 0f;
				num4 = num2;
			}
			else
			{
				if ((double)num > 1.0)
				{
					_0024IiLNMd = 1f;
				}
				else
				{
					_0024IiLNMd = num;
					bool flag2 = (double)num < 1.0;
					num4 = 1.0;
					if (flag2)
					{
						goto IL_00f4;
					}
				}
				_0024IlCeuL();
				num4 = 1.0;
			}
		}
		goto IL_00f4;
		IL_06a6:
		float num5;
		float num6;
		if (num5 > num6)
		{
			return;
		}
		goto IL_0559;
		IL_00f4:
		if (~(_0024TMCnlJ ? 1u : 0u) == 0)
		{
			Camera main = Camera.main;
			if (!main)
			{
				goto IL_0559;
			}
			Transform transform = main.transform;
			Vector3 position = transform.position;
			Transform transform2 = base.transform;
			Vector3 position2 = transform2.position;
			float num7 = num - num;
			double num8 = num4 - num4;
			object obj2 = default;
			object obj = obj2 - obj2;
			float num9 = num7 * num7;
			double num10 = num8 * num8;
			float num11 = num9 + (float)num10;
			object obj3 = obj * obj;
			num5 = (float)obj3 + num11;
			num6 = 1.1346903E+09f;
			goto IL_06a6;
		}
		if (~(belted ? 1u : 0u) == 0)
		{
			bool flag3 = (byte)(~(_0024upFznL ? 1u : 0u)) != 0;
			object obj4 = !flag3;
			if (obj4 == null && _0024idRlWa > 0f && (double)_0024idRlWa < 1.0)
			{
				double num12 = (double)_0024idRlWa - 0.5;
				bool flag4 = num12 < 0.0;
				bool flag5 = num12 == 0.0;
				object obj5 = (double)_0024idRlWa ^ 0.5;
				object obj6 = (double)_0024idRlWa ^ num12;
				object obj7 = obj5 & obj6;
				bool flag6 = (nint)obj7 < 0;
				bool flag7 = flag4 == flag6;
				object obj8 = !flag5;
				object obj9 = flag7 & obj8;
				object obj10 = ~obj9;
				double num13 = ((obj10 != null) ? 0.0 : 1.0);
				float num14 = deltaTime * 6f;
				float num15 = deltaTime * 6f;
				float num16 = 0f - num15;
				double num17 = num13 - (double)_0024idRlWa;
				bool flag8 = num17 < 0.0;
				object obj11 = num17 ^ num17;
				object obj12 = num17 & obj11;
				bool flag9 = (nint)obj12 < 0;
				bool flag10 = flag8 == flag9;
				object obj13 = !flag10;
				object obj14 = ~obj13;
				float num18 = ((obj14 != null) ? num14 : num16);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float _ = _0024idRlWa + num18;
				bool flag11 = num16 < num14;
				object obj15 = !flag11;
				float num19 = num16 - num14;
				bool flag12 = num19 == 0f;
				object obj16 = !flag12;
				object obj17 = obj15 & obj16;
				object obj18 = ~obj17;
				if (obj18 != null)
				{
					_ = (float)num13;
				}
				_0024xDYHdb(_);
			}
		}
		bool flag13 = (byte)(~(_0024VRPWtZ ? 1u : 0u)) != 0;
		object obj19 = !flag13;
		if (obj19 == null && ~(_0024plpFXp ? 1u : 0u) != 0 && ~(rackSprings ? 1u : 0u) == 0 && _0024Ywsolz > 0f)
		{
			float num20 = deltaTime * 14f;
			float num21 = deltaTime * 14f;
			float num22 = 0f - num21;
			float num23 = 0f - _0024Ywsolz;
			bool flag14 = num23 < 0f;
			object obj20 = num23 ^ num23;
			object obj21 = num23 & obj20;
			bool flag15 = (nint)obj21 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag16 = flag14 == flag15;
			object obj22 = !flag16;
			object obj23 = ~obj22;
			if (obj23 != null)
			{
				num22 = num20;
			}
			bool flag17 = num23 < num20;
			object obj24 = !flag17;
			float num24 = num23 - num20;
			bool flag18 = num24 == 0f;
			float _2 = _0024Ywsolz + num22;
			object obj25 = !flag18;
			object obj26 = obj24 & obj25;
			object obj27 = ~obj26;
			if (obj27 != null)
			{
				_2 = 0f;
			}
			_0024zPhPyB(_2);
		}
		float num25 = deltaTime * 16f;
		float num26 = deltaTime * 16f;
		float num27 = 0f - num26;
		float num28 = 0f - _0024tnThJF;
		bool flag19 = num28 < 0f;
		object obj28 = num28 ^ num28;
		object obj29 = num28 & obj28;
		bool flag20 = (nint)obj29 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag21 = flag19 == flag20;
		object obj30 = !flag21;
		object obj31 = ~obj30;
		if (obj31 != null)
		{
			num27 = num25;
		}
		bool flag22 = num28 < num25;
		object obj32 = !flag22;
		float num29 = num28 - num25;
		bool flag23 = num29 == 0f;
		float num30 = _0024tnThJF + num27;
		object obj33 = !flag23;
		object obj34 = obj32 & obj33;
		object obj35 = ~obj34;
		float num31 = ((obj35 != null) ? 0f : num30);
		_0024tnThJF = num31;
		if ((int)(_0024YigsTH & 0x80000000L) != 0)
		{
			bool flag24 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
			object obj36 = !flag24;
			if (obj36 == null)
			{
				bool flag25 = (byte)(~(_0024ZMXQXR ? 1u : 0u)) != 0;
				object obj37 = !flag25;
				if (obj37 == null)
				{
					bool flag26 = (byte)(~(_0024VRPWtZ ? 1u : 0u)) != 0;
					object obj38 = !flag26;
					if (obj38 == null && ~(_0024upFznL ? 1u : 0u) != 0)
					{
						goto IL_08b1;
					}
				}
			}
		}
		float time = Time.time;
		float num32 = time + 1.5f;
		_0024rktQeL = num32;
		goto IL_08b1;
		IL_0559:
		_0024dPmasV(deltaTime);
		return;
		IL_08b1:
		num5 = Time.time;
		num6 = _0024rktQeL;
		goto IL_06a6;
	}

	[Token(Token = "0x6000D6F")]
	[Address(RVA = "0x19B6518", Offset = "0x19B2518", Length = "0x22C")]
	private void _0024lFliOr(float _1)
	{
		if (!_0024hvfkkL)
		{
			return;
		}
		_0024MhBRPw = _0024IiLNMd;
		bool flag = !(_1 > 0f);
		float num = 0f;
		object obj = 1;
		if (!flag)
		{
			bool flag2 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
			num = 0f;
			obj = 1;
			if (!flag2)
			{
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num2 = _0024IiLNMd / _1;
				// not recovered: Unmanaged memory load: [A1DAC0]
				bool flag3 = !(num2 > 0f);
				num = 0f;
				obj = 1;
				if (!flag3)
				{
					num = slideVolume;
					obj = 0;
				}
			}
		}
		float num3 = _0024hvfkkL.volume;
		bool flag4 = obj == null;
		object obj2 = !flag4;
		object obj3 = ~obj2;
		double num4 = ((obj3 != null) ? 4.0 : 2.5);
		float num5 = num - num3;
		double num6 = num4 * (double)_1;
		double num7 = num4 * (double)_1;
		double num8 = 0.0 - num7;
		bool flag5 = num5 < 0f;
		object obj4 = num5 ^ num5;
		object obj5 = num5 & obj4;
		bool flag6 = (nint)obj5 < 0;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag7 = flag5 == flag6;
		object obj6 = !flag7;
		object obj7 = ~obj6;
		if (obj7 != null)
		{
			num8 = num6;
		}
		bool flag8 = (double)num5 < num6;
		object obj8 = !flag8;
		float num9 = num5 - (float)num6;
		bool flag9 = num9 == 0f;
		float num10 = num3 + (float)num8;
		object obj9 = !flag9;
		object obj10 = obj8 & obj9;
		object obj11 = ~obj10;
		if (obj11 != null)
		{
			num10 = num;
		}
		_0024hvfkkL.volume = num10;
		float num11 = _0024hvfkkL.volume;
		// not recovered: Unmanaged memory load: [A1DFD4]
		if (num11 > 0f)
		{
			bool isPlaying = _0024hvfkkL.isPlaying;
			bool flag10 = !isPlaying;
			object obj12 = !flag10;
			if (obj12 == null)
			{
				_0024hvfkkL.Play();
			}
		}
		else if (_0024hvfkkL.isPlaying)
		{
			if (~(_0024CyNfqD ? 1u : 0u) == 0)
			{
				_0024hvfkkL.Pause();
			}
			else
			{
				_0024hvfkkL.Stop();
				_0024hvfkkL.time = 0f;
			}
		}
		object obj13 = obj ^ 1;
		if (_0024CyNfqD)
		{
			obj13 = 1;
		}
		object obj14 = obj13 & 1;
		bool flag11 = obj14 == null;
		object obj15 = !flag11;
		if (obj15 != null)
		{
			return;
		}
		float num12 = _0024hvfkkL.volume;
		if (num12 > 0f && ~(hasMag ? 1u : 0u) == 0)
		{
			float num13 = _0024hvfkkL.volume;
			float num14 = _1 * 6f;
			float num15 = _1 * 6f;
			float num16 = 0f - num15;
			float num17 = 0f - num13;
			bool flag12 = num17 < 0f;
			object obj16 = num17 ^ num17;
			object obj17 = num17 & obj16;
			bool flag13 = (nint)obj17 < 0;
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			bool flag14 = flag12 == flag13;
			object obj18 = !flag14;
			object obj19 = ~obj18;
			if (obj19 != null)
			{
				num16 = num14;
			}
			bool flag15 = num17 < num14;
			object obj20 = !flag15;
			float num18 = num17 - num14;
			bool flag16 = num18 == 0f;
			float num19 = num13 + num16;
			object obj21 = !flag16;
			object obj22 = obj20 & obj21;
			object obj23 = ~obj22;
			if (obj23 != null)
			{
				num19 = 0f;
			}
			_0024hvfkkL.volume = num19;
		}
	}

	[Token(Token = "0x6000D70")]
	[Address(RVA = "0x19B6744", Offset = "0x19B2744", Length = "0x5C8")]
	private void _0024nVaCVH(float _1)
	{
		float num4 = default;
		float num6 = default;
		Vector3 euler = default;
		if ((bool)cover)
		{
			float num9;
			if (~(_0024TMCnlJ ? 1u : 0u) == 0)
			{
				double num = (cylinderOpen ? 1.0 : 0.0);
				float num2 = _1 * 6f;
				float num3 = _1 * 6f;
				num4 = 0f - num3;
				double num5 = num - (double)_0024idRlWa;
				bool flag = num5 < 0.0;
				object obj = num5 ^ num5;
				object obj2 = num5 & obj;
				bool flag2 = (nint)obj2 < 0;
				bool flag3 = flag == flag2;
				object obj3 = !flag3;
				object obj4 = ~obj3;
				num6 = ((obj4 != null) ? num2 : num4);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num7 = _0024idRlWa + num6;
				bool flag4 = num4 < num2;
				object obj5 = !flag4;
				float num8 = num4 - num2;
				bool flag5 = num8 == 0f;
				object obj6 = !flag5;
				object obj7 = obj5 & obj6;
				object obj8 = ~obj7;
				if (obj8 == null)
				{
					num = num7;
				}
				_0024idRlWa = (float)num;
				num9 = (float)num;
			}
			else
			{
				num9 = _0024idRlWa;
			}
			float num10 = coverAngle * num9;
			// not recovered: Unmanaged memory load: [A1DFD0]
			Vector3 vector = (Vector3)(num10 * 0);
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3E4]
			float num11 = 0f * num4;
			object obj9 = _0024HSScGz * vector;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3E4]
			float num12 = 0f * num6;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3E0]
			float num13 = 0f * num4;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3E4]
			object obj10 = 0 * vector;
			float num14 = (float)_0024HSScGz * num4;
			float num15 = num11 - (float)obj9;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3DC]
			nint num16 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj11 = num16 * 0;
			float num17 = num12 + num13;
			Quaternion quaternion2 = _0024HSScGz;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj12 = quaternion2 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3E0]
			nint num18 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj13 = num18 * 0;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3DC]
			object obj14 = 0 * vector;
			float num19 = (float)obj10 + num14;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3DC]
			float num20 = 0f * num6;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3E0]
			float num21 = 0f * num6;
			float num22 = num15 - (float)obj11;
			float num23 = (float)obj12 + num17;
			float num24 = num20 + num19;
			num4 = num22 - num21;
			num6 = num23 - (float)obj14;
			Quaternion localRotation = (Quaternion)(num24 - obj13);
			cover.localRotation = localRotation;
			euler = vector;
		}
		if (!beltPart)
		{
			return;
		}
		bool flag6;
		if (~(hasMag ? 1u : 0u) == 0)
		{
			if (~(_0024TMCnlJ ? 1u : 0u) == 0)
			{
				flag6 = _0024lavlVX;
			}
			else
			{
				bool flag7 = rounds < 0;
				bool flag8 = rounds == 0;
				int num25 = rounds ^ rounds;
				int num26 = rounds & num25;
				bool flag9 = num26 < 0;
				bool flag10 = flag7 == flag9;
				object obj15 = !flag8;
				bool flag11 = (byte)((flag10 & obj15) ? 1 : 0) != 0;
				flag6 = flag11;
			}
		}
		else
		{
			flag6 = false;
		}
		bool flag12 = !flag6;
		bool flag13 = !flag12;
		bool flag14 = chain;
		bool flag15 = !flag14;
		bool flag16 = flag13;
		if (!flag15)
		{
			int num27 = _0024mdCtwW;
			if (_0024mdCtwW != _0024NUSUFs)
			{
				chain._0024zBUgCG();
				num27 = _0024mdCtwW;
			}
			_0024NUSUFs = num27;
			if (flag6)
			{
				int _2;
				if (~(_0024TMCnlJ ? 1u : 0u) == 0)
				{
					bool flag17 = (object)chain == null;
					object obj16 = !flag17;
					_2 = 99;
					if (obj16 == null)
					{
						throw new NullReferenceException();
					}
				}
				else
				{
					_2 = rounds;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+418]
				num6 = 0f;
				bool flag18 = !_0024dhriqo;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+41C]
				num4 = 0f;
				bool _3 = !flag18;
				bool flag19 = !_0024CqJcLL;
				bool _4 = !flag19;
				chain._0024Lfpris(_1, _4, _3, _0024hFPFbW, _2);
				BeltChain beltChain = chain;
				bool flag20 = !beltChain._0024sMOOyS;
				flag16 = flag20;
			}
			else
			{
				chain._0024jlNafZ();
				flag16 = false;
			}
		}
		GameObject gameObject = beltPart.gameObject;
		bool activeSelf = gameObject.activeSelf;
		if (flag16 != activeSelf)
		{
			GameObject gameObject2 = beltPart.gameObject;
			gameObject2.SetActive(flag16);
		}
		bool flag21 = chain;
		object obj17 = !flag21;
		object obj18 = flag16 & obj17;
		if ((nint)obj18 != 1)
		{
			return;
		}
		if (~(_0024dhriqo ? 1u : 0u) != 0 || ~(_0024CqJcLL ? 1u : 0u) == 0)
		{
			double num28 = (_0024CqJcLL ? 1.0 : 0.0);
			float num29 = _1 * 7f;
			float num30 = _1 * 7f;
			float num31 = 0f - num30;
			double num32 = num28 - (double)_0024cIbxMy;
			bool flag22 = num32 < 0.0;
			object obj19 = num32 ^ num32;
			object obj20 = num32 & obj19;
			bool flag23 = (nint)obj20 < 0;
			bool flag24 = flag22 == flag23;
			object obj21 = !flag24;
			object obj22 = ~obj21;
			float num33 = ((obj22 != null) ? num29 : num31);
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			float num34 = _0024cIbxMy + num33;
			bool flag25 = num31 < num29;
			object obj23 = !flag25;
			float num35 = num31 - num29;
			bool flag26 = num35 == 0f;
			object obj24 = !flag26;
			object obj25 = obj23 & obj24;
			object obj26 = ~obj25;
			if (obj26 == null)
			{
				num28 = num34;
			}
			_0024cIbxMy = (float)num28;
			double num36 = 1.0 - num28;
			object obj27 = this + 476;
			object obj29 = default;
			object obj28 = obj27 * obj29;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+1E4]
			double num37 = 0.0 * num36;
			Vector3 localPosition = _0024avArnZ + obj28;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3F0]
			double num38 = 0.0 + num37;
			beltPart.localPosition = localPosition;
			double num39 = 1.0 - (double)_0024cIbxMy;
			double num40 = (double)beltHangTurn * num39;
			double num41 = num40;
			// not recovered: Unmanaged memory load: [A1DFD0]
			double num42 = num41 * 0.0;
			Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+400]
			double num43 = 0.0 * num42;
			object obj30 = _0024VDiVqQ * _0024avArnZ;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3FC]
			nint num44 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj31 = num44 * 0;
			double num45 = num43 + (double)obj30;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3F8]
			double num46 = 0.0 * num38;
			double num47 = num46 + num45;
			Quaternion localRotation2 = (Quaternion)(num47 - obj31);
			beltPart.localRotation = localRotation2;
		}
		else
		{
			Vector3 vector2 = _0024cHUrPk;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+410]
			float num48 = 0f;
			object obj32 = _0024cHUrPk * _0024cHUrPk;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+410]
			float num49 = 0f;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+410]
			float num50 = num49 * 0f;
			// not recovered: Not implemented instruction: "Instruction FADDP not yet implemented."
			float num51 = num50 + (float)obj32;
			// not recovered: Unmanaged memory load: [A1DADC]
			if (num51 > 0f)
			{
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				// not recovered: Unmanaged memory load: [A1D9F8]
				num4 = 0f;
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				float num52 = (float)_0024cHUrPk / num50;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+410]
				float num53 = 0f;
				// not recovered: Unmanaged memory load: [A1DADC]
				float num54 = num53 / 0f;
				vector2 = (Vector3)(num52 * num6);
				float num55 = num54;
				// not recovered: Unmanaged memory load: [A1D9F8]
				num48 = num55 * 0f;
			}
			Vector3 localPosition2 = _0024avArnZ + vector2;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3F0]
			float num56 = 0f + num48;
			beltPart.localPosition = localPosition2;
			float num57 = beltHangTurn;
			// not recovered: Unmanaged memory load: [A1DF3C]
			float num58 = num57 * 0f;
			float num59 = num58;
			// not recovered: Unmanaged memory load: [A1DFD0]
			float num60 = num59 * 0f;
			Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+400]
			float num61 = 0f * num60;
			float num62 = (float)_0024VDiVqQ * num4;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3FC]
			nint num63 = 0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj33 = num63 * 0;
			float num64 = num61 + num62;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3F8]
			float num65 = 0f * num56;
			float num66 = num65 + num64;
			Quaternion localRotation3 = (Quaternion)(num66 - obj33);
			beltPart.localRotation = localRotation3;
			_0024cIbxMy = 0f;
		}
	}

	[Token(Token = "0x6000D71")]
	[Address(RVA = "0x19B6D0C", Offset = "0x19B2D0C", Length = "0x160")]
	private void _0024BzmDrx(float _1)
	{
		double num = (_0024LvIKCD ? 1.0 : 0.0);
		if ((double)_0024bLxmmn == num)
		{
			return;
		}
		double num2 = num - (double)_0024bLxmmn;
		float num3 = _1 * 5f;
		float num4 = _1 * 5f;
		float num5 = 0f - num4;
		// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
		bool flag = num2 < 0.0;
		object obj = num2 ^ num2;
		object obj2 = num2 & obj;
		bool flag2 = (nint)obj2 < 0;
		bool flag3 = flag == flag2;
		object obj3 = !flag3;
		object obj4 = ~obj3;
		if (obj4 != null)
		{
			num5 = num3;
		}
		bool flag4 = 5.0 < (double)num3;
		object obj5 = !flag4;
		double num6 = 5.0 - (double)num3;
		bool flag5 = num6 == 0.0;
		float num7 = _0024bLxmmn + num5;
		object obj6 = !flag5;
		object obj7 = obj5 & obj6;
		object obj8 = ~obj7;
		double num8 = ((obj8 != null) ? num : ((double)num7));
		bool flag6 = num8 < 0.0;
		_0024bLxmmn = (float)num8;
		double num9 = 0.0;
		if (!flag6)
		{
			bool flag7 = !(num8 > 1.0);
			num9 = num8;
			if (!flag7)
			{
				num9 = 1.0;
			}
		}
		Transform[] array = irons;
		if (irons != null)
		{
			double num10 = num9 + num9;
			double num11 = num9 * 3.0;
			double num12 = num9 * num10;
			double num13 = num9 * num11;
			double num14 = num9 * num12;
			double num15 = num13 - num14;
			double num16 = 1.0 - num15;
			double num17 = num16 * 0.0;
			double num18 = num15 + num17;
			double num19 = num18 * 1119092736.0;
			// not recovered: Unmanaged memory load: [A1DFD0]
			Quaternion localRotation = (Quaternion)(num19 * 0);
			Vector3 euler = default;
			Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
			if ((object)array[0] != null)
			{
				array[0].localRotation = localRotation;
				Transform[] array2 = irons;
				if (irons != null)
				{
					// not recovered: Unmanaged memory load: [A1DCA0]
					Quaternion localRotation2 = (Quaternion)(num19 * 0);
					Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
					if ((object)array2[1] != null)
					{
						array2[1].localRotation = localRotation2;
						return;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000D72")]
	[Address(RVA = "0x19B0D60", Offset = "0x19ACD60", Length = "0xB90")]
	private void _0024dPmasV(float _1)
	{
		_0024lFliOr(_1);
		float num = _0024Ywsolz - _0024tnThJF;
		bool flag = num < 0f;
		bool flag2 = num == 0f;
		object obj = _0024Ywsolz ^ _0024tnThJF;
		object obj2 = _0024Ywsolz ^ num;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		object obj6 = ~obj5;
		float num2 = ((obj6 != null) ? _0024tnThJF : _0024Ywsolz);
		object obj11 = default;
		double num13 = default;
		object obj13 = default;
		double num15 = default;
		Vector3 euler = default;
		float num31 = default;
		double num41 = default;
		double num42 = default;
		if ((bool)movingPart)
		{
			bool flag5 = boltTurn == 0f;
			double num3 = 0.0;
			double num4 = num2;
			if (!flag5)
			{
				float num5 = num2;
				// not recovered: Unmanaged memory load: [A1DEB0]
				float num6 = num5 / 0f;
				bool flag6 = num6 < 0f;
				num3 = 0.0;
				if (!flag6)
				{
					bool flag7 = !((double)num6 > 1.0);
					num3 = num6;
					if (!flag7)
					{
						num3 = 1.0;
					}
				}
				float num7 = num2;
				// not recovered: Unmanaged memory load: [A1DEC4]
				float num8 = num7 + 0f;
				double num9 = num8;
				// not recovered: Unmanaged memory load: [A1D714]
				double num10 = num9 / 0.0;
				bool flag8 = num10 < 0.0;
				num4 = 0.0;
				if (!flag8)
				{
					bool flag9 = num10 > 1.0;
					num4 = 1.0;
					if (!flag9)
					{
						num4 = num10;
					}
				}
			}
			if ((object)movingPart == null)
			{
				goto IL_184a;
			}
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj7 = 0;
			float num11 = rackTravel / _0024RngQpQ;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [v273 @ X8_v71+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v182 @ X8_v72+54]
			object obj10 = 0 * obj11;
			// not recovered: Unmanaged memory load: [v182 @ X8_v72+5C]
			float num12 = 0f * num11;
			num13 = (double)_0024hAJoxj;
			object obj12 = obj10 * obj13;
			double num14 = num4 * (double)num12;
			Vector3 localPosition = _0024hAJoxj + obj12;
			// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2C8]
			num15 = 0.0 + num14;
			movingPart.localPosition = localPosition;
			if (boltTurn != 0f)
			{
				double num16 = num3 * (double)boltTurn;
				double num17 = num16;
				// not recovered: Unmanaged memory load: [A1DFD0]
				double num18 = num17 * 0.0;
				Quaternion quaternion = Quaternion.Internal_FromEulerRad(in euler);
				if ((object)movingPart == null)
				{
					goto IL_184a;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D4]
				double num19 = 0.0 * (double)_0024hAJoxj;
				double num20 = (double)_0024OCgxMQ * num18;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D4]
				double num21 = 0.0 * num15;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D0]
				double num22 = 0.0 * (double)_0024hAJoxj;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D4]
				nint num23 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj14 = num23 * 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3CC]
				double num24 = 0.0 * (double)_0024hAJoxj;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D4]
				double num25 = 0.0 * num18;
				double num26 = (double)_0024OCgxMQ * (double)_0024hAJoxj;
				double num27 = num19 - num20;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3CC]
				nint num28 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj15 = num28 * 0;
				double num29 = num21 + num22;
				float num30 = (float)_0024OCgxMQ;
				// not recovered: Unmanaged memory load: [A1DFD0]
				num31 = num30 * 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D0]
				nint num32 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj16 = num32 * 0;
				double num33 = (double)obj14 + num24;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D0]
				double num34 = 0.0 * num18;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3CC]
				double num35 = 0.0 * num18;
				double num36 = num25 + num26;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3CC]
				double num37 = 0.0 * num15;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3D0]
				double num38 = 0.0 * num15;
				double num39 = num27 - (double)obj15;
				double num40 = (double)num31 + num29;
				num41 = num34 + num33;
				num42 = num37 + num36;
				num13 = num39 - num38;
				num15 = num40 - num35;
				Quaternion localRotation = (Quaternion)(num42 - obj16);
				movingPart.localRotation = localRotation;
				euler = (Vector3)0;
			}
		}
		bool flag10 = handle;
		bool flag11 = !flag10;
		float num43 = (float)num41;
		if (flag11)
		{
			goto IL_070a;
		}
		if (handleTurn == 0f)
		{
			if ((object)handle != null)
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj17 = 0;
				object obj18 = obj17;
				// not recovered: Unmanaged memory load: [v830 @ X8_v65+98]
				object obj19 = 0;
				object obj20 = this + 900;
				// not recovered: Unmanaged memory load: [v831 @ X8_v66+54]
				object obj21 = 0 * obj11;
				object obj22 = obj21 * obj13;
				Vector3 localPosition2 = (Vector3)(obj20 + obj22);
				handle.localPosition = localPosition2;
				num43 = (float)num41;
				goto IL_070a;
			}
		}
		else
		{
			float num44 = _0024Ywsolz * handleTurn;
			// not recovered: Unmanaged memory load: [A1DCA0]
			Vector3 vector = (Vector3)(num44 * 0);
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
			if ((object)handle != null)
			{
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+39C]
				nint num45 = 0;
				// not recovered: Unmanaged memory load: [A1DCA0]
				object obj23 = num45 * 0;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+394]
				double num46 = 0.0 * num13;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+39C]
				object obj24 = 0 * vector;
				double num47 = (double)_0024aCMcfs * num13;
				float num48 = (float)_0024aCMcfs;
				// not recovered: Unmanaged memory load: [A1DCA0]
				num31 = num48 * 0f;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+398]
				nint num49 = 0;
				// not recovered: Unmanaged memory load: [A1DCA0]
				object obj25 = num49 * 0;
				double num50 = (double)obj23 + num46;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+398]
				object obj26 = 0 * vector;
				double num51 = (double)obj24 + num47;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+394]
				double num52 = 0.0 * num15;
				double num53 = (double)obj26 + num50;
				num42 = num52 + num51;
				Quaternion localRotation2 = (Quaternion)(num42 - obj25);
				handle.localRotation = localRotation2;
				num43 = (float)num53;
				euler = vector;
				goto IL_070a;
			}
		}
		goto IL_184a;
		IL_070a:
		if (~(belted ? 1u : 0u) == 0)
		{
			_0024nVaCVH(_1);
		}
		Transform[] array = irons;
		bool flag75;
		if (irons != null)
		{
			if (array.Length != 0)
			{
				_0024BzmDrx(_1);
			}
			bool flag12 = trigger;
			bool flag13 = !flag12;
			float num54 = (float)num42;
			if (!flag13)
			{
				int num55 = (int)(_0024YigsTH & 0x80000000L);
				bool flag14 = num55 == 0;
				object obj27 = !flag14;
				float num56 = ((obj27 != null) ? 0f : _0024slufuB);
				float num57 = num56 - _0024RzcIJQ;
				float num58 = _1 * 18f;
				float num59 = _1 * 18f;
				float num60 = 0f - num59;
				bool flag15 = num57 < 0f;
				object obj28 = num57 ^ num57;
				object obj29 = num57 & obj28;
				bool flag16 = (nint)obj29 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag17 = flag15 == flag16;
				object obj30 = !flag17;
				object obj31 = ~obj30;
				if (obj31 != null)
				{
					num60 = num58;
				}
				bool flag18 = num57 < num58;
				object obj32 = !flag18;
				float num61 = num57 - num58;
				bool flag19 = num61 == 0f;
				float num62 = _0024RzcIJQ + num60;
				object obj33 = !flag19;
				object obj34 = obj32 & obj33;
				object obj35 = ~obj34;
				if (obj35 != null)
				{
					num62 = num56;
				}
				float num63 = triggerAngle * num62;
				_0024RzcIJQ = num62;
				float num64 = num63;
				// not recovered: Unmanaged memory load: [A1DFD0]
				float num65 = num64 * 0f;
				Quaternion quaternion3 = Quaternion.Internal_FromEulerRad(in euler);
				if ((object)trigger == null)
				{
					goto IL_184a;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+370]
				float num66 = 0f * num65;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+368]
				float num67 = 0f * num57;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+370]
				float num68 = 0f * num62;
				float num69 = (float)_0024nHgUnV * num57;
				num31 = (float)_0024nHgUnV * num65;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+36C]
				float num70 = 0f * num65;
				float num71 = num66 + num67;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+36C]
				float num72 = 0f * num62;
				float num73 = num68 + num69;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+368]
				nint num74 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj36 = num74 * 0;
				num43 = num72 + num71;
				num54 = (float)obj36 + num73;
				Quaternion localRotation3 = (Quaternion)(num54 - num70);
				trigger.localRotation = localRotation3;
				euler = (Vector3)num65;
			}
			bool flag20 = hammer;
			bool flag21 = !flag20;
			double num75 = num31;
			double num76 = num54;
			double num77 = num43;
			if (!flag21)
			{
				double num78 = (_0024JexSWA ? 1.0 : 0.0);
				double num79 = num78 - (double)num2;
				bool flag22 = num79 < 0.0;
				bool flag23 = num79 == 0.0;
				object obj37 = num78 ^ (double)num2;
				object obj38 = num78 ^ num79;
				object obj39 = obj37 & obj38;
				bool flag24 = (nint)obj39 < 0;
				bool flag25 = flag22 == flag24;
				object obj40 = !flag23;
				object obj41 = flag25 & obj40;
				object obj42 = ~obj41;
				if (obj42 != null)
				{
					num78 = num2;
				}
				double num80 = ((!(num78 < (double)_0024QpFSdb)) ? 12.0 : 1109393408.0);
				double num81 = num78 - (double)_0024QpFSdb;
				double num82 = num80 * (double)_1;
				double num83 = num80 * (double)_1;
				double num84 = 0.0 - num83;
				bool flag26 = num81 < 0.0;
				object obj43 = num81 ^ num81;
				object obj44 = num81 & obj43;
				bool flag27 = (nint)obj44 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag28 = flag26 == flag27;
				object obj45 = !flag28;
				object obj46 = ~obj45;
				if (obj46 != null)
				{
					num84 = num82;
				}
				bool flag29 = num81 < num82;
				object obj47 = !flag29;
				double num85 = num81 - num82;
				bool flag30 = num85 == 0.0;
				double num86 = (double)_0024QpFSdb + num84;
				object obj48 = !flag30;
				object obj49 = obj47 & obj48;
				object obj50 = ~obj49;
				if (obj50 == null)
				{
					num78 = num86;
				}
				double num87 = 1.0 - num78;
				_0024QpFSdb = (float)num78;
				double num88 = (double)hammerAngle * num87;
				double num89 = num88;
				// not recovered: Unmanaged memory load: [A1DFD0]
				double num90 = num89 * 0.0;
				Quaternion quaternion4 = Quaternion.Internal_FromEulerRad(in euler);
				if ((object)hammer == null)
				{
					goto IL_184a;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+380]
				double num91 = 0.0 * num90;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+378]
				double num92 = 0.0 * num84;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+380]
				double num93 = 0.0 * num78;
				double num94 = (double)_0024ANKSqy * num84;
				num75 = (double)_0024ANKSqy * num90;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+37C]
				double num95 = 0.0 * num90;
				double num96 = num91 + num92;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+37C]
				double num97 = 0.0 * num78;
				double num98 = num93 + num94;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+378]
				nint num99 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj51 = num99 * 0;
				num77 = num97 + num96;
				num76 = (double)obj51 + num98;
				Quaternion localRotation4 = (Quaternion)(num76 - num95);
				hammer.localRotation = localRotation4;
				euler = (Vector3)num90;
			}
			if ((bool)breakPart)
			{
				double num100 = (cylinderOpen ? 1.0 : 0.0);
				double num101 = (cylinderOpen ? 9.0 : 14.0);
				double num102 = num100 - (double)_0024iPWTLf;
				double num103 = num101 * (double)_1;
				double num104 = num101 * (double)_1;
				double num105 = 0.0 - num104;
				bool flag31 = num102 < 0.0;
				object obj52 = num102 ^ num102;
				object obj53 = num102 & obj52;
				bool flag32 = (nint)obj53 < 0;
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				bool flag33 = flag31 == flag32;
				object obj54 = !flag33;
				object obj55 = ~obj54;
				if (obj55 != null)
				{
					num105 = num103;
				}
				bool flag34 = num102 < num103;
				object obj56 = !flag34;
				double num106 = num102 - num103;
				bool flag35 = num106 == 0.0;
				double num107 = (double)_0024iPWTLf + num105;
				object obj57 = !flag35;
				object obj58 = obj56 & obj57;
				object obj59 = ~obj58;
				if (obj59 == null)
				{
					num100 = num107;
				}
				double num108 = (double)breakAngle * num100;
				_0024iPWTLf = (float)num100;
				double num109 = num108;
				// not recovered: Unmanaged memory load: [A1DFD0]
				double num110 = num109 * 0.0;
				Quaternion quaternion5 = Quaternion.Internal_FromEulerRad(in euler);
				if ((object)breakPart == null)
				{
					goto IL_184a;
				}
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3C4]
				double num111 = 0.0 * num110;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3BC]
				double num112 = 0.0 * num102;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3C4]
				double num113 = 0.0 * num100;
				double num114 = (double)_0024RcOtJH * num102;
				num75 = (double)_0024RcOtJH * num110;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3C0]
				double num115 = 0.0 * num110;
				double num116 = num111 + num112;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3C0]
				double num117 = 0.0 * num100;
				double num118 = num113 + num114;
				// not recovered: Unmanaged memory load: [this @ X0 (Gun)+3BC]
				nint num119 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				object obj60 = num119 * 0;
				num77 = num117 + num116;
				num76 = (double)obj60 + num118;
				Quaternion localRotation5 = (Quaternion)(num76 - num115);
				breakPart.localRotation = localRotation5;
				Transform[] array2 = breechShells;
				bool flag36 = breechShells == null;
				euler = (Vector3)num110;
				if (!flag36)
				{
					object obj61 = this + 56;
					object obj62 = this + 504;
					object obj64 = default;
					object obj63 = obj64;
					object obj65 = 4;
					object obj69;
					do
					{
						object obj66 = obj65 - 4;
						bool flag37 = (nint)obj66 >= array2.Length;
						obj64 = obj63;
						euler = (Vector3)num110;
						if (flag37)
						{
							break;
						}
						float num120 = _0024iPWTLf;
						// not recovered: Unmanaged memory load: [A1DE4C]
						object obj68;
						if (num120 > 0f)
						{
							bool flag38 = (byte)(~(_0024TMCnlJ ? 1u : 0u)) != 0;
							object obj67 = obj62;
							if (!flag38)
							{
								bool flag39 = (byte)(~(_0024lavlVX ? 1u : 0u)) != 0;
								obj67 = obj61;
								if (flag39)
								{
									obj68 = 0;
									goto IL_1f02;
								}
							}
							obj68 = obj67;
							goto IL_1f02;
						}
						bool flag40 = false;
						goto IL_1f7a;
						IL_0f90:
						array2 = breechShells;
						obj65++;
						bool flag41 = breechShells == null;
						obj69 = !flag41;
						obj64 = obj63;
						euler = (Vector3)num110;
						continue;
						IL_1f02:
						object obj70 = obj66 - obj68;
						bool flag42 = (nint)obj70 < 0;
						object obj71 = obj66 ^ obj68;
						object obj72 = obj66 ^ obj70;
						object obj73 = obj71 & obj72;
						bool flag43 = (nint)obj73 < 0;
						bool flag44 = flag42 == flag43;
						bool flag45 = !flag44;
						flag40 = flag45;
						goto IL_1f7a;
						IL_1f7a:
						bool flag46 = (nint)obj66 < array2.Length;
						object obj74 = !flag46;
						if (obj74 == null)
						{
							// not recovered: Unmanaged memory load: [v814 @ X8_v51 (UnityEngine.Transform[])+v306 @ X23_v6*8]
							if (!(UnityEngine.Object)0)
							{
								goto IL_0f90;
							}
							Transform[] array3 = breechShells;
							if (breechShells != null)
							{
								bool flag47 = (nint)obj66 < array3.Length;
								object obj75 = !flag47;
								if (obj75 != null)
								{
									goto IL_1858;
								}
								// not recovered: Unmanaged memory load: [v704 @ X8_v54 (UnityEngine.Transform[])+v306 @ X23_v6*8]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v704 @ X8_v54 (UnityEngine.Transform[])+v306 @ X23_v6*8]
									GameObject gameObject = ((Component)0).gameObject;
									if ((object)gameObject != null)
									{
										bool activeSelf = gameObject.activeSelf;
										if (flag40 == activeSelf)
										{
											goto IL_0f90;
										}
										Transform[] array4 = breechShells;
										if (breechShells != null)
										{
											bool flag48 = (nint)obj66 < array4.Length;
											object obj76 = !flag48;
											if (obj76 != null)
											{
												goto IL_1858;
											}
											// not recovered: Unmanaged memory load: [v705 @ X8_v56 (UnityEngine.Transform[])+v306 @ X23_v6*8]
											if ((nint)0 != 0)
											{
												// not recovered: Unmanaged memory load: [v705 @ X8_v56 (UnityEngine.Transform[])+v306 @ X23_v6*8]
												GameObject gameObject2 = ((Component)0).gameObject;
												if ((object)gameObject2 != null)
												{
													gameObject2.SetActive(flag40);
													obj63 = 0;
													goto IL_0f90;
												}
											}
										}
									}
								}
							}
							goto IL_184a;
						}
						goto IL_1858;
					}
					while (obj69 != null);
				}
			}
			if (!magazine)
			{
				return;
			}
			if ((bool)topRounds)
			{
				bool flag49 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
				object obj77 = !flag49;
				bool flag50;
				if (obj77 != null || ~(_0024ZMXQXR ? 1u : 0u) == 0)
				{
					if (~(_0024TMCnlJ ? 1u : 0u) == 0)
					{
						flag50 = _0024lavlVX;
					}
					else
					{
						bool flag51 = _0024tGzwAa < 0;
						bool flag52 = _0024tGzwAa == 0;
						int num121 = _0024tGzwAa ^ _0024tGzwAa;
						int num122 = _0024tGzwAa & num121;
						bool flag53 = num122 < 0;
						bool flag54 = flag51 == flag53;
						object obj78 = !flag52;
						bool flag55 = (byte)((flag54 & obj78) ? 1 : 0) != 0;
						flag50 = flag55;
					}
				}
				else
				{
					flag50 = false;
				}
				if ((object)topRounds == null)
				{
					goto IL_184a;
				}
				bool flag56 = !flag50;
				object obj79 = !flag56;
				bool activeSelf2 = topRounds.activeSelf;
				if ((nint)obj79 != (activeSelf2 ? 1 : 0))
				{
					if ((object)topRounds == null)
					{
						goto IL_184a;
					}
					bool flag57 = !flag50;
					bool active = !flag57;
					topRounds.SetActive(active);
					object obj64 = 0;
				}
			}
			bool flag58 = _0024wDcDzG;
			bool flag59 = !flag58;
			Mesh mesh = null;
			MeshFilter meshFilter = (MeshFilter)flag58;
			if (!flag59)
			{
				bool flag60 = fullMagMesh;
				bool flag61 = !flag60;
				mesh = null;
				meshFilter = (MeshFilter)flag60;
				if (!flag61)
				{
					bool flag62 = emptyMagMesh;
					bool flag63 = !flag62;
					mesh = null;
					meshFilter = (MeshFilter)flag62;
					if (!flag63)
					{
						bool flag64;
						if (~(_0024TMCnlJ ? 1u : 0u) == 0)
						{
							flag64 = _0024lavlVX;
						}
						else
						{
							bool flag65 = (byte)(~(_0024CyNfqD ? 1u : 0u)) != 0;
							object obj80 = !flag65;
							int num123 = ((obj80 == null && ~(_0024ZMXQXR ? 1u : 0u) != 0) ? rounds : _0024tGzwAa);
							bool flag66 = num123 < 0;
							bool flag67 = num123 == 0;
							int num124 = num123 ^ num123;
							int num125 = num123 & num124;
							bool flag68 = num125 < 0;
							bool flag69 = flag66 == flag68;
							object obj81 = !flag67;
							bool flag70 = (byte)((flag69 & obj81) ? 1 : 0) != 0;
							flag64 = flag70;
						}
						if (!flag64)
						{
							object obj82 = 424;
						}
						else
						{
							object obj82 = 384;
						}
						if ((object)_0024wDcDzG == null)
						{
							goto IL_184a;
						}
						Mesh sharedMesh = _0024wDcDzG.sharedMesh;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+v707 @ X8_v30]
						bool flag71 = sharedMesh != (UnityEngine.Object)0;
						bool flag72 = !flag71;
						object obj64 = 0;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+v707 @ X8_v30]
						mesh = (Mesh)0;
						meshFilter = (MeshFilter)flag71;
						if (!flag72)
						{
							meshFilter = _0024wDcDzG;
							if ((object)_0024wDcDzG == null)
							{
								goto IL_184a;
							}
							MeshFilter meshFilter2 = _0024wDcDzG;
							// not recovered: Unmanaged memory load: [this @ X0 (Gun)+v707 @ X8_v30]
							meshFilter2.sharedMesh = (Mesh)0;
							obj64 = 0;
							// not recovered: Unmanaged memory load: [this @ X0 (Gun)+v707 @ X8_v30]
							mesh = (Mesh)0;
						}
					}
				}
			}
			if (feed != GunFeed.Cylinder)
			{
				bool flag73 = feed == GunFeed.Magazine;
				object obj83 = !flag73;
				if (obj83 != null)
				{
					return;
				}
				bool flag74 = (byte)(~(hasMag ? 1u : 0u)) != 0;
				object obj84 = !flag74;
				if (obj84 != null || ~(_0024CyNfqD ? 1u : 0u) == 0)
				{
					flag75 = true;
				}
				else
				{
					bool flag76 = !_0024ZMXQXR;
					bool flag77 = !flag76;
					flag75 = flag77;
				}
				if ((object)magazine != null)
				{
					GameObject gameObject3 = magazine.gameObject;
					if ((object)gameObject3 != null)
					{
						bool activeSelf3 = gameObject3.activeSelf;
						if (flag75 == activeSelf3)
						{
							goto IL_1518;
						}
						if ((object)magazine != null)
						{
							GameObject gameObject4 = magazine.gameObject;
							if ((object)gameObject4 != null)
							{
								gameObject4.SetActive(flag75);
								goto IL_1518;
							}
						}
					}
				}
			}
			else
			{
				double num126 = (cylinderOpen ? 1.0 : 0.0);
				float num127 = _1 * 8f;
				float num128 = _1 * 8f;
				float num129 = 0f - num128;
				double num130 = num126 - (double)_0024iPWTLf;
				bool flag78 = num130 < 0.0;
				object obj85 = num130 ^ num130;
				object obj86 = num130 & obj85;
				bool flag79 = (nint)obj86 < 0;
				bool flag80 = flag78 == flag79;
				object obj87 = !flag80;
				object obj88 = ~obj87;
				float num131 = ((obj88 != null) ? num127 : num129);
				// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
				float num132 = _0024iPWTLf + num131;
				bool flag81 = num129 < num127;
				object obj89 = !flag81;
				float num133 = num129 - num127;
				bool flag82 = num133 == 0f;
				object obj90 = !flag82;
				object obj91 = obj89 & obj90;
				object obj92 = ~obj91;
				double num134 = ((obj92 != null) ? num126 : ((double)num132));
				float num135 = _1 * -25f;
				_0024iPWTLf = (float)num134;
				// not recovered: Method not found @3AE3DA0
				double num136 = 1.0 - (double)num135;
				bool flag83 = num136 < 0.0;
				double num137 = 0.0;
				if (!flag83)
				{
					bool flag84 = !(num136 > 1.0);
					num137 = num136;
					if (!flag84)
					{
						num137 = 1.0;
					}
				}
				float num138 = _0024ZlFhWa - _0024qJtnpq;
				double num139 = (double)num138 * num137;
				double num140 = (double)_0024qJtnpq + num139;
				_0024qJtnpq = (float)num140;
				if ((object)magazine != null)
				{
					// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
					// not recovered: Unmanaged memory load: [A1CC98]
					double num141 = 0.0 / num134;
					float num142 = 0f / _0024RngQpQ;
					object obj93 = default;
					double num143 = num141 * (double)obj93;
					double num144 = (double)num142 * num134;
					Vector3 localPosition3 = _0024PxpxDo + num143;
					// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2F0]
					double num145 = 0.0 + num144;
					magazine.localPosition = localPosition3;
					float num146 = _0024qJtnpq;
					// not recovered: Unmanaged memory load: [A1DFD0]
					float num147 = num146 * 0f;
					Quaternion quaternion6 = Quaternion.Internal_FromEulerRad(in euler);
					if ((object)magazine != null)
					{
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+300]
						float num148 = 0f * num147;
						double num149 = (double)_0024KuFVaG * num144;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2FC]
						nint num150 = 0;
						// not recovered: Unmanaged memory load: [A1DFD0]
						object obj94 = num150 * 0;
						double num151 = (double)num148 + num149;
						// not recovered: Unmanaged memory load: [this @ X0 (Gun)+2F8]
						double num152 = 0.0 * num145;
						double num153 = num152 + num151;
						Quaternion localRotation6 = (Quaternion)(num153 - obj94);
						magazine.localRotation = localRotation6;
						return;
					}
				}
			}
		}
		goto IL_184a;
		IL_184a:
		NullReferenceException ex = new NullReferenceException();
		goto IL_1858;
		IL_1518:
		bool flag85 = !flag75;
		float num154 = 0f;
		if (!flag85)
		{
			float num155 = _1 / _0024fpBKjZ;
			float num156 = 0f - _0024vAlZEt;
			bool flag86 = num156 < 0f;
			object obj95 = num156 ^ num156;
			object obj96 = num156 & obj95;
			bool flag87 = (nint)obj96 < 0;
			float num157 = 0f - num155;
			bool flag88 = flag86 == flag87;
			object obj97 = !flag88;
			object obj98 = ~obj97;
			float num158 = ((obj98 != null) ? num155 : num157);
			// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
			float num159 = _0024vAlZEt + num158;
			bool flag89 = num157 < num155;
			object obj99 = !flag89;
			float num160 = num157 - num155;
			bool flag90 = num160 == 0f;
			object obj100 = !flag90;
			object obj101 = obj99 & obj100;
			object obj102 = ~obj101;
			num154 = ((obj102 != null) ? 0f : num159);
		}
		_0024vAlZEt = num154;
		_0024MaepVi();
		return;
		IL_1858:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000D73")]
	[Address(RVA = "0x19B6E6C", Offset = "0x19B2E6C", Length = "0x1C8")]
	public Gun()
	{
		// not recovered: Unmanaged memory load: [3CD4D18]
		object obj = 0;
		object obj2 = this + 1060;
		object obj3 = this + 472;
		capacity = 30;
		// not recovered: Unmanaged memory load: [A1D4B0]
		fireRate = 0f;
		damage = 25f;
		// not recovered: Unmanaged memory load: [A1FFC0]
		spread = 0f;
		push = 0.1f;
		// not recovered: Unmanaged memory load: [A1F610]
		volume = 0f;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj4 = 0;
		rackSprings = true;
		slideMag = true;
		object obj5 = obj4;
		quietRange = 18f;
		// not recovered: Unmanaged memory load: [v67 @ X9_v4+98]
		object obj6 = 0;
		magEase = 0.16f;
		// not recovered: Unmanaged memory load: [v68 @ X8_v6+18]
		magDirection = (Vector3)0;
		// not recovered: Unmanaged memory load: [v68 @ X8_v6+20]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1C800]
		mechPitch = 0f;
		// not recovered: Unmanaged memory load: [A1C548]
		shotPitch = 0f;
		// not recovered: Unmanaged memory load: [A1CB28]
		canVolume = 0f;
		canRange = 40f;
		// not recovered: Unknown call target operand: "SzArrayNew"
		Transform[] array = default;
		irons = array;
		object obj7 = this + 320;
		// not recovered: Method not found @1833880
		hasMag = true;
		_0024TmjqgA = -1f;
		breakAngle = 38f;
		// not recovered: Unmanaged memory load: [A1CDA0]
		triggerAngle = 0f;
		_0024CqJcLL = true;
		beltHangTurn = 55f;
		// not recovered: Unmanaged memory load: [A1F7E0]
		obj3 = 0;
		_0024QSylLy = -1;
		object obj8 = obj4;
		_0024YigsTH = -1;
		_0024RngQpQ = 1f;
		_0024QpFSdb = 1f;
		_0024JexSWA = true;
		_0024cIbxMy = 1f;
		// not recovered: Unmanaged memory load: [v94 @ X9_v6+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v95 @ X8_v17+18]
		obj2 = 0;
		// not recovered: Method not found @3AE3BE8
	}

	[Token(Token = "0x6000D74")]
	[Address(RVA = "0x19B7034", Offset = "0x19B3034", Length = "0x1A8")]
	static Gun()
	{
		// not recovered: Unmanaged memory load: [3CD52E8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD5488]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD6530]
		object obj3 = 0;
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X8_v3+98]
		object obj5 = 0;
		obj5 = 2;
		List<Vector3> list = new List<Vector3>();
		object obj6 = obj;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [v65 @ X8_v5+98]
		object obj8 = (nint)0 + (nint)16;
		// not recovered: Method not found @1833880
		List<WarNet._0024MNrMsc> list2 = new List<WarNet._0024MNrMsc>();
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [v80 @ X8_v7+98]
		object obj11 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
	}
}
