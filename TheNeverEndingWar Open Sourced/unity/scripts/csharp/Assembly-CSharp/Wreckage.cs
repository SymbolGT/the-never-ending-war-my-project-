using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000154")]
public class Wreckage : MonoBehaviour
{
	[Token(Token = "0x4000CB8")]
	[FieldOffset(Offset = "0x20")]
	public Rigidbody[] bodies;

	[Token(Token = "0x4000CB9")]
	[FieldOffset(Offset = "0x28")]
	public Material look;

	[Token(Token = "0x4000CBA")]
	[FieldOffset(Offset = "0x30")]
	public ParticleSystem fire;

	[Token(Token = "0x4000CBB")]
	[FieldOffset(Offset = "0x38")]
	public int fires;

	[Token(Token = "0x4000CBC")]
	[FieldOffset(Offset = "0x3C")]
	public int fewest;

	[Token(Token = "0x4000CBD")]
	[FieldOffset(Offset = "0x40")]
	public float push;

	[Token(Token = "0x4000CBE")]
	[FieldOffset(Offset = "0x44")]
	public float lift;

	[Token(Token = "0x4000CBF")]
	[FieldOffset(Offset = "0x48")]
	public float turn;

	[Token(Token = "0x4000CC0")]
	[FieldOffset(Offset = "0x4C")]
	public float trailTime;

	[Token(Token = "0x4000CC1")]
	[FieldOffset(Offset = "0x50")]
	public float coolTime;

	[Token(Token = "0x4000CC2")]
	[FieldOffset(Offset = "0x54")]
	public float stay;

	[Token(Token = "0x4000CC3")]
	[FieldOffset(Offset = "0x58")]
	public float sinkTime;

	[Token(Token = "0x4000CC4")]
	[FieldOffset(Offset = "0x60")]
	private Material _0024SPiyeu;

	[Token(Token = "0x4000CC5")]
	[FieldOffset(Offset = "0x68")]
	private float _0024LuIpUP;

	[Token(Token = "0x4000CC6")]
	[FieldOffset(Offset = "0x6C")]
	private float _0024ToTwhx;

	[Token(Token = "0x4000CC7")]
	[FieldOffset(Offset = "0x70")]
	private bool _0024iSIomO;

	[Token(Token = "0x6000A44")]
	[Address(RVA = "0x194AD0C", Offset = "0x1946D0C", Length = "0x560")]
	public void _0024YSNPPe(Vector3 _1, Vector3 _2, string _3)
	{
	}

	[Token(Token = "0x6000A45")]
	[Address(RVA = "0x194B26C", Offset = "0x194726C", Length = "0x280")]
	private void Update()
	{
	}

	[Token(Token = "0x6000A46")]
	[Address(RVA = "0x194B4EC", Offset = "0x19474EC", Length = "0x24C")]
	private void _0024arCvAG()
	{
	}

	[Token(Token = "0x6000A47")]
	[Address(RVA = "0x194B738", Offset = "0x1947738", Length = "0x78")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000A48")]
	[Address(RVA = "0x194B7B0", Offset = "0x19477B0", Length = "0x34")]
	public Wreckage()
	{
	}
}
