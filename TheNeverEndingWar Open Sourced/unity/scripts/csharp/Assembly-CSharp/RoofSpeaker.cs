using Cpp2ILInjected;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[Token(Token = "0x20001F0")]
public class RoofSpeaker : MonoBehaviour
{
	[Range(0f, 1f)]
	[Token(Token = "0x40014BE")]
	[FieldOffset(Offset = "0x20")]
	public float volume;

	[Token(Token = "0x40014BF")]
	[FieldOffset(Offset = "0x24")]
	public float fadeTime;

	[Token(Token = "0x40014C0")]
	[FieldOffset(Offset = "0x28")]
	public Bounds building;

	[Token(Token = "0x40014C1")]
	[FieldOffset(Offset = "0x40")]
	private AudioSource _0024Vftmfi;

	[Token(Token = "0x40014C2")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024cSUuxG;

	[Token(Token = "0x40014C3")]
	[FieldOffset(Offset = "0x50")]
	private float _0024fMYcEq;

	[Token(Token = "0x600104C")]
	[Address(RVA = "0x1A09258", Offset = "0x1A05258", Length = "0x9C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600104D")]
	[Address(RVA = "0x1A092F4", Offset = "0x1A052F4", Length = "0x294")]
	private void Update()
	{
	}

	[Token(Token = "0x600104E")]
	[Address(RVA = "0x1A09588", Offset = "0x1A05588", Length = "0x28")]
	private void OnDrawGizmosSelected()
	{
	}

	[Token(Token = "0x600104F")]
	[Address(RVA = "0x1A095B0", Offset = "0x1A055B0", Length = "0x14")]
	public RoofSpeaker()
	{
	}
}
