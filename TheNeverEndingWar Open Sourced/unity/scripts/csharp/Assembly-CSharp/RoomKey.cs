using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000111")]
public class RoomKey : MonoBehaviour
{
	[Token(Token = "0x4000974")]
	[FieldOffset(Offset = "0x20")]
	public string value;

	[Token(Token = "0x4000975")]
	[FieldOffset(Offset = "0x28")]
	public Transform cap;

	[Token(Token = "0x4000976")]
	[FieldOffset(Offset = "0x30")]
	public Renderer capRenderer;

	[Token(Token = "0x4000977")]
	[FieldOffset(Offset = "0x38")]
	public Color idleColor;

	[Token(Token = "0x4000978")]
	[FieldOffset(Offset = "0x48")]
	public Color pressedColor;

	[Token(Token = "0x4000979")]
	[FieldOffset(Offset = "0x58")]
	public Vector3 pressCenter;

	[Token(Token = "0x400097A")]
	[FieldOffset(Offset = "0x64")]
	public Vector3 pressSize;

	[Token(Token = "0x400097B")]
	[FieldOffset(Offset = "0x70")]
	public float pushDepth;

	[Token(Token = "0x400097C")]
	[FieldOffset(Offset = "0x74")]
	public float pushSpeed;

	[HideInInspector]
	[Token(Token = "0x400097D")]
	[FieldOffset(Offset = "0x78")]
	public bool held;

	[HideInInspector]
	[Token(Token = "0x400097E")]
	[FieldOffset(Offset = "0x7C")]
	public float readyTime;

	[Token(Token = "0x400097F")]
	[FieldOffset(Offset = "0x80")]
	private Vector3 _0024msmhhr;

	[Token(Token = "0x4000980")]
	[FieldOffset(Offset = "0x8C")]
	private float _0024biKqZR;

	[Token(Token = "0x4000981")]
	[FieldOffset(Offset = "0x90")]
	private float _0024yyjnpy;

	[Token(Token = "0x4000982")]
	[FieldOffset(Offset = "0x98")]
	private MaterialPropertyBlock _0024RtdQhz;

	[Token(Token = "0x60007AB")]
	[Address(RVA = "0x1AFA5F4", Offset = "0x1AF65F4", Length = "0xC0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60007AC")]
	[Address(RVA = "0x1AF4DF8", Offset = "0x1AF0DF8", Length = "0xAC")]
	public bool _0024mGvdiW(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x60007AD")]
	[Address(RVA = "0x1AF4EA4", Offset = "0x1AF0EA4", Length = "0xC")]
	public void _0024GsHclK()
	{
	}

	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x1AFA7C4", Offset = "0x1AF67C4", Length = "0x164")]
	private void Update()
	{
	}

	[Token(Token = "0x60007AF")]
	[Address(RVA = "0x1AFA6B4", Offset = "0x1AF66B4", Length = "0x110")]
	private void _0024YnSYgH(float _1)
	{
	}

	[Token(Token = "0x60007B0")]
	[Address(RVA = "0x1AFA928", Offset = "0x1AF6928", Length = "0x88")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x60007B1")]
	[Address(RVA = "0x1AFA9B0", Offset = "0x1AF69B0", Length = "0x38")]
	public RoomKey()
	{
	}
}
