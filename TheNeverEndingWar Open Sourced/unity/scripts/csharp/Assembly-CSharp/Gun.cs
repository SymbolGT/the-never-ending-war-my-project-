using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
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
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF0")]
		[Address(RVA = "0x19AFB94", Offset = "0x19ABB94", Length = "0x8")]
		set
		{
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF2")]
		[Address(RVA = "0x19AFBA4", Offset = "0x19ABBA4", Length = "0x10")]
		set
		{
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF4")]
		[Address(RVA = "0x19AFBBC", Offset = "0x19ABBBC", Length = "0x10")]
		set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF6")]
		[Address(RVA = "0x19AFBD4", Offset = "0x19ABBD4", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x170001A6")]
	public bool _0024RDPaOs
	{
		[Token(Token = "0x6000CF7")]
		[Address(RVA = "0x19AFBDC", Offset = "0x19ABBDC", Length = "0x28")]
		get
		{
			return false;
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CF9")]
		[Address(RVA = "0x19AFC1C", Offset = "0x19ABC1C", Length = "0x8")]
		set
		{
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CFB")]
		[Address(RVA = "0x19AFC2C", Offset = "0x19ABC2C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170001A9")]
	public bool _0024OrCBuW
	{
		[Token(Token = "0x6000CFC")]
		[Address(RVA = "0x19AFC34", Offset = "0x19ABC34", Length = "0x20")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001AA")]
	public bool _0024IVYkWz
	{
		[Token(Token = "0x6000CFD")]
		[Address(RVA = "0x19AFC54", Offset = "0x19ABC54", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001AB")]
	public float _0024qpRVuG
	{
		[Token(Token = "0x6000CFE")]
		[Address(RVA = "0x19AFC5C", Offset = "0x19ABC5C", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x170001AC")]
	public int _0024eBNpgR
	{
		[Token(Token = "0x6000CFF")]
		[Address(RVA = "0x19AFC64", Offset = "0x19ABC64", Length = "0x50")]
		get
		{
			return 0;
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D01")]
		[Address(RVA = "0x19AFCE0", Offset = "0x19ABCE0", Length = "0x8")]
		private set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x19AFCF0", Offset = "0x19ABCF0", Length = "0x8")]
		private set
		{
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x19AFD00", Offset = "0x19ABD00", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170001B0")]
	public bool _0024rmOuMZ
	{
		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x19AFCB4", Offset = "0x19ABCB4", Length = "0x24")]
		get
		{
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D08")]
		[Address(RVA = "0x19AFD10", Offset = "0x19ABD10", Length = "0x8")]
		private set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D0A")]
		[Address(RVA = "0x19AFD20", Offset = "0x19ABD20", Length = "0x8")]
		private set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D0C")]
		[Address(RVA = "0x19AFD30", Offset = "0x19ABD30", Length = "0x8")]
		set
		{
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
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0x19AFD40", Offset = "0x19ABD40", Length = "0x8")]
		set
		{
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
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0x19AFD50", Offset = "0x19ABD50", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x170001B6")]
	public bool _0024BJlIFZ
	{
		[Token(Token = "0x6000D11")]
		[Address(RVA = "0x19AFC04", Offset = "0x19ABC04", Length = "0x10")]
		get
		{
			return false;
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D13")]
		[Address(RVA = "0x19AFD60", Offset = "0x19ABD60", Length = "0x8")]
		set
		{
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
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D15")]
		[Address(RVA = "0x19AFD70", Offset = "0x19ABD70", Length = "0x8")]
		private set
		{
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D17")]
		[Address(RVA = "0x19AFD80", Offset = "0x19ABD80", Length = "0x8")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D19")]
		[Address(RVA = "0x19AFD98", Offset = "0x19ABD98", Length = "0x10")]
		private set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D1B")]
		[Address(RVA = "0x19AFDB8", Offset = "0x19ABDB8", Length = "0x10")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D1D")]
		[Address(RVA = "0x19AFDD8", Offset = "0x19ABDD8", Length = "0x10")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0x19AFDF8", Offset = "0x19ABDF8", Length = "0x10")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D21")]
		[Address(RVA = "0x19AFE18", Offset = "0x19ABE18", Length = "0x10")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D23")]
		[Address(RVA = "0x19AFE38", Offset = "0x19ABE38", Length = "0x10")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D25")]
		[Address(RVA = "0x19AFE54", Offset = "0x19ABE54", Length = "0xC")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D27")]
		[Address(RVA = "0x19AFE6C", Offset = "0x19ABE6C", Length = "0xC")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D29")]
		[Address(RVA = "0x19AFE84", Offset = "0x19ABE84", Length = "0xC")]
		set
		{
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
			return default;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0x19AFEA0", Offset = "0x19ABEA0", Length = "0x10")]
		set
		{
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
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0x19AFEB8", Offset = "0x19ABEB8", Length = "0x10")]
		private set
		{
		}
	}

	[Token(Token = "0x170001C5")]
	public Collider[] _0024QjUwZA
	{
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0x19AFEC8", Offset = "0x19ABEC8", Length = "0x6C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001C6")]
	public bool _0024dupaYR
	{
		[Token(Token = "0x6000D2F")]
		[Address(RVA = "0x19AFF34", Offset = "0x19ABF34", Length = "0x14")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001C7")]
	public bool _0024wMcxoM
	{
		[Token(Token = "0x6000D30")]
		[Address(RVA = "0x19AFF48", Offset = "0x19ABF48", Length = "0x6C")]
		get
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0x19AFFBC", Offset = "0x19ABFBC", Length = "0x8")]
		private set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D34")]
		[Address(RVA = "0x19AFFCC", Offset = "0x19ABFCC", Length = "0x8")]
		set
		{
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
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D36")]
		[Address(RVA = "0x19AFFDC", Offset = "0x19ABFDC", Length = "0x8")]
		set
		{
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
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0x19AFFEC", Offset = "0x19ABFEC", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170001CC")]
	public bool _0024TSMwcu
	{
		[Token(Token = "0x6000D39")]
		[Address(RVA = "0x19AFFF4", Offset = "0x19ABFF4", Length = "0x18")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170001CD")]
	public bool _0024FaSGVK
	{
		[Token(Token = "0x6000D3A")]
		[Address(RVA = "0x19B000C", Offset = "0x19AC00C", Length = "0x34")]
		get
		{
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
			return false;
		}
	}

	[Token(Token = "0x170001CF")]
	public Vector3 _0024uFuNyi
	{
		[Token(Token = "0x6000D53")]
		[Address(RVA = "0x19B3FC8", Offset = "0x19AFFC8", Length = "0xEC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001D0")]
	public Vector3 _0024SYzvHB
	{
		[Token(Token = "0x6000D54")]
		[Address(RVA = "0x19B40B4", Offset = "0x19B00B4", Length = "0x110")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001D1")]
	public bool _0024UWwSdp
	{
		[Token(Token = "0x6000D6C")]
		[Address(RVA = "0x19B6128", Offset = "0x19B2128", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000D3B")]
	[Address(RVA = "0x19B0040", Offset = "0x19AC040", Length = "0x8B8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000D3C")]
	[Address(RVA = "0x19B08F8", Offset = "0x19AC8F8", Length = "0xBC")]
	public void _0024xMeABE()
	{
	}

	[Token(Token = "0x6000D3D")]
	[Address(RVA = "0x19B0BC8", Offset = "0x19ACBC8", Length = "0xF0")]
	public void _0024AByZjD(bool _1)
	{
	}

	[Token(Token = "0x6000D3E")]
	[Address(RVA = "0x19B09B4", Offset = "0x19AC9B4", Length = "0x214")]
	public void _0024ULcJPC(bool _1, float _2)
	{
	}

	[Token(Token = "0x6000D3F")]
	[Address(RVA = "0x19B18F0", Offset = "0x19AD8F0", Length = "0x1D0")]
	private AudioSource _0024yxTnVC()
	{
		return null;
	}

	[Token(Token = "0x6000D40")]
	[Address(RVA = "0x19B1AC0", Offset = "0x19ADAC0", Length = "0x158")]
	private void _0024FtuhFa(float _1)
	{
	}

	[Token(Token = "0x6000D41")]
	[Address(RVA = "0x19B1C18", Offset = "0x19ADC18", Length = "0x1B0")]
	private void OnCollisionEnter(Collision _1)
	{
	}

	[Token(Token = "0x6000D42")]
	[Address(RVA = "0x19B0CB8", Offset = "0x19ACCB8", Length = "0xA8")]
	public void _0024oIdKWi()
	{
	}

	[Token(Token = "0x6000D43")]
	[Address(RVA = "0x19B1DC8", Offset = "0x19ADDC8", Length = "0x300")]
	public bool _0024edTsee(bool _1, bool _2)
	{
		return false;
	}

	[Token(Token = "0x6000D44")]
	[Address(RVA = "0x19B3168", Offset = "0x19AF168", Length = "0x70")]
	private void _0024AUFHsA()
	{
	}

	[Token(Token = "0x6000D45")]
	[Address(RVA = "0x19B34C0", Offset = "0x19AF4C0", Length = "0x18")]
	private void _0024bAelTf()
	{
	}

	[Token(Token = "0x6000D46")]
	[Address(RVA = "0x19B3440", Offset = "0x19AF440", Length = "0x80")]
	private bool _0024lLAqZq()
	{
		return false;
	}

	[Token(Token = "0x6000D48")]
	[Address(RVA = "0x19B3504", Offset = "0x19AF504", Length = "0x208")]
	public Vector3 _0024tTYowG()
	{
		return default;
	}

	[Token(Token = "0x6000D49")]
	[Address(RVA = "0x19B21A0", Offset = "0x19AE1A0", Length = "0xFC8")]
	private void _0024LUrDMP()
	{
	}

	[Token(Token = "0x6000D4A")]
	[Address(RVA = "0x19B393C", Offset = "0x19AF93C", Length = "0x28")]
	public static float _0024FTieQh(int _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000D4B")]
	[Address(RVA = "0x19B3964", Offset = "0x19AF964", Length = "0x10")]
	public static bool _0024Ytlqtn(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000D4C")]
	[Address(RVA = "0x19B370C", Offset = "0x19AF70C", Length = "0x230")]
	public static Vector3 _0024kTVAxs(Vector3 _1, float _2)
	{
		return default;
	}

	[Token(Token = "0x6000D4D")]
	[Address(RVA = "0x19B31D8", Offset = "0x19AF1D8", Length = "0x268")]
	private void _0024GaneBk(bool _1)
	{
	}

	[Token(Token = "0x6000D4E")]
	[Address(RVA = "0x19B20C8", Offset = "0x19AE0C8", Length = "0xD8")]
	private void _0024gjJIJA()
	{
	}

	[Token(Token = "0x6000D4F")]
	[Address(RVA = "0x19B3974", Offset = "0x19AF974", Length = "0x14C")]
	private void _0024tIFmql(string _1, float _2 = 1f)
	{
	}

	[Token(Token = "0x6000D50")]
	[Address(RVA = "0x19B3AC0", Offset = "0x19AFAC0", Length = "0x2C8")]
	public void _0024FVCXtz(Vector3 _1)
	{
	}

	[Token(Token = "0x6000D51")]
	[Address(RVA = "0x19B3D88", Offset = "0x19AFD88", Length = "0x1A0")]
	private void _0024IlCeuL()
	{
	}

	[Token(Token = "0x6000D52")]
	[Address(RVA = "0x19B3F28", Offset = "0x19AFF28", Length = "0xA0")]
	public void _0024dAnqVD(bool _1, out Quaternion _2, out Vector3 _3)
	{
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x6000D55")]
	[Address(RVA = "0x19B41C4", Offset = "0x19B01C4", Length = "0xC8")]
	public Vector3 _0024GuEOsZ()
	{
		return default;
	}

	[Token(Token = "0x6000D56")]
	[Address(RVA = "0x19B428C", Offset = "0x19B028C", Length = "0x13C")]
	public Quaternion _0024iXWdmz()
	{
		return default;
	}

	[Token(Token = "0x6000D57")]
	[Address(RVA = "0x19B43C8", Offset = "0x19B03C8", Length = "0x16C")]
	public Vector3 _0024ticUHQ()
	{
		return default;
	}

	[Token(Token = "0x6000D58")]
	[Address(RVA = "0x19B4534", Offset = "0x19B0534", Length = "0xB8")]
	public float _0024cyqnfa()
	{
		return 0f;
	}

	[Token(Token = "0x6000D59")]
	[Address(RVA = "0x19B45EC", Offset = "0x19B05EC", Length = "0x1C8")]
	public void _0024NvoSIT(GunMag _1, float _2)
	{
	}

	[Token(Token = "0x6000D5A")]
	[Address(RVA = "0x19B4A48", Offset = "0x19B0A48", Length = "0x1C8")]
	private void _0024OlwDeP(out Vector3 _1, out Quaternion _2)
	{
		_1 = default;
		_2 = default;
	}

	[Token(Token = "0x6000D5B")]
	[Address(RVA = "0x19B4C10", Offset = "0x19B0C10", Length = "0x1AC")]
	public void _0024MaepVi()
	{
	}

	[Token(Token = "0x6000D5C")]
	[Address(RVA = "0x19B47B4", Offset = "0x19B07B4", Length = "0x294")]
	private void _0024hIdcIK(Vector3 _1, Quaternion _2, float _3)
	{
	}

	[Token(Token = "0x6000D5D")]
	[Address(RVA = "0x19B4DBC", Offset = "0x19B0DBC", Length = "0xC")]
	public void _0024ZLzpCp()
	{
	}

	[Token(Token = "0x6000D5E")]
	[Address(RVA = "0x19B4DC8", Offset = "0x19B0DC8", Length = "0x450")]
	public void _0024VzTZzx()
	{
	}

	[Token(Token = "0x6000D5F")]
	[Address(RVA = "0x19B5218", Offset = "0x19B1218", Length = "0x16C")]
	public bool _0024hcPpOT(GunMag _1)
	{
		return false;
	}

	[Token(Token = "0x6000D60")]
	[Address(RVA = "0x19B5384", Offset = "0x19B1384", Length = "0x2E0")]
	public void _0024eikdzo(GunMag _1)
	{
	}

	[Token(Token = "0x6000D61")]
	[Address(RVA = "0x19B5664", Offset = "0x19B1664", Length = "0x198")]
	public void _0024xDYHdb(float _1)
	{
	}

	[Token(Token = "0x6000D62")]
	[Address(RVA = "0x19B57FC", Offset = "0x19B17FC", Length = "0x104")]
	public void _0024nelvsS(Vector3 _1)
	{
	}

	[Token(Token = "0x6000D63")]
	[Address(RVA = "0x19B5900", Offset = "0x19B1900", Length = "0xE4")]
	public bool _0024hdEHNP()
	{
		return false;
	}

	[Token(Token = "0x6000D64")]
	[Address(RVA = "0x19B59E4", Offset = "0x19B19E4", Length = "0x90")]
	public void _0024zPhPyB(float _1)
	{
	}

	[Token(Token = "0x6000D65")]
	[Address(RVA = "0x19B5C68", Offset = "0x19B1C68", Length = "0x14")]
	public void _0024SNxNgT()
	{
	}

	[Token(Token = "0x6000D66")]
	[Address(RVA = "0x19B5C7C", Offset = "0x19B1C7C", Length = "0x10")]
	public void _0024ZCdTio()
	{
	}

	[Token(Token = "0x6000D67")]
	[Address(RVA = "0x19B5A74", Offset = "0x19B1A74", Length = "0x104")]
	private void _0024CXHeCc()
	{
	}

	[Token(Token = "0x6000D68")]
	[Address(RVA = "0x19B5B78", Offset = "0x19B1B78", Length = "0xF0")]
	private void _0024hbbHOW()
	{
	}

	[Token(Token = "0x6000D69")]
	[Address(RVA = "0x19B5C8C", Offset = "0x19B1C8C", Length = "0xBC")]
	public void _0024rGxZCQ(int _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000D6A")]
	[Address(RVA = "0x19B5D48", Offset = "0x19B1D48", Length = "0x3B0")]
	public void _0024rqbabE(float _1, float _2, bool _3, bool _4, bool _5, bool _6, float _7, bool _8, bool _9)
	{
	}

	[Token(Token = "0x6000D6B")]
	[Address(RVA = "0x19B60F8", Offset = "0x19B20F8", Length = "0x30")]
	public void _0024hoTFwO()
	{
	}

	[Token(Token = "0x6000D6D")]
	[Address(RVA = "0x19B6130", Offset = "0x19B2130", Length = "0x128")]
	public void _0024lMBnxl(bool _1)
	{
	}

	[Token(Token = "0x6000D6E")]
	[Address(RVA = "0x19B6258", Offset = "0x19B2258", Length = "0x2C0")]
	private void Update()
	{
	}

	[Token(Token = "0x6000D6F")]
	[Address(RVA = "0x19B6518", Offset = "0x19B2518", Length = "0x22C")]
	private void _0024lFliOr(float _1)
	{
	}

	[Token(Token = "0x6000D70")]
	[Address(RVA = "0x19B6744", Offset = "0x19B2744", Length = "0x5C8")]
	private void _0024nVaCVH(float _1)
	{
	}

	[Token(Token = "0x6000D71")]
	[Address(RVA = "0x19B6D0C", Offset = "0x19B2D0C", Length = "0x160")]
	private void _0024BzmDrx(float _1)
	{
	}

	[Token(Token = "0x6000D72")]
	[Address(RVA = "0x19B0D60", Offset = "0x19ACD60", Length = "0xB90")]
	private void _0024dPmasV(float _1)
	{
	}

	[Token(Token = "0x6000D73")]
	[Address(RVA = "0x19B6E6C", Offset = "0x19B2E6C", Length = "0x1C8")]
	public Gun()
	{
	}
}
