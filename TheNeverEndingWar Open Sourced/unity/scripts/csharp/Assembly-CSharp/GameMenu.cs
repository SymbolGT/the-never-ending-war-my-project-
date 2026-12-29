using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using GorillaLocomotion;
using TMPro;
using UnityEngine;

[Token(Token = "0x200000C")]
public class GameMenu : MonoBehaviour
{
	[Token(Token = "0x200000D")]
	private class _0024KKTRCn
	{
		[Token(Token = "0x40000A4")]
		[FieldOffset(Offset = "0x10")]
		public string _0024gvAjKh;

		[Token(Token = "0x40000A5")]
		[FieldOffset(Offset = "0x18")]
		public Transform _0024uREfax;

		[Token(Token = "0x40000A6")]
		[FieldOffset(Offset = "0x20")]
		public Vector3 _0024tKqhdC;

		[Token(Token = "0x40000A7")]
		[FieldOffset(Offset = "0x30")]
		public Renderer _0024MDzDwd;

		[Token(Token = "0x40000A8")]
		[FieldOffset(Offset = "0x38")]
		public TextMeshPro _0024cldPwn;

		[Token(Token = "0x40000A9")]
		[FieldOffset(Offset = "0x40")]
		public TextMeshPro _0024SdFBuA;

		[Token(Token = "0x40000AA")]
		[FieldOffset(Offset = "0x48")]
		public Vector2 _0024AursQd;

		[Token(Token = "0x40000AB")]
		[FieldOffset(Offset = "0x50")]
		public bool _0024yQqSYN;

		[Token(Token = "0x40000AC")]
		[FieldOffset(Offset = "0x54")]
		public float _0024vfQrKx;

		[Token(Token = "0x40000AD")]
		[FieldOffset(Offset = "0x58")]
		public float _0024vUePtc;

		[Token(Token = "0x40000AE")]
		[FieldOffset(Offset = "0x60")]
		public Renderer _0024zkHNHJ;

		[Token(Token = "0x40000AF")]
		[FieldOffset(Offset = "0x68")]
		public int _0024pLzTZZ;

		[Token(Token = "0x6000069")]
		[Address(RVA = "0x192F4C8", Offset = "0x192B4C8", Length = "0x10")]
		public _0024KKTRCn()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x4000068")]
	private static GameMenu m__0024YmEzob;

	[Token(Token = "0x4000069")]
	[FieldOffset(Offset = "0x20")]
	public TMP_FontAsset font;

	[Token(Token = "0x400006A")]
	[FieldOffset(Offset = "0x28")]
	public Material faceMaterial;

	[Token(Token = "0x400006B")]
	[FieldOffset(Offset = "0x30")]
	public Material titleMaterial;

	[Token(Token = "0x400006C")]
	[FieldOffset(Offset = "0x38")]
	public Material lightMaterial;

	[Token(Token = "0x400006D")]
	[FieldOffset(Offset = "0x40")]
	public Material darkMaterial;

	[Token(Token = "0x400006E")]
	[FieldOffset(Offset = "0x48")]
	public Material fadeMaterial;

	[Token(Token = "0x400006F")]
	[FieldOffset(Offset = "0x50")]
	public float distance;

	[Token(Token = "0x4000070")]
	[FieldOffset(Offset = "0x54")]
	public float drop;

	[Token(Token = "0x4000071")]
	[FieldOffset(Offset = "0x58")]
	public float closeDistance;

	[Token(Token = "0x4000072")]
	[FieldOffset(Offset = "0x5C")]
	public float hintTime;

	[Token(Token = "0x4000073")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 hintOffset;

	[Token(Token = "0x4000074")]
	[FieldOffset(Offset = "0x6C")]
	public float clickVolume;

	[Token(Token = "0x4000075")]
	[FieldOffset(Offset = "0x70")]
	public float hapticStrength;

	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0x74")]
	public float hapticTime;

	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0x78")]
	public Color textColor;

	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0x88")]
	public Color buttonColor;

	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0x98")]
	public Color pressedColor;

	[Token(Token = "0x400007A")]
	[FieldOffset(Offset = "0xA8")]
	private readonly List<_0024KKTRCn> m__0024uFuNyi;

	[Token(Token = "0x400007B")]
	[FieldOffset(Offset = "0xB0")]
	private Transform m__0024SYzvHB;

	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0xB8")]
	private Transform m__0024UWwSdp;

	[Token(Token = "0x400007D")]
	[FieldOffset(Offset = "0xC0")]
	private Transform m__0024vTmiFV;

	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0xC8")]
	private TextMeshPro m__0024FtlVhh;

	[Token(Token = "0x400007F")]
	[FieldOffset(Offset = "0xD0")]
	private _0024KKTRCn m__0024wsWBgR;

	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0xD8")]
	private _0024KKTRCn m__0024FoziOE;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0xE0")]
	private _0024KKTRCn m__0024BlRDTe;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0xE8")]
	private _0024KKTRCn m__0024peBNBl;

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0xF0")]
	private _0024KKTRCn m__0024OhnQhd;

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0xF8")]
	private _0024KKTRCn m__0024mKGxjV;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x100")]
	private _0024KKTRCn m__0024xnsUIJ;

	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x108")]
	private readonly _0024KKTRCn[] m__0024FaUFyM;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x110")]
	private _0024KKTRCn m__0024feKBUy;

	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x118")]
	private _0024KKTRCn m__0024xTehTu;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x120")]
	private _0024KKTRCn m__0024NNUEIt;

	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x128")]
	private _0024KKTRCn m__0024FHtsAb;

	[Token(Token = "0x400008B")]
	private const string m__0024aRFPnJ = "shadows_on";

	[Token(Token = "0x400008C")]
	private const float m__0024OhKjTr = 0.25f;

	[Token(Token = "0x400008D")]
	private const float m__0024RwnLrt = 0.1f;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x130")]
	private AudioSource m__0024wgvPVN;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x138")]
	private AudioClip m__0024cJOrwm;

	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x140")]
	private MaterialPropertyBlock m__0024wjLWwa;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x148")]
	private Player _0024qToojY;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x150")]
	private VoiceCapture m__0024QsnExt;

	[Token(Token = "0x4000093")]
	[FieldOffset(Offset = "0x158")]
	private GorillaBodyRig m__0024BxBxaT;

	[Token(Token = "0x4000094")]
	[FieldOffset(Offset = "0x160")]
	private Vector3 m__0024feWpsO;

	[Token(Token = "0x4000095")]
	[FieldOffset(Offset = "0x16C")]
	private float m__0024uAfMrB;

	[Token(Token = "0x4000096")]
	[FieldOffset(Offset = "0x170")]
	private bool m__0024DpbNTp;

	[Token(Token = "0x4000097")]
	[FieldOffset(Offset = "0x171")]
	private bool m__0024owZwsy;

	[Token(Token = "0x4000098")]
	[FieldOffset(Offset = "0x172")]
	private bool m__0024pFCFvn;

	[Token(Token = "0x4000099")]
	[FieldOffset(Offset = "0x174")]
	private float _0024JlyRwA;

	[Token(Token = "0x400009A")]
	[FieldOffset(Offset = "0x178")]
	private float _0024orpjct;

	[Token(Token = "0x400009B")]
	[FieldOffset(Offset = "0x17C")]
	private float _0024stJLMc;

	[Token(Token = "0x400009C")]
	[FieldOffset(Offset = "0x180")]
	private Color _0024olOWOt;

	[Token(Token = "0x400009D")]
	private const float _0024ShJhce = 0.34f;

	[Token(Token = "0x400009E")]
	private const float _0024LgADTx = 0.664f;

	[Token(Token = "0x400009F")]
	private static readonly Color _0024SQwSTl;

	[Token(Token = "0x40000A0")]
	private static readonly Dictionary<Vector2, Mesh> _0024DGmoBb;

	[Token(Token = "0x40000A1")]
	private static readonly Color _0024FiXuYc;

	[Token(Token = "0x40000A2")]
	private static readonly Color _0024VNDTfR;

	[Token(Token = "0x40000A3")]
	private static readonly Color _0024szNXul;

	[Token(Token = "0x17000004")]
	public static GameMenu _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000031")]
		[Address(RVA = "0x192CFEC", Offset = "0x1928FEC", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x192D044", Offset = "0x1929044", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x17000005")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x192D0AC", Offset = "0x19290AC", Length = "0x54")]
		get
		{
			return false;
		}
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x192D100", Offset = "0x1929100", Length = "0x70")]
		set
		{
		}
	}

	[Token(Token = "0x17000006")]
	public bool _0024RNniif
	{
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x192D170", Offset = "0x1929170", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x17000007")]
	public Transform _0024rBVOZE
	{
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x192D178", Offset = "0x1929178", Length = "0x8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000008")]
	public float _0024RDPaOs
	{
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x192D180", Offset = "0x1929180", Length = "0xC")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000009")]
	public float _0024yOjqiO
	{
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x192D18C", Offset = "0x192918C", Length = "0xC")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x1700000A")]
	public static bool _0024WGppCI
	{
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x192EAB4", Offset = "0x192AAB4", Length = "0x54")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x192D198", Offset = "0x1929198", Length = "0xB0")]
	public Renderer _0024dupaYR(Transform _1, string _2, Vector3 _3, Vector2 _4)
	{
		return null;
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x192D3EC", Offset = "0x19293EC", Length = "0xC0")]
	public Renderer _0024wMcxoM(Transform _1, Vector3 _2, Vector2 _3)
	{
		return null;
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x192D4AC", Offset = "0x19294AC", Length = "0x4")]
	public Renderer _0024lyNrIz(Transform _1, Vector3 _2, Vector2 _3, float _4)
	{
		return null;
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x192D580", Offset = "0x1929580", Length = "0x4")]
	public Renderer _0024UxJvNS(Transform _1, string _2, Vector3 _3, Vector2 _4, Material _5)
	{
		return null;
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x192D728", Offset = "0x1929728", Length = "0xC")]
	public TextMeshPro _0024BpZxtD(Transform _1, string _2, string _3, Vector3 _4, Vector2 _5, float _6, Color _7, TextAlignmentOptions _8)
	{
		return null;
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x192D998", Offset = "0x1929998", Length = "0x98")]
	private void Awake()
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x192DA30", Offset = "0x1929A30", Length = "0x80")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x192DAB0", Offset = "0x1929AB0", Length = "0x80")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x192DB30", Offset = "0x1929B30", Length = "0x330")]
	private void Start()
	{
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x192DE60", Offset = "0x1929E60", Length = "0x9B8")]
	private void _0024LPcCzo()
	{
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x192F2E0", Offset = "0x192B2E0", Length = "0x1E8")]
	private _0024KKTRCn _0024TSMwcu(string _1, Vector3 _2, Vector2 _3, float _4)
	{
		return null;
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x192F00C", Offset = "0x192B00C", Length = "0x2D4")]
	private _0024KKTRCn _0024FaSGVK(int _1, Vector3 _2, Vector2 _3)
	{
		return null;
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x192EF20", Offset = "0x192AF20", Length = "0xEC")]
	private float _0024YmEzob(string _1, float _2, float _3)
	{
		return 0f;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x192E818", Offset = "0x192A818", Length = "0x29C")]
	private void _0024uFuNyi()
	{
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x192EBD4", Offset = "0x192ABD4", Length = "0x34C")]
	private _0024KKTRCn _0024SYzvHB(string _1, string _2, Vector3 _3, Vector2 _4, float _5, bool _6 = false)
	{
		return null;
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x192D4B0", Offset = "0x19294B0", Length = "0xD0")]
	private Renderer _0024UWwSdp(Transform _1, Vector3 _2, Vector2 _3, float _4)
	{
		return null;
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x192F4D8", Offset = "0x192B4D8", Length = "0x3CC")]
	private static Mesh _0024vTmiFV(Vector2 _1)
	{
		return null;
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x192D248", Offset = "0x1929248", Length = "0x1A4")]
	private static Renderer _0024FtlVhh(Transform _1, string _2, Vector3 _3, Vector2 _4, Material _5)
	{
		return null;
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x192D584", Offset = "0x1929584", Length = "0x1A4")]
	private Renderer _0024wsWBgR(Transform _1, string _2, Vector3 _3, Vector2 _4, Material _5)
	{
		return null;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x192D734", Offset = "0x1929734", Length = "0x264")]
	private TextMeshPro _0024FoziOE(Transform _1, string _2, string _3, Vector3 _4, Vector2 _5, float _6, Color _7, TextAlignmentOptions _8)
	{
		return null;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x192F8A4", Offset = "0x192B8A4", Length = "0x344")]
	private void Update()
	{
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x192FBE8", Offset = "0x192BBE8", Length = "0xA4")]
	private bool _0024BlRDTe()
	{
		return false;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x192FCA0", Offset = "0x192BCA0", Length = "0x210")]
	private void _0024peBNBl()
	{
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x192FC8C", Offset = "0x192BC8C", Length = "0x14")]
	private void _0024OhnQhd()
	{
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x192FEB0", Offset = "0x192BEB0", Length = "0xD20")]
	private void _0024mKGxjV()
	{
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1931664", Offset = "0x192D664", Length = "0x160")]
	private static void _0024xnsUIJ(_0024KKTRCn _1, string _2, Color _3)
	{
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1931488", Offset = "0x192D488", Length = "0xE4")]
	private static void _0024FaUFyM(_0024KKTRCn _1, bool _2)
	{
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1930BD0", Offset = "0x192CBD0", Length = "0x208")]
	private void _0024feKBUy()
	{
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1931944", Offset = "0x192D944", Length = "0x8C")]
	private bool _0024xTehTu(_0024KKTRCn _1, Vector3 _2)
	{
		return false;
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x1930DD8", Offset = "0x192CDD8", Length = "0x2A4")]
	private void _0024NNUEIt(_0024KKTRCn _1)
	{
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x19319D0", Offset = "0x192D9D0", Length = "0xC70")]
	private void _0024FHtsAb(string _1)
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x192C4E4", Offset = "0x19284E4", Length = "0x8")]
	public bool _0024aRFPnJ()
	{
		return false;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1932960", Offset = "0x192E960", Length = "0x1AC")]
	private void _0024OhKjTr()
	{
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1932640", Offset = "0x192E640", Length = "0x8")]
	private void _0024RwnLrt()
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1932B0C", Offset = "0x192EB0C", Length = "0x23C")]
	public bool _0024wgvPVN(Action _1)
	{
		return false;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1932648", Offset = "0x192E648", Length = "0x318")]
	private void _0024cJOrwm(int _1)
	{
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1932D58", Offset = "0x192ED58", Length = "0x94")]
	public void _0024wjLWwa(GorillaBodyRig _1)
	{
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x192EB08", Offset = "0x192AB08", Length = "0xCC")]
	private void _0024QsnExt(bool _1)
	{
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x193156C", Offset = "0x192D56C", Length = "0xF8")]
	private void _0024BxBxaT()
	{
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1932DEC", Offset = "0x192EDEC", Length = "0x44")]
	public void _0024feWpsO()
	{
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x193107C", Offset = "0x192D07C", Length = "0x2D0")]
	private void _0024uAfMrB()
	{
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x1932E30", Offset = "0x192EE30", Length = "0x10C")]
	public static void _0024DpbNTp()
	{
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x193134C", Offset = "0x192D34C", Length = "0xD8")]
	private void _0024owZwsy()
	{
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x1931424", Offset = "0x192D424", Length = "0x64")]
	private void _0024pFCFvn(int _1, float _2, float _3)
	{
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x1932F3C", Offset = "0x192EF3C", Length = "0x100")]
	public GameMenu()
	{
	}
}
