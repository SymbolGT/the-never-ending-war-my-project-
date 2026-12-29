using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(660)]
[Token(Token = "0x20000BA")]
public class Radios : MonoBehaviour
{
	[Token(Token = "0x20000BB")]
	private class _0024QMZTVt
	{
		[Token(Token = "0x4000698")]
		[FieldOffset(Offset = "0x10")]
		public string _0024cDWydN;

		[Token(Token = "0x4000699")]
		[FieldOffset(Offset = "0x18")]
		public bool _0024HzDnRC;

		[Token(Token = "0x400069A")]
		[FieldOffset(Offset = "0x19")]
		public bool _0024VwsiyH;

		[Token(Token = "0x400069B")]
		[FieldOffset(Offset = "0x1C")]
		public int _0024bcebMj;

		[Token(Token = "0x400069C")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024jyNVBw;

		[Token(Token = "0x400069D")]
		[FieldOffset(Offset = "0x28")]
		public GameObject _0024FOTYiy;

		[Token(Token = "0x400069E")]
		[FieldOffset(Offset = "0x30")]
		public Renderer _0024LWDqrP;

		[Token(Token = "0x600053C")]
		[Address(RVA = "0x1ABAB9C", Offset = "0x1AB6B9C", Length = "0x8")]
		public _0024QMZTVt()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000688")]
	private static Radios _0024PdZVjo;

	[Token(Token = "0x4000689")]
	public const byte _0024bUJFNP = 48;

	[Token(Token = "0x400068A")]
	[FieldOffset(Offset = "0x20")]
	public GameObject model;

	[Token(Token = "0x400068B")]
	[FieldOffset(Offset = "0x28")]
	public GunShape shape;

	[Token(Token = "0x400068C")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip beep;

	[Token(Token = "0x400068D")]
	[FieldOffset(Offset = "0x38")]
	public Vector3 chest;

	[Token(Token = "0x400068E")]
	[FieldOffset(Offset = "0x44")]
	public Vector3 chestTurn;

	[Token(Token = "0x400068F")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 holdTurn;

	[Token(Token = "0x4000690")]
	[FieldOffset(Offset = "0x5C")]
	public float chestReach;

	[Token(Token = "0x4000691")]
	[FieldOffset(Offset = "0x60")]
	private readonly Dictionary<string, _0024QMZTVt> _0024mcWLJG;

	[Token(Token = "0x4000692")]
	[FieldOffset(Offset = "0x68")]
	private readonly List<string> _0024zaoiVK;

	[Token(Token = "0x4000693")]
	[FieldOffset(Offset = "0x70")]
	private readonly byte[] _0024vvJSJP;

	[Token(Token = "0x4000694")]
	[FieldOffset(Offset = "0x78")]
	private readonly _0024QMZTVt _0024OxuyRe;

	[Token(Token = "0x4000695")]
	[FieldOffset(Offset = "0x80")]
	private MaterialPropertyBlock _0024OYAovf;

	[Token(Token = "0x4000696")]
	[FieldOffset(Offset = "0x88")]
	private float _0024aXiult;

	[Token(Token = "0x4000697")]
	private static int _0024pvFPKE;

	[Token(Token = "0x170000B7")]
	public static Radios _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x1AB9568", Offset = "0x1AB5568", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x1AB95C0", Offset = "0x1AB55C0", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x170000B8")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000527")]
		[Address(RVA = "0x1AB9628", Offset = "0x1AB5628", Length = "0x11C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000B9")]
	public static bool _0024RNniif
	{
		[Token(Token = "0x600052C")]
		[Address(RVA = "0x1AB9BA0", Offset = "0x1AB5BA0", Length = "0x9C")]
		get
		{
			return false;
		}
		[Token(Token = "0x600052D")]
		[Address(RVA = "0x1AB9C3C", Offset = "0x1AB5C3C", Length = "0xB4")]
		set
		{
		}
	}

	[Token(Token = "0x170000BA")]
	public static bool _0024rBVOZE
	{
		[Token(Token = "0x600052E")]
		[Address(RVA = "0x1AB9DCC", Offset = "0x1AB5DCC", Length = "0x11C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000528")]
	[Address(RVA = "0x1AB9744", Offset = "0x1AB5744", Length = "0xD0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000529")]
	[Address(RVA = "0x1AB9814", Offset = "0x1AB5814", Length = "0xEC")]
	private static bool _0024HszPnz(RemotePlayer _1)
	{
		return false;
	}

	[Token(Token = "0x600052A")]
	[Address(RVA = "0x1AB9900", Offset = "0x1AB5900", Length = "0x16C")]
	public static bool _0024tGCUEs(RemotePlayer _1)
	{
		return false;
	}

	[Token(Token = "0x600052B")]
	[Address(RVA = "0x1AB9A6C", Offset = "0x1AB5A6C", Length = "0x134")]
	public static bool _0024DFEktq(RemotePlayer _1)
	{
		return false;
	}

	[Token(Token = "0x600052F")]
	[Address(RVA = "0x1AB9EE8", Offset = "0x1AB5EE8", Length = "0xD0")]
	private Vector3 _0024MiTlRS(Transform _1, float _2)
	{
		return default;
	}

	[Token(Token = "0x6000530")]
	[Address(RVA = "0x1AB9FB8", Offset = "0x1AB5FB8", Length = "0x20C")]
	public static bool _0024wgYzKh(Vector3 _1, out Vector3 _2)
	{
		_2 = default;
		return false;
	}

	[Token(Token = "0x6000531")]
	[Address(RVA = "0x1ABA1C4", Offset = "0x1AB61C4", Length = "0x228")]
	public static bool _0024lzFggp(GunHands._0024ZSYPRu _1, float _2)
	{
		return false;
	}

	[Token(Token = "0x6000532")]
	[Address(RVA = "0x1ABA558", Offset = "0x1AB6558", Length = "0x100")]
	public static void _0024ECPdoz(GunHands._0024ZSYPRu _1)
	{
	}

	[Token(Token = "0x6000533")]
	[Address(RVA = "0x1ABA658", Offset = "0x1AB6658", Length = "0x124")]
	private void _0024XssoEA(bool _1)
	{
	}

	[Token(Token = "0x6000534")]
	[Address(RVA = "0x1ABA3EC", Offset = "0x1AB63EC", Length = "0x16C")]
	private void _0024UwtgZd(bool _1)
	{
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x1ABA77C", Offset = "0x1AB677C", Length = "0x420")]
	public void _0024OthyNu(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x1ABABA4", Offset = "0x1AB6BA4", Length = "0x24C")]
	private GameObject _0024CLomAz(_0024QMZTVt _1, bool _2)
	{
		return null;
	}

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x1ABADF0", Offset = "0x1AB6DF0", Length = "0x128")]
	private GameObject _0024PKGcWB()
	{
		return null;
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x1ABAF18", Offset = "0x1AB6F18", Length = "0x674")]
	private void _0024KQrmvF(_0024QMZTVt _1, GorillaBodyRig _2, Transform _3, float _4, Transform _5, Transform _6, bool _7)
	{
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x1ABB58C", Offset = "0x1AB758C", Length = "0x9A0")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x1ABBF2C", Offset = "0x1AB7F2C", Length = "0x19C")]
	public Radios()
	{
	}
}
