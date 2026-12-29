using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[DefaultExecutionOrder(720)]
[Token(Token = "0x20001F2")]
public class SecurityCams : MonoBehaviour
{
	[Token(Token = "0x40014D4")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] spots;

	[Token(Token = "0x40014D5")]
	[FieldOffset(Offset = "0x28")]
	public string[] places;

	[Token(Token = "0x40014D6")]
	[FieldOffset(Offset = "0x30")]
	public GameObject bodies;

	[Token(Token = "0x40014D7")]
	[FieldOffset(Offset = "0x38")]
	public Renderer[] lamps;

	[Token(Token = "0x40014D8")]
	[FieldOffset(Offset = "0x40")]
	public MapVisibility map;

	[Token(Token = "0x40014D9")]
	[FieldOffset(Offset = "0x48")]
	public GameObject screen;

	[Token(Token = "0x40014DA")]
	[FieldOffset(Offset = "0x50")]
	public Renderer picture;

	[Token(Token = "0x40014DB")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro title;

	[Token(Token = "0x40014DC")]
	[FieldOffset(Offset = "0x60")]
	public int width;

	[Token(Token = "0x40014DD")]
	[FieldOffset(Offset = "0x64")]
	public int height;

	[Token(Token = "0x40014DE")]
	[FieldOffset(Offset = "0x68")]
	public float framesPerSecond;

	[Token(Token = "0x40014DF")]
	[FieldOffset(Offset = "0x6C")]
	public float holdTime;

	[Token(Token = "0x40014E0")]
	[FieldOffset(Offset = "0x70")]
	public float staticTime;

	[Token(Token = "0x40014E1")]
	[FieldOffset(Offset = "0x74")]
	public float seeWithin;

	[Token(Token = "0x40014E2")]
	[FieldOffset(Offset = "0x78")]
	public float farClip;

	[Token(Token = "0x40014E3")]
	[FieldOffset(Offset = "0x80")]
	private Camera _0024lCzrNy;

	[Token(Token = "0x40014E4")]
	[FieldOffset(Offset = "0x88")]
	private RenderTexture _0024eGnjmD;

	[Token(Token = "0x40014E5")]
	[FieldOffset(Offset = "0x90")]
	private MaterialPropertyBlock _0024pjhGAq;

	[Token(Token = "0x40014E6")]
	[FieldOffset(Offset = "0x98")]
	private Transform _0024nDwVPE;

	[Token(Token = "0x40014E7")]
	[FieldOffset(Offset = "0xA0")]
	private int _0024bkJeKm;

	[Token(Token = "0x40014E8")]
	[FieldOffset(Offset = "0xA4")]
	private float _0024TaTvSr;

	[Token(Token = "0x40014E9")]
	[FieldOffset(Offset = "0xA8")]
	private float _0024BrxJUT;

	[Token(Token = "0x40014EA")]
	[FieldOffset(Offset = "0xAC")]
	private float _0024kwdCvI;

	[Token(Token = "0x40014EB")]
	[FieldOffset(Offset = "0xB0")]
	private bool _0024YNBvDX;

	[Token(Token = "0x40014EC")]
	[FieldOffset(Offset = "0xB4")]
	private int _0024kbyPVB;

	[Token(Token = "0x6001055")]
	[Address(RVA = "0x1A09F98", Offset = "0x1A05F98", Length = "0xF0")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001056")]
	[Address(RVA = "0x1A0A088", Offset = "0x1A06088", Length = "0x8C")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6001057")]
	[Address(RVA = "0x1A0A1C8", Offset = "0x1A061C8", Length = "0x80")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001058")]
	[Address(RVA = "0x1A0A248", Offset = "0x1A06248", Length = "0x3A4")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6001059")]
	[Address(RVA = "0x1A0A730", Offset = "0x1A06730", Length = "0x2B4")]
	private void _0024qVuQYj()
	{
	}

	[Token(Token = "0x600105A")]
	[Address(RVA = "0x1A0A114", Offset = "0x1A06114", Length = "0xB4")]
	private void _0024mOMXwK()
	{
	}

	[Token(Token = "0x600105B")]
	[Address(RVA = "0x1A0A9E4", Offset = "0x1A069E4", Length = "0x298")]
	private void _0024QOSAcW()
	{
	}

	[Token(Token = "0x600105C")]
	[Address(RVA = "0x1A0B228", Offset = "0x1A07228", Length = "0x5E0")]
	private static bool _0024ctYJWJ(Transform _1)
	{
		return false;
	}

	[Token(Token = "0x600105D")]
	[Address(RVA = "0x1A0AD74", Offset = "0x1A06D74", Length = "0x4B4")]
	private void _0024ytkgLH()
	{
	}

	[Token(Token = "0x600105E")]
	[Address(RVA = "0x1A0AC7C", Offset = "0x1A06C7C", Length = "0xF8")]
	private void _0024dwcrzU()
	{
	}

	[Token(Token = "0x600105F")]
	[Address(RVA = "0x1A0A5EC", Offset = "0x1A065EC", Length = "0x144")]
	private void _0024dpgNgD()
	{
	}

	[Token(Token = "0x6001060")]
	[Address(RVA = "0x1A0B808", Offset = "0x1A07808", Length = "0x3C")]
	public SecurityCams()
	{
	}
}
