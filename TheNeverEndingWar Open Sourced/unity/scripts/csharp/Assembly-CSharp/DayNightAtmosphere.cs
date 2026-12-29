using System;
using Cpp2ILInjected;
using UnityEngine;

[ExecuteAlways]
[Token(Token = "0x2000003")]
public class DayNightAtmosphere : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000004")]
	public class Preset
	{
		[Token(Token = "0x4000025")]
		[FieldOffset(Offset = "0x10")]
		public float sunIntensity;

		[Token(Token = "0x4000026")]
		[FieldOffset(Offset = "0x14")]
		public Color sunColor;

		[Token(Token = "0x4000027")]
		[FieldOffset(Offset = "0x24")]
		public Vector3 sunRotation;

		[Token(Token = "0x4000028")]
		[FieldOffset(Offset = "0x30")]
		public Color ambientSky;

		[Token(Token = "0x4000029")]
		[FieldOffset(Offset = "0x40")]
		public Color ambientEquator;

		[Token(Token = "0x400002A")]
		[FieldOffset(Offset = "0x50")]
		public Color ambientGround;

		[Token(Token = "0x400002B")]
		[FieldOffset(Offset = "0x60")]
		public Color fogColor;

		[Token(Token = "0x400002C")]
		[FieldOffset(Offset = "0x70")]
		public float fogDensity;

		[Token(Token = "0x400002D")]
		[FieldOffset(Offset = "0x74")]
		public float skyExposure;

		[Token(Token = "0x400002E")]
		[FieldOffset(Offset = "0x78")]
		public Color skyTint;

		[Token(Token = "0x400002F")]
		[FieldOffset(Offset = "0x88")]
		public float skyAtmosphere;

		[Token(Token = "0x4000030")]
		[FieldOffset(Offset = "0x8C")]
		public Color skyGround;

		[Token(Token = "0x4000031")]
		[FieldOffset(Offset = "0x9C")]
		public float sunSize;

		[Token(Token = "0x4000032")]
		[FieldOffset(Offset = "0xA0")]
		public Color horizonGlow;

		[Token(Token = "0x6000014")]
		[Address(RVA = "0x192AC28", Offset = "0x1926C28", Length = "0x74")]
		public Preset()
		{
		}
	}

	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x20")]
	public Transform viewer;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x28")]
	public Light sun;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x30")]
	public Material skyboxMaterial;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x38")]
	public float transitionTime;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x40")]
	public Preset day;

	[Token(Token = "0x400000E")]
	[FieldOffset(Offset = "0x48")]
	public Preset night;

	[Token(Token = "0x400000F")]
	[FieldOffset(Offset = "0x50")]
	public Preset sunny;

	[Token(Token = "0x4000010")]
	[FieldOffset(Offset = "0x58")]
	public Preset war;

	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x60")]
	public Preset trench;

	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x68")]
	public Preset treeline;

	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x70")]
	public Preset plains;

	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x78")]
	public Preset storm;

	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x80")]
	public Preset wetTreeline;

	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x88")]
	public Color flashColor;

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x98")]
	private float m__0024WGppCI;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x9C")]
	private float m__0024OrCBuW;

	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0xA0")]
	public Renderer sunDisc;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0xA8")]
	public float sunDiscDistance;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0xAC")]
	public float sunDiscSize;

	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0xB0")]
	private NightZone[] m__0024IVYkWz;

	[Token(Token = "0x400001D")]
	[FieldOffset(Offset = "0xB8")]
	private SunZone[] m__0024qpRVuG;

	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0xC0")]
	private WarZone[] m__0024eBNpgR;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024vnTxuA;

	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0xD0")]
	private WarZone _0024lcpame;

	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0xD8")]
	private Material _0024FWzkhM;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0xE0")]
	private Material _0024rmOuMZ;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0xE8")]
	private float _0024nlBMfZ;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0xEC")]
	private float _0024dYERMN;

	[Token(Token = "0x17000001")]
	public float _0024ZMneaX
	{
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x192A004", Offset = "0x1926004", Length = "0x58")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000002")]
	public float _0024TuhcKq
	{
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x192A05C", Offset = "0x192605C", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x6000004")]
	[Address(RVA = "0x19292F8", Offset = "0x19252F8", Length = "0x6C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x1929408", Offset = "0x1925408", Length = "0x6C")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x1929474", Offset = "0x1925474", Length = "0x244")]
	private void Start()
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x1929B9C", Offset = "0x1925B9C", Length = "0xFC")]
	public void _0024TuhcKq()
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x1929C98", Offset = "0x1925C98", Length = "0x1FC")]
	private void _0024RNniif(out bool _1, out bool _2)
	{
		_1 = default;
		_2 = default;
	}

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x1929E94", Offset = "0x1925E94", Length = "0x170")]
	private bool _0024rBVOZE()
	{
		return false;
	}

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x192A064", Offset = "0x1926064", Length = "0x30C")]
	private void Update()
	{
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x192A370", Offset = "0x1926370", Length = "0x2B0")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x19296B8", Offset = "0x19256B8", Length = "0x25C")]
	private Preset _0024WGppCI()
	{
		return null;
	}

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x192AA58", Offset = "0x1926A58", Length = "0x1D0")]
	private Preset _0024OrCBuW(Preset _1, float _2)
	{
		return null;
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x192A620", Offset = "0x1926620", Length = "0x438")]
	private static Preset _0024IVYkWz(Preset _1, Preset _2, float _3)
	{
		return null;
	}

	[Token(Token = "0x6000011")]
	[Address(RVA = "0x1929364", Offset = "0x1925364", Length = "0xA4")]
	private static void _0024qpRVuG(Preset _1)
	{
	}

	[Token(Token = "0x6000012")]
	[Address(RVA = "0x1929914", Offset = "0x1925914", Length = "0x288")]
	private void _0024eBNpgR(Preset _1)
	{
	}

	[Token(Token = "0x6000013")]
	[Address(RVA = "0x192AC9C", Offset = "0x1926C9C", Length = "0x4BC")]
	public DayNightAtmosphere()
	{
	}
}
