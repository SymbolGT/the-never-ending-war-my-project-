using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000186")]
public class EarEffects : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000F3E")]
	private static EarEffects _0024wISNjj;

	[Token(Token = "0x4000F3F")]
	public static float _0024GmypeF;

	[Token(Token = "0x4000F40")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip ringClip;

	[Range(0f, 1f)]
	[Token(Token = "0x4000F41")]
	[FieldOffset(Offset = "0x28")]
	public float ringVolume;

	[Token(Token = "0x4000F42")]
	[FieldOffset(Offset = "0x2C")]
	public float ringMinTime;

	[Token(Token = "0x4000F43")]
	[FieldOffset(Offset = "0x30")]
	public float ringMaxTime;

	[Token(Token = "0x4000F44")]
	[FieldOffset(Offset = "0x34")]
	public float ringRespawnFade;

	[Token(Token = "0x4000F45")]
	[FieldOffset(Offset = "0x38")]
	public float suppressionHold;

	[Token(Token = "0x4000F46")]
	[FieldOffset(Offset = "0x3C")]
	public float suppressionDecay;

	[Range(0f, 1f)]
	[Token(Token = "0x4000F47")]
	[FieldOffset(Offset = "0x40")]
	public float maxVignette;

	[Token(Token = "0x4000F48")]
	[FieldOffset(Offset = "0x44")]
	public float suppressedCutoff;

	[Token(Token = "0x4000F49")]
	[FieldOffset(Offset = "0x48")]
	public float ringCutoff;

	[Token(Token = "0x4000F4A")]
	[FieldOffset(Offset = "0x50")]
	private AudioLowPassFilter _0024wkYHsF;

	[Token(Token = "0x4000F4B")]
	[FieldOffset(Offset = "0x58")]
	private AudioSource _0024bsefBp;

	[Token(Token = "0x4000F4C")]
	[FieldOffset(Offset = "0x60")]
	private float _0024yZxehT;

	[Token(Token = "0x4000F4D")]
	[FieldOffset(Offset = "0x64")]
	private float _0024VQCsvU;

	[Token(Token = "0x4000F4E")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024RCEbBV;

	[Token(Token = "0x4000F4F")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024PNZwtP;

	[Token(Token = "0x4000F50")]
	[FieldOffset(Offset = "0x70")]
	private float _0024bIESdY;

	[Token(Token = "0x4000F51")]
	[FieldOffset(Offset = "0x78")]
	private Transform _0024pBebzH;

	[Token(Token = "0x4000F52")]
	[FieldOffset(Offset = "0x80")]
	private Renderer _0024iiGCsC;

	[Token(Token = "0x4000F53")]
	[FieldOffset(Offset = "0x88")]
	private MaterialPropertyBlock _0024nRzbqx;

	[Token(Token = "0x17000181")]
	public static EarEffects _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000C28")]
		[Address(RVA = "0x199A9C0", Offset = "0x19969C0", Length = "0x58")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000C29")]
		[Address(RVA = "0x199AA18", Offset = "0x1996A18", Length = "0x68")]
		private set
		{
		}
	}

	[Token(Token = "0x6000C2A")]
	[Address(RVA = "0x199AA80", Offset = "0x1996A80", Length = "0xB0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000C2B")]
	[Address(RVA = "0x199AB30", Offset = "0x1996B30", Length = "0x52C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000C2C")]
	[Address(RVA = "0x199B05C", Offset = "0x199705C", Length = "0x1C4")]
	private static Texture2D _0024ZDMcSa()
	{
		return null;
	}

	[Token(Token = "0x6000C2D")]
	[Address(RVA = "0x199B220", Offset = "0x1997220", Length = "0x1D0")]
	public static void _0024ZTGBem(float _1, bool _2)
	{
	}

	[Token(Token = "0x6000C2E")]
	[Address(RVA = "0x199B3F0", Offset = "0x19973F0", Length = "0xE4")]
	public static void _0024Evhrbn()
	{
	}

	[Token(Token = "0x6000C2F")]
	[Address(RVA = "0x199B4D4", Offset = "0x19974D4", Length = "0x114")]
	public static void _0024LXjTeY()
	{
	}

	[Token(Token = "0x6000C30")]
	[Address(RVA = "0x199B5E8", Offset = "0x19975E8", Length = "0x17C")]
	public static void _0024OEZkBs(float _1)
	{
	}

	[Token(Token = "0x6000C31")]
	[Address(RVA = "0x199B764", Offset = "0x1997764", Length = "0x42C")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000C32")]
	[Address(RVA = "0x199BB90", Offset = "0x1997B90", Length = "0x40")]
	public EarEffects()
	{
	}
}
