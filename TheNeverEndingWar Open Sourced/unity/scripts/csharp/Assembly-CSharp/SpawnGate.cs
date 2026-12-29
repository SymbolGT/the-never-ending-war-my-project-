using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001FB")]
public class SpawnGate : MonoBehaviour
{
	[Token(Token = "0x4001527")]
	[FieldOffset(Offset = "0x20")]
	public int team;

	[Token(Token = "0x4001528")]
	[FieldOffset(Offset = "0x24")]
	public Vector2 size;

	[Token(Token = "0x4001529")]
	[FieldOffset(Offset = "0x2C")]
	private float _0024fXMjvh;

	[Token(Token = "0x400152A")]
	[FieldOffset(Offset = "0x30")]
	private float _0024PSjsiy;

	[Token(Token = "0x600108F")]
	[Address(RVA = "0x1A106A4", Offset = "0x1A0C6A4", Length = "0x104")]
	public bool _0024jhbZwt(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x6001090")]
	[Address(RVA = "0x1A107A8", Offset = "0x1A0C7A8", Length = "0xC0")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x6001091")]
	[Address(RVA = "0x1A10868", Offset = "0x1A0C868", Length = "0x18")]
	public SpawnGate()
	{
	}
}
