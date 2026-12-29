using Cpp2ILInjected;
using UnityEngine;

namespace GorillaLocomotion;

[Token(Token = "0x200022D")]
public class Player : MonoBehaviour
{
	[Token(Token = "0x4001768")]
	private static Player _0024KZozuf;

	[Token(Token = "0x4001769")]
	[FieldOffset(Offset = "0x20")]
	public SphereCollider headCollider;

	[Token(Token = "0x400176A")]
	[FieldOffset(Offset = "0x28")]
	public CapsuleCollider bodyCollider;

	[Token(Token = "0x400176B")]
	[FieldOffset(Offset = "0x30")]
	public Transform leftHandFollower;

	[Token(Token = "0x400176C")]
	[FieldOffset(Offset = "0x38")]
	public Transform rightHandFollower;

	[Token(Token = "0x400176D")]
	[FieldOffset(Offset = "0x40")]
	public Transform rightHandTransform;

	[Token(Token = "0x400176E")]
	[FieldOffset(Offset = "0x48")]
	public Transform leftHandTransform;

	[Token(Token = "0x400176F")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 _0024SKrJkh;

	[Token(Token = "0x4001770")]
	[FieldOffset(Offset = "0x5C")]
	private Vector3 _0024WUaRrb;

	[Token(Token = "0x4001771")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 _0024dCCAor;

	[Token(Token = "0x4001772")]
	[FieldOffset(Offset = "0x78")]
	private Rigidbody _0024mIEuoK;

	[Token(Token = "0x4001773")]
	[FieldOffset(Offset = "0x80")]
	public int velocityHistorySize;

	[Token(Token = "0x4001774")]
	[FieldOffset(Offset = "0x84")]
	public float maxArmLength;

	[Token(Token = "0x4001775")]
	[FieldOffset(Offset = "0x88")]
	public float unStickDistance;

	[Token(Token = "0x4001776")]
	[FieldOffset(Offset = "0x8C")]
	public float velocityLimit;

	[Token(Token = "0x4001777")]
	[FieldOffset(Offset = "0x90")]
	public float maxJumpSpeed;

	[Token(Token = "0x4001778")]
	[FieldOffset(Offset = "0x94")]
	public float jumpMultiplier;

	[Token(Token = "0x4001779")]
	[FieldOffset(Offset = "0x98")]
	public float minimumRaycastDistance;

	[Token(Token = "0x400177A")]
	[FieldOffset(Offset = "0x9C")]
	public float defaultSlideFactor;

	[Token(Token = "0x400177B")]
	[FieldOffset(Offset = "0xA0")]
	public float defaultPrecision;

	[Token(Token = "0x400177C")]
	[FieldOffset(Offset = "0xA8")]
	private Vector3[] _0024qZDnac;

	[Token(Token = "0x400177D")]
	[FieldOffset(Offset = "0xB0")]
	private float[] _0024uJNhqb;

	[Token(Token = "0x400177E")]
	private const float _0024MkFSYz = 72f;

	[Token(Token = "0x400177F")]
	[FieldOffset(Offset = "0xB8")]
	private int _0024Qyvjnh;

	[Token(Token = "0x4001780")]
	[FieldOffset(Offset = "0xBC")]
	private Vector3 _0024jCQtCB;

	[Token(Token = "0x4001781")]
	[FieldOffset(Offset = "0xC8")]
	private Vector3 _0024NRaMBF;

	[Token(Token = "0x4001782")]
	[FieldOffset(Offset = "0xD4")]
	private bool _0024cbjpio;

	[Token(Token = "0x4001783")]
	[FieldOffset(Offset = "0xD8")]
	private Vector3 _0024JotOpT;

	[Token(Token = "0x4001784")]
	[FieldOffset(Offset = "0xE4")]
	public Vector3 rightHandOffset;

	[Token(Token = "0x4001785")]
	[FieldOffset(Offset = "0xF0")]
	public Vector3 leftHandOffset;

	[Token(Token = "0x4001786")]
	[FieldOffset(Offset = "0xFC")]
	public LayerMask locomotionEnabledLayers;

	[Token(Token = "0x4001787")]
	[FieldOffset(Offset = "0x100")]
	public bool wasLeftHandTouching;

	[Token(Token = "0x4001788")]
	[FieldOffset(Offset = "0x101")]
	public bool wasRightHandTouching;

	[Token(Token = "0x4001789")]
	[FieldOffset(Offset = "0x102")]
	public bool disableMovement;

	[Token(Token = "0x400178A")]
	[FieldOffset(Offset = "0x103")]
	public bool seated;

	[Token(Token = "0x17000270")]
	public static Player _0024ZMneaX
	{
		[Token(Token = "0x600128A")]
		[Address(RVA = "0x1A6371C", Offset = "0x1A5F71C", Length = "0x48")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600128B")]
	[Address(RVA = "0x1A63764", Offset = "0x1A5F764", Length = "0xE8")]
	private void Awake()
	{
	}

	[Token(Token = "0x600128C")]
	[Address(RVA = "0x1A6384C", Offset = "0x1A5F84C", Length = "0x168")]
	public void _0024FUPQtM()
	{
	}

	[Token(Token = "0x600128D")]
	[Address(RVA = "0x1A639B4", Offset = "0x1A5F9B4", Length = "0x1F0")]
	public void _0024YsWynl(Vector3 _1)
	{
	}

	[Token(Token = "0x600128E")]
	[Address(RVA = "0x1A63FE4", Offset = "0x1A5FFE4", Length = "0x130")]
	public void _0024kfgjds()
	{
	}

	[Token(Token = "0x600128F")]
	[Address(RVA = "0x1A63BA4", Offset = "0x1A5FBA4", Length = "0x220")]
	private Vector3 _0024ZxhPXT()
	{
		return default;
	}

	[Token(Token = "0x6001290")]
	[Address(RVA = "0x1A63DC4", Offset = "0x1A5FDC4", Length = "0x220")]
	private Vector3 _0024mxKqLx()
	{
		return default;
	}

	[Token(Token = "0x6001291")]
	[Address(RVA = "0x1A64114", Offset = "0x1A60114", Length = "0x80")]
	private Vector3 _0024oIqFVX(Transform _1, Vector3 _2)
	{
		return default;
	}

	[Token(Token = "0x6001292")]
	[Address(RVA = "0x1A64194", Offset = "0x1A60194", Length = "0xFD8")]
	private void Update()
	{
	}

	[Token(Token = "0x6001293")]
	[Address(RVA = "0x1A6516C", Offset = "0x1A6116C", Length = "0x3C4")]
	private bool _0024fzjsan(Vector3 _1, float _2, Vector3 _3, float _4, out Vector3 _5, bool _6)
	{
		_5 = default;
		return false;
	}

	[Token(Token = "0x6001294")]
	[Address(RVA = "0x1A65718", Offset = "0x1A61718", Length = "0x478")]
	private bool _0024FtanBA(Vector3 _1, float _2, Vector3 _3, float _4, out Vector3 _5, out RaycastHit _6)
	{
		_5 = default;
		_6 = default;
		return false;
	}

	[Token(Token = "0x6001295")]
	[Address(RVA = "0x1A65B90", Offset = "0x1A61B90", Length = "0x14")]
	public bool _0024wLVcAp(bool _1)
	{
		return false;
	}

	[Token(Token = "0x6001296")]
	[Address(RVA = "0x1A65BA4", Offset = "0x1A61BA4", Length = "0x334")]
	public void _0024twLbfk(float _1)
	{
	}

	[Token(Token = "0x6001297")]
	[Address(RVA = "0x1A65530", Offset = "0x1A61530", Length = "0x1E8")]
	private void _0024NJTYBq()
	{
	}

	[Token(Token = "0x6001298")]
	[Address(RVA = "0x1A65ED8", Offset = "0x1A61ED8", Length = "0x2C")]
	public Player()
	{
	}
}
