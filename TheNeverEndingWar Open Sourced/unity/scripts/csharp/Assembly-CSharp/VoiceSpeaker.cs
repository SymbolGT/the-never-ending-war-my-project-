using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000103")]
public class VoiceSpeaker : MonoBehaviour
{
	[Token(Token = "0x40008CC")]
	private const int _0024sbWjta = 16000;

	[Token(Token = "0x40008CD")]
	private const int _0024zTbegf = 960;

	[Token(Token = "0x40008CE")]
	private const int _0024uSdARk = 8000;

	[Token(Token = "0x40008CF")]
	private static AudioClip _0024bTSnpj;

	[Range(0f, 1f)]
	[Token(Token = "0x40008D0")]
	[FieldOffset(Offset = "0x20")]
	public float drive;

	[Token(Token = "0x40008D1")]
	[FieldOffset(Offset = "0x24")]
	public bool radio;

	[Token(Token = "0x40008D2")]
	[FieldOffset(Offset = "0x28")]
	private float _0024XmTXDV;

	[Token(Token = "0x40008D3")]
	[FieldOffset(Offset = "0x2C")]
	private bool _0024BLcBKu;

	[Token(Token = "0x40008D4")]
	[FieldOffset(Offset = "0x30")]
	private readonly object _0024dFEOyr;

	[Token(Token = "0x40008D5")]
	[FieldOffset(Offset = "0x38")]
	private readonly float[] _0024mxjuMH;

	[Token(Token = "0x40008D6")]
	[FieldOffset(Offset = "0x40")]
	private int _0024wVoxrl;

	[Token(Token = "0x40008D7")]
	[FieldOffset(Offset = "0x44")]
	private int _0024IAXkoH;

	[Token(Token = "0x40008D8")]
	[FieldOffset(Offset = "0x48")]
	private int _0024bvBIZo;

	[Token(Token = "0x40008D9")]
	[FieldOffset(Offset = "0x4C")]
	private float _0024EBsKtf;

	[Token(Token = "0x40008DA")]
	[FieldOffset(Offset = "0x50")]
	private bool _0024BFwJsB;

	[Token(Token = "0x40008DB")]
	[FieldOffset(Offset = "0x54")]
	private float _0024JaMQKF;

	[Token(Token = "0x40008DC")]
	[FieldOffset(Offset = "0x58")]
	private float _0024OkVLkG;

	[Token(Token = "0x40008DD")]
	[FieldOffset(Offset = "0x5C")]
	private float _0024JUHIrO;

	[Token(Token = "0x40008DE")]
	[FieldOffset(Offset = "0x60")]
	private int _0024pZRsDN;

	[Token(Token = "0x40008DF")]
	[FieldOffset(Offset = "0x64")]
	private float _0024zgaomM;

	[Token(Token = "0x40008E0")]
	[FieldOffset(Offset = "0x68")]
	private float _0024FqueKg;

	[Token(Token = "0x40008E1")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024WVAewR;

	[Token(Token = "0x40008E2")]
	[FieldOffset(Offset = "0x70")]
	private float _0024UYUuRX;

	[Token(Token = "0x40008E3")]
	[FieldOffset(Offset = "0x74")]
	private float _0024viGKRG;

	[Token(Token = "0x40008E4")]
	[FieldOffset(Offset = "0x78")]
	private float _0024hLRzML;

	[Token(Token = "0x40008E5")]
	[FieldOffset(Offset = "0x7C")]
	private float _0024MdGahy;

	[Token(Token = "0x40008E6")]
	[FieldOffset(Offset = "0x80")]
	private float _0024qiguJL;

	[Token(Token = "0x40008E7")]
	[FieldOffset(Offset = "0x84")]
	private float _0024guBqTB;

	[Token(Token = "0x40008E8")]
	[FieldOffset(Offset = "0x88")]
	private float _0024tMAzhJ;

	[Token(Token = "0x40008E9")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024XAUKMp;

	[Token(Token = "0x40008EA")]
	[FieldOffset(Offset = "0x90")]
	private float _0024etepaz;

	[Token(Token = "0x40008EB")]
	[FieldOffset(Offset = "0x94")]
	private float _0024TMDkee;

	[Token(Token = "0x40008EC")]
	[FieldOffset(Offset = "0x98")]
	private float _0024QfFnvh;

	[Token(Token = "0x40008ED")]
	[FieldOffset(Offset = "0x9C")]
	private float _0024EUDAfR;

	[Token(Token = "0x40008EE")]
	[FieldOffset(Offset = "0xA0")]
	private float _0024oPAAje;

	[Token(Token = "0x40008EF")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024ZkaxUk;

	[Token(Token = "0x40008F0")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024lTvhFr;

	[Token(Token = "0x40008F1")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024sLluzC;

	[Token(Token = "0x40008F2")]
	[FieldOffset(Offset = "0xB0")]
	private int _0024PAWvZP;

	[CompilerGenerated]
	[Token(Token = "0x40008F3")]
	[FieldOffset(Offset = "0xB8")]
	private AudioSource _0024TENVPB;

	[Token(Token = "0x170000F8")]
	public AudioSource _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x600072D")]
		[Address(RVA = "0x1AECB3C", Offset = "0x1AE8B3C", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x600072E")]
		[Address(RVA = "0x1AECB44", Offset = "0x1AE8B44", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170000F9")]
	public float _0024TuhcKq
	{
		[Token(Token = "0x600072F")]
		[Address(RVA = "0x1AECB4C", Offset = "0x1AE8B4C", Length = "0x24")]
		set
		{
		}
	}

	[Token(Token = "0x6000730")]
	[Address(RVA = "0x1AECB70", Offset = "0x1AE8B70", Length = "0x33C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000731")]
	[Address(RVA = "0x1AECEAC", Offset = "0x1AE8EAC", Length = "0xDC")]
	private void _0024QLhrUN(float _1, float _2, bool _3, out float _4, out float _5, out float _6, out float _7, out float _8)
	{
		_4 = default;
		_5 = default;
		_6 = default;
		_7 = default;
		_8 = default;
	}

	[Token(Token = "0x6000732")]
	[Address(RVA = "0x1AECF88", Offset = "0x1AE8F88", Length = "0x1BC")]
	public void _0024DhcSRI(float[] _1, int _2)
	{
	}

	[Token(Token = "0x6000733")]
	[Address(RVA = "0x1AED144", Offset = "0x1AE9144", Length = "0x50")]
	private float _0024SyiXfl()
	{
		return 0f;
	}

	[Token(Token = "0x6000734")]
	[Address(RVA = "0x1AED194", Offset = "0x1AE9194", Length = "0x3CC")]
	private void OnAudioFilterRead(float[] _1, int _2)
	{
	}

	[Token(Token = "0x6000735")]
	[Address(RVA = "0x1AED614", Offset = "0x1AE9614", Length = "0x1D8")]
	private float _0024JNIGap(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000736")]
	[Address(RVA = "0x1AED560", Offset = "0x1AE9560", Length = "0xB4")]
	private static float _0024SLVsOz(float _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000737")]
	[Address(RVA = "0x1AED7EC", Offset = "0x1AE97EC", Length = "0x8C")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000738")]
	[Address(RVA = "0x1AED878", Offset = "0x1AE9878", Length = "0xB0")]
	public VoiceSpeaker()
	{
	}
}
