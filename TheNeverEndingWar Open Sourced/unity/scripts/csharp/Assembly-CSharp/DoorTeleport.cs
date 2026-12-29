using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000005")]
public class DoorTeleport : MonoBehaviour
{
	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x20")]
	public Collider door;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x28")]
	public Transform destination;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x30")]
	public bool toTeamSpawn;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x38")]
	public Material fadeMaterial;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip openClip;

	[Range(0f, 1f)]
	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x48")]
	public float openVolume;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x4C")]
	public float touchDistance;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x50")]
	public float fadeOutTime;

	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x54")]
	public float blackHold;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x58")]
	public float fadeInTime;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x60")]
	private AudioSource _0024nYEpEC;

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x192B158", Offset = "0x1927158", Length = "0xFC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x192B254", Offset = "0x1927254", Length = "0x3C4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x192B620", Offset = "0x1927620", Length = "0x20")]
	public DoorTeleport()
	{
	}
}
