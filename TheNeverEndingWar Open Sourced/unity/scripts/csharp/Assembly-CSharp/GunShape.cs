using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001B1")]
public class GunShape : ScriptableObject
{
	[Token(Token = "0x4001293")]
	public const float _0024vdFSZv = 0.02f;

	[Token(Token = "0x4001294")]
	[FieldOffset(Offset = "0x18")]
	public Vector3 low;

	[Token(Token = "0x4001295")]
	[FieldOffset(Offset = "0x24")]
	public float cell;

	[Token(Token = "0x4001296")]
	[FieldOffset(Offset = "0x28")]
	public int nx;

	[Token(Token = "0x4001297")]
	[FieldOffset(Offset = "0x2C")]
	public int ny;

	[Token(Token = "0x4001298")]
	[FieldOffset(Offset = "0x30")]
	public int nz;

	[HideInInspector]
	[Token(Token = "0x4001299")]
	[FieldOffset(Offset = "0x38")]
	public byte[] data;

	[Token(Token = "0x6000E8B")]
	[Address(RVA = "0x19E1978", Offset = "0x19DD978", Length = "0x80")]
	private float _0024GLanXt(int _1, int _2, int _3)
	{
		return 0f;
	}

	[Token(Token = "0x6000E8C")]
	[Address(RVA = "0x19E19F8", Offset = "0x19DD9F8", Length = "0x398")]
	public float _0024zmsMdS(Vector3 _1)
	{
		return 0f;
	}

	[Token(Token = "0x6000E8D")]
	[Address(RVA = "0x19E1D90", Offset = "0x19DDD90", Length = "0x14")]
	public GunShape()
	{
	}
}
