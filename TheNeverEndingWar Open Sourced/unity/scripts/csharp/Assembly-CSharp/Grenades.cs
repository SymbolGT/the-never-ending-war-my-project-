using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000195")]
public class Grenades : MonoBehaviour
{
	[Token(Token = "0x2000196")]
	private class _0024lWtfSR
	{
		[Token(Token = "0x4001017")]
		[FieldOffset(Offset = "0x10")]
		public Grenade _0024XqtKHJ;

		[Token(Token = "0x4001018")]
		[FieldOffset(Offset = "0x18")]
		public float _0024rEnTFh;

		[Token(Token = "0x4001019")]
		[FieldOffset(Offset = "0x1C")]
		public bool _0024mglqKL;

		[Token(Token = "0x6000CEE")]
		[Address(RVA = "0x19AE270", Offset = "0x19AA270", Length = "0x8")]
		public _0024lWtfSR()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000FEC")]
	private static Grenades _0024BaXUJC;

	[Token(Token = "0x4000FED")]
	public const byte _0024XgFnJz = 17;

	[Token(Token = "0x4000FEE")]
	public const byte _0024PDQUiV = 18;

	[Token(Token = "0x4000FEF")]
	public const byte _0024UTzBHu = 39;

	[Token(Token = "0x4000FF0")]
	[FieldOffset(Offset = "0x20")]
	public Grenade grenadePrefab;

	[Token(Token = "0x4000FF1")]
	[FieldOffset(Offset = "0x28")]
	public GameObject explosionPrefab;

	[Token(Token = "0x4000FF2")]
	[FieldOffset(Offset = "0x30")]
	public GameObject scorchPrefab;

	[Token(Token = "0x4000FF3")]
	[FieldOffset(Offset = "0x38")]
	public int maxScorches;

	[Token(Token = "0x4000FF4")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip explosionClip;

	[Token(Token = "0x4000FF5")]
	[FieldOffset(Offset = "0x48")]
	public int perLife;

	[Token(Token = "0x4000FF6")]
	[FieldOffset(Offset = "0x4C")]
	public float fuse;

	[Token(Token = "0x4000FF7")]
	[FieldOffset(Offset = "0x50")]
	public float radius;

	[Token(Token = "0x4000FF8")]
	[FieldOffset(Offset = "0x54")]
	public float damage;

	[Token(Token = "0x4000FF9")]
	[FieldOffset(Offset = "0x58")]
	public float throwBoost;

	[Token(Token = "0x4000FFA")]
	[FieldOffset(Offset = "0x5C")]
	public float maxThrow;

	[Token(Token = "0x4000FFB")]
	[FieldOffset(Offset = "0x60")]
	public float explosionVolume;

	[Token(Token = "0x4000FFC")]
	[FieldOffset(Offset = "0x64")]
	public float flashRange;

	[Token(Token = "0x4000FFD")]
	[FieldOffset(Offset = "0x68")]
	public float flashIntensity;

	[Token(Token = "0x4000FFE")]
	[FieldOffset(Offset = "0x6C")]
	public float fireRoom;

	[Token(Token = "0x4000FFF")]
	[FieldOffset(Offset = "0x70")]
	private int _0024SXcpBQ;

	[Token(Token = "0x4001000")]
	[FieldOffset(Offset = "0x78")]
	private readonly Dictionary<string, _0024lWtfSR> _0024tRPqjr;

	[Token(Token = "0x4001001")]
	[FieldOffset(Offset = "0x80")]
	private readonly List<Grenade> _0024SiGtmZ;

	[Token(Token = "0x4001002")]
	[FieldOffset(Offset = "0x88")]
	private readonly Queue<GameObject> _0024vNOBie;

	[Token(Token = "0x4001003")]
	[FieldOffset(Offset = "0x90")]
	private readonly List<string> _0024bpjWMs;

	[Token(Token = "0x4001004")]
	[FieldOffset(Offset = "0x98")]
	private readonly byte[] _0024RJUPpw;

	[Token(Token = "0x4001005")]
	[FieldOffset(Offset = "0xA0")]
	private int _0024aPKuAz;

	[Token(Token = "0x4001006")]
	[FieldOffset(Offset = "0xA4")]
	private int _0024gciTKv;

	[Token(Token = "0x4001007")]
	[FieldOffset(Offset = "0xA8")]
	private Grenade _0024elugrl;

	[Token(Token = "0x4001008")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024SuGiOe;

	[Token(Token = "0x4001009")]
	[FieldOffset(Offset = "0xB8")]
	private AudioSource _0024RgLFox;

	[Token(Token = "0x400100A")]
	[FieldOffset(Offset = "0xC0")]
	public float pinReach;

	[Token(Token = "0x400100B")]
	[FieldOffset(Offset = "0xC4")]
	public float pinPull;

	[Token(Token = "0x400100C")]
	[FieldOffset(Offset = "0xC8")]
	private bool _0024WyWdBd;

	[Token(Token = "0x400100D")]
	[FieldOffset(Offset = "0xCC")]
	private Vector3 _0024AyXGxH;

	[Token(Token = "0x400100E")]
	[FieldOffset(Offset = "0xD8")]
	private Transform _0024HlIbhX;

	[Token(Token = "0x400100F")]
	[FieldOffset(Offset = "0xE0")]
	private Vector3 _0024euhMKs;

	[Token(Token = "0x4001010")]
	[FieldOffset(Offset = "0xEC")]
	private int _0024vSPAss;

	[Token(Token = "0x4001011")]
	[FieldOffset(Offset = "0xF0")]
	public float chestReach;

	[Token(Token = "0x4001012")]
	[FieldOffset(Offset = "0xF4")]
	public float bumpRange;

	[Token(Token = "0x4001013")]
	[FieldOffset(Offset = "0xF8")]
	private Grenade _0024GmWiny;

	[Token(Token = "0x4001014")]
	[FieldOffset(Offset = "0x100")]
	private float _0024kVuhMs;

	[Token(Token = "0x4001015")]
	[FieldOffset(Offset = "0x104")]
	private float _0024TJShAY;

	[Token(Token = "0x4001016")]
	[FieldOffset(Offset = "0x108")]
	private readonly Dictionary<string, Grenade> _0024hsXKQI;

	[Token(Token = "0x1700019F")]
	public static Grenades _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CC1")]
		[Address(RVA = "0x19A97D4", Offset = "0x19A57D4", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CC2")]
		[Address(RVA = "0x19A981C", Offset = "0x19A581C", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170001A0")]
	public int _0024TuhcKq
	{
		[Token(Token = "0x6000CC3")]
		[Address(RVA = "0x19A9874", Offset = "0x19A5874", Length = "0x28")]
		get
		{
			return 0;
		}
		[Token(Token = "0x6000CC4")]
		[Address(RVA = "0x19A989C", Offset = "0x19A589C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170001A1")]
	private static GorillaBodyRig _0024RNniif
	{
		[Token(Token = "0x6000CD3")]
		[Address(RVA = "0x19ACBE0", Offset = "0x19A8BE0", Length = "0x10C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000CC5")]
	[Address(RVA = "0x19A98A4", Offset = "0x19A58A4", Length = "0x64")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000CC6")]
	[Address(RVA = "0x19A9908", Offset = "0x19A5908", Length = "0x108")]
	private void Start()
	{
	}

	[Token(Token = "0x6000CC7")]
	[Address(RVA = "0x19A9A10", Offset = "0x19A5A10", Length = "0x5D8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000CC8")]
	[Address(RVA = "0x19AC09C", Offset = "0x19A809C", Length = "0x15C")]
	private bool _0024BwgEKz(GunHands._0024ZSYPRu _1)
	{
		return false;
	}

	[Token(Token = "0x6000CC9")]
	[Address(RVA = "0x19AC1F8", Offset = "0x19A81F8", Length = "0xD4")]
	public bool _0024qQkqzt(GunHands._0024ZSYPRu _1)
	{
		return false;
	}

	[Token(Token = "0x6000CCA")]
	[Address(RVA = "0x19AC2CC", Offset = "0x19A82CC", Length = "0xD0")]
	public bool _0024vAXoGm(out Vector3 _1)
	{
		_1 = default;
		return false;
	}

	[Token(Token = "0x6000CCB")]
	[Address(RVA = "0x19AB62C", Offset = "0x19A762C", Length = "0x420")]
	private void _0024KVQWef(GunHands._0024ZSYPRu _1, GunHands._0024ZSYPRu _2)
	{
	}

	[Token(Token = "0x6000CCC")]
	[Address(RVA = "0x19AA6C8", Offset = "0x19A66C8", Length = "0x160")]
	private void _0024lcAupU(GunHands _1)
	{
	}

	[Token(Token = "0x6000CCD")]
	[Address(RVA = "0x19AC39C", Offset = "0x19A839C", Length = "0xF0")]
	public void _0024fqBpSw()
	{
	}

	[Token(Token = "0x6000CCE")]
	[Address(RVA = "0x19AB1A4", Offset = "0x19A71A4", Length = "0x220")]
	private void _0024mqMOzy(int _1)
	{
	}

	[Token(Token = "0x6000CCF")]
	[Address(RVA = "0x19AB3C4", Offset = "0x19A73C4", Length = "0x268")]
	private void _0024IXnskD(GunHands._0024ZSYPRu _1)
	{
	}

	[Token(Token = "0x6000CD0")]
	[Address(RVA = "0x19AADF8", Offset = "0x19A6DF8", Length = "0x144")]
	private void _0024DGyoOY()
	{
	}

	[Token(Token = "0x6000CD1")]
	[Address(RVA = "0x19ABA4C", Offset = "0x19A7A4C", Length = "0x650")]
	private void _0024biOWFT(GunHands._0024ZSYPRu _1)
	{
	}

	[Token(Token = "0x6000CD2")]
	[Address(RVA = "0x19AC928", Offset = "0x19A8928", Length = "0x2B8")]
	private static bool _0024SSeWKq(GorillaBodyRig _1, out Vector3 _2, out Quaternion _3)
	{
		_2 = default;
		_3 = default;
		return false;
	}

	[Token(Token = "0x6000CD4")]
	[Address(RVA = "0x19AC48C", Offset = "0x19A848C", Length = "0x184")]
	private bool _0024dGSFdj(Grenade _1, GunHands._0024ZSYPRu _2)
	{
		return false;
	}

	[Token(Token = "0x6000CD5")]
	[Address(RVA = "0x19ACCEC", Offset = "0x19A8CEC", Length = "0x120")]
	public bool _0024jtsSfy(out Vector3 _1)
	{
		_1 = default;
		return false;
	}

	[Token(Token = "0x6000CD6")]
	[Address(RVA = "0x19AAF3C", Offset = "0x19A6F3C", Length = "0x130")]
	public bool _0024vNvTqs(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000CD7")]
	[Address(RVA = "0x19AC610", Offset = "0x19A8610", Length = "0x144")]
	private void _0024uzOcGG(Grenade _1)
	{
	}

	[Token(Token = "0x6000CD8")]
	[Address(RVA = "0x19AB06C", Offset = "0x19A706C", Length = "0x138")]
	private void _0024VfYQfi(int _1)
	{
	}

	[Token(Token = "0x6000CD9")]
	[Address(RVA = "0x19ACE0C", Offset = "0x19A8E0C", Length = "0x148")]
	private void _0024NdfVvM(bool _1)
	{
	}

	[Token(Token = "0x6000CDA")]
	[Address(RVA = "0x19AA828", Offset = "0x19A6828", Length = "0x5D0")]
	private void _0024KhuAhM(WarNet _1, GunHands _2)
	{
	}

	[Token(Token = "0x6000CDB")]
	[Address(RVA = "0x19ACF54", Offset = "0x19A8F54", Length = "0x6F8")]
	private bool _0024tHdztJ(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000CDC")]
	[Address(RVA = "0x19AD7D8", Offset = "0x19A97D8", Length = "0x44")]
	private bool _0024ShfDgI(Vector3 _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000CDD")]
	[Address(RVA = "0x19AD81C", Offset = "0x19A981C", Length = "0x17C")]
	private void _0024hcGdgG(string _1, bool _2)
	{
	}

	[Token(Token = "0x6000CDE")]
	[Address(RVA = "0x19AC754", Offset = "0x19A8754", Length = "0xE0")]
	private static string _0024QeoCGI()
	{
		return null;
	}

	[Token(Token = "0x6000CDF")]
	[Address(RVA = "0x19A9FE8", Offset = "0x19A5FE8", Length = "0x26C")]
	private void _0024PfbHKe()
	{
	}

	[Token(Token = "0x6000CE0")]
	[Address(RVA = "0x19AA254", Offset = "0x19A6254", Length = "0x474")]
	private void _0024NkCgHN()
	{
	}

	[Token(Token = "0x6000CE1")]
	[Address(RVA = "0x19ADC4C", Offset = "0x19A9C4C", Length = "0x550")]
	public void _0024vtNQVp(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000CE2")]
	[Address(RVA = "0x19AE278", Offset = "0x19AA278", Length = "0x204")]
	public void _0024oIdQbG(Transform _1)
	{
	}

	[Token(Token = "0x6000CE3")]
	[Address(RVA = "0x19AD64C", Offset = "0x19A964C", Length = "0x18C")]
	public void _0024mrOedJ(Vector3 _1)
	{
	}

	[Token(Token = "0x6000CE4")]
	[Address(RVA = "0x19AD998", Offset = "0x19A9998", Length = "0x2B4")]
	public void _0024vzitZb(Vector3 _1, string _2, float _3 = 1f, int _4 = -1)
	{
	}

	[Token(Token = "0x6000CE5")]
	[Address(RVA = "0x19AE47C", Offset = "0x19AA47C", Length = "0x5F4")]
	public void _0024GaJVSw(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x6000CE6")]
	[Address(RVA = "0x19AEE4C", Offset = "0x19AAE4C", Length = "0x590")]
	public void _0024MsqrlU(Vector3 _1, float _2)
	{
	}

	[Token(Token = "0x6000CE7")]
	[Address(RVA = "0x19AF3DC", Offset = "0x19AB3DC", Length = "0x55C")]
	private void _0024yytmMM(Vector3 _1)
	{
	}

	[Token(Token = "0x6000CE8")]
	[Address(RVA = "0x19AEA70", Offset = "0x19AAA70", Length = "0x3DC")]
	private void _0024jGStAE(Vector3 _1)
	{
	}

	[Token(Token = "0x6000CE9")]
	[Address(RVA = "0x19AC880", Offset = "0x19A8880", Length = "0xA8")]
	private static void _0024HwLdYm(byte[] _1, ref int _2, float _3)
	{
	}

	[Token(Token = "0x6000CEA")]
	[Address(RVA = "0x19AE1F0", Offset = "0x19AA1F0", Length = "0x80")]
	private static float _0024hbDqkQ(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000CEB")]
	[Address(RVA = "0x19AC834", Offset = "0x19A8834", Length = "0x4C")]
	private static void _0024HcQjCV(byte[] _1, ref int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000CEC")]
	[Address(RVA = "0x19AE19C", Offset = "0x19AA19C", Length = "0x54")]
	private static Vector3 _0024BctpaZ(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x6000CED")]
	[Address(RVA = "0x19AF938", Offset = "0x19AB938", Length = "0x254")]
	public Grenades()
	{
	}
}
