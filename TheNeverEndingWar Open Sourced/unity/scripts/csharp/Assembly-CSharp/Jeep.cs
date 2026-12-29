using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000144")]
public class Jeep : Vehicle
{
	[Token(Token = "0x4000B15")]
	[FieldOffset(Offset = "0x140")]
	public Transform[] wheels;

	[Token(Token = "0x4000B16")]
	[FieldOffset(Offset = "0x148")]
	public Transform steeringWheel;

	[Token(Token = "0x4000B17")]
	[FieldOffset(Offset = "0x150")]
	public float wheelRadius;

	[Token(Token = "0x4000B18")]
	[FieldOffset(Offset = "0x154")]
	public float rimRadius;

	[Token(Token = "0x4000B19")]
	[FieldOffset(Offset = "0x158")]
	public float topSpeed;

	[Token(Token = "0x4000B1A")]
	[FieldOffset(Offset = "0x15C")]
	public float reverseSpeed;

	[Token(Token = "0x4000B1B")]
	[FieldOffset(Offset = "0x160")]
	public float pull;

	[Token(Token = "0x4000B1C")]
	[FieldOffset(Offset = "0x164")]
	public float brakes;

	[Token(Token = "0x4000B1D")]
	[FieldOffset(Offset = "0x168")]
	public float turnSlow;

	[Token(Token = "0x4000B1E")]
	[FieldOffset(Offset = "0x16C")]
	public float turnFast;

	[Token(Token = "0x4000B1F")]
	[FieldOffset(Offset = "0x170")]
	public float fullWheel;

	[Token(Token = "0x4000B20")]
	[FieldOffset(Offset = "0x174")]
	public float gripReach;

	[Token(Token = "0x4000B21")]
	[FieldOffset(Offset = "0x178")]
	public float weight;

	[Token(Token = "0x4000B22")]
	[FieldOffset(Offset = "0x180")]
	public Handling handling;

	[Token(Token = "0x4000B23")]
	[FieldOffset(Offset = "0x188")]
	public float spring;

	[Token(Token = "0x4000B24")]
	[FieldOffset(Offset = "0x18C")]
	public float damping;

	[Token(Token = "0x4000B25")]
	[FieldOffset(Offset = "0x190")]
	public float bodyRoll;

	[Token(Token = "0x4000B26")]
	[FieldOffset(Offset = "0x194")]
	public float bodyPitch;

	[Token(Token = "0x4000B27")]
	[FieldOffset(Offset = "0x198")]
	private float _0024xIrZIF;

	[Token(Token = "0x4000B28")]
	[FieldOffset(Offset = "0x19C")]
	private float _0024SGlBnl;

	[Token(Token = "0x4000B29")]
	[FieldOffset(Offset = "0x1A0")]
	private float _0024sOcJtS;

	[Token(Token = "0x4000B2A")]
	[FieldOffset(Offset = "0x1A4")]
	private Vector2 _0024uXDFAf;

	[Token(Token = "0x4000B2B")]
	[FieldOffset(Offset = "0x1AC")]
	private Vector2 _0024gWysSe;

	[Token(Token = "0x4000B2C")]
	[FieldOffset(Offset = "0x1B4")]
	private float _0024XqXfhj;

	[Token(Token = "0x4000B2D")]
	[FieldOffset(Offset = "0x1B8")]
	private float _0024NVqBtl;

	[Token(Token = "0x4000B2E")]
	[FieldOffset(Offset = "0x1BC")]
	private float _0024QcpTRr;

	[Token(Token = "0x4000B2F")]
	[FieldOffset(Offset = "0x1C0")]
	private Vector3 _0024peCufV;

	[Token(Token = "0x4000B30")]
	[FieldOffset(Offset = "0x1D0")]
	private Vector3[] _0024UUIwbK;

	[Token(Token = "0x4000B31")]
	[FieldOffset(Offset = "0x1D8")]
	private Quaternion _0024hOfPAS;

	[Token(Token = "0x4000B32")]
	[FieldOffset(Offset = "0x1E8")]
	private readonly float[] _0024rdPGhV;

	[Token(Token = "0x4000B33")]
	[FieldOffset(Offset = "0x1F0")]
	private readonly float[] _0024yaIubz;

	[Token(Token = "0x4000B34")]
	[FieldOffset(Offset = "0x1F8")]
	private readonly float[] _0024QmioTd;

	[Token(Token = "0x4000B35")]
	[FieldOffset(Offset = "0x200")]
	private readonly bool[] _0024PCtzcZ;

	[Token(Token = "0x4000B36")]
	[FieldOffset(Offset = "0x208")]
	private readonly Vector3[] _0024ymEqkV;

	[Token(Token = "0x4000B37")]
	[FieldOffset(Offset = "0x210")]
	private readonly Quaternion[] _0024AcgqmM;

	[Token(Token = "0x4000B38")]
	[FieldOffset(Offset = "0x218")]
	private float _0024gECCLF;

	[Token(Token = "0x4000B39")]
	[FieldOffset(Offset = "0x21C")]
	private float _0024epadHu;

	[Token(Token = "0x4000B3A")]
	[FieldOffset(Offset = "0x220")]
	private float _0024FXoORy;

	[Token(Token = "0x4000B3B")]
	private static readonly Vector3[] _0024hnvwHn;

	[Token(Token = "0x17000126")]
	public new float _0024ZMneaX
	{
		[Token(Token = "0x60008E4")]
		[Address(RVA = "0x1B0F03C", Offset = "0x1B0B03C", Length = "0x8")]
		get
		{
			return 0f;
		}
	}

	[Token(Token = "0x17000127")]
	public override string _0024TuhcKq
	{
		[Token(Token = "0x60008E5")]
		[Address(RVA = "0x1B0F044", Offset = "0x1B0B044", Length = "0x40")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60008E6")]
	[Address(RVA = "0x1B0F084", Offset = "0x1B0B084", Length = "0x224")]
	public override Vector3 _0024NXMiqO(Vector3 _1)
	{
		return default;
	}

	[Token(Token = "0x60008E7")]
	[Address(RVA = "0x1B0F2A8", Offset = "0x1B0B2A8", Length = "0x110")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x1B0F3B8", Offset = "0x1B0B3B8", Length = "0x124")]
	protected override void _0024PaBRSF()
	{
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x1B0F4DC", Offset = "0x1B0B4DC", Length = "0x84")]
	protected override void _0024HBjpFK()
	{
	}

	[Token(Token = "0x60008EA")]
	[Address(RVA = "0x1B0F560", Offset = "0x1B0B560", Length = "0xC4")]
	private float _0024qXKWUg(Vector3 _1)
	{
		return 0f;
	}

	[Token(Token = "0x60008EB")]
	[Address(RVA = "0x1B0F624", Offset = "0x1B0B624", Length = "0x428")]
	public override bool _0024HYvhoU(int _1, Vector3 _2, Quaternion _3)
	{
		return false;
	}

	[Token(Token = "0x60008EC")]
	[Address(RVA = "0x1B0FA4C", Offset = "0x1B0BA4C", Length = "0x13C")]
	public override void _0024qJMTcN(int _1, Vector3 _2, Quaternion _3)
	{
	}

	[Token(Token = "0x60008ED")]
	[Address(RVA = "0x1B0FB88", Offset = "0x1B0BB88", Length = "0x30")]
	public override void _0024UKjRdG(int _1)
	{
	}

	[Token(Token = "0x60008EE")]
	[Address(RVA = "0x1B0FBB8", Offset = "0x1B0BBB8", Length = "0x114")]
	public override void _0024KpVmIE(int _1, out Vector3 _2, out Quaternion _3)
	{
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x60008EF")]
	[Address(RVA = "0x1B0FCCC", Offset = "0x1B0BCCC", Length = "0x1030")]
	public override void _0024rNtmZz(float _1, bool _2)
	{
	}

	[Token(Token = "0x60008F0")]
	[Address(RVA = "0x1B10D68", Offset = "0x1B0CD68", Length = "0x3E8")]
	private bool _0024DpjAvw(Vector3 _1, Quaternion _2, Vector3 _3, float _4, out Vector3 _5)
	{
		_5 = default;
		return false;
	}

	[Token(Token = "0x60008F1")]
	[Address(RVA = "0x1B114F0", Offset = "0x1B0D4F0", Length = "0x4C")]
	private void _0024XOjLxQ()
	{
	}

	[Token(Token = "0x60008F2")]
	[Address(RVA = "0x1B11414", Offset = "0x1B0D414", Length = "0xDC")]
	private void _0024ZKHIiM(bool _1, float _2)
	{
	}

	[Token(Token = "0x60008F3")]
	[Address(RVA = "0x1B11150", Offset = "0x1B0D150", Length = "0x2C4")]
	private void _0024dRVEBr(ref Vector3 _1, Quaternion _2, float _3)
	{
	}

	[Token(Token = "0x60008F4")]
	[Address(RVA = "0x1B1153C", Offset = "0x1B0D53C", Length = "0x2EC")]
	private void _0024AJGGWq(float _1)
	{
	}

	[Token(Token = "0x60008F5")]
	[Address(RVA = "0x1B10CFC", Offset = "0x1B0CCFC", Length = "0x6C")]
	private void _0024GTwJdK(float _1)
	{
	}

	[Token(Token = "0x60008F6")]
	[Address(RVA = "0x1B11828", Offset = "0x1B0D828", Length = "0x2C")]
	protected override void _0024ilLrlx(out float _1, out float _2, out float _3)
	{
		_1 = default;
		_2 = default;
		_3 = default;
	}

	[Token(Token = "0x60008F7")]
	[Address(RVA = "0x1B11854", Offset = "0x1B0D854", Length = "0x20")]
	protected override void _0024AGKSWI(float _1, float _2, float _3)
	{
	}

	[Token(Token = "0x60008F8")]
	[Address(RVA = "0x1B11874", Offset = "0x1B0D874", Length = "0x780")]
	protected override void _0024nXmHnV(float _1)
	{
	}

	[Token(Token = "0x60008F9")]
	[Address(RVA = "0x1B11FF4", Offset = "0x1B0DFF4", Length = "0x24C")]
	public Jeep()
	{
	}
}
