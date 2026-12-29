using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200013A")]
public class TapSurface : MonoBehaviour
{
	[Token(Token = "0x4000A8B")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip[] tapClips;

	[Range(0f, 2f)]
	[Token(Token = "0x4000A8C")]
	[FieldOffset(Offset = "0x28")]
	public float volume;

	[Token(Token = "0x4000A8D")]
	[FieldOffset(Offset = "0x30")]
	public Material[] cloth;

	[Token(Token = "0x4000A8E")]
	[FieldOffset(Offset = "0x38")]
	public Material[] wood;

	[Token(Token = "0x4000A8F")]
	[FieldOffset(Offset = "0x40")]
	public Material[] grass;

	[Token(Token = "0x4000A90")]
	[FieldOffset(Offset = "0x48")]
	public Material sheet;

	[Token(Token = "0x4000A91")]
	[FieldOffset(Offset = "0x50")]
	public Feel[] sheetFeel;

	[Token(Token = "0x600089B")]
	[Address(RVA = "0x1B0989C", Offset = "0x1B0589C", Length = "0xDC")]
	public TapSurface()
	{
	}
}
