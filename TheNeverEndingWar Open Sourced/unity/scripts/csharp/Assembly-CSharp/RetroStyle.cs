using Cpp2ILInjected;
using UnityEngine;

[ExecuteAlways]
[Token(Token = "0x2000109")]
public class RetroStyle : MonoBehaviour
{
	[Range(0f, 0.02f)]
	[Token(Token = "0x400090B")]
	[FieldOffset(Offset = "0x20")]
	public float vertexWobble;

	[Range(0f, 1f)]
	[Token(Token = "0x400090C")]
	[FieldOffset(Offset = "0x24")]
	public float textureWarp;

	[Range(0f, 64f)]
	[Token(Token = "0x400090D")]
	[FieldOffset(Offset = "0x28")]
	public int colorLevels;

	[Range(0f, 1f)]
	[Token(Token = "0x400090E")]
	[FieldOffset(Offset = "0x2C")]
	public float ditherStrength;

	[Token(Token = "0x600075D")]
	[Address(RVA = "0x1AEF9F0", Offset = "0x1AEB9F0", Length = "0x4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600075E")]
	[Address(RVA = "0x1AEFAC0", Offset = "0x1AEBAC0", Length = "0x4")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x600075F")]
	[Address(RVA = "0x1AEFAC4", Offset = "0x1AEBAC4", Length = "0x6C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000760")]
	[Address(RVA = "0x1AEFB30", Offset = "0x1AEBB30", Length = "0xBC")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x6000761")]
	[Address(RVA = "0x1AEF9F4", Offset = "0x1AEB9F4", Length = "0xCC")]
	private void _0024wpptCW()
	{
	}

	[Token(Token = "0x6000762")]
	[Address(RVA = "0x1AEFBEC", Offset = "0x1AEBBEC", Length = "0x20")]
	public RetroStyle()
	{
	}
}
