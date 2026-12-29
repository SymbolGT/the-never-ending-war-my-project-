using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200015C")]
public class Artillery : MonoBehaviour
{
	[Token(Token = "0x200015D")]
	private class _0024usrZCm
	{
		[Token(Token = "0x4000D28")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024qLWGcg;

		[Token(Token = "0x4000D29")]
		[FieldOffset(Offset = "0x1C")]
		public Vector3 _0024NhEsqW;

		[Token(Token = "0x4000D2A")]
		[FieldOffset(Offset = "0x28")]
		public float _0024HSTTyt;

		[Token(Token = "0x4000D2B")]
		[FieldOffset(Offset = "0x30")]
		public Transform _0024vYLvtw;

		[Token(Token = "0x4000D2C")]
		[FieldOffset(Offset = "0x38")]
		public float _0024HwjBVt;

		[Token(Token = "0x4000D2D")]
		[FieldOffset(Offset = "0x3C")]
		public bool _0024uSNNkm;

		[Token(Token = "0x6000A8C")]
		[Address(RVA = "0x1952500", Offset = "0x194E500", Length = "0x8")]
		public _0024usrZCm()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000D14")]
	private static Artillery _0024ddnJzU;

	[Token(Token = "0x4000D15")]
	public const byte _0024Qtdrdv = 29;

	[Token(Token = "0x4000D16")]
	[FieldOffset(Offset = "0x20")]
	public int map;

	[Token(Token = "0x4000D17")]
	[FieldOffset(Offset = "0x24")]
	public Vector2 area;

	[Token(Token = "0x4000D18")]
	[FieldOffset(Offset = "0x30")]
	public Transform[] keepClear;

	[Token(Token = "0x4000D19")]
	[FieldOffset(Offset = "0x38")]
	public float clearRadius;

	[Token(Token = "0x4000D1A")]
	[FieldOffset(Offset = "0x3C")]
	public float playerGap;

	[Token(Token = "0x4000D1B")]
	[FieldOffset(Offset = "0x40")]
	public Vector2 wait;

	[Range(0f, 1f)]
	[Token(Token = "0x4000D1C")]
	[FieldOffset(Offset = "0x48")]
	public float barrageChance;

	[Range(0f, 1f)]
	[Token(Token = "0x4000D1D")]
	[FieldOffset(Offset = "0x4C")]
	public float nearChance;

	[Token(Token = "0x4000D1E")]
	[FieldOffset(Offset = "0x50")]
	public float fallTime;

	[Token(Token = "0x4000D1F")]
	[FieldOffset(Offset = "0x58")]
	public GameObject shell;

	[Token(Token = "0x4000D20")]
	[FieldOffset(Offset = "0x60")]
	public float shellScale;

	[Token(Token = "0x4000D21")]
	[FieldOffset(Offset = "0x68")]
	public AudioClip incoming;

	[Token(Token = "0x4000D22")]
	[FieldOffset(Offset = "0x70")]
	private readonly List<_0024usrZCm> _0024VQBqbi;

	[Token(Token = "0x4000D23")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<Vector3> _0024QYlhGE;

	[Token(Token = "0x4000D24")]
	[FieldOffset(Offset = "0x80")]
	private readonly byte[] _0024YMVHCf;

	[Token(Token = "0x4000D25")]
	[FieldOffset(Offset = "0x88")]
	private float _0024eyLNwS;

	[Token(Token = "0x4000D26")]
	[FieldOffset(Offset = "0x8C")]
	private int _0024QXPqKD;

	[Token(Token = "0x4000D27")]
	[FieldOffset(Offset = "0x90")]
	private Vector3 _0024ZpljxV;

	[Token(Token = "0x17000159")]
	public static Artillery _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000A7B")]
		[Address(RVA = "0x1950568", Offset = "0x194C568", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000A7C")]
		[Address(RVA = "0x19505B0", Offset = "0x194C5B0", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x6000A7D")]
	[Address(RVA = "0x1950608", Offset = "0x194C608", Length = "0x58")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000A7E")]
	[Address(RVA = "0x1950660", Offset = "0x194C660", Length = "0x1AC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0x19509D4", Offset = "0x194C9D4", Length = "0x17C")]
	private void _0024napNkl()
	{
	}

	[Token(Token = "0x6000A80")]
	[Address(RVA = "0x195176C", Offset = "0x194D76C", Length = "0x52C")]
	private void _0024yOQOcO()
	{
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0x1951634", Offset = "0x194D634", Length = "0x138")]
	private Vector3 _0024WPzQBP()
	{
		return default;
	}

	[Token(Token = "0x6000A82")]
	[Address(RVA = "0x1951084", Offset = "0x194D084", Length = "0x374")]
	private bool _0024ZbVkDS(Vector3 _1, out Vector3 _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x6000A83")]
	[Address(RVA = "0x1951C98", Offset = "0x194DC98", Length = "0x94")]
	private static float _0024tVfZFE(Vector3 _1, Vector3 _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000A84")]
	[Address(RVA = "0x19513F8", Offset = "0x194D3F8", Length = "0x23C")]
	private void _0024ojipiM(Vector3 _1)
	{
	}

	[Token(Token = "0x6000A85")]
	[Address(RVA = "0x1952124", Offset = "0x194E124", Length = "0x254")]
	public void _0024flsIum(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000A86")]
	[Address(RVA = "0x1952378", Offset = "0x194E378", Length = "0x188")]
	private bool _0024CPGheW(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6000A87")]
	[Address(RVA = "0x1951D2C", Offset = "0x194DD2C", Length = "0x3F8")]
	private void _0024mRyAYo(Vector3 _1)
	{
	}

	[Token(Token = "0x6000A88")]
	[Address(RVA = "0x1950B50", Offset = "0x194CB50", Length = "0x534")]
	private bool _0024VrwhlT(_0024usrZCm _1)
	{
		return false;
	}

	[Token(Token = "0x6000A89")]
	[Address(RVA = "0x195080C", Offset = "0x194C80C", Length = "0x1C8")]
	private void _0024hyCpkj()
	{
	}

	[Token(Token = "0x6000A8A")]
	[Address(RVA = "0x1952508", Offset = "0x194E508", Length = "0x5C")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6000A8B")]
	[Address(RVA = "0x1952564", Offset = "0x194E564", Length = "0x154")]
	public Artillery()
	{
	}
}
