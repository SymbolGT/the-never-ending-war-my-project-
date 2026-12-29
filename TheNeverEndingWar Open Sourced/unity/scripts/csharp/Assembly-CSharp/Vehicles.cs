using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-200)]
[Token(Token = "0x2000153")]
public class Vehicles : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000C83")]
	private static Vehicles _0024RTIfHN;

	[Token(Token = "0x4000C84")]
	public const byte _0024yzrDZT = 35;

	[Token(Token = "0x4000C85")]
	public const byte _0024HfJwtd = 36;

	[Token(Token = "0x4000C86")]
	public const byte _0024DWNGTu = 37;

	[Token(Token = "0x4000C87")]
	public const byte _0024wpdlXc = 38;

	[Token(Token = "0x4000C88")]
	public const byte _0024WnhfdR = 55;

	[Token(Token = "0x4000C89")]
	[FieldOffset(Offset = "0x20")]
	public Vehicle[] all;

	[Token(Token = "0x4000C8A")]
	[FieldOffset(Offset = "0x28")]
	public int mapIndex;

	[Token(Token = "0x4000C8B")]
	[FieldOffset(Offset = "0x30")]
	public Transform center;

	[Token(Token = "0x4000C8C")]
	[FieldOffset(Offset = "0x38")]
	public Vector2 halfSize;

	[Token(Token = "0x4000C8D")]
	[FieldOffset(Offset = "0x40")]
	public float sendRate;

	[Token(Token = "0x4000C8E")]
	[FieldOffset(Offset = "0x44")]
	public float exitHold;

	[Token(Token = "0x4000C8F")]
	[FieldOffset(Offset = "0x48")]
	public Material ringMaterial;

	[Token(Token = "0x4000C90")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 ringSpot;

	[Token(Token = "0x4000C91")]
	[FieldOffset(Offset = "0x5C")]
	public float runOverSpeed;

	[Token(Token = "0x4000C92")]
	[FieldOffset(Offset = "0x60")]
	public float guideReach;

	[Token(Token = "0x4000C93")]
	[FieldOffset(Offset = "0x64")]
	public float nameReach;

	[Token(Token = "0x4000C94")]
	[FieldOffset(Offset = "0x68")]
	public Material dotMaterial;

	[Token(Token = "0x4000C95")]
	[FieldOffset(Offset = "0x70")]
	public TextMeshPro sign;

	[Token(Token = "0x4000C96")]
	[FieldOffset(Offset = "0x78")]
	public Transform signPlate;

	[Token(Token = "0x4000C97")]
	[FieldOffset(Offset = "0x80")]
	public AudioClip thudClip;

	[Token(Token = "0x4000C98")]
	[FieldOffset(Offset = "0x88")]
	public AudioClip doorClip;

	[CompilerGenerated]
	[Token(Token = "0x4000C99")]
	[FieldOffset(Offset = "0x90")]
	private Vehicle _0024zCAgYy;

	[CompilerGenerated]
	[Token(Token = "0x4000C9A")]
	[FieldOffset(Offset = "0x98")]
	private int _0024vdeTze;

	[Token(Token = "0x4000C9B")]
	[FieldOffset(Offset = "0xA0")]
	private readonly byte[] _0024WpGVoB;

	[Token(Token = "0x4000C9C")]
	[FieldOffset(Offset = "0xA8")]
	private float[] _0024BkcXhz;

	[Token(Token = "0x4000C9D")]
	[FieldOffset(Offset = "0xB0")]
	private int[] _0024Quhqnc;

	[Token(Token = "0x4000C9E")]
	[FieldOffset(Offset = "0xB8")]
	private int _0024SOsSXV;

	[Token(Token = "0x4000C9F")]
	[FieldOffset(Offset = "0xBC")]
	private float _0024euVQWv;

	[Token(Token = "0x4000CA0")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024QODFgq;

	[Token(Token = "0x4000CA1")]
	[FieldOffset(Offset = "0xC4")]
	private bool _0024WaPOCk;

	[Token(Token = "0x4000CA2")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024bwJvru;

	[Token(Token = "0x4000CA3")]
	[FieldOffset(Offset = "0xCC")]
	private float _0024zMDPUD;

	[Token(Token = "0x4000CA4")]
	[FieldOffset(Offset = "0xD0")]
	private Vector3 _0024ryFMQV;

	[Token(Token = "0x4000CA5")]
	[FieldOffset(Offset = "0xDC")]
	private Quaternion _0024Bgbbqo;

	[Token(Token = "0x4000CA6")]
	[FieldOffset(Offset = "0xF0")]
	private Rigidbody _0024eFLSjk;

	[Token(Token = "0x4000CA7")]
	[FieldOffset(Offset = "0xF8")]
	private bool _0024rYxwwf;

	[Token(Token = "0x4000CA8")]
	[FieldOffset(Offset = "0xFC")]
	private RigidbodyInterpolation _0024gTIvYz;

	[Token(Token = "0x4000CA9")]
	[FieldOffset(Offset = "0x100")]
	public float handleReach;

	[Token(Token = "0x4000CAA")]
	[FieldOffset(Offset = "0x108")]
	private string _0024fMqudZ;

	[Token(Token = "0x4000CAB")]
	[FieldOffset(Offset = "0x110")]
	private readonly Transform[] _0024Ddqhbp;

	[Token(Token = "0x4000CAC")]
	[FieldOffset(Offset = "0x118")]
	private int _0024tWsJkc;

	[Token(Token = "0x4000CAD")]
	[FieldOffset(Offset = "0x11C")]
	private float _0024Irktnf;

	[Token(Token = "0x4000CAE")]
	[FieldOffset(Offset = "0x120")]
	private AudioSource _0024sZunbj;

	[Token(Token = "0x4000CAF")]
	[FieldOffset(Offset = "0x128")]
	private byte _0024iLVZeN;

	[Token(Token = "0x4000CB0")]
	[FieldOffset(Offset = "0x12C")]
	private int _0024uaMXXr;

	[Token(Token = "0x4000CB1")]
	private const string _0024kmurUg = "PRESS IN YOUR RIGHT STICK\n<size=75%>HOLD IT FOR 1 SECOND TO GET OUT</size>";

	[Token(Token = "0x4000CB2")]
	[FieldOffset(Offset = "0x130")]
	private Renderer _0024QnbVNa;

	[Token(Token = "0x4000CB3")]
	[FieldOffset(Offset = "0x138")]
	private MaterialPropertyBlock _0024lYbnUx;

	[Token(Token = "0x4000CB4")]
	[FieldOffset(Offset = "0x140")]
	private Vector3 _0024znzSio;

	[Token(Token = "0x4000CB5")]
	private const string _0024ECxwcY = "vehicle_hint_";

	[Token(Token = "0x4000CB6")]
	[FieldOffset(Offset = "0x150")]
	private readonly Dictionary<string, bool> _0024epmGSS;

	[Token(Token = "0x4000CB7")]
	[FieldOffset(Offset = "0x158")]
	private float _0024wEhRcH;

	[Token(Token = "0x17000146")]
	public static Vehicles _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60009EF")]
		[Address(RVA = "0x1B226E8", Offset = "0x1B1E6E8", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009F0")]
		[Address(RVA = "0x1B22730", Offset = "0x1B1E730", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x17000147")]
	public Vehicle _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x60009F1")]
		[Address(RVA = "0x1B22788", Offset = "0x1B1E788", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009F2")]
		[Address(RVA = "0x1B22790", Offset = "0x1B1E790", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000148")]
	public int _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x60009F3")]
		[Address(RVA = "0x1B22798", Offset = "0x1B1E798", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x60009F4")]
		[Address(RVA = "0x1B227A0", Offset = "0x1B1E7A0", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000149")]
	public static float _0024rBVOZE
	{
		[Token(Token = "0x60009F5")]
		[Address(RVA = "0x1B227A8", Offset = "0x1B1E7A8", Length = "0x120")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700014A")]
	public static bool _0024RDPaOs
	{
		[Token(Token = "0x60009F6")]
		[Address(RVA = "0x1B16EB0", Offset = "0x1B12EB0", Length = "0xD8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700014B")]
	public static bool _0024yOjqiO
	{
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x1B22A54", Offset = "0x1B1EA54", Length = "0x74")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700014C")]
	public static bool _0024WGppCI
	{
		[Token(Token = "0x60009F9")]
		[Address(RVA = "0x1B17174", Offset = "0x1B13174", Length = "0x74")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x1700014D")]
	private Transform _0024OrCBuW
	{
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x1B22AC8", Offset = "0x1B1EAC8", Length = "0x28")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700014E")]
	public static byte _0024IVYkWz
	{
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x1B22AF0", Offset = "0x1B1EAF0", Length = "0xCC")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x1700014F")]
	public static byte _0024qpRVuG
	{
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x1B22BBC", Offset = "0x1B1EBBC", Length = "0xD4")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000150")]
	private string _0024eBNpgR
	{
		[Token(Token = "0x6000A06")]
		[Address(RVA = "0x1B23C60", Offset = "0x1B1FC60", Length = "0x114")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000151")]
	public bool _0024vnTxuA
	{
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0x1B28450", Offset = "0x1B24450", Length = "0x80")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000152")]
	public bool _0024lcpame
	{
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x1B2AB78", Offset = "0x1B26B78", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000153")]
	private string _0024FWzkhM
	{
		[Token(Token = "0x6000A3B")]
		[Address(RVA = "0x1B2B998", Offset = "0x1B27998", Length = "0x1D0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60009F7")]
	[Address(RVA = "0x1B228C8", Offset = "0x1B1E8C8", Length = "0x18C")]
	public static bool _0024RicGkI(Vector3 _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x60009FD")]
	[Address(RVA = "0x1B22C90", Offset = "0x1B1EC90", Length = "0x124")]
	public static Transform _0024HPmrJd(byte _1)
	{
		return null;
	}

	[Token(Token = "0x60009FE")]
	[Address(RVA = "0x1B22DB4", Offset = "0x1B1EDB4", Length = "0x29C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60009FF")]
	[Address(RVA = "0x1B23050", Offset = "0x1B1F050", Length = "0x230")]
	private void _0024jJGEpw()
	{
	}

	[Token(Token = "0x6000A00")]
	[Address(RVA = "0x1B23280", Offset = "0x1B1F280", Length = "0x314")]
	private static Mesh _0024PbNFSr(int _1, int _2)
	{
		return null;
	}

	[Token(Token = "0x6000A01")]
	[Address(RVA = "0x1B23594", Offset = "0x1B1F594", Length = "0x3FC")]
	private void _0024TYOrEK(Vector3 _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000A02")]
	[Address(RVA = "0x1B23990", Offset = "0x1B1F990", Length = "0x108")]
	private void _0024FaNDBv()
	{
	}

	[Token(Token = "0x6000A03")]
	[Address(RVA = "0x1B23A98", Offset = "0x1B1FA98", Length = "0x4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000A04")]
	[Address(RVA = "0x1B23A9C", Offset = "0x1B1FA9C", Length = "0xF0")]
	private void _0024cVTbvV()
	{
	}

	[Token(Token = "0x6000A05")]
	[Address(RVA = "0x1B23B8C", Offset = "0x1B1FB8C", Length = "0xD4")]
	private void _0024SwHrQB()
	{
	}

	[Token(Token = "0x6000A07")]
	[Address(RVA = "0x1B23D74", Offset = "0x1B1FD74", Length = "0x440")]
	private RemotePlayer _0024HMkRiY(Vehicle _1, int _2)
	{
		return null;
	}

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0x1B168D0", Offset = "0x1B128D0", Length = "0xA8")]
	public bool _0024PBLtFb(Vehicle _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x6000A09")]
	[Address(RVA = "0x1B241B4", Offset = "0x1B201B4", Length = "0xC0")]
	public bool _0024SWruRt(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0x1B15AD0", Offset = "0x1B11AD0", Length = "0xCC")]
	public bool _0024fsJbry(Vehicle _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x1B24274", Offset = "0x1B20274", Length = "0x160")]
	private bool _0024dQSjCt(Vehicle _1, out bool _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0x1B243D4", Offset = "0x1B203D4", Length = "0x3DC")]
	private string _0024DbtWLS(Vehicle _1)
	{
		return null;
	}

	[Token(Token = "0x6000A0D")]
	[Address(RVA = "0x1B247B0", Offset = "0x1B207B0", Length = "0x160")]
	public static float _0024ZkpfdI(int _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0x1B24910", Offset = "0x1B20910", Length = "0x5A4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A0F")]
	[Address(RVA = "0x1B25998", Offset = "0x1B21998", Length = "0x228")]
	private void _0024GSzxeE()
	{
	}

	[Token(Token = "0x6000A10")]
	[Address(RVA = "0x1B282D8", Offset = "0x1B242D8", Length = "0xA4")]
	private static bool _0024buwxHn()
	{
		return false;
	}

	[Token(Token = "0x6000A12")]
	[Address(RVA = "0x1B24EB4", Offset = "0x1B20EB4", Length = "0x3D4")]
	private void _0024qOOWXQ()
	{
	}

	[Token(Token = "0x6000A13")]
	[Address(RVA = "0x1B26128", Offset = "0x1B22128", Length = "0x5E4")]
	private void _0024zIdTaq(Vehicle _1, float _2)
	{
	}

	[Token(Token = "0x6000A14")]
	[Address(RVA = "0x1B28748", Offset = "0x1B24748", Length = "0x5C4")]
	public bool _0024YdsBBn(GunHands._0024ZSYPRu _1, Quaternion _2)
	{
		return false;
	}

	[Token(Token = "0x6000A15")]
	[Address(RVA = "0x1B284D0", Offset = "0x1B244D0", Length = "0x11C")]
	public void _0024bEPrUw(GunHands._0024ZSYPRu _1)
	{
	}

	[Token(Token = "0x6000A16")]
	[Address(RVA = "0x1B29600", Offset = "0x1B25600", Length = "0x1D4")]
	public bool _0024MGsXAQ(GunHands._0024ZSYPRu _1, out Vector3 _2, out Quaternion _3)
	{
		_2 = default;
		_3 = default;
		return false;
	}

	[Token(Token = "0x6000A17")]
	[Address(RVA = "0x1B297D4", Offset = "0x1B257D4", Length = "0x128")]
	public void _0024Ereyso(GunHands._0024ZSYPRu _1, Quaternion _2)
	{
	}

	[Token(Token = "0x6000A18")]
	[Address(RVA = "0x1B28D0C", Offset = "0x1B24D0C", Length = "0x2B8")]
	private Vehicle _0024dimbue(Vector3 _1, float _2, out int _3, bool _4 = false)
	{
		_3 = default;
		return null;
	}

	[Token(Token = "0x6000A19")]
	[Address(RVA = "0x1B298FC", Offset = "0x1B258FC", Length = "0x230")]
	private Vehicle _0024aVTkrm(Vector3 _1, out int _2)
	{
		_2 = default;
		return null;
	}

	[Token(Token = "0x6000A1A")]
	[Address(RVA = "0x1B29B2C", Offset = "0x1B25B2C", Length = "0xBC")]
	private static string _0024XGzfsu(Vehicle _1, int _2, string _3)
	{
		return null;
	}

	[Token(Token = "0x6000A1B")]
	[Address(RVA = "0x1B29BE8", Offset = "0x1B25BE8", Length = "0x258")]
	private static void _0024fZswoz(Vector3 _1, Vector3 _2, out Vector3 _3, out Quaternion _4, out float _5)
	{
		_3 = default;
		_4 = default;
		_5 = default;
	}

	[Token(Token = "0x6000A1C")]
	[Address(RVA = "0x1B28FC4", Offset = "0x1B24FC4", Length = "0x63C")]
	private void _0024ZAvdOq(Vehicle _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000A1D")]
	[Address(RVA = "0x1B25EB8", Offset = "0x1B21EB8", Length = "0x270")]
	private void _0024CQxJBo()
	{
	}

	[Token(Token = "0x6000A1E")]
	[Address(RVA = "0x1B25288", Offset = "0x1B21288", Length = "0x710")]
	public void _0024YoYunR(bool _1)
	{
	}

	[Token(Token = "0x6000A1F")]
	[Address(RVA = "0x1B26A2C", Offset = "0x1B22A2C", Length = "0x454")]
	private void _0024ddYlKm(float _1)
	{
	}

	[Token(Token = "0x6000A20")]
	[Address(RVA = "0x1B1A920", Offset = "0x1B16920", Length = "0x558")]
	public static void _0024ghoBJk(Vehicle _1)
	{
	}

	[Token(Token = "0x6000A21")]
	[Address(RVA = "0x1B1AE78", Offset = "0x1B16E78", Length = "0x1C0")]
	public static void _0024SUzLjj(Vehicle _1)
	{
	}

	[Token(Token = "0x6000A22")]
	[Address(RVA = "0x1B1B038", Offset = "0x1B17038", Length = "0x174")]
	public static void _0024GovaiG(Vehicle _1)
	{
	}

	[Token(Token = "0x6000A23")]
	[Address(RVA = "0x1B1A4D0", Offset = "0x1B164D0", Length = "0x15C")]
	public static Vector3 _0024akbuzd(Vector3 _1, ref float _2)
	{
		return default;
	}

	[Token(Token = "0x6000A24")]
	[Address(RVA = "0x1B29E40", Offset = "0x1B25E40", Length = "0x94")]
	private Vehicle _0024jtegQP(Collider _1)
	{
		return null;
	}

	[Token(Token = "0x6000A25")]
	[Address(RVA = "0x1B29ED4", Offset = "0x1B25ED4", Length = "0x54")]
	private Vehicle _0024gRVmQY(byte _1)
	{
		return null;
	}

	[Token(Token = "0x6000A26")]
	[Address(RVA = "0x1B29F28", Offset = "0x1B25F28", Length = "0x1A8")]
	public static int _0024BcaPPG(Collider _1, string _2 = null)
	{
		return 0;
	}

	[Token(Token = "0x6000A27")]
	[Address(RVA = "0x1B2A0D0", Offset = "0x1B260D0", Length = "0x1F8")]
	public static bool _0024cqhJzJ(byte _1, Vector3 _2, Vector3 _3, float _4, float _5, Collider _6)
	{
		return false;
	}

	[Token(Token = "0x6000A28")]
	[Address(RVA = "0x1B2A2C8", Offset = "0x1B262C8", Length = "0x1D8")]
	public static bool _0024EMaUkU(byte _1, Vector3 _2, Vector3 _3, Vector3 _4)
	{
		return false;
	}

	[Token(Token = "0x6000A29")]
	[Address(RVA = "0x1B2A4A0", Offset = "0x1B264A0", Length = "0x114")]
	public static bool _0024akxNvh(byte _1, Collider _2)
	{
		return false;
	}

	[Token(Token = "0x6000A2A")]
	[Address(RVA = "0x1B2A5B4", Offset = "0x1B265B4", Length = "0xEC")]
	public static bool _0024fTvbod(byte _1)
	{
		return false;
	}

	[Token(Token = "0x6000A2B")]
	[Address(RVA = "0x1B2A6A0", Offset = "0x1B266A0", Length = "0x10C")]
	private bool _0024FzUErO(Vehicle _1)
	{
		return false;
	}

	[Token(Token = "0x6000A2C")]
	[Address(RVA = "0x1B133C4", Offset = "0x1B0F3C4", Length = "0x158")]
	public static bool _0024NgUpLa(Collider _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x6000A2D")]
	[Address(RVA = "0x1B2A7AC", Offset = "0x1B267AC", Length = "0x308")]
	private void _0024SwuwRQ(Vehicle _1, float _2, bool _3)
	{
	}

	[Token(Token = "0x6000A2E")]
	[Address(RVA = "0x1B2AAB4", Offset = "0x1B26AB4", Length = "0xC4")]
	private bool _0024HmRoiT(Vehicle _1)
	{
		return false;
	}

	[Token(Token = "0x6000A30")]
	[Address(RVA = "0x1B142F0", Offset = "0x1B102F0", Length = "0x88")]
	public bool _0024pdBxAm(Vehicle _1)
	{
		return false;
	}

	[Token(Token = "0x6000A31")]
	[Address(RVA = "0x1B14378", Offset = "0x1B10378", Length = "0xB0")]
	public float _0024CpTZoP(Vehicle _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000A32")]
	[Address(RVA = "0x1B14190", Offset = "0x1B10190", Length = "0x160")]
	public bool _0024gBrNlB(Vehicle _1)
	{
		return false;
	}

	[Token(Token = "0x6000A33")]
	[Address(RVA = "0x1B13F40", Offset = "0x1B0FF40", Length = "0x250")]
	public void _0024XgYQXT(Vehicle _1)
	{
	}

	[Token(Token = "0x6000A34")]
	[Address(RVA = "0x1B2AB80", Offset = "0x1B26B80", Length = "0x2EC")]
	public static void _0024lugBig(string _1, Vector3 _2, float _3, float _4, int _5 = -1)
	{
	}

	[Token(Token = "0x6000A35")]
	[Address(RVA = "0x1B25BC0", Offset = "0x1B21BC0", Length = "0x2F8")]
	private void _0024BzbLRL(Vehicle _1, string _2, bool _3)
	{
	}

	[Token(Token = "0x6000A36")]
	[Address(RVA = "0x1B2670C", Offset = "0x1B2270C", Length = "0x320")]
	private void _0024DdVxdx(Vehicle _1, bool _2 = false)
	{
	}

	[Token(Token = "0x6000A37")]
	[Address(RVA = "0x1B15E18", Offset = "0x1B11E18", Length = "0x310")]
	public static void _0024lgsGxK(Vehicle _1, int _2, byte _3)
	{
	}

	[Token(Token = "0x6000A38")]
	[Address(RVA = "0x1B2AF30", Offset = "0x1B26F30", Length = "0x988")]
	public void _0024XNztQK(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000A39")]
	[Address(RVA = "0x1B175C4", Offset = "0x1B135C4", Length = "0xE0")]
	public bool _0024vcjdTS(string _1)
	{
		return false;
	}

	[Token(Token = "0x6000A3A")]
	[Address(RVA = "0x1B2837C", Offset = "0x1B2437C", Length = "0xD4")]
	private void _0024YRJEHg(string _1)
	{
	}

	[Token(Token = "0x6000A3C")]
	[Address(RVA = "0x1B26E80", Offset = "0x1B22E80", Length = "0x1458")]
	private void _0024IlDMCZ()
	{
	}

	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0x1B2BB68", Offset = "0x1B27B68", Length = "0x5C")]
	private void _0024kEaIKW()
	{
	}

	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0x1B285EC", Offset = "0x1B245EC", Length = "0x15C")]
	private void _0024TmZZhn(ref int _1, float _2)
	{
	}

	[Token(Token = "0x6000A3F")]
	[Address(RVA = "0x1B2B938", Offset = "0x1B27938", Length = "0x60")]
	private static float _0024kBaPHD(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0x1B2AE6C", Offset = "0x1B26E6C", Length = "0xC4")]
	private void _0024JUebkH(ref int _1, float _2)
	{
	}

	[Token(Token = "0x6000A41")]
	[Address(RVA = "0x1B2B8B8", Offset = "0x1B278B8", Length = "0x80")]
	private static float _0024vgjxzG(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000A42")]
	[Address(RVA = "0x1B2BBC4", Offset = "0x1B27BC4", Length = "0xDC")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000A43")]
	[Address(RVA = "0x1B2BCA0", Offset = "0x1B27CA0", Length = "0x1AC")]
	public Vehicles()
	{
	}
}
