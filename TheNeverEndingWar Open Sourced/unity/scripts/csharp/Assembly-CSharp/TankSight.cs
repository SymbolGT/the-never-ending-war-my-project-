using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(800)]
[Token(Token = "0x200014A")]
public class TankSight : MonoBehaviour
{
	[Token(Token = "0x4000C20")]
	[FieldOffset(Offset = "0x20")]
	public Tank tank;

	[Token(Token = "0x4000C21")]
	[FieldOffset(Offset = "0x28")]
	public int seat;

	[Token(Token = "0x4000C22")]
	[FieldOffset(Offset = "0x30")]
	public Transform spot;

	[Token(Token = "0x4000C23")]
	[FieldOffset(Offset = "0x38")]
	public Material glass;

	[Token(Token = "0x4000C24")]
	[FieldOffset(Offset = "0x40")]
	public Material picture;

	[Token(Token = "0x4000C25")]
	[FieldOffset(Offset = "0x48")]
	public float fieldOfView;

	[Token(Token = "0x4000C26")]
	[FieldOffset(Offset = "0x4C")]
	public int resolution;

	[Token(Token = "0x4000C27")]
	[FieldOffset(Offset = "0x50")]
	public int mobileResolution;

	[Token(Token = "0x4000C28")]
	[FieldOffset(Offset = "0x54")]
	public int weakResolution;

	[Token(Token = "0x4000C29")]
	[FieldOffset(Offset = "0x58")]
	public float eyeRange;

	[Token(Token = "0x4000C2A")]
	[FieldOffset(Offset = "0x5C")]
	public int restEvery;

	[Token(Token = "0x4000C2B")]
	private static readonly int _0024HytEHf;

	[Token(Token = "0x4000C2C")]
	[FieldOffset(Offset = "0x60")]
	private Renderer _0024muPkWQ;

	[Token(Token = "0x4000C2D")]
	[FieldOffset(Offset = "0x68")]
	private Camera _0024cKeFUp;

	[Token(Token = "0x4000C2E")]
	[FieldOffset(Offset = "0x70")]
	private RenderTexture _0024chDsXt;

	[Token(Token = "0x4000C2F")]
	[FieldOffset(Offset = "0x78")]
	private Material _0024gTCcfV;

	[Token(Token = "0x4000C30")]
	[FieldOffset(Offset = "0x80")]
	private bool _0024fJNimQ;

	[Token(Token = "0x4000C31")]
	[FieldOffset(Offset = "0x81")]
	private bool _0024FJsqJe;

	[Token(Token = "0x4000C32")]
	[FieldOffset(Offset = "0x84")]
	private int _0024KnhyyC;

	[Token(Token = "0x6000989")]
	[Address(RVA = "0x1B1F2D0", Offset = "0x1B1B2D0", Length = "0x60")]
	private void Awake()
	{
	}

	[Token(Token = "0x600098A")]
	[Address(RVA = "0x1B1F330", Offset = "0x1B1B330", Length = "0x484")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x600098B")]
	[Address(RVA = "0x1B1FAE0", Offset = "0x1B1BAE0", Length = "0x4")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600098C")]
	[Address(RVA = "0x1B1F7B4", Offset = "0x1B1B7B4", Length = "0x48")]
	private void _0024CXcMXE()
	{
	}

	[Token(Token = "0x600098D")]
	[Address(RVA = "0x1B1F7FC", Offset = "0x1B1B7FC", Length = "0x2E4")]
	private void _0024vxzzyN()
	{
	}

	[Token(Token = "0x600098E")]
	[Address(RVA = "0x1B1FAE4", Offset = "0x1B1BAE4", Length = "0x94")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600098F")]
	[Address(RVA = "0x1B1FB78", Offset = "0x1B1BB78", Length = "0x34")]
	public TankSight()
	{
	}
}
