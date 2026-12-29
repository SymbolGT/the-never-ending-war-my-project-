using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000149")]
public class TankGun : MountedGun
{
	[Token(Token = "0x4000BE3")]
	[FieldOffset(Offset = "0x130")]
	public Transform breech;

	[Token(Token = "0x4000BE4")]
	[FieldOffset(Offset = "0x138")]
	public Transform turnLever;

	[Token(Token = "0x4000BE5")]
	[FieldOffset(Offset = "0x140")]
	public Transform raiseLever;

	[Token(Token = "0x4000BE6")]
	[FieldOffset(Offset = "0x148")]
	public float traverseRate;

	[Token(Token = "0x4000BE7")]
	[FieldOffset(Offset = "0x14C")]
	public float raiseRate;

	[Token(Token = "0x4000BE8")]
	[FieldOffset(Offset = "0x150")]
	public float handTravel;

	[Token(Token = "0x4000BE9")]
	[FieldOffset(Offset = "0x154")]
	public float rearClear;

	[Token(Token = "0x4000BEA")]
	[FieldOffset(Offset = "0x158")]
	public float rearArc;

	[Token(Token = "0x4000BEB")]
	[FieldOffset(Offset = "0x15C")]
	public float shellSpeed;

	[Token(Token = "0x4000BEC")]
	[FieldOffset(Offset = "0x160")]
	public AudioClip loadClip;

	[Token(Token = "0x4000BED")]
	[FieldOffset(Offset = "0x168")]
	public AudioClip openClip;

	[Token(Token = "0x4000BEE")]
	[FieldOffset(Offset = "0x170")]
	public AudioClip caseClip;

	[Token(Token = "0x4000BEF")]
	[FieldOffset(Offset = "0x178")]
	public AudioClip motorClip;

	[Token(Token = "0x4000BF0")]
	[FieldOffset(Offset = "0x180")]
	public Transform block;

	[Token(Token = "0x4000BF1")]
	[FieldOffset(Offset = "0x188")]
	public Vector3 blockOpen;

	[Token(Token = "0x4000BF2")]
	[FieldOffset(Offset = "0x198")]
	public Transform ramShell;

	[Token(Token = "0x4000BF3")]
	[FieldOffset(Offset = "0x1A0")]
	public Transform chamber;

	[Token(Token = "0x4000BF4")]
	[FieldOffset(Offset = "0x1A8")]
	public float ramTime;

	[Token(Token = "0x4000BF5")]
	[FieldOffset(Offset = "0x1AC")]
	public float seatDepth;

	[Token(Token = "0x4000BF6")]
	[FieldOffset(Offset = "0x1B0")]
	public float pushDepth;

	[Token(Token = "0x4000BF7")]
	[FieldOffset(Offset = "0x1B8")]
	public Transform lever;

	[Token(Token = "0x4000BF8")]
	[FieldOffset(Offset = "0x1C0")]
	public Transform leverGrip;

	[Token(Token = "0x4000BF9")]
	[FieldOffset(Offset = "0x1C8")]
	public Transform gunnerLever;

	[Token(Token = "0x4000BFA")]
	[FieldOffset(Offset = "0x1D0")]
	public Transform gunnerGrip;

	[Token(Token = "0x4000BFB")]
	[FieldOffset(Offset = "0x1D8")]
	public float leverSwing;

	[Token(Token = "0x4000BFC")]
	[FieldOffset(Offset = "0x1E0")]
	public AudioClip roundClip;

	[CompilerGenerated]
	[Token(Token = "0x4000BFD")]
	[FieldOffset(Offset = "0x1E8")]
	private bool _0024qoQPRs;

	[CompilerGenerated]
	[Token(Token = "0x4000BFE")]
	[FieldOffset(Offset = "0x1E9")]
	private bool _0024IxJWDj;

	[CompilerGenerated]
	[Token(Token = "0x4000BFF")]
	[FieldOffset(Offset = "0x1EA")]
	private bool _0024thUcsg;

	[CompilerGenerated]
	[Token(Token = "0x4000C00")]
	[FieldOffset(Offset = "0x1EB")]
	private bool _0024FsKruJ;

	[Token(Token = "0x4000C01")]
	[FieldOffset(Offset = "0x1EC")]
	private float _0024GVTkUN;

	[Token(Token = "0x4000C02")]
	[FieldOffset(Offset = "0x1F0")]
	private float _0024oOjgzw;

	[Token(Token = "0x4000C03")]
	[FieldOffset(Offset = "0x1F4")]
	private float _0024ClrCkx;

	[Token(Token = "0x4000C04")]
	[FieldOffset(Offset = "0x1F8")]
	private float _0024tGstRI;

	[Token(Token = "0x4000C05")]
	[FieldOffset(Offset = "0x1FC")]
	private float _0024fJFhLV;

	[Token(Token = "0x4000C06")]
	[FieldOffset(Offset = "0x200")]
	private float _0024XHsUHI;

	[Token(Token = "0x4000C07")]
	[FieldOffset(Offset = "0x204")]
	private bool _0024RENMhy;

	[Token(Token = "0x4000C08")]
	[FieldOffset(Offset = "0x208")]
	private float _0024Svtduj;

	[Token(Token = "0x4000C09")]
	[FieldOffset(Offset = "0x20C")]
	private float _0024zkvDUh;

	[Token(Token = "0x4000C0A")]
	[FieldOffset(Offset = "0x210")]
	private Quaternion _0024EgWKnL;

	[Token(Token = "0x4000C0B")]
	[FieldOffset(Offset = "0x220")]
	private AudioSource _0024syyHkv;

	[Token(Token = "0x4000C0C")]
	[FieldOffset(Offset = "0x228")]
	private float _0024aNJxkG;

	[Token(Token = "0x4000C0D")]
	[FieldOffset(Offset = "0x230")]
	private readonly int[] _0024NlszqV;

	[Token(Token = "0x4000C0E")]
	[FieldOffset(Offset = "0x238")]
	private readonly float[] _0024edIQoM;

	[Token(Token = "0x4000C0F")]
	[FieldOffset(Offset = "0x240")]
	private readonly bool[] _0024qDeAnj;

	[Token(Token = "0x4000C10")]
	[FieldOffset(Offset = "0x248")]
	private Vector2 _0024lCuvGk;

	[Token(Token = "0x4000C11")]
	[FieldOffset(Offset = "0x250")]
	private float _0024uIxfTj;

	[Token(Token = "0x4000C12")]
	[FieldOffset(Offset = "0x254")]
	private Quaternion _0024zeOwDK;

	[Token(Token = "0x4000C13")]
	[FieldOffset(Offset = "0x264")]
	private Quaternion _0024WCBFTU;

	[Token(Token = "0x4000C14")]
	[FieldOffset(Offset = "0x274")]
	private Vector3 _0024zfnLes;

	[Token(Token = "0x4000C15")]
	[FieldOffset(Offset = "0x280")]
	private Quaternion _0024fRtqva;

	[Token(Token = "0x4000C16")]
	[FieldOffset(Offset = "0x290")]
	private Quaternion _0024CYOLOL;

	[Token(Token = "0x4000C17")]
	[FieldOffset(Offset = "0x2A0")]
	private AudioSource _0024VVNSuW;

	[Token(Token = "0x4000C18")]
	[FieldOffset(Offset = "0x2A8")]
	private AudioSource _0024niVZBV;

	[Token(Token = "0x4000C19")]
	[FieldOffset(Offset = "0x2B0")]
	private Vector3 _0024MjhpUv;

	[Token(Token = "0x4000C1A")]
	[FieldOffset(Offset = "0x2BC")]
	private float _0024xLFfVg;

	[Token(Token = "0x4000C1B")]
	[FieldOffset(Offset = "0x2C0")]
	private float _0024TLdIjn;

	[Token(Token = "0x4000C1C")]
	[FieldOffset(Offset = "0x2C4")]
	private float _0024QoDvjy;

	[Token(Token = "0x4000C1D")]
	[FieldOffset(Offset = "0x2C8")]
	private float _0024EUIONA;

	[Token(Token = "0x4000C1E")]
	[FieldOffset(Offset = "0x2CC")]
	private float _0024ljeLul;

	[Token(Token = "0x4000C1F")]
	[FieldOffset(Offset = "0x2D0")]
	private Tank _0024TccMyN;

	[Token(Token = "0x17000132")]
	public new bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x1B1CCD8", Offset = "0x1B18CD8", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x1B1CCE0", Offset = "0x1B18CE0", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000133")]
	public new bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x1B1CCE8", Offset = "0x1B18CE8", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x1B1CCF0", Offset = "0x1B18CF0", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000134")]
	public new bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000966")]
		[Address(RVA = "0x1B1CCF8", Offset = "0x1B18CF8", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000967")]
		[Address(RVA = "0x1B1CD00", Offset = "0x1B18D00", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000135")]
	public new bool _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x1B1CD08", Offset = "0x1B18D08", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000969")]
		[Address(RVA = "0x1B1CD10", Offset = "0x1B18D10", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x17000136")]
	public new float _0024RDPaOs
	{
		[Token(Token = "0x600096A")]
		[Address(RVA = "0x1B17734", Offset = "0x1B13734", Length = "0x20")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000137")]
	public bool _0024yOjqiO
	{
		[Token(Token = "0x600096B")]
		[Address(RVA = "0x1B17588", Offset = "0x1B13588", Length = "0x3C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x600096C")]
	[Address(RVA = "0x1B1CD18", Offset = "0x1B18D18", Length = "0x3FC")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x600096D")]
	[Address(RVA = "0x1B18BE8", Offset = "0x1B14BE8", Length = "0x78")]
	public void _0024kTfThc()
	{
	}

	[Token(Token = "0x600096E")]
	[Address(RVA = "0x1B1D814", Offset = "0x1B19814", Length = "0x8")]
	public void _0024DiCdsy(float _1)
	{
	}

	[Token(Token = "0x600096F")]
	[Address(RVA = "0x1B1D81C", Offset = "0x1B1981C", Length = "0x44")]
	public override void _0024KGZJAL()
	{
	}

	[Token(Token = "0x6000970")]
	[Address(RVA = "0x1B1D860", Offset = "0x1B19860", Length = "0x14")]
	public override void _0024bAqgeZ(float _1, float _2, bool _3)
	{
	}

	[Token(Token = "0x6000971")]
	[Address(RVA = "0x1B1D874", Offset = "0x1B19874", Length = "0x1D8")]
	public override Transform _0024lGBLTs(int _1, Vector3 _2, float _3)
	{
		return null;
	}

	[Token(Token = "0x6000972")]
	[Address(RVA = "0x1B1DA4C", Offset = "0x1B19A4C", Length = "0x220")]
	public override void _0024pQqBOp(int _1, Vector3 _2)
	{
	}

	[Token(Token = "0x6000973")]
	[Address(RVA = "0x1B1DC6C", Offset = "0x1B19C6C", Length = "0x34")]
	public override void _0024tKhKjt(int _1)
	{
	}

	[Token(Token = "0x6000974")]
	[Address(RVA = "0x1B1DCA0", Offset = "0x1B19CA0", Length = "0x38")]
	public override bool _0024YgXHUV(int _1)
	{
		return false;
	}

	[Token(Token = "0x6000975")]
	[Address(RVA = "0x1B1DCD8", Offset = "0x1B19CD8", Length = "0x5C")]
	public override Transform _0024ZtotNj(int _1)
	{
		return null;
	}

	[Token(Token = "0x6000976")]
	[Address(RVA = "0x1B1DD34", Offset = "0x1B19D34", Length = "0x4")]
	public override void _0024FGQeVw(Vector3 _1, int _2, Vector3 _3)
	{
	}

	[Token(Token = "0x6000977")]
	[Address(RVA = "0x1B1DD38", Offset = "0x1B19D38", Length = "0x5C")]
	private static float _0024kqStwL(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000978")]
	[Address(RVA = "0x1B1DD94", Offset = "0x1B19D94", Length = "0xB0")]
	public float _0024MtcwCs(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000979")]
	[Address(RVA = "0x1B1DE44", Offset = "0x1B19E44", Length = "0x860")]
	public override void _0024sKuidP(float _1, bool _2, bool _3, Vector3 _4)
	{
	}

	[Token(Token = "0x600097A")]
	[Address(RVA = "0x1B1E6A4", Offset = "0x1B1A6A4", Length = "0x434")]
	private void _0024ugcctD(float _1)
	{
	}

	[Token(Token = "0x600097B")]
	[Address(RVA = "0x1B1D114", Offset = "0x1B19114", Length = "0x358")]
	private void _0024TwUiHl()
	{
	}

	[Token(Token = "0x600097C")]
	[Address(RVA = "0x1B1EE94", Offset = "0x1B1AE94", Length = "0x15C")]
	private float _0024BHarYW(Vector3 _1)
	{
		return 0f;
	}

	[Token(Token = "0x600097D")]
	[Address(RVA = "0x1B1C03C", Offset = "0x1B1803C", Length = "0x38")]
	public void _0024mViUIR(Vector3 _1)
	{
	}

	[Token(Token = "0x600097E")]
	[Address(RVA = "0x1B1C610", Offset = "0x1B18610", Length = "0xE8")]
	public bool _0024rKEeTt(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x600097F")]
	[Address(RVA = "0x1B1C868", Offset = "0x1B18868", Length = "0x8")]
	public void _0024MPcdBZ()
	{
	}

	[Token(Token = "0x6000980")]
	[Address(RVA = "0x1B1D46C", Offset = "0x1B1946C", Length = "0x3A8")]
	private void _0024TuGryy()
	{
	}

	[Token(Token = "0x6000981")]
	[Address(RVA = "0x1B1EFF0", Offset = "0x1B1AFF0", Length = "0xC8")]
	private float _0024HlcEnV(Vector3 _1, float _2)
	{
		return 0f;
	}

	[Token(Token = "0x6000982")]
	[Address(RVA = "0x1B1ED20", Offset = "0x1B1AD20", Length = "0x174")]
	private Vector3 _0024msmhhr()
	{
		return default;
	}

	[Token(Token = "0x6000983")]
	[Address(RVA = "0x1B1EAD8", Offset = "0x1B1AAD8", Length = "0x248")]
	public void _0024biKqZR()
	{
	}

	[Token(Token = "0x6000984")]
	[Address(RVA = "0x1B1C870", Offset = "0x1B18870", Length = "0x70")]
	public void _0024yyjnpy(float _1)
	{
	}

	[Token(Token = "0x6000985")]
	[Address(RVA = "0x1B1C6F8", Offset = "0x1B186F8", Length = "0x48")]
	public void _0024RtdQhz()
	{
	}

	[Token(Token = "0x6000986")]
	[Address(RVA = "0x1B165E0", Offset = "0x1B125E0", Length = "0x80")]
	public void _0024SyFQiE(bool _1, bool _2)
	{
	}

	[Token(Token = "0x6000987")]
	[Address(RVA = "0x1B1F0B8", Offset = "0x1B1B0B8", Length = "0xD0")]
	private void _0024SoBBha(AudioClip _1, float _2, float _3)
	{
	}

	[Token(Token = "0x6000988")]
	[Address(RVA = "0x1B1F188", Offset = "0x1B1B188", Length = "0x148")]
	public TankGun()
	{
	}
}
