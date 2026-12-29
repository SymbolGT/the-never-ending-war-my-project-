using Cpp2ILInjected;
using UnityEngine;

[ExecuteAlways]
[Token(Token = "0x2000014")]
public class GrassField : MonoBehaviour
{
	[Token(Token = "0x4000144")]
	[FieldOffset(Offset = "0x20")]
	public Material material;

	[Token(Token = "0x4000145")]
	[FieldOffset(Offset = "0x28")]
	public float tile;

	[Token(Token = "0x4000146")]
	[FieldOffset(Offset = "0x2C")]
	public float reach;

	[Token(Token = "0x4000147")]
	[FieldOffset(Offset = "0x30")]
	public float reachOnHeadset;

	[Token(Token = "0x4000148")]
	[FieldOffset(Offset = "0x34")]
	public int tufts;

	[Token(Token = "0x4000149")]
	[FieldOffset(Offset = "0x38")]
	public int tuftsOnHeadset;

	[Token(Token = "0x400014A")]
	[FieldOffset(Offset = "0x3C")]
	public Vector2 size;

	[Token(Token = "0x400014B")]
	[FieldOffset(Offset = "0x44")]
	public Vector4 area;

	[Token(Token = "0x400014C")]
	private static readonly int _0024ioUPWh;

	[Token(Token = "0x400014D")]
	[FieldOffset(Offset = "0x58")]
	private Mesh _0024lPrlJC;

	[Token(Token = "0x400014E")]
	[FieldOffset(Offset = "0x60")]
	private int _0024WCUCuK;

	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x68")]
	private readonly Matrix4x4[] _0024OYIfeH;

	[Token(Token = "0x17000014")]
	private static bool _0024ZMneaX
	{
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x1939F18", Offset = "0x1935F18", Length = "0x5C")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x1939F74", Offset = "0x1935F74", Length = "0xFC")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x193A070", Offset = "0x1936070", Length = "0x150")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x60000AD")]
	[Address(RVA = "0x193A1C0", Offset = "0x19361C0", Length = "0x600")]
	private void _0024aBGFKP(int _1)
	{
	}

	[Token(Token = "0x60000AE")]
	[Address(RVA = "0x193A7C0", Offset = "0x19367C0", Length = "0x480")]
	private void _0024yrYXJT(Camera _1)
	{
	}

	[Token(Token = "0x60000AF")]
	[Address(RVA = "0x193AC40", Offset = "0x1936C40", Length = "0x90")]
	public GrassField()
	{
	}
}
