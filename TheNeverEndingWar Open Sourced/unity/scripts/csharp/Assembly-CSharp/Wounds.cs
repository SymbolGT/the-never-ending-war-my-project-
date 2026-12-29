using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000223")]
public class Wounds : MonoBehaviour
{
	[Token(Token = "0x2000224")]
	private class _0024lNcuhp
	{
		[Token(Token = "0x400171C")]
		[FieldOffset(Offset = "0x10")]
		public Vector3[] _0024qcxWKI;

		[Token(Token = "0x400171D")]
		[FieldOffset(Offset = "0x18")]
		public BoneWeight[] _0024rFJIXT;

		[Token(Token = "0x400171E")]
		[FieldOffset(Offset = "0x20")]
		public Matrix4x4[] _0024QRnGiS;

		[Token(Token = "0x400171F")]
		[FieldOffset(Offset = "0x28")]
		public int[] _0024NgWTqG;

		[Token(Token = "0x600126A")]
		[Address(RVA = "0x1A5E2A0", Offset = "0x1A5A2A0", Length = "0x8")]
		public _0024lNcuhp()
		{
		}
	}

	[Token(Token = "0x2000225")]
	private class _0024lbyfDt
	{
		[Token(Token = "0x4001720")]
		[FieldOffset(Offset = "0x10")]
		public SkinnedMeshRenderer _0024IldKZj;

		[Token(Token = "0x4001721")]
		[FieldOffset(Offset = "0x18")]
		public Transform[] _0024KGQMhA;

		[Token(Token = "0x4001722")]
		[FieldOffset(Offset = "0x20")]
		public _0024lNcuhp _0024XlHJle;

		[Token(Token = "0x600126B")]
		[Address(RVA = "0x1A5E298", Offset = "0x1A5A298", Length = "0x8")]
		public _0024lbyfDt()
		{
		}
	}

	[Token(Token = "0x2000226")]
	private class _0024NyiUvf
	{
		[Token(Token = "0x4001723")]
		[FieldOffset(Offset = "0x10")]
		public readonly List<_0024lbyfDt> _0024EYyDqn;

		[Token(Token = "0x4001724")]
		[FieldOffset(Offset = "0x18")]
		public int _0024haLraz;

		[Token(Token = "0x4001725")]
		[FieldOffset(Offset = "0x1C")]
		public int _0024QpDPLS;

		[Token(Token = "0x600126C")]
		[Address(RVA = "0x1A5E210", Offset = "0x1A5A210", Length = "0x88")]
		public _0024NyiUvf()
		{
		}
	}

	[Token(Token = "0x2000227")]
	private class _0024gRULNK
	{
		[Token(Token = "0x4001726")]
		[FieldOffset(Offset = "0x10")]
		public GameObject _0024hgvwjd;

		[Token(Token = "0x4001727")]
		[FieldOffset(Offset = "0x18")]
		public Mesh _0024hgizRw;

		[Token(Token = "0x4001728")]
		[FieldOffset(Offset = "0x20")]
		public Renderer _0024HSfTqn;

		[Token(Token = "0x4001729")]
		[FieldOffset(Offset = "0x28")]
		public GorillaBodyRig _0024OOmyxl;

		[Token(Token = "0x400172A")]
		[FieldOffset(Offset = "0x30")]
		public Color _0024jdgnMi;

		[Token(Token = "0x400172B")]
		[FieldOffset(Offset = "0x40")]
		public float _0024tebaPq;

		[Token(Token = "0x400172C")]
		[FieldOffset(Offset = "0x44")]
		public float _0024MFvjez;

		[Token(Token = "0x400172D")]
		[FieldOffset(Offset = "0x48")]
		public float _0024LuFAee;

		[Token(Token = "0x400172E")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024kxLEzN;

		[Token(Token = "0x400172F")]
		[FieldOffset(Offset = "0x50")]
		public float _0024OdRhQN;

		[Token(Token = "0x4001730")]
		[FieldOffset(Offset = "0x54")]
		public Vector3 _0024nwlXSC;

		[Token(Token = "0x4001731")]
		[FieldOffset(Offset = "0x60")]
		public Transform _0024XUqxHq;

		[Token(Token = "0x4001732")]
		[FieldOffset(Offset = "0x68")]
		public Vector3 _0024VlNFpc;

		[Token(Token = "0x600126D")]
		[Address(RVA = "0x1A5F580", Offset = "0x1A5B580", Length = "0x8")]
		public _0024gRULNK()
		{
		}
	}

	[Token(Token = "0x2000228")]
	private struct _0024VYqxdt
	{
		[Token(Token = "0x4001733")]
		[FieldOffset(Offset = "0x0")]
		public Vector3 _0024liRaSG;

		[Token(Token = "0x4001734")]
		[FieldOffset(Offset = "0xC")]
		public Vector2 _0024NjEaaa;
	}

	[CompilerGenerated]
	[Token(Token = "0x4001705")]
	private static Wounds _0024olEyqA;

	[Token(Token = "0x4001706")]
	[FieldOffset(Offset = "0x20")]
	public float entrySize;

	[Token(Token = "0x4001707")]
	[FieldOffset(Offset = "0x24")]
	public float exitSize;

	[Token(Token = "0x4001708")]
	[FieldOffset(Offset = "0x28")]
	public float lastTime;

	[Token(Token = "0x4001709")]
	[FieldOffset(Offset = "0x2C")]
	public float fadeTime;

	[Token(Token = "0x400170A")]
	[FieldOffset(Offset = "0x30")]
	public float bleedTime;

	[Token(Token = "0x400170B")]
	[FieldOffset(Offset = "0x34")]
	public int perBody;

	[Token(Token = "0x400170C")]
	[FieldOffset(Offset = "0x38")]
	public float flinch;

	[Token(Token = "0x400170D")]
	private const string _0024GbqHKy = "Blood Patch";

	[Token(Token = "0x400170E")]
	[FieldOffset(Offset = "0x40")]
	private readonly Dictionary<Mesh, _0024lNcuhp> _0024BqXinv;

	[Token(Token = "0x400170F")]
	[FieldOffset(Offset = "0x48")]
	private readonly Dictionary<GorillaBodyRig, _0024NyiUvf> _0024jQibPp;

	[Token(Token = "0x4001710")]
	[FieldOffset(Offset = "0x50")]
	private readonly List<_0024gRULNK> _0024ByZffg;

	[Token(Token = "0x4001711")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<Vector3> _0024CvwuRy;

	[Token(Token = "0x4001712")]
	[FieldOffset(Offset = "0x60")]
	private readonly List<Vector2> _0024wBuCAc;

	[Token(Token = "0x4001713")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<int> _0024zUyHZe;

	[Token(Token = "0x4001714")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<int> _0024WzUvbw;

	[Token(Token = "0x4001715")]
	[FieldOffset(Offset = "0x78")]
	private List<_0024VYqxdt> _0024qsIvSJ;

	[Token(Token = "0x4001716")]
	[FieldOffset(Offset = "0x80")]
	private List<_0024VYqxdt> _0024dTAdqy;

	[Token(Token = "0x4001717")]
	[FieldOffset(Offset = "0x88")]
	private Matrix4x4[] _0024vlvajy;

	[Token(Token = "0x4001718")]
	[FieldOffset(Offset = "0x90")]
	private Vector3[] _0024wxonmI;

	[Token(Token = "0x4001719")]
	[FieldOffset(Offset = "0x98")]
	private MaterialPropertyBlock _0024KGprax;

	[Token(Token = "0x400171A")]
	[FieldOffset(Offset = "0xA0")]
	public int gashes;

	[Token(Token = "0x400171B")]
	private static Material _0024oxtOsR;

	[Token(Token = "0x1700026E")]
	public static Wounds _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6001251")]
		[Address(RVA = "0x1A5B9BC", Offset = "0x1A579BC", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001252")]
		[Address(RVA = "0x1A5BA04", Offset = "0x1A57A04", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x6001253")]
	[Address(RVA = "0x1A5BA5C", Offset = "0x1A57A5C", Length = "0xA4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001254")]
	[Address(RVA = "0x1A5BB00", Offset = "0x1A57B00", Length = "0x194")]
	public static void _0024Zejkzw(GameObject _1)
	{
	}

	[Token(Token = "0x6001255")]
	[Address(RVA = "0x1A5BDD8", Offset = "0x1A57DD8", Length = "0x1C8")]
	public static void _0024qRwTSV(GorillaBodyRig _1, Vector3 _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6001256")]
	[Address(RVA = "0x1A5C39C", Offset = "0x1A5839C", Length = "0x110")]
	public static void _0024CxyTrM(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x6001257")]
	[Address(RVA = "0x1A5C4AC", Offset = "0x1A584AC", Length = "0x110")]
	public static void _0024VImxqn(Mesh _1)
	{
	}

	[Token(Token = "0x6001258")]
	[Address(RVA = "0x1A5C5BC", Offset = "0x1A585BC", Length = "0x22C")]
	public static void _0024CYwoNA(GorillaBodyRig _1, Transform _2, Vector3 _3, Vector3 _4, Vector3 _5, float _6, float _7)
	{
	}

	[Token(Token = "0x6001259")]
	[Address(RVA = "0x1A5C7E8", Offset = "0x1A587E8", Length = "0x564")]
	private void _0024OMLJpc(GorillaBodyRig _1, Vector3 _2, Vector3 _3, Vector3 _4, float _5, float _6)
	{
	}

	[Token(Token = "0x600125A")]
	[Address(RVA = "0x1A5BFA0", Offset = "0x1A57FA0", Length = "0x3FC")]
	private void _0024RZoPHV(GorillaBodyRig _1, Vector3 _2, Vector3 _3)
	{
	}

	[Token(Token = "0x600125B")]
	[Address(RVA = "0x1A5CEEC", Offset = "0x1A58EEC", Length = "0x300")]
	private _0024NyiUvf _0024FuyXKO(GorillaBodyRig _1)
	{
		return null;
	}

	[Token(Token = "0x600125C")]
	[Address(RVA = "0x1A5BC94", Offset = "0x1A57C94", Length = "0x144")]
	private _0024lNcuhp _0024ewyfCY(Mesh _1)
	{
		return null;
	}

	[Token(Token = "0x600125D")]
	[Address(RVA = "0x1A5E2A8", Offset = "0x1A5A2A8", Length = "0x4B8")]
	private void _0024NykFWn(_0024lbyfDt _1)
	{
	}

	[Token(Token = "0x600125E")]
	[Address(RVA = "0x1A5D1EC", Offset = "0x1A591EC", Length = "0x1024")]
	private void _0024cHVJBh(GorillaBodyRig _1, _0024NyiUvf _2, Vector3 _3, Vector3 _4, float _5, bool _6, Vector3 _7 = default(Vector3), float _8 = 0f)
	{
	}

	[Token(Token = "0x600125F")]
	[Address(RVA = "0x1A5E760", Offset = "0x1A5A760", Length = "0x2B0")]
	private Vector3 _0024ueIhQd(_0024lNcuhp _1, Vector3 _2, float _3, Vector3 _4)
	{
		return default;
	}

	[Token(Token = "0x6001260")]
	[Address(RVA = "0x1A5EA10", Offset = "0x1A5AA10", Length = "0xB70")]
	private void _0024oKmcUV(_0024lNcuhp _1, Transform _2, Vector3 _3, Vector3 _4, Vector3 _5, Vector3 _6, int _7, float _8)
	{
	}

	[Token(Token = "0x6001261")]
	[Address(RVA = "0x1A5F588", Offset = "0x1A5B588", Length = "0x68")]
	private static _0024VYqxdt _0024cKAtAM(Vector3 _1, Vector3 _2, Vector3 _3, Vector3 _4, Vector3 _5)
	{
		return default;
	}

	[Token(Token = "0x6001262")]
	[Address(RVA = "0x1A5F5F0", Offset = "0x1A5B5F0", Length = "0x364")]
	private void _0024pOuLPQ(int _1, float _2)
	{
	}

	[Token(Token = "0x6001263")]
	[Address(RVA = "0x1A5CD4C", Offset = "0x1A58D4C", Length = "0xFC")]
	private void _0024xwvARl(_0024gRULNK _1, float _2)
	{
	}

	[Token(Token = "0x6001264")]
	[Address(RVA = "0x1A5CE48", Offset = "0x1A58E48", Length = "0xA4")]
	private static void _0024fFHhqz(_0024gRULNK _1, bool _2)
	{
	}

	[Token(Token = "0x6001265")]
	[Address(RVA = "0x1A5F954", Offset = "0x1A5B954", Length = "0x13C")]
	public static void _0024xbGSMv(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x6001266")]
	[Address(RVA = "0x1A5FA90", Offset = "0x1A5BA90", Length = "0xF4")]
	public static void _0024FcCgmL(Transform _1, Transform _2)
	{
	}

	[Token(Token = "0x6001267")]
	[Address(RVA = "0x1A5FB84", Offset = "0x1A5BB84", Length = "0x13C")]
	public static void _0024aQymvt(Transform _1)
	{
	}

	[Token(Token = "0x6001268")]
	[Address(RVA = "0x1A5FCC0", Offset = "0x1A5BCC0", Length = "0x2C0")]
	private void Update()
	{
	}

	[Token(Token = "0x6001269")]
	[Address(RVA = "0x1A5FF80", Offset = "0x1A5BF80", Length = "0x338")]
	public Wounds()
	{
	}
}
