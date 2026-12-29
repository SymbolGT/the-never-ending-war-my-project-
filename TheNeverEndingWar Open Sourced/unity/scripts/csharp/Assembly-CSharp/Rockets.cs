using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001ED")]
public class Rockets : MonoBehaviour
{
	[Token(Token = "0x20001EE")]
	private class _0024qRXzKN
	{
		[Token(Token = "0x4001499")]
		[FieldOffset(Offset = "0x10")]
		public int _0024gwwJbU;

		[Token(Token = "0x400149A")]
		[FieldOffset(Offset = "0x18")]
		public string _0024ISJPNn;

		[Token(Token = "0x400149B")]
		[FieldOffset(Offset = "0x20")]
		public bool _0024XsECSC;

		[Token(Token = "0x400149C")]
		[FieldOffset(Offset = "0x28")]
		public Transform _0024aVLouD;

		[Token(Token = "0x400149D")]
		[FieldOffset(Offset = "0x30")]
		public Vector3 _0024WzTuqf;

		[Token(Token = "0x400149E")]
		[FieldOffset(Offset = "0x3C")]
		public Vector3 _0024Zroskz;

		[Token(Token = "0x400149F")]
		[FieldOffset(Offset = "0x48")]
		public float _0024LtTKQx;

		[Token(Token = "0x40014A0")]
		[FieldOffset(Offset = "0x4C")]
		public float _0024ExfWZm;

		[Token(Token = "0x40014A1")]
		[FieldOffset(Offset = "0x50")]
		public float _0024mlxcUD;

		[Token(Token = "0x40014A2")]
		[FieldOffset(Offset = "0x54")]
		public bool _0024YjyhkT;

		[Token(Token = "0x40014A3")]
		[FieldOffset(Offset = "0x58")]
		public int _0024bfLYEV;

		[Token(Token = "0x6001041")]
		[Address(RVA = "0x1A06D6C", Offset = "0x1A02D6C", Length = "0x18")]
		public _0024qRXzKN()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x400148A")]
	private static Rockets _0024PImDKY;

	[Token(Token = "0x400148B")]
	public const byte _0024tHCxUZ = 19;

	[Token(Token = "0x400148C")]
	[FieldOffset(Offset = "0x20")]
	public GameObject rocketModel;

	[Token(Token = "0x400148D")]
	[FieldOffset(Offset = "0x28")]
	public GameObject shellModel;

	[Token(Token = "0x400148E")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip launchClip;

	[Token(Token = "0x400148F")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip flyClip;

	[Token(Token = "0x4001490")]
	[FieldOffset(Offset = "0x40")]
	public float speed;

	[Token(Token = "0x4001491")]
	[FieldOffset(Offset = "0x44")]
	public float gravity;

	[Token(Token = "0x4001492")]
	[FieldOffset(Offset = "0x48")]
	public float life;

	[Token(Token = "0x4001493")]
	[FieldOffset(Offset = "0x4C")]
	public float armTime;

	[Token(Token = "0x4001494")]
	[FieldOffset(Offset = "0x50")]
	public float shellAbove;

	[Token(Token = "0x4001495")]
	[FieldOffset(Offset = "0x58")]
	private readonly List<_0024qRXzKN> _0024RVeAib;

	[Token(Token = "0x4001496")]
	[FieldOffset(Offset = "0x60")]
	private readonly byte[] _0024PpDPNJ;

	[Token(Token = "0x4001497")]
	[FieldOffset(Offset = "0x68")]
	public float puffSpacing;

	[Token(Token = "0x4001498")]
	[FieldOffset(Offset = "0x6C")]
	private int _0024vLSIhy;

	[Token(Token = "0x1700022B")]
	public static Rockets _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600102E")]
		[Address(RVA = "0x1A05EF0", Offset = "0x1A01EF0", Length = "0x48")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x600102F")]
		[Address(RVA = "0x1A05F38", Offset = "0x1A01F38", Length = "0x58")]
		private set
		{
		}
	}

	[Token(Token = "0x6001030")]
	[Address(RVA = "0x1A05F90", Offset = "0x1A01F90", Length = "0x58")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001031")]
	[Address(RVA = "0x1A05FE8", Offset = "0x1A01FE8", Length = "0xFC")]
	public void _0024cLBNqJ(Gun _1)
	{
	}

	[Token(Token = "0x6001032")]
	[Address(RVA = "0x1A062CC", Offset = "0x1A022CC", Length = "0x200")]
	public void _0024izVVWG(Vector3 _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6001033")]
	[Address(RVA = "0x1A060E4", Offset = "0x1A020E4", Length = "0x1E8")]
	private void _0024gNFNdF(Gun _1)
	{
	}

	[Token(Token = "0x6001034")]
	[Address(RVA = "0x1A06CE4", Offset = "0x1A02CE4", Length = "0x88")]
	public void _0024KOiMAE(Gun _1)
	{
	}

	[Token(Token = "0x6001035")]
	[Address(RVA = "0x1A064CC", Offset = "0x1A024CC", Length = "0xE0")]
	private static string _0024IcJctg()
	{
		return null;
	}

	[Token(Token = "0x6001036")]
	[Address(RVA = "0x1A065AC", Offset = "0x1A025AC", Length = "0x6EC")]
	private void _0024PBhzME(int _1, string _2, bool _3, Vector3 _4, Vector3 _5)
	{
	}

	[Token(Token = "0x6001037")]
	[Address(RVA = "0x1A06D84", Offset = "0x1A02D84", Length = "0x4B8")]
	private void Update()
	{
	}

	[Token(Token = "0x6001038")]
	[Address(RVA = "0x1A074BC", Offset = "0x1A034BC", Length = "0x26C")]
	private void _0024vcMxji(_0024qRXzKN _1, Vector3 _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6001039")]
	[Address(RVA = "0x1A07728", Offset = "0x1A03728", Length = "0x1A0")]
	private void _0024JvLxyl(_0024qRXzKN _1)
	{
	}

	[Token(Token = "0x600103A")]
	[Address(RVA = "0x1A0723C", Offset = "0x1A0323C", Length = "0x280")]
	private void _0024EUmYfC(_0024qRXzKN _1, Vector3 _2, bool _3)
	{
	}

	[Token(Token = "0x600103B")]
	[Address(RVA = "0x1A078C8", Offset = "0x1A038C8", Length = "0x420")]
	public void _0024BFxjrw(string _1, byte[] _2, int _3)
	{
	}

	[Token(Token = "0x600103C")]
	[Address(RVA = "0x1A06C98", Offset = "0x1A02C98", Length = "0x4C")]
	private static void _0024qwCzNX(byte[] _1, ref int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x600103D")]
	[Address(RVA = "0x1A07D3C", Offset = "0x1A03D3C", Length = "0xA8")]
	private static void _0024XErYTL(byte[] _1, ref int _2, float _3)
	{
	}

	[Token(Token = "0x600103E")]
	[Address(RVA = "0x1A07CE8", Offset = "0x1A03CE8", Length = "0x54")]
	private static Vector3 _0024QnWkHa(byte[] _1, ref int _2)
	{
		return default;
	}

	[Token(Token = "0x600103F")]
	[Address(RVA = "0x1A07DE4", Offset = "0x1A03DE4", Length = "0x80")]
	private static float _0024VmJZSz(byte[] _1, ref int _2)
	{
		return 0f;
	}

	[Token(Token = "0x6001040")]
	[Address(RVA = "0x1A07E64", Offset = "0x1A03E64", Length = "0xD8")]
	public Rockets()
	{
	}
}
