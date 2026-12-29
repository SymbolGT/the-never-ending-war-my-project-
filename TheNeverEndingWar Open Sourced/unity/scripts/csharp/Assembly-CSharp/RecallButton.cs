using Cpp2ILInjected;
using TMPro;
using UnityEngine;

[Token(Token = "0x2000146")]
public class RecallButton : MonoBehaviour
{
	[Token(Token = "0x4000B67")]
	[FieldOffset(Offset = "0x20")]
	public Vehicles vehicles;

	[Token(Token = "0x4000B68")]
	[FieldOffset(Offset = "0x28")]
	public Vehicle[] targets;

	[Token(Token = "0x4000B69")]
	[FieldOffset(Offset = "0x30")]
	public int side;

	[Token(Token = "0x4000B6A")]
	[FieldOffset(Offset = "0x38")]
	public string title;

	[Token(Token = "0x4000B6B")]
	[FieldOffset(Offset = "0x40")]
	public Transform cap;

	[Token(Token = "0x4000B6C")]
	[FieldOffset(Offset = "0x48")]
	public Renderer face;

	[Token(Token = "0x4000B6D")]
	[FieldOffset(Offset = "0x50")]
	public Renderer lamp;

	[Token(Token = "0x4000B6E")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshPro label;

	[Token(Token = "0x4000B6F")]
	[FieldOffset(Offset = "0x60")]
	public Vector3 reach;

	[Token(Token = "0x4000B70")]
	[FieldOffset(Offset = "0x6C")]
	public float travel;

	[Token(Token = "0x4000B71")]
	[FieldOffset(Offset = "0x70")]
	public float wait;

	[Token(Token = "0x4000B72")]
	[FieldOffset(Offset = "0x78")]
	public AudioClip click;

	[Token(Token = "0x4000B73")]
	[FieldOffset(Offset = "0x80")]
	public Color ready;

	[Token(Token = "0x4000B74")]
	[FieldOffset(Offset = "0x90")]
	public Color idle;

	[Token(Token = "0x4000B75")]
	[FieldOffset(Offset = "0xA0")]
	public Color lampOn;

	[Token(Token = "0x4000B76")]
	[FieldOffset(Offset = "0xB0")]
	public Color lampOff;

	[Token(Token = "0x4000B77")]
	[FieldOffset(Offset = "0xC0")]
	private Vector3 _0024uzRZkR;

	[Token(Token = "0x4000B78")]
	[FieldOffset(Offset = "0xCC")]
	private float _0024feVhpN;

	[Token(Token = "0x4000B79")]
	[FieldOffset(Offset = "0xD0")]
	private float _0024gbqfuY;

	[Token(Token = "0x4000B7A")]
	[FieldOffset(Offset = "0xD4")]
	private float _0024iIJSoi;

	[Token(Token = "0x4000B7B")]
	[FieldOffset(Offset = "0xD8")]
	private bool _0024ovtVaY;

	[Token(Token = "0x4000B7C")]
	[FieldOffset(Offset = "0xD9")]
	private bool _0024zlClBM;

	[Token(Token = "0x4000B7D")]
	[FieldOffset(Offset = "0xE0")]
	private string _0024QbredV;

	[Token(Token = "0x4000B7E")]
	[FieldOffset(Offset = "0xE8")]
	private MaterialPropertyBlock _0024WvNzIv;

	[Token(Token = "0x6000913")]
	[Address(RVA = "0x1B135C8", Offset = "0x1B0F5C8", Length = "0x7C")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000914")]
	[Address(RVA = "0x1B13644", Offset = "0x1B0F644", Length = "0x380")]
	private void Update()
	{
	}

	[Token(Token = "0x6000915")]
	[Address(RVA = "0x1B13D7C", Offset = "0x1B0FD7C", Length = "0x1C4")]
	private void _0024WPAagt(int _1)
	{
	}

	[Token(Token = "0x6000916")]
	[Address(RVA = "0x1B139C4", Offset = "0x1B0F9C4", Length = "0x3B8")]
	private void _0024wtpslQ()
	{
	}

	[Token(Token = "0x6000917")]
	[Address(RVA = "0x1B14428", Offset = "0x1B10428", Length = "0x94")]
	public RecallButton()
	{
	}
}
