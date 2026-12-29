using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000015")]
public class GrassPatches : MonoBehaviour
{
	[Token(Token = "0x4000150")]
	[FieldOffset(Offset = "0x20")]
	public Renderer[] patches;

	[Token(Token = "0x4000151")]
	[FieldOffset(Offset = "0x28")]
	public float checkEvery;

	[Token(Token = "0x4000152")]
	[FieldOffset(Offset = "0x2C")]
	public float range;

	[Token(Token = "0x4000153")]
	[FieldOffset(Offset = "0x30")]
	private float _0024sziHoG;

	[Token(Token = "0x60000B1")]
	[Address(RVA = "0x193AD38", Offset = "0x1936D38", Length = "0x208")]
	private void Update()
	{
	}

	[Token(Token = "0x60000B2")]
	[Address(RVA = "0x193B088", Offset = "0x1937088", Length = "0x14")]
	public GrassPatches()
	{
	}
}
