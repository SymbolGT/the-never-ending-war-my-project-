using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000205")]
public class TeamDoor : MonoBehaviour
{
	[Token(Token = "0x4001577")]
	[FieldOffset(Offset = "0x20")]
	public int team;

	[Token(Token = "0x4001578")]
	[FieldOffset(Offset = "0x28")]
	public Renderer field;

	[Range(0f, 1f)]
	[Token(Token = "0x4001579")]
	[FieldOffset(Offset = "0x30")]
	public float fieldAlpha;

	[Token(Token = "0x400157A")]
	[FieldOffset(Offset = "0x34")]
	public float pulseSpeed;

	[Token(Token = "0x400157B")]
	[FieldOffset(Offset = "0x38")]
	private Collider _0024aOFTmT;

	[Token(Token = "0x400157C")]
	[FieldOffset(Offset = "0x40")]
	private MaterialPropertyBlock _0024QgoKIX;

	[Token(Token = "0x60010E7")]
	[Address(RVA = "0x1A19068", Offset = "0x1A15068", Length = "0x128")]
	private void Awake()
	{
	}

	[Token(Token = "0x60010E8")]
	[Address(RVA = "0x1A19190", Offset = "0x1A15190", Length = "0x28C")]
	private void Update()
	{
	}

	[Token(Token = "0x60010E9")]
	[Address(RVA = "0x1A19680", Offset = "0x1A15680", Length = "0x14")]
	public TeamDoor()
	{
	}
}
