using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x20001AD")]
public class GunMag : MonoBehaviour
{
	[Token(Token = "0x4001260")]
	[FieldOffset(Offset = "0x20")]
	public int typeIndex;

	[Token(Token = "0x4001261")]
	[FieldOffset(Offset = "0x24")]
	public AmmoKind kind;

	[Token(Token = "0x4001262")]
	[FieldOffset(Offset = "0x28")]
	public int rounds;

	[Token(Token = "0x4001263")]
	[FieldOffset(Offset = "0x2C")]
	public float holdOffset;

	[Token(Token = "0x4001264")]
	[FieldOffset(Offset = "0x30")]
	public bool lengthwise;

	[Token(Token = "0x4001265")]
	[FieldOffset(Offset = "0x34")]
	public float despawnAfter;

	[Token(Token = "0x4001266")]
	[FieldOffset(Offset = "0x38")]
	public Mesh fullMesh;

	[Token(Token = "0x4001267")]
	[FieldOffset(Offset = "0x40")]
	public Mesh emptyMesh;

	[Token(Token = "0x4001268")]
	[FieldOffset(Offset = "0x48")]
	public GameObject topRounds;

	[Token(Token = "0x4001269")]
	[FieldOffset(Offset = "0x50")]
	public Vector3 grip;

	[Token(Token = "0x400126A")]
	[FieldOffset(Offset = "0x5C")]
	public float halfWidth;

	[Token(Token = "0x400126B")]
	[FieldOffset(Offset = "0x60")]
	public GunShape shape;

	[CompilerGenerated]
	[Token(Token = "0x400126C")]
	[FieldOffset(Offset = "0x68")]
	private bool _0024syNLyw;

	[CompilerGenerated]
	[Token(Token = "0x400126D")]
	[FieldOffset(Offset = "0x70")]
	private Rigidbody _0024MSXrjR;

	[Token(Token = "0x400126E")]
	[FieldOffset(Offset = "0x78")]
	private float _0024tdFoRS;

	[Token(Token = "0x400126F")]
	[FieldOffset(Offset = "0x80")]
	private MeshFilter _0024odXkkS;

	[Token(Token = "0x170001E7")]
	public bool _0024ZMneaX
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E66")]
		[Address(RVA = "0x19DF7E8", Offset = "0x19DB7E8", Length = "0x8")]
		get
		{
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E67")]
		[Address(RVA = "0x19DF7F0", Offset = "0x19DB7F0", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x170001E8")]
	public Rigidbody _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x6000E68")]
		[Address(RVA = "0x19DF7F8", Offset = "0x19DB7F8", Length = "0x8")]
		get
		{
			return null;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000E69")]
		[Address(RVA = "0x19DF800", Offset = "0x19DB800", Length = "0x8")]
		private set
		{
		}
	}

	[Token(Token = "0x6000E6A")]
	[Address(RVA = "0x19DF808", Offset = "0x19DB808", Length = "0x9C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000E6B")]
	[Address(RVA = "0x19DF8A4", Offset = "0x19DB8A4", Length = "0xF0")]
	public void _0024PmJyKj()
	{
	}

	[Token(Token = "0x6000E6C")]
	[Address(RVA = "0x19DF994", Offset = "0x19DB994", Length = "0x17C")]
	public void _0024hZESaB(Vector3 _1)
	{
	}

	[Token(Token = "0x6000E6D")]
	[Address(RVA = "0x19DFB10", Offset = "0x19DBB10", Length = "0x160")]
	private void Update()
	{
	}

	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0x19DFC70", Offset = "0x19DBC70", Length = "0x28")]
	public GunMag()
	{
	}
}
