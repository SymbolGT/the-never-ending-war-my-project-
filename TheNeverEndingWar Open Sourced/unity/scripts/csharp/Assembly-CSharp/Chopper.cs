using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000142")]
public class Chopper : Vehicle
{
	[Token(Token = "0x4000ABE")]
	[FieldOffset(Offset = "0x140")]
	public Transform rotor;

	[Token(Token = "0x4000ABF")]
	[FieldOffset(Offset = "0x148")]
	public Transform tail;

	[Token(Token = "0x4000AC0")]
	[FieldOffset(Offset = "0x150")]
	public Transform stick;

	[Token(Token = "0x4000AC1")]
	[FieldOffset(Offset = "0x158")]
	public Vector3 gripLocal;

	[Token(Token = "0x4000AC2")]
	[FieldOffset(Offset = "0x164")]
	public float gripReach;

	[Token(Token = "0x4000AC3")]
	[FieldOffset(Offset = "0x168")]
	public float spoolTime;

	[Token(Token = "0x4000AC4")]
	[FieldOffset(Offset = "0x16C")]
	public float cruise;

	[Token(Token = "0x4000AC5")]
	[FieldOffset(Offset = "0x170")]
	public float slide;

	[Token(Token = "0x4000AC6")]
	[FieldOffset(Offset = "0x174")]
	public float climb;

	[Token(Token = "0x4000AC7")]
	[FieldOffset(Offset = "0x178")]
	public float sink;

	[Token(Token = "0x4000AC8")]
	[FieldOffset(Offset = "0x17C")]
	public float tiltForward;

	[Token(Token = "0x4000AC9")]
	[FieldOffset(Offset = "0x180")]
	public float tiltSide;

	[Token(Token = "0x4000ACA")]
	[FieldOffset(Offset = "0x184")]
	public float turnRate;

	[Token(Token = "0x4000ACB")]
	[FieldOffset(Offset = "0x188")]
	public float tiltTime;

	[Token(Token = "0x4000ACC")]
	[FieldOffset(Offset = "0x18C")]
	public float handForward;

	[Token(Token = "0x4000ACD")]
	[FieldOffset(Offset = "0x190")]
	public float handSide;

	[Token(Token = "0x4000ACE")]
	[FieldOffset(Offset = "0x194")]
	public float dead;

	[Token(Token = "0x4000ACF")]
	[FieldOffset(Offset = "0x198")]
	public float ease;

	[Token(Token = "0x4000AD0")]
	[FieldOffset(Offset = "0x19C")]
	public float ceiling;

	[Token(Token = "0x4000AD1")]
	[FieldOffset(Offset = "0x1A0")]
	public float bodyRadius;

	[Token(Token = "0x4000AD2")]
	[FieldOffset(Offset = "0x1A4")]
	public float rotorSpeed;

	[Token(Token = "0x4000AD3")]
	[FieldOffset(Offset = "0x1A8")]
	public AudioClip loop;

	[Token(Token = "0x4000AD4")]
	[FieldOffset(Offset = "0x1B0")]
	public AudioClip alarmClip;

	[Token(Token = "0x4000AD5")]
	[FieldOffset(Offset = "0x1B8")]
	public float alarmGap;

	[Token(Token = "0x4000AD6")]
	[FieldOffset(Offset = "0x1BC")]
	public float alarmVolume;

	[Token(Token = "0x4000AD7")]
	[FieldOffset(Offset = "0x1C0")]
	public Transform alarmSpot;

	[Token(Token = "0x4000AD8")]
	[FieldOffset(Offset = "0x1C8")]
	public Collider[] tailParts;

	[Token(Token = "0x4000AD9")]
	[FieldOffset(Offset = "0x1D0")]
	public float tailHealth;

	[Token(Token = "0x4000ADA")]
	[FieldOffset(Offset = "0x1D4")]
	public float fallSpeed;

	[Token(Token = "0x4000ADB")]
	[FieldOffset(Offset = "0x1D8")]
	public float fallBuild;

	[Token(Token = "0x4000ADC")]
	[FieldOffset(Offset = "0x1DC")]
	public float fallLimit;

	[Token(Token = "0x4000ADD")]
	[FieldOffset(Offset = "0x1E0")]
	private Vector3 _0024UprrbH;

	[Token(Token = "0x4000ADE")]
	[FieldOffset(Offset = "0x1EC")]
	private float _0024BvXaNb;

	[Token(Token = "0x4000ADF")]
	[FieldOffset(Offset = "0x1F0")]
	private float _0024LlKCGB;

	[Token(Token = "0x4000AE0")]
	[FieldOffset(Offset = "0x1F4")]
	private float _0024mYpkig;

	[Token(Token = "0x4000AE1")]
	[FieldOffset(Offset = "0x1F8")]
	private float _0024jxXsCa;

	[Token(Token = "0x4000AE2")]
	[FieldOffset(Offset = "0x1FC")]
	private float _0024DDRkMy;

	[Token(Token = "0x4000AE3")]
	[FieldOffset(Offset = "0x200")]
	private float _0024UmnGns;

	[Token(Token = "0x4000AE4")]
	[FieldOffset(Offset = "0x204")]
	private float _0024oHddeu;

	[Token(Token = "0x4000AE5")]
	[FieldOffset(Offset = "0x208")]
	private int _0024ZaTMzr;

	[Token(Token = "0x4000AE6")]
	[FieldOffset(Offset = "0x20C")]
	private Quaternion _0024RDPpyf;

	[Token(Token = "0x4000AE7")]
	[FieldOffset(Offset = "0x21C")]
	private Quaternion _0024YMOqgv;

	[Token(Token = "0x4000AE8")]
	[FieldOffset(Offset = "0x22C")]
	private Quaternion _0024bUHiBi;

	[Token(Token = "0x4000AE9")]
	[FieldOffset(Offset = "0x23C")]
	private float _0024JdBILv;

	[Token(Token = "0x4000AEA")]
	[FieldOffset(Offset = "0x240")]
	private float _0024ZBndzp;

	[Token(Token = "0x4000AEB")]
	[FieldOffset(Offset = "0x244")]
	private float _0024iyqmxv;

	[Token(Token = "0x4000AEC")]
	[FieldOffset(Offset = "0x248")]
	private float _0024FdBiBh;

	[Token(Token = "0x4000AED")]
	[FieldOffset(Offset = "0x24C")]
	private float _0024JWTwIA;

	[Token(Token = "0x4000AEE")]
	[FieldOffset(Offset = "0x250")]
	private float _0024HDbIhl;

	[Token(Token = "0x4000AEF")]
	[FieldOffset(Offset = "0x254")]
	private float _0024MftCyl;

	[Token(Token = "0x4000AF0")]
	[FieldOffset(Offset = "0x258")]
	private float _0024lBYxAw;

	[Token(Token = "0x4000AF1")]
	[FieldOffset(Offset = "0x25C")]
	private float _0024DUGIEp;

	[Token(Token = "0x4000AF2")]
	[FieldOffset(Offset = "0x260")]
	private float _0024psTQqb;

	[Token(Token = "0x4000AF3")]
	[FieldOffset(Offset = "0x264")]
	private float _0024HIkhOs;

	[Token(Token = "0x4000AF4")]
	[FieldOffset(Offset = "0x268")]
	private float _0024rIASwa;

	[Token(Token = "0x4000AF5")]
	[FieldOffset(Offset = "0x26C")]
	private bool _0024Qtxvzo;

	[Token(Token = "0x4000AF6")]
	[FieldOffset(Offset = "0x26D")]
	private bool _0024ihvvkz;

	[Token(Token = "0x4000AF7")]
	[FieldOffset(Offset = "0x26E")]
	private bool _0024vvcmcT;

	[Token(Token = "0x4000AF8")]
	[FieldOffset(Offset = "0x270")]
	public float stallDrop;

	[Token(Token = "0x4000AF9")]
	[FieldOffset(Offset = "0x274")]
	public float stallFloor;

	[Token(Token = "0x4000AFA")]
	[FieldOffset(Offset = "0x278")]
	private bool _0024vmZfIK;

	[Token(Token = "0x4000AFB")]
	[FieldOffset(Offset = "0x279")]
	private bool _0024PjPqfv;

	[Token(Token = "0x4000AFC")]
	[FieldOffset(Offset = "0x27A")]
	private bool _0024KBkuDd;

	[Token(Token = "0x4000AFD")]
	[FieldOffset(Offset = "0x27C")]
	private float _0024DauPIA;

	[Token(Token = "0x4000AFE")]
	[FieldOffset(Offset = "0x280")]
	private float _0024OymCfk;

	[Token(Token = "0x4000AFF")]
	[FieldOffset(Offset = "0x284")]
	private float _0024IhRPBK;

	[Token(Token = "0x4000B00")]
	[FieldOffset(Offset = "0x288")]
	private float _0024PEWZZA;

	[Token(Token = "0x4000B01")]
	[FieldOffset(Offset = "0x28C")]
	private float _0024KYCbOI;

	[Token(Token = "0x4000B02")]
	[FieldOffset(Offset = "0x290")]
	private float _0024WvvKPn;

	[Token(Token = "0x4000B03")]
	[FieldOffset(Offset = "0x298")]
	private AudioSource _0024wZTDsJ;

	[Token(Token = "0x4000B04")]
	[FieldOffset(Offset = "0x2A0")]
	private float _0024RtApJG;

	[Token(Token = "0x4000B05")]
	[FieldOffset(Offset = "0x2A4")]
	private bool _0024vqUxIj;

	[Token(Token = "0x4000B06")]
	[FieldOffset(Offset = "0x2A5")]
	private bool _0024Oirtkd;

	[Token(Token = "0x4000B07")]
	[FieldOffset(Offset = "0x2A8")]
	private Quaternion _0024ibOZms;

	[Token(Token = "0x17000120")]
	public override bool _0024ZMneaX
	{
		[Token(Token = "0x60008BE")]
		[Address(RVA = "0x1B0BDD0", Offset = "0x1B07DD0", Length = "0x30")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000121")]
	public override bool _0024TuhcKq
	{
		[Token(Token = "0x60008BF")]
		[Address(RVA = "0x1B0BE00", Offset = "0x1B07E00", Length = "0x44")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000122")]
	public override string _0024RNniif
	{
		[Token(Token = "0x60008C0")]
		[Address(RVA = "0x1B0BE44", Offset = "0x1B07E44", Length = "0x50")]
		protected get
		{
			return null;
		}
	}

	[Token(Token = "0x17000123")]
	public override byte _0024rBVOZE
	{
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0x1B0BE94", Offset = "0x1B07E94", Length = "0x24")]
		get
		{
			return 0;
		}
	}

	[Token(Token = "0x17000124")]
	public override Vector3 _0024RDPaOs
	{
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x1B0BEB8", Offset = "0x1B07EB8", Length = "0x28")]
		protected get
		{
			return default;
		}
	}

	[Token(Token = "0x17000125")]
	public override string _0024yOjqiO
	{
		[Token(Token = "0x60008C7")]
		[Address(RVA = "0x1B0C0F4", Offset = "0x1B080F4", Length = "0x40")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60008C3")]
	[Address(RVA = "0x1B0BEE0", Offset = "0x1B07EE0", Length = "0x24")]
	public override void _0024RNbxMr(byte _1)
	{
	}

	[Token(Token = "0x60008C4")]
	[Address(RVA = "0x1B0BF04", Offset = "0x1B07F04", Length = "0x60")]
	public override bool _0024MSTufi(Collider _1)
	{
		return false;
	}

	[Token(Token = "0x60008C5")]
	[Address(RVA = "0x1B0BF64", Offset = "0x1B07F64", Length = "0x14C")]
	public override void _0024dCORgi(float _1, string _2)
	{
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0x1B0C0B0", Offset = "0x1B080B0", Length = "0x44")]
	public override bool _0024ffILEJ()
	{
		return false;
	}

	[Token(Token = "0x60008C8")]
	[Address(RVA = "0x1B0C134", Offset = "0x1B08134", Length = "0x28")]
	public override Vector3 _0024NXMiqO(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x60008C9")]
	[Address(RVA = "0x1B0C15C", Offset = "0x1B0815C", Length = "0x184")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60008CA")]
	[Address(RVA = "0x1B0C2E0", Offset = "0x1B082E0", Length = "0x10C")]
	protected override void _0024PaBRSF()
	{
	}

	[Token(Token = "0x60008CB")]
	[Address(RVA = "0x1B0C3EC", Offset = "0x1B083EC", Length = "0x68")]
	protected override void _0024HBjpFK()
	{
	}

	[Token(Token = "0x60008CC")]
	[Address(RVA = "0x1B0C454", Offset = "0x1B08454", Length = "0x284")]
	public override bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3)
	{
		return false;
	}

	[Token(Token = "0x60008CD")]
	[Address(RVA = "0x1B0C6D8", Offset = "0x1B086D8", Length = "0x6C")]
	private static float _0024muBdLj(float _1, float _2, float _3)
	{
		return 0f;
	}

	[Token(Token = "0x60008CE")]
	[Address(RVA = "0x1B0C744", Offset = "0x1B08744", Length = "0x334")]
	public override void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3)
	{
	}

	[Token(Token = "0x60008CF")]
	[Address(RVA = "0x1B0CA78", Offset = "0x1B08A78", Length = "0x18")]
	public override void _0024UKjRdG(int _1)
	{
	}

	[Token(Token = "0x60008D0")]
	[Address(RVA = "0x1B0CA90", Offset = "0x1B08A90", Length = "0xD4")]
	public override void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3)
	{
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x60008D1")]
	[Address(RVA = "0x1B0CB64", Offset = "0x1B08B64", Length = "0xEC8")]
	public override void _0024rNtmZz(float _1, bool _2)
	{
	}

	[Token(Token = "0x60008D2")]
	[Address(RVA = "0x1B0DB98", Offset = "0x1B09B98", Length = "0x350")]
	private void _0024rynaGn(Vector3 _1, Quaternion _2, ref Vector3 _3)
	{
	}

	[Token(Token = "0x60008D3")]
	[Address(RVA = "0x1B0DA2C", Offset = "0x1B09A2C", Length = "0x16C")]
	private void _0024zNHEwg(float _1, Vector3 _2, float _3)
	{
	}

	[Token(Token = "0x60008D4")]
	[Address(RVA = "0x1B0DEE8", Offset = "0x1B09EE8", Length = "0x34")]
	private void _0024YJKXiw(float _1)
	{
	}

	[Token(Token = "0x60008D5")]
	[Address(RVA = "0x1B0DF8C", Offset = "0x1B09F8C", Length = "0x10")]
	private void _0024YVYOrH()
	{
	}

	[Token(Token = "0x60008D6")]
	[Address(RVA = "0x1B0DF1C", Offset = "0x1B09F1C", Length = "0x70")]
	private void _0024ILJCtQ(float _1)
	{
	}

	[Token(Token = "0x60008D7")]
	[Address(RVA = "0x1B0DF9C", Offset = "0x1B09F9C", Length = "0x2CC")]
	private void _0024xJqROT()
	{
	}

	[Token(Token = "0x60008D8")]
	[Address(RVA = "0x1B0E268", Offset = "0x1B0A268", Length = "0x1C")]
	protected override void _0024ilLrlx(out float _1, out float _2, out float _3)
	{
		_1 = default;
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x60008D9")]
	[Address(RVA = "0x1B0E284", Offset = "0x1B0A284", Length = "0x10")]
	protected override void _0024AGKSWI(float _1, float _2, float _3)
	{
	}

	[Token(Token = "0x60008DA")]
	[Address(RVA = "0x1B0E294", Offset = "0x1B0A294", Length = "0x2A8")]
	protected override void _0024nXmHnV(float _1)
	{
	}

	[Token(Token = "0x60008DB")]
	[Address(RVA = "0x1B0E824", Offset = "0x1B0A824", Length = "0xF4")]
	private void _0024PTWQea()
	{
	}

	[Token(Token = "0x60008DC")]
	[Address(RVA = "0x1B0E53C", Offset = "0x1B0A53C", Length = "0x2E8")]
	private void _0024QQgvGS()
	{
	}

	[Token(Token = "0x60008DD")]
	[Address(RVA = "0x1B0E918", Offset = "0x1B0A918", Length = "0x104")]
	public Chopper()
	{
	}
}
