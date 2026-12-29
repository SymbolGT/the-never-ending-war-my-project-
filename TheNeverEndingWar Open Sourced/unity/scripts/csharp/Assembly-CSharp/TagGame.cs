using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20000FD")]
public class TagGame : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000873")]
	private static TagGame _0024NTliDE;

	[Token(Token = "0x4000874")]
	[FieldOffset(Offset = "0x20")]
	public PlayerNetwork network;

	[Token(Token = "0x4000875")]
	[FieldOffset(Offset = "0x28")]
	public RoomManager rooms;

	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x30")]
	public Material lavaMaterial;

	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip taggedClip;

	[Token(Token = "0x4000878")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip gameOverClip;

	[Range(0f, 2f)]
	[Token(Token = "0x4000879")]
	[FieldOffset(Offset = "0x48")]
	public float taggedVolume;

	[Range(0f, 2f)]
	[Token(Token = "0x400087A")]
	[FieldOffset(Offset = "0x4C")]
	public float gameOverVolume;

	[Token(Token = "0x400087B")]
	[FieldOffset(Offset = "0x50")]
	public int minPlayers;

	[Token(Token = "0x400087C")]
	[FieldOffset(Offset = "0x54")]
	public float tagReach;

	[Token(Token = "0x400087D")]
	[FieldOffset(Offset = "0x58")]
	public float restartDelay;

	[Token(Token = "0x400087E")]
	[FieldOffset(Offset = "0x5C")]
	public float stateInterval;

	[Token(Token = "0x400087F")]
	[FieldOffset(Offset = "0x60")]
	public int furSlot;

	[Token(Token = "0x4000880")]
	[FieldOffset(Offset = "0x64")]
	public float lavaSpeedBoost;

	[Token(Token = "0x4000881")]
	private const byte _0024LUBddn = 4;

	[Token(Token = "0x4000882")]
	private const byte _0024iTjzIV = 5;

	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0x68")]
	private readonly HashSet<string> _0024RlHEAn;

	[Token(Token = "0x4000884")]
	[FieldOffset(Offset = "0x70")]
	private readonly HashSet<string> _0024UGLySj;

	[Token(Token = "0x4000885")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<string> _0024nuwynd;

	[Token(Token = "0x4000886")]
	[FieldOffset(Offset = "0x80")]
	private readonly Dictionary<Renderer, Material[]> _0024vAKMLI;

	[Token(Token = "0x4000887")]
	[FieldOffset(Offset = "0x88")]
	private readonly byte[] _0024YSeaJC;

	[Token(Token = "0x4000888")]
	[FieldOffset(Offset = "0x90")]
	private ushort _0024nCjiJC;

	[Token(Token = "0x4000889")]
	[FieldOffset(Offset = "0x92")]
	private bool _0024MZudVf;

	[Token(Token = "0x400088A")]
	[FieldOffset(Offset = "0x94")]
	private float _0024kDMGGA;

	[Token(Token = "0x400088B")]
	[FieldOffset(Offset = "0x98")]
	private float _0024TslJIh;

	[Token(Token = "0x400088C")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024DUzifI;

	[Token(Token = "0x400088D")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024lIUqHg;

	[Token(Token = "0x400088E")]
	[FieldOffset(Offset = "0xA8")]
	private AudioSource _0024pGVUht;

	[Token(Token = "0x400088F")]
	[FieldOffset(Offset = "0xB0")]
	private AudioSource _0024QQePkO;

	[Token(Token = "0x4000890")]
	[FieldOffset(Offset = "0xB8")]
	private GorillaBodyRig _0024wTzIsp;

	[Token(Token = "0x4000891")]
	[FieldOffset(Offset = "0xC0")]
	private float _0024BaiIGt;

	[Token(Token = "0x4000892")]
	[FieldOffset(Offset = "0xC4")]
	private float _0024PmKiOe;

	[Token(Token = "0x4000893")]
	[FieldOffset(Offset = "0xC8")]
	private bool _0024CnNWGc;

	[Token(Token = "0x170000F2")]
	public static TagGame _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0x1AE5BC0", Offset = "0x1AE1BC0", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x1AE5C08", Offset = "0x1AE1C08", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x170000F3")]
	public bool _0024TuhcKq
	{
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0x1AE5C60", Offset = "0x1AE1C60", Length = "0x10")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000F4")]
	public bool _0024RNniif
	{
		[Token(Token = "0x60006EF")]
		[Address(RVA = "0x1AE5C70", Offset = "0x1AE1C70", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000F5")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0x1AE5C78", Offset = "0x1AE1C78", Length = "0xB0")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000F6")]
	public int _0024RDPaOs
	{
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x1AE5D28", Offset = "0x1AE1D28", Length = "0x168")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x60006F2")]
	[Address(RVA = "0x1AE5E90", Offset = "0x1AE1E90", Length = "0x58")]
	private void Awake()
	{
	}

	[Token(Token = "0x60006F3")]
	[Address(RVA = "0x1AE5EE8", Offset = "0x1AE1EE8", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60006F4")]
	[Address(RVA = "0x1AE5F68", Offset = "0x1AE1F68", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60006F5")]
	[Address(RVA = "0x1AE5FE8", Offset = "0x1AE1FE8", Length = "0x34")]
	private void _0024bBgLHe()
	{
	}

	[Token(Token = "0x60006F6")]
	[Address(RVA = "0x1AE6504", Offset = "0x1AE2504", Length = "0x2BC")]
	private void Start()
	{
	}

	[Token(Token = "0x60006F7")]
	[Address(RVA = "0x1AE67C0", Offset = "0x1AE27C0", Length = "0x49C")]
	private void Update()
	{
	}

	[Token(Token = "0x60006F8")]
	[Address(RVA = "0x1AE7700", Offset = "0x1AE3700", Length = "0x114")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x60006F9")]
	[Address(RVA = "0x1AE6C5C", Offset = "0x1AE2C5C", Length = "0x148")]
	private bool _0024PsOZsG(string _1)
	{
		return false;
	}

	[Token(Token = "0x60006FA")]
	[Address(RVA = "0x1AE6DA4", Offset = "0x1AE2DA4", Length = "0x410")]
	private void _0024eMLoWk()
	{
	}

	[Token(Token = "0x60006FB")]
	[Address(RVA = "0x1AE7814", Offset = "0x1AE3814", Length = "0xF0")]
	private void _0024uEUcTe()
	{
	}

	[Token(Token = "0x60006FC")]
	[Address(RVA = "0x1AE7904", Offset = "0x1AE3904", Length = "0xA8")]
	private string _0024pkLkKA()
	{
		return null;
	}

	[Token(Token = "0x60006FD")]
	[Address(RVA = "0x1AE71B4", Offset = "0x1AE31B4", Length = "0x54C")]
	private void _0024Hwflxy(string _1)
	{
	}

	[Token(Token = "0x60006FE")]
	[Address(RVA = "0x1AE8028", Offset = "0x1AE4028", Length = "0x68")]
	private static bool _0024mWSGed(Vector3 _1, Vector3 _2, Vector3 _3, float _4)
	{
		return false;
	}

	[Token(Token = "0x60006FF")]
	[Address(RVA = "0x1AE8090", Offset = "0x1AE4090", Length = "0x244")]
	private void _0024EfkErx(string _1, string _2)
	{
	}

	[Token(Token = "0x6000700")]
	[Address(RVA = "0x1AE82D4", Offset = "0x1AE42D4", Length = "0x164")]
	private void _0024pRxaBg(string _1, string _2)
	{
	}

	[Token(Token = "0x6000701")]
	[Address(RVA = "0x1AE79AC", Offset = "0x1AE39AC", Length = "0x2D4")]
	private void _0024urfHKz()
	{
	}

	[Token(Token = "0x6000702")]
	[Address(RVA = "0x1AE8438", Offset = "0x1AE4438", Length = "0x414")]
	public void _0024xeISdj(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000703")]
	[Address(RVA = "0x1AE7C80", Offset = "0x1AE3C80", Length = "0x3A8")]
	private void _0024iPkHFH(HashSet<string> _1, bool _2)
	{
	}

	[Token(Token = "0x6000704")]
	[Address(RVA = "0x1AE601C", Offset = "0x1AE201C", Length = "0x4E8")]
	private void _0024NwBwqz()
	{
	}

	[Token(Token = "0x6000705")]
	[Address(RVA = "0x1AE884C", Offset = "0x1AE484C", Length = "0x2F4")]
	private void _0024ujKKCv(GameObject _1, bool _2, int _3)
	{
	}

	[Token(Token = "0x6000706")]
	[Address(RVA = "0x1AE8B40", Offset = "0x1AE4B40", Length = "0x1BC")]
	public TagGame()
	{
	}
}
