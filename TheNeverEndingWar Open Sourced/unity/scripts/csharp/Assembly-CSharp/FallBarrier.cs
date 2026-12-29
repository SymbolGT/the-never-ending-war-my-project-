using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GorillaLocomotion;
using UnityEngine;

[Token(Token = "0x2000007")]
public class FallBarrier : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000008")]
	public class Limits
	{
		[Token(Token = "0x400005A")]
		[FieldOffset(Offset = "0x10")]
		public int map;

		[Token(Token = "0x400005B")]
		[FieldOffset(Offset = "0x14")]
		public Bounds building;

		[Token(Token = "0x400005C")]
		[FieldOffset(Offset = "0x30")]
		public Bounds[] yards;

		[Token(Token = "0x600002A")]
		[Address(RVA = "0x192CE84", Offset = "0x1928E84", Length = "0x8")]
		public Limits()
		{
		}
	}

	[Token(Token = "0x2000009")]
	private class _0024BOStCz
	{
		[Token(Token = "0x400005D")]
		[FieldOffset(Offset = "0x10")]
		public Vector3 _0024eIKtbl;

		[Token(Token = "0x400005E")]
		[FieldOffset(Offset = "0x1C")]
		public float _0024vKixrN;

		[Token(Token = "0x400005F")]
		[FieldOffset(Offset = "0x20")]
		public int _0024QjUwZA;

		[Token(Token = "0x4000060")]
		[FieldOffset(Offset = "0x24")]
		public int _0024dupaYR;

		[Token(Token = "0x4000061")]
		[FieldOffset(Offset = "0x28")]
		public int _0024wMcxoM;

		[Token(Token = "0x4000062")]
		[FieldOffset(Offset = "0x30")]
		public byte[] _0024lyNrIz;

		[Token(Token = "0x600002B")]
		[Address(RVA = "0x192BB5C", Offset = "0x1927B5C", Length = "0x84")]
		public bool _0024OzKTqy(int _1, int _2, int _3)
		{
			return false;
		}

		[Token(Token = "0x600002C")]
		[Address(RVA = "0x192B924", Offset = "0x1927924", Length = "0x8")]
		public _0024BOStCz()
		{
		}
	}

	[Token(Token = "0x4000041")]
	[FieldOffset(Offset = "0x20")]
	public float floorY;

	[Token(Token = "0x4000042")]
	[FieldOffset(Offset = "0x28")]
	public Transform[] homes;

	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0x30")]
	public Material fadeMaterial;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0x38")]
	public float fadeOutTime;

	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x3C")]
	public float blackHold;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x40")]
	public float fadeInTime;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x48")]
	public Bounds[] areas;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x50")]
	public TextAsset[] spaces;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x58")]
	public float strayTime;

	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x5C")]
	public float darkAfter;

	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x60")]
	public float darkSpeed;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x64")]
	public float trailEvery;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x68")]
	public Limits[] limits;

	[Token(Token = "0x400004E")]
	private const int m__0024jOehAC = 28;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x70")]
	private readonly Vector3[] m__0024PrXNTc;

	[Token(Token = "0x4000050")]
	[FieldOffset(Offset = "0x78")]
	private _0024BOStCz m__0024GIXhmU;

	[Token(Token = "0x4000051")]
	[FieldOffset(Offset = "0x80")]
	private int m__0024HjHnKL;

	[Token(Token = "0x4000052")]
	[FieldOffset(Offset = "0x84")]
	private int _0024OzKTqy;

	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x88")]
	private float _0024gDDQaJ;

	[Token(Token = "0x4000054")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024wEwgeZ;

	[Token(Token = "0x4000055")]
	[FieldOffset(Offset = "0x90")]
	private float _0024iIQJUn;

	[Token(Token = "0x4000056")]
	[FieldOffset(Offset = "0x94")]
	private float _0024TqTipR;

	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x98")]
	private GameObject _0024otMORp;

	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0xA0")]
	private Material _0024SGoONz;

	[CompilerGenerated]
	[Token(Token = "0x4000059")]
	private static bool _0024rIxLIx;

	[Token(Token = "0x17000003")]
	public static bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600001A")]
		[Address(RVA = "0x192B658", Offset = "0x1927658", Length = "0x48")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		[Address(RVA = "0x192B6A0", Offset = "0x19276A0", Length = "0x50")]
		private set
		{
		}
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x192B6F0", Offset = "0x19276F0", Length = "0x234")]
	private void _0024rmOuMZ(int _1)
	{
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x192B92C", Offset = "0x192792C", Length = "0x230")]
	private bool _0024nlBMfZ(Vector3 _1, int _2)
	{
		return false;
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x192BBE0", Offset = "0x1927BE0", Length = "0xFC")]
	private bool _0024dYERMN(int _1, int _2, int _3, Vector3 _4)
	{
		return false;
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x192BCDC", Offset = "0x1927CDC", Length = "0x54")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x192BD30", Offset = "0x1927D30", Length = "0x2A8")]
	private void _0024nYEpEC(float _1)
	{
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x192BFD8", Offset = "0x1927FD8", Length = "0x100")]
	private void Update()
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x192C0D8", Offset = "0x19280D8", Length = "0x40C")]
	private void _0024COwAOF()
	{
	}

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x192C4EC", Offset = "0x19284EC", Length = "0x1A4")]
	private void _0024JUAOow(Player _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x192C690", Offset = "0x1928690", Length = "0x2B0")]
	private void _0024BJlIFZ(Player _1)
	{
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x192CC50", Offset = "0x1928C50", Length = "0xD0")]
	private static void _0024jOehAC(Player _1)
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x192CD20", Offset = "0x1928D20", Length = "0xBC")]
	private static int _0024PrXNTc()
	{
		return 0;
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x192C940", Offset = "0x1928940", Length = "0x1E0")]
	private void _0024GIXhmU(Player _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x192CB28", Offset = "0x1928B28", Length = "0x128")]
	private void _0024HjHnKL(Player _1, Vector3 _2, float _3, int _4)
	{
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x192CDE4", Offset = "0x1928DE4", Length = "0xA0")]
	public FallBarrier()
	{
	}
}
