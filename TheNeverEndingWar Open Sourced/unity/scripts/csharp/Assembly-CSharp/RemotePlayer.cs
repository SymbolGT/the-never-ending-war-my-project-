using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x20000BC")]
public class RemotePlayer : MonoBehaviour
{
	[Token(Token = "0x20000BD")]
	private struct _0024NZapJI
	{
		[Token(Token = "0x40006DC")]
		[FieldOffset(Offset = "0x0")]
		public float _0024DmrRaM;

		[Token(Token = "0x40006DD")]
		[FieldOffset(Offset = "0x4")]
		public Vector3 _0024ZGHSUh;

		[Token(Token = "0x40006DE")]
		[FieldOffset(Offset = "0x10")]
		public Quaternion _0024rXaUgL;

		[Token(Token = "0x40006DF")]
		[FieldOffset(Offset = "0x20")]
		public Vector3 _0024GfDVMU;

		[Token(Token = "0x40006E0")]
		[FieldOffset(Offset = "0x2C")]
		public Vector3 _0024cXcAKT;

		[Token(Token = "0x40006E1")]
		[FieldOffset(Offset = "0x38")]
		public Quaternion _0024xHDuUM;

		[Token(Token = "0x40006E2")]
		[FieldOffset(Offset = "0x48")]
		public Quaternion _0024XOtNck;

		[Token(Token = "0x40006E3")]
		[FieldOffset(Offset = "0x58")]
		public float _0024wWZBCl;

		[Token(Token = "0x40006E4")]
		[FieldOffset(Offset = "0x5C")]
		public float _0024BJQTgK;

		[Token(Token = "0x40006E5")]
		[FieldOffset(Offset = "0x60")]
		public float _0024SxCbfA;

		[Token(Token = "0x40006E6")]
		[FieldOffset(Offset = "0x64")]
		public float _0024IzKbbz;

		[Token(Token = "0x40006E7")]
		[FieldOffset(Offset = "0x68")]
		public float _0024claHJu;

		[Token(Token = "0x40006E8")]
		[FieldOffset(Offset = "0x6C")]
		public byte _0024EtIUmn;
	}

	[Token(Token = "0x400069F")]
	[FieldOffset(Offset = "0x20")]
	public string Id;

	[Token(Token = "0x40006A0")]
	[FieldOffset(Offset = "0x28")]
	public string DisplayName;

	[Range(0f, 2f)]
	[Token(Token = "0x40006A1")]
	[FieldOffset(Offset = "0x30")]
	public float Volume;

	[Token(Token = "0x40006A2")]
	public const string _0024ZdolJX = "war_voicevol";

	[Token(Token = "0x40006A3")]
	private static float _0024FDBRfc;

	[Token(Token = "0x40006A4")]
	[FieldOffset(Offset = "0x38")]
	public Transform head;

	[Token(Token = "0x40006A5")]
	[FieldOffset(Offset = "0x40")]
	public Transform leftHand;

	[Token(Token = "0x40006A6")]
	[FieldOffset(Offset = "0x48")]
	public Transform rightHand;

	[Token(Token = "0x40006A7")]
	[FieldOffset(Offset = "0x50")]
	public Transform leftController;

	[Token(Token = "0x40006A8")]
	[FieldOffset(Offset = "0x58")]
	public Transform rightController;

	[Token(Token = "0x40006A9")]
	[FieldOffset(Offset = "0x60")]
	public GorillaBodyRig rig;

	[Token(Token = "0x40006AA")]
	[FieldOffset(Offset = "0x68")]
	public float minVoiceDistance;

	[Token(Token = "0x40006AB")]
	[FieldOffset(Offset = "0x6C")]
	public float maxVoiceDistance;

	[Token(Token = "0x40006AC")]
	[FieldOffset(Offset = "0x70")]
	public float voiceBoost;

	[Token(Token = "0x40006AD")]
	[FieldOffset(Offset = "0x74")]
	public float reverbSpeed;

	[Token(Token = "0x40006AE")]
	[FieldOffset(Offset = "0x78")]
	private readonly List<_0024NZapJI> _0024XBpzPW;

	[Token(Token = "0x40006AF")]
	[FieldOffset(Offset = "0x80")]
	private ushort _0024bFTHOB;

	[Token(Token = "0x40006B0")]
	[FieldOffset(Offset = "0x84")]
	private float _0024yQnsSt;

	[Token(Token = "0x40006B1")]
	[FieldOffset(Offset = "0x88")]
	private float _0024MrddMZ;

	[Token(Token = "0x40006B2")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024MkCfmv;

	[Token(Token = "0x40006B3")]
	[FieldOffset(Offset = "0x90")]
	private float _0024jUGtVo;

	[Token(Token = "0x40006B4")]
	[FieldOffset(Offset = "0x94")]
	private float _0024ticQTo;

	[Token(Token = "0x40006B5")]
	[FieldOffset(Offset = "0x98")]
	private float _0024JrBgCo;

	[Token(Token = "0x40006B6")]
	[FieldOffset(Offset = "0x9C")]
	private bool _0024QnkwQS;

	[Token(Token = "0x40006B7")]
	[FieldOffset(Offset = "0xA0")]
	private Vector3 _0024ZQMdPg;

	[Token(Token = "0x40006B8")]
	[FieldOffset(Offset = "0xAC")]
	private Vector3 _0024cOKDlY;

	[Token(Token = "0x40006B9")]
	[FieldOffset(Offset = "0xB8")]
	private bool _0024wvutya;

	[Token(Token = "0x40006BA")]
	[FieldOffset(Offset = "0xC0")]
	private AudioSource _0024PbQjsq;

	[CompilerGenerated]
	[Token(Token = "0x40006BB")]
	[FieldOffset(Offset = "0xC8")]
	private float _0024uvolEK;

	[CompilerGenerated]
	[Token(Token = "0x40006BC")]
	[FieldOffset(Offset = "0xCC")]
	private bool _0024DVzPGb;

	[Token(Token = "0x40006BD")]
	[FieldOffset(Offset = "0xD0")]
	private AudioReverbFilter _0024QdOnAW;

	[Token(Token = "0x40006BE")]
	[FieldOffset(Offset = "0xD8")]
	private float _0024wYEiea;

	[Token(Token = "0x40006BF")]
	[FieldOffset(Offset = "0xE0")]
	private readonly float[] _0024CVXoJB;

	[Token(Token = "0x40006C0")]
	[FieldOffset(Offset = "0xE8")]
	private VoiceSpeaker _0024vSiGVg;

	[Token(Token = "0x40006C1")]
	[FieldOffset(Offset = "0xF0")]
	private VoiceSpeaker _0024ynLMXz;

	[CompilerGenerated]
	[Token(Token = "0x40006C2")]
	[FieldOffset(Offset = "0xF8")]
	private byte _0024WfroyN;

	[CompilerGenerated]
	[Token(Token = "0x40006C3")]
	[FieldOffset(Offset = "0xFC")]
	private int _0024sbwwYW;

	[CompilerGenerated]
	[Token(Token = "0x40006C4")]
	[FieldOffset(Offset = "0x100")]
	private int _0024JArvWr;

	[CompilerGenerated]
	[Token(Token = "0x40006C5")]
	[FieldOffset(Offset = "0x104")]
	private int _0024hOZaRG;

	[CompilerGenerated]
	[Token(Token = "0x40006C6")]
	[FieldOffset(Offset = "0x108")]
	private int _0024HLwpaZ;

	[CompilerGenerated]
	[Token(Token = "0x40006C7")]
	[FieldOffset(Offset = "0x10C")]
	private int _0024cWMRXt;

	[CompilerGenerated]
	[Token(Token = "0x40006C8")]
	[FieldOffset(Offset = "0x110")]
	private int _0024kvODVT;

	[Token(Token = "0x40006C9")]
	[FieldOffset(Offset = "0x118")]
	private TextMeshPro _0024ttzEAt;

	[Token(Token = "0x40006CA")]
	[FieldOffset(Offset = "0x120")]
	private float _0024gsvfwg;

	[Token(Token = "0x40006CB")]
	[FieldOffset(Offset = "0x128")]
	private string _0024navGjn;

	[Token(Token = "0x40006CC")]
	[FieldOffset(Offset = "0x130")]
	private string _0024eFwuGP;

	[Token(Token = "0x40006CD")]
	private static Material _0024OGixUS;

	[Token(Token = "0x40006CE")]
	private static TMP_FontAsset _0024upEjhp;

	[Token(Token = "0x40006CF")]
	private static bool _0024TdekCz;

	[Token(Token = "0x40006D0")]
	public static float _0024rKwSap;

	[Token(Token = "0x40006D1")]
	public static float _0024oaMVOp;

	[Token(Token = "0x40006D2")]
	[FieldOffset(Offset = "0x138")]
	private float _0024KJGWkx;

	[Token(Token = "0x40006D3")]
	[FieldOffset(Offset = "0x13C")]
	private float _0024wffNvM;

	[Token(Token = "0x40006D4")]
	[FieldOffset(Offset = "0x140")]
	private bool _0024WnNQRG;

	[Token(Token = "0x40006D5")]
	[FieldOffset(Offset = "0x141")]
	private bool _0024DFQVPF;

	[Token(Token = "0x40006D6")]
	[FieldOffset(Offset = "0x148")]
	private Material _0024FXORTQ;

	[Token(Token = "0x40006D7")]
	[FieldOffset(Offset = "0x150")]
	private _0024wFnarq _0024uRaFPa;

	[Token(Token = "0x40006D8")]
	private const float _0024xdVGzt = 2f;

	[Token(Token = "0x40006D9")]
	[FieldOffset(Offset = "0x158")]
	private float _0024chLipt;

	[Token(Token = "0x40006DA")]
	[FieldOffset(Offset = "0x15C")]
	private float _0024Mzvdqy;

	[Token(Token = "0x40006DB")]
	[FieldOffset(Offset = "0x160")]
	private float _0024KjgAWu;

	[Token(Token = "0x170000BB")]
	public static float _0024ZMneaX
	{
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x1ABC114", Offset = "0x1AB8114", Length = "0x9C")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x1ABC1B0", Offset = "0x1AB81B0", Length = "0xD4")]
		set
		{
		}
	}

	[Token(Token = "0x170000BC")]
	public float _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x1ABC284", Offset = "0x1AB8284", Length = "0x8")]
		get
		{
			return 0f;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x1ABC28C", Offset = "0x1AB828C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000BD")]
	public bool _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x1ABC294", Offset = "0x1AB8294", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x1ABC29C", Offset = "0x1AB829C", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000BE")]
	public bool _0024rBVOZE
	{
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x1ABC2A4", Offset = "0x1AB82A4", Length = "0x8")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x170000BF")]
	public byte _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x1ABC2AC", Offset = "0x1AB82AC", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000545")]
		[Address(RVA = "0x1ABC2B4", Offset = "0x1AB82B4", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C0")]
	public float _0024yOjqiO
	{
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x1ABC2BC", Offset = "0x1AB82BC", Length = "0x30")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x170000C1")]
	public int _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000547")]
		[Address(RVA = "0x1ABC2EC", Offset = "0x1AB82EC", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000548")]
		[Address(RVA = "0x1ABC2F4", Offset = "0x1AB82F4", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C2")]
	public int _0024OrCBuW
	{
		[CompilerGenerated]
		[Token(Token = "0x6000549")]
		[Address(RVA = "0x1ABC2FC", Offset = "0x1AB82FC", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600054A")]
		[Address(RVA = "0x1ABC304", Offset = "0x1AB8304", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C3")]
	public int _0024IVYkWz
	{
		[CompilerGenerated]
		[Token(Token = "0x600054B")]
		[Address(RVA = "0x1ABC30C", Offset = "0x1AB830C", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600054C")]
		[Address(RVA = "0x1ABC314", Offset = "0x1AB8314", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C4")]
	public int _0024qpRVuG
	{
		[CompilerGenerated]
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x1ABC31C", Offset = "0x1AB831C", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x1ABC324", Offset = "0x1AB8324", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000C5")]
	public int _0024eBNpgR
	{
		[CompilerGenerated]
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x1ABC32C", Offset = "0x1AB832C", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000550")]
		[Address(RVA = "0x1ABC334", Offset = "0x1AB8334", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x170000C6")]
	public int _0024vnTxuA
	{
		[CompilerGenerated]
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x1ABC33C", Offset = "0x1AB833C", Length = "0x8")]
		get
		{
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x1ABC344", Offset = "0x1AB8344", Length = "0x8")]
		set
		{
		}
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x1ABC34C", Offset = "0x1AB834C", Length = "0x34")]
	public void _0024jQurLz(byte _1)
	{
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x1ABC380", Offset = "0x1AB8380", Length = "0x330")]
	private void _0024PnFblu(int _1)
	{
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x1ABC6B0", Offset = "0x1AB86B0", Length = "0x90")]
	private void _0024bBQSCp()
	{
	}

	[Token(Token = "0x6000556")]
	[Address(RVA = "0x1ABC814", Offset = "0x1AB8814", Length = "0xD7C")]
	private void _0024LaiGmj()
	{
	}

	[Token(Token = "0x6000557")]
	[Address(RVA = "0x1ABD590", Offset = "0x1AB9590", Length = "0x134")]
	public void _0024lypmdo(Vector3 _1)
	{
	}

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x1ABC740", Offset = "0x1AB8740", Length = "0xD4")]
	public void _0024oyTZaG(int _1)
	{
	}

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x1ABD6C4", Offset = "0x1AB96C4", Length = "0x464")]
	public void _0024HcMpaV(string _1, GorillaBodyRig _2)
	{
	}

	[Token(Token = "0x600055A")]
	[Address(RVA = "0x1ABDB28", Offset = "0x1AB9B28", Length = "0xA8")]
	private Transform _0024ExMnrQ(string _1)
	{
		return null;
	}

	[Token(Token = "0x600055B")]
	[Address(RVA = "0x1ABDD9C", Offset = "0x1AB9D9C", Length = "0x374")]
	public void _0024ZCgvYP(ushort _1, byte _2, Vector3 _3, Quaternion _4, Vector3 _5, Vector3 _6, Quaternion _7, Quaternion _8, float _9, float _10, float _11, float _12, float _13)
	{
	}

	[Token(Token = "0x600055C")]
	[Address(RVA = "0x1ABE110", Offset = "0x1ABA110", Length = "0x44")]
	private void _0024BMvQBT()
	{
	}

	[Token(Token = "0x600055D")]
	[Address(RVA = "0x1ABE154", Offset = "0x1ABA154", Length = "0x118")]
	private void _0024qSVYzK(int _1)
	{
	}

	[Token(Token = "0x600055E")]
	[Address(RVA = "0x1ABE5D0", Offset = "0x1ABA5D0", Length = "0x7F4")]
	private _0024NZapJI _0024jhxczs(float _1)
	{
		return default;
	}

	[Token(Token = "0x600055F")]
	[Address(RVA = "0x1ABEDC4", Offset = "0x1ABADC4", Length = "0x64")]
	private void _0024FDmAeL(ref _0024NZapJI _1)
	{
	}

	[Token(Token = "0x6000560")]
	[Address(RVA = "0x1ABF118", Offset = "0x1ABB118", Length = "0x3E4")]
	public void _0024JbJehw(byte[] _1, int _2, int _3)
	{
	}

	[Token(Token = "0x6000561")]
	[Address(RVA = "0x1ABF4FC", Offset = "0x1ABB4FC", Length = "0x100")]
	private void _0024HIItED()
	{
	}

	[Token(Token = "0x6000562")]
	[Address(RVA = "0x1ABF5FC", Offset = "0x1ABB5FC", Length = "0x360")]
	private void _0024caVwFT()
	{
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0x1ABF95C", Offset = "0x1ABB95C", Length = "0x18")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000564")]
	[Address(RVA = "0x1ABF974", Offset = "0x1ABB974", Length = "0x364")]
	private void Update()
	{
	}

	[Token(Token = "0x6000565")]
	[Address(RVA = "0x1ABEE28", Offset = "0x1ABAE28", Length = "0x2F0")]
	private static _0024NZapJI _0024KWpNKf(_0024NZapJI _1, _0024NZapJI _2, float _3)
	{
		return default;
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0x1ABE26C", Offset = "0x1ABA26C", Length = "0x364")]
	private void _0024IJKDQn(_0024NZapJI _1)
	{
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x1ABDBD0", Offset = "0x1AB9BD0", Length = "0x1CC")]
	private void _0024pJoZaU(float _1)
	{
	}

	[Token(Token = "0x6000568")]
	[Address(RVA = "0x1ABFCD8", Offset = "0x1ABBCD8", Length = "0xC4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x1ABFD9C", Offset = "0x1ABBD9C", Length = "0x140")]
	public RemotePlayer()
	{
	}
}
