using System;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001AA")]
public class GunLod : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20001AB")]
	public class Part
	{
		[Token(Token = "0x4001257")]
		[FieldOffset(Offset = "0x10")]
		public MeshFilter filter;

		[Token(Token = "0x4001258")]
		[FieldOffset(Offset = "0x18")]
		public Mesh near;

		[Token(Token = "0x4001259")]
		[FieldOffset(Offset = "0x20")]
		public Mesh far;

		[Token(Token = "0x400125A")]
		[FieldOffset(Offset = "0x28")]
		public Mesh best;

		[Token(Token = "0x6000E65")]
		[Address(RVA = "0x19DF7E0", Offset = "0x19DB7E0", Length = "0x8")]
		public Part()
		{
		}
	}

	[Token(Token = "0x400124D")]
	[FieldOffset(Offset = "0x20")]
	public MeshFilter target;

	[Token(Token = "0x400124E")]
	[FieldOffset(Offset = "0x28")]
	public Mesh near;

	[Token(Token = "0x400124F")]
	[FieldOffset(Offset = "0x30")]
	public Mesh far;

	[Token(Token = "0x4001250")]
	[FieldOffset(Offset = "0x38")]
	public float distance;

	[Token(Token = "0x4001251")]
	[FieldOffset(Offset = "0x3C")]
	public float close;

	[Token(Token = "0x4001252")]
	[FieldOffset(Offset = "0x40")]
	public float checkEvery;

	[Token(Token = "0x4001253")]
	[FieldOffset(Offset = "0x48")]
	public Part[] parts;

	[Token(Token = "0x4001254")]
	[FieldOffset(Offset = "0x50")]
	public GameObject[] details;

	[Token(Token = "0x4001255")]
	[FieldOffset(Offset = "0x58")]
	private float _0024lLWtUp;

	[Token(Token = "0x4001256")]
	[FieldOffset(Offset = "0x5C")]
	private int _0024uwqcCi;

	[Token(Token = "0x6000E62")]
	[Address(RVA = "0x19DF400", Offset = "0x19DB400", Length = "0x3C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000E63")]
	[Address(RVA = "0x19DF43C", Offset = "0x19DB43C", Length = "0x380")]
	private void Update()
	{
	}

	[Token(Token = "0x6000E64")]
	[Address(RVA = "0x19DF7BC", Offset = "0x19DB7BC", Length = "0x24")]
	public GunLod()
	{
	}
}
