using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000135")]
public class SunShafts : MonoBehaviour
{
	[Token(Token = "0x4000A6E")]
	[FieldOffset(Offset = "0x20")]
	public Light sun;

	[Token(Token = "0x4000A6F")]
	[FieldOffset(Offset = "0x28")]
	public DayNightAtmosphere atmosphere;

	[Token(Token = "0x4000A70")]
	[FieldOffset(Offset = "0x30")]
	public int count;

	[Token(Token = "0x4000A71")]
	[FieldOffset(Offset = "0x34")]
	public float spread;

	[Token(Token = "0x4000A72")]
	[FieldOffset(Offset = "0x38")]
	public float length;

	[Token(Token = "0x4000A73")]
	[FieldOffset(Offset = "0x3C")]
	public float minWidth;

	[Token(Token = "0x4000A74")]
	[FieldOffset(Offset = "0x40")]
	public float maxWidth;

	[Token(Token = "0x4000A75")]
	[FieldOffset(Offset = "0x44")]
	public Color color;

	[Range(0f, 0.3f)]
	[Token(Token = "0x4000A76")]
	[FieldOffset(Offset = "0x54")]
	public float strength;

	[Token(Token = "0x4000A77")]
	[FieldOffset(Offset = "0x58")]
	public float regrid;

	[Token(Token = "0x4000A78")]
	[FieldOffset(Offset = "0x60")]
	private Transform[] _0024wygwer;

	[Token(Token = "0x4000A79")]
	[FieldOffset(Offset = "0x68")]
	private Renderer[] _0024yqzeca;

	[Token(Token = "0x4000A7A")]
	[FieldOffset(Offset = "0x70")]
	private Vector3[] _0024kMJhRQ;

	[Token(Token = "0x4000A7B")]
	[FieldOffset(Offset = "0x78")]
	private float[] _0024rGBHkm;

	[Token(Token = "0x4000A7C")]
	[FieldOffset(Offset = "0x80")]
	private MaterialPropertyBlock _0024OJOQuc;

	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x88")]
	private Vector3 _0024TJWXmT;

	[Token(Token = "0x4000A7E")]
	[FieldOffset(Offset = "0x94")]
	private bool _0024zHJyyW;

	[Token(Token = "0x4000A7F")]
	[FieldOffset(Offset = "0x98")]
	private float _0024Zbilyy;

	[Token(Token = "0x600088D")]
	[Address(RVA = "0x1B07A18", Offset = "0x1B03A18", Length = "0x580")]
	private void Start()
	{
	}

	[Token(Token = "0x600088E")]
	[Address(RVA = "0x1B07F98", Offset = "0x1B03F98", Length = "0x218")]
	private static Texture2D _0024pZRsDN()
	{
		return null;
	}

	[Token(Token = "0x600088F")]
	[Address(RVA = "0x1B081B0", Offset = "0x1B041B0", Length = "0x7C0")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000890")]
	[Address(RVA = "0x1B08970", Offset = "0x1B04970", Length = "0x34")]
	public SunShafts()
	{
	}
}
