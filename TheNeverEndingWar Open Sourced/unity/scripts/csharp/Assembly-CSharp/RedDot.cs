using Cpp2ILInjected;
using UnityEngine;

[DefaultExecutionOrder(800)]
[Token(Token = "0x20001EB")]
public class RedDot : MonoBehaviour
{
	[Token(Token = "0x4001475")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 sightCenter;

	[Token(Token = "0x4001476")]
	[FieldOffset(Offset = "0x2C")]
	public Vector2 windowSize;

	[Token(Token = "0x4001477")]
	[FieldOffset(Offset = "0x38")]
	public Material material;

	[Token(Token = "0x4001478")]
	[FieldOffset(Offset = "0x40")]
	public float zero;

	[Token(Token = "0x4001479")]
	[FieldOffset(Offset = "0x44")]
	public float eyeRange;

	[Token(Token = "0x400147A")]
	[FieldOffset(Offset = "0x48")]
	public float reticleDegrees;

	[Token(Token = "0x400147B")]
	[FieldOffset(Offset = "0x4C")]
	public float looseness;

	[Token(Token = "0x400147C")]
	[FieldOffset(Offset = "0x50")]
	public Color color;

	[Token(Token = "0x400147D")]
	private static Texture2D _0024WTKJLb;

	[Token(Token = "0x400147E")]
	[FieldOffset(Offset = "0x60")]
	private Gun _0024WJZbWi;

	[Token(Token = "0x400147F")]
	[FieldOffset(Offset = "0x68")]
	private Transform _0024vIRzzz;

	[Token(Token = "0x4001480")]
	[FieldOffset(Offset = "0x70")]
	private Material _0024dCpMkJ;

	[Token(Token = "0x600101A")]
	[Address(RVA = "0x1A04DF0", Offset = "0x1A00DF0", Length = "0x60")]
	private void Awake()
	{
	}

	[Token(Token = "0x600101B")]
	[Address(RVA = "0x1A04E50", Offset = "0x1A00E50", Length = "0x26C")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x600101C")]
	[Address(RVA = "0x1A05644", Offset = "0x1A01644", Length = "0x1E4")]
	private void _0024vGjNxD()
	{
	}

	[Token(Token = "0x600101D")]
	[Address(RVA = "0x1A050BC", Offset = "0x1A010BC", Length = "0xC0")]
	private bool _0024mOzcfd(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x600101E")]
	[Address(RVA = "0x1A0517C", Offset = "0x1A0117C", Length = "0x4C8")]
	private void _0024LUYgaB()
	{
	}

	[Token(Token = "0x600101F")]
	[Address(RVA = "0x1A05828", Offset = "0x1A01828", Length = "0x41C")]
	private static Texture2D _0024XMHSui()
	{
		return null;
	}

	[Token(Token = "0x6001020")]
	[Address(RVA = "0x1A05C44", Offset = "0x1A01C44", Length = "0xA4")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6001021")]
	[Address(RVA = "0x1A05CE8", Offset = "0x1A01CE8", Length = "0x28")]
	public RedDot()
	{
	}
}
