using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x2000193")]
public class GoreChoice : ScriptableObject
{
	[Token(Token = "0x4000FD1")]
	[FieldOffset(Offset = "0x18")]
	public bool pack;

	[Token(Token = "0x4000FD2")]
	[FieldOffset(Offset = "0x20")]
	public Material meat;

	[Token(Token = "0x4000FD3")]
	[FieldOffset(Offset = "0x28")]
	public Material section;

	[Token(Token = "0x4000FD4")]
	[FieldOffset(Offset = "0x30")]
	public Material flesh;

	[Token(Token = "0x4000FD5")]
	[FieldOffset(Offset = "0x38")]
	public Material sinew;

	[Token(Token = "0x4000FD6")]
	[FieldOffset(Offset = "0x40")]
	public AudioClip[] rips;

	[Token(Token = "0x4000FD7")]
	[FieldOffset(Offset = "0x48")]
	public AudioClip[] stretches;

	[Token(Token = "0x4000FD8")]
	[FieldOffset(Offset = "0x50")]
	public AudioClip[] snaps;

	[Token(Token = "0x4000FD9")]
	[FieldOffset(Offset = "0x58")]
	public AudioClip[] cracks;

	[Token(Token = "0x4000FDA")]
	[FieldOffset(Offset = "0x60")]
	public AudioClip[] squelches;

	[Token(Token = "0x4000FDB")]
	[FieldOffset(Offset = "0x68")]
	public AudioClip[] splats;

	[Token(Token = "0x4000FDC")]
	[FieldOffset(Offset = "0x70")]
	public AudioClip[] gushes;

	[Token(Token = "0x4000FDD")]
	[FieldOffset(Offset = "0x78")]
	public AudioClip[] grabs;

	[Token(Token = "0x4000FDE")]
	private static GoreChoice _0024CnGSKj;

	[Token(Token = "0x4000FDF")]
	private static bool _0024DCsqaw;

	[Token(Token = "0x17000195")]
	public static GoreChoice _0024ZMneaX
	{
		[Token(Token = "0x6000CA4")]
		[Address(RVA = "0x19A88DC", Offset = "0x19A48DC", Length = "0x138")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000CA5")]
	[Address(RVA = "0x19A8A14", Offset = "0x19A4A14", Length = "0x150")]
	public static Material _0024gENWee(string _1)
	{
		return null;
	}

	[Token(Token = "0x6000CA6")]
	[Address(RVA = "0x19A8B64", Offset = "0x19A4B64", Length = "0x48")]
	public static void _0024YwbQAO()
	{
	}

	[Token(Token = "0x6000CA7")]
	[Address(RVA = "0x19A8BAC", Offset = "0x19A4BAC", Length = "0x160")]
	public static bool _0024MQXyVF(AudioClip[] _1, Vector3 _2, float _3, float _4 = 18f)
	{
		return false;
	}

	[Token(Token = "0x6000CA8")]
	[Address(RVA = "0x19A8D0C", Offset = "0x19A4D0C", Length = "0x10")]
	public GoreChoice()
	{
	}
}
