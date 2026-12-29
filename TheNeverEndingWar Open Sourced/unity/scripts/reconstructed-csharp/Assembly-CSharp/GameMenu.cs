using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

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
		public int _0024pLzTZZ = -1;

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
			// not recovered: Method not found @3AE3BD0
			GameMenu result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		[Address(RVA = "0x192D044", Offset = "0x1929044", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD48F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			obj3 = value;
			object obj4 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000005")]
	public static bool _0024TuhcKq
	{
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x192D0AC", Offset = "0x19290AC", Length = "0x54")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD4938]
			object key = 0;
			int num = PlayerPrefs.GetInt((string)key, 1);
			object obj = num - 1;
			return obj == null;
		}
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x192D100", Offset = "0x1929100", Length = "0x70")]
		set
		{
			// not recovered: Unmanaged memory load: [3CD4938]
			object key = 0;
			PlayerPrefs.SetInt((string)key, value ? 1 : 0);
			PlayerPrefs.Save();
			ShadowQuality shadows = (value ? HeadsetSettings._0024rBVOZE : ShadowQuality.Disable);
			QualitySettings.shadows = shadows;
		}
	}

	[Token(Token = "0x17000006")]
	public bool _0024RNniif
	{
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x192D170", Offset = "0x1929170", Length = "0x8")]
		get
		{
			return this.m__0024pFCFvn;
		}
	}

	[Token(Token = "0x17000007")]
	public Transform _0024rBVOZE
	{
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x192D178", Offset = "0x1929178", Length = "0x8")]
		get
		{
			return this.m__0024UWwSdp;
		}
	}

	[Token(Token = "0x17000008")]
	public float _0024RDPaOs
	{
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x192D180", Offset = "0x1929180", Length = "0xC")]
		get
		{
			// not recovered: Unmanaged memory load: [A1D910]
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
			// not recovered: Unmanaged memory load: [A1D7E4]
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
			// not recovered: Unmanaged memory load: [3CD4AB0]
			object key = 0;
			int num = PlayerPrefs.GetInt((string)key, 0);
			object obj = num - 1;
			return obj == null;
		}
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x192D198", Offset = "0x1929198", Length = "0xB0")]
	public Renderer _0024dupaYR(Transform _1, string _2, Vector3 _3, Vector2 _4)
	{
		return _0024FtlVhh(_1, _2, _3, _4, faceMaterial);
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x192D3EC", Offset = "0x19293EC", Length = "0xC0")]
	public Renderer _0024wMcxoM(Transform _1, Vector3 _2, Vector2 _3)
	{
		// not recovered: Unmanaged memory load: [3CD4958]
		object _4 = 0;
		return _0024FtlVhh(_1, (string)_4, _2, _3, titleMaterial);
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x192D4AC", Offset = "0x19294AC", Length = "0x4")]
	public Renderer _0024lyNrIz(Transform _1, Vector3 _2, Vector2 _3, float _4)
	{
		return _0024UWwSdp(_1, _2, _3, _4);
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x192D580", Offset = "0x1929580", Length = "0x4")]
	public Renderer _0024UxJvNS(Transform _1, string _2, Vector3 _3, Vector2 _4, Material _5)
	{
		return _0024wsWBgR(_1, _2, _3, _4, _5);
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x192D728", Offset = "0x1929728", Length = "0xC")]
	public TextMeshPro _0024BpZxtD(Transform _1, string _2, string _3, Vector3 _4, Vector2 _5, float _6, Color _7, TextAlignmentOptions _8)
	{
		return _0024FoziOE(_1, _2, _3, _4, _5, _6, _7, _8);
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x192D998", Offset = "0x1929998", Length = "0x98")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X0_v6+98]
		object obj3 = 0;
		obj3 = this;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x192DA30", Offset = "0x1929A30", Length = "0x80")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4978]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy += _;
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x192DAB0", Offset = "0x1929AB0", Length = "0x80")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4978]
		object obj2 = 0;
		Action _ = new Action(this, (IntPtr)obj2);
		RoomManager._0024OzKTqy -= _;
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x192DB30", Offset = "0x1929B30", Length = "0x330")]
	private void Start()
	{
		object obj = this + 328;
		// not recovered: Unmanaged memory load: [3CD48B8]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v59 @ X8_v7+98]
		object obj4 = 0;
		_0024qToojY = (Player)obj4;
		// not recovered: Method not found @1833880
		Camera main = Camera.main;
		bool flag = main;
		bool flag2 = !flag;
		Transform transform = null;
		if (!flag2)
		{
			Camera main2 = Camera.main;
			Transform transform2 = main2.transform;
			transform = transform2;
		}
		// not recovered: Unmanaged memory load: [3CD4990]
		object obj5 = 0;
		object obj6 = this + 176;
		obj6 = transform;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1F3A69C
		object obj7 = obj6 + 160;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v101 @ X20_v6+A0]
		bool flag3 = (UnityEngine.Object)0;
		bool flag4 = !flag3;
		GorillaBodyRig gorillaBodyRig = null;
		if (!flag4)
		{
			// not recovered: Unmanaged memory load: [v101 @ X20_v6+A0]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v170 @ X8_v18+20]
			gorillaBodyRig = (GorillaBodyRig)0;
		}
		object obj9 = this + 344;
		// not recovered: Unmanaged memory load: [3CD4988]
		object obj10 = 0;
		this.m__0024BxBxaT = gorillaBodyRig;
		// not recovered: Method not found @1833880
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		object obj11 = this + 320;
		this.m__0024wjLWwa = materialPropertyBlock;
		// not recovered: Method not found @1833880
		_0024olOWOt = buttonColor;
		if ((bool)_0024qToojY)
		{
			Player player = _0024qToojY;
			Transform transform3 = player.headCollider.transform;
			Vector3 position = transform3.position;
			Transform transform4 = _0024qToojY.transform;
			Vector3 position2 = transform4.position;
			Player player2 = _0024qToojY;
			this.m__0024feWpsO = (Vector3)buttonColor;
			Transform transform5 = player2.headCollider.transform;
			Vector3 eulerAngles = transform5.eulerAngles;
			float num = default;
			this.m__0024uAfMrB = num;
		}
		GameObject gameObject = base.gameObject;
		// not recovered: Unmanaged memory load: [3CD4888]
		object obj12 = 0;
		// not recovered: Method not found @1E8AC94
		AudioSource audioSource = default;
		this.m__0024wgvPVN = audioSource;
		object obj13 = this + 304;
		// not recovered: Method not found @1833880
		this.m__0024wgvPVN.spatialBlend = 0f;
		this.m__0024wgvPVN.playOnAwake = false;
		Loudness._0024bXEbpR(this.m__0024wgvPVN);
		_0024LPcCzo();
		_0024uFuNyi();
		GameObject gameObject2 = this.m__0024UWwSdp.gameObject;
		gameObject2.SetActive(value: false);
		GameObject gameObject3 = this.m__0024vTmiFV.gameObject;
		gameObject3.SetActive(value: false);
		bool _ = _0024WGppCI;
		_0024QsnExt(_);
		bool _2 = _0024TuhcKq;
		_0024TuhcKq = _2;
	}

	[Token(Token = "0x6000042")]
	[Address(RVA = "0x192DE60", Offset = "0x1929E60", Length = "0x9B8")]
	private void _0024LPcCzo()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4998]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		bool flag = (object)gameObject == null;
		string text = null;
		if (!flag)
		{
			Transform transform = gameObject.transform;
			object obj3 = this + 184;
			obj3 = transform;
			// not recovered: Method not found @1833880
			Transform parent = base.transform;
			bool flag2 = obj3 == null;
			text = null;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CD49F8]
				obj = 0;
				// not recovered: Unmanaged memory load: [3CD4A70]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CD49E8]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [3CD49A0]
				object _ = 0;
				// not recovered: Unmanaged memory load: [3CD48F8]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CD4A28]
				object _2 = 0;
				// not recovered: Unmanaged memory load: [3CD4A78]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [3CD4A58]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [3CD4A60]
				object obj9 = 0;
				((Transform)obj3).SetParent(parent, false);
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v402 @ X8_v38+98]
				object obj12 = 0;
				Transform _3 = this.m__0024UWwSdp;
				// not recovered: Unmanaged memory load: [A1D910]
				Renderer renderer = _0024UWwSdp(_3, (Vector3)obj12, (Vector2)0, 0f);
				Transform _4 = this.m__0024UWwSdp;
				// not recovered: Unmanaged memory load: [A1D914]
				Renderer renderer2 = _0024wMcxoM(_4, (Vector3)0, (Vector2)0);
				Transform _5 = this.m__0024UWwSdp;
				object _6 = obj;
				object _7 = obj4;
				// not recovered: Unmanaged memory load: [A1D7E8]
				nint num = 0;
				// not recovered: Unmanaged memory load: [A1DAC0]
				TextMeshPro textMeshPro = _0024FoziOE(_5, (string)_6, (string)_7, (Vector3)0, (Vector2)num, 0f, (Color)4575657222473777152L, TextAlignmentOptions.Left);
				object _8 = obj5;
				// not recovered: Unmanaged memory load: [A1DD34]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [A1D964]
				nint num3 = 0;
				// not recovered: Unmanaged memory load: [A1DAC0]
				_0024KKTRCn obj13 = _0024SYzvHB((string)_8, (string)_, (Vector3)num2, (Vector2)num3, 0f);
				object obj14 = obj6;
				// not recovered: Unmanaged memory load: [v511 @ X0_v70+98]
				object obj15 = 0;
				Transform _9 = this.m__0024UWwSdp;
				object _10 = obj7;
				// not recovered: Unmanaged memory load: [A1D7E8]
				nint num4 = 0;
				// not recovered: Unmanaged memory load: [A1DDC8]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v513 @ X8_v46+8]
				TextMeshPro textMeshPro2 = _0024FoziOE(_9, (string)_2, (string)_10, (Vector3)0, (Vector2)num4, num5, (Color)0, TextAlignmentOptions.Left);
				object obj16 = this + 200;
				obj16 = textMeshPro2;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [A1D7E8]
				nint num6 = 0;
				// not recovered: Unmanaged memory load: [A1D9F4]
				_0024KKTRCn obj17 = _0024SYzvHB((string)obj8, (string)obj8, (Vector3)0, (Vector2)num6, 0f, _6: true);
				object obj18 = this + 208;
				obj18 = obj17;
				// not recovered: Method not found @1833880
				object _11 = obj9;
				object _12 = obj9;
				// not recovered: Unmanaged memory load: [A1DB58]
				nint num7 = 0;
				// not recovered: Unmanaged memory load: [A1DF40]
				nint num8 = 0;
				// not recovered: Unmanaged memory load: [A1DCD0]
				_0024KKTRCn obj19 = _0024SYzvHB((string)_11, (string)_12, (Vector3)num7, (Vector2)num8, 0f);
				// not recovered: Unmanaged memory load: [3CD49B8]
				object _13 = 0;
				// not recovered: Unmanaged memory load: [3CD4A30]
				object obj20 = 0;
				text = (string)obj20;
				// not recovered: Unmanaged memory load: [A1DB5C]
				nint num9 = 0;
				// not recovered: Unmanaged memory load: [A1DF40]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [A1DCD0]
				_0024KKTRCn obj21 = _0024SYzvHB((string)_13, (string)obj20, (Vector3)num9, (Vector2)num10, 0f);
				object obj22 = this + 224;
				obj22 = obj21;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4A68]
				object _14 = 0;
				// not recovered: Unmanaged memory load: [A1D82C]
				nint num11 = 0;
				// not recovered: Unmanaged memory load: [A1D7E8]
				float num12 = _0024YmEzob((string)_14, num11, 0f);
				_0024KKTRCn[] array = this.m__0024FaUFyM;
				bool flag3 = this.m__0024FaUFyM == null;
				// not recovered: Unmanaged memory load: [A1D7E8]
				Vector2 vector = (Vector2)0;
				// not recovered: Unmanaged memory load: [A1DB5C]
				Vector3 vector2 = (Vector3)0;
				// not recovered: Unmanaged memory load: [A1DCD0]
				float num13 = 0f;
				// not recovered: Unmanaged memory load: [A1DF40]
				Vector2 vector3 = (Vector2)0;
				// not recovered: Unmanaged memory load: [A1DB58]
				Vector3 vector4 = (Vector3)0;
				TextAlignmentOptions textAlignmentOptions = TextAlignmentOptions.Left;
				// not recovered: Unmanaged memory load: [A1D7E8]
				Vector2 vector5 = (Vector2)0;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [A1DCD4]
					vector5 = (Vector2)0;
					// not recovered: Unmanaged memory load: [3CD4A10]
					obj9 = 0;
					// not recovered: Unmanaged memory load: [3CD4A80]
					obj4 = 0;
					// not recovered: Unmanaged memory load: [3CD4A48]
					obj5 = 0;
					// not recovered: Unmanaged memory load: [3CD4A88]
					obj = 0;
					// not recovered: Unmanaged memory load: [3CD4A08]
					obj6 = 0;
					// not recovered: Unmanaged memory load: [3CD49C0]
					obj7 = 0;
					float num14 = num12;
					// not recovered: Unmanaged memory load: [A1DCD4]
					float num15 = num14 + 0f;
					object obj23 = 32;
					int num16 = 0;
					IndexOutOfRangeException ex = default;
					while (true)
					{
						bool flag4 = num16 >= array.Length;
						// not recovered: Unmanaged memory load: [A1D7E8]
						vector = (Vector2)0;
						// not recovered: Unmanaged memory load: [A1DB5C]
						vector2 = (Vector3)0;
						// not recovered: Unmanaged memory load: [A1DCD0]
						num13 = 0f;
						// not recovered: Unmanaged memory load: [A1DF40]
						vector3 = (Vector2)0;
						// not recovered: Unmanaged memory load: [A1DB58]
						vector4 = (Vector3)0;
						textAlignmentOptions = TextAlignmentOptions.Left;
						if (!flag4)
						{
							double num17 = (double)num16 + -0.5;
							// not recovered: Unmanaged memory load: [A1D788]
							Vector3 _15 = (Vector3)(num17 * 0);
							int _16 = num16;
							// not recovered: Unmanaged memory load: [A1DD38]
							_0024KKTRCn obj24 = _0024FaSGVK(_16, _15, (Vector2)0);
							bool flag5 = obj24 == null;
							int num18 = num16;
							int num20;
							if (!flag5)
							{
								nint num19 = (nint)array;
								// not recovered: Unmanaged memory load: [v774 @ X8_v70 (Il2CppClass<$KKTRCn[]>)+40]
								num18 = 0;
								// not recovered: Method not found @1833984
								bool flag6 = ex == null;
								// not recovered: Unmanaged memory load: [v774 @ X8_v70 (Il2CppClass<$KKTRCn[]>)+40]
								num20 = 0;
								if (flag6)
								{
									goto IL_0b16;
								}
							}
							bool flag7 = num16 < array.Length;
							object obj25 = !flag7;
							if (obj25 == null)
							{
								object obj26 = array + num16;
								object obj27 = (object)array + obj23;
								// not recovered: Method not found @1833880
								array = this.m__0024FaUFyM;
								num16++;
								obj23 += 8;
								bool flag8 = this.m__0024FaUFyM == null;
								object obj28 = !flag8;
								// not recovered: Unmanaged memory load: [A1D7E8]
								vector = (Vector2)0;
								// not recovered: Unmanaged memory load: [A1DB5C]
								vector2 = (Vector3)0;
								// not recovered: Unmanaged memory load: [A1DCD0]
								num13 = 0f;
								// not recovered: Unmanaged memory load: [A1DF40]
								vector3 = (Vector2)0;
								// not recovered: Unmanaged memory load: [A1DB58]
								vector4 = (Vector3)0;
								textAlignmentOptions = TextAlignmentOptions.Left;
								if (obj28 == null)
								{
									break;
								}
								continue;
							}
							ex = new IndexOutOfRangeException();
							num20 = num18;
							goto IL_0b16;
						}
						float _17 = num15 + (float)vector5;
						float num21 = _0024YmEzob((string)obj9, _17, (float)vector);
						float num22 = num21;
						// not recovered: Unmanaged memory load: [A1DB14]
						float num23 = num22 + 0f;
						_0024KKTRCn obj29 = _0024SYzvHB((string)obj4, (string)obj4, (Vector3)0, vector, num13, _6: true);
						object obj30 = this + 216;
						obj30 = obj29;
						// not recovered: Method not found @1833880
						float num24 = num23;
						// not recovered: Unmanaged memory load: [A1D91C]
						float num25 = num24 + 0f;
						object _18 = obj5;
						Vector3 _19 = vector4;
						Vector2 _20 = vector3;
						// not recovered: Unmanaged memory load: [A1DA40]
						_0024KKTRCn obj31 = _0024TSMwcu((string)_18, _19, _20, 0f);
						this.m__0024NNUEIt = obj31;
						object obj32 = this + 288;
						// not recovered: Method not found @1833880
						object _21 = obj;
						Vector3 _22 = vector2;
						Vector2 _23 = vector3;
						// not recovered: Unmanaged memory load: [A1DA40]
						_0024KKTRCn obj33 = _0024TSMwcu((string)_21, _22, _23, 0f);
						this.m__0024xTehTu = obj33;
						object obj34 = this + 280;
						// not recovered: Method not found @1833880
						float num26 = num25;
						// not recovered: Unmanaged memory load: [A1DB14]
						float _24 = num26 + 0f;
						float num27 = _0024YmEzob((string)obj6, _24, (float)vector);
						float num28 = num27;
						// not recovered: Unmanaged memory load: [A1DB14]
						float num29 = num28 + 0f;
						object _25 = obj7;
						object _26 = obj7;
						Vector3 _27 = vector4;
						Vector2 _28 = vector3;
						// not recovered: Unmanaged memory load: [A1D9F8]
						_0024KKTRCn obj35 = _0024SYzvHB((string)_25, (string)_26, _27, _28, 0f, _6: true);
						this.m__0024FHtsAb = obj35;
						object obj36 = this + 296;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD4A20]
						object _29 = 0;
						// not recovered: Unmanaged memory load: [3CD49A8]
						object _30 = 0;
						Vector3 _31 = vector2;
						Vector2 _32 = vector3;
						// not recovered: Unmanaged memory load: [A1D9F8]
						_0024KKTRCn obj37 = _0024SYzvHB((string)_29, (string)_30, _31, _32, 0f, _6: true);
						this.m__0024feKBUy = obj37;
						object obj38 = this + 272;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD4A40]
						object obj39 = 0;
						float num30 = num29;
						// not recovered: Unmanaged memory load: [A1D91C]
						float num31 = num30 + 0f;
						Vector3 _33 = vector4;
						Vector2 _34 = vector3;
						// not recovered: Unmanaged memory load: [A1D9F8]
						_0024KKTRCn obj40 = _0024SYzvHB((string)obj39, (string)obj39, _33, _34, 0f, _6: true);
						object obj41 = this + 248;
						obj41 = obj40;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD4A38]
						object obj42 = 0;
						Vector3 _35 = vector2;
						Vector2 _36 = vector3;
						// not recovered: Unmanaged memory load: [A1D9F8]
						_0024KKTRCn obj43 = _0024SYzvHB((string)obj42, (string)obj42, _35, _36, 0f, _6: true);
						object obj44 = this + 240;
						obj44 = obj43;
						// not recovered: Method not found @1833880
						float num32 = num31;
						// not recovered: Unmanaged memory load: [A1D91C]
						float num33 = num32 + 0f;
						// not recovered: Unmanaged memory load: [3CD49E0]
						object _37 = 0;
						// not recovered: Unmanaged memory load: [3CD49C8]
						object _38 = 0;
						Vector2 _39 = vector;
						// not recovered: Unmanaged memory load: [A1D9F8]
						_0024KKTRCn obj45 = _0024SYzvHB((string)_37, (string)_38, (Vector3)0, _39, 0f, _6: true);
						object obj46 = this + 232;
						obj46 = obj45;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD49D0]
						object _40 = 0;
						float num34 = num33;
						// not recovered: Unmanaged memory load: [A1DB14]
						float _41 = num34 + 0f;
						float num35 = _0024YmEzob((string)_40, _41, (float)vector);
						float num36 = num35;
						// not recovered: Unmanaged memory load: [A1DB14]
						float num37 = num36 + 0f;
						// not recovered: Unmanaged memory load: [3CD49F0]
						object _42 = 0;
						// not recovered: Unmanaged memory load: [3CD4A00]
						object _43 = 0;
						Vector3 _44 = vector4;
						Vector2 _45 = vector3;
						// not recovered: Unmanaged memory load: [A1E018]
						_0024KKTRCn obj47 = _0024SYzvHB((string)_42, (string)_43, _44, _45, 0f);
						this.m__0024xnsUIJ = obj47;
						object obj48 = this + 256;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3CD4A18]
						object _46 = 0;
						// not recovered: Unmanaged memory load: [3CD49B0]
						object _47 = 0;
						_0024KKTRCn obj49 = _0024SYzvHB((string)_46, (string)_47, vector2, vector3, num13);
						// not recovered: Unmanaged memory load: [3CD49D8]
						object _48 = 0;
						// not recovered: Unmanaged memory load: [3CD4A50]
						object _49 = 0;
						_0024KKTRCn obj50 = _0024SYzvHB((string)_48, (string)_49, (Vector3)0, vector, num13);
						return;
						IL_0b16:
						// not recovered: Method not found @1833D8C
						throw new ArgumentNullException();
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x192F2E0", Offset = "0x192B2E0", Length = "0x1E8")]
	private _0024KKTRCn _0024TSMwcu(string _1, Vector3 _2, Vector2 _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD4AF0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4AF8]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [3CD4B00]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CD4B08]
		object _6 = 0;
		// not recovered: Unmanaged memory load: [3CD4B10]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4B18]
		object _7 = 0;
		// not recovered: Unmanaged memory load: [A1D870]
		object obj4 = _3 + 0;
		double num = (double)obj4 * 0.5;
		string _8 = _1 + (string)obj;
		Vector3 _9 = _2 - num;
		// not recovered: Unmanaged memory load: [A1DFD8]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DEB0]
		_0024KKTRCn obj5 = _0024SYzvHB(_8, (string)_5, _9, (Vector2)num2, 0f);
		string _10 = _1 + (string)obj2;
		Vector3 _11 = _2 + num;
		// not recovered: Unmanaged memory load: [A1DFD8]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1DEB0]
		_0024KKTRCn obj6 = _0024SYzvHB(_10, (string)_6, _11, (Vector2)num3, 0f);
		string _12 = _1 + (string)obj3;
		float num4 = _4;
		// not recovered: Unmanaged memory load: [A1DFD8]
		float num5 = num4 + 0f;
		float num6 = num5 + num5;
		Vector2 _13 = _3 - num6;
		// not recovered: Unmanaged memory load: [A1DDC8]
		return _0024SYzvHB(_12, (string)_7, _2, _13, 0f);
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x192F00C", Offset = "0x192B00C", Length = "0x2D4")]
	private _0024KKTRCn _0024FaSGVK(int _1, Vector3 _2, Vector2 _3)
	{
		// not recovered: Unmanaged memory load: [3CD4A68]
		object obj = 0;
		int num = default;
		string text = num.ToString();
		string _4 = (string)obj + text;
		if ((object)this != null)
		{
			// not recovered: Unmanaged memory load: [3CD4AE8]
			object _5 = 0;
			if (num != 0)
			{
				// not recovered: Unmanaged memory load: [3CD4AE0]
				_5 = 0;
			}
			_0024KKTRCn obj2 = _0024SYzvHB(_4, (string)_5, _2, _3, 0.125f);
			if (obj2 != null && (object)obj2._0024cldPwn != null)
			{
				obj2._0024cldPwn.alignment = TextAlignmentOptions.Left;
				if ((object)obj2._0024cldPwn != null)
				{
					RectTransform rectTransform = obj2._0024cldPwn.rectTransform;
					if ((object)rectTransform != null)
					{
						// not recovered: Unmanaged memory load: [A1D870]
						Vector2 _6 = (rectTransform.sizeDelta = _3 + 0);
						if ((object)obj2._0024cldPwn != null)
						{
							Transform transform = obj2._0024cldPwn.transform;
							if ((object)transform != null)
							{
								// not recovered: Unmanaged memory load: [3CD48F8]
								object obj3 = 0;
								// not recovered: Unmanaged memory load: [3CD4AD0]
								object _7 = 0;
								// not recovered: Unmanaged memory load: [3CD4A78]
								object _8 = 0;
								// not recovered: Unmanaged memory load: [3CD4AD8]
								object _9 = 0;
								// not recovered: Unmanaged memory load: [A1D8B4]
								transform.localPosition = (Vector3)0;
								object obj4 = obj3;
								// not recovered: Unmanaged memory load: [v274 @ X0_v16+98]
								object obj5 = 0;
								Transform _10 = obj2._0024uREfax;
								// not recovered: Unmanaged memory load: [A1D8B4]
								nint num2 = 0;
								// not recovered: Unmanaged memory load: [A1DCDC]
								nint num3 = 0;
								// not recovered: Unmanaged memory load: [v276 @ X8_v11+8]
								TextMeshPro textMeshPro = _0024FoziOE(_10, (string)_7, (string)_8, (Vector3)num2, _6, num3, (Color)0, TextAlignmentOptions.Left);
								object obj6 = obj2 + 64;
								obj6 = textMeshPro;
								// not recovered: Method not found @1833880
								double num4 = (double)_3 * -0.5;
								// not recovered: Unmanaged memory load: [A1DEA4]
								object obj8 = default;
								object obj7 = obj8 + 0;
								double num5 = num4;
								// not recovered: Unmanaged memory load: [A1DAC4]
								double num6 = num5 + 0.0;
								// not recovered: Unmanaged memory load: [A1DA8C]
								Vector3 _11 = (Vector3)(num6 + 0);
								Transform _12 = obj2._0024uREfax;
								// not recovered: Unmanaged memory load: [A1DA40]
								GameMenu gameMenu = default;
								Renderer renderer = gameMenu._0024wsWBgR(_12, (string)_9, _11, (Vector2)0, faceMaterial);
								object obj9 = obj2 + 96;
								obj9 = renderer;
								// not recovered: Method not found @1833880
								obj2._0024pLzTZZ = num;
								return obj2;
							}
						}
					}
				}
			}
		}
		return (_0024KKTRCn)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x192EF20", Offset = "0x192AF20", Length = "0xEC")]
	private float _0024YmEzob(string _1, float _2, float _3)
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v53 @ X0_v3+98]
		object obj3 = 0;
		float num = _2;
		// not recovered: Unmanaged memory load: [A1D988]
		float num2 = num + 0f;
		Transform _4 = this.m__0024UWwSdp;
		// not recovered: Unmanaged memory load: [A1DCD8]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+8]
		TextMeshPro textMeshPro = _0024FoziOE(_4, _1, _1, (Vector3)0, (Vector2)_3, num3, (Color)0, TextAlignmentOptions.Left);
		float num4 = num2;
		// not recovered: Unmanaged memory load: [A1E01C]
		return num4 + 0f;
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x192E818", Offset = "0x192A818", Length = "0x29C")]
	private void _0024uFuNyi()
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4A90]
		object obj2 = 0;
		GameObject gameObject = new GameObject((string)obj2);
		Transform transform = gameObject.transform;
		object obj3 = this + 192;
		obj3 = transform;
		// not recovered: Method not found @1833880
		Transform parent = base.transform;
		// not recovered: Unmanaged memory load: [3CD4A98]
		object obj4 = 0;
		((Transform)obj3).SetParent(parent, false);
		GameObject gameObject2 = new GameObject((string)obj4);
		Transform transform2 = gameObject2.transform;
		// not recovered: Unmanaged memory load: [3CD4960]
		object _ = 0;
		// not recovered: Unmanaged memory load: [3CD4AA8]
		object _2 = 0;
		// not recovered: Unmanaged memory load: [3CD4AA0]
		object _3 = 0;
		// not recovered: Unmanaged memory load: [3CD4A70]
		object _4 = 0;
		transform2.SetParent(this.m__0024vTmiFV, worldPositionStays: false);
		transform2.localPosition = (Vector3)0;
		// not recovered: Unmanaged memory load: [3CD4870]
		object obj5 = 0;
		object obj6 = obj5;
		// not recovered: Unmanaged memory load: [v240 @ X8_v6+98]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [A1DC90]
		Renderer renderer = ((GameMenu)(object)transform2)._0024wsWBgR(transform2, (string)_, (Vector3)obj7, (Vector2)0, faceMaterial);
		object obj8 = 0;
		do
		{
			// not recovered: Unmanaged memory load: [A1DE04]
			nint num = 0;
			// not recovered: Unmanaged memory load: [A1D7EC]
			Renderer renderer2 = ((GameMenu)(object)renderer)._0024wsWBgR(transform2, (string)_2, (Vector3)num, (Vector2)0, lightMaterial);
			obj8++;
		}
		while ((nint)obj8 != 3);
		// not recovered: Unmanaged memory load: [A1DBB4]
		nint num2 = 0;
		// not recovered: Unmanaged memory load: [A1DBB8]
		nint num3 = 0;
		// not recovered: Unmanaged memory load: [A1D9F8]
		TextMeshPro textMeshPro = _0024FoziOE(transform2, (string)_3, (string)_4, (Vector3)num2, (Vector2)num3, 0f, textColor, TextAlignmentOptions.Center);
	}

	[Token(Token = "0x6000047")]
	[Address(RVA = "0x192EBD4", Offset = "0x192ABD4", Length = "0x34C")]
	private _0024KKTRCn _0024SYzvHB(string _1, string _2, Vector3 _3, Vector2 _4, float _5, bool _6 = false)
	{
		// not recovered: Unmanaged memory load: [3CD4AB8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj2 = 0;
		string text = _1 + (string)obj;
		GameObject gameObject = new GameObject(text);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				// not recovered: Unmanaged memory load: [3CD4AC8]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [3CD4AA0]
				object obj4 = 0;
				transform.SetParent(this.m__0024UWwSdp, worldPositionStays: false);
				transform.localPosition = _3;
				object obj5 = new object();
				_ = 4294967295L;
				object obj6 = obj5 + 16;
				obj6 = _1;
				// not recovered: Method not found @1833880
				object obj7 = obj5 + 24;
				obj7 = transform;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj8 = 0;
				object obj9 = obj8;
				// not recovered: Unmanaged memory load: [v331 @ X8_v9+98]
				object obj10 = 0;
				Renderer renderer = _0024UWwSdp(transform, (Vector3)obj10, _4, 0f);
				object obj11 = obj5 + 48;
				obj11 = renderer;
				// not recovered: Method not found @1833880
				bool flag = !_6;
				object obj12 = !flag;
				TextAlignmentOptions _7 = ((obj12 != null) ? TextAlignmentOptions.Left : TextAlignmentOptions.Center);
				// not recovered: Unmanaged memory load: [A1D968]
				Vector2 vector = _4 + 0;
				string _8 = (string)obj4;
				object obj13 = !flag;
				object obj14 = ~obj13;
				Vector2 vector2 = ((obj14 != null) ? _4 : vector);
				float _9 = default;
				TextMeshPro textMeshPro = _0024FoziOE(transform, _8, _2, (Vector3)0, vector2, _9, textColor, _7);
				object obj15 = obj5 + 56;
				obj15 = textMeshPro;
				// not recovered: Method not found @1833880
				bool flag2 = !_6;
				Vector2 vector3 = vector2;
				// not recovered: Unmanaged memory load: [A1DBB0]
				object obj16 = 0;
				object obj17 = 0;
				Vector3 vector4 = (Vector3)0;
				string text2 = _2;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CD4AD0]
					object obj18 = 0;
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj19 = 0;
					_8 = (string)obj18;
					text2 = (string)obj19;
					TextMeshPro textMeshPro2 = _0024FoziOE(transform, (string)obj18, (string)obj19, (Vector3)0, vector2, _9, textColor, TextAlignmentOptions.Right);
					object obj20 = obj5 + 64;
					obj20 = textMeshPro2;
					// not recovered: Method not found @1833880
					_7 = TextAlignmentOptions.Right;
					vector3 = vector2;
					// not recovered: Unmanaged memory load: [A1DBB0]
					obj16 = 0;
					obj17 = 0;
					vector4 = (Vector3)0;
				}
				List<System.__Canon> list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
				if (this.m__0024uFuNyi != null)
				{
					System.__Canon[] items = list._items;
					int version = list._version + 1;
					list._version = version;
					if (list._items != null)
					{
						bool flag3 = list._size < items.Length;
						object obj21 = !flag3;
						if (obj21 == null)
						{
							int size = list._size + 1;
							list._size = size;
							bool flag4 = list._size < items.Length;
							object obj22 = !flag4;
							if (obj22 != null)
							{
								goto IL_0405;
							}
							object obj23 = list._items + list._size;
							object obj24 = obj23 + 32;
							obj24 = obj5;
							// not recovered: Method not found @1833880
						}
						else
						{
							((List<System.__Canon>)(object)this.m__0024uFuNyi).AddWithResize((System.__Canon)obj5);
						}
						return (_0024KKTRCn)obj5;
					}
				}
			}
		}
		NullReferenceException ex = new NullReferenceException();
		goto IL_0405;
		IL_0405:
		return (_0024KKTRCn)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000048")]
	[Address(RVA = "0x192D4B0", Offset = "0x19294B0", Length = "0xD0")]
	private Renderer _0024UWwSdp(Transform _1, Vector3 _2, Vector2 _3, float _4)
	{
		// not recovered: Unmanaged memory load: [3CD4960]
		object _5 = 0;
		// not recovered: Unmanaged memory load: [A1DEA4]
		Vector2 _6 = _3 + 0;
		return _0024FtlVhh(_1, (string)_5, _2, _6, faceMaterial);
	}

	[Token(Token = "0x6000049")]
	[Address(RVA = "0x192F4D8", Offset = "0x192B4D8", Length = "0x3CC")]
	private static Mesh _0024vTmiFV(Vector2 _1)
	{
		Vector2 vector = _1 * 1157234688;
		// not recovered: Method not found @3AE3D50
		double num2;
		double num3 = default;
		double num;
		double num4;
		if (vector < (object)0)
		{
			if (vector == (Vector2)(object)(-0.5))
			{
				num = -1.0;
				num2 = num3;
				goto IL_0705;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num4 = -0.5;
		}
		else
		{
			if (vector == (Vector2)(object)0.5)
			{
				num = 1.0;
				num2 = num3;
				goto IL_0705;
			}
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num4 = 0.5;
		}
		goto IL_075f;
		IL_0656:
		Mesh mesh = default;
		return mesh;
		IL_07fc:
		object obj2;
		object obj = obj2;
		// not recovered: Unmanaged memory load: [v252 @ X0_v7+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v254 @ X8_v8+18]
		double num7;
		object obj10 = default;
		double num5;
		double num6;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4B20]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v254 @ X8_v8+18]
			if (((Dictionary<Vector2, System.__Canon>)0).TryGetValue(vector, out var value))
			{
				bool flag = (UnityEngine.Object)(object)value;
				bool flag2 = !flag;
				object obj6 = !flag2;
				if (obj6 != null)
				{
					goto IL_0656;
				}
			}
			// not recovered: Unmanaged memory load: [3CD4B38]
			object obj7 = 0;
			mesh = new Mesh();
			bool flag3 = (object)mesh == null;
			int[] array = null;
			num5 = (double)vector;
			num6 = num7;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [3CD4B48]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [3CD4930]
				object obj9 = 0;
				mesh.name = (string)obj8;
				mesh.hideFlags = HideFlags.DontSave;
				// not recovered: Unknown call target operand: "SzArrayNew"
				Vector3[] array2 = default;
				bool flag4 = array2 == null;
				obj5 = 0;
				array = (int[])4;
				num5 = (double)vector;
				num6 = num7;
				if (!flag4)
				{
					bool flag5 = array2.Length == 0;
					obj5 = 0;
					array = (int[])(object)array2;
					num5 = (double)vector;
					num6 = num7;
					if (!flag5)
					{
						bool flag6 = array2.Length == 1;
						_ = 0;
						num5 = (double)_1 * 0.5;
						num = (double)obj10 * 0.5;
						object obj11 = 0.0 - num5;
						num6 = 0.0 - num;
						obj5 = 0;
						array = (int[])(object)array2;
						if (!flag6)
						{
							bool flag7 = array2.Length < 2;
							object obj12 = !flag7;
							object obj13 = array2.Length - 2;
							bool flag8 = obj13 == null;
							_ = 0;
							object obj14 = ~obj12;
							object obj15 = obj14 | flag8;
							obj5 = 0;
							array = (int[])(object)array2;
							if (obj15 == null)
							{
								bool flag9 = array2.Length == 3;
								_ = 0;
								obj5 = 0;
								array = (int[])(object)array2;
								if (!flag9)
								{
									// not recovered: Unmanaged memory load: [3CD4B30]
									object obj16 = 0;
									_ = 0;
									mesh.vertices = array2;
									// not recovered: Unknown call target operand: "SzArrayNew"
									int[] array3 = default;
									bool flag10 = array3 == null;
									obj5 = 0;
									array = (int[])6;
									if (!flag10)
									{
										nint num8 = (nint)array3;
										int num9 = array3.Length;
										// not recovered: Unmanaged memory load: [v541 @ X8_v22 (Il2CppClass<System.Int32[]>)+FC]
										obj5 = (nint)num9 * (nint)0;
										bool flag11 = (nint)obj5 < 25;
										object obj17 = !flag11;
										if (obj17 == null)
										{
											object obj18 = array3 + 32;
											// not recovered: Unmanaged memory load: [3CD4B40]
											object obj19 = 0;
											array = (int[])obj19;
											// not recovered: Method not found @3AE3D60
											if ((object)mesh != null)
											{
												mesh.triangles = array3;
												bool flag12 = (object)mesh == null;
												obj5 = 0;
												array = array3;
												if (!flag12)
												{
													mesh.RecalculateBounds();
													object obj20 = obj2;
													// not recovered: Unmanaged memory load: [v549 @ X8_v26+98]
													object obj21 = 0;
													// not recovered: Unmanaged memory load: [v325 @ X8_v27+18]
													bool flag13 = (nint)0 == 0;
													obj5 = 0;
													array = null;
													if (!flag13)
													{
														// not recovered: Unmanaged memory load: [v325 @ X8_v27+18]
														((Dictionary<Vector2, System.__Canon>)0)[vector] = (System.__Canon)(object)mesh;
														goto IL_0656;
													}
												}
											}
											goto IL_065b;
										}
										object obj22 = 10653696 + 1401;
										object obj23 = 10645504 + 675;
										// not recovered: Method not found @1833D84
									}
									else
									{
										object obj24 = 10809344 + 1;
										// not recovered: Method not found @1833D88
									}
									return (Mesh)(object)new ArgumentNullException();
								}
							}
						}
					}
					goto IL_0669;
				}
			}
		}
		goto IL_065b;
		IL_07aa:
		double num10;
		num5 = num10 + num;
		object obj25 = num10 & 1;
		bool flag14 = obj25 == null;
		object obj26 = !flag14;
		num7 = ((obj26 != null) ? num5 : num10);
		num6 = num10;
		goto IL_07fc;
		IL_065b:
		NullReferenceException ex = new NullReferenceException();
		goto IL_0669;
		IL_075f:
		// not recovered: Unmanaged memory load: [3CD48F8]
		obj2 = 0;
		num7 = (double)obj10 * 1157234688.0;
		// not recovered: Method not found @3AE3D50
		if (num7 < 0.0)
		{
			if (num7 == -0.5)
			{
				num = -1.0;
				num10 = num3;
				goto IL_07aa;
			}
			num5 = num7 + -0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num6 = -0.5;
		}
		else
		{
			if (num7 == 0.5)
			{
				num = 1.0;
				num10 = num3;
				goto IL_07aa;
			}
			num5 = num7 + 0.5;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num6 = 0.5;
		}
		goto IL_07fc;
		IL_0669:
		throw new IndexOutOfRangeException();
		IL_0705:
		double num11 = num2 + num;
		object obj27 = num2 & 1;
		bool flag15 = obj27 == null;
		object obj28 = !flag15;
		double num12 = ((obj28 != null) ? num11 : num2);
		vector = (Vector2)num12;
		num4 = num2;
		goto IL_075f;
	}

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x192D248", Offset = "0x1929248", Length = "0x1A4")]
	private static Renderer _0024FtlVhh(Transform _1, string _2, Vector3 _3, Vector2 _4, Material _5)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_2);
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4948]
					object obj2 = 0;
					transform2.localPosition = _3;
					// not recovered: Method not found @1E8AC94
					Mesh sharedMesh = _0024vTmiFV(_4);
					MeshFilter meshFilter = default;
					if ((object)meshFilter != null)
					{
						// not recovered: Unmanaged memory load: [3CD4950]
						object obj3 = 0;
						meshFilter.sharedMesh = sharedMesh;
						// not recovered: Method not found @1E8AC94
						Renderer renderer = default;
						if ((object)renderer != null)
						{
							renderer.sharedMaterial = _5;
							renderer.shadowCastingMode = ShadowCastingMode.Off;
							renderer.receiveShadows = false;
							return renderer;
						}
					}
				}
			}
		}
		return (Renderer)(object)new NullReferenceException();
	}

	[Token(Token = "0x600004B")]
	[Address(RVA = "0x192D584", Offset = "0x1929584", Length = "0x1A4")]
	private Renderer _0024wsWBgR(Transform _1, string _2, Vector3 _3, Vector2 _4, Material _5)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
		if ((object)gameObject != null)
		{
			// not recovered: Unmanaged memory load: [3CD48E0]
			object obj = 0;
			// not recovered: Method not found @1E8AD04
			UnityEngine.Object obj2 = default;
			UnityEngine.Object.DestroyImmediate(obj2);
			gameObject.name = _2;
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					transform2.localPosition = _3;
					Transform transform3 = gameObject.transform;
					if ((object)transform3 != null)
					{
						// not recovered: Unmanaged memory load: [3CD48E8]
						object obj3 = 0;
						transform3.localScale = _4;
						// not recovered: Method not found @1E8AD04
						Renderer renderer = default;
						if ((object)renderer != null)
						{
							renderer.sharedMaterial = _5;
							renderer.shadowCastingMode = ShadowCastingMode.Off;
							renderer.receiveShadows = false;
							return renderer;
						}
					}
				}
			}
		}
		return (Renderer)(object)new NullReferenceException();
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x192D734", Offset = "0x1929734", Length = "0x264")]
	private TextMeshPro _0024FoziOE(Transform _1, string _2, string _3, Vector3 _4, Vector2 _5, float _6, Color _7, TextAlignmentOptions _8)
	{
		// not recovered: Unmanaged memory load: [3CD4940]
		object obj = 0;
		GameObject gameObject = new GameObject(_2);
		TMP_Text tMP_Text = default;
		if ((object)gameObject != null)
		{
			Transform transform = gameObject.transform;
			if ((object)transform != null)
			{
				transform.SetParent(_1, worldPositionStays: false);
				Transform transform2 = gameObject.transform;
				if ((object)transform2 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4970]
					object obj2 = 0;
					transform2.localPosition = _4;
					// not recovered: Method not found @1E8AC94
					if ((bool)font)
					{
						if ((object)tMP_Text != null)
						{
							tMP_Text.font = font;
							bool flag = false;
							goto IL_013d;
						}
					}
					else
					{
						bool flag2 = (object)tMP_Text == null;
						bool flag = false;
						if (!flag2)
						{
							goto IL_013d;
						}
					}
				}
			}
		}
		goto IL_023a;
		IL_023a:
		return (TextMeshPro)(object)new NullReferenceException();
		IL_013d:
		tMP_Text.fontSize = _6;
		nint num = (nint)tMP_Text;
		// not recovered: Indirect call: [v139 @ X8_v5 (Il2CppClass<TMPro.TMP_Text>)+2A0] (should have been resolved before IL gen)
		tMP_Text.alignment = _8;
		tMP_Text.textWrappingMode = TextWrappingModes.NoWrap;
		tMP_Text.overflowMode = TextOverflowModes.Overflow;
		RectTransform rectTransform = tMP_Text.rectTransform;
		if ((object)rectTransform != null)
		{
			// not recovered: Unmanaged memory load: [3CD4968]
			object obj3 = 0;
			rectTransform.sizeDelta = _5;
			nint num2 = (nint)tMP_Text;
			// not recovered: Indirect call: [v140 @ X8_v6 (Il2CppClass<TMPro.TMP_Text>)+530] (should have been resolved before IL gen)
			// not recovered: Method not found @1E45870
			Renderer renderer = default;
			if ((object)renderer != null)
			{
				renderer.shadowCastingMode = ShadowCastingMode.Off;
				renderer.receiveShadows = false;
				return (TextMeshPro)tMP_Text;
			}
		}
		goto IL_023a;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x192F8A4", Offset = "0x192B8A4", Length = "0x344")]
	private void Update()
	{
		object obj = this + 176;
		bool flag = (UnityEngine.Object)obj;
		bool flag2 = !flag;
		object obj2 = !flag2;
		int num;
		if (obj2 == null)
		{
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			Camera main2 = Camera.main;
			bool flag3 = (object)main2 == null;
			num = 0;
			if (flag3)
			{
				goto IL_0634;
			}
			Transform transform = main2.transform;
			obj = transform;
			// not recovered: Method not found @1833880
		}
		bool flag4 = _0024qToojY;
		bool flag5 = !flag4;
		object obj3 = !flag5;
		num = 0;
		GameMenu gameMenu = (GameMenu)flag4;
		if (obj3 == null)
		{
			object obj4 = this + 328;
			// not recovered: Unmanaged memory load: [3CD48B8]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v120 @ X8_v30+98]
			object obj7 = 0;
			num = (int)obj7;
			_0024qToojY = (Player)obj7;
			// not recovered: Method not found @1833880
		}
		bool flag6 = gameMenu._0024BlRDTe();
		if (flag6)
		{
			bool flag7 = (byte)(~(this.m__0024owZwsy ? 1u : 0u)) != 0;
			object obj8 = !flag7;
			if (obj8 == null)
			{
				if (~(this.m__0024pFCFvn ? 1u : 0u) == 0)
				{
					this.m__0024pFCFvn = false;
					_0024owZwsy();
				}
				else
				{
					_0024peBNBl();
				}
			}
		}
		this.m__0024owZwsy = flag6;
		if (~(this.m__0024pFCFvn ? 1u : 0u) != 0)
		{
			goto IL_02ef;
		}
		bool flag10;
		if (obj != null)
		{
			Vector3 position = ((Transform)obj).position;
			bool flag8 = (object)this.m__0024UWwSdp == null;
			num = 0;
			if (!flag8)
			{
				Vector3 position2 = this.m__0024UWwSdp.position;
				object obj10 = default;
				object obj9 = obj10 - obj10;
				object obj12 = default;
				object obj11 = obj12 - obj12;
				object obj14 = default;
				object obj13 = obj14 - obj14;
				object obj15 = obj9 * obj9;
				object obj16 = obj11 * obj11;
				object obj17 = obj15 + obj16;
				object obj18 = obj13 * obj13;
				object obj19 = obj18 + obj17;
				// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)closeDistance))
				{
					bool flag9 = (byte)(~(this.m__0024pFCFvn ? 1u : 0u)) != 0;
					num = 0;
					if (flag9)
					{
						goto IL_02ef;
					}
					this.m__0024pFCFvn = false;
					_0024owZwsy();
				}
				else
				{
					float time = Time.time;
					if (!(time < _0024stJLMc))
					{
						float time2 = Time.time;
						float num2 = time2;
						// not recovered: Unmanaged memory load: [A1DDC8]
						float num3 = num2 + 0f;
						_0024stJLMc = num3;
						_0024mKGxjV();
					}
					_0024feKBUy();
				}
				flag10 = this.m__0024pFCFvn;
				num = 0;
				goto IL_06af;
			}
		}
		goto IL_0634;
		IL_02ef:
		flag10 = false;
		goto IL_06af;
		IL_0474:
		List<System.__Canon> list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
		if (this.m__0024uFuNyi != null)
		{
			int num4 = num;
			int num5 = 0;
			object obj28;
			do
			{
				bool flag11 = num5 >= list._size;
				num = num4;
				if (!flag11)
				{
					System.__Canon _Canon = list[num5];
					bool flag12 = _Canon == null;
					num = num5;
					if (flag12)
					{
						break;
					}
					float deltaTime = Time.deltaTime;
					float num6 = 0f;
					// not recovered: Unmanaged memory load: [v312 @ X0_v23 (System.__Canon)+58]
					float num7 = num6 - 0f;
					float num8 = deltaTime * 4f;
					float num9 = deltaTime * 4f;
					float num10 = 0f - num9;
					bool flag13 = num7 < 0f;
					object obj20 = num7 ^ num7;
					object obj21 = num7 & obj20;
					bool flag14 = (nint)obj21 < 0;
					// not recovered: Not implemented instruction: "Instruction FABD not yet implemented."
					bool flag15 = flag13 == flag14;
					object obj22 = !flag15;
					object obj23 = ~obj22;
					if (obj23 != null)
					{
						num10 = num8;
					}
					bool flag16 = num7 < num8;
					object obj24 = !flag16;
					float num11 = num7 - num8;
					bool flag17 = num11 == 0f;
					// not recovered: Unmanaged memory load: [v312 @ X0_v23 (System.__Canon)+58]
					float num12 = 0f + num10;
					object obj25 = !flag17;
					object obj26 = obj24 & obj25;
					object obj27 = ~obj26;
					if (obj27 != null)
					{
						num12 = 0f;
					}
					bool flag18 = !flag10;
					num = num5;
					if (!flag18)
					{
						_0024NNUEIt((_0024KKTRCn)(object)_Canon);
						num = (int)_Canon;
					}
					list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
					num5++;
					bool flag19 = this.m__0024uFuNyi == null;
					obj28 = !flag19;
					num4 = num;
					continue;
				}
				_0024uAfMrB();
				return;
			}
			while (obj28 != null);
		}
		goto IL_0634;
		IL_0634:
		throw new NullReferenceException();
		IL_06af:
		if ((object)this.m__0024UWwSdp != null)
		{
			GameObject gameObject = this.m__0024UWwSdp.gameObject;
			bool flag20 = (object)gameObject == null;
			num = 0;
			if (!flag20)
			{
				bool activeSelf = gameObject.activeSelf;
				bool flag21 = flag10 == activeSelf;
				num = 0;
				if (flag21)
				{
					goto IL_0474;
				}
				bool flag22 = (object)this.m__0024UWwSdp == null;
				num = 0;
				if (!flag22)
				{
					GameObject gameObject2 = this.m__0024UWwSdp.gameObject;
					bool flag23 = (object)gameObject2 == null;
					num = 0;
					if (!flag23)
					{
						bool flag24 = !flag10;
						bool flag25 = !flag24;
						gameObject2.SetActive(flag25);
						num = (flag25 ? 1 : 0);
						goto IL_0474;
					}
				}
			}
		}
		goto IL_0634;
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x192FBE8", Offset = "0x192BBE8", Length = "0xA4")]
	private bool _0024BlRDTe()
	{
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
		InputDevice inputDevice = default;
		bool isValid = inputDevice.isValid;
		bool flag = !isValid;
		bool result = false;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD4B50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v94 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v96 @ X8_v6+38]
			bool flag2 = inputDevice.TryGetFeatureValue((InputFeatureUsage<bool>)0, out var value);
			bool flag3 = !value;
			object obj4 = !flag3;
			result = (byte)((flag2 & obj4) ? 1 : 0) != 0;
		}
		return result;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x192FCA0", Offset = "0x192BCA0", Length = "0x210")]
	private void _0024peBNBl()
	{
		if ((object)this.m__0024SYzvHB != null)
		{
			Vector3 eulerAngles = this.m__0024SYzvHB.eulerAngles;
			// not recovered: Unmanaged memory load: [A1DFD0]
			object obj = default;
			Quaternion quaternion = (Quaternion)(obj * 0);
			Vector3 euler = default;
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
			// not recovered: Unmanaged memory load: [3CD4870]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v221 @ X8_v6+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v135 @ X8_v7+48]
			Vector3 vector = quaternion * (Vector3)0;
			if ((object)this.m__0024SYzvHB != null)
			{
				Vector3 position = this.m__0024SYzvHB.position;
				if ((object)this.m__0024UWwSdp != null)
				{
					object obj5 = obj2;
					// not recovered: Unmanaged memory load: [v237 @ X8_v8+98]
					object obj6 = 0;
					float num = (float)quaternion * distance;
					float num2 = (float)quaternion + num;
					// not recovered: Unmanaged memory load: [v136 @ X8_v9+24]
					float num3 = 0f * drop;
					Vector3 position2 = (Vector3)(num2 + num3);
					this.m__0024UWwSdp.position = position2;
					if ((object)this.m__0024SYzvHB != null)
					{
						Vector3 position3 = this.m__0024SYzvHB.position;
						object obj7 = obj2;
						// not recovered: Unmanaged memory load: [v248 @ X8_v10+98]
						object obj8 = 0;
						Vector3 upwards = default;
						Quaternion quaternion3 = Quaternion.Internal_LookRotation(in euler, in upwards);
						if ((object)this.m__0024UWwSdp != null)
						{
							Transform transform = this.m__0024UWwSdp;
							// not recovered: Unmanaged memory load: [v137 @ X8_v11+18]
							transform.rotation = (Quaternion)0;
							List<System.__Canon> list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
							if (this.m__0024uFuNyi != null)
							{
								int num4 = 0;
								object obj9;
								do
								{
									if (num4 < list._size)
									{
										System.__Canon _Canon = list[num4];
										if (_Canon == null)
										{
											break;
										}
										_ = 1;
										if (this.m__0024uFuNyi == null)
										{
											break;
										}
										System.__Canon _Canon2 = ((List<System.__Canon>)(object)this.m__0024uFuNyi)[num4];
										float time = Time.time;
										if (_Canon2 == null)
										{
											break;
										}
										float num5 = time;
										// not recovered: Unmanaged memory load: [A1DE08]
										float num6 = num5 + 0f;
										int num7 = num4 + 1;
										list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
										bool flag = this.m__0024uFuNyi == null;
										obj9 = !flag;
										num4 = num7;
										continue;
									}
									this.m__0024pFCFvn = true;
									this._0024JlyRwA = -1f;
									_0024mKGxjV();
									_0024owZwsy();
									// not recovered: Unmanaged memory load: [A1DBBC]
									_0024pFCFvn(0, 0.25f, 0f);
									return;
								}
								while (obj9 != null);
							}
						}
					}
				}
			}
		}
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x192FC8C", Offset = "0x192BC8C", Length = "0x14")]
	private void _0024OhnQhd()
	{
		if (~(this.m__0024pFCFvn ? 1u : 0u) == 0)
		{
			this.m__0024pFCFvn = false;
			_0024owZwsy();
		}
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x192FEB0", Offset = "0x192BEB0", Length = "0xD20")]
	private void _0024mKGxjV()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4C08]
		object obj2 = 0;
		string text = (string)obj;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+98]
		object obj4 = 0;
		UnityEngine.Object obj5 = (UnityEngine.Object)obj4;
		int num = default;
		if ((bool)(UnityEngine.Object)obj4)
		{
			if (((RoomManager)obj4)._0024WGppCI)
			{
				// not recovered: Unmanaged memory load: [3CD4B68]
				object obj6 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string text2 = ((RoomManager)obj4)._0024BJlIFZ;
				string[] array = default;
				object obj7 = array + 32;
				obj7 = text2;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4BD8]
				object obj8 = 0;
				object obj9 = array + 40;
				obj9 = obj8;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v750 @ X22_v18-10]
				bool flag = (nint)0 < (nint)2;
				object obj10 = !flag;
				// not recovered: Unmanaged memory load: [v750 @ X22_v18-10]
				object obj11 = -2;
				bool flag2 = obj11 == null;
				object obj12 = ~obj10;
				object obj13 = obj12 | flag2;
				if (obj13 == null)
				{
					object obj14 = array + 48;
					// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+50]
					obj14 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4BB0]
					object obj15 = 0;
					object obj16 = array + 56;
					obj16 = obj15;
					// not recovered: Method not found @1833880
					string text3 = num.ToString();
					// not recovered: Unmanaged memory load: [v752 @ X22_v22-20]
					bool flag3 = (nint)0 < (nint)4;
					object obj17 = !flag3;
					// not recovered: Unmanaged memory load: [v752 @ X22_v22-20]
					object obj18 = -4;
					bool flag4 = obj18 == null;
					object obj19 = ~obj17;
					object obj20 = obj19 | flag4;
					if (obj20 == null)
					{
						object obj21 = array + 64;
						obj21 = text3;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v753 @ X22_v24-28]
						bool flag5 = (nint)0 < (nint)5;
						object obj22 = !flag5;
						// not recovered: Unmanaged memory load: [v753 @ X22_v24-28]
						object obj23 = -5;
						bool flag6 = obj23 == null;
						object obj24 = ~obj22;
						object obj25 = obj24 | flag6;
						if (obj25 == null)
						{
							// not recovered: Unmanaged memory load: [3CD4BC8]
							object obj26 = 0;
							object obj27 = array + 72;
							obj27 = obj26;
							// not recovered: Method not found @1833880
							uint num2 = ((RoomManager)obj4)._0024JUAOow;
							uint num3 = default;
							string text4 = num3.ToString();
							// not recovered: Unmanaged memory load: [v135 @ X22_v26-30]
							bool flag7 = (nint)0 < (nint)6;
							object obj28 = !flag7;
							// not recovered: Unmanaged memory load: [v135 @ X22_v26-30]
							object obj29 = -6;
							bool flag8 = obj29 == null;
							object obj30 = ~obj28;
							object obj31 = obj30 | flag8;
							if (obj31 == null)
							{
								object obj32 = array + 80;
								obj32 = text4;
								// not recovered: Method not found @1833880
								string text5 = string.Concat(array);
								// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+58]
								num = 0;
								text = text5;
								goto IL_1193;
							}
						}
					}
				}
				goto IL_1177;
			}
			// not recovered: Unmanaged memory load: [v82 @ X20_v4 (UnityEngine.Object)+48]
			text = (string)0;
		}
		goto IL_1193;
		IL_13e9:
		string text6 = num.ToString();
		object obj33;
		string text7 = (string)obj33;
		object obj34;
		string text8 = (string)obj34 + text6 + (string)obj33;
		_0024KKTRCn obj35 = this.m__0024xTehTu;
		if (this.m__0024xTehTu != null)
		{
			TextMeshPro textMeshPro = obj35._0024cldPwn;
			nint num4 = (nint)textMeshPro;
			// not recovered: Indirect call: [v1362 @ X8_v80 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text9 = default;
			bool flag9 = text9 != text8;
			bool flag10 = !flag9;
			text7 = null;
			if (!flag10)
			{
				_0024KKTRCn obj36 = this.m__0024xTehTu;
				TextMeshPro textMeshPro2 = obj36._0024cldPwn;
				nint num5 = (nint)textMeshPro2;
				// not recovered: Unmanaged memory load: [v1361 @ X8_v82 (Il2CppClass<TMPro.TextMeshPro>)+538]
				text7 = (string)0;
				// not recovered: Indirect call: [v1361 @ X8_v82 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			}
		}
		bool flag11 = TrainingGrounds._0024TuhcKq;
		_0024KKTRCn obj37 = this.m__0024xnsUIJ;
		bool flag12 = !flag11;
		object obj38 = !flag12;
		object obj39 = ~obj38;
		object obj40;
		if (obj39 == null)
		{
			// not recovered: Unmanaged memory load: [3CD4BF0]
			obj40 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A00]
			obj40 = 0;
		}
		if (this.m__0024xnsUIJ != null)
		{
			TextMeshPro textMeshPro3 = obj37._0024cldPwn;
			nint num6 = (nint)textMeshPro3;
			// not recovered: Indirect call: [v251 @ X9_v25 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text10 = default;
			flag11 = text10 != (string)obj40;
			bool flag13 = !flag11;
			text7 = null;
			if (!flag13)
			{
				_0024KKTRCn obj41 = this.m__0024xnsUIJ;
				TextMeshPro textMeshPro4 = obj41._0024cldPwn;
				nint num7 = (nint)textMeshPro4;
				// not recovered: Unmanaged memory load: [v1382 @ X8_v77 (Il2CppClass<TMPro.TextMeshPro>)+538]
				text7 = (string)0;
				// not recovered: Indirect call: [v1382 @ X8_v77 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			}
		}
		_0024KKTRCn[] array2 = this.m__0024FaUFyM;
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj42 = 0;
		// not recovered: Unmanaged memory load: [3CD4B70]
		object obj43 = 0;
		object obj44 = 0;
		object obj45 = 0;
		object obj46 = 4;
		double num8;
		while (true)
		{
			object obj47 = obj46 - 4;
			if ((nint)obj47 >= array2.Length)
			{
				return;
			}
			bool flag14 = (nint)obj47 < array2.Length;
			object obj48 = !flag14;
			if (obj48 != null)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v411 @ X8_v63 ($KKTRCn[])+v259 @ X23_v6*8]
			if ((nint)0 != 0)
			{
				bool flag15 = obj44 == null;
				object obj49 = !flag15;
				if (obj49 == null)
				{
					obj44 = 1;
				}
				object obj50 = obj42;
				// not recovered: Unmanaged memory load: [v1452 @ X0_v85+98]
				object obj51 = 0;
				bool flag16 = obj45 == null;
				object obj52 = !flag16;
				if (obj52 == null)
				{
					obj45 = 1;
				}
				object obj53 = obj43;
				_0024KKTRCn[] array3 = this.m__0024FaUFyM;
				bool flag17 = (nint)obj47 < array3.Length;
				object obj54 = !flag17;
				if (obj54 != null)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [3CD48F8]
				object obj55 = 0;
				object obj56 = obj55;
				// not recovered: Unmanaged memory load: [v1454 @ X8_v67+10]
				object obj57;
				object obj58;
				object _;
				object obj59;
				object obj60;
				if (obj47 == null)
				{
					// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
					obj57 = (nint)0 + (nint)32;
					// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
					obj58 = (nint)0 + (nint)36;
					// not recovered: Unmanaged memory load: [3CD4BD0]
					_ = 0;
					// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
					obj59 = (nint)0 + (nint)40;
					// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
					obj60 = (nint)0 + (nint)44;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v381 @ X0_v89+98]
					object obj61 = 0;
					// not recovered: Unmanaged memory load: [v1500 @ X9_v20+28]
					if (obj47 == null)
					{
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj57 = (nint)0 + (nint)48;
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj58 = (nint)0 + (nint)52;
						// not recovered: Unmanaged memory load: [3CD4B98]
						_ = 0;
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj59 = (nint)0 + (nint)56;
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj60 = (nint)0 + (nint)60;
					}
					else
					{
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj57 = (nint)0 + (nint)8;
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj58 = (nint)0 + (nint)12;
						// not recovered: Unmanaged memory load: [3CD4BA0]
						_ = 0;
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj59 = (nint)0 + (nint)16;
						// not recovered: Unmanaged memory load: [v1491 @ X9_v18+98]
						obj60 = (nint)0 + (nint)20;
					}
				}
				num8 = (double)obj58;
				object obj62 = obj59;
				object obj63 = obj60;
				// not recovered: Unmanaged memory load: [v425 @ X8_v71 ($KKTRCn[])+v259 @ X23_v6*8]
				_0024xnsUIJ((_0024KKTRCn)0, (string)_, (Color)obj57);
				array2 = this.m__0024FaUFyM;
			}
			obj46++;
			bool flag18 = array2 == null;
			object obj64 = !flag18;
			if (obj64 == null)
			{
				throw new NullReferenceException();
			}
		}
		goto IL_1177;
		IL_133a:
		string text11 = num.ToString();
		string text12 = (string)obj33;
		object obj65;
		string text13 = (string)obj65 + text11 + (string)obj33;
		_0024KKTRCn obj66 = this.m__0024NNUEIt;
		bool flag19 = this.m__0024NNUEIt == null;
		string text14 = text11;
		if (!flag19)
		{
			TextMeshPro textMeshPro5 = obj66._0024cldPwn;
			nint num9 = (nint)textMeshPro5;
			// not recovered: Indirect call: [v1245 @ X8_v85 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text15 = default;
			bool flag20 = text15 != text13;
			bool flag21 = !flag20;
			text12 = null;
			text14 = text13;
			if (!flag21)
			{
				_0024KKTRCn obj67 = this.m__0024NNUEIt;
				TextMeshPro textMeshPro6 = obj67._0024cldPwn;
				nint num10 = (nint)textMeshPro6;
				// not recovered: Unmanaged memory load: [v1244 @ X8_v87 (Il2CppClass<TMPro.TextMeshPro>)+538]
				text12 = (string)0;
				// not recovered: Indirect call: [v1244 @ X8_v87 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
				text14 = text13;
			}
		}
		float num11 = RemotePlayer._0024ZMneaX;
		float num12 = num11 * 1.1204035E+09f;
		// not recovered: Unmanaged memory load: [3CD4BB8]
		obj34 = 0;
		// not recovered: Method not found @3AE3D50
		double num13;
		float num15 = default;
		float num14;
		if (num12 < 0f)
		{
			if ((double)num12 == -0.5)
			{
				num13 = -1.0;
				num14 = num15;
				goto IL_139f;
			}
			num14 = num12 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num8 = -0.5;
		}
		else
		{
			if ((double)num12 == 0.5)
			{
				num13 = 1.0;
				num14 = num15;
				goto IL_139f;
			}
			num14 = num12 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num8 = 0.5;
		}
		goto IL_13e9;
		IL_139f:
		num8 = (double)num14 + num13;
		object obj68 = num14 & 1;
		bool flag22 = obj68 == null;
		object obj69 = !flag22;
		if (obj69 != null)
		{
			num14 = (float)num8;
		}
		goto IL_13e9;
		IL_07fe:
		// not recovered: Unmanaged memory load: [3CD4BE8]
		object obj70 = 0;
		goto IL_1240;
		IL_11b5:
		TextMeshPro textMeshPro7 = this.m__0024FtlVhh;
		nint num16 = (nint)textMeshPro7;
		// not recovered: Indirect call: [v415 @ X8_v16 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
		string text16 = default;
		bool flag23 = text16 != text;
		bool flag24 = !flag23;
		object obj71 = 0;
		if (!flag24)
		{
			TextMeshPro textMeshPro8 = this.m__0024FtlVhh;
			nint num17 = (nint)textMeshPro8;
			// not recovered: Unmanaged memory load: [v810 @ X8_v122 (Il2CppClass<TMPro.TextMeshPro>)+538]
			obj71 = 0;
			// not recovered: Indirect call: [v810 @ X8_v122 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CD4C10]
		object obj72 = 0;
		object obj73 = obj72;
		// not recovered: Unmanaged memory load: [v830 @ X8_v22+98]
		object obj74 = 0;
		UnityEngine.Object obj75 = (UnityEngine.Object)obj74;
		if ((bool)(UnityEngine.Object)obj74)
		{
			// not recovered: Unmanaged memory load: [v434 @ X20_v9 (UnityEngine.Object)+94]
			object obj76 = 0 & 0x80000000L;
			if (obj76 == null)
			{
				goto IL_07fe;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4C18]
		object obj77 = 0;
		object obj78 = obj77;
		// not recovered: Unmanaged memory load: [v867 @ X8_v107+98]
		object obj79 = 0;
		if ((bool)(UnityEngine.Object)obj79)
		{
			object obj80 = obj77;
			// not recovered: Unmanaged memory load: [v941 @ X8_v114+98]
			object obj81 = 0;
			object obj82 = obj81;
			// not recovered: Unmanaged memory load: [v427 @ X8_v116+70]
			object obj83 = 0 & 0x80000000L;
			bool flag25 = obj83 == null;
			object obj84 = !flag25;
			if (obj84 == null)
			{
				goto IL_07fe;
			}
		}
		// not recovered: Unmanaged memory load: [3CD4A30]
		obj70 = 0;
		goto IL_1240;
		IL_1177:
		throw new IndexOutOfRangeException();
		IL_1240:
		_0024KKTRCn obj85 = this.m__0024BlRDTe;
		if (this.m__0024BlRDTe != null)
		{
			TextMeshPro textMeshPro9 = obj85._0024cldPwn;
			nint num18 = (nint)textMeshPro9;
			// not recovered: Indirect call: [v245 @ X9_v31 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text17 = default;
			bool flag26 = text17 != (string)obj70;
			bool flag27 = !flag26;
			obj71 = 0;
			if (!flag27)
			{
				_0024KKTRCn obj86 = this.m__0024BlRDTe;
				TextMeshPro textMeshPro10 = obj86._0024cldPwn;
				nint num19 = (nint)textMeshPro10;
				// not recovered: Unmanaged memory load: [v927 @ X8_v100 (Il2CppClass<TMPro.TextMeshPro>)+538]
				obj71 = 0;
				// not recovered: Indirect call: [v927 @ X8_v100 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			}
		}
		bool _2 = WarNet._0024TuhcKq;
		_0024FaUFyM(this.m__0024peBNBl, _2);
		bool _3 = WarCorpse._0024RDPaOs;
		_0024FaUFyM(this.m__0024OhnQhd, _3);
		bool _4 = GunHints._0024ZMneaX;
		_0024FaUFyM(this.m__0024mKGxjV, _4);
		bool _5 = WristDisplay._0024ZMneaX;
		_0024FaUFyM(this.m__0024feKBUy, _5);
		bool _6 = _0024TuhcKq;
		_0024FaUFyM(this.m__0024FHtsAb, _6);
		_0024BxBxaT();
		// not recovered: Unmanaged memory load: [3CD4C20]
		object obj87 = 0;
		object obj88 = obj87;
		// not recovered: Unmanaged memory load: [v1093 @ X8_v32+98]
		object obj89 = 0;
		bool flag28 = (UnityEngine.Object)obj89;
		bool flag29 = !flag28;
		string text18 = null;
		if (!flag29)
		{
			object obj90 = obj87;
			// not recovered: Unmanaged memory load: [v1130 @ X8_v92+98]
			object obj91 = 0;
			string text19 = ((Loadout)obj91)._0024qpRVuG;
			// not recovered: Unmanaged memory load: [3CD4BE0]
			object obj92 = 0;
			string text20 = text19 + (string)obj92;
			// not recovered: Unmanaged memory load: [this @ X0 (GameMenu)+80]
			object obj62 = 0;
			// not recovered: Unmanaged memory load: [this @ X0 (GameMenu)+84]
			object obj63 = 0;
			_0024xnsUIJ(this.m__0024wsWBgR, text20, textColor);
			obj71 = 0;
			text18 = text20;
		}
		float num20 = Loudness._0024ZMneaX;
		float num21 = num20 * 1.1204035E+09f;
		// not recovered: Unmanaged memory load: [3CD4C00]
		obj65 = 0;
		// not recovered: Unmanaged memory load: [3CD4BC0]
		obj33 = 0;
		// not recovered: Method not found @3AE3D50
		double num22;
		double num24;
		float num23;
		if (num21 < 0f)
		{
			if ((double)num21 == -0.5)
			{
				num22 = -1.0;
				num23 = num15;
				goto IL_12f0;
			}
			num23 = num21 + -0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
			num24 = -0.5;
		}
		else
		{
			if ((double)num21 == 0.5)
			{
				num22 = 1.0;
				num23 = num15;
				goto IL_12f0;
			}
			num23 = num21 + 0.5f;
			// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
			num24 = 0.5;
		}
		goto IL_133a;
		IL_1193:
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj93 = 0;
		object obj94 = obj93;
		// not recovered: Unmanaged memory load: [v624 @ X0_v12+98]
		object obj95 = 0;
		UnityEngine.Object obj96 = (UnityEngine.Object)obj95;
		if ((bool)(UnityEngine.Object)obj95)
		{
			// not recovered: Unmanaged memory load: [3CD4B68]
			object obj97 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string[] array4 = default;
			object obj98 = array4 + 32;
			obj98 = text;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4B90]
			object obj99 = 0;
			object obj100 = array4 + 40;
			obj100 = obj99;
			// not recovered: Method not found @1833880
			string text21 = num.ToString();
			bool flag30 = array4.Length < 2;
			object obj101 = !flag30;
			object obj102 = array4.Length - 2;
			bool flag31 = obj102 == null;
			object obj103 = ~obj101;
			object obj104 = obj103 | flag31;
			if (obj104 == null)
			{
				object obj105 = array4 + 48;
				obj105 = text21;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4BA8]
				object obj106 = 0;
				object obj107 = array4 + 56;
				obj107 = obj106;
				// not recovered: Method not found @1833880
				string text22 = num.ToString();
				// not recovered: Unmanaged memory load: [v755 @ X21_v25-20]
				bool flag32 = (nint)0 < (nint)4;
				object obj108 = !flag32;
				// not recovered: Unmanaged memory load: [v755 @ X21_v25-20]
				object obj109 = -4;
				bool flag33 = obj109 == null;
				object obj110 = ~obj108;
				object obj111 = obj110 | flag33;
				if (obj111 == null)
				{
					object obj112 = array4 + 64;
					obj112 = text22;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v756 @ X21_v27-28]
					bool flag34 = (nint)0 < (nint)5;
					object obj113 = !flag34;
					// not recovered: Unmanaged memory load: [v756 @ X21_v27-28]
					object obj114 = -5;
					bool flag35 = obj114 == null;
					object obj115 = ~obj113;
					object obj116 = obj115 | flag35;
					if (obj116 == null)
					{
						// not recovered: Unmanaged memory load: [3CD4BF8]
						object obj117 = 0;
						object obj118 = array4 + 72;
						obj118 = obj117;
						// not recovered: Method not found @1833880
						string text23 = _0024CCyOOM._0024ZMneaX;
						bool flag36 = array4.Length < 6;
						object obj119 = !flag36;
						object obj120 = array4.Length - 6;
						bool flag37 = obj120 == null;
						object obj121 = ~obj119;
						object obj122 = obj121 | flag37;
						if (obj122 == null)
						{
							object obj123 = array4 + 80;
							obj123 = text23;
							// not recovered: Method not found @1833880
							string text24 = string.Concat(array4);
							// not recovered: Unmanaged memory load: [v331 @ X22_v4 (UnityEngine.Object)+130]
							num = 0;
							text = text24;
							goto IL_11b5;
						}
					}
				}
			}
			goto IL_1177;
		}
		goto IL_11b5;
		IL_12f0:
		num24 = (double)num23 + num22;
		object obj124 = num23 & 1;
		bool flag38 = obj124 == null;
		object obj125 = !flag38;
		if (obj125 != null)
		{
			num23 = (float)num24;
		}
		goto IL_133a;
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x1931664", Offset = "0x192D664", Length = "0x160")]
	private static void _0024xnsUIJ(_0024KKTRCn _1, string _2, Color _3)
	{
		if (_1 != null && (bool)_1._0024SdFBuA)
		{
			TextMeshPro textMeshPro = _1._0024SdFBuA;
			nint num = (nint)textMeshPro;
			// not recovered: Indirect call: [v181 @ X8_v8 (Il2CppClass<TMPro.TextMeshPro>)+520] (should have been resolved before IL gen)
			string text = default;
			bool flag = text != _2;
			bool flag2 = !flag;
			object obj = 0;
			if (!flag2)
			{
				TextMeshPro textMeshPro2 = _1._0024SdFBuA;
				nint num2 = (nint)textMeshPro2;
				// not recovered: Unmanaged memory load: [v203 @ X8_v13 (Il2CppClass<TMPro.TextMeshPro>)+538]
				obj = 0;
				// not recovered: Indirect call: [v203 @ X8_v13 (Il2CppClass<TMPro.TextMeshPro>)+530] (should have been resolved before IL gen)
			}
			TextMeshPro textMeshPro3 = _1._0024SdFBuA;
			nint num3 = (nint)textMeshPro3;
			// not recovered: Indirect call: [v204 @ X8_v10 (Il2CppClass<TMPro.TextMeshPro>)+290] (should have been resolved before IL gen)
			object obj3 = default;
			object obj2 = obj3 - obj3;
			object obj4 = _3 - _3;
			object obj6 = default;
			object obj5 = obj6 - obj6;
			object obj8 = default;
			object obj7 = obj8 - obj8;
			object obj9 = obj4 * obj4;
			object obj10 = obj2 * obj2;
			object obj11 = obj9 + obj10;
			object obj12 = obj5 * obj5;
			object obj13 = obj12 + obj11;
			object obj14 = obj7 * obj7;
			object obj15 = obj14 + obj13;
			// not recovered: Unmanaged memory load: [A1D78C]
			if ((nint)obj15 >= 0)
			{
				TextMeshPro textMeshPro4 = _1._0024SdFBuA;
				nint num4 = (nint)textMeshPro4;
				// not recovered: Unmanaged memory load: [v166 @ X8_v12 (Il2CppClass<TMPro.TextMeshPro>)+2A0]
				object obj16 = 0;
				// not recovered: Unmanaged memory load: [v166 @ X8_v12 (Il2CppClass<TMPro.TextMeshPro>)+2A8]
				object obj17 = 0;
				// not recovered: Indirect jump: v148 @ X2_v5 (should have been resolved before IL gen)
			}
		}
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x1931488", Offset = "0x192D488", Length = "0xE4")]
	private static void _0024FaUFyM(_0024KKTRCn _1, bool _2)
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		object obj2 = obj;
		string _3;
		object obj4;
		if (_2)
		{
			// not recovered: Unmanaged memory load: [3CD4C38]
			object obj3 = 0;
			_3 = (string)obj3;
			// not recovered: Unmanaged memory load: [v70 @ X0_v5+98]
			obj4 = (nint)0 + (nint)32;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4C40]
			object obj5 = 0;
			_3 = (string)obj5;
			// not recovered: Unmanaged memory load: [v70 @ X0_v5+98]
			obj4 = (nint)0 + (nint)64;
		}
		_0024xnsUIJ(_1, _3, (Color)obj4);
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x1930BD0", Offset = "0x192CBD0", Length = "0x208")]
	private void _0024feKBUy()
	{
		if (!_0024qToojY)
		{
			return;
		}
		Player player = _0024qToojY;
		Vector3 vector = GorillaBodyRig._0024MDzDwd(0, player.leftHandFollower);
		Vector3 vector2 = GorillaBodyRig._0024MDzDwd(1, player.rightHandFollower);
		List<System.__Canon> list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
		int num = 0;
		Vector3 vector3 = default;
		while (num < list._size)
		{
			System.__Canon _Canon = list[num];
			bool flag = player.leftHandFollower;
			int _;
			object obj2;
			if (flag && ((GameMenu)flag)._0024xTehTu((_0024KKTRCn)(object)_Canon, vector3))
			{
				bool flag2 = _Canon == null;
				object obj = !flag2;
				_ = 0;
				if (obj == null)
				{
					goto IL_02f4;
				}
			}
			else
			{
				bool flag3 = player.rightHandFollower;
				if (!flag3 || !((GameMenu)flag3)._0024xTehTu((_0024KKTRCn)(object)_Canon, vector3))
				{
					obj2 = 0;
					goto IL_0305;
				}
				_ = 1;
			}
			// not recovered: Unmanaged memory load: [v261 @ X0_v15 (System.__Canon)+50]
			bool flag4 = (nint)0 == 0;
			object obj3 = !flag4;
			float num2 = (float)vector3;
			if (obj3 == null)
			{
				num2 = Time.time;
				float num3 = num2;
				// not recovered: Unmanaged memory load: [v261 @ X0_v15 (System.__Canon)+54]
				if (!(num3 < 0f))
				{
					num2 = Time.time;
					if (!(num2 < _0024orpjct))
					{
						float time = Time.time;
						float num4 = time;
						// not recovered: Unmanaged memory load: [A1DC98]
						float num5 = num4 + 0f;
						float time2 = Time.time;
						float num6 = time2;
						// not recovered: Unmanaged memory load: [A1DAC0]
						float num7 = num6 + 0f;
						_0024orpjct = num7;
						int num8 = 1065353216;
						_0024owZwsy();
						num2 = hapticStrength;
						_0024pFCFvn(_, hapticStrength, hapticTime);
						// not recovered: Unmanaged memory load: [v261 @ X0_v15 (System.__Canon)+10]
						_0024FHtsAb((string)0);
					}
				}
			}
			obj2 = 1;
			goto IL_0305;
			IL_0305:
			num++;
			list = (List<System.__Canon>)(object)this.m__0024uFuNyi;
			bool flag5 = this.m__0024uFuNyi == null;
			object obj4 = !flag5;
			if (obj4 != null)
			{
				continue;
			}
			goto IL_02f4;
			IL_02f4:
			throw new NullReferenceException();
		}
	}

	[Token(Token = "0x6000055")]
	[Address(RVA = "0x1931944", Offset = "0x192D944", Length = "0x8C")]
	private bool _0024xTehTu(_0024KKTRCn _1, Vector3 _2)
	{
		if (_1 != null && (object)_1._0024uREfax != null)
		{
			Vector3 vector = _1._0024uREfax.InverseTransformPoint(_2);
			// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
			double num = (double)_1._0024AursQd * 0.5;
			double num2 = num;
			// not recovered: Unmanaged memory load: [A1E020]
			double num3 = num2 + 0.0;
			bool flag = _2 < (object)num3;
			object obj = !flag;
			double num4 = (double)_2 - num3;
			bool flag2 = num4 == 0.0;
			object obj2 = !flag2;
			object obj3 = obj & obj2;
			if (obj3 == null)
			{
				// not recovered: Not implemented instruction: "Instruction FABS not yet implemented."
				// not recovered: Unmanaged memory load: [_1 @ X1 (GameMenu+$KKTRCn)+4C]
				double num5 = 0.0 * 0.5;
				double num6 = num5;
				// not recovered: Unmanaged memory load: [A1E020]
				double num7 = num6 + 0.0;
				object obj4 = default;
				bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)num7);
				object obj5 = !flag3;
				double num8 = (double)obj4 - num7;
				bool flag4 = num8 == 0.0;
				object obj6 = ~obj5;
				object obj7 = obj6 | flag4;
				if (obj7 != null)
				{
					// not recovered: Unmanaged memory load: [A1DE44]
					object obj8 = default;
					bool flag5 = (nint)obj8 < 0;
					object obj9 = !flag5;
					// not recovered: Unmanaged memory load: [A1DE44]
					object obj10 = obj8 - 0;
					bool flag6 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag6;
					object obj13 = ~obj12;
					bool flag7;
					bool flag8;
					if (obj13 == null)
					{
						// not recovered: Unmanaged memory load: [A1D748]
						object obj14 = obj8 - 0;
						flag7 = (nint)obj14 < 0;
						// not recovered: Unmanaged memory load: [A1D748]
						object obj15 = obj8 ^ 0;
						object obj16 = obj8 ^ obj14;
						object obj17 = obj15 & obj16;
						flag8 = (nint)obj17 < 0;
					}
					else
					{
						flag8 = false;
						flag7 = true;
					}
					return flag7 == flag8;
				}
			}
			return false;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x1930DD8", Offset = "0x192CDD8", Length = "0x2A4")]
	private void _0024NNUEIt(_0024KKTRCn _1)
	{
		if (!_1._0024MDzDwd)
		{
			return;
		}
		_1._0024MDzDwd.GetPropertyBlock(this.m__0024wjLWwa);
		Color color = _0024olOWOt;
		int num = (int)(_1._0024pLzTZZ & 0x80000000L);
		bool flag = num == 0;
		object obj = !flag;
		Color color2 = _0024olOWOt;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD48A0]
			object obj2 = 0;
			Color color3 = Teams._0024puazkm(_1._0024pLzTZZ);
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v339 @ X0_v18+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v341 @ X8_v15+10]
			bool flag2 = (nint)0 != _1._0024pLzTZZ;
			color2 = _0024olOWOt;
			if (!flag2)
			{
				// not recovered: Not implemented instruction: "Instruction DUP not yet implemented."
				object obj5 = _0024olOWOt - _0024olOWOt;
				object obj7 = default;
				object obj6 = obj5 * obj7;
				Color color4 = _0024olOWOt + obj6;
				color2 = color4;
			}
			_1._0024zkHNHJ.GetPropertyBlock(this.m__0024wjLWwa);
			// not recovered: Unmanaged memory load: [v341 @ X8_v15+10]
			if ((nint)0 != _1._0024pLzTZZ)
			{
				object obj8 = color - _0024olOWOt;
				object obj9 = obj8 * 63;
				color = _0024olOWOt + obj9;
			}
			// not recovered: Unmanaged memory load: [3CD4C28]
			object obj10 = 0;
			this.m__0024wjLWwa.SetColor((string)obj10, color);
			_1._0024zkHNHJ.SetPropertyBlock(this.m__0024wjLWwa);
			_1._0024MDzDwd.GetPropertyBlock(this.m__0024wjLWwa);
		}
		// not recovered: Unmanaged memory load: [A1DC98]
		float num2 = 0f;
		if (!_1._0024yQqSYN)
		{
			num2 = 0f;
		}
		float num3 = _1._0024vUePtc - num2;
		bool flag3 = num3 < 0f;
		bool flag4 = num3 == 0f;
		object obj11 = _1._0024vUePtc ^ num2;
		object obj12 = _1._0024vUePtc ^ num3;
		object obj13 = obj11 & obj12;
		bool flag5 = (nint)obj13 < 0;
		bool flag6 = flag3 == flag5;
		object obj14 = !flag4;
		object obj15 = flag6 & obj14;
		object obj16 = ~obj15;
		if (obj16 == null)
		{
			num2 = _1._0024vUePtc;
		}
		if (num2 < 0f || (double)num2 > 1.0)
		{
		}
		// not recovered: Unmanaged memory load: [3CD4C28]
		object obj17 = 0;
		object obj18 = pressedColor - color2;
		object obj20 = default;
		object obj19 = obj18 * obj20;
		Color value = color2 + obj19;
		this.m__0024wjLWwa.SetColor((string)obj17, value);
		_1._0024MDzDwd.SetPropertyBlock(this.m__0024wjLWwa);
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x19319D0", Offset = "0x192D9D0", Length = "0xC70")]
	private void _0024FHtsAb(string _1)
	{
		if (_1 == null)
		{
			return;
		}
		float num4;
		double num5;
		float _3;
		double num12;
		float num13;
		float _5;
		if (_1._stringLength > 5)
		{
			object obj15;
			float num8;
			double num9;
			if (_1._stringLength <= 7)
			{
				if (_1._stringLength != 6)
				{
					if (_1._stringLength != 7)
					{
						return;
					}
					char c = _1[0];
					int num = c & 0xFFFF;
					if (num > 81)
					{
						if (num == 82)
						{
							// not recovered: Unmanaged memory load: [3CD4A60]
							object obj = 0;
							if (_1 == (string)obj)
							{
								bool flag = _0024wgvPVN(null);
							}
							return;
						}
						if (num != 83)
						{
							if (num == 86)
							{
								// not recovered: Unmanaged memory load: [3CD4C70]
								object obj2 = 0;
								if (_1 == (string)obj2)
								{
									float num2 = RemotePlayer._0024ZMneaX;
									float num3 = num2 * 4f;
									// not recovered: Method not found @15D4870
									num4 = num3 * 0.25f;
									num5 = 0.25;
									goto IL_0fa1;
								}
								return;
							}
							return;
						}
						// not recovered: Unmanaged memory load: [3CD49C0]
						object obj3 = 0;
						if (!(_1 == (string)obj3))
						{
							return;
						}
						bool flag2 = _0024TuhcKq;
						object obj4 = !flag2;
						bool _2 = (byte)(1 & obj4) != 0;
						_0024TuhcKq = _2;
					}
					else
					{
						if (num != 68)
						{
							if (num == 71)
							{
								// not recovered: Unmanaged memory load: [3CD4CA0]
								object obj5 = 0;
								if (_1 == (string)obj5)
								{
									_3 = 1f;
									goto IL_1116;
								}
								return;
							}
							return;
						}
						// not recovered: Unmanaged memory load: [3CD49E0]
						object obj6 = 0;
						if (!(_1 == (string)obj6))
						{
							return;
						}
						bool flag3 = WarNet._0024TuhcKq;
						object obj7 = !flag3;
						bool _4 = (byte)(1 & obj7) != 0;
						WarNet._0024TuhcKq = _4;
					}
					goto IL_0e5d;
				}
				char c2 = _1[0];
				switch (c2 & 0xFFFF)
				{
				case 82:
				{
					// not recovered: Unmanaged memory load: [3CD49D8]
					object obj8 = 0;
					if (_1 == (string)obj8)
					{
						// not recovered: Unmanaged memory load: [3CD4CB0]
						object obj9 = 0;
						object obj10 = obj9;
						// not recovered: Unmanaged memory load: [v864 @ X9_v10+98]
						object obj11 = 0;
						if ((bool)(UnityEngine.Object)obj11)
						{
							object obj12 = obj9;
							// not recovered: Unmanaged memory load: [v1241 @ X8_v145+98]
							object obj13 = 0;
							((ClassCreator)obj13)._0024ymEqkV();
						}
						_0024CRbjrX._0024WLLwtk();
					}
					return;
				}
				case 71:
					break;
				default:
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4C98]
				object obj14 = 0;
				if (!(_1 == (string)obj14))
				{
					return;
				}
				float num6 = Loudness._0024ZMneaX;
				// not recovered: Unmanaged memory load: [A1DDC8]
				obj15 = 0;
				float num7 = num6;
				// not recovered: Unmanaged memory load: [A1DDC8]
				num8 = num7 / 0f;
				// not recovered: Method not found @15D4870
				num9 = 1.0;
			}
			else
			{
				if (_1._stringLength != 8)
				{
					if (_1._stringLength != 9)
					{
						return;
					}
					// not recovered: Unmanaged memory load: [3CD4CA8]
					object obj16 = 0;
					if (!(_1 == (string)obj16))
					{
						return;
					}
					float num10 = RemotePlayer._0024ZMneaX;
					float num11 = num10 * 4f;
					// not recovered: Method not found @3AE3D50
					float num14 = default;
					if (num11 < 0f)
					{
						if ((double)num11 == -0.5)
						{
							num12 = -1.0;
							num13 = num14;
							goto IL_0fb5;
						}
						num13 = num11 + -0.5f;
						// not recovered: Not implemented instruction: "Instruction FRINTP not yet implemented."
					}
					else
					{
						if ((double)num11 == 0.5)
						{
							num12 = 1.0;
							num13 = num14;
							goto IL_0fb5;
						}
						num13 = num11 + 0.5f;
						// not recovered: Not implemented instruction: "Instruction FRINTM not yet implemented."
					}
					goto IL_1179;
				}
				char c3 = _1[0];
				int num15 = c3 & 0xFFFF;
				if (num15 != 71)
				{
					switch (num15)
					{
					case 86:
						break;
					case 84:
					{
						// not recovered: Unmanaged memory load: [3CD49F0]
						object obj17 = 0;
						if (_1 == (string)obj17)
						{
							_0024OhKjTr();
						}
						return;
					}
					default:
						return;
					}
					// not recovered: Unmanaged memory load: [3CD4C78]
					object obj18 = 0;
					if (_1 == (string)obj18)
					{
						_5 = 1f;
						goto IL_1044;
					}
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4C88]
				object obj19 = 0;
				if (!(_1 == (string)obj19))
				{
					return;
				}
				float num16 = Loudness._0024ZMneaX;
				// not recovered: Unmanaged memory load: [A1DDC8]
				obj15 = 0;
				float num17 = num16;
				// not recovered: Unmanaged memory load: [A1DDC8]
				num8 = num17 / 0f;
				// not recovered: Method not found @15D4870
				num9 = -1.0;
			}
			float num18 = num8 + (float)num9;
			_3 = num18 * (float)obj15;
			goto IL_1116;
		}
		if (_1._stringLength != 3)
		{
			if (_1._stringLength != 4)
			{
				if (_1._stringLength != 5)
				{
					return;
				}
				char c4 = _1[0];
				int num19 = c4 & 0xFFFF;
				bool flag4 = num19 < 72;
				object obj20 = !flag4;
				object obj21 = num19 - 72;
				bool flag5 = obj21 == null;
				object obj22 = !flag5;
				object obj23 = obj20 & obj22;
				if (obj23 != null)
				{
					switch (num19)
					{
					case 84:
					{
						// not recovered: Unmanaged memory load: [3CD4C80]
						object obj28 = 0;
						int _6;
						if (_1 == (string)obj28)
						{
							_6 = 0;
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CD4C90]
							object obj29 = 0;
							if (!(_1 == (string)obj29))
							{
								break;
							}
							_6 = 1;
						}
						_0024cJOrwm(_6);
						break;
					}
					case 76:
					{
						// not recovered: Unmanaged memory load: [3CD4A18]
						object obj24 = 0;
						if (_1 == (string)obj24)
						{
							// not recovered: Unmanaged memory load: [3CD4C08]
							object obj25 = 0;
							object obj26 = obj25;
							// not recovered: Unmanaged memory load: [v996 @ X8_v62+98]
							object obj27 = 0;
							if ((bool)(UnityEngine.Object)obj27 && ((RoomManager)obj27)._0024WGppCI)
							{
								((RoomManager)obj27)._0024Jflghp();
							}
						}
						break;
					}
					}
					return;
				}
				switch (num19)
				{
				case 72:
					break;
				case 67:
				{
					// not recovered: Unmanaged memory load: [3CD49E8]
					object obj30 = 0;
					if (_1 == (string)obj30)
					{
						// not recovered: Unmanaged memory load: [3F8F172]
						if ((nint)0 != 0)
						{
							_ = 0;
							_0024owZwsy();
						}
						return;
					}
					// not recovered: Unmanaged memory load: [3CD4A58]
					object obj31 = 0;
					if (_1 == (string)obj31)
					{
						// not recovered: Unmanaged memory load: [3CD4CB8]
						object obj32 = 0;
						object obj33 = obj32;
						// not recovered: Unmanaged memory load: [v1208 @ X9_v8+98]
						object obj34 = 0;
						if ((bool)(UnityEngine.Object)obj34)
						{
							object obj35 = obj32;
							// not recovered: Unmanaged memory load: [v1307 @ X8_v92+98]
							object obj36 = 0;
							((_0024CRbjrX)obj36)._0024jXDZjq();
						}
						// not recovered: Unmanaged memory load: [3CD4CB0]
						object obj37 = 0;
						object obj38 = obj37;
						// not recovered: Unmanaged memory load: [v1315 @ X8_v82+98]
						object obj39 = 0;
						if ((bool)(UnityEngine.Object)obj39)
						{
							object obj40 = obj37;
							// not recovered: Unmanaged memory load: [v1343 @ X8_v86+98]
							object obj41 = 0;
							((ClassCreator)obj41)._0024QmioTd();
						}
					}
					return;
				}
				default:
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4A40]
				object obj42 = 0;
				if (!(_1 == (string)obj42))
				{
					return;
				}
				bool flag6 = GunHints._0024ZMneaX;
				object obj43 = !flag6;
				bool _7 = (byte)(1 & obj43) != 0;
				GunHints._0024ZMneaX = _7;
			}
			else
			{
				char c5 = _1[0];
				switch (c5 & 0xFFFF)
				{
				case 86:
				{
					// not recovered: Unmanaged memory load: [3CD49B8]
					object obj44 = 0;
					if (_1 == (string)obj44)
					{
						// not recovered: Unmanaged memory load: [3CD4C10]
						object obj45 = 0;
						object obj46 = obj45;
						// not recovered: Unmanaged memory load: [v912 @ X9_v3+98]
						object obj47 = 0;
						if ((bool)(UnityEngine.Object)obj47)
						{
							object obj48 = obj45;
							// not recovered: Unmanaged memory load: [v1259 @ X8_v51+98]
							object obj49 = 0;
							((VestArmor)obj49)._0024gDQmLH();
						}
						// not recovered: Unmanaged memory load: [3CD4C18]
						object obj50 = 0;
						object obj51 = obj50;
						// not recovered: Unmanaged memory load: [v1267 @ X8_v41+98]
						object obj52 = 0;
						if ((bool)(UnityEngine.Object)obj52)
						{
							object obj53 = obj50;
							// not recovered: Unmanaged memory load: [v1323 @ X8_v45+98]
							object obj54 = 0;
							((Helmets)obj54)._0024qaekZp();
						}
					}
					return;
				}
				case 71:
					break;
				default:
					return;
				}
				// not recovered: Unmanaged memory load: [3CD4A38]
				object obj55 = 0;
				if (!(_1 == (string)obj55))
				{
					return;
				}
				bool flag7 = WarCorpse._0024RDPaOs;
				object obj56 = !flag7;
				bool _8 = (byte)(1 & obj56) != 0;
				WarCorpse._0024RDPaOs = _8;
			}
		}
		else
		{
			char c6 = _1[0];
			switch (c6 & 0xFFFF)
			{
			case 77:
			{
				// not recovered: Unmanaged memory load: [3CD4A80]
				object obj57 = 0;
				if (_1 == (string)obj57)
				{
					if (MatchFlow._0024rBVOZE)
					{
						bool _9 = !this.m__0024DpbNTp;
						_0024QsnExt(_9);
						return;
					}
					// not recovered: Unmanaged memory load: [3CD4C60]
					object obj58 = 0;
					object obj59 = default;
					Action<bool> _10 = new Action<bool>(this, (IntPtr)obj59);
					// not recovered: Unmanaged memory load: [3CD4C68]
					obj59 = 0;
					MatchFlow._0024gLLaQY(_10);
				}
				return;
			}
			case 72:
				break;
			default:
				return;
			}
			// not recovered: Unmanaged memory load: [3CD4A20]
			object obj60 = 0;
			if (!(_1 == (string)obj60))
			{
				return;
			}
			bool flag8 = WristDisplay._0024ZMneaX;
			object obj61 = !flag8;
			bool _11 = (byte)(1 & obj61) != 0;
			WristDisplay._0024ZMneaX = _11;
		}
		goto IL_0e5d;
		IL_1044:
		RemotePlayer._0024ZMneaX = _5;
		goto IL_0e5d;
		IL_0fa1:
		_5 = num4 + (float)num5;
		goto IL_1044;
		IL_1116:
		Loudness._0024ZMneaX = _3;
		goto IL_0e5d;
		IL_1179:
		num4 = num13 * 0.25f;
		num5 = -0.25;
		goto IL_0fa1;
		IL_0fb5:
		double num20 = (double)num13 + num12;
		object obj62 = num13 & 1;
		bool flag9 = obj62 == null;
		object obj63 = !flag9;
		if (obj63 != null)
		{
			num13 = (float)num20;
		}
		goto IL_1179;
		IL_0e5d:
		_0024mKGxjV();
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x192C4E4", Offset = "0x19284E4", Length = "0x8")]
	public bool _0024aRFPnJ()
	{
		return TrainingGrounds._0024TuhcKq;
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x1932960", Offset = "0x192E960", Length = "0x1AC")]
	private void _0024OhKjTr()
	{
		if (!_0024qToojY)
		{
			return;
		}
		bool flag = TeleportFade._0024ZMneaX;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj2 = 0;
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v62 @ X0_v13+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v122 @ X8_v9+10]
		object obj5 = 0 & 0x80000000L;
		bool flag3 = obj5 == null;
		object obj6 = !flag3;
		if (obj6 != null)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD48B0]
		object obj7 = 0;
		object obj8 = obj7;
		// not recovered: Unmanaged memory load: [v146 @ X0_v18+98]
		object obj9 = 0;
		if ((bool)(UnityEngine.Object)obj9)
		{
			object obj10 = obj7;
			// not recovered: Unmanaged memory load: [v61 @ X0_v27+98]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v93 @ X8_v22+E0]
			if ((nint)0 != 0)
			{
				return;
			}
		}
		if (~(this.m__0024pFCFvn ? 1u : 0u) == 0)
		{
			this.m__0024pFCFvn = false;
			_0024owZwsy();
		}
		TrainingGrounds._0024fBMzoD();
	}

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x1932640", Offset = "0x192E640", Length = "0x8")]
	private void _0024RwnLrt()
	{
		bool flag = _0024wgvPVN(null);
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x1932B0C", Offset = "0x192EB0C", Length = "0x23C")]
	public bool _0024wgvPVN(Action _1)
	{
		// not recovered: Unmanaged memory load: [3CD4CD0]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 32;
			obj4 = _1;
			// not recovered: Method not found @1833880
			if ((bool)_0024qToojY)
			{
				bool flag = TeleportFade._0024ZMneaX;
				bool flag2 = !flag;
				object obj5 = !flag2;
				if (obj5 == null && (bool)fadeMaterial)
				{
					// not recovered: Unmanaged memory load: [3CD48B0]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v182 @ X0_v27+98]
					object obj8 = 0;
					if ((bool)(UnityEngine.Object)obj8)
					{
						object obj9 = obj6;
						// not recovered: Unmanaged memory load: [v65 @ X0_v45+98]
						object obj10 = 0;
						object obj11 = obj10;
						if (obj10 == null)
						{
							goto IL_0217;
						}
						// not recovered: Unmanaged memory load: [v69 @ X8_v23+E0]
						if ((nint)0 != 0)
						{
							goto IL_0129;
						}
					}
					if (~(this.m__0024pFCFvn ? 1u : 0u) == 0)
					{
						this.m__0024pFCFvn = false;
						_0024owZwsy();
					}
					object obj12 = obj2 + 24;
					obj12 = _0024qToojY;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj13 = 0;
					object obj14 = default;
					Action _2 = new Action(obj2, (IntPtr)obj14);
					// not recovered: Unmanaged memory load: [3CD4CD8]
					obj14 = 0;
					Material _3 = fadeMaterial;
					// not recovered: Unmanaged memory load: [A1DF3C]
					nint num = 0;
					// not recovered: Unmanaged memory load: [A1DE08]
					nint num2 = 0;
					// not recovered: Unmanaged memory load: [A1D960]
					IEnumerator routine = TeleportFade._0024XAUKMp(_3, num, num2, 0f, _2);
					Coroutine coroutine = StartCoroutine(routine);
					return true;
				}
			}
			goto IL_0129;
		}
		goto IL_0217;
		IL_0129:
		return false;
		IL_0217:
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x1932648", Offset = "0x192E648", Length = "0x318")]
	private void _0024cJOrwm(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD4CC0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CD48A0]
		object obj3 = 0;
		object obj4 = obj2 + 32;
		obj4 = this;
		// not recovered: Method not found @1833880
		object obj5 = obj3;
		// not recovered: Unmanaged memory load: [v208 @ X0_v13+98]
		object obj6 = 0;
		object obj7 = obj2 + 16;
		obj7 = obj6;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v213 @ X22_v5+8]
		if (TeamBalance._0024mlgUtU(0))
		{
			_0024mKGxjV();
		}
		else
		{
			if (!(UnityEngine.Object)obj7 || !_0024qToojY)
			{
				return;
			}
			object obj8 = obj3;
			// not recovered: Unmanaged memory load: [v243 @ X0_v31+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v272 @ X8_v17+10]
			object obj10 = 0 & 0x80000000L;
			bool flag = obj10 == null;
			object obj11 = !flag;
			if (obj11 != null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [v243 @ X0_v31+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v288 @ X8_v22+10]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v45 @ X0_v3 (System.Object)+18]
			if (num == 0)
			{
				return;
			}
			bool flag2 = TeleportFade._0024ZMneaX;
			bool flag3 = !flag2;
			object obj13 = !flag3;
			if (obj13 != null || !fadeMaterial)
			{
				return;
			}
			// not recovered: Method not found @1939EC8
			UnityEngine.Object obj14 = default;
			if ((bool)obj14)
			{
				// not recovered: Method not found @1939EC8
				// not recovered: Unmanaged memory load: [v96 @ X0_v54+E0]
				if ((nint)0 != 0)
				{
					return;
				}
			}
			if (~(this.m__0024pFCFvn ? 1u : 0u) == 0)
			{
				this.m__0024pFCFvn = false;
				_0024owZwsy();
			}
			object obj15 = obj2 + 40;
			obj15 = _0024qToojY;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD4898]
			object obj16 = 0;
			object obj17 = default;
			Action _2 = new Action(obj2, (IntPtr)obj17);
			// not recovered: Unmanaged memory load: [3CD4CC8]
			obj17 = 0;
			Material _3 = fadeMaterial;
			// not recovered: Unmanaged memory load: [A1DF3C]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [A1DE08]
			nint num3 = 0;
			// not recovered: Unmanaged memory load: [A1D960]
			IEnumerator routine = TeleportFade._0024XAUKMp(_3, num2, num3, 0f, _2);
			Coroutine coroutine = StartCoroutine(routine);
		}
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x1932D58", Offset = "0x192ED58", Length = "0x94")]
	public void _0024wjLWwa(GorillaBodyRig _1)
	{
		object obj = this + 344;
		this.m__0024BxBxaT = _1;
		// not recovered: Method not found @1833880
		if ((bool)this.m__0024BxBxaT)
		{
			GorillaBodyRig gorillaBodyRig = this.m__0024BxBxaT;
			gorillaBodyRig.micMuted = this.m__0024DpbNTp;
		}
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x192EB08", Offset = "0x192AB08", Length = "0xCC")]
	private void _0024QsnExt(bool _1)
	{
		this.m__0024DpbNTp = _1;
		if ((bool)this.m__0024QsnExt)
		{
			VoiceCapture voiceCapture = this.m__0024QsnExt;
			voiceCapture.muted = _1;
		}
		if ((bool)this.m__0024BxBxaT)
		{
			GorillaBodyRig gorillaBodyRig = this.m__0024BxBxaT;
			gorillaBodyRig.micMuted = _1;
		}
		// not recovered: Unmanaged memory load: [3CD4AB0]
		object key = 0;
		PlayerPrefs.SetInt((string)key, _1 ? 1 : 0);
		_0024BxBxaT();
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x193156C", Offset = "0x192D56C", Length = "0xF8")]
	private void _0024BxBxaT()
	{
		if (this.m__0024FoziOE != null)
		{
			if (MatchFlow._0024rBVOZE)
			{
				bool _ = !this.m__0024DpbNTp;
				_0024FaUFyM(this.m__0024FoziOE, _);
				return;
			}
			// not recovered: Unmanaged memory load: [3CD48F8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v128 @ X0_v7+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD4C50]
			object _2 = 0;
			_0024KKTRCn _3 = this.m__0024FoziOE;
			// not recovered: Unmanaged memory load: [v104 @ X8_v8+40]
			_0024xnsUIJ(_3, (string)_2, (Color)0);
		}
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x1932DEC", Offset = "0x192EDEC", Length = "0x44")]
	public void _0024feWpsO()
	{
		if (~(this.m__0024pFCFvn ? 1u : 0u) != 0)
		{
			float time = Time.time;
			float num = time + hintTime;
			this._0024JlyRwA = num;
			// not recovered: Unmanaged memory load: [A1DAC0]
			nint num2 = 0;
			// not recovered: Unmanaged memory load: [A1DCDC]
			((GameMenu)null)._0024pFCFvn(0, (float)num2, 0f);
		}
	}

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x193107C", Offset = "0x192D07C", Length = "0x2D0")]
	private void _0024uAfMrB()
	{
		bool flag = (byte)(~(this.m__0024pFCFvn ? 1u : 0u)) != 0;
		object obj = !flag;
		float time = default;
		bool flag3;
		if (obj == null)
		{
			time = Time.time;
			if (time < this._0024JlyRwA && (bool)_0024qToojY)
			{
				Player player = _0024qToojY;
				bool flag2 = player.leftHandFollower;
				flag3 = flag2;
				goto IL_009c;
			}
		}
		flag3 = false;
		goto IL_009c;
		IL_009c:
		GameObject gameObject = this.m__0024vTmiFV.gameObject;
		bool activeSelf = gameObject.activeSelf;
		if (flag3 != activeSelf)
		{
			GameObject gameObject2 = this.m__0024vTmiFV.gameObject;
			gameObject2.SetActive(flag3);
		}
		if (flag3)
		{
			Player player2 = _0024qToojY;
			Vector3 position = player2.leftHandFollower.position;
			// not recovered: Unmanaged memory load: [this @ X0 (GameMenu)+68]
			object obj3 = default;
			object obj2 = obj3 + 0;
			float num = time + (float)hintOffset;
			Vector3 position2 = this.m__0024SYzvHB.position;
			float num2 = num - time;
			object obj4 = obj2 - obj3;
			float num3 = num2 * num2;
			object obj5 = obj4 * obj4;
			float num4 = num3 + (float)obj5;
			// not recovered: Unmanaged memory load: [A1DF14]
			bool flag4 = !(num4 < 0f);
			object obj6 = 0;
			Vector3 euler = default;
			if (!flag4)
			{
				Vector3 eulerAngles = this.m__0024SYzvHB.eulerAngles;
				// not recovered: Unmanaged memory load: [A1DF14]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [A1DFD0]
				Quaternion quaternion = (Quaternion)(num5 * 0);
				Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(in euler);
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj7 = 0;
				object obj8 = obj7;
				// not recovered: Unmanaged memory load: [v389 @ X8_v29+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v372 @ X8_v30+48]
				Vector3 vector = quaternion * (Vector3)0;
				// not recovered: Unmanaged memory load: [A1DF14]
				obj6 = 0;
				obj4 = obj3;
				num2 = (float)quaternion;
			}
			this.m__0024vTmiFV.position = (Vector3)num;
			float num6 = num2 * num2;
			object obj10 = obj6 * obj6;
			float num7 = num6 + (float)obj10;
			object obj11 = obj4 * obj4;
			float num8 = num7 + (float)obj11;
			// not recovered: Not implemented instruction: "Instruction FSQRT not yet implemented."
			// not recovered: Unmanaged memory load: [A1DF8C]
			Quaternion rotation;
			if (num8 > 0f)
			{
				float num9 = (float)obj4 / num8;
				rotation = (Quaternion)num9;
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD4870]
				object obj12 = 0;
				object obj13 = obj12;
				// not recovered: Unmanaged memory load: [v423 @ X8_v19+98]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v424 @ X8_v20+8]
				rotation = (Quaternion)0;
			}
			Vector3 upwards = default;
			Quaternion quaternion3 = Quaternion.Internal_LookRotation(in euler, in upwards);
			this.m__0024vTmiFV.rotation = rotation;
		}
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x1932E30", Offset = "0x192EE30", Length = "0x10C")]
	public static void _0024DpbNTp()
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X0_v6+98]
		object obj3 = 0;
		if ((bool)(UnityEngine.Object)obj3)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v112 @ X0_v12+98]
			object obj5 = 0;
			((GameMenu)obj5)._0024owZwsy();
		}
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x193134C", Offset = "0x192D34C", Length = "0xD8")]
	private void _0024owZwsy()
	{
		bool flag = this.m__0024cJOrwm;
		bool flag2 = !flag;
		object obj = !flag2;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD4C30]
			object obj2 = 0;
			// not recovered: Method not found @1F3A69C
			UnityEngine.Object obj3 = default;
			if ((bool)obj3)
			{
				object obj4 = this + 312;
				// not recovered: Unmanaged memory load: [v57 @ X0_v13 (UnityEngine.Object)+60]
				this.m__0024cJOrwm = (AudioClip)0;
				// not recovered: Method not found @1833880
			}
		}
		if ((bool)this.m__0024cJOrwm)
		{
			this.m__0024wgvPVN.PlayOneShot(this.m__0024cJOrwm, clickVolume);
		}
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x1931424", Offset = "0x192D424", Length = "0x64")]
	private void _0024pFCFvn(int _1, float _2, float _3)
	{
		bool flag = _1 == 0;
		object obj = !flag;
		object obj2 = ~obj;
		XRNode node = ((obj2 != null) ? XRNode.LeftHand : XRNode.RightHand);
		InputDevice deviceAtXRNode = InputDevices.GetDeviceAtXRNode(node);
		InputDevice inputDevice = default;
		if (inputDevice.isValid)
		{
			bool flag2 = inputDevice.SendHapticImpulse(0u, _2, _3);
		}
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x1932F3C", Offset = "0x192EF3C", Length = "0x100")]
	public GameMenu()
	{
		// not recovered: Unmanaged memory load: [3CD4CE0]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4CF0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [A20DA0]
		distance = 0f;
		// not recovered: Unmanaged memory load: [A21860]
		hintOffset = (Vector3)0;
		// not recovered: Unmanaged memory load: [A20320]
		hapticStrength = 0f;
		// not recovered: Unmanaged memory load: [A21630]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1EE40]
		_ = 0;
		// not recovered: Unmanaged memory load: [A1D558]
		_ = 0;
		List<System.__Canon> list = new List<System.__Canon>();
		object obj3 = this + 168;
		obj3 = list;
		// not recovered: Method not found @1833880
		// not recovered: Unknown call target operand: "SzArrayNew"
		_0024KKTRCn[] array = default;
		this.m__0024FaUFyM = array;
		object obj4 = this + 264;
		// not recovered: Method not found @1833880
		this._0024JlyRwA = -1f;
		base._002Ector();
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x193303C", Offset = "0x192F03C", Length = "0xE4")]
	static GameMenu()
	{
		// not recovered: Unmanaged memory load: [3CD48F8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD4CF8]
		object obj2 = 0;
		object obj3 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [A1EBD0]
		_ = 0;
		Dictionary<Vector2, System.__Canon> dictionary = new Dictionary<Vector2, System.__Canon>();
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+98]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [v57 @ X8_v5+98]
		object obj7 = (nint)0 + (nint)24;
		// not recovered: Method not found @1833880
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [A20FC0]
		_ = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj10 = 0;
		// not recovered: Unmanaged memory load: [A21640]
		_ = 0;
		// not recovered: Unmanaged memory load: [v63 @ X8_v7+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [A1F1D0]
		_ = 0;
	}
}
