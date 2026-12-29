using System.Collections.Generic;
using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200001B")]
public static class Loudness
{
	[Token(Token = "0x4000187")]
	private const string _0024mgCcIH = "game_volume";

	[Token(Token = "0x4000188")]
	private static float _0024uCNmnq;

	[Token(Token = "0x4000189")]
	private static float _0024fUYgWA;

	[Token(Token = "0x400018A")]
	private static readonly List<AudioSource> _0024naeHCR;

	[Token(Token = "0x1700001A")]
	public static float _0024ZMneaX
	{
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x193E138", Offset = "0x193A138", Length = "0xC4")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x193E1FC", Offset = "0x193A1FC", Length = "0xDC")]
		set
		{
		}
	}

	[Token(Token = "0x1700001B")]
	public static float _0024TuhcKq
	{
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x193E508", Offset = "0x193A508", Length = "0x58")]
		get
		{
			return 0f;
		}
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x193E560", Offset = "0x193A560", Length = "0x7C")]
		set
		{
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	[Token(Token = "0x60000CF")]
	[Address(RVA = "0x193E5DC", Offset = "0x193A5DC", Length = "0xA4")]
	private static void Begin()
	{
	}

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x193B344", Offset = "0x1937344", Length = "0x100")]
	public static void _0024bXEbpR(AudioSource _1)
	{
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x193E2D8", Offset = "0x193A2D8", Length = "0x230")]
	private static void _0024EtRqUo()
	{
	}
}
