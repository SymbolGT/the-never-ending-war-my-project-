using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(800)]
[Token(Token = "0x20001F1")]
public class Scope : MonoBehaviour
{
	[Token(Token = "0x40014C4")]
	[FieldOffset(Offset = "0x20")]
	public Transform lens;

	[Token(Token = "0x40014C5")]
	[FieldOffset(Offset = "0x28")]
	public Material liveMaterial;

	[Token(Token = "0x40014C6")]
	[FieldOffset(Offset = "0x30")]
	public float fieldOfView;

	[Token(Token = "0x40014C7")]
	[FieldOffset(Offset = "0x34")]
	public int resolution;

	[Token(Token = "0x40014C8")]
	[FieldOffset(Offset = "0x38")]
	public float eyeDistance;

	[Token(Token = "0x40014C9")]
	[FieldOffset(Offset = "0x3C")]
	public float eyeRange;

	[Token(Token = "0x40014CA")]
	[FieldOffset(Offset = "0x40")]
	public int restEvery;

	[Token(Token = "0x40014CB")]
	[FieldOffset(Offset = "0x44")]
	public Vector2 imageScale;

	[Token(Token = "0x40014CC")]
	[FieldOffset(Offset = "0x50")]
	private Gun _0024WmokKd;

	[Token(Token = "0x40014CD")]
	[FieldOffset(Offset = "0x58")]
	private Camera _0024hxaCnm;

	[Token(Token = "0x40014CE")]
	[FieldOffset(Offset = "0x60")]
	private RenderTexture _0024JYShHg;

	[Token(Token = "0x40014CF")]
	[FieldOffset(Offset = "0x68")]
	private Renderer _0024baDBbR;

	[Token(Token = "0x40014D0")]
	[FieldOffset(Offset = "0x70")]
	private Material _0024GJRVRL;

	[Token(Token = "0x40014D1")]
	[FieldOffset(Offset = "0x78")]
	private Material _0024qdaXIz;

	[Token(Token = "0x40014D2")]
	[FieldOffset(Offset = "0x80")]
	private bool _0024THhhaW;

	[Token(Token = "0x40014D3")]
	[FieldOffset(Offset = "0x84")]
	private int _0024SVkkHW;

	[Token(Token = "0x6001050")]
	[Address(RVA = "0x1A095C4", Offset = "0x1A055C4", Length = "0xDC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001051")]
	[Address(RVA = "0x1A096A0", Offset = "0x1A056A0", Length = "0x51C")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6001052")]
	[Address(RVA = "0x1A09BBC", Offset = "0x1A05BBC", Length = "0x32C")]
	private void _0024xcuhvz()
	{
	}

	[Token(Token = "0x6001053")]
	[Address(RVA = "0x1A09EE8", Offset = "0x1A05EE8", Length = "0x80")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001054")]
	[Address(RVA = "0x1A09F68", Offset = "0x1A05F68", Length = "0x30")]
	public Scope()
	{
	}
}
