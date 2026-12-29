using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000220")]
public class WarSounds : MonoBehaviour
{
	[Token(Token = "0x40016C7")]
	[FieldOffset(Offset = "0x20")]
	public AudioClip[] whizzes;

	[Token(Token = "0x40016C8")]
	[FieldOffset(Offset = "0x28")]
	public AudioClip pumpBack;

	[Token(Token = "0x40016C9")]
	[FieldOffset(Offset = "0x30")]
	public AudioClip pumpForward;

	[Token(Token = "0x40016CA")]
	[FieldOffset(Offset = "0x38")]
	public AudioClip slideBack;

	[Token(Token = "0x40016CB")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip slideForward;

	[Token(Token = "0x40016CC")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip magOut;

	[Token(Token = "0x40016CD")]
	[FieldOffset(Offset = "0x50")]
	public AudioClip magIn;

	[Token(Token = "0x40016CE")]
	[FieldOffset(Offset = "0x58")]
	public AudioClip shellIn;

	[Token(Token = "0x40016CF")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip[] casings;

	[Token(Token = "0x40016D0")]
	[FieldOffset(Offset = "0x68")]
	public AudioClip impactDirt;

	[Token(Token = "0x40016D1")]
	[FieldOffset(Offset = "0x70")]
	public AudioClip impactWood;

	[Token(Token = "0x40016D2")]
	[FieldOffset(Offset = "0x78")]
	public AudioClip[] impactHard;

	[Token(Token = "0x40016D3")]
	[FieldOffset(Offset = "0x80")]
	public AudioClip impactFlesh;

	[Token(Token = "0x40016D4")]
	[FieldOffset(Offset = "0x88")]
	public AudioClip dry;

	[Token(Token = "0x40016D5")]
	[FieldOffset(Offset = "0x90")]
	public AudioClip grab;

	[Token(Token = "0x40016D6")]
	[FieldOffset(Offset = "0x98")]
	public AudioClip pouch;

	[Token(Token = "0x40016D7")]
	[FieldOffset(Offset = "0xA0")]
	public AudioClip strap;

	[Token(Token = "0x40016D8")]
	[FieldOffset(Offset = "0xA8")]
	public AudioClip plate;

	[Token(Token = "0x40016D9")]
	[FieldOffset(Offset = "0xB0")]
	public AudioClip gore;

	[Token(Token = "0x40016DA")]
	[FieldOffset(Offset = "0xB8")]
	public AudioClip crack;

	[Token(Token = "0x40016DB")]
	[FieldOffset(Offset = "0xC0")]
	public AudioClip thud;

	[Token(Token = "0x40016DC")]
	[FieldOffset(Offset = "0xC8")]
	public AudioClip breechOpen;

	[Token(Token = "0x40016DD")]
	[FieldOffset(Offset = "0xD0")]
	public AudioClip breechClose;

	[Token(Token = "0x600123A")]
	[Address(RVA = "0x1A5903C", Offset = "0x1A5503C", Length = "0x49C")]
	private void Awake()
	{
	}

	[Token(Token = "0x600123B")]
	[Address(RVA = "0x1A594D8", Offset = "0x1A554D8", Length = "0xFC")]
	private static void _0024qkqfQB(string _1, AudioClip[] _2, int _3)
	{
	}

	[Token(Token = "0x600123C")]
	[Address(RVA = "0x1A595D4", Offset = "0x1A555D4", Length = "0x8")]
	public WarSounds()
	{
	}
}
