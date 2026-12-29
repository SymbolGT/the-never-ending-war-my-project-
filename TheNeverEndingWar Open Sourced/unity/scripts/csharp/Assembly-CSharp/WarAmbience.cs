using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000215")]
public class WarAmbience : MonoBehaviour
{
	[Token(Token = "0x400162A")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip clip;

	[Range(0f, 1f)]
	[Token(Token = "0x400162B")]
	[FieldOffset(Offset = "0x28")]
	public float volume;

	[Token(Token = "0x400162C")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip trenchClip;

	[Range(0f, 1f)]
	[Token(Token = "0x400162D")]
	[FieldOffset(Offset = "0x38")]
	public float trenchVolume;

	[Token(Token = "0x400162E")]
	[FieldOffset(Offset = "0x3C")]
	public bool duringMatches;

	[Token(Token = "0x400162F")]
	[FieldOffset(Offset = "0x40")]
	public float fadeTime;

	[Token(Token = "0x4001630")]
	[FieldOffset(Offset = "0x48")]
	private Transform _0024QaGmAo;

	[Token(Token = "0x4001631")]
	[FieldOffset(Offset = "0x50")]
	private AudioSource _0024mQYxBn;

	[Token(Token = "0x4001632")]
	[FieldOffset(Offset = "0x58")]
	private float _0024CiceOF;

	[Token(Token = "0x60011A0")]
	[Address(RVA = "0x1A2A044", Offset = "0x1A26044", Length = "0x13C")]
	private void Start()
	{
	}

	[Token(Token = "0x60011A1")]
	[Address(RVA = "0x1A2A180", Offset = "0x1A26180", Length = "0x3C0")]
	private void Update()
	{
	}

	[Token(Token = "0x60011A2")]
	[Address(RVA = "0x1A2A540", Offset = "0x1A26540", Length = "0x30")]
	public WarAmbience()
	{
	}
}
