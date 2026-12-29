using Cpp2ILInjected;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
[Token(Token = "0x200013E")]
public class TextureTiling : MonoBehaviour
{
	[Token(Token = "0x4000A9E")]
	[FieldOffset(Offset = "0x20")]
	public float metersPerRepeat;

	[Token(Token = "0x4000A9F")]
	[FieldOffset(Offset = "0x28")]
	private MaterialPropertyBlock _0024bCgbwM;

	[Token(Token = "0x60008AC")]
	[Address(RVA = "0x1B0A858", Offset = "0x1B06858", Length = "0x4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008AD")]
	[Address(RVA = "0x1B0AA30", Offset = "0x1B06A30", Length = "0x4")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x60008AE")]
	[Address(RVA = "0x1B0A85C", Offset = "0x1B0685C", Length = "0x1D4")]
	private void _0024oPAAje()
	{
	}

	[Token(Token = "0x60008AF")]
	[Address(RVA = "0x1B0AA34", Offset = "0x1B06A34", Length = "0x10")]
	public TextureTiling()
	{
	}
}
